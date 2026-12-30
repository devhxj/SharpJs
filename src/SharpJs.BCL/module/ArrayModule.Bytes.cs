namespace SharpJs.BCL;

internal static partial class ArrayModule
{
    /// <summary>宽整数向量以 number 存储，只有固定或按字节操作时才需要小端整数位布局。</summary>
    /// <remarks>临时缓冲区的关联按 ArrayBuffer 登记。原始指针、非对齐窗口和子视图
    /// 都能从各自的 byteOffset 找回同一份数值。普通浮点、字节和窄整数视图共享原缓冲区。</remarks>
    internal static object ByteStorage(object? array)
    {
        if (JsRuntime.IsDataWindow(array) || JsRuntime.IsNullish(MetadataModule.Read(array).MemoryFormat))
            return JsRuntime.BufferBytes(array);
        var bytes = JsRuntime.AllocateBytes(JsRuntime.Length(JsRuntime.BufferBytes(array)));
        MetadataModule.Define(JsRuntime.BufferOf(bytes)).NumberElements = JsRuntime.NumberElements(array);
        return bytes;
    }

    internal static object? NumberElements(object? view) => MetadataModule.Read(JsRuntime.BufferOf(view)).NumberElements;

    // fixed 中仍可经托管数组写入。指针读取前刷新对应的整数，部分写入前还要保留未触及的字节。
    // 比较已存位模式的 number 投影，避免连续的小块写入丢掉目前无法表示的低位。
    internal static void TransferBytes(object? view, int offset, int count, bool writeBack)
    {
        var numbers = NumberElements(view);
        if (JsRuntime.IsNullish(numbers) || count == 0) return;
        int first = JsRuntime.ByteOffset(view) + offset;
        var window = JsRuntime.BufferWindow(view);
        for (int i = first / 8; i <= (first + count - 1) / 8; i++)
        {
            var value = JsRuntime.DataRead(window, i * 8, "BigInt64");
            if (writeBack) JsRuntime.SetIndex(numbers, i, value);
            else
            {
                var current = JsRuntime.GetIndex(numbers, i);
                if (!JsRuntime.StrictEquals(current, value)) JsRuntime.DataWrite(window, i * 8, "BigInt64", current);
            }
        }
    }

    internal static object ReadWindow(object? view, int offset, int size, string format)
    {
        TransferBytes(view, offset, size, false);
        return JsRuntime.DataRead(view, offset, format);
    }

    internal static void WriteWindow(object? view, int offset, int size, string format, object? value)
    {
        TransferBytes(view, offset, size, false);
        JsRuntime.DataWrite(view, offset, format, value);
        TransferBytes(view, offset, size, true);
    }
}
