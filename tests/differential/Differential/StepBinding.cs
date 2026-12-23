using System.Reflection;
using SharpJs.Compiler.Emit;

namespace Differential;

/// <summary>
/// Input contract for one observation. Keep only names and primitive tags so neither the
/// collectible assembly nor any reference result crosses into the Node execution plan.
/// </summary>
internal sealed record StepBinding(string Export, string ReturnTag, bool IsAsync, string[] ParameterTags)
{
    public static StepBinding From(FieldInfo field) => new(ExportName(field), Tag(field.FieldType), false, []);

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
        return new(ExportName(method), Tag(type), async, method.GetParameters().Select(p => Tag(p.ParameterType)).ToArray());
    }

    // Resolve the contract independently of the emitter, including accessor overrides.
    private static string ExportName(MemberInfo member)
    {
        if (Alias(member) is { } name) return name;
        if (member is MethodInfo { IsSpecialName: true } method)
        {
            foreach (var property in method.DeclaringType!.GetProperties(BindingFlags.Static | BindingFlags.Public))
            {
                if (property.GetMethod == method && Alias(property) is { } getter) return "get_" + getter;
                if (property.SetMethod == method && Alias(property) is { } setter) return "set_" + setter;
            }
        }
        return JsNaming.EscapeModuleMember(member.Name);

        static string? Alias(MemberInfo info) => info.CustomAttributes
            .SingleOrDefault(a => a.AttributeType.FullName == "SharpJs.Web.ESNameAttribute")
            ?.ConstructorArguments[0].Value as string;
    }

    private static string Tag(Type type)
    {
        if (type == typeof(void)) return "void";
        if (type == typeof(nint)) return "int64";
        if (type == typeof(nuint)) return "uint64";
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
