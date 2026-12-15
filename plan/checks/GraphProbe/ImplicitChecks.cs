namespace GraphProbe;

internal static partial class Checks
{
    private static void CheckImplicit(Func<string, Report> probe)
    {
        const string missing = "NullReferenceException@runtime";
        const string invalid = "InvalidCastException@runtime";
        Report Run(string name) => probe("ImplicitCases." + name);
        static void Check(bool valid, string name)
        {
            if (!valid)
            {
                throw new InvalidOperationException("Implicit exception regression in " + name);
            }
        }
        static string Via(Snapshot graph, string via) => graph.Roots.Single(r => r.Via == via).To;
        static string Static(Snapshot graph, string name) => Via(graph, "static ImplicitCases." + name);
        static string Prefix(Snapshot graph, string prefix) =>
            graph.Roots.Single(r => r.Via.StartsWith(prefix, StringComparison.Ordinal)).To;
        static Snapshot Fault(Report report, string error, bool normal = false)
        {
            var failure = report.Throws.Single();
            Check((report.Joined != null) == normal && report.Exits.Length == (normal ? 1 : 0) &&
                failure.Site.EndsWith(error == missing ? "#null" : "#cast", StringComparison.Ordinal) &&
                Via(failure.Graph, "exception") == error && Via(failure.Graph, "runtime") == error,
                failure.Site);
            return failure.Graph;
        }

        foreach (var method in new[] { "Store", "SummaryFault" })
        {
            var report = Run(method);
            var graph = Fault(report, missing);
            Check(graph.Nodes.Length == 2 && graph.Roots.Length == 3 && graph.Edges.Length == 0 &&
                graph.Candidates.Length == 0 && Static(graph, "Seen").Contains('>') &&
                (method == "Store" || report.Calls == new CallStats(1, 1, 0) && report.Throws[0].Site.Contains('>')),
                method + " RHS before failed store");
        }
        foreach (var method in new[] { "Compound", "NestedRead", "SummaryScalar" })
        {
            var report = Run(method);
            var graph = Fault(report, missing);
            Check(graph.Nodes is [missing] && graph.Roots.Length == 2 && graph.Edges.Length == 0 &&
                graph.Candidates.Length == 0 && report.Calls == (method == "SummaryScalar"
                    ? new CallStats(1, 1, 0) : new CallStats(0, 0, 0)), method + " missing receiver");
        }
        var chain = Run("NestedSites");
        var early = chain.Throws.Single(t => t.Graph.Nodes.Length == 2);
        var late = chain.Throws.Single(t => t.Graph.Nodes.Length == 3);
        Check(chain.Calls == new CallStats(1, 1, 0) && chain.Throws.Length == 2 && early.Site != late.Site &&
            chain.Throws.All(t => t.Site.EndsWith("#null", StringComparison.Ordinal) &&
                Via(t.Graph, "exception") == missing && t.Graph.Edges is [{ Via: "*" }]) &&
            early.Graph.Roots.Length == 3 && late.Graph.Roots.Length == 4 &&
            Static(late.Graph, "Seen") == Static(chain.Normal(), "Seen") &&
            Static(chain.Normal(), "Saved") == "external" &&
            chain.Normal().Edges.Contains(new Fact("external", "Node.Next", Static(late.Graph, "Seen"))),
            "nested field accesses need distinct fault locations");
        var interrupted = Run("Interrupted");
        var aborted = interrupted.Throws.Single();
        Check(interrupted.Joined == null && aborted.Graph.Nodes.Length == 2 && aborted.Graph.Roots.Length == 2 &&
            Via(aborted.Graph, "exception") == "InvalidOperationException@" + aborted.Site &&
            Static(aborted.Graph, "Seen").Contains('>') && aborted.Graph.Edges.Length == 0, "RHS exception wins");

        var captured = Run("CapturedReceiver");
        var after = Fault(captured, missing);
        var entry = captured.Cleanups.Single();
        Check(entry.Reason == "Throw" && entry.ThrowSite == captured.Throws[0].Site &&
            after.Edges is [var edge] && edge.Via == "Node.Next" && edge.To == Static(after, "Saved") &&
            Prefix(entry.Graph, "live target@") == edge.To && after.Candidates.SequenceEqual([edge.From]) &&
            entry.Graph.Candidates.SequenceEqual(after.Candidates), "saved LHS and rebound local");

        var maybe = Run("MaybeRead");
        var failed = Fault(maybe, missing, true);
        var old = Static(failed, "Saved");
        var failureEntry = maybe.Cleanups.Single(c => c.Reason == "Throw").Graph;
        Check(maybe.Cleanups.Length == 2 && failed.Candidates.Length == 0 && failureEntry.Candidates.Length == 0 &&
            Prefix(failureEntry, "live old@") == old && maybe.Normal().Candidates.SequenceEqual([old]) &&
            Via(maybe.Normal(), "return") == "external" && Static(maybe.Normal(), "Saved") == "external",
            "old assignment target on null load");
        var weak = Run("WeakRead");
        var cleared = Fault(weak, missing, true);
        Check(weak.Normal().Edges is [var possible] && possible.From == Via(weak.Normal(), "return") &&
            !weak.Normal().Candidates.Contains(possible.To) && cleared.Candidates.SequenceEqual(weak.Normal().Nodes),
            "weak null store must remove the field guarantee and keep its possible edge");

        var caught = Run("CaughtStore");
        var handled = caught.Exits.Single(e => e.Block == caught.Search.Single().Handler);
        var stored = caught.Exits.Single(e => e.Block != handled.Block);
        Check(caught.Search is [{ Result: "Accept" }] && caught.Throws.Length == 0 &&
            Static(handled, "Error") == missing && Via(handled, "return") == Static(handled, "Seen") &&
            Static(handled, "Saved") == Static(handled, "Seen") && handled.Edges.Length == 0 &&
            handled.Candidates.SequenceEqual([Via(stored, "return")]) && stored.Candidates.Length == 0 &&
            stored.Edges.SequenceEqual([new Fact(Via(stored, "return"), "Node.Next", Static(stored, "Seen"))]),
            "filter observes completed RHS");
        foreach (string method in new[] { "FilterRead", "FilterCast" })
        {
            var report = Run(method);
            var graph = report.Exits.Single();
            bool read = method == "FilterRead";
            Check(report.Search is [{ Result: "FilterThrew" }, { Result: "Catch" }] &&
                report.Search[0].Origin == report.Search[1].Origin && report.Search[1].Handler == graph.Block &&
                report.Throws.Length == 0 && Via(graph, "runtime") == (read ? missing : invalid) &&
                Static(graph, "Error") == (read ? "InvalidOperationException@" : "Exception@") + report.Search[0].Origin &&
                Via(graph, "return") == Static(graph, read ? "Seen" : "Error") &&
                graph.Candidates.Length == 0, method + " must resume original search");
        }

        var checkedCast = probe("RethrowCases.CheckedCast");
        var rejected = Fault(checkedCast, invalid);
        Check(rejected.Roots.Length == 2 && rejected.Candidates.SequenceEqual(
            ["Exception@" + checkedCast.Search.Single().Origin]), "failed conversion prevents explicit throw");
        var cast = Run("Cast");
        var bad = Fault(cast, invalid, true);
        string good = Via(cast.Normal(), "return");
        string previous = Static(bad, "Error");
        Check(good.StartsWith("InvalidOperationException@", StringComparison.Ordinal) &&
            good == Static(cast.Normal(), "Error") && cast.Normal().Candidates.Contains(previous) &&
            bad.Candidates.Contains(good) && bad.Candidates.Length == 2 && cast.Cleanups.Length == 2 &&
            Via(cast.Cleanups.Single(c => c.Reason == "Return").Graph, "pending return") == good &&
            Prefix(cast.Cleanups.Single(c => c.Reason == "Throw").Graph, "live old@") == previous,
            "split checked cast and old assignment target");
        var empty = Run("CastNull");
        Check(empty.Throws.Length == 0 && empty.Exits.Single().Nodes.Length == 0, "cast null");
        var nullable = Run("NullableCast");
        var nullOrBad = Fault(nullable, invalid, true);
        Check(nullable.Normal().Roots.Length == 0 && nullable.Normal().Nodes.Length == 1 &&
            nullable.Normal().Nodes.SequenceEqual(nullOrBad.Candidates), "null succeeds even with no compatible object");

        var write = Run("SummarySuccess");
        var success = write.Normal();
        Check(write.Calls == new CallStats(1, 1, 0) && write.Throws.Length == 0 && success.Roots.Length == 2 &&
            success.Edges.SequenceEqual([new Fact(Static(success, "Saved"), "Node.Next", Static(success, "Seen"))]),
            "summary normal store");
        var load = Run("SummaryRead");
        var loadFault = Fault(load, missing, true);
        Check(load.Calls == new CallStats(1, 1, 0) && loadFault.Roots.Length == 2 &&
            loadFault.Candidates.SequenceEqual(load.Normal().Nodes) && load.Throws[0].Site.Contains('>') &&
            Via(load.Normal(), "return") == Static(load.Normal(), "Saved") &&
            load.Normal().Edges.Single().To == Via(load.Normal(), "return"), "summary load");
        var local = Run("LocalCatch");
        Check(local.Calls == new CallStats(0, 0, 1) && local.Search is [{ Result: "Catch" }] &&
            local.Throws.Length == 0 && Static(local.Normal(), "Error") == missing &&
            Via(local.Normal(), "return").Contains('>'), "callee handler precludes straight-line replay");
        var capture = Run("SummaryCapture");
        var prefix = Fault(capture, missing);
        Check(capture.Calls == new CallStats(1, 1, 0) && prefix.Nodes.Length == 4 &&
            prefix.Edges is [var closure] && closure.From == Static(prefix, "Reader") &&
            closure.Via.StartsWith("capture ", StringComparison.Ordinal) && closure.To == Static(prefix, "Seen") &&
            prefix.Candidates.Length == 1 && !prefix.Candidates.Contains(closure.To), "capture on failed summary");

        var suspended = Run("Suspended");
        var top = suspended.Exits.Single();
        var inner = suspended.CalleeCleanups.Single(c => c.Context.Count(ch => ch == '>') == 2).Cleanup;
        var outer = suspended.CalleeCleanups.Single(c => c.Context.Count(ch => ch == '>') == 1).Cleanup;
        var cycle = Via(top, "return");
        Check(suspended.Cleanups.Length == 0 && suspended.Throws.Length == 0 &&
            inner.ThrowSite == outer.ThrowSite && outer.ThrowSite == suspended.Search.Single().Origin &&
            inner.Reason == "Throw" && outer.Reason == "Throw" && Static(top, "Error") == missing &&
            Via(inner.Graph, "exception") == missing && Via(outer.Graph, "exception") == missing &&
            inner.Graph.Edges.SequenceEqual([new Fact(cycle, "Node.Next", cycle)]) &&
            inner.Graph.Candidates.Length == 0 && outer.Graph.Candidates.Length == 0 &&
            Prefix(inner.Graph, "suspended old@") == cycle && Prefix(outer.Graph, "suspended old@") == cycle &&
            inner.Graph.Roots.Single(r => r.Via.Contains(">middle@", StringComparison.Ordinal)).To == Static(top, "Saved") &&
            Prefix(outer.Graph, "live ") == Static(top, "Saved") && Static(outer.Graph, "Seen") == Static(top, "Seen"),
            "two suspended frames");
        foreach (var method in new[] { "PendingStore", "ReassignedStore", "PendingArgument" })
        {
            var report = Run(method);
            var during = report.CalleeCleanups.Single().Cleanup.Graph;
            var exit = report.Exits.Single();
            var saved = Prefix(during, method == "PendingArgument" ? "suspended argument " : "suspended receiver ");
            string value = Via(during, "pending return");
            Check(report.Throws.Length == 0 && during.Candidates.Length == 0 && during.Edges.Single().To == value &&
                during.Edges[0].From != saved && exit.Edges.Contains(new Fact(saved, "Node.Next", value)) &&
                (method == "ReassignedStore" ? exit.Candidates.SequenceEqual([saved]) &&
                    Prefix(during, "suspended holder@") == Via(exit, "return") : saved == Via(exit, "return")) &&
                (method == "PendingStore" || during.Roots.Count(r => r.To == saved) == 1), method);
        }
        var pending = Run("PendingExit");
        var both = pending.CalleeCleanups.Single().Cleanup.Graph;
        Check(both.Roots.Length == 3 && both.Candidates.Length == 0 &&
            Via(both, "pending return") == Static(pending.Normal(), "Saved") &&
            Via(both, "suspended result") == Via(pending.Normal(), "return") &&
            Via(both, "suspended exception") == Via(pending.Throws.Single().Graph, "exception"),
            "suspended return and exception");
        var rethrow = Run("PendingRethrow");
        var held = rethrow.CalleeCleanups.Single().Cleanup.Graph;
        var original = Via(rethrow.Throws.Single().Graph, "exception");
        Check(rethrow.Joined == null && held.Candidates.Length == 0 && Prefix(held, "suspended caught B") == original &&
            Static(held, "Error") != original && held.Roots.Count(r => r.To == original) == 1,
            "original in suspended catch");
        var filter = Run("SuspendedFilter");
        var evaluating = filter.CalleeCleanups.Single(c => c.Cleanup.Reason == "Return").Cleanup.Graph;
        var throwing = filter.CalleeCleanups.Single(c => c.Cleanup.Reason == "Throw");
        var unwinding = throwing.Cleanup.Graph;
        string savedException = Via(evaluating, "suspended " + throwing.Context + "exception");
        string middle = Prefix(evaluating, "suspended " + throwing.Context + "middle@");
        Check(filter.Search is [{ Result: "Reject" }, { Result: "Catch" }] && filter.Throws.Length == 0 &&
            evaluating.Roots.Length == 4 && evaluating.Candidates.Length == 0 &&
            savedException == Via(unwinding, "exception") && savedException == Static(filter.Normal(), "Error") &&
            middle == Prefix(unwinding, "live ") && middle == Via(filter.Normal(), "return") &&
            unwinding.Candidates.Length == 2 && unwinding.Candidates.Contains(Prefix(evaluating, "suspended operand ")) &&
            unwinding.Candidates.Contains(Via(evaluating, "pending return")), "cleanup during caller filter");
        var boundary = Run("SummaryFilter");
        var paused = boundary.CalleeCleanups.Single().Cleanup.Graph;
        var localValue = paused.Roots.Single(r => r.Via.Contains(">value@", StringComparison.Ordinal));
        Check(boundary.Calls == new CallStats(1, 0, 2) && boundary.Throws.Length == 0 &&
            boundary.Search is [{ Result: "Reject" }, { Result: "Catch" }] && paused.Candidates.Length == 0 &&
            localValue.Via.StartsWith("suspended ", StringComparison.Ordinal) &&
            paused.Roots.Single(r => r.Via.EndsWith(">exception", StringComparison.Ordinal)).To == missing &&
            Via(boundary.Normal(), "return") == Static(boundary.Normal(), "Seen") &&
            Static(boundary.Normal(), "Error") == missing && boundary.Normal().Candidates.Contains(localValue.To),
            "summary fallback preserves the thrower's slots during a filter");
        Console.WriteLine("Implicit PASS: access order, checked cast, filters, summary prefixes, suspended roots");
    }
}
