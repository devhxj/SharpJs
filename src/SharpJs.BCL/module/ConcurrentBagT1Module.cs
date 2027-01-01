using SharpJs.BCL.Contracts;

namespace SharpJs.BCL;

/// <summary>同一 JS 堆中的 ConcurrentBag 只拥有一条本地队列，枚举器在取得时拍下快照。</summary>
[Jazor(Op.Allowed, "System.Collections.Concurrent.ConcurrentBag<T>", Carrier = ValueCarrier.Iterable)]
[SharpJs.Web.Chunk("bcl/ConcurrentBagT1Module.js")]
internal static class ConcurrentBagT1Module
{
    private const string Assembly = "System.Collections.Concurrent", Case = "ConcurrentKeys.Bag";

    [Jazor(Op.Import, "instance void System.Collections.Concurrent.ConcurrentBag<T>::.ctor()",
        TargetAssembly = Assembly, Context = ImportContext.Sequence, DifferentialCase = Case)]
    public static object Create(string types, object? box) =>
        CollectionModule.Concurrent(CollectionModule.CreateBuffer(true, types, box));

    [Jazor(Op.Import, "instance void System.Collections.Concurrent.ConcurrentBag<T>::Add(T)",
        TargetAssembly = Assembly, DifferentialCase = Case)]
    public static void Add(object? bag, object? item) => CollectionModule.AppendBuffer(bag, item);

    [Jazor(Op.Import, "instance bool System.Collections.Concurrent.ConcurrentBag<T>::TryTake(T&)",
        TargetAssembly = Assembly, OutDefault = "T", DifferentialCase = Case)]
    public static bool TryTake(object? bag, out object? item, object? missing) =>
        StackT1Module.TryPop(bag, out item, missing);

    [Jazor(Op.Import, "instance void System.Collections.Concurrent.ConcurrentBag<T>::Clear()",
        TargetAssembly = Assembly, DifferentialCase = Case)]
    public static void Clear(object? bag) => StackT1Module.Clear(bag);
}
