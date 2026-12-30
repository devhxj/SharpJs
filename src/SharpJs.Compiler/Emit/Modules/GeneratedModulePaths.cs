using System.Globalization;

namespace SharpJs.Compiler.Emit;

/// <summary>所有自动生成的模块共用一个输出目录。显式声明、复制的文件和真实源文件的首选路径优先。</summary>
/// <remarks>目录也是占位。若用户已输出名为 X 的文件，生成的 X/Child.js 必须另选目录。
/// 先保留所有源文件的路径，避免为另一个文件生成的 $1 后缀挤掉原本就叫 A$1 的文件。</remarks>
internal sealed class GeneratedModulePaths(bool maps)
{
    private readonly HashSet<string> files = new(ModuleOutputPath.Comparer);
    private readonly HashSet<string> directories = new(ModuleOutputPath.Comparer);
    private readonly HashSet<string> preferred = new(ModuleOutputPath.Comparer);
    private readonly Dictionary<string, string> parents = new(ModuleOutputPath.Comparer);

    internal void Reserve(string path)
    {
        files.Add(path);
        for (var i = path.IndexOf('/'); i >= 0; i = path.IndexOf('/', i + 1))
            directories.Add(path[..i]);
    }

    internal void ReserveModule(string path)
    {
        Reserve(path);
        if (maps) Reserve(path + ".map");
    }

    internal void Prefer(string path)
    {
        preferred.Add(path);
        for (var i = path.IndexOf('/'); i >= 0; i = path.IndexOf('/', i + 1))
            preferred.Add(path[..i]);
    }

    internal string Claim(string path)
    {
        int split = path.LastIndexOf('/');
        var directory = split == -1 ? "" : LocateDirectory(path[..split]) + "/";
        var stem = directory + path[(split + 1)..^3];
        for (int i = 0; ; i++)
        {
            var candidate = Suffix(stem, i) + ".js";
            if (i != 0 && preferred.Contains(candidate) || Occupied(candidate) ||
                maps && Occupied(candidate + ".map")) continue;
            ReserveModule(candidate);
            return candidate;
        }
    }

    private string LocateDirectory(string path)
    {
        if (parents.TryGetValue(path, out var existing)) return existing;
        int split = path.LastIndexOf('/');
        var stem = split < 0 ? path : LocateDirectory(path[..split]) + path[split..];
        var candidate = stem;
        for (int i = 1; files.Contains(candidate) || i > 1 && preferred.Contains(candidate); i++)
            candidate = Suffix(stem, i);
        directories.Add(candidate);
        return parents[path] = candidate;
    }

    private bool Occupied(string path) => files.Contains(path) || directories.Contains(path);
    private static string Suffix(string stem, int index) =>
        index == 0 ? stem : stem + "$" + index.ToString(CultureInfo.InvariantCulture);
}
