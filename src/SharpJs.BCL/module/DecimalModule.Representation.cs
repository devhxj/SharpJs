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
    private static BigInt RoundPositiveQuotient(BigInt numerator, BigInt denominator)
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
    private static unsafe object? CreateDecimal(object? v, int scale)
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
        JsRuntime.Set(result, "toString", JsRuntime.BindReceiver(JsRuntime.Function(&DecimalToString), result));
        return result;
    }

    [Jazor(Op.Import, RuntimeOp.DecimalConstant)]
    public static object? DecimalConstant(string digits, int scale) => CreateDecimal(digits, scale);
}
