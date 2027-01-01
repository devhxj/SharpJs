using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>SearchValues&lt;char&gt; 在构造时保存 UTF-16 码元集合。孤立代理项也可单独命中。</summary>
/// <remarks>搜索时读取传入视图的当前内容，按相对索引返回位置。JS 的字符串迭代会合并代理项，不能用于此处。</remarks>
[Jazor(Op.Allowed, "System.Buffers.SearchValues<T>")]
[Chunk("bcl/SearchValuesModule.js")]
internal static class SearchValuesModule
{
    private const string Case = "TextWindows.Search";

    [Jazor(Op.Import, "System.Buffers.SearchValues<char> System.Buffers.SearchValues::Create(System.ReadOnlySpan<char>)",
        DifferentialCase = Case)]
    public static Set<int> Create(object? span)
    {
        var values = new Set<int>();
        var text = SpanModule.SpanToString(span);
        int length = JsRuntime.StringLength(text);
        for (int i = 0; i < length; i++) values.Add(JsRuntime.CharCodeAt(text, i));
        return values;
    }

    [Jazor(Op.Import, "instance bool System.Buffers.SearchValues<char>::Contains(char)", DifferentialCase = Case)]
    public static bool Contains(Set<int> values, char item) =>
        values is null ? throw new NullReferenceException() : values.Has(item);

    [Jazor(Op.Import, "generic<1> bool System.MemoryExtensions::ContainsAny(System.ReadOnlySpan<char>, System.Buffers.SearchValues<char>)",
        DifferentialCase = Case)]
    public static bool ContainsAny(object? span, Set<int> values) => IndexOfAny(span, values) >= 0;

    [Jazor(Op.Import, "generic<1> bool System.MemoryExtensions::ContainsAnyExcept(System.ReadOnlySpan<char>, System.Buffers.SearchValues<char>)",
        DifferentialCase = Case)]
    public static bool ContainsAnyExcept(object? span, Set<int> values) => IndexOfAnyExcept(span, values) >= 0;

    [Jazor(Op.Import, "generic<1> int32 System.MemoryExtensions::IndexOfAny(System.ReadOnlySpan<char>, System.Buffers.SearchValues<char>)",
        DifferentialCase = Case)]
    public static int IndexOfAny(object? span, Set<int> values) => Find(span, values, false, false);

    [Jazor(Op.Import, "generic<1> int32 System.MemoryExtensions::IndexOfAnyExcept(System.ReadOnlySpan<char>, System.Buffers.SearchValues<char>)",
        DifferentialCase = Case)]
    public static int IndexOfAnyExcept(object? span, Set<int> values) => Find(span, values, true, false);

    [Jazor(Op.Import, "generic<1> int32 System.MemoryExtensions::LastIndexOfAny(System.ReadOnlySpan<char>, System.Buffers.SearchValues<char>)",
        DifferentialCase = Case)]
    public static int LastIndexOfAny(object? span, Set<int> values) => Find(span, values, false, true);

    private static int Find(object? span, Set<int> values, bool except, bool reverse)
    {
        if (values is null) throw new ArgumentNullException("values");
        var window = RuntimeModule.Deref(span);
        int length = SpanModule.GetSpanLength(window);
        if (length == 0) return -1;
        var array = JsRuntime.Get(window, "$arr");
        int start = JsRuntime.GetInt32(window, "$start");
        bool text = JsRuntime.GetBoolean(window, "$str");
        for (int i = 0; i < length; i++)
        {
            int index = reverse ? length - i - 1 : i;
            int unit = JsRuntime.IntegerValue(ArrayModule.ReadElement(array, start + index, text));
            if (values.Has(unit) != except) return index;
        }
        return -1;
    }
}
