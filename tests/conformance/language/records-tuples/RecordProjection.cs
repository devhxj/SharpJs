using System.Linq;
using SharpJs.Web;

[ESModule("probe.js")]
public static class Entry
{
    private sealed record Row(int A);

    public static int Run(int x)
    {
        var a = new Row(x);
        var b = new Row(x + 1);
        var pair = (a, b);
        // 元组取字段和 Count<object> 都不观察记录的身份或比较方法。
        return pair.a.A + pair.b.A + new object[] { a, b }.Count();
    }
}
