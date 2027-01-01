using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

internal static partial class SpanModule
{
    [Jazor(Op.Import, "generic<1> void System.MemoryExtensions::Reverse(System.Span<T>)", DifferentialCase = "ArrayOrdering.Flip")]
    public static void Reverse(object? span)
    {
        var window = RuntimeModule.Deref(span);
        int length = GetSpanLength(window);
        if (length > 1) ArrayModule.ReverseWindow(JsRuntime.Get(window, "$arr"), JsRuntime.GetInt32(window, "$start"), length);
    }

    /// <summary>比较同一元素宽度的两个窗口。空窗口不重叠，允许调用方按 API 契约接受相同起点。</summary>
    /// <remarks>不同 DataView、TypedArray 和托管投影视图可能共享存储。按字节计算距离，
    /// 使用 number 保存大缓冲区上的偏移，避免把非对齐起点截断为相同元素下标。</remarks>
    internal static bool Overlaps(object? source, int count, object? target, int capacity, int width, bool allowSameStart)
    {
        if (count == 0 || capacity == 0) return false;
        var input = JsRuntime.Get(source, "$arr");
        var output = JsRuntime.Get(target, "$arr");
        double distance = ((double)JsRuntime.GetInt32(target, "$start") - JsRuntime.GetInt32(source, "$start")) * width;
        if (!JsRuntime.StrictEquals(input, output))
        {
            if (JsRuntime.IsBufferView(input) && JsRuntime.IsBufferView(output))
            {
                if (!JsRuntime.SameBuffer(input, output)) return false;
                distance += JsRuntime.ToNumber(JsRuntime.Get(output, "byteOffset")) -
                    JsRuntime.ToNumber(JsRuntime.Get(input, "byteOffset"));
            }
            else
            {
                var a = MetadataModule.Read(input).Alias;
                var b = MetadataModule.Read(output).Alias;
                if (!JsRuntime.StrictEquals(a?.Source ?? input, b?.Source ?? output)) return false;
                distance += (double)(b?.Offset ?? 0) - (a?.Offset ?? 0);
            }
        }
        return (!allowSameStart || distance != 0) && distance < (double)count * width && distance > -(double)capacity * width;
    }

    /// <summary>Clear 用闭合元素的默认值填充。每个值类型元素拥有独立副本，引用类型元素保留对象身份。</summary>
    [Jazor(Op.Import, RuntimeOp.SpanFill, "instance void System.Span<T>::Clear()", Context = ImportContext.ElementDefault,
        DifferentialCase = "language:arrays/SpanClear.cs")]
    [Jazor(Op.Import, RuntimeOp.SpanFill, "instance void System.Span<T>::Fill(T)",
        DifferentialCase = "Ranges.FillWindow")]
    public static void FillSpan(object? span, object? value)
    {
        var window = RuntimeModule.Deref(span);
        int length = GetSpanLength(window);
        if (length == 0) return;
        var array = JsRuntime.Get(window, "$arr");
        int start = JsRuntime.GetInt32(window, "$start");
        bool copy = MetadataModule.Read(array).CopyElements;
        for (int i = 0; i < length; i++)
            ArrayModule.WriteElement(array, start + i, copy, value);
    }

    /// <summary>目标窗口不足时抛出参数异常，目标内容保持不变。</summary>
    [Jazor(Op.Import, RuntimeOp.SpanCopyTo, "instance void System.Span<T>::CopyTo(System.Span<T>)",
        DifferentialCase = "Ranges.CopyWindow")]
    [Jazor(Op.Import, RuntimeOp.SpanCopyTo, "instance void System.ReadOnlySpan<T>::CopyTo(System.Span<T>)",
        DifferentialCase = "Ranges.CopyTextWindow")]
    public static void CopySpanTo(object? source, object? destination)
    {
        if (!TryCopySpanTo(source, destination)) throw new ArgumentException("Destination is too short.", "destination");
    }

    /// <summary>按 memmove 语义复制同类型窗口，容量不足时返回 false。</summary>
    [Jazor(Op.Import, "instance bool System.Span<T>::TryCopyTo(System.Span<T>)",
        DifferentialCase = "Ranges.TryCopyWindow")]
    [Jazor(Op.Import, "instance bool System.ReadOnlySpan<T>::TryCopyTo(System.Span<T>)",
        DifferentialCase = "Ranges.TryCopyReadOnlyWindow")]
    public static bool TryCopySpanTo(object? source, object? destination)
    {
        var from = RuntimeModule.Deref(source);
        var to = RuntimeModule.Deref(destination);
        int count = GetSpanLength(from);
        if (count > GetSpanLength(to)) return false;
        if (count == 0) return true;

        var input = JsRuntime.Get(from, "$arr");
        var output = JsRuntime.Get(to, "$arr");
        int start = JsRuntime.GetInt32(from, "$start");
        int target = JsRuntime.GetInt32(to, "$start");
        if (JsRuntime.GetBoolean(from, "$str"))
        {
            // .NET char 是一个 UTF-16 码元，不能按 JS 字符串迭代器的码点粒度复制。
            for (int i = 0; i < count; i++)
                ArrayModule.WriteElement(output, target + i, false, JsRuntime.RawNumber(JsRuntime.CharCodeAt(input, start + i)));
        }
        else if (JsRuntime.IsBufferView(input) && JsRuntime.IsBufferView(output))
        {
            // 两个 TypedArray 即使身份不同也可能共享底层缓冲区。set 会处理这种重叠。
            ArrayModule.CopyView(output, target, input, start, count);
        }
        else if (MetadataModule.Read(input).Alias != null || MetadataModule.Read(output).Alias != null)
        {
            if (MetadataModule.Read(input).Alias is { } sourceView &&
                UnsafeModule.TryCopyBytes(sourceView, start, output, target, count)) return true;
            // 两次 Cast 可能创建不同窗口，却指向相互重叠的结构体字段。先复制全部源值，
            // 防止后续写入影响尚未借用的字段。普通数组和 TypedArray 仍使用原地复制。
            var snapshot = JsRuntime.NewArray();
            for (int i = 0; i < count; i++)
                JsRuntime.SetIndex(snapshot, i, RuntimeModule.Clone(ArrayModule.ReadElement(input, start + i, false)));
            for (int i = 0; i < count; i++)
                ArrayModule.WriteElement(output, target + i, MetadataModule.Read(output).CopyElements, JsRuntime.GetIndex(snapshot, i));
        }
        else
        {
            bool backwards = JsRuntime.StrictEquals(input, output) && target > start;
            bool copy = MetadataModule.Read(output).CopyElements;
            for (int i = 0; i < count; i++)
            {
                int offset = backwards ? count - 1 - i : i;
                var value = ArrayModule.ReadElement(input, start + offset, false);
                ArrayModule.WriteElement(output, target + offset, copy, value);
            }
        }
        return true;
    }
}
