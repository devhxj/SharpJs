namespace SharpJs.Compiler.Ir.ILAst;

/// <summary>在封闭调用组内借用标量向量。显式形参和只读词法捕获共用同一套来源、逃逸和长度证明。</summary>
/// <remarks>只把证明交给已观察的接收者节点。返回、传参、装箱或未核实的别名多出一次读取，
/// 整组便不能再假设缓冲区仍在或长度不变。捕获按绑定实例区分，嵌套函数可以有同名变量。</remarks>
internal class VectorBorrowing(StructuredMethodIr function) : LexicalFlowVisitor
{
    private sealed class Uses
    {
        internal readonly List<ILInstruction> Receivers = [];
        internal int Reads;
        internal bool Address;

        // 借出元素位置仍由取址指令检查范围，但原生整数对内存的解释需要登记字节格式。
        internal bool Local(int reads, IrArrayLayout layout) =>
            Receivers.Count == reads && !(Address && layout.Storage.RequiresByteConversion);
    }

    private readonly Dictionary<ILVariable, Uses> locals = [];
    private readonly Dictionary<BoundCapture, Uses> captures = new(ReferenceEqualityComparer.Instance);
    private LocalArrayAccess? arrays;
    internal StructuredMethodIr Function => function;
    internal void Scan() => Visit(function.Body, Root);

    protected override void Read(ILInstruction instruction, Scope scope)
    {
        if (instruction is ContainerValue region) Visit(region.Body, scope);
        foreach (var child in instruction.Children) Read(child, scope);
        if (instruction is Instruction { Operation: BoundCapture
            { Access: CaptureAccess.Load, ReadOnly: true, StackType: StackType.Object } capture })
        {
            if (!captures.TryGetValue(capture, out var uses)) captures.Add(capture, uses = new());
            uses.Reads++;
        }
        bool address = instruction is Instruction { Operation: BoundArrayElemRef { CloneStruct: false } };
        if (!address && !LocalArrayAccess.ElementAccess(instruction)) return;
        var receiver = instruction.Children[0];
        Uses input;
        if (receiver is LdLoc { IsAddress: false } load)
        {
            if (!locals.TryGetValue(load.Variable, out input!)) locals.Add(load.Variable, input = new());
        }
        else if (receiver is not Instruction { Operation: BoundCapture binding } ||
            !captures.TryGetValue(binding, out input!)) return;
        input.Receivers.Add(receiver);
        input.Address |= address;
    }

    internal (IrArrayLayout Layout, int Minimum)? Source(ILInstruction value)
    {
        Uses? local = null;
        if (value is LdLoc { IsAddress: false, Variable: { IsSingleDefinition: true, DeclareAtStore: true,
                Definitions: [var definition] } slot })
        {
            local = locals.GetValueOrDefault(slot);
            if (slot.LoadCount != (local?.Receivers.Count ?? 0) + 1) return null;
            value = definition.Value;
        }
        else if (LocalArrayAccess.EmptyLayout(value) is { } empty) return (empty, 0);
        if (value is not Instruction { Operation: BoundNewArray { Rank: 1, Layout.HasScalarElements: true } array } allocation ||
            local is { Address: true } && array.Layout.Storage.RequiresByteConversion) return null;
        return (array.Layout, array.InitializerCount > 0 ? array.InitializerCount :
            Math.Max(0, Int32Range.Of(allocation.Children[0])?.Min ?? 0));
    }

    internal bool Borrow(ILVariable input, IrArrayLayout layout, int minimum)
    {
        if (!locals.TryGetValue(input, out var uses)) return input.LoadCount == 0;
        if (!uses.Local(input.LoadCount, layout)) return false;
        (arrays ??= new(function)).Inputs(uses.Receivers, layout, minimum);
        return true;
    }

    internal void Borrow(Instruction call, int index, IrArrayLayout layout)
    {
        // Empty 的缓存身份只有在所有使用点都不可能观察引用时才可消去。
        if (call.Children[index] is Instruction { Operation.RuntimeOperation: RuntimeOp.EmptyArray } empty)
        {
            var zero = new Instruction(new BoundLoadConst(StackType.Int32, 0), StackType.Int32, [], empty.Origin);
            empty.Rewrite(new BoundNewArray(1, layout), [zero]);
        }
        (arrays ??= new(function)).Borrow(call, 1, index);
    }

    internal void Apply()
    {
        if (arrays == null) return;
        arrays.Run();
        function.Temporaries.RemoveAll(v => v.LoadCount + v.StoreCount == 0);
        // 跨函数证明可能让此前不能展开的取址变成局部读写，新快照仍走统一命名。
        if (function.Temporaries.Any(v => v.Name == null)) AssignVariableNames.Run(function);
        function.Complete(nameof(VectorBorrowing));
    }

    /// <summary>每个捕获只有一次初始化。必须先验证全部兄弟及递归函数，再允许任意一个访问点省略检查。</summary>
    internal static void ProjectCaptures(StructuredMethodIr owner, IEnumerable<StructuredMethodIr> children,
        List<(BoundCapture Read, Instruction Declaration)> bindings)
    {
        var outer = new VectorBorrowing(owner);
        var group = children.Select(method => new VectorBorrowing(method)).Append(outer).ToArray();
        foreach (var body in group) body.Scan();
        foreach (var (read, declaration) in bindings)
        {
            if (outer.Source(declaration.Children[0]) is not { } source ||
                group.Any(body => body.captures.TryGetValue(read, out var uses) &&
                    !uses.Local(uses.Reads, source.Layout))) continue;
            outer.Borrow(declaration, 0, source.Layout);
            foreach (var body in group)
                if (body.captures.TryGetValue(read, out var uses))
                    (body.arrays ??= new(body.Function)).Inputs(uses.Receivers, source.Layout, source.Minimum);
        }
        foreach (var body in group) body.Apply();
    }
}
