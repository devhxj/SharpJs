// Adapted from Jazor.CLR (10dc49ac) by scripts/csharp/sync-bcl.cs.
// See docs/Jazor-LICENSE.txt. Edit scripts/csharp/bcl-mappings.json to refresh.
#nullable enable
using SharpJs.Web;

namespace SharpJs.Bindings.Core;

[ESBindingType("System.Math", Alias = "Math")]
internal static partial class MathModule
{
    [ESBinding(BindingOp.Alias, "float64 System.Math::Abs(float64)", "abs", DifferentialCase = "MathOps.DoubleOps")]
    public static extern double _a567d0717dd24844(double arg0);
    [ESBinding(BindingOp.Alias, "float64 System.Math::Acos(float64)", "acos", DifferentialCase = "MathOps.Acos")]
    public static extern double _714c35889aa8c7c8(double arg0);
    [ESBinding(BindingOp.Discard, "float64 System.Math::Acosh(float64)", FidelityNote = "Acosh(2.0) differs by one ULP between CoreCLR and V8.")]
    public static extern double _6235779f9d746646(double arg0);
    [ESBinding(BindingOp.Alias, "float64 System.Math::Asin(float64)", "asin", DifferentialCase = "MathOps.Asin")]
    public static extern double _896dee3c036f4d93(double arg0);
    [ESBinding(BindingOp.Alias, "float64 System.Math::Asinh(float64)", "asinh", DifferentialCase = "MathOps.Asinh")]
    public static extern double _50a4bb432c5dac16(double arg0);
    [ESBinding(BindingOp.Alias, "float64 System.Math::Atan(float64)", "atan", DifferentialCase = "MathOps.Atan")]
    public static extern double _07112a0e7251a1da(double arg0);
    [ESBinding(BindingOp.Alias, "float64 System.Math::Atan2(float64, float64)", "atan2", DifferentialCase = "MathOps.Atan2")]
    public static extern double _ea6143643d2c681f(double arg0, double arg1);
    [ESBinding(BindingOp.Discard, "float64 System.Math::Atanh(float64)", FidelityNote = "Atanh(0.5) differs by one ULP between CoreCLR and V8.")]
    public static extern double _80441e8774e02e19(double arg0);
    [ESBinding(BindingOp.Alias, "float64 System.Math::Cbrt(float64)", "cbrt", DifferentialCase = "MathOps.Cbrt")]
    public static extern double _c8cb4dca81adb41c(double arg0);
    [ESBinding(BindingOp.Alias, "float64 System.Math::Ceiling(float64)", "ceil", DifferentialCase = "MathOps.DoubleOps")]
    public static extern double _1c485b96c78a55dd(double arg0);
    [ESBinding(BindingOp.Alias, "float64 System.Math::Cos(float64)", "cos", DifferentialCase = "MathOps.Cos")]
    public static extern double _6211bb86e212eb68(double arg0);
    [ESBinding(BindingOp.Alias, "float64 System.Math::Cosh(float64)", "cosh", DifferentialCase = "MathOps.Cosh")]
    public static extern double _171977df210437a2(double arg0);
    [ESBinding(BindingOp.Alias, "float64 System.Math::Exp(float64)", "exp", DifferentialCase = "MathOps.Exp")]
    public static extern double _9bd71d54ff59d2c9(double arg0);
    [ESBinding(BindingOp.Alias, "float64 System.Math::Floor(float64)", "floor", DifferentialCase = "MathOps.DoubleOps")]
    public static extern double _d74c7ead483d2871(double arg0);
    [ESBinding(BindingOp.Alias, "float64 System.Math::Log(float64)", "log", DifferentialCase = "MathOps.Log")]
    public static extern double _524586eaadc22567(double arg0);
    [ESBinding(BindingOp.Alias, "float64 System.Math::Log10(float64)", "log10", DifferentialCase = "MathOps.Log10")]
    public static extern double _e40a0dbb11b963a4(double arg0);
    [ESBinding(BindingOp.Alias, "float64 System.Math::Log2(float64)", "log2", DifferentialCase = "MathOps.Log2")]
    public static extern double _cb47973e800113aa(double arg0);
    [ESBinding(BindingOp.Alias, "float64 System.Math::Max(float64, float64)", "max", DifferentialCase = "MathOps.Max")]
    public static extern double _b4664b86bc4dd711(double arg0, double arg1);
    [ESBinding(BindingOp.Alias, "float64 System.Math::Min(float64, float64)", "min", DifferentialCase = "MathOps.Min")]
    public static extern double _0b505c52d7475b2a(double arg0, double arg1);
    [ESBinding(BindingOp.Alias, "float64 System.Math::Pow(float64, float64)", "pow", DifferentialCase = "MathOps.DoubleOps")]
    public static extern double _f1dbb49eab2284ca(double arg0, double arg1);
    [ESBinding(BindingOp.Alias, "float64 System.Math::Sin(float64)", "sin", DifferentialCase = "MathOps.DoubleOps")]
    public static extern double _6767d32f6697ce3a(double arg0);
    [ESBinding(BindingOp.Alias, "float64 System.Math::Sinh(float64)", "sinh", DifferentialCase = "MathOps.Sinh")]
    public static extern double _7efe906f5f2b50b7(double arg0);
    [ESBinding(BindingOp.Alias, "float64 System.Math::Sqrt(float64)", "sqrt", DifferentialCase = "MathOps.DoubleOps")]
    public static extern double _10540bd52780b2b7(double arg0);
    [ESBinding(BindingOp.Alias, "float64 System.Math::Tan(float64)", "tan", DifferentialCase = "MathOps.Tan")]
    public static extern double _1821929460c043b0(double arg0);
    [ESBinding(BindingOp.Alias, "float64 System.Math::Tanh(float64)", "tanh", DifferentialCase = "MathOps.Tanh")]
    public static extern double _64c7fdf6aa40bc57(double arg0);
    [ESBinding(BindingOp.Alias, "float64 System.Math::Truncate(float64)", "trunc", DifferentialCase = "MathOps.DoubleOps")]
    public static extern double _3fa138cb758abc79(double arg0);
}

[ESBindingType("System.Double", Alias = "Number")]
internal static partial class DoubleModule
{
    [ESBinding(BindingOp.Inline, "bool System.Double::IsFinite(float64)", "Number.isFinite(__arg1)", DifferentialCase = "MathOps.DoubleFlags")]
    public static extern bool _565b14984a618a8b(double arg0);
    [ESBinding(BindingOp.Inline, "bool System.Double::IsInfinity(float64)", "(__arg1 === Infinity || __arg1 === -Infinity)", DifferentialCase = "MathOps.DoubleFlags")]
    public static extern bool _8730532420c15132(double arg0);
    [ESBinding(BindingOp.Inline, "bool System.Double::IsNaN(float64)", "Number.isNaN(__arg1)", DifferentialCase = "MathOps.DoubleFlags")]
    public static extern bool _2f23eeff208459af(double arg0);
    [ESBinding(BindingOp.Inline, "bool System.Double::IsNegativeInfinity(float64)", "(__arg1 === -Infinity)", DifferentialCase = "MathOps.DoubleFlags")]
    public static extern bool _6198df89b0317017(double arg0);
    [ESBinding(BindingOp.Inline, "bool System.Double::IsPositiveInfinity(float64)", "(__arg1 === Infinity)", DifferentialCase = "MathOps.DoubleFlags")]
    public static extern bool _fc1ffee8b8856620(double arg0);
}

[ESBindingType("System.Single", Alias = "Number")]
internal static partial class SingleModule
{
    [ESBinding(BindingOp.Inline, "bool System.Single::IsFinite(float32)", "Number.isFinite(__arg1)", DifferentialCase = "MathOps.SingleFlags")]
    public static extern bool _716825a5a684cf34(float arg0);
    [ESBinding(BindingOp.Inline, "bool System.Single::IsInfinity(float32)", "(__arg1 === Infinity || __arg1 === -Infinity)", DifferentialCase = "MathOps.SingleFlags")]
    public static extern bool _99368713f2087c5d(float arg0);
    [ESBinding(BindingOp.Inline, "bool System.Single::IsNaN(float32)", "Number.isNaN(__arg1)", DifferentialCase = "MathOps.SingleFlags")]
    public static extern bool _98fa5f53d8b43b14(float arg0);
    [ESBinding(BindingOp.Inline, "bool System.Single::IsNegativeInfinity(float32)", "(__arg1 === -Infinity)", DifferentialCase = "MathOps.SingleFlags")]
    public static extern bool _102d78fc8c197af6(float arg0);
    [ESBinding(BindingOp.Inline, "bool System.Single::IsPositiveInfinity(float32)", "(__arg1 === Infinity)", DifferentialCase = "MathOps.SingleFlags")]
    public static extern bool _16270feb9bde8580(float arg0);
}

[ESBindingType("System.String", Alias = "String")]
internal static partial class StringModule
{
    [ESBinding(BindingOp.Discard, "string System.String::IsInterned(string)", FidelityNote = "JavaScript does not expose the CLR intern pool.")]
    public static extern string _7648efd52f1abca1(string arg0);
}
