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
public sealed record MarshalSpec(ValueKind Kind, string DtsType, string DefaultJsLiteral, bool NeedsBoundaryWrapper = false);

public static class MarshallingTable
{
    public static MarshalSpec For(TypeInfo type)
    {
        if (type.Source == TypeSource.GenericMethodParameter)
            return new MarshalSpec(ValueKind.GenericParameter, "T" + type.GenericParameterIndex, "null");
        if (type.Source == TypeSource.GenericParameter)
            return new MarshalSpec(ValueKind.GenericParameter, "C" + type.GenericParameterIndex, "null");

        return type.Display switch
        {
            "void" => new MarshalSpec(ValueKind.Void, "void", "undefined"),
            "bool" => new MarshalSpec(ValueKind.Boolean, "boolean", "false"),
            "int8" or "int16" or "int32" => new MarshalSpec(ValueKind.Int32, "number", "0"),
            "uint8" or "uint16" or "uint32" => new MarshalSpec(ValueKind.UInt32, "number", "0"),
            "int64" => new MarshalSpec(ValueKind.Int64, "bigint", "0n"),
            "uint64" => new MarshalSpec(ValueKind.UInt64, "bigint", "0n"),
            "native int" or "System.IntPtr" => new MarshalSpec(ValueKind.NativeInt, "bigint", "0n"),
            "native uint" or "System.UIntPtr" => new MarshalSpec(ValueKind.NativeUInt, "bigint", "0n"),
            "float32" => new MarshalSpec(ValueKind.Float32, "number", "0"),
            "float64" => new MarshalSpec(ValueKind.Float64, "number", "0"),
            "char" => new MarshalSpec(ValueKind.Char, "string", "0", NeedsBoundaryWrapper: true),
            "string" => new MarshalSpec(ValueKind.String, "string", "null"),
            "object" => new MarshalSpec(ValueKind.Object, "unknown", "null"),
            "System.Threading.Tasks.Task" => new MarshalSpec(ValueKind.Object, "Promise<void>", "null"),
            _ when type.Display.StartsWith("System.Threading.Tasks.Task<", StringComparison.Ordinal) && type.Args.Length == 1
                => new MarshalSpec(ValueKind.Object, $"Promise<{For(type.Args[0]).DtsType}>", "null"),
            "System.Threading.Tasks.ValueTask" => new MarshalSpec(ValueKind.Object, "Promise<void>", "null"),
            _ when type.Display.StartsWith("System.Threading.Tasks.ValueTask<", StringComparison.Ordinal) && type.Args.Length == 1
                => new MarshalSpec(ValueKind.Object, $"Promise<{For(type.Args[0]).DtsType}>", "null"),
            "System.Decimal" or "decimal" => new MarshalSpec(ValueKind.Object, "unknown", "{ $type: \"System.Decimal\", v: 0n, s: 0 }"),
            _ when type.Display.EndsWith("[]", StringComparison.Ordinal) => MapArray(type),
            _ => new MarshalSpec(ValueKind.Other, "unknown", "null"),
        };
    }

    /// <summary>JS expression converting a boundary argument into the internal representation.</summary>
    public static string WrapInbound(string expr, MarshalSpec spec) => spec.Kind switch
    {
        ValueKind.Char => $"({expr}).charCodeAt(0)",
        ValueKind.Int32 or ValueKind.UInt32 => $"({expr}) | 0",
        ValueKind.Int64 or ValueKind.NativeInt => $"BigInt.asIntN(64, {expr})",
        ValueKind.UInt64 or ValueKind.NativeUInt => $"BigInt.asIntN(64, {expr})",
        ValueKind.Float32 => $"Math.fround({expr})",
        _ => expr,
    };

    /// <summary>JS expression converting an internal value into the module boundary representation.</summary>
    public static string WrapOutbound(string expr, MarshalSpec spec) => spec.Kind switch
    {
        ValueKind.Char => $"String.fromCharCode({expr})",
        ValueKind.UInt32 => $"({expr}) >>> 0",
        ValueKind.UInt64 or ValueKind.NativeUInt => $"BigInt.asUintN(64, {expr})",
        ValueKind.Float32 => $"Math.fround({expr})",
        _ => expr,
    };

    /// <summary>JS expression coercing a value written to a typed static field.</summary>
    public static string CoerceForField(string expr, MarshalSpec spec) => spec.Kind switch
    {
        ValueKind.Int32 or ValueKind.UInt32 => $"{expr} | 0",
        ValueKind.Int64 or ValueKind.NativeInt => $"BigInt.asIntN(64, {expr})",
        ValueKind.UInt64 or ValueKind.NativeUInt => $"BigInt.asIntN(64, {expr})",
        ValueKind.Float32 => $"Math.fround({expr})",
        _ => expr,
    };

    private static MarshalSpec MapArray(TypeInfo type)
    {
        if (type.Args.Length != 1) return new MarshalSpec(ValueKind.Other, "Array<unknown>", "null");
        var elem = type.Args[0].Display;
        return elem switch
        {
            "int8" => new MarshalSpec(ValueKind.Other, "Int8Array", "null"),
            "uint8" => new MarshalSpec(ValueKind.Other, "Uint8Array", "null"),
            "int16" => new MarshalSpec(ValueKind.Other, "Int16Array", "null"),
            "uint16" or "char" => new MarshalSpec(ValueKind.Other, "Uint16Array", "null"),
            "int32" => new MarshalSpec(ValueKind.Other, "Int32Array", "null"),
            "uint32" => new MarshalSpec(ValueKind.Other, "Uint32Array", "null"),
            "int64" or "native int" => new MarshalSpec(ValueKind.Other, "BigInt64Array", "null"),
            "uint64" or "native uint" => new MarshalSpec(ValueKind.Other, "BigUint64Array", "null"),
            "float32" => new MarshalSpec(ValueKind.Other, "Float32Array", "null"),
            "float64" => new MarshalSpec(ValueKind.Other, "Float64Array", "null"),
            _ => new MarshalSpec(ValueKind.Other, $"Array<{For(type.Args[0]).DtsType}>", "null"),
        };
    }
}
