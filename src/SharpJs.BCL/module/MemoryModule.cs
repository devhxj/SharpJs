using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>私有地址表项。多个 TypedArray 只要引用同一个缓冲区，就共享同一个基址。</summary>
internal sealed class MemoryRegion : IShapeObject
{
    public int Start { get; set; }
    public object Bytes { get; set; } = null!;
    public bool Pinned { get; set; }
    public object Window { get; set; } = null!;
}

/// <summary>维护字节区间、托管引用与 CIL 指针操作之间的对应关系。</summary>
[SharpJs.Web.Chunk("bcl/MemoryModule.js")]
internal static class MemoryModule
{
    private static Array<MemoryRegion>? _segments;

    [Jazor(Op.Import, RuntimeOp.MemoryMark)]
    public static int MemoryMark() => JsRuntime.Length(_segments ??= new Array<MemoryRegion>());

    /// <summary>函数退出回收整帧，fixed 退出只回收本次固定的缓存，保留块内分配的 stackalloc。</summary>
    [Jazor(Op.Import, RuntimeOp.MemoryRelease)]
    public static void MemoryRelease(int mark, bool pinsOnly = false)
    {
        if (pinsOnly)
        {
            var end = MemoryMark();
            for (int i = mark; i < end; i++)
            {
                var region = _segments![i];
                if (!region.Pinned) _segments[mark++] = region;
            }
        }
        JsRuntime.SetLength(_segments, mark);
    }

    private static int RegisterBytes(object bytes, bool pinned = false)
    {
        int count = MemoryMark();
        var previous = count == 0 ? null : _segments![count - 1];
        var start = previous == null ? 8 : checked((previous.Start + JsRuntime.Length(previous.Bytes) + 7) & -8);
        _segments![count] = new MemoryRegion
        {
            Start = start, Bytes = bytes, Pinned = pinned,
            Window = JsRuntime.DataWindow(bytes, 0, JsRuntime.Length(bytes))
        };
        return start;
    }

    internal static MemoryRegion BufferAt(int address, int count)
    {
        if (address == 0) throw new NullReferenceException();
        for (int i = MemoryMark() - 1; i >= 0; i--)
        {
            var region = _segments![i];
            if (address >= region.Start && count >= 0 && address - region.Start <= JsRuntime.Length(region.Bytes) - count)
                return region;
        }
        throw new IndexOutOfRangeException();
    }

    private static object BytesAt(object? pointer, int count)
    {
        // cpblk 和 initblk 也接受托管地址。直接使用底层视图，无须为一次复制延长固定区域的寿命。
        if (RuntimeModule.IsReference(pointer))
        {
            if (MetadataModule.Read(pointer).NativeAddress is { } native) pointer = native;
            else
            {
                var array = JsRuntime.Get(pointer, "$arr");
                if (!JsRuntime.IsBufferView(array)) throw new NotSupportedException("Expected a contiguous byte region.");
                int offset = JsRuntime.GetInt32(pointer, "$index") * ArrayModule.ViewStride(array);
                if (offset < 0 || count < 0 || offset > JsRuntime.Length(JsRuntime.AsBytes(array)) - count)
                    throw new IndexOutOfRangeException();
                return JsRuntime.View(JsRuntime.Uint8View(), ArrayModule.ByteStorage(array), JsRuntime.ByteOffset(array) + offset, count);
            }
        }
        var address = JsRuntime.IntegerValue(pointer);
        var buffer = BufferAt(address, count);
        return JsRuntime.View(JsRuntime.Uint8View(), buffer.Bytes, address - buffer.Start, count);
    }

    [Jazor(Op.Import, RuntimeOp.MemoryLocAlloc)]
    public static object? LocAlloc(object? byteCount)
    {
        var length = JsRuntime.IntegerValue(byteCount);
        if (length < 0 || JsRuntime.ToNumber(byteCount) != length) throw new OverflowException();
        if (length == 0) return JsRuntime.RawNumber(0);
        return JsRuntime.RawNumber(RegisterBytes(JsRuntime.AllocateBytes(length)));
    }

    [Jazor(Op.Import, RuntimeOp.MemoryLocAllocSpan)]
    public static object? LocAllocSpan(int elementCount, object constructor, string? memoryFormat = null)
    {
        if (elementCount < 0) throw new OverflowException();
        var array = JsRuntime.Construct(constructor, elementCount);
        if (memoryFormat is not null) MetadataModule.Define(array).MemoryFormat = memoryFormat;
        return SpanModule.MakeSpan(array, 0, elementCount, false);
    }

    /// <summary>对齐的窗口使用 TypedArray，未对齐的窗口通过 DataView 保留与原指针的别名。</summary>
    [Jazor(Op.Import, RuntimeOp.MemorySpanFromPointer)]
    public static object? SpanFromPointer(object? pointer, int count, int size, string format, object constructor)
    {
        if (count < 0) throw new ArgumentOutOfRangeException("length");
        if (count == 0) return SpanModule.CreateEmptySpan();
        var address = JsRuntime.IntegerValue(pointer);
        int length = checked(count * size);
        var region = BufferAt(address, length);
        int offset = address - region.Start;
        // 原始内存按整数位读写，不能将它当作 double 数组解释。
        if (offset % size == 0 && !JsRuntime.Equal(format, "BigInt64") &&
            JsRuntime.IsNullish(ArrayModule.NumberElements(region.Bytes)))
            return SpanModule.MakeSpan(JsRuntime.View(constructor, region.Bytes, offset, count), 0, count, false);
        return WindowSpan(region, offset, count, size, format);
    }

    /// <summary>多字段元素沿用重解释窗口的访问协议，所有字段都指向原指针的字节区间。</summary>
    [Jazor(Op.Import, RuntimeOp.MemoryStructSpan)]
    public static object? StructSpan(object? pointer, int count, BinaryLayout item)
    {
        if (count < 0) throw new ArgumentOutOfRangeException("length");
        if (count == 0) return SpanModule.CreateEmptySpan();
        int address = JsRuntime.IntegerValue(pointer);
        var region = BufferAt(address, checked(count * item.Size));
        return UnsafeModule.Project(new ReinterpretedAddress
        {
            Source = UnsafeModule.Identity(region.Window), Offset = address - region.Start, NativeBase = region.Start,
            Input = item, Output = item, Window = region.Window
        }, count);
    }

    private static object? WindowSpan(MemoryRegion region, int offset, int count, int size, string format)
    {
        var view = JsRuntime.DataWindow(region.Bytes, offset, checked(count * size));
        var layout = MetadataModule.Define(view);
        layout.ByteStride = size;
        layout.MemoryFormat = format;
        return SpanModule.MakeSpan(view, 0, count, false);
    }

    [Jazor(Op.Import, RuntimeOp.MemorySpanFromReference)]
    public static object? SpanFromReference(object? reference, int count, int elementSize, string elementTag)
    {
        if (count == 0) return SpanModule.CreateEmptySpan();
        var layout = MetadataModule.Read(reference);
        if (layout.NativeAddress is { } pointer)
        {
            if (count < 0) throw new ArgumentOutOfRangeException("length");
            var address = JsRuntime.IntegerValue(pointer);
            var region = BufferAt(address, checked(count * layout.ByteStride));
            return WindowSpan(region, address - region.Start, count, layout.ByteStride, layout.MemoryFormat!);
        }
        var array = JsRuntime.Get(reference, "$arr");
        if (JsRuntime.IsNullish(array)) throw new NotSupportedException("Expected a contiguous managed reference.");
        return SpanModule.SpanFromSlice(array, JsRuntime.GetInt32(reference, "$index"), count);
    }

    [Jazor(Op.Import, RuntimeOp.MemoryRvaPointer)]
    public static object? RvaPointer(string bytes, int length)
    {
        var data = JsRuntime.AllocateBytes(length);
        for (var i = 0; i < length; i++) JsRuntime.SetIndexInt32(data, i, JsRuntime.CharCodeAt(bytes, i));
        return JsRuntime.RawNumber(RegisterBytes(data));
    }

    [Jazor(Op.Import, RuntimeOp.MemoryBlockCopy)]
    public static void BlockCopy(object? destination, object? source, object? byteCount)
    {
        int count = JsRuntime.IntegerValue(byteCount);
        if (count == 0) return;
        var from = BytesAt(source, count);
        var to = BytesAt(destination, count);
        ArrayModule.TransferBytes(from, 0, count, false);
        ArrayModule.TransferBytes(to, 0, count, false);
        var copy = JsRuntime.ArraySlice(from, 0, count);
        for (int i = 0; i < count; i++) JsRuntime.SetIndex(to, i, JsRuntime.GetIndex(copy, i));
        ArrayModule.TransferBytes(to, 0, count, true);
    }

    [Jazor(Op.Import, RuntimeOp.MemoryBlockInit)]
    public static void BlockInit(object? destination, object? value, object? byteCount)
    {
        int count = JsRuntime.IntegerValue(byteCount);
        if (count == 0) return;
        var to = BytesAt(destination, count);
        ArrayModule.TransferBytes(to, 0, count, false);
        for (int i = 0; i < count; i++) JsRuntime.SetIndex(to, i, value);
        ArrayModule.TransferBytes(to, 0, count, true);
    }

    [Jazor(Op.Import, RuntimeOp.MemoryPinnedReference)]
    public static object? PinnedReference(object? value)
    {
        if (JsRuntime.IsNullish(value)) return JsRuntime.RawNumber(0);
        if (JsRuntime.Equal(JsRuntime.TypeOf(value), "number")) return value;
        if (MetadataModule.Read(value).NativeAddress is { } pointer) return pointer;
        var cell = GetPinnableReference(value);
        if (JsRuntime.IsNullish(cell)) return JsRuntime.RawNumber(0);
        var array = JsRuntime.Get(cell, "$arr");
        int index = JsRuntime.GetInt32(cell, "$index");
        if (!JsRuntime.IsBufferView(array)) throw new NotSupportedException("Expected a pinnable array.");
        // fixed 可以嵌套，也可以直接固定同一缓冲区的子视图。再次固定时沿用
        // 现有区间，内层退出不应使外层指针失效，也不能改变指针相减的结果。
        var offset = JsRuntime.ByteOffset(array) + index * ArrayModule.ViewStride(array);
        for (int i = MemoryMark() - 1; i >= 0; i--)
        {
            var region = _segments![i];
            if (JsRuntime.SameBuffer(region.Bytes, array) ||
                ArrayModule.NumberElements(region.Bytes) is { } numbers && JsRuntime.SameBuffer(numbers, array))
                return JsRuntime.RawNumber(region.Start + offset);
        }
        return JsRuntime.RawNumber(RegisterBytes(ArrayModule.ByteStorage(array), true) + offset);
    }

    [Jazor(Op.Import, RuntimeOp.MemoryGetPinnableReference)]
    public static object? GetPinnableReference(object? value)
    {
        if (JsRuntime.IsNullish(value)) return null;
        if (RuntimeModule.IsReference(value) && JsRuntime.IsNotNullish(JsRuntime.Get(value, "$arr"))) return value;
        var target = RuntimeModule.Deref(value);
        if (JsRuntime.IsBufferView(target) || JsRuntime.IsArray(target))
            return JsRuntime.Length(target) == 0 ? null : ArrayModule.ElementRef(target, 0, false, false);
        if (RuntimeModule.IsString(target)) return JsRuntime.Length(target) == 0 ? null : ArrayModule.ElementRef(target, 0, false, true);
        return SpanModule.GetSpanLength(target) == 0 ? null : SpanModule.GetSpanItemReference(target, 0);
    }

    [Jazor(Op.Import, RuntimeOp.MemoryUtf8)]
    public static object? Utf8(string text) => SpanModule.SpanFromArray(JsRuntime.EncodeUtf8(text));

    [Jazor(Op.Import, RuntimeOp.MemoryMakeRefAny)]
    public static object? MakeRefAny(object? reference, object typeHandle)
    {
        if (JsRuntime.IsNullish(reference)) throw new NullReferenceException();
        var typed = JsRuntime.NewObject();
        MetadataModule.Define(typed).TypeName = "System.TypedReference";
        JsRuntime.Set(typed, "$ref", reference);
        JsRuntime.Set(typed, "$typeHandle", typeHandle);
        return typed;
    }

    [Jazor(Op.Import, RuntimeOp.MemoryRefAnyType)]
    public static object? RefAnyType(object? typedReference)
    {
        if (JsRuntime.IsNullish(typedReference)) throw new NullReferenceException();
        if (!JsRuntime.Equal(MetadataModule.Read(typedReference).TypeName, "System.TypedReference"))
            throw new ArgumentException("Operand must be a TypedReference.", "typedReference");
        return JsRuntime.Get(typedReference, "$typeHandle");
    }

    [Jazor(Op.Import, RuntimeOp.MemoryRefAnyValue)]
    public static object? RefAnyValue(object? typedReference, string expectedTag)
    {
        if (JsRuntime.IsNullish(typedReference)) throw new NullReferenceException();
        var actual = RuntimeModule.RuntimeTypeToken(RefAnyType(typedReference));
        if (!JsRuntime.Equal(actual, expectedTag)) throw new InvalidCastException();
        return JsRuntime.Get(typedReference, "$ref");
    }

    /// <summary>解出完整的托管调用体。calli 自行传入所有参数，不捕获接收者或首参。</summary>
    [Jazor(Op.Import, RuntimeOp.MemoryCallIndirect)]
    public static object ResolveFunctionPointer(object? pointer)
    {
        if (JsRuntime.IsNullish(pointer)) throw new NullReferenceException();
        var fn = JsRuntime.Get(pointer, "fn");
        if (JsRuntime.IsNullish(fn)) throw new InvalidOperationException("Invalid function pointer.");
        return fn!;
    }

    [Jazor(Op.Import, RuntimeOp.MemoryArglist)]
    public static object? CreateArglist(object? arguments, int fixedCount)
    {
        var handle = JsRuntime.NewObject();
        MetadataModule.Define(handle).TypeName = "System.RuntimeArgumentHandle";
        JsRuntime.Set(handle, "$args", JsRuntime.IsNullish(arguments) ? JsRuntime.NewArray() : arguments);
        JsRuntime.SetInt32(handle, "$fixed", fixedCount);
        return handle;
    }

    [Jazor(Op.Import, RuntimeOp.MemoryArgIteratorCreate)]
    public static object? CreateArgIterator(object? handle)
    {
        if (JsRuntime.IsNullish(handle)) throw new ArgumentNullException("arglist");
        var iterator = JsRuntime.NewObject();
        MetadataModule.Define(iterator).TypeName = "System.ArgIterator";
        JsRuntime.Set(iterator, "$args", JsRuntime.Get(handle, "$args"));
        JsRuntime.SetInt32(iterator, "$index", JsRuntime.GetInt32(handle, "$fixed"));
        return iterator;
    }

    [Jazor(Op.Import, RuntimeOp.MemoryArgIteratorNext)]
    public static object? NextArg(object? iterator)
    {
        iterator = RuntimeModule.Deref(iterator);
        if (JsRuntime.IsNullish(iterator)) throw new NullReferenceException();
        var args = JsRuntime.Get(iterator, "$args");
        var index = JsRuntime.GetInt32(iterator, "$index");
        if (JsRuntime.IsNullish(args) || index >= JsRuntime.Length(args)) throw new ArgumentException("No remaining vararg.");
        var value = JsRuntime.GetIndex(args, index);
        JsRuntime.SetInt32(iterator, "$index", index + 1);
        return value;
    }

    [Jazor(Op.Import, RuntimeOp.MemoryArgIteratorCount)]
    public static int ArgCount(object? iterator)
    {
        iterator = RuntimeModule.Deref(iterator);
        if (JsRuntime.IsNullish(iterator)) throw new NullReferenceException();
        var args = JsRuntime.Get(iterator, "$args");
        var length = JsRuntime.IsNullish(args) ? 0 : JsRuntime.Length(args);
        return length - JsRuntime.GetInt32(iterator, "$index");
    }

    // 指针没有 TypedArray 的对齐保证。按字节定位，DataView 在小端目标上同时
    // 处理跨边界、整数截断和浮点位模式，读取使用编译器选定的栈表示。
    /// <summary>将原生地址交给需要 ref 的调用方。取址不读取内容，首次解引用才检查范围和空指针。</summary>
    /// <remarks>保存地址而非当前值或字节窗口，后续读写与原指针共享存储，固定该引用时也能返回同一地址。</remarks>
    [Jazor(Op.Import, RuntimeOp.MemoryReference)]
    public static unsafe object? MemoryReference(object? pointer, int size, string format)
    {
        var cell = RuntimeModule.CreateReference(null, null);
        var layout = MetadataModule.Define(cell);
        layout.NativeAddress = pointer;
        layout.ByteStride = size;
        layout.MemoryFormat = format;
        JsRuntime.Set(cell, "get", JsRuntime.BindReceiver(JsRuntime.Function(&ReadReference), cell));
        JsRuntime.Set(cell, "set", JsRuntime.BindReceiver(JsRuntime.Function(&WriteReference), cell));
        return cell;
    }

    private static object? ReadReference(object? cell)
    {
        var layout = MetadataModule.Read(cell);
        return MemoryLoad(layout.NativeAddress, layout.ByteStride, layout.MemoryFormat!);
    }

    private static void WriteReference(object? cell, object? value)
    {
        var layout = MetadataModule.Read(cell);
        MemoryStore(layout.NativeAddress, value, layout.ByteStride, layout.MemoryFormat!);
    }

    [Jazor(Op.Import, RuntimeOp.MemoryLoad)]
    public static object? MemoryLoad(object? pointer, int size, string format)
    {
        int address = JsRuntime.IntegerValue(pointer);
        var region = BufferAt(address, size);
        return ArrayModule.ReadWindow(region.Window, address - region.Start, size, format);
    }

    [Jazor(Op.Import, RuntimeOp.MemoryStore)]
    public static void MemoryStore(object? pointer, object? value, int size, string format)
    {
        int address = JsRuntime.IntegerValue(pointer);
        var region = BufferAt(address, size);
        ArrayModule.WriteWindow(region.Window, address - region.Start, size, format, value);
    }
}
