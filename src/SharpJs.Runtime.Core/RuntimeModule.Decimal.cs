using SharpJs.Web;

namespace SharpJs.Runtime.Core;

public static partial class RuntimeModule
{
    public static string __sjs_decStr(object? d)
    {
        var x = Deref(d);
        var v = JsRuntime.GetBigInt(x, "v");
        var scale = JsRuntime.GetInt32(x, "s");
        var neg = v < JsBigInt.Zero;
        var digits = JsBigInt.ToText(neg ? -v : v);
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

    private static JsBigInt __sjs_decRoundDrop(JsBigInt value, int drop)
    {
        if (drop <= 0) return value;
        var neg = value < JsBigInt.Zero;
        var abs = neg ? -value : value;
        var div = JsBigInt.Pow(JsBigInt.From(10), JsBigInt.From(drop));
        var q = abs / div;
        var r = abs % div;
        var half = div / JsBigInt.From(2);
        if (r > half || (JsBigInt.Equal(r, half) && JsBigInt.Equal(q & JsBigInt.One, JsBigInt.One)))
            q = q + JsBigInt.One;
        return neg ? -q : q;
    }

    public static object? __sjs_decMake(object? v, int scale)
    {
        var val = JsRuntime.ToBigInt(v);
        if (scale > 28)
        {
            val = __sjs_decRoundDrop(val, scale - 28);
            scale = 28;
        }
        while (scale > 0 && (val < -JsBigInt.DecimalMax || val > JsBigInt.DecimalMax))
        {
            val = __sjs_decRoundDrop(val, 1);
            scale -= 1;
        }
        if (val < -JsBigInt.DecimalMax || val > JsBigInt.DecimalMax)
            __sjs_throw("System.OverflowException", "Value was either too large or too small for a Decimal.", null);
        if (JsBigInt.Equal(val, JsBigInt.Zero) && scale < 0) scale = 0;
        var result = JsRuntime.NewObject();
        JsRuntime.Set(result, "$type", "System.Decimal");
        JsRuntime.Set(result, "v", val);
        JsRuntime.SetInt32(result, "s", scale);
        JsRuntime.Set(result, "toString", JsRuntime.BindReceiver(new Func<object?, string>(__sjs_decStr), result));
        return result;
    }

    public static object? __sjs_decFromParts(object? lo, object? mid, object? hi, bool isNeg, int scale)
    {
        var loValue = JsRuntime.ToUInt32(JsRuntime.ToNumber(lo));
        var midValue = JsRuntime.ToUInt32(JsRuntime.ToNumber(mid));
        var hiValue = JsRuntime.ToUInt32(JsRuntime.ToNumber(hi));
        var mag = (JsBigInt.From(hiValue) << 64) | (JsBigInt.From(midValue) << 32) | JsBigInt.From(loValue);
        return __sjs_decMake(isNeg ? -mag : mag, scale & 255);
    }

    public static object? __sjs_decFromInt(object? x)
    {
        return __sjs_decMake(JsRuntime.ToBigInt(x), 0);
    }

    public static object? __sjs_decAdd(object? a, object? b)
    {
        var av = JsRuntime.GetBigInt(a, "v");
        var bv = JsRuntime.GetBigInt(b, "v");
        var sa = JsRuntime.GetInt32(a, "s");
        var sb = JsRuntime.GetInt32(b, "s");
        var s = sa >= sb ? sa : sb;
        var scaledA = av * JsBigInt.Pow(JsBigInt.From(10), JsBigInt.From(s - sa));
        var scaledB = bv * JsBigInt.Pow(JsBigInt.From(10), JsBigInt.From(s - sb));
        return __sjs_decMake(scaledA + scaledB, s);
    }

    public static object? __sjs_decSub(object? a, object? b)
    {
        var av = JsRuntime.GetBigInt(a, "v");
        var bv = JsRuntime.GetBigInt(b, "v");
        var sa = JsRuntime.GetInt32(a, "s");
        var sb = JsRuntime.GetInt32(b, "s");
        var s = sa >= sb ? sa : sb;
        var scaledA = av * JsBigInt.Pow(JsBigInt.From(10), JsBigInt.From(s - sa));
        var scaledB = bv * JsBigInt.Pow(JsBigInt.From(10), JsBigInt.From(s - sb));
        return __sjs_decMake(scaledA - scaledB, s);
    }

    public static object? __sjs_decMul(object? a, object? b)
    {
        var av = JsRuntime.GetBigInt(a, "v");
        var bv = JsRuntime.GetBigInt(b, "v");
        var sa = JsRuntime.GetInt32(a, "s");
        var sb = JsRuntime.GetInt32(b, "s");
        return __sjs_decMake(av * bv, sa + sb);
    }

    public static object? __sjs_decDiv(object? a, object? b)
    {
        var av = JsRuntime.GetBigInt(a, "v");
        var bv = JsRuntime.GetBigInt(b, "v");
        var sa = JsRuntime.GetInt32(a, "s");
        var sb = JsRuntime.GetInt32(b, "s");
        if (JsBigInt.Equal(bv, JsBigInt.Zero))
            __sjs_throw("System.DivideByZeroException", "Attempted to divide by zero.", null);
        if (JsBigInt.Equal(av, JsBigInt.Zero)) return __sjs_decMake(JsBigInt.Zero, 0);
        var neg = (av < JsBigInt.Zero) != (bv < JsBigInt.Zero);
        var absA = av < JsBigInt.Zero ? -av : av;
        var absB = bv < JsBigInt.Zero ? -bv : bv;
        var s = 28;
        var shift = s + sb - sa;
        JsBigInt q;
        JsBigInt r;
        if (shift >= 0)
        {
            var num = absA * JsBigInt.Pow(JsBigInt.From(10), JsBigInt.From(shift));
            q = num / absB;
            r = num % absB;
        }
        else
        {
            var den = absB * JsBigInt.Pow(JsBigInt.From(10), JsBigInt.From(-shift));
            q = absA / den;
            r = absA % den;
        }
        var r2 = r * JsBigInt.From(2);
        if (r2 > absB || (JsBigInt.Equal(r2, absB) && JsBigInt.Equal(q & JsBigInt.One, JsBigInt.One)))
            q = q + JsBigInt.One;
        while (s > 0 && q > JsBigInt.DecimalMax)
        {
            q = __sjs_decRoundDrop(neg ? -q : q, 1);
            if (q < JsBigInt.Zero) q = -q;
            s -= 1;
        }
        if (q > JsBigInt.DecimalMax)
            __sjs_throw("System.OverflowException", "Value was either too large or too small for a Decimal.", null);
        while (s > 0 && JsBigInt.Equal(q % JsBigInt.From(10), JsBigInt.Zero))
        {
            q = q / JsBigInt.From(10);
            s -= 1;
        }
        return __sjs_decMake(neg ? -q : q, s);
    }

    public static object? __sjs_decNeg(object? a)
    {
        var av = JsRuntime.GetBigInt(a, "v");
        var sa = JsRuntime.GetInt32(a, "s");
        return __sjs_decMake(-av, sa);
    }

    public static int __sjs_decCmp(object? a, object? b)
    {
        var av = JsRuntime.GetBigInt(a, "v");
        var bv = JsRuntime.GetBigInt(b, "v");
        var sa = JsRuntime.GetInt32(a, "s");
        var sb = JsRuntime.GetInt32(b, "s");
        var s = sa >= sb ? sa : sb;
        var scaledA = av * JsBigInt.Pow(JsBigInt.From(10), JsBigInt.From(s - sa));
        var scaledB = bv * JsBigInt.Pow(JsBigInt.From(10), JsBigInt.From(s - sb));
        return scaledA < scaledB ? -1 : (scaledA > scaledB ? 1 : 0);
    }

    public static bool __sjs_decEq(object? a, object? b)
    {
        return __sjs_decCmp(a, b) == 0;
    }

    public static bool __sjs_decNe(object? a, object? b)
    {
        return __sjs_decCmp(a, b) != 0;
    }

    public static bool __sjs_decLt(object? a, object? b)
    {
        return __sjs_decCmp(a, b) < 0;
    }

    public static bool __sjs_decGt(object? a, object? b)
    {
        return __sjs_decCmp(a, b) > 0;
    }

    public static bool __sjs_decLe(object? a, object? b)
    {
        return __sjs_decCmp(a, b) <= 0;
    }

    public static bool __sjs_decGe(object? a, object? b)
    {
        return __sjs_decCmp(a, b) >= 0;
    }

    public static object? __sjs_decFromU32(object? x)
    {
        var value = JsRuntime.ToUInt32(JsRuntime.ToNumber(x));
        return __sjs_decMake(JsBigInt.From(value), 0);
    }

    public static object? __sjs_decFromU64(JsBigInt x)
    {
        return __sjs_decMake(JsBigInt.AsUintN(64, x), 0);
    }

    public static int __sjs_decToI32(object? d)
    {
        var v = JsRuntime.GetBigInt(d, "v");
        var s = JsRuntime.GetInt32(d, "s");
        var t = v / JsBigInt.Pow(JsBigInt.From(10), JsBigInt.From(s));
        if (t < JsBigInt.From(-2147483648) || t > JsBigInt.From(2147483647))
            __sjs_throw("System.OverflowException", "Value was either too large or too small for an Int32.", null);
        return JsRuntime.ToInt32(JsBigInt.ToNumber(t));
    }

    public static JsBigInt __sjs_decToI64(object? d)
    {
        var v = JsRuntime.GetBigInt(d, "v");
        var s = JsRuntime.GetInt32(d, "s");
        var t = v / JsBigInt.Pow(JsBigInt.From(10), JsBigInt.From(s));
        if (t < JsBigInt.Int64Min || t > JsBigInt.Int64Max)
            __sjs_throw("System.OverflowException", "Value was either too large or too small for an Int64.", null);
        return JsBigInt.AsIntN(64, t);
    }

    public static double __sjs_decToF64(object? d)
    {
        return JsRuntime.ToNumber(__sjs_decStr(d));
    }
}
