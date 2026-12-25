namespace SharpJs.WebIDL.Generator;

/// <summary>从解决方案根目录推导生成器的资源和默认输入输出路径。</summary>
internal sealed record RepositoryLayout(
    string RepositoryRoot,
    string DefaultWorkerPath,
    string DefaultNodeProjectPath,
    string DefaultOutputDirectory)
{
    private static string GeneratorDirectory(string root) => Path.Combine(root, "src", "SharpJs.WebIDL.Generator");

    public static string DocumentationPath(string root) => Path.Combine(GeneratorDirectory(root), "documentation", "mdn.json");

    public static RepositoryLayout Discover(string baseDirectory)
    {
        var current = new DirectoryInfo(baseDirectory);
        while (current is not null && !IsRepositoryRoot(current.FullName))
        {
            current = current.Parent;
        }

        if (current is null)
        {
            throw new DirectoryNotFoundException("Could not locate the repository root from the current application base directory.");
        }

        var repositoryRoot = current.FullName;
        var nodeDirectory = Path.Combine(GeneratorDirectory(repositoryRoot), "node");
        return new RepositoryLayout(
            repositoryRoot,
            Path.Combine(nodeDirectory, "collect.ts"),
            Path.Combine(nodeDirectory, "package.json"),
            Path.Combine(repositoryRoot, "src", "SharpJs.Web", "webidl"));
    }

    private static bool IsRepositoryRoot(string directory)
    {
        return File.Exists(Path.Combine(directory, "SharpJs.slnx"))
            || File.Exists(Path.Combine(directory, "SharpJs.sln"));
    }
}
