namespace GraphProbe;

internal sealed partial class Analysis
{
    // A flow node covers one uninterrupted segment of a basic block. An
    // expanded invocation links to a fresh entry. Its normal and exceptional
    // exits link to different caller segments, even within the same block.
    private sealed class Flow
    {
        public HashSet<Slot> Live { get; } = [];
        public Dictionary<Flow, HashSet<Slot>> Predecessors { get; } = [];

        public void Link(Flow next, HashSet<Slot> defined)
        {
            if (next.Predecessors.TryGetValue(this, out var previous))
            {
                previous.IntersectWith(defined);
            }
            else
            {
                next.Predecessors.Add(this, [.. defined]);
            }
        }
    }

    private readonly List<Flow> segments = [];

    private Flow NewFlow()
    {
        var segment = new Flow();
        segments.Add(segment);
        return segment;
    }

    // Solve once, after the enclosing frames have linked all continuations.
    private void ComputeLiveness()
    {
        Queue<Flow> work = new(segments.Where(s => s.Live.Count != 0));
        HashSet<Flow> queued = [.. work];
        while (work.TryDequeue(out var next))
        {
            queued.Remove(next);
            foreach (var (before, kills) in next.Predecessors)
            {
                if (before == next)
                {
                    continue;
                }
                int previous = before.Live.Count;
                before.Live.UnionWith(next.Live.Where(s => !kills.Contains(s)));
                if (before.Live.Count != previous && queued.Add(before))
                {
                    work.Enqueue(before);
                }
            }
        }
    }

    private sealed record CalleePoint(string Context, int Block, int Source, string Reason, string? ThrowSite,
        string Route, bool InFilter);
    private sealed record Observation(CalleePoint Point, Heap State, Flow Segment, HashSet<Slot> Current,
        HashSet<Slot> Paused, HashSet<Slot> Pinned);
    private sealed record CalleeState(Heap State, HashSet<Slot> Live, HashSet<Slot> Suspended);
    private readonly List<Observation> observations = [];

    // Replay the same forward states with two policies. The baseline joins
    // caller continuations and retains every recorded suspended slot.
    private CalleeCleanup[] ProjectCallees(bool split)
    {
        Dictionary<CalleePoint, CalleeState> entries = [];
        foreach (var (point, state, segment, current, paused, pinned) in observations)
        {
            var key = split ? point : point with { Route = "" };
            HashSet<Slot> keep = split && !point.InFilter
                ? [.. pinned, .. paused.Where(segment.Live.Contains)]
                : paused;
            var live = current.Where(segment.Live.Contains);
            if (entries.TryGetValue(key, out var prior))
            {
                prior.State.Join(state);
                prior.Live.UnionWith(live);
                prior.Suspended.UnionWith(keep);
            }
            else
            {
                entries.Add(key, new(state.Copy(), [.. live], [.. keep]));
            }
        }
        return [.. entries.OrderBy(p => p.Key.Context, StringComparer.Ordinal).ThenBy(p => p.Key.Block)
            .ThenBy(p => p.Key.Source).ThenBy(p => p.Key.Reason, StringComparer.Ordinal)
            .ThenBy(p => p.Key.ThrowSite, StringComparer.Ordinal).ThenBy(p => p.Key.InFilter)
            .ThenBy(p => p.Key.Route, StringComparer.Ordinal)
            .Select(p =>
            {
                var (key, value) = p;
                var graph = value.State.Project(key.Block, new(key.Context + "result"), value.Live,
                    value.Suspended, new(key.Context + "exception"));
                return new CalleeCleanup(key.Context, new(key.Source, key.Reason, key.ThrowSite, graph),
                    key.Route, key.InFilter);
            })];
    }

    private sealed partial class Frame
    {
        private readonly Flow normalExit = analysis.NewFlow();
        private readonly Dictionary<(int Block, string Site, Destination? Selected), Flow> faultExits = [];
        private Continuation? activeRoute;

        private string HandlerName(int entry) => $"catch {context}B{entry}";

        private static string Continuations(Continuation? resume)
        {
            string path = "";
            for (; resume != null; resume = resume.Parent)
            {
                string target = resume.Selected is { } handler ? handler.Owner.HandlerName(handler.Entry) :
                    resume.ThrowSite != null ? "escape" : $"B{resume.Target}";
                string origin = resume.ThrowSite == null ? "" : $" at {resume.ThrowSite}";
                path += $"/{resume.Reason}(B{resume.Source} -> {target}{origin})";
            }
            return path;
        }

        private string Route() => filterException != null ? "Filter" :
            $"B{current.Ordinal}" + Continuations(activeRoute);

        private void Observe(Point point, Heap state, Flow segment)
        {
            var resume = point.Resume!;
            string route = string.Join(" > ", suspended.Select(f => f.Route()));
            // The same throw can reach different handlers after a filter.
            // Keep their distinct uses even when the caller block is identical.
            if (resume.Selected is { } handler)
            {
                route += " -> " + handler.Owner.HandlerName(handler.Entry);
            }
            route += Continuations(resume.Parent);
            var key = new CalleePoint(context, point.Block, resume.Source, resume.Reason, resume.ThrowSite,
                route, suspended.Any(f => f.filterException != null));
            var pinned = suspended.SelectMany(f => new[] { f.Pending, f.Result }).ToHashSet();
            var paused = suspended.SelectMany(f => f.slots).ToHashSet();
            analysis.observations.Add(new(key, state, segment, slots, paused, pinned));
        }
    }
}
