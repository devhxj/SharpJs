using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>枚举标记、装箱及名称表格式化。</summary>
[SharpJs.Web.Chunk("bcl/EnumModule.js")]
internal static class EnumModule
{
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

    /// <summary>名称和掩码由编译器按无符号位模式排序。精确名称优先，其次尝试分解 Flags，最后按原符号输出。</summary>
    [Jazor(Op.Import, RuntimeOp.EnumToString)]
    public static string EnumToString(object? value, object map)
    {
        int width = JsRuntime.GetInt32(map, "width");
        var names = JsRuntime.EnumNames(map);
        var values = JsRuntime.EnumValues(map);
        var original = BigInt.AsUintN(width, JsRuntime.ToBigInt(value));
        var bits = original;
        var result = "";
        for (int i = values.Length - 1; i >= 0; i--)
        {
            var mask = values[i];
            if (JsRuntime.StrictEquals(mask, original)) return names[i];
            if (JsRuntime.GetBoolean(map, "flags") && !JsRuntime.IsZero(mask) && JsRuntime.ContainsBits(bits, mask))
            {
                bits -= mask;
                var name = names[i];
                result = JsRuntime.StringLength(result) == 0 ? name : JsRuntime.Concat2(name, JsRuntime.Concat2(", ", result));
            }
        }
        if (JsRuntime.StringLength(result) != 0 && JsRuntime.IsZero(bits)) return result;
        return JsRuntime.ObjectText(JsRuntime.GetBoolean(map, "unsigned") ? original : BigInt.AsIntN(width, original));
    }
}
