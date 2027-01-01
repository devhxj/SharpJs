using SharpJs.BCL.Contracts;

namespace SharpJs.BCL;

internal static partial class ArrayModule
{
    /// <summary>按数组的实际字节表示复制。偏移和计数不受元素宽度限制，同一缓冲区的窗口允许重叠。</summary>
    /// <remarks>正常数值视图可直接共享，本机整数需同步地址空间。bool[] 存储布尔值，
    /// 在这里按每个元素一个字节读写，非零输入对应 true。类型检查优先于范围检查。</remarks>
    [Jazor(Op.Import, "void System.Buffer::BlockCopy(System.Array, int32, System.Array, int32, int32)",
        DifferentialCase = "ArrayStorage.Bytes")]
    public static void BlockCopy(object? src, int srcOffset, object? dst, int dstOffset, int count)
    {
        if (src == null) throw new ArgumentNullException("src");
        if (dst == null) throw new ArgumentNullException("dst");
        int sourceLength = PrimitiveByteCount(src, "src");
        int targetLength = PrimitiveByteCount(dst, "dst");
        if (srcOffset < 0) throw new ArgumentOutOfRangeException("srcOffset");
        if (dstOffset < 0) throw new ArgumentOutOfRangeException("dstOffset");
        if (count < 0) throw new ArgumentOutOfRangeException("count");
        if (srcOffset > sourceLength - count || dstOffset > targetLength - count)
            throw new ArgumentException(FrameworkResources.Argument_InvalidOffLen);
        if (count == 0) return;

        var source = ByteRange(src, srcOffset, count);
        TransferBytes(source, 0, count, false);
        if (!JsRuntime.IsTypedArray(dst))
        {
            for (int i = 0; i < count; i++)
                JsRuntime.SetIndex(dst, dstOffset + i, JsRuntime.LiftBool(JsRuntime.Truthy(JsRuntime.GetIndex(source, i))));
            return;
        }
        var target = ByteRange(dst, dstOffset, count);
        TransferBytes(target, 0, count, false);
        JsRuntime.CopyView(target, 0, source, 0, count);
        TransferBytes(target, 0, count, true);
    }

    private static int PrimitiveByteCount(object array, string parameter)
    {
        if (JsRuntime.IsTypedArray(array)) return JsRuntime.Length(JsRuntime.AsBytes(array));
        if (IsBooleanArray(array)) return JsRuntime.Length(array);
        throw new ArgumentException(FrameworkResources.Arg_MustBePrimArray, parameter);
    }

    internal static bool IsBooleanArray(object array)
    {
        var layout = MetadataModule.Read(array);
        return !layout.NullableElement && JsRuntime.StrictEquals(layout.ElementBox, "System.Boolean");
    }

    private static object ByteRange(object array, int offset, int count)
    {
        if (JsRuntime.IsTypedArray(array))
            return JsRuntime.View(JsRuntime.Uint8View(), ByteStorage(array), JsRuntime.ByteOffset(array) + offset, count);
        // 布尔数组的源先形成独立快照，反向重叠也不会读到本次写入。
        var bytes = JsRuntime.AllocateBytes(count);
        for (int i = 0; i < count; i++)
            JsRuntime.SetIndexInt32(bytes, i, JsRuntime.Truthy(JsRuntime.GetIndex(array, offset + i)) ? 1 : 0);
        return bytes;
    }

    /// <summary>本机整数向量以 number 存储，只有固定或按字节操作时才需要小端整数位布局。</summary>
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

    internal static bool RequiresTransfer(object? view)
    {
        var layout = MetadataModule.Read(JsRuntime.BufferOf(view));
        return layout.NumberElements != null || layout.BooleanElements != null || layout.TransferElement != null;
    }

    // fixed 中仍可经托管数组写入。指针读取前刷新对应的整数，部分写入前还要保留未触及的字节。
    // 比较已存位模式的 number 投影，避免连续的小块写入丢掉目前无法表示的低位。
    internal static void TransferBytes(object? view, int offset, int count, bool writeBack)
    {
        if (count == 0) return;
        var layout = MetadataModule.Read(JsRuntime.BufferOf(view));
        int first = JsRuntime.ByteOffset(view) + offset;
        // 只同步本次字节范围覆盖的元素。读和部分写之前要看到托管数组的最新内容，
        // 写后则必须保留先前取得的 ref 指向的槽。回调由固定操作提供，普通数组无需导入布局实现。
        if (layout.TransferElement is { } transfer)
        {
            int size = layout.ByteStride;
            for (int i = first / size; i <= (first + count - 1) / size; i++)
                JsRuntime.Invoke2(transfer, JsRuntime.RawNumber(i), JsRuntime.LiftBool(writeBack));
            return;
        }
        // bool[] 的槽是 JS boolean。固定期间从任一侧修改都应由另一侧立即观察到。
        if (layout.BooleanElements is { } booleans)
        {
            var bytes = JsRuntime.BufferBytes(view);
            for (int i = first; i < first + count; i++)
            {
                if (writeBack) JsRuntime.SetIndex(booleans, i, JsRuntime.LiftBool(JsRuntime.Truthy(JsRuntime.GetIndex(bytes, i))));
                else JsRuntime.SetIndexInt32(bytes, i, JsRuntime.Truthy(JsRuntime.GetIndex(booleans, i)) ? 1 : 0);
            }
            return;
        }
        var numbers = layout.NumberElements;
        if (JsRuntime.IsNullish(numbers)) return;
        var window = JsRuntime.BufferWindow(view);
        for (int i = first / 8; i <= (first + count - 1) / 8; i++)
        {
            var value = JsRuntime.DataRead(window, i * 8, BinaryLayout.NativeFormat);
            if (writeBack) JsRuntime.SetIndex(numbers, i, value);
            else
            {
                var current = JsRuntime.GetIndex(numbers, i);
                if (!JsRuntime.StrictEquals(current, value)) JsRuntime.DataWrite(window, i * 8, BinaryLayout.NativeFormat, current);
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
