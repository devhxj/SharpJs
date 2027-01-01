using System.Reflection.Metadata;
using System.Runtime.CompilerServices;
using SharpJs.Compiler.Dispatching;

namespace SharpJs.Compiler.Metadata;

/// <summary>从入口方法的特性解析当前映像内的状态机定义，供可达性、结构恢复和模块清理共用。</summary>
/// <remarks>仅凭返回类型不能省略构造器。特性冲突、记录损坏或指向其他声明类型时，保留显式协议。</remarks>
internal readonly record struct StateMachineDeclaration(StateMachineKind Kind, TypeDefinitionHandle Type)
{
    /// <summary>由入口的 newobj 绑定填入。MoveNext 和清理方法共享状态机的类型实参。</summary>
    internal Instantiation? Instance { get; init; }

    /// <summary>只接受特性指向的完整闭合构造。入口的方法实参在状态机中是类型实参。</summary>
    internal Instantiation? CloseIterator(LoadedAssembly assembly, MethodDispatch.Owner constructor)
    {
        if (Kind == StateMachineKind.Async || constructor.Assembly != assembly || constructor.Type != Type) return null;
        var args = constructor.Inst.TypeArgs;
        return constructor.Definition.GetGenericParameters().Count == args.Length && !TypeFacts.IsOpenGeneric(args)
            ? constructor.Inst : null;
    }

    private static readonly Dictionary<string, StateMachineKind> Kinds = new(StringComparer.Ordinal)
    {
        [typeof(AsyncStateMachineAttribute).FullName!] = StateMachineKind.Async,
        [typeof(IteratorStateMachineAttribute).FullName!] = StateMachineKind.Iterator,
        [typeof(AsyncIteratorStateMachineAttribute).FullName!] = StateMachineKind.AsyncIterator
    };

    /// <summary>判断映像是否可能需要状态机变换。这里只选择 ILSpy 的主模块，具体入口仍由 Read 核实。</summary>
    internal static bool HasCandidates(LoadedAssembly assembly)
    {
        foreach (var handle in assembly.Metadata.CustomAttributes)
        {
            var attribute = assembly.Metadata.GetCustomAttribute(handle);
            if (attribute.Parent.Kind == HandleKind.MethodDefinition &&
                Kinds.ContainsKey(assembly.AttributeTypeName(attribute.Constructor))) return true;
        }
        return false;
    }

    internal static StateMachineDeclaration? Read(LoadedAssembly assembly, MethodDefinitionHandle method, TypeNameFormatter formatter)
    {
        var metadata = assembly.Metadata;
        var definition = metadata.GetMethodDefinition(method);
        StateMachineDeclaration? result = null;
        foreach (var handle in definition.GetCustomAttributes())
        {
            var attribute = metadata.GetCustomAttribute(handle);
            if (assembly.AttributeTypeName(attribute.Constructor) is not { } name ||
                !Kinds.TryGetValue(name, out var kind)) continue;
            if (result != null) return null;
            try
            {
                var arguments = attribute.DecodeValue(new AttributeTypes(assembly, formatter)).FixedArguments;
                if (arguments is not [{ Value: TypeInfo { Owner: var owner, Handle: { Kind: HandleKind.TypeDefinition } type } }] ||
                    owner != assembly || metadata.GetTypeDefinition((TypeDefinitionHandle)type).GetDeclaringType() != definition.GetDeclaringType())
                    return null;
                result = new(kind, (TypeDefinitionHandle)type);
            }
            catch (BadImageFormatException)
            {
                return null;
            }
        }
        return result;
    }
}
