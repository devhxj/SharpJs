using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

internal static partial class DecimalModule
{
    /// <summary>对齐两个系数的标度后比较，保留 BigInt 精度，允许对齐后的中间值超过 96 位。</summary>
    internal static int CompareDecimal(object? a, object? b)
    {
        var av = JsRuntime.GetBigInt(a, DecimalLayout.Coefficient);
        var bv = JsRuntime.GetBigInt(b, DecimalLayout.Coefficient);
        var sa = JsRuntime.GetInt32(a, DecimalLayout.Scale);
        var sb = JsRuntime.GetInt32(b, DecimalLayout.Scale);
        var s = sa >= sb ? sa : sb;
        var scaledA = av * BigInt.Pow(BigInt.From(10), BigInt.From(s - sa));
        var scaledB = bv * BigInt.Pow(BigInt.From(10), BigInt.From(s - sb));
        return NullableModule.NullableCompare(scaledA, scaledB);
    }

    /// <summary>按存储的标度插入小数点，保留尾随零。接收者可以是值或托管引用。</summary>
    [Jazor(Op.Import, "instance string System.Decimal::ToString()", DifferentialCase = "DecimalOps.ToText")]
    public static string DecimalToString(object? d)
    {
        var x = RuntimeModule.Deref(d);
        var v = JsRuntime.GetBigInt(x, DecimalLayout.Coefficient);
        var scale = JsRuntime.GetInt32(x, DecimalLayout.Scale);
        var neg = v < BigInt.Zero;
        var digits = BigInt.ToText(neg ? -v : v);
        var sign = neg ? "-" : "";
        if (scale == 0) return JsRuntime.Concat2(sign, digits);
        if (JsRuntime.Length(digits) <= scale)
        {
            var zeros = JsRuntime.RepeatText("0", scale - JsRuntime.Length(digits));
            return JsRuntime.Concat2(sign,
                JsRuntime.Concat2("0.", JsRuntime.Concat2(zeros, digits)));
        }
        var split = JsRuntime.Length(digits) - scale;
        return JsRuntime.Concat2(sign,
            JsRuntime.Concat2(JsRuntime.SliceText(digits, 0, split),
                JsRuntime.Concat2(".", JsRuntime.SliceText(digits, split, scale))));
    }

    [Jazor(Op.Import, "instance string System.Decimal::ToString(System.IFormatProvider)", DifferentialCase = RoundingCase)]
    public static string DecimalText(object? value, object? provider)
    {
        CultureInfoModule.RequireInvariant(provider);
        return DecimalToString(value);
    }

    private static BigInt RoundDecimalDigits(BigInt value, int drop, MidpointRounding mode = MidpointRounding.ToEven)
    {
        if (drop <= 0) return value;
        var neg = value < BigInt.Zero;
        var abs = neg ? -value : value;
        var div = BigInt.Pow(BigInt.From(10), BigInt.From(drop));
        if (mode >= MidpointRounding.ToZero)
        {
            // BigInt 除法向零取整。向正负无穷取整只在存在余数且方向与符号一致时多走一步。
            var truncated = value / div;
            if (BigInt.Equal(value % div, BigInt.Zero)) return truncated;
            if (mode == MidpointRounding.ToNegativeInfinity && neg) return truncated - BigInt.One;
            if (mode == MidpointRounding.ToPositiveInfinity && !neg) return truncated + BigInt.One;
            return truncated;
        }
        var q = RoundPositiveQuotient(abs, div, mode == MidpointRounding.AwayFromZero);
        return neg ? -q : q;
    }

    /// <summary>对非负分子和正分母求最接近的整数商，恰好居中时默认取偶数。</summary>
    /// <remarks>调用方先分离符号并检查除零。比较两倍余数可避免转换为 JS Number 丢失低位。</remarks>
    private static BigInt RoundPositiveQuotient(BigInt numerator, BigInt denominator, bool awayFromZero = false)
    {
        var q = numerator / denominator;
        var twiceRemainder = (numerator % denominator) * BigInt.From(2);
        if (twiceRemainder > denominator ||
            (BigInt.Equal(twiceRemainder, denominator) && (awayFromZero || BigInt.Equal(q & BigInt.One, BigInt.One))))
            return q + BigInt.One;
        return q;
    }

    /// <summary>把运算的中间结果舍入到 96 位系数和允许的标度范围，无法容纳时抛出溢出异常。</summary>
    /// <remarks>调用方提供非负标度。每次缩减都从原系数重新计算，避免逐位舍入改变中点判断。</remarks>
    private static unsafe object? CreateDecimal(object? v, int scale, bool negativeZero = false)
    {
        var coefficient = JsRuntime.ToBigInt(v);
        var drop = scale > DecimalLayout.MaxScale ? scale - DecimalLayout.MaxScale : 0;
        var val = RoundDecimalDigits(coefficient, drop);
        scale -= drop;
        while (scale > 0 && (val < -BigInt.DecimalMax || val > BigInt.DecimalMax))
        {
            drop += 1;
            val = RoundDecimalDigits(coefficient, drop);
            scale -= 1;
        }
        if (val < -BigInt.DecimalMax || val > BigInt.DecimalMax)
            throw new OverflowException(DecimalLayout.OverflowMessage);
        if (BigInt.Equal(val, BigInt.Zero) && scale < 0) scale = 0;
        var result = JsRuntime.NewObject();
        MetadataModule.Define(result).TypeName = "System.Decimal";
        JsRuntime.Set(result, DecimalLayout.Coefficient, val);
        JsRuntime.SetInt32(result, DecimalLayout.Scale, scale);
        if (BigInt.Equal(val, BigInt.Zero))
            JsRuntime.SetBoolean(result, DecimalLayout.NegativeZero, negativeZero || coefficient < BigInt.Zero);
        JsRuntime.Set(result, "toString", JsRuntime.BindReceiver(JsRuntime.Function(&DecimalToString), result));
        return result;
    }

    [Jazor(Op.Import, RuntimeOp.DecimalConstant)]
    public static object? DecimalConstant(string digits, int scale) =>
        CreateDecimal(digits, scale, JsRuntime.Equal(digits, "-0"));

    private const string SignCase = "language:bcl/DecimalSigns.cs";

    [Jazor(Op.Import, "bool System.Decimal::IsNegative(System.Decimal)", DifferentialCase = SignCase)]
    public static bool IsNegative(object? value) =>
        JsRuntime.GetBigInt(value, DecimalLayout.Coefficient) < BigInt.Zero ||
        JsRuntime.GetBoolean(value, DecimalLayout.NegativeZero);

    [Jazor(Op.Import, "instance uint8 System.Decimal::get_Scale()", DifferentialCase = SignCase)]
    public static int Scale(object? value) => JsRuntime.GetInt32(RuntimeModule.Deref(value), DecimalLayout.Scale);

    /// <summary>GetBits 以小端字序返回 96 位无符号系数、标度和独立的符号位。</summary>
    [Jazor(Op.Import, "int32[] System.Decimal::GetBits(System.Decimal)", DifferentialCase = SignCase)]
    public static object? GetBits(object? value)
    {
        var coefficient = JsRuntime.GetBigInt(value, DecimalLayout.Coefficient);
        var magnitude = coefficient < BigInt.Zero ? -coefficient : coefficient;
        var result = ArrayModule.CreateArray(JsRuntime.Int32View(), 4, "System.Int32", null);
        for (int i = 0; i < 3; i++)
        {
            JsRuntime.SetIndexInt32(result, i, JsRuntime.IntegerValue(BigInt.AsIntN(32, magnitude)));
            magnitude >>= BigInt.From(32);
        }
        int flags = (Scale(value) << 16) | (IsNegative(value) ? int.MinValue : 0);
        JsRuntime.SetIndexInt32(result, 3, flags);
        return result;
    }
}
