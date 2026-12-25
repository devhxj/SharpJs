using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Emit;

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
public sealed record MarshalSpec(ValueKind Kind, string DtsType, bool NeedsBoundaryWrapper = false);

public static class MarshallingTable
{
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
            "System.Threading.Tasks.Task" => new MarshalSpec(ValueKind.Object, "Promise<void>"),
            _ when type.Display.StartsWith("System.Threading.Tasks.Task<", StringComparison.Ordinal) && type.Args.Length == 1
                => new MarshalSpec(ValueKind.Object, $"Promise<{For(type.Args[0]).DtsType}>"),
            "System.Threading.Tasks.ValueTask" => new MarshalSpec(ValueKind.Object, "Promise<void>"),
            _ when type.Display.StartsWith("System.Threading.Tasks.ValueTask<", StringComparison.Ordinal) && type.Args.Length == 1
                => new MarshalSpec(ValueKind.Object, $"Promise<{For(type.Args[0]).DtsType}>"),
            "System.Decimal" or "decimal" => new MarshalSpec(ValueKind.Decimal, "unknown"),
            _ when type.Display.EndsWith("[]", StringComparison.Ordinal) => MapArray(type),
            _ => new MarshalSpec(ValueKind.Other, "unknown"),
        };
    }

    private static MarshalSpec MapArray(TypeInfo type)
    {
        if (type.Args.Length != 1) return new MarshalSpec(ValueKind.Other, "Array<unknown>");
        var elem = TypeNameFormatter.SignatureName(type.Args[0].Display);
        return elem switch
        {
            "int8" => new MarshalSpec(ValueKind.Other, "Int8Array"),
            "uint8" => new MarshalSpec(ValueKind.Other, "Uint8Array"),
            "int16" => new MarshalSpec(ValueKind.Other, "Int16Array"),
            "uint16" or "char" => new MarshalSpec(ValueKind.Other, "Uint16Array"),
            "int32" => new MarshalSpec(ValueKind.Other, "Int32Array"),
            "uint32" => new MarshalSpec(ValueKind.Other, "Uint32Array"),
            "int64" or "native int" => new MarshalSpec(ValueKind.Other, "BigInt64Array"),
            "uint64" or "native uint" => new MarshalSpec(ValueKind.Other, "BigUint64Array"),
            "float32" => new MarshalSpec(ValueKind.Other, "Float32Array"),
            "float64" => new MarshalSpec(ValueKind.Other, "Float64Array"),
            _ => new MarshalSpec(ValueKind.Other, $"Array<{For(type.Args[0]).DtsType}>"),
        };
    }
}
