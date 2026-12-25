using System;
using System.Linq;

[SharpJs.Web.ESModule("probe.js")]
public static class Entry
{
    public static int Run(int x)
    {
        var values = x > 0 ? new[] { x } : new int[0];
        int result = values.Any() ? 1 : 0;
        try { _ = values.Any(null); }
        catch (ArgumentNullException) { result += 2; }
        try { _ = values.OrderBy<int, int>(null); }
        catch (ArgumentNullException) { result += 4; }
        try { _ = values.GroupBy<int, int>(null); }
        catch (ArgumentNullException) { result += 8; }
        try { _ = values.GroupBy(n => n, (Func<int, int>)null); }
        catch (ArgumentNullException) { result += 16; }
        return result;
    }
}
