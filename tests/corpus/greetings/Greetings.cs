using ECMAScript;

/// <summary>M1 纵切片一的输入，对应 GOAL 附录 A。Roslyn 会把插值字符串降级为 String.Concat。</summary>
[ECMAScriptModule("features/greetings.js")]
public static class Greetings
{
    public static string Create(string name) => $"Hello, {name}";
}
