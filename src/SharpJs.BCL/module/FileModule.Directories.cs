using System.IO.Enumeration;
using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

[Jazor(Op.Allowed, "System.IO.DirectoryInfo")]
internal static partial class FileModule
{
    internal sealed class Folder(string path)
    {
        internal readonly string Path = path;
    }

    [Jazor(Op.Import, "bool System.IO.Directory::Exists(string)", DifferentialCase = DirectoryCase)]
    public static bool DirectoryExists(string? path) =>
        path != null && path.Length != 0 && !JsRuntime.Includes(path, "\0") && Directories.Has(Key(path));

    [Jazor(Op.Import, "System.IO.DirectoryInfo System.IO.Directory::CreateDirectory(string)",
        Context = ImportContext.ResultType, DifferentialCase = DirectoryCase)]
    public static Folder CreateDirectory(string path, string types)
    {
        string key = Key(path);
        for (int i = 1; i <= key.Length; i++)
        {
            if (i != key.Length && JsRuntime.CharCodeAt(key, i) != '/') continue;
            string current = JsRuntime.SliceText(key, 0, i);
            if (Files.Has(current)) throw new IOException(SRModule.IO_FileExists_Name(current));
            Directories.Add(current);
        }
        var folder = new Folder(key);
        MetadataModule.TagResult(folder, types);
        return folder;
    }

    [Jazor(Op.Import, "instance string System.IO.FileSystemInfo::get_FullName()", DifferentialCase = DirectoryCase)]
    public static string FullName(Folder folder) => folder.Path;

    [Jazor(Op.Import, "void System.IO.Directory::Delete(string)", DifferentialCase = DirectoryCase)]
    public static void DeleteDirectory(string path) => DeleteDirectory(path, false);

    [Jazor(Op.Import, "void System.IO.Directory::Delete(string, bool)", DifferentialCase = DirectoryCase)]
    public static void DeleteDirectory(string path, bool recursive)
    {
        string key = Key(path);
        if (JsRuntime.Equal(key, "/")) throw Denied(key);
        if (!Directories.Has(key)) throw MissingDirectory(key);
        string prefix = key + "/";
        RemoveChildren(Files.Keys(), prefix, recursive, false);
        RemoveChildren(Directories.Values(), prefix, recursive, true);
        Directories.Delete(key);
    }

    private static void RemoveChildren(object cursor, string prefix, bool recursive, bool directories)
    {
        while (true)
        {
            var next = JsRuntime.Next(cursor);
            if (JsRuntime.GetBoolean(next, "done")) return;
            var path = JsRuntime.GetText(next, "value");
            if (!JsRuntime.StartsWith(path, prefix)) continue;
            if (!recursive) throw new IOException("Directory not empty.");
            if (directories) Directories.Delete(path);
            else Files.Delete(path);
        }
    }

    [Jazor(Op.Import, "System.Collections.Generic.IEnumerable<string> System.IO.Directory::EnumerateFiles(string, string, System.IO.SearchOption)",
        DifferentialCase = DirectoryCase)]
    public static IEnumerable<string> Enumerate(string path, string pattern, SearchOption option)
    {
        ArgumentException.ThrowIfNullOrEmpty(path, "path");
        if (pattern == null) throw new ArgumentNullException("searchPattern");
        if (option is not (SearchOption.TopDirectoryOnly or SearchOption.AllDirectories))
            throw new ArgumentOutOfRangeException("searchOption");
        if (JsRuntime.StartsWith(pattern, "/") || JsRuntime.Includes(pattern, "\0"))
            throw new ArgumentException("Invalid search pattern.", "searchPattern");
        int separator = JsRuntime.LastIndexOf(pattern, "/");
        if (separator >= 0)
        {
            path = Path.Combine(path, JsRuntime.SliceText(pattern, 0, separator));
            pattern = JsRuntime.SliceText(pattern, separator + 1, pattern.Length - separator - 1);
        }
        string key = Key(path);
        if (!Directories.Has(key)) throw MissingDirectory(key);
        string prefix = JsRuntime.Equal(key, "/") ? key : key + "/";
        // 返回值保留调用者提供的相对目录，匹配和递归范围使用规范路径。
        return EnumerateCore(path, prefix, Expression(pattern), option == SearchOption.AllDirectories);
    }

    private static IEnumerable<string> EnumerateCore(string path, string prefix, string expression, bool recursive)
    {
        var cursor = Files.Keys();
        while (true)
        {
            var next = JsRuntime.Next(cursor);
            if (JsRuntime.GetBoolean(next, "done")) yield break;
            string key = JsRuntime.GetText(next, "value");
            if (!JsRuntime.StartsWith(key, prefix)) continue;
            string relative = JsRuntime.SliceText(key, prefix.Length, key.Length - prefix.Length);
            if (!recursive && JsRuntime.Includes(relative, "/")) continue;
            if (FileSystemName.MatchesWin32Expression(expression, Path.GetFileName(relative), ignoreCase: false))
                yield return Path.Combine(path, relative);
        }
    }

    // .NET 的默认枚举使用 Win32 通配符，即使文件系统区分大小写。保留 CoreLib 的匹配算法，
    // 只替换依赖栈上 ValueStringBuilder 的路径模式转换，转义 POSIX 文件名中可出现的特殊字符。
    private static string Expression(string pattern)
    {
        if (pattern.Length == 0 || pattern == "." || pattern == "*.*") return "*";
        string expression = "";
        for (int i = 0; i < pattern.Length; i++)
        {
            int code = JsRuntime.CharCodeAt(pattern, i);
            if (code == '*' && i == pattern.Length - 2 && JsRuntime.EndsWith(pattern, "."))
            {
                expression += "<";
                break;
            }
            if (code == '?') expression += ">";
            else if (code == '.' && i + 1 < pattern.Length && JsRuntime.CharCodeAt(pattern, i + 1) is '?' or '*') expression += "\"";
            else
            {
                if (code is '\\' or '<' or '>' or '"') expression += "\\";
                expression += JsRuntime.SliceText(pattern, i, 1);
            }
        }
        return expression;
    }
}
