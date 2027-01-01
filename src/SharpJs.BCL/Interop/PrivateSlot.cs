using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>新分配对象上的单次写入槽。读取时原型、Proxy 和同名属性都不能冒用对象身份。</summary>
/// <remarks>仅在已知为对象时检查私有名。JS 对基元执行私有名 in 检查会抛出 TypeError。
/// Attach 要求该槽尚未设置。重复附加意味着分配协议有误，应由引擎直接报告。</remarks>
internal sealed class PrivateSlot : IPrivateSlot
{
    [Snippet("__arg1." + IPrivateSlot.Key + ".get(__arg2)")]
    internal static extern T? Read<T>(PrivateSlot slot, object owner) where T : class;

    [Snippet("new __arg1." + IPrivateSlot.Key + "(__arg2, __arg3)")]
    internal static extern void Attach(PrivateSlot slot, object owner, object data);
}
