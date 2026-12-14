#:property LangVersion=15.0
#:property PublishAot=false
#nullable enable
using System;

const int iterations = 10_000;
for (int i = 0; i < iterations; i++)
{
    if (CycleCase.Run() != 42)
    {
        throw new InvalidOperationException($"Run failed at iteration {i}");
    }
}

Func<Node> read = EscapeCase.Save();
EscapeCase.ChangeAndClear(read);
if (read().Value != 42 || !ReferenceEquals(read(), read().Next))
{
    throw new InvalidOperationException("The captured alias lost the updated node");
}

Node first = new() { Value = 41 };
ref int field = ref first.Value;
first = new();
field++;
if (field != 42 || first.Value != 0 || ReturnThroughFinally().Value != 42)
{
    throw new InvalidOperationException("Interior reference or pending return failed");
}
Console.WriteLine($"C# PASS: Run=42 x {iterations}, static, closure, ref, finally");

// Each row is a bit set of outgoing targets. Include loops and empty sets.
const int size = 4;
const int all = (1 << size) - 1;
const int graphs = 1 << (size * size);
int[] rows = new int[size];
int[] targets = new int[all + 1];
int cuts = 0, conservative = 0, retained = 0;
for (int graph = 0; graph < graphs; graph++)
{
    Array.Clear(targets);
    for (int u = 0; u < size; u++)
    {
        rows[u] = (graph >> (size * u)) & all;
        for (int set = 1; set <= all; set++)
        {
            if ((set & (1 << u)) != 0)
            {
                targets[set] |= rows[u];
            }
        }
    }

    for (int roots = 0; roots <= all; roots++)
    {
        int live = Reach(rows, roots, all);
        int union = 0;
        for (int batch = 0; batch <= all; batch++)
        {
            int keep = all ^ batch;
            if (((roots | targets[keep]) & batch) != 0)
            {
                if ((live & batch) == 0)
                {
                    conservative++;
                }
                continue;
            }
            if ((batch & live) != 0 || Reach(rows, roots, keep) != live)
            {
                throw new InvalidOperationException($"Unsafe cut {graph}/{roots}/{batch}");
            }
            union |= batch;
            cuts++;
        }
        if (union != (all ^ live))
        {
            throw new InvalidOperationException($"Wrong greatest set {graph}/{roots}");
        }

        // Repeatedly remove nodes without roots or incoming edges (ordinary counting).
        int remaining = all;
        while (remaining != (roots | targets[remaining]))
        {
            remaining = roots | targets[remaining];
        }
        if ((live & ~remaining) != 0)
        {
            throw new InvalidOperationException($"Counting removed a live node {graph}/{roots}");
        }
        if (remaining != live)
        {
            retained++;
        }
    }
}
Console.WriteLine($"Graphs={graphs}, triples={graphs * (all + 1) * (all + 1)}, cuts={cuts}");
Console.WriteLine($"Conservative rejections={conservative}, counting retentions={retained}");

static int Reach(int[] rows, int roots, int keep)
{
    int seen = 0;
    int pending = roots & keep;
    while (pending != 0)
    {
        int u = int.TrailingZeroCount(pending);
        seen |= 1 << u;
        pending = (pending | rows[u]) & keep & ~seen;
    }
    return seen;
}

static Node ReturnThroughFinally()
{
    Node result = new() { Value = 21 };
    try
    {
        return result;
    }
    finally
    {
        result.Value *= 2;
        result = new();
    }
}

public sealed class Node
{
    public int Value;
    public Node? Next;
}

public static class CycleCase
{
    public static int Run()
    {
        Node root = new() { Value = 21 };
        root.Next = root;
        Node alias = root;

        return ReferenceEquals(alias, root) ? root.Value + alias.Value : 0;
    }
}

public static class EscapeCase
{
    private static Node? saved;

    public static Func<Node> Save()
    {
        Node root = new() { Value = 21 };
        root.Next = root;
        Node alias = root;
        saved = alias;
        return () => alias;
    }

    public static void ChangeAndClear(Func<Node> read)
    {
        if (saved is null || !ReferenceEquals(saved, read()))
        {
            throw new InvalidOperationException("The static field lost the alias");
        }
        saved.Value *= 2;
        saved = null;
    }
}
