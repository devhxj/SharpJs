using System.Reflection;

namespace Differential;

/// <summary>
/// Input contract for one observation. Keep only declaration handles and primitive tags so neither the
/// collectible assembly nor any reference result crosses into the Node execution plan.
/// </summary>
internal sealed record StepBinding(int MemberToken, string ReturnTag, bool IsAsync, string[] ParameterTags)
{
    public static StepBinding From(FieldInfo field) => new(field.MetadataToken, Tag(field.FieldType), false, []);

    public static StepBinding From(MethodInfo method)
    {
        var type = method.ReturnType;
        var async = type == typeof(Task) || type == typeof(ValueTask);
        if (async) type = typeof(void);
        else if (type.IsGenericType &&
                 (type.GetGenericTypeDefinition() == typeof(Task<>) || type.GetGenericTypeDefinition() == typeof(ValueTask<>)))
        {
            async = true;
            type = type.GetGenericArguments()[0];
        }
        return new(method.MetadataToken, Tag(type), async, method.GetParameters().Select(p => Tag(p.ParameterType)).ToArray());
    }

    private static string Tag(Type type)
    {
        if (type == typeof(void)) return "void";
        type = Nullable.GetUnderlyingType(type) ?? type;
        if (type == typeof(nint)) return "nint";
        if (type == typeof(nuint)) return "nuint";
        if (type == typeof(Int128)) return "int128";
        if (type == typeof(UInt128)) return "uint128";
        return Type.GetTypeCode(type) switch
        {
            TypeCode.Boolean => "bool",
            TypeCode.Char => "char",
            TypeCode.SByte => "int8",
            TypeCode.Byte => "uint8",
            TypeCode.Int16 => "int16",
            TypeCode.UInt16 => "uint16",
            TypeCode.Int32 => "int32",
            TypeCode.UInt32 => "uint32",
            TypeCode.Int64 => "int64",
            TypeCode.UInt64 => "uint64",
            TypeCode.Single => "float32",
            TypeCode.Double => "float64",
            TypeCode.Decimal => "decimal",
            TypeCode.String => "string",
            _ => "unsupported:" + type.FullName,
        };
    }
}
