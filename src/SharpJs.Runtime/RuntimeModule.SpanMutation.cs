using SharpJs.Bindings;

namespace SharpJs.Runtime;

public static partial class RuntimeModule
{
    /// <summary>写入当前窗口。每个值类型元素拥有独立副本，引用类型元素保留对象身份。</summary>
    [RuntimeIntrinsic(RuntimeOp.SpanFill)]
    [Jazor(Op.Compile, "instance void System.Span<T>::Fill(T)", nameof(RuntimeOp.SpanFill),
        DifferentialCase = "Ranges.FillWindow")]
    public static void FillSpan(object? span, object? value)
    {
        var window = Deref(span);
        int length = GetSpanLength(window);
        if (length == 0) return;
        var array = JsRuntime.Get(window, "$arr");
        int start = JsRuntime.GetInt32(window, "$start");
        bool copy = JsRuntime.GetBoolean(array, "$elemIsStruct");
        for (int i = 0; i < length; i++)
            JsRuntime.SetIndex(array, start + i, copy ? Clone(value) : value);
    }

    /// <summary>目标窗口不足时抛出参数异常，目标内容保持不变。</summary>
    [RuntimeIntrinsic(RuntimeOp.SpanCopyTo)]
    [Jazor(Op.Compile, "instance void System.Span<T>::CopyTo(System.Span<T>)", nameof(RuntimeOp.SpanCopyTo),
        DifferentialCase = "Ranges.CopyWindow")]
    [Jazor(Op.Compile, "instance void System.ReadOnlySpan<T>::CopyTo(System.Span<T>)", nameof(RuntimeOp.SpanCopyTo),
        DifferentialCase = "Ranges.CopyTextWindow")]
    public static void CopySpanTo(object? source, object? destination)
    {
        if (!TryCopySpanTo(source, destination)) throw new ArgumentException("Destination is too short.", "destination");
    }

    /// <summary>按 memmove 语义复制同类型窗口，容量不足时返回 false。</summary>
    [RuntimeIntrinsic(RuntimeOp.SpanTryCopyTo)]
    [Jazor(Op.Compile, "instance bool System.Span<T>::TryCopyTo(System.Span<T>)", nameof(RuntimeOp.SpanTryCopyTo),
        DifferentialCase = "Ranges.TryCopyWindow")]
    [Jazor(Op.Compile, "instance bool System.ReadOnlySpan<T>::TryCopyTo(System.Span<T>)", nameof(RuntimeOp.SpanTryCopyTo),
        DifferentialCase = "Ranges.TryCopyReadOnlyWindow")]
    public static bool TryCopySpanTo(object? source, object? destination)
    {
        var from = Deref(source);
        var to = Deref(destination);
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
                JsRuntime.SetIndexInt32(output, target + i, JsRuntime.CharCodeAt(input, start + i));
        }
        else if (JsRuntime.ElementWidth(input) > 0 && JsRuntime.ElementWidth(output) > 0)
        {
            // 两个 TypedArray 即使身份不同也可能共享底层缓冲区。set 会处理这种重叠。
            JsRuntime.CopyView(output, target, input, start, start + count);
        }
        else
        {
            bool backwards = JsRuntime.StrictEquals(input, output) && target > start;
            bool copy = JsRuntime.GetBoolean(output, "$elemIsStruct");
            for (int i = 0; i < count; i++)
            {
                int offset = backwards ? count - 1 - i : i;
                var value = JsRuntime.GetIndex(input, start + offset);
                JsRuntime.SetIndex(output, target + offset, copy ? Clone(value) : value);
            }
        }
        return true;
    }
}
