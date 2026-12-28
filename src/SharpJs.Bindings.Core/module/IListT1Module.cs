using SharpJs.Bindings;
using SharpJs.Runtime;

namespace SharpJs.Bindings.Core;

/// <summary>System.Collections.Generic.IList&lt;T&gt; 在原生载体上的实现。</summary>
/// <remarks>
/// 只读包装上的读取落到被包装的载体；索引赋值、插入和删除按载体拒绝：包装只读，数组定长。
/// 用户类型的实现由接收者的接口槽提供，不经过这里。
/// </remarks>
[SharpJs.Web.ESModule("clr/IListT1Module.js")]
internal static class IListT1Module
{
    [Jazor(Op.Import, "instance T System.Collections.Generic.IList<T>::get_Item(int32)",
        DifferentialCase = "Interfaces.ListOverArray")]
    public static object? GetItem(object? self, int index) => RuntimeModule.InterfaceListGetItem(self, index);

    [Jazor(Op.Import, "instance void System.Collections.Generic.IList<T>::set_Item(int32, T)",
        DifferentialCase = "Interfaces.ListOverArray")]
    public static void SetItem(object? self, int index, object? value)
        => RuntimeModule.InterfaceListSetItem(self, index, value);

    [Jazor(Op.Import, "instance int32 System.Collections.Generic.IList<T>::IndexOf(T)",
        PassEqualityType = "T", ReferenceArrayEquality = true,
        DifferentialCase = "Interfaces.ListOverArray")]
    public static int IndexOf(object? self, object? item, string tag) => RuntimeModule.InterfaceListIndexOf(self, item, tag);

    [Jazor(Op.Import, "instance void System.Collections.Generic.IList<T>::Insert(int32, T)",
        DifferentialCase = "Interfaces.ListSetOnArrayThrows")]
    public static void Insert(object? self, int index, object? item)
        => RuntimeModule.CarrierInsert(self, index, item);

    [Jazor(Op.Import, "instance void System.Collections.Generic.IList<T>::RemoveAt(int32)",
        DifferentialCase = "Interfaces.ListOverList")]
    public static void RemoveAt(object? self, int index) => RuntimeModule.CarrierRemoveAt(self, index);
}
