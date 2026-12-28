using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Bindings;

/// <summary>按程序集和元数据令牌记录宿主类型的公开外部成员，包括具名操作和单键索引器。</summary>
internal sealed class HostBindings
{
    private readonly Dictionary<LoadedAssembly, BindingDeclarations> _producers = [];
    private readonly Dictionary<string, HashSet<string>> _types = new(StringComparer.OrdinalIgnoreCase);

    public bool ContainsType(string? assembly, string baseName) =>
        assembly != null && _types.TryGetValue(assembly, out var types) && types.Contains(baseName);

    public bool ContainsType(LoadedAssembly assembly, TypeDefinitionHandle handle) =>
        _producers.TryGetValue(assembly, out var producer) && producer.HostTypes.Contains(MetadataTokens.GetToken(handle));

    public bool TryGet(LoadedAssembly assembly, MethodDefinitionHandle handle, out HostMember target)
    {
        target = null!;
        return _producers.TryGetValue(assembly, out var producer) && producer.Hosts.TryGetValue(MetadataTokens.GetToken(handle), out target!);
    }

    public void Add(LoadedAssembly assembly, BindingDeclarations producer)
    {
        _producers.Add(assembly, producer);
        _types.Add(assembly.Name, producer.Types.Keys.Select(Naming.StripArity).ToHashSet(StringComparer.Ordinal));
    }

    public static void Register(LoadedAssembly assembly, TypeDefinitionHandle handle, TypeNameFormatter formatter,
        Dictionary<int, HostMember> members)
    {
        var reader = assembly.Metadata;
        var definition = reader.GetTypeDefinition(handle);
        var global = Name(handle);
        foreach (var methodHandle in definition.GetMethods())
        {
            var method = reader.GetMethodDefinition(methodHandle);
            if (global is not null && reader.StringComparer.Equals(method.Name, ".ctor"))
                Add(methodHandle, HostOperation.Construct, global);
            else if (Name(methodHandle) is { } member)
            {
                var operation = reader.GetString(method.Name) switch
                {
                    var accessor when accessor.StartsWith("get_", StringComparison.Ordinal) => HostOperation.Read,
                    var accessor when accessor.StartsWith("set_", StringComparison.Ordinal) => HostOperation.Write,
                    _ => HostOperation.Invoke,
                };
                Add(methodHandle, operation, member);
            }
        }
        foreach (var propertyHandle in definition.GetProperties())
        {
            var property = reader.GetPropertyDefinition(propertyHandle);
            var accessors = property.GetAccessors();
            var keyCount = property.DecodeSignature(formatter, Instantiation.Empty).ParameterTypes.Length;
            if (keyCount > 0)
            {
                // C# indexers are represented by property metadata rather than a custom
                // attribute on get_Item/set_Item. A one-key indexer has the same runtime
                // shape as JavaScript's computed property access. Multi-key indexers are
                // intentionally left unmapped because one JS property expression cannot
                // preserve their semantics.
                if (keyCount == 1)
                {
                    Add(accessors.Getter, HostOperation.Read, string.Empty, isComputed: true);
                    Add(accessors.Setter, HostOperation.Write, string.Empty, isComputed: true);
                }
                continue;
            }
            if (Name(propertyHandle) is not { } name) continue;
            Add(accessors.Getter, HostOperation.Read, name);
            Add(accessors.Setter, HostOperation.Write, name);
        }

        string? Name(EntityHandle member)
        {
            foreach (var attr in AttributeDecoder.Decode(assembly, reader.GetCustomAttributes(member), formatter,
                         ContractNames.ESNameAttribute))
                if (attr.ArgumentsComplete && attr.Arguments is [string { Length: > 0 } name]) return name;
            return null;
        }

        void Add(MethodDefinitionHandle methodHandle, HostOperation operation, string name, bool isComputed = false)
        {
            if (methodHandle.IsNil) return;
            var method = reader.GetMethodDefinition(methodHandle);
            if (method.RelativeVirtualAddress != 0 || (method.Attributes & MethodAttributes.MemberAccessMask) != MethodAttributes.Public)
                return;
            var needsGlobal = operation == HostOperation.Construct || method.Attributes.HasFlag(MethodAttributes.Static);
            if (needsGlobal && global is null) return;
            // 显式模板优先于宿主调用。两者同时登记会使调用形式取决于查询顺序。
            if (AttributeDecoder.Decode(assembly, method.GetCustomAttributes(), formatter, ContractNames.ESInlineAttribute).Any()) return;
            var spread = false;
            var optionalCount = 0;
            foreach (var parameterHandle in method.GetParameters())
            {
                var parameter = reader.GetParameter(parameterHandle);
                if (parameter.SequenceNumber == 0) continue;
                var attributes = parameter.GetCustomAttributes();
                // 只有最后一个参数决定是否展开。ESPreserve 要求把 params 数组整体作为一个 JS 实参传递。
                spread = AttributeDecoder.Decode(assembly, attributes, formatter, "System.ParamArrayAttribute").Any() &&
                    !AttributeDecoder.Decode(assembly, attributes, formatter, ContractNames.ESPreserveAttribute).Any();
                optionalCount = parameter.Attributes.HasFlag(ParameterAttributes.Optional) ? optionalCount + 1 : 0;
            }
            var owner = needsGlobal ? global : null;
            if (owner == "globalThis" && name.IndexOf('.') is > 0 and var separator)
            {
                var receiver = name[..separator];
                owner = receiver == "this" ? null : receiver;
                name = name[(separator + 1)..];
            }
            members.TryAdd(MetadataTokens.GetToken(methodHandle), new HostMember(operation, owner,
                name, isComputed, spread, optionalCount));
        }
    }
}
