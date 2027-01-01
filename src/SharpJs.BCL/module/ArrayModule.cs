using SharpJs.BCL.Contracts;

namespace SharpJs.BCL;

/// <summary>System.Array 常用静态操作绑定。</summary>
[SharpJs.Web.Chunk("bcl/ArrayModule.js")]
internal static partial class ArrayModule
{
    [Jazor(Op.Import, "void System.Array::Clear(System.Array)", DifferentialCase = "LibraryBuffers.ClearAll")]
    public static void ClearAll(object? array)
    {
        if (array is null) throw new ArgumentNullException("array");
        Clear(array, 0, JsRuntime.Length(array));
    }

    /// <summary>按实际数组布局写入默认值。对结构体复用写回规则，已取出的元素地址仍然有效。</summary>
    [Jazor(Op.Import, "void System.Array::Clear(System.Array, int32, int32)", DifferentialCase = "LibraryBuffers.ClearRange")]
    public static void Clear(object? array, int index, int length)
    {
        if (array is null) throw new ArgumentNullException("array");
        if (index < 0 || length < 0 || index > JsRuntime.Length(array) - length) throw new IndexOutOfRangeException();
        if (length == 0) return;
        var layout = MetadataModule.Read(array);
        if (JsRuntime.IsNotNullish(layout.ElementFactory))
        {
            var value = JsRuntime.Invoke1(layout.ElementFactory, null);
            for (int i = index; i < index + length; i++) WriteElement(array, i, true, value);
            return;
        }
        // 引用数组、可空值数组均以 null 表示初值。bool[] 用普通 JS 数组存布尔值。
        // fill 直接接收 JS 基元。经 object 参数隐式装箱会把 false 变成真值对象。
        if (JsRuntime.IsTypedArray(array))
        {
            // BigInt 视图拒绝 Number，普通数值视图也拒绝 BigInt。已验证范围非空，
            // 直接检查元素的原生表示，避免跨 Realm 的构造器身份差异和可替换的类型标签。
            object zero = JsRuntime.Equal(JsRuntime.TypeOf(JsRuntime.GetIndex(array, index)), "bigint")
                ? SharpJs.Web.BigInt.Zero : JsRuntime.RawNumber(0);
            FillRange(array, zero, index, index + length);
        }
        else if (!layout.NullableElement && JsRuntime.StrictEquals(layout.ElementBox, "System.Boolean"))
            FillRange(array, JsRuntime.LiftBool(false), index, index + length);
        else FillRange(array, null, index, index + length);
    }

    [SharpJs.Web.Snippet("(__arg1).fill(__arg2, __arg3, __arg4)")]
    private static extern void FillRange(object array, object? value, int start, int end);

    [Jazor(Op.Import, "void System.Array::Copy(System.Array, System.Array, int32)",
        DifferentialCase = "language:audit/types/ArrayCopy.cs")]
    public static void Copy3(object? source, object? destination, int length)
        => Copy5(source, 0, destination, 0, length);

    [Jazor(Op.Import, "void System.Array::Sort(System.Array)", DifferentialCase = "language:arrays/ArraysSort.cs")]
    public static void SortArray(object? array)
    {
        if (array == null) throw new ArgumentNullException("array");
        if (Rank(array) != 1) throw new RankException(FrameworkResources.Arg_RankMultiDimNotSupported);
        var box = MetadataModule.Read(array).ElementBox;
        Sort(array, box == null ? null : RuntimeModule.BoxType(box), null);
    }
}
