using System.Reflection.Metadata;

namespace SharpJs.Compiler.Metadata;

/// <summary>Structural facts shared by the framework inventory and CIL lowering.</summary>
internal static class TypeShape
{
    /// <summary>提取候选委托基类。生成器只枚举实际核心库，编译器还须核实返回类型的声明范围。</summary>
    internal static TypeInfo? DelegateBase(LoadedAssembly assembly, TypeDefinitionHandle handle, TypeNameFormatter formatter)
    {
        var parent = assembly.Metadata.GetTypeDefinition(handle).BaseType;
        if (parent.IsNil) return null;
        var type = TokenResolver.TypeOf(assembly, parent, formatter, Instantiation.Empty);
        return type.DefinitionName is "System.MulticastDelegate" or "System.Delegate" && type.Args.IsEmpty ? type : null;
    }

    /// <summary>委托的显式参数由 Invoke 定义，不能从泛型实参数量推出。基类没有具体的 Invoke。</summary>
    internal static int? DelegateParameterCount(LoadedAssembly assembly, TypeDefinitionHandle handle, TypeNameFormatter formatter)
    {
        var metadata = assembly.Metadata;
        int? arity = null;
        foreach (var method in metadata.GetTypeDefinition(handle).GetMethods())
        {
            var definition = metadata.GetMethodDefinition(method);
            if (!metadata.StringComparer.Equals(definition.Name, "Invoke")) continue;
            var signature = definition.DecodeSignature(formatter, Instantiation.Empty);
            if (signature.Header is not { IsInstance: true, IsGeneric: false, HasExplicitThis: false,
                CallingConvention: SignatureCallingConvention.Default }) continue;
            if (arity.HasValue) return null;
            arity = signature.ParameterTypes.Length;
        }
        return arity;
    }

    public static bool IsInlineArray(LoadedAssembly assembly, TypeDefinitionHandle handle, TypeNameFormatter formatter)
        => TryGetInlineArrayLength(assembly, handle, formatter, out _);

    /// <summary>按唯一实例字段的签名解码元素。生成器传入开放上下文，验证器传入缓冲区的闭合实参。</summary>
    /// <remarks>字段可能引用任意类型参数或另一种缓冲区。静态字段不占用元素存储。</remarks>
    internal static TypeInfo? InlineArrayElement(LoadedAssembly assembly, TypeDefinitionHandle definition,
        TypeNameFormatter formatter, Instantiation instantiation)
    {
        TypeInfo? element = null;
        foreach (var handle in assembly.Metadata.GetTypeDefinition(definition).GetFields())
        {
            var field = assembly.Metadata.GetFieldDefinition(handle);
            if ((field.Attributes & System.Reflection.FieldAttributes.Static) != 0) continue;
            if (element != null) return null;
            element = field.DecodeSignature(formatter, instantiation);
        }
        return element;
    }

    public static bool TryGetInlineArrayLength(LoadedAssembly assembly, TypeDefinitionHandle handle,
        TypeNameFormatter formatter, out int length)
    {
        var attributes = assembly.Metadata.GetTypeDefinition(handle).GetCustomAttributes();
        foreach (var attribute in AttributeDecoder.Decode(assembly, attributes, formatter,
                     "System.Runtime.CompilerServices.InlineArrayAttribute"))
        {
            if (attribute is { ArgumentsComplete: true, Arguments: [int value] } && value > 0)
            {
                length = value;
                return true;
            }
        }
        length = 0;
        return false;
    }
}
