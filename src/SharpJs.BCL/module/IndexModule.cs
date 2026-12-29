using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>System.Index 绑定：用带 <c>$val</c>、<c>$fromEnd</c> 字段的对象表示从起点或终点计数的索引。</summary>
[Jazor(Op.Allowed, "System.Index")]
[SharpJs.Web.ESModule("bcl/IndexModule.js")]
internal static class IndexModule
{
    [Jazor(Op.Import, "System.Index System.Index::get_Start()",
        DefaultValueFor = "System.Index",
        DifferentialCase = "Ranges.IndexAndRangeProps")]
    public static object? Start() => Create(0, false);

    [Jazor(Op.Import, "System.Index System.Index::get_End()",
        DifferentialCase = "Ranges.IndexAndRangeProps")]
    public static object? End() => Create(0, true);

    [Jazor(Op.Import, "System.Index System.Index::op_Implicit(int32)",
        DifferentialCase = "Ranges.RangeWithVars")]
    public static object? FromStart(int value) => Create(value, false);

    [Jazor(Op.Import, "instance void System.Index::.ctor(int32, bool)",
        DifferentialCase = "Ranges.IndexNegativeThrows")]
    public static object? Create(int value, bool fromEnd)
    {
        if (value < 0) throw new ArgumentOutOfRangeException("value");
        var index = JsRuntime.NewObject();
        JsRuntime.Set(index, "$type", "System.Index");
        JsRuntime.SetInt32(index, "$val", value);
        JsRuntime.SetBoolean(index, "$fromEnd", fromEnd);
        return index;
    }

    [Jazor(Op.Import, "instance int32 System.Index::get_Value()",
        DifferentialCase = "Ranges.IndexAndRangeProps")]
    public static int Value(object? index)
    {
        var x = RuntimeModule.Deref(index);
        return JsRuntime.IsNullish(x) ? 0 : JsRuntime.GetInt32(x, "$val");
    }

    [Jazor(Op.Import, "instance bool System.Index::get_IsFromEnd()",
        DifferentialCase = "Ranges.IndexAndRangeProps")]
    public static bool IsFromEnd(object? index)
    {
        var x = RuntimeModule.Deref(index);
        return JsRuntime.IsNotNullish(x) && JsRuntime.GetBoolean(x, "$fromEnd");
    }

    [Jazor(Op.Import, "instance int32 System.Index::GetOffset(int32)",
        DifferentialCase = "Ranges.RangeWithVars")]
    public static int GetOffset(object? index, int length)
    {
        var x = RuntimeModule.Deref(index);
        var value = Value(x);
        return IsFromEnd(x) ? length - value : value;
    }
}
