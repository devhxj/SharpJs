#!/usr/bin/env dotnet
#:package Microsoft.Playwright@1.66.1
#:property PublishAot=false
#:include ../../../samples/AwAUI/interop/BrowserGraph.cs
#:include ../../../samples/AwAUI/interop/BrowserRequests.cs
using System.Diagnostics;
using Microsoft.Playwright;

// 两个入口使用相同的浏览器动作。静态文件来自独立目录，SharpJs 页不能借用官方运行时。
if (args is not ([_] or [_, "--baseline" or "--preview"]) || !File.Exists(args[0]))
    throw new ArgumentException("Expected Chrome executable path and optional --baseline or --preview.");
const string root = "tests/conformance/awaui";
const string origin = "https://awaui.test/";
bool preview = args is [_, "--preview"];
const string previewRoot = "artifacts/awaui/preview-build/native";
var graph = preview ? new BrowserGraph(previewRoot + "/obj/Release/net11.0-browser/browser.files.json") : null;
using var playwright = await Playwright.CreateAsync();
await using var browser = await playwright.Chromium.LaunchAsync(new()
{
    ExecutablePath = Path.GetFullPath(args[0]),
    Headless = true,
    Args = ["--enable-unsafe-swiftshader"],
});
Console.WriteLine("Chrome " + browser.Version);
if (!preview)
    foreach (var software in new[] { false, true })
        await Run(true, software);
if (args.Length == 1 || preview)
    foreach (var software in new[] { false, true })
        await Run(false, software);

async Task Run(bool baseline, bool software)
{
    string suffix = software ? "-software" : "";
    string name = (baseline ? "official" : preview ? "preview" : "sharpjs") + suffix;
    string path = baseline ? root + "/official/bin/Release/net11.0-browser/publish/wwwroot"
        : preview ? previewRoot + "/bin/Release/site" : root + "/native/bin/Release/wwwroot";
    string entry = software ? origin + "?renderer=software" : origin;
    string expected = software ? "Canvas2D" : "WebGL2";
    var output = Directory.CreateDirectory("artifacts/awaui/browser/" + name).FullName;
    var directory = Path.GetFullPath(path);
    if (!baseline)
    {
        string[] required = preview ? ["browser.js", "browser.js.br", "main.js"] :
            ["browser.js", "callbacks.js", "awaui-browser.js", "awaui-webgl.js", "main.js"];
        foreach (var file in required)
            if (!File.Exists(Path.Combine(directory, file)))
                throw new FileNotFoundException("Missing SharpJs output " + file + ". Build the complete native project first.");
    }
    // 模块说明符对各路径段进行 URL 编码，例如闭合泛型生成的 $1 文件会请求 %241。
    // 仍只允许从本次枚举的目录读取文件，不把请求参数当作本地路径使用。
    var assets = Directory.EnumerateFiles(directory, "*", SearchOption.AllDirectories)
        .ToDictionary(file => origin + string.Join('/', Path.GetRelativePath(directory, file)
            .Split(Path.DirectorySeparatorChar).Select(Uri.EscapeDataString)));
    const string template = root + "/official/wwwroot/index.html";
    byte[] expectedIndex = graph == null ? File.ReadAllBytes(template)
        : System.Text.Encoding.UTF8.GetBytes(graph.RenderIndex(File.ReadAllText(template), []));
    if (!File.ReadAllBytes(assets[origin + "index.html"]).AsSpan().SequenceEqual(expectedIndex))
        throw new InvalidDataException("Unexpected change to the browser template.");
    assets.Add(entry, assets[origin + "index.html"]);
    var requests = new List<string>();
    var failures = new List<string>();
    var messages = new List<string>();
    var page = await browser.NewPageAsync(new() { ViewportSize = new() { Width = 800, Height = 600 } });
    page.PageError += (_, message) => failures.Add(message);
    page.Console += (_, message) =>
    {
        messages.Add(message.Text);
        if (message.Type == "error") failures.Add(message.Text);
    };
    await page.RouteAsync("**/*", async route =>
    {
        var url = route.Request.Url;
        requests.Add(url);
        if (!assets.TryGetValue(url, out var file) || !baseline &&
            (Path.GetExtension(file) is not (".html" or ".js" or ".mjs") ||
             url.Contains("/_framework/") || Path.GetFileName(file).StartsWith("dotnet.")))
        {
            failures.Add("Unexpected request " + url);
            await route.AbortAsync();
            return;
        }
        var type = Path.GetExtension(file) switch
        {
            ".html" => "text/html", ".js" or ".mjs" => "text/javascript",
            ".json" => "application/json", ".wasm" => "application/wasm",
            ".gz" => "application/gzip", _ => "application/octet-stream"
        };
        await route.FulfillAsync(new() { Path = file, ContentType = type });
    });
    try
    {
        var timer = Stopwatch.StartNew();
        await page.GotoAsync(entry);
        await Observe(0, "initial", timer);
        graph?.CheckStartup(origin, requests, software, "main.js");
        int initialRequests = requests.Count;
        await Click();
        await Observe(1, "one");
        await Click();
        await Observe(2, "two");
        await page.Mouse.ClickAsync(10, 10);
        await Observe(2, "outside");
        await page.SetViewportSizeAsync(960, 720);
        await Observe(2, "resized");
        await Click();
        await Observe(3, "three");
        if (preview && requests.Count != initialRequests)
            throw new InvalidDataException("Unexpected request after counter startup.");
        timer.Restart();
        await page.ReloadAsync();
        await Observe(0, "reload", timer);
        graph?.CheckStartup(origin, requests.Skip(initialRequests), software, "main.js");
        if (baseline && !requests.Any(u => u.Contains("/_framework/") && u.Contains(".wasm")))
            throw new InvalidDataException("No .NET WASM requests on the baseline page.");
        if (!baseline && !preview && (!requests.Contains(origin + "browser.js") || !requests.Contains(origin + "callbacks.js")))
            throw new InvalidDataException("Missing SharpJs entry or callbacks.");
        Console.WriteLine($"{name} PASS ({requests.Count} requests)");
    }
    finally
    {
        File.WriteAllLines(Path.Combine(output, "console.txt"), messages);
        File.WriteAllLines(Path.Combine(output, "requests.txt"), requests);
        File.WriteAllText(Path.Combine(output, "dom.html"), await page.ContentAsync());
        await page.CloseAsync();
        if (failures.Count > 0) throw new InvalidDataException(string.Join("\n", failures));
    }

    async Task Click()
    {
        // 原版无障碍节点不接收指针。用其布局定位，实际命中测试必须由画布和 AwAUI 完成。
        var button = page.Locator("[data-awaui-a11y] [role=button]");
        var box = await button.BoundingBoxAsync() ?? throw new InvalidDataException("Missing button bounds.");
        var x = box.X + box.Width / 2;
        var y = box.Y + box.Height / 2;
        if (!await page.EvaluateAsync<bool>("([x, y]) => document.elementFromPoint(x, y) === document.querySelector('canvas#app')", new[] { x, y }))
            throw new InvalidDataException("Button should be hit through the canvas.");
        await page.Mouse.ClickAsync(x, y);
    }

    async Task Observe(int count, string step, Stopwatch? navigation = null)
    {
        string button = $"Clicked {count} time(s)", status = count == 0 ? "Ready" : $"Total clicks: {count}";
        // 路由逐文件交给 Playwright。启动和刷新都要等待整个模块图加载，使用与导航相同的
        // 默认超时。单次点击和视口变化仍单独限时，避免用模块加载时间掩盖失效的交互。
        var wait = Stopwatch.StartNew();
        await page.WaitForFunctionAsync("""
            ([button, status]) => {
                const canvas = document.querySelector("canvas#app");
                const tree = document.querySelector("[data-awaui-a11y]");
                return canvas?.width === innerWidth && canvas.height === innerHeight &&
                    tree?.querySelector("[role=button]")?.getAttribute("aria-label") === button &&
                    [...tree.querySelectorAll("[role=paragraph]")].some(p => p.getAttribute("aria-label") === status);
            }
            """, new[] { button, status }, navigation == null ? new() { Timeout = 15000 } : null);
        if (navigation != null)
            Console.WriteLine($"{name} {step} navigation and ready {navigation.ElapsedMilliseconds} ms, " +
                $"ready wait {wait.ElapsedMilliseconds} ms, {requests.Count} requests so far");
        // 避免刚收到状态通知、尚未提交下一帧就截屏。额外检查点在按钮外不会触发重建。
        await page.EvaluateAsync("new Promise(r => requestAnimationFrame(() => requestAnimationFrame(r)))");
        var actual = await page.Locator("[data-awaui-a11y] [role=button]").GetAttributeAsync("aria-label");
        if (actual != button) throw new InvalidDataException($"{step} expected {button}, got {actual}");
        string badge = "AwAUI 0.4.0 · " + (preview ? "SharpJs" : "WebAssembly");
        var labels = await page.Locator("[data-awaui-a11y] [role=paragraph]")
            .EvaluateAllAsync<string[]>("items => items.map(item => item.getAttribute('aria-label'))");
        if (labels.Count(label => label == badge) != 1)
            throw new InvalidDataException($"{name} {step} expected one badge with text {badge}.");
        var renderer = await page.EvaluateAsync<string>("""
            () => {
                const canvas = document.querySelector("canvas#app");
                return canvas.getContext("webgl2") ? "WebGL2" : canvas.getContext("2d") ? "Canvas2D" : "missing";
            }
            """);
        if (renderer != expected) throw new InvalidDataException($"Expected {expected}, got {renderer}.");
        var frame = await page.ScreenshotAsync(new() { Path = Path.Combine(output, step + ".png") });
        // 展示副本有意改变了徽标文字，单独保存证据。正式入口永远对照同次运行的官方截图。
        if (!baseline && !preview && !frame.AsSpan().SequenceEqual(File.ReadAllBytes(Path.Combine(output, "../official" + suffix, step + ".png"))))
            throw new InvalidDataException("Canvas image differs from the .NET baseline at " + step);
        Console.WriteLine($"{name} {step} {renderer} {button} | {status}");
    }
}
