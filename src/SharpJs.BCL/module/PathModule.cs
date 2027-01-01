using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>浏览器文件路径遵循 POSIX 分隔符规则。路径运算不解析 URL，也不访问宿主的工作目录。</summary>
[Chunk("bcl/PathModule.js")]
internal static class PathModule
{
    private const string Probe = "ApplicationState.Paths";

    [Jazor(Op.Inline, "string Interop/Sys::GetCwd()", "\"/\"",
        TargetAssembly = "System.Private.CoreLib", DifferentialCase = Probe)]
    public static extern string GetCurrentDirectory();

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
            if (item.Length == 0) continue;
            result = result.Length == 0 || JsRuntime.StartsWith(item, "/") ? item : Join(result, item);
        }
        return result;
    }

    // 四段 JoinInternal 在 CoreLib 中用原生指针把 span 传入 string.Create。
    // Join 保留两段各自的斜线，只有 Combine 才会因新根丢弃前缀。
    [Jazor(Op.Import, "string System.IO.Path::JoinInternal(System.ReadOnlySpan<char>, System.ReadOnlySpan<char>, System.ReadOnlySpan<char>, System.ReadOnlySpan<char>)",
        TargetAssembly = "System.Private.CoreLib", DifferentialCase = Probe)]
    public static string JoinFour(object? a, object? b, object? c, object? d) =>
        Join(Join(SpanModule.SpanToString(a), SpanModule.SpanToString(b)),
            Join(SpanModule.SpanToString(c), SpanModule.SpanToString(d)));

    private static string Join(string left, string right) =>
        JsRuntime.EndsWith(left, "/") || JsRuntime.StartsWith(right, "/") ? left + right : left + "/" + right;

    /// <summary>调用方已检查根和空字符。仅消除完整的点段，保留末尾显式分隔符，禁止越过根目录。</summary>
    [Jazor(Op.Import, "string System.IO.PathInternal::RemoveRelativeSegments(string, int32)",
        TargetAssembly = "System.Private.CoreLib", DifferentialCase = Probe)]
    public static string Normalize(string path, int rootLength)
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
