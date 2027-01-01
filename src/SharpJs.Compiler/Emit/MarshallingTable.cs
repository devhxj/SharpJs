using System.Reflection.Metadata;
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
    internal StructProjection.Layout? Structure { get; init; }
    internal StructProjection.Layout? StructLayout => Structure ?? NullableValue?.Structure;
    internal EnumProjection? TextEnum { get; init; }
    internal ValueKind EnumStorage { get; init; }
    /// <summary>仅表示元素必须转换的向量。零拷贝入站验证由 InboundArray 单独描述。</summary>
    internal MarshalSpec? ArrayElement { get; init; }
    internal IrArrayLayout? InboundArray { get; init; }
    internal MarshalSpec? PromiseResult { get; init; }
    internal MarshalSpec? IteratorElement { get; init; }
    internal MarshalSpec? NullableValue { get; init; }
    internal bool StoresBoundaryValue { get; init; }
    // 基元向量由 TypedArray 表达位宽及符号。Nullable<T> 需要容纳 null，存储在普通
    // Array 中。若 T 需要边界转换，必须逐元素转换，不能借用非空向量的位模式。
    internal bool ProjectsArrayElement => Kind == ValueKind.Decimal || TextEnum != null || Structure != null || ArrayElement != null ||
        NullableValue != null;
    internal bool TracksArrays => ArrayElement != null || StructLayout?.TracksArrays == true;
    internal bool NeedsInbound => NeedsBoundaryWrapper || InboundArray != null || Kind == ValueKind.Decimal || NullableValue?.NeedsInbound == true;
    internal bool ProjectsValue => NeedsBoundaryWrapper || Kind == ValueKind.Boolean;
}

/// <summary>把已解码的签名映射为 JS 边界转换和对应的 TypeScript 类型。</summary>
public static class MarshallingTable
{
    internal const string DecimalTuple = "readonly [lo: number, mid: number, hi: number, flags: number]";

    // 入站允许只有四个字的 JSON 数据。出站总是已经构造的只读数组，公开按十进制数值比较的方法。
    internal const string DecimalValue = DecimalTuple + " & { equals(other: readonly number[]): boolean }";

    /// <summary>只在签名已闭合时判定枚举值域。内部槽与算术继续使用整数。</summary>
    internal static MarshalSpec Boundary(TypeInfo type, TypeNameFormatter formatter, StructProjection? structs = null)
    {
        if (NullableTypeInfo.TryGetUnderlying(type, out var underlying))
        {
            var inner = Boundary(underlying, formatter, structs);
            return new MarshalSpec(ValueKind.Object, inner.DtsType + " | null", inner.NeedsBoundaryWrapper)
                { NullableValue = inner.NeedsInbound ? inner : null };
        }
        if (TypeShapeInfo.IsSZArray(type, out var element))
        {
            var item = Boundary(element, formatter, structs);
            return item.ProjectsArrayElement
                ? new MarshalSpec(ValueKind.Other, $"Array<{item.DtsType}>", true) { ArrayElement = item }
                : Storage(type, formatter);
        }
        if (type.Args is [var result] && SuspensionShape.Classify(type).Kind == StateMachineKind.Async)
        {
            var projected = Boundary(result, formatter, structs);
            // TagTask 与等待器必须持有同一个 Promise。完成站点负责投影，不能再用 then 包装。
            return new MarshalSpec(ValueKind.Object, $"Promise<{projected.DtsType}>") { PromiseResult = projected };
        }
        if (type.Args is [var itemType] &&
            SuspensionShape.Classify(type).Kind is StateMachineKind.Iterator or StateMachineKind.AsyncIterator)
            return For(type) with { IteratorElement = Boundary(itemType, formatter, structs) };
        if (structs?.Resolve(type, formatter) is { } layout)
            return new MarshalSpec(ValueKind.Other, "unknown", true) { Structure = layout };
        if (formatter.EnumStorage(type) is not { } storage) return For(type);
        return EnumProjection.Read(type, formatter) is { } projection
            ? new MarshalSpec(ValueKind.Other, "string", true) { TextEnum = projection, EnumStorage = For(storage).Kind }
            : For(storage);
    }

    /// <summary>托管存储按枚举的底层整数类型初始化，包括使用文本投影的枚举。Nullable 自身仍以 null 初始化。</summary>
    internal static MarshalSpec Storage(TypeInfo type, TypeNameFormatter formatter) =>
        TypeShapeInfo.IsSZArray(type, out var element) && formatter.EnumStorage(element) is { } storage &&
            PrimitiveStorage.FromType(storage).TypedArray is { } array
            ? new(ValueKind.Other, array) : For(formatter.EnumStorage(type) ?? type);

    /// <summary>公开标量字段是 ES 模块的实时绑定。可变数组仍保留同一份托管存储和引用身份。</summary>
    internal static MarshalSpec Field(TypeInfo type, TypeNameFormatter formatter, bool exported)
    {
        if (!exported) return Storage(type, formatter);
        var scalar = NullableTypeInfo.TryGetUnderlying(type, out var value) ? value : type;
        var spec = formatter.EnumStorage(scalar) != null || TypeShapeInfo.PrimitiveCode(scalar) != default
            ? Boundary(type, formatter) : Storage(type, formatter);
        return spec with { StoresBoundaryValue = spec.NeedsBoundaryWrapper };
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

        return TypeShapeInfo.PrimitiveCode(type) switch
        {
            PrimitiveTypeCode.Void => new MarshalSpec(ValueKind.Void, "void"),
            PrimitiveTypeCode.Boolean => new MarshalSpec(ValueKind.Boolean, "boolean"),
            PrimitiveTypeCode.SByte or PrimitiveTypeCode.Int16 or PrimitiveTypeCode.Int32 => new MarshalSpec(ValueKind.Int32, "number"),
            PrimitiveTypeCode.Byte or PrimitiveTypeCode.UInt16 => new MarshalSpec(ValueKind.UInt32, "number"),
            PrimitiveTypeCode.UInt32 => new MarshalSpec(ValueKind.UInt32, "number", true),
            PrimitiveTypeCode.Int64 => new MarshalSpec(ValueKind.Int64, "bigint"),
            PrimitiveTypeCode.UInt64 => new MarshalSpec(ValueKind.UInt64, "bigint", true),
            PrimitiveTypeCode.IntPtr => new MarshalSpec(ValueKind.NativeInt, "number"),
            PrimitiveTypeCode.UIntPtr => new MarshalSpec(ValueKind.NativeUInt, "number", true),
            PrimitiveTypeCode.Single => new MarshalSpec(ValueKind.Float32, "number"),
            PrimitiveTypeCode.Double => new MarshalSpec(ValueKind.Float64, "number"),
            PrimitiveTypeCode.Char => new MarshalSpec(ValueKind.Char, "string", true),
            PrimitiveTypeCode.String => new MarshalSpec(ValueKind.String, "string"),
            PrimitiveTypeCode.Object => new MarshalSpec(ValueKind.Object, "unknown"),
            _ when SuspensionShape.Classify(type).Kind == StateMachineKind.Async =>
                new MarshalSpec(ValueKind.Object, type.Args is [var result] ? $"Promise<{For(result).DtsType}>" : "Promise<void>"),
            _ when type.DefinitionName == typeof(decimal).FullName && FrameworkAssembly.IsCoreScope(type) =>
                new MarshalSpec(ValueKind.Decimal, DecimalTuple),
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
