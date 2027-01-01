namespace SharpJs.Compiler.Ir.ILAst;

/// <summary>将方法最外层依次重绑定的槽分成由各自定义支配的独立生存期。</summary>
/// <remarks>先读右值再登记写入，因而重新切片时仍读旧窗口。嵌套区域可以读，不能写。
/// 条件写入、循环回边、取址与捕获都可能合并多个版本，必须保留原存储。</remarks>
internal sealed class LocalVersions(StructuredMethodIr function) : LexicalFlowVisitor
{
    private sealed class Lifetime
    {
        public readonly List<StLoc> Stores = [];
        public readonly List<(LdLoc Load, int Version)> Reads = [];
    }

    private readonly Dictionary<ILVariable, Lifetime> candidates = [];

    /// <summary>每段 foreach 在进入自身的 try 之前打开游标，finally 仍读取同一版本。
    /// 只接受最外层的顺序重绑定。嵌套写入、跨处理器搜索和真实取址不能按词法次序拆开。</summary>
    internal bool SplitCursors()
    {
        foreach (var local in function.Locals)
            if (local is { DeclareAtStore: true, StoreCount: > 1, AddressCount: 0, WrittenByCapture: false,
                    StoresOnlyCursors: true } && local.Index != function.CapturedLocal)
                candidates[local] = new();
        return Split();
    }

    internal bool Run()
    {
        if (function.Suspension != null || !function.Method.ExceptionRegions.IsEmpty) return false;
        foreach (var parameter in function.Parameters)
            if (parameter is { StackType: StackType.Int32 or StackType.Int64 or StackType.Float64,
                    StoreCount: > 0, AddressCount: 0 } && !function.Method.Parameters[parameter.Index].IsByRef)
                candidates[parameter] = new();
        foreach (var local in function.Locals)
            if (local is { DeclareAtStore: true, StackType: StackType.Object, StoreCount: > 1,
                AddressCount: 0, IsIterationVariable: false, LoopScoped: false, LambdaScoped: false } &&
                local.Index != function.CapturedLocal)
                candidates[local] = new();
        return Split();
    }

    private bool Split()
    {
        if (candidates.Count == 0) return false;
        Visit(function.Body, Root);
        bool changed = false;
        foreach (var (variable, lifetime) in candidates)
        {
            if (lifetime.Stores.Count != variable.StoreCount || lifetime.Reads.Count != variable.LoadCount) continue;
            // 参数入口本身就有初始版本。后续写入只改变这次调用中的局部值。
            for (int i = variable.Kind == VariableKind.Parameter ? 0 : 1; i < lifetime.Stores.Count; i++)
            {
                var next = new ILVariable(VariableKind.StackSlot, variable.StackType)
                    { DeclareAtStore = true, SnapshotReason = "successive assignments" };
                function.Temporaries.Add(next);
                lifetime.Stores[i].Variable = next;
                function.Rewrites++;
                changed = true;
            }
            foreach (var (load, index) in lifetime.Reads)
                if (index >= 0) load.Variable = lifetime.Stores[index].Variable!;
        }
        return changed;
    }

    protected override Scope Child(Scope parent) => new(parent);

    protected override void Visit(MethodStructurer.Flow? flow, Scope scope)
    {
        if (flow is MethodStructurer.Protected { Register: true } or MethodStructurer.Protected { Search: true }) return;
        base.Visit(flow, scope);
    }

    protected override void VisitStores(List<StLoc> stores, Scope scope)
    {
        foreach (var store in stores)
        {
            Read(store.Value, scope);
            if (scope == Root && store.Variable is { } local && candidates.TryGetValue(local, out var lifetime))
                lifetime.Stores.Add(store);
        }
    }

    protected override void Read(ILInstruction instruction, Scope scope)
    {
        if (instruction is ContainerValue or ExpressionFactoryValue) return;
        if (instruction is LdLoc load && candidates.TryGetValue(load.Variable, out var lifetime) &&
            (lifetime.Stores.Count != 0 || load.Variable.Kind == VariableKind.Parameter))
            lifetime.Reads.Add((load, lifetime.Stores.Count - 1));
        foreach (var child in instruction.Children) Read(child, scope);
    }
}
