using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>WeakRef 的目标不可写，且不能为 null。所有弱引用别名共享这个可替换的槽。</summary>
internal sealed class WeakReferenceStorage : IShapeObject
{
    public WeakRef? Reference { get; set; }
}

/// <summary>普通短弱引用。回收由 JS 宿主决定，读取只解引用一次，失效的 undefined 映射为 null。</summary>
[Jazor(Op.Allowed, "System.WeakReference")]
[Jazor(Op.Allowed, "System.WeakReference<T>")]
[Chunk("bcl/WeakReferenceModule.js")]
internal static class WeakReferenceModule
{
    private const string Case = "language:audit/storage/WeakTargets.cs";

    [Jazor(Op.Import, "instance void System.WeakReference::.ctor(object)",
        FactoryType = typeof(WeakReference), DifferentialCase = Case)]
    public static WeakReferenceStorage Create(object? target, string types)
    {
        var storage = new WeakReferenceStorage();
        SetTarget(storage, target);
        MetadataModule.TagResult(storage, types);
        return storage;
    }

    [Jazor(Op.Import, "instance void System.WeakReference<T>::.ctor(T)",
        FactoryType = typeof(WeakReference<>), DifferentialCase = Case)]
    public static WeakReferenceStorage CreateTyped(object? target, string types, string element) => Create(target, types);

    // 与 WeakMap 一样，弱引用的目标是装箱对象本身。宿主 object 形参会投影出箱内的基元。
    [Snippet("new WeakRef(__arg1)")]
    private static extern WeakRef Capture(object target);

    [Jazor(Op.Import, "instance void System.WeakReference::set_Target(object)", DifferentialCase = Case)]
    [Jazor(Op.Import, "instance void System.WeakReference<T>::SetTarget(T)", DifferentialCase = Case)]
    public static void SetTarget(WeakReferenceStorage storage, object? target)
    {
        if (storage == null) throw new NullReferenceException();
        if (target != null && !MetadataModule.HasIdentity(target))
            throw new NotSupportedException("Weak targets require object identity.");
        storage.Reference = target == null ? null : Capture(target);
    }

    [Jazor(Op.Import, "instance object System.WeakReference::get_Target()", DifferentialCase = Case)]
    public static object? Target(WeakReferenceStorage storage)
    {
        if (storage == null) throw new NullReferenceException();
        var target = storage.Reference?.Deref();
        return JsRuntime.IsNullish(target) ? null : target;
    }

    [Jazor(Op.Import, "instance bool System.WeakReference::get_IsAlive()", DifferentialCase = Case)]
    public static bool IsAlive(WeakReferenceStorage storage) => Target(storage) != null;

    [Jazor(Op.Import, "instance bool System.WeakReference<T>::TryGetTarget(T&)", DifferentialCase = Case)]
    public static bool TryGetTarget(WeakReferenceStorage storage, out object? target)
    {
        target = Target(storage);
        return target != null;
    }
}
