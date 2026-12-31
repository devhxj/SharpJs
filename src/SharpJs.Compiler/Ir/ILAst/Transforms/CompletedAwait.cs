namespace SharpJs.Compiler.Ir.ILAst;

/// <summary>移除同一表达式中创建并立即等待的成功任务。可观察的任务、失败、取消和一次性源保留完整协议。</summary>
internal static class CompletedAwait
{
    internal static bool Run(StructuredMethodIr function)
    {
        bool changed = false;
        foreach (var block in function.Blocks)
        {
            var stores = block.Statements;
            for (int i = 0; i + 1 < stores.Count; i++)
            {
                if (AwaitPattern.Match(stores[i], stores[i + 1], function.ManagedAsync) is not { } pattern ||
                    pattern.Input is not Instruction factory) continue;
                ILInstruction? option = null;
                if (factory.Children is [Instruction source, var capture] &&
                    AwaitPattern.Operation(factory) is RuntimeOp.TaskConfigureAwait or RuntimeOp.ValueTaskConfigureAwait)
                {
                    factory = source;
                    option = capture;
                }

                ILInstruction next = i + 2 < stores.Count ? stores[i + 2] : block.Exit;
                if (AwaitPattern.Operation(factory) == RuntimeOp.TaskCompleted && factory.Children.Length == 0 &&
                    next is StLoc { Variable: null, Value.ResultType: null } discarded && pattern.IsResult(discarded.Value))
                {
                    stores.RemoveRange(i, 3);
                    // 删除三步后，下一次等待可能紧接在同一位置。
                    i--;
                }
                else if (AwaitPattern.Operation(factory) == RuntimeOp.TaskFromResult &&
                    factory.Children is [{ ResultType: { } type } value] &&
                    Result(next, pattern) is { } read && read.Parent.Children[read.Index].ResultType == type)
                {
                    // 工厂参数先求值，再计算捕获选项。保留独立快照，只有普通内联能证明可重排时
                    // 才能把它移至 GetResult 的位置，例如 ConfigureAwait(Modify(ref x)) 仍须返回原 x。
                    var snapshot = new ILVariable(VariableKind.StackSlot, type) { SnapshotReason = "completed await result" };
                    function.Temporaries.Add(snapshot);
                    stores[i] = new StLoc(snapshot, value, factory.Origin);
                    read.Parent.Children[read.Index] = new LdLoc(snapshot, read.Parent.Children[read.Index].Origin);
                    stores.RemoveAt(i + 1);
                }
                else continue;

                if (option != null && !SemanticHelper.IsPure(option.Flags))
                    stores.Insert(++i, new StLoc(null, option, option.Origin));
                function.Rewrites++;
                changed = true;
            }
        }
        return changed;
    }

    private static (ILInstruction Parent, int Index)? Result(ILInstruction parent, AwaitPattern pattern)
    {
        if (parent is ContainerValue or ExpressionFactoryValue) return null;
        for (int i = 0; i < parent.Children.Length; i++)
        {
            var child = parent.Children[i];
            if (pattern.IsResult(child)) return (parent, i);
            if (Result(child, pattern) is { } nested) return nested;
        }
        return null;
    }
}
