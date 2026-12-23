namespace SharpJs.Web;

/// <summary>Host projection of arbitrary-precision JavaScript <c>BigInt</c> used by self-hosted runtime helpers.</summary>
[ESHost]
public sealed class JsBigInt
{
    private JsBigInt() { }

    public static extern JsBigInt Zero
    {
        [ESInline("0n")]
        get;
    }

    public static extern JsBigInt One
    {
        [ESInline("1n")]
        get;
    }

    public static extern JsBigInt MinusOne
    {
        [ESInline("-1n")]
        get;
    }

    public static extern JsBigInt Int64Min
    {
        [ESInline("-9223372036854775808n")]
        get;
    }

    public static extern JsBigInt Int64Max
    {
        [ESInline("9223372036854775807n")]
        get;
    }

    public static extern JsBigInt UInt64Max
    {
        [ESInline("18446744073709551615n")]
        get;
    }

    public static extern JsBigInt DecimalMax
    {
        [ESInline("79228162514264337593543950335n")]
        get;
    }

    [ESInline("BigInt(__arg1)")]
    public static extern JsBigInt From(int value);

    [ESInline("BigInt(__arg1)")]
    public static extern JsBigInt From(long value);

    [ESInline("BigInt(__arg1)")]
    public static extern JsBigInt From(uint value);

    [ESInline("BigInt(__arg1)")]
    public static extern JsBigInt From(ulong value);

    [ESInline("BigInt(__arg1)")]
    public static extern JsBigInt From(double value);

    [ESInline("BigInt.asIntN(__arg1, __arg2)")]
    public static extern JsBigInt AsIntN(int bits, JsBigInt value);

    [ESInline("BigInt.asUintN(__arg1, __arg2)")]
    public static extern JsBigInt AsUintN(int bits, JsBigInt value);

    [ESInline("(__arg1).toString()")]
    public static extern string ToText(JsBigInt value);

    [ESInline("Number(__arg1)")]
    public static extern double ToNumber(JsBigInt value);

    [ESInline("(__arg1 ** __arg2)")]
    public static extern JsBigInt Pow(JsBigInt left, JsBigInt right);

    [ESInline("BigInt(__arg1) == BigInt(__arg2)")]
    public static extern bool Equal(JsBigInt left, JsBigInt right);

    [ESInline("BigInt(__arg1) != BigInt(__arg2)")]
    public static extern bool NotEqual(JsBigInt left, JsBigInt right);

    [ESInline("(__arg1 + __arg2)")]
    public static extern JsBigInt operator +(JsBigInt left, JsBigInt right);

    [ESInline("(__arg1 - __arg2)")]
    public static extern JsBigInt operator -(JsBigInt left, JsBigInt right);

    [ESInline("(__arg1 * __arg2)")]
    public static extern JsBigInt operator *(JsBigInt left, JsBigInt right);

    [ESInline("(__arg1 / __arg2)")]
    public static extern JsBigInt operator /(JsBigInt left, JsBigInt right);

    [ESInline("(__arg1 % __arg2)")]
    public static extern JsBigInt operator %(JsBigInt left, JsBigInt right);

    [ESInline("(__arg1 << BigInt(__arg2))")]
    public static extern JsBigInt operator <<(JsBigInt left, int right);

    [ESInline("(__arg1 >> BigInt(__arg2))")]
    public static extern JsBigInt operator >>(JsBigInt left, int right);

    [ESInline("(__arg1 & __arg2)")]
    public static extern JsBigInt operator &(JsBigInt left, JsBigInt right);

    [ESInline("(__arg1 | __arg2)")]
    public static extern JsBigInt operator |(JsBigInt left, JsBigInt right);

    [ESInline("(__arg1 ^ __arg2)")]
    public static extern JsBigInt operator ^(JsBigInt left, JsBigInt right);

    [ESInline("(-__arg1)")]
    public static extern JsBigInt operator -(JsBigInt value);

    [ESInline("(~__arg1)")]
    public static extern JsBigInt operator ~(JsBigInt value);

    [ESInline("(__arg1 < __arg2)")]
    public static extern bool operator <(JsBigInt left, JsBigInt right);

    [ESInline("(__arg1 > __arg2)")]
    public static extern bool operator >(JsBigInt left, JsBigInt right);

    [ESInline("(__arg1 <= __arg2)")]
    public static extern bool operator <=(JsBigInt left, JsBigInt right);

    [ESInline("(__arg1 >= __arg2)")]
    public static extern bool operator >=(JsBigInt left, JsBigInt right);
}
