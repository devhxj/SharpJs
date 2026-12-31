namespace SharpJs.Compiler.Ir.ILAst;

/// <summary>汇总同一闭合类的全部构造点和实例方法，判断是否会观察到运行时类型登记。</summary>
/// <remarks>发射规划只登记没有继承或动态构造入口的本地类。最终 ILAst 的任何一处逃逸都使
/// 该类的全部实例保留登记。即使调用方只读取标量，构造器和实例方法本身也可能泄露 this。</remarks>
internal sealed class InstanceUsage
{
    private readonly Dictionary<IrMethod, string> owners = new(ReferenceEqualityComparer.Instance);
    private readonly HashSet<string> candidates = new(StringComparer.Ordinal);
    private readonly HashSet<string> constructed = new(StringComparer.Ordinal);

    internal void Track(string key, IEnumerable<IrMethod> methods)
    {
        candidates.Add(key);
        foreach (var method in methods)
            if (method.IsInstance) owners.Add(method, key);
    }

    internal void Observe(IrMethod method, StructuredMethodIr function)
    {
        if (candidates.Count == 0) return;
        var owner = owners.GetValueOrDefault(method);
        if (owner != null && function.Parameters[0] is not { AddressCount: 0, StoreCount: 0 })
            candidates.Remove(owner);
        new Visitor(this, owner).Run(function);
    }

    internal bool LocalOnly(string key) => candidates.Contains(key) && constructed.Contains(key);

    private sealed class Visitor(InstanceUsage usage, string? owner) : LexicalFlowVisitor
    {
        internal void Run(StructuredMethodIr function) => Visit(function.Body, Root);

        protected override void Read(ILInstruction instruction, Scope scope) => Inspect(instruction, null, -1, scope);

        private void Inspect(ILInstruction node, ILInstruction? parent, int index, Scope scope)
        {
            if (node is ContainerValue region) Visit(region.Body, scope);
            bool self = node is LdLoc { Variable: { Kind: VariableKind.Parameter, Index: 0 } };
            var key = self ? owner : ReferenceFacts.ConstructedType(node);
            if (key != null && usage.candidates.Contains(key))
            {
                if (node is Instruction { Operation: BoundNewObj }) usage.constructed.Add(key);
                // 单一定义的引用可逐次回溯到 newobj。对 this 的别名、字段存储、委托捕获、
                // 按址传参及任何无法证明接收者身份的操作都保留运行时布局。
                bool local = !self && (parent is StLoc { Variable: { IsSingleDefinition: true, DeclareAtStore: true,
                    StackType: StackType.Object, Kind: VariableKind.Local or VariableKind.StackSlot } } ||
                    parent is Instruction { Operation: BoundCapture { Access: CaptureAccess.Declare } binding } &&
                    binding.ConstructedType == key);
                if (!local && !(index == 0 && parent is Instruction access && IsReceiver(access.Operation, key)))
                    usage.candidates.Remove(key);
            }
            for (int i = 0; i < node.Children.Length; i++)
                Inspect(node.Children[i], node, i, scope);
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
