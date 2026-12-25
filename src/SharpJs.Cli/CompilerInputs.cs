using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Cli;

/// <summary>将命令行引用与绑定选项映射为编译器输入，程序集的生命周期由命令持有。</summary>
internal static class CompilerInputs
{
    // 同名程序集按搜索顺序解析。只有 emit 传入 assets，框架目录始终放在最后。
    public static List<string> SearchDirectories(CommandOptions options, string path, string? assets = null)
    {
        var directories = new List<string> { Path.GetDirectoryName(Path.GetFullPath(path))! };
        AddReferences(directories, options, assets);
        return directories;
    }

    public static AssemblySet OpenManifestAssembly(CommandOptions options)
    {
        var dll = options.Value(Option.Dll);
        var directories = new List<string>();
        // 未指定 --dll 时从运行时核心库查找类型，隐式启用框架引用。
        AddReferences(directories, options, includeFramework: dll is null);
        var path = dll ?? typeof(object).Assembly.Location;
        var mainDir = Path.GetDirectoryName(Path.GetFullPath(path));
        if (!string.IsNullOrEmpty(mainDir)) directories.Insert(0, mainDir);
        return AssemblySet.Open(path, directories);
    }

    private static void AddReferences(List<string> directories, CommandOptions options,
        string? assets = null, bool includeFramework = false)
    {
        directories.AddRange(options.Values(Option.Reference));
        if (!string.IsNullOrWhiteSpace(assets))
            directories.AddRange(ProjectAssetsReader.GetRuntimeSearchDirectories(assets));
        if (includeFramework || options.Flag(Option.Framework))
            directories.Add(AssemblySet.FrameworkDirectory);
    }

    public static BindingTable LoadBindings(AssemblySet set, CommandOptions options,
        TypeNameFormatter formatter, List<Diagnostic> diagnostics)
        => BindingScanner.LoadAndScan(set, BindingTable.Default, formatter, diagnostics,
            options.Values(Option.Binding), includeCoreBindings: true);
}
