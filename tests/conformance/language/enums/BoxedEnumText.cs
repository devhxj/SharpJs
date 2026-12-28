using System;
using SharpJs.Web;

[ESModule("probe.js")]
public static class Entry
{
    [Flags]
    private enum Bits : ulong { Low = 1, High = 1UL << 63 }
    private enum Code : sbyte { Zero = 0, AlsoTwo = 2 }

    private static string ViaObject(object value) => value.ToString();
    private static string ViaEnum(Enum value) => value.ToString();
    private static string ViaCast(object value) => value is Enum e ? e.ToString() : "other";
    private static string ViaNullable(Code? value) => (object)value == null ? "null" : ViaObject(value);
    private static string ViaGeneric<T>(T value) where T : Enum => value.ToString();

    public static string[] Run(int x)
    {
        var day = DayOfWeek.Tuesday;
        var code = (Code)x;
        var bits = x < 0 ? Bits.High | Bits.Low : (Bits)x;
        return [
            day.ToString(), ViaObject(day), ViaEnum(day), ViaGeneric(day), ViaCast(day),
            ViaObject(2), ViaCast(2), ViaObject(Code.AlsoTwo),
            code.ToString(), ViaObject(code), ViaEnum(code), ViaNullable(x > 0 ? null : code),
            bits.ToString(), ViaObject(bits), ViaEnum(bits), ViaGeneric(bits), ViaCast(bits)
        ];
    }
}
