using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Bindings;

/// <summary>绑定实现方式。前四项的数值与生产端 BindingOp 一致，Compile 仅由运行时特性产生。</summary>
public enum BindingKind { Import = 0, Inline = 1, Alias = 2, Discard = 3, Compile = 4 }

/// <summary>生成器将声明按完整签名写入 WhiteList，扫描器再用对应模块的令牌定位实现。</summary>
internal sealed record MemberDeclaration(string Signature, BindingKind Kind, int Token, string? Target,
    string? Note, string? DifferentialCase, string? DefaultValueFor, RuntimeOp? Operation);

/// <summary>默认值工厂及所需的泛型实参索引。-1 表示无参工厂。</summary>
internal readonly record struct RuntimeDefault(RuntimeOp Operation, int ArgumentIndex);

/// <summary>框架调用的降级方式。普通调用经参数转换，直接栈操作延后至解析实际分派目标后处理。</summary>
internal readonly record struct CilIntrinsic(RuntimeOp Operation, bool RawStack, CilDefaults? Defaults = null,
    bool PassResultPolicy = false);

/// <summary>按实现参数位置插入的常量，生成表与动态扫描使用相同的值相等语义。</summary>
internal sealed record CilDefaults(int Index, object? Value, CilDefaults? Next)
{
    internal static CilDefaults? Read(DecodedAttribute attr, string? key, bool rawStack, bool resultPolicy,
        MethodDefinition implementation, TypeNameFormatter formatter)
    {
        var defaults = attr.Named.GetValueOrDefault("Defaults") as object?[];
        var start = attr.Named.GetValueOrDefault("InsertAt") as int?;
        if (defaults == null && start == null && !resultPolicy) return null;
        if (rawStack || key == null || !SignatureTemplate.TryParse(key, false, out var call) ||
            resultPolicy && (defaults != null || call.ReturnType.Base == "void") ||
            !resultPolicy && defaults is not { Length: > 0 })
            throw new InvalidDataException($"Invalid call adaptation for {key}.");

        var parameters = implementation.DecodeSignature(formatter, Instantiation.Empty).ParameterTypes;
        int inputs = call.Parameters.Length + (call.IsInstance && call.MethodName != ".ctor" ? 1 : 0);
        int index = start ?? inputs;
        if ((uint)index > inputs || parameters.Length != inputs + (resultPolicy ? 2 : defaults!.Length))
            throw new InvalidDataException($"Invalid argument count or position for {key}.");
        if (resultPolicy)
        {
            if (start != null || parameters is not [.., { Display: "object" }, { Display: "int32" }])
                throw new InvalidDataException($"Invalid result policy for {key}.");
            return null;
        }
        CilDefaults? plan = null;
        for (int i = defaults!.Length - 1; i >= 0; i--)
        {
            if ((parameters[index + i].Display, defaults[i]) is not
                (("object" or "string", null) or ("bool", bool) or ("int32", int)))
                throw new InvalidDataException($"Invalid default for {key} at {index + i}.");
            plan = new(index + i, defaults[i], plan);
        }
        return plan;
    }
}

/// <summary>按程序集解码绑定声明，供构建时生成器与显式加载的绑定程序集共用。</summary>
/// <remarks>只记录可序列化的数据。令牌仅在同一 MVID 下有效，不能跨编译复用已打开的程序集。</remarks>
internal sealed class BindingDeclarations
{
    public const string MemberAttribute = ContractNames.ESBindingAttribute;
    public const string TypeAttribute = ContractNames.ESBindingTypeAttribute;
    public const string HostAttribute = ContractNames.ESHostAttribute;
    public Dictionary<string, string?> Types { get; } = new(StringComparer.Ordinal);
    public List<MemberDeclaration> Members { get; } = [];
    public Dictionary<int, HostMember> Hosts { get; } = [];
    public Dictionary<string, RuntimeDefault> Defaults { get; } = new(StringComparer.Ordinal);
    public Dictionary<string, CilIntrinsic> CilCalls { get; } = new(StringComparer.Ordinal);
    public Dictionary<string, RuntimeOp> CilFields { get; } = new(StringComparer.Ordinal);
    private readonly List<(string Key, SignatureTemplate Pattern)> specializations = [];
    public HashSet<int> HostTypes { get; } = [];
    public bool HasModules { get; set; }

    internal static Guid ModuleVersionId(LoadedAssembly assembly) =>
        assembly.Metadata.GetGuid(assembly.Metadata.GetModuleDefinition().Mvid);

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
                var attributes = method.GetCustomAttributes();
                foreach (var attr in AttributeDecoder.Decode(assembly, attributes, formatter, ContractNames.RuntimeIntrinsicAttribute))
                    result.ReadIntrinsic(attr, method, token, formatter);
                foreach (var attr in AttributeDecoder.Decode(assembly, attributes, formatter, MemberAttribute))
                    result.ReadMember(attr, method, token, assembly.Name);
            }
        }
        return result;
    }

    private void ReadMember(DecodedAttribute attr, MethodDefinition method, int token, string assemblyName)
    {
        if (!attr.ArgumentsComplete) return;
        var (kind, key, target) = attr.Arguments switch
        {
            [string signature] => (BindingKind.Import, signature, null),
            [int op, string signature, ..] when op >= (int)BindingKind.Import && op <= (int)BindingKind.Discard =>
                ((BindingKind)op, signature, attr.Arguments.Length == 3 ? attr.Arguments[2] as string : null),
            _ => throw new InvalidDataException($"Invalid binding in {assemblyName} at {token:X8}.")
        };
        if (string.IsNullOrWhiteSpace(key)) return;
        if (kind == BindingKind.Import && method.RelativeVirtualAddress == 0 ||
            kind is BindingKind.Alias or BindingKind.Inline && string.IsNullOrWhiteSpace(target))
            throw new InvalidDataException($"Missing implementation for {key}.");
        Members.Add(new(key, kind, token, target, attr.Named.GetValueOrDefault("FidelityNote") as string,
            attr.Named.GetValueOrDefault("DifferentialCase") as string, attr.Named.GetValueOrDefault("DefaultValueFor") as string, null));
    }

    private void ReadIntrinsic(DecodedAttribute attr, MethodDefinition method, int token, TypeNameFormatter formatter)
    {
        var signature = attr.Named.GetValueOrDefault("Binds") as string;
        var defaultType = attr.Named.GetValueOrDefault("DefaultValueFor") as string;
        var argumentIndex = attr.Named.GetValueOrDefault("DefaultArgumentIndex") as int? ?? -1;
        if (argumentIndex < -1 || argumentIndex >= 0 && (defaultType == null ||
            !int.TryParse(defaultType.AsSpan(defaultType.LastIndexOf('`') + 1), out var arity) || argumentIndex >= arity))
            throw new InvalidDataException($"Invalid default type argument for {defaultType}.");

        var cilCall = attr.Named.GetValueOrDefault("CilCall") as string;
        bool rawStack = attr.Named.GetValueOrDefault("RawStack") is true;
        bool resultPolicy = attr.Named.GetValueOrDefault("PassResultPolicy") is true;
        var defaults = CilDefaults.Read(attr, cilCall, rawStack, resultPolicy, method, formatter);
        if (attr.Named.GetValueOrDefault("CilField") is string field)
        {
            var factory = method.DecodeSignature(formatter, Instantiation.Empty);
            if (!TryGetOperation(attr, out var read) || method.RelativeVirtualAddress == 0 ||
                !IsDefaultFactory(field, factory) || !CilFields.TryAdd(field, read))
                throw new InvalidDataException($"Invalid or duplicate CIL field for {field}.");
        }
        if (rawStack && cilCall == null)
            throw new InvalidDataException("RawStack requires a CIL call signature.");
        // 只有辅助操作号的声明由 RuntimeModuleCatalog 校验，不生成查找条目。
        if (attr.Named.GetValueOrDefault("IncludeSpecializations") is true)
        {
            if (cilCall == null || !SignatureTemplate.TryParse(cilCall, true, out var template) ||
                template.GenericArity == 0 || !template.IsOpen)
                throw new InvalidDataException($"Invalid overload template for {cilCall}.");
            specializations.Add((cilCall, template));
        }
        if (signature == null && defaultType == null && cilCall == null) return;
        if (!TryGetOperation(attr, out var operation) || method.RelativeVirtualAddress == 0 ||
            signature != null && string.IsNullOrWhiteSpace(signature))
            throw new InvalidDataException($"Invalid Compile binding for {signature}.");
        if (cilCall != null && (signature != null || string.IsNullOrWhiteSpace(cilCall) ||
            !CilCalls.TryAdd(cilCall, new(operation, rawStack, defaults, resultPolicy))))
            throw new InvalidDataException($"Invalid or duplicate CIL call for {cilCall}.");
        if (defaultType != null)
        {
            var factory = method.DecodeSignature(formatter, Instantiation.Empty);
            if (!IsDefaultFactory(defaultType, factory, argumentIndex) ||
                !Defaults.TryAdd(defaultType, new(operation, argumentIndex)))
                throw new InvalidDataException($"Invalid or duplicate default factory for {defaultType}.");
            Types.TryAdd(Naming.StripArity(defaultType), null);
        }
        if (signature != null)
            Members.Add(new(signature, BindingKind.Compile, token, null, null,
                attr.Named.GetValueOrDefault("DifferentialCase") as string, null, operation));
    }

    /// <summary>只在生成清单时枚举实际声明。未加载框架程序集的编译也能使用同一份精确签名索引。</summary>
    internal void ExpandSpecializations(LoadedAssembly core, TypeNameFormatter formatter)
    {
        foreach (var (source, template) in specializations)
        {
            var owner = template.DeclaringType.Base;
            if (!core.TryFindType(owner, out var type))
                throw new InvalidDataException($"Unknown specialization owner {owner}.");
            var metadata = core.Metadata;
            foreach (var handle in metadata.GetTypeDefinition(type).GetMethods())
            {
                var method = metadata.GetMethodDefinition(handle);
                if (!metadata.StringComparer.Equals(method.Name, template.MethodName) ||
                    (method.Attributes & MethodAttributes.MemberAccessMask) != MethodAttributes.Public ||
                    method.GetGenericParameters().Count != 0) continue;
                var key = Naming.MethodSignatureText(method.DecodeSignature(formatter, Instantiation.Empty),
                    owner + "::" + template.MethodName);
                if (SignatureTemplate.TryParse(key, false, out var candidate) && template.MatchesSpecialization(candidate) &&
                    !CilCalls.TryAdd(key, CilCalls[source]))
                    throw new InvalidDataException($"Ambiguous specialization {key}.");
            }
        }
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
