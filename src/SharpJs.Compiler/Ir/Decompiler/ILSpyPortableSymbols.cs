using System.Reflection.Metadata;
using ICSharpCode.Decompiler.DebugInfo;
using DebugPoint = ICSharpCode.Decompiler.DebugInfo.SequencePoint;

namespace SharpJs.Compiler.Ir;

/// <summary>将会话持有的 Portable PDB 适配为 ILSpy 的序列点和局部变量信息。</summary>
/// <remarks>同一槽可在不同作用域复用。若可见名称不唯一，让 ILSpy 自行命名。</remarks>
internal sealed class ILSpyPortableSymbols(MetadataReader pdb, string path) : IDebugInfoProvider
{
    // Portable PDB 自定义调试信息的 Kind 标识。动态标志按位存放，元组名称以 NUL 分隔。
    private static readonly Guid DynamicLocals = new("83c563c4-b4f3-47d5-b824-ba5441477ea8");
    private static readonly Guid TupleElementNames = new("ed9fdf71-8879-4747-8ed3-fe5ede3ce710");

    public string Description => "Portable PDB";
    public string SourceFileName => path;
    public IList<DebugPoint> GetSequencePoints(MethodDefinitionHandle method)
    {
        var info = pdb.GetMethodDebugInformation(method);
        var points = new List<DebugPoint>();
        foreach (var point in info.GetSequencePoints())
        {
            var document = point.Document.IsNil ? info.Document : point.Document;
            points.Add(new DebugPoint {
                Offset = point.Offset, StartLine = point.StartLine, StartColumn = point.StartColumn,
                EndLine = point.EndLine, EndColumn = point.EndColumn,
                DocumentUrl = document.IsNil ? string.Empty : pdb.GetString(pdb.GetDocument(document).Name)
            });
        }
        return points;
    }

    private IEnumerable<LocalVariableHandle> Variables(MethodDefinitionHandle method) =>
        pdb.GetLocalScopes(method).SelectMany(h => pdb.GetLocalScope(h).GetLocalVariables());

    public IList<Variable> GetVariables(MethodDefinitionHandle method) => Variables(method)
        .Select(pdb.GetLocalVariable).Select(v => new Variable(v.Index, pdb.GetString(v.Name))).ToArray();

    public bool TryGetName(MethodDefinitionHandle method, int index, out string name)
    {
        name = string.Empty;
        foreach (var handle in Variables(method))
        {
            var local = pdb.GetLocalVariable(handle);
            if (local.Index != index || local.Attributes.HasFlag(LocalVariableAttributes.DebuggerHidden)) continue;
            var candidate = pdb.GetString(local.Name);
            if (name.Length != 0 && name != candidate) return false;
            name = candidate;
        }
        return name.Length > 0;
    }

    public bool TryGetExtraTypeInfo(MethodDefinitionHandle method, int index, out PdbExtraTypeInfo extraTypeInfo)
    {
        extraTypeInfo = default;
        foreach (var handle in Variables(method))
        {
            if (pdb.GetLocalVariable(handle).Index != index) continue;
            foreach (var entry in pdb.GetCustomDebugInformation(handle))
            {
                var info = pdb.GetCustomDebugInformation(entry);
                var kind = pdb.GetGuid(info.Kind);
                var bytes = pdb.GetBlobBytes(info.Value);
                if (kind == DynamicLocals)
                    extraTypeInfo.DynamicFlags = [.. new System.Collections.BitArray(bytes).Cast<bool>()];
                if (kind == TupleElementNames)
                    extraTypeInfo.TupleElementNames = System.Text.Encoding.UTF8.GetString(bytes).Split('\0')[..^1];
            }
            return extraTypeInfo.TupleElementNames != null || extraTypeInfo.DynamicFlags != null;
        }
        return false;
    }
}
