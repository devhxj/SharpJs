using System;
using System.Collections.Generic;

[SharpJs.Web.ESModule("probe.js")]
public static class Entry
{
    public static int Run(int x)
    {
        object action = (Action<object>)(_ => { });
        object values = new List<int> { x };
        object words = new List<string> { "hello" };
        return (action is Action<string> ? 1 : 0) + (action is Action<int> ? 2 : 0)
            + (values is IEnumerable<object> ? 4 : 0) + (words is IEnumerable<object> ? 8 : 0)
            + (words is IList<object> ? 16 : 0);
    }
}
