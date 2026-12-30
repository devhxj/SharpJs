using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>列表展开先设置逻辑长度，再取得填充窗口。写窗口不会触发列表索引器的版本更新。</summary>
[Chunk("bcl/CollectionsMarshalModule.js")]
internal static class CollectionsMarshalModule
{
    private const string Case = "language:collections/ListRanges.cs";

    [Jazor(Op.Import, "generic<1> System.Span<T> System.Runtime.InteropServices.CollectionsMarshal::AsSpan(System.Collections.Generic.List<T>)",
        DifferentialCase = Case)]
    public static object? AsSpan(object? list) => SpanModule.SpanFromArray(list);

    /// <summary>JS 数组扩容留下空洞，托管读取必须得到有效元素。新增槽按闭合元素类型独立初始化。</summary>
    [Jazor(Op.Import, "generic<1> void System.Runtime.InteropServices.CollectionsMarshal::SetCount(System.Collections.Generic.List<T>, int32)",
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
