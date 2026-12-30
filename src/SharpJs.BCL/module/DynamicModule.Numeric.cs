using SharpJs.Web;

namespace SharpJs.BCL;

internal static partial class DynamicModule
{
    private static bool IsFloating(string tag) => JsRuntime.Equal(tag, "System.Single") || JsRuntime.Equal(tag, "System.Double");

    private static bool IsNumber(string tag) =>
        NumericModule.IntegerWidth(tag) != 0 || JsRuntime.Equal(tag, "System.Char") || IsFloating(tag);

    /// <summary>动态转换与适用方法实参共用 CLR 数值域。调用方负责核实转换合法性。</summary>
    /// <remarks>先恢复来源符号，再按目标宽度做一次舍入、溢出检查或截断。</remarks>
    private static object? ConvertNumber(object? item, string source, string target, bool check)
    {
        if (JsRuntime.Equal(source, "System.UInt32")) item = JsRuntime.UnsignedNumber(item);
        // 缩窄只需要低位。负槽先加 2^64 再截断会让原来精确的低位被浮点舍入吞掉。
        bool unsignedSlot = NumericModule.IsUnsignedWide(source);
        if (unsignedSlot && (check && NumericModule.IntegerWidth(target) != 64 || IsFloating(target)))
            item = NumericModule.UnsignedWide(item);
        if (JsRuntime.Equal(target, "System.Single")) return JsRuntime.RoundSingle(item);
        if (JsRuntime.Equal(target, "System.Double")) return JsRuntime.NumericValue(item);

        var character = JsRuntime.Equal(target, "System.Char");
        var width = character ? 16 : NumericModule.IntegerWidth(target);
        var unsigned = character || NumericModule.IsUnsignedInteger(target);
        var n = JsRuntime.ToNumber(item);
        if (check || IsFloating(source))
        {
            var limit = System.Math.Pow(2, unsigned ? width : width - 1);
            if (check && unsignedSlot && width == 64 && unsigned) return item;
            if (check) return JsRuntime.RawNumber(NumericModule.ConvertChecked(n, unsigned || unsignedSlot && width == 64 ? 0 : -limit, limit - 1,
                width == 64, width == 64 && IsFloating(source)));
            if (width == 64) return JsRuntime.RawNumber(unsigned ? NumericModule.FloatToUInt64(n) : NumericModule.FloatToInt64(n));
            return JsRuntime.ToI32Object(NumericModule.FloatToInt32(n, unsigned ? 0 : -limit, limit - 1));
        }
        if (width == 64) return JsRuntime.RawNumber(n);
        var integer = JsRuntime.ToBigInt(item);
        var narrowed = unsigned ? BigInt.AsUintN(width, integer) : BigInt.AsIntN(width, integer);
        return JsRuntime.ToI32Object(BigInt.ToNumber(narrowed));
    }
}
