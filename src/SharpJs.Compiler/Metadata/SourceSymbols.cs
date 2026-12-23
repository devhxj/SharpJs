using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using SharpJs.Compiler.Diagnostics;

namespace SharpJs.Compiler.Metadata;

internal sealed record SourcePosition(string Document, int Line, int Column);

/// <summary>Portable PDB readers belong to one compilation, not to the process or its search path.</summary>
internal sealed class SourceSymbols(List<Diagnostic> diagnostics) : IDisposable
{
    private readonly Dictionary<LoadedAssembly, MetadataReaderProvider?> _readers = [];
    private readonly Dictionary<(LoadedAssembly, MethodDefinitionHandle), MethodPoints?> _methods = [];

    internal sealed class MethodPoints((int Offset, SourcePosition? Origin)[] points)
    {
        public SourcePosition? At(int offset)
        {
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

    public MethodPoints? Read(LoadedAssembly assembly, MethodDefinitionHandle method)
    {
        if (_methods.TryGetValue((assembly, method), out var cached)) return cached;
        try
        {
            if (!_readers.TryGetValue(assembly, out var provider))
            {
                // PEReader checks the CodeView identity and also supports embedded Portable PDBs.
                assembly.PE.TryOpenAssociatedPortablePdb(assembly.Path,
                    static path => File.Exists(path) ? File.OpenRead(path) : null, out provider, out _);
                _readers.Add(assembly, provider);
            }
            if (provider is null) return null;
            var pdb = provider.GetMetadataReader();
            var info = pdb.GetMethodDebugInformation(method);
            if (info.SequencePointsBlob.IsNil) return _methods[(assembly, method)] = null;
            var points = new List<(int, SourcePosition?)>();
            DocumentHandle last = default;
            var path = string.Empty;
            foreach (var point in info.GetSequencePoints())
            {
                var document = point.Document.IsNil ? info.Document : point.Document;
                if (point.IsHidden || document.IsNil)
                {
                    // Hidden points end the preceding source range.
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
            return _methods[(assembly, method)] = new MethodPoints([.. points]);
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

    public void Dispose()
    {
        foreach (var reader in _readers.Values) reader?.Dispose();
    }
}
