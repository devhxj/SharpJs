namespace SharpJs.Compiler.Ir.ILAst;

/// <summary>按变量对象重建活跃定义、读取和取址计数，同一元数据槽的不同生存期分别统计。</summary>
/// <remarks>结构变换会使原块出口失效。每次重算只访问当前词法树，不能累加旧的定义列表。</remarks>
internal sealed class VariableAnalysis(StructuredMethodIr function) : LexicalFlowVisitor
{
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
            variable.LoadCount = variable.StoreCount = variable.AddressCount = variable.ArrayReadCount = 0;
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
                Visit(region.Body, scope);
                return;
            case LdLoc load:
                load.Variable.LoadCount++;
                if (load.IsAddress) load.Variable.AddressCount++;
                return;
            case Instruction { Operation: BoundLoadElem or BoundArrayLength,
                Children: [LdLoc { IsAddress: false } receiver, ..] }:
                receiver.Variable.ArrayReadCount++;
                break;
            case StLoc { Variable: { } variable } store:
                variable.StoreCount++;
                (variable.Definitions ??= []).Add(store);
                break;
            case Instruction { Operation: BoundMakeRef { Target: IrLocalReferenceTarget target } }:
                function.Locals[target.Index].AddressCount++;
                break;
            case Instruction { Operation: BoundMakeRef { Target: IrParameterReferenceTarget parameter } }:
                function.Parameters[parameter.Index].AddressCount++;
                break;
        }
        foreach (var child in instruction.Children) Read(child, scope);
    }
}
