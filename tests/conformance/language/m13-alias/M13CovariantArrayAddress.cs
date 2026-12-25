using System;

[SharpJs.Web.ESModule("probe.js")]
public static class Entry
{
    public static int Run(int x)
    {
        object[] array = new string[] { "ok" };
        int calls = 0;
        try
        {
            ref object item = ref array[0];
            calls++;
            item = x == 0 ? "next" : null;
            return calls;
        }
        catch (ArrayTypeMismatchException)
        {
            return 10 + calls;
        }
    }
}
