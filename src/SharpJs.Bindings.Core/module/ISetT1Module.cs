using SharpJs.Bindings;
using SharpJs.Runtime;

namespace SharpJs.Bindings.Core;

/// <summary>System.Collections.Generic.ISet&lt;T&gt; 在原生载体上的实现。</summary>
/// <remarks>
/// ISet&lt;T&gt; 重新声明了 Add、Remove 与 Contains，所以需要独立的键。语义与 HashSet&lt;T&gt; 共用
/// <see cref="RuntimeModule"/> 的载体方法；用户类型的实现由接收者的接口槽提供。
/// </remarks>
[SharpJs.Web.ESModule("clr/ISetT1Module.js")]
internal static class ISetT1Module
{
    [Jazor(Op.Import, "instance bool System.Collections.Generic.ISet<T>::Add(T)", PassKeyType = "T",
        DifferentialCase = "Interfaces.SetOverHashSet")]
    public static bool Add(object? self, object? item, string tag) => RuntimeModule.CarrierSetAdd(self, item, tag);

    [Jazor(Op.Import, "instance bool System.Collections.Generic.ISet<T>::Remove(T)", PassKeyType = "T",
        DifferentialCase = "Interfaces.SetOverHashSet")]
    public static bool Remove(object? self, object? item, string tag) => RuntimeModule.CarrierSetRemove(self, item, tag);

    [Jazor(Op.Import, "instance bool System.Collections.Generic.ISet<T>::Contains(T)", PassKeyType = "T",
        DifferentialCase = "Interfaces.SetOverHashSet")]
    public static bool Contains(object? self, object? item, string tag) => RuntimeModule.CarrierSetContains(self, item, tag);
}
