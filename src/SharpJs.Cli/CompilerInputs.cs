using SharpJs.Compiler.Metadata;

namespace SharpJs.Cli;

/// <summary>将命令行引用选项映射为编译器输入，程序集的生命周期由命令持有。</summary>
internal static class CompilerInputs
{
    /// <summary>报告与发射共用搜索顺序，同名程序集取先找到的映像。</summary>
    public static AssemblySet OpenApplication(CommandOptions options)
    {
        var path = options.RequireAssemblyPath();
        var directories = new List<string> { Path.GetDirectoryName(Path.GetFullPath(path))! };
        AddReferences(directories, options, options.Value(Option.Assets));
        return AssemblySet.Open(path, directories);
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
}
