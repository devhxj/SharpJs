namespace GraphProbe;

internal static partial class Checks
{
    // For the single-allocation loops only. The two slots contain allocation
    // IDs, not round numbers used to compute addresses. A negative ID is empty.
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

        public IEnumerable<int> Finish() =>
            new[] { seed ? 0 : -1, previous, latest }.Where(id => id >= 0);
    }

    // Accept an entire age class only when the caller also releases all
    // remaining identities at exit. A live summary has no bounded schedule.
    private static int? Width(AllocationMode mode, Snapshot entry, Snapshot exit, string site)
    {
        if (mode == AllocationMode.Site || !exit.Candidates.SequenceEqual(exit.Nodes) ||
            !entry.Candidates.Contains(site + "#older"))
        {
            return null;
        }
        return mode == AllocationMode.Pair && !entry.Candidates.Contains(site + "#previous") ? 2 : 1;
    }

    // Synthetic concrete identities for ResumeCases.Cycle. The oracle knows
    // the workload's reads and roots. Only the reported candidates decide
    // which instances are released at each callee cleanup and at caller exit.
    private static IEnumerable<string> Trace(string name, AllocationMode mode, Report report, int rounds)
    {
        var entry = report.ResumeCleanups.Single().Cleanup.Graph;
        string site = entry.Roots.Single(r => r.Via == "pending return").To;
        bool window = name == "Window", growth = name == "Growth";
        string? seed = window ? entry.Nodes.Single(id => !id.Contains('>')) : null;
        HashSet<int> allocated = [];
        int? width = Width(mode, entry, report.Normal(), site);
        WindowSlots? slots = width is int count ? new(count, window) : null;

        string Classify(int id, int round) => (round - id, mode) switch
        {
            _ when id == 0 => seed!,
            (0, _) or (_, AllocationMode.Site) => site,
            (1, AllocationMode.Pair) => site + "#previous",
            _ => site + "#older"
        };

        IEnumerable<string> Release(Snapshot graph, int round, string label, IEnumerable<int>? scheduled)
        {
            var expected = allocated.Where(id => graph.Candidates.Contains(Classify(id, round))).ToHashSet();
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

        if (window)
        {
            allocated.Add(0);
            yield return "alloc 0 16";
            yield return "root previous 0";
        }
        for (int i = 1; i <= rounds; i++)
        {
            allocated.Add(i);
            yield return $"alloc {i} 16";
            yield return $"edge {i} Next {i}";
            yield return $"root pending {i}";
            foreach (string line in Release(entry, i, $"cleanup{i}", slots?.Advance(i)))
            {
                yield return line;
            }
            // Measure unreachable bytes after the proposed cut, before
            // resuming the caller. The expected maximum is asserted below.
            yield return $"check {16 * rounds}";
            if (window)
            {
                yield return $"read {i - 1}";
                yield return $"root previous {i}";
            }
            else if (growth)
            {
                yield return $"edge {i} Next {(i == 1 ? "-" : (i - 1).ToString())}";
                yield return $"root static {i}";
            }
            else
            {
                yield return $"read {i}";
            }
            yield return "root pending -";
        }
        yield return "root previous -";
        foreach (string line in Release(report.Normal(), rounds, "exit", slots?.Finish()))
        {
            yield return line;
        }
        yield return "check 0";
        if (growth)
        {
            // Test harness teardown after the caller has observed the chain.
            for (int i = rounds; i > 0; i--)
            {
                yield return $"read {i}";
            }
            yield return "root static -";
            yield return $"free teardown {string.Join(' ', allocated)}";
        }
        yield return "end";
    }

    private static void CheckSpace(Func<string, AllocationMode, Report> probe)
    {
        foreach (int rounds in new[] { 1, 2, 3, 10, 100, 1000 })
        {
            foreach (string name in new[] { "Temporary", "Window", "Growth" })
            {
                foreach (var mode in Enum.GetValues<AllocationMode>())
                {
                    var report = probe("ResumeCases." + name, mode);
                    var entry = report.ResumeCleanups.Single().Cleanup.Graph;
                    string site = entry.Roots.Single(r => r.Via == "pending return").To;
                    int? expectedWidth = (name, mode) switch
                    {
                        ("Temporary", not AllocationMode.Site) => 1,
                        ("Window", AllocationMode.Pair) => 2,
                        _ => null
                    };
                    if (Width(mode, entry, report.Normal(), site) != expectedWidth)
                    {
                        throw new InvalidOperationException($"Wrong number of slots for {name} {mode}");
                    }
                    var result = TraceVerifier.Verify(Trace(name, mode, report, rounds));
                    int total = rounds + (name == "Window" ? 1 : 0);
                    int peak = (name, mode) switch
                    {
                        ("Temporary", not AllocationMode.Site) => Math.Min(total, 2),
                        ("Window", AllocationMode.Pair) => Math.Min(total, 4),
                        _ => total
                    };
                    int retained = (name, mode) switch
                    {
                        ("Temporary", AllocationMode.Site) => rounds - 1,
                        ("Window", AllocationMode.Pair) => Math.Min(rounds - 1, 1),
                        ("Window", _) => rounds - 1,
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
        Console.WriteLine("Space PASS: 54 synthetic traces, 18 fixed-slot schedules matched every batch");
    }
}
