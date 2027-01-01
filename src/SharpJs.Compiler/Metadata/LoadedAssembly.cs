using System.Collections.Concurrent;
using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using System.Reflection.PortableExecutable;

namespace SharpJs.Compiler.Metadata;

/// <summary>One managed image open through <see cref="System.Reflection.Metadata"/>: tables plus method bodies.</summary>
public sealed partial class LoadedAssembly : IDisposable
{
    private readonly FileStream _stream;
    private readonly ConcurrentDictionary<EntityHandle, string> _attributeTypes = new(1, 8);
    private readonly ConcurrentDictionary<(int Token, string Key), string> _methodDisplayNames = new(1, 8);
    private readonly ConcurrentDictionary<(int Token, string Key), string> _fieldDisplayNames = new(1, 8);
    // A TypeDef row id has no dependency on an assembly reader. Share the
    // read-only name index only for the host's exact core library image.
    private static Dictionary<string, TypeDefinitionHandle>? hostTypes;
    private Dictionary<string, ExportedTypeHandle>? _exportedByName;
    private Dictionary<string, TypeDefinitionHandle>? _typesByName;
    private TypeInfo?[]? _definitions;
    private TypeInfo?[]? _references;

    private LoadedAssembly(string path)
    {
        Path = path;
        _stream = File.OpenRead(path);
        try
        {
            PE = new PEReader(_stream);
            Metadata = PE.GetMetadataReader();
            Name = !Metadata.IsAssembly
                ? System.IO.Path.GetFileNameWithoutExtension(path)
                : Metadata.GetString(Metadata.GetAssemblyDefinition().Name);
        }
        catch
        {
            PE?.Dispose();
            _stream.Dispose();
            throw;
        }
    }

    public string Path { get; }

    /// <summary>Simple assembly name (the key used for reference resolution), or the file stem for netmodules.</summary>
    public string Name { get; }

    /// <summary>本次编译的默认程序集。其它业务映像的运行时类型标识需要显式作用域。</summary>
    internal string? EntryAssemblyName { get; set; }

    public PEReader PE { get; }

    public MetadataReader Metadata { get; }

    /// <summary>ECMA-335 II.22.37 将全局成员归在 TypeDef 首行。模块构造器的身份取自这条记录，
    /// 不依赖 C# 的 ModuleInitializer 标注或生成方法的名字。</summary>
    internal TypeDefinitionHandle ModuleType => Metadata.TypeDefinitions.FirstOrDefault();

    private byte[]? publicKeyToken;

    /// <summary>引用解析和框架身份检查共用映像中的公钥标记。未签名程序集和独立模块返回空序列。</summary>
    internal ReadOnlySpan<byte> PublicKeyToken => publicKeyToken ??= Metadata.IsAssembly
        ? Metadata.GetAssemblyDefinition().GetAssemblyName().GetPublicKeyToken() ?? [] : [];

    /// <summary>由 PEReader 核对 CodeView 身份并兼容嵌入式符号。调用方负责释放返回的 PDB。</summary>
    internal MetadataReaderProvider? OpenPortablePdb() =>
        PE.TryOpenAssociatedPortablePdb(Path, static path => File.Exists(path) ? File.OpenRead(path) : null,
            out var provider, out _) ? provider : null;

    // 引用程序集也可能带有 throw null 占位体。RVA 非零不足以证明是可执行实现。
    private bool? referenceImage;
    internal bool IsReferenceImage => referenceImage ??= Metadata.IsAssembly &&
        Metadata.GetAssemblyDefinition().GetCustomAttributes().Any(a =>
            AttributeTypeName(Metadata.GetCustomAttribute(a).Constructor) ==
                typeof(System.Runtime.CompilerServices.ReferenceAssemblyAttribute).FullName);

    /// <summary>区分真实的托管方法体、引用映像的占位体和 VM 或本机入口。能否翻译仍由可达性与验证决定。</summary>
    internal bool HasManagedBody(MethodDefinition method) =>
        !IsReferenceImage && method.RelativeVirtualAddress != 0 && (method.Attributes & MethodAttributes.PinvokeImpl) == 0 &&
        (method.ImplAttributes & (MethodImplAttributes.InternalCall | MethodImplAttributes.CodeTypeMask |
            MethodImplAttributes.Unmanaged)) == 0;

    /// <summary>打开实现映像。调用方负责释放，派生的读取器和句柄只在映像存活时有效。</summary>
    public static LoadedAssembly Open(string path) => new(path);

    internal string AttributeTypeName(EntityHandle constructor) =>
        _attributeTypes.GetOrAdd(constructor, static (handle, assembly) =>
            AttributeDecoder.ConstructorTypeName(assembly, handle), this);

    /// <summary>返回包含嵌套路径和泛型元数的开放定义名。</summary>
    public string TypeName(TypeDefinitionHandle handle) => DefinitionType(handle).Display;

    // Only open TypeDef/TypeRef rows have context-independent identity.
    // TypeSpec decoding still substitutes the caller's generic arguments.
    internal TypeInfo DefinitionType(TypeDefinitionHandle handle)
    {
        var rows = _definitions ?? Initialize(ref _definitions, Metadata.TypeDefinitions.Count);
        var index = MetadataTokens.GetRowNumber(handle);
        if ((uint)index >= rows.Length) return Decode();
        return rows[index] ??= Decode();

        TypeInfo Decode() => new(Naming.TypeDefinitionFullName(Metadata, handle), TypeSource.Definition, handle, this);
    }

    internal TypeInfo ReferenceType(TypeReferenceHandle handle)
    {
        var rows = _references ?? Initialize(ref _references, Metadata.TypeReferences.Count);
        var index = MetadataTokens.GetRowNumber(handle);
        if ((uint)index >= rows.Length) return Decode();
        return rows[index] ??= Decode();

        TypeInfo Decode() => new(Naming.TypeReferenceFullName(Metadata, handle), TypeSource.Reference, handle, this);
    }

    private static TypeInfo?[] Initialize(ref TypeInfo?[]? cache, int count)
    {
        var rows = new TypeInfo?[count + 1];
        return Interlocked.CompareExchange(ref cache, rows, null) ?? rows;
    }

    /// <summary>在指定的闭合上下文中解码方法签名，供绑定查找和诊断共用。</summary>
    public string MethodDisplayName(MethodDefinitionHandle handle, TypeNameFormatter formatter, Instantiation instantiation)
    {
        var key = (MetadataTokens.GetToken(handle), instantiation.Key);
        if (_methodDisplayNames.TryGetValue(key, out var cached)) return cached;
        var method = Metadata.GetMethodDefinition(handle);
        var signature = method.DecodeSignature(formatter, instantiation);
        var display = TypeName(method.GetDeclaringType()) + "::" + Naming.MethodSignatureText(signature, Metadata.GetString(method.Name));
        return _methodDisplayNames.GetOrAdd(key, display);
    }

    /// <summary>使用声明类型的实际参数生成字段签名。</summary>
    public string FieldDisplayName(FieldDefinitionHandle handle, TypeNameFormatter formatter, Instantiation instantiation)
    {
        var key = (MetadataTokens.GetToken(handle), instantiation.Key);
        if (_fieldDisplayNames.TryGetValue(key, out var cached)) return cached;
        var field = Metadata.GetFieldDefinition(handle);
        var type = field.DecodeSignature(formatter, instantiation);
        var display = TypeName(field.GetDeclaringType()) + "::" + Metadata.GetString(field.Name) + " : " + type.Display;
        return _fieldDisplayNames.GetOrAdd(key, display);
    }

    /// <summary>在当前映像的定义表中查找，跨程序集转发由 AssemblySet 处理。</summary>
    public bool TryFindType(string fullName, out TypeDefinitionHandle handle)
    {
        EnsureTypeIndex();
        return _typesByName!.TryGetValue(fullName, out handle);
    }

    /// <summary>只查找指定声明类型的直接嵌套类型。</summary>
    public TypeDefinitionHandle? FindNestedType(TypeDefinitionHandle declaring, string name)
    {
        foreach (var handle in Metadata.GetTypeDefinition(declaring).GetNestedTypes())
            if (Metadata.StringComparer.Equals(Metadata.GetTypeDefinition(handle).Name, name)) return handle;
        return null;
    }

    /// <summary>Looks a top-level name up in the ExportedType table (type forwarders).</summary>
    public ExportedTypeHandle? FindExportedType(string fullName)
    {
        if (_exportedByName is null)
        {
            var index = new Dictionary<string, ExportedTypeHandle>(Metadata.ExportedTypes.Count, StringComparer.Ordinal);
            foreach (var handle in Metadata.ExportedTypes)
            {
                var exported = Metadata.GetExportedType(handle);
                index.TryAdd(Naming.Join(Metadata.GetString(exported.Namespace), Metadata.GetString(exported.Name)), handle);
            }
            Interlocked.CompareExchange(ref _exportedByName, index, null);
        }
        return _exportedByName.TryGetValue(fullName, out var found) ? found : null;
    }

    private void EnsureTypeIndex()
    {
        if (_typesByName is not null) return;
        var host = Path == typeof(object).Assembly.Location &&
            Metadata.GetGuid(Metadata.GetModuleDefinition().Mvid) == typeof(object).Module.ModuleVersionId;
        if (host && Volatile.Read(ref hostTypes) is { } shared)
        {
            _typesByName = shared;
            return;
        }
        var index = new Dictionary<string, TypeDefinitionHandle>(Metadata.TypeDefinitions.Count, StringComparer.Ordinal);
        foreach (var handle in Metadata.TypeDefinitions) index.TryAdd(Naming.TypeDefinitionFullName(Metadata, handle), handle);
        if (host) index = Interlocked.CompareExchange(ref hostTypes, index, null) ?? index;
        Interlocked.CompareExchange(ref _typesByName, index, null);
    }

    public void Dispose()
    {
        PE.Dispose();
        _stream.Dispose();
    }
}
