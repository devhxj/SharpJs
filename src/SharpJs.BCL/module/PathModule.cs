using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>浏览器文件路径遵循 POSIX 分隔符规则。路径运算不解析 URL，也不访问宿主的工作目录。</summary>
/// <remarks>在平台无关的 System.IO.Path 公共入口接管核心运算，避免 Windows 与 Unix CoreLib
/// 在盘符根、反斜线、PathHelper.Normalize 与 Interop/Sys::GetCwd 上的实现分叉泄露到编译产物。</remarks>
[Chunk("bcl/PathModule.js")]
internal static class PathModule
{
    private const string Probe = "ApplicationState.Paths";

    [Jazor(Op.Inline, "ldsfld char System.IO.Path::DirectorySeparatorChar", "47", DifferentialCase = Probe)]
    public static extern char DirectorySeparatorChar();

    [Jazor(Op.Inline, "ldsflda char System.IO.Path::DirectorySeparatorChar", "({ get() { return 47; } })", DifferentialCase = Probe)]
    public static extern ref readonly char DirectorySeparatorCharAddress();

    [Jazor(Op.Import, "bool System.IO.Path::EndsInDirectorySeparator(string)", DifferentialCase = Probe)]
    public static bool EndsInDirectorySeparator(string? path) =>
        path != null && path.Length > 0 && JsRuntime.CharCodeAt(path, path.Length - 1) == '/';

    [Jazor(Op.Import, "bool System.IO.Path::EndsInDirectorySeparator(System.ReadOnlySpan<char>)", DifferentialCase = Probe)]
    public static bool EndsInDirectorySeparatorSpan(object? path) =>
        EndsInDirectorySeparator(SpanModule.SpanToString(path));

    [Jazor(Op.Import, "string System.IO.Path::GetPathRoot(string)", DifferentialCase = Probe)]
    public static string? GetPathRoot(string? path) =>
        path == null ? null : IsPathRooted(path) ? "/" : "";

    [Jazor(Op.Import, "bool System.IO.Path::IsPathRooted(string)", DifferentialCase = Probe)]
    public static bool IsPathRooted(string? path) =>
        path != null && path.Length > 0 && JsRuntime.CharCodeAt(path, 0) == '/';

    [Jazor(Op.Import, "bool System.IO.Path::IsPathRooted(System.ReadOnlySpan<char>)", DifferentialCase = Probe)]
    public static bool IsPathRootedSpan(object? path) => IsPathRooted(SpanModule.SpanToString(path));

    [Jazor(Op.Import, "bool System.IO.Path::IsPathFullyQualified(string)", DifferentialCase = Probe)]
    public static bool IsPathFullyQualified(string path)
    {
        if (path == null) throw new ArgumentNullException("path");
        return IsPathRooted(path);
    }

    [Jazor(Op.Import, "bool System.IO.Path::IsPathFullyQualified(System.ReadOnlySpan<char>)", DifferentialCase = Probe)]
    public static bool IsPathFullyQualifiedSpan(object? path) => IsPathRootedSpan(path);

    // 即使后面出现绝对路径，也必须先按参数顺序检查前面的 null。
    [Jazor(Op.Import, "string System.IO.Path::Combine(string, string)", DifferentialCase = Probe)]
    public static string CombineTwo(string path1, string path2)
    {
        if (path1 == null) throw new ArgumentNullException("path1");
        if (path2 == null) throw new ArgumentNullException("path2");
        return CombinePair(path1, path2);
    }

    [Jazor(Op.Import, "string System.IO.Path::Combine(string, string, string)", DifferentialCase = Probe)]
    public static string CombineThree(string path1, string path2, string path3)
    {
        if (path1 == null) throw new ArgumentNullException("path1");
        if (path2 == null) throw new ArgumentNullException("path2");
        if (path3 == null) throw new ArgumentNullException("path3");
        return CombinePair(CombinePair(path1, path2), path3);
    }

    [Jazor(Op.Import, "string System.IO.Path::Combine(string, string, string, string)", DifferentialCase = Probe)]
    public static string CombineFour(string path1, string path2, string path3, string path4)
    {
        if (path1 == null) throw new ArgumentNullException("path1");
        if (path2 == null) throw new ArgumentNullException("path2");
        if (path3 == null) throw new ArgumentNullException("path3");
        if (path4 == null) throw new ArgumentNullException("path4");
        return CombinePair(CombinePair(CombinePair(path1, path2), path3), path4);
    }

    [Jazor(Op.Import, "string System.IO.Path::Combine(string[])", DifferentialCase = Probe)]
    public static string CombineArray(string[] paths)
    {
        if (paths == null) throw new ArgumentNullException("paths");
        var result = "";
        for (int i = 0; i < paths.Length; i++)
        {
            var item = paths[i] ?? throw new ArgumentNullException("paths");
            result = CombinePair(result, item);
        }
        return result;
    }

    // CoreLib 的变参实现使用栈上 ValueStringBuilder。即使后面出现绝对路径，也必须检查之前的 null。
    [Jazor(Op.Import, "string System.IO.Path::Combine(System.ReadOnlySpan<string>)", DifferentialCase = Probe)]
    public static string Combine(object? paths)
    {
        var span = RuntimeModule.Deref(paths);
        var source = JsRuntime.Get(span, "$arr");
        int start = JsRuntime.GetInt32(span, "$start");
        int count = SpanModule.GetSpanLength(span);
        var result = "";
        for (int i = 0; i < count; i++)
        {
            var item = JsRuntime.GetStringAt(source, start + i) ?? throw new ArgumentNullException("paths");
            result = CombinePair(result, item);
        }
        return result;
    }

    // Join 保留两段各自的斜线且忽略空/null 段，只有 Combine 才会因新根丢弃前缀。
    [Jazor(Op.Import, "string System.IO.Path::Join(string, string)", DifferentialCase = Probe)]
    public static string JoinTwo(string? path1, string? path2) => Join(path1 ?? "", path2 ?? "");

    [Jazor(Op.Import, "string System.IO.Path::Join(string, string, string)", DifferentialCase = Probe)]
    public static string JoinThree(string? path1, string? path2, string? path3) =>
        Join(Join(path1 ?? "", path2 ?? ""), path3 ?? "");

    [Jazor(Op.Import, "string System.IO.Path::Join(string, string, string, string)", DifferentialCase = Probe)]
    public static string JoinFourStrings(string? path1, string? path2, string? path3, string? path4) =>
        Join(Join(Join(path1 ?? "", path2 ?? ""), path3 ?? ""), path4 ?? "");

    [Jazor(Op.Import, "string System.IO.Path::Join(System.ReadOnlySpan<char>, System.ReadOnlySpan<char>)", DifferentialCase = Probe)]
    public static string JoinTwoSpans(object? path1, object? path2) =>
        Join(SpanModule.SpanToString(path1), SpanModule.SpanToString(path2));

    [Jazor(Op.Import, "string System.IO.Path::Join(System.ReadOnlySpan<char>, System.ReadOnlySpan<char>, System.ReadOnlySpan<char>)", DifferentialCase = Probe)]
    public static string JoinThreeSpans(object? path1, object? path2, object? path3) =>
        Join(Join(SpanModule.SpanToString(path1), SpanModule.SpanToString(path2)), SpanModule.SpanToString(path3));

    [Jazor(Op.Import, "string System.IO.Path::Join(System.ReadOnlySpan<char>, System.ReadOnlySpan<char>, System.ReadOnlySpan<char>, System.ReadOnlySpan<char>)", DifferentialCase = Probe)]
    public static string JoinFour(object? path1, object? path2, object? path3, object? path4) =>
        Join(Join(Join(SpanModule.SpanToString(path1), SpanModule.SpanToString(path2)),
            SpanModule.SpanToString(path3)), SpanModule.SpanToString(path4));

    [Jazor(Op.Import, "string System.IO.Path::GetFullPath(string)", DifferentialCase = Probe)]
    public static string GetFullPath(string path)
    {
        if (path == null) throw new ArgumentNullException("path");
        if (path.Length == 0) throw new ArgumentException(FrameworkResources.Argument_EmptyString, "path");
        if (JsRuntime.Includes(path, "\0")) throw new ArgumentException(FrameworkResources.Argument_NullCharInPath, "path");
        return Normalize(IsPathRooted(path) ? path : Join("/", path), 1);
    }

    [Jazor(Op.Import, "string System.IO.Path::GetFullPath(string, string)", DifferentialCase = Probe)]
    public static string GetFullPathWithBase(string path, string basePath)
    {
        if (path == null) throw new ArgumentNullException("path");
        if (basePath == null) throw new ArgumentNullException("basePath");
        if (!IsPathRooted(basePath)) throw new ArgumentException(FrameworkResources.Arg_BasePathNotFullyQualified, "basePath");
        if (JsRuntime.Includes(basePath, "\0") || JsRuntime.Includes(path, "\0"))
            throw new ArgumentException(FrameworkResources.Argument_NullCharInPath);
        return Normalize(IsPathRooted(path) ? path : Join(basePath, path), 1);
    }

    [Jazor(Op.Import, "string System.IO.Path::GetFileName(string)", DifferentialCase = Probe)]
    public static string? GetFileName(string? path)
    {
        if (path == null) return null;
        int separator = JsRuntime.LastIndexOf(path, "/");
        return separator < 0 ? path : JsRuntime.SliceText(path, separator + 1, path.Length - separator - 1);
    }

    [Jazor(Op.Import, "string System.IO.Path::GetFileNameWithoutExtension(string)", DifferentialCase = Probe)]
    public static string? GetFileNameWithoutExtension(string? path)
    {
        if (path == null) return null;
        string name = GetFileName(path)!;
        int dot = JsRuntime.LastIndexOf(name, ".");
        return dot < 0 ? name : JsRuntime.SliceText(name, 0, dot);
    }

    private static string CombinePair(string left, string right)
    {
        if (right.Length == 0) return left;
        if (left.Length == 0 || JsRuntime.StartsWith(right, "/")) return right;
        return Join(left, right);
    }

    private static string Join(string left, string right)
    {
        if (left.Length == 0) return right;
        if (right.Length == 0) return left;
        return JsRuntime.EndsWith(left, "/") || JsRuntime.StartsWith(right, "/") ? left + right : left + "/" + right;
    }

    /// <summary>调用方已检查根和空字符。仅消除完整的点段，保留末尾显式分隔符，禁止越过根目录。</summary>
    private static string Normalize(string path, int rootLength)
    {
        var parts = new Array<string>();
        int start = rootLength;
        for (int i = start; i <= path.Length; i++)
        {
            if (i < path.Length && JsRuntime.CharCodeAt(path, i) != '/') continue;
            string item = JsRuntime.SliceText(path, start, i - start);
            start = i + 1;
            if (JsRuntime.Equal(item, "..")) parts.Pop();
            else if (item.Length != 0 && !JsRuntime.Equal(item, ".")) parts.Push(item);
        }
        string root = JsRuntime.SliceText(path, 0, rootLength);
        string text = parts.Join("/");
        return text.Length != 0 && JsRuntime.EndsWith(path, "/") ? root + text + "/" : root + text;
    }
}
