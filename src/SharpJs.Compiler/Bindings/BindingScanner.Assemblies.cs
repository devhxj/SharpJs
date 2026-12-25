using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Bindings;

public static partial class BindingScanner
{
    public static string? FindCoreWebPath() => FindAdjacentAssembly(CoreWebAssemblyFileName);

    public static string? FindCoreBindingsPath() => FindAdjacentAssembly(CoreBindingsAssemblyFileName);

    public static string? FindCoreRuntimePath() => FindAdjacentAssembly(CoreRuntimeAssemblyFileName);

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

    private static List<LoadedAssembly> LoadAssemblies(AssemblySet set, List<Diagnostic> diagnostics,
        IEnumerable<string>? extraBindingAssemblyPaths, bool includeCoreBindings)
    {
        var paths = new List<string>();
        // Runtime code needs the host projections even with a caller-supplied BCL table.
        if (FindCoreRuntimePath() is { } runtimePath)
            paths.Add(runtimePath);
        if (FindCoreWebPath() is { } webPath)
            paths.Add(webPath);
        if (includeCoreBindings && FindCoreBindingsPath() is { } corePath)
            paths.Add(corePath);
        if (extraBindingAssemblyPaths is not null)
            paths.AddRange(extraBindingAssemblyPaths);

        var loaded = new List<LoadedAssembly>();
        foreach (var path in paths)
        {
            if (!File.Exists(path))
            {
                diagnostics.Add(new Diagnostic(DiagnosticIds.UnmappedApi, DiagnosticSeverity.Error, $"找不到指定的绑定程序集：{path}。"));
                continue;
            }
            var asm = set.LoadFile(path);
            // AssemblySet unifies by simple name. An input with the same assembly
            // name must not silently become the selected binding producer.
            if (!ModuleOutputPath.Comparer.Equals(asm.Path, Path.GetFullPath(path)))
            {
                using var requested = LoadedAssembly.Open(path);
                if (BindingDeclarations.ModuleVersionId(asm) != BindingDeclarations.ModuleVersionId(requested))
                {
                    diagnostics.Add(new Diagnostic(DiagnosticIds.UnmappedApi, DiagnosticSeverity.Error,
                        $"绑定程序集 {path} 与已加载的同名程序集 {asm.Path} 不一致。"));
                    continue;
                }
            }
            if (!loaded.Contains(asm))
                loaded.Add(asm);
        }
        return loaded;
    }
}
