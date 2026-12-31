using System.Collections.Immutable;
using System.Reflection.Metadata;
using SharpJs.Compiler.Ir.ILAst;

namespace SharpJs.Compiler.Ir;

/// <summary>记录协议事件在已验证方法中的位置。Block 和 Target 使用验证图的块编号。</summary>
/// <remarks>Offset 为原始 IL 偏移，Clause 标识异常条款，缺少调试信息时 Line 为空。</remarks>
public sealed record ProtocolSite(string Kind, int Block, int Offset, int? Target, int? Clause, int? Line);

/// <summary>从绑定后的操作和控制流提取异步、迭代及异常协议，保留原始块和指令顺序。</summary>
internal static class ProtocolAnalysis
{
    internal static ImmutableArray<ProtocolSite> Collect(IrMethod method)
    {
        var semantics = VerifiedMethodSemantics.Read(method);
        List<ProtocolSite>? sites = null;
        foreach (var block in semantics.Blocks)
        {
            int offset = block.StartOffset;
            int? line = null;
            for (int index = 0; index < block.OperationCount; index++)
            {
                if (block.ProtocolAt(index) is not { } operation) continue;
                offset = block.InstructionOffsetAt(index);
                line = block.OriginLineAt(index);
                switch (operation)
                {
                    case { RuntimeOperation: { } runtime }:
                        switch (runtime)
                        {
                            case RuntimeOp.AwaiterIsCompleted:
                                Add("await.test", block.Transfer is { Kind: VerifiedTransferKind.Branch } branch ?
                                    branch.BranchWhenTrue ? branch.TrueBlockId : branch.FalseBlockId : null);
                                break;
                            case RuntimeOp.AwaitTask:
                                Add("await.test");
                                Add("await.suspend");
                                Add("await.result");
                                break;
                            case RuntimeOp.SuspendAwaiter:
                            case RuntimeOp.AsyncBuilderAwait: Add("await.suspend"); break;
                            case RuntimeOp.AwaiterGetResult: Add("await.result"); break;
                            case RuntimeOp.AsyncBuilderSetException: Add("async.fault"); break;
                            case RuntimeOp.AsyncBuilderComplete or RuntimeOp.AsyncBuilderSetResult: Add("async.complete"); break;
                            case RuntimeOp.ValueTaskWrap: Add("async.valueTask"); break;
                            case RuntimeOp.InlineArrayReadOnlySpan: Add("span.readonly"); break;
                            case RuntimeOp.InlineArrayMutableSpan: Add("span.mutable"); break;
                            case RuntimeOp.InlineArrayReadOnlyElementRef or RuntimeOp.InlineArrayReadOnlyFirstRef:
                                Add("buffer.readonly"); break;
                            case RuntimeOp.InlineArrayElementRef or RuntimeOp.InlineArrayFirstRef:
                                Add("buffer.writable"); break;
                            case RuntimeOp.SpanItemRef: Add("span.address"); break;
                            case RuntimeOp.SpanToArray: Add("span.copy"); break;
                            case RuntimeOp.SpanSlice or RuntimeOp.SpanSliceFrom: Add("span.slice"); break;
                            case RuntimeOp.ArraySlice: Add("array.copy"); break;
                            // 运行时操作已在调用点解析。签名相同的自举实现不会自动取得锁协议。
                            case RuntimeOp.MonitorEnter or RuntimeOp.MonitorAcquire: Add("monitor.enter"); break;
                            case RuntimeOp.MonitorExit when InCleanup(): Add("monitor.exit"); break;
                        }
                        break;
                    case BoundEndFilter:
                        Add("filter.decision");
                        // A false result or an exception in the filter resumes
                        // search. The next handler may belong to another frame.
                        Add("filter.reject");
                        break;
                    case BoundEndFinally:
                        Add("cleanup.resume");
                        Add("cleanup.propagate");
                        break;
                    case BoundRethrow: Add("catch.rethrow"); break;
                    case BoundThrow:
                        Add(InCleanup() ? "cleanup.throw" : "throw");
                        break;
                    case BoundCall { Target: IrInstanceCallTarget target } instance:
                        var name = CallTargetFacts.MemberName(target, allowExplicit: true);
                        if (instance.ResultType == null && name is "GetEnumerator" or "GetAsyncEnumerator") break;
                        if (name == "GetEnumerator") Add("iterator.acquire");
                        if (name == "GetAsyncEnumerator") Add("iterator.acquireAsync");
                        if (name == "Dispose" && InCleanup()) Add("resource.dispose");
                        if (name == "DisposeAsync") Add("resource.disposeAsync");
                        if (name is "GetEnumerator" or "MoveNext" or "get_Current" or "GetAsyncEnumerator" or "MoveNextAsync")
                            Add("iterator." + name);
                        break;
                    case BoundCall { Target: IrBoundCallTarget bound } when InCleanup() && CallTargetFacts.IsDisposeBinding(bound):
                        Add("resource.dispose");
                        break;
                }
            }
            offset = block.TerminatorOffset;
            line = block.TerminatorLine;
            if (block.Transfer is { Kind: VerifiedTransferKind.Leave } leave)
            {
                // leave 先执行被跨出的 finally，从最内层向外展开，最后才到达目标块。
                foreach (var cleanup in semantics.ExceptionRegions.Where(r => r.Kind == ExceptionRegionKind.Finally &&
                    offset >= r.TryOffset && offset < r.TryOffset + r.TryLength &&
                    !semantics.BlockStartsInRange(leave.TargetBlockId, r.TryOffset, r.TryOffset + r.TryLength))
                    .OrderBy(r => r.TryLength))
                    Add("leave.cleanup", cleanup.HandlerBlockId, cleanup.Index);
                Add("leave.continue", leave.TargetBlockId);
            }

            bool InCleanup() => semantics.ExceptionRegions.Any(r => r.Kind == ExceptionRegionKind.Finally &&
                offset >= r.HandlerOffset && offset < r.HandlerOffset + r.HandlerLength);
            void Add(string kind, int? target = null, int? clause = null) =>
                (sites ??= []).Add(new(kind, block.Id, offset, target, clause, line));
        }
        foreach (var clause in semantics.ExceptionRegions)
            if (clause.Kind == ExceptionRegionKind.Filter)
                (sites ??= []).Add(new("filter.accept", clause.FilterBlockId, clause.FilterOffset, clause.HandlerBlockId,
                    clause.Index, semantics.LineAt(clause.FilterOffset)));
        if (sites is null) return [];
        if (sites.Any(s => s.Kind == "await.suspend")) AppendAwaitContinuations(semantics, sites);
        return [.. sites];
    }

    /// <summary>按 IsCompleted 的原始出现顺序补记恢复分支，多个 await 可以共用同一字段。</summary>
    /// <remarks>
    /// 只有挂起时写入的字段在唯一一个跳往本次 GetResult 的块中被读回，才可确定恢复路径。
    /// 索引只负责查找，输出仍按验证图的顺序排列，包括同时指向一个块的多条分支。
    /// </remarks>
    private static void AppendAwaitContinuations(VerifiedMethodSemantics semantics, List<ProtocolSite> sites)
    {
        var tests = new List<ProtocolSite>();
        var results = new HashSet<int>();
        var suspensions = new HashSet<int>();
        foreach (var site in sites)
        {
            switch (site.Kind)
            {
                case "await.test" when site.Target.HasValue: tests.Add(site); break;
                case "await.result": results.Add(site.Block); break;
                case "await.suspend": suspensions.Add(site.Block); break;
            }
        }
        if (tests.Count == 0 || results.Count == 0) return;

        var jumps = new Dictionary<int, List<VerifiedBlockSemantics>>();
        var guards = new Dictionary<int, List<VerifiedBlockSemantics>>();
        foreach (var block in semantics.Blocks)
        {
            var edge = block.Transfer;
            if (edge.Kind == VerifiedTransferKind.Jump && results.Contains(edge.TargetBlockId))
                AddIncoming(jumps, edge.TargetBlockId, block);
            if (edge.Kind != VerifiedTransferKind.Branch) continue;
            AddIncoming(guards, edge.TrueBlockId, block);
            if (edge.FalseBlockId != edge.TrueBlockId) AddIncoming(guards, edge.FalseBlockId, block);
        }

        foreach (var test in tests)
        {
            if (test.Target is not int target || !jumps.TryGetValue(target, out var candidates) ||
                !semantics.TryGetBlock(test.Block, out var check) ||
                check.Transfer is not { Kind: VerifiedTransferKind.Branch } branch) continue;
            int suspended = branch.BranchWhenTrue ? branch.FalseBlockId : branch.TrueBlockId;
            if (!suspensions.Contains(suspended) || !semantics.TryGetBlock(suspended, out var save) ||
                UniqueRestore(save, candidates) is not { } restore) continue;

            if (guards.TryGetValue(restore.Id, out var incoming))
            {
                foreach (var guard in incoming)
                    sites.Add(new("await.resume", guard.Id, guard.TerminatorOffset,
                        restore.Id, null, guard.TerminatorLine));
            }
            sites.Add(new("await.restore", restore.Id, restore.StartOffset, target, null,
                semantics.LineAt(restore.StartOffset)));
        }

        static void AddIncoming(Dictionary<int, List<VerifiedBlockSemantics>> index, int id, VerifiedBlockSemantics block)
        {
            if (!index.TryGetValue(id, out var incoming)) index.Add(id, incoming = []);
            incoming.Add(block);
        }
    }

    private static VerifiedBlockSemantics? UniqueRestore(VerifiedBlockSemantics save, List<VerifiedBlockSemantics> candidates)
    {
        var fields = new HashSet<string>(StringComparer.Ordinal);
        foreach (var operation in save.Operations)
            if (operation is BoundStoreField store) fields.Add(store.FieldJsName);

        VerifiedBlockSemantics? restore = null;
        foreach (var candidate in candidates)
        {
            foreach (var operation in candidate.Operations)
            {
                if (operation is not BoundLoadField load || !fields.Contains(load.FieldJsName)) continue;
                if (restore.HasValue) return null;
                restore = candidate;
                break;
            }
        }
        return restore;
    }
}
