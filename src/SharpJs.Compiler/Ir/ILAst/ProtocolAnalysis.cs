using System.Collections.Immutable;
using System.Reflection.Metadata;

namespace SharpJs.Compiler.Ir;

/// <summary>Protocol evidence in verified block coordinates. A target is a block ID, never a JS label.</summary>
public sealed record ProtocolSite(string Kind, int Block, int Offset, int? Target, int? Clause, int? Line);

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
                    case BoundRuntimeCall call:
                        switch (call.Operation)
                        {
                            case RuntimeOp.AwaiterIsCompleted:
                                Add("await.test", block.Transfer is { Kind: VerifiedTransferKind.Branch } branch ?
                                    branch.BranchWhenTrue ? branch.TrueBlockId : branch.FalseBlockId : null);
                                break;
                            case RuntimeOp.AsyncBuilderAwait: Add("await.suspend"); break;
                            case RuntimeOp.AwaiterGetResult: Add("await.result"); break;
                            case RuntimeOp.AsyncBuilderSetException: Add("async.fault"); break;
                            case RuntimeOp.AsyncBuilderSetResult: Add("async.complete"); break;
                            case RuntimeOp.ValueTaskWrap: Add("async.valueTask"); break;
                            case RuntimeOp.InlineArrayReadOnlySpan: Add("span.readonly"); break;
                            case RuntimeOp.InlineArrayMutableSpan: Add("span.mutable"); break;
                            case RuntimeOp.InlineArrayReadOnlyElementRef or RuntimeOp.InlineArrayReadOnlyFirstRef:
                                Add("buffer.readonly"); break;
                            case RuntimeOp.InlineArrayElementRef or RuntimeOp.InlineArrayFirstRef:
                                Add("buffer.writable"); break;
                            case RuntimeOp.SpanItemRef: Add("span.address"); break;
                            case RuntimeOp.SpanToArray: Add("span.copy"); break;
                            case RuntimeOp.IndexOffset: Add("index.offset"); break;
                            case RuntimeOp.RangeCreate: Add("range.create"); break;
                            case RuntimeOp.SpanSlice or RuntimeOp.SpanSliceFrom: Add("span.slice"); break;
                            case RuntimeOp.ArraySlice: Add("array.copy"); break;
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
                    case BoundCall { Target: IrInstanceCallTarget target }:
                        var metadata = target.Assembly.Metadata;
                        var name = metadata.GetString(metadata.GetMethodDefinition(target.Handle).Name);
                        name = name[(name.LastIndexOf('.') + 1)..];
                        if (name == "GetEnumerator") Add("iterator.acquire");
                        if (name == "GetAsyncEnumerator") Add("iterator.acquireAsync");
                        if (name == "Dispose" && InCleanup()) Add("resource.dispose");
                        if (name == "DisposeAsync") Add("resource.disposeAsync");
                        if (name is "GetEnumerator" or "MoveNext" or "get_Current" or "GetAsyncEnumerator" or "MoveNextAsync")
                            Add("iterator." + name);
                        break;
                    case BoundCall { Target: IrBoundCallTarget bound }:
                        var signature = bound.Binding.FullSignature;
                        if (signature.Contains("System.Threading.Monitor::Enter(", StringComparison.Ordinal)) Add("monitor.enter");
                        if (signature.Contains("System.Threading.Monitor::Exit(", StringComparison.Ordinal) && InCleanup()) Add("monitor.exit");
                        if (signature.Contains("System.IDisposable::Dispose(", StringComparison.Ordinal) && InCleanup()) Add("resource.dispose");
                        break;
                }
            }
            offset = block.TerminatorOffset;
            line = block.TerminatorLine;
            if (block.Transfer is { Kind: VerifiedTransferKind.Leave } leave)
            {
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
        // Correlate the two incoming paths of GetResult by the actual
        // awaiter field. Multiple awaits can reuse one field, so also require
        // the exact continuation of this IsCompleted test.
        if (sites != null && sites.Any(s => s.Kind == "await.suspend"))
        {
            foreach (var test in sites.Where(s => s.Kind == "await.test" && s.Target.HasValue).ToArray())
            {
                if (!semantics.TryGetBlock(test.Block, out var check) ||
                    check.Transfer is not { Kind: VerifiedTransferKind.Branch } branch ||
                    !sites.Any(s => s.Kind == "await.result" && s.Block == test.Target)) continue;
                int suspended = branch.BranchWhenTrue ? branch.FalseBlockId : branch.TrueBlockId;
                if (!sites.Any(s => s.Kind == "await.suspend" && s.Block == suspended) ||
                    !semantics.TryGetBlock(suspended, out var save)) continue;
                var fields = new HashSet<string>(StringComparer.Ordinal);
                foreach (var operation in save.Operations)
                    if (operation is BoundStoreField store) fields.Add(store.FieldJsName);
                var reloads = new List<VerifiedBlockSemantics>();
                foreach (var candidate in semantics.Blocks)
                {
                    if (candidate.Transfer is not { Kind: VerifiedTransferKind.Jump } jump ||
                        jump.TargetBlockId != test.Target) continue;
                    foreach (var operation in candidate.Operations)
                        if (operation is BoundLoadField load && fields.Contains(load.FieldJsName))
                        {
                            reloads.Add(candidate);
                            break;
                        }
                    if (reloads.Count == 2) break;
                }
                if (reloads is not [var restore]) continue;
                foreach (var guard in semantics.Blocks)
                {
                    if (guard.Transfer is not { Kind: VerifiedTransferKind.Branch } edge ||
                        edge.TrueBlockId != restore.Id && edge.FalseBlockId != restore.Id) continue;
                    sites.Add(new("await.resume", guard.Id, guard.TerminatorOffset,
                        restore.Id, null, guard.TerminatorLine));
                }
                sites.Add(new("await.restore", restore.Id, restore.StartOffset, test.Target, null,
                    semantics.LineAt(restore.StartOffset)));
            }
        }
        return sites == null ? [] : [.. sites];
    }
}
