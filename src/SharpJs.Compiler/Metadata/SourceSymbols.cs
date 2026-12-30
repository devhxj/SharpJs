using System.Reflection.Metadata;
using SharpJs.Compiler.Diagnostics;

namespace SharpJs.Compiler.Metadata;

internal sealed record SourcePosition(string Document, int Line, int Column);

/// <summary>Portable PDB readers belong to one compilation, not to the process or its search path.</summary>
internal sealed partial class SourceSymbols(List<Diagnostic> diagnostics, bool includePositions = true) : IDisposable
{
    internal bool IncludePositions { get; } = includePositions;
    private readonly Dictionary<LoadedAssembly, MetadataReaderProvider?> _readers = [];
    private readonly Dictionary<(LoadedAssembly, MethodDefinitionHandle), MethodPoints?> _methods = [];

    internal sealed class MethodPoints
    {
        private readonly (int Offset, SourcePosition? Origin)[] _points;

        public List<(int Index, string Name, int Start, int End)> Locals { get; } = [];

        public MethodPoints((int Offset, SourcePosition? Origin)[] points) => _points = points;

        public SourcePosition? At(int offset)
        {
            var points = _points;
            int low = 0, high = points.Length;
            while (low < high)
            {
                var mid = low + (high - low) / 2;
                if (points[mid].Offset <= offset) low = mid + 1;
                else high = mid;
            }
            return low == 0 ? null : points[low - 1].Origin;
        }
    }

    /// <summary>按方法缓存符号。缺失或损坏的 PDB 不影响验证和执行，读取失败只为该程序集报告一次。</summary>
    public MethodPoints? Read(LoadedAssembly assembly, MethodDefinitionHandle method)
    {
        var key = (assembly, method);
        if (_methods.TryGetValue(key, out var cached)) return cached;
        return _methods[key] = ReadSymbols(assembly, method, ReadMethod);
    }

    private TResult? ReadSymbols<THandle, TResult>(LoadedAssembly assembly, THandle handle,
        Func<MetadataReader, THandle, TResult?> read) where TResult : class
    {
        try
        {
            var pdb = OpenReader(assembly);
            return pdb == null ? null : read(pdb, handle);
        }
        catch (Exception ex) when (ex is BadImageFormatException or IOException or UnauthorizedAccessException)
        {
            if (_readers.Remove(assembly, out var reader)) reader?.Dispose();
            _readers[assembly] = null;
            diagnostics.Add(new Diagnostic(DiagnosticIds.InvalidDebugSymbols, DiagnosticSeverity.Warning,
                $"{assembly.Name} 无法读取调试符号，跳过不可用的源码位置：{ex.Message}"));
            return null;
        }
    }

    private MetadataReader? OpenReader(LoadedAssembly assembly)
    {
        if (!_readers.TryGetValue(assembly, out var provider))
        {
            provider = assembly.OpenPortablePdb();
            _readers.Add(assembly, provider);
        }
        return provider?.GetMetadataReader();
    }

    private MethodPoints? ReadMethod(MetadataReader pdb, MethodDefinitionHandle method)
    {
        // Local names are useful for readable JS even when source maps are disabled.
        var points = IncludePositions ? ReadPositions(pdb, pdb.GetMethodDebugInformation(method)) : [];
        var result = new MethodPoints(points);
        foreach (var handle in pdb.GetLocalScopes(method))
        {
            var scope = pdb.GetLocalScope(handle);
            foreach (var localHandle in scope.GetLocalVariables())
            {
                var local = pdb.GetLocalVariable(localHandle);
                if (local.Attributes.HasFlag(LocalVariableAttributes.DebuggerHidden) || local.Name.IsNil) continue;
                var name = pdb.GetString(local.Name);
                if (JsIdentifier.CanBind(name))
                    result.Locals.Add((local.Index, name, scope.StartOffset, scope.EndOffset));
            }
        }
        return points.Length == 0 && result.Locals.Count == 0 ? null : result;
    }

    private static (int Offset, SourcePosition? Origin)[] ReadPositions(MetadataReader pdb, MethodDebugInformation info)
    {
        if (info.SequencePointsBlob.IsNil) return [];
        var points = new List<(int, SourcePosition?)>();
        DocumentHandle last = default;
        var path = string.Empty;
        foreach (var point in info.GetSequencePoints())
        {
            var document = point.Document.IsNil ? info.Document : point.Document;
            if (point.IsHidden || document.IsNil)
            {
                // A hidden point ends the preceding source range. Dropping it
                // would attribute compiler-generated operations to user code.
                points.Add((point.Offset, null));
                continue;
            }
            if (last != document)
            {
                path = pdb.GetString(pdb.GetDocument(document).Name).Replace('\\', '/');
                last = document;
            }
            points.Add((point.Offset, new SourcePosition(path, point.StartLine, point.StartColumn)));
        }
        return points.ToArray();
    }

    public void Dispose()
    {
        foreach (var reader in _readers.Values) reader?.Dispose();
    }
}
