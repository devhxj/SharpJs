namespace SharpJs.Web;

/// <summary>Host projection of JavaScript <c>Number</c> value and utilities (also backs WebIDL 64-bit integers).</summary>
[ESHost]
public readonly struct Number
{
    public extern Number(double value);

    public static extern implicit operator Number(double value);
    public static extern implicit operator double(Number value);
    public static extern implicit operator Number(int value);
    public static extern implicit operator Number(uint value);
    public static extern implicit operator Number(long value);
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
