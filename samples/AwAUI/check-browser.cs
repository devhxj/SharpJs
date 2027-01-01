#!/usr/bin/env dotnet
#:sdk Microsoft.NET.Sdk.Web
#:package Microsoft.Playwright@1.66.1
#:package Acornima@1.9.7
#:include interop/BrowserMembers.cs
#:include interop/BrowserMemberChecks.cs
#:include interop/PreviewServer.cs
#:include interop/BrowserGraph.cs
#:include interop/BrowserRequests.cs
#:include interop/BrowserTiming.cs
#:property PublishAot=false
using Microsoft.Playwright;
using System.Text.Json;

if (args is not [var chrome, ..] || !File.Exists(chrome) ||
    args is not ([_] or [_, "--catalog" or "--measure" or "--network" or "--compare"]))
    throw new ArgumentException("Expected path to Chrome or Chromium and optional --catalog, --measure, --network or --compare.");
string directory = (string)AppContext.GetData("EntryPointFileDirectoryPath")!;
var props = System.Xml.Linq.XDocument.Load(Path.Join(directory, "Directory.Build.props"));
string version = props.Descendants("AwAUIVersion").Single().Value;
string cache = Path.GetFullPath(Path.Join(directory, "../../artifacts/awaui/v" + version));
bool compare = args is [_, "--compare"];
bool network = args is [_, "--network"];
string artifacts = Directory.CreateDirectory(Path.Join(cache, "browser", compare ? "compare" : "")).FullName;
await using var app = PreviewServer.Create(directory, 0, requireBoth: args is not [_, "--catalog"]);
await app.StartAsync();
string origin = app.Urls.Single() + "/";
using var playwright = await Playwright.CreateAsync();
await using var browser = await playwright.Chromium.LaunchAsync(new()
{
    ExecutablePath = Path.GetFullPath(chrome), Args = ["--enable-unsafe-swiftshader"]
});
Console.WriteLine($"Chromium {browser.Version}, AwAUI {version} at {origin}");
string[] routes = ["workspace", "shadcn"];
int compared = 0;
var referenceFrames = new Dictionary<string, byte[]>();
var differences = new List<string>();
if (compare)
{
    // 官方 0.4.2 在 WebGL 离屏绘制中访问未定义的 kind。两端按同一选项使用原版软件绘制路径。
    foreach (int width in new[] { 1366, 390, 320 })
    foreach (string route in routes)
    {
        await Run(route, software: true, reference: true, width: width);
        await Run(route, software: true, width: width);
    }
    Check(referenceFrames.Count == 0, "Unmatched frames: " + string.Join(", ", referenceFrames.Keys));
    Check(differences.Count == 0, "Different PNGs: " + string.Join(", ", differences));
    Console.WriteLine($"PASS {compared} identical .NET WebAssembly / SharpJs Canvas2D PNG pairs.");
    return;
}
if (args is [_, "--catalog"])
{
    await CheckCatalog();
    return;
}
if (network || args is [_, "--measure"])
{
    // 每轮为每个站点创建独立上下文，交替启动，不复用磁盘缓存和站点存储。
    var times = routes.ToDictionary(route => route, _ => new List<StartupMeasurement>());
    for (int round = 0; round < 3; round++)
        foreach (string route in routes)
            await Run(route, software: false, measurements: times[route]);
    foreach (var (route, values) in times)
    {
        Check(values.Select(m => (m.Modules, m.DecodedBytes, m.BrotliBytes, m.TotalBytes)).Distinct().Count() == 1,
            $"Startup modules changed between runs of {route}.");
        Console.WriteLine($"{route} medians: last JS {values.Select(m => m.LastScriptMs).Order().ElementAt(1)} ms, " +
            $"first frame {values.Select(m => m.FirstFrameMs).Order().ElementAt(1)} ms, " +
            $"loading removed {values.Select(m => m.LoadingRemovedMs).Order().ElementAt(1)} ms.");
        if (network)
            Console.WriteLine($"{route} first navigation: {values.Select(m => m.Navigation!.DownloadMs).Order().ElementAt(1)} ms download, " +
                $"{values.Select(m => m.Navigation!.FrameMs).Order().ElementAt(1)} ms to frame, " +
                $"{values.Select(m => m.Navigation!.SpreadMs).Order().ElementAt(1)} ms between first and last request.");
    }
    File.WriteAllText(Path.Join(artifacts, network ? "network.json" : "timings.json"), JsonSerializer.Serialize(new { browser.Version, times },
        new JsonSerializerOptions { WriteIndented = true }));
    return;
}
await BrowserMemberChecks.Run(browser, directory);
foreach (bool software in new[] { false, true })
    foreach (string route in routes)
        await Run(route, software);
await CheckFailures();

BrowserGraph ReadGraph(string route) => new(Path.Join(directory, route == "workspace" ? "WorkspaceApp" : "ShadcnGallery",
    "obj/Release/net11.0-browser/browser.files.json"));

// 用上游的翻页按钮逐页访问。与原应用程序集在 CoreCLR 上生成的 Markdown 对照，
// 也能发现延迟块遗漏的源码、变体以及多个页面共用的 Usage 资源。
async Task CheckCatalog()
{
    var graph = ReadGraph("shadcn");
    string path = Path.Join(directory, "ShadcnGallery/bin/Release/net11.0-browser/ShadcnGallery.dll");
    var catalog = System.Reflection.Assembly.LoadFrom(path).GetType("ShadcnGallery.GalleryCatalog", throwOnError: true)!;
    var entries = (System.Collections.IEnumerable)catalog.GetProperty("Pages")!.GetValue(null)!;
    var pages = entries.Cast<dynamic>().Select(entry =>
        (Id: (string)entry.Id, Title: (string)entry.Title, Markdown: (string)entry.Markdown())).ToArray();
    Check(pages.Length > 1 && pages[0].Id == "installation", "Unexpected catalog.");
    await using var context = await browser.NewContextAsync(new()
    {
        ViewportSize = new() { Width = 1366, Height = 768 },
        Permissions = ["clipboard-read", "clipboard-write"]
    });
    var page = await context.NewPageAsync();
    var errors = new List<string>();
    var imports = new List<string>();
    var requests = new List<string>();
    string address = origin + "shadcn/";
    await page.AddInitScriptAsync("""
        // 框架会把多个组件异常合为 AggregateException。保留首个内部失败的栈以定位实际缺口。
        const describe = error => {
            const seen = new Set();
            for (let item = error?.cause; item && !seen.has(item); item = item.cause) {
                seen.add(item);
                console.error(item.stack || String(item));
            }
        };
        addEventListener("error", event => describe(event.error));
        addEventListener("unhandledrejection", event => describe(event.reason));
        """);
    page.PageError += (_, error) => errors.Add(error);
    page.Console += (_, message) => { if (message.Type == "error") errors.Add(message.Text); };
    page.RequestFailed += (_, request) => errors.Add(request.Url + " " + request.Failure);
    page.Response += (_, response) => { if (response.Status >= 400) errors.Add($"{response.Status} {response.Url}"); };
    page.Request += (_, request) =>
    {
        requests.Add(request.Url);
        if (request.Url.StartsWith(address + "page-", StringComparison.Ordinal)) imports.Add(request.Url[address.Length..]);
    };
    var visited = new List<string>();
    try
    {
        await page.GotoAsync(address);
        await Ready(page);
        graph.CheckStartup(address, requests, software: false);
        foreach (var (id, title, markdown) in pages)
        {
            int start = requests.Count;
            if (visited.Count != 0) await Click(page, Id("sg-next"));
            await page.WaitForFunctionAsync("""
                title => document.querySelector('[data-awaui-id=sg-page-title]')?.getAttribute('aria-label') === title
                      || !!document.getElementById('page-load-error')
                """, title);
            await Paint(page);
            Check(await page.Locator("#page-load-error").CountAsync() == 0, "Page failed to load " + id);
            Check(errors.Count == 0, string.Join("\n", errors));
            Check(imports.Count == visited.Count && (visited.Count == 0 ||
                imports[^1][..imports[^1].LastIndexOf('-')] == "page-" + id), "Unexpected page imports for " + id);
            if (visited.Count != 0) graph.CheckNavigation(address, id, requests, start);

            // 清空上一次的内容，以实际剪贴板写入为完成信号。仅统一系统剪贴板的 CRLF。
            int before = requests.Count;
            await page.EvaluateAsync("navigator.clipboard.writeText('')");
            await Click(page, Id("sg-copy-page"));
            await page.WaitForFunctionAsync("async () => (await navigator.clipboard.readText()).length > 0");
            string copy = await page.EvaluateAsync<string>("navigator.clipboard.readText()");
            await Paint(page);
            Check(copy.Replace("\r\n", "\n") == markdown.Replace("\r\n", "\n"), "Different Markdown for " + id);
            Check(requests.Count == before, "Unexpected request while copying " + id);
            Check(errors.Count == 0, string.Join("\n", errors));
            visited.Add(id);
            Console.WriteLine($"{visited.Count}/{pages.Length} {id} {title}");
        }
        Console.WriteLine($"PASS {visited.Count} pages, matching Markdown and {imports.Count} deferred entries.");
    }
    catch
    {
        Console.Error.WriteLine($"Failed at {pages.ElementAtOrDefault(visited.Count).Id} after {imports.LastOrDefault()}. {string.Join("\n", errors)}");
        await page.ScreenshotAsync(new() { Path = Path.Join(artifacts, "catalog-error.png") });
        throw;
    }
    finally
    {
        File.WriteAllText(Path.Join(artifacts, "catalog.json"),
            JsonSerializer.Serialize(new { browser.Version, visited, imports, errors }, new JsonSerializerOptions { WriteIndented = true }));
    }
}

async Task Run(string route, bool software, bool reference = false, int width = 1366, List<StartupMeasurement>? measurements = null)
{
    bool mobile = width < 600;
    int height = mobile ? 844 : 768;
    string id = route + (software ? "-software" : "") + (mobile ? "-" + width : "");
    string name = (reference ? "reference-" : "") + id;
    string address = (reference ? "https://awaui.test/" : origin) + route + "/";
    var graph = reference ? null : ReadGraph(route);
    await using var context = await browser.NewContextAsync(new()
    {
        ViewportSize = new() { Width = width, Height = height },
        IsMobile = mobile,
        HasTouch = mobile
    });
    var page = await context.NewPageAsync();
    await BrowserTiming.Observe(page, network);
    var errors = new List<string>();
    var requests = new List<string>();
    var steps = new List<string>();
    page.SetDefaultTimeout(45000);
    if (reference)
    {
        // 参考页只允许访问独立发布目录中已枚举的资源，不与 SharpJs 的服务器或缓存共用文件。
        string project = route == "shadcn" ? "ShadcnGallery" : "WorkspaceApp";
        string root = Path.Join(cache, "reference", project, "wwwroot");
        if (!File.Exists(Path.Join(root, "_framework", "dotnet.js")))
            throw new FileNotFoundException($"Publish {project}.Browser under {root} as described in samples/AwAUI/README.md.");
        var files = Directory.EnumerateFiles(root, "*", SearchOption.AllDirectories)
            .ToDictionary(path => address + string.Join('/', Path.GetRelativePath(root, path)
                .Split(Path.DirectorySeparatorChar).Select(Uri.EscapeDataString)));
        files.Add(address + "?renderer=software", files[address + "index.html"]);
        await page.RouteAsync("**/*", request => files.TryGetValue(request.Request.Url, out var path)
            ? request.FulfillAsync(new() { Path = path }) : request.AbortAsync());
    }
    page.Request += (_, request) => requests.Add(request.Url);
    page.RequestFailed += (_, request) => errors.Add(request.Url + " " + request.Failure);
    page.Response += (_, response) =>
    {
        if (response.Status >= 400) errors.Add($"{response.Status} {response.Url}");
        if (!reference && response.Url.EndsWith(".js") && response.Headers.GetValueOrDefault("content-encoding") != "br")
            errors.Add("Uncompressed module " + response.Url);
    };
    page.PageError += (_, error) => errors.Add(error);
    page.Console += (_, message) => { if (message.Type == "error") errors.Add(message.Text); };
    if (measurements != null)
    {
        // Gallery 保留淡出动画，Workspace 在启动回调中直接移除提示。单独观察 DOM 移除事件，
        // 避免将检查端轮询开销计入时间，也不让尚未创建的加载层被误认为已经关闭。
        await page.AddInitScriptAsync("""
            new MutationObserver((records, observer) => {
                if (!records.some(record => Array.from(record.removedNodes).some(node => node.id === "loading"))) return;
                window.loadingRemoved = performance.now();
                observer.disconnect();
            }).observe(document, {childList: true, subtree: true});
            """);
    }
    try
    {
        await page.GotoAsync(address + (software ? "?renderer=software" : ""));
        await Ready(page);
        await page.WaitForFunctionAsync("() => !!window.firstFrame");
        string? renderer = await page.EvaluateAsync<string>("""
            ([width, height]) => {
                const canvas = document.getElementById("app");
                if (canvas.width !== width || canvas.height !== height) return "wrong dimensions";
                return canvas.getContext("webgl2") ? "WebGL2" : canvas.getContext("2d") ? "Canvas2D" : "missing";
            }
            """, new[] { width, height });
        Check(renderer == (software ? "Canvas2D" : "WebGL2"), "Unexpected canvas " + renderer);
        var modules = requests.Where(url => url.EndsWith(".js")).Order().ToArray();
        var initial = await page.EvaluateAsync<string[]>("""
            () => Array.from(document.querySelectorAll("link[rel=modulepreload]"), link => link.href).filter(x => x.endsWith(".js"))
            """);
        if (reference)
            Check(modules.Contains(address + "_framework/dotnet.js") && requests.Any(url => url.Contains(".wasm")),
                "Missing .NET WebAssembly runtime.");
        else
        {
            graph!.CheckStartup(address, requests, software);
            Check(modules.Contains(address + "browser.js") && modules.Length > 1 && modules.SequenceEqual(initial.Order()) &&
                !requests.Any(url => url.Contains("/page-")), "Startup graph mismatch");
        }
        int time = await page.EvaluateAsync<int>("Math.round(window.firstFrame)");
        Log($"{renderer} first frame {time} ms, {requests.Count} requests");
        if (measurements != null)
        {
            // 单列 .js，同时核算含 HTML、内嵌选页索引和 main.mjs 的首屏总量，均不计响应头。
            var sample = await page.EvaluateAsync<StartupMeasurement>("""
                urls => {
                    const scripts = performance.getEntriesByType("resource").filter(file => urls.includes(file.name));
                    if (new Set(scripts.map(file => file.name)).size !== scripts.length)
                        throw new Error("Duplicate module transfer.");
                    return {
                        LastScriptMs: Math.round(Math.max(...scripts.map(file => file.responseEnd))),
                        FirstFrameMs: Math.round(window.firstFrame),
                        LoadingRemovedMs: Math.round(window.loadingRemoved),
                        Modules: scripts.length,
                        DecodedBytes: scripts.reduce((sum, file) => sum + file.decodedBodySize, 0),
                        BrotliBytes: scripts.reduce((sum, file) => sum + file.encodedBodySize, 0),
                        TotalBytes: performance.getEntriesByType("resource").reduce((sum, file) => sum + file.encodedBodySize,
                            performance.getEntriesByType("navigation")[0].encodedBodySize)
                    };
                }
                """, modules);
            Check(sample.Modules == modules.Length && sample.DecodedBytes > 0 && sample.BrotliBytes > 0 &&
                sample.TotalBytes > sample.BrotliBytes, "Missing transfer sizes.");
            Check(sample.LastScriptMs > 0 && sample.LastScriptMs <= sample.FirstFrameMs &&
                sample.LoadingRemovedMs >= sample.LastScriptMs, "Invalid startup timings.");
            Log($"{sample.Modules} JS modules, {sample.DecodedBytes} decoded bytes, {sample.BrotliBytes} Brotli bytes, " +
                $"{sample.TotalBytes} total bytes, last JS {sample.LastScriptMs} ms, loading removed {sample.LoadingRemovedMs} ms");
            if (network)
            {
                var (target, ready, pageId) = route == "workspace"
                    ? (Id("ws-nav-projects"), Label("Filter rows"), "projects")
                    : (Button("Charts"), Title("Charts Showcase"), "charts-showcase");
                // 由页面记录输入到目标内容出现后第二帧，不把 Playwright 的坐标查询和轮询算进来。
                await page.EvaluateAsync("""
                    selector => {
                        addEventListener("pointerdown", () => {
                            const start = performance.now();
                            new MutationObserver((_, observer) => {
                                if (!document.querySelector("[data-awaui-a11y] " + selector)) return;
                                observer.disconnect();
                                requestAnimationFrame(() => requestAnimationFrame(() => window.pageFrame = performance.now() - start));
                            }).observe(document, {childList: true, attributes: true, subtree: true});
                        }, {once: true, capture: true});
                    }
                    """, ready);
                int before = requests.Count;
                await Navigate(target, ready, pageId);
                await page.WaitForFunctionAsync("() => !!window.pageFrame");
                var (entry, _) = graph!.Page(pageId);
                var timing = await page.EvaluateAsync<NavigationMeasurement>("""
                    ([url, urls]) => {
                        const scripts = performance.getEntriesByType("resource").filter(file => urls.includes(file.name));
                        const entry = scripts.find(file => file.name === url);
                        const first = Math.min(...scripts.map(file => file.startTime));
                        return {
                            Modules: scripts.length,
                            Parallel: scripts.filter(file => file !== entry && file.startTime < entry.responseEnd).length,
                            FrameMs: Math.round(window.pageFrame),
                            DownloadMs: Math.round(Math.max(...scripts.map(file => file.responseEnd)) - first),
                            SpreadMs: Math.round(Math.max(...scripts.map(file => file.startTime)) - first)
                        };
                    }
                    """, new object[] { address + Path.GetFileName(entry), requests.Skip(before).ToArray() });
                Check(timing.Modules == requests.Count - before && timing.Modules > 1 && timing.Parallel == timing.Modules - 1,
                    $"Expected all shared modules to start before {entry} completed.");
                Check(timing.DownloadMs > 0 && timing.FrameMs >= timing.DownloadMs, "Invalid navigation timing.");
                sample.Navigation = timing;
                Log($"{pageId} +{timing.Modules} JS, {timing.Parallel} in parallel, {timing.DownloadMs} ms download, {timing.FrameMs} ms to frame");
            }
            CheckRequests();
            measurements.Add(sample);
            return;
        }
        await Capture("initial");
        if (mobile && route == "workspace")
        {
            // 窄屏使用 Sheet 导航。等滑入动画结束再按实际按钮坐标触摸。
            await Navigate(Button("Open navigation"), Button("Projects"), null);
            await Capture("menu");
            await Navigate(Button("Projects"), Label("Filter rows"), "projects");
            await Capture("projects");
        }
        else if (mobile)
        {
            await Navigate(Id("sg-next"), Title("Introduction"), "introduction");
            await Capture("introduction");
        }
        else if (route == "workspace")
        {
            await Present(Label("Manage projects"));
            await Navigate(Id("ws-nav-projects"), Label("Filter rows"), "projects");
            await Present(Label("NativeAOT Size Budget"));
            if (compare) await Capture("projects");
            await Click(page, "[role=textbox]" + Label("Filter rows"));
            await page.Keyboard.TypeAsync("Atlas");
            await page.Locator(Label("NativeAOT Size Budget")).First.WaitForAsync(new() { State = WaitForSelectorState.Detached });
            await Present(Label("Atlas Design System"));
            // 移出筛选框，避免两次独立运行截到输入光标闪烁的不同相位。
            if (compare) await page.Keyboard.PressAsync("Tab");
            await Capture("filter");
            await Navigate(Id("ws-nav-schedule"), Label("Previous month"), "schedule");
            await Present(Label("Next month"));
            if (compare) await Capture("schedule");
            await Navigate(Id("ws-nav-settings"), Label("Platform & Host"), "settings");
            if (compare) await Capture("settings");
            await Navigate(Id("ws-nav-dashboard"), Label("Manage projects"), null);
            await Navigate(Id("ws-nav-projects"), Label("Filter rows"), null);
        }
        else
        {
            await Present(Title("Installation"));
            await Navigate(Button("Blocks"), Title("Dashboard-01"), "blocks-dashboard");
            if (compare) await Capture("blocks");
            await Navigate(Button("Charts"), Title("Charts Showcase"), "charts-showcase");
            await Capture("charts");
            await Click(page, Id("sg-code-toggle"));
            await page.WaitForFunctionAsync("() => document.querySelector('[data-awaui-a11y]').textContent.includes('AreaChart.awaui')");
            await Capture("source");
            await Click(page, Id("sg-code-toggle"));
            await Present(Id("sg-code-toggle") + Label("Source"));
            await Navigate(Button("Components"), Title("Components"), "components");
            // GalleryShell 以 Nearest 对齐当前侧栏项。下一次导航会中断前一次的滚动，
            // 因此目录页本身也作为独立对照点，等两端滚动到位再点击下个控件。
            if (compare) await Capture("components");
            await Navigate(Id("sg-index-accordion"), Title("Accordion"), "accordion");
            const string question = "What is your return policy?";
            await Present(Button(question) + "[aria-expanded=false]");
            await Click(page, Button(question));
            await Present(Button(question) + "[aria-expanded=true]");
            double light = await Capture("accordion");
            await Click(page, Id("sg-theme-toggle"));
            double dark = await Capture("dark");
            Check(light - dark > 60, $"Theme change missing ({light}, {dark}).");
            await Navigate(Button("Components"), Title("Components"), null);
            if (compare) await Capture("dark-components");
            await Navigate(Id("sg-index-avatar"), Title("Avatar"), "avatar");
            await Capture("avatar");
            await Navigate(Button("Charts"), Title("Charts Showcase"), null);
        }
        CheckRequests();
        Log("PASS");
    }
    finally
    {
        if (measurements == null)
            File.WriteAllText(Path.Join(artifacts, name + ".json"),
                JsonSerializer.Serialize(new { browser.Version, steps, requests, errors }, new JsonSerializerOptions { WriteIndented = true }));
    }

    void CheckRequests()
    {
        Check(requests.All(url => url.StartsWith(address, StringComparison.Ordinal)), "Unexpected request origin.");
        if (!reference)
            Check(requests.All(url => !url.Contains("/_framework/") &&
                Path.GetExtension(new Uri(url).AbsolutePath) is "" or ".js" or ".mjs"), "Unexpected request.");
        Check(errors.Count == 0, string.Join("\n", errors));
    }

    void Log(string step)
    {
        Console.WriteLine(name + " " + step);
        steps.Add(step);
    }

    Task Present(string selector) => page.Locator("[data-awaui-a11y] " + selector).First.WaitForAsync();

    async Task Navigate(string selector, string ready, string? expected)
    {
        int before = requests.Count;
        await Click(page, selector, touch: mobile);
        await Present(ready);
        await Paint(page);
        var fetched = requests.Skip(before).ToArray();
        Log($"{selector} +{fetched.Length}");
        if (reference || expected == null)
            Check(fetched.Length == 0, $"Unexpected imports for {selector}: {string.Join(", ", fetched)}");
        else
            graph!.CheckNavigation(address, expected, requests, before);
    }

    // 从浏览器合成的 PNG 取样。WebGL 的默认帧缓冲在提交后可以清空，不能在任意帧外直接 readPixels。
    async Task<double> Capture(string step)
    {
        await Paint(page);
        byte[] bytes = await page.ScreenshotAsync();
        if (compare)
        {
            // 0.4.2 ScrollManager 的覆盖式滚动条先停留 1 秒再淡出 0.3 秒。
            // 两端独立确认相隔一个完整动画周期的帧稳定，再比较整张图，保留每一个像素。
            for (int attempt = 0; ; attempt++)
            {
                if (attempt == 5) throw new InvalidDataException($"Unstable {name} at {step}.");
                await Task.Delay(1500);
                await Paint(page);
                var next = await page.ScreenshotAsync();
                if (bytes.AsSpan().SequenceEqual(next)) break;
                bytes = next;
            }
        }
        File.WriteAllBytes(Path.Join(artifacts, $"{name}-{step}.png"), bytes);
        string key = $"{id}-{step}";
        if (reference) referenceFrames.Add(key, bytes);
        else if (compare)
        {
            if (!referenceFrames.Remove(key, out var original)) throw new InvalidDataException("Missing reference " + key);
            bool equal = bytes.AsSpan().SequenceEqual(original);
            compared++;
            Log($"{step} PNG {(equal ? "identical" : "DIFF")}");
            if (!equal) differences.Add(key);
        }
        var samples = await page.EvaluateAsync<double[]>("""
            async data => {
                const img = new Image();
                img.src = 'data:image/png;base64,' + data;
                await img.decode();
                const ctx = document.createElement("canvas").getContext("2d");
                ctx.drawImage(img, 0, 0, 300, 150);
                const pixels = ctx.getImageData(0, 0, 300, 150).data;
                const levels = new Set();
                let sum = 0;
                for (let i = 0; i < pixels.length; i += 4) {
                    levels.add(pixels[i + 1]);
                    sum += pixels[i + 1];
                }
                return [levels.size, sum / (pixels.length / 4)];
            }
            """, Convert.ToBase64String(bytes));
        Check(samples[0] > 40, "Expected a rendered canvas at " + step);
        return samples[1];
    }
}

// 一次已经过时的失败不能打断后来的选页。当前页面失败时要显示可操作的错误，避免静止画面。
async Task CheckFailures()
{
    await using var context = await browser.NewContextAsync(new() { ViewportSize = new() { Width = 1366, Height = 768 } });
    var page = await context.NewPageAsync();
    var errors = new List<string>();
    page.PageError += (_, message) => errors.Add(message);
    string address = origin + "workspace/";
    await page.GotoAsync(address);
    await Ready(page);
    // 拦住页面入口，确认共享块已经独立下载完成，而且下一页不用等它返回。
    var graph = ReadGraph("workspace");
    var (entry, dependencies) = graph.Page("projects");
    var urls = dependencies.Select(path => address + Path.GetFileName(path)).ToArray();
    Check(urls.Length != 0, "Expected a shared chunk for Projects.");
    var requests = new List<string>();
    page.Request += (_, request) => requests.Add(request.Url);
    var inFlight = new TaskCompletionSource<IRoute>(TaskCreationOptions.RunContinuationsAsynchronously);
    string entryUrl = address + Path.GetFileName(entry);
    await page.RouteAsync(entryUrl, route => inFlight.TrySetResult(route));
    await Click(page, Id("ws-nav-projects"));
    var pending = await inFlight.Task.WaitAsync(TimeSpan.FromSeconds(15));
    await page.WaitForFunctionAsync("urls => urls.every(url => performance.getEntriesByName(url).some(e => e.responseEnd > 0))", urls);
    await Click(page, Id("ws-nav-schedule"));
    await page.Locator(Button("Next month")).First.WaitForAsync();
    // 切回仍在加载的 Projects，再返回已完成的 Schedule。不得重复发起页面及共享块请求。
    await Click(page, Id("ws-nav-projects"));
    await Paint(page);
    await Click(page, Id("ws-nav-schedule"));
    await Paint(page);
    Check(urls.Append(entryUrl).All(url => requests.Count(item => item == url) == 1), "Duplicate in-flight request.");
    await pending.AbortAsync();
    await Paint(page);
    Check(await page.Locator("#page-load-error").CountAsync() == 0, "Stale failure replaced the active page.");

    // 分别让页面入口和它依赖的共享块失败。第二次必须在重新加载后拦截，避免命中 ESM 缓存。
    await FailAndReload(address + Path.GetFileName(graph.Page("settings").Entry), "settings");
    await FailAndReload(urls[0], "projects");
    await Click(page, Id("ws-nav-projects"));
    await page.Locator(Label("Filter rows")).First.WaitForAsync();
    await Click(page, Id("ws-nav-settings"));
    await page.Locator(Label("Platform & Host")).First.WaitForAsync();
    Check(errors.Count == 0, string.Join("\n", errors));
    Console.WriteLine("PASS parallel dependencies, interrupted navigation, failed entry and dependency, reload and retry.");

    async Task FailAndReload(string url, string id)
    {
        await page.RouteAsync(url, route => route.AbortAsync());
        await Click(page, Id("ws-nav-" + id));
        var reload = page.Locator("#page-load-error button");
        await reload.WaitForAsync();
        await page.UnrouteAllAsync();
        await reload.ClickAsync();
        await page.WaitForLoadStateAsync();
        await Ready(page);
    }
}

static string Id(string id) => $"[data-awaui-id='{id}']";
static string Label(string label) => $"[aria-label='{label}']";
static string Button(string label) => "[role=button]" + Label(label);
static string Title(string label) => Id("sg-page-title") + Label(label);

static async Task Ready(IPage page)
{
    await page.WaitForFunctionAsync("() => document.querySelector('[data-awaui-a11y] [aria-label]') && !document.querySelector('#loading')");
    await Paint(page);
}

static Task Paint(IPage page) => page.EvaluateAsync("() => new Promise(done => requestAnimationFrame(() => requestAnimationFrame(() => done())))");

// 影子无障碍节点不接收指针事件。坐标来自实际布局，鼠标和触控事件由原版 canvas 输入管线处理。
static async Task Click(IPage page, string selector, bool touch = false)
{
    var item = page.Locator("[data-awaui-a11y] " + selector).First;
    await item.WaitForAsync();
    var box = await item.BoundingBoxAsync() ?? throw new InvalidDataException("No visible target " + selector);
    float x = box.X + box.Width / 2;
    float y = box.Y + box.Height / 2;
    if (touch) await page.Touchscreen.TapAsync(x, y);
    else await page.Mouse.ClickAsync(x, y);
}

static void Check(bool condition, string message)
{
    if (!condition) throw new InvalidDataException(message);
}

/// <summary>一次冷启动请求的首屏脚本及各阶段相对于导航开始的毫秒数。</summary>
internal sealed class StartupMeasurement
{
    // Playwright 从脚本对象逐项赋值，需要无参构造函数及同名的可写属性。
    public int LastScriptMs { get; init; }
    public int FirstFrameMs { get; init; }
    public int LoadingRemovedMs { get; init; }
    public int Modules { get; init; }
    public long DecodedBytes { get; init; }
    public long BrotliBytes { get; init; }
    public long TotalBytes { get; init; }
    public NavigationMeasurement? Navigation { get; set; }
}

/// <summary>第一次导航的脚本请求数、入口响应结束前发起的依赖数、输入至目标帧时间及下载时间。</summary>
internal sealed class NavigationMeasurement
{
    public int Modules { get; init; }
    public int Parallel { get; init; }
    public int FrameMs { get; init; }
    public int DownloadMs { get; init; }
    public int SpreadMs { get; init; }
}
