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
        if (NumericModule.IsUnsignedWide(source)) item = NumericModule.UnsignedWide(item);
        if (JsRuntime.Equal(target, "System.Single"))
            return NumericModule.IsBigIntegerSlot(source)
                ? JsRuntime.RawNumber(NumericModule.Int64ToSingle(JsRuntime.ToBigInt(item)))
                : JsRuntime.RoundSingle(item);
        if (JsRuntime.Equal(target, "System.Double")) return JsRuntime.NumericValue(item);

        var character = JsRuntime.Equal(target, "System.Char");
        var width = character ? 16 : NumericModule.IntegerWidth(target);
        var unsigned = character || NumericModule.IsUnsignedInteger(target);
        if (width == 64)
        {
            var min = unsigned ? BigInt.Zero : BigInt.Int64Min;
            var max = unsigned ? BigInt.UInt64Max : BigInt.Int64Max;
            BigInt wide;
            if (IsFloating(source))
            {
                var n = JsRuntime.ToNumber(item);
                wide = check ? NumericModule.ConvertCheckedFloatWide(n, min, max) :
                    unsigned ? NumericModule.FloatToUInt64(n) : NumericModule.FloatToInt64(n);
            }
            else
            {
                var raw = JsRuntime.ToBigInt(item);
                wide = check ? NumericModule.ConvertCheckedWide(raw, min, max) : BigInt.AsIntN(64, raw);
            }
            return NumericModule.IsBigIntegerSlot(target) ? wide : JsRuntime.RawNumber(BigInt.ToNumber(wide));
        }
        var limit = System.Math.Pow(2, unsigned ? width : width - 1);
        if (check || IsFloating(source))
        {
            var n = JsRuntime.ToNumber(item);
            return JsRuntime.ToI32Object(check ? NumericModule.ConvertChecked(n, unsigned ? 0 : -limit, limit - 1) :
                NumericModule.FloatToInt32(n, unsigned ? 0 : -limit, limit - 1));
        }
        var integer = JsRuntime.ToBigInt(item);
        var narrowed = unsigned ? BigInt.AsUintN(width, integer) : BigInt.AsIntN(width, integer);
        return JsRuntime.ToI32Object(BigInt.ToNumber(narrowed));
    }
}
