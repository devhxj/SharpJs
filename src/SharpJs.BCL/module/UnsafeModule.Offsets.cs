using SharpJs.BCL.Contracts;

namespace SharpJs.BCL;

internal static partial class UnsafeModule
{
    [Jazor(Op.Inline, "generic<1> bool System.Runtime.CompilerServices.Unsafe::IsNullRef(T&)", "__arg1 == null",
        DifferentialCase = "BinaryExamples.Offsets")]
    public static extern bool IsNullRef(object? address);

    /// <summary>两个引用只有在同一存储中才具有可观察的相对偏移。不同 JS 对象间没有可减的线性地址。</summary>
    [Jazor(Op.Import, "generic<1> native int System.Runtime.CompilerServices.Unsafe::ByteOffset(T&, T&)",
        Context = ImportContext.BinaryStorage, DifferentialCase = "BinaryExamples.Offsets")]
    public static int ByteOffset(object? origin, object? target, BinaryLayout element)
    {
        if (JsRuntime.StrictEquals(origin, target)) return 0;
        var a = Locate(origin, element);
        var b = Locate(target, element);
        if (!JsRuntime.StrictEquals(a.Source, b.Source))
            throw new NotSupportedException("Cannot subtract addresses in separate storage.");
        return b.Offset - a.Offset;
    }

    [Jazor(Op.Import, "generic<1> bool System.Runtime.CompilerServices.Unsafe::AreSame(T&, T&)",
        Context = ImportContext.BinaryStorage, DifferentialCase = "BinaryExamples.Offsets")]
    public static bool AreSame(object? left, object? right, BinaryLayout element)
    {
        if (JsRuntime.StrictEquals(left, right)) return true;
        if (JsRuntime.IsNullish(left) || JsRuntime.IsNullish(right)) return false;
        var a = Locate(left, element);
        var b = Locate(right, element);
        return JsRuntime.StrictEquals(a.Source, b.Source) && a.Offset == b.Offset;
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

    [Jazor(Op.Import, "generic<1> T& System.Runtime.CompilerServices.Unsafe::Add(T&, int32)",
        Context = ImportContext.BinaryStorage, DifferentialCase = "BinaryExamples.Offsets")]
    [Jazor(Op.Import, "generic<1> T& System.Runtime.CompilerServices.Unsafe::Add(T&, native int)",
        Context = ImportContext.BinaryStorage, DifferentialCase = "BinaryExamples.Offsets")]
    [Jazor(Op.Import, "generic<1> T& System.Runtime.CompilerServices.Unsafe::Add(T&, native uint)",
        Context = ImportContext.BinaryStorage, DifferentialCase = "BinaryExamples.Offsets")]
    public static object? Add(object? source, int index, BinaryLayout element)
        => AddByteOffset(source, checked(index * element.Size), element);
}
