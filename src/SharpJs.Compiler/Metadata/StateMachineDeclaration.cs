using System.Reflection.Metadata;
using System.Runtime.CompilerServices;

namespace SharpJs.Compiler.Metadata;

/// <summary>从入口方法的特性解析当前映像内的状态机定义，供可达性、结构恢复和模块清理共用。</summary>
/// <remarks>仅凭返回类型不能省略构造器。特性冲突、记录损坏或指向其他声明类型时，保留显式协议。</remarks>
internal readonly record struct StateMachineDeclaration(StateMachineKind Kind, TypeDefinitionHandle Type)
{
    internal static StateMachineDeclaration? Read(LoadedAssembly assembly, MethodDefinitionHandle method, TypeNameFormatter formatter)
    {
        var metadata = assembly.Metadata;
        var definition = metadata.GetMethodDefinition(method);
        StateMachineDeclaration? result = null;
        foreach (var handle in definition.GetCustomAttributes())
        {
            var attribute = metadata.GetCustomAttribute(handle);
            StateMachineKind? kind = assembly.AttributeTypeName(attribute.Constructor) switch
            {
                "System.Runtime.CompilerServices." + nameof(AsyncStateMachineAttribute) => StateMachineKind.Async,
                "System.Runtime.CompilerServices." + nameof(IteratorStateMachineAttribute) => StateMachineKind.Iterator,
                "System.Runtime.CompilerServices." + nameof(AsyncIteratorStateMachineAttribute) => StateMachineKind.AsyncIterator,
                _ => null
            };
            if (kind == null) continue;
            if (result != null) return null;
            try
            {
                var arguments = attribute.DecodeValue(new AttributeTypes(assembly, formatter)).FixedArguments;
                if (arguments is not [{ Value: TypeInfo { Owner: var owner, Handle: { Kind: HandleKind.TypeDefinition } type } }] ||
                    owner != assembly || metadata.GetTypeDefinition((TypeDefinitionHandle)type).GetDeclaringType() != definition.GetDeclaringType())
                    return null;
                result = new(kind.Value, (TypeDefinitionHandle)type);
            }
            catch (BadImageFormatException)
            {
                return null;
            }
        }
        return result;
    }
}
