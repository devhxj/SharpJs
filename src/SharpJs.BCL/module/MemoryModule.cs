using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>私有地址表项。多个 TypedArray 只要引用同一个缓冲区，就共享同一个基址。</summary>
internal sealed class MemoryRegion : IShapeObject
{
    public int Start { get; set; }
    public object Bytes { get; set; } = null!;
    public object Source { get; set; } = null!;
    public bool Pinned { get; set; }
    public bool Owned { get; set; }
    public bool InFrame { get; set; }
    public int Holders { get; set; }
    public object Window { get; set; } = null!;
}

/// <summary>维护字节区间、托管引用与 CIL 指针操作之间的对应关系。</summary>
[SharpJs.Web.Chunk("bcl/MemoryModule.js")]
internal static partial class MemoryModule
{
    // 帧标记只依赖登记顺序。句柄可在任意调用中释放，不能让它改变活动帧的下标。
    private static Array<MemoryRegion>? _frames;
    private static Array<MemoryRegion>? _regions;
    private static Array<MemoryRegion> Regions => _regions ??= new Array<MemoryRegion>();

    [Jazor(Op.Import, RuntimeOp.MemoryMark)]
    public static int MemoryMark() => JsRuntime.Length(_frames ??= new Array<MemoryRegion>());

    /// <summary>函数退出回收整帧，fixed 退出只回收本次固定的缓存，保留块内分配的 stackalloc。</summary>
    [Jazor(Op.Import, RuntimeOp.MemoryRelease)]
    public static void MemoryRelease(int mark, bool pinsOnly = false)
    {
        var end = MemoryMark();
        for (int i = mark; i < end; i++)
        {
            var region = _frames![i];
            if (pinsOnly && !region.Pinned)
            {
                _frames[mark++] = region;
                continue;
            }
            region.InFrame = false;
            ReleaseUnused(region);
        }
        JsRuntime.SetLength(_frames, mark);
    }

    private static void ReleaseUnused(MemoryRegion region)
    {
        if (region.InFrame || region.Holders != 0) return;
        var regions = Regions;
        for (int i = JsRuntime.Length(regions) - 1; i >= 0; i--)
            if (regions[i] == region)
            {
                JsRuntime.SpliceRemove(regions, i, 1);
                return;
            }
    }

    /// <summary>按基址排列活动区间，优先复用已释放的空洞。空数组也有独立非零基址。</summary>
    private static MemoryRegion AllocateRegion(object bytes, object source, bool pinned)
    {
        var regions = Regions;
        int length = JsRuntime.Length(bytes);
        int size = length == 0 ? 8 : checked(length + 7) & -8;
        int start = 8;
        int index = 0;
        for (; index < JsRuntime.Length(regions); index++)
        {
            var other = regions[index];
            if (other.Start - start >= size) break;
            int previous = JsRuntime.Length(other.Bytes);
            start = checked(other.Start + (previous == 0 ? 8 : (checked(previous + 7) & -8)));
        }
        if (size > int.MaxValue - start) throw new OverflowException();
        var region = new MemoryRegion
        {
            Start = start, Bytes = bytes, Source = source, Pinned = pinned,
            Window = JsRuntime.DataWindow(bytes, 0, length)
        };
        JsRuntime.SpliceInsert(regions, index, region);
        return region;
    }

    private static int RegisterFrame(MemoryRegion region)
    {
        // 重复 fixed 由最外层持有。只有句柄持有时也必须登记，块内可能先 Free。
        if (!region.InFrame)
        {
            int count = MemoryMark();
            _frames![count] = region;
            region.InFrame = true;
        }
        return region.Start;
    }

    private static int RegisterBytes(object bytes) => RegisterFrame(AllocateRegion(bytes, JsRuntime.BufferOf(bytes), false));

    internal static MemoryRegion BufferAt(int address, int count)
    {
        if (address == 0) throw new NullReferenceException();
        var regions = Regions;
        for (int i = JsRuntime.Length(regions) - 1; i >= 0; i--)
        {
            var region = regions[i];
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
        if (offset % size == 0 && !JsRuntime.Equal(format, BinaryLayout.NativeFormat) &&
            !ArrayModule.RequiresTransfer(region.Bytes))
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

    /// <summary>在原始引用上建立窗口。非零偏移可能经过 Unsafe.Add，重解释的引用应继续使用其地址布局。</summary>
    [Jazor(Op.Import, RuntimeOp.MemorySpanFromReference)]
    [Jazor(Op.Import, "instance void System.Span<T>::.ctor(T&, int32)", DifferentialCase = "MemoryWindows.Alias")]
    [Jazor(Op.Import, "instance void System.ReadOnlySpan<T>::.ctor(T&, int32)", DifferentialCase = "MemoryWindows.Alias")]
    public static object? SpanFromReference(object? reference, int count)
    {
        if (count < 0) throw new ArgumentOutOfRangeException("length");
        if (JsRuntime.IsNullish(reference)) return SpanModule.MakeSpan(null, 0, count, false);
        var layout = MetadataModule.Read(reference);
        if (layout.Alias is { } alias)
        {
            // 字符串保留码元索引与只读约束。其他别名复用二进制视图或逐元素存储。
            if (alias.Array is { } text && RuntimeModule.IsString(text) && alias.Output.Format == "Uint16" &&
                alias.Offset % 2 == 0)
                return SpanModule.MakeSpan(text, alias.Offset / 2, count, true);
            return UnsafeModule.Project(alias, count);
        }
        if (layout.NativeAddress is { } pointer)
        {
            var address = JsRuntime.IntegerValue(pointer);
            var region = BufferAt(address, checked(count * layout.ByteStride));
            return WindowSpan(region, address - region.Start, count, layout.ByteStride, layout.MemoryFormat!);
        }
        var array = JsRuntime.Get(reference, "$arr");
        if (JsRuntime.IsNullish(array))
        {
            if (count == 1) return SpanModule.Single(reference);
            if (count == 0) return SpanModule.CreateEmptySpan();
            throw new NotSupportedException("Expected a contiguous managed reference.");
        }
        return SpanModule.MakeSpan(array, JsRuntime.GetInt32(reference, "$index"), count, RuntimeModule.IsString(array));
    }

    // 键只来自编译器发射的 PE 数据字面量，每个码元保存一个字节。只缓存解码结果，
    // 不把它登记到地址表。指针或由它创建的窗口可能写入，仍需各自独立的存储和帧寿命。
    private static Map<string, Uint8Array>? _rvaData;

    [Jazor(Op.Import, RuntimeOp.MemoryRvaPointer)]
    public static object? RvaPointer(string bytes)
    {
        var cache = _rvaData ??= new Map<string, Uint8Array>();
        var data = cache.Get(bytes);
        if (data == null)
        {
            int length = JsRuntime.StringLength(bytes);
            data = new Uint8Array(length);
            for (int i = 0; i < length; i++) data[i] = (byte)JsRuntime.CharCodeAt(bytes, i);
            cache.Set(bytes, data);
        }
        return JsRuntime.RawNumber(RegisterBytes(new Uint8Array(data)));
    }

    /// <summary>仅替换 CoreLib 取种子的跨平台内部入口，保留 Random 的托管状态、采样和上下界检查。</summary>
    /// <remarks>Windows 经 BCryptGenRandom、Unix 经 Interop/Sys 实现，均汇聚于 Interop::GetRandomBytes。
    /// 宿主只接收已验证字节区间的小视图，单次 getRandomValues 最多写 65536 字节。</remarks>
    [Jazor(Op.Import, "void Interop::GetRandomBytes(uint8*, int32)",
        TargetAssembly = "System.Private.CoreLib", DifferentialCase = "NumericText.RandomRange")]
    public static void FillRandomBytes(object destination, int length)
    {
        if (length == 0) return;
        var bytes = BytesAt(destination, length);
        for (int start = 0; start < length;)
        {
            int end = length - start > 65536 ? start + 65536 : length;
            JsRuntime.FillRandomBytes(bytes, start, end);
            start = end;
        }
        ArrayModule.TransferBytes(bytes, 0, length, true);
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
    public static object? PinnedReference(object? value, BinaryLayout? element = null)
    {
        if (JsRuntime.IsNullish(value)) return JsRuntime.RawNumber(0);
        if (JsRuntime.Equal(JsRuntime.TypeOf(value), "number")) return value;
        if (MetadataModule.Read(value).NativeAddress is { } pointer) return pointer;
        // &local、&parameter 和 &field 也是可写的连续单值地址。保留引用本身作为身份，
        // 在每次访问时才经其 getter/setter 取值，不能把结构体当成 Span 读取长度。
        if (element != null && RuntimeModule.IsReference(value) && JsRuntime.IsNullish(JsRuntime.Get(value, "$arr")) &&
            MetadataModule.Read(value).Alias == null)
            return JsRuntime.RawNumber(RegisterFrame(FindOrPin(value!, element)));
        var cell = MetadataModule.Read(value).Alias == null ? GetPinnableReference(value) : value;
        if (JsRuntime.IsNullish(cell)) return JsRuntime.RawNumber(0);
        if (MetadataModule.Read(cell).Alias is { } position) return PinAlias(position, 0);
        var array = JsRuntime.Get(cell, "$arr");
        int index = JsRuntime.GetInt32(cell, "$index");
        if (MetadataModule.Read(array).Alias is { } view) return PinAlias(view, index * view.Output.Size);
        var offset = JsRuntime.IsBufferView(array) ? JsRuntime.ByteOffset(array) + index * ArrayModule.ViewStride(array)
            : RuntimeModule.IsString(array) ? index * 2 : index * (element?.Size ?? 1);
        return JsRuntime.RawNumber(RegisterFrame(FindOrPin(array!, element)) + offset);
    }

    private static object PinAlias(ReinterpretedAddress position, int offset)
    {
        if (position.NativeBase > 0) return JsRuntime.RawNumber(position.NativeBase + position.Offset + offset);
        var array = position.Array ?? throw new NotSupportedException("Expected a contiguous array.");
        return JsRuntime.RawNumber(RegisterFrame(FindOrPin(array, position.Input)) + position.Offset + offset);
    }

    /// <summary>句柄和 fixed 按相同的存储身份查找，子视图只对返回地址增加自己的偏移。</summary>
    private static unsafe MemoryRegion FindOrPin(object array, BinaryLayout? element = null)
    {
        var view = JsRuntime.IsBufferView(array);
        var source = view ? UnsafeModule.Identity(array) : array;
        var regions = Regions;
        for (int i = JsRuntime.Length(regions) - 1; i >= 0; i--)
        {
            var region = regions[i];
            if (JsRuntime.StrictEquals(region.Source, source)) return region;
        }
        object bytes;
        if (view) bytes = ArrayModule.ByteStorage(array);
        else if (RuntimeModule.IsString(array))
        {
            // 直接复制 UTF-16 码元并保留结尾的零，不能经 UTF-8 转码替换孤立代理项。
            int length = JsRuntime.Length(array);
            bytes = JsRuntime.AllocateBytes(checked((length + 1) * 2));
            var window = JsRuntime.BufferWindow(bytes);
            for (int i = 0; i < length; i++)
                JsRuntime.DataWrite(window, 2 * i, "Uint16", JsRuntime.RawNumber(JsRuntime.CharCodeAt(array, i)));
        }
        else if (ArrayModule.IsBooleanArray(array))
        {
            bytes = JsRuntime.AllocateBytes(JsRuntime.Length(array));
            MetadataModule.Define(JsRuntime.BufferOf(bytes)).BooleanElements = array;
        }
        else if (element != null && (JsRuntime.IsArray(array) || RuntimeModule.IsReference(array)))
        {
            bool single = RuntimeModule.IsReference(array);
            bytes = JsRuntime.AllocateBytes(single ? element.Size : checked(JsRuntime.Length(array) * element.Size));
            var storage = new ReinterpretedAddress
            {
                Array = single ? null : array, Source = array, Window = JsRuntime.BufferWindow(bytes), Input = element, Output = element
            };
            var layout = MetadataModule.Define(JsRuntime.BufferOf(bytes));
            layout.ByteStride = element.Size;
            layout.TransferElement = JsRuntime.BindReceiver(JsRuntime.Function<ReinterpretedAddress>(&TransferElement), storage);
        }
        else throw new NotSupportedException("Expected a pinnable array.");
        return AllocateRegion(bytes, source, true);
    }

    /// <summary>固定期间只在地址访问时投影一项。直接访问缓存，避免再次触发同一同步协议。</summary>
    private static object? TransferElement(ReinterpretedAddress storage, object? slot, object? writeBack)
    {
        int index = JsRuntime.IntegerValue(slot);
        int offset = index * storage.Input.Size;
        var item = storage.Array == null ? RuntimeModule.Deref(storage.Source) : JsRuntime.GetIndex(storage.Array, index);
        if (JsRuntime.Truthy(writeBack))
        {
            var value = UnsafeModule.ReadStorage(storage.Window!, offset, storage.Input, item, raw: true);
            if (storage.Array == null) JsRuntime.InvokeMethod1(storage.Source, "set", value);
            else JsRuntime.SetIndex(storage.Array, index, value);
        }
        else UnsafeModule.WriteStorage(storage.Window!, offset, storage.Input, item, raw: true);
        return null;
    }

    internal static MemoryRegion Retain(object target)
    {
        var region = FindOrPin(target);
        region.Holders++;
        return region;
    }

    internal static void Release(MemoryRegion region)
    {
        region.Holders--;
        ReleaseUnused(region);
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
