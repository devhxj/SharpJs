using SharpJs.Compiler.Ir.ILAst;

namespace SharpJs.Compiler.Ir;

internal static partial class MethodStructurer
{
    /// <summary>在访问器生成的词法区域内优化存储、表达式和声明位置。</summary>
    /// <remarks>改变读写位置的阶段必须重算使用次数，否则后续内联可能重复执行副作用或遗漏复制。</remarks>
    internal static void FinishTranslation(StructuredMethodIr function)
    {
        var variables = new VariableAnalysis(function);
        variables.Recount();
        if (CopyPropagation.CollapseLocalAddresses(function)) variables.Recount();
        bool changedStores = false;
        foreach (var block in function.Blocks)
        {
            for (var i = 0; i < block.Statements.Count; i++)
            {
                var store = block.Statements[i];
                if (function.Bindings?.HasConcatenation == true) FoldStrings(function, store);
                if (DirectStore(function, store) is not { } direct) continue;
                block.Statements[i] = direct;
                changedStores = true;
                function.Revisited++;
                function.Rewrites++;
            }
            if (function.Bindings?.HasConcatenation == true) FoldStrings(function, block.Exit);
            ChainAssignments(function, block);
        }
        // Chained assignments keep both stores and update their consumed
        // temporary directly. Only a rewritten address changes use counts.
        if (changedStores) variables.Recount();
        bool removedStores = false;
        // An indirect store rewritten to a local can overwrite a now-dead
        // initializer. A throwing RHS or a surviving address blocks removal.
        foreach (var block in function.Blocks)
        {
            var stores = block.Statements;
            for (int i = stores.Count - 2; i >= 0; i--)
            {
                if (stores[i].Variable is not { Kind: VariableKind.Local, AddressCount: 0 } local ||
                    stores[i + 1].Variable != local || stores[i + 1].Reads(local) ||
                    !SemanticHelper.IsPure(stores[i].Value.Flags) ||
                    !function.Method.ExceptionRegions.IsEmpty) continue;
                stores.RemoveAt(i);
                removedStores = true;
                function.Rewrites++;
            }
        }
        if (removedStores) variables.Recount();
        if (CopyPropagation.Run(function)) variables.Recount();
        CopyPropagation.CoalesceInitializers(function);
        ILInlining.Run(function);
        variables.Recount();
        function.Complete("StorageAndEvaluationOrder");
        var body = LoopRecovery.Run(function, function.Body!);
        function.Body = RecoverExpressions(function, body);
        variables.Recount();
        function.Body = StatementTransform.Run(function, function.Body);
        if (function.Method.ReturnMarshal.Kind == Emit.ValueKind.Void) function.Body = ReturnTransform.RemoveRedundantReturn(function.Body);
        function.Complete("TargetExpressions");
        variables.Recount();
        function.Merges.RemoveAll(v => v.StoreCount + v.LoadCount == 0);
        function.Temporaries.RemoveAll(v => v.StoreCount + v.LoadCount == 0);
        foreach (var temporary in function.Temporaries)
            if (!temporary.IsIterationVariable)
                function.Decisions.Add("snapshot: " + (temporary.LoadCount > 1 ? "multiple reads" : temporary.SnapshotReason));
        new DeclareVariables(function).Run(function.Body);
        new CopyFacts(function).Run();
        new LocalArrayAccess(function).Run();
        function.Complete("PlaceDeclarations");
        AssignVariableNames.Run(function);
        function.Complete(nameof(AssignVariableNames));
    }
}
