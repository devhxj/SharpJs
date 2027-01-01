using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>System.Collections.ObjectModel.ReadOnlyCollection&lt;T&gt; 的只读包装载体。</summary>
/// <remarks>
/// 包装在运行时登记身份，私有弱表保存被包装的 IList&lt;T&gt; 载体，因此保持对源列表的实时观察。
/// 只支持 T[] 与 List&lt;T&gt; 两种原生载体：用户实现的 IList&lt;T&gt; 没有可转发的载体读取路径，构造时即拒绝。
/// 通过接口访问时由接口模块处理，本模块只声明包装类型自身的成员。
/// </remarks>
[Jazor(Op.Allowed, "System.Collections.ObjectModel.ReadOnlyCollection<T>")]
[SharpJs.Web.Chunk("bcl/ReadOnlyCollectionT1Module.js")]
internal static class ReadOnlyCollectionT1Module
{
    private static Map<string, object>? _empty;

    /// <summary>每个闭合 T 共享一个不可变的空视图，独立于用户传入的空列表。</summary>
    [Jazor(Op.Import, "System.Collections.ObjectModel.ReadOnlyCollection<T> System.Collections.ObjectModel.ReadOnlyCollection<T>::get_Empty()",
        Context = ImportContext.Sequence, DifferentialCase = "KeyOperations.Empty")]
    public static object Empty(string types, object? box)
    {
        var table = _empty ??= new Map<string, object>();
        if (table.Get(types) is { } value) return value;
        var view = CollectionModule.CreateCollectionView(JsRuntime.NewArray(), types, box)!;
        table.Set(types, view);
        return view;
    }

    [Jazor(Op.Import, "instance void System.Collections.ObjectModel.ReadOnlyCollection<T>::.ctor(System.Collections.Generic.IList<T>)",
        Note = "Live read-only view over a T[] or List<T> carrier.",
        Context = ImportContext.SequenceConstructor, DifferentialCase = "Interfaces.CollectionOverReadOnlyCollection")]
    public static object? Create(object? list, string types, object? box, object? instance)
    {
        if (list is null) throw new ArgumentNullException("list");
        if (!CollectionModule.IsListCarrier(list) && !CollectionModule.IsArrayCarrier(list))
            throw new NotSupportedException("ReadOnlyCollection<T> requires a T[] or List<T> carrier.");
        return CollectionModule.CreateCollectionView(list, types, box, instance);
    }

    [Jazor(Op.Import, "instance System.Collections.Generic.IList<T> System.Collections.ObjectModel.ReadOnlyCollection<T>::get_Items()",
        DifferentialCase = "DerivedViews.List")]
    public static object? Items(object self) => CollectionModule.ViewSource(self);

    [Jazor(Op.Import, "instance int32 System.Collections.ObjectModel.ReadOnlyCollection<T>::get_Count()",
        DifferentialCase = "Interfaces.ReadOnlyCollectionMembers")]
    public static int Count(object? self) => CollectionModule.InterfaceCollectionCount(self);

    [Jazor(Op.Import, "instance T System.Collections.ObjectModel.ReadOnlyCollection<T>::get_Item(int32)",
        DifferentialCase = "Interfaces.ReadOnlyCollectionMembers")]
    public static object? GetItem(object? self, int index) => CollectionModule.InterfaceListGetItem(self, index);

    [Jazor(Op.Import, "instance bool System.Collections.ObjectModel.ReadOnlyCollection<T>::Contains(T)",
        ComparisonType = "T", Compare = ComparisonUse.ArrayEquality,
        DifferentialCase = "Interfaces.ReadOnlyCollectionMembers")]
    public static bool Contains(object? self, object? item, string tag) => CollectionModule.InterfaceCollectionContains(self, item, tag);

    [Jazor(Op.Import, "instance void System.Collections.ObjectModel.ReadOnlyCollection<T>::CopyTo(T[], int32)",
        DifferentialCase = "Interfaces.ReadOnlyCollectionMembers")]
    public static void CopyTo(object? self, object? array, int arrayIndex)
        => CollectionModule.InterfaceCollectionCopyTo(self, array, arrayIndex);
}
