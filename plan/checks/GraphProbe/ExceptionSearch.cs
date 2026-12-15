using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.FlowAnalysis;
using Microsoft.CodeAnalysis.Operations;

namespace GraphProbe;

internal sealed partial class Analysis
{
    private void Record(SearchStep step) => search.Add(step);

    private sealed partial class Frame
    {
        public sealed record Destination(Frame Owner, ControlFlowRegion Protected, int Entry);
        private sealed record Choice(Heap State, Destination? Selected);
        private sealed record Decision(Heap State, bool? Matches, bool Failed = false);

        private readonly Dictionary<IParameterSymbol, bool> constants = new(SymbolEqualityComparer.Default);
        private string MethodName => method.ToDisplayString();
        private BasicBlock current = null!;
        private Frame? caller;
        private Slot? filterException;

        // An outer filter can run code before the throwing frame unwinds.
        // The summary has no storage map for that frame's private locals.
        private bool CanSearchFilter()
        {
            for (Frame? frame = this; frame != null && frame.filterException == null; frame = frame.caller)
            {
                for (var region = frame.current.EnclosingRegion; region != null; region = region.EnclosingRegion)
                {
                    if (region.Kind == ControlFlowRegionKind.Try &&
                        region.EnclosingRegion is { Kind: ControlFlowRegionKind.TryAndCatch } group &&
                        group.NestedRegions.Any(r => r.Kind == ControlFlowRegionKind.FilterAndHandler))
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        // Search visits suspended callers before any intervening finally runs.
        // Each rejected filter passes its *output* heap to the next clause.
        private List<Choice> Search(string origin, ITypeSymbol thrown, Heap initial)
        {
            List<Choice> selected = [];
            Heap remaining = initial;
            for (Frame? owner = this; owner != null; owner = owner.caller)
            {
                for (var region = owner.current.EnclosingRegion; region != null; region = region.EnclosingRegion)
                {
                    if (region.Kind != ControlFlowRegionKind.Try ||
                        region.EnclosingRegion is not { Kind: ControlFlowRegionKind.TryAndCatch } group)
                    {
                        continue;
                    }
                    foreach (var clause in group.NestedRegions.Skip(1))
                    {
                        if (!Matches(thrown, clause.ExceptionType))
                        {
                            continue;
                        }
                        var handler = clause.Kind == ControlFlowRegionKind.Catch
                            ? clause : clause.NestedRegions.Single(r => r.Kind == ControlFlowRegionKind.Catch);
                        var target = new Destination(owner, region, handler.FirstBlockOrdinal);
                        if (clause.Kind == ControlFlowRegionKind.Catch)
                        {
                            analysis.Record(new(origin, owner.MethodName, "Catch", target.Entry));
                            selected.Add(new(remaining, target));
                            return selected;
                        }
                        var filter = clause.NestedRegions.Single(r => r.Kind == ControlFlowRegionKind.Filter);
                        var condition = owner.GraphBlock(filter.FirstBlockOrdinal);
                        if (filter.FirstBlockOrdinal != filter.LastBlockOrdinal ||
                            condition.Operations is not ([] or [ISimpleAssignmentOperation
                                { IsImplicit: true, Target: ILocalReferenceOperation, Value: ICaughtExceptionOperation }]) ||
                            condition.ConditionKind != ControlFlowConditionKind.WhenTrue ||
                            condition.ConditionalSuccessor?.Destination?.Ordinal != target.Entry ||
                            condition.BranchValue is not { } test)
                        {
                            throw new Unsupported(origin, "complex exception filter");
                        }
                        Heap? rejected = null;
                        foreach (var decision in owner.Filter(condition, test, remaining, this))
                        {
                            string result = decision.Failed ? "FilterThrew" :
                                decision.Matches switch { true => "Accept", false => "Reject", _ => "Both" };
                            analysis.Record(new(origin, owner.Location(test.Syntax), result,
                                decision.Matches == false ? null : target.Entry));
                            if (decision.Matches != false)
                            {
                                selected.Add(new(decision.State.Copy(), target));
                            }
                            if (decision.Matches != true)
                            {
                                if (rejected == null)
                                {
                                    rejected = decision.State.Copy();
                                }
                                else
                                {
                                    rejected.Join(decision.State);
                                }
                            }
                        }
                        if (rejected == null)
                        {
                            return selected;
                        }
                        remaining = rejected;
                    }
                }
            }
            selected.Add(new(remaining, null));
            return selected;
        }

        private BasicBlock GraphBlock(int ordinal) => analysis.Graph(method, site).Blocks[ordinal];

        private static bool Matches(ITypeSymbol thrown, ITypeSymbol? expected)
        {
            if (expected == null)
            {
                return true;
            }
            for (ITypeSymbol? type = thrown; type != null; type = type.BaseType)
            {
                if (SymbolEqualityComparer.Default.Equals(type, expected))
                {
                    return true;
                }
            }
            return false;
        }

        // Narrow the slot only for a checked cast of an ordinary local. An
        // incompatible 'as' returns null and leaves the input untouched.
        private References ExceptionCast(IConversionOperation cast)
        {
            if (cast is not { OperatorMethod: null, Type.TypeKind: TypeKind.Class,
                Operand: ILocalReferenceOperation { Local.RefKind: RefKind.None } local })
            {
                throw new Unsupported(Location(cast.Syntax), "unmodelled reference conversion");
            }
            var slot = Local(local.Local);
            var input = ReadLocal(slot);
            HashSet<Vertex> matches = [], rejected = [];
            foreach (var value in input.Targets)
            {
                if (!analysis.exceptionTypes.TryGetValue(value.Site, out var type))
                {
                    throw new Unsupported(Location(cast.Syntax), "unknown exception type for conversion");
                }
                (Matches(type, cast.Type) ? matches : rejected).Add(value);
            }
            if (cast.IsTryCast)
            {
                return new(matches, input.NonNull && rejected.Count == 0);
            }
            if (rejected.Count > 0)
            {
                var failure = heap.Copy();
                failure.Set(slot, new(rejected, true));
                RuntimeFault(Location(cast.Syntax) + "#cast", failure, Heap.InvalidCast);
                if (input.NonNull && matches.Count == 0)
                {
                    throw new NoContinuation();
                }
            }
            var result = new References(matches, input.NonNull);
            heap.Set(slot, result);
            return result;
        }

        private List<Decision> Filter(BasicBlock condition, IOperation test, Heap input, Frame thrower)
        {
            // Bind in the handler's frame using the thrower's pending slot.
            // A helper has its own pending slot even if it catches or throws.
            var probe = new Frame(analysis, method, site, context)
            {
                heap = input.Copy(),
                filterException = thrower.Pending,
                slots = slots,
                suspended = [.. thrower.suspended, thrower]
            };
            // The filter runs on the throwing prefix, before unwind. Link the
            // actual read sites, including those after a call in the predicate.
            // Ignore filter writes on the separate unwind edge conservatively.
            thrower.flow.Link(probe.flow, thrower.defined);
            List<Decision> outcomes = [];
            try
            {
                foreach (var binding in condition.Operations)
                {
                    probe.Evaluate(binding);
                }
                bool? matches = probe.Predicate(test);
                outcomes.Add(new(probe.heap, matches));
            }
            catch (NoContinuation)
            {
                // The predicate itself threw. Continue the original search.
            }
            foreach (var failure in probe.raised)
            {
                outcomes.Add(new(failure.State, false, true));
            }
            return outcomes;
        }

        private bool? Predicate(IOperation test)
        {
            if (test is IInvocationOperation call && call.TargetMethod.Name == nameof(ReferenceEquals) &&
                call.TargetMethod.ContainingType.SpecialType == SpecialType.System_Object)
            {
                var (left, right) = EvaluatePair(call.Arguments[0].Value, call.Arguments[1].Value);
                if (left.Targets.Contains(Heap.NullThrow) || right.Targets.Contains(Heap.NullThrow) ||
                    left.Targets.Contains(Heap.InvalidCast) || right.Targets.Contains(Heap.InvalidCast))
                {
                    return null;
                }
                if ((left.NonNull || right.NonNull) && !left.Targets.Overlaps(right.Targets))
                {
                    return false;
                }
                if (left.NonNull && right.NonNull && left.Targets.Count == 1 && left.Targets.SetEquals(right.Targets) &&
                    heap.IsSingleton(left.Targets.Single()))
                {
                    return true;
                }
                return null;
            }
            Evaluate(test);
            return test.ConstantValue is { HasValue: true, Value: bool flag } ? flag : null;
        }
    }
}
