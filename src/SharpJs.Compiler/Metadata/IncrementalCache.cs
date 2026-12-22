using System.Security.Cryptography;
using System.Text;

namespace SharpJs.Compiler.Metadata;

/// <summary>
/// Input-hash stamp file manager for incremental <c>sharpjs emit --incremental</c> builds (GOAL §9).
/// </summary>
public static class IncrementalCache
{
    public const string StampFileName = ".sharpjs.hash";

    public static string ComputeInputHash(AssemblySet set, string? assetsFilePath = null, IEnumerable<string>? bindingAssemblyPaths = null)
    {
        using var sha = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);

        void Feed(string label, string? filePath)
        {
            var header = Encoding.UTF8.GetBytes(label + "\0");
            sha.AppendData(header);
            if (filePath is null || !File.Exists(filePath)) return;
            sha.AppendData(File.ReadAllBytes(filePath));
            sha.AppendData([0]);
        }

        // Compiler identity invalidates stale outputs when SharpJs, SharpJs.Web, or core bindings are rebuilt.
        Feed("compiler", typeof(IncrementalCache).Assembly.Location);
        if (SharpJs.Compiler.Bindings.BindingScanner.FindCoreWebPath() is { } coreWeb)
            Feed("core-web", coreWeb);
        if (SharpJs.Compiler.Bindings.BindingScanner.FindCoreBindingsPath() is { } coreBindings)
            Feed("core-bindings", coreBindings);
        if (bindingAssemblyPaths is not null)
        {
            foreach (var bp in bindingAssemblyPaths.OrderBy(static p => p, StringComparer.OrdinalIgnoreCase))
                Feed("binding:" + Path.GetFileName(bp), bp);
        }

        var mainDir = Path.GetDirectoryName(set.Main.Path);
        if (!string.IsNullOrEmpty(mainDir) && Directory.Exists(mainDir))
        {
            foreach (var dll in Directory.GetFiles(mainDir, "*.dll").OrderBy(static p => p, StringComparer.OrdinalIgnoreCase))
            {
                var simple = Path.GetFileNameWithoutExtension(dll);
                if (simple is "System.Private.CoreLib" or "System.Runtime" or "mscorlib" or "netstandard") continue;
                Feed("dll:" + simple, dll);
            }
        }
        else
        {
            Feed("asm:" + set.Main.Name, set.Main.Path);
        }

        if (!string.IsNullOrWhiteSpace(assetsFilePath))
            Feed("assets", assetsFilePath);

        return Convert.ToHexString(sha.GetHashAndReset());
    }

    public static bool IsUpToDate(string outputDirectory, string inputHash)
    {
        var stampPath = Path.Combine(outputDirectory, StampFileName);
        if (!File.Exists(stampPath)) return false;

        var lines = File.ReadAllLines(stampPath, Encoding.UTF8);
        if (lines.Length == 0 || !string.Equals(lines[0].Trim(), inputHash, StringComparison.Ordinal))
            return false;

        for (var i = 1; i < lines.Length; i++)
        {
            var rel = lines[i].Trim();
            if (rel.Length == 0) continue;
            var full = Path.Combine(outputDirectory, rel.Replace('/', Path.DirectorySeparatorChar));
            if (!File.Exists(full)) return false;
        }
        return true;
    }

    public static void WriteStamp(string outputDirectory, string inputHash, IEnumerable<string> relativeOutputs)
    {
        Directory.CreateDirectory(outputDirectory);
        var lines = new List<string> { inputHash };
        lines.AddRange(relativeOutputs.OrderBy(static p => p, StringComparer.Ordinal));
        File.WriteAllLines(Path.Combine(outputDirectory, StampFileName), lines, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
    }
}
