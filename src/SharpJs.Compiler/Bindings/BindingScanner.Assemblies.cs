using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Bindings;

public static partial class BindingScanner
{
    public static string? FindCoreWebPath() => FindAdjacentAssembly(CoreWebAssemblyFileName);

    public static string? FindCoreBindingsPath() => FindAdjacentAssembly(CoreBindingsAssemblyFileName);

    public static string? FindCoreRuntimePath() => FindAdjacentAssembly(CoreRuntimeAssemblyFileName);

    /// <summary>缺失映像也必须进入输入指纹，防止应用目录的同名引用掩盖工具依赖的变化。</summary>
    internal static IEnumerable<(string Name, string? Path)> BuiltInPaths() =>
        ContractNames.Producers.Prepend(ContractNames.WebAssembly).Select(name => (name, FindAdjacentAssembly(name + ".dll")));

    private static string? FindAdjacentAssembly(string fileName)
    {
        var compilerDir = Path.GetDirectoryName(typeof(BindingScanner).Assembly.Location);
        if (!string.IsNullOrEmpty(compilerDir))
        {
            var nextToCompiler = Path.Combine(compilerDir, fileName);
            if (File.Exists(nextToCompiler)) return nextToCompiler;
        }
        var inBaseDir = Path.Combine(AppContext.BaseDirectory, fileName);
        return File.Exists(inBaseDir) ? inBaseDir : null;
    }

    // AssemblySet 按简单名去重。即使业务程序集抢先占用同名槽，也必须与生成器记录的映像身份一致。
    private static IEnumerable<(LoadedAssembly Assembly, BindingDeclarations Source)> LoadAssemblies(
        AssemblySet set, List<Diagnostic> diagnostics)
    {
        foreach (var (name, path) in BuiltInPaths())
        {
            if (path == null)
            {
                diagnostics.Add(new(DiagnosticIds.UnmappedApi, DiagnosticSeverity.Error, $"缺少内置程序集 {name}。"));
                continue;
            }
            var assembly = set.LoadFile(path);
            if (name == ContractNames.WebAssembly)
            {
                if (!WebProjection.IsPlatform(assembly))
                    diagnostics.Add(new(DiagnosticIds.UnmappedApi, DiagnosticSeverity.Error,
                        $"内置程序集 {name} 与编译器的 JS 平台声明映像不一致（{assembly.Path}）。"));
                continue;
            }
            if (assembly.Name != name || WhiteList.Find(assembly) is not { } source)
            {
                diagnostics.Add(new(DiagnosticIds.UnmappedApi, DiagnosticSeverity.Error,
                    $"内置程序集 {name} 与生成白名单的映像不一致（{assembly.Path}）。"));
                continue;
            }
            yield return (assembly, source);
        }
    }
}
