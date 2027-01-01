using System;

[SharpJs.Web.Chunk("probe.js")]
public static class Entry
{
    public static int[] Run(int x)
    {
        // 高位超过 binary64 的精度范围。未检查的窄化只读取低位，不能先转浮点数。
        int n = x + 8;
        Int128 a = n;
        UInt128 b = (uint)n;
        Int128 negative = -(Int128.One << 100) + 0xff80 + x;
        UInt128 positive = (UInt128.One << 100) + (uint)(0xff80 + x);
        char code = (char)(0xff00 + x);
        nint signed = x - 8;
        nuint unsigned = (uint)n;
        float f = n + 0.75f;
        decimal fraction = -0.5m;
        int errors = 0;
        try { errors += checked((int)negative); } catch (OverflowException) { errors |= 1; }
        try { errors += (int)checked((ulong)positive); } catch (OverflowException) { errors |= 2; }
        try { errors += checked((byte)negative); } catch (OverflowException) { errors |= 4; }
        try { errors += (int)checked((UInt128)signed); } catch (OverflowException) { errors |= 8; }
        try { errors += (int)checked((UInt128)(-0.5 - x * 0.01)); } catch (OverflowException) { errors |= 16; }
        try { errors += (int)checked((Int128)(f / 0f)); } catch (OverflowException) { errors |= 32; }
        try { errors += (int)(decimal)positive; } catch (OverflowException) { errors |= 64; }
        try { errors += (int)(UInt128)(fraction - n); } catch (OverflowException) { errors |= 128; }
        var exact = (Int128)decimal.MaxValue - n;
        return [
            errors, (sbyte)negative, (byte)negative, (short)negative, (ushort)negative, (char)negative,
            (sbyte)positive, (byte)positive, (short)positive, (ushort)positive, (char)positive,
            (int)(nint)negative, (int)(nuint)negative, (int)(nint)positive, (int)(nuint)positive,
            checked((sbyte)a), checked((byte)a), checked((short)a), checked((ushort)a), checked((char)a),
            checked((sbyte)b), checked((byte)b), checked((short)b), checked((ushort)b), checked((char)b),
            checked((int)a), checked((int)b), (int)checked((uint)a), (int)checked((uint)b),
            (int)checked((long)a), (int)checked((long)b), (int)checked((ulong)a), (int)checked((ulong)b),
            (int)checked((nint)a), (int)checked((nint)b), (int)checked((nuint)a), (int)checked((nuint)b),
            (int)(Int128)code, (int)(UInt128)code, (int)(Int128)signed, (int)(Int128)unsigned,
            (int)(UInt128)unsigned, (int)(UInt128)signed, (int)(UInt128)(sbyte)signed, (int)(UInt128)(short)signed,
            (int)checked((UInt128)(sbyte)n), (int)checked((UInt128)(short)n), (int)checked((UInt128)n),
            (int)checked((UInt128)(long)n), (int)checked((UInt128)(nint)n),
            (int)(float)a, (int)(float)b, (int)(Int128)f, (int)(UInt128)f,
            (int)checked((Int128)f), (int)checked((UInt128)f), (int)checked((Int128)(-f * 1.5)),
            (int)checked((UInt128)(f * 1.5)), (int)(UInt128)fraction, (int)(Int128)(fraction - n),
            (decimal)exact == decimal.MaxValue - n ? 1 : 0,
            (decimal)(UInt128)(decimal.MaxValue - n) == decimal.MaxValue - n ? 1 : 0
        ];
    }
}
