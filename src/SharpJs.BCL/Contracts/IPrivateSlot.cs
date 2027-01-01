namespace SharpJs.BCL.Contracts;

/// <summary>自举内部的身份槽。每次分配都建立一个独立的 ES2022 私有名。</summary>
/// <remarks>仅限内建映像的无状态密封类型。槽保留在当前环境中，不作为托管对象参与分派或跨线程复制。
/// 分配点只给新建并且由编译器控制的对象附加一次数据。外部对象和可删除的弱表项使用 WeakMap。</remarks>
internal interface IPrivateSlot
{
    internal const string Key = "$key";
}
