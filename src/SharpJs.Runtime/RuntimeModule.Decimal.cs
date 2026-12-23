using SharpJs.Web;

namespace SharpJs.Runtime;

public static partial class RuntimeModule
{
    public static int CompareDecimal(object? a, object? b)
    {
        var av = JsRuntime.GetBigInt(a, "v");
        var bv = JsRuntime.GetBigInt(b, "v");
        var sa = JsRuntime.GetInt32(a, "s");
        var sb = JsRuntime.GetInt32(b, "s");
        var s = sa >= sb ? sa : sb;
        var scaledA = av * BigInt.Pow(BigInt.From(10), BigInt.From(s - sa));
        var scaledB = bv * BigInt.Pow(BigInt.From(10), BigInt.From(s - sb));
        return scaledA < scaledB ? -1 : (scaledA > scaledB ? 1 : 0);
    }

    public static string DecimalToString(object? d)
    {
        var x = Deref(d);
        var v = JsRuntime.GetBigInt(x, "v");
        var scale = JsRuntime.GetInt32(x, "s");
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

    public static BigInt RoundPositiveQuotient(BigInt numerator, BigInt denominator)
    {
        var q = numerator / denominator;
        var twiceRemainder = (numerator % denominator) * BigInt.From(2);
        if (twiceRemainder > denominator ||
            (BigInt.Equal(twiceRemainder, denominator) && BigInt.Equal(q & BigInt.One, BigInt.One)))
            return q + BigInt.One;
        return q;
    }

    public static object? CreateDecimal(object? v, int scale)
    {
        var coefficient = JsRuntime.ToBigInt(v);
        var drop = scale > 28 ? scale - 28 : 0;
        var val = RoundDecimalDigits(coefficient, drop);
        scale -= drop;
        while (scale > 0 && (val < -BigInt.DecimalMax || val > BigInt.DecimalMax))
        {
            drop += 1;
            val = RoundDecimalDigits(coefficient, drop);
            scale -= 1;
        }
        if (val < -BigInt.DecimalMax || val > BigInt.DecimalMax)
            ThrowException("System.OverflowException", "Value was either too large or too small for a Decimal.", null);
        if (BigInt.Equal(val, BigInt.Zero) && scale < 0) scale = 0;
        var result = JsRuntime.NewObject();
        JsRuntime.Set(result, "$type", "System.Decimal");
        JsRuntime.Set(result, "v", val);
        JsRuntime.SetInt32(result, "s", scale);
        JsRuntime.Set(result, "toString", JsRuntime.BindReceiver(new Func<object?, string>(DecimalToString), result));
        return result;
    }
}
