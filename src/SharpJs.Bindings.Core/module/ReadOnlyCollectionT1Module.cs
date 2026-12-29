using SharpJs.Bindings;
using SharpJs.Runtime;

namespace SharpJs.Bindings.Core;

/// <summary>System.Collections.ObjectModel.ReadOnlyCollection&lt;T&gt; 的只读包装载体。</summary>
/// <remarks>
/// 包装在运行时登记身份，<c>$items</c> 保存被包装的 IList&lt;T&gt; 载体，因此保持对源列表的实时观察。
/// 只支持 T[] 与 List&lt;T&gt; 两种原生载体：用户实现的 IList&lt;T&gt; 没有可转发的载体读取路径，构造时即拒绝。
/// 通过接口访问时由接口模块处理，本模块只声明包装类型自身的成员。
/// </remarks>
[Jazor(Op.Allowed, "System.Collections.ObjectModel.ReadOnlyCollection<T>")]
[SharpJs.Web.ESModule("clr/ReadOnlyCollectionT1Module.js")]
internal static class ReadOnlyCollectionT1Module
{
    [Jazor(Op.Import, "instance void System.Collections.ObjectModel.ReadOnlyCollection<T>::.ctor(System.Collections.Generic.IList<T>)",
        Note = "Live read-only view over a T[] or List<T> carrier.",
        PassSequenceType = true, DifferentialCase = "Interfaces.CollectionOverReadOnlyCollection")]
    public static object? Create(object? list, string types, object? box)
    {
        if (list is null) throw new ArgumentNullException("list");
        if (!RuntimeModule.IsListCarrier(list) && !RuntimeModule.IsArrayCarrier(list))
            throw new NotSupportedException("ReadOnlyCollection<T> requires a T[] or List<T> carrier.");
        return RuntimeModule.CreateCollectionView(list, types, box);
    }

    [Jazor(Op.Import, "instance int32 System.Collections.ObjectModel.ReadOnlyCollection<T>::get_Count()",
        DifferentialCase = "Interfaces.ReadOnlyCollectionMembers")]
    public static int Count(object? self) => RuntimeModule.InterfaceCollectionCount(self);

    [Jazor(Op.Import, "instance T System.Collections.ObjectModel.ReadOnlyCollection<T>::get_Item(int32)",
        DifferentialCase = "Interfaces.ReadOnlyCollectionMembers")]
    public static object? GetItem(object? self, int index) => RuntimeModule.InterfaceListGetItem(self, index);

    [Jazor(Op.Import, "instance bool System.Collections.ObjectModel.ReadOnlyCollection<T>::Contains(T)",
        PassEqualityType = "T", ReferenceArrayEquality = true,
        DifferentialCase = "Interfaces.ReadOnlyCollectionMembers")]
    public static bool Contains(object? self, object? item, string tag) => RuntimeModule.InterfaceCollectionContains(self, item, tag);

    [Jazor(Op.Import, "instance void System.Collections.ObjectModel.ReadOnlyCollection<T>::CopyTo(T[], int32)",
        DifferentialCase = "Interfaces.ReadOnlyCollectionMembers")]
    public static void CopyTo(object? self, object? array, int arrayIndex)
        => RuntimeModule.InterfaceCollectionCopyTo(self, array, arrayIndex);
}
