using System;
using SharpJs.Web;

[ESModule("probe.js")]
public static class Entry
{
    private static bool Matches(Enum receiver, Enum flag) => receiver.HasFlag(flag);
    private static bool Generic<T>(T receiver, T flag) where T : struct, Enum => receiver.HasFlag(flag);
    private static T Replace<T>(ref T receiver, T next) => receiver = next;
    private static bool Mutate<T>(T receiver, T next) where T : struct, Enum =>
        receiver.HasFlag(Replace(ref receiver, next));

    public static int Run(int x)
    {
        if (!Generic(E.A, (E)0) || Generic(E.A, E.B) || !Generic(E.A | E.B, E.B)) return -10;
        if (!Matches(High.Top, High.Top) || !Matches(Wide.Top, Wide.Top) || Matches((Wide)1, Wide.Top)) return -11;
        if (!Generic(High.Top, High.Top) || !Generic(Wide.Top, Wide.Top) || !Mutate(E.A, E.B)) return -16;
        try { Matches(E.A, (High)1); return -12; }
        catch (ArgumentException) { }
        try { Matches(E.B, null!); return -13; }
        catch (ArgumentNullException ex) { if (ex.ParamName != "flag") return -14; }
        try { Matches(null!, null!); return -15; }
        catch (NullReferenceException) { }
        return ((E)x).HasFlag(E.B) ? 1 : 0;
    }

    private enum High : uint { Top = 0x80000000 }
    private enum Wide : ulong { Top = 1UL << 63 }

    [Flags]
    enum E
    {
        A = 1,
        B = 2
    }
}
