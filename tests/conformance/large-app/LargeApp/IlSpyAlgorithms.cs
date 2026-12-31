// Adapted from ILSpy (https://github.com/icsharpcode/ILSpy)
// Copyright (c) 2011-2025 AlphaSierraPapa for the ILSpy team
// Licensed under the MIT License; see ../LICENSE-ILSpy.txt.
//
// The algorithms in this file are a standalone adaptation of ILSpy's
// BitSet, Interval/LongSet, graph traversal, dominance and union-find
// utilities. The data structures are deliberately kept small and free of
// LINQ/ImmutableArray so the same source can be compiled by SharpJs and run
// on CoreCLR for two-way validation.

using System;
using System.Numerics;

namespace LargeApp.IlSpyAlgorithms;

/// <summary>
/// Improved version of BitArray, adapted from ICSharpCode.Decompiler.Util.BitSet.
/// Each word needs all 64 bits, including when its high bit and low bit are set together.
/// Mask left shifts explicitly since BigInteger itself has no fixed width.
/// </summary>
public sealed class BitSet
{
    private static BigInteger WordMask => (BigInteger.One << 64) - BigInteger.One;
    private static BigInteger StartMask(int index) => WordMask & (WordMask << (index & 63));
    private BigInteger[] _words;

    public BitSet(int capacity)
    {
        if (capacity < 0) capacity = 0;
        var wordCount = (capacity + 63) >> 6;
        if (wordCount < 1) wordCount = 1;
        _words = new BigInteger[wordCount];
    }

    private BitSet(BigInteger[] words)
    {
        _words = words;
    }

    public int Capacity
    {
        get { return _words.Length * 64; }
    }

    public BitSet Clone()
    {
        var copy = new BigInteger[_words.Length];
        for (var i = 0; i < _words.Length; i++) copy[i] = _words[i];
        return new BitSet(copy);
    }

    public bool this[int index]
    {
        get { return (_words[index >> 6] & (BigInteger.One << (index & 63))) != BigInteger.Zero; }
        set
        {
            if (value) Set(index);
            else Clear(index);
        }
    }

    public bool Any()
    {
        for (var i = 0; i < _words.Length; i++)
            if (_words[i] != BigInteger.Zero) return true;
        return false;
    }

    public int CountSetBits(int startIndex, int endIndex)
    {
        var count = 0;
        var next = NextSetBit(startIndex, endIndex);
        while (next >= 0)
        {
            count++;
            next = NextSetBit(next + 1, endIndex);
        }
        return count;
    }

    public bool All(int startIndex, int endIndex)
    {
        if (startIndex >= endIndex) return true;
        var startWordIndex = startIndex >> 6;
        var endWordIndex = (endIndex - 1) >> 6;
        var startMask = StartMask(startIndex);
        var endMask = WordMask >> (63 - ((endIndex - 1) & 63));
        if (startWordIndex == endWordIndex)
        {
            var mask = startMask & endMask;
            return (_words[startWordIndex] & mask) == mask;
        }
        if ((_words[startWordIndex] & startMask) != startMask) return false;
        for (var i = startWordIndex + 1; i < endWordIndex; i++)
            if (_words[i] != WordMask) return false;
        return (_words[endWordIndex] & endMask) == endMask;
    }

    public bool SetEquals(BitSet other)
    {
        if (_words.Length != other._words.Length) return false;
        for (var i = 0; i < _words.Length; i++)
            if (_words[i] != other._words[i]) return false;
        return true;
    }

    public bool IsSubsetOf(BitSet other)
    {
        if (_words.Length != other._words.Length) return false;
        for (var i = 0; i < _words.Length; i++)
            if ((_words[i] & ~other._words[i]) != BigInteger.Zero) return false;
        return true;
    }

    public bool Overlaps(BitSet other)
    {
        var length = _words.Length < other._words.Length ? _words.Length : other._words.Length;
        for (var i = 0; i < length; i++)
            if ((_words[i] & other._words[i]) != BigInteger.Zero) return true;
        return false;
    }

    public void UnionWith(BitSet other)
    {
        var length = _words.Length < other._words.Length ? _words.Length : other._words.Length;
        for (var i = 0; i < length; i++) _words[i] |= other._words[i];
    }

    public void IntersectWith(BitSet other)
    {
        for (var i = 0; i < _words.Length; i++)
            _words[i] &= i < other._words.Length ? other._words[i] : BigInteger.Zero;
    }

    public void Set(int index)
    {
        _words[index >> 6] |= BigInteger.One << (index & 63);
    }

    public void SetRange(int startIndex, int endIndex)
    {
        if (startIndex >= endIndex) return;
        var startWordIndex = startIndex >> 6;
        var endWordIndex = (endIndex - 1) >> 6;
        var startMask = StartMask(startIndex);
        var endMask = WordMask >> (63 - ((endIndex - 1) & 63));
        if (startWordIndex == endWordIndex)
        {
            _words[startWordIndex] |= startMask & endMask;
            return;
        }
        _words[startWordIndex] |= startMask;
        for (var i = startWordIndex + 1; i < endWordIndex; i++) _words[i] = WordMask;
        _words[endWordIndex] |= endMask;
    }

    public void Clear(int index)
    {
        _words[index >> 6] &= ~(BigInteger.One << (index & 63));
    }

    public void ClearRange(int startIndex, int endIndex)
    {
        if (startIndex >= endIndex) return;
        var startWordIndex = startIndex >> 6;
        var endWordIndex = (endIndex - 1) >> 6;
        var startMask = StartMask(startIndex);
        var endMask = WordMask >> (63 - ((endIndex - 1) & 63));
        if (startWordIndex == endWordIndex)
        {
            _words[startWordIndex] &= ~(startMask & endMask);
            return;
        }
        _words[startWordIndex] &= ~startMask;
        for (var i = startWordIndex + 1; i < endWordIndex; i++) _words[i] = BigInteger.Zero;
        _words[endWordIndex] &= ~endMask;
    }

    public void ClearAll()
    {
        for (var i = 0; i < _words.Length; i++) _words[i] = BigInteger.Zero;
    }

    public int NextSetBit(int startIndex, int endIndex)
    {
        if (startIndex < 0) startIndex = 0;
        if (endIndex > Capacity) endIndex = Capacity;
        if (startIndex >= endIndex) return -1;
        var startWordIndex = startIndex >> 6;
        var endWordIndex = (endIndex - 1) >> 6;
        var startMask = StartMask(startIndex);
        var endMask = WordMask >> (63 - ((endIndex - 1) & 63));
        if (startWordIndex == endWordIndex)
        {
            var masked = _words[startWordIndex] & startMask & endMask;
            if (masked != BigInteger.Zero) return (startWordIndex << 6) + TrailingZeroCount(masked);
            return -1;
        }
        var word = _words[startWordIndex] & startMask;
        if (word != BigInteger.Zero) return (startWordIndex << 6) + TrailingZeroCount(word);
        for (var i = startWordIndex + 1; i < endWordIndex; i++)
        {
            word = _words[i];
            if (word != BigInteger.Zero) return (i << 6) + TrailingZeroCount(word);
        }
        word = _words[endWordIndex] & endMask;
        if (word != BigInteger.Zero) return (endWordIndex << 6) + TrailingZeroCount(word);
        return -1;
    }

    public void ReplaceWith(BitSet incoming)
    {
        var length = _words.Length < incoming._words.Length ? _words.Length : incoming._words.Length;
        for (var i = 0; i < length; i++) _words[i] = incoming._words[i];
        for (var i = length; i < _words.Length; i++) _words[i] = BigInteger.Zero;
    }

    private static int TrailingZeroCount(BigInteger value)
    {
        var count = 0;
        while ((value & BigInteger.One) == BigInteger.Zero)
        {
            value >>= 1;
            count++;
        }
        return count;
    }
}

/// <summary>Half-closed integer interval [Start, End), adapted from ILSpy's Interval.</summary>
public struct Interval
{
    public int Start;
    public int End;

    public Interval(int start, int end)
    {
        if (!(start <= unchecked(end - 1) || start == end))
            throw new ArgumentException("The end must be after the start.", nameof(end));
        Start = start;
        End = end;
    }

    public int InclusiveEnd
    {
        get { return unchecked(End - 1); }
    }

    public bool IsEmpty
    {
        get { return Start > InclusiveEnd; }
    }

    public bool Contains(int value)
    {
        return Start <= value && value <= InclusiveEnd;
    }

    public Interval Intersect(Interval other)
    {
        var start = Start > other.Start ? Start : other.Start;
        var inclusiveEnd = InclusiveEnd < other.InclusiveEnd ? InclusiveEnd : other.InclusiveEnd;
        if (start <= inclusiveEnd) return new Interval(start, unchecked(inclusiveEnd + 1));
        return default;
    }
}

/// <summary>Half-closed 64-bit interval [Start, End), adapted from ILSpy's LongInterval.</summary>
public struct LongInterval
{
    // The half-open endpoint wraps from 2^63 to -2^63. Construct both bounds
    // in the exact domain so adjacent values at the boundary remain distinct.
    public static BigInteger MinValue => -(BigInteger.One << 63);
    public static BigInteger MaxValue => ~MinValue;
    internal static BigInteger Mask => (BigInteger.One << 64) - BigInteger.One;
    internal static BigInteger Wrap(BigInteger value) => ((value - MinValue) & Mask) + MinValue;
    public BigInteger Start;
    public BigInteger End;

    public LongInterval(BigInteger start, BigInteger end)
    {
        if (!(start <= Wrap(end - BigInteger.One) || start == end))
            throw new ArgumentException("The end must be after the start.", nameof(end));
        Start = start;
        End = end;
    }

    public static LongInterval Inclusive(BigInteger start, BigInteger inclusiveEnd)
    {
        if (!(start <= inclusiveEnd))
            throw new ArgumentException("The inclusive end must not precede the start.");
        return new LongInterval(start, Wrap(inclusiveEnd + BigInteger.One));
    }

    public BigInteger InclusiveEnd
    {
        get { return Wrap(End - BigInteger.One); }
    }

    public bool IsEmpty
    {
        get { return Start > InclusiveEnd; }
    }

    public bool Contains(BigInteger value)
    {
        return Start <= value && value <= InclusiveEnd;
    }

    public LongInterval Intersect(LongInterval other)
    {
        var start = Start > other.Start ? Start : other.Start;
        var inclusiveEnd = InclusiveEnd < other.InclusiveEnd ? InclusiveEnd : other.InclusiveEnd;
        if (start <= inclusiveEnd) return new LongInterval(start, Wrap(inclusiveEnd + BigInteger.One));
        return default;
    }
}

/// <summary>
/// Sorted, merged set of 64-bit intervals adapted from ILSpy's LongSet.
/// The implementation uses plain arrays instead of ImmutableArray so the same
/// algorithm can be compiled by SharpJs without extra BCL bindings.
/// </summary>
public sealed class LongSet
{
    private LongInterval[] _intervals;

    private LongSet(LongInterval[] intervals)
    {
        _intervals = intervals;
    }

    public static LongSet Empty()
    {
        return new LongSet(new LongInterval[0]);
    }

    public static LongSet Universe()
    {
        var intervals = new LongInterval[1];
        intervals[0] = LongInterval.Inclusive(LongInterval.MinValue, LongInterval.MaxValue);
        return new LongSet(intervals);
    }

    public static LongSet FromIntervals(LongInterval[] input, int count)
    {
        if (count <= 0) return Empty();
        var sorted = new LongInterval[count];
        var size = 0;
        for (var i = 0; i < count; i++)
            if (!input[i].IsEmpty) sorted[size++] = input[i];
        if (size == 0) return Empty();
        InsertionSort(sorted, size);
        var merged = new LongInterval[size];
        var mergedCount = 0;
        for (var i = 0; i < size; i++)
        {
            var current = sorted[i];
            if (mergedCount == 0)
            {
                merged[mergedCount++] = current;
                continue;
            }
            var last = merged[mergedCount - 1];
            if (last.End == LongInterval.MinValue) continue;
            if (current.Start <= last.End)
            {
                var end = current.End == LongInterval.MinValue ? LongInterval.MinValue : (current.End > last.End ? current.End : last.End);
                merged[mergedCount - 1] = new LongInterval(last.Start, end);
            }
            else
            {
                merged[mergedCount++] = current;
            }
        }
        var result = new LongInterval[mergedCount];
        for (var i = 0; i < mergedCount; i++) result[i] = merged[i];
        return new LongSet(result);
    }

    private static void InsertionSort(LongInterval[] intervals, int count)
    {
        for (var i = 1; i < count; i++)
        {
            var value = intervals[i];
            var j = i - 1;
            while (j >= 0 && intervals[j].Start > value.Start)
            {
                intervals[j + 1] = intervals[j];
                j--;
            }
            intervals[j + 1] = value;
        }
    }

    public bool IsEmpty
    {
        get { return _intervals.Length == 0; }
    }

    public int IntervalCount
    {
        get { return _intervals.Length; }
    }

    public LongInterval GetInterval(int index)
    {
        return _intervals[index];
    }

    public BigInteger Count()
    {
        unchecked
        {
            BigInteger count = BigInteger.Zero;
            for (var i = 0; i < _intervals.Length; i++)
                count += _intervals[i].End - _intervals[i].Start;
            count &= LongInterval.Mask;
            if (count == BigInteger.Zero && _intervals.Length != 0) return LongInterval.Mask;
            return count;
        }
    }

    public LongSet IntersectWith(LongSet other)
    {
        var capacity = _intervals.Length + other._intervals.Length;
        if (capacity == 0) return Empty();
        var result = new LongInterval[capacity];
        var count = 0;
        var i = 0;
        var j = 0;
        while (i < _intervals.Length && j < other._intervals.Length)
        {
            var a = _intervals[i];
            var b = other._intervals[j];
            var intersection = a.Intersect(b);
            if (!intersection.IsEmpty) result[count++] = intersection;
            if (a.InclusiveEnd < b.InclusiveEnd) i++;
            else j++;
        }
        return FromIntervals(result, count);
    }

    public bool Overlaps(LongSet other)
    {
        var i = 0;
        var j = 0;
        while (i < _intervals.Length && j < other._intervals.Length)
        {
            var a = _intervals[i];
            var b = other._intervals[j];
            if (a.Start <= b.InclusiveEnd && b.Start <= a.InclusiveEnd) return true;
            if (a.InclusiveEnd < b.InclusiveEnd) i++;
            else j++;
        }
        return false;
    }

    public LongSet UnionWith(LongSet other)
    {
        var capacity = _intervals.Length + other._intervals.Length;
        if (capacity == 0) return Empty();
        var combined = new LongInterval[capacity];
        for (var i = 0; i < _intervals.Length; i++) combined[i] = _intervals[i];
        for (var i = 0; i < other._intervals.Length; i++) combined[_intervals.Length + i] = other._intervals[i];
        return FromIntervals(combined, capacity);
    }

    public LongSet AddOffset(BigInteger offset)
    {
        if (offset == BigInteger.Zero) return this;
        if (_intervals.Length == 0) return Empty();
        var capacity = _intervals.Length * 2;
        var result = new LongInterval[capacity];
        var count = 0;
        for (var i = 0; i < _intervals.Length; i++)
        {
            var element = _intervals[i];
            var newStart = LongInterval.Wrap(element.Start + offset);
            var newInclusiveEnd = LongInterval.Wrap(element.InclusiveEnd + offset);
            if (newStart <= newInclusiveEnd)
            {
                result[count++] = LongInterval.Inclusive(newStart, newInclusiveEnd);
            }
            else
            {
                result[count++] = LongInterval.Inclusive(newStart, LongInterval.MaxValue);
                result[count++] = LongInterval.Inclusive(LongInterval.MinValue, newInclusiveEnd);
            }
        }
        return FromIntervals(result, count);
    }

    public LongSet Invert()
    {
        if (_intervals.Length == 0) return Universe();
        var result = new LongInterval[_intervals.Length + 1];
        var count = 0;
        var previousEnd = LongInterval.MinValue;
        for (var i = 0; i < _intervals.Length; i++)
        {
            var interval = _intervals[i];
            if (interval.Start > previousEnd)
                result[count++] = new LongInterval(previousEnd, interval.Start);
            previousEnd = interval.End;
        }
        if (previousEnd != LongInterval.MinValue)
            result[count++] = new LongInterval(previousEnd, LongInterval.MinValue);
        return FromIntervals(result, count);
    }

    public LongSet ExceptWith(LongSet other)
    {
        return IntersectWith(other.Invert());
    }

    public bool Contains(BigInteger value)
    {
        var index = UpperBound(value);
        return index > 0 && _intervals[index - 1].Contains(value);
    }

    public bool SetEquals(LongSet other)
    {
        if (_intervals.Length != other._intervals.Length) return false;
        for (var i = 0; i < _intervals.Length; i++)
            if (_intervals[i].Start != other._intervals[i].Start || _intervals[i].End != other._intervals[i].End)
                return false;
        return true;
    }

    public bool IsSubsetOf(LongSet other)
    {
        return UnionWith(other).SetEquals(other);
    }

    private int UpperBound(BigInteger value)
    {
        var min = 0;
        var max = _intervals.Length - 1;
        while (max >= min)
        {
            var middle = min + ((max - min) >> 1);
            var interval = _intervals[middle];
            if (value < interval.Start)
            {
                max = middle - 1;
                continue;
            }
            if (value > interval.End)
            {
                min = middle + 1;
                continue;
            }
            return middle + 1;
        }
        return min;
    }
}

/// <summary>A control-flow node adapted from ILSpy's FlowAnalysis.ControlFlowNode.</summary>
public sealed class ControlFlowNode
{
    public int UserIndex;
    public bool Visited;
    public int PostOrderNumber = -1;
    public int ImmediateDominator = -1;
    public int[] Successors;
    public int[] Predecessors;
    public int SuccessorCount;
    public int PredecessorCount;

    public ControlFlowNode(int userIndex, int capacity)
    {
        UserIndex = userIndex;
        if (capacity < 1) capacity = 1;
        Successors = new int[capacity];
        Predecessors = new int[capacity];
    }

    public void AddEdgeTo(ControlFlowNode target)
    {
        if (SuccessorCount == Successors.Length)
        {
            var grown = new int[Successors.Length * 2];
            for (var i = 0; i < SuccessorCount; i++) grown[i] = Successors[i];
            Successors = grown;
        }
        Successors[SuccessorCount++] = target.UserIndex;
        if (target.PredecessorCount == target.Predecessors.Length)
        {
            var grown = new int[target.Predecessors.Length * 2];
            for (var i = 0; i < target.PredecessorCount; i++) grown[i] = target.Predecessors[i];
            target.Predecessors = grown;
        }
        target.Predecessors[target.PredecessorCount++] = UserIndex;
    }

    public bool IsReachable
    {
        get { return PostOrderNumber >= 0; }
    }
}

/// <summary>Directed graph used by the large-app dominance workload.</summary>
public sealed class ControlFlowGraph
{
    public ControlFlowNode[] Nodes;
    public int EntryIndex;

    public ControlFlowGraph(int nodeCount, int defaultEdgeCapacity)
    {
        if (nodeCount < 1) nodeCount = 1;
        Nodes = new ControlFlowNode[nodeCount];
        for (var i = 0; i < nodeCount; i++) Nodes[i] = new ControlFlowNode(i, defaultEdgeCapacity);
        EntryIndex = 0;
    }

    public void AddEdge(int from, int to)
    {
        if (from < 0 || from >= Nodes.Length || to < 0 || to >= Nodes.Length) return;
        Nodes[from].AddEdgeTo(Nodes[to]);
    }
}

/// <summary>Order produced by one iterative depth-first traversal.</summary>
public sealed class TraversalOrder
{
    public int[] PreOrder;
    public int PreOrderCount;
    public int[] PostOrder;
    public int PostOrderCount;

    public TraversalOrder(int capacity)
    {
        PreOrder = new int[capacity];
        PostOrder = new int[capacity];
    }
}

/// <summary>
/// Iterative graph traversal adapted from ILSpy's Util.GraphTraversal.
/// The work list stores visit continuations so large graphs do not consume
/// the managed stack.
/// </summary>
public static class GraphTraversal
{
    public static TraversalOrder DepthFirstSearch(ControlFlowNode[] nodes, int startIndex)
    {
        var order = new TraversalOrder(nodes.Length);
        if (startIndex < 0 || startIndex >= nodes.Length) return order;
        var visited = new bool[nodes.Length];
        var stackNode = new int[nodes.Length];
        var stackPosition = new int[nodes.Length];
        var top = 0;
        stackNode[0] = startIndex;
        stackPosition[0] = 0;
        visited[startIndex] = true;
        order.PreOrder[order.PreOrderCount++] = startIndex;
        while (top >= 0)
        {
            var nodeIndex = stackNode[top];
            var node = nodes[nodeIndex];
            var position = stackPosition[top];
            if (position < node.SuccessorCount)
            {
                stackPosition[top] = position + 1;
                var child = node.Successors[position];
                if (visited[child]) continue;
                visited[child] = true;
                order.PreOrder[order.PreOrderCount++] = child;
                top++;
                stackNode[top] = child;
                stackPosition[top] = 0;
            }
            else
            {
                order.PostOrder[order.PostOrderCount++] = nodeIndex;
                top--;
            }
        }
        return order;
    }

    public static TraversalOrder ReversePostOrder(ControlFlowNode[] nodes, int startIndex)
    {
        var forward = DepthFirstSearch(nodes, startIndex);
        var reversed = new TraversalOrder(nodes.Length);
        reversed.PreOrderCount = forward.PostOrderCount;
        reversed.PostOrderCount = forward.PreOrderCount;
        for (var i = 0; i < forward.PostOrderCount; i++)
            reversed.PreOrder[i] = forward.PostOrder[forward.PostOrderCount - 1 - i];
        for (var i = 0; i < forward.PreOrderCount; i++)
            reversed.PostOrder[i] = forward.PreOrder[forward.PreOrderCount - 1 - i];
        return reversed;
    }
}

/// <summary>Dominator tree and dominance frontier analysis adapted from ILSpy's FlowAnalysis.Dominance.</summary>
public static class Dominance
{
    public static void ComputeDominance(ControlFlowGraph graph)
    {
        var nodes = graph.Nodes;
        for (var i = 0; i < nodes.Length; i++)
        {
            nodes[i].ImmediateDominator = -1;
            nodes[i].PostOrderNumber = -1;
            nodes[i].Visited = false;
        }
        var order = GraphTraversal.DepthFirstSearch(nodes, graph.EntryIndex);
        for (var i = 0; i < order.PostOrderCount; i++)
            nodes[order.PostOrder[i]].PostOrderNumber = i;
        var entry = nodes[graph.EntryIndex];
        entry.ImmediateDominator = graph.EntryIndex;
        var changed = true;
        while (changed)
        {
            changed = false;
            for (var i = order.PostOrderCount - 2; i >= 0; i--)
            {
                var node = nodes[order.PostOrder[i]];
                var newDominator = -1;
                for (var p = 0; p < node.PredecessorCount; p++)
                {
                    var predecessor = node.Predecessors[p];
                    if (nodes[predecessor].ImmediateDominator < 0) continue;
                    if (newDominator < 0) newDominator = predecessor;
                    else newDominator = FindCommonDominator(nodes, predecessor, newDominator);
                }
                if (newDominator >= 0 && newDominator != node.ImmediateDominator)
                {
                    node.ImmediateDominator = newDominator;
                    changed = true;
                }
            }
        }
        entry.ImmediateDominator = -1;
    }

    public static int FindCommonDominator(ControlFlowNode[] nodes, int a, int b)
    {
        while (a != b)
        {
            while (nodes[a].PostOrderNumber < nodes[b].PostOrderNumber)
                a = nodes[a].ImmediateDominator;
            while (nodes[b].PostOrderNumber < nodes[a].PostOrderNumber)
                b = nodes[b].ImmediateDominator;
        }
        return a;
    }

    public static bool Dominates(ControlFlowGraph graph, int dominator, int node)
    {
        var nodes = graph.Nodes;
        var current = node;
        while (current >= 0)
        {
            if (current == dominator) return true;
            if (current == graph.EntryIndex) return dominator == graph.EntryIndex;
            current = nodes[current].ImmediateDominator;
        }
        return false;
    }

    /// <summary>
    /// Marks nodes with a reachable exit or a non-empty dominance frontier.
    /// Adapted from ILSpy's Dominance.MarkNodesWithReachableExits.
    /// </summary>
    public static void MarkNodesWithReachableExits(ControlFlowGraph graph, bool[] marked)
    {
        var nodes = graph.Nodes;
        for (var i = 0; i < nodes.Length; i++)
        {
            var node = nodes[i];
            if (!node.IsReachable) continue;
            var isJoin = node.PredecessorCount >= 2 ||
                (node.PredecessorCount >= 1 && i == graph.EntryIndex);
            if (!isJoin) continue;
            for (var p = 0; p < node.PredecessorCount; p++)
            {
                var runner = node.Predecessors[p];
                while (runner >= 0 && runner != node.ImmediateDominator && runner != i)
                {
                    marked[runner] = true;
                    runner = nodes[runner].ImmediateDominator;
                }
            }
        }
    }
}

/// <summary>Union-find with path compression and union by rank, adapted from ILSpy's Util.UnionFind.</summary>
public sealed class UnionFind
{
    private int[] _parent;
    private byte[] _rank;
    private int _components;

    public UnionFind(int count)
    {
        if (count < 0) count = 0;
        _parent = new int[count];
        _rank = new byte[count];
        _components = count;
        for (var i = 0; i < count; i++) _parent[i] = i;
    }

    public int Count
    {
        get { return _components; }
    }

    public int Find(int element)
    {
        var root = element;
        while (_parent[root] != root) root = _parent[root];
        while (_parent[element] != element)
        {
            var next = _parent[element];
            _parent[element] = root;
            element = next;
        }
        return root;
    }

    public bool Merge(int left, int right)
    {
        var rootLeft = Find(left);
        var rootRight = Find(right);
        if (rootLeft == rootRight) return false;
        if (_rank[rootLeft] < _rank[rootRight])
        {
            _parent[rootLeft] = rootRight;
        }
        else if (_rank[rootLeft] > _rank[rootRight])
        {
            _parent[rootRight] = rootLeft;
        }
        else
        {
            _parent[rootRight] = rootLeft;
            _rank[rootLeft] = (byte)(_rank[rootLeft] + 1);
        }
        _components--;
        return true;
    }
}
