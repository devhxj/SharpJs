using System;

[SharpJs.Web.ESModule("probe.js")]
public static class Entry
{
    public static int Run(int x)
    {
        int[] a = { x, 7, 9, 1 };
        int[] b = new int[3];
        Array.Copy(a, 1, a, 0, 3);
        Array.Copy(a, b, 3);
        try { Array.Copy(b, x, a, 0, 1); }
        catch (ArgumentOutOfRangeException) { return -a[0]; }
        catch (ArgumentException) { return a[2]; }
        return b[1] * 10 + a[0];
    }
}
