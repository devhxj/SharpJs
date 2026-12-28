using System.Reflection;
using System.Reflection.Metadata;
using ICSharpCode.Decompiler.TypeSystem;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Metadata;
using IL = ICSharpCode.Decompiler.IL;

namespace SharpJs.Compiler.Ir;

/// <summary>验证恢复后仍可直接绑定的挂起点和静态字段。无法证明身份时交回显式状态机。</summary>
internal static class StateMachineNativeShape
{
    /// <summary>沿单次写入追溯 Yield 调用。按变量身份拒绝循环定义，允许任意层无副作用的包装。</summary>
    internal static IL.Call? TaskYieldCall(IL.ILInstruction value)
    {
        HashSet<IL.ILVariable>? seen = null;
        while (true)
        {
            while (value is IL.AddressOf address) value = address.Value;
            if (value is IL.Conv conv)
            {
                value = conv.Argument;
                continue;
            }
            IL.ILVariable? variable = value switch
            {
                IL.LdLoca loadAddress => loadAddress.Variable,
                IL.LdLoc load => load.Variable,
                _ => null
            };
            if (variable is { StoreCount: 1 } &&
                variable.StoreInstructions.OfType<IL.StLoc>().SingleOrDefault() is { } store)
            {
                if (!(seen ??= new(ReferenceEqualityComparer.Instance)).Add(variable)) return null;
                value = store.Value;
                continue;
            }
            break;
        }
        return value is IL.Call { Method.Name: nameof(Task.Yield), Arguments.Count: 0 } call &&
            call.Method.DeclaringType?.IsKnownType(KnownTypeCode.Task) == true ? call : null;
    }

    internal static bool TryStaticFieldName(LoadedAssembly? assembly, MethodDefinitionHandle method,
        IField field, out string name)
    {
        name = string.Empty;
        if (assembly is null || !ILSpyImageResolver.Matches(field.ParentModule?.MetadataFile, assembly) ||
            field.MetadataToken.Kind != HandleKind.FieldDefinition) return false;
        var metadata = assembly.Metadata;
        var definition = metadata.GetFieldDefinition((FieldDefinitionHandle)field.MetadataToken);
        if (!definition.Attributes.HasFlag(FieldAttributes.Static)) return false;
        if (definition.Attributes.HasFlag(FieldAttributes.InitOnly) || definition.Attributes.HasFlag(FieldAttributes.Literal))
            return false;
        if (definition.GetDeclaringType() != metadata.GetMethodDefinition(method).GetDeclaringType()) return false;
        if (!field.Type.IsKnownType(KnownTypeCode.Int32)) return false;
        // 字段直接映射为模块变量。显式改名需要完整绑定，不能从 CLR 名称推断。
        foreach (var attributeHandle in definition.GetCustomAttributes())
        {
            var attribute = metadata.GetCustomAttribute(attributeHandle);
            if (assembly.AttributeTypeName(attribute.Constructor) == Bindings.ContractNames.ESNameAttribute)
                return false;
        }
        name = JsNaming.EscapeModuleMember(metadata.GetString(definition.Name));
        return true;
    }
}
