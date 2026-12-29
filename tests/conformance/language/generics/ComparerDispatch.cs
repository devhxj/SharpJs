using System;
using System.Collections.Generic;
using SharpJs.Web;

[ESModule("probe.js")]
public static class Entry
{
    private sealed class Parity : EqualityComparer<int>
    {
        public override bool Equals(int a, int b) => (a & 1) == (b & 1);
        public override int GetHashCode(int value) => 42;
    }

    private struct Counter : IEqualityComparer<int>
    {
        internal int Calls;
        bool IEqualityComparer<int>.Equals(int a, int b) => ++Calls == 1 && a != b;
        int IEqualityComparer<int>.GetHashCode(int value) => ++Calls;
    }

    private static int ViaBase(EqualityComparer<int> comparer, int x) =>
        (comparer.Equals(x, x + 2) ? 100 : 0) + comparer.GetHashCode(x);

    private static int ViaInterface(IEqualityComparer<int> comparer, int x) =>
        (comparer.Equals(x, x + 2) ? 1000 : 0) + comparer.GetHashCode(x);

    private static int ViaConstraint<T>(ref T comparer, int x) where T : IEqualityComparer<int> =>
        (comparer.Equals(x, x + 2) ? 1000 : 0) + comparer.GetHashCode(x);

    private static int ViaDelegate(IEqualityComparer<int> comparer, int x)
    {
        Func<int, int, bool> equals = comparer.Equals;
        Func<int, int> hash = comparer.GetHashCode;
        return (equals(x, x + 2) ? 1000 : 0) + hash(x);
    }

    private static int trace;
    private static int Mark(int value)
    {
        trace = trace * 10 + value;
        return value;
    }

    private static void NullReceiver(EqualityComparer<int> comparer)
    {
        try { comparer.Equals(Mark(1), Mark(2)); }
        catch (NullReferenceException) { Mark(3); }
        try { comparer.GetHashCode(Mark(4)); }
        catch (NullReferenceException) { Mark(5); }
    }

    public static int Run(int x)
    {
        var defaults = EqualityComparer<int>.Default;
        if (ReferenceEquals(defaults, typeof(int)) || !ReferenceEquals(defaults, EqualityComparer<int>.Default) ||
            ReferenceEquals(defaults, EqualityComparer<int?>.Default)) return -10;
        object boxed = defaults;
        if (boxed is not EqualityComparer<int> || boxed is not IEqualityComparer<int> ||
            boxed is IEqualityComparer<long> || boxed is not System.Collections.IEqualityComparer) return -11;
        EqualityComparer<int> user = new Parity();
        if (ViaBase(user, 6) != 142 || ViaBase(defaults, 6) != 6) return -12;
        if (ViaInterface(user, 6) != 1042 || ViaInterface(defaults, 6) != 6) return -13;
        if (ViaDelegate(user, 6) != 1042 || ViaDelegate(defaults, 6) != 6) return -14;
        if (ViaConstraint(ref user, 6) != 1042 || ViaConstraint(ref defaults, 6) != 6) return -15;
        var counter = new Counter();
        if (ViaConstraint(ref counter, 6) != 1002 || counter.Calls != 2) return -16;
        trace = 0;
        NullReceiver(null!);
        return trace == 12345 ? x + 57 : -17;
    }
}
