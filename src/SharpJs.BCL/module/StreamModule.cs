using SharpJs.BCL.Contracts;

namespace SharpJs.BCL;

/// <summary>Stream 默认异步写入在事件循环上执行。公开重载仍负责取消、缓冲区切片和虚调用。</summary>
[SharpJs.Web.Chunk("bcl/StreamModule.js")]
internal static class StreamModule
{
    // CoreCLR 在此将同步 Write 包装为线程池工作项。JS 在当前调度器按投递顺序执行，
    // 不在调用者栈上运行 Write，确保写入异常通过 Task 传播。
    [Jazor(Op.Import, "instance System.Threading.Tasks.Task System.IO.Stream::BeginEndWriteAsync(uint8[], int32, int32)",
        TargetAssembly = "System.Private.CoreLib", DifferentialCase = "StreamOperations.WriteWindow")]
    public static Task WriteAsync(Stream stream, byte[] buffer, int offset, int count)
    {
        if (!stream.CanWrite) throw new NotSupportedException(FrameworkResources.NotSupported_UnwritableStream);
        return Task.Run(() => stream.Write(buffer, offset, count));
    }
}
