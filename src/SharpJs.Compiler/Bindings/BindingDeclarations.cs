using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Bindings;

/// <summary>绑定实现方式。由声明端 <c>SharpJs.Bindings.Op</c> 映射而来。</summary>
public enum BindingKind { Import = 0, Inline = 1, Alias = 2, Discard = 3, Compile = 4, Allowed = 5 }

/// <summary>生成器将声明按完整签名写入 WhiteList，扫描器再用对应模块的令牌定位实现。</summary>
internal sealed record MemberDeclaration(string Signature, BindingKind Kind, int Token, string? Target,
    string? Note, string? DifferentialCase, string? DefaultValueFor, RuntimeOp? Operation);

/// <summary>默认值工厂及所需的泛型实参索引。-1 表示无参工厂。</summary>
internal readonly record struct RuntimeDefault(RuntimeOp Operation, int ArgumentIndex);

/// <summary>按程序集解码绑定声明，供构建时生成器与显式加载的绑定程序集共用。</summary>
/// <remarks>只记录可序列化的数据。令牌仅在同一 MVID 下有效，不能跨编译复用已打开的程序集。</remarks>
internal sealed class BindingDeclarations
{
    public const string JazorAttribute = ContractNames.JazorAttribute;
    public const string HostAttribute = ContractNames.ESHostAttribute;
    public Dictionary<string, string?> Types { get; } = new(StringComparer.Ordinal);
    public List<MemberDeclaration> Members { get; } = [];
    public Dictionary<int, HostMember> Hosts { get; } = [];
    public Dictionary<string, RuntimeDefault> Defaults { get; } = new(StringComparer.Ordinal);
    /// <summary>保留原始求值栈并在虚分派之后降级的 VM 运行时操作。</summary>
    public Dictionary<string, RuntimeOp> RawCalls { get; } = new(StringComparer.Ordinal);
    public HashSet<int> HostTypes { get; } = [];
    public bool HasModules { get; set; }

    internal static Guid ModuleVersionId(LoadedAssembly assembly) =>
        assembly.Metadata.GetGuid(assembly.Metadata.GetModuleDefinition().Mvid);

    /// <summary>直接消费求值栈并延后至虚分派之后解析的封闭 VM 原语集合。</summary>
    internal static bool IsRawStackOperation(RuntimeOp operation) => operation is
        RuntimeOp.InitializeArray or RuntimeOp.DelegateEqual or RuntimeOp.DelegateNotEqual or
        RuntimeOp.RuntimeTypeName or RuntimeOp.ObjectString or RuntimeOp.CharacterString or
        RuntimeOp.ObjectType or RuntimeOp.TypeHandle or RuntimeOp.RuntimeTypeToken or
        RuntimeOp.HandleEquals or RuntimeOp.HandleNotEquals or RuntimeOp.TypeEquals or RuntimeOp.TypeNotEquals or
        RuntimeOp.MonitorAcquire or RuntimeOp.MonitorEnter or RuntimeOp.MonitorExit or RuntimeOp.ArrayDimension;

    public static BindingDeclarations Read(LoadedAssembly assembly, TypeNameFormatter formatter)
    {
        var result = new BindingDeclarations();
        var reader = assembly.Metadata;
        void ReadTypes(CustomAttributeHandleCollection attributes)
        {
            foreach (var attr in AttributeDecoder.Decode(assembly, attributes, formatter, JazorAttribute))
            {
                if (!attr.ArgumentsComplete || attr.Arguments is not [int opValue, string { Length: > 0 } name, ..]) continue;
                if (!TryMapOp(opValue, out var kind) || kind == BindingKind.Discard) continue;
                var alias = attr.Arguments.Length >= 3 ? attr.Arguments[2] as string : null;
                if (kind == BindingKind.Alias)
                {
                    if (string.IsNullOrWhiteSpace(alias))
                        throw new InvalidDataException($"Invalid runtime alias for {name}.");
                }
                else if (alias != null && string.IsNullOrWhiteSpace(alias))
                {
                    throw new InvalidDataException($"Invalid runtime alias for {name}.");
                }
                if (!result.Types.TryAdd(name, alias) && result.Types[name] != alias)
                    throw new InvalidDataException($"Conflicting type bindings for {name}.");
            }
        }
        ReadTypes(reader.GetAssemblyDefinition().GetCustomAttributes());
        foreach (var handle in reader.TypeDefinitions)
        {
            var type = reader.GetTypeDefinition(handle);
            result.HasModules |= AttributeDecoder.Decode(assembly, type.GetCustomAttributes(), formatter,
                ContractNames.ESModuleAttribute).Any();
            ReadTypes(type.GetCustomAttributes());
            if (AttributeDecoder.Decode(assembly, type.GetCustomAttributes(), formatter, HostAttribute).Any())
            {
                result.Types.TryAdd(assembly.TypeName(handle), null);
                result.HostTypes.Add(MetadataTokens.GetToken(handle));
                HostBindings.Register(assembly, handle, formatter, result.Hosts);
            }
            foreach (var methodHandle in type.GetMethods())
            {
                var method = reader.GetMethodDefinition(methodHandle);
                if (!method.Attributes.HasFlag(MethodAttributes.Static)) continue;
                var token = MetadataTokens.GetToken(methodHandle);
                foreach (var attr in AttributeDecoder.Decode(assembly, method.GetCustomAttributes(), formatter, JazorAttribute))
                    result.ReadMember(attr, method, token, assembly.Name, formatter);
            }
        }
        return result;
    }

    private static bool TryMapOp(int op, out BindingKind kind)
    {
        switch (op)
        {
            case 0: kind = BindingKind.Discard; return true;
            case 1: kind = BindingKind.Allowed; return true;
            case 2: kind = BindingKind.Alias; return true;
            case 3: kind = BindingKind.Import; return true;
            case 4: kind = BindingKind.Inline; return true;
            case 5: kind = BindingKind.Compile; return true;
            default: kind = default; return false;
        }
    }

    private void ReadMember(DecodedAttribute attr, MethodDefinition method, int token, string assemblyName, TypeNameFormatter formatter)
    {
        if (!attr.ArgumentsComplete) return;
        if (attr.Arguments is not [int opValue, string key, ..] || !TryMapOp(opValue, out var kind))
            throw new InvalidDataException($"Invalid binding in {assemblyName} at {token:X8}.");
        var target = attr.Arguments.Length >= 3 ? attr.Arguments[2] as string : null;
        if (string.IsNullOrWhiteSpace(key)) return;
        var note = attr.Named.GetValueOrDefault("Note") as string;
        var diffCase = attr.Named.GetValueOrDefault("DifferentialCase") as string;
        var defaultType = attr.Named.GetValueOrDefault("DefaultValueFor") as string;

        if (kind == BindingKind.Compile)
        {
            if (method.RelativeVirtualAddress == 0 || string.IsNullOrWhiteSpace(target) ||
                !Enum.TryParse<RuntimeOp>(target, ignoreCase: false, out var operation) || !Enum.IsDefined(operation))
                throw new InvalidDataException($"Invalid Compile binding for {key}.");
            if (defaultType != null)
            {
                var factory = method.DecodeSignature(formatter, Instantiation.Empty);
                var argumentIndex = factory.ParameterTypes.Length == 0 ? -1 : 0;
                if (argumentIndex >= 0 && (!int.TryParse(defaultType.AsSpan(defaultType.LastIndexOf('`') + 1), out var arity) || argumentIndex >= arity))
                    throw new InvalidDataException($"Invalid default type argument for {defaultType}.");
                if (!IsDefaultFactory(defaultType, factory, argumentIndex) ||
                    !Defaults.TryAdd(defaultType, new(operation, argumentIndex)))
                    throw new InvalidDataException($"Invalid or duplicate default factory for {defaultType}.");
                Types.TryAdd(Naming.StripArity(defaultType), null);
                if (string.Equals(key, defaultType, StringComparison.Ordinal)) return;
            }
            if (IsRawStackOperation(operation))
            {
                if (!RawCalls.TryAdd(key, operation))
                    throw new InvalidDataException($"Duplicate raw stack binding for {key}.");
                return;
            }
            Members.Add(new(key, BindingKind.Compile, token, null, note, diffCase, null, operation));
            return;
        }

        if (kind == BindingKind.Import && method.RelativeVirtualAddress == 0 ||
            kind is BindingKind.Alias or BindingKind.Inline && string.IsNullOrWhiteSpace(target))
            throw new InvalidDataException($"Missing implementation for {key}.");
        Members.Add(new(key, kind, token, target, note, diffCase, defaultType, null));
    }

    internal static bool TryGetOperation(DecodedAttribute attr, out RuntimeOp operation)
    {
        operation = default;
        if (!attr.ArgumentsComplete || attr.Arguments is not [int id]) return false;
        operation = (RuntimeOp)id;
        return Enum.IsDefined(operation);
    }

    // 调用方只传入静态方法。运行时工厂可以接收一个类型实参，自托管工厂始终无参。
    internal static bool IsDefaultFactory(string type, MethodSignature<Metadata.TypeInfo> signature, int argumentIndex = -1) =>
        !string.IsNullOrWhiteSpace(type) && signature.ParameterTypes.Length == (argumentIndex < 0 ? 0 : 1) &&
        signature.GenericParameterCount == 0 && signature.ReturnType.Display != "void";
}
