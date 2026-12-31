using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>Index 用一个有符号整数存储。从末尾计数时逐位取反，保留 0 与 ^0 的区别。</summary>
/// <remarks>原始位模式同时是 Index 的散列值。比较器和键集合可直接复用标量路径，装箱仍保留类型身份。</remarks>
[Jazor(Op.Allowed, "System.Index")]
[SharpJs.Web.Chunk("bcl/IndexModule.js")]
internal static class IndexModule
{
    [Jazor(Op.Import, "System.Index System.Index::get_Start()",
        DefaultValueFor = "System.Index",
        DifferentialCase = "Ranges.IndexAndRangeProps")]
    public static object? Start() => Create(0, false);

    [Jazor(Op.Import, "System.Index System.Index::get_End()",
        DifferentialCase = "Ranges.IndexAndRangeProps")]
    public static object? End() => Create(0, true);

    [Jazor(Op.Import, RuntimeOp.IndexFromStart, "System.Index System.Index::op_Implicit(int32)",
        DifferentialCase = "Ranges.RangeWithVars")]
    public static object? FromStart(int value) => Create(value, false);

    [Jazor(Op.Import, RuntimeOp.IndexCreate, "instance void System.Index::.ctor(int32, bool)",
        DifferentialCase = "Ranges.IndexNegativeThrows")]
    public static object? Create(int value, bool fromEnd)
    {
        if (value < 0) throw new ArgumentOutOfRangeException("value");
        return JsRuntime.ToI32Object(fromEnd ? ~value : value);
    }

    [Jazor(Op.Import, "instance int32 System.Index::get_Value()",
        DifferentialCase = "Ranges.IndexAndRangeProps")]
    public static int Value(object? index)
    {
        int raw = Encoded(index);
        return raw < 0 ? ~raw : raw;
    }

    [Jazor(Op.Import, "instance bool System.Index::get_IsFromEnd()",
        DifferentialCase = "Ranges.IndexAndRangeProps")]
    public static bool IsFromEnd(object? index)
        => Encoded(index) < 0;

    [Jazor(Op.Import, RuntimeOp.IndexOffset, "instance int32 System.Index::GetOffset(int32)",
        DifferentialCase = "Ranges.RangeWithVars")]
    public static int GetOffset(object? index, int length)
    {
        int raw = Encoded(index);
        return raw < 0 ? length - ~raw : raw;
    }

    private const string ValueCase = "language:bcl/IndexRangeValues.cs";

    [Jazor(Op.Import, "instance int32 System.Index::GetHashCode()", DifferentialCase = ValueCase)]
    public static int Encoded(object? index) => JsRuntime.IntegerValue(RuntimeModule.Deref(index));

    [Jazor(Op.Import, "instance bool System.Index::Equals(System.Index)", DifferentialCase = ValueCase)]
    public static bool Equal(object? left, object? right) => RuntimeModule.ScalarEquals(left, right);

    [Jazor(Op.Import, "instance bool System.Index::Equals(object)", DifferentialCase = ValueCase)]
    public static bool EqualObject(object? left, object? right) => RuntimeModule.ScalarEqualsObject(left, right, "System.Index");

    [Jazor(Op.Import, "instance string System.Index::ToString()", DifferentialCase = ValueCase)]
    public static string Format(object? index)
    {
        int raw = Encoded(index);
        return raw < 0 ? JsRuntime.Concat2("^", JsRuntime.NumberString(~raw)) : JsRuntime.NumberString(raw);
    }
}
