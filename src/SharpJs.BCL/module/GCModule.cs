using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>宿主负责内存回收，托管向量的元素布局由闭合泛型实参决定。</summary>
[Chunk("bcl/GCModule.js")]
internal static class GCModule
{
    // JS 对象没有 CLR 终结队列。保留参数求值和空值异常，不能把 SuppressFinalize 当作 Dispose。
    [Jazor(Op.Import, "void System.GC::SuppressFinalize(object)", DifferentialCase = "StreamOperations.Storage")]
    public static void SuppressFinalize(object? obj)
    {
        if (obj == null) throw new ArgumentNullException("obj");
    }

    /// <summary>未初始化分配允许返回已清零的存储。JS 向量不移动其后备缓冲区，指针生命周期仍由固定操作决定。</summary>
    [Jazor(Op.Import, "generic<1> T[] System.GC::AllocateUninitializedArray(int32, bool)",
        Context = ImportContext.GenericVector, DifferentialCase = "StreamOperations.Storage")]
    public static object AllocateUninitializedArray(int length, bool pinned, string type, object factory)
    {
        if (length < 0) throw new OverflowException();
        return JsRuntime.AllocateVector(factory, length);
    }
}
