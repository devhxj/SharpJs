namespace GraphProbe;

internal static partial class Checks
{
    // Slots store concrete allocation IDs, updated only on actual allocations.
    // A skipped iteration never rotates the window; an aborted allocation frees
    // the fresh instance together with any expired ID without overwriting latest.
    private sealed class WindowSlots(int width, bool seed)
    {
        private int latest = -1, previous = -1;

        public IEnumerable<int> Advance(int fresh)
        {
            int expired = width == 1 ? latest : previous;
            if (width == 2)
            {
                previous = latest;
            }
            latest = fresh;
            return expired < 0 ? [] : [expired];
        }

        public IEnumerable<int> Abort(int fresh)
        {
            if (width == 1)
            {
                int old = latest;
                latest = -1;
                return old < 0 ? [fresh] : [old, fresh];
            }
            int expired = previous;
            previous = -1;
            return expired < 0 ? [fresh] : [expired, fresh];
        }

        public IEnumerable<int> Finish() =>
            new[] { seed ? 0 : -1, previous, latest }.Where(id => id >= 0);
    }

    // Accept an entire age class only when every cleanup entry and normal exit
    // agrees on the bounded retention window. A live summary has no schedule.
    private static int? Width(AllocationMode mode, Report report, string site)
    {
        var entry = report.ResumeCleanups.Single(p => p.Cleanup.Reason == "Return").Cleanup.Graph;
        var exit = report.Normal();
        if (mode == AllocationMode.Site || !exit.Candidates.SequenceEqual(exit.Nodes) ||
            !entry.Candidates.Contains(site + "#older"))
        {
            return null;
        }
        int width = mode == AllocationMode.Pair && !entry.Candidates.Contains(site + "#previous") ? 2 : 1;
        if (report.ResumeCleanups.SingleOrDefault(p => p.Cleanup.Reason == "Throw")?.Cleanup.Graph is { } fault &&
            (!fault.Candidates.Contains(site) || !fault.Candidates.Contains(site + "#older") ||
             width == 2 && fault.Candidates.Contains(site + "#previous")))
        {
            return null;
        }
        return width;
    }

    // Synthetic concrete identities for ResumeCases loop factories. Age counts
    // actual allocations at the rotating site, never loop iteration numbers.
    private static IEnumerable<string> Trace(string name, AllocationMode mode, Report report, int rounds,
        bool bogusSkipAdvance = false, bool bogusFaultAdvance = false)
    {
        const int errorId = int.MaxValue;
        var entry = report.ResumeCleanups.Single(p => p.Cleanup.Reason == "Return").Cleanup.Graph;
        var faultEntry = report.ResumeCleanups.SingleOrDefault(p => p.Cleanup.Reason == "Throw")?.Cleanup.Graph;
        string site = entry.Roots.Single(r => r.Via == "pending return").To;
        string? exceptionSite = faultEntry?.Roots.Single(r => r.Via == "exception").To;
        bool window = name is "Window" or "SparseWindow" or "EarlyWindow" or "FaultWindow";
        bool growth = name == "Growth";
        string? seed = window ? entry.Nodes.Single(id => !id.Contains('>')) : null;
        HashSet<int> allocated = [];
        int? width = Width(mode, report, site);
        WindowSlots? slots = width is int count ? new(count, window) : null;
        int stop = (rounds + 1) / 2;

        string Classify(int id, int allocations) => id == errorId ? exceptionSite! : (allocations - id, mode) switch
        {
            _ when id == 0 => seed!,
            (0, _) or (_, AllocationMode.Site) => site,
            (1, AllocationMode.Pair) => site + "#previous",
            _ => site + "#older"
        };

        IEnumerable<string> Release(Snapshot graph, int allocations, string label, IEnumerable<int>? scheduled)
        {
            var expected = allocated.Where(id => graph.Candidates.Contains(Classify(id, allocations))).ToHashSet();
            var batch = (scheduled ?? expected).ToArray();
            if (batch.Length != expected.Count || !expected.SetEquals(batch))
            {
                throw new InvalidOperationException($"Different release IDs in {name} {mode} at {label}");
            }
            if (batch.Length != 0)
            {
                allocated.ExceptWith(batch);
                yield return $"free {label} {string.Join(' ', batch)}";
            }
        }

        int allocations = 0;
        int currentPrevious = 0;
        if (window)
        {
            allocated.Add(0);
            yield return "alloc 0 16";
            yield return "root previous 0";
        }
        for (int r = 1; r <= rounds; r++)
        {
            if (name == "SparseWindow" && r % 2 == 0)
            {
                if (bogusSkipAdvance && slots != null)
                {
                    foreach (int bogus in slots.Advance(-1))
                    {
                        allocated.Remove(bogus);
                        yield return $"free skip{r} {bogus}";
                    }
                }
                yield return $"read {currentPrevious}";
                continue;
            }

            int id = ++allocations;
            allocated.Add(id);
            yield return $"alloc {id} 16";
            yield return $"edge {id} Next {id}";
            if (name == "FaultWindow" && r == stop)
            {
                allocated.Add(errorId);
                yield return $"alloc {errorId} 16";
                yield return $"root exception {errorId}";
                var faultBatch = slots == null ? null : bogusFaultAdvance ? slots.Advance(id) : slots.Abort(id);
                foreach (string line in Release(faultEntry!, allocations, $"cleanup{r}", faultBatch))
                {
                    yield return line;
                }
                yield return $"check {16 * rounds}";
                yield return "root exception -";
                yield return $"root caught {errorId}";
                yield return $"read {currentPrevious}";
                yield return "root caught -";
                break;
            }

            yield return $"root pending {id}";
            foreach (string line in Release(entry, allocations, $"cleanup{r}", slots?.Advance(id)))
            {
                yield return line;
            }
            // Measure unreachable bytes after the proposed cut, before
            // resuming the caller. The expected maximum is asserted below.
            yield return $"check {16 * rounds}";
            if (name == "EarlyWindow" && r == stop)
            {
                yield return $"read {currentPrevious}";
                yield return "root pending -";
                break;
            }
            if (window)
            {
                yield return $"read {currentPrevious}";
                currentPrevious = id;
                yield return $"root previous {id}";
            }
            else if (growth)
            {
                yield return $"edge {id} Next {(id == 1 ? "-" : (id - 1).ToString())}";
                yield return $"root static {id}";
            }
            else
            {
                yield return $"read {id}";
            }
            yield return "root pending -";
        }
        yield return "root previous -";
        IEnumerable<int>? exitSchedule = slots == null ? null :
            allocated.Contains(errorId) ? slots.Finish().Append(errorId) : slots.Finish();
        foreach (string line in Release(report.Normal(), allocations, "exit", exitSchedule))
        {
            yield return line;
        }
        yield return "check 0";
        if (growth)
        {
            // Test harness teardown after the caller has observed the chain.
            for (int id = allocations; id > 0; id--)
            {
                yield return $"read {id}";
            }
            yield return "root static -";
            yield return $"free teardown {string.Join(' ', allocated)}";
        }
        yield return "end";
    }

    private static void CheckBogusSchedules(Func<string, AllocationMode, Report> probe)
    {
        var sparse = probe("ResumeCases.SparseWindow", AllocationMode.Pair);
        bool caughtSkip = false;
        try
        {
            _ = Trace("SparseWindow", AllocationMode.Pair, sparse, 3, bogusSkipAdvance: true).ToArray();
        }
        catch (InvalidOperationException error) when (error.Message.Contains("SparseWindow Pair at cleanup3", StringComparison.Ordinal))
        {
            caughtSkip = true;
        }
        if (!caughtSkip)
        {
            throw new InvalidOperationException("Expected batch mismatch when advancing slots on a skipped round");
        }

        // Also verify that raw slot rotation on a skipped round violates TraceVerifier's root invariant directly.
        bool caughtLiveRoot = false;
        try
        {
            TraceVerifier.Verify([
                "alloc 0 16", "root previous 0",
                "alloc 1 16", "edge 1 Next 1", "root pending 1", "read 0", "root previous 1", "root pending -",
                "read 1",
                "alloc 2 16", "edge 2 Next 2", "root pending 2", "free bogus 1", "read 1"
            ]);
        }
        catch (InvalidDataException error) when (error.Message.EndsWith(" root", StringComparison.Ordinal))
        {
            caughtLiveRoot = true;
        }
        if (!caughtLiveRoot)
        {
            throw new InvalidOperationException("Expected TraceVerifier to reject premature slot eviction on skipped round");
        }

        var fault = probe("ResumeCases.FaultWindow", AllocationMode.Pair);
        bool caughtFault = false;
        try
        {
            _ = Trace("FaultWindow", AllocationMode.Pair, fault, 3, bogusFaultAdvance: true).ToArray();
        }
        catch (InvalidOperationException error) when (error.Message.Contains("FaultWindow Pair at cleanup2", StringComparison.Ordinal))
        {
            caughtFault = true;
        }
        if (!caughtFault)
        {
            throw new InvalidOperationException("Expected batch mismatch when rotating slots on an aborted allocation");
        }
    }

    private static void CheckSpace(Func<string, AllocationMode, Report> probe)
    {
        foreach (var mode in Enum.GetValues<AllocationMode>())
        {
            var recover = probe("ResumeCases.RecoverWindow", mode);
            string recoverSite = recover.ResumeCleanups.Single(p => p.Cleanup.Reason == "Return")
                .Cleanup.Graph.Roots.Single(r => r.Via == "pending return").To;
            if (Width(mode, recover, recoverSite) != null)
            {
                throw new InvalidOperationException($"Unexpected fixed-slot schedule for RecoverWindow {mode}");
            }
        }
        CheckBogusSchedules(probe);

        int traceCount = 0, slotMatches = 0;
        foreach (int rounds in new[] { 1, 2, 3, 10, 100, 1000 })
        {
            foreach (string name in new[] { "Temporary", "Window", "Growth", "SparseWindow", "EarlyWindow", "FaultWindow" })
            {
                foreach (var mode in Enum.GetValues<AllocationMode>())
                {
                    var report = probe("ResumeCases." + name, mode);
                    var entry = report.ResumeCleanups.Single(p => p.Cleanup.Reason == "Return").Cleanup.Graph;
                    string site = entry.Roots.Single(r => r.Via == "pending return").To;
                    int? expectedWidth = (name, mode) switch
                    {
                        ("Temporary", not AllocationMode.Site) => 1,
                        ("Window" or "SparseWindow" or "EarlyWindow" or "FaultWindow", AllocationMode.Pair) => 2,
                        _ => null
                    };
                    if (Width(mode, report, site) != expectedWidth)
                    {
                        throw new InvalidOperationException($"Wrong number of slots for {name} {mode}");
                    }
                    traceCount++;
                    if (expectedWidth != null)
                    {
                        slotMatches++;
                    }
                    var result = TraceVerifier.Verify(Trace(name, mode, report, rounds));
                    int allocs = name switch
                    {
                        "SparseWindow" or "EarlyWindow" or "FaultWindow" => (rounds + 1) / 2,
                        _ => rounds
                    };
                    bool seeded = name is "Window" or "SparseWindow" or "EarlyWindow" or "FaultWindow";
                    int total = allocs + (seeded ? 1 : 0) + (name == "FaultWindow" ? 1 : 0);
                    int peak = (name, mode) switch
                    {
                        ("Temporary", not AllocationMode.Site) => Math.Min(total, 2),
                        ("Window" or "SparseWindow" or "EarlyWindow", AllocationMode.Pair) => Math.Min(total, 4),
                        ("FaultWindow", AllocationMode.Pair) => Math.Min(total, 5),
                        _ => total
                    };
                    int retained = (name, mode) switch
                    {
                        ("Temporary", AllocationMode.Site) => allocs - 1,
                        ("Window" or "SparseWindow" or "EarlyWindow" or "FaultWindow", AllocationMode.Pair) => Math.Min(allocs - 1, 1),
                        ("FaultWindow", AllocationMode.Site) => allocs,
                        ("Window" or "SparseWindow" or "EarlyWindow" or "FaultWindow", _) => allocs - 1,
                        _ => 0
                    };
                    if (result.Allocations != total || result.PeakObjects != peak ||
                        result.Peak != 16L * peak || result.RetainedAtChecks != 16L * retained)
                    {
                        throw new InvalidOperationException($"Space mismatch in {name} {mode} n={rounds}: {result}");
                    }
                    if (rounds == 1000)
                    {
                        Console.WriteLine($"Space {name} {mode}: rounds={rounds} peak={result.PeakObjects} objects " +
                            $"({result.Peak} bytes) retainedAtChecks={result.RetainedAtChecks} bytes");
                    }
                }
            }
        }
        Console.WriteLine($"Space PASS: {traceCount} synthetic traces, {slotMatches} fixed-slot schedules matched every batch");
    }
}
