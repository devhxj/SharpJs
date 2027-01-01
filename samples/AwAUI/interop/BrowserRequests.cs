/// <summary>用最终分包图核对示例和网站的实际请求。重复下载和漏加载同样会导致检查失败。</summary>
internal static class BrowserRequests
{
    // 首屏没有额外的清单或图片请求。含查询串的文档 URL 与模块的相对路径分开核对。
    internal static void CheckStartup(this BrowserGraph graph, string address, IEnumerable<string> requests, bool software,
        string main = "main.mjs")
    {
        var expected = graph.Initial.Select(path => address + Path.GetFileName(path))
            .Append(address + main).Append(address + (software ? "?renderer=software" : ""));
        Check(address, expected, requests);
    }

    // 有些共享块可能已由另一页取得。按本次打开应用以来的请求扣除，不能跨文档复用记录。
    internal static void CheckNavigation(this BrowserGraph graph, string address, string id, List<string> requests, int before)
    {
        var (entry, chunks) = graph.Page(id);
        var expected = chunks.Append(entry).Select(path => address + Path.GetFileName(path))
            .Except(requests.Take(before), StringComparer.Ordinal);
        Check(id, expected, requests.Skip(before));
    }

    private static void Check(string step, IEnumerable<string> expected, IEnumerable<string> requests)
    {
        var wanted = expected.Order(StringComparer.Ordinal).ToArray();
        var fetched = requests.Order(StringComparer.Ordinal).ToArray();
        if (!fetched.SequenceEqual(wanted))
            throw new InvalidDataException($"Unexpected requests for {step}. Expected [{string.Join(", ", wanted)}], got [{string.Join(", ", fetched)}].");
    }
}
