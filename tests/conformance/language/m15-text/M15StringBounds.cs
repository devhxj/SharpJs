using System;

[SharpJs.Web.ESModule("probe.js")]
public static class Entry
{
    public static int Run(int x)
    {
        int result = 0;
        try { result = "abc".Substring(x).Length; }
        catch (ArgumentOutOfRangeException ex) { result = ex.ParamName == "startIndex" ? 1 : 2; }
        try { result += "abc".Substring(x, int.MaxValue).Length; }
        catch (ArgumentOutOfRangeException ex) { result += ex.ParamName == "startIndex" ? 10 : 20; }
        try { return "abc".Replace("", "x").Length; }
        catch (ArgumentException ex) { return ex.ParamName == "oldValue" ? result : -1; }
    }
}
