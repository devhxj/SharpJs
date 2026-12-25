using System.Text;
using SharpJs.Web;

namespace LargeApp;

/// <summary>
/// Public module root used by the CoreCLR/Node differential comparator and by the
/// standalone cross-platform program. The single string is intentionally compact
/// while covering every algorithm family.
/// </summary>
[ESModule("large-app.js")]
public static class App
{
    public static string Run()
    {
        var bits = BitSetWorkloads.Run();
        var sets = LongSetWorkloads.Run();
        var dominance = DominanceWorkloads.Run();
        var graph = GraphWorkloads.Run();
        var patterns = PatternWorkloads.Run();
        var stateRanges = StateRangeWorkloads.Run();

        var builder = new StringBuilder();
        builder.Append("bits=").Append(bits);
        builder.Append(";sets=").Append(sets);
        builder.Append(";dom=").Append(dominance);
        builder.Append(";graph=").Append(graph);
        builder.Append(";patterns=").Append(patterns);
        builder.Append(";states=").Append(stateRanges);
        builder.Append(";sparse=").Append(Sparse(513, 17));
        builder.Append(";dense=").Append(Sparse(1023, 3));
        return builder.ToString();
    }

    public static int Sparse(int size, int stride)
    {
        if (size < 2 || stride < 1 || stride > size) return -1;
        var live = new IlSpyAlgorithms.BitSet(size);
        for (int i = 0; i < size; i += stride) live.Set(i);
        var selected = live.Clone();
        selected.ClearRange(size / 4, size / 2);
        selected.SetRange(size / 2, size * 3 / 4);
        selected.IntersectWith(live);
        int result = selected.CountSetBits(0, size);
        for (int i = 0; i < size; i++)
            if (selected[i]) result = unchecked(result * 31 + i);
        return result;
    }
}
