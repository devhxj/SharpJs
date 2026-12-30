using System.Buffers;
using System.Text;
using System.Text.Json;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Emit;

/// <summary>Source Map v3. Generated offsets are measured by Acornima in UTF-16 code units.</summary>
internal sealed class SourceMapWriter
{
    private const string Digits = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789+/";
    private readonly List<(int Offset, SourcePosition Origin)> _marks = [];

    public void Mark(int offset, SourcePosition origin)
    {
        // Keep a statement's visible start when its first token is also a call.
        if (_marks.Count == 0 || _marks[^1].Offset != offset) _marks.Add((offset, origin));
    }

    public string? Serialize(string outputPath, string generated)
    {
        if (_marks.Count == 0) return null;
        var mappings = new StringBuilder();
        var sources = new List<string>();
        var indexes = new Dictionary<string, int>(StringComparer.Ordinal);
        int cursor = 0, lineStart = 0, previousColumn = 0;
        int previousSource = 0, previousLine = 0, previousOriginalColumn = 0;
        var first = true;
        int lastOffset = -1;
        foreach (var (start, origin) in _marks)
        {
            // Acornima may defer a separator until the first token is printed.
            // Resolve it against the final text so a call after an operator
            // maps to the identifier, not the preceding space.
            int offset = start;
            while (offset < generated.Length && generated[offset] is ' ' or '\t') offset++;
            if (offset == lastOffset) continue;
            lastOffset = offset;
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
                sources.Add(origin.Document);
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

        var buffer = new ArrayBufferWriter<byte>();
        using (var writer = new Utf8JsonWriter(buffer))
        {
            writer.WriteStartObject();
            writer.WriteNumber("version", 3);
            writer.WriteString("file", Path.GetFileName(outputPath));
            writer.WriteStartArray("sources");
            foreach (var url in DocumentUrls(sources)) writer.WriteStringValue(url);
            writer.WriteEndArray();
            writer.WriteStartArray("names");
            writer.WriteEndArray();
            writer.WriteString("mappings", mappings.ToString());
            writer.WriteEndObject();
        }
        return Encoding.UTF8.GetString(buffer.WrittenSpan) + "\n";
    }

    /// <summary>绝对文档名只保留足以区分同名源文件的相对后缀，不暴露构建目录。
    /// PDB 中已经相对的路径仍按映射文件所在目录解析。</summary>
    private static IEnumerable<string> DocumentUrls(List<string> sources)
    {
        var paths = sources.Select(static name => name.Replace('\\', '/')).ToArray();
        var parts = paths.Select(static path => path.Split('/')).ToArray();
        var suffixes = new Dictionary<string, int>(StringComparer.Ordinal);
        foreach (var segments in parts)
            for (int i = segments.Length - 1; i >= 0; i--)
            {
                var suffix = string.Join('/', segments, i, segments.Length - i);
                suffixes[suffix] = suffixes.GetValueOrDefault(suffix) + 1;
            }

        for (int i = 0; i < parts.Length; i++)
        {
            var segments = parts[i];
            var path = paths[i];
            if (!path.StartsWith('/') && !Uri.TryCreate(path, UriKind.Absolute, out _))
            {
                yield return string.Join('/', segments.Select(Uri.EscapeDataString));
                continue;
            }
            var start = segments.Length - 1;
            while (start > 1 && suffixes[string.Join('/', segments, start, segments.Length - start)] > 1)
                start--;
            yield return "./" + string.Join('/', segments.Skip(start).Select(Uri.EscapeDataString));
        }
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
