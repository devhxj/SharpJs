using System.Reflection.Metadata;
using System.Runtime.CompilerServices;
using SharpJs.Compiler.Il;

namespace SharpJs.Compiler.Metadata;

/// <summary>从入口方法的特性解析当前映像内的状态机定义，供可达性、结构恢复和模块清理共用。</summary>
/// <remarks>仅凭返回类型不能省略构造器。特性冲突、记录损坏或指向其他声明类型时，保留显式协议。</remarks>
internal readonly record struct StateMachineDeclaration(StateMachineKind Kind, TypeDefinitionHandle Type)
{
    /// <summary>用入口实际构造的嵌套类型闭合 MoveNext 和清理方法。入口的方法实参在状态机中是类型实参。</summary>
    internal Instantiation? CloseIterator(IlMethodBody body, MemberContext members)
    {
        var arity = members.Assembly.Metadata.GetTypeDefinition(Type).GetGenericParameters().Count;
        foreach (var site in body.ReferenceSites)
        {
            if (site.OpCode != ILOpCode.Newobj) continue;
            var owner = members.Method(site.Entity).Parent;
            if (owner.Owner == members.Assembly && owner.Handle == Type && owner.Args.Length == arity &&
                !TypeFacts.IsOpenGeneric(owner.Args))
                return arity == 0 ? Instantiation.Empty : new(owner.Args, []);
        }
        return null;
    }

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
