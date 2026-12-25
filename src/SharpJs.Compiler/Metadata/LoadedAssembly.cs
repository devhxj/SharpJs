using System.Collections.Concurrent;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using System.Reflection.PortableExecutable;

namespace SharpJs.Compiler.Metadata;

/// <summary>One managed image open through <see cref="System.Reflection.Metadata"/>: tables plus method bodies.</summary>
public sealed partial class LoadedAssembly : IDisposable
{
    private readonly FileStream _stream;
    partial void ReleaseBodies();
    private readonly ConcurrentDictionary<EntityHandle, string> _attributeTypes = new(1, 8);
    private readonly ConcurrentDictionary<(int Token, string Key), string> _methodDisplayNames = new(1, 8);
    private readonly ConcurrentDictionary<(int Token, string Key), string> _fieldDisplayNames = new(1, 8);
    private readonly ConcurrentDictionary<(int Token, string Key, string Name, string Signature), MethodDefinitionHandle?> _methodLookups = new(1, 8);
    private readonly ConcurrentDictionary<(int Token, string Key, string Name, string Type), FieldDefinitionHandle?> _fieldLookups = new(1, 8);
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

    public PEReader PE { get; }

    public MetadataReader Metadata { get; }

    public static LoadedAssembly Open(string path) => new(path);

    internal string AttributeTypeName(EntityHandle constructor) =>
        _attributeTypes.GetOrAdd(constructor, static (handle, assembly) =>
            AttributeDecoder.ConstructorTypeName(assembly, handle), this);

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

    public string MethodDisplayName(MethodDefinitionHandle handle, TypeNameFormatter formatter, Instantiation instantiation)
    {
        var key = (MetadataTokens.GetToken(handle), instantiation.Key);
        if (_methodDisplayNames.TryGetValue(key, out var cached)) return cached;
        var method = Metadata.GetMethodDefinition(handle);
        var signature = method.DecodeSignature(formatter, instantiation);
        var display = TypeName(method.GetDeclaringType()) + "::" + Naming.MethodSignatureText(signature, Metadata.GetString(method.Name));
        return _methodDisplayNames.GetOrAdd(key, display);
    }

    public string FieldDisplayName(FieldDefinitionHandle handle, TypeNameFormatter formatter, Instantiation instantiation)
    {
        var key = (MetadataTokens.GetToken(handle), instantiation.Key);
        if (_fieldDisplayNames.TryGetValue(key, out var cached)) return cached;
        var field = Metadata.GetFieldDefinition(handle);
        var type = field.DecodeSignature(formatter, instantiation);
        var display = TypeName(field.GetDeclaringType()) + "::" + Metadata.GetString(field.Name) + " : " + type.Display;
        return _fieldDisplayNames.GetOrAdd(key, display);
    }

    public bool TryFindType(string fullName, out TypeDefinitionHandle handle)
    {
        EnsureTypeIndex();
        return _typesByName!.TryGetValue(fullName, out handle);
    }

    public TypeDefinitionHandle? FindNestedType(TypeDefinitionHandle declaring, string name)
    {
        foreach (var handle in Metadata.GetTypeDefinition(declaring).GetNestedTypes())
            if (Metadata.StringComparer.Equals(Metadata.GetTypeDefinition(handle).Name, name)) return handle;
        return null;
    }

    /// <summary>Finds a method by name and signature text; <paramref name="declaringInstantiation"/> supplies the type arguments a generic declaration expects.</summary>
    public MethodDefinitionHandle? FindMethod(TypeDefinitionHandle declaring, string name, string signatureText, Instantiation declaringInstantiation, TypeNameFormatter formatter)
    {
        var key = (MetadataTokens.GetToken(declaring), declaringInstantiation.Key, name, signatureText);
        if (_methodLookups.TryGetValue(key, out var cached)) return cached;
        MethodDefinitionHandle? found = null;
        foreach (var handle in Metadata.GetTypeDefinition(declaring).GetMethods())
        {
            var method = Metadata.GetMethodDefinition(handle);
            if (Metadata.StringComparer.Equals(method.Name, name) &&
                Naming.MethodSignatureText(method.DecodeSignature(formatter, declaringInstantiation), name) == signatureText)
            {
                found = handle;
                break;
            }
        }
        return _methodLookups.GetOrAdd(key, found);
    }

    public FieldDefinitionHandle? FindField(TypeDefinitionHandle declaring, string name, string fieldTypeDisplay, TypeNameFormatter formatter, Instantiation declaringInstantiation)
    {
        var key = (MetadataTokens.GetToken(declaring), declaringInstantiation.Key, name, fieldTypeDisplay);
        if (_fieldLookups.TryGetValue(key, out var cached)) return cached;
        FieldDefinitionHandle? found = null;
        foreach (var handle in Metadata.GetTypeDefinition(declaring).GetFields())
        {
            var field = Metadata.GetFieldDefinition(handle);
            if (Metadata.StringComparer.Equals(field.Name, name) &&
                field.DecodeSignature(formatter, declaringInstantiation).Display == fieldTypeDisplay)
            {
                found = handle;
                break;
            }
        }
        return _fieldLookups.GetOrAdd(key, found);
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
        var host = Name == "System.Private.CoreLib" && Path == typeof(object).Assembly.Location &&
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
        ReleaseBodies();
        PE.Dispose();
        _stream.Dispose();
    }
}
