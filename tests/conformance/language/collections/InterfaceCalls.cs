using System;
using System.Collections;
using System.Collections.Generic;
using SharpJs.Web;

[ESModule("probe.js")]
public static class Entry
{
    // 只有 int 闭合实例有用户实现。显式接口方法只接收 key 和 out 参数。
    private sealed class Custom : IReadOnlyDictionary<int, int>
    {
        public int Count => 1;
        public int this[int key] => key + 1;
        public bool ContainsKey(int key) => true;
        bool IReadOnlyDictionary<int, int>.TryGetValue(int key, out int value)
        {
            value = key + 1;
            return true;
        }
        public IEnumerable<int> Keys => throw new NotSupportedException();
        public IEnumerable<int> Values => throw new NotSupportedException();
        public IEnumerator<KeyValuePair<int, int>> GetEnumerator() => throw new NotSupportedException();
        IEnumerator IEnumerable.GetEnumerator() => throw new NotSupportedException();
    }

    private static int writes;
    private static int Key(int key) { writes++; return key; }
    private static bool Read<T>(IReadOnlyDictionary<int, T> map, int key, out T value) =>
        map.TryGetValue(Key(key), out value);
    private static void Close(IDisposable cursor) => cursor.Dispose();

    public static int Run(int x)
    {
        writes = 0;
        if (!Read(new Custom(), x, out var user) || user != x + 1) return -10;
        if (!Read(new Dictionary<int, int> { [x] = x }, x, out var number) || number != x) return -11;
        if (!Read(new Dictionary<int, string> { [x] = "ok" }, x, out var text) || text != "ok") return -12;
        if (writes != 3) return -13;
        try { Read<int>(null, x, out user); return -14; }
        catch (NullReferenceException) { if (writes != 4 || user != x + 1) return -15; }
        try { Read<string>(null, x, out text); return -16; }
        catch (NullReferenceException) { if (writes != 5 || text != "ok") return -17; }
        try { Close(null); return -18; }
        catch (NullReferenceException) { }
        return x + 38;
    }
}
