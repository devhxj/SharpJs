using System.Text;
using System.Text.Json;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Emit;

/// <summary>Source Map v3. Generated offsets are measured by Acornima in UTF-16 code units.</summary>
internal sealed class SourceMapWriter
{
    private const string Digits = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789+/";
    private readonly List<(int Offset, SourcePosition Origin)> _marks = [];

    public void Mark(int offset, SourcePosition origin) => _marks.Add((offset, origin));

    public string? Serialize(string outputPath, string generated)
    {
        if (_marks.Count == 0) return null;
        var mappings = new StringBuilder();
        var sources = new List<string>();
        var indexes = new Dictionary<string, int>(StringComparer.Ordinal);
        int cursor = 0, lineStart = 0, previousColumn = 0;
        int previousSource = 0, previousLine = 0, previousOriginalColumn = 0;
        var first = true;
        foreach (var (offset, origin) in _marks)
        {
            while (cursor < offset)
            {
                var c = generated[cursor++];
                if (c is not ('\n' or '\r' or '\u2028' or '\u2029')) continue;
                if (c == '\r' && cursor < offset && generated[cursor] == '\n') cursor++;
                mappings.Append(';');
                lineStart = cursor;
                previousColumn = 0;
                first = true;
            }
            if (!indexes.TryGetValue(origin.Document, out var source))
            {
                source = sources.Count;
                indexes.Add(origin.Document, source);
                sources.Add(DocumentUrl(origin.Document));
            }

            if (!first) mappings.Append(',');
            first = false;
            var column = offset - lineStart;
            var originalLine = origin.Line - 1;
            var originalColumn = Math.Max(0, origin.Column - 1);
            AppendVlq(mappings, column - previousColumn);
            AppendVlq(mappings, source - previousSource);
            AppendVlq(mappings, originalLine - previousLine);
            AppendVlq(mappings, originalColumn - previousOriginalColumn);
            previousColumn = column;
            previousSource = source;
            previousLine = originalLine;
            previousOriginalColumn = originalColumn;
        }

        return JsonSerializer.Serialize(new
        {
            version = 3,
            file = Path.GetFileName(outputPath),
            sources,
            names = Array.Empty<string>(),
            mappings = mappings.ToString()
        }) + "\n";
    }

    private static string DocumentUrl(string path)
    {
        if (Uri.TryCreate(path, UriKind.Absolute, out var uri) && uri.IsFile) return uri.AbsoluteUri;
        // Relative PDB paths are relative to the map, never to the compiler's current directory.
        return string.Join('/', path.Split('/').Select(Uri.EscapeDataString));
    }

    private static void AppendVlq(StringBuilder output, int value)
    {
        var bits = value < 0 ? ((uint)-value << 1) | 1u : (uint)value << 1;
        do
        {
            var digit = (int)(bits & 31);
            bits >>= 5;
            output.Append(Digits[bits == 0 ? digit : digit | 32]);
        } while (bits != 0);
    }
}
