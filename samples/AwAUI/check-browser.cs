#!/usr/bin/env dotnet
#:sdk Microsoft.NET.Sdk.Web
#:package Microsoft.Playwright@1.66.1
#:include interop/PreviewServer.cs
#:property PublishAot=false
using Microsoft.Playwright;
using System.Text.Json;

if (args is not [var chrome, ..] || !File.Exists(chrome) || args is not ([_] or [_, "--catalog" or "--measure" or "--compare"]))
    throw new ArgumentException("Expected path to Chrome or Chromium and optional --catalog, --measure or --compare.");
string directory = (string)AppContext.GetData("EntryPointFileDirectoryPath")!;
var props = System.Xml.Linq.XDocument.Load(Path.Join(directory, "Directory.Build.props"));
string version = props.Descendants("AwAUIVersion").Single().Value;
string cache = Path.GetFullPath(Path.Join(directory, "../../artifacts/awaui/v" + version));
bool compare = args is [_, "--compare"];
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
if (args is [_, "--measure"])
{
    // 每轮为每个站点创建独立上下文，交替启动，不复用磁盘缓存和站点存储。
    var times = routes.ToDictionary(route => route, _ => new List<StartupMeasurement>());
    for (int round = 0; round < 3; round++)
        foreach (string route in routes)
            await Run(route, software: false, measurements: times[route]);
    foreach (var (route, values) in times)
    {
        Check(values.Select(m => (m.Modules, m.DecodedBytes, m.BrotliBytes)).Distinct().Count() == 1,
            $"Startup modules changed between runs of {route}.");
        Console.WriteLine($"{route} medians: last JS {values.Select(m => m.LastScriptMs).Order().ElementAt(1)} ms, " +
            $"first frame {values.Select(m => m.FirstFrameMs).Order().ElementAt(1)} ms, " +
            $"loading removed {values.Select(m => m.LoadingRemovedMs).Order().ElementAt(1)} ms.");
    }
    File.WriteAllText(Path.Join(artifacts, "timings.json"), JsonSerializer.Serialize(new { browser.Version, times },
        new JsonSerializerOptions { WriteIndented = true }));
    return;
}
foreach (bool software in new[] { false, true })
    foreach (string route in routes)
        await Run(route, software);
await CheckFailures();

// 用上游的翻页按钮逐页访问。与原应用程序集在 CoreCLR 上生成的 Markdown 对照，
// 也能发现延迟块遗漏的源码、变体以及多个页面共用的 Usage 资源。
async Task CheckCatalog()
{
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
    int requests = 0;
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
        requests++;
        if (request.Url.StartsWith(address + "page-", StringComparison.Ordinal)) imports.Add(request.Url[address.Length..]);
    };
    var visited = new List<string>();
    try
    {
        await page.GotoAsync(address);
        await Ready(page);
        foreach (var (id, title, markdown) in pages)
        {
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

            // 清空上一次的内容，以实际剪贴板写入为完成信号。仅统一系统剪贴板的 CRLF。
            int before = requests;
            await page.EvaluateAsync("navigator.clipboard.writeText('')");
            await Click(page, Id("sg-copy-page"));
            await page.WaitForFunctionAsync("async () => (await navigator.clipboard.readText()).length > 0");
            string copy = await page.EvaluateAsync<string>("navigator.clipboard.readText()");
            await Paint(page);
            Check(copy.Replace("\r\n", "\n") == markdown.Replace("\r\n", "\n"), "Different Markdown for " + id);
            Check(requests == before, "Unexpected request while copying " + id);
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
    await using var context = await browser.NewContextAsync(new()
    {
        ViewportSize = new() { Width = width, Height = height },
        IsMobile = mobile,
        HasTouch = mobile
    });
    var page = await context.NewPageAsync();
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
    await page.AddInitScriptAsync("""
        new MutationObserver((_, observer) => {
            if (!document.querySelector("[data-awaui-a11y] [aria-label]")) return;
            observer.disconnect();
            requestAnimationFrame(() => requestAnimationFrame(() => window.firstFrame = performance.now()));
        }).observe(document, {childList: true, subtree: true});
        """);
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
            Check(modules.Contains(address + "browser.js") && modules.Length > 1 && modules.SequenceEqual(initial.Order()) &&
                !requests.Any(url => url.Contains("/page-")), "Startup graph mismatch");
        int time = await page.EvaluateAsync<int>("Math.round(window.firstFrame)");
        Log($"{renderer} first frame {time} ms, {requests.Count} requests");
        if (measurements != null)
        {
            // 从同源资源计时记录中读取响应体长度。只统计首屏实际请求的 .js，不含 HTML、main.mjs 和响应头。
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
                        BrotliBytes: scripts.reduce((sum, file) => sum + file.encodedBodySize, 0)
                    };
                }
                """, modules);
            Check(sample.Modules == modules.Length && sample.DecodedBytes > 0 && sample.BrotliBytes > 0, "Missing module transfer sizes.");
            Check(sample.LastScriptMs > 0 && sample.LastScriptMs <= sample.FirstFrameMs &&
                sample.LoadingRemovedMs >= sample.LastScriptMs, "Invalid startup timings.");
            Log($"{sample.Modules} JS modules, {sample.DecodedBytes} decoded bytes, {sample.BrotliBytes} Brotli bytes, " +
                $"last JS {sample.LastScriptMs} ms, loading removed {sample.LoadingRemovedMs} ms");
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
        Check((reference || expected == null) ? fetched.Length == 0 :
            fetched.Any(url => url.StartsWith(address + "page-" + expected + "-", StringComparison.Ordinal)),
            $"Unexpected navigation imports for {selector}: {string.Join(", ", fetched)}");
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
    await page.GotoAsync(origin + "workspace/");
    await Ready(page);
    var inFlight = new TaskCompletionSource<IRoute>(TaskCreationOptions.RunContinuationsAsynchronously);
    await page.RouteAsync("**/page-projects-*.js", route => inFlight.TrySetResult(route));
    await Click(page, Id("ws-nav-projects"));
    var pending = await inFlight.Task.WaitAsync(TimeSpan.FromSeconds(15));
    await Click(page, Id("ws-nav-schedule"));
    await pending.AbortAsync();
    await page.Locator(Button("Next month")).First.WaitForAsync();
    Check(await page.Locator("#page-load-error").CountAsync() == 0, "Stale failure replaced the active page.");
    await page.RouteAsync("**/page-settings-*.js", route => route.AbortAsync());
    await Click(page, Id("ws-nav-settings"));
    var reload = page.Locator("#page-load-error button");
    await reload.WaitForAsync();
    await page.UnrouteAllAsync();
    await reload.ClickAsync();
    await page.WaitForLoadStateAsync();
    await Ready(page);
    await Click(page, Id("ws-nav-settings"));
    await page.Locator(Label("Platform & Host")).First.WaitForAsync();
    Check(errors.Count == 0, string.Join("\n", errors));
    Console.WriteLine("PASS interrupted navigation, failed import, reload and retry.");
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
}
