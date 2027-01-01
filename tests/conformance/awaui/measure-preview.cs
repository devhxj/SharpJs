#!/usr/bin/env dotnet
#:sdk Microsoft.NET.Sdk.Web
#:property EnableDefaultContentItems=false
#:property PublishAot=false
#:package Microsoft.Playwright@1.66.1
#:include ../../../samples/AwAUI/interop/BrowserGraph.cs
#:include ../../../samples/AwAUI/interop/BrowserRequests.cs
#:include ../../../samples/AwAUI/interop/BrowserTiming.cs
#:include ../../../samples/AwAUI/interop/PreviewServer.cs
using System.Text.Json;
using Microsoft.Playwright;

// 两边必须使用同一份展示程序集和 SharpJs 输出。正式对照的应用仍带有 WebAssembly 徽标。
if (args is not ([_] or [_, "--network"]) || !File.Exists(args[0]))
    throw new ArgumentException("Expected Chrome or Chromium executable path and optional --network.");
var directory = (string)AppContext.GetData("EntryPointFileDirectoryPath")!;
string artifacts = Path.GetFullPath("../../../artifacts/awaui", directory);
string preview = Path.Join(artifacts, "preview-build");
string build = Path.Join(preview, "native/bin/Release");
string obj = Path.Join(preview, "native/obj/Release/net11.0-browser");
string site = Path.Join(build, "site");
bool network = args.Length == 2;
int rounds = network ? 4 : 8;
var graph = new BrowserGraph(obj + "/browser.files.json");
string raw = Directory.CreateTempSubdirectory("awaui-counter-").FullName;
try
{
    // 只恢复清单内的原始模块和原先宿主需要的文件，不能把旧构建或 .NET 引导文件算进基线。
    foreach (string file in File.ReadLines(obj + "/browser.modules"))
    {
        string relative = Path.GetRelativePath(build + "/modules", file);
        if (Path.IsPathRooted(relative) || relative.StartsWith(".." + Path.DirectorySeparatorChar, StringComparison.Ordinal))
            throw new InvalidDataException("Unexpected SharpJs module " + file);
        string destination = Path.Join(raw, relative);
        Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
        File.Copy(file, destination);
    }
    foreach (string file in new[] { "official/wwwroot/index.html", "native/main.js", "obj/interop/js/awaui-browser.js", "obj/interop/js/awaui-webgl.js" })
        File.Copy(Path.Join(preview, file), Path.Join(raw, Path.GetFileName(file)));
    var sources = Directory.GetFiles(raw, "*", SearchOption.AllDirectories);
    // 两边都计算实际响应体，展示版仅使用分包图规定的模块，排除站点目录里的其他文件。
    long rawBytes = sources.Sum(file => new FileInfo(file).Length);
    long siteBytes = graph.Initial.Select(path => Path.GetFileName(path) + ".br").Append("main.js").Append("index.html")
        .Sum(file => new FileInfo(Path.Join(site, file)).Length);
    var builder = WebApplication.CreateSlimBuilder();
    builder.Logging.SetMinimumLevel(LogLevel.Warning);
    await using var app = builder.Build();
    app.Urls.Add("http://127.0.0.1:0");
    PreviewServer.MapSite(app, raw, "/raw");
    PreviewServer.MapSite(app, site, "/site");
    app.MapGet("/favicon.ico", () => Results.NoContent());
    await app.StartAsync();
    using var playwright = await Playwright.CreateAsync();
    await using var browser = await playwright.Chromium.LaunchAsync(new()
    {
        ExecutablePath = Path.GetFullPath(args[0]), Args = ["--enable-unsafe-swiftshader"]
    });
    Console.WriteLine($"Chromium {browser.Version}, {rounds} rounds, network throttling {network}.");
    var times = new Dictionary<string, List<CounterTiming>> { ["raw"] = [], ["site"] = [] };
    for (int round = 0; round < rounds; round++)
    foreach (string name in round % 2 == 0 ? times.Keys.AsEnumerable() : times.Keys.Reverse())
    {
        string url = app.Urls.Single() + "/" + name + "/";
        await using var context = await browser.NewContextAsync(new() { ViewportSize = new() { Width = 800, Height = 600 } });
        var page = await context.NewPageAsync();
        // 原始模块在限速的 HTTP/1.1 连接上会超过默认的导航超时和资源计时缓冲区。
        page.SetDefaultTimeout(180000);
        await page.AddInitScriptAsync($"performance.setResourceTimingBufferSize({sources.Length});");
        await BrowserTiming.Observe(page, network);
        var errors = new List<string>();
        page.RequestFailed += (_, request) => errors.Add(request.Url);
        page.PageError += (_, error) => errors.Add(error);
        page.Console += (_, message) => { if (message.Type == "error") errors.Add(message.Text); };
        await page.GotoAsync(url);
        await page.WaitForFunctionAsync("""
            () => window.firstFrame && document.querySelector("#app")?.getContext("webgl2") &&
                document.querySelector("[data-awaui-a11y] [aria-label='AwAUI 0.4.0 · SharpJs']") &&
                document.querySelector("[role=button]")?.getAttribute("aria-label") === "Clicked 0 time(s)"
            """);
        if (errors.Count != 0) throw new InvalidDataException(string.Join("\n", errors));
        // 在帧时间已确定后再读请求列表。逐文件拦截会额外拖慢原始 ESM。
        var requests = await page.EvaluateAsync<string[]>("""
            () => [location.href, ...performance.getEntriesByType("resource").map(r => r.name)]
            """);
        if (name == "site") graph.CheckStartup(url, requests, software: false, main: "main.js");
        else if (requests.Length != sources.Length || requests.Distinct().Count() != sources.Length)
            throw new InvalidDataException("Incomplete raw module graph.");
        var sample = await page.EvaluateAsync<CounterTiming>("""
            () => {
                const scripts = performance.getEntriesByType("resource").filter(r => r.name.endsWith(".js"));
                const html = performance.getEntriesByType("navigation")[0].encodedBodySize;
                return {
                    FirstFrameMs: Math.round(window.firstFrame),
                    LastScriptMs: Math.round(Math.max(...scripts.map(r => r.responseEnd))),
                    Requests: scripts.length + 1,
                    DecodedBytes: scripts.reduce((s, r) => s + r.decodedBodySize, 0),
                    TotalBytes: scripts.reduce((s, r) => s + r.encodedBodySize, html)
                };
            }
            """);
        if (sample.Requests != requests.Length || sample.LastScriptMs > sample.FirstFrameMs || sample.TotalBytes <= 0)
            throw new InvalidDataException("Incomplete counter measurements.");
        long expected = name == "site" ? siteBytes : rawBytes;
        if (sample.TotalBytes != expected)
            throw new InvalidDataException($"Expected {expected} response bytes, received {sample.TotalBytes}.");
        times[name].Add(sample);
        Console.WriteLine($"{round + 1} {name} {sample.FirstFrameMs} ms, {sample.Requests} requests, {sample.TotalBytes} bytes.");
    }
    foreach (var (name, data) in times)
    {
        if (data.Select(d => (d.Requests, d.DecodedBytes, d.TotalBytes)).Distinct().Count() != 1)
            throw new InvalidDataException("Unstable startup graph for " + name);
        double Median(Func<CounterTiming, int> selector) =>
            data.Select(selector).Order().Skip(rounds / 2 - 1).Take(2).Average();
        Console.WriteLine($"{name} medians: last JS {Median(d => d.LastScriptMs)} ms, first frame {Median(d => d.FirstFrameMs)} ms.");
    }
    var output = Directory.CreateDirectory(Path.Join(artifacts, "browser/preview")).FullName;
    File.WriteAllText(Path.Join(output, network ? "network.json" : "timings.json"),
        JsonSerializer.Serialize(new { browser.Version, times }, new JsonSerializerOptions { WriteIndented = true }));
    await app.StopAsync();
}
finally
{
    Directory.Delete(raw, recursive: true);
}

/// <summary>一次全新浏览器上下文中的计数器首帧。脚本字节包含 main.js，总传输量还包含 HTML。</summary>
internal sealed class CounterTiming
{
    public int FirstFrameMs { get; init; }
    public int LastScriptMs { get; init; }
    public int Requests { get; init; }
    public long DecodedBytes { get; init; }
    public long TotalBytes { get; init; }
}
