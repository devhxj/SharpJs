using System.Collections.Immutable;
using System.Runtime.InteropServices;
using Microsoft.CodeAnalysis;

namespace SharpJs.Tests;

/// <summary>为 Roslyn 编译的业务样本提供共享框架和公开 Web 契约。</summary>
/// <remarks>测试进程同时加载编译器、自举模块与测试框架。直接转交进程的引用列表会让应用看到这些实现。</remarks>
internal static class ApplicationReferences
{
    internal static ImmutableArray<MetadataReference> Default { get; } = Load();

    private static ImmutableArray<MetadataReference> Load()
    {
        var framework = Path.TrimEndingDirectorySeparator(RuntimeEnvironment.GetRuntimeDirectory());
        var paths = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
            .Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries)
            .Where(path => Path.GetDirectoryName(path) == framework)
            .Append(typeof(Web.ESModuleAttribute).Assembly.Location);
        return [.. paths.Distinct(StringComparer.Ordinal).Select(path => MetadataReference.CreateFromFile(path))];
    }
}
