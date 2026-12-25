using System;
using System.Linq.Expressions;

[SharpJs.Web.ESModule("probe.js")]
public static class Entry
{
    public static int Run(int x)
    {
        Expression<Func<int, int>> integral = y => ((y / 3) | ((y % 7) & 2)) ^ (y - 1);
        Expression<Func<uint, uint>> unsigned = y => checked(y * 2u - 1u);
        Expression<Func<int, int>> fault = y => 21 / y;
        int result = integral.Compile()(x);
        try { result += (int)unsigned.Compile()((uint)x); }
        catch (OverflowException) { result += 73; }
        try { result += fault.Compile()(x); }
        catch (DivideByZeroException) { result += 11; }
        return result;
    }
}
