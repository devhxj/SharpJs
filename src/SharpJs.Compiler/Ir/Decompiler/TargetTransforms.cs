using SharpJs.Compiler.Ir.ILAst;

namespace SharpJs.Compiler.Ir;

internal static partial class MethodStructurer
{
    // Operate only on lexical regions produced by the ILSpy visitors. No
    // successor graph or stack reconstruction is needed on this path.
    internal static void FinishTranslation(StructuredMethodIr function)
    {
        Recount(function);
        bool changedStores = false;
        foreach (var block in function.Blocks)
        {
            for (var i = 0; i < block.Statements.Count; i++)
            {
                var store = block.Statements[i];
                if (function.Bindings?.Concatenation != null) FoldStrings(function, store);
                if (DirectStore(function, store) is not { } direct) continue;
                block.Statements[i] = direct;
                changedStores = true;
                function.Revisited++;
                function.Rewrites++;
            }
            if (function.Bindings?.Concatenation != null) FoldStrings(function, block.Exit);
            ChainAssignments(function, block);
        }
        // Chained assignments keep both stores and update their consumed
        // temporary directly. Only a rewritten address changes use counts.
        if (changedStores) Recount(function);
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
        if (removedStores) Recount(function);
        CopyPropagation.Run(function);
        CopyPropagation.CoalesceInitializers(function);
        ILInlining.Run(function);
        Recount(function);
        function.Complete("StorageAndEvaluationOrder");
        var body = HighLevelLoops(function, function.Body!);
        function.Body = RecoverExpressions(function, body);
        Recount(function);
        function.Body = SimplifyStatements(function, function.Body);
        if (function.Method.ReturnType.Display == "void") function.Body = RemoveRedundantReturn(function.Body);
        function.Complete("TargetExpressions");
        Recount(function);
        ConsolidateCopies(function);
        function.Merges.RemoveAll(v => v.StoreCount + v.LoadCount == 0);
        function.Temporaries.RemoveAll(v => v.StoreCount + v.LoadCount == 0);
        foreach (var temporary in function.Temporaries)
            if (!temporary.IsIterationVariable)
                function.Decisions.Add("snapshot: " + (temporary.LoadCount > 1 ? "multiple reads" : temporary.SnapshotReason));
        PlaceDeclarations(function, function.Body);
        function.Complete(nameof(PlaceDeclarations));
        AssignVariableNames.Run(function);
        function.Complete(nameof(AssignVariableNames));
    }

    // SwitchDetection can leave a small unsigned range guard in front of
    // a returned switch expression. Merge only disjoint i4 keys on one
    // immutable read. Wider intervals remain one comparison.
    private static Selection? MergeGuard(Transfer test, Flow yes, Flow no)
    {
        if ((yes as Selection ?? no as Selection) is not { IsString: false, IsWide: false, Selector: LdLoc selector } sw ||
            selector.Variable.AddressCount != 0 ||
            !MatchComparison(test, selector.Variable, out var kind, out int constant, out int offset)) return null;
        var hit = new List<Interval>();
        var miss = new List<Interval>();
        Partition([new(int.MinValue, (long)int.MaxValue + 1)], kind, constant, offset, hit, miss);
        var ranges = yes == sw ? miss : hit;
        if (ranges.Sum(r => r.End - r.Start) is 0 or > 6) return null;
        var keys = ranges.SelectMany(r => Enumerable.Range((int)r.Start, (int)(r.End - r.Start)))
            .Select(k => (int?)k).ToArray();
        if (sw.Arms.Any(a => a.Labels.Intersect(keys).Any())) return null;
        return sw with { Arms = [new SwitchArm(keys, yes == sw ? no : yes, false), .. sw.Arms] };
    }
}
