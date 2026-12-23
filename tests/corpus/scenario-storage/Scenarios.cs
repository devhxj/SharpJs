using SharpJs.Web;

[ESModule("scenario-storage.js")]
public static class StorageCases
{
    public static sbyte Store_sbyte(sbyte value, int index)
    {
        var data = new sbyte[3];
        data[index] = value;
        return data[index];
    }

    public static sbyte ByRef_sbyte(sbyte value)
    {
        var data = new sbyte[1];
        ref var cell = ref data[0];
        cell = value;
        return cell;
    }

    public static byte Store_byte(byte value, int index)
    {
        var data = new byte[3];
        data[index] = value;
        return data[index];
    }

    public static byte ByRef_byte(byte value)
    {
        var data = new byte[1];
        ref var cell = ref data[0];
        cell = value;
        return cell;
    }

    public static short Store_short(short value, int index)
    {
        var data = new short[3];
        data[index] = value;
        return data[index];
    }

    public static short ByRef_short(short value)
    {
        var data = new short[1];
        ref var cell = ref data[0];
        cell = value;
        return cell;
    }

    public static ushort Store_ushort(ushort value, int index)
    {
        var data = new ushort[3];
        data[index] = value;
        return data[index];
    }

    public static ushort ByRef_ushort(ushort value)
    {
        var data = new ushort[1];
        ref var cell = ref data[0];
        cell = value;
        return cell;
    }

    public static int Store_int(int value, int index)
    {
        var data = new int[3];
        data[index] = value;
        return data[index];
    }

    public static int ByRef_int(int value)
    {
        var data = new int[1];
        ref var cell = ref data[0];
        cell = value;
        return cell;
    }

    public static uint Store_uint(uint value, int index)
    {
        var data = new uint[3];
        data[index] = value;
        return data[index];
    }

    public static uint ByRef_uint(uint value)
    {
        var data = new uint[1];
        ref var cell = ref data[0];
        cell = value;
        return cell;
    }

    public static long Store_long(long value, int index)
    {
        var data = new long[3];
        data[index] = value;
        return data[index];
    }

    public static long ByRef_long(long value)
    {
        var data = new long[1];
        ref var cell = ref data[0];
        cell = value;
        return cell;
    }

    public static ulong Store_ulong(ulong value, int index)
    {
        var data = new ulong[3];
        data[index] = value;
        return data[index];
    }

    public static ulong ByRef_ulong(ulong value)
    {
        var data = new ulong[1];
        ref var cell = ref data[0];
        cell = value;
        return cell;
    }

    public static nint Store_nint(nint value, int index)
    {
        var data = new nint[3];
        data[index] = value;
        return data[index];
    }

    public static nint ByRef_nint(nint value)
    {
        var data = new nint[1];
        ref var cell = ref data[0];
        cell = value;
        return cell;
    }

    public static nuint Store_nuint(nuint value, int index)
    {
        var data = new nuint[3];
        data[index] = value;
        return data[index];
    }

    public static nuint ByRef_nuint(nuint value)
    {
        var data = new nuint[1];
        ref var cell = ref data[0];
        cell = value;
        return cell;
    }

    public static float Store_float(float value, int index)
    {
        var data = new float[3];
        data[index] = value;
        return data[index];
    }

    public static float ByRef_float(float value)
    {
        var data = new float[1];
        ref var cell = ref data[0];
        cell = value;
        return cell;
    }

    public static double Store_double(double value, int index)
    {
        var data = new double[3];
        data[index] = value;
        return data[index];
    }

    public static double ByRef_double(double value)
    {
        var data = new double[1];
        ref var cell = ref data[0];
        cell = value;
        return cell;
    }

    public static bool Store_bool(bool value, int index)
    {
        var data = new bool[3];
        data[index] = value;
        return data[index];
    }

    public static bool ByRef_bool(bool value)
    {
        var data = new bool[1];
        ref var cell = ref data[0];
        cell = value;
        return cell;
    }

    public static char Store_char(char value, int index)
    {
        var data = new char[3];
        data[index] = value;
        return data[index];
    }

    public static char ByRef_char(char value)
    {
        var data = new char[1];
        ref var cell = ref data[0];
        cell = value;
        return cell;
    }

}
