using System.Numerics;

[SharpJs.Web.ESModule("probe.js")]
public static class Entry
{
    private readonly struct Offset(int value) : IAdditionOperators<Offset, Offset, Offset>
    {
        public readonly int Value = value;

        public static Offset operator +(Offset left, Offset right)
        {
            calls++;
            return new Offset(left.Value - right.Value + 10);
        }
    }

    private static int calls;
    private static T Add<T>(T left, T right) where T : IAdditionOperators<T, T, T> => left + right;

    public static int Run(int x)
    {
        calls = 0;
        var result = Add(new Offset(x), new Offset(3));
        return Add(x, 3) * 1000 + result.Value * 10 + calls;
    }
}
