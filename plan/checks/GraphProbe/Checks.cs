namespace GraphProbe;

// These assertions inspect individual paths, not just aggregate candidate counts.
internal static partial class Checks
{
    private static Snapshot Normal(this Report report) =>
        report.Joined ?? throw new InvalidOperationException("Expected normal exit");

    public static void Run(Func<string, AllocationMode, CallMode, Report> analyze)
    {
        static void Require(bool condition, string caseName)
        {
            if (!condition)
            {
                throw new InvalidOperationException($"Graph regression in {caseName}");
            }
        }

        static bool Same(Snapshot a, Snapshot b) =>
            a.Block == b.Block && a.Nodes.SequenceEqual(b.Nodes) && a.Roots.SequenceEqual(b.Roots) &&
            a.Edges.SequenceEqual(b.Edges) && a.Candidates.SequenceEqual(b.Candidates);

        static bool SameCleanup(CleanupSnapshot a, CleanupSnapshot b) =>
            a.Source == b.Source && a.Reason == b.Reason && a.ThrowSite == b.ThrowSite && Same(a.Graph, b.Graph);

        static bool SameCallees(CalleeCleanup[] a, CalleeCleanup[] b) =>
            a.Length == b.Length && a.Zip(b).All(p => p.First.Context == p.Second.Context &&
                p.First.Route == p.Second.Route && p.First.InFilter == p.Second.InFilter &&
                SameCleanup(p.First.Cleanup, p.Second.Cleanup));

        static bool Compare(Report a, Report b, Func<Snapshot, Snapshot, bool> match) =>
            a.Search.SequenceEqual(b.Search) &&
            a.Exits.Length == b.Exits.Length && a.Exits.Zip(b.Exits).All(p => match(p.First, p.Second)) &&
            (a.Joined == null ? b.Joined == null : b.Joined != null && match(a.Joined, b.Joined)) &&
            a.Throws.Length == b.Throws.Length && a.Throws.Zip(b.Throws).All(p =>
                p.First.Site == p.Second.Site && Same(p.First.Graph, p.Second.Graph)) &&
            a.Cleanups.Length == b.Cleanups.Length && a.Cleanups.Zip(b.Cleanups).All(p => SameCleanup(p.First, p.Second)) &&
            SameCallees(a.CalleeCleanups, b.CalleeCleanups) && SameCallees(a.ResumeCleanups, b.ResumeCleanups);

        static bool OnlyTransientEdgeRemoved(Snapshot actual, Snapshot before)
        {
            var added = actual.Candidates.Except(before.Candidates).ToArray();
            return added is [var child] && child.Contains('>') &&
                before.Candidates.All(actual.Candidates.Contains) &&
                actual.Block == before.Block && actual.Nodes.SequenceEqual(before.Nodes) &&
                actual.Roots.SequenceEqual(before.Roots) &&
                before.Edges.Any(e => e.To == child) &&
                actual.Edges.SequenceEqual(before.Edges.Where(e => e.To != child));
        }

        Dictionary<(string, AllocationMode), Report> compared = [];
        int diagnostics = 0, refined = 0;
        Report Probe(string method, bool recent = true) =>
            CompareModes(method, recent ? AllocationMode.Recent : AllocationMode.Site);

        Report CompareModes(string method, AllocationMode allocation)
        {
            if (compared.TryGetValue((method, allocation), out var cached))
            {
                return cached;
            }
            var baseline = analyze(method, allocation, CallMode.Inline);
            var ordered = analyze(method, allocation, CallMode.Ordered);
            var actual = analyze(method, allocation, CallMode.Refined);
            Require(Compare(ordered, baseline, Same), $"summary vs expansion for {method} ({allocation})");
            Require(baseline.Calls.Applied == 0 && baseline.Calls.Built == 0, "inline mode");
            bool improves = method is "SummaryCases.SameChoice" or "SummaryCases.SameExternal"
                or "SummaryCases.PreserveOther" or "InstanceCases.SameReceiverAndArgument";
            bool Expected(Snapshot a, Snapshot b) => improves ? OnlyTransientEdgeRemoved(a, b) : Same(a, b);
            Require(Compare(actual, ordered, Expected), $"alias refinement for {method} ({allocation})");
            CheckProjection(method, actual);
            if (improves)
            {
                refined++;
            }
            compared.Add((method, allocation), actual);
            return actual;
        }

        void Reject(string method, string reason)
        {
            foreach (var allocation in Enum.GetValues<AllocationMode>())
            {
                string? baseline = null;
                foreach (var mode in Enum.GetValues<CallMode>())
                {
                    try
                    {
                        analyze(method, allocation, mode);
                    }
                    catch (Unsupported error) when (error.Message.Contains(reason, StringComparison.Ordinal))
                    {
                        baseline ??= error.Message;
                        Require(error.Message == baseline, $"diagnostic for {method}");
                        continue;
                    }
                    throw new InvalidOperationException($"Expected diagnostic for {method}");
                }
                diagnostics++;
            }
        }

        static string Returned(Snapshot graph) => graph.Roots.Single(r => r.Via == "return").To;
        static string Captured(Snapshot graph) => graph.Edges.Single(e => e.From == Returned(graph)
            && e.Via.StartsWith("capture ", StringComparison.Ordinal)).To;

        var local = Probe("CycleCase.Run").Normal();
        Require(local.Roots.Length == 0 && local.Edges is [{ Via: "Node.Next" } loop] &&
            loop.From == loop.To && local.Candidates.SequenceEqual([loop.To]), "self cycle");

        var save = Probe("EscapeCase.Save").Normal();
        Require(save.Roots.Length == 2 && save.Candidates.Length == 0 &&
            save.Roots.Single(r => r.Via == "static EscapeCase.saved").To == Captured(save), "static and delegate");

        var clear = Probe("GraphCases.ReturnReader").Normal();
        Require(clear.Roots.Length == 1 && clear.Candidates.Length == 0 &&
            clear.Edges.Any(e => e.From == Captured(clear) && e.To == e.From), "cleared static");

        var capture = Probe("GraphCases.ReplaceCapture").Normal();
        Require(capture.Nodes.Length == 3 && capture.Candidates.Length == 1 &&
            !capture.Candidates.Contains(Captured(capture)), "captured slot update");

        var alias = Probe("GraphCases.ClearAlias").Normal();
        Require(alias.Edges.Length == 0 && alias.Candidates.Length == 1 &&
            !alias.Candidates.Contains(Returned(alias)), "single receiver");

        var choice = Probe("GraphCases.ClearChosen").Normal();
        Require(choice.Edges is [{ Via: "Node.Next" } possible] && possible.From == Returned(choice) &&
            choice.Candidates.Length == 1 && !choice.Candidates.Contains(possible.To), "multiple receivers");

        var split = Probe("GraphCases.CrossedPaths", true);
        Require(split.Normal().Candidates.Length == 0 && split.Exits.Length == 2 &&
            split.Exits.All(e => e.Candidates.Length == 2 && e.Candidates.Contains(e.Edges.Single().To)
                && !e.Candidates.Contains(Returned(e))), "distinct returns");

        var calls = Probe("GraphCases.TwoCalls").Normal();
        Require(calls.Nodes.Length == 2 && calls.Edges.Single().To == Returned(calls) &&
            calls.Candidates.SequenceEqual([calls.Edges.Single().From]), "two factory calls");

        var site = Probe("GraphCases.DetachChain", false).Normal();
        var recent = Probe("GraphCases.DetachChain").Normal();
        Require(site.Nodes.Length == 1 && site.Candidates.Length == 0 && recent.Nodes.Length == 2 &&
            recent.Candidates.SequenceEqual([Returned(recent) + "#older"]), "latest instance");

        var keep = Probe("GraphCases.KeepFirst").Normal();
        Require(keep.Roots.Length == 2 && keep.Edges is [{ Via: "Node.Next" } edge] &&
            edge.From.EndsWith("#older", StringComparison.Ordinal) && keep.Roots.Any(r => r.To == edge.From) &&
            edge.To.EndsWith("#older", StringComparison.Ordinal) && !keep.Candidates.Contains(edge.To),
            "older instance retains its payload");

        var inputs = Probe("GraphCases.WriteInputs").Normal();
        Require(inputs.Roots.Single().To == "external" && inputs.Candidates.Length == 0 &&
            inputs.Edges.Any(e => e is { From: "external", Via: "Node.Next" } && e.To != "external"),
            "different external receivers");

        var same = Probe("GraphCases.SameInput").Normal();
        Require(same.Edges.Length == 0 && same.Candidates.Length == 1 &&
            !same.Candidates.Contains(Returned(same)), "same actual argument twice");

        var cache = Probe("GraphCases.StoreThroughCache").Exits.Single(exit =>
            exit.Edges.Any(e => e is { From: "external", Via: "Node.Next" }));
        Require(cache.Roots.Single().To == "external" && cache.Candidates.Length == 1 &&
            !cache.Candidates.Contains(cache.Edges.Single(e => e is { From: "external", Via: "Node.Next" }).To),
            "static write on one branch only");

        Reject("EscapeCase.ChangeAndClear", "unknown caller value");
        Reject("GraphCases.UnknownCall", "unmodelled call");
        Reject("ImplicitCases.UnknownCast", "unknown exception type for conversion");
        Reject("CleanupCases.OtherException", "unmodelled throw operand");
        Reject("SummaryCases.Recursive", "recursive call");
        Reject("SummaryCases.CallsUnknown", "unmodelled call");
        Reject("SummaryCases.RepeatReader", "repeated closure creation");
        Reject("InstanceCases.RejectCarrier", "unknown caller value");

        var mixed = Probe("SummaryCases.MixedAliases");
        Require(mixed.Calls == new CallStats(1, 2, 0) && mixed.Normal().Candidates.Length == 2 &&
            mixed.Normal().Edges is [{ Via: "Node.Next" } retained] &&
            retained.From == Returned(mixed.Normal()) && !mixed.Normal().Candidates.Contains(retained.To),
            "reusing an effect with different aliases");

        var ambiguous = Probe("SummaryCases.Ambiguous");
        Require(ambiguous.Calls.Built == 1 && ambiguous.Normal().Edges.Single().From == Returned(ambiguous.Normal()) &&
            ambiguous.Normal().Candidates.Length == 1, "weak update through parameter");

        var chosen = Probe("SummaryCases.SameChoice").Normal();
        Require(chosen.Nodes.Length == 3 && chosen.Roots.Length == 2 &&
            chosen.Roots.All(r => r.Via == "return") && chosen.Edges.Length == 0 && chosen.Candidates.Length == 1,
            "two reads of the same chosen receiver");
        var external = Probe("SummaryCases.SameExternal").Normal();
        Require(external.Edges is [{ Via: "*" }] && external.Candidates.Length == 1,
            "definite alias without singleton");
        var preserve = Probe("SummaryCases.PreserveOther").Normal();
        Require(preserve.Candidates.Length == 1 &&
            preserve.Edges.Single(e => e.Via == "Node.Next") is { From: "external" } old &&
            !old.To.Contains('>'),
            "a prior edge from a different external object must survive");
        var separate = Probe("SummaryCases.SeparateInputs").Normal();
        Require(separate.Candidates.Length == 0 && separate.Edges.Single(e => e.Via == "Node.Next").From == "external",
            "equal may-sets are insufficient");
        var reassigned = Probe("SummaryCases.ReassignedArgument").Normal();
        Require(reassigned.Edges.Single().From == Returned(reassigned) && reassigned.Candidates.Length == 1,
            "argument changes the receiver");
        var observe = Probe("SummaryCases.ObserveBeforeClear").Normal();
        Require(observe.Candidates.Length == 0 && observe.Roots.Any(r => r.Via == "return" && r.To != "external"),
            "a read observes the intermediate store");
        var rebound = Probe("SummaryCases.ReboundReceiver").Normal();
        string next = rebound.Edges.Single(e => e.From == Returned(rebound)).To;
        Require(rebound.Nodes.Length == 3 && rebound.Candidates.Length == 0 && rebound.Edges.Any(e => e.From == next),
            "initializer assigns through original receiver");
        var readers = Probe("SummaryCases.PairReaders");
        var captures = readers.Normal().Edges.Where(e => e.Via.StartsWith("capture ", StringComparison.Ordinal)).ToArray();
        Require(readers.Calls == new CallStats(1, 2, 0) && readers.Normal().Candidates.Length == 4 &&
            captures.Length == 2 && captures[0].To != captures[1].To &&
            readers.Normal().Edges.Single(e => e.Via == "Node.Next").From == Returned(readers.Normal()),
            "each factory call exports its own updated capture");
        var before = Probe("SummaryCases.ReadBeforeClear");
        Require(before.Calls.Applied == 1 && before.Normal().Edges.Length == 0 &&
            before.Normal().Candidates.Length == 1 && !before.Normal().Candidates.Contains(Returned(before.Normal())),
            "snapshot of field before clear");
        var after = Probe("SummaryCases.ReadAfterClear");
        Require(after.Calls == new CallStats(1, 2, 0) && after.Normal().Roots.Length == 1 &&
            after.Normal().Edges.Single().To == Returned(after.Normal()) && after.Normal().Candidates.Length == 3,
            "field read after clear");

        var named = Probe("SummaryCases.NamedArguments");
        Require(named.Calls == new CallStats(2, 3, 0) && named.Normal().Candidates.Length == 0 &&
            named.Normal().Roots.Single(r => r.Via == "static SummaryCases.saved").To != Returned(named.Normal()),
            "named argument order and parameter binding");
        var exchange = Probe("SummaryCases.ExchangeTwice");
        Require(exchange.Calls == new CallStats(1, 2, 0) && Returned(exchange.Normal()) != "external" &&
            exchange.Normal().Roots.All(r => !r.Via.StartsWith("static ", StringComparison.Ordinal)),
            "static load before overwrite");

        var loopCalls = Probe("SummaryCases.LoopCalls");
        string older = Returned(loopCalls.Normal()) + "#older";
        Require(loopCalls.Calls is { Built: 1, Applied: > 1, Expanded: 0 } &&
            loopCalls.Normal().Candidates.SequenceEqual([older]) &&
            loopCalls.Normal().Edges.SequenceEqual([new Fact(older, "Node.Next", older)]) &&
            Probe("SummaryCases.LoopCalls", false).Normal().Candidates.Length == 0, "repeated allocation in callee");
        var conditional = Probe("SummaryCases.ConditionalClear");
        Require(conditional.Calls == new CallStats(0, 0, 1) && conditional.Normal().Candidates.Length == 0 &&
            conditional.Normal().Edges.Single().From == Returned(conditional.Normal()), "conditional fallback");
        Require(Probe("GraphCases.ReturnReader").Calls == new CallStats(1, 1, 1),
            "summary and fallback in same caller");
        Require(Probe("GraphCases.TwoCalls").Calls == new CallStats(1, 2, 0),
            "no sharing of concrete allocations between calls");

        CheckCleanups(name => Probe(name));
        CheckFilters(name => Probe(name));
        CheckRethrows(Probe);
        CheckImplicit(name => Probe(name));
        CheckResume(Probe);
        CheckInstances(Probe);
        CheckPair(name => CompareModes(name, AllocationMode.Pair));
        CheckSpace(CompareModes);
        var methods = compared.Keys.Select(key => key.Item1).Distinct().ToArray();
        foreach (var method in methods)
        {
            foreach (var allocation in Enum.GetValues<AllocationMode>())
            {
                CompareModes(method, allocation);
            }
        }

        Console.WriteLine($"CrossedPaths candidates: exits={string.Join(",", split.Exits.Select(e => e.Candidates.Length))} joined={split.Normal().Candidates.Length}");
        Console.WriteLine($"DetachChain candidates: site={site.Candidates.Length} recency={recent.Candidates.Length}");
        Console.WriteLine($"MixedAliases: built={mixed.Calls.Built} applied={mixed.Calls.Applied} expanded={mixed.Calls.Expanded}");
        Console.WriteLine($"PASS: {methods.Length} graph cases, {diagnostics / Enum.GetValues<AllocationMode>().Length} expected diagnostics");
        Console.WriteLine($"Ordered vs inline: {compared.Count} identical graphs, {diagnostics} identical diagnostics");
        Console.WriteLine($"Alias refinement: {refined} improved graphs, {compared.Count - refined} unchanged");
    }

    private static void CheckRethrows(Func<string, bool, Report> probe)
    {
        static void Check(bool valid, string name)
        {
            if (!valid)
            {
                throw new InvalidOperationException("Exception identity regression in " + name);
            }
        }
        static string Via(Snapshot graph, string via) => graph.Roots.Single(r => r.Via == via).To;
        static string First(Snapshot graph) => Via(graph, "static RethrowCases.First");
        static string Second(Snapshot graph) => Via(graph, "static RethrowCases.Second");
        static string Original(Report report) => "InvalidOperationException@" + report.Search[0].Origin;
        static bool Bare(string site) => site.EndsWith("/rethrow", StringComparison.Ordinal);
        static bool SingleRoot(Snapshot graph, string via, string value, params string[] dead) =>
            graph.Roots.SequenceEqual([new Fact("root", via, value)]) && graph.Edges.Length == 0 &&
            graph.Nodes.Length == 1 + dead.Length && graph.Nodes.Contains(value) &&
            graph.Candidates.SequenceEqual(dead);

        var bound = probe("FilterCases.Bound", true);
        Check(bound.Search is [{ Result: "Catch" }] && bound.Throws.Length == 0 &&
            SingleRoot(bound.Exits.Single(), "return", Original(bound)), "bound local");
        var bare = probe("FilterCases.Rethrow", true);
        var fault = bare.Throws.Single();
        Check(bare.Search is [{ Result: "Catch" }] && bare.Joined == null &&
            Bare(fault.Site) && SingleRoot(fault.Graph, "exception", Original(bare)), "bare throw");

        var rebind = probe("RethrowCases.Rebind", true);
        Check(rebind.Joined == null && rebind.Throws.Length == 2 && rebind.Throws.Count(t => Bare(t.Site)) == 1,
            "conditional rethrow");
        foreach (var (site, graph) in rebind.Throws)
        {
            Check(graph.Nodes.Length == 2 && graph.Roots.Length == 3 && graph.Candidates.Length == 0 &&
                First(graph) == Original(rebind) && First(graph) != Second(graph) &&
                Second(graph).StartsWith("InvalidOperationException@", StringComparison.Ordinal) &&
                Via(graph, "exception") == (Bare(site) ? First(graph) : Second(graph)), "same-type replacement");
        }

        foreach (var (method, results) in new (string, string[])[]
        {
            ("AcrossFrames", ["Catch", "Accept"]), ("Fallback", ["Catch", "Reject", "Catch"]),
            ("Nested", ["Catch", "Catch", "Catch"])
        })
        {
            var report = probe("RethrowCases." + method, true);
            var graph = report.Exits.Single();
            Check(report.Search.Select(s => s.Result).SequenceEqual(results) && Bare(report.Search[^1].Origin) &&
                report.Search[^1].Handler == graph.Block && report.Throws.Length == 0 && graph.Nodes.Length == 2 &&
                graph.Roots.Length == 3 && graph.Candidates.Length == 0 && First(graph) == Original(report) &&
                Via(graph, "return") == First(graph) && Second(graph) != First(graph), method);
        }

        var cleanup = probe("RethrowCases.ThroughFinally", true);
        string original = Original(cleanup);
        var inner = cleanup.Cleanups.Single(c => c.Reason == "Regular").Graph;
        var outer = cleanup.Cleanups.Single(c => c.Reason == "Throw");
        var escaped = cleanup.Throws.Single();
        Check(cleanup.Joined == null && cleanup.Cleanups.Length == 2 && inner.Roots.Length == 2 &&
            Via(inner, $"live caught B{cleanup.Search[0].Handler}") == original && inner.Candidates.Length == 0 &&
            Second(inner) != original && SingleRoot(outer.Graph, "exception", original, Second(inner)) &&
            outer.ThrowSite == escaped.Site && Bare(escaped.Site) && escaped.Graph.Roots.Length == 2 &&
            escaped.Graph.Candidates.SequenceEqual([Second(inner)]) && Via(escaped.Graph, "exception") == original &&
            First(escaped.Graph) == "InvalidOperationException@" + cleanup.Search[1].Origin &&
            First(escaped.Graph) != original, "live original, unwind and helper catch");

        var filter = probe("RethrowCases.FilterBinding", true);
        var before = filter.Cleanups.Single().Graph;
        string rebound = before.Roots.Single(r => r.Via.StartsWith("live error@", StringComparison.Ordinal)).To;
        Check(filter.Search is [{ Result: "Accept" }] && before.Roots.Length == 2 && before.Candidates.Length == 0 &&
            Via(before, "exception") == Original(filter) && rebound.StartsWith("Exception@", StringComparison.Ordinal) &&
            SingleRoot(filter.Exits.Single(), "return", rebound, Original(filter)) &&
            SingleRoot(filter.Throws.Single().Graph, "exception", Original(filter), rebound), "filter reassignment");

        foreach (string method in new[] { "Mixed", "LocalFilter" })
        {
            var mixed = probe("RethrowCases." + method, true);
            var handled = mixed.Exits.Single();
            var missed = mixed.Throws.Single().Graph;
            string derived = Via(handled, "return"), other = Via(missed, "exception");
            Check(derived.StartsWith("InvalidOperationException@", StringComparison.Ordinal) &&
                other.StartsWith("Exception@", StringComparison.Ordinal) && SingleRoot(handled, "return", derived, other) &&
                SingleRoot(missed, "exception", other, derived), "type split after join in " + method);
            if (method == "LocalFilter")
            {
                Check(mixed.Search.Length > 0 && mixed.Search.All(s => s.Result == "Accept" &&
                    s.Handler == handled.Block), "filter sees the selected local");
            }
        }
        var captured = probe("RethrowCases.Capture", true);
        var reader = captured.Exits.Single();
        Check(reader.Roots is [{ Via: "return" } result] && reader.Nodes.Length == 2 &&
            reader.Edges is [var edge] && edge.From == result.To && edge.To == Original(captured) &&
            edge.Via.StartsWith("capture error@", StringComparison.Ordinal) && reader.Candidates.Length == 0,
            "escaping exception variable");

        var nullable = probe("RethrowCases.Uncertain", true);
        var value = nullable.Throws.Single(t => !t.Site.EndsWith("#null", StringComparison.Ordinal));
        var missing = nullable.Throws.Single(t => t.Site == value.Site + "#null").Graph;
        const string runtime = "NullReferenceException@runtime";
        Check(nullable.Joined == null && nullable.Throws.Length == 2 &&
            SingleRoot(value.Graph, "exception", Original(nullable)) && missing.Roots.Length == 2 &&
            Via(missing, "exception") == runtime && Via(missing, "runtime") == runtime &&
            missing.Candidates.SequenceEqual([Original(nullable)]), "nullable throw");
        var literal = probe("RethrowCases.NullOnly", true);
        var again = literal.Throws.Single();
        Check(literal.Joined == null && Bare(again.Site) && again.Graph.Roots.Length == 3 &&
            First(again.Graph) == runtime && Via(again.Graph, "exception") == runtime &&
            Via(again.Graph, "runtime") == runtime && again.Graph.Candidates.Length == 0, "throw null and rethrow");

        var success = probe("RethrowCases.SuccessfulCast", true);
        Check(success.Joined == null && SingleRoot(success.Throws.Single().Graph, "exception", Original(success)),
            "successful as preserves identity");
        var failure = probe("RethrowCases.FailedCast", true);
        var failed = failure.Throws.Single();
        Check(failure.Joined == null && failed.Site.EndsWith("#null", StringComparison.Ordinal) &&
            failed.Graph.Roots.Length == 2 && Via(failed.Graph, "exception") == runtime &&
            Via(failed.Graph, "runtime") == runtime &&
            failed.Graph.Candidates.SequenceEqual(["Exception@" + failure.Search.Single().Origin]), "failed as");
        var cast = probe("RethrowCases.ThrowAfterCast", true);
        var compatible = cast.Throws.Single(t => !t.Site.EndsWith("#null", StringComparison.Ordinal));
        var incompatible = cast.Throws.Single(t => t.Site == compatible.Site + "#null").Graph;
        string kept = Via(compatible.Graph, "exception");
        Check(cast.Joined == null && cast.Throws.Length == 2 &&
            kept.StartsWith("InvalidOperationException@", StringComparison.Ordinal) &&
            compatible.Graph.Candidates.Single().StartsWith("Exception@", StringComparison.Ordinal) &&
            compatible.Graph.Roots.Length == 1 && incompatible.Roots.Length == 2 &&
            Via(incompatible, "exception") == runtime && Via(incompatible, "runtime") == runtime &&
            incompatible.Candidates.SequenceEqual(compatible.Graph.Nodes), "mixed as followed by throw");

        foreach (bool recent in new[] { true, false })
        {
            var repeat = probe("RethrowCases.Repeat", recent);
            var graph = repeat.Throws.Single().Graph;
            Check(repeat.Joined == null && graph.Nodes.Length == (recent ? 2 : 1) &&
                graph.Roots.Length == 3 && graph.Candidates.Length == 0 && First(graph) == Original(repeat) &&
                Via(graph, "exception") == First(graph) && Second(graph) == First(graph) + (recent ? "#older" : ""),
                "loop catch replacement");
        }
        Console.WriteLine("Rethrow PASS: identity, writable local, filter, unwind, type split, null, as, capture, loop");
    }

    private static void CheckFilters(Func<string, Report> probe)
    {
        static void Verify(bool valid, string name)
        {
            if (!valid)
            {
                throw new InvalidOperationException("Filter regression in " + name);
            }
        }
        static string Via(Snapshot graph, string via) => graph.Roots.Single(r => r.Via == via).To;
        var caught = probe("CleanupCases.CatchCase");
        Verify(caught.Search is [{ Result: "Catch" }] && caught.Throws.Length == 0 &&
            caught.Normal().Candidates.Single().StartsWith("Exception@", StringComparison.Ordinal), "plain catch");
        var original = probe("CleanupCases.FilterCase");
        Verify(original.Search is [{ Result: "Accept" }] && original.Throws.Length == 0 &&
            Via(original.Normal(), "return") == Via(original.Normal(), "static CleanupCases.Saved"), "original filter");
        foreach (var (method, expected) in new (string, string[])[]
        {
            ("Accepted", ["Accept"]), ("Rejected", ["Reject", "Catch"]),
            ("FilterThrew", ["FilterThrew", "Catch"]), ("SameFrame", ["Accept"])
        })
        {
            var report = probe("FilterCases." + method);
            var graph = report.Normal();
            string result = Via(graph, "return");
            Verify(report.Search.Select(s => s.Result).SequenceEqual(expected) && report.Throws.Length == 0 &&
                report.Exits.Length == 1 && graph.Roots.Length == 4 &&
                result == Via(graph, "static CleanupCases.Saved") && result == Via(graph, "static FilterCases.Handled") &&
                result != Via(graph, "static FilterCases.Observed"), method);
        }
        var unknown = probe("FilterCases.Unknown");
        Verify(unknown.Search is [{ Result: "Both" }] && unknown.Exits.Length == 1 &&
            unknown.Throws.Single().Graph.Roots is [{ Via: "exception" }], "unknown filter");
        var miss = probe("FilterCases.NoMatch");
        Verify(miss.Search.Length == 0 && miss.Joined == null && miss.Throws.Length == 1, "type mismatch");
        var replaced = probe("FilterCases.Replaced");
        Verify(replaced.Search is [{ Handler: int first }, { Handler: int last }] && first != last &&
            replaced.Throws.Length == 0 && replaced.Exits.Single().Block == last &&
            replaced.Normal().Roots is [{ Via: "return" }], "replacement restarts search");
        Console.WriteLine("Filter PASS: accept, reject, throw, unknown, mismatch, replacement");
    }

    private static void CheckCleanups(Func<string, Report> probe)
    {
        static string Root(Snapshot snapshot, string label) =>
            snapshot.Roots.Single(r => r.Via == label).To;
        static string Live(Snapshot snapshot) =>
            snapshot.Roots.Single(r => r.Via.StartsWith("live ", StringComparison.Ordinal)).To;
        static string Saved(Snapshot snapshot) => Root(snapshot, "static CleanupCases.Saved");
        static string Returned(Snapshot snapshot) => Root(snapshot, "return");
        static string Pending(Snapshot snapshot) => Root(snapshot, "pending return");
        static Snapshot Before(Report report, string reason) =>
            report.Cleanups.Single(c => c.Reason == reason).Graph;
        static void Check(bool condition, string message)
        {
            if (!condition)
            {
                throw new InvalidOperationException($"Cleanup regression in {message}");
            }
        }

        var pending = probe("GraphCases.PendingReturn");
        Check(Pending(Before(pending, "Return")) == Returned(pending.Normal()) &&
            Live(Before(pending, "Return")) == Returned(pending.Normal()), "pending root");
        var rebind = probe("CleanupCases.RebindReturn");
        Check(Returned(rebind.Normal()) == Pending(Before(rebind, "Return")) &&
            Saved(rebind.Normal()) != Returned(rebind.Normal()), "reassigned return local");
        var detach = probe("CleanupCases.ReturnBeforeClear");
        var before = Before(detach, "Return");
        Check(before.Candidates.Length == 0 && before.Edges.Single().From == Live(before) &&
            before.Edges.Single().To == Pending(before) && Returned(detach.Normal()) == Pending(before) &&
            detach.Normal().Edges.Length == 0 && detach.Normal().Candidates.SequenceEqual([Live(before)]),
            "read before finally");

        var split = probe("CleanupCases.SplitReturn");
        Check(split.Cleanups.Length == 2 && split.Exits.Length == 2 && split.Normal().Candidates.Length == 0 &&
            split.Cleanups.Select(c => c.Graph.Block).Distinct().Count() == 1 &&
            split.Cleanups.All(c => c.Graph.Roots.Length == 1 && c.Graph.Candidates.Length == 2 &&
                Pending(c.Graph) == Returned(split.Exits.Single(e => e.Block == c.Source))),
            "two returns through one finally");
        var fall = probe("CleanupCases.FallThrough");
        var regular = Before(fall, "Regular");
        Check(regular.Candidates.Length == 1 && regular.Roots.Length == 1 &&
            Live(regular) == Returned(fall.Normal()) && fall.Normal().Candidates.SequenceEqual(regular.Candidates),
            "overwritten local and live successor");
        var nested = probe("CleanupCases.Nested");
        Check(nested.Cleanups.Length == 2 && nested.Cleanups[0].Graph.Edges.Length == 0 &&
            nested.Cleanups[1].Graph.Edges.Single().To == Saved(nested.Normal()) &&
            nested.Normal().Edges.Length == 0 && nested.Normal().Candidates.Length == 0,
            "inner cleanup before outer cleanup");

        foreach (string method in new[] { "Interrupted", "CallInAssignment" })
        {
            var report = probe("CleanupCases." + method);
            var fault = report.Throws.Single();
            var thrown = Before(report, "Throw");
            Check(report.Normal().Roots is [{ Via: "return" }] &&
                report.Normal().Candidates.Contains(Saved(fault.Graph)) &&
                Root(thrown, "exception") == Root(fault.Graph, "exception") &&
                thrown.Candidates.Length == 0 && thrown.Edges.Single().From == Live(thrown) &&
                thrown.Edges.Single().To == Saved(fault.Graph) &&
                fault.Graph.Candidates.SequenceEqual([Live(thrown)]) &&
                fault.Site == report.Cleanups.Single(c => c.Reason == "Throw").ThrowSite,
                $"preserving the prefix of {method}");
        }
        var live = probe("CleanupCases.LiveOnFailure");
        var inner = Before(live, "Regular");
        Check(inner.Candidates.Length == 0 && inner.Roots.Length == 1, "old item needed on failure");
        var original = Live(inner);
        Check(Live(Before(live, "Throw")) == original &&
            Saved(live.Throws.Single().Graph) == original && live.Normal().Candidates.SequenceEqual([original]) &&
            Saved(live.Normal()) == Returned(live.Normal()), "definition occurs only on normal completion");
        var replaced = probe("CleanupCases.ReplaceExit");
        var replacement = replaced.Throws.Single().Graph;
        Check(replaced.Joined == null && replaced.Exits.Length == 0 && replacement.Roots.Length == 1 &&
            Root(replacement, "exception").StartsWith("Exception@", StringComparison.Ordinal) &&
            replacement.Candidates.Contains(Pending(Before(replaced, "Return"))) &&
            replacement.Candidates.Contains(Root(Before(replaced, "Throw"), "exception")),
            "new throw replaces pending return and original throw");
        var aborted = probe("CleanupCases.AlwaysThrows");
        Check(aborted.Joined == null && aborted.Throws.Single().Graph.Edges.Length == 0 &&
            Saved(aborted.Throws.Single().Graph) == Live(Before(aborted, "Throw")),
            "no continuation after throwing call");
        var callee = probe("CleanupCases.CalleeFinally");
        Check(callee.Calls == new CallStats(0, 0, 1) && callee.Normal().Edges.Length == 0 &&
            callee.Normal().Candidates.Length == 1, "callee must execute cleanup");
        var loop = probe("CleanupCases.Loop");
        Check(Live(Before(loop, "Regular")) == Returned(loop.Normal()) &&
            loop.Normal().Candidates.Length == 2 && loop.Normal().Edges.Length == 0,
            "loop through cleanup");
        Console.WriteLine("Cleanup PASS: pending return, exception prefix, nested finally, edge liveness");
    }
}
