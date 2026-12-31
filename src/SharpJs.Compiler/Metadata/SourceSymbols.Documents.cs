using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using ICSharpCode.Decompiler.DebugInfo;

namespace SharpJs.Compiler.Metadata;

internal sealed partial class SourceSymbols
{
    private readonly Dictionary<(LoadedAssembly, TypeDefinitionHandle), ModuleOutputPath.SourceFile?> _modules = [];

    /// <summary>按 TypeDef 收集声明所在的文档。模块归属始终读取符号，不受 Source Map 开关影响。</summary>
    /// <remarks>定位文件只使用匹配的 Portable PDB，从不打开文档指向的路径。没有独立文档的嵌套类型
    /// 归入外围声明，静态字段和闭合类型即使有多处使用也只产生一次声明。</remarks>
    internal ModuleOutputPath.SourceFile? SourceModule(LoadedAssembly assembly, TypeDefinitionHandle type)
    {
        if (_modules.TryGetValue((assembly, type), out var known)) return known;
        var declaration = assembly.Metadata.GetTypeDefinition(type);
        var path = ReadSymbols(assembly, (assembly, type), static (pdb, key) =>
        {
            var (image, handle) = key;
            var metadata = image.Metadata;
            var definition = metadata.GetTypeDefinition(handle);
            var name = Naming.StripArity(metadata.GetString(definition.Name));
            var outer = definition;
            while (outer.IsNested) outer = metadata.GetTypeDefinition(outer.GetDeclaringType());
            return ModuleOutputPath.FromSource(metadata.GetString(outer.Namespace), name, Documents(pdb, image, handle));
        });
        if (path == null && declaration.IsNested) path = SourceModule(assembly, declaration.GetDeclaringType());
        return _modules[(assembly, type)] = path;
    }

    private static IEnumerable<string> Documents(MetadataReader pdb, LoadedAssembly assembly, TypeDefinitionHandle type)
    {
        // Roslyn 为没有序列点的声明部分（如空类、仅字段或 partial 的其中一份）记录附加文档。
        // 其 blob 是一串压缩的 Document 行号，行号只用于在当前 PDB 中取回文档名。
        var documents = new HashSet<DocumentHandle>();
        foreach (var attribute in pdb.GetCustomDebugInformation(type))
        {
            var info = pdb.GetCustomDebugInformation(attribute);
            if (pdb.GetGuid(info.Kind) != KnownGuids.TypeDefinitionDocuments) continue;
            var data = pdb.GetBlobReader(info.Value);
            while (data.RemainingBytes != 0)
            {
                var row = data.ReadCompressedInteger();
                if (row <= 0 || row > pdb.Documents.Count) throw new BadImageFormatException("Invalid type document.");
                documents.Add(MetadataTokens.DocumentHandle(row));
            }
        }
        foreach (var method in assembly.Metadata.GetTypeDefinition(type).GetMethods())
        {
            var info = pdb.GetMethodDebugInformation(method);
            if (!info.Document.IsNil) documents.Add(info.Document);
            else if (!info.SequencePointsBlob.IsNil)
                foreach (var point in info.GetSequencePoints())
                    if (!point.IsHidden && !point.Document.IsNil) documents.Add(point.Document);
        }
        foreach (var handle in documents) yield return pdb.GetString(pdb.GetDocument(handle).Name);
    }
}
