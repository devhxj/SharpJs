using System.Globalization;

namespace GraphProbe;

internal static class TraceVerifier
{
    public static (int Allocations, int Batches, long Peak, int PeakObjects, long RetainedAtChecks)
        Verify(IEnumerable<string> lines)
    {
        Dictionary<string, long> live = [];
        Dictionary<string, string> roots = [];
        Dictionary<(string From, string Slot), string> edges = [];
        HashSet<string> identities = [];
        HashSet<string> batches = [];
        bool ended = false;
        long bytes = 0, peak = 0, retainedAtChecks = 0;
        int peakObjects = 0;
        int line = 0;

        InvalidDataException Error(string reason) => new($"Trace line {line} {reason}");
        void RequireLive(string id)
        {
            if (!live.ContainsKey(id))
            {
                throw Error("not-live");
            }
        }

        foreach (string input in lines)
        {
            line++;
            string[] words = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (words.Length == 0)
            {
                continue;
            }
            if (ended)
            {
                throw Error("after-end");
            }
            switch (words)
            {
                case ["alloc", var id, var size] when id != "-" &&
                    long.TryParse(size, NumberStyles.None, CultureInfo.InvariantCulture, out long count) && count > 0:
                    if (!identities.Add(id))
                    {
                        throw Error("reuse");
                    }
                    live.Add(id, count);
                    bytes = checked(bytes + count);
                    peak = Math.Max(peak, bytes);
                    peakObjects = Math.Max(peakObjects, live.Count);
                    break;
                case ["read", var target]:
                    RequireLive(target);
                    break;
                case ["root", var name, var value]:
                    if (value == "-")
                    {
                        roots.Remove(name);
                    }
                    else
                    {
                        RequireLive(value);
                        roots[name] = value;
                    }
                    break;
                case ["edge", var from, var field, var to]:
                    RequireLive(from);
                    if (to == "-")
                    {
                        edges.Remove((from, field));
                    }
                    else
                    {
                        RequireLive(to);
                        edges[(from, field)] = to;
                    }
                    break;
                case ["free", var batch, .. var members] when members.Length > 0:
                    var cut = members.ToHashSet();
                    if (cut.Count != members.Length || !batches.Add(batch))
                    {
                        throw Error("duplicate");
                    }
                    foreach (string member in cut)
                    {
                        RequireLive(member);
                    }
                    if (roots.Values.Any(cut.Contains))
                    {
                        throw Error("root");
                    }
                    if (edges.Any(e => !cut.Contains(e.Key.From) && cut.Contains(e.Value)))
                    {
                        throw Error("incoming");
                    }
                    foreach (var slot in edges.Keys.Where(k => cut.Contains(k.From)).ToArray())
                    {
                        edges.Remove(slot);
                    }
                    foreach (string member in cut)
                    {
                        bytes -= live[member];
                        live.Remove(member);
                    }
                    break;
                case ["check", var bound] when long.TryParse(bound, NumberStyles.None,
                    CultureInfo.InvariantCulture, out long limit):
                    var reachable = new HashSet<string>();
                    var queue = new Queue<string>(roots.Values);
                    var outgoing = edges.ToLookup(e => e.Key.From, e => e.Value);
                    while (queue.TryDequeue(out string? node))
                    {
                        if (reachable.Add(node))
                        {
                            foreach (var child in outgoing[node])
                            {
                                queue.Enqueue(child);
                            }
                        }
                    }
                    long retained = bytes - reachable.Sum(id => live[id]);
                    retainedAtChecks = Math.Max(retainedAtChecks, retained);
                    if (retained > limit)
                    {
                        throw Error("retention");
                    }
                    break;
                case ["end"]:
                    if (live.Count != 0 || identities.Count == 0)
                    {
                        throw Error("unfinished");
                    }
                    ended = true;
                    break;
                default:
                    throw Error("format");
            }
        }
        return ended ? (identities.Count, batches.Count, peak, peakObjects, retainedAtChecks) : throw Error("truncated");
    }
}
