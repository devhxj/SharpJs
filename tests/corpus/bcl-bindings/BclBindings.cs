using System.Collections.Generic;
using System.Linq;
using ECMAScript;

[ECMAScriptModule("strings.js")]
public static class Strings
{
    public static string Concat3(string a, string? b, string c) => string.Concat(a, b, c);
    public static string Concat4(string a, string b, string? c, string d) => string.Concat(a, b, c, d);
    public static int Length(string s) => s.Length;
    public static bool Contains(string s, string value) => s.Contains(value);
    public static bool StartsWith(string s, string value) => s.StartsWith(value);
    public static bool EndsWith(string s, string value) => s.EndsWith(value);
    public static string Substring(string s, int start, int length) => s.Substring(start, length);
    public static string UpperLower(string s) => string.Concat(s.ToUpperInvariant(), "|", s.ToLowerInvariant());
    public static string Trim(string s) => s.Trim();
    public static string Replace(string s, string oldVal, string? newVal) => s.Replace(oldVal, newVal);

    public static string NullChecks(string? s)
    {
        var e = string.IsNullOrEmpty(s) ? "E" : "NE";
        var w = string.IsNullOrWhiteSpace(s) ? "W" : "NW";
        return string.Concat(e, ":", w);
    }

    public static string CompareEq(string? a, string? b)
    {
        var eq = a == b ? "1" : "0";
        var ne = a != b ? "1" : "0";
        return string.Concat(eq, ne);
    }
}

[ECMAScriptModule("math-ops.js")]
public static class MathOps
{
    public static int AbsI32(int x) => Math.Abs(x);
    public static int MinMax(int a, int b) => Math.Max(a, b) * 100 + Math.Min(a, b);
}

[ECMAScriptModule("collections.js")]
public static class Collections
{
    public static int ListOps()
    {
        var list = new List<int>();
        list.Add(10);
        list.Add(20);
        list.Add(30);
        list[1] = 25;
        return list.Count * 100 + list[0] + list[1] + list[2];
    }

    public static int ListOutOfRange(int index)
    {
        var list = new List<int>();
        list.Add(5);
        return list[index];
    }

    public static int DictOps()
    {
        var map = new Dictionary<string, int>();
        map["a"] = 10;
        map["b"] = 32;
        var has = map.ContainsKey("a") ? 1 : 0;
        return map.Count * 100 + map["a"] + map["b"] + has;
    }

    public static int DictMissing(string key)
    {
        var map = new Dictionary<string, int>();
        map["ok"] = 1;
        return map[key];
    }

    public static int DictTryGet(string key)
    {
        var map = new Dictionary<string, int>();
        map["hit"] = 42;
        return map.TryGetValue(key, out var val) ? val : -1;
    }

    public static int LinqPipeline(int minVal)
    {
        var list = new List<int>();
        list.Add(1);
        list.Add(2);
        list.Add(3);
        list.Add(4);
        list.Add(5);
        var filtered = list.Where(x => x >= minVal).Select(x => x * 2);
        var count = filtered.Count();
        var sum = filtered.Sum();
        return count * 100 + sum;
    }

    public static int LinqFirstEmpty(bool empty)
    {
        var list = new List<int>();
        if (!empty) list.Add(77);
        return list.First();
    }

    public static int LinqToList()
    {
        var list = new List<int>();
        list.Add(2);
        list.Add(3);
        list.Add(4);
        var doubled = list.Select(x => x * 10).ToList();
        return doubled.Count * 1000 + doubled[0] + doubled[1] + doubled[2];
    }
}
