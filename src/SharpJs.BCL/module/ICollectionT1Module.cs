using SharpJs.BCL.Contracts;

namespace SharpJs.BCL;

/// <summary>System.Collections.Generic.ICollection&lt;T&gt; 在原生载体上的实现。</summary>
/// <remarks>
/// 用户类型的实现不经过这里：编译器把接口声明的调用先分派到接收者的接口槽，只有槽不存在时才回退到本模块，
/// 所以这里只需要区分原生载体。已登记的 List&lt;T&gt; 可变；T[] 定长；只读包装拒绝写入；Dictionary 与 HashSet
/// 按各自的存储计数。语义全部由 <see cref="CollectionModule"/> 的载体方法维护。
/// </remarks>
[SharpJs.Web.Chunk("bcl/ICollectionT1Module.js")]
internal static class ICollectionT1Module
{
    [Jazor(Op.Import, "instance int32 System.Collections.ICollection::get_Count()",
        DifferentialCase = "language:collections/BufferOrder.cs")]
    [Jazor(Op.Import, "instance int32 System.Collections.Generic.ICollection<T>::get_Count()",
        DifferentialCase = "Interfaces.CollectionOverList")]
    public static int Count(object? self) => CollectionModule.InterfaceCollectionCount(self);

    // T[] 的 ICollection<T>.IsReadOnly 为 true，但经 IList<T> 的索引赋值仍然合法。
    [Jazor(Op.Import, "instance bool System.Collections.Generic.ICollection<T>::get_IsReadOnly()",
        DifferentialCase = "Interfaces.CollectionOverArray")]
    public static bool IsReadOnly(object? self) => CollectionModule.InterfaceCollectionIsReadOnly(self);

    [Jazor(Op.Import, "instance void System.Collections.Generic.ICollection<T>::Add(T)", ComparisonType = "T", Compare = ComparisonUse.Key,
        DifferentialCase = "Interfaces.CollectionOverList")]
    public static void Add(object? self, object? item, string tag) => CollectionModule.InterfaceCollectionAdd(self, item, tag);

    [Jazor(Op.Import, "instance void System.Collections.Generic.ICollection<T>::Clear()",
        DifferentialCase = "Interfaces.CollectionOverList")]
    public static void Clear(object? self) => CollectionModule.InterfaceCollectionClear(self);

    [Jazor(Op.Import, "instance bool System.Collections.Generic.ICollection<T>::Contains(T)",
        ComparisonType = "T", Compare = ComparisonUse.ArrayKey,
        DifferentialCase = "Interfaces.CollectionContainsOverArray")]
    public static bool Contains(object? self, object? item, string tag) => CollectionModule.InterfaceCollectionContains(self, item, tag);

    [Jazor(Op.Import, "instance void System.Collections.Generic.ICollection<T>::CopyTo(T[], int32)",
        DifferentialCase = "Interfaces.CollectionOverList")]
    public static void CopyTo(object? self, object? array, int arrayIndex)
        => CollectionModule.InterfaceCollectionCopyTo(self, array, arrayIndex);

    [Jazor(Op.Import, "instance bool System.Collections.Generic.ICollection<T>::Remove(T)", ComparisonType = "T", Compare = ComparisonUse.Key,
        DifferentialCase = "Interfaces.CollectionOverList")]
    public static bool Remove(object? self, object? item, string tag) => CollectionModule.InterfaceCollectionRemove(self, item, tag);
}
