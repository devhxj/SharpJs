using System.Security.Cryptography;
using System.Reflection.PortableExecutable;
using System.Text;
using SharpJs.Compiler.Bindings;

namespace SharpJs.Compiler.Metadata;

/// <summary>
/// Input-hash stamp file manager for incremental <c>sharpjs emit --incremental</c> builds (GOAL §9).
/// </summary>
public static class IncrementalCache
{
    public const string StampFileName = ".sharpjs.hash";

    public static string ComputeInputHash(AssemblySet set, string? assetsFilePath = null, IEnumerable<string>? bindingAssemblyPaths = null, bool sourceMap = false)
    {
        using var sha = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        if (sourceMap) sha.AppendData("source-map-v3\0"u8);
        var digests = new Dictionary<string, byte[]>(ModuleOutputPath.Comparer);

        void Feed(string label, string filePath)
        {
            sha.AppendData(Encoding.UTF8.GetBytes(label));
            sha.AppendData([0]);
            if (!File.Exists(filePath))
            {
                sha.AppendData([0]);
                return;
            }
            var fullPath = Path.GetFullPath(filePath);
            if (!digests.TryGetValue(fullPath, out var digest))
            {
                using var stream = File.OpenRead(fullPath);
                digests[fullPath] = digest = SHA256.HashData(stream);
            }
            sha.AppendData([1]);
            sha.AppendData(digest);
        }

        // Resolve the closure separately. Loading references into the compilation set here
        // would change which assemblies ModuleScanner sees in incremental builds.
        using var inputs = AssemblySet.Open(set.Main.Path, set.SearchDirectories);
        Feed("compiler", typeof(IncrementalCache).Assembly.Location);
        Feed(Ir.ILAstPipeline.ExecutionProfile, typeof(ICSharpCode.Decompiler.IL.ILFunction).Assembly.Location);
        Feed("main:" + set.Main.Name, set.Main.Path);
        foreach (var loaded in set.Assemblies.Skip(1))
            inputs.LoadFile(loaded.Path);

        if (BindingScanner.FindCoreWebPath() is { } coreWeb)
            inputs.LoadFile(coreWeb);
        if (BindingScanner.FindCoreBindingsPath() is { } coreBindings)
            inputs.LoadFile(coreBindings);
        if (BindingScanner.FindCoreRuntimePath() is { } coreRuntime)
            inputs.LoadFile(coreRuntime);
        // BindingTable.Merge gives the last override precedence, so order is significant.
        foreach (var binding in bindingAssemblyPaths ?? [])
        {
            Feed("binding:" + Path.GetFileName(binding), binding);
            if (File.Exists(binding)) inputs.LoadFile(binding);
        }

        // ResolveAssembly follows the same first-match search order as the compiler
        // and appends each newly discovered assembly once, including transitive --ref inputs.
        for (var i = 0; i < inputs.Assemblies.Count; i++)
        {
            var assembly = inputs.Assemblies[i];
            if (i > 0) Feed("dll:" + assembly.Name, assembly.Path);
            // Both modes consume local names and lexical scopes.
            {
                // Embedded PDBs already participate through the PE digest.
                if (assembly.PE.PEHeaders.CorHeader is not null)
                {
                    foreach (var entry in assembly.PE.ReadDebugDirectory())
                    {
                        if (entry.Type != DebugDirectoryEntryType.CodeView) continue;
                        var name = Path.GetFileName(assembly.PE.ReadCodeViewDebugDirectoryData(entry).Path.Replace('\\', '/'));
                        Feed("symbols:" + assembly.Name, Path.Combine(Path.GetDirectoryName(assembly.Path)!, name));
                    }
                }
            }
            foreach (var reference in assembly.Metadata.AssemblyReferences)
                inputs.ResolveAssembly(assembly.Metadata, reference);
        }

        if (!string.IsNullOrWhiteSpace(assetsFilePath))
        {
            Feed("assets", assetsFilePath);
            foreach (var assetDll in ProjectAssetsReader.GetRuntimeAssemblyPaths(assetsFilePath))
                Feed("asset-dll:" + Path.GetFileName(assetDll), assetDll);
        }

        return Convert.ToHexString(sha.GetHashAndReset());
    }

    public static bool IsUpToDate(string outputDirectory, string inputHash)
    {
        var stampPath = Path.Combine(outputDirectory, StampFileName);
        if (!File.Exists(stampPath)) return false;

        var lines = File.ReadAllLines(stampPath, Encoding.UTF8);
        // Old input-only stamps are misses, but their path lists still support stale cleanup.
        if (lines.Length < 2 || inputHash.Length == 0 || !lines[0].StartsWith(inputHash + " ", StringComparison.Ordinal))
            return false;
        var digest = OutputDigest(outputDirectory, lines.Skip(1));
        return digest is not null && lines[0] == inputHash + " " + digest;
    }

    private static string? OutputDigest(string directory, IEnumerable<string> outputs)
    {
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        foreach (var rel in outputs)
        {
            if (string.IsNullOrWhiteSpace(rel) || Path.IsPathRooted(rel) || rel.Contains('\\') || rel.Split('/').Contains(".."))
                return null;
            var full = Path.Combine(directory, rel);
            if (!File.Exists(full)) return null;
            using var stream = File.OpenRead(full);
            hash.AppendData(Encoding.UTF8.GetBytes(rel + "\0"));
            hash.AppendData(SHA256.HashData(stream));
        }
        return Convert.ToHexString(hash.GetHashAndReset());
    }

    /// <summary>Invalidate the previous hash before mutating files, preserving the manifest for stale output cleanup.</summary>
    public static void InvalidateStamp(string outputDirectory)
    {
        var path = Path.Combine(outputDirectory, StampFileName);
        if (!File.Exists(path)) return;
        var lines = File.ReadAllLines(path, Encoding.UTF8);
        if (lines.Length > 0 && lines[0].Length > 0)
            WriteStamp(outputDirectory, string.Empty, lines.Skip(1));
    }

    /// <summary>Deletes files recorded in the previous stamp that are no longer emitted, preventing stale orphan outputs.</summary>
    public static int CleanStaleOutputs(string outputDirectory, IEnumerable<string> currentRelativeOutputs)
    {
        var stampPath = Path.Combine(outputDirectory, StampFileName);
        if (!File.Exists(stampPath)) return 0;

        var current = new HashSet<string>(currentRelativeOutputs, ModuleOutputPath.Comparer);
        var rootFull = Path.GetFullPath(outputDirectory);
        var rootPrefix = rootFull.EndsWith(Path.DirectorySeparatorChar) ? rootFull : rootFull + Path.DirectorySeparatorChar;
        var comparison = OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
        var lines = File.ReadAllLines(stampPath, Encoding.UTF8);
        var removed = 0;

        for (var i = 1; i < lines.Length; i++)
        {
            var rel = lines[i].Trim();
            if (rel.Length == 0 || current.Contains(rel)) continue;
            var full = Path.GetFullPath(Path.Combine(rootFull, rel.Replace('/', Path.DirectorySeparatorChar)));
            if (!full.StartsWith(rootPrefix, comparison) || !File.Exists(full)) continue;
            File.Delete(full);
            removed++;

            var dir = Path.GetDirectoryName(full);
            while (!string.IsNullOrEmpty(dir) &&
                   dir.StartsWith(rootPrefix, comparison) &&
                   !string.Equals(dir, rootFull, comparison) &&
                   Directory.Exists(dir) &&
                   !Directory.EnumerateFileSystemEntries(dir).Any())
            {
                Directory.Delete(dir);
                dir = Path.GetDirectoryName(dir);
            }
        }

        return removed;
    }

    public static void WriteStamp(string outputDirectory, string inputHash, IEnumerable<string> relativeOutputs)
    {
        Directory.CreateDirectory(outputDirectory);
        var outputs = relativeOutputs.Order(StringComparer.Ordinal).ToArray();
        var digest = inputHash.Length == 0 ? null : OutputDigest(outputDirectory, outputs);
        var lines = outputs.Prepend(digest is null ? string.Empty : inputHash + " " + digest);
        var stamp = Path.Combine(outputDirectory, StampFileName);
        var temporary = stamp + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            File.WriteAllLines(temporary, lines, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
            File.Move(temporary, stamp, overwrite: true);
        }
        finally
        {
            File.Delete(temporary);
        }
    }
}
