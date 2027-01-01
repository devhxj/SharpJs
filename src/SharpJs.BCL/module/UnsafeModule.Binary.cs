using SharpJs.BCL.Contracts;

namespace SharpJs.BCL;

internal static partial class UnsafeModule
{
    // 结构体可能有填充字节。每次使用全新的零初始化视图，不能把前一次转换的数据泄露给调用方。
    private static object TemporaryWindow(int size) => JsRuntime.BufferWindow(JsRuntime.AllocateBytes(size));

    /// <summary>按声明的偏移读出完整副本。未对齐的起始位置仍按小端读取。</summary>
    internal static object? ReadStorage(object view, int offset, BinaryLayout layout, object? result = null, bool raw = false)
    {
        if (layout.Format != null)
        {
            var value = raw ? JsRuntime.DataRead(view, offset, layout.Format) :
                ArrayModule.ReadWindow(view, offset, layout.Size, layout.Format);
            if (layout.Boolean) return JsRuntime.Truthy(value);
            return value;
        }
        result ??= JsRuntime.Invoke1(layout.Create, null);
        var target = layout.Tuple ? ValueTupleModule.TupleItems(result) : result;
        var fields = layout.Fields!;
        for (int i = 0; i < fields.Length; i++)
        {
            var field = fields[i];
            var item = ReadStorage(view, offset + field.Offset, field.Storage, JsRuntime.Get(target, field.Name), raw);
            JsRuntime.Set(target, field.Name, item);
        }
        return result;
    }

    internal static void WriteStorage(object view, int offset, BinaryLayout layout, object? value, bool raw = false)
    {
        if (layout.Format != null)
        {
            if (raw) JsRuntime.DataWrite(view, offset, layout.Format, value);
            else ArrayModule.WriteWindow(view, offset, layout.Size, layout.Format, value);
            return;
        }
        if (layout.Tuple) value = ValueTupleModule.TupleItems(value);
        var fields = layout.Fields!;
        for (int i = 0; i < fields.Length; i++)
        {
            var field = fields[i];
            WriteStorage(view, offset + field.Offset, field.Storage, JsRuntime.Get(value, field.Name), raw);
        }
    }

    [Jazor(Op.Import, "generic<1> T System.Runtime.CompilerServices.Unsafe::ReadUnaligned(uint8&)",
        Context = ImportContext.BinaryStorage, DifferentialCase = "BinaryExamples.ReadWrite")]
    public static object? ReadUnaligned(object? source, BinaryLayout layout)
    {
        if (JsRuntime.IsNullish(source)) throw new NullReferenceException();
        return Transfer(At(Locate(source, ByteLayout), 0, layout), null, false);
    }

    [Jazor(Op.Import, "generic<1> void System.Runtime.CompilerServices.Unsafe::WriteUnaligned(uint8&, T)",
        Context = ImportContext.BinaryStorage, DifferentialCase = "BinaryExamples.ReadWrite")]
    public static void WriteUnaligned(object? destination, object? value, BinaryLayout layout)
    {
        if (JsRuntime.IsNullish(destination)) throw new NullReferenceException();
        Transfer(At(Locate(destination, ByteLayout), 0, layout), value, true);
    }

    // 不能让普通数组或浮点比较因共享模块而在加载 ESM 时构造未用的二进制布局。
    private static BinaryLayout? _byteLayout;
    private static BinaryLayout ByteLayout => _byteLayout ??= new() { Size = 1, Format = "Uint8" };

    /// <summary>非托管指针属于 MemoryModule 的字节区间。按完整宽度检查，避免跨越相邻分配。</summary>
    [Jazor(Op.Import, RuntimeOp.MemoryStructLoad)]
    [Jazor(Op.Import, "generic<1> T System.Runtime.CompilerServices.Unsafe::ReadUnaligned(void*)",
        Context = ImportContext.BinaryStorage, DifferentialCase = "BinaryExamples.PointerReadWrite")]
    public static object? ReadPointer(int source, BinaryLayout layout)
    {
        var region = MemoryModule.BufferAt(source, layout.Size);
        return ReadStorage(region.Window, source - region.Start, layout);
    }

    [Jazor(Op.Import, RuntimeOp.MemoryStructStore)]
    [Jazor(Op.Import, "generic<1> void System.Runtime.CompilerServices.Unsafe::WriteUnaligned(void*, T)",
        Context = ImportContext.BinaryStorage, DifferentialCase = "BinaryExamples.PointerReadWrite")]
    public static void WritePointer(int destination, object? value, BinaryLayout layout)
    {
        var region = MemoryModule.BufferAt(destination, layout.Size);
        WriteStorage(region.Window, destination - region.Start, layout, value);
    }

    /// <summary>指针转换仅产生地址。null 指针可用于 IsNullRef，直到实际解引用才应失败。</summary>
    [Jazor(Op.Import, RuntimeOp.MemoryStructReference)]
    [Jazor(Op.Import, "generic<1> T& System.Runtime.CompilerServices.Unsafe::AsRef(void*)",
        Context = ImportContext.BinaryStorage, DifferentialCase = "BinaryExamples.PointerReadWrite")]
    public static object? PointerReference(int source, BinaryLayout layout)
    {
        if (source == 0) return null;
        var region = MemoryModule.BufferAt(source, 0);
        return Reference(new ReinterpretedAddress
        {
            Source = Identity(region.Window), Offset = source - region.Start, NativeBase = region.Start,
            Input = layout, Output = layout, Window = region.Window
        });
    }

    [Jazor(Op.Import, "generic<1> T System.Runtime.InteropServices.MemoryMarshal::Read(System.ReadOnlySpan<uint8>)",
        Context = ImportContext.BinaryStorage, DifferentialCase = "BinaryExamples.Marshal")]
    public static object? ReadSpan(object? source, BinaryLayout layout)
    {
        if (SpanModule.GetSpanLength(source) < layout.Size) throw new ArgumentOutOfRangeException("length");
        return ReadUnaligned(SpanModule.GetSpanItemReference(source, 0), layout);
    }

    [Jazor(Op.Import, "generic<1> void System.Runtime.InteropServices.MemoryMarshal::Write(System.Span<uint8>, T&)",
        Context = ImportContext.BinaryStorage, DifferentialCase = "BinaryExamples.Marshal")]
    public static void WriteSpan(object? destination, object? value, BinaryLayout layout)
    {
        if (SpanModule.GetSpanLength(destination) < layout.Size) throw new ArgumentOutOfRangeException("length");
        WriteUnaligned(SpanModule.GetSpanItemReference(destination, 0), RuntimeModule.Deref(value), layout);
    }
}
