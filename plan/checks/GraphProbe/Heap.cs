namespace GraphProbe;

internal enum AllocationMode { Site, Recent, Pair }
internal enum Age { Latest, Previous, Older }

// A delegate refers to a captured variable, not to its value when the delegate was created.
internal sealed record Vertex(string Site, Age Age = Age.Latest, string? Capture = null)
{
    public string Id => Age switch
    {
        Age.Previous => Site + "#previous",
        Age.Older => Site + "#older",
        _ => Site
    };
}

internal readonly record struct Slot(string Name, Vertex? Receiver = null);
// Targets omit null. NonNull requires evidence on every incoming path.
internal readonly record struct References(HashSet<Vertex> Targets, bool NonNull)
{
    public static References Empty => new([], false);
    public static References One(Vertex value) => new([value], true);
}
internal sealed record Fact(string From, string Via, string To);
internal sealed record Snapshot(int Block, string[] Nodes, Fact[] Roots, Fact[] Edges, string[] Candidates);

internal sealed class Heap
{
    public static readonly Slot ExceptionSlot = new("exception");
    private static readonly Vertex External = new("external");
    public static readonly Vertex NullThrow = new("NullReferenceException@runtime");
    public static readonly Vertex InvalidCast = new("InvalidCastException@runtime");
    private readonly HashSet<Vertex> nodes = [];
    private readonly HashSet<Vertex> summaries = [];
    private readonly Dictionary<Slot, HashSet<Vertex>> contents = [];
    private readonly HashSet<Slot> writtenStatics = [];
    private readonly HashSet<Slot> nonNull = [];

    // No allocation or freshness contract for exceptions supplied by the runtime.
    public void IncludeRuntime(Vertex exception)
    {
        nodes.Add(exception);
        summaries.Add(exception);
    }

    // All objects already present at entry may alias. Their original outgoing
    // references lead back to this summary. New stores add explicit edges.
    public Vertex Outside()
    {
        if (nodes.Add(External))
        {
            summaries.Add(External);
            Write(new("*", External), [External]);
        }
        return External;
    }

    public References ReadReference(Slot slot)
    {
        var result = Read(slot);
        if (slot.Receiver == External || (slot.Receiver == null && !writtenStatics.Contains(slot)))
        {
            result.Add(Outside());
        }
        return new(result, nonNull.Contains(slot));
    }

    public References Value(Slot slot) => new(Read(slot), nonNull.Contains(slot));

    public void Set(Slot slot, References value)
    {
        Write(slot, value.Targets);
        if (value.NonNull)
        {
            nonNull.Add(slot);
        }
    }

    public void WriteStatic(Slot slot, References value)
    {
        writtenStatics.Add(slot);
        Set(slot, value);
    }

    public bool IsSingleton(Vertex vertex) => vertex.Age != Age.Older && !summaries.Contains(vertex);

    public static References UnionValues(IEnumerable<References> alternatives)
    {
        HashSet<Vertex> targets = [];
        bool definite = true;
        foreach (var value in alternatives)
        {
            targets.UnionWith(value.Targets);
            definite &= value.NonNull;
        }
        return new(targets, definite && targets.Count != 0);
    }

    public References LoadField(HashSet<Vertex> receivers, string field) =>
        UnionValues(receivers.Select(receiver => ReadReference(new(field, receiver))));

    public void StoreField(HashSet<Vertex> receivers, string field, References value)
    {
        foreach (var receiver in receivers)
        {
            bool strong = receivers.Count == 1 && IsSingleton(receiver);
            var slot = new Slot(field, receiver);
            if (strong)
            {
                Set(slot, value);
            }
            else
            {
                Write(slot, value.Targets, false);
            }
        }
    }

    public HashSet<Vertex> Read(Slot slot) => contents.TryGetValue(slot, out var set) ? [.. set] : [];

    public void Write(Slot slot, HashSet<Vertex> value, bool strong = true)
    {
        nonNull.Remove(slot);
        if (strong)
        {
            contents.Remove(slot);
        }
        if (value.Count != 0)
        {
            Union(slot, value);
        }
    }

    private bool Union(Slot slot, IEnumerable<Vertex> values)
    {
        if (!contents.TryGetValue(slot, out var into))
        {
            contents.Add(slot, into = []);
        }
        int before = into.Count;
        into.UnionWith(values);
        return before != into.Count;
    }

    public bool Join(Heap other)
    {
        int known = nonNull.Count;
        nonNull.IntersectWith(other.nonNull);
        int definite = writtenStatics.Count;
        writtenStatics.IntersectWith(other.writtenStatics);
        int before = nodes.Count;
        nodes.UnionWith(other.nodes);
        bool changed = nodes.Count != before || writtenStatics.Count != definite || nonNull.Count != known;
        int previous = summaries.Count;
        summaries.UnionWith(other.summaries);
        changed |= summaries.Count != previous;
        foreach (var (slot, values) in other.contents)
        {
            changed |= Union(slot, values);
        }
        return changed;
    }

    public Heap Copy()
    {
        var copy = new Heap();
        copy.nonNull.UnionWith(nonNull);
        copy.writtenStatics.UnionWith(writtenStatics);
        copy.Join(this);
        return copy;
    }

    public void Allocate(Vertex fresh, AllocationMode mode)
    {
        if (nodes.Add(fresh))
        {
            return;
        }
        if (fresh.Capture != null)
        {
            throw new Unsupported(fresh.Site, "repeated closure creation");
        }
        if (mode == AllocationMode.Site)
        {
            summaries.Add(fresh);
            nonNull.RemoveWhere(slot => slot.Receiver == fresh);
            return;
        }

        // Rename both ends simultaneously. Pair mode keeps a second singleton
        // so a value read one iteration later does not pin every older object.
        var previous = fresh with { Age = Age.Previous };
        var older = fresh with { Age = Age.Older };
        if (mode == AllocationMode.Recent || !nodes.Add(previous))
        {
            nodes.Add(older);
        }
        Vertex Rename(Vertex v) => v == fresh ? (mode == AllocationMode.Pair ? previous : older) :
            v == previous ? older : v;

        // Reset field guarantees at the rotating site. Local guarantees survive.
        nonNull.RemoveWhere(slot => slot.Receiver?.Site == fresh.Site);
        var entries = contents.ToArray();
        contents.Clear();
        foreach (var (slot, values) in entries)
        {
            var target = slot.Receiver == null ? slot : slot with { Receiver = Rename(slot.Receiver) };
            Union(target, values.Select(Rename));
        }
    }

    public Snapshot Project(int block, Slot result, HashSet<Slot>? liveSlots = null,
        HashSet<Slot>? suspended = null, Slot? pendingException = null)
    {
        var roots = new List<Fact>();
        var edges = new List<Fact>();
        if (nodes.Contains(External))
        {
            roots.Add(new("root", "caller", External.Id));
        }
        if (nodes.Contains(NullThrow))
        {
            roots.Add(new("root", "runtime", NullThrow.Id));
        }
        if (nodes.Contains(InvalidCast))
        {
            roots.Add(new("root", "runtime", InvalidCast.Id));
        }
        foreach (var (slot, values) in contents)
        {
            foreach (var value in values)
            {
                if (slot.Receiver is { } receiver)
                {
                    edges.Add(new(receiver.Id, slot.Name, value.Id));
                }
                else if (slot == result)
                {
                    roots.Add(new("root", liveSlots == null ? "return" : "pending return", value.Id));
                }
                else if (slot == (pendingException ?? ExceptionSlot))
                {
                    roots.Add(new("root", "exception", value.Id));
                }
                else if (suspended?.Contains(slot) == true)
                {
                    roots.Add(new("root", "suspended " + slot.Name, value.Id));
                }
                else if (slot.Name.StartsWith("static ", StringComparison.Ordinal))
                {
                    roots.Add(new("root", slot.Name, value.Id));
                }
                else if (liveSlots?.Contains(slot) == true)
                {
                    roots.Add(new("root", "live " + slot.Name, value.Id));
                }
            }
        }
        foreach (var node in nodes)
        {
            if (node.Capture is { } variable)
            {
                foreach (var target in Read(new(variable)))
                {
                    edges.Add(new(node.Id, "capture " + variable, target.Id));
                }
            }
        }

        var outgoing = edges.ToLookup(edge => edge.From);
        var pending = new Queue<string>(roots.Select(root => root.To));
        var live = new HashSet<string>();
        while (pending.TryDequeue(out var next))
        {
            if (live.Add(next))
            {
                foreach (var edge in outgoing[next])
                {
                    pending.Enqueue(edge.To);
                }
            }
        }
        var ids = nodes.Select(node => node.Id).Order(StringComparer.Ordinal).ToArray();
        static Fact[] Sorted(List<Fact> facts) => facts.OrderBy(f => f.From, StringComparer.Ordinal)
            .ThenBy(f => f.Via, StringComparer.Ordinal).ThenBy(f => f.To, StringComparer.Ordinal).ToArray();
        return new(block, ids, Sorted(roots), Sorted(edges), [.. ids.Where(id => !live.Contains(id))]);
    }
}
