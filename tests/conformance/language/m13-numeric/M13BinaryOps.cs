using System;
using System.Numerics;

[SharpJs.Web.ESModule("probe.js")]
public static class Entry
{
    private static T Fold<T>(T a, T b) where T : IBinaryInteger<T> =>
        (a / b + a % b) ^ ((a & b) | (a >> 2));

    private static T CheckedProduct<T>(T a, T b) where T : INumber<T> => checked(a * b);
    private static T CheckedSubtract<T>(T a, T b) where T : INumber<T> => checked(a - b);
    private static T Decrement<T>(T value) where T : INumber<T> => checked(--value);

    public static int Run(int x)
    {
        int result = Fold(x, 3) + (int)Fold((uint)x, 5u);
        result = result * 31 + (int)Fold((ulong)x, 3ul) + Fold((short)x, (short)2);
        result += (int)CheckedProduct(123.5f, (float)x);
        try { result += CheckedProduct(int.MaxValue, x); }
        catch (OverflowException) { result += 5; }
        try { result += (int)Decrement((ulong)x); }
        catch (OverflowException) { result += 7; }
        try { result += (int)CheckedSubtract(0u, (uint)x); }
        catch (OverflowException) { result += 11; }
        return result;
    }
}
