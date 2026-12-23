using System.Collections.Concurrent;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using System.Reflection.PortableExecutable;

namespace SharpJs.Compiler.Metadata;

/// <summary>One managed image open through <see cref="System.Reflection.Metadata"/>: tables plus method bodies.</summary>
public sealed class LoadedAssembly : IDisposable
{
    private readonly FileStream _stream;
    private readonly ConcurrentDictionary<string, MethodDefinitionHandle?> _methodCache = new(StringComparer.Ordinal);
    private readonly ConcurrentDictionary<EntityHandle, string> _attributeTypes = new();
    private Dictionary<string, ExportedTypeHandle>? _exportedByName;
    private Dictionary<string, TypeDefinitionHandle>? _typesByName;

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

    public string TypeName(TypeDefinitionHandle handle) => Naming.TypeDefinitionFullName(Metadata, handle);

    public string MethodDisplayName(MethodDefinitionHandle handle, TypeNameFormatter formatter, Instantiation instantiation)
    {
        var method = Metadata.GetMethodDefinition(handle);
        var signature = method.DecodeSignature(formatter, instantiation);
        return TypeName(method.GetDeclaringType()) + "::" + Naming.MethodSignatureText(signature, Metadata.GetString(method.Name));
    }

    public string FieldDisplayName(FieldDefinitionHandle handle, TypeNameFormatter formatter, Instantiation instantiation)
    {
        var field = Metadata.GetFieldDefinition(handle);
        var type = field.DecodeSignature(formatter, instantiation);
        return TypeName(field.GetDeclaringType()) + "::" + Metadata.GetString(field.Name) + " : " + type.Display;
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
        var key = MetadataTokens.GetToken(declaring).ToString("X8") + "|" + declaringInstantiation.Key + "|" + name + "|" + signatureText;
        if (_methodCache.TryGetValue(key, out var cached)) return cached;
        MethodDefinitionHandle? found = null;
        foreach (var handle in Metadata.GetTypeDefinition(declaring).GetMethods())
        {
            var method = Metadata.GetMethodDefinition(handle);
            if (!Metadata.StringComparer.Equals(method.Name, name)) continue;
            var signature = method.DecodeSignature(formatter, declaringInstantiation);
            if (Naming.MethodSignatureText(signature, name) == signatureText)
            {
                found = handle;
                break;
            }
        }
        _methodCache[key] = found;
        return found;
    }

    public FieldDefinitionHandle? FindField(TypeDefinitionHandle declaring, string name, string fieldTypeDisplay, TypeNameFormatter formatter, Instantiation declaringInstantiation)
    {
        foreach (var handle in Metadata.GetTypeDefinition(declaring).GetFields())
        {
            var field = Metadata.GetFieldDefinition(handle);
            if (!Metadata.StringComparer.Equals(field.Name, name)) continue;
            var type = field.DecodeSignature(formatter, declaringInstantiation);
            if (type.Display == fieldTypeDisplay) return handle;
        }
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
        var index = new Dictionary<string, TypeDefinitionHandle>(Metadata.TypeDefinitions.Count, StringComparer.Ordinal);
        foreach (var handle in Metadata.TypeDefinitions) index.TryAdd(Naming.TypeDefinitionFullName(Metadata, handle), handle);
        Interlocked.CompareExchange(ref _typesByName, index, null);
    }

    public void Dispose()
    {
        PE.Dispose();
        _stream.Dispose();
    }
}
