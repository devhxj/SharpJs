using System.Reflection.Metadata;

namespace SharpJs.Compiler.Metadata;

/// <summary>从实际类型定义读取委托、枚举和内联数组的结构。</summary>
internal static class TypeShape
{
    /// <summary>提取候选委托基类。调用方还须核实基类的声明范围。</summary>
    internal static TypeInfo? DelegateBase(LoadedAssembly assembly, TypeDefinitionHandle handle, TypeNameFormatter formatter)
    {
        var parent = assembly.Metadata.GetTypeDefinition(handle).BaseType;
        if (parent.IsNil) return null;
        var type = TokenResolver.TypeOf(assembly, parent, formatter, Instantiation.Empty);
        return type.Args.IsEmpty && (type.DefinitionName == typeof(MulticastDelegate).FullName ||
            type.DefinitionName == typeof(Delegate).FullName) ? type : null;
    }

    /// <summary>委托的显式参数由 Invoke 定义，不能从泛型实参数量推出。基类没有具体的 Invoke。</summary>
    internal static int? DelegateParameterCount(LoadedAssembly assembly, TypeDefinitionHandle handle, TypeNameFormatter formatter)
        => DelegateInvoke(assembly, handle, formatter)?.DecodeSignature(formatter, Instantiation.Empty).ParameterTypes.Length;

    /// <summary>委托调用和类型声明共享唯一的实例 Invoke。只有具体委托定义才会提供该成员。</summary>
    internal static MethodDefinition? DelegateInvoke(LoadedAssembly assembly, TypeDefinitionHandle handle, TypeNameFormatter formatter)
        => DelegateInvoke(assembly, handle, formatter, out _);

    internal static MethodDefinition? DelegateInvoke(LoadedAssembly assembly, TypeDefinitionHandle handle, TypeNameFormatter formatter,
        out MethodDefinitionHandle invokeHandle)
    {
        invokeHandle = default;
        var metadata = assembly.Metadata;
        MethodDefinition? invoke = null;
        foreach (var method in metadata.GetTypeDefinition(handle).GetMethods())
        {
            var definition = metadata.GetMethodDefinition(method);
            if (!metadata.StringComparer.Equals(definition.Name, "Invoke")) continue;
            var signature = definition.DecodeSignature(formatter, Instantiation.Empty);
            if (signature.Header is not { IsInstance: true, IsGeneric: false, HasExplicitThis: false,
                CallingConvention: SignatureCallingConvention.Default }) continue;
            if (invoke.HasValue) return null;
            invoke = definition;
            invokeHandle = method;
        }
        return invoke;
    }

    public static bool IsInlineArray(LoadedAssembly assembly, TypeDefinitionHandle handle, TypeNameFormatter formatter)
        => TryGetInlineArrayLength(assembly, handle, formatter, out _);

    /// <summary>取得枚举或内联数组的唯一实例字段类型。内联数组按调用点的实际类型参数解码。</summary>
    /// <remarks>字段可能引用任意类型参数或另一种缓冲区。静态字段不占用元素存储。</remarks>
    internal static TypeInfo? SingleInstanceField(LoadedAssembly assembly, TypeDefinitionHandle definition,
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
                     typeof(System.Runtime.CompilerServices.InlineArrayAttribute).FullName!))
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
