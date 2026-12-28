using ICSharpCode.Decompiler.Metadata;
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

    internal static bool TryResolve(this BindingTable table, AssemblySet set, FieldSite field, ILOpCode opcode,
        out BindingEntry binding, out Access access)
    {
        binding = null!;
        access = default;
        if (!table.HasFieldBindings || Lookup(opcode.GetDisplayName()) is not { } resolved) return false;
        access = resolved;
        return table.TryGet(set, field.Parent,
            Signature(access.Opcode, field.Type, field.Parent.Display, field.Name), out binding);
    }
}
