using SharpJs.Bindings;
using SharpJs.Runtime;
using Text = SharpJs.Web.String;

namespace SharpJs.Bindings.Core;

/// <summary>System.Int32 绑定。</summary>
[SharpJs.Web.ESModule("clr/Int32Module.js")]
internal static class Int32Module
{
    /// <summary>解析带可选正负号的十进制整数，失败时仍向目标引用写入零。</summary>
    [Jazor(Op.Import, "bool System.Int32::TryParse(string, int32&)",
        DifferentialCase = "language:bcl/IntParse.cs")]
    public static bool TryParse(string? input, object? destination)
    {
        var text = input == null ? "" : RuntimeModule.BclTrim(input);
        var length = Text.Length(text);
        var sign = length == 0 ? 0 : JsRuntime.CharCodeAt(text, 0);
        int i = sign == '-' || sign == '+' ? 1 : 0;
        // 负数允许多一个单位的绝对值，先提升到 double 才能表示 -Int32.MinValue。
        var limit = sign == '-' ? -(double)int.MinValue : (double)int.MaxValue;
        double n = 0;
        bool valid = i < length;
        for (; i < length; i++)
        {
            int c = JsRuntime.CharCodeAt(text, i);
            n = n * 10 + c - '0';
            if (c < '0' || c > '9' || n > limit)
            {
                valid = false;
                break;
            }
        }
        JsRuntime.SetRef(destination, JsRuntime.ToI32Object(!valid ? 0 : sign == '-' ? -n : n));
        return valid;
    }
}
