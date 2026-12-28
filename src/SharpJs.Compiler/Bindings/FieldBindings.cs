using System.Reflection.Metadata;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Bindings;

/// <summary>清单与 IL 消费端共享字段签名。同一字段的读、写和取址分别绑定。</summary>
internal static partial class FieldBindings
{
    internal static string MemberSignature(Metadata.TypeInfo fieldType, string owner, string name)
        => $"{fieldType.Display} {owner}::{name}";

    public static string Signature(string operation, Metadata.TypeInfo fieldType, string owner, string name)
        => $"{operation} {MemberSignature(fieldType, owner, name)}";

    public static bool TryResolve(this BindingTable table, AssemblySet set, LoadedAssembly assembly, EntityHandle handle,
        Instantiation context, TypeNameFormatter formatter, string operation,
        out BindingEntry binding, out Metadata.TypeInfo fieldType, out Access access)
    {
        binding = null!;
        fieldType = Metadata.TypeInfo.Void;
        access = default;
        if (!table.HasFieldBindings || Lookup(operation) is not { } resolved)
            return false;
        access = resolved;

        var reader = assembly.Metadata;
        string owner, name;
        Metadata.TypeInfo parent;
        if (handle.Kind == HandleKind.MemberReference)
        {
            var member = reader.GetMemberReference((MemberReferenceHandle)handle);
            parent = TokenResolver.TypeOf(assembly, member.Parent, formatter, context);
            owner = parent.Display;
            name = reader.GetString(member.Name);
            fieldType = member.DecodeFieldSignature(formatter, new Instantiation(parent.Args, context.MethodArgs));
        }
        else if (handle.Kind == HandleKind.FieldDefinition)
        {
            var field = reader.GetFieldDefinition((FieldDefinitionHandle)handle);
            parent = assembly.DefinitionType(field.GetDeclaringType());
            owner = Naming.TypeWithArgs(parent.Display, context.TypeArgs);
            name = reader.GetString(field.Name);
            fieldType = field.DecodeSignature(formatter, context);
        }
        else return false;
        return table.TryGet(set, parent, Signature(operation, fieldType, owner, name), out binding);
    }
}
