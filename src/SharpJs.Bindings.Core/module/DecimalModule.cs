using SharpJs.Bindings;
using SharpJs.Runtime;
using SharpJs.Web;
using static SharpJs.Runtime.RuntimeModule;

namespace SharpJs.Bindings.Core;

/// <summary>在共享的 Decimal 表示上用 BigInt 计算，交给运行时处理舍入和溢出。</summary>
/// <remarks>
/// 加减在较大标度上对齐，乘法相加标度。中间结果保持完整精度，最后才调用 CreateDecimal。
/// 显式转换为整数时先用 BigInt 除法向零截断，再检查目标范围。
/// </remarks>
[Jazor(Op.Allowed, "System.Decimal")]
[SharpJs.Web.ESModule("clr/DecimalModule.js")]
internal static class DecimalModule
{
    [Jazor(Op.Import, "instance int32 System.Decimal::GetHashCode()", DifferentialCase = "language:bcl/ValueHashes.cs")]
    public static int _77275d13f2505830(object? receiver) => RuntimeModule.DecimalHash(RuntimeModule.Deref(receiver));

    [Jazor(Op.Import, "ldsfld System.Decimal System.Decimal::Zero", DefaultValueFor = "System.Decimal", DifferentialCase = "DecimalOps.Zero")]
    public static object? _d98990037e09c84c() => CreateDecimal(BigInt.Zero, 0);

    [Jazor(Op.Import, "ldsfld System.Decimal System.Decimal::One", DifferentialCase = "DecimalOps.One")]
    public static object? _6784ce5c0d43280c() => CreateDecimal(BigInt.One, 0);

    [Jazor(Op.Import, "ldsfld System.Decimal System.Decimal::MinusOne", DifferentialCase = "DecimalOps.MinusOne")]
    public static object? _1f14062f2c8d1ad2() => CreateDecimal(BigInt.MinusOne, 0);

    [Jazor(Op.Import, "ldsfld System.Decimal System.Decimal::MinValue", DifferentialCase = "DecimalOps.MinValue")]
    public static object? _b3f9af8fb4321765() => CreateDecimal(-BigInt.DecimalMax, 0);

    [Jazor(Op.Import, "ldsfld System.Decimal System.Decimal::MaxValue", DifferentialCase = "DecimalOps.MaxValue")]
    public static object? _91267e5eeb42b98e() => CreateDecimal(BigInt.DecimalMax, 0);

    [Jazor(Op.Import, "instance void System.Decimal::.ctor(int32)", DifferentialCase = "DecimalOps.NewInt")]
    public static object? _956ad37efff25291(object? x)
    {
        return CreateDecimal(JsRuntime.ToBigInt(x), 0);
    }

    [Jazor(Op.Import, "System.Decimal System.Decimal::op_Implicit(int32)", DifferentialCase = "DecimalOps.FromInt")]
    public static object? _01c3eef23f897238(object? value) => CreateDecimal(JsRuntime.ToBigInt(value), 0);

    [Jazor(Op.Import, "instance void System.Decimal::.ctor(int64)", DifferentialCase = "DecimalOps.NewLong")]
    public static object? _b2e995ba32841283(object? x)
    {
        return CreateDecimal(JsRuntime.ToBigInt(x), 0);
    }

    [Jazor(Op.Import, "System.Decimal System.Decimal::op_Implicit(int64)", DifferentialCase = "DecimalOps.FromLong")]
    public static object? _b80c1f7bf940487e(object? value) => CreateDecimal(JsRuntime.ToBigInt(value), 0);

    [Jazor(Op.Import, "instance void System.Decimal::.ctor(uint32)", DifferentialCase = "DecimalOps.NewUInt")]
    public static object? _3827970dc0a49d89(object? x)
    {
        var value = JsRuntime.ToUInt32(JsRuntime.ToNumber(x));
        return CreateDecimal(BigInt.From(value), 0);
    }

    [Jazor(Op.Import, "System.Decimal System.Decimal::op_Implicit(uint32)", DifferentialCase = "DecimalOps.FromUInt")]
    public static object? _07ed083794c3d3b9(object? value) =>
        CreateDecimal(BigInt.From(JsRuntime.ToUInt32(JsRuntime.ToNumber(value))), 0);

    [Jazor(Op.Import, "instance void System.Decimal::.ctor(uint64)", DifferentialCase = "DecimalOps.NewULong")]
    public static object? _02919806e2647430(BigInt x)
    {
        return CreateDecimal(BigInt.AsUintN(64, x), 0);
    }

    [Jazor(Op.Import, "System.Decimal System.Decimal::op_Implicit(uint64)", DifferentialCase = "DecimalOps.FromULong")]
    public static object? _bc792b118e962daa(BigInt value) => CreateDecimal(BigInt.AsUintN(64, value), 0);

    [Jazor(Op.Import, "instance void System.Decimal::.ctor(int32, int32, int32, bool, uint8)", DifferentialCase = "DecimalOps.Parts")]
    public static object? _de68b8617a069e13(object? lo, object? mid, object? hi, bool isNeg, int scale)
    {
        // 构造器按 byte 读取标度并直接拒绝越界值。三个 int32 都是无符号的系数片段，符号单独传入。
        scale &= byte.MaxValue;
        if (scale > DecimalLayout.MaxScale) throw new ArgumentOutOfRangeException("scale");
        var loValue = JsRuntime.ToUInt32(JsRuntime.ToNumber(lo));
        var midValue = JsRuntime.ToUInt32(JsRuntime.ToNumber(mid));
        var hiValue = JsRuntime.ToUInt32(JsRuntime.ToNumber(hi));
        var mag = (BigInt.From(hiValue) << 64) | (BigInt.From(midValue) << 32) | BigInt.From(loValue);
        return CreateDecimal(isNeg ? -mag : mag, scale);
    }

    [Jazor(Op.Import, "System.Decimal System.Decimal::op_Addition(System.Decimal, System.Decimal)", DifferentialCase = "DecimalOps.Add")]
    public static object? _706c89c107aeb3d3(object? a, object? b)
    {
        var av = JsRuntime.GetBigInt(a, DecimalLayout.Coefficient);
        var bv = JsRuntime.GetBigInt(b, DecimalLayout.Coefficient);
        var sa = JsRuntime.GetInt32(a, DecimalLayout.Scale);
        var sb = JsRuntime.GetInt32(b, DecimalLayout.Scale);
        var s = sa >= sb ? sa : sb;
        var scaledA = av * BigInt.Pow(BigInt.From(10), BigInt.From(s - sa));
        var scaledB = bv * BigInt.Pow(BigInt.From(10), BigInt.From(s - sb));
        return CreateDecimal(scaledA + scaledB, s);
    }

    [Jazor(Op.Import, "System.Decimal System.Decimal::op_Subtraction(System.Decimal, System.Decimal)", DifferentialCase = "DecimalOps.Sub")]
    public static object? _35c35e49975acb6b(object? a, object? b)
    {
        var av = JsRuntime.GetBigInt(a, DecimalLayout.Coefficient);
        var bv = JsRuntime.GetBigInt(b, DecimalLayout.Coefficient);
        var sa = JsRuntime.GetInt32(a, DecimalLayout.Scale);
        var sb = JsRuntime.GetInt32(b, DecimalLayout.Scale);
        var s = sa >= sb ? sa : sb;
        var scaledA = av * BigInt.Pow(BigInt.From(10), BigInt.From(s - sa));
        var scaledB = bv * BigInt.Pow(BigInt.From(10), BigInt.From(s - sb));
        return CreateDecimal(scaledA - scaledB, s);
    }

    [Jazor(Op.Import, "System.Decimal System.Decimal::op_Multiply(System.Decimal, System.Decimal)", DifferentialCase = "DecimalOps.Mul")]
    public static object? _73803c605efacb8d(object? a, object? b)
    {
        var av = JsRuntime.GetBigInt(a, DecimalLayout.Coefficient);
        var bv = JsRuntime.GetBigInt(b, DecimalLayout.Coefficient);
        var sa = JsRuntime.GetInt32(a, DecimalLayout.Scale);
        var sb = JsRuntime.GetInt32(b, DecimalLayout.Scale);
        return CreateDecimal(av * bv, sa + sb);
    }

    [Jazor(Op.Import, "System.Decimal System.Decimal::op_Division(System.Decimal, System.Decimal)", DifferentialCase = "DecimalOps.Div")]
    public static object? _d8444f4532723413(object? a, object? b)
    {
        var av = JsRuntime.GetBigInt(a, DecimalLayout.Coefficient);
        var bv = JsRuntime.GetBigInt(b, DecimalLayout.Coefficient);
        var sa = JsRuntime.GetInt32(a, DecimalLayout.Scale);
        var sb = JsRuntime.GetInt32(b, DecimalLayout.Scale);
        if (BigInt.Equal(bv, BigInt.Zero))
            throw new DivideByZeroException();
        var neg = (av < BigInt.Zero) != (bv < BigInt.Zero);
        var absA = av < BigInt.Zero ? -av : av;
        var absB = bv < BigInt.Zero ? -bv : bv;
        var s = DecimalLayout.MaxScale;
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
            throw new OverflowException(DecimalLayout.OverflowMessage);
        // 整除时保留输入标度差，例如 1.00 / 2 需要保留两位小数。其余尾零可以去掉。
        var minScale = sa > sb && BigInt.Equal(absA % absB, BigInt.Zero) ? sa - sb : 0;
        while (s > minScale && BigInt.Equal(q % BigInt.From(10), BigInt.Zero))
        {
            q = q / BigInt.From(10);
            s -= 1;
        }
        return CreateDecimal(neg ? -q : q, s);
    }

    [Jazor(Op.Import, "System.Decimal System.Decimal::op_UnaryNegation(System.Decimal)", DifferentialCase = "DecimalOps.Neg")]
    public static object? _da0c2570277630e6(object? a)
    {
        var av = JsRuntime.GetBigInt(a, DecimalLayout.Coefficient);
        var sa = JsRuntime.GetInt32(a, DecimalLayout.Scale);
        return CreateDecimal(-av, sa);
    }

    [Jazor(Op.Import, "bool System.Decimal::op_Equality(System.Decimal, System.Decimal)", DifferentialCase = "DecimalOps.Compare")]
    public static bool _c94dd66c221bdded(object? a, object? b)
    {
        return CompareDecimal(a, b) == 0;
    }

    [Jazor(Op.Import, "bool System.Decimal::op_Inequality(System.Decimal, System.Decimal)", DifferentialCase = "DecimalOps.Compare")]
    public static bool _4802dcf93dc11d3e(object? a, object? b)
    {
        return CompareDecimal(a, b) != 0;
    }

    [Jazor(Op.Import, "bool System.Decimal::op_LessThan(System.Decimal, System.Decimal)", DifferentialCase = "DecimalOps.Compare")]
    public static bool _2ef6a749ffb5fb70(object? a, object? b)
    {
        return CompareDecimal(a, b) < 0;
    }

    [Jazor(Op.Import, "bool System.Decimal::op_LessThanOrEqual(System.Decimal, System.Decimal)", DifferentialCase = "DecimalOps.Compare")]
    public static bool _2965c7c2905653e3(object? a, object? b)
    {
        return CompareDecimal(a, b) <= 0;
    }

    [Jazor(Op.Import, "bool System.Decimal::op_GreaterThan(System.Decimal, System.Decimal)", DifferentialCase = "DecimalOps.Compare")]
    public static bool _baf59beb03127b9e(object? a, object? b)
    {
        return CompareDecimal(a, b) > 0;
    }

    [Jazor(Op.Import, "bool System.Decimal::op_GreaterThanOrEqual(System.Decimal, System.Decimal)", DifferentialCase = "DecimalOps.Compare")]
    public static bool _541bb93c920bfe11(object? a, object? b)
    {
        return CompareDecimal(a, b) >= 0;
    }

    [Jazor(Op.Import, "int32 System.Decimal::op_Explicit(System.Decimal)", DifferentialCase = "DecimalOps.ToInt")]
    public static int _87bb8767b60b19b0(object? d)
    {
        var v = JsRuntime.GetBigInt(d, DecimalLayout.Coefficient);
        var s = JsRuntime.GetInt32(d, DecimalLayout.Scale);
        var t = v / BigInt.Pow(BigInt.From(10), BigInt.From(s));
        if (t < BigInt.From(int.MinValue) || t > BigInt.From(int.MaxValue))
            throw new OverflowException(FrameworkResources.Overflow_Int32);
        return JsRuntime.ToInt32(BigInt.ToNumber(t));
    }

    [Jazor(Op.Import, "int64 System.Decimal::op_Explicit(System.Decimal)", DifferentialCase = "DecimalOps.ToLong")]
    public static BigInt _64bfd71b3ca51c19(object? d)
    {
        var v = JsRuntime.GetBigInt(d, DecimalLayout.Coefficient);
        var s = JsRuntime.GetInt32(d, DecimalLayout.Scale);
        var t = v / BigInt.Pow(BigInt.From(10), BigInt.From(s));
        if (t < BigInt.Int64Min || t > BigInt.Int64Max)
            throw new OverflowException(FrameworkResources.Overflow_Int64);
        return BigInt.AsIntN(64, t);
    }

    [Jazor(Op.Import, "float64 System.Decimal::op_Explicit(System.Decimal)", DifferentialCase = "DecimalOps.ToDouble")]
    public static double _da4461a69ca58341(object? d)
    {
        return JsRuntime.ToNumber(DecimalToString(d));
    }

    [Jazor(Op.Import, "instance string System.Decimal::ToString()", DifferentialCase = "DecimalOps.ToText")]
    public static string _2bc18663e0ce03a3(object? value) => DecimalToString(value);
}
