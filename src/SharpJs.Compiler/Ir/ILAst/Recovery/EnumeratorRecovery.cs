using SharpJs.Compiler.Dispatching;
using SharpJs.Compiler.Metadata;
using static SharpJs.Compiler.Ir.MethodStructurer;

namespace SharpJs.Compiler.Ir.ILAst;

/// <summary>从已验证的生成器、惰性查询或局部列表及完整的游标生命周期还原 for-of 和 for-await-of。</summary>
/// <remarks>只消费已经过状态机绑定验证的挂起点。游标必须局限在这一段保护区，
/// 源序列仍在原创建点求值，可以反复枚举。手写枚举器、外部序列、额外读取和异常过滤器保留托管调用。</remarks>
internal sealed partial class EnumeratorRecovery(StructuredMethodIr function)
{
    private readonly Dictionary<ILVariable, int> uses = [];
    internal LocalLists? Lists { get; } = LocalLists.Analyze(function);
    internal bool ListsChanged { get; private set; }
    private bool changed;
    private int protectedDepth;

    internal bool Run()
    {
        function.Body = Recover(function.Body!);
        if (Lists?.Rewrite() == true)
        {
            function.Rewrites++;
            changed = ListsChanged = true;
        }
        if (!changed) return false;
        foreach (var (sequence, count) in uses)
        {
            if (count == sequence.LoadCount) MarkNative((Instruction)sequence.Definitions![0].Value);
        }
        function.Complete(nameof(EnumeratorRecovery));
        return true;
    }

    private Flow Recover(Flow flow)
    {
        if (flow is Protected { Register: true } or Protected { Search: true }) return flow;
        // 枚举器自身的 finally 不覆盖源求值。只有包住源的外层保护区能观察到分配失败前的写入。
        bool nested = flow is Protected;
        if (nested) protectedDepth++;
        flow = RewriteChildren(flow, Recover);
        if (nested) protectedDepth--;
        if (flow is Sequence(Operations { Block: { Statements: var inputs, Exit.End: FallThrough } } preceding, var restOfBlock) &&
            (restOfBlock is Sequence part ? part.First : restOfBlock) is ForEach { Await: false, Source: LdLoc sourceLoad } recovered &&
            Factory(sourceLoad) is { } query && ProjectVector(recovered, query, inputs) is { } projected)
        {
            Flow next = restOfBlock is Sequence remainder ? new Sequence(projected, remainder.Next) : projected;
            return inputs.Count == 0 ? next : new Sequence(preceding, next);
        }
        if (flow is not Sequence(Operations { Block: { Statements: var stores, Exit.End: FallThrough } } prefix, var tail) ||
            stores is not [.., { Variable: { IsSingleDefinition: true, LoadCount: >= 2 and <= 4 } cursor,
                Value: Instruction { Children: [var source, ..] } open }] ||
            (tail is Sequence rest ? rest.First : tail) is not Protected
                { Register: false, Search: false, Fault: false, Handlers: [], Cleanup: { } cleanup } region)
            return flow;

        // 具体列表的游标是值类型，finally 直接 Dispose。遍历时若还能 Add，
        // 原 MoveNext 的版本检查会抛错，不能换成允许继续遍历的 Array 迭代器。
        if (cursor.StackType == StackType.ValueType)
        {
            if (cleanup is not Operations { Block: { Exit.End: FallThrough, Statements: [{ Variable: null, Value: var dispose }] } } ||
                !CursorCall(dispose, cursor, RuntimeOp.CollectionDispose) ||
                Lists?.Source(open, region) is not { } list ||
                Loop(region.Body, cursor, false, source, out var suffix) is not { } iteration) return flow;
            list.Recovered++;
            stores.RemoveAt(stores.Count - 1);
            function.Temporaries.AddRange(iteration.Bindings);
            return Replace(iteration, suffix);
        }
        if (Factory(source) is not { } factory || Origin(factory) is not { } origin ||
            cleanup is not Choice { Test: { End: Predicate(true, StackType.Object), Children: [LdLoc guard] },
                Yes: Operations { Block: { Statements: var release, Exit.End: FallThrough } }, No: null } ||
            guard.Variable != cursor)
            return flow;

        ForEach? loop;
        Flow? after = null;
        if (origin.Async is { } protocol)
        {
            if (function.Suspension != StateMachineKind.Async ||
                stores is not [.., { Variable: { IsSingleDefinition: true, LoadCount: 1 } token,
                    Value: Instruction { Operation: BoundCall { Target: IrBoundCallTarget { Binding.DefaultValueFor: { } tag },
                        DispatchSlot: null, CloneReturn: false },
                        Children: [] } }, _] ||
                tag != typeof(CancellationToken).FullName || open.Children is not [_, LdLoc argument] ||
                argument.Variable != token || !Matches(open, protocol.Open) ||
                release is not [var acquire, var wait, { Variable: null, Value: var result }] ||
                !Await(acquire, wait, result, cursor, protocol.Close)) return flow;
            loop = AsyncLoop(region.Body, cursor, protocol, origin.HasCleanup, source);
        }
        else
        {
            if (open is not { Operation: BoundDispatchCall { CloneReturn: false, DispatchSlot: null,
                    RuntimeOperation: RuntimeOp.CollectionGetEnumerator or RuntimeOp.BufferGetEnumerator }, Children: [_] } ||
                release is not [{ Variable: null, Value: var close }] ||
                !CursorCall(close, cursor, RuntimeOp.CollectionDispose)) return flow;
            loop = Loop(region.Body, cursor, origin.HasCleanup, source, out after);
        }
        if (loop == null) return flow;

        int consumed = loop.Await ? 2 : 1;
        stores.RemoveRange(stores.Count - consumed, consumed);
        // for-of 在进入循环前只求一次源表达式。仅当源与开游标相邻、没有其他观察者时，
        // 才能一起移入循环头。已内联的工厂本来就在该位置，不能倒退为显式游标。
        if (source is LdLoc load)
        {
            var slot = load.Variable;
            uses[slot] = uses.GetValueOrDefault(slot) + 1;
            if (slot.LoadCount == 1 && stores is [.., var last] && last.Variable == slot)
            {
                loop = loop with { Source = factory };
                stores.RemoveAt(stores.Count - 1);
            }
        }
        else MarkNative(factory);
        function.Temporaries.AddRange(loop.Bindings);
        if (!loop.Await) loop = ProjectVector(loop, factory, stores) ?? loop;
        return Replace(loop, after);

        Flow Replace(ForEach iteration, Flow? suffix)
        {
            changed = true;
            function.Rewrites++;
            Flow replacement = suffix == null ? iteration : new Sequence(iteration, suffix);
            if (tail is Sequence following) replacement = new Sequence(replacement, following.Next);
            return stores.Count == 0 ? replacement : new Sequence(prefix, replacement);
        }
    }

    private static Instruction? Factory(ILInstruction value) => value switch
    {
        Instruction direct => direct,
        LdLoc { IsAddress: false, Variable: { IsSingleDefinition: true, DeclareAtStore: true,
            Definitions: [{ Value: Instruction factory }] } } => factory,
        _ => null
    };

    private static void MarkNative(Instruction factory)
    {
        if (factory.Operation is BoundCall { Target: IrModuleCallTarget target } call)
            factory.Rewrite(call with { Target = target with { NativeIteration = true } });
    }

    private BindingFacts.IteratorSource? Origin(Instruction factory)
    {
        if (factory.Operation is BoundCall { Target: IrModuleCallTarget target, DispatchSlot: null, CloneReturn: false })
            return function.Bindings!.Iterator(target);
        // 普通 List 等集合的枚举器还负责突变检查。只有返回原生查询游标的工厂可走 Symbol.iterator。
        if (function.Bindings?.Runtime?.ReturnsQuery(factory.Operation) != true) return null;
        // 单源投影链只关闭底层游标。直接分配的原生向量没有用户清理逻辑，即使循环体可能抛出，
        // 也不需要为 Dispose 覆盖原异常而保留整套托管游标。未知来源仍按有清理处理。
        return new(null, VectorQuery.Match(function, factory) == null);
    }

    // GetCollectionEnumerator 已核实为直接调用，自举创建的游标不会携带用户实现槽。
    // 同一闭包里其他 IDisposable 的实现会让 RTA 为 Dispose 保留探测，但在这里不可达。
    // 等待器不使用这个证明，任何独立的分派实参或值复制也必须保留。
    private static bool CursorCall(ILInstruction instruction, ILVariable cursor, RuntimeOp operation) =>
        instruction is Instruction { Operation: BoundDispatchCall { CloneReturn: false, SlotArity: 0 } call,
            Children: [LdLoc { IsAddress: false } receiver] } && call.RuntimeOperation == operation && receiver.Variable == cursor;

    private static ForEach? Loop(Flow flow, ILVariable cursor, bool hasCleanup, ILInstruction source, out Flow? after)
    {
        after = null;
        if (flow is Sequence(While loop, Operations { Block: { Statements: [], Exit: { End: MethodReturn,
                Children: [LdLoc { Variable.AddressCount: 0 }] or [] } } } exit))
        {
            // ILSpy 可把返回值读取并到保护区末尾。只允许无别名局部，清理不能改变已拍下的结果。
            flow = loop;
            after = exit;
        }
        Flow body;
        switch (flow)
        {
            case While(Guard({ End: Predicate(var onTrue, StackType.Int32), Children: [var move] }, var positive), var content)
                when positive == onTrue && CursorCall(move, cursor, RuntimeOp.CollectionMoveNext):
                body = content;
                break;
            case Choice({ End: Predicate(true, StackType.Int32), Children: [var next] },
                Operations { Block.Exit.End: FallThrough } first, null) when CursorCall(next, cursor, RuntimeOp.CollectionMoveNext):
                body = new Sequence(first, new LoopTransfer(false));
                break;
            case Choice({ End: Predicate(true, StackType.Int32), Children: [var next] },
                Operations { Block.Exit.End: MethodReturn } first, null) when CursorCall(next, cursor, RuntimeOp.CollectionMoveNext):
                // 首项即返回的 foreach 在 CIL 中没有回边。原 return 已会退出循环并触发清理，
                // 不能再插入 break，也不能在空序列时计算返回表达式。
                body = first;
                break;
            default: return null;
        }
        return new ElementRead(cursor, null, hasCleanup).Replace(body, out var item) ? new([item], source, body) : null;
    }

    private static bool Matches(Instruction instruction, MethodDispatch.Method method) =>
        instruction.Operation is BoundCall { Target: IrInstanceCallTarget target, DispatchSlot: null, CloneReturn: false } &&
        target.Assembly == method.Owner.Assembly && target.Handle == method.Handle;

    private static bool Await(StLoc acquire, StLoc wait, ILInstruction result, ILVariable cursor, MethodDispatch.Method method) =>
        AwaitPattern.Match(acquire, wait, managed: false) is
            { Input: Instruction { Children: [LdLoc { IsAddress: false } receiver] } call } pattern &&
        receiver.Variable == cursor && Matches(call, method) && pattern.IsResult(result);

    private static ForEach? AsyncLoop(Flow flow, ILVariable cursor, AsyncIterationProtocol protocol, bool hasCleanup, ILInstruction source)
    {
        Sequence head;
        Flow body;
        bool positive;
        switch (flow)
        {
            case Forever(Sequence(Sequence(_, Choice(_, { } branch, null)) test, LoopTransfer(false))):
                head = test;
                body = branch is Sequence(var prefix, LoopTransfer(true)) ? prefix : branch;
                positive = true;
                break;
            case Forever(Sequence(Sequence(_, Choice(_, LoopTransfer(false), null)) test, var content)):
                head = test;
                body = content;
                positive = false;
                break;
            // 只读首项时 ILSpy 已消去回边。限制为单个普通块，防止截获原本指向外层的 break 或 continue。
            case Sequence(_, Choice(_, Operations { Block.Exit.End: FallThrough } first, null)) test:
                head = test;
                body = new Sequence(first, new LoopTransfer(false));
                positive = true;
                break;
            default:
                return null;
        }
        if (head is not { First: Operations { Block.Statements: [var acquire, var wait] },
                Next: Choice { Test: { End: Predicate(var whenTrue, StackType.Int32), Children: [var result] } } } ||
            whenTrue != positive || !Await(acquire, wait, result, cursor, protocol.Move)) return null;

        var current = new ElementRead(cursor, protocol, hasCleanup);
        if (!current.Replace(body, out var item)) return null;
        return new ForEach([item], source, body) { Await = true };
    }

    // 原生生成器的 Current 只是本轮 yield 的标量。保留使用点周围所有实参、转换和写入的原始顺序。
    private sealed class ElementRead(ILVariable cursor, AsyncIterationProtocol? protocol, bool hasCleanup) : LexicalFlowVisitor
    {
        private ILInstruction? parent;
        private int index;
        private bool mayThrow;

        internal bool Replace(Flow body, out ILVariable item)
        {
            Visit(body, Root);
            item = new(VariableKind.StackSlot, parent?.Children[index].ResultType ?? StackType.Object)
                { DeclareAtStore = true, IsIterationVariable = true };
            // JS 在循环体抛出异常时优先保留原异常，CLR 允许 DisposeAsync 的异常覆盖它。
            // 两边都有抛出路径时必须保留显式的 try/finally。
            if (mayThrow && hasCleanup) return false;
            // MoveNext 和 Dispose 各一次，引用游标还要判空。其余用途必须恰好是这里找到的 Current。
            int required = cursor.StackType == StackType.ValueType ? 2 : 3;
            if (cursor.LoadCount != required + (parent == null ? 0 : 1)) return false;
            if (parent == null) return true;
            parent.Children[index] = new LdLoc(item, parent.Children[index].Origin);
            return true;
        }

        protected override void Visit(Flow? flow, Scope scope)
        {
            if (flow is ForEach or Protected) mayThrow = true;
            base.Visit(flow, scope);
        }

        protected override void Read(ILInstruction instruction, Scope scope)
        {
            if ((instruction.DirectFlags & InstructionFlags.MayThrow) != 0) mayThrow = true;
            var children = instruction.Children;
            for (int i = 0; i < children.Length; i++)
            {
                if (children[i] is Instruction { Children: [LdLoc receiver] } read &&
                    receiver.Variable == cursor && (protocol == null
                        ? CursorCall(read, cursor, RuntimeOp.CollectionCurrent) : Matches(read, protocol.Current)))
                {
                    parent = instruction;
                    index = i;
                }
                else Read(children[i], scope);
            }
        }
    }
}
