using System.Numerics;
using Fastenshtein;
using ICSharpCode.Decompiler.Util;
using SharpJs.Web;

namespace RealLibrary;

/// <summary>
/// Thin ES module surface over unmodified third-party assemblies.
/// Every algorithm under test is executed from referenced package IL;
/// this type only supplies deterministic inputs and combines the results.
/// </summary>
[Chunk("real-library.js")]
public static class RealLibraryModule
{
    public static BigInteger Run()
    {
        // Construct the original seed from exact halves before the first multiply.
        const long seed = 1469598103934665603L;
        var result = ((BigInteger)(uint)(seed >> 32) << 32) | unchecked((uint)seed);
        result = Mix(result, IntervalWorkload());
        result = Mix(result, LongIntervalWorkload());
        result = Mix(result, NewLineWorkload());
        result = Mix(result, NewLineMetadataWorkload());
        result = Mix(result, BitSetWorkload(64, true));
        result = Mix(result, BitSetWorkload(193, true));
        result = Mix(result, BitSetPredicateWorkload());
        result = Mix(result, LevenshteinWorkload());
        return result;
    }

    private static int BitSetPredicateWorkload()
    {
        var full = new BitSet(128);
        full.Set(0, 128);
        var sparse = new BitSet(128);
        sparse.Set(3, 11);
        sparse.Set(70, 80);
        var sparseCopy = new BitSet(128);
        sparseCopy.Set(3, 11);
        sparseCopy.Set(70, 80);

        int result = full.Any() ? 17 : 0;
        result = result * 31 + (full.All(0, 128) ? 1 : 0);
        result = result * 31 + (full.All(64, 128) ? 1 : 0);
        result = result * 31 + (sparse.All(3, 11) ? 1 : 0);
        result = result * 31 + (sparse.All(3, 12) ? 1 : 0);
        result = result * 31 + (sparse.IsSubsetOf(full) ? 1 : 0);
        result = result * 31 + (full.IsSupersetOf(sparse) ? 1 : 0);
        result = result * 31 + (sparse.IsProperSubsetOf(full) ? 1 : 0);
        result = result * 31 + (sparse.IsProperSubsetOf(sparseCopy) ? 1 : 0);
        result = result * 31 + (full.IsProperSupersetOf(sparse) ? 1 : 0);
        result = result * 31 + (sparse.Overlaps(sparseCopy) ? 1 : 0);
        result = result * 31 + (sparse.SetEquals(sparseCopy) ? 1 : 0);

        sparse[70] = false;
        sparse[71] = true;
        result = result * 31 + (sparse[70] ? 1 : 0);
        result = result * 31 + (sparse[71] ? 1 : 0);
        sparse.Clear(3, 11);
        sparse.ClearAll();
        result = result * 31 + (sparse.Any() ? 1 : 0);
        result = result * 31 + (sparse.All(0, 128) ? 1 : 0);
        return result;
    }

    private static int NewLineMetadataWorkload()
    {
        int result = 0;
        result = result * 31 + (int)NewLine.GetDelimiterType('\r', '\n');
        result = result * 31 + (int)NewLine.GetDelimiterType('\r', 'x');
        result = result * 31 + (int)NewLine.GetDelimiterType('\n', '\r');
        result = result * 31 + (int)NewLine.GetDelimiterType('\u0085', 'x');
        result = result * 31 + (int)NewLine.GetDelimiterType('\u2028', 'x');
        result = result * 31 + (int)NewLine.GetDelimiterType('a', 'b');
        result = result * 31 + NewLine.GetString(UnicodeNewline.Unknown).Length;
        result = result * 31 + NewLine.GetString(UnicodeNewline.LF).Length;
        result = result * 31 + NewLine.GetString(UnicodeNewline.CRLF).Length;
        result = result * 31 + NewLine.GetString(UnicodeNewline.LS).Length;
        result = result * 31 + NewLine.GetString(UnicodeNewline.PS).Length;

        int length = -1;
        UnicodeNewline type = UnicodeNewline.Unknown;
        bool found = NewLine.TryGetDelimiterLengthAndType('\r', out length, out type, '\n');
        result = result * 31 + (found ? 1 : 0);
        result = result * 31 + length;
        result = result * 31 + (int)type;
        found = NewLine.TryGetDelimiterLengthAndType('x', out length, out type, 'y');
        result = result * 31 + (found ? 1 : 0);
        result = result * 31 + length;
        result = result * 31 + (int)type;
        return result;
    }

    // Keep the package's unpartitioned 64-bit words observable for checking the
    // ordinary number projection separately from the exact aggregate.
    public static int PackedBits(int size) => BitSetWorkload(size, false);

    private static int BitSetWorkload(int size, bool split)
    {
        // The package stores ulong[]. Each lane uses at most 32 consecutive bits in
        // each word, so binary64 can represent every intermediate union exactly.
        var lanes = split ? 2 : 1;
        var first = new BitSet[lanes];
        var second = new BitSet[lanes];
        for (int i = 0; i < lanes; i++)
        {
            first[i] = new BitSet(size);
            second[i] = new BitSet(size);
        }
        for (int i = 0; i < size; i += 3) first[split ? (i >> 5) & 1 : 0].Set(i);
        for (int i = 1; i < size; i += 2) second[split ? (i >> 5) & 1 : 0].Set(i);
        bool overlap = false, subset = true, equal = true;
        for (int i = 0; i < lanes; i++)
        {
            overlap |= first[i].Overlaps(second[i]);
            first[i].UnionWith(second[i]);
            subset &= second[i].IsSubsetOf(first[i]);
            first[i].IntersectWith(second[i]);
            equal &= second[i].SetEquals(first[i]);
        }
        int result = overlap ? 17 : 0;
        result = result * 31 + (subset ? 1 : 0);
        result = result * 31 + (equal ? 1 : 0);
        for (int i = size - 1; i >= 0; --i)
        {
            var lane = first[split ? (i >> 5) & 1 : 0];
            result = result * 31 + (lane[i] ? i : 0);
            lane.Clear(i);
        }
        bool any = false;
        for (int i = 0; i < lanes; i++) any |= first[i].Any();
        return result * 31 + (any ? 1 : 0);
    }

    private static BigInteger SignedWord(BigInteger value)
    {
        var sign = BigInteger.One << 63;
        return ((value + sign) & ((sign << 1) - BigInteger.One)) - sign;
    }

    private static BigInteger Mix(BigInteger accumulator, BigInteger value)
        => SignedWord((accumulator * 1099511628211L) ^ value);

    private static int IntervalWorkload()
    {
        var whole = new Interval(-10, 20);
        var left = new Interval(-25, 5);
        var right = new Interval(0, 40);
        var empty = new Interval(7, 7);
        var disjoint = new Interval(50, 60);
        var disjointToo = new Interval(50, 60);

        var first = left.Intersect(right);
        var second = right.Intersect(left);
        var none = left.Intersect(disjoint);

        var result = 0;
        result = result * 31 + (whole.Contains(-10) ? 1 : 0);
        result = result * 31 + (whole.Contains(19) ? 1 : 0);
        result = result * 31 + (whole.Contains(20) ? 1 : 0);
        result = result * 31 + (empty.IsEmpty ? 1 : 0);
        result = result * 31 + (none.IsEmpty ? 1 : 0);
        result = result * 31 + first.Start;
        result = result * 31 + first.End;
        result = result * 31 + second.Start;
        result = result * 31 + second.End;
        result = result * 31 + (first.Equals(second) ? 1 : 0);
        result = result * 31 + (left.Equals(right) ? 1 : 0);
        result = result * 31 + (left == right ? 1 : 0);
        result = result * 31 + (left != right ? 1 : 0);
        result = result * 31 + whole.InclusiveEnd;
        result = result * 31 + (disjoint == disjointToo ? 1 : 0);
        result = result * 31 + (left != disjoint ? 1 : 0);
        return result;
    }

    private static BigInteger LongIntervalWorkload()
    {
        var whole = new LongInterval(-10000000000L, 10000000000L);
        var left = LongInterval.Inclusive(-9000000000L, 1000000000L);
        var right = LongInterval.Inclusive(0L, 8000000000L);
        var disjoint = LongInterval.Inclusive(9000000000L, 9999999999L);
        var disjointToo = LongInterval.Inclusive(9000000000L, 9999999999L);
        var empty = new LongInterval(42L, 42L);

        var first = left.Intersect(right);
        var second = right.Intersect(left);
        var none = left.Intersect(disjoint);

        BigInteger result = 17;
        result = result * 31 + (whole.Contains(-10000000000L) ? 1 : 0);
        result = result * 31 + (whole.Contains(9999999999L) ? 1 : 0);
        result = result * 31 + (whole.Contains(10000000000L) ? 1 : 0);
        result = result * 31 + (empty.IsEmpty ? 1 : 0);
        result = result * 31 + (none.IsEmpty ? 1 : 0);
        result = result * 31 + first.Start;
        result = result * 31 + first.End;
        result = result * 31 + second.Start;
        result = result * 31 + second.End;
        result = result * 31 + (first.Equals(second) ? 1 : 0);
        result = result * 31 + (left.Equals(right) ? 1 : 0);
        result = result * 31 + (left == right ? 1 : 0);
        result = result * 31 + (left != right ? 1 : 0);
        result = result * 31 + whole.InclusiveEnd;
        result = result * 31 + (disjoint == disjointToo ? 1 : 0);
        result = result * 31 + (left != disjoint ? 1 : 0);
        return SignedWord(result);
    }

    private static int NewLineWorkload()
    {
        var result = 0;
        for (var i = 0; i < 16; i++)
        {
            var current = (char)CodeAt(i);
            var next = (char)CodeAt((i + 1) & 15);
            result = result * 31 + (NewLine.IsNewLine(current) ? 1 : 0);
            result = result * 31 + NewLine.GetDelimiterLength(current, next);
        }

        result = result * 31 + NewLine.GetDelimiterLength('\r', '\n');
        result = result * 31 + NewLine.GetDelimiterLength('\r', 'x');
        result = result * 31 + NewLine.GetDelimiterLength('\n', '\r');
        result = result * 31 + (NewLine.IsNewLine('\u2028') ? 1 : 0);
        result = result * 31 + (NewLine.IsNewLine('a') ? 1 : 0);
        return result;
    }

    private static int LevenshteinWorkload()
    {
        var matcher = new Levenshtein("kitten");
        int result = matcher.StoredLength;
        result = result * 31 + matcher.DistanceFrom("sitting");
        result = result * 31 + Levenshtein.Distance("flaw", "lawn");
        result = result * 31 + AutoCompleteLevenshtein.Distance("sitt", "sitting");
        result = result * 31 + AutoCompleteLevenshtein.Distance("xyz", "sitting");
        result = result * 31 + Levenshtein.Distance("same", "same");
        return result;
    }

    private static int CodeAt(int index)
    {
        if (index == 0) return 0x0D;
        if (index == 1) return 0x0A;
        if (index == 2) return 0x85;
        if (index == 3) return 0x0B;
        if (index == 4) return 0x0C;
        if (index == 5) return 0x2028;
        if (index == 6) return 0x2029;
        if (index == 7) return 0x41;
        return 0x20 + index;
    }
}
