using System.Collections.Concurrent;
using System.Reflection;
using System.Reflection.Metadata;
using System.Runtime.CompilerServices;
using SharpJs.Compiler.Bindings;

namespace SharpJs.Compiler.Metadata;

/// <summary>按已解析的 Web 声明解释 JS 原生类型和宿主访问。元数据句柄只在所属映像内有效。</summary>
/// <remarks>IL 中的扩展调用已是静态方法。接收者、成员名和访问方式来自声明，不能从调用处的拼写推断。</remarks>
internal static class WebProjection
{
    private sealed class Cache
    {
        internal readonly ConcurrentDictionary<TypeDefinitionHandle, bool> Hosts = new();
        internal readonly ConcurrentDictionary<MethodDefinitionHandle, HostMember?> Members = new();
    }

    private static readonly ConditionalWeakTable<LoadedAssembly, Cache> Images = new();

    internal static bool IsPlatform(LoadedAssembly assembly) =>
        assembly.Name == ContractNames.WebAssembly &&
        assembly.Metadata.GetGuid(assembly.Metadata.GetModuleDefinition().Mvid) == WebPlatform.ModuleId;

    internal static bool IsHost(LoadedAssembly assembly, TypeDefinitionHandle handle) =>
        IsPlatform(assembly) && Images.GetOrCreateValue(assembly).Hosts.GetOrAdd(handle, static (type, image) =>
            image.Metadata.GetTypeDefinition(type).GetCustomAttributes().Any(attribute =>
                image.AttributeTypeName(image.Metadata.GetCustomAttribute(attribute).Constructor) == ContractNames.ESHostAttribute),
            assembly);

    /// <summary>只解释已核实的宿主成员。调用者先处理显式的 extern 表达式模板。</summary>
    internal static HostMember? Resolve(LoadedAssembly assembly, MethodDefinitionHandle handle, TypeNameFormatter formatter)
    {
        if (!IsPlatform(assembly)) return null;
        return Images.GetOrCreateValue(assembly).Members.GetOrAdd(handle,
            static (method, context) => Read(context.assembly, method, context.formatter), (assembly, formatter));
    }

    private static HostMember? Read(LoadedAssembly assembly, MethodDefinitionHandle handle, TypeNameFormatter formatter)
    {
        var reader = assembly.Metadata;
        var method = reader.GetMethodDefinition(handle);
        var type = method.GetDeclaringType();
        if (!IsHost(assembly, type) || method.RelativeVirtualAddress != 0 ||
            (method.Attributes & MethodAttributes.MemberAccessMask) != MethodAttributes.Public) return null;

        var constructor = reader.StringComparer.Equals(method.Name, ".ctor");
        var operation = constructor ? HostOperation.Construct : HostOperation.Invoke;
        var name = constructor ? string.Empty : Name(handle);
        var computed = false;
        if (!constructor && method.Attributes.HasFlag(MethodAttributes.SpecialName))
        {
            foreach (var propertyHandle in reader.GetTypeDefinition(type).GetProperties())
            {
                var property = reader.GetPropertyDefinition(propertyHandle);
                var accessors = property.GetAccessors();
                if (handle != accessors.Getter && handle != accessors.Setter) continue;
                operation = handle == accessors.Getter ? HostOperation.Read : HostOperation.Write;
                // JS 计算属性只接受一个键。多个键不能无损地合并成一个属性表达式。
                var keys = property.DecodeSignature(formatter, Instantiation.Empty).ParameterTypes.Length;
                if (keys > 1) return null;
                computed = keys == 1;
                name = computed ? string.Empty : name ?? Name(propertyHandle);
                break;
            }
        }
        if (name == null) return null;
        string? global = null;
        if (constructor || method.Attributes.HasFlag(MethodAttributes.Static))
        {
            // 只有静态操作和 new 需要可寻址的全局对象。匿名结果对象只允许通过已有实例访问。
            for (var current = type; !current.IsNil; current = reader.GetTypeDefinition(current).GetDeclaringType())
            {
                if (Name(current) is not { } part) return null;
                global = global == null ? part : part + "." + global;
            }
            if (global == "globalThis" && name.LastIndexOf('.') is > 0 and var separator)
            {
                var receiver = name[..separator];
                global = receiver == "this" ? null : receiver;
                name = name[(separator + 1)..];
            }
        }

        var spread = false;
        var optional = 0;
        foreach (var parameterHandle in method.GetParameters())
        {
            var parameter = reader.GetParameter(parameterHandle);
            if (parameter.SequenceNumber == 0) continue;
            var attributes = parameter.GetCustomAttributes();
            // 只有末尾 params 可展开。ESPreserve 表示宿主接收的是整个可迭代对象。
            spread = AttributeDecoder.Decode(assembly, attributes, formatter, typeof(ParamArrayAttribute).FullName).Any() &&
                !AttributeDecoder.Decode(assembly, attributes, formatter, ContractNames.ESPreserveAttribute).Any();
            optional = parameter.Attributes.HasFlag(ParameterAttributes.Optional) ? optional + 1 : 0;
        }
        return new(operation, global, name, computed, spread, optional);

        string? Name(EntityHandle member) =>
            AttributeDecoder.Decode(assembly, reader.GetCustomAttributes(member), formatter, ContractNames.ESNameAttribute)
                .FirstOrDefault() is { ArgumentsComplete: true, Arguments: [string { Length: > 0 } value] } ? value : null;
    }
}
