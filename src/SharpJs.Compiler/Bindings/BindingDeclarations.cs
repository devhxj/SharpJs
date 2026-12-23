using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Bindings;

public enum BindingKind { Import, Inline, Alias, Discard, Compile }

internal sealed record MemberDeclaration(string Signature, BindingKind Kind, int Token, string? Target,
    string? Note, string? DifferentialCase, string? DefaultValueFor, RuntimeOp? Operation);

// Both the build-time generator and explicitly supplied binding assemblies use this decoder.
internal sealed class BindingDeclarations
{
    public const string MemberAttribute = "SharpJs.Web.ESBindingAttribute";
    public const string TypeAttribute = "SharpJs.Web.ESBindingTypeAttribute";
    public const string HostAttribute = "SharpJs.Web.ESHostAttribute";
    public Dictionary<string, string?> Types { get; } = new(StringComparer.Ordinal);
    public List<MemberDeclaration> Members { get; } = [];
    public Dictionary<int, HostMember> Hosts { get; } = [];
    public Dictionary<string, RuntimeOp> Defaults { get; } = new(StringComparer.Ordinal);

    public static BindingDeclarations Read(LoadedAssembly assembly, TypeNameFormatter formatter)
    {
        var result = new BindingDeclarations();
        var reader = assembly.Metadata;
        void ReadTypes(CustomAttributeHandleCollection attributes)
        {
            foreach (var attr in AttributeDecoder.Decode(assembly, attributes, formatter, TypeAttribute))
            {
                if (!attr.ArgumentsComplete || attr.Arguments is not [string { Length: > 0 } name]) continue;
                var alias = attr.Named.GetValueOrDefault("Alias") as string;
                if (alias != null && string.IsNullOrWhiteSpace(alias))
                    throw new InvalidDataException($"Invalid runtime alias for {name}.");
                if (!result.Types.TryAdd(name, alias) && result.Types[name] != alias)
                    throw new InvalidDataException($"Conflicting type bindings for {name}.");
            }
        }
        ReadTypes(reader.GetAssemblyDefinition().GetCustomAttributes());
        foreach (var handle in reader.TypeDefinitions)
        {
            var type = reader.GetTypeDefinition(handle);
            ReadTypes(type.GetCustomAttributes());
            if (AttributeDecoder.Decode(assembly, type.GetCustomAttributes(), formatter, HostAttribute).Any())
            {
                result.Types.TryAdd(assembly.TypeName(handle), null);
                HostBindings.Register(assembly, handle, formatter, result.Hosts);
            }
            foreach (var methodHandle in type.GetMethods())
            {
                var method = reader.GetMethodDefinition(methodHandle);
                if (!method.Attributes.HasFlag(MethodAttributes.Static)) continue;
                var token = MetadataTokens.GetToken(methodHandle);
                foreach (var attr in AttributeDecoder.Decode(assembly, method.GetCustomAttributes(), formatter,
                             "SharpJs.Runtime.RuntimeIntrinsicAttribute"))
                {
                    var signature = attr.Named.GetValueOrDefault("Binds") as string;
                    var defaultType = attr.Named.GetValueOrDefault("DefaultValueFor") as string;
                    if (signature == null && defaultType == null) continue;
                    if (!attr.ArgumentsComplete || attr.Arguments is not [int id] || !Enum.IsDefined((RuntimeOp)id)
                        || method.RelativeVirtualAddress == 0 || signature != null && string.IsNullOrWhiteSpace(signature))
                        throw new InvalidDataException($"Invalid Compile binding for {signature}.");
                    if (defaultType != null)
                    {
                        var factory = method.DecodeSignature(formatter, Instantiation.Empty);
                        if (string.IsNullOrWhiteSpace(defaultType) || !factory.ParameterTypes.IsEmpty ||
                            factory.GenericParameterCount != 0 || factory.ReturnType.Display == "void" ||
                            !result.Defaults.TryAdd(defaultType, (RuntimeOp)id))
                            throw new InvalidDataException($"Invalid or duplicate default factory for {defaultType}.");
                        result.Types.TryAdd(defaultType, null);
                    }
                    if (signature == null) continue;
                    result.Members.Add(new(signature, BindingKind.Compile, token, null, null,
                        attr.Named.GetValueOrDefault("DifferentialCase") as string, null, (RuntimeOp)id));
                }
                foreach (var attr in AttributeDecoder.Decode(assembly, method.GetCustomAttributes(), formatter, MemberAttribute))
                {
                    if (!attr.ArgumentsComplete) continue;
                    var (kind, key, target) = attr.Arguments switch
                    {
                        [string signature] => (BindingKind.Import, signature, null),
                        [int op, string signature, ..] when op is >= 0 and <= 3 =>
                            ((BindingKind)op, signature, attr.Arguments.Length == 3 ? attr.Arguments[2] as string : null),
                        _ => throw new InvalidDataException($"Invalid binding in {assembly.Name} at {token:X8}.")
                    };
                    if (string.IsNullOrWhiteSpace(key)) continue;
                    if (kind == BindingKind.Import && method.RelativeVirtualAddress == 0 ||
                        kind is BindingKind.Alias or BindingKind.Inline && string.IsNullOrWhiteSpace(target))
                        throw new InvalidDataException($"Missing implementation for {key}.");
                    result.Members.Add(new(key, kind, token, target, attr.Named.GetValueOrDefault("FidelityNote") as string,
                        attr.Named.GetValueOrDefault("DifferentialCase") as string, attr.Named.GetValueOrDefault("DefaultValueFor") as string, null));
                }
            }
        }
        return result;
    }
}
