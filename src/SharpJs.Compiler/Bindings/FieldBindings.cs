using System.Reflection.Metadata;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Bindings;

/// <summary>清单与 IL 消费端共享字段签名。同一字段的读、写和取址分别绑定。</summary>
internal static class FieldBindings
{
    private const string InstanceRead = "ldfld";
    private const string StaticRead = "ldsfld";

    internal static string ReadOperation(bool isStatic) => isStatic ? StaticRead : InstanceRead;

    private static bool IsFieldOperation(ReadOnlySpan<char> op)
        => op is InstanceRead or StaticRead or "stfld" or "stsfld" or "ldflda" or "ldsflda";

    public static bool IsFieldSignature(string signature)
    {
        var end = signature.IndexOf(' ');
        return end > 0 && IsFieldOperation(signature.AsSpan(0, end));
    }

    internal static string MemberSignature(Metadata.TypeInfo fieldType, string owner, string name)
        => $"{fieldType.Display} {owner}::{name}";

    public static string Signature(string operation, Metadata.TypeInfo fieldType, string owner, string name)
        => $"{operation} {MemberSignature(fieldType, owner, name)}";

    public static bool TryResolve(this BindingTable table, LoadedAssembly assembly, EntityHandle handle,
        Instantiation context, TypeNameFormatter formatter, string operation,
        out BindingEntry binding, out Metadata.TypeInfo fieldType)
    {
        binding = null!;
        fieldType = Metadata.TypeInfo.Void;
        if (!table.HasFieldBindings || !IsFieldOperation(operation))
            return false;

        var reader = assembly.Metadata;
        string owner, name;
        if (handle.Kind == HandleKind.MemberReference)
        {
            var member = reader.GetMemberReference((MemberReferenceHandle)handle);
            var parent = TokenResolver.TypeOf(assembly, member.Parent, formatter, context);
            owner = parent.Display;
            name = reader.GetString(member.Name);
            fieldType = member.DecodeFieldSignature(formatter, new Instantiation(parent.Args, context.MethodArgs));
        }
        else if (handle.Kind == HandleKind.FieldDefinition)
        {
            var field = reader.GetFieldDefinition((FieldDefinitionHandle)handle);
            owner = Naming.TypeWithArgs(assembly.TypeName(field.GetDeclaringType()), context.TypeArgs);
            name = reader.GetString(field.Name);
            fieldType = field.DecodeSignature(formatter, context);
        }
        else return false;
        return table.TryGet(Signature(operation, fieldType, owner, name), out binding);
    }
}
