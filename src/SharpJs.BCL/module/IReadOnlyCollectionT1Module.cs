using SharpJs.BCL.Contracts;

namespace SharpJs.BCL;

/// <summary>System.Collections.Generic.IReadOnlyCollection&lt;T&gt; 与 IReadOnlyList&lt;T&gt; 的只读成员。</summary>
/// <remarks>
/// 只读接口没有写入，所有载体都复用可变接口的读取路径。语义全部由 <see cref="CollectionModule"/> 的载体方法维护。
/// </remarks>
[SharpJs.Web.ESModule("bcl/IReadOnlyCollectionT1Module.js")]
internal static class IReadOnlyCollectionT1Module
{
    [Jazor(Op.Import, "instance int32 System.Collections.Generic.IReadOnlyCollection<T>::get_Count()",
        DifferentialCase = "Interfaces.ReadOnlyListOverArray")]
    public static int Count(object? self) => CollectionModule.InterfaceCollectionCount(self);

    [Jazor(Op.Import, "instance T System.Collections.Generic.IReadOnlyList<T>::get_Item(int32)",
        DifferentialCase = "Interfaces.ReadOnlyListOverList")]
    public static object? GetItem(object? self, int index) => CollectionModule.InterfaceListGetItem(self, index);
}
