namespace SharpJs.Web;

// Overloads used by the CIL runtime. Keep these separate from the synchronized projections.
public abstract partial class BigInt
{
    [Snippet("BigInt.asIntN(64, __arg1)")]
    public static extern implicit operator BigInt(long value);

    [Snippet("BigInt.asUintN(64, __arg1)")]
    public static extern implicit operator BigInt(ulong value);

    public static extern BigInt Int64Min
    {
        [Snippet("-9223372036854775808n")]
        get;
    }

    public static extern BigInt Int64Max
    {
        [Snippet("9223372036854775807n")]
        get;
    }

    public static extern BigInt UInt64Max
    {
        [Snippet("18446744073709551615n")]
        get;
    }

    public static extern BigInt DecimalMax
    {
        [Snippet("79228162514264337593543950335n")]
        get;
    }

    [Snippet("BigInt(__arg1)")]
    public static extern BigInt From(int value);

    [Snippet("BigInt(__arg1)")]
    public static extern BigInt From(long value);

    [Snippet("BigInt(__arg1)")]
    public static extern BigInt From(uint value);

    [Snippet("BigInt(__arg1)")]
    public static extern BigInt From(ulong value);

    [Snippet("BigInt(__arg1)")]
    public static extern BigInt From(double value);

    [Snippet("BigInt.asIntN(__arg1, __arg2)")]
    public static extern BigInt AsIntN(int bits, BigInt value);

    [Snippet("BigInt.asUintN(__arg1, __arg2)")]
    public static extern BigInt AsUintN(int bits, BigInt value);

    [Snippet("(__arg1).toString()")]
    public static extern string ToText(BigInt value);

    [Snippet("Number(__arg1)")]
    public static extern double ToNumber(BigInt value);

    [Snippet("(__arg1 ** __arg2)")]
    public static extern BigInt Pow(BigInt left, BigInt right);

    [Snippet("BigInt(__arg1) == BigInt(__arg2)")]
    public static extern bool Equal(BigInt left, BigInt right);

    [Snippet("BigInt(__arg1) != BigInt(__arg2)")]
    public static extern bool NotEqual(BigInt left, BigInt right);

    [Snippet("(__arg1 << BigInt(__arg2))")]
    public static extern BigInt operator <<(BigInt left, int right);

    [Snippet("(__arg1 >> BigInt(__arg2))")]
    public static extern BigInt operator >>(BigInt left, int right);

}

public partial class Error
{
    [Snippet("((__arg1).$type = __arg2)")]
    public static extern void SetType(Error error, string typeName);

    [Snippet("((__arg1).$types = __arg2)")]
    public static extern void SetTypes(Error error, Array<string> types);

    [Snippet("((__arg1).cause = __arg2)")]
    public static extern void SetCause(Error error, object? inner);
}

public readonly partial struct Number
{
    [Snippet("__arg1 === __arg2")]
    public static extern bool operator ==(Number left, Number right);
    [Snippet("__arg1 !== __arg2")]
    public static extern bool operator !=(Number left, Number right);

    [Snippet("Number(__arg1)")]
    public static extern implicit operator Number(long value);
    [Snippet("Number(BigInt.asUintN(64, __arg1))")]
    public static extern implicit operator Number(ulong value);

    [Snippet("Number.isNaN(__arg1)")]
    public static extern bool IsNaN(double value);

    [Snippet("Number.isFinite(__arg1)")]
    public static extern bool IsFinite(double value);

    [Snippet("parseInt(__arg1, (__arg2) | 0)")]
    public static extern double ParseInt(string text, int radix);

    [Snippet("parseFloat(__arg1)")]
    public static extern double ParseFloat(string text);
}

public partial class Array<T>
{
    public extern T this[int index]
    {
        [Snippet("(__arg1)[(__arg2) | 0]")]
        get;
        [Snippet("((__arg1)[(__arg2) | 0] = __arg3)")]
        set;
    }

    [Snippet("(__arg1).push(__arg2)")]
    public extern void Push(T item);

    [Snippet("(__arg1).at((__arg2) | 0)")]
    public extern T At(int index);

    [Snippet("(__arg1).includes(__arg2)")]
    public extern bool Includes(T item);

    [Snippet("(__arg1).splice((__arg2) | 0, (__arg3) | 0)")]
    public extern void Splice(int start, int deleteCount);

    [Snippet("(__arg1).slice((__arg2) | 0, (__arg3) | 0)")]
    public extern Array<T> Slice(int start, int end);
}
