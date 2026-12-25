using SharpJs.Web;

namespace SharpJs.Runtime;

/// <summary>运行时和 Decimal 绑定共享的数值表示。实际值为带符号的 BigInt 系数乘以 10 的负标度次幂。</summary>
/// <remarks>字段名由 CreateDecimal 写入，绑定按同一协议读取。常量在 CIL 中内联，避免自举时访问外部静态字段。</remarks>
internal static class DecimalLayout
{
    internal const string Coefficient = "v";
    internal const string Scale = "s";
    internal const int MaxScale = 28;
    internal const string OverflowMessage = "Value was either too large or too small for a Decimal.";
}

public static partial class RuntimeModule
{
    /// <summary>对齐两个系数的标度后比较，保留 BigInt 精度，允许对齐后的中间值超过 96 位。</summary>
    public static int CompareDecimal(object? a, object? b)
    {
        var av = JsRuntime.GetBigInt(a, DecimalLayout.Coefficient);
        var bv = JsRuntime.GetBigInt(b, DecimalLayout.Coefficient);
        var sa = JsRuntime.GetInt32(a, DecimalLayout.Scale);
        var sb = JsRuntime.GetInt32(b, DecimalLayout.Scale);
        var s = sa >= sb ? sa : sb;
        var scaledA = av * BigInt.Pow(BigInt.From(10), BigInt.From(s - sa));
        var scaledB = bv * BigInt.Pow(BigInt.From(10), BigInt.From(s - sb));
        return NullableCompare(scaledA, scaledB);
    }

    /// <summary>按存储的标度插入小数点，保留尾随零。接收者可以是值或托管引用。</summary>
    public static string DecimalToString(object? d)
    {
        var x = Deref(d);
        var v = JsRuntime.GetBigInt(x, DecimalLayout.Coefficient);
        var scale = JsRuntime.GetInt32(x, DecimalLayout.Scale);
        var neg = v < BigInt.Zero;
        var digits = BigInt.ToText(neg ? -v : v);
        var sign = neg ? "-" : "";
        if (scale == 0) return SharpJs.Web.String.Concat2(sign, digits);
        if (SharpJs.Web.String.Length(digits) <= scale)
        {
            var zeros = JsRuntime.RepeatText("0", scale - SharpJs.Web.String.Length(digits));
            return SharpJs.Web.String.Concat2(sign,
                SharpJs.Web.String.Concat2("0.", SharpJs.Web.String.Concat2(zeros, digits)));
        }
        var split = SharpJs.Web.String.Length(digits) - scale;
        return SharpJs.Web.String.Concat2(sign,
            SharpJs.Web.String.Concat2(JsRuntime.SliceText(digits, 0, split),
                SharpJs.Web.String.Concat2(".", JsRuntime.SliceText(digits, split, scale))));
    }

    private static BigInt RoundDecimalDigits(BigInt value, int drop)
    {
        if (drop <= 0) return value;
        var neg = value < BigInt.Zero;
        var abs = neg ? -value : value;
        var div = BigInt.Pow(BigInt.From(10), BigInt.From(drop));
        var q = RoundPositiveQuotient(abs, div);
        return neg ? -q : q;
    }

    /// <summary>对非负分子和正分母求最接近的整数商，恰好居中时取偶数。</summary>
    /// <remarks>调用方先分离符号并检查除零。比较两倍余数可避免转换为 JS Number 丢失低位。</remarks>
    public static BigInt RoundPositiveQuotient(BigInt numerator, BigInt denominator)
    {
        var q = numerator / denominator;
        var twiceRemainder = (numerator % denominator) * BigInt.From(2);
        if (twiceRemainder > denominator ||
            (BigInt.Equal(twiceRemainder, denominator) && BigInt.Equal(q & BigInt.One, BigInt.One)))
            return q + BigInt.One;
        return q;
    }

    /// <summary>把运算的中间结果舍入到 96 位系数和允许的标度范围，无法容纳时抛出溢出异常。</summary>
    /// <remarks>调用方提供非负标度。每次缩减都从原系数重新计算，避免逐位舍入改变中点判断。</remarks>
    public static object? CreateDecimal(object? v, int scale)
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
        JsRuntime.Set(result, "$type", "System.Decimal");
        JsRuntime.Set(result, DecimalLayout.Coefficient, val);
        JsRuntime.SetInt32(result, DecimalLayout.Scale, scale);
        JsRuntime.Set(result, "toString", JsRuntime.BindReceiver(new Func<object?, string>(DecimalToString), result));
        return result;
    }
}
