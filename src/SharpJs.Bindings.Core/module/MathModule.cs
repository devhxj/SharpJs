using SharpJs.Web;

namespace SharpJs.Bindings.Core;

/// <summary>
/// System.Math bindings organized after Jazor's <c>MathModule.cs</c>:
/// method names use <c>_</c> + first 8 bytes (16 lowercase hex chars) of SHA-256 over the canonical signature.
/// </summary>
internal static class MathModule
{
    /// <summary>float64 System.Math::Sqrt(float64)</summary>
    [ESBinding(BindingOp.Alias, "float64 System.Math::Sqrt(float64)", "Math.sqrt",
        FidelityNote = "Direct alias to JS Math.sqrt (IEEE-754 double).",
        DifferentialCase = "MathOps.DoubleOps")]
    public static extern double _10540bd52780b2b7(double d);

    /// <summary>float64 System.Math::Pow(float64, float64)</summary>
    [ESBinding(BindingOp.Alias, "float64 System.Math::Pow(float64, float64)", "Math.pow",
        FidelityNote = "Direct alias to JS Math.pow (IEEE-754 double).",
        DifferentialCase = "MathOps.DoubleOps")]
    public static extern double _f1dbb49eab2284ca(double x, double y);

    /// <summary>float64 System.Math::Floor(float64)</summary>
    [ESBinding(BindingOp.Alias, "float64 System.Math::Floor(float64)", "Math.floor",
        FidelityNote = "Direct alias to JS Math.floor.",
        DifferentialCase = "MathOps.DoubleOps")]
    public static extern double _d74c7ead483d2871(double d);

    /// <summary>float64 System.Math::Ceiling(float64)</summary>
    [ESBinding(BindingOp.Alias, "float64 System.Math::Ceiling(float64)", "Math.ceil",
        FidelityNote = "Direct alias to JS Math.ceil.",
        DifferentialCase = "MathOps.DoubleOps")]
    public static extern double _1c485b96c78a55dd(double d);

    /// <summary>float64 System.Math::Truncate(float64)</summary>
    [ESBinding(BindingOp.Alias, "float64 System.Math::Truncate(float64)", "Math.trunc",
        FidelityNote = "Direct alias to JS Math.trunc.",
        DifferentialCase = "MathOps.DoubleOps")]
    public static extern double _3fa138cb758abc79(double d);

    /// <summary>float64 System.Math::Abs(float64)</summary>
    [ESBinding(BindingOp.Alias, "float64 System.Math::Abs(float64)", "Math.abs",
        FidelityNote = "Direct alias to JS Math.abs.",
        DifferentialCase = "MathOps.DoubleOps")]
    public static extern double _a567d0717dd24844(double value);

    /// <summary>float64 System.Math::Sin(float64)</summary>
    [ESBinding(BindingOp.Alias, "float64 System.Math::Sin(float64)", "Math.sin",
        FidelityNote = "Direct alias to JS Math.sin.",
        DifferentialCase = "MathOps.DoubleOps")]
    public static extern double _6767d32f6697ce3a(double a);

    /// <summary>float64 System.Math::ScaleB(float64, int32)</summary>
    [ESBinding(BindingOp.Inline, "float64 System.Math::ScaleB(float64, int32)", "((__arg1) * Math.pow(2, __arg2))",
        FidelityNote = "Inline template matching Jazor's MathModule ScaleB.",
        DifferentialCase = "MathOps.DoubleOps")]
    public static extern double _efb7586772024aea(double x, int n);

    /// <summary>int32 System.Math::Abs(int32)</summary>
    [ESBinding(
        "int32 System.Math::Abs(int32)",
        FidelityNote = "Self-hosted C# binding; throws OverflowException on int.MinValue, matching CoreCLR.",
        DifferentialCase = "MathOps.AbsI32")]
    public static int _5fb82e66304f4dd5(int x)
    {
        if (x == int.MinValue)
            throw new OverflowException("Negating the minimum value of a twos complement number is invalid.");
        return x < 0 ? -x : x;
    }

    /// <summary>int64 System.Math::Abs(int64)</summary>
    [ESBinding(
        "int64 System.Math::Abs(int64)",
        FidelityNote = "Self-hosted C# binding; throws OverflowException on long.MinValue, matching CoreCLR.",
        DifferentialCase = "MathOps.LongOps")]
    public static long _599af0bedcf789b5(long x)
    {
        if (x == long.MinValue)
            throw new OverflowException("Negating the minimum value of a twos complement number is invalid.");
        return x < 0L ? -x : x;
    }

    /// <summary>int32 System.Math::Max(int32, int32)</summary>
    [ESBinding(
        "int32 System.Math::Max(int32, int32)",
        FidelityNote = "Self-hosted C# binding; exact 32-bit signed max.",
        DifferentialCase = "MathOps.MinMax")]
    public static int _07ad61ecbf88c974(int a, int b) => a >= b ? a : b;

    /// <summary>int32 System.Math::Min(int32, int32)</summary>
    [ESBinding(
        "int32 System.Math::Min(int32, int32)",
        FidelityNote = "Self-hosted C# binding; exact 32-bit signed min.",
        DifferentialCase = "MathOps.MinMax")]
    public static int _5a555223f7c1b939(int a, int b) => a <= b ? a : b;

    /// <summary>int64 System.Math::Max(int64, int64)</summary>
    [ESBinding(
        "int64 System.Math::Max(int64, int64)",
        FidelityNote = "Self-hosted C# binding; exact 64-bit signed max.",
        DifferentialCase = "MathOps.LongOps")]
    public static long _e84d7d61458439a3(long a, long b) => a >= b ? a : b;

    /// <summary>int64 System.Math::Min(int64, int64)</summary>
    [ESBinding(
        "int64 System.Math::Min(int64, int64)",
        FidelityNote = "Self-hosted C# binding; exact 64-bit signed min.",
        DifferentialCase = "MathOps.LongOps")]
    public static long _3b6c6ab686a0a9d5(long a, long b) => a <= b ? a : b;

    /// <summary>int32 System.Math::Clamp(int32, int32, int32)</summary>
    [ESBinding(
        "int32 System.Math::Clamp(int32, int32, int32)",
        FidelityNote = "Self-hosted C# binding; throws ArgumentException when min > max.",
        DifferentialCase = "MathOps.Clamp")]
    public static int _5b723acf68cb7cfb(int value, int min, int max)
    {
        if (min > max)
            throw new ArgumentException("min cannot be greater than max.");
        if (value < min) return min;
        if (value > max) return max;
        return value;
    }

    /// <summary>int32 System.Math::Sign(int32)</summary>
    [ESBinding(
        "int32 System.Math::Sign(int32)",
        FidelityNote = "Self-hosted C# binding; returns -1, 0, or 1.",
        DifferentialCase = "MathOps.Sign")]
    public static int _34734214e812623a(int value)
    {
        if (value < 0) return -1;
        if (value > 0) return 1;
        return 0;
    }
}
