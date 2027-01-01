using SharpJs.BCL.Contracts;

namespace SharpJs.BCL;

internal static partial class UnsafeModule
{
    [Jazor(Op.Inline, "generic<1> bool System.Runtime.CompilerServices.Unsafe::IsNullRef(T&)", "__arg1 == null",
        DifferentialCase = "BinaryExamples.Offsets")]
    public static extern bool IsNullRef(object? address);

    /// <summary>沿内部指针的声明链比较位置。不同帧内同名局部仍由各自的引用单元区分。</summary>
    /// <remarks>编译器按此操作的可达性决定是否登记存储身份。字段只比较声明路径，不读字段值。
    /// 数组、原生地址和重解释的字节偏移已经由 Locate 还原。</remarks>
    [Jazor(Op.Import, RuntimeOp.SameStorage)]
    public static bool SameStorage(object? left, object? right)
    {
        while (!JsRuntime.StrictEquals(left, right))
        {
            var a = MetadataModule.Read(left);
            var b = MetadataModule.Read(right);
            // 外层字段名相同后，所有者本身也可能是经过 Add 或 As 的内部指针。
            // 归一后比较它们的偏移，不能调用 getter 创建两个不同的临时视图。
            if ((AliasOf(a) ?? AliasOf(b)) is { } alias)
                return Distance(left, right, alias.Input) == 0;
            // 结构体实例方法接收的是原位写回的存储对象。与 ref 实参比较时，只借用对方的
            // 托管结构体位置，不比较其中的字段。普通对象和来自外部的 get 属性均不参与。
            if (a.StorageOwner is { } first && a.FieldName is null)
                return RuntimeModule.IsReference(right) && JsRuntime.StrictEquals(first, JsRuntime.GetRef<object?>(right));
            if (b.StorageOwner is { } second && b.FieldName is null)
                return RuntimeModule.IsReference(left) && JsRuntime.StrictEquals(second, JsRuntime.GetRef<object?>(left));
            if (JsRuntime.IsNullish(a.FieldName))
            {
                // 指向结构体数组元素的内部地址经过 ref 形参后可能保留在两份引用单元中。
                // 只查看运行时创建的单元，避免把业务对象上的同名属性当成位置。
                if (!RuntimeModule.IsReference(left) || !RuntimeModule.IsReference(right)) return false;
                var array = JsRuntime.Get(left, "$arr");
                return JsRuntime.IsNotNullish(array) && JsRuntime.StrictEquals(array, JsRuntime.Get(right, "$arr")) &&
                    JsRuntime.GetInt32(left, "$index") == JsRuntime.GetInt32(right, "$index");
            }
            if (!JsRuntime.StrictEquals(a.FieldName, b.FieldName)) return false;
            left = a.StorageOwner;
            right = b.StorageOwner;
        }
        return true;
    }

    // Locate 把数组地址归一到缓冲区和偏移，而结构体 this 持有正在原位修改的实例。
    // 仅当地址正好落在托管值数组的元素起点时比较该实例。不能解引用越界或未对齐的别名。
    private static bool ReceiverAt(object? source, ReinterpretedAddress position)
    {
        if (position.Array is not { } array || !MetadataModule.Read(array).CopyElements) return false;
        var info = MetadataModule.Read(source);
        if (info.FieldName != null || info.StorageOwner is not { } receiver) return false;
        int size = position.Input.Size;
        if (position.Offset < 0 || position.Offset % size != 0) return false;
        int index = position.Offset / size;
        return index < JsRuntime.Length(array) && JsRuntime.StrictEquals(receiver, JsRuntime.GetIndex(array, index));
    }

    /// <summary>同一存储按字节计差。互不关联的 JS 对象没有可相减的线性地址。</summary>
    private static int? Distance(object? origin, object? target, BinaryLayout element)
    {
        if (JsRuntime.StrictEquals(origin, target)) return 0;
        var a = Locate(origin, element);
        var b = Locate(target, element);
        if (SameStorage(a.Source, b.Source)) return b.Offset - a.Offset;
        if (ReceiverAt(a.Source, b) || ReceiverAt(b.Source, a)) return 0;
        return null;
    }

    [Jazor(Op.Import, "generic<1> native int System.Runtime.CompilerServices.Unsafe::ByteOffset(T&, T&)",
        Context = ImportContext.BinaryStorage, DifferentialCase = "BinaryExamples.Offsets")]
    public static int ByteOffset(object? origin, object? target, BinaryLayout element) =>
        Distance(origin, target, element) ??
            throw new NotSupportedException("Cannot subtract addresses in separate storage.");

    [Jazor(Op.Import, "generic<1> bool System.Runtime.CompilerServices.Unsafe::AreSame(T&, T&)",
        Context = ImportContext.BinaryStorage, DifferentialCase = "BinaryExamples.Offsets")]
    public static bool AreSame(object? left, object? right, BinaryLayout element)
    {
        if (JsRuntime.IsNullish(left) || JsRuntime.IsNullish(right)) return JsRuntime.StrictEquals(left, right);
        return Distance(left, right, element) == 0;
    }

    [Jazor(Op.Import, "generic<1> bool System.Runtime.CompilerServices.Unsafe::IsAddressLessThan(T&, T&)",
        Context = ImportContext.BinaryStorage, DifferentialCase = "BinaryExamples.Offsets")]
    public static bool LessThan(object? left, object? right, BinaryLayout element)
        => ByteOffset(left, right, element) > 0;

    [Jazor(Op.Import, "generic<1> bool System.Runtime.CompilerServices.Unsafe::IsAddressGreaterThan(T&, T&)",
        Context = ImportContext.BinaryStorage, DifferentialCase = "BinaryExamples.Offsets")]
    public static bool GreaterThan(object? left, object? right, BinaryLayout element)
        => ByteOffset(left, right, element) < 0;

    [Jazor(Op.Import, "generic<1> T& System.Runtime.CompilerServices.Unsafe::AddByteOffset(T&, native int)",
        Context = ImportContext.BinaryStorage, DifferentialCase = "BinaryExamples.Offsets")]
    [Jazor(Op.Import, "generic<1> T& System.Runtime.CompilerServices.Unsafe::AddByteOffset(T&, native uint)",
        Context = ImportContext.BinaryStorage, DifferentialCase = "BinaryExamples.Offsets")]
    public static object? AddByteOffset(object? source, int bytes, BinaryLayout element)
        => bytes == 0 ? source : Reference(At(Locate(source, element), bytes, element));

    [Jazor(Op.Import, "generic<1> T& System.Runtime.CompilerServices.Unsafe::SubtractByteOffset(T&, native int)",
        Context = ImportContext.BinaryStorage, DifferentialCase = "MemoryWindows.Backward")]
    [Jazor(Op.Import, "generic<1> T& System.Runtime.CompilerServices.Unsafe::SubtractByteOffset(T&, native uint)",
        Context = ImportContext.BinaryStorage, DifferentialCase = "MemoryWindows.Backward")]
    public static object? SubtractByteOffset(object? source, int bytes, BinaryLayout element) =>
        AddByteOffset(source, -bytes, element);

    [Jazor(Op.Import, "generic<1> T& System.Runtime.CompilerServices.Unsafe::Subtract(T&, int32)",
        DifferentialCase = "MemoryWindows.Backward")]
    [Jazor(Op.Import, "generic<1> T& System.Runtime.CompilerServices.Unsafe::Subtract(T&, native int)",
        DifferentialCase = "MemoryWindows.Backward")]
    [Jazor(Op.Import, "generic<1> T& System.Runtime.CompilerServices.Unsafe::Subtract(T&, native uint)",
        DifferentialCase = "MemoryWindows.Backward")]
    public static object? Subtract(object? source, int index) => Add(source, -index);

    /// <summary>移动的是同一种 T 的元素位置。数组可以包含引用，不要求元素能按字节序列化。</summary>
    /// <remarks>已重解释的窗口由目标布局决定步长。取数组末尾的下一个位置是合法的，
    /// 不能在取址时读取元素或要求索引仍在当前窗口内。</remarks>
    [Jazor(Op.Import, "generic<1> T& System.Runtime.CompilerServices.Unsafe::Add(T&, int32)",
        DifferentialCase = "BinaryExamples.Offsets")]
    [Jazor(Op.Import, "generic<1> T& System.Runtime.CompilerServices.Unsafe::Add(T&, native int)",
        DifferentialCase = "BinaryExamples.Offsets")]
    [Jazor(Op.Import, "generic<1> T& System.Runtime.CompilerServices.Unsafe::Add(T&, native uint)",
        DifferentialCase = "BinaryExamples.Offsets")]
    public static object? Add(object? source, int index)
    {
        if (index == 0) return source;
        var layout = MetadataModule.Read(RuntimeModule.EnsureNotNull(source));
        if (AliasOf(layout) is { } alias)
            return Reference(At(alias, checked(index * alias.Output.Size), alias.Output));
        if (layout.NativeAddress is { } pointer)
            return MemoryModule.MemoryReference(JsRuntime.RawNumber(JsRuntime.IntegerValue(pointer) +
                checked(index * layout.ByteStride)), layout.ByteStride, layout.MemoryFormat!);
        var array = JsRuntime.Get(source, "$arr");
        if (JsRuntime.IsNullish(array)) throw new NotSupportedException("Expected a contiguous managed reference.");
        return ArrayModule.ElementRef(array, JsRuntime.GetInt32(source, "$index") + index, false, RuntimeModule.IsString(array));
    }
}
