using System.Collections.Generic;
using SharpJs.Web;

[ESModule("probe.js")]
public static class Entry
{
    private struct Stamp(int n)
    {
        public int N = n;
        public override int GetHashCode() => ++N;
    }

    private struct Holder
    {
        public Stamp? Value;
    }

    private static int Mutate(Stamp? item) => item.GetHashCode();
    private static int MutatePair((Stamp First, Stamp? Second) pair) =>
        pair.First.GetHashCode() + pair.Second.GetHashCode();

    public static int Run(int x)
    {
        Stamp? source = new Stamp(x);
        var snapshot = source;
        if (Mutate(source) != x + 1 || source.Value.N != x) return -10;
        if (EqualityComparer<Stamp?>.Default.GetHashCode(source) != x + 1 || source.Value.N != x) return -11;
        if (source.GetHashCode() != x + 1 || source.Value.N != x + 1 || snapshot.Value.N != x) return -12;

        var holder = new Holder { Value = snapshot };
        var other = holder;
        var array = new Stamp?[] { snapshot };
        var copy = array[0];
        if (array[0].GetHashCode() != x + 1 || holder.Value.GetHashCode() != x + 1 ||
            copy.GetHashCode() != x + 1) return -13;
        snapshot = null;
        array[0] = null;
        if (holder.Value.Value.N != x + 1 || other.Value.Value.N != x || copy.Value.N != x + 1) return -14;
        var pair = (First: new Stamp(x), Second: other.Value);
        if (MutatePair(pair) != 2 * x + 2 || pair.First.N != x || pair.Second.Value.N != x) return -15;
        return x + 31;
    }
}
