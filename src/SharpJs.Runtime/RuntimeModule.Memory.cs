using SharpJs.Web;
using Text = SharpJs.Web.String;

namespace SharpJs.Runtime;

public static partial class RuntimeModule
{
    // Each address interval belongs to one invocation. Typed views and fixed
    // arrays share the underlying buffer. A finally releases all intervals.
    private static object? _segments;

    [RuntimeIntrinsic(RuntimeOp.MemoryMark)]
    public static int MemoryMark()
    {
        if (_segments == null) _segments = JsRuntime.NewArray();
        return JsRuntime.Length(_segments);
    }

    [RuntimeIntrinsic(RuntimeOp.MemoryRelease)]
    public static void MemoryRelease(int mark) => JsRuntime.SetLength(_segments, mark);

    private static int RegisterBytes(object? bytes)
    {
        int count = MemoryMark();
        var previous = count == 0 ? null : JsRuntime.GetIndex(_segments, count - 1);
        var start = previous == null ? 8 : checked((JsRuntime.GetInt32(previous, "$base") + JsRuntime.Length(previous) + 7) & -8);
        JsRuntime.SetInt32(bytes, "$base", start);
        JsRuntime.SetIndex(_segments, count, bytes);
        return start;
    }

    private static object? BufferAt(int address, int count)
    {
        if (address == 0) throw new NullReferenceException();
        for (int i = MemoryMark() - 1; i >= 0; i--)
        {
            var segment = JsRuntime.GetIndex(_segments, i);
            var start = JsRuntime.GetInt32(segment, "$base");
            if (address >= start && count >= 0 && address - start <= JsRuntime.Length(segment) - count)
                return segment;
        }
        throw new IndexOutOfRangeException();
    }

    private static object ViewConstructor(string tag)
    {
        if (Text.Equal(tag, "System.SByte")) return JsRuntime.Int8View();
        if (Text.Equal(tag, "System.Byte") || Text.Equal(tag, "System.Boolean")) return JsRuntime.Uint8View();
        if (Text.Equal(tag, "System.Int16")) return JsRuntime.Int16View();
        if (Text.Equal(tag, "System.UInt16") || Text.Equal(tag, "System.Char")) return JsRuntime.Uint16View();
        if (Text.Equal(tag, "System.Int32")) return JsRuntime.Int32View();
        if (Text.Equal(tag, "System.UInt32")) return JsRuntime.Uint32View();
        if (Text.Equal(tag, "System.Int64") || Text.Equal(tag, "System.IntPtr")) return JsRuntime.BigInt64View();
        if (Text.Equal(tag, "System.UInt64") || Text.Equal(tag, "System.UIntPtr")) return JsRuntime.BigUint64View();
        if (Text.Equal(tag, "System.Single")) return JsRuntime.Float32View();
        if (Text.Equal(tag, "System.Double")) return JsRuntime.Float64View();
        throw new NotSupportedException(Text.Concat2("Unsupported element type ", tag));
    }

    private static object TypedView(object? pointer, int count, int size, string tag)
    {
        var address = JsRuntime.IntegerValue(pointer);
        var buffer = BufferAt(address, checked(count * size));
        var offset = address - JsRuntime.GetInt32(buffer, "$base");
        return JsRuntime.View(ViewConstructor(tag), buffer, offset, count);
    }

    [RuntimeIntrinsic(RuntimeOp.MemoryLocAlloc)]
    public static object? LocAlloc(object? byteCount)
    {
        var length = JsRuntime.IntegerValue(byteCount);
        if (length < 0 || JsRuntime.ToNumber(byteCount) != length) throw new OverflowException();
        if (length == 0) return BigInt.Zero;
        return BigInt.From(RegisterBytes(JsRuntime.AllocateBytes(length)));
    }

    [RuntimeIntrinsic(RuntimeOp.MemoryLocAllocSpan)]
    public static object? LocAllocSpan(int elementCount, int elementSize, string elementTag)
    {
        if (elementCount < 0) throw new OverflowException();
        var array = JsRuntime.Construct(ViewConstructor(elementTag), elementCount);
        return MakeSpan(array, 0, elementCount, false);
    }

    [RuntimeIntrinsic(RuntimeOp.MemorySpanFromPointer)]
    public static object? SpanFromPointer(object? pointer, int count, int elementSize, string elementTag)
    {
        if (count < 0) throw new ArgumentOutOfRangeException("length");
        if (count == 0) return CreateEmptySpan();
        return MakeSpan(TypedView(pointer, count, elementSize, elementTag), 0, count, false);
    }

    [RuntimeIntrinsic(RuntimeOp.MemorySpanFromReference)]
    public static object? SpanFromReference(object? reference, int count, int elementSize, string elementTag)
    {
        if (count == 0) return CreateEmptySpan();
        var array = JsRuntime.Get(reference, "$arr");
        if (JsRuntime.IsNullish(array)) throw new NotSupportedException("Expected a contiguous managed reference.");
        return SpanFromSlice(array, JsRuntime.GetInt32(reference, "$index"), count);
    }

    [RuntimeIntrinsic(RuntimeOp.MemoryRvaPointer)]
    public static object? RvaPointer(string bytes, int length)
    {
        var data = JsRuntime.AllocateBytes(length);
        for (var i = 0; i < length; i++) JsRuntime.SetIndexInt32(data, i, JsRuntime.CharCodeAt(bytes, i));
        return BigInt.From(RegisterBytes(data));
    }

    [RuntimeIntrinsic(RuntimeOp.MemoryBlockCopy)]
    public static void BlockCopy(object? destination, object? source, object? byteCount)
    {
        int count = JsRuntime.IntegerValue(byteCount);
        if (count == 0) return;
        var from = TypedView(source, count, 1, "System.Byte");
        var to = TypedView(destination, count, 1, "System.Byte");
        var copy = JsRuntime.ArraySlice(from, 0, count);
        for (int i = 0; i < count; i++) JsRuntime.SetIndex(to, i, JsRuntime.GetIndex(copy, i));
    }

    [RuntimeIntrinsic(RuntimeOp.MemoryBlockInit)]
    public static void BlockInit(object? destination, object? value, object? byteCount)
    {
        int count = JsRuntime.IntegerValue(byteCount);
        if (count == 0) return;
        var to = TypedView(destination, count, 1, "System.Byte");
        for (int i = 0; i < count; i++) JsRuntime.SetIndex(to, i, value);
    }

    [RuntimeIntrinsic(RuntimeOp.MemoryPinnedReference)]
    public static object? PinnedReference(object? value)
    {
        if (JsRuntime.IsNullish(value)) return BigInt.Zero;
        if (Text.Equal(JsRuntime.TypeOf(value), "bigint")) return value;
        var cell = GetPinnableReference(value);
        if (JsRuntime.IsNullish(cell)) return BigInt.Zero;
        var array = JsRuntime.Get(cell, "$arr");
        int index = JsRuntime.GetInt32(cell, "$index");
        if (!JsRuntime.IsTypedArray(array)) throw new NotSupportedException("Expected a pinnable array.");
        return BigInt.From(RegisterBytes(JsRuntime.AsBytes(array)) + index * JsRuntime.ElementWidth(array));
    }

    [RuntimeIntrinsic(RuntimeOp.MemoryGetPinnableReference)]
    public static object? GetPinnableReference(object? value)
    {
        if (JsRuntime.IsNullish(value)) return null;
        if (JsRuntime.GetBoolean(value, "$isRef") && JsRuntime.IsNotNullish(JsRuntime.Get(value, "$arr"))) return value;
        var target = Deref(value);
        if (JsRuntime.IsTypedArray(target) || JsRuntime.IsArray(target))
            return JsRuntime.Length(target) == 0 ? null : ElementRef(target, 0, false, false);
        if (IsString(target)) return JsRuntime.Length(target) == 0 ? null : ElementRef(target, 0, false, true);
        return GetSpanLength(target) == 0 ? null : GetSpanItemReference(target, 0);
    }

    [RuntimeIntrinsic(RuntimeOp.MemoryUtf8)]
    public static object? Utf8(string text) => SpanFromArray(JsRuntime.EncodeUtf8(text));

    [RuntimeIntrinsic(RuntimeOp.MemoryMakeRefAny)]
    public static object? MakeRefAny(object? reference, string typeTag)
    {
        if (JsRuntime.IsNullish(reference)) throw new NullReferenceException();
        var typed = JsRuntime.NewObject();
        JsRuntime.Set(typed, "$type", "System.TypedReference");
        JsRuntime.Set(typed, "$ref", reference);
        JsRuntime.Set(typed, "$typeTag", typeTag);
        return typed;
    }

    [RuntimeIntrinsic(RuntimeOp.MemoryRefAnyType)]
    public static object? RefAnyType(object? typedReference)
    {
        if (JsRuntime.IsNullish(typedReference)) throw new NullReferenceException();
        if (!Text.Equal(JsRuntime.GetText(typedReference, "$type"), "System.TypedReference"))
            throw new ArgumentException("Operand must be a TypedReference.", "typedReference");
        return JsRuntime.Get(typedReference, "$typeTag");
    }

    [RuntimeIntrinsic(RuntimeOp.MemoryRefAnyValue)]
    public static object? RefAnyValue(object? typedReference, string expectedTag)
    {
        if (JsRuntime.IsNullish(typedReference)) throw new NullReferenceException();
        var actual = JsRuntime.GetText(typedReference, "$typeTag");
        if (!Text.Equal(actual, expectedTag)) throw new InvalidCastException();
        return JsRuntime.Get(typedReference, "$ref");
    }

    [RuntimeIntrinsic(RuntimeOp.MemoryCallIndirect)]
    public static object? ResolveFunctionPointer(object? pointer, object? receiver = null)
    {
        if (JsRuntime.IsNullish(pointer)) throw new NullReferenceException();
        if (Text.Equal(JsRuntime.TypeOf(pointer), "function")) return pointer;
        var fn = JsRuntime.Get(pointer, "fn");
        if (JsRuntime.IsNullish(fn)) throw new InvalidOperationException("Invalid function pointer.");
        return receiver is null ? fn : JsRuntime.BindReceiver(fn!, receiver);
    }

    [RuntimeIntrinsic(RuntimeOp.MemoryArglist)]
    public static object? CreateArglist(object? arguments, int fixedCount)
    {
        var handle = JsRuntime.NewObject();
        JsRuntime.Set(handle, "$type", "System.RuntimeArgumentHandle");
        JsRuntime.Set(handle, "$args", JsRuntime.IsNullish(arguments) ? JsRuntime.NewArray() : arguments);
        JsRuntime.SetInt32(handle, "$fixed", fixedCount);
        return handle;
    }

    [RuntimeIntrinsic(RuntimeOp.MemoryArgIteratorCreate)]
    public static object? CreateArgIterator(object? handle)
    {
        if (JsRuntime.IsNullish(handle)) throw new ArgumentNullException("arglist");
        var iterator = JsRuntime.NewObject();
        JsRuntime.Set(iterator, "$type", "System.ArgIterator");
        JsRuntime.Set(iterator, "$args", JsRuntime.Get(handle, "$args"));
        JsRuntime.SetInt32(iterator, "$index", JsRuntime.GetInt32(handle, "$fixed"));
        return iterator;
    }

    [RuntimeIntrinsic(RuntimeOp.MemoryArgIteratorNext)]
    public static object? NextArg(object? iterator)
    {
        iterator = Deref(iterator);
        if (JsRuntime.IsNullish(iterator)) throw new NullReferenceException();
        var args = JsRuntime.Get(iterator, "$args");
        var index = JsRuntime.GetInt32(iterator, "$index");
        if (JsRuntime.IsNullish(args) || index >= JsRuntime.Length(args)) throw new ArgumentException("No remaining vararg.");
        var value = JsRuntime.GetIndex(args, index);
        JsRuntime.SetInt32(iterator, "$index", index + 1);
        return value;
    }

    [RuntimeIntrinsic(RuntimeOp.MemoryArgIteratorCount)]
    public static int ArgCount(object? iterator)
    {
        iterator = Deref(iterator);
        if (JsRuntime.IsNullish(iterator)) throw new NullReferenceException();
        var args = JsRuntime.Get(iterator, "$args");
        var length = JsRuntime.IsNullish(args) ? 0 : JsRuntime.Length(args);
        return length - JsRuntime.GetInt32(iterator, "$index");
    }

    [RuntimeIntrinsic(RuntimeOp.MemoryLoad)]
    public static object? MemoryLoad(object? pointer, int size, string tag) =>
        JsRuntime.GetIndex(TypedView(pointer, 1, size, tag), 0);

    [RuntimeIntrinsic(RuntimeOp.MemoryStore)]
    public static void MemoryStore(object? pointer, object? value, int size, string tag) =>
        JsRuntime.SetIndex(TypedView(pointer, 1, size, tag), 0, value);
}
