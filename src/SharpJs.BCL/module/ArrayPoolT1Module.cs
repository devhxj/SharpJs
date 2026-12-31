using System.Buffers;
using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>每个闭合的 ArrayPool&lt;T&gt;.Shared 在当前 JS 环境中共享一个按容量索引的池。</summary>
/// <remarks>每档只缓存最近归还的一个向量，租出时立即移除。复用数量取决于宿主，
/// 不模拟 CoreCLR 的线程分区。向量仍由调用点的数组工厂分配，以保留 T 的实际布局。</remarks>
[Jazor(Op.Allowed, "System.Buffers.ArrayPool<T>")]
[Chunk("bcl/ArrayPoolT1Module.js")]
internal static class ArrayPoolT1Module
{
    private const string Case = "language:audit/storage/SharedBuffers.cs";
    private static Map<string, Map<int, object>>? _shared;

    [Jazor(Op.Import, "System.Buffers.ArrayPool<T> System.Buffers.ArrayPool<T>::get_Shared()",
        FactoryType = typeof(ArrayPool<>), DifferentialCase = Case)]
    public static Map<int, object> Shared(string types, string element)
    {
        var pools = _shared ??= new Map<string, Map<int, object>>();
        var pool = pools.Get(types);
        if (pool != null) return pool;
        pool = new Map<int, object>();
        MetadataModule.TagResult(pool, types);
        pools.Set(types, pool);
        return pool;
    }

    // .NET 11 SharedArrayPool 使用从 16 到 2^30 的 27 档。再翻倍会超出 int，
    // 超过末档的请求按实际长度分配，不进入缓存。
    private const int MaxPooledLength = 1 << 30;

    private static int BucketSize(int length)
    {
        int capacity = 16;
        while (capacity < length) capacity <<= 1;
        return capacity;
    }

    [Jazor(Op.Import, "instance T[] System.Buffers.ArrayPool<T>::Rent(int32)",
        Context = ImportContext.Sequence, DifferentialCase = Case)]
    public static object Rent(Map<int, object> pool, int minimumLength, string type, object factory)
    {
        if (pool == null) throw new NullReferenceException();
        if (minimumLength < 0) throw new ArgumentOutOfRangeException("minimumLength");
        if (minimumLength == 0) return ArrayModule.Empty(type, factory);
        if (minimumLength > MaxPooledLength) return JsRuntime.AllocateVector(factory, minimumLength);
        int size = BucketSize(minimumLength);
        var array = pool.Get(size);
        if (array == null) return JsRuntime.AllocateVector(factory, size);
        pool.Delete(size);
        return array;
    }

    [Jazor(Op.Import, "instance void System.Buffers.ArrayPool<T>::Return(T[], bool)",
        Context = ImportContext.ElementDefault, DifferentialCase = Case)]
    public static void Return(Map<int, object> pool, object? array, bool clearArray, object? elementDefault)
    {
        if (pool == null) throw new NullReferenceException();
        if (array == null) throw new ArgumentNullException("array");
        int length = JsRuntime.Length(array);
        if (length == 0 || length > MaxPooledLength) return;
        // .NET 先清空再验证档位。错误长度的数组即使归还失败，别名仍能观察清空结果。
        if (clearArray)
        {
            bool copy = MetadataModule.Read(array).CopyElements;
            for (int i = 0; i < length; i++)
                ArrayModule.WriteElement(array, i, copy, elementDefault);
        }
        if (length != BucketSize(length)) throw new ArgumentException("The buffer is not associated with this pool.", "array");
        JsRuntime.SetIdentity(pool, length, array);
    }
}
