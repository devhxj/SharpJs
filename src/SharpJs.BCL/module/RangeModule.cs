using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>System.Range 绑定：用带 <c>$start</c>、<c>$end</c> 字段的对象表示由两个 System.Index 界定的区间。</summary>
/// <remarks>
/// C# 的 <c>default(Range)</c> 与 <c>new Range()</c> 都编译为 <c>initobj System.Range</c>：值类型的隐式无参构造没有
/// MethodDef。这里用它的规范签名声明一条普通成员映射，并登记为该类型的默认值工厂，验证层据此把
/// <c>initobj</c> 与隐式 <c>.ctor()</c> 路由到这里。<c>default(Range)</c> 是 0..0，不等于 <c>Range.All</c>。
/// </remarks>
[Jazor(Op.Allowed, "System.Range")]
[SharpJs.Web.ESModule("bcl/RangeModule.js")]
internal static class RangeModule
{
    internal static object? RangeWindow(object? source, object? range, bool text)
    {
        var first = Start(range);
        var last = End(range);
        if (JsRuntime.IsNullish(source))
        {
            if (!SpanModule.IsStartIndex(first) || !SpanModule.IsStartIndex(last)) throw new ArgumentNullException(text ? "text" : "array");
            return SpanModule.CreateEmptySpan();
        }
        int size = JsRuntime.Length(source);
        int start = IndexModule.GetOffset(first, size);
        int end = IndexModule.GetOffset(last, size);
        if (start < 0 || end < start || end > size) throw new ArgumentOutOfRangeException("length");
        return SpanModule.MakeSpan(source, start, end - start, text);
    }

    [Jazor(Op.Import, "instance void System.Range::.ctor()",
        DefaultValueFor = "System.Range",
        DifferentialCase = "Ranges.RangeDefault")]
    public static object? Default() => Create(IndexModule.Start(), IndexModule.Start());

    [Jazor(Op.Import, "System.Range System.Range::get_All()",
        DifferentialCase = "Ranges.IndexAndRangeProps")]
    public static object? All() => Create(IndexModule.Start(), IndexModule.End());

    [Jazor(Op.Import, "instance void System.Range::.ctor(System.Index, System.Index)",
        DifferentialCase = "Ranges.RangeWithVars")]
    public static object? Create(object? start, object? end)
    {
        var range = JsRuntime.NewObject();
        JsRuntime.Set(range, "$type", "System.Range");
        JsRuntime.Set(range, "$start", start);
        JsRuntime.Set(range, "$end", end);
        return range;
    }

    [Jazor(Op.Import, "instance System.Index System.Range::get_Start()",
        DifferentialCase = "Ranges.RangeWithVars")]
    public static object? Start(object? range)
    {
        var r = RuntimeModule.Deref(range);
        return JsRuntime.IsNullish(r) ? IndexModule.Start() : JsRuntime.Get(r, "$start");
    }

    [Jazor(Op.Import, "instance System.Index System.Range::get_End()",
        DifferentialCase = "Ranges.RangeWithVars")]
    public static object? End(object? range)
    {
        var r = RuntimeModule.Deref(range);
        return JsRuntime.IsNullish(r) ? IndexModule.Start() : JsRuntime.Get(r, "$end");
    }
}
