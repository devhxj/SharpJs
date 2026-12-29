using SharpJs.BCL.Contracts;

namespace SharpJs.BCL;

/// <summary>System.Array 常用静态操作绑定。</summary>
[SharpJs.Web.ESModule("bcl/ArrayModule.js")]
internal static partial class ArrayModule
{
    [Jazor(Op.Import, "void System.Array::Copy(System.Array, System.Array, int32)",
        DifferentialCase = "language:audit/types/ArrayCopy.cs")]
    public static void Copy3(object? source, object? destination, int length)
        => Copy5(source, 0, destination, 0, length);

    [Jazor(Op.Import, "void System.Array::Sort(System.Array)",
        DifferentialCase = "language:arrays/ArraysSort.cs")]
    [Jazor(Op.Import, "generic<1> void System.Array::Sort(T[])",
        DifferentialCase = "language:arrays/ArraysSort.cs")]
    public static void Sort(object? array)
        => CollectionModule.SortCollection(array, null);
}
