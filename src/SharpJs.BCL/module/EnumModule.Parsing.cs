using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

internal static partial class EnumModule
{
    [Jazor(Op.Import, "generic<1> T System.Enum::Parse(string)",
        Context = ImportContext.GenericEnum, DifferentialCase = "EnumParsing.Parse")]
    public static object Parse(string? value, object? map) => ParseCase(value, false, map);

    [Jazor(Op.Import, "generic<1> T System.Enum::Parse(string, bool)",
        Context = ImportContext.GenericEnum, DifferentialCase = "EnumParsing.ParseCase")]
    public static object ParseCase(string? value, bool ignoreCase, object? map)
    {
        if (value == null) throw new ArgumentNullException(nameof(value));
        if (Read(value, ignoreCase, out var result, null, map, true)) return result!;
        throw new ArgumentException("Requested value '" + value + "' was not found.");
    }

    [Jazor(Op.Import, "generic<1> bool System.Enum::TryParse(string, T&)",
        Context = ImportContext.GenericEnum, OutDefault = "T", DifferentialCase = "EnumParsing.TryExact")]
    public static bool TryExact(string? text, out object? result, object? missing, object? map) =>
        Read(text, false, out result, missing, map, false);

    [Jazor(Op.Import, "generic<1> bool System.Enum::TryParse(string, bool, T&)",
        Context = ImportContext.GenericEnum, OutDefault = "T", DifferentialCase = "EnumParsing.Text")]
    public static bool TryParse(string? text, bool ignoreCase, out object? result, object? missing, object? map) =>
        Read(text, ignoreCase, out result, missing, map, false);

    // Parse 必须区分合法十进制溢出与未知名称。TryParse 的两种失败均写回相同的底层零值。
    private static bool Read(string? text, bool ignoreCase, out object? result, object? missing, object? map,
        bool throwOnFailure)
    {
        // string 重载先处理 null。非空输入即使只有空白，也要先检查泛型实参是否为枚举。
        if (text == null) { result = missing; return false; }
        if (map == null) throw new ArgumentException("Type provided must be an Enum.", "TEnum");
        int length = JsRuntime.StringLength(text), start = 0;
        while (start < length && StringModule.IsWhite(JsRuntime.CharCodeAt(text, start))) start++;
        result = missing;
        if (start == length)
        {
            if (throwOnFailure) throw new ArgumentException("Must specify valid information for parsing in the string.", "value");
            return false;
        }

        int width = JsRuntime.GetInt32(map, "width");
        bool unsigned = JsRuntime.GetBoolean(map, "unsigned");
        int first = JsRuntime.CharCodeAt(text, start);
        if (first >= '0' && first <= '9' || first == '+' || first == '-')
        {
            int digits = first == '+' || first == '-' ? start + 1 : start;
            int end = digits;
            while (end < length)
            {
                int code = JsRuntime.CharCodeAt(text, end);
                if (code < '0' || code > '9') break;
                end++;
            }
            // 只接受十进制整数。数值尾部沿用 Number 的空白规则，名称则使用 Unicode Trim。
            int tail = end;
            while (tail < length && NumericModule.IsNumberSpace(JsRuntime.CharCodeAt(text, tail))) tail++;
            while (tail < length && JsRuntime.CharCodeAt(text, tail) == 0) tail++;
            if (end > digits && tail == length)
            {
                while (digits < end && JsRuntime.CharCodeAt(text, digits) == '0') digits++;
                // UInt64 最多 20 位，避免超长输入分配无界大整数。
                if (end - digits > 20) return Overflow(throwOnFailure);
                var number = end == digits ? BigInt.Zero : JsRuntime.ToBigInt(JsRuntime.SliceText(text, digits, end - digits));
                if (first == '-') number = -number;
                if (number != (unsigned ? BigInt.AsUintN(width, number) : BigInt.AsIntN(width, number)))
                    return Overflow(throwOnFailure);
                result = EnumSlot(number, width, unsigned);
                return true;
            }
        }

        // 即使没有 FlagsAttribute 也允许用逗号连接名称。扫描完整个输入后才提交写回，
        // 保证尾逗号、空项或未知名称不会留下已匹配的部分掩码。
        var names = JsRuntime.EnumNames(map);
        var values = JsRuntime.EnumValues(map);
        var bits = BigInt.Zero;
        while (true)
        {
            int end = start;
            while (end < length && JsRuntime.CharCodeAt(text, end) != ',') end++;
            var name = StringModule.Trim(JsRuntime.SliceText(text, start, end - start));
            int index = 0;
            int mode = ignoreCase ? (int)StringComparison.OrdinalIgnoreCase : (int)StringComparison.Ordinal;
            while (index < names.Length && !StringModule.StaticEqualsComparison(names[index], name, mode)) index++;
            if (index == names.Length) return false;
            bits |= values[index];
            if (end == length) break;
            start = end + 1;
            if (start == length) return false;
        }
        result = EnumSlot(bits, width, unsigned);
        return true;
    }

    private static bool Overflow(bool throwOnFailure)
    {
        if (throwOnFailure) throw new OverflowException();
        return false;
    }

    /// <summary>枚举数值与名称共用 CIL 栈表示。窄无符号值零扩展，32、64 位按有符号位型写回。</summary>
    private static object EnumSlot(BigInt value, int width, bool unsigned)
    {
        if (width == 64) return BigInt.AsIntN(64, value);
        var normalized = unsigned && width < 32 ? value : BigInt.AsIntN(width, value);
        return JsRuntime.RawNumber(BigInt.ToNumber(normalized));
    }
}
