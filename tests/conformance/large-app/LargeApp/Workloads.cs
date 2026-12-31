using System.Numerics;
using System.Text;
using SharpJs.Web;

namespace LargeApp;

/// <summary>
/// Deterministic workload over ILSpy's BitSet algorithm. The returned integer is a
/// compact observation of range, overlap, clone and iteration behaviour.
/// </summary>
internal static class BitSetWorkloads
{
    public static int Run()
    {
        var bits = new IlSpyAlgorithms.BitSet(2048);
        bits.SetRange(3, 130);
        bits.SetRange(500, 777);
        bits.Set(2047);
        bits.ClearRange(17, 90);
        bits.Clear(600);

        var clone = bits.Clone();
        clone.SetRange(1000, 1100);
        clone.Clear(2047);
        bits.UnionWith(clone);

        var other = new IlSpyAlgorithms.BitSet(2048);
        other.SetRange(50, 150);
        other.SetRange(900, 1010);
        other.Set(2047);

        var overlap = bits.Overlaps(other) ? 1 : 0;
        var all = bits.All(1000, 1100) ? 1 : 0;
        var subset = clone.IsSubsetOf(bits) ? 1 : 0;
        var equal = clone.SetEquals(clone.Clone()) ? 1 : 0;
        var count = bits.CountSetBits(0, bits.Capacity);
        var first = bits.NextSetBit(0, bits.Capacity);
        var last = bits.NextSetBit(1, bits.Capacity);
        var after = bits.NextSetBit(2048, 2048);

        bits.IntersectWith(other);
        var intersectionCount = bits.CountSetBits(0, bits.Capacity);

        var result = 0;
        result = unchecked(result * 31 + overlap);
        result = unchecked(result * 31 + all);
        result = unchecked(result * 31 + subset);
        result = unchecked(result * 31 + equal);
        result = unchecked(result * 31 + count);
        result = unchecked(result * 31 + first);
        result = unchecked(result * 31 + last);
        result = unchecked(result * 31 + after);
        result = unchecked(result * 31 + intersectionCount);
        return result;
    }
}

/// <summary>
/// Deterministic workload over ILSpy's interval-set algorithms (Union, Intersect,
/// Invert, Except, AddOffset and Contains). It mirrors the state-set algebra used
/// by ILSpy's switch and state-range analyses.
/// </summary>
internal static class LongSetWorkloads
{
    public static int Run()
    {
        var a = IlSpyAlgorithms.LongSet.FromIntervals(new[]
        {
            new IlSpyAlgorithms.LongInterval(0, 10),
            new IlSpyAlgorithms.LongInterval(20, 30),
            new IlSpyAlgorithms.LongInterval(40, 50)
        }, 3);

        var b = IlSpyAlgorithms.LongSet.FromIntervals(new[]
        {
            new IlSpyAlgorithms.LongInterval(5, 25),
            new IlSpyAlgorithms.LongInterval(45, 60)
        }, 2);

        var union = a.UnionWith(b);
        var intersection = a.IntersectWith(b);
        var inverted = a.Invert();
        var excepted = a.ExceptWith(b);
        var shifted = a.AddOffset(100);
        var universe = IlSpyAlgorithms.LongSet.Universe();
        var empty = IlSpyAlgorithms.LongSet.Empty();

        var result = 0;
        result = unchecked(result * 31 + union.IntervalCount);
        result = unchecked(result * 31 + (union.Count() > BigInteger.Zero ? 1 : 0));
        result = unchecked(result * 31 + intersection.IntervalCount);
        result = unchecked(result * 31 + inverted.IntervalCount);
        result = unchecked(result * 31 + excepted.IntervalCount);
        result = unchecked(result * 31 + shifted.IntervalCount);
        result = unchecked(result * 31 + (universe.Contains(IlSpyAlgorithms.LongInterval.MinValue) ? 1 : 0));
        result = unchecked(result * 31 + (universe.Contains(IlSpyAlgorithms.LongInterval.MaxValue) ? 1 : 0));
        result = unchecked(result * 31 + (empty.IsEmpty ? 1 : 0));
        result = unchecked(result * 31 + (a.Contains(9) ? 1 : 0));
        result = unchecked(result * 31 + (a.Contains(10) ? 1 : 0));
        result = unchecked(result * 31 + (shifted.Contains(149) ? 1 : 0));
        result = unchecked(result * 31 + (a.IsSubsetOf(union) ? 1 : 0));
        result = unchecked(result * 31 + (union.Overlaps(b) ? 1 : 0));
        result = unchecked(result * 31 + (excepted.Overlaps(b) ? 1 : 0));

        var split = IlSpyAlgorithms.LongSet.FromIntervals(new[]
        {
            IlSpyAlgorithms.LongInterval.Inclusive(IlSpyAlgorithms.LongInterval.MaxValue - 2, IlSpyAlgorithms.LongInterval.MaxValue)
        }, 1).AddOffset(1);
        result = unchecked(result * 31 + split.IntervalCount);
        result = unchecked(result * 31 + (split.Contains(IlSpyAlgorithms.LongInterval.MinValue) ? 1 : 0));
        result = unchecked(result * 31 + (split.Contains(IlSpyAlgorithms.LongInterval.MaxValue) ? 1 : 0));
        return result;
    }
}

/// <summary>
/// Builds a graph with sequential edges, forward shortcuts, a loop and a back edge,
/// then computes iterative DFS order, immediate dominators and dominance frontiers.
/// </summary>
internal static class DominanceWorkloads
{
    public static int Run()
    {
        const int NodeCount = 512;
        var graph = new IlSpyAlgorithms.ControlFlowGraph(NodeCount, 4);
        for (var i = 0; i < NodeCount - 1; i++)
        {
            graph.AddEdge(i, i + 1);
            if (i % 3 == 0 && i + 2 < NodeCount) graph.AddEdge(i, i + 2);
            if (i % 7 == 0 && i + 5 < NodeCount) graph.AddEdge(i, i + 5);
        }
        graph.AddEdge(NodeCount - 2, 1);
        graph.AddEdge(NodeCount - 1, NodeCount - 2);
        graph.AddEdge(3, 0);

        var order = IlSpyAlgorithms.GraphTraversal.DepthFirstSearch(graph.Nodes, graph.EntryIndex);
        var reverse = IlSpyAlgorithms.GraphTraversal.ReversePostOrder(graph.Nodes, graph.EntryIndex);
        IlSpyAlgorithms.Dominance.ComputeDominance(graph);

        var marked = new bool[NodeCount];
        IlSpyAlgorithms.Dominance.MarkNodesWithReachableExits(graph, marked);

        var reachable = 0;
        var dominatedByEntry = 0;
        var frontier = 0;
        var postOrderSum = 0;
        var dominatorDepthSum = 0;
        for (var i = 0; i < NodeCount; i++)
        {
            if (graph.Nodes[i].IsReachable)
            {
                reachable++;
                postOrderSum = unchecked(postOrderSum + graph.Nodes[i].PostOrderNumber);
            }
            if (IlSpyAlgorithms.Dominance.Dominates(graph, graph.EntryIndex, i)) dominatedByEntry++;
            if (marked[i]) frontier++;
            dominatorDepthSum = unchecked(dominatorDepthSum + DominatorDepth(graph, i));
        }

        var result = 0;
        result = unchecked(result * 31 + order.PreOrderCount);
        result = unchecked(result * 31 + order.PostOrderCount);
        result = unchecked(result * 31 + reverse.PreOrderCount);
        result = unchecked(result * 31 + reachable);
        result = unchecked(result * 31 + dominatedByEntry);
        result = unchecked(result * 31 + frontier);
        result = unchecked(result * 31 + postOrderSum);
        result = unchecked(result * 31 + dominatorDepthSum);
        return result;
    }

    private static int DominatorDepth(IlSpyAlgorithms.ControlFlowGraph graph, int node)
    {
        var depth = 0;
        var current = node;
        while (current >= 0 && current != graph.EntryIndex)
        {
            depth++;
            current = graph.Nodes[current].ImmediateDominator;
            if (depth > graph.Nodes.Length) break;
        }
        return depth;
    }
}

/// <summary>Graph traversal and union-find workload, including disconnected components.</summary>
internal static class GraphWorkloads
{
    public static int Run()
    {
        const int NodeCount = 384;
        var graph = new IlSpyAlgorithms.ControlFlowGraph(NodeCount, 3);
        var union = new IlSpyAlgorithms.UnionFind(NodeCount);
        var edgeCount = 0;
        for (var i = 0; i < NodeCount - 1; i++)
        {
            graph.AddEdge(i, i + 1);
            union.Merge(i, i + 1);
            edgeCount++;
            if (i % 5 == 0 && i + 3 < NodeCount)
            {
                graph.AddEdge(i, i + 3);
                union.Merge(i, i + 3);
                edgeCount++;
            }
            if (i % 17 == 0 && i + 11 < NodeCount)
            {
                graph.AddEdge(i, i + 11);
                union.Merge(i, i + 11);
                edgeCount++;
            }
        }
        for (var i = 0; i < NodeCount; i += 19)
        {
            var target = NodeCount - 1 - i;
            if (target > 0)
            {
                graph.AddEdge(i, target);
                union.Merge(i, target);
                edgeCount++;
            }
        }

        var order = IlSpyAlgorithms.GraphTraversal.DepthFirstSearch(graph.Nodes, 0);
        var reverse = IlSpyAlgorithms.GraphTraversal.ReversePostOrder(graph.Nodes, 0);
        var root = union.Find(0);
        var sameRoot = 0;
        for (var i = 0; i < NodeCount; i++)
            if (union.Find(i) == root) sameRoot++;

        var result = 0;
        result = unchecked(result * 31 + edgeCount);
        result = unchecked(result * 31 + order.PreOrderCount);
        result = unchecked(result * 31 + order.PostOrderCount);
        result = unchecked(result * 31 + reverse.PreOrderCount);
        result = unchecked(result * 31 + union.Count);
        result = unchecked(result * 31 + sameRoot);
        return result;
    }
}

/// <summary>
/// Backtracking sequence matcher modelled on ILSpy's PatternMatching collection
/// engine. It covers Repeat, Optional, Choice and checkpoint restoration without
/// depending on ILSpy's C# AST types.
/// </summary>
internal static class PatternWorkloads
{
    private const int RepeatAny = -1;
    private const int RepeatAtLeastTwo = -2;
    private const int OptionalAny = -3;
    private const int ChoiceSevenOrEight = -4;

    private static int[] Sequence(int a, int b, int c = 0, int d = 0, int e = 0, int f = 0)
    {
        var values = new int[f != 0 ? 6 : e != 0 ? 5 : d != 0 ? 4 : c != 0 ? 3 : 2];
        values[0] = a;
        values[1] = b;
        if (c != 0) values[2] = c;
        if (d != 0) values[3] = d;
        if (e != 0) values[4] = e;
        if (f != 0) values[5] = f;
        return values;
    }

    public static int Run()
    {
        var result = 0;
        result = unchecked(result * 31 + CountMatches(
            Sequence(1, RepeatAny, 9),
            Sequence(1, 2, 3, 4, 5, 9)));
        result = unchecked(result * 31 + CountMatches(
            Sequence(1, RepeatAtLeastTwo, 9),
            Sequence(1, 2, 3, 9)));
        result = unchecked(result * 31 + CountMatches(
            Sequence(1, RepeatAtLeastTwo, 9),
            Sequence(1, 2, 9)));
        result = unchecked(result * 31 + CountMatches(
            Sequence(OptionalAny, ChoiceSevenOrEight, 4),
            Sequence(7, 4)));
        result = unchecked(result * 31 + CountMatches(
            Sequence(OptionalAny, ChoiceSevenOrEight, 4),
            Sequence(5, 8, 4)));
        result = unchecked(result * 31 + CountMatches(
            Sequence(RepeatAny, ChoiceSevenOrEight, RepeatAny),
            Sequence(1, 2, 8, 3, 4)));
        result = unchecked(result * 31 + CountMatches(
            Sequence(6, OptionalAny, 6),
            Sequence(6, 6)));
        result = unchecked(result * 31 + CountMatches(
            Sequence(1, 2, 3),
            Sequence(1, 2, 4)));
        return result;
    }

    private static int CountMatches(int[] pattern, int[] input)
    {
        var budget = new int[1];
        budget[0] = 10000;
        return Match(pattern, input, 0, 0, budget) ? 1 : 0;
    }

    private static bool Match(int[] pattern, int[] input, int patternIndex, int inputIndex, int[] budget)
    {
        if (budget[0] <= 0) return false;
        budget[0]--;
        if (patternIndex >= pattern.Length) return inputIndex == input.Length;
        var token = pattern[patternIndex];
        if (token >= 0)
        {
            if (inputIndex >= input.Length || input[inputIndex] != token) return false;
            return Match(pattern, input, patternIndex + 1, inputIndex + 1, budget);
        }
        if (token == ChoiceSevenOrEight)
        {
            if (inputIndex >= input.Length) return false;
            if (input[inputIndex] != 7 && input[inputIndex] != 8) return false;
            return Match(pattern, input, patternIndex + 1, inputIndex + 1, budget);
        }
        if (token == OptionalAny)
        {
            if (Match(pattern, input, patternIndex + 1, inputIndex, budget)) return true;
            if (inputIndex >= input.Length) return false;
            return Match(pattern, input, patternIndex + 1, inputIndex + 1, budget);
        }
        var minimum = token == RepeatAtLeastTwo ? 2 : 0;
        var consumed = 0;
        while (inputIndex + consumed < input.Length)
        {
            if (Match(pattern, input, patternIndex + 1, inputIndex + consumed, budget)) return true;
            consumed++;
            if (consumed >= 16) break;
        }
        if (consumed >= minimum)
            return Match(pattern, input, patternIndex + 1, inputIndex + consumed, budget);
        return false;
    }
}

/// <summary>
/// Models ILSpy's state-range propagation across a switch with state intersections,
/// exits and an inverted false branch.
/// </summary>
internal static class StateRangeWorkloads
{
    public static int Run()
    {
        var input = IlSpyAlgorithms.LongSet.FromIntervals(new[]
        {
            new IlSpyAlgorithms.LongInterval(0, 32),
            new IlSpyAlgorithms.LongInterval(40, 48)
        }, 2);

        var caseA = IlSpyAlgorithms.LongSet.FromIntervals(new[]
        {
            new IlSpyAlgorithms.LongInterval(0, 8),
            new IlSpyAlgorithms.LongInterval(40, 44)
        }, 2);
        var caseB = IlSpyAlgorithms.LongSet.FromIntervals(new[]
        {
            new IlSpyAlgorithms.LongInterval(4, 20)
        }, 1);
        var caseC = IlSpyAlgorithms.LongSet.FromIntervals(new[]
        {
            new IlSpyAlgorithms.LongInterval(20, 32)
        }, 1);

        var a = input.IntersectWith(caseA);
        var b = input.IntersectWith(caseB);
        var c = input.IntersectWith(caseC);
        var union = a.UnionWith(b).UnionWith(c);
        var remaining = input.ExceptWith(union);
        var falseBranch = input.Invert().IntersectWith(IlSpyAlgorithms.LongSet.FromIntervals(new[]
        {
            new IlSpyAlgorithms.LongInterval(0, 64)
        }, 1));

        var result = 0;
        result = unchecked(result * 31 + a.IntervalCount);
        result = unchecked(result * 31 + b.IntervalCount);
        result = unchecked(result * 31 + c.IntervalCount);
        result = unchecked(result * 31 + union.IntervalCount);
        result = unchecked(result * 31 + remaining.IntervalCount);
        result = unchecked(result * 31 + falseBranch.IntervalCount);
        result = unchecked(result * 31 + (a.Contains(2) ? 1 : 0));
        result = unchecked(result * 31 + (b.Contains(12) ? 1 : 0));
        result = unchecked(result * 31 + (c.Contains(31) ? 1 : 0));
        result = unchecked(result * 31 + (remaining.Contains(44) ? 1 : 0));
        return result;
    }
}
