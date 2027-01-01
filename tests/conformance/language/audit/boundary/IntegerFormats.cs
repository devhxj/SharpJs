using System;
using SharpJs.Web;

[Chunk("probe.js")]
public static class Entry
{
    private static string Format(int value, string spec) => value.ToString(spec);

    public static string[] Run(int x)
    {
        sbyte small = (sbyte)x;
        byte b = (byte)x;
        short s = (short)x;
        ushort u = (ushort)x;
        uint word = (uint)x;
        long wide = x * (1L << 33);
        ulong high = (ulong)word << 5;
        nint signed = x;
        nuint unsigned = word;
        var provider = System.Globalization.CultureInfo.InvariantCulture;
        Int128 negative = -(Int128.One << 100) + x;
        UInt128 top = (UInt128.One << 127) + word;
        return [
            x.ToString(), x.ToString("X"), Format(x, "x8"), Format(x, "D4"), Format(x, "B6"),
            Format(x, null), Format(x, ""), small.ToString("x"), b.ToString("D3"),
            s.ToString("X"), u.ToString("b"), word.ToString("D"),
            wide.ToString("X"), high.ToString("x16"), signed.ToString("D2"), unsigned.ToString("x"),
            $"{x:X}|{x:x8}|{x:D4}|{x:B6}|{small:x}|{b:D3}|{s:X}|{u:b}|{word:D}|{wide:X}|{high:x16}",
            negative.ToString("X4"), top.ToString("b"), negative.ToString(provider), top.ToString(provider),
            negative.ToString("D40", provider), top.ToString("x40", provider),
            $"{negative:X4}|{top:x}|{negative:B}|{top:D40}|{(Int128)x:X4}|{(UInt128)word:B8}"
        ];
    }
}
