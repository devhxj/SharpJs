using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Metadata;
using static SharpJs.Compiler.Ir.MethodStructurer;

namespace SharpJs.Compiler.Ir.ILAst;

internal sealed partial class LocalFunctions
{
    /// <summary>用共享的 JS 词法绑定替代闭合局部函数组的值类型帧。每个字段必须在入口处初始化。</summary>
    /// <remarks>绑定阶段证明局部函数组封闭。这里再核对入口、所有读写、递归与兄弟调用。
    /// 在常量传播及快照放置之后才改写，避免把函数调用前后的捕获读取视为同一值。</remarks>
    internal void ProjectCaptures(Frame frame, Func<IrMethod, StructuredMethodIr> body)
    {
        var outer = body(frame.Owner);
        var edits = new List<Action>();
        var members = Descendants(frame.Owner).ToArray();
        var arities = new Dictionary<IrMethod, int>(ReferenceEqualityComparer.Instance);
        foreach (var member in frame.Functions.Values)
        {
            int length = member.Parameters.Length - (Projections.GetValueOrDefault(member)?.OmittedFrameCount ?? 0);
            if (length <= 0 || !CompilerGeneratedName.TryGetDisplayClassFrame(member.Parameters[length - 1].Type, out var type) ||
                !CompilerGeneratedName.IsSameDisplayClass(type, outer.Method.Locals[frame.Local].Type)) return;
            arities.Add(member, length);
        }
        // 入口必须独立证明自己的字段映射。失败的组不能影响后续调用或相邻闭包。
        var names = new JsNameScope(moduleReserved);
        foreach (var name in visible[frame.Owner]) names.Reserve(name);
        foreach (var method in members.Append(frame.Owner))
        {
            ReserveEnclosingParameters(method, names);
            foreach (var parameter in method.Parameters) names.Reserve(parameter.Name);
        }
        var plan = new CapturePlan(frame, names, arities, edits);
        if (outer.CapturedLocal != null || outer.Suspension is not (null or StateMachineKind.Async) ||
            !new CaptureUses(plan, outer, outer.Locals[frame.Local]).Check(owner: true) ||
            frame.Fields.Any(item => plan.Bindings.GetValueOrDefault(item.Key)?.Parameter != item.Value)) return;
        foreach (var member in members)
        {
            var inner = body(member);
            var input = arities.TryGetValue(member, out var length) ? inner.Parameters[length - 1] : null;
            if (inner.Suspension != null || !new CaptureUses(plan, inner, input).Check(owner: false)) return;
        }

        foreach (var edit in edits) edit();
        foreach (var binding in plan.Bindings.Values)
            if (!binding.Read.ReadOnly && binding.Parameter is { } parameter)
                outer.Parameters[parameter.Index].WrittenByCapture = true;
        outer.CapturedLocal = frame.Local;
        outer.CapturedNames = [.. plan.Bindings.Values.Select(binding => binding.Read.Name)];
        ApplyCaptures(frame, outer);
        foreach (var member in members.Append(frame.Owner))
        {
            var function = body(member);
            var variables = new VariableAnalysis(function);
            variables.Recount();
            // 帧地址消去后，先前为写字段保留的条件结果现在可以直接交给词法初始化器。
            if (function == outer && plan.Bindings.Values.Any(b => b.Parameter == null))
            {
                function.Body = InlineInitializers(function, function.Body!);
                variables.Recount();
            }
            if (new StableAliases.Captures(function).Run()) variables.Recount();
            // 只读绑定代替字段读取后，未选中的元组分量才可能成为无副作用的表达式。
            if (ComponentProjection.Run(function)) variables.Recount();
            // 原本需要解引用闭包帧的数组元素，现在可能只读取同一词法作用域中的值。
            if (VectorInitializer.Complete(function, local: false)) variables.Recount();
        }
        if (plan.Vectors != null)
            VectorBorrowing.ProjectCaptures(outer, members.Select(body), plan.Vectors);
        foreach (var member in members.Append(frame.Owner))
        {
            var function = body(member);
            // 写回词法绑定已无需为字段接收者保留快照。读取仍有顺序约束，
            // 例如 f(x, Next()) 与 f(Next(), x) 不可交换。
            new ILInlining.Neighbors(function, _ => false).Run();
            new VariableAnalysis(function).Recount();
            function.Temporaries.RemoveAll(v => v.StoreCount + v.LoadCount + v.AddressCount == 0);
            function.Complete(nameof(ProjectCaptures));
        }
    }

    // 仅重试入口顺序链上的相邻赋值，分支、循环及处理器的声明位置已经确定。
    private static Flow InlineInitializers(StructuredMethodIr function, Flow flow) =>
        flow is Sequence(var before, var after)
            ? StatementTransform.InlineSequence(function,
                new(InlineInitializers(function, before), InlineInitializers(function, after)))
            : flow;

    /// <summary>局部函数声明和调用必须省略相同的帧参数。依赖扩张会重建名称作用域，
    /// 但已改写的调用不再包含帧地址，不能在缓存树上重跑捕获分析。</summary>
    internal void ApplyCaptures(Frame frame, StructuredMethodIr outer)
    {
        if (outer.CapturedLocal != frame.Local || outer.CapturedNames == null) return;
        foreach (var member in frame.Functions.Values)
        {
            if (!Projections.TryGetValue(member, out var projection))
                Projections.Add(member, projection = new());
            projection.OmittedFrameCount++;
        }
        // 组内共用可见名称集合。计数器、异常变量或字段读取快照不能遮蔽外层形参。
        visible[frame.Owner].UnionWith(outer.CapturedNames);
    }

    private sealed record CapturePlan(Frame Frame, JsNameScope Names, Dictionary<IrMethod, int> Arities, List<Action> Edits)
    {
        internal Dictionary<string, CaptureBinding> Bindings { get; } = new(StringComparer.Ordinal);
        internal List<(BoundCapture Read, Instruction Declaration)>? Vectors;
    }

    private sealed class CaptureUses(CapturePlan plan, StructuredMethodIr function, ILVariable? input)
        : LexicalFlowVisitor
    {
        private readonly Frame frame = plan.Frame;
        private readonly List<Action> edits = plan.Edits;
        private readonly HashSet<StLoc> removed = [];
        private readonly HashSet<ILVariable> aliases = [];
        private bool invalid;

        internal bool Check(bool owner)
        {
            if (input is { StoreCount: > 0 }) return false;
            if (owner)
            {
                // 只在入口的直线代码中建立绑定。构造对象和它的属性写入可以留在原处，
                // 首次借出帧或挂起后的写入都不能充当初始化。
                foreach (var (stores, store) in Initializers())
                {
                    if (BorrowAddress(stores, store)) continue;
                    if (store is not { Variable: null, Value: Instruction
                        { Operation: BoundStoreField { ReceiverIsByRef: true, NeedsClone: false, AssignedType: null } field,
                          Children: [var target, var value] } write } || !Receiver(target))
                    {
                        if (Independent(store, allowInitializedReads: true)) continue;
                        break;
                    }
                    if (plan.Bindings.ContainsKey(field.FieldJsName)) break;
                    if (value is LdLoc { IsAddress: false, Variable: { Kind: VariableKind.Parameter,
                        LoadCount: 1, StoreCount: 0, AddressCount: 0 } } source &&
                        CanCapture(frame.Owner.Parameters[source.Variable.Index], field.FieldMarshal))
                    {
                        var parameter = frame.Owner.Parameters[source.Variable.Index];
                        if (frame.Functions.Values.Any(m => m.Parameters.Any(p => p.Name == parameter.Name))) return false;
                        plan.Bindings.Add(field.FieldJsName, new(new(parameter, CaptureAccess.Load), parameter));
                        Remove(stores, store);
                        continue;
                    }
                    // 局部初值可读取先前建立的绑定，不能在全部初始化前调用共享该帧的函数。
                    // 始终在原位置求值，只有没有结构体复制和地址身份的存储才可改为词法声明。
                    if (value.ResultType is not { } type || !CaptureBinding.CanDeclare(type, field.FieldMarshal) ||
                        !Independent(value, allowInitializedReads: true)) break;
                    Read(value, Root);
                    var name = plan.Names.AllocateNumbered(JsIdentifier.Escape(field.FieldJsName));
                    var binding = CaptureBinding.Local(name, type, field.FieldMarshal, value);
                    plan.Bindings.Add(field.FieldJsName, binding);
                    removed.Add(store);
                    if (binding.AdoptInitializer(stores, store, value, edits)) continue;
                    edits.Add(() =>
                    {
                        write.Rewrite(binding.Read with { Access = CaptureAccess.Declare }, [write.Children[1]]);
                        if (binding.Read.ReadOnly && value is Instruction { Operation: BoundNewArray } or
                            LdLoc { Variable.Definitions: [{ Value: Instruction { Operation: BoundNewArray } }] })
                            (plan.Vectors ??= []).Add((binding.Read, write));
                    });
                }
                if (plan.Bindings.Count == 0) return false;
            }
            Visit(function.Body, Root);
            return !invalid;
        }

        // 条件初始化常被恢复成“保存地址、合流赋值、写回”三个相邻区域。
        // 中间的赋值保留原位，只能读取已初始化的字段，不能传出帧或挂起。
        private IEnumerable<(List<StLoc>, StLoc)> Initializers()
        {
            foreach (var part in FlowSequence.Parts(function.Body!))
            {
                if (part is AssignValue { Store.Variable.Kind: VariableKind.Merge } assignment &&
                    Independent(assignment.Store, allowInitializedReads: true)) continue;
                if (part is not Operations(var block)) yield break;
                foreach (var store in block.Statements) yield return (block.Statements, store);
                if (block.Terminates || block.Exit.End is MethodReturn) yield break;
            }
        }

        private bool Independent(ILInstruction node, bool allowInitializedReads = false)
        {
            if (allowInitializedReads &&
                node is Instruction { Operation: BoundLoadField { NeedsClone: false } read, Children: [var target] } &&
                Receiver(target, read) && plan.Bindings.ContainsKey(read.FieldJsName))
                return true;
            if (node is ExpressionFactoryValue or ContainerValue or Instruction { Operation: BoundSuspend } ||
                node is LdLoc load && (load.Variable == input || aliases.Contains(load.Variable)) ||
                node is Instruction { Operation: BoundMakeRef reference } && function.LocalStorage(reference) == input)
                return false;
            foreach (var child in node.Children)
                if (!Independent(child, allowInitializedReads)) return false;
            return true;
        }

        private void Remove(List<StLoc> stores, StLoc store)
        {
            removed.Add(store);
            edits.Add(() => stores.Remove(store));
        }

        private bool Address(ILInstruction value) => input != null && value switch
        {
            Instruction { Operation: BoundMakeRef { Target: IrLocalReferenceTarget, NeedsClone: true } reference } =>
                function.LocalStorage(reference) == input,
            LdLoc load => load.Variable == input && (load.IsAddress || input.Kind == VariableKind.Parameter),
            _ => false
        };

        // ldloc 直接接 ldfld 时读到的就是该点快照。写入仍需证明接收者是地址，
        // 不能把针对副本的修改传播到原帧。
        private bool Receiver(ILInstruction node, BoundOperation? operation = null) => Address(node) ||
            node is LdLoc { IsAddress: false } load && (aliases.Contains(load.Variable) ||
                load.Variable == input && operation is BoundLoadField { ReceiverIsValueType: true, ReceiverIsByRef: false });

        // 条件初始化和字段复合写入都可能先保存帧地址。只借用同一帧的单次定义，
        // 后续每个读点仍须是已验证的字段访问，不能把值副本或逃逸地址当作共享绑定。
        private bool BorrowAddress(List<StLoc> stores, StLoc store)
        {
            if (store is not { Variable: { Kind: VariableKind.StackSlot, DeclareAtStore: true, IsSingleDefinition: true } alias,
                Value: LdLoc { IsAddress: true } or LdLoc { ResultType: StackType.ManagedRef } or
                    Instruction { Operation: BoundMakeRef } } || !Address(store.Value)) return false;
            aliases.Add(alias);
            Remove(stores, store);
            return true;
        }

        protected override void VisitStores(List<StLoc> stores, Scope scope)
        {
            foreach (var store in stores)
            {
                if (removed.Contains(store) || BorrowAddress(stores, store)) continue;
                Read(store, scope);
            }
        }

        protected override void Read(ILInstruction node, Scope scope)
        {
            if (invalid) return;
            if (node is ContainerValue region) Visit(region.Body, scope);
            if (node is Instruction call)
            {
                if (call.Operation is BoundCall { Target: IrModuleCallTarget member } invoke &&
                    member.Assembly == frame.Owner.Assembly && frame.Functions.TryGetValue(member.Handle, out var callee))
                {
                    if (invoke is not { CloneReturn: false, DispatchSlot: null, SpreadLast: false } ||
                        call.Children.Length != plan.Arities[callee] || !Address(call.Children[^1])) { invalid = true; return; }
                    foreach (var child in call.Children.AsSpan()[..^1]) Read(child, scope);
                    edits.Add(() => call.Rewrite(invoke with { Arity = invoke.Arity - 1 }, call.Children[..^1]));
                    return;
                }
                if (call.Children.Length > 0 && Receiver(call.Children[0], call.Operation))
                {
                    switch (call.Operation)
                    {
                        case BoundLoadField { NeedsClone: false } read when
                            plan.Bindings.TryGetValue(read.FieldJsName, out var field) && field.Read.StackType == read.Type:
                            // 递归和兄弟函数都可能写回同一形参。全部读写检查完成后才能标记只读。
                            edits.Add(() => call.Rewrite(field.Read, []));
                            return;
                        case BoundStoreField { NeedsClone: false } write when
                            plan.Bindings.TryGetValue(write.FieldJsName, out var field) &&
                            write.FieldMarshal.Kind == field.Read.Marshal.Kind &&
                            (write.AssignedType == null || write.AssignedType == field.Read.StackType):
                            field.MarkWritten();
                            Read(call.Children[1], scope);
                            var access = write.AssignedType == null ? CaptureAccess.Store : CaptureAccess.Assign;
                            edits.Add(() => call.Rewrite(field.Read with { Access = access }, [call.Children[1]]));
                            return;
                    }
                }
            }
            // 未匹配的值副本、取址和别名读取不能随帧消失。新出现的取址方式即使不满足
            // Address 的可借用条件，也必须计为逃逸。
            if (node is LdLoc load && (load.Variable == input || aliases.Contains(load.Variable)) ||
                input != null && node is Instruction { Operation: BoundMakeRef reference } && function.LocalStorage(reference) == input ||
                node is ExpressionFactoryValue) { invalid = true; return; }
            foreach (var child in node.Children) Read(child, scope);
        }
    }
}
