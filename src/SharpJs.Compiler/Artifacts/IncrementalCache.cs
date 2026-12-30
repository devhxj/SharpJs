using System.Security.Cryptography;
using System.Reflection.PortableExecutable;
using System.Text;
using SharpJs.Compiler.Bindings;

namespace SharpJs.Compiler.Metadata;

/// <summary>
/// 编译产物发布清单。首行在增量模式下记录输入和产物摘要，其余各行逐个记录本次发布的相对路径。
/// </summary>
public static class IncrementalCache
{
    public const string StampFileName = ModuleOutputPath.CacheStamp;

    /// <summary>只在编译成功后发布。全量发射也更新归属清单，空首行保证下次增量构建重新核对输入。</summary>
    internal static void Publish(string outputDirectory, CompilationResult result, string? inputHash)
    {
        var paths = result.Files.Select(static file => file.RelativePath).ToArray();
        if (!result.Success) throw new InvalidOperationException("Cannot publish a failed compilation.");
        var stage = Path.Combine(outputDirectory, ".sharpjs-" + Guid.NewGuid().ToString("N"));
        var payload = Path.Combine(stage, "files");
        var previous = Path.Combine(stage, "previous");
        var transaction = new OutputPublication(outputDirectory, previous);
        try
        {
            // 在同一个卷上完整写出并校验新一代文件。即使写满磁盘，线上文件和旧清单仍然可用。
            result.WriteTo(payload);
            WriteStamp(payload, inputHash ?? string.Empty, paths);
            transaction.Install(payload, paths, ReadStamp(outputDirectory).Skip(1));
        }
        finally
        {
            if (!transaction.NeedsRecovery && Directory.Exists(stage)) Directory.Delete(stage, recursive: true);
        }
    }

    private static string[] ReadStamp(string outputDirectory)
    {
        var path = Path.Combine(outputDirectory, StampFileName);
        return File.Exists(path) && !OutputDirectory.IsLink(path) ? File.ReadAllLines(path, Encoding.UTF8) : [];
    }

    public static string ComputeInputHash(AssemblySet set, string? assetsFilePath = null,
        bool sourceMap = false,
        string? targetFramework = null, string? runtimeIdentifier = null, IReadOnlySet<string>? topLevelAwaitModules = null)
    {
        using var sha = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        if (sourceMap) sha.AppendData("source-map-v3\0"u8);
        if (topLevelAwaitModules != null)
            foreach (var path in topLevelAwaitModules.Order(StringComparer.Ordinal))
                sha.AppendData(Encoding.UTF8.GetBytes("top-level-await:" + path + "\0"));
        var digests = new Dictionary<string, byte[]>(ModuleOutputPath.Comparer);

        void Feed(string label, string? filePath)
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
        // would change which assemblies contribute module roots in incremental builds.
        using var inputs = AssemblySet.Open(set.Main.Path, set.SearchDirectories);
        // 使用实际加载映像的构建身份。单文件宿主没有可读取的 Assembly.Location。
        // MVID 仅参与本地缓存失效，不参与任意 JS 名称、输入兼容性或输出内容。
        sha.AppendData(typeof(IncrementalCache).Module.ModuleVersionId.ToByteArray());
        sha.AppendData(typeof(ICSharpCode.Decompiler.IL.ILFunction).Module.ModuleVersionId.ToByteArray());
        sha.AppendData(typeof(Acornima.Parser).Module.ModuleVersionId.ToByteArray());
        sha.AppendData(Encoding.UTF8.GetBytes(Ir.ILAstPipeline.ExecutionProfile));
        Feed("main:" + set.Main.Name, set.Main.Path);
        foreach (var loaded in set.Assemblies.Skip(1))
            inputs.LoadFile(loaded.Path);

        // 缺失映像也必须进入输入指纹，防止同名的无关文件遮蔽实际依赖的变化。
        IncludeContract(ContractNames.WebAssembly, BindingScanner.SelectWebPath(inputs));
        IncludeContract(WhiteList.AssemblyName, BindingScanner.FindBclPath());

        void IncludeContract(string name, string? path)
        {
            Feed("producer:" + name, path);
            if (path != null) inputs.LoadFile(path);
        }

        // ResolveAssembly follows the same first-match search order as the compiler
        // and appends each newly discovered assembly once, including transitive dependencies in referenced directories.
        for (var i = 0; i < inputs.Assemblies.Count; i++)
        {
            var assembly = inputs.Assemblies[i];
            if (i > 0) Feed("dll:" + assembly.Name, assembly.Path);
            // Both modes use lexical scopes. Embedded symbols already contribute
            // to the PE digest, so only a sidecar PDB needs its own input entry.
            try
            {
                foreach (var entry in assembly.PE.ReadDebugDirectory())
                {
                    if (entry.Type != DebugDirectoryEntryType.CodeView) continue;
                    var name = Path.GetFileName(assembly.PE.ReadCodeViewDebugDirectoryData(entry).Path.Replace('\\', '/'));
                    Feed("symbols:" + assembly.Name, Path.Combine(Path.GetDirectoryName(assembly.Path)!, name));
                }
            }
            catch (BadImageFormatException)
            {
                // 与 SourceSymbols 一致。损坏的调试目录已经包含在 PE 摘要中，真正读取符号时给出诊断。
                sha.AppendData("invalid-debug-directory\0"u8);
            }
            foreach (var reference in assembly.Metadata.AssemblyReferences)
                inputs.ResolveAssembly(assembly.Metadata, reference);
        }

        if (!string.IsNullOrWhiteSpace(assetsFilePath))
        {
            Feed("assets", assetsFilePath);
            foreach (var assetDll in ProjectAssetsReader.GetRuntimeAssemblyPaths(assetsFilePath, targetFramework, runtimeIdentifier))
                Feed("asset-dll:" + Path.GetFileName(assetDll), assetDll);
        }

        return Convert.ToHexString(sha.GetHashAndReset());
    }

    /// <summary>仅在发布成功或缓存经摘要验证后读取。构建宿主用同一份所有权清单跟踪产物。</summary>
    internal static IEnumerable<string> PublishedFiles(string directory)
    {
        var output = new OutputDirectory(directory);
        foreach (var path in ReadStamp(directory).Skip(1))
            if (output.TryResolve(path, out var full)) yield return full;
        yield return Path.GetFullPath(Path.Combine(directory, StampFileName));
    }

    public static bool IsUpToDate(string outputDirectory, string inputHash)
    {
        var lines = ReadStamp(outputDirectory);
        if (lines.Length < 2 || inputHash.Length == 0 || !lines[0].StartsWith(inputHash + " ", StringComparison.Ordinal))
            return false;
        var digest = OutputDigest(outputDirectory, lines.Skip(1));
        return digest is not null && lines[0] == inputHash + " " + digest;
    }

    private static string? OutputDigest(string directory, IEnumerable<string> outputs)
    {
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        var output = new OutputDirectory(directory);
        foreach (var rel in outputs)
        {
            if (!output.TryResolve(rel, out var full) || !File.Exists(full)) return null;
            using var stream = File.OpenRead(full);
            hash.AppendData(Encoding.UTF8.GetBytes(rel + "\0"));
            hash.AppendData(SHA256.HashData(stream));
        }
        return Convert.ToHexString(hash.GetHashAndReset());
    }

    /// <summary>Deletes files recorded in the previous stamp that are no longer emitted, preventing stale orphan outputs.</summary>
    public static int CleanStaleOutputs(string outputDirectory, IEnumerable<string> currentRelativeOutputs)
    {
        var lines = ReadStamp(outputDirectory);
        var current = new HashSet<string>(currentRelativeOutputs, ModuleOutputPath.Comparer);
        var output = new OutputDirectory(outputDirectory);
        var removed = 0;

        for (var i = 1; i < lines.Length; i++)
        {
            var rel = lines[i];
            if (rel.Length == 0 || current.Contains(rel)) continue;
            if (!output.TryResolve(rel, out var full) || !File.Exists(full)) continue;
            File.Delete(full);
            removed++;

            output.RemoveEmptyParents(full);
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
