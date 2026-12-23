namespace SharpJs.Web;

// Overloads used by the CIL runtime. Keep these separate from the synchronized projections.
public abstract partial class BigInt
{
    [ESInline("BigInt.asIntN(64, __arg1)")]
    public static extern implicit operator BigInt(long value);

    [ESInline("BigInt.asUintN(64, __arg1)")]
    public static extern implicit operator BigInt(ulong value);

    public static extern BigInt Int64Min
    {
        [ESInline("-9223372036854775808n")]
        get;
    }

    public static extern BigInt Int64Max
    {
        [ESInline("9223372036854775807n")]
        get;
    }

    public static extern BigInt UInt64Max
    {
        [ESInline("18446744073709551615n")]
        get;
    }

    public static extern BigInt DecimalMax
    {
        [ESInline("79228162514264337593543950335n")]
        get;
    }

    [ESInline("BigInt(__arg1)")]
    public static extern BigInt From(int value);

    [ESInline("BigInt(__arg1)")]
    public static extern BigInt From(long value);

    [ESInline("BigInt(__arg1)")]
    public static extern BigInt From(uint value);

    [ESInline("BigInt(__arg1)")]
    public static extern BigInt From(ulong value);

    [ESInline("BigInt(__arg1)")]
    public static extern BigInt From(double value);

    [ESInline("BigInt.asIntN(__arg1, __arg2)")]
    public static extern BigInt AsIntN(int bits, BigInt value);

    [ESInline("BigInt.asUintN(__arg1, __arg2)")]
    public static extern BigInt AsUintN(int bits, BigInt value);

    [ESInline("(__arg1).toString()")]
    public static extern string ToText(BigInt value);

    [ESInline("Number(__arg1)")]
    public static extern double ToNumber(BigInt value);

    [ESInline("(__arg1 ** __arg2)")]
    public static extern BigInt Pow(BigInt left, BigInt right);

    [ESInline("BigInt(__arg1) == BigInt(__arg2)")]
    public static extern bool Equal(BigInt left, BigInt right);

    [ESInline("BigInt(__arg1) != BigInt(__arg2)")]
    public static extern bool NotEqual(BigInt left, BigInt right);

    [ESInline("(__arg1 << BigInt(__arg2))")]
    public static extern BigInt operator <<(BigInt left, int right);

    [ESInline("(__arg1 >> BigInt(__arg2))")]
    public static extern BigInt operator >>(BigInt left, int right);

}

public partial class Error
{
    [ESInline("((__arg1).$type = __arg2)")]
    public static extern void SetType(Error error, string typeName);

    [ESInline("((__arg1).$types = __arg2)")]
    public static extern void SetTypes(Error error, Array<string> types);

    [ESInline("((__arg1).cause = __arg2)")]
    public static extern void SetCause(Error error, object? inner);
}

public readonly partial struct Number
{
    [ESInline("__arg1 === __arg2")]
    public static extern bool operator ==(Number left, Number right);
    [ESInline("__arg1 !== __arg2")]
    public static extern bool operator !=(Number left, Number right);

    [ESInline("Number(__arg1)")]
    public static extern implicit operator Number(long value);
    [ESInline("Number(BigInt.asUintN(64, __arg1))")]
    public static extern implicit operator Number(ulong value);

    [ESInline("Number.isNaN(__arg1)")]
    public static extern bool IsNaN(double value);

    [ESInline("Number.isFinite(__arg1)")]
    public static extern bool IsFinite(double value);

    [ESInline("parseInt(__arg1, (__arg2) | 0)")]
    public static extern double ParseInt(string text, int radix);

    [ESInline("parseFloat(__arg1)")]
    public static extern double ParseFloat(string text);
}

public partial class Array<T>
{
    public extern T this[int index]
    {
        [ESInline("(__arg1)[(__arg2) | 0]")]
        get;
        [ESInline("((__arg1)[(__arg2) | 0] = __arg3)")]
        set;
    }

    [ESInline("(__arg1).push(__arg2)")]
    public extern void Push(T item);

    [ESInline("(__arg1).at((__arg2) | 0)")]
    public extern T At(int index);

    [ESInline("(__arg1).includes(__arg2)")]
    public extern bool Includes(T item);

    [ESInline("(__arg1).splice((__arg2) | 0, (__arg3) | 0)")]
    public extern void Splice(int start, int deleteCount);

    [ESInline("(__arg1).slice((__arg2) | 0, (__arg3) | 0)")]
    public extern Array<T> Slice(int start, int end);
}
