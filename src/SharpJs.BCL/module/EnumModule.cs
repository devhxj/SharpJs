using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>枚举标记、装箱及名称表格式化。</summary>
[SharpJs.Web.Chunk("bcl/EnumModule.js")]
internal static partial class EnumModule
{
    /// <summary>只匹配声明的常量，不把未命名的 Flags 组合当作成员。</summary>
    [Jazor(Op.Import, "generic<1> bool System.Enum::IsDefined(T)",
        Context = ImportContext.GenericEnum, DifferentialCase = "EnumParsing.Defined")]
    public static bool Defined(object value, object map)
    {
        var bits = BigInt.AsUintN(JsRuntime.GetInt32(map, "width"), JsRuntime.ToBigInt(value));
        var values = JsRuntime.EnumValues(map);
        for (int i = 0; i < values.Length; i++)
            if (bits == values[i]) return true;
        return false;
    }

    /// <summary>比较相同枚举的两个箱。8/16 位基元返回差值，更宽的底层整数仅返回符号。</summary>
    [Jazor(Op.Import, "instance int32 System.Enum::CompareTo(object)", DifferentialCase = "EnumParsing.Compare")]
    public static int Compare(object? receiver, object? other)
    {
        var box = RuntimeModule.EnsureNotNull(receiver);
        if (other == null) return 1;
        var type = MetadataModule.Read(box);
        if (!RuntimeModule.IsBoxOf(other, type.TypeName))
            throw new ArgumentException("Object must be the same enum type.");
        var map = type.EnumMap!;
        int width = JsRuntime.GetInt32(map, "width");
        bool unsigned = JsRuntime.GetBoolean(map, "unsigned");
        var a = JsRuntime.ToBigInt(RuntimeModule.ReadBox(box));
        var b = JsRuntime.ToBigInt(RuntimeModule.ReadBox(other));
        a = unsigned ? BigInt.AsUintN(width, a) : BigInt.AsIntN(width, a);
        b = unsigned ? BigInt.AsUintN(width, b) : BigInt.AsIntN(width, b);
        return width < 32 ? (int)JsRuntime.ToNumber(a - b) : a < b ? -1 : a > b ? 1 : 0;
    }

    /// <summary>两个箱必须来自同一个枚举定义。JS 的按位操作本身无法区分同值枚举。</summary>
    [Jazor(Op.Import, "instance bool System.Enum::HasFlag(System.Enum)", DifferentialCase = "language:enums/EnumFlags.cs")]
    public static bool EnumHasFlag(object? receiver, object? flag)
    {
        RuntimeModule.EnsureNotNull(receiver);
        if (JsRuntime.IsNullish(flag)) throw new ArgumentNullException("flag");
        if (!RuntimeModule.IsBoxOf(flag, MetadataModule.Read(receiver).TypeName))
            throw new ArgumentException("The flag must be of the same enum type.");
        var bits = RuntimeModule.ReadBox(receiver);
        var mask = RuntimeModule.ReadBox(flag);
        // 同类型的两个箱共用一份位宽。JS 对 number 做 & 会丢掉高 32 位。
        int width = JsRuntime.GetInt32(MetadataModule.Read(receiver).EnumMap, "width");
        return JsRuntime.ContainsBits(BigInt.AsUintN(width, JsRuntime.ToBigInt(bits)),
            BigInt.AsUintN(width, JsRuntime.ToBigInt(mask)));
    }

    /// <summary>箱子只携带共享表的引用。格式化时读取当前值，保留 unbox 写回，不为每个箱子创建委托。</summary>
    [Jazor(Op.Import, RuntimeOp.BoxEnum)]
    public static object? BoxEnum(object? value, object map)
    {
        if (value is null) return null;
        var box = RuntimeModule.Box(JsRuntime.GetText(map, "type"), value, true);
        MetadataModule.Define(box).EnumMap = map;
        return box;
    }

    private const string FormatCase = "language:audit/boundary/EnumFormats.cs";

    [Jazor(Op.Import, "instance string System.Enum::ToString(string)", DifferentialCase = FormatCase)]
    public static string FormatEnum(object? receiver, string? format)
    {
        var box = RuntimeModule.EnsureNotNull(receiver);
        return Format(RuntimeModule.ReadBox(box), MetadataModule.Read(box).EnumMap!, format);
    }

    /// <summary>枚举只接受单字符 G、F、D、X。小写 x 也使用大写十六进制，并补足底层存储宽度。</summary>
    internal static string Format(object? value, object map, string? format)
    {
        if (format == null || JsRuntime.StringLength(format) == 0) return EnumToString(value, map);
        if (JsRuntime.StringLength(format) == 1)
        {
            int code = JsRuntime.StringCharCodeAt(format, 0);
            if (code == 'g' || code == 'G') return EnumToString(value, map);
            if (code == 'f' || code == 'F') return Names(value, map, true);
            int width = JsRuntime.GetInt32(map, "width");
            if (code == 'x' || code == 'X')
                return NumericModule.RadixText(JsRuntime.ToBigInt(value), width, 'X', width / 4);
            if (code == 'd' || code == 'D') return DecimalText(JsRuntime.ToBigInt(value), width, map);
        }
        throw new FormatException("Invalid enum format specifier.");
    }

    private static string DecimalText(BigInt number, int width, object map) =>
        JsRuntime.ObjectText(JsRuntime.GetBoolean(map, "unsigned") ? BigInt.AsUintN(width, number) : BigInt.AsIntN(width, number));

    /// <summary>名称和掩码由编译器按无符号位模式排序，保留同值成员的声明顺序。</summary>
    [Jazor(Op.Import, RuntimeOp.EnumToString)]
    public static string EnumToString(object? value, object map) => Names(value, map, JsRuntime.GetBoolean(map, "flags"));

    // 普通名称和零值取首个匹配。Flags 与 F 从最大掩码向下分解，优先取最后声明的非零别名。
    private static string Names(object? value, object map, bool flags)
    {
        int width = JsRuntime.GetInt32(map, "width");
        var names = JsRuntime.EnumNames(map);
        var values = JsRuntime.EnumValues(map);
        var original = BigInt.AsUintN(width, JsRuntime.ToBigInt(value));
        if (!flags || JsRuntime.IsZero(original))
        {
            for (int i = 0; i < values.Length; i++)
                if (JsRuntime.StrictEquals(values[i], original)) return names[i];
            return DecimalText(original, width, map);
        }
        var bits = original;
        var result = "";
        for (int i = values.Length - 1; i >= 0; i--)
        {
            var mask = values[i];
            if (JsRuntime.StrictEquals(mask, original)) return names[i];
            if (!JsRuntime.IsZero(mask) && JsRuntime.ContainsBits(bits, mask))
            {
                bits -= mask;
                var name = names[i];
                result = JsRuntime.StringLength(result) == 0 ? name : JsRuntime.Concat2(name, JsRuntime.Concat2(", ", result));
            }
        }
        if (JsRuntime.StringLength(result) != 0 && JsRuntime.IsZero(bits)) return result;
        return DecimalText(original, width, map);
    }
}
