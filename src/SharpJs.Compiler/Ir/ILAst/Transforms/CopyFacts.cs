namespace SharpJs.Compiler.Ir.ILAst;

/// <summary>在内联和声明位置确定后合并相邻的复制、取址和解引用，保留已有别名观察到的存储。</summary>
/// <remarks>不沿局部定义回溯。只有在同一直线区间内创建、无别名且只读一次的值才能直接交付给使用者。</remarks>
internal sealed class CopyFacts(StructuredMethodIr function) : LexicalFlowVisitor
{
    private HashSet<ILVariable>? available;
    internal void Run() => Visit(function.Body, Root);
    internal bool HasVectorView { get; private set; }
    internal bool HasComponents { get; private set; }
    internal bool FoldedStores { get; private set; }

    /// <summary>常量传播前先还原值载体的即时读取，使反复用于 default 的局部不必一直被视为逃逸地址。</summary>
    /// <remarks>此时只消去槽自身的取址。只读元组字段不需要原位写入，必须在决定声明位置前识别。
    /// 单独分配的内置游标可以直接在原对象上推进，真正传出的地址仍然计数。
    /// 其余可变结构体需要在声明位置确定后处理原位复制和内部别名。</remarks>
    internal bool BorrowLocalValues()
    {
        if (function.Bindings?.Runtime == null ||
            !function.Locals.Concat(function.Parameters).Any(slot => slot is
                { StackType: StackType.Object or StackType.ValueType, AddressCount: > 0 }))
            return false;
        var before = function.Rewrites;
        new LocalReads(this).Run(function.Body!);
        return before != function.Rewrites;
    }

    private sealed class LocalReads(CopyFacts copies) : LexicalFlowVisitor
    {
        internal void Run(MethodStructurer.Flow body) => Visit(body, Root);

        protected override void Read(ILInstruction instruction, Scope scope)
        {
            if (instruction is ContainerValue region) Visit(region.Body, scope);
            if (instruction is Instruction { Operation: BoundRuntimeCall or BoundCall,
                Children: [Instruction { Operation: BoundMakeRef { Target: IrLocalReferenceTarget or IrParameterReferenceTarget } local }, ..] } access &&
                (local.ValueStorage is null or StackType.Object || access.Operation.RuntimeOperation == RuntimeOp.TupleGet ||
                    access.Children.Length == 1 && copies.IsCursor(local)))
                copies.Borrow(access);
            foreach (var child in instruction.Children) Read(child, scope);
        }
    }

    private bool IsCursor(BoundMakeRef receiver) => function.LocalStorage(receiver)?.StoresOnlyCursors == true;

    private void Borrow(Instruction access)
    {
        if (BorrowStorage(access)) function.Rewrites++;
    }

    protected override void Visit(MethodStructurer.Flow? flow, Scope scope)
    {
        if (flow is MethodStructurer.Operations(var block))
            FoldedStores |= ILInlining.FoldReturnedStore(function, block);
        var enclosing = available;
        available = null;
        base.Visit(flow, scope);
        available = enclosing;
    }

    protected override void VisitStores(List<StLoc> stores, Scope scope)
    {
        ILInlining.InlineFieldStores(function, stores);
        FoldedStores |= ShapeInitializer.Fold(function, stores);
        foreach (var store in stores)
        {
            Store(store, scope);
            // 单一读点若位于循环或委托内仍可执行多次。只把所有权交给同一块余下的直线语句。
            if (store.Variable is { StackType: StackType.ValueType, Kind: VariableKind.StackSlot or VariableKind.Local,
                    IsSingleDefinition: true, DeclareAtStore: true, LoadCount: 1, LambdaScoped: false } slot &&
                IndependentResult(store.Value))
                (available ??= []).Add(slot);
        }
    }

    protected override void Read(ILInstruction instruction, Scope scope)
    {
        if (instruction is ContainerValue region) Visit(region.Body, scope);
        if (instruction is Instruction { Operation: BoundCall { ResultType: StackType.ValueType } })
            function.HasValueCalls = true;
        // 只省去工厂返回时的复制。游标一旦存入局部，之后的按值传递仍须隔离各自的进度。
        if (instruction is Instruction { Operation: BoundCall { CreatesValueCursor: true, CloneReturn: true } open } cursor)
        {
            cursor.Rewrite(open with { CloneReturn = false });
            function.Rewrites++;
        }
        if (instruction is Instruction { Operation: BoundRuntimeCall { Operation: RuntimeOp.TupleCreate } or
                BoundNewArray { Rank: 1, Layout: { HasScalarElements: false, ElementDefault: null, NativeElement: null } } } ||
            instruction is Instruction { Operation: BoundNewObj create } && function.Bindings?.Components.Resolve(create) != null)
            HasComponents = true;
        if (instruction is Instruction { Operation.RuntimeOperation: RuntimeOp.ListAsSpan or RuntimeOp.SpanFromArray or RuntimeOp.SpanWritable
            or RuntimeOp.SpanWritableFrom or RuntimeOp.SpanFromSlice or RuntimeOp.SpanWritableSlice
            or RuntimeOp.MemorySpanFromPointer or RuntimeOp.MemoryLocAllocSpan })
            HasVectorView = true;
        // 从使用点向内处理嵌套字段。遇到真实引用单元时停止，不能把逃逸地址固定在旧的外层值上。
        if (instruction is Instruction access) Borrow(access);
        var enclosing = available;
        if (instruction is ExpressionFactoryValue or ContainerValue) available = null;
        var children = instruction.Children;
        for (int i = 0; i < children.Length; i++)
        {
            var child = children[i];
            Read(child, scope);
            // 托管 newobj 的工厂交付独立的实例，嵌套字段已在构造器写入时复制。
            // unbox.any 也已经隔离箱内值。unbox 交付地址，不能按同样的方式处理。
            // Nullable 构造也以一次单参 Clone 隔离载荷。双参 Clone 同时写回既有存储，不能删除。
            if (child is CopyValue or Instruction { Operation: BoundRuntimeCall { Operation: RuntimeOp.CopyValue } } &&
                child.Children is [var owned] && (IndependentResult(owned) ||
                    owned is LdLoc { IsAddress: false } read && available?.Contains(read.Variable) == true))
            {
                children[i] = owned;
                // 原本有副作用的复制消失后，临时量有机会直接内联为局部读取。
                FoldedStores |= owned is LdLoc;
                function.Rewrites++;
            }
        }
        available = enclosing;

        // 首次声明支配所有取址，可以直接接收独立实例。之后的整值写回必须让已取得的
        // 内部地址继续生效，例如 buffer = other 之前已从 buffer 得到 Span 或元素的 ref。
        if (instruction is StLoc { Variable: { StackType: StackType.ValueType, AddressCount: > 0 } variable } store &&
            !(variable.DeclareAtStore && variable.Definitions?[0] == store))
        {
            children[0] = new Instruction(new BoundRuntimeCall(StackType.ValueType, RuntimeOp.CopyValue, 2, false),
                StackType.ValueType, [WithoutCopy(store.Value), new LdLoc(variable, store.Origin)], store.Origin);
            variable.LoadCount++;
            function.Rewrites++;
            return;
        }

        // 读取字段不写入其接收者，字段本身的复制由下一次使用决定。
        // 其余消费者已经负责复制，保留最外层隔离，不能跨过取址、赋值结果或调用实参。
        int index = instruction switch
        {
            CopyValue => 0,
            // 导出结构体时转换会立即拍下独立的公开值和私有状态。返回前再复制一次没有可观察作用。
            Transfer { End: MethodReturn { HasValue: true } } when function.Method.ReturnMarshal.StructLayout != null => 0,
            Instruction { Operation: BoundLoadField { ReceiverIsValueType: true, ReceiverIsByRef: false }
                or BoundBox { IsValueType: true } or BoundRuntimeCall { Operation: RuntimeOp.CopyValue }
                or BoundStoreStaticField { NeedsClone: true } } => 0,
            Instruction { Operation: BoundStoreField { NeedsClone: true } or BoundStoreIndirect { NeedsClone: true } } => 1,
            Instruction { Operation: BoundStoreElem { CloneStruct: true } } => 2,
            // 字段读取不需要复制整个元组。可变字段的按值副本仍由 TupleGet 的 CloneReturn 保证。
            Instruction { Operation: BoundRuntimeCall { Operation: RuntimeOp.TupleGet },
                Children: [{ ResultType: StackType.ValueType }, Instruction { Operation: BoundLoadConst }] } => 0,
            // 这两种写入在运行时按位置复制。元组的末尾标记来自闭合字段类型，不执行用户代码。
            Instruction { Operation: BoundRuntimeCall { Operation: RuntimeOp.TupleSet },
                Children: [_, _, _, Instruction { Operation: BoundLoadConst { Value: 1 } }] } => 2,
            Instruction { Operation: BoundRuntimeCall { Operation: RuntimeOp.RectangularSet },
                Children: [.., { ResultType: StackType.ValueType }] } => children.Length - 1,
            _ => -1
        };
        if (index < 0) return;
        var input = children[index];
        // 外层访问者会消去 CopyValue 本身。保留 unbox.any 的单次复制，避免拆成两次调用。
        if (instruction is CopyValue && IsIndependent(input)) return;
        // 即使右侧已是独立值，存储自身也可能有活动的实例接收者，仍须保留目标和复制契约。
        var direct = WithoutCopy(input);
        if (input == direct) return;
        children[index] = direct;
        function.Rewrites++;
    }

    private static bool IsIndependent(ILInstruction value) => value is Instruction
    {
        Operation: BoundNewObj { IsValueType: true } or BoundInitObj { IsRefCell: false }
            or BoundRuntimeCall { Operation: RuntimeOp.TupleCreate or RuntimeOp.InlineArrayCreate }
            or BoundCall { CreatesValueCursor: true } or BoundCall { Target.Web.Result.StructLayout: not null }
            or BoundInvokeDelegate { Boundary.Result.StructLayout: not null }
            or BoundUnboxAny { IsValueType: true, Type: StackType.ValueType, BorrowValue: false }
    };

    /// <summary>检查表达式是否交付独立存储。字段和元素读取必须已经自带复制，
    /// 条件表达式的每个出口都要满足规则。跨方法转发只由调用图证明。</summary>
    internal static bool IndependentResult(ILInstruction value, Func<BoundCall, bool>? require = null) => value switch
    {
        CopyValue => true,
        Instruction { Operation: BoundLoadField { NeedsClone: true } or BoundLoadStaticField { NeedsClone: true }
            or BoundLoadIndirect { NeedsClone: true } or BoundLoadElem { CloneStruct: true } } => true,
        ConditionalValue choice => IndependentResult(choice.WhenTrue, require) && IndependentResult(choice.WhenFalse, require),
        Instruction { Operation: BoundCall { ResultType: StackType.ValueType } call } when !IsIndependent(value) => require?.Invoke(call) == true,
        _ => IsIndependent(value)
    };

    /// <summary>调用图收敛后只消去直接包裹独立结果的复制。保留写回既有存储的双参复制，
    /// 以及先存到局部、再作为实参传递时隔离的第二份值。</summary>
    internal sealed class CallResults(StructuredMethodIr body, Func<BoundCall, bool> known) : LexicalFlowVisitor
    {
        internal void Run() => Visit(body.Body, Root);

        protected override void Read(ILInstruction node, Scope scope)
        {
            if (node is ContainerValue region) Visit(region.Body, scope);
            if (node is Instruction { Operation: BoundCall { ResultType: StackType.ValueType, CloneReturn: true } call } value &&
                known(call))
            {
                value.Rewrite(call with { CloneReturn = false });
                body.Rewrites++;
            }
            for (int i = 0; i < node.Children.Length; i++)
            {
                var child = node.Children[i];
                if (child is CopyValue or Instruction { Operation: BoundRuntimeCall { Operation: RuntimeOp.CopyValue } } &&
                    child.Children is [{ ResultType: StackType.ValueType } input] && IndependentResult(input, known))
                {
                    node.Children[i] = child = input;
                    body.Rewrites++;
                }
                Read(child, scope);
            }
        }
    }

    /// <summary>只借用即时成员访问的接收者。实参造成的快照已独立保存，不能跳过中间的局部变量。</summary>
    private bool BorrowStorage(Instruction access)
    {
        if (access.Children is not [Instruction { ResultType: StackType.ManagedRef } address, ..]) return false;
        // 闭合到引用类型的 constrained. 调用只读取一次对象引用。实参可能改写字段或数组槽时，
        // 保留原地址，先做取址检查，等实参求值结束后再读取对象。
        if (access.Operation is BoundCall { DispatchSlot: null, Target: IrInstanceCallTarget
                { ReceiverIsByRef: true, ReceiverIsValueType: false, NativeReceiver: false,
                  ConstrainedNeedsBox: false } target } call &&
            StableArguments(access) && ReadReferenceReceiver(address) is { } item)
        {
            access.Rewrite(call with { Target = target with { ReceiverIsByRef = false } });
            access.Children[0] = item;
            return true;
        }
        // 只有闭合的值类型可以省去引用单元。引用值本身可能是宿主提供的引用协议对象。
        if (address.Operation.AddressedValue is { } type && access.Operation is BoundCall or BoundRuntimeCall &&
            function.Bindings?.Runtime is { } reads && reads.AcceptsValue(access.Operation))
        {
            var variable = address.Operation is BoundMakeRef local ? function.LocalStorage(local) : null;
            // 原位覆盖的结构体保持存储身份。其余表示可能被后续实参替换，如 span[Shift(ref span)]。
            // 当唯一一次取址就是当前接收者，且只有支配这次调用的初始赋值时，其他参数无从改写该槽。
            if (type != StackType.ValueType && variable is not
                { Kind: VariableKind.Local, StoreCount: 1, AddressCount: 1, DeclareAtStore: true } &&
                !StableArguments(access)) return false;
            if (variable != null)
            {
                // 原地址可能派生出仍在使用的元素引用或 Span。整值覆盖仍须复用这块存储。
                variable.LoadCount++;
                access.Children[0] = new LdLoc(variable, address.Origin);
                return true;
            }
            if (address.ImmediateRead(type) is not { } borrowed) return false;
            access.Children[0] = borrowed;
            return true;
        }
        // this 的地址不会改变，直接写字段也不会引入新的判空。其他地址可能要在右侧求值前抛错。
        if (access.Operation is BoundStoreIndirect indirect &&
            address is { Operation: BoundMakeFieldRef field, Children: [Instruction
                { Operation: BoundMakeRef { Target: IrThisReferenceTarget } } instance] } && field.Marshal == indirect.Marshal)
        {
            access.Rewrite(new BoundStoreField(field.FieldJsName, true, true,
                field.FieldIsStruct || indirect.NeedsClone, field.Marshal));
            access.Children[0] = instance;
            return true;
        }
        // 直接可寻址的字段链可按需读取。比较内部地址时还要保留完整的根位置和路径，
        // 才能识别直接取址和通过 ref 参数取得的同一字段。
        if (access.Operation is BoundMakeFieldRef &&
            (address.HasDirectStructStorage || function.Bindings?.Runtime?.ComparesAddresses == true)) return false;
        var direct = access.Operation.WithValueReceiver();
        if (direct == null || address.ImmediateRead(StackType.ValueType) is not { } read) return false;
        access.Rewrite(direct);
        access.Children[0] = read;
        return true;

        ILInstruction? ReadReferenceReceiver(Instruction location)
        {
            if (location.Operation is BoundMakeRef { ValueStorage: null } local &&
                function.LocalStorage(local) is { StackType: StackType.Object } variable)
            {
                variable.LoadCount++;
                return new LdLoc(variable, location.Origin);
            }
            // 只有已知引用元素的数组才能用普通读取替换取址。协变写入检查不能被这个优化绕过。
            if (location.Operation is BoundMakeFieldRef { FieldIsStruct: false, ValueStorage: null } ||
                location is { Operation: BoundArrayElemRef { ExpectedElementType: null }, Children: [var array, _] } &&
                ReferenceFacts.Source(array) is Instruction { Operation: BoundNewArray { Rank: 1, Layout.HasReferenceElements: true } })
                return location.ImmediateRead(StackType.Object);
            return null;
        }

        static bool StableArguments(Instruction call)
        {
            for (int i = 1; i < call.Children.Length; i++)
                if (!ILInlining.IsStableOperand(call.Children[i])) return false;
            return true;
        }
    }

    private static ILInstruction WithoutCopy(ILInstruction input)
    {
        if (input is CopyValue copy) return copy.Children[0];
        if (input is not Instruction value) return input;
        BoundOperation? read = value.Operation switch
        {
            BoundLoadIndirect { NeedsClone: true } op => op with { NeedsClone = false },
            BoundLoadField { NeedsClone: true } op => op with { NeedsClone = false },
            BoundLoadStaticField { NeedsClone: true } op => op with { NeedsClone = false },
            BoundLoadElem { CloneStruct: true } op => op with { CloneStruct = false },
            BoundUnboxAny { Type: StackType.ValueType, IsValueType: true, Nullable: false, BorrowValue: false } op =>
                op with { BorrowValue = true },
            BoundCall { CloneReturn: true } op => op with { CloneReturn = false },
            BoundInvokeDelegate { CloneReturn: true } op => op with { CloneReturn = false },
            BoundRuntimeCall { CloneReturn: true } op => op with { CloneReturn = false },
            _ => null
        };
        return read == null ? input : new Instruction(read, value.ResultType, value.Children, value.Origin);
    }
}
