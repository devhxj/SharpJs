using System;

[SharpJs.Web.Chunk("probe.js")]
public static class Entry
{
    private static int trace;

    private static short Mark(int value)
    {
        trace = trace * 10 + value;
        return (short)value;
    }

    private static int Signed(sbyte a, sbyte b) => Math.Min(a, b) * 31 + Math.Max(a, b);
    private static int Octets(byte a, byte b) => Math.Min(a, b) * 37 + Math.Max(a, b);
    private static int Signed(short a, short b) => Math.Min(a, b) * 41 + Math.Max(a, b);
    private static int Words(ushort a, ushort b) => Math.Min(a, b) * 43 + Math.Max(a, b);
    private static nint Native(nint a, nint b) => Math.Min(a, b) * 47 + Math.Max(a, b);

    public static int Run(int x)
    {
        trace = 0;
        var observed = Math.Max(Mark(1), Mark(2));
        var result = Signed((sbyte)x, (sbyte)(x - 128)) + Octets((byte)x, (byte)~x);
        result = result * 53 + Signed((short)(x << 8), (short)(x ^ short.MinValue));
        result = result * 59 + Words((ushort)(x << 8), (ushort)(x | 0x8000));
        var wide = Native((nint)x << 35, (nint)~x << 35);
        result = result * 61 + (int)(wide >> 35);
        return result + observed * 67 + trace;
    }
}
