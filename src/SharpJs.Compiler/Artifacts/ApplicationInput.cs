using System.Collections.Immutable;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler;

/// <summary>一个目标框架下的实现程序集及搜索路径。宿主负责选择目标和实现目录。</summary>
/// <remarks>仅按入口目录、显式引用和所选 NuGet 运行时资产的顺序解析。编译器进程自己的框架不参与选择。</remarks>
public sealed record ApplicationInput(string AssemblyPath, IReadOnlyList<string> References,
    string? AssetsFile = null, string? TargetFramework = null, string? RuntimeIdentifier = null)
{
    /// <summary>打开与发布相同的依赖集合供分析。调用方负责释放映像。</summary>
    public AssemblySet Open()
    {
        var directories = new List<string> { Path.GetDirectoryName(Path.GetFullPath(AssemblyPath))! };
        directories.AddRange(References);
        if (AssetsFile != null)
            directories.AddRange(ProjectAssetsReader.GetRuntimeSearchDirectories(AssetsFile, TargetFramework, RuntimeIdentifier));
        return AssemblySet.Open(AssemblyPath, directories);
    }

    /// <summary>核对输入与已有产物摘要，仅在需要时编译。失败保留已发布的一整组文件。</summary>
    public PublicationResult Publish(string outputDirectory, IEnumerable<string> topLevelAwaitModules,
        bool sourceMap = false, bool incremental = true)
    {
        var modules = new HashSet<string>(ModuleOutputPath.Comparer);
        foreach (var raw in topLevelAwaitModules)
        {
            if (!ModuleOutputPath.TryNormalize(raw, out var path, out var reason))
                throw new InvalidDataException($"Top-level await: {reason}.");
            modules.Add(path);
        }

        using var set = Open();
        var hash = incremental
            ? IncrementalCache.ComputeInputHash(set, AssetsFile, sourceMap, TargetFramework, RuntimeIdentifier, modules)
            : null;
        if (hash != null && IncrementalCache.IsUpToDate(outputDirectory, hash))
            return new(true, [.. IncrementalCache.PublishedFiles(outputDirectory)], [], []);

        var result = SharpJsCompiler.Compile(set, modules, sourceMap);
        if (!result.Success) return new(false, [], result.Diagnostics, []);
        IncrementalCache.Publish(outputDirectory, result, hash);
        // 不向构建宿主泄漏已释放的元数据映像。命中缓存和重新编译均从同一份发布清单取文件。
        return new(false, [.. IncrementalCache.PublishedFiles(outputDirectory)], result.Diagnostics, result.MethodTranslations);
    }
}

/// <summary>成功时列出所有归属文件的绝对路径（含发布清单）。失败时仅含诊断，缓存命中时没有方法翻译记录。</summary>
public sealed record PublicationResult(bool Skipped, ImmutableArray<string> Files, ImmutableArray<Diagnostic> Diagnostics,
    ImmutableArray<MethodTranslation> MethodTranslations)
{
    public bool Success => !Diagnostics.Any(static d => d.Severity == DiagnosticSeverity.Error);
}
