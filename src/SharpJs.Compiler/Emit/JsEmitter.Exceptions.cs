using System.Reflection.Metadata;
using Acornima;
using Acornima.Ast;
using SharpJs.Compiler.Ir;

namespace SharpJs.Compiler.Emit;

public static partial class JsEmitter
{
    // A try and its handlers occupy one item in the enclosing scope. Separate
    // scopes prevent a branch into a handler or a jump across a protected range.
    private sealed class ExceptionScope(ExceptionScope? parent, ExceptionRegionKind? handler)
    {
        public ExceptionScope? Parent { get; } = parent;
        public ExceptionRegionKind? Handler { get; } = handler;
        public List<(IrBlock Entry, ProtectedRange? Range)> Items { get; } = [];
        public HashSet<int> Entries { get; } = [];
        public ForwardBlocks Forward { get; } = new();
        public List<(int From, int To)> Edges { get; } = [];
        public ScopeLoop? Loop { get; private set; }

        // A leave can exit a nested try in a finally, but cannot exit the finally itself.
        public ExceptionScope? Destination(int target)
        {
            for (var scope = this; scope is not null; scope = scope.Parent)
            {
                if (scope.Entries.Contains(target)) return scope;
                if (scope.Handler == ExceptionRegionKind.Finally) break;
            }
            return null;
        }

        // A single back edge can enclose complete try/handler groups. A pre-test
        // loop may also have one guarded entry into its body on the first trip.
        public bool PlanLoop()
        {
            foreach (var (from, to) in Edges)
            {
                if (to > from) continue;
                if (Loop is not null) return false;
                var start = Items.FindIndex(item => item.Entry.Id == to);
                var end = Items.FindIndex(item => item.Entry.Id == from);
                var tail = Items[end].Entry;
                bool? repeatOnTrue = null;
                if (tail.Terminator is not IrJump)
                {
                    if (end + 1 >= Items.Count || !Targets(tail.Terminator, out var yes, out var no) ||
                        (yes == to ? no : yes) != Items[end + 1].Entry.Id) return false;
                    repeatOnTrue = yes == to;
                }
                // Roslyn's pre-test form jumps over the body to the final condition.
                var preTest = repeatOnTrue.HasValue && start > 0 && start < end &&
                    Items[start - 1] is ({ Terminator: IrJump jump }, null) && jump.TargetBlockId == from;
                ResumeEdge? resume = null;
                foreach (var (source, target) in Edges)
                {
                    if (source >= to || target < to || target > from) continue;
                    if (!preTest && target == to || preTest && source == Items[start - 1].Entry.Id && target == from)
                        continue;
                    // The guard chooses initialization or a single resume point.
                    // Only the guard may enter initialization. Never replay it on a back edge.
                    if (!preTest || resume is not null || start < 2 || target <= to || target >= from ||
                        Items[start - 2] is not (var guard, null) || source != guard.Id ||
                        !Targets(guard.Terminator, out var take, out var skip) ||
                        (take == target ? skip : take) != Items[start - 1].Entry.Id ||
                        Edges.Any(edge => edge.To == Items[start - 1].Entry.Id && edge.From != source)) return false;
                    resume = new ResumeEdge(target, take == target);
                }
                Loop = new ScopeLoop(start, end, repeatOnTrue, preTest, resume);
            }
            return true;
        }
    }

    private sealed record ResumeEdge(int Target, bool OnTrue);
    private sealed record ScopeLoop(int Start, int End, bool? RepeatOnTrue, bool PreTest, ResumeEdge? Resume);
    private sealed record ExceptionHandler(IrExceptionRegion Clause, ExceptionScope? Filter, ExceptionScope Body);
    private sealed record ProtectedRange(ExceptionScope Body, List<ExceptionHandler> Handlers, bool Register);
    private sealed record ExceptionPlan(ExceptionScope Root, bool Register, bool SearchBeforeCleanup);

    // Only a cleanup can start a search before JS reaches the catch. A leaf
    // try containing just local stack operations has no way to enter one.
    // Keep unknown operations and nested protected ranges on the safe path.
    private static bool CanEnterCleanup(ExceptionScope body)
    {
        foreach (var (block, nested) in body.Items)
        {
            if (nested is not null) return true;
            foreach (var op in block.Ops)
                if (op is not (IrLoadConst or IrCopy or IrNewException or IrThrow or IrRethrow or
                    IrRuntimeCall { Operation: RuntimeOp.NullCheck } or
                    IrLoadArg { NeedsClone: false } or IrStoreArg { NeedsClone: false } or
                    IrLoadLocal { NeedsClone: false } or IrStoreLocal { NeedsClone: false })) return true;
        }
        return false;
    }

    private static ExceptionPlan? PlanExceptionScopes(IrMethod ir, bool hasFilters)
    {
        // The selector is registered only when the compilation contains filters.
        if (ir.Blocks.Length > 128 || ir.ExceptionRegions.Any(r =>
                r.Kind is not (ExceptionRegionKind.Catch or ExceptionRegionKind.Finally) &&
                !(hasFilters && r.Kind == ExceptionRegionKind.Filter))) return null;

        // Order outer ranges first while retaining metadata order among sibling catches.
        var groups = ir.ExceptionRegions.GroupBy(r => (r.TryOffset, r.TryLength))
            .OrderBy(g => g.Key.TryOffset).ThenByDescending(g => g.Key.TryLength).ToArray();
        var cursor = 0;
        var groupIndex = 0;
        var register = false;
        var searchBeforeCleanup = false;
        var root = ReadScope(null, null, int.MaxValue);
        if (root is null || groupIndex != groups.Length || !Validate(root, inCatch: false)) return null;
        return new ExceptionPlan(root, register, searchBeforeCleanup);

        ExceptionScope? ReadScope(ExceptionScope? parent, ExceptionRegionKind? handler, int end)
        {
            var scope = new ExceptionScope(parent, handler);
            while (cursor < ir.Blocks.Length && ir.Blocks[cursor].StartOffset < end)
            {
                var entry = ir.Blocks[cursor];
                scope.Entries.Add(entry.Id);
                if (groupIndex == groups.Length || groups[groupIndex].Key.TryOffset != entry.StartOffset)
                {
                    scope.Items.Add((entry, null));
                    cursor++;
                    continue;
                }

                var clauses = groups[groupIndex++];
                var boundary = entry.StartOffset + clauses.Key.TryLength;
                if (boundary > end) return null;
                var body = ReadScope(scope, null, boundary);
                if (body is null) return null;
                var handlers = new List<ExceptionHandler>();
                foreach (var clause in clauses)
                {
                    ExceptionScope? filter = null;
                    if (clause.Kind == ExceptionRegionKind.Filter)
                    {
                        if (boundary != clause.FilterOffset || clause.HandlerOffset > end) return null;
                        boundary = clause.HandlerOffset;
                        filter = ReadScope(scope, ExceptionRegionKind.Filter, boundary);
                        if (filter is null || filter.Items.Any(x => x.Range is not null)) return null;
                    }
                    if (clause.HandlerOffset != boundary || cursor >= ir.Blocks.Length ||
                        ir.Blocks[cursor].Id != clause.HandlerBlockId ||
                        clause.Kind == ExceptionRegionKind.Finally && clauses.Count() != 1) return null;
                    boundary += clause.HandlerLength;
                    if (boundary > end) return null;
                    var part = ReadScope(scope, filter is null ? clause.Kind : ExceptionRegionKind.Catch, boundary);
                    if (part is null) return null;
                    handlers.Add(new ExceptionHandler(clause, filter, part));
                }
                var cleanup = handlers[0].Clause.Kind == ExceptionRegionKind.Finally;
                var needsFrame = hasFilters && !cleanup &&
                    (handlers.Any(h => h.Filter is not null) || CanEnterCleanup(body));
                register |= needsFrame;
                searchBeforeCleanup |= hasFilters && cleanup;
                scope.Items.Add((entry, new ProtectedRange(body, handlers, needsFrame)));
            }
            return scope.Items.Count == 0 ? null : scope;
        }

        static bool Validate(ExceptionScope scope, bool inCatch)
        {
            foreach (var (block, range) in scope.Items)
            {
                if (range is not null)
                {
                    if (!Validate(range.Body, inCatch)) return false;
                    foreach (var (_, filter, handler) in range.Handlers)
                    {
                        if (filter is not null && !Validate(filter, true)) return false;
                        if (!Validate(handler, handler.Handler == ExceptionRegionKind.Catch || inCatch)) return false;
                    }
                    continue;
                }

                bool Local(int target)
                {
                    if (!scope.Entries.Contains(target)) return false;
                    scope.Edges.Add((block.Id, target));
                    return true;
                }
                bool Leave(int target)
                {
                    if (target <= block.Id || scope.Destination(target) is not { } owner) return false;
                    owner.Edges.Add((block.Id, target));
                    return true;
                }
                if (!inCatch && block.Ops.Any(op => op is IrLoadException or IrRethrow)) return false;
                if (block.Ops is [.., IrEndFilter] &&
                    (scope.Handler != ExceptionRegionKind.Filter || scope.Items[^1].Entry.Id != block.Id)) return false;
                if (scope.Handler == ExceptionRegionKind.Filter && block.Terminator is IrLeave) return false;
                if (block.Ops is [.., IrEndFinally] &&
                    (scope.Handler != ExceptionRegionKind.Finally || scope.Items[^1].Entry.Id != block.Id))
                    return false;
                var valid = block.Terminator switch
                {
                    IrReturn => scope.Parent is null || BlockOpTerminates(block),
                    IrJump j => Local(j.TargetBlockId),
                    IrLeave l => Leave(l.TargetBlockId),
                    IrSwitch s => Local(s.FallthroughBlockId) && s.TargetBlockIds.All(Local),
                    var t => Targets(t, out var yes, out var no) && Local(yes) && Local(no)
                };
                if (!valid) return false;
            }
            return scope.PlanLoop();
        }
    }

    private static void RenderExceptionScopes(StatementBuilder output, IrMethod ir, ModuleScope imports,
        bool isExport, ExceptionPlan plan)
    {
        Render(plan.Root, -1);
        output.Items.AddRange(plan.Root.Forward.Writer.Items);

        void Render(ExceptionScope scope, int continuation)
        {
            var writer = scope.Forward.Writer;
            var loop = scope.Loop;
            var resume = loop?.Resume is null ? null : new Identifier("$resume");
            // Forward labels can wrap the guard without also wrapping the loop.
            // Keep the flag alive across both lexical blocks.
            if (resume is not null)
                writer.Add(new VariableDeclaration(VariableDeclarationKind.Let,
                    NodeList.From(new VariableDeclarator(resume, null))));
            for (var i = 0; i < scope.Items.Count; i++)
            {
                var (block, range) = scope.Items[i];
                var next = i + 1 < scope.Items.Count ? scope.Items[i + 1].Entry.Id : continuation;
                scope.Forward.Begin(block.Id);
                if (loop is { PreTest: true } && i == loop.Start)
                {
                    if (resume is not null)
                    {
                        writer.Origin = null;
                        writer.Add(new IfStatement(resume, Block(
                            new NonSpecialExpressionStatement(Assign(resume, ExprBoolean(false))),
                            scope.Forward.BreakTo(loop.Resume!.Target)), null));
                    }
                    var tail = scope.Items[loop.End].Entry;
                    RenderOperations(writer, tail, imports, nativeExceptions: true);
                    writer.Add(new IfStatement(Condition(tail.Terminator, !loop.RepeatOnTrue!.Value),
                        Block(new BreakStatement(null)), null));
                }
                if (range is not null)
                {
                    writer.Origin = null;
                    writer.Add(RenderTry(range, next));
                    continue;
                }
                if (loop is null || !loop.PreTest || i != loop.End)
                    RenderOperations(writer, block, imports, nativeExceptions: true);
                if (loop?.Resume is { } edge && i == loop.Start - 2)
                {
                    writer.Add(new NonSpecialExpressionStatement(Assign(resume!, Condition(block.Terminator, edge.OnTrue))));
                    writer.Add(new IfStatement(resume!, Block(scope.Forward.BreakTo(scope.Items[loop.Start].Entry.Id)), null));
                    continue;
                }
                if (loop is not null && i == loop.End)
                {
                    var body = scope.Forward.TakeSuffix(loop.Start);
                    writer.Origin = null;
                    writer.Add(!loop.PreTest && loop.RepeatOnTrue is bool repeat
                        ? new DoWhileStatement(body, Condition(block.Terminator, repeat))
                        : new WhileStatement(ExprBoolean(true), body));
                    continue;
                }
                if (loop is { PreTest: true } && i == loop.Start - 1) continue;
                switch (block.Terminator)
                {
                    case IrReturn:
                        if (!BlockOpTerminates(block))
                            RenderTerminator(writer, block.Terminator, ir.ReturnMarshal, isExport, false, null);
                        break;
                    case IrLeave leave:
                        if (leave.TargetBlockId != next)
                            writer.Add(scope.Destination(leave.TargetBlockId)!.Forward.BreakTo(leave.TargetBlockId));
                        break;
                    default:
                        scope.Forward.Transfer(block.Terminator, next);
                        break;
                }
            }
        }

        Statement RenderTry(ProtectedRange range, int next)
        {
            Render(range.Body, next);
            var body = Block([.. range.Body.Forward.Writer.Items]);
            if (range.Handlers[0].Clause.Kind == ExceptionRegionKind.Finally)
            {
                var cleanup = range.Handlers[0].Body;
                Render(cleanup, -1);
                var finalizer = Block([.. cleanup.Forward.Writer.Items]);
                return plan.SearchBeforeCleanup ? SearchBeforeFinally(body, finalizer, imports) : new TryStatement(body, null, finalizer);
            }

            if (range.Register)
            {
                foreach (var (_, filter, handler) in range.Handlers)
                {
                    if (filter is not null) Render(filter, -1);
                    Render(handler, next);
                }
                return SearchableCatch(body, range.Handlers, ir.MaxStackSlots, imports);
            }

            // Only one JS catch. Select the first matching CLR clause. A throw
            // inside the chosen handler must escape all of its sibling catches.
            Statement fallback = new ThrowStatement(new Identifier(CaughtException));
            for (var i = range.Handlers.Count - 1; i >= 0; i--)
            {
                var (clause, _, handler) = range.Handlers[i];
                Render(handler, next);
                var arm = Block([.. handler.Forward.Writer.Items]);
                fallback = clause.CatchTypeTag is { } type
                    ? new IfStatement(Binary(Operator.StrictInequality,
                        imports.RuntimeCall(RuntimeOp.IsInst, new Identifier(CaughtException), Literal(type)), Null()), arm, fallback)
                    : arm;
            }
            return new TryStatement(body, new CatchClause(new Identifier(CaughtException), Block(fallback)), null);
        }
    }

    private const string CaughtException = "$caught";
}
