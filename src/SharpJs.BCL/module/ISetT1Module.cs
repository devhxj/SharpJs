using SharpJs.BCL.Contracts;

namespace SharpJs.BCL;

/// <summary>System.Collections.Generic.ISet&lt;T&gt; 在原生载体上的实现。</summary>
/// <remarks>
/// ISet&lt;T&gt; 重新声明了 Add、Remove 与 Contains，所以需要独立的键。语义与 HashSet&lt;T&gt; 共用
/// <see cref="KeyCollectionModule"/> 的载体方法；用户类型的实现由接收者的接口槽提供。
/// </remarks>
[SharpJs.Web.Chunk("bcl/ISetT1Module.js")]
internal static class ISetT1Module
{
    [Jazor(Op.Import, "instance bool System.Collections.Generic.ISet<T>::Add(T)", ComparisonType = "T", Compare = ComparisonUse.Key,
        DifferentialCase = "Interfaces.SetOverHashSet")]
    public static bool Add(object? self, object? item, string tag) => CollectionModule.CarrierSetAdd(self, item, tag);

    [Jazor(Op.Import, "instance bool System.Collections.Generic.ISet<T>::Remove(T)", ComparisonType = "T", Compare = ComparisonUse.Key,
        DifferentialCase = "Interfaces.SetOverHashSet")]
    public static bool Remove(object? self, object? item, string tag) => CollectionModule.CarrierSetRemove(self, item, tag);

    [Jazor(Op.Import, "instance bool System.Collections.Generic.IReadOnlySet<T>::Contains(T)", ComparisonType = "T", Compare = ComparisonUse.Key,
        DifferentialCase = "KeyOperations.Filter")]
    [Jazor(Op.Import, "instance bool System.Collections.Generic.ISet<T>::Contains(T)", ComparisonType = "T", Compare = ComparisonUse.Key,
        DifferentialCase = "Interfaces.SetOverHashSet")]
    public static bool Contains(object? self, object? item, string tag) => CollectionModule.CarrierSetContains(self, item, tag);
}
