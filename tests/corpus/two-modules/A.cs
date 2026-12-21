using ECMAScript;

/// <summary>M1 跨模块写降级的输入，对应 GOAL 附录 B：跨模块调用，以及对另一模块静态字段的写。</summary>
[ECMAScriptModule("a.js")]
public static class A
{
    public static void Bump() => B.Counter++;
    public static int Twice(int value) => value * 2;
}
