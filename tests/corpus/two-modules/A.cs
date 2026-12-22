using SharpJs.Web;

/// <summary>M1 跨模块写降级的输入，对应 GOAL 附录 B：跨模块调用，以及对另一模块静态字段的写。</summary>
[ESModule("a.js")]
public static class A
{
    public static void Bump() => B.Counter++;
    public static int Twice(int value) => value * 2;

    public static int AddByRef(int v)
    {
        Add(ref v, in B.Step);
        Add(ref B.Total, in v);
        return v;
    }

    private static void Add(ref int target, in int delta) => target += delta;
}
