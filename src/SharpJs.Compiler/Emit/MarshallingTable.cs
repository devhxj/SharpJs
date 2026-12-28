using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Emit;

/// <summary>表示跨模块边界需要的值转换，同一栈类型可以对应不同的边界表示。</summary>
public enum ValueKind
{
    Void,
    Boolean,
    Int32,
    UInt32,
    Int64,
    UInt64,
    NativeInt,
    NativeUInt,
    Decimal,
    Float32,
    Float64,
    Char,
    String,
    Object,
    GenericParameter,
    Other,
}

/// <summary>
/// Single-source-of-truth boundary contract row derived from GOAL §4.3. Drives default field initializers,
/// JS boundary wrappers, internal stack coercion, and <c>.d.ts</c> rendering.
/// </summary>
public sealed record MarshalSpec(ValueKind Kind, string DtsType, bool NeedsBoundaryWrapper = false)
{
    internal EnumProjection? TextEnum { get; init; }
    internal MarshalSpec? ArrayElement { get; init; }
    internal MarshalSpec? PromiseResult { get; init; }
    internal bool ProjectsEnum => TextEnum != null || ArrayElement != null || PromiseResult != null;
}

/// <summary>把已解码的签名映射为 JS 边界转换和对应的 TypeScript 类型。</summary>
public static class MarshallingTable
{
    /// <summary>只在签名已闭合时判定枚举值域。内部槽与算术继续使用整数。</summary>
    internal static MarshalSpec Boundary(TypeInfo type, TypeNameFormatter formatter)
    {
        if (NullableTypeInfo.TryGetUnderlying(type, out var underlying))
        {
            var inner = Boundary(underlying, formatter);
            return new MarshalSpec(ValueKind.Object, inner.DtsType + " | null", inner.TextEnum != null)
                { TextEnum = inner.TextEnum };
        }
        if (TypeShapeInfo.IsSZArray(type, out var element) && Boundary(element, formatter) is { TextEnum: not null } item)
            return new MarshalSpec(ValueKind.Other, $"Array<{item.DtsType}>", true) { ArrayElement = item };
        if (type.Args is [var result] && SuspensionShape.Classify(type).Kind == StateMachineKind.Async)
        {
            var projected = Boundary(result, formatter);
            return new MarshalSpec(ValueKind.Object, $"Promise<{projected.DtsType}>", projected.ProjectsEnum)
                { PromiseResult = projected.ProjectsEnum ? projected : null };
        }
        if (formatter.EnumStorage(type) is not { } storage) return For(type);
        return EnumProjection.Read(type, formatter) is { } projection
            ? new MarshalSpec(ValueKind.Other, "string", true) { TextEnum = projection }
            : For(storage);
    }

    /// <summary>托管存储按枚举的底层整数类型初始化，包括使用文本投影的枚举。Nullable 自身仍以 null 初始化。</summary>
    internal static MarshalSpec Storage(TypeInfo type, TypeNameFormatter formatter) =>
        For(formatter.EnumStorage(type) ?? type);

    /// <summary>公开标量字段是 ES 模块的实时绑定。可变数组仍保留同一份托管存储和引用身份。</summary>
    internal static MarshalSpec Field(TypeInfo type, TypeNameFormatter formatter, bool exported)
    {
        if (!exported) return Storage(type, formatter);
        var scalar = NullableTypeInfo.TryGetUnderlying(type, out var value) ? value : type;
        return formatter.EnumStorage(scalar) != null ? Boundary(type, formatter) : For(type);
    }

    /// <summary>只对恢复成功的原生生成器声明迭代接口。托管迭代器沿用普通对象边界。</summary>
    internal static string IteratorInterface(SuspensionShape shape) => shape switch
    {
        { Kind: StateMachineKind.AsyncIterator, Reusable: true } => "AsyncIterable",
        { Kind: StateMachineKind.AsyncIterator } => "AsyncIterableIterator",
        { Kind: StateMachineKind.Iterator, Reusable: true } => "Iterable",
        { Kind: StateMachineKind.Iterator } => "IterableIterator",
        _ => throw new ArgumentException("Expected an iterator return type.", nameof(shape))
    };

    /// <summary>从解码后的类型选择边界表示。无法证明映射的类型在声明中保留为 unknown。</summary>
    public static MarshalSpec For(TypeInfo type)
    {
        if (NullableTypeInfo.TryGetUnderlying(type, out var element))
            return new MarshalSpec(ValueKind.Object, For(element).DtsType + " | null");
        if (type.Source == TypeSource.GenericMethodParameter)
            return new MarshalSpec(ValueKind.GenericParameter, "T" + type.GenericParameterIndex);
        if (type.Source == TypeSource.GenericParameter)
            return new MarshalSpec(ValueKind.GenericParameter, "C" + type.GenericParameterIndex);

        return TypeNameFormatter.SignatureName(type.Display) switch
        {
            "void" => new MarshalSpec(ValueKind.Void, "void"),
            "bool" => new MarshalSpec(ValueKind.Boolean, "boolean"),
            "int8" or "int16" or "int32" => new MarshalSpec(ValueKind.Int32, "number"),
            "uint8" or "uint16" or "uint32" => new MarshalSpec(ValueKind.UInt32, "number"),
            "int64" => new MarshalSpec(ValueKind.Int64, "bigint"),
            "uint64" => new MarshalSpec(ValueKind.UInt64, "bigint"),
            "native int" => new MarshalSpec(ValueKind.NativeInt, "bigint"),
            "native uint" => new MarshalSpec(ValueKind.NativeUInt, "bigint"),
            "float32" => new MarshalSpec(ValueKind.Float32, "number"),
            "float64" => new MarshalSpec(ValueKind.Float64, "number"),
            "char" => new MarshalSpec(ValueKind.Char, "string", NeedsBoundaryWrapper: true),
            "string" => new MarshalSpec(ValueKind.String, "string"),
            "object" => new MarshalSpec(ValueKind.Object, "unknown"),
            _ when SuspensionShape.Classify(type).Kind == StateMachineKind.Async =>
                new MarshalSpec(ValueKind.Object, type.Args is [var result] ? $"Promise<{For(result).DtsType}>" : "Promise<void>"),
            "System.Decimal" or "decimal" => new MarshalSpec(ValueKind.Decimal, "unknown"),
            _ when TypeShapeInfo.HasVectorShape(type) => MapArray(type),
            _ => new MarshalSpec(ValueKind.Other, "unknown"),
        };
    }

    private static MarshalSpec MapArray(TypeInfo type)
    {
        if (type.Args.Length != 1) return new MarshalSpec(ValueKind.Other, "Array<unknown>");
        var element = type.Args[0];
        var storage = PrimitiveStorage.FromType(element);
        return new MarshalSpec(ValueKind.Other, storage.TypedArray ?? $"Array<{For(element).DtsType}>");
    }
}
