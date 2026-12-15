namespace GraphProbe;

internal static partial class Checks
{
    private static void CheckPair(Func<string, Report> probe)
    {
        foreach (string name in new[] { "Temporary", "Window", "Growth", "SparseWindow", "EarlyWindow", "FaultWindow", "RecoverWindow" })
        {
            var report = probe("ResumeCases." + name);
            var entry = report.ResumeCleanups.Single(p => p.Cleanup.Reason == "Return").Cleanup.Graph;
            var exit = report.Normal();
            var latest = entry.Roots.Single(r => r.Via == "pending return").To;
            string previous = latest + "#previous", older = latest + "#older";
            Fact Next(string from, string to) => new(from, "Node.Next", to);
            if (name == "RecoverWindow")
            {
                var fault = report.ResumeCleanups.Single(p => p.Cleanup.Reason == "Throw").Cleanup.Graph;
                string seed = entry.Nodes.Single(id => !id.Contains('>'));
                var kept = entry.Roots.Where(r => r.Via.StartsWith("suspended previous@", StringComparison.Ordinal))
                    .Select(r => r.To).ToHashSet();
                if (!kept.SetEquals([seed, previous, older]) || entry.Candidates.Contains(older) ||
                    fault.Candidates.Contains(older) || !fault.Candidates.Contains(latest) ||
                    exit.Candidates.SequenceEqual(exit.Nodes))
                {
                    throw new InvalidOperationException("In-loop recovery failed to retain older committed instance");
                }
                continue;
            }
            bool valid = name switch
            {
                "Temporary" => entry.Candidates.ToHashSet().SetEquals([previous, older]) &&
                    entry.Roots.Length == 1 && entry.Edges.Contains(Next(previous, previous)),
                "Window" or "SparseWindow" or "EarlyWindow" or "FaultWindow" =>
                    entry.Candidates.SequenceEqual([older]) && entry.Roots.Length == 3 &&
                    entry.Roots.Where(r => r.Via.StartsWith("suspended previous@", StringComparison.Ordinal))
                        .Select(r => r.To).ToHashSet().SetEquals([previous, entry.Nodes.Single(id => !id.Contains('>'))]) &&
                    entry.Edges.Contains(Next(previous, previous)) &&
                    (name != "EarlyWindow" || report.Exits.Length == 2 &&
                        report.Exits.All(e => e.Roots.Length == 0 && e.Nodes.SequenceEqual(e.Candidates))),
                "Growth" => entry.Candidates.Length == 0 && exit.Candidates.Length == 0 &&
                    entry.Roots.Contains(new Fact("root", "static ResumeCases.Seen", previous)) &&
                    entry.Edges.Contains(Next(previous, older)) &&
                    exit.Edges.ToHashSet().SetEquals([Next(latest, previous), Next(previous, older), Next(older, older)]),
                _ => false
            };
            if (name == "FaultWindow")
            {
                var fault = report.ResumeCleanups.Single(p => p.Cleanup.Reason == "Throw").Cleanup.Graph;
                valid &= report.Exits.Length == 2 && fault.Roots.Length == 3 &&
                    fault.Roots.Any(r => r.Via == "exception" && r.To.StartsWith("InvalidOperationException@", StringComparison.Ordinal)) &&
                    fault.Candidates.ToHashSet().SetEquals([latest, older]) &&
                    exit.Nodes.SequenceEqual(fault.Nodes) && exit.Nodes.SequenceEqual(exit.Candidates);
            }
            if (!valid || entry.Edges.Length != 3 || !entry.Edges.Contains(Next(older, older)) ||
                !entry.Edges.Contains(Next(latest, latest)) ||
                name != "FaultWindow" && !entry.Nodes.SequenceEqual(exit.Nodes) ||
                name != "Growth" && !exit.Nodes.SequenceEqual(exit.Candidates))
            {
                throw new InvalidOperationException($"Previous instance regression in {name}");
            }
        }
        Console.WriteLine("Pair PASS: older cycles eligible in Temporary, Window and sparse/early/fault variants, growing and in-loop recovery retained");
    }

    // Every partition refines exactly one baseline point. A baseline candidate
    // present on this route must still be a candidate on the smaller graph.
    private static void CheckProjection(string method, Report report)
    {
        static (string, int, int, string, string?, bool) Key(CalleeCleanup point) =>
            (point.Context, point.Cleanup.Graph.Block, point.Cleanup.Source, point.Cleanup.Reason,
                point.Cleanup.ThrowSite, point.InFilter);

        var baseline = report.CalleeCleanups.ToDictionary(Key, p => p.Cleanup.Graph);
        var routes = report.ResumeCleanups.ToLookup(Key);
        if (baseline.Count != routes.Count || baseline.Keys.Any(k => !routes.Contains(k)))
        {
            throw new InvalidOperationException($"Missing cleanup partition in {method}");
        }
        foreach (var (key, graph) in baseline)
        {
            var parts = routes[key].Select(r => r.Cleanup.Graph);
            if (graph.Nodes.Except(parts.SelectMany(p => p.Nodes)).Any() ||
                graph.Edges.Except(parts.SelectMany(p => p.Edges)).Any())
            {
                throw new InvalidOperationException($"Lost forward state in {method} at {key}");
            }
        }
        foreach (var point in report.ResumeCleanups)
        {
            var before = baseline[Key(point)];
            var after = point.Cleanup.Graph;
            if (point.Route.Length == 0 || after.Nodes.Except(before.Nodes).Any() ||
                after.Roots.Except(before.Roots).Any() || after.Edges.Except(before.Edges).Any() ||
                before.Candidates.Intersect(after.Nodes).Except(after.Candidates).Any())
            {
                throw new InvalidOperationException($"Inconsistent cleanup projection in {method} at {point.Route}");
            }
        }
    }

    private static void CheckResume(Func<string, bool, Report> probe)
    {
        static void Check(bool valid, string name)
        {
            if (!valid)
            {
                throw new InvalidOperationException("Resume regression in " + name);
            }
        }
        static string Via(Snapshot graph, string name) => graph.Roots.Single(r => r.Via == name).To;
        static string Suspended(Snapshot graph, string name) =>
            graph.Roots.SingleOrDefault(r => r.Via.StartsWith("suspended " + name, StringComparison.Ordinal))?.To
                ?? throw new InvalidOperationException($"Missing suspended {name} in cleanup B{graph.Block}");
        static Snapshot During(Report report) => report.ResumeCleanups.Single().Cleanup.Graph;
        static string Pending(Snapshot graph) => Via(graph, "pending return");
        static string Returned(Snapshot graph) => Via(graph, "return");
        static Fact Next(string from, string to) => new(from, "Node.Next", to);

        foreach (bool recent in new[] { true, false })
        {
            Report Run(string method) => probe("ResumeCases." + method, recent);
            Report Prior(string method) => probe("ImplicitCases." + method, recent);

            foreach (string name in new[] { "PendingStore", "ReassignedStore", "PendingArgument" })
            {
                var report = Prior(name);
                var graph = During(report);
                var exit = report.Normal();
                var saved = Suspended(graph, name == "PendingArgument" ? "argument " : "receiver ");
                var edge = graph.Edges.Single();
                Check(graph.Roots.Length == (name == "PendingArgument" ? 2 : 3) &&
                    edge == Next(edge.From, Pending(graph)) && saved != edge.From &&
                    exit.Edges.Contains(Next(saved, edge.To)) &&
                    (name == "ReassignedStore"
                        ? graph.Candidates.Length == 0 && Suspended(graph, "holder@") == edge.From &&
                          Returned(exit) == edge.From && exit.Candidates.SequenceEqual([saved])
                        : graph.Candidates.SequenceEqual([edge.From]) && Returned(exit) == saved &&
                          (name != "PendingStore" || Suspended(graph, "holder@") == saved &&
                           report.CalleeCleanups.Single().Cleanup.Graph.Roots.Length == 6)), name);
            }

            var pending = Prior("PendingExit");
            var returning = pending.ResumeCleanups.Single(p => p.Route.Contains("/Return(")).Cleanup.Graph;
            var raising = pending.ResumeCleanups.Single(p => p.Route.Contains("/Throw(")).Cleanup.Graph;
            Check(pending.ResumeCleanups.Length == 2 && returning.Roots.Length == 2 && raising.Roots.Length == 2 &&
                returning.Nodes.Length == 2 && raising.Nodes.Length == 2 &&
                Pending(returning) == Pending(raising) && Pending(raising) == Via(pending.Normal(), "static ImplicitCases.Saved") &&
                Suspended(returning, "result") == Returned(pending.Normal()) &&
                Suspended(raising, "exception") == Via(pending.Throws.Single().Graph, "exception"), "PendingExit");
            var rethrow = Prior("PendingRethrow");
            var original = During(rethrow);
            Check(original.Roots.Length == 3 && original.Candidates.Length == 0 &&
                Suspended(original, "caught B") == Via(rethrow.Throws.Single().Graph, "exception") &&
                Suspended(original, "caught B") != Via(original, "static ImplicitCases.Error"), "PendingRethrow");

            var stack = Prior("Suspended");
            var inner = stack.ResumeCleanups.Single(p => p.Context.Count(c => c == '>') == 2).Cleanup.Graph;
            var outer = stack.ResumeCleanups.Single(p => p.Context.Count(c => c == '>') == 1);
            string old = Returned(stack.Normal());
            Check(inner.Candidates.Length == 0 && outer.Cleanup.Graph.Candidates.Length == 0 &&
                inner.Edges.SequenceEqual([Next(old, old)]) && Suspended(inner, "old@") == old &&
                Suspended(outer.Cleanup.Graph, "old@") == old &&
                Suspended(inner, outer.Context + "middle@") == Via(stack.Normal(), "static ImplicitCases.Saved"),
                "Suspended");
            foreach (string name in new[] { "SuspendedFilter", "SummaryFilter" })
            {
                var report = Prior(name);
                var probePoint = report.ResumeCleanups.Single(p => p.InFilter);
                var baseline = report.CalleeCleanups.Single(p => p.Context == probePoint.Context);
                Check(probePoint.Cleanup.Graph.Roots.SequenceEqual(baseline.Cleanup.Graph.Roots) &&
                    probePoint.Cleanup.Graph.Candidates.Length == 0, name + " filter fallback");
            }

            var interrupted = probe("CleanupCases.AlwaysThrows", recent);
            var replacement = interrupted.Throws.Single().Graph;
            Check(interrupted.ResumeCleanups.Length == 2 && interrupted.ResumeCleanups.All(p =>
                Suspended(p.Cleanup.Graph, "item@") == Via(replacement, "static CleanupCases.Saved")) &&
                replacement.Candidates.Contains(Pending(interrupted.ResumeCleanups.Single(p =>
                    p.Cleanup.Reason == "Return").Cleanup.Graph)), "throw from cleanup cancels assignment");

            var calls = Run("Consecutive");
            var first = calls.ResumeCleanups.Single(p => p.Cleanup.Graph.Edges.Length == 0);
            var second = calls.ResumeCleanups.Single(p => p.Cleanup.Graph.Edges.Length == 1);
            var a = first.Cleanup.Graph;
            var b = second.Cleanup.Graph;
            Check(first.Context != second.Context && first.Route == second.Route &&
                a.Roots.Length == 2 && a.Candidates.Length == 0 && b.Roots.Length == 1 &&
                b.Edges.Single() == Next(Pending(a), Suspended(a, "item@")) && Pending(b) == Returned(calls.Normal()) &&
                b.Candidates.ToHashSet().SetEquals(a.Nodes), "Consecutive");

            var replace = Run("Replace");
            var success = replace.ResumeCleanups.Single(p => p.Cleanup.Reason == "Return").Cleanup.Graph;
            var failure = replace.ResumeCleanups.Single(p => p.Cleanup.Reason == "Throw").Cleanup.Graph;
            Check(success.Roots.Length == 1 && success.Candidates.SequenceEqual([Suspended(failure, "item@")]) &&
                failure.Roots.Length == 2 && failure.Candidates.Length == 0 &&
                Via(failure, "exception") == Via(replace.Normal(), "static ResumeCases.Error") &&
                replace.Normal().Roots.Where(r => r.Via == "return").Select(r => r.To).ToHashSet()
                    .SetEquals([Pending(success), Suspended(failure, "item@")]), "Replace");

            var routes = Run("FilterRoute");
            Check(routes.Search is [{ Result: "Both" }, { Result: "Catch" }] &&
                routes.CalleeCleanups.Single().Cleanup.Graph.Candidates.Length == 0 &&
                routes.ResumeCleanups.Length == 2 && routes.Exits.Length == 2, "FilterRoute split");
            foreach (var handler in routes.Search)
            {
                var graph = routes.ResumeCleanups.Single(p => p.Route.EndsWith($" -> catch B{handler.Handler}",
                    StringComparison.Ordinal)).Cleanup.Graph;
                var kept = routes.Exits.Single(e => e.Block == handler.Handler);
                var other = routes.Exits.Single(e => e.Block != handler.Handler);
                Check(graph.Roots.Length == 2 && Via(graph, "exception") == "InvalidOperationException@" + handler.Origin &&
                    Suspended(graph, handler.Result == "Both" ? "first@" : "second@") == Returned(kept) &&
                    graph.Candidates.SequenceEqual([Returned(other)]), "FilterRoute handler");
            }
            var filter = Run("FilterOnly");
            Check(filter.Search is [{ Result: "Accept" }] && During(filter).Candidates.Length == 0 &&
                Suspended(During(filter), "token@") == Via(filter.Normal(), "static ResumeCases.Seen") &&
                filter.Normal().Candidates.SequenceEqual([Pending(During(filter))]), "FilterOnly");
            var operand = Run("Operand");
            var pair = During(operand);
            Check(pair.Roots.Length == 2 && pair.Candidates.Length == 0 &&
                Suspended(pair, "operand ") != Pending(pair) &&
                operand.Normal().Candidates.ToHashSet().SetEquals([Suspended(pair, "operand "), Pending(pair)]), "Operand");
            var back = During(Run("BackEdge"));
            Check(back.Roots.Length == 2 && Suspended(back, "counter@") != Pending(back) &&
                back.Candidates.SequenceEqual(recent ? [Pending(back) + "#older"] : Array.Empty<string>()), "BackEdge");

            foreach (string name in new[] { "Temporary", "Window", "Growth", "SparseWindow", "EarlyWindow", "FaultWindow", "RecoverWindow" })
            {
                var report = Run(name);
                var entry = report.ResumeCleanups.Single(p => p.Cleanup.Reason == "Return").Cleanup.Graph;
                var exit = report.Normal();
                var latest = Pending(entry);
                var earlier = recent ? latest + "#older" : latest;
                Check(entry.Edges.ToHashSet().SetEquals([Next(latest, latest), Next(earlier, earlier)]) &&
                    report.Throws.Length == 0, name + " cycles");
                if (name == "RecoverWindow")
                {
                    var fault = report.ResumeCleanups.Single(p => p.Cleanup.Reason == "Throw").Cleanup.Graph;
                    Check(!entry.Candidates.Contains(earlier) && !fault.Candidates.Contains(earlier) &&
                        fault.Candidates.Contains(latest) == recent && !exit.Candidates.SequenceEqual(exit.Nodes),
                        "RecoverWindow");
                    continue;
                }
                if (name == "FaultWindow")
                {
                    var fault = report.ResumeCleanups.Single(p => p.Cleanup.Reason == "Throw").Cleanup.Graph;
                    var seed = entry.Nodes.Single(id => !id.Contains('>'));
                    Check(entry.Candidates.Length == 0 && entry.Roots.Length == 3 &&
                        fault.Roots.Length == 3 &&
                        fault.Candidates.SequenceEqual(recent ? [latest] : Array.Empty<string>()) &&
                        fault.Roots.Where(r => r.Via.StartsWith("suspended previous@", StringComparison.Ordinal))
                            .Select(r => r.To).ToHashSet().SetEquals([seed, earlier]) &&
                        exit.Roots.Length == 0 && exit.Candidates.SequenceEqual(exit.Nodes) &&
                        exit.Nodes.SequenceEqual(fault.Nodes), "FaultWindow");
                    continue;
                }
                Check(exit.Nodes.SequenceEqual(entry.Nodes), name + " exit nodes");
                if (name == "Growth")
                {
                    Check(Via(entry, "static ResumeCases.Seen") == earlier &&
                        Via(exit, "static ResumeCases.Seen") == latest && entry.Candidates.Length == 0 &&
                        exit.Candidates.Length == 0 && exit.Edges.ToHashSet().SetEquals(
                            [Next(latest, earlier), Next(earlier, earlier)]), "Growth");
                    continue;
                }
                Check(exit.Roots.Length == 0 && exit.Candidates.SequenceEqual(exit.Nodes) &&
                    (name != "EarlyWindow" || report.Exits.Length == 2), name + " exit");
                if (name is "Window" or "SparseWindow" or "EarlyWindow")
                {
                    var seed = entry.Nodes.Single(id => !id.Contains('>'));
                    Check(entry.Candidates.Length == 0 && entry.Roots.Length == 3 &&
                        entry.Roots.Where(r => r.Via.StartsWith("suspended previous@", StringComparison.Ordinal))
                            .Select(r => r.To).ToHashSet().SetEquals([seed, earlier]), name);
                }
                else
                {
                    Check(entry.Roots.Length == 1 &&
                        entry.Candidates.SequenceEqual(recent ? [earlier] : Array.Empty<string>()), "Temporary");
                }
            }
        }
        Console.WriteLine("Resume PASS: PendingStore roots=6->3, split exits and handlers, filter reads, loops");
    }
}
