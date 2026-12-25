using System;
using System.Text.Json;

[SharpJs.Web.ESModule("probe.js")]
public static class Entry
{
    private sealed class Outer
    {
        public Inner Item { get; set; }
    }

    private sealed class Inner
    {
        internal int n;
        public int Double => n * 2;
    }

    public static int Run(int x)
    {
        var data = new Outer { Item = new Inner { n = x } };
        var json = JsonSerializer.Serialize(data);
        return json == $"{{\"Item\":{{\"Double\":{x * 2}}}}}" ? 13 : -13;
    }
}
