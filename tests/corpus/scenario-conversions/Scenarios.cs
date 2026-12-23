using SharpJs.Web;

[ESModule("scenario-conversions.js")]
public static class ConversionCases
{
    public static sbyte Checked_uint_sbyte(uint value) => checked((sbyte)value);
    public static byte Checked_uint_byte(uint value) => checked((byte)value);
    public static short Checked_uint_short(uint value) => checked((short)value);
    public static ushort Checked_uint_ushort(uint value) => checked((ushort)value);
    public static int Checked_uint_int(uint value) => checked((int)value);
    public static nint Checked_uint_nint(uint value) => checked((nint)value);

    public static sbyte Checked_ulong_sbyte(ulong value) => checked((sbyte)value);
    public static byte Checked_ulong_byte(ulong value) => checked((byte)value);
    public static short Checked_ulong_short(ulong value) => checked((short)value);
    public static ushort Checked_ulong_ushort(ulong value) => checked((ushort)value);
    public static int Checked_ulong_int(ulong value) => checked((int)value);
    public static uint Checked_ulong_uint(ulong value) => checked((uint)value);
    public static nint Checked_ulong_nint(ulong value) => checked((nint)value);
    public static nuint Checked_ulong_nuint(ulong value) => checked((nuint)value);

    public static sbyte Checked_long_sbyte(long value) => checked((sbyte)value);
    public static byte Checked_long_byte(long value) => checked((byte)value);
    public static short Checked_long_short(long value) => checked((short)value);
    public static ushort Checked_long_ushort(long value) => checked((ushort)value);
    public static int Checked_long_int(long value) => checked((int)value);
    public static uint Checked_long_uint(long value) => checked((uint)value);
    public static nint Checked_long_nint(long value) => checked((nint)value);
    public static nuint Checked_long_nuint(long value) => checked((nuint)value);

    public static sbyte Checked_double_sbyte(double value) => checked((sbyte)value);
    public static byte Checked_double_byte(double value) => checked((byte)value);
    public static short Checked_double_short(double value) => checked((short)value);
    public static ushort Checked_double_ushort(double value) => checked((ushort)value);
    public static int Checked_double_int(double value) => checked((int)value);
    public static uint Checked_double_uint(double value) => checked((uint)value);
    public static nint Checked_double_nint(double value) => checked((nint)value);
    public static nuint Checked_double_nuint(double value) => checked((nuint)value);

}
