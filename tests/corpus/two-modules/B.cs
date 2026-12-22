using SharpJs.Web;

/// <summary>带可写静态字段的模块，另含一个泛型方法和一个 i64 方法，供根扫描与单态化键核对。</summary>
[ESModule("b.js")]
public static class B
{
    public static int Counter;
    public static int Total;
    public static readonly int Step = 2;

    public static int Peek() => Counter;

    public static T Echo<T>(T value) => value;

    public static long Big(long value) => value;
}
