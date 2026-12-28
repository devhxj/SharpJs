using SharpJs.Bindings;
using SharpJs.Runtime;

namespace SharpJs.Bindings.Core;

/// <summary>System.Index 绑定：用带 <c>$val</c>、<c>$fromEnd</c> 字段的对象表示从起点或终点计数的索引。</summary>
[Jazor(Op.Allowed, "System.Index")]
[SharpJs.Web.ESModule("clr/IndexModule.js")]
internal static class IndexModule
{
    [Jazor(Op.Import, "System.Index System.Index::get_Start()",
        DefaultValueFor = "System.Index",
        DifferentialCase = "Ranges.IndexAndRangeProps")]
    public static object? Start() => RuntimeModule.DefaultIndex();

    [Jazor(Op.Import, "System.Index System.Index::get_End()",
        DifferentialCase = "Ranges.IndexAndRangeProps")]
    public static object? End() => RuntimeModule.EndIndex();

    [Jazor(Op.Import, "System.Index System.Index::op_Implicit(int32)",
        DifferentialCase = "Ranges.RangeWithVars")]
    public static object? FromStart(int value) => RuntimeModule.IndexFromStart(value);

    [Jazor(Op.Import, "instance void System.Index::.ctor(int32, bool)",
        DifferentialCase = "Ranges.IndexNegativeThrows")]
    public static object? Create(int value, bool fromEnd) => RuntimeModule.CreateIndex(value, fromEnd);

    [Jazor(Op.Import, "instance int32 System.Index::get_Value()",
        DifferentialCase = "Ranges.IndexAndRangeProps")]
    public static int Value(object? index) => RuntimeModule.GetIndexValue(index);

    [Jazor(Op.Import, "instance bool System.Index::get_IsFromEnd()",
        DifferentialCase = "Ranges.IndexAndRangeProps")]
    public static bool IsFromEnd(object? index) => RuntimeModule.IsIndexFromEnd(index);

    [Jazor(Op.Import, "instance int32 System.Index::GetOffset(int32)",
        DifferentialCase = "Ranges.RangeWithVars")]
    public static int GetOffset(object? index, int length) => RuntimeModule.GetIndexOffset(index, length);
}
