using System.Reflection.Metadata;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Ir.ILAst;

/// <summary>汇总同一闭合类的全部构造点和实例方法，判断是否会观察到运行时类型登记。</summary>
/// <remarks>发射规划只登记没有继承或动态构造入口的本地类。任何存活的逃逸点都使全部实例保留登记。
/// 恢复后的入口与原 MoveNext 可能同时在计划中，后者的字段写入只在其所属类仍存活时可观察。</remarks>
internal sealed class InstanceUsage
{
    private readonly Dictionary<IrMethod, string> owners = new(ReferenceEqualityComparer.Instance);
    private readonly HashSet<string> candidates = new(StringComparer.Ordinal);
    private readonly HashSet<string> constructed = new(StringComparer.Ordinal);
    private readonly Dictionary<IrMethod, string> resumes = new(ReferenceEqualityComparer.Instance);
    private readonly Dictionary<string, HashSet<string>> observers = new(StringComparer.Ordinal);
    private readonly Dictionary<(LoadedAssembly, MethodDefinitionHandle), StaticUse> calls = [];

    internal void TrackResume(IrMethod method, string key) => resumes.Add(method, key);

    internal void Track(string key, IEnumerable<IrMethod> methods)
    {
        candidates.Add(key);
        foreach (var method in methods) owners.Add(method, key);
    }

    /// <summary>沿本地类自己的静态方法追踪实例。传参和返回本身不观察类型，
    /// 但调用两端必须使用同一闭合声明，所有调用点都要出现在最终方法体中。</summary>
    internal void TrackStatic(IrMethod method, StructuredMethodIr function, HashSet<IrInternalStaticCallTarget> sites)
    {
        if (!owners.TryGetValue(method, out var key) || method is not { Assembly: { } image, Context: { } set,
            Instantiation.IsEmpty: true, GenericParameterCount: 0, StateMachine: null, AsyncResult: null } ||
            function.Body == null || function.Parameters.Length != method.Parameters.Length) return;
        var output = TypePlan.ClosedTypeKey(set, image, method.ReturnType) == key ? FlowSequence.Returned(function.Body) : null;
        var inputs = new Dictionary<int, ILVariable>();
        foreach (var parameter in method.Parameters)
            if (parameter is { StackType: StackType.Object, IsByRef: false } &&
                function.Parameters[parameter.Index] is { StableObject: true, WrittenByCapture: false } slot &&
                TypePlan.ClosedTypeKey(set, image, parameter.Type) == key)
                inputs.Add(parameter.Index, slot);
        if (inputs.Count != 0 || output != null)
            calls.Add((image, method.MethodHandle), new(key, inputs, output, sites));
    }

    internal void Observe(IrMethod method, StructuredMethodIr function)
    {
        // 即使所有类都需要登记，也必须核对静态方法的其余实参。一次内联可以产生同一站点的多份调用。
        if (candidates.Count == 0 && calls.Count == 0) return;
        var owner = method.IsInstance ? owners.GetValueOrDefault(method) : null;
        if (owner != null && function.Parameters[0] is not { AddressCount: 0, StoreCount: 0 })
            candidates.Remove(owner);
        var signature = method.Assembly == null || method.IsInstance || !method.Instantiation.IsEmpty
            ? null : calls.GetValueOrDefault((method.Assembly, method.MethodHandle));
        new Visitor(this, owner, resumes.GetValueOrDefault(method), signature).Run(function);
    }

    internal void Complete(DirectCallFacts facts)
    {
        foreach (var method in calls.Values)
        {
            // 一处未经检查的调用就能把结果交给未知代码，也可能传入 null。
            if (method.Remaining.Count != 0)
            {
                if (method.Output != null) candidates.Remove(method.Key);
                continue;
            }
            foreach (var (index, slot) in method.Inputs)
                facts.ObserveReferences(slot, index, method.Arguments);
        }
    }

    internal bool LocalOnly(string key) => candidates.Contains(key) && constructed.Contains(key) && !observers.ContainsKey(key);

    /// <summary>返回只有哪些声明全部被裁剪后才可消去登记。普通逃逸或未观察到分配时一律保留。</summary>
    internal IReadOnlySet<string>? ConditionalObservers(string key) =>
        candidates.Contains(key) && constructed.Contains(key) ? observers.GetValueOrDefault(key) : null;

    private void Escape(string key, string? source)
    {
        if (source == null) candidates.Remove(key);
        else
        {
            if (!observers.TryGetValue(key, out var types)) observers.Add(key, types = new(StringComparer.Ordinal));
            types.Add(source);
        }
    }

    private sealed class StaticUse(string key, Dictionary<int, ILVariable> inputs, ILInstruction? output,
        HashSet<IrInternalStaticCallTarget> sites)
    {
        public readonly string Key = key;
        public readonly Dictionary<int, ILVariable> Inputs = inputs;
        public readonly ILInstruction? Output = output;
        public readonly HashSet<IrInternalStaticCallTarget> Remaining = new(sites, ReferenceEqualityComparer.Instance);
        public readonly List<ILInstruction[]> Arguments = [];
    }

    private StaticUse? Target(ILInstruction? value) => calls.Count != 0 && value is Instruction
        { Operation: BoundCall { DispatchSlot: null, SpreadLast: false, CloneReturn: false,
            Target: IrInternalStaticCallTarget { Instance.IsEmpty: true, Web: null } target } } &&
        calls.TryGetValue((target.Assembly, target.Handle), out var method) && method.Key == target.TypeKey ? method : null;

    private void ObserveCall(ILInstruction node, IrInternalStaticCallTarget target)
    {
        if (Target(node) is not { } method) return;
        method.Remaining.Remove(target);
        if (method.Inputs.Count != 0) method.Arguments.Add(node.Children);
    }

    private sealed class Visitor(InstanceUsage usage, string? owner, string? resume, StaticUse? signature) : LexicalFlowVisitor
    {
        internal void Run(StructuredMethodIr function) => Visit(function.Body, Root);

        protected override void Read(ILInstruction instruction, Scope scope) => Inspect(instruction, null, -1, scope);

        private void Inspect(ILInstruction node, ILInstruction? parent, int index, Scope scope)
        {
            if (node is ContainerValue region) Visit(region.Body, scope);
            if (node is Instruction { Operation: BoundCall { Target: IrInternalStaticCallTarget target } })
                usage.ObserveCall(node, target);
            bool self = owner != null && node is LdLoc { Variable: { Kind: VariableKind.Parameter, Index: 0 } };
            var key = self ? owner : InstanceType(node);
            if (key != null && usage.candidates.Contains(key))
            {
                if (node is Instruction { Operation: BoundNewObj }) usage.constructed.Add(key);
                // 单一定义的引用可逐次回溯到 newobj。对 this 的别名、字段存储、委托捕获、
                // 按址传参及任何无法证明接收者身份的操作都保留运行时布局。
                bool local = !self && (parent is StLoc { Variable: { IsSingleDefinition: true, DeclareAtStore: true,
                    StackType: StackType.Object, Kind: VariableKind.Local or VariableKind.StackSlot } } ||
                    parent is Instruction { Operation: BoundCapture { Access: CaptureAccess.Declare } binding } &&
                    binding.ConstructedType == key);
                if (!local && !(index == 0 && parent is Instruction access && IsReceiver(access.Operation, key)) &&
                    !(signature?.Output == node && signature.Key == key) &&
                    !(usage.Target(parent) is { } callee && callee.Key == key && callee.Inputs.ContainsKey(index)))
                    usage.Escape(key, resume);
            }
            for (int i = 0; i < node.Children.Length; i++)
                Inspect(node.Children[i], node, i, scope);
        }

        private string? InstanceType(ILInstruction node)
        {
            if (usage.calls.Count == 0) return ReferenceFacts.ConstructedType(node);
            var source = ReferenceFacts.Source(node);
            if (source is LdLoc { Variable: { Kind: VariableKind.Parameter } slot } &&
                signature?.Inputs.GetValueOrDefault(slot.Index) == slot) return signature.Key;
            if (usage.Target(source) is { Output: not null } call) return call.Key;
            return source == null ? null : ReferenceFacts.ConstructedType(source);
        }

        private static bool IsReceiver(BoundOperation operation, string key) => operation switch
        {
            BoundLoadField { ReceiverIsByRef: false } or BoundStoreField { ReceiverIsByRef: false } => true,
            BoundCall { DispatchSlot: null, Target: IrInstanceCallTarget
                { HasManagedOwner: true, NativeReceiver: false, ReceiverIsByRef: false } target } =>
                target.DeclaringTypeKey == key,
            _ => false
        };
    }
}
