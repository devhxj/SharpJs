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
        return [
            x.ToString(), x.ToString("X"), Format(x, "x8"), Format(x, "D4"), Format(x, "B6"),
            Format(x, null), Format(x, ""), small.ToString("x"), b.ToString("D3"),
            s.ToString("X"), u.ToString("b"), word.ToString("D"),
            wide.ToString("X"), high.ToString("x16"), signed.ToString("D2"), unsigned.ToString("x"),
            $"{x:X}|{x:x8}|{x:D4}|{x:B6}|{small:x}|{b:D3}|{s:X}|{u:b}|{word:D}|{wide:X}|{high:x16}"
        ];
    }
}
