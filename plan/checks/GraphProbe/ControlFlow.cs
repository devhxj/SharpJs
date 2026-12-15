using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.FlowAnalysis;
using Microsoft.CodeAnalysis.Operations;

namespace GraphProbe;

internal sealed partial class Analysis
{
    // Only these explicit constructions have a model for their payload.
    private bool IsException(IObjectCreationOperation op) =>
        SymbolEqualityComparer.Default.Equals(op.Type?.ContainingAssembly,
            compilation.GetSpecialType(SpecialType.System_Object).ContainingAssembly) &&
        op.Initializer == null && (op.Arguments.IsEmpty ||
            op.Arguments is [{ Value: ILiteralOperation { ConstantValue.Value: string } }]) &&
        (SymbolEqualityComparer.Default.Equals(op.Type, compilation.GetTypeByMetadataName("System.Exception")) ||
         SymbolEqualityComparer.Default.Equals(op.Type, compilation.GetTypeByMetadataName("System.InvalidOperationException")));

    private ITypeSymbol RuntimeType(Vertex exception, SyntaxNode site)
    {
        string name = exception == Heap.NullThrow ? "System.NullReferenceException" : "System.InvalidCastException";
        return compilation.GetSpecialType(SpecialType.System_Object).ContainingAssembly.GetTypeByMetadataName(name)
            ?? throw new Unsupported(At(site), $"missing {name}");
    }

    private sealed partial class Frame
    {
        private sealed record Handler(int Entry, Handler? Next);
        private sealed record Continuation(int Source, int Target, string Reason, string? ThrowSite,
            Handler? Remaining, Continuation? Parent, Destination? Selected = null);
        private readonly record struct Point(int Block, Continuation? Resume);

        private sealed class NoContinuation : Exception;
        private sealed record Raised(string Site, Heap State, HashSet<Slot> Defined, Destination? Selected, Flow Source);
        private readonly List<Raised> raised = [];
        private readonly HashSet<Slot> defined = [];
        private Flow flow = analysis.NewFlow();
        public Dictionary<(int Block, string Site, Destination? Selected), Heap> Faults { get; } = [];
        public CleanupSnapshot[] Cleanups { get; private set; } = [];

        private void Use(Slot slot)
        {
            if (!defined.Contains(slot))
            {
                flow.Live.Add(slot);
            }
        }

        private References ReadLocal(Slot slot)
        {
            Use(slot);
            return heap.Value(slot);
        }

        private void WriteLocal(Slot slot, References value)
        {
            defined.Add(slot);
            heap.Set(slot, value);
        }

        private Slot Pending => FrameSlot("exception");
        private Slot Caught(int entry) => FrameSlot($"caught B{entry}");

        private Slot CurrentCatch()
        {
            for (var region = current.EnclosingRegion; region != null; region = region.EnclosingRegion)
            {
                if (region.Kind == ControlFlowRegionKind.Catch)
                {
                    return Caught(region.FirstBlockOrdinal);
                }
            }
            throw new Unsupported(Location(site), "missing enclosing catch");
        }

        private void Raise(string origin, Heap state, Destination? selected, Flow? source = null)
        {
            if (filterException == null)
            {
                state.Write(Result, []);
            }
            raised.Add(new(origin, state, source == null ? [.. defined] : [], selected, source ?? flow));
        }

        private void Throw(IOperation expression)
        {
            while (expression is IConversionOperation { IsImplicit: true } conversion && PreservesReference(conversion))
            {
                expression = conversion.Operand;
            }
            Slot? source = expression switch
            {
                ILocalReferenceOperation local => Local(local.Local),
                IObjectCreationOperation creation when analysis.IsException(creation) => null,
                ILiteralOperation { ConstantValue.Value: null } or IConversionOperation { Conversion.IsReference: true } => null,
                _ => throw new Unsupported(Location(expression.Syntax), "unmodelled throw operand")
            };
            var values = Evaluate(expression);
            Dispatch(Location(expression.Syntax), values, source);
        }

        private void Dispatch(string origin, References exceptions, Slot? source)
        {
            if (exceptions.NonNull && exceptions.Targets.Count == 0)
            {
                throw new Unsupported(origin, "missing exception identity");
            }
            // A single catch can join several allocation sites and dynamic
            // types. Search separately so a derived handler only gets its inputs.
            foreach (var exception in exceptions.Targets.OrderBy(v => v.Id, StringComparer.Ordinal))
            {
                if (!analysis.exceptionTypes.TryGetValue(exception.Site, out var type))
                {
                    throw new Unsupported(origin, "unknown exception type");
                }
                var state = heap.Copy();
                // A filter may read the same local before any cleanup runs.
                // Narrow just that slot, never another local with an equal may-set.
                if (source is { } slot)
                {
                    state.Set(slot, References.One(exception));
                }
                Send(origin, state, exception, type);
            }
            if (!exceptions.NonNull)
            {
                var state = heap.Copy();
                if (source is { } slot)
                {
                    state.Write(slot, []);
                }
                RuntimeFault(origin + "#null", state, Heap.NullThrow);
            }
        }

        // Use the already evaluated receiver. For a simple store this check is
        // after the RHS, for a read (including +=) it precedes later operands.
        private void RequireReceiver(References receiver, string origin)
        {
            if (!receiver.NonNull)
            {
                RuntimeFault(origin + "#null", heap.Copy(), Heap.NullThrow);
            }
            if (receiver.Targets.Count == 0)
            {
                throw new NoContinuation();
            }
        }

        private void RuntimeFault(string origin, Heap state, Vertex exception)
        {
            state.IncludeRuntime(exception);
            var type = analysis.RuntimeType(exception, site);
            analysis.exceptionTypes[exception.Site] = type;
            Send(origin, state, exception, type);
        }

        private void Send(string origin, Heap state, Vertex exception, ITypeSymbol type)
        {
            if (filterException != null)
            {
                // The filter fails with its completed effects. The search
                // still owns the original exception, even in the same frame.
                Raise(origin, state, null);
                return;
            }
            state.Set(Pending, References.One(exception));
            foreach (var choice in Search(origin, type, state))
            {
                Raise(origin, choice.State, choice.Selected);
            }
        }

        // Explicit throws have no Roslyn destination. Only protected try
        // regions contribute handlers. A finally never re-enters itself.
        private static IEnumerable<ControlFlowRegion> Unwind(BasicBlock block, ControlFlowRegion? stop)
        {
            for (var region = block.EnclosingRegion; region != null; region = region.EnclosingRegion)
            {
                if (region == stop)
                {
                    yield break;
                }
                if (region.Kind == ControlFlowRegionKind.Try &&
                    region.EnclosingRegion is { Kind: ControlFlowRegionKind.TryAndFinally } pair)
                {
                    yield return pair.NestedRegions.Single(r => r.Kind == ControlFlowRegionKind.Finally);
                }
            }
        }

        private static Handler? Chain(IEnumerable<ControlFlowRegion> regions)
        {
            Handler? chain = null;
            foreach (var region in regions.Reverse())
            {
                chain = new(region.FirstBlockOrdinal, chain);
            }
            return chain;
        }

        private Dictionary<int, Heap> Propagate(ControlFlowGraph cfg, Heap input)
        {
            Dictionary<int, Heap> exits = [];
            Dictionary<Point, Heap> incoming = [];
            Dictionary<Point, Flow> flows = [];
            HashSet<Point> cleanups = [];
            Queue<Point> queue = new();
            Point start = new(0, null);
            flows.Add(start, flow);
            incoming.Add(start, input.Copy());
            incoming[start].Write(Result, []);
            queue.Enqueue(start);
            while (queue.TryDequeue(out var point))
            {
                var block = cfg.Blocks[point.Block];
                current = block;
                heap = incoming[point].Copy();
                activeRoute = point.Resume;
                flow = flows[point];
                defined.Clear();
                raised.Clear();
                try
                {
                    foreach (var op in block.Operations)
                    {
                        Evaluate(op);
                    }
                    if (block.FallThroughSuccessor?.Semantics == ControlFlowBranchSemantics.Throw)
                    {
                        Throw(block.BranchValue!);
                    }
                    else
                    {
                        var value = block.BranchValue == null ? References.Empty : Evaluate(block.BranchValue);
                        if (block.ConditionalSuccessor != null &&
                            block.BranchValue is IParameterReferenceOperation parameter &&
                            constants.TryGetValue(parameter.Parameter, out bool flag))
                        {
                            Follow(flag == (block.ConditionKind == ControlFlowConditionKind.WhenTrue)
                                ? block.ConditionalSuccessor : block.FallThroughSuccessor, value);
                        }
                        else
                        {
                            Follow(block.FallThroughSuccessor, value);
                            Follow(block.ConditionalSuccessor, value);
                        }
                    }
                }
                catch (NoContinuation)
                {
                    // A fault interrupted this expression on every remaining path.
                }
                foreach (var failure in raised)
                {
                    flow = failure.Source;
                    var stop = failure.Selected?.Owner == this ? failure.Selected.Protected : null;
                    Advance(new(point.Block, -1, "Throw", failure.Site, Chain(Unwind(block, stop)), null, failure.Selected),
                        failure.State, failure.Defined);
                }

                void Follow(ControlFlowBranch? branch, References value)
                {
                    if (branch == null)
                    {
                        return;
                    }
                    if (branch.Semantics == ControlFlowBranchSemantics.Rethrow)
                    {
                        // Roslyn represents a bare throw as an edge, sometimes
                        // one arm of a condition, with no expression or syntax.
                        string origin = Location(cfg.OriginalOperation.Syntax) + $"#B{block.Ordinal}/rethrow";
                        var original = CurrentCatch();
                        Dispatch(origin, ReadLocal(original), original);
                        return;
                    }
                    if (branch.Semantics == ControlFlowBranchSemantics.StructuredExceptionHandling &&
                        point.Resume != null)
                    {
                        Advance(point.Resume, heap, defined);
                        return;
                    }
                    if (branch.Destination is not { } target || branch.Semantics is not
                        (ControlFlowBranchSemantics.Regular or ControlFlowBranchSemantics.Return))
                    {
                        throw new Unsupported(Location(site), $"branch {branch.Semantics}");
                    }
                    var state = heap;
                    if (target.Kind == BasicBlockKind.Exit)
                    {
                        state = heap.Copy();
                        state.Set(Result, branch.Semantics == ControlFlowBranchSemantics.Return ? value : References.Empty);
                    }
                    Advance(new(point.Block, target.Ordinal, branch.Semantics.ToString(), null,
                        Chain(branch.FinallyRegions), point.Resume), state, defined);
                }

                void Advance(Continuation route, Heap state, HashSet<Slot> kills)
                {
                    Point next;
                    if (route.Remaining is { } handler)
                    {
                        next = new(handler.Entry, route with { Remaining = handler.Next });
                        cleanups.Add(next);
                    }
                    else if (route.Selected is { } selected && selected.Owner == this)
                    {
                        state = state.Copy();
                        var original = Caught(selected.Entry);
                        state.Set(original, state.Value(Pending));
                        state.Write(Pending, []);
                        kills = [.. kills, original];
                        next = new(selected.Entry, null);
                    }
                    else if (route.ThrowSite != null)
                    {
                        var origin = (route.Source, route.ThrowSite, route.Selected);
                        JoinExit(Faults, origin, state);
                        if (!faultExits.TryGetValue(origin, out var exit))
                        {
                            faultExits.Add(origin, exit = analysis.NewFlow());
                        }
                        flow.Link(exit, kills);
                        return;
                    }
                    else if (cfg.Blocks[route.Target].Kind == BasicBlockKind.Exit)
                    {
                        JoinExit(exits, route.Source, state);
                        flow.Link(normalExit, kills);
                        return;
                    }
                    else
                    {
                        next = new(route.Target, route.Parent);
                    }
                    if (!flows.TryGetValue(next, out var successor))
                    {
                        flows.Add(next, successor = analysis.NewFlow());
                    }
                    flow.Link(successor, kills);
                    if (!incoming.TryGetValue(next, out var previous))
                    {
                        incoming.Add(next, state.Copy());
                        queue.Enqueue(next);
                    }
                    else if (previous.Join(state))
                    {
                        queue.Enqueue(next);
                    }
                }
            }
            if (context == "")
            {
                analysis.ComputeLiveness();
                Cleanups = [.. cleanups.OrderBy(p => p.Block).ThenBy(p => p.Resume!.Source)
                    .ThenBy(p => p.Resume!.ThrowSite, StringComparer.Ordinal)
                    .Select(p => new CleanupSnapshot(p.Resume!.Source, p.Resume.Reason, p.Resume.ThrowSite,
                        incoming[p].Project(p.Block, Result, [.. slots.Where(flows[p].Live.Contains)])))];
            }
            else
            {
                foreach (var p in cleanups)
                {
                    Observe(p, incoming[p], flows[p]);
                }
            }
            return exits;
        }

        private static void JoinExit<TKey>(Dictionary<TKey, Heap> exits, TKey key, Heap state) where TKey : notnull
        {
            if (exits.TryGetValue(key, out var previous))
            {
                previous.Join(state);
            }
            else
            {
                exits.Add(key, state.Copy());
            }
        }
    }
}
