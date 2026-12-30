using System.Linq;
using SharpJs.Web;

[Chunk("probe.js")]
public static class Entry
{
    [Shape]
    private sealed class Row(int a)
    {
        public int A { get; } = a;
    }

    public static int Run(int x)
    {
        var a = new Row(x);
        var b = new Row(x + 1);
        var pair = (a, b);
        // 元组取字段和 Count<object> 都不需要对象相等或散列。
        return pair.a.A + pair.b.A + new object[] { a, b }.Count();
    }
}
