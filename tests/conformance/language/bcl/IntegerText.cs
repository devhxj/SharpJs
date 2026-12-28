using SharpJs.Web;

[ESModule("probe.js")]
public static class Entry
{
    private static string Constrained<T>(T value) where T : struct => value.ToString();
    private static string Boxed(object value) => value.ToString();

    public static string[] Run(int x)
    {
        sbyte i8 = (sbyte)x;
        byte u8 = (byte)x;
        short i16 = (short)x;
        ushort u16 = (ushort)x;
        uint u32 = (uint)x;
        long i64 = x < 0 ? long.MinValue : x == 0 ? 0 : long.MaxValue;
        ulong u64 = x < 0 ? ulong.MaxValue : (ulong)i64;
        nint signed = (nint)i64;
        nuint unsigned = (nuint)u64;
        int low = int.MinValue, high = int.MaxValue;
        return [
            i8.ToString(), u8.ToString(), i16.ToString(), u16.ToString(),
            x.ToString(), low.ToString(), high.ToString(), u32.ToString(),
            i64.ToString(), u64.ToString(), signed.ToString(), unsigned.ToString(),
            Constrained(x), Constrained(u32), Constrained(i64), Constrained(u64),
            Constrained(signed), Constrained(unsigned),
            Boxed(x), Boxed(u32), Boxed(i64), Boxed(u64), Boxed(signed), Boxed(unsigned)
        ];
    }
}
