using SharpJs.Bindings;
using SharpJs.Runtime;

namespace SharpJs.Bindings.Core;

/// <summary>System.Array 常用静态操作绑定。</summary>
[SharpJs.Web.ESModule("clr/ArrayModule.js")]
internal static class ArrayModule
{
    [Jazor(Op.Import, "generic<1> T[] System.Array::Empty()",
        PassSequenceType = true, DifferentialCase = "language:arrays/SequenceArrays.cs")]
    public static object Empty(string type, object factory) => RuntimeModule.EmptyVector(type, factory);

    [Jazor(Op.Import, "void System.Array::Copy(System.Array, System.Array, int32)",
        DifferentialCase = "language:audit/types/ArrayCopy.cs")]
    public static void Copy3(object? source, object? destination, int length)
        => RuntimeModule.CopyArrayRange(source, 0, destination, 0, length);

    [Jazor(Op.Import, "void System.Array::Copy(System.Array, int32, System.Array, int32, int32)",
        DifferentialCase = "language:m13-types/M13ArrayOverlap.cs")]
    public static void Copy5(object? source, int sourceIndex, object? destination, int destinationIndex, int length)
        => RuntimeModule.CopyArrayRange(source, sourceIndex, destination, destinationIndex, length);

    [Jazor(Op.Import, "void System.Array::Sort(System.Array)",
        DifferentialCase = "language:arrays/ArraysSort.cs")]
    [Jazor(Op.Import, "generic<1> void System.Array::Sort(T[])",
        DifferentialCase = "language:arrays/ArraysSort.cs")]
    public static void Sort(object? array)
        => RuntimeModule.SortCollection(array, null);
}
