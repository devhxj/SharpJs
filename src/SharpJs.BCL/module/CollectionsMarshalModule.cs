using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>列表展开先设置逻辑长度，再取得填充窗口。写窗口不会触发列表索引器的版本更新。</summary>
[Chunk("bcl/CollectionsMarshalModule.js")]
internal static class CollectionsMarshalModule
{
    private const string Case = "language:collections/ListRanges.cs";

    /// <summary>返回真实值槽，不以临时副本替代。与 .NET 一样，持有引用期间不得增删其他键。</summary>
    [Jazor(Op.Import, "generic<2> V& System.Runtime.InteropServices.CollectionsMarshal::GetValueRefOrAddDefault(System.Collections.Generic.Dictionary<K, V>, K, bool&)",
        Context = ImportContext.ResultDefault, ComparisonType = "K", Compare = ComparisonUse.Key, DifferentialCase = "KeyOperations.RefSlot")]
    public static object? GetOrAdd(object? map, object? key, out bool exists, object? initial, int copy, string tag)
    {
        int index = DictionaryT2Module.DictionarySlot(map, key, tag, true, false);
        var values = JsRuntime.Get(map, "$values");
        exists = index >= 0;
        if (index < 0)
        {
            index = ~index;
            JsRuntime.SetIndex(values, index, initial);
        }
        return ArrayModule.ElementRef(values, index, copy != 0, false);
    }

    [Jazor(Op.Import, "generic<2> V& System.Runtime.InteropServices.CollectionsMarshal::GetValueRefOrNullRef(System.Collections.Generic.Dictionary<K, V>, K)",
        Context = ImportContext.ResultDefault, ComparisonType = "K", Compare = ComparisonUse.Key, DifferentialCase = "KeyOperations.RefSlot")]
    public static object? GetOrNull(object? map, object? key, object? initial, int copy, string tag)
    {
        int index = DictionaryT2Module.DictionarySlot(map, key, tag, false, false);
        return index < 0 ? null : ArrayModule.ElementRef(JsRuntime.Get(map, "$values"), index, copy != 0, false);
    }

    [Jazor(Op.Import, RuntimeOp.ListAsSpan, "generic<1> System.Span<T> System.Runtime.InteropServices.CollectionsMarshal::AsSpan(System.Collections.Generic.List<T>)",
        DifferentialCase = Case)]
    public static object? AsSpan(object? list) => SpanModule.SpanFromArray(list);

    /// <summary>JS 数组扩容留下空洞，托管读取必须得到有效元素。新增槽按闭合元素类型独立初始化。</summary>
    [Jazor(Op.Import, RuntimeOp.ListSetCount, "generic<1> void System.Runtime.InteropServices.CollectionsMarshal::SetCount(System.Collections.Generic.List<T>, int32)",
        Context = ImportContext.ElementDefault, DifferentialCase = Case)]
    public static void SetCount(object? list, int count, object? initial)
    {
        if (JsRuntime.IsNullish(list)) throw new ArgumentNullException("list");
        if (count < 0) throw new ArgumentOutOfRangeException("count");
        int previous = JsRuntime.Length(list);
        CollectionModule.InvalidateCursors(list);
        JsRuntime.SetLength(list, count);
        for (int index = previous; index < count; index++)
            JsRuntime.SetIndex(list, index, RuntimeModule.ValueArgument(initial));
    }
}
