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
        var copies = new CopyFacts(function);
        if (copies.BorrowLocalValues()) variables.Recount();
        if (TerminalValues.Run(function)) variables.Recount();
        if (CopyPropagation.Run(function)) variables.Recount();
        if (OverwrittenStores.Run(function)) variables.Recount();
        CopyPropagation.CoalesceInitializers(function);
        ILInlining.Run(function);
        variables.Recount();
        // 先由普通内联证明临时 ValueTask 及 ConfigureAwait 接收者没有别名或额外读点。
        if (function.Suspension != null && CompletedAwait.Run(function))
        {
            variables.Recount();
            ILInlining.Run(function);
            variables.Recount();
        }
        if (CopyPropagation.ReuseDestinations(function)) variables.Recount();
        bool propagated = new Int32Folding(function).Run();
        variables.Recount();
        if (VectorInitializer.Run(function) || propagated)
        {
            // 初始化写入不再需要独立的数组变量。按新的读点数复用内联器，保留实参求值顺序。
            variables.Recount();
            ILInlining.Run(function);
            variables.Recount();
        }
        function.Complete("StorageAndEvaluationOrder");
        var body = LoopRecovery.Run(function, function.Body!);
        function.Body = RecoverExpressions(function, body);
        variables.Recount();
        function.Body = StatementTransform.Run(function, function.Body);
        if (function.Method.ReturnMarshal.Kind == Emit.ValueKind.Void) function.Body = ReturnTransform.RemoveRedundantReturn(function.Body);
        function.Complete("TargetExpressions");
        variables.Recount();
        if (new RecoveredStores(function).Run()) variables.Recount();
        new DeclareVariables(function).Run(function.Body);
        // C# 会在求值含写入的实参之前保存调用目标。只有合并了不可重绑定的别名，
        // 才能逐项核对原委托或指针的全部用途，保留真正可能变化的目标快照。
        if (new StableAliases(function).Run()) variables.Recount();
        var delegates = new LocalDelegateCalls(function);
        bool callsChanged = delegates.Run();
        if (callsChanged) variables.Recount();
        if (delegates.NeedsInlining)
        {
            VectorInitializer.Complete(function, local: false);
            InlineComponents(_ => false);
        }
        if (function.Locals.Exists(static v => v is { StackType: StackType.ValueType, StoreCount: > 1 }) &&
            new LocalVersions(function).SplitCursors()) variables.Recount();
        var loops = function.Bindings == null ? null : new EnumeratorRecovery(function);
        bool loopsChanged = loops?.Run() == true;
        if (loops?.ListsChanged == true) InlineComponents(_ => false);
        else if (loopsChanged) variables.Recount();
        if ((loopsChanged || callsChanged) && new StableAliases(function).Run()) variables.Recount();
        // 委托 Invoke 还原为直接调用后，才能把同一帧上立即等待的局部函数放入入口作用域。
        if (AwaitedCallbacks.Run(function)) InlineComponents(_ => false);
        if (CompletedAwait.Reuse(function)) InlineComponents(_ => false);
        if (new IntegerLocals(function).Run()) InlineComponents(_ => false);
        copies.Run();
        if (copies.HasComponents || copies.HasVectorView || copies.FoldedStores) variables.Recount();
        if (copies.HasComponents && ComponentProjection.Run(function) || copies.FoldedStores)
            InlineComponents(_ => false);
        var arrays = new LocalArrayAccess(function);
        LocalSpanAccess? spans = null;
        if (copies.HasVectorView)
        {
            // 即时解引用已经消除了部分 ldloca，仍被借出的地址必须排除在局部视图之外。
            if (CopyPropagation.CollapseLocalAddresses(function)) variables.Recount();
            var split = new LocalVersions(function).Run();
            if (split) variables.Recount();
            // 消除即时取址也会使 Index 或 Range 的末尾副本成为只读别名。
            if (new StableAliases(function).Run()) variables.Recount();
            spans = new LocalSpanAccess(function, arrays, loops?.Lists);
            // 拆开的最后一次自增可能没有读者，即使原窗口因逃逸而不能展开也要消除这次写入。
            // Neighbors 会保留可能抛异常或产生副作用的右值。
            if (spans.Run()) InlineComponents(spans.CanDiscard);
            else
            {
                spans = null;
                if (split) InlineComponents(_ => false);
            }
        }
        arrays.Run();
        loops?.FoldSources(spans);
        AwaitPattern.ExtractInitialYield(function);
        function.Merges.RemoveAll(v => v.StoreCount + v.LoadCount == 0);
        function.Temporaries.RemoveAll(v => v.StoreCount + v.LoadCount == 0);
        foreach (var temporary in function.Temporaries)
            if (!temporary.IsIterationVariable)
                function.Decisions.Add("snapshot: " + (temporary.LoadCount > 1 ? "multiple reads" : temporary.SnapshotReason));
        function.Complete("PlaceDeclarations");
        AssignVariableNames.Run(function);
        function.Complete(nameof(AssignVariableNames));

        // 只有拆开存储后才知道每个分量的实际读取次数。重新传播常量和别名后再决定能否移除快照。
        void InlineComponents(Func<ILInstruction, bool> unused)
        {
            variables.Recount();
            if (new StableAliases(function).Run()) variables.Recount();
            new Int32Folding(function).Run();
            variables.Recount();
            new ILInlining.Neighbors(function, unused).Run();
            variables.Recount();
        }
    }
}
