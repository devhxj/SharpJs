#!/usr/bin/env dotnet
#:package Microsoft.Playwright@1.66.1
#:property PublishAot=false
using Microsoft.Playwright;

// 两个入口使用相同的浏览器动作。静态文件来自独立目录，SharpJs 页不能借用官方运行时。
if (args is not ([_] or [_, "--baseline"]) || !File.Exists(args[0]))
    throw new ArgumentException("Expected Chrome executable path and optional --baseline.");
const string root = "tests/conformance/awaui";
const string origin = "https://awaui.test/";
using var playwright = await Playwright.CreateAsync();
await using var browser = await playwright.Chromium.LaunchAsync(new()
{
    ExecutablePath = Path.GetFullPath(args[0]),
    Headless = true,
    Args = ["--enable-unsafe-swiftshader"],
});
Console.WriteLine("Chrome " + browser.Version);
foreach (var software in new[] { false, true })
    await Run(true, software);
if (args.Length == 1)
    foreach (var software in new[] { false, true })
        await Run(false, software);

async Task Run(bool baseline, bool software)
{
    string suffix = software ? "-software" : "";
    string name = (baseline ? "official" : "sharpjs") + suffix;
    string path = baseline ? "official/bin/Release/net11.0-browser/publish/wwwroot" : "native/bin/Release/wwwroot";
    string entry = software ? origin + "?renderer=software" : origin;
    string expected = software ? "Canvas2D" : "WebGL2";
    var output = Directory.CreateDirectory("artifacts/awaui/browser/" + name).FullName;
    var directory = Path.GetFullPath(Path.Combine(root, path));
    if (!baseline)
    {
        foreach (var file in new[] { "browser.js", "callbacks.js", "awaui-browser.js", "awaui-webgl.js", "main.js" })
            if (!File.Exists(Path.Combine(directory, file)))
                throw new FileNotFoundException("Missing SharpJs output " + file + ". Build the complete native project first.");
    }
    var assets = Directory.EnumerateFiles(directory, "*", SearchOption.AllDirectories)
        .ToDictionary(file => origin + Path.GetRelativePath(directory, file).Replace('\\', '/'));
    if (!File.ReadAllBytes(assets[origin + "index.html"]).AsSpan()
            .SequenceEqual(File.ReadAllBytes(root + "/official/wwwroot/index.html")))
        throw new InvalidDataException("The page must be the original template.");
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
        await page.GotoAsync(entry);
        await Observe(0, "initial");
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
        await page.ReloadAsync();
        await Observe(0, "reload");
        if (baseline && !requests.Any(u => u.Contains("/_framework/") && u.Contains(".wasm")))
            throw new InvalidDataException("No .NET WASM requests on the baseline page.");
        if (!baseline && (!requests.Contains(origin + "browser.js") || !requests.Contains(origin + "callbacks.js")))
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

    async Task Observe(int count, string step)
    {
        string button = $"Clicked {count} time(s)", status = count == 0 ? "Ready" : $"Total clicks: {count}";
        await page.WaitForFunctionAsync("""
            ([button, status]) => {
                const canvas = document.querySelector("canvas#app");
                const tree = document.querySelector("[data-awaui-a11y]");
                return canvas?.width === innerWidth && canvas.height === innerHeight &&
                    tree?.querySelector("[role=button]")?.getAttribute("aria-label") === button &&
                    [...tree.querySelectorAll("[role=paragraph]")].some(p => p.getAttribute("aria-label") === status);
            }
            """, new[] { button, status }, new() { Timeout = 15000 });
        // 避免刚收到状态通知、尚未提交下一帧就截屏。额外检查点在按钮外不会触发重建。
        await page.EvaluateAsync("new Promise(r => requestAnimationFrame(() => requestAnimationFrame(r)))");
        var actual = await page.Locator("[data-awaui-a11y] [role=button]").GetAttributeAsync("aria-label");
        if (actual != button) throw new InvalidDataException($"{step} expected {button}, got {actual}");
        var renderer = await page.EvaluateAsync<string>("""
            () => {
                const canvas = document.querySelector("canvas#app");
                return canvas.getContext("webgl2") ? "WebGL2" : canvas.getContext("2d") ? "Canvas2D" : "missing";
            }
            """);
        if (renderer != expected) throw new InvalidDataException($"Expected {expected}, got {renderer}.");
        var frame = await page.ScreenshotAsync(new() { Path = Path.Combine(output, step + ".png") });
        if (!baseline && !frame.AsSpan().SequenceEqual(File.ReadAllBytes(Path.Combine(output, "../official" + suffix, step + ".png"))))
            throw new InvalidDataException("Canvas image differs from the .NET baseline at " + step);
        Console.WriteLine($"{name} {step} {renderer} {button} | {status}");
    }
}
