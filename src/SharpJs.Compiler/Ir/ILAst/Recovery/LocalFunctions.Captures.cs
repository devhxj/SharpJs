using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Metadata;
using static SharpJs.Compiler.Ir.MethodStructurer;

namespace SharpJs.Compiler.Ir.ILAst;

internal sealed partial class LocalFunctions
{
    /// <summary>用共享的 JS 词法绑定替代只保存形参和一次初始化的引用的值类型闭包帧。</summary>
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
        var fields = new Dictionary<string, IrParameter>(StringComparer.Ordinal);
        var names = new JsNameScope(moduleReserved);
        foreach (var name in visible[frame.Owner]) names.Reserve(name);
        foreach (var method in members.Append(frame.Owner))
        {
            ReserveEnclosingParameters(method, names);
            foreach (var parameter in method.Parameters) names.Reserve(parameter.Name);
        }
        var plan = new CapturePlan(frame with { Fields = fields }, names, arities, edits);
        if (outer.CapturedLocal != null || outer.Suspension is not (null or StateMachineKind.Async) ||
            !new CaptureUses(plan, outer, outer.Locals[frame.Local]).Check(owner: true) ||
            frame.Fields.Any(item => fields.GetValueOrDefault(item.Key) != item.Value)) return;
        foreach (var member in members)
        {
            var inner = body(member);
            var input = arities.TryGetValue(member, out var length) ? inner.Parameters[length - 1] : null;
            if (inner.Suspension != null || !new CaptureUses(plan, inner, input).Check(owner: false)) return;
        }

        foreach (var edit in edits) edit();
        outer.CapturedLocal = frame.Local;
        outer.CapturedNames = [.. fields.Values.Select(p => p.Name), .. plan.References.Values.Select(r => r.Name)];
        ApplyCaptures(frame, outer);
        foreach (var member in members.Append(frame.Owner))
        {
            var function = body(member);
            var variables = new VariableAnalysis(function);
            variables.Recount();
            // 只读绑定代替字段读取后，未选中的元组分量才可能成为无副作用的表达式。
            if (new ComponentProjection(function).Run()) variables.Recount();
            // 原本需要解引用闭包帧的数组元素，现在可能只读取同一词法作用域中的值。
            if (VectorInitializer.Complete(function, local: false)) variables.Recount();
            // 写回词法绑定已无需为字段接收者保留快照。读取仍有顺序约束，
            // 例如 f(x, Next()) 与 f(Next(), x) 不可交换。
            new ILInlining.Neighbors(function, _ => false).Run();
            variables.Recount();
            function.Temporaries.RemoveAll(v => v.StoreCount + v.LoadCount + v.AddressCount == 0);
            function.Complete(nameof(ProjectCaptures));
        }
    }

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
        internal Dictionary<string, BoundCapture> References { get; } = new(StringComparer.Ordinal);
        internal HashSet<IrParameter> Writes { get; } = [];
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
                var entry = function.Body;
                while (entry is Sequence sequence) entry = sequence.First;
                if (entry is not Operations { Block.Statements: var stores }) return false;
                // 只在入口的直线代码中建立绑定。构造对象和它的属性写入可以留在原处，
                // 首次借出帧或挂起后的写入都不能充当初始化。
                foreach (var store in stores)
                {
                    if (store is not { Variable: null, Value: Instruction
                        { Operation: BoundStoreField { ReceiverIsByRef: true, NeedsClone: false } field,
                          Children: [var target, var value] } write } || !Address(target))
                    {
                        if (Independent(store, allowInitializedReads: true)) continue;
                        break;
                    }
                    if (plan.References.ContainsKey(field.FieldJsName) || frame.Fields.ContainsKey(field.FieldJsName)) break;
                    // 保留构造或调用的精确求值位置。引用可以被修改，但绑定自身不能被重新赋值。
                    // 初始化器内不能观察到尚未完成初始化的帧或调用共享该帧的局部函数。
                    if (value is { ResultType: StackType.Object } and (Instruction { Operation: BoundNewObj or BoundCall or BoundRuntimeCall }
                            or LdLoc { IsAddress: false, Variable.Kind: VariableKind.Local or VariableKind.StackSlot })
                        && field.FieldMarshal is { StoresBoundaryValue: false, Kind: ValueKind.Object or ValueKind.Other } &&
                        Independent(value))
                    {
                        var name = plan.Names.AllocateNumbered(JsIdentifier.Escape(field.FieldJsName));
                        var binding = new BoundCapture(name, StackType.Object, field.FieldMarshal, CaptureAccess.Load)
                            { ReadOnly = true, ConstructedType = ReferenceFacts.ConstructedType(value) };
                        plan.References.Add(field.FieldJsName, binding);
                        removed.Add(store);
                        if (!AdoptInitializer(stores, store, value, binding))
                            edits.Add(() => write.Rewrite(binding with { Access = CaptureAccess.Declare }, [value]));
                        continue;
                    }
                    if (value is not LdLoc { IsAddress: false, Variable: { Kind: VariableKind.Parameter,
                        LoadCount: 1, StoreCount: 0, AddressCount: 0 } } source) break;
                    var parameter = frame.Owner.Parameters[source.Variable.Index];
                    if (!CanCapture(parameter, field.FieldMarshal) || frame.Fields.ContainsValue(parameter) ||
                        frame.Functions.Values.Any(m => m.Parameters.Any(p => p.Name == parameter.Name))) return false;
                    frame.Fields.Add(field.FieldJsName, parameter);
                    Remove(stores, store);
                }
                if (frame.Fields.Count == 0 && plan.References.Count == 0) return false;
            }
            Visit(function.Body, Root);
            return !invalid;
        }

        // 对象初始化器通常先构造临时引用、逐个写入属性，最后才存进帧。若临时引用的所有
        // 读点都在这段直线代码中，可由绑定直接持有对象，保留每一次写入的原始位置和顺序。
        private bool AdoptInitializer(List<StLoc> stores, StLoc store, ILInstruction value, BoundCapture binding)
        {
            if (value is not LdLoc { Variable: { IsSingleDefinition: true, DeclareAtStore: true,
                Definitions: [var definition] } local } || binding.ConstructedType == null) return false;
            int start = stores.IndexOf(definition), end = stores.IndexOf(store);
            if (start < 0 || start >= end) return false;
            List<(ILInstruction Parent, int Index)> reads = [];
            for (int i = start + 1; i < end; i++) Collect(stores[i]);
            if (reads.Count + 1 != local.LoadCount) return false;
            edits.Add(() =>
            {
                foreach (var (parent, index) in reads)
                    parent.Children[index] = new Instruction(binding, StackType.Object, [], parent.Children[index].Origin);
                definition.Variable = null;
                definition.Children[0] = new Instruction(binding with { Access = CaptureAccess.Declare },
                    null, [definition.Value], definition.Origin);
                stores.Remove(store);
            });
            return true;

            void Collect(ILInstruction node)
            {
                for (int i = 0; i < node.Children.Length; i++)
                    if (node.Children[i] is LdLoc load && load.Variable == local) reads.Add((node, i));
                    else Collect(node.Children[i]);
            }
        }

        private bool Independent(ILInstruction node, bool allowInitializedReads = false)
        {
            if (allowInitializedReads &&
                node is Instruction { Operation: BoundLoadField { NeedsClone: false } read, Children: [var target] } &&
                Address(target) && (frame.Fields.ContainsKey(read.FieldJsName) || plan.References.ContainsKey(read.FieldJsName)))
                return true;
            if (node is ExpressionFactoryValue or ContainerValue or Instruction { Operation: BoundSuspend } ||
                node is LdLoc load && load.Variable == input ||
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

        private bool Receiver(ILInstruction node) => Address(node) ||
            node is LdLoc { IsAddress: false } load && aliases.Contains(load.Variable);

        protected override void VisitStores(List<StLoc> stores, Scope scope)
        {
            foreach (var store in stores)
            {
                if (removed.Contains(store)) continue;
                // 对同一个可变字段先读后写时，ILSpy 可将 dup 表示成一次地址快照。
                // 仅借用该地址，普通值副本、合流槽或逃逸的 ref 都不能折叠为共享绑定。
                if (store is { Variable: { Kind: VariableKind.StackSlot, DeclareAtStore: true, IsSingleDefinition: true } alias,
                        Value: LdLoc { IsAddress: true } address } && address.Variable == input)
                {
                    aliases.Add(alias);
                    Remove(stores, store);
                    continue;
                }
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
                // ldloc 直接接 ldfld 时读到的就是该点快照。写入仍需证明接收者是地址，
                // 不能把针对副本的修改传播到原帧。
                if (call.Children.Length > 0 && (Receiver(call.Children[0]) ||
                    call.Operation is BoundLoadField { ReceiverIsValueType: true, ReceiverIsByRef: false } &&
                    call.Children[0] is LdLoc loadFrame && loadFrame.Variable == input))
                {
                    switch (call.Operation)
                    {
                        case BoundLoadField { NeedsClone: false, Type: StackType.Object } read when
                            plan.References.TryGetValue(read.FieldJsName, out var referenceValue):
                            edits.Add(() => call.Rewrite(referenceValue, []));
                            return;
                        case BoundLoadField { NeedsClone: false } read when
                            frame.Fields.TryGetValue(read.FieldJsName, out var field) && field.StackType == read.Type:
                            // 递归和兄弟函数都可能写回同一形参。全部读写检查完成后才能标记只读。
                            edits.Add(() => call.Rewrite(new BoundCapture(field, CaptureAccess.Load)
                                { ReadOnly = !plan.Writes.Contains(field) }, []));
                            return;
                        case BoundStoreField { NeedsClone: false } write when
                            frame.Fields.TryGetValue(write.FieldJsName, out var field) && write.FieldMarshal.Kind == field.Marshal.Kind:
                            plan.Writes.Add(field);
                            Read(call.Children[1], scope);
                            edits.Add(() => call.Rewrite(new BoundCapture(field, CaptureAccess.Store), [call.Children[1]]));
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
