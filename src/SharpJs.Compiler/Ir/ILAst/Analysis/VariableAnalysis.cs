namespace SharpJs.Compiler.Ir.ILAst;

/// <summary>按变量对象重建活跃定义、读取和取址计数，同一元数据槽的不同生存期分别统计。</summary>
/// <remarks>结构变换会使原块出口失效。每次重算只访问当前词法树，不能累加旧的定义列表。</remarks>
internal sealed class VariableAnalysis(StructuredMethodIr function) : LexicalFlowVisitor
{
    private bool insideContainer;

    internal void Recount()
    {
        function.Cancellation.ThrowIfCancellationRequested();
        foreach (var variable in function.Parameters) Clear(variable);
        foreach (var variable in function.Locals) Clear(variable);
        foreach (var variable in function.Merges) Clear(variable);
        foreach (var variable in function.Temporaries) Clear(variable);
        Visit(function.Body, Root);

        static void Clear(ILVariable variable)
        {
            variable.LoadCount = variable.StoreCount = variable.AddressCount = variable.FieldAddressCount = 0;
            variable.Definitions?.Clear();
        }
    }

    // for-of 每轮隐式写入一次，没有可供内联的 StLoc。
    protected override void DefineIterationVariable(ILVariable item) => item.StoreCount++;

    protected override void Read(ILInstruction instruction, Scope scope)
    {
        switch (instruction)
        {
            case ContainerValue region:
                // 区域中的取址仍影响外层存储，但不能用跨词法边界的字段访问证明副本可合并。
                var previous = insideContainer;
                insideContainer = true;
                Visit(region.Body, scope);
                insideContainer = previous;
                return;
            case LdLoc load:
                load.Variable.LoadCount++;
                if (load.IsAddress) load.Variable.AddressCount++;
                return;
            case StLoc { Variable: { } variable } store:
                variable.StoreCount++;
                (variable.Definitions ??= []).Add(store);
                break;
            case Instruction { Operation: BoundMakeRef { Target: IrLocalReferenceTarget target } }:
                function.Locals[target.Index].AddressCount++;
                break;
            case Instruction { Operation: BoundMakeRef { Target: IrNamedReferenceTarget named } }:
                foreach (var parameter in function.Parameters)
                    if (parameter.Name == named.Name) parameter.AddressCount++;
                break;
            case Instruction { Operation: BoundLoadField or BoundStoreField, Children: [var receiver, ..] }
                when !insideContainer:
                // 只计直接接收者。写入字段的值也可能是地址，不能把它当作受限的字段访问。
                if (receiver is LdLoc { IsAddress: true } address)
                    address.Variable.FieldAddressCount++;
                else if (receiver is Instruction { Operation: BoundMakeRef { Target: IrLocalReferenceTarget local } })
                    function.Locals[local.Index].FieldAddressCount++;
                break;
        }
        foreach (var child in instruction.Children) Read(child, scope);
    }
}
