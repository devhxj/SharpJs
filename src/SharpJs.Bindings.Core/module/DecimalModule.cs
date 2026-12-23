using SharpJs.Runtime;
using SharpJs.Web;
using static SharpJs.Runtime.RuntimeModule;

namespace SharpJs.Bindings.Core;

[ESBindingType("System.Decimal")]
internal static class DecimalModule
{
    [ESBinding("ldsfld System.Decimal System.Decimal::Zero", DefaultValueFor = "System.Decimal", DifferentialCase = "DecimalOps.Zero")]
    public static object? _d98990037e09c84c() => CreateDecimal(BigInt.Zero, 0);

    [ESBinding("ldsfld System.Decimal System.Decimal::One", DifferentialCase = "DecimalOps.One")]
    public static object? _6784ce5c0d43280c() => CreateDecimal(BigInt.One, 0);

    [ESBinding("ldsfld System.Decimal System.Decimal::MinusOne", DifferentialCase = "DecimalOps.MinusOne")]
    public static object? _1f14062f2c8d1ad2() => CreateDecimal(BigInt.MinusOne, 0);

    [ESBinding("ldsfld System.Decimal System.Decimal::MinValue", DifferentialCase = "DecimalOps.MinValue")]
    public static object? _b3f9af8fb4321765() => CreateDecimal(-BigInt.DecimalMax, 0);

    [ESBinding("ldsfld System.Decimal System.Decimal::MaxValue", DifferentialCase = "DecimalOps.MaxValue")]
    public static object? _91267e5eeb42b98e() => CreateDecimal(BigInt.DecimalMax, 0);

    [ESBinding("instance void System.Decimal::.ctor(int32)", DifferentialCase = "DecimalOps.NewInt")]
    public static object? _956ad37efff25291(object? x)
    {
        return CreateDecimal(JsRuntime.ToBigInt(x), 0);
    }

    [ESBinding("System.Decimal System.Decimal::op_Implicit(int32)", DifferentialCase = "DecimalOps.FromInt")]
    public static object? _01c3eef23f897238(object? value) => CreateDecimal(JsRuntime.ToBigInt(value), 0);

    [ESBinding("instance void System.Decimal::.ctor(int64)", DifferentialCase = "DecimalOps.NewLong")]
    public static object? _b2e995ba32841283(object? x)
    {
        return CreateDecimal(JsRuntime.ToBigInt(x), 0);
    }

    [ESBinding("System.Decimal System.Decimal::op_Implicit(int64)", DifferentialCase = "DecimalOps.FromLong")]
    public static object? _b80c1f7bf940487e(object? value) => CreateDecimal(JsRuntime.ToBigInt(value), 0);

    [ESBinding("instance void System.Decimal::.ctor(uint32)", DifferentialCase = "DecimalOps.NewUInt")]
    public static object? _3827970dc0a49d89(object? x)
    {
        var value = JsRuntime.ToUInt32(JsRuntime.ToNumber(x));
        return CreateDecimal(BigInt.From(value), 0);
    }

    [ESBinding("System.Decimal System.Decimal::op_Implicit(uint32)", DifferentialCase = "DecimalOps.FromUInt")]
    public static object? _07ed083794c3d3b9(object? value) =>
        CreateDecimal(BigInt.From(JsRuntime.ToUInt32(JsRuntime.ToNumber(value))), 0);

    [ESBinding("instance void System.Decimal::.ctor(uint64)", DifferentialCase = "DecimalOps.NewULong")]
    public static object? _02919806e2647430(BigInt x)
    {
        return CreateDecimal(BigInt.AsUintN(64, x), 0);
    }

    [ESBinding("System.Decimal System.Decimal::op_Implicit(uint64)", DifferentialCase = "DecimalOps.FromULong")]
    public static object? _bc792b118e962daa(BigInt value) => CreateDecimal(BigInt.AsUintN(64, value), 0);

    [ESBinding("instance void System.Decimal::.ctor(int32, int32, int32, bool, uint8)", DifferentialCase = "DecimalOps.Parts")]
    public static object? _de68b8617a069e13(object? lo, object? mid, object? hi, bool isNeg, int scale)
    {
        scale &= 255;
        if (scale > 28) throw new ArgumentOutOfRangeException("scale");
        var loValue = JsRuntime.ToUInt32(JsRuntime.ToNumber(lo));
        var midValue = JsRuntime.ToUInt32(JsRuntime.ToNumber(mid));
        var hiValue = JsRuntime.ToUInt32(JsRuntime.ToNumber(hi));
        var mag = (BigInt.From(hiValue) << 64) | (BigInt.From(midValue) << 32) | BigInt.From(loValue);
        return CreateDecimal(isNeg ? -mag : mag, scale);
    }

    [ESBinding("System.Decimal System.Decimal::op_Addition(System.Decimal, System.Decimal)", DifferentialCase = "DecimalOps.Add")]
    public static object? _706c89c107aeb3d3(object? a, object? b)
    {
        var av = JsRuntime.GetBigInt(a, "v");
        var bv = JsRuntime.GetBigInt(b, "v");
        var sa = JsRuntime.GetInt32(a, "s");
        var sb = JsRuntime.GetInt32(b, "s");
        var s = sa >= sb ? sa : sb;
        var scaledA = av * BigInt.Pow(BigInt.From(10), BigInt.From(s - sa));
        var scaledB = bv * BigInt.Pow(BigInt.From(10), BigInt.From(s - sb));
        return CreateDecimal(scaledA + scaledB, s);
    }

    [ESBinding("System.Decimal System.Decimal::op_Subtraction(System.Decimal, System.Decimal)", DifferentialCase = "DecimalOps.Sub")]
    public static object? _35c35e49975acb6b(object? a, object? b)
    {
        var av = JsRuntime.GetBigInt(a, "v");
        var bv = JsRuntime.GetBigInt(b, "v");
        var sa = JsRuntime.GetInt32(a, "s");
        var sb = JsRuntime.GetInt32(b, "s");
        var s = sa >= sb ? sa : sb;
        var scaledA = av * BigInt.Pow(BigInt.From(10), BigInt.From(s - sa));
        var scaledB = bv * BigInt.Pow(BigInt.From(10), BigInt.From(s - sb));
        return CreateDecimal(scaledA - scaledB, s);
    }

    [ESBinding("System.Decimal System.Decimal::op_Multiply(System.Decimal, System.Decimal)", DifferentialCase = "DecimalOps.Mul")]
    public static object? _73803c605efacb8d(object? a, object? b)
    {
        var av = JsRuntime.GetBigInt(a, "v");
        var bv = JsRuntime.GetBigInt(b, "v");
        var sa = JsRuntime.GetInt32(a, "s");
        var sb = JsRuntime.GetInt32(b, "s");
        return CreateDecimal(av * bv, sa + sb);
    }

    [ESBinding("System.Decimal System.Decimal::op_Division(System.Decimal, System.Decimal)", DifferentialCase = "DecimalOps.Div")]
    public static object? _d8444f4532723413(object? a, object? b)
    {
        var av = JsRuntime.GetBigInt(a, "v");
        var bv = JsRuntime.GetBigInt(b, "v");
        var sa = JsRuntime.GetInt32(a, "s");
        var sb = JsRuntime.GetInt32(b, "s");
        if (BigInt.Equal(bv, BigInt.Zero))
            ThrowException("System.DivideByZeroException", "Attempted to divide by zero.", null);
        var neg = (av < BigInt.Zero) != (bv < BigInt.Zero);
        var absA = av < BigInt.Zero ? -av : av;
        var absB = bv < BigInt.Zero ? -bv : bv;
        var s = 28;
        var numerator = absA * BigInt.Pow(BigInt.From(10), BigInt.From(s + sb - sa));
        var denominator = absB;
        var q = RoundPositiveQuotient(numerator, denominator);
        // Recompute from the exact fraction when the rounded coefficient exceeds 96 bits.
        while (s > 0 && q > BigInt.DecimalMax)
        {
            denominator = denominator * BigInt.From(10);
            q = RoundPositiveQuotient(numerator, denominator);
            s -= 1;
        }
        if (q > BigInt.DecimalMax)
            ThrowException("System.OverflowException", "Value was either too large or too small for a Decimal.", null);
        var minScale = sa > sb && BigInt.Equal(absA % absB, BigInt.Zero) ? sa - sb : 0;
        while (s > minScale && BigInt.Equal(q % BigInt.From(10), BigInt.Zero))
        {
            q = q / BigInt.From(10);
            s -= 1;
        }
        return CreateDecimal(neg ? -q : q, s);
    }

    [ESBinding("System.Decimal System.Decimal::op_UnaryNegation(System.Decimal)", DifferentialCase = "DecimalOps.Neg")]
    public static object? _da0c2570277630e6(object? a)
    {
        var av = JsRuntime.GetBigInt(a, "v");
        var sa = JsRuntime.GetInt32(a, "s");
        return CreateDecimal(-av, sa);
    }

    [ESBinding("bool System.Decimal::op_Equality(System.Decimal, System.Decimal)", DifferentialCase = "DecimalOps.Compare")]
    public static bool _c94dd66c221bdded(object? a, object? b)
    {
        return CompareDecimal(a, b) == 0;
    }

    [ESBinding("bool System.Decimal::op_Inequality(System.Decimal, System.Decimal)", DifferentialCase = "DecimalOps.Compare")]
    public static bool _4802dcf93dc11d3e(object? a, object? b)
    {
        return CompareDecimal(a, b) != 0;
    }

    [ESBinding("bool System.Decimal::op_LessThan(System.Decimal, System.Decimal)", DifferentialCase = "DecimalOps.Compare")]
    public static bool _2ef6a749ffb5fb70(object? a, object? b)
    {
        return CompareDecimal(a, b) < 0;
    }

    [ESBinding("bool System.Decimal::op_LessThanOrEqual(System.Decimal, System.Decimal)", DifferentialCase = "DecimalOps.Compare")]
    public static bool _2965c7c2905653e3(object? a, object? b)
    {
        return CompareDecimal(a, b) <= 0;
    }

    [ESBinding("bool System.Decimal::op_GreaterThan(System.Decimal, System.Decimal)", DifferentialCase = "DecimalOps.Compare")]
    public static bool _baf59beb03127b9e(object? a, object? b)
    {
        return CompareDecimal(a, b) > 0;
    }

    [ESBinding("bool System.Decimal::op_GreaterThanOrEqual(System.Decimal, System.Decimal)", DifferentialCase = "DecimalOps.Compare")]
    public static bool _541bb93c920bfe11(object? a, object? b)
    {
        return CompareDecimal(a, b) >= 0;
    }

    [ESBinding("int32 System.Decimal::op_Explicit(System.Decimal)", DifferentialCase = "DecimalOps.ToInt")]
    public static int _87bb8767b60b19b0(object? d)
    {
        var v = JsRuntime.GetBigInt(d, "v");
        var s = JsRuntime.GetInt32(d, "s");
        var t = v / BigInt.Pow(BigInt.From(10), BigInt.From(s));
        if (t < BigInt.From(-2147483648) || t > BigInt.From(2147483647))
            ThrowException("System.OverflowException", "Value was either too large or too small for an Int32.", null);
        return JsRuntime.ToInt32(BigInt.ToNumber(t));
    }

    [ESBinding("int64 System.Decimal::op_Explicit(System.Decimal)", DifferentialCase = "DecimalOps.ToLong")]
    public static BigInt _64bfd71b3ca51c19(object? d)
    {
        var v = JsRuntime.GetBigInt(d, "v");
        var s = JsRuntime.GetInt32(d, "s");
        var t = v / BigInt.Pow(BigInt.From(10), BigInt.From(s));
        if (t < BigInt.Int64Min || t > BigInt.Int64Max)
            ThrowException("System.OverflowException", "Value was either too large or too small for an Int64.", null);
        return BigInt.AsIntN(64, t);
    }

    [ESBinding("float64 System.Decimal::op_Explicit(System.Decimal)", DifferentialCase = "DecimalOps.ToDouble")]
    public static double _da4461a69ca58341(object? d)
    {
        return JsRuntime.ToNumber(DecimalToString(d));
    }

    [ESBinding("instance string System.Decimal::ToString()", DifferentialCase = "DecimalOps.ToText")]
    public static string _2bc18663e0ce03a3(object? value) => DecimalToString(value);
}
