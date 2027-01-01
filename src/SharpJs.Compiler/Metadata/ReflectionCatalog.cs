using System.Reflection.Metadata;

namespace SharpJs.Compiler.Metadata;

/// <summary>从实际定义构建反射名称。标签只作索引，不从标签猜测泛型元数、嵌套关系或程序集。</summary>
internal sealed class ReflectionCatalog(AssemblySet set, TypeNameFormatter formatter)
{
    internal sealed record Entry(LoadedAssembly Assembly, string Name, string FullName, string? Namespace,
        string? Definition, bool ValueType);

    private readonly SortedDictionary<string, Entry> _entries = new(StringComparer.Ordinal);
    internal IReadOnlyDictionary<string, Entry> Entries => _entries;

    internal Entry? Include(TypeInfo type)
    {
        if (type.IsGenericParameter || TypeFacts.IsOpenGeneric(type.Args)) return null;
        var tag = TypeFacts.RuntimeTypeTag(type);
        if (_entries.TryGetValue(tag, out var known)) return known;

        if (!type.IsNamed && type.Args is [var element] && (TypeShapeInfo.TryGetArray(type, out _, out _) ||
            TypeShapeInfo.IsPointer(type) || TypeShapeInfo.HasByReferenceShape(type)))
        {
            if (Include(element) is not { } item) return null;
            var suffix = type.Display[element.Display.Length..];
            return _entries[tag] = new(item.Assembly, item.Name + suffix, item.FullName + suffix, item.Namespace, null, false);
        }
        if (!TypeFacts.TryResolve(set, type.Owner ?? set.Main, type, out var image, out var definition) &&
            !(type.Source == TypeSource.Other && TypeShapeInfo.PrimitiveCode(type) != default &&
              FrameworkTypeInfo.TryFindCoreType(set, tag, out image, out definition))) return null;

        var metadata = image.Metadata;
        var row = metadata.GetTypeDefinition(definition);
        string name = Escape(metadata.GetString(row.Name));
        string fullName = name;
        var top = row;
        while (top.IsNested)
        {
            top = metadata.GetTypeDefinition(top.GetDeclaringType());
            fullName = Escape(metadata.GetString(top.Name)) + "+" + fullName;
        }
        string? ns = top.Namespace.IsNil ? null : metadata.GetString(top.Namespace);
        fullName = Naming.Join(ns, fullName);
        string? openTag = null;
        if (row.GetGenericParameters().Count > 0)
        {
            var open = image.DefinitionType(definition);
            openTag = TypeFacts.RuntimeTypeTag(open);
            if (!type.Args.IsEmpty)
            {
                Include(open);
                var args = new List<string>();
                foreach (var parameter in type.Args)
                {
                    if (Include(parameter) is not { } arg) return null;
                    args.Add("[" + arg.FullName + ", " + arg.Assembly.FullName + "]");
                }
                fullName += "[" + string.Join(",", args) + "]";
            }
        }
        return _entries[tag] = new(image, name, fullName, ns, openTag, TypeFacts.IsValueType(set, type, formatter));
    }

    // Type.FullName 中的保留字符需要转义。真正的嵌套分隔符由上面的声明链插入。
    private static string Escape(string name)
    {
        if (name.AsSpan().IndexOfAny("\\+,[]*&") < 0) return name;
        var result = new System.Text.StringBuilder();
        foreach (char c in name)
        {
            if (c is '\\' or '+' or ',' or '[' or ']' or '*' or '&') result.Append('\\');
            result.Append(c);
        }
        return result.ToString();
    }
}

public sealed partial class LoadedAssembly
{
    /// <summary>反射使用清单中的版本、区域性和公钥标记，绝不能使用编译进程加载的同名程序集。</summary>
    internal string FullName => field ??= Metadata.IsAssembly ? Metadata.GetAssemblyDefinition().GetAssemblyName().FullName : Name;

    /// <summary>按 ManifestResource 表顺序读取内嵌数据。偏移相对 CLR 资源目录，不能越到同节的其它内容。</summary>
    internal IEnumerable<(string Name, string? Base64)> EmbeddedResources(Func<string, bool> needsData, bool includeNames)
    {
        foreach (var handle in Metadata.ManifestResources)
        {
            var row = Metadata.GetManifestResource(handle);
            var name = Metadata.GetString(row.Name);
            if (!needsData(name))
            {
                if (includeNames) yield return (name, null);
                continue;
            }
            if (!row.Implementation.IsNil)
                throw new BadImageFormatException($"{Name} 的资源 {name} 引用了外部文件或程序集，无法从当前映像提取。");
            var directory = PE.PEHeaders.CorHeader!.ResourcesDirectory;
            if (row.Offset < 0 || row.Offset > directory.Size - sizeof(int))
                throw new BadImageFormatException($"{Name} 的资源 {name} 长度头超出资源目录。");
            var section = PE.GetSectionData(directory.RelativeVirtualAddress);
            int offset = (int)row.Offset;
            if (section.Length < directory.Size)
                throw new BadImageFormatException($"{Name} 的资源目录超出了 PE 节。");
            var block = section.GetReader(offset, directory.Size - offset);
            int length = block.ReadInt32();
            if ((uint)length > (uint)block.RemainingBytes)
                throw new BadImageFormatException($"{Name} 的资源 {name} 数据超出资源目录。");
            yield return (name, Convert.ToBase64String(section.GetContent(offset + sizeof(int), length).AsSpan()));
        }
    }
}
