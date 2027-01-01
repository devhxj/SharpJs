using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

internal static partial class UnsafeModule
{
    [Jazor(Op.Inline, "generic<1> T& System.Runtime.CompilerServices.Unsafe::NullRef()", "null",
        DifferentialCase = "MemoryWindows.Alias")]
    public static extern object? NullRef();

    // 相同闭合窗口的 BitCast 只复制不可变的窗口描述。禁止对元素类型不同的窗口作该推断。
    [Jazor(Op.Inline, "generic<2> System.ReadOnlySpan<T> System.Runtime.CompilerServices.Unsafe::BitCast(System.ReadOnlySpan<T>)",
        "__arg1", DifferentialCase = "MemoryWindows.Alias")]
    [Jazor(Op.Inline, "generic<2> System.Span<T> System.Runtime.CompilerServices.Unsafe::BitCast(System.Span<T>)",
        "__arg1", DifferentialCase = "MemoryWindows.Alias")]
    public static extern object? IdentitySpan(object? span);

    // 调用者已保证引用类型正确。VM 不检查类型，也不解箱或复制实参。
    [Jazor(Op.Inline, "generic<1> T System.Runtime.CompilerServices.Unsafe::As(object)", "__arg1",
        DifferentialCase = "ApplicationState.Identity")]
    public static extern object? AsReference(object? value);

    // 两个 VM 内建操作只改变静态契约。即使 SkipInit 不写入，取址表达式仍可能抛出或有副作用。
    [Jazor(Op.Inline, "generic<1> T& System.Runtime.CompilerServices.Unsafe::AsRef(T&)", "__arg1",
        DifferentialCase = "ReferenceStorage.AsRef")]
    public static extern object? AsRef(object? address);

    [Jazor(Op.Inline, "generic<1> void System.Runtime.CompilerServices.Unsafe::SkipInit(T&)", "void __arg1",
        DifferentialCase = "ReferenceStorage.SkipInit")]
    public static extern void SkipInit(object? address);

    /// <summary>在同一地址上按另一种元素布局读写。取址时不读取源，保留后续别名修改。</summary>
    /// <remarks>数组和原生地址共享底层字节。局部或字段经原有托管引用读写，只能访问该值自身的字节。</remarks>
    [Jazor(Op.Import, "generic<2> TTo& System.Runtime.CompilerServices.Unsafe::As(TFrom&)",
        Context = ImportContext.ReferenceStorage, DifferentialCase = "ReferenceStorage.Reinterpret")]
    public static object? Reinterpret(object? source, BinaryLayout input, BinaryLayout output)
    {
        if (JsRuntime.IsNullish(source)) return source;
        return Reference(At(Locate(source, input), 0, output));
    }

    /// <summary>借用的结构体视图通过属性读写原位置。方法内对 this 再取址时仍使用这段窗口。</summary>
    private static ReinterpretedAddress? AliasOf(ManagedLayout info, ReferenceLocation? location) =>
        info.Alias ?? (location is { FieldName: null, Owner: { } owner } ? MetadataModule.Read(owner).Alias : null);

    /// <summary>将多层重解释合并到原始存储。仅在读写时查值，取址允许位于数组末尾的下一个位置。</summary>
    private static ReinterpretedAddress Locate(object? source, BinaryLayout input)
    {
        if (JsRuntime.IsNullish(source)) throw new NullReferenceException();
        var info = MetadataModule.Read(source);
        if (AliasOf(info, RuntimeModule.Location(source)) is { } alias) return alias;
        var state = new ReinterpretedAddress { Source = source, Input = input, Output = input, Offset = 0 };
        if (info.NativeAddress != null)
        {
            int pointer = JsRuntime.IntegerValue(info.NativeAddress);
            var region = MemoryModule.BufferAt(pointer, 0);
            state.Window = region.Window;
            state.Source = Identity(region.Window);
            state.Offset = pointer - region.Start;
            state.NativeBase = region.Start;
            return state;
        }
        var array = JsRuntime.Get(source, "$arr");
        if (JsRuntime.IsNullish(array)) return state;
        int index = JsRuntime.GetInt32(source, "$index");
        if (MetadataModule.Read(array).Alias is { } view) return At(view, index * view.Output.Size, input);
        state.Array = array;
        state.Source = array;
        state.Offset = index * input.Size;
        if (JsRuntime.IsBufferView(array))
        {
            state.Offset += JsRuntime.ByteOffset(array);
            state.Source = Identity(array);
            state.Window = JsRuntime.BufferWindow(ArrayModule.ByteStorage(array));
        }
        return state;
    }

    // nint 和 nuint 的字节缓存与原 number 缓冲区共享地址身份。long 和 ulong 直接使用 BigInt 视图。
    internal static object Identity(object? view) => JsRuntime.BufferOf(ArrayModule.NumberElements(view) ?? view);

    internal static ReinterpretedAddress At(ReinterpretedAddress origin, int delta, BinaryLayout output) => new()
    {
        Source = origin.Source, Array = origin.Array, Window = origin.Window, NativeBase = origin.NativeBase,
        Offset = origin.Offset + delta, Input = origin.Input, Output = output
    };

    internal static unsafe object? Reference(ReinterpretedAddress state)
    {
        var cell = RuntimeModule.CreateReference(null, null);
        MetadataModule.Define(cell).Alias = state;
        if (state.NativeBase > 0) MetadataModule.Define(cell).NativeAddress = JsRuntime.RawNumber(state.NativeBase + state.Offset);
        JsRuntime.Set(cell, "get", JsRuntime.BindReceiver(JsRuntime.Function(&ReadAlias), cell));
        JsRuntime.Set(cell, "set", JsRuntime.BindReceiver(JsRuntime.Function(&WriteAlias), cell));
        return cell;
    }

    private static object? ReadAlias(object? address)
        => Borrow(MetadataModule.Read(address).Alias!);

    private static object? Borrow(ReinterpretedAddress state)
    {
        if (state.Output.Format != null) return Transfer(state, null, false);
        // ldflda 和结构体实例方法借用可变的 this。只对按值读取（ldobj）使用常规复制。
        var result = JsRuntime.Invoke1(state.Output.Create, null);
        AttachFields(result, state);
        return result;
    }

    private static void WriteAlias(object? address, object? value)
        => Transfer(MetadataModule.Read(address).Alias!, value, true);

    private static void AttachFields(object? result, ReinterpretedAddress state)
    {
        MetadataModule.Define(result).Alias = state;
        if (state.Output.Tuple) result = ValueTupleModule.TupleItems(result);
        var fields = state.Output.Fields!;
        for (int i = 0; i < fields.Length; i++)
        {
            var field = fields[i];
            var child = At(state, field.Offset, field.Storage);
            if (field.Storage.Format == null)
                AttachFields(JsRuntime.Get(result, field.Name), child);
            else
            {
                var cell = Reference(child);
                JsRuntime.DefineStorageField(result, field.Name, JsRuntime.Get(cell, "get")!, JsRuntime.Get(cell, "set")!);
            }
        }
    }

    /// <summary>一次访问可以跨过多个原始元素。普通 JS 数组按需投影覆盖的元素，写回保留窗口两侧的字段。</summary>
    internal static object? Transfer(ReinterpretedAddress state, object? value, bool write)
    {
        if (state.Window != null)
        {
            if (!write) return ReadStorage(state.Window, state.Offset, state.Output);
            WriteStorage(state.Window, state.Offset, state.Output, value);
            return null;
        }
        var view = Snapshot(state, state.Offset, state.Output.Size, write);
        int size = state.Input.Size;
        int start = state.Offset % size;
        if (!write) return ReadStorage(view, start, state.Output, raw: true);
        WriteStorage(view, start, state.Output, value, raw: true);
        int first = state.Offset / size;
        int count = (start + state.Output.Size + size - 1) / size;
        var array = state.Array;
        bool scalar = JsRuntime.IsNullish(array);
        for (int i = 0; i < count; i++)
        {
            var item = ReadStorage(view, i * size, state.Input, raw: true);
            if (scalar) JsRuntime.InvokeMethod1(state.Source, "set", item);
            else ArrayModule.WriteElement(array, first + i, MetadataModule.Read(array).CopyElements, item);
        }
        return null;
    }

    /// <summary>一次收集字节区间覆盖的完整源元素。临时视图不关联固定地址，可直接读写原始位。</summary>
    private static object Snapshot(ReinterpretedAddress state, int offset, int length, bool write)
    {
        int size = state.Input.Size;
        int first = offset / size;
        int count = (offset % size + length + size - 1) / size;
        var array = state.Array;
        bool scalar = JsRuntime.IsNullish(array);
        bool text = JsRuntime.Equal(JsRuntime.TypeOf(array), "string");
        if (offset < 0 || first + count > (scalar ? 1 : JsRuntime.Length(array)))
            throw new IndexOutOfRangeException();
        if (write && text) throw new NotSupportedException("ReadOnlySpan<char> is read-only.");
        var view = TemporaryWindow(count * size);
        for (int i = 0; i < count; i++)
        {
            var source = scalar ? RuntimeModule.Deref(state.Source) : ArrayModule.ReadElement(array, first + i, text);
            WriteStorage(view, i * size, state.Input, source, raw: true);
        }
        return view;
    }
}

/// <summary>重解释引用持有的原地址和两端的存储布局。可跨多次读写，不能缓存标量值。</summary>
internal sealed class ReinterpretedAddress : IShapeObject
{
    public object? Source { get; set; }
    public object? Array { get; set; }
    public int NativeBase { get; set; }
    public BinaryLayout Input { get; set; } = null!;
    public BinaryLayout Output { get; set; } = null!;
    public object? Window { get; set; }
    public int Offset { get; set; }
}
