namespace SharpJs.Tooling;

/// <summary>共享语料发现、程序集定位、profile 与判定门槛契约。</summary>
/// <remarks>
/// 文件式脚本以仓库根目录为工作目录，差分项目也按同一约定运行。路径布局、语料发现、
/// 运行 profile 与门槛只在这里声明，驱动和脚本不得各自维护副本。
/// </remarks>
public static class ToolingContract
{
    public const string RepositoryRoot = ".";
    public const string CorpusRoot = "tests/corpus";
    public const string CompilerAssemblyName = "SharpJs.Compiler";
    public const string Provider = "ILSpy";
    public const string ExecutionProfile = "ilspy-estree-v3";

    /// <summary>共享的差分语料发现与 Release 程序集定位。</summary>
    /// <remarks>
    /// 语料目录必须直接包含 <c>case.txt</c>。程序集默认取清单中的 <c>assembly:</c>，
    /// 否则使用目录名；优先匹配当前运行时的 <c>net&lt;major&gt;.0</c>，再回退到已排序的 TFM 目录。
    /// </remarks>
    public static class Corpus
    {
        public static string Root => Path.GetFullPath(CorpusRoot);

        public static string CaseDirectory(string name) =>
            Path.GetFullPath(Path.Combine(CorpusRoot, name));

        public static IReadOnlyList<string> DiscoverCases(string? root = null)
        {
            var directory = Path.GetFullPath(root ?? CorpusRoot);
            var cases = Directory.EnumerateDirectories(directory)
                .Where(static path => File.Exists(Path.Combine(path, "case.txt")))
                .Order(StringComparer.Ordinal)
                .ToArray();
            if (cases.Length == 0) throw new InvalidOperationException($"No corpus case found under {directory}.");
            return cases;
        }

        public static string? ReadAssemblyName(string caseDirectory)
        {
            var manifest = Path.Combine(caseDirectory, "case.txt");
            if (!File.Exists(manifest))
                throw new FileNotFoundException($"Missing case manifest: {manifest}", manifest);
            string? assembly = null;
            var lineNumber = 0;
            foreach (var raw in File.ReadLines(manifest))
            {
                lineNumber++;
                var line = raw.Trim();
                if (!line.StartsWith("assembly:", StringComparison.Ordinal)) continue;
                var name = line["assembly:".Length..].Trim();
                if (name.Length == 0 || name.Any(char.IsWhiteSpace))
                    throw new FormatException($"{manifest}:{lineNumber}: expected a single assembly name.");
                assembly = name;
            }
            return assembly;
        }

        public static string? LocateAssembly(string caseDirectory, string? assemblyName = null)
        {
            var directory = Path.GetFullPath(caseDirectory);
            var name = assemblyName ?? ReadAssemblyName(directory) ?? DefaultAssemblyName(directory);
            var release = Path.Combine(directory, "bin", "Release");
            if (!Directory.Exists(release)) return null;
            var preferred = Path.Combine(release, $"net{Environment.Version.Major}.0", name);
            if (File.Exists(preferred)) return preferred;
            return Directory.GetDirectories(release)
                .Order(StringComparer.Ordinal)
                .Select(framework => Path.Combine(framework, name))
                .FirstOrDefault(File.Exists);
        }

        public static string? LocateCaseAssembly(string caseName) =>
            LocateAssembly(CaseDirectory(caseName));

        public static string SourcePath(string caseName, string relativePath) =>
            Path.Combine(CaseDirectory(caseName), relativePath);

        public static string[] SearchDirectories(string assemblyPath, string frameworkDirectory) =>
            [Path.GetDirectoryName(Path.GetFullPath(assemblyPath))!, frameworkDirectory];

        private static string DefaultAssemblyName(string directory) =>
            Path.GetFileName(Path.TrimEndingDirectorySeparator(directory)) + ".dll";
    }

    /// <summary>差分产物目录布局，默认输出与源码映射模式共用。</summary>
    public static class DifferentialPaths
    {
        public static string Root => Path.GetFullPath(Path.Combine(RepositoryRoot, "tests", "differential", "out"));
        public static string CoreClr => Path.Combine(Root, "coreclr");
        public static string SharpJs => Path.Combine(Root, "sharpjs");
        public static string MappedCoreClr => Path.Combine(Root, "mapped", "coreclr");
        public static string MappedSharpJs => Path.Combine(Root, "mapped", "sharpjs");
        public static string SharpJsCase(string caseName) => Path.Combine(SharpJs, caseName);
        public static string MappedSharpJsCase(string caseName) => Path.Combine(MappedSharpJs, caseName);
    }

    /// <summary>验收门槛。修改门槛时必须同步 GOAL 与 CI，不得在单个驱动中放宽。</summary>
    public static class Gates
    {
        public const double MinimumLineRate = 0.95;
        public const double MinimumBranchRate = 0.95;
        public const int MinimumScenarios = 2000;
        public const int ILSpyInstructionCount = 98;
    }
}
