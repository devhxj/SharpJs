using SharpJs.Compiler;

namespace SharpJs.Cli;

/// <summary>将测试命令行映射为编译器输入。</summary>
internal static class CompilerInputs
{
    /// <summary>报告与发射共用搜索顺序，同名程序集取先找到的映像。</summary>
    public static ApplicationInput Application(CommandOptions options)
    {
        var path = options.RequireAssemblyPath();
        if (!options.Flag(Option.Assets) && (options.Flag(Option.TargetFramework) || options.Flag(Option.RuntimeIdentifier)))
            throw new InvalidOperationException("--tfm and --rid require --assets <project.assets.json>.");
        return new(path, [.. options.Values(Option.Reference)], options.Value(Option.Assets),
            options.Value(Option.TargetFramework), options.Value(Option.RuntimeIdentifier));
    }
}
