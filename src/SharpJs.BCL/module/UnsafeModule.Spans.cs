using SharpJs.BCL.Contracts;

namespace SharpJs.BCL;

internal static partial class UnsafeModule
{
    [Jazor(Op.Import, "generic<1> System.Span<uint8> System.Runtime.InteropServices.MemoryMarshal::AsBytes(System.Span<T>)",
        Context = ImportContext.BinaryStorage, DifferentialCase = "BinaryExamples.AsBytes")]
    [Jazor(Op.Import, "generic<1> System.ReadOnlySpan<uint8> System.Runtime.InteropServices.MemoryMarshal::AsBytes(System.ReadOnlySpan<T>)",
        Context = ImportContext.BinaryStorage, DifferentialCase = "BinaryExamples.AsBytes")]
    public static object? AsBytes(object? source, BinaryLayout input) => Cast(source, input, ByteLayout);

    /// <summary>按完整的目标元素数创建别名窗口。长度截断不改变源数据或尾部字节。</summary>
    [Jazor(Op.Import, "generic<2> System.Span<TTo> System.Runtime.InteropServices.MemoryMarshal::Cast(System.Span<TFrom>)",
        Context = ImportContext.BinaryStorage, DifferentialCase = "BinaryExamples.Cast")]
    [Jazor(Op.Import, "generic<2> System.ReadOnlySpan<TTo> System.Runtime.InteropServices.MemoryMarshal::Cast(System.ReadOnlySpan<TFrom>)",
        Context = ImportContext.BinaryStorage, DifferentialCase = "BinaryExamples.Cast")]
    public static object? Cast(object? source, BinaryLayout input, BinaryLayout output)
    {
        var first = SpanModule.FirstReference(source);
        if (JsRuntime.IsNullish(first)) return SpanModule.CreateEmptySpan();
        int count = checked((int)((long)SpanModule.GetSpanLength(source) * input.Size / output.Size));
        return Project(At(Locate(first, input), 0, output), count);
    }

    /// <summary>字节存储上的基元直接使用 DataView。结构体和普通数组通过窗口的访问器延迟读写，
    /// 因而调用方仍可通过原对象、重叠切片或不同元素类型修改同一份内容。</summary>
    internal static unsafe object? Project(ReinterpretedAddress address, int count)
    {
        var item = address.Output;
        if (address.Window != null && item.Format != null && !item.Boolean)
        {
            var data = JsRuntime.DataWindow(address.Window, address.Offset, checked(count * item.Size));
            var layout = MetadataModule.Define(data);
            layout.MemoryFormat = item.Format;
            layout.ByteStride = item.Size;
            return SpanModule.MakeSpan(data, 0, count, false);
        }
        var view = JsRuntime.NewObject();
        JsRuntime.SetInt32(view, "length", count);
        MetadataModule.Define(view).Alias = address;
        JsRuntime.Set(view, "get", JsRuntime.BindReceiver(JsRuntime.Function(&ReadProjected), view));
        JsRuntime.Set(view, "set", JsRuntime.BindReceiver(JsRuntime.Function(&WriteProjected), view));
        return SpanModule.MakeSpan(view, 0, count, false);
    }

    private static ReinterpretedAddress ProjectedAt(object? view, object? index)
    {
        var origin = MetadataModule.Read(view).Alias!;
        return At(origin, JsRuntime.IntegerValue(index) * origin.Output.Size, origin.Output);
    }

    private static object? ReadProjected(object? view, object? index) => Borrow(ProjectedAt(view, index));
    private static void WriteProjected(object? view, object? index, object? value)
        => Transfer(ProjectedAt(view, index), value, true);
}
