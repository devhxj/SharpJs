using SharpJs.BCL.Contracts;

namespace SharpJs.BCL;

internal static partial class MathModule
{
    // JS 数学函数返回 binary64。MathF 的结果在交给下一步运算前就必须按 binary32 舍入。
    [Jazor(Op.Inline, "float32 System.MathF::Floor(float32)", "Math.floor(__arg1)",
        DifferentialCase = "SingleMath.Floor")]
    public static extern float Floor(float value);

    [Jazor(Op.Inline, "float32 System.MathF::Ceiling(float32)", "Math.ceil(__arg1)",
        DifferentialCase = "SingleMath.Ceiling")]
    public static extern float Ceiling(float value);

    [Jazor(Op.Inline, "float32 System.MathF::Truncate(float32)", "Math.trunc(__arg1)",
        DifferentialCase = "SingleMath.Truncate")]
    public static extern float Truncate(float value);

    [Jazor(Op.Inline, "float32 System.MathF::Sqrt(float32)", "Math.fround(Math.sqrt(__arg1))",
        DifferentialCase = "SingleMath.Sqrt")]
    public static extern float Sqrt(float value);

    [Jazor(Op.Inline, "float32 System.MathF::Exp(float32)", "Math.fround(Math.exp(__arg1))",
        DifferentialCase = "SingleMath.Exp")]
    public static extern float Exp(float value);

    [Jazor(Op.Inline, "float32 System.MathF::Sin(float32)", "Math.fround(Math.sin(__arg1))",
        DifferentialCase = "SingleMath.Sin")]
    public static extern float Sin(float value);

    [Jazor(Op.Inline, "float32 System.MathF::Cos(float32)", "Math.fround(Math.cos(__arg1))",
        DifferentialCase = "SingleMath.Cos")]
    public static extern float Cos(float value);

    [Jazor(Op.Inline, "float32 System.MathF::Tan(float32)", "Math.fround(Math.tan(__arg1))",
        DifferentialCase = "NumericText.Angle")]
    public static extern float Tan(float value);

    // 同一个参数可能包含副作用。只在进入方法时读取一次，返回正常的 ValueTuple 布局。
    [Jazor(Op.Import, "System.ValueTuple<float32, float32> System.Single::SinCos(float32)", DifferentialCase = "NumericText.Angle")]
    [Jazor(Op.Import, "System.ValueTuple<float32, float32> System.MathF::SinCos(float32)", DifferentialCase = "NumericText.Angle")]
    public static (float Sin, float Cos) SinCos(float value) => (MathF.Sin(value), MathF.Cos(value));

    // MultiplyAddEstimate 允许目标选择分离的乘、加。两步均按 float32 舍入。
    [Jazor(Op.Inline, "float32 System.Single::MultiplyAddEstimate(float32, float32, float32)",
        "Math.fround(Math.fround(__arg1 * __arg2) + __arg3)", DifferentialCase = "NumericText.MultiplyAdd")]
    public static extern float MultiplyAddEstimate(float left, float right, float addend);

    [Jazor(Op.Inline, "float32 System.MathF::Acos(float32)", "Math.fround(Math.acos(__arg1))",
        DifferentialCase = "SingleMath.Acos")]
    public static extern float Acos(float value);

    [Jazor(Op.Inline, "float32 System.MathF::Atan2(float32, float32)", "Math.fround(Math.atan2(__arg1, __arg2))",
        DifferentialCase = "SingleMath.Atan2")]
    public static extern float Atan2(float y, float x);

    /// <summary>Math.pow 对 1 的 NaN 次幂及 ±1 的无穷次幂返回 NaN，CoreCLR 返回 1。</summary>
    [Jazor(Op.Import, "float32 System.MathF::Pow(float32, float32)", DifferentialCase = "SingleMath.Pow")]
    public static float Pow(float x, float y)
    {
        if (x == 1 || x == -1 && (y == float.PositiveInfinity || y == float.NegativeInfinity)) return 1;
        return (float)Math.Pow(x, y);
    }
}
