#!/usr/bin/env dotnet
#:sdk Microsoft.NET.Sdk.Web
#:package Microsoft.Playwright@1.66.1
#:include Preview.cs
#:include ../samples/AwAUI/interop/BrowserGraph.cs
#:include ../samples/AwAUI/interop/BrowserRequests.cs
#:property PublishAot=false
using System.Diagnostics;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text.Json;
using Microsoft.Playwright;

if (args is not [var chrome, ..] || !File.Exists(chrome) || args is not ([_] or [_, "--engines"]))
    throw new ArgumentException("Expected path to Chrome or Chromium and optional --engines.");
string here = (string)AppContext.GetData("EntryPointFileDirectoryPath")!;
string publish = Path.GetFullPath(Path.Join(here, "../artifacts/website"));
string screenshots = Directory.CreateDirectory(Path.Join(here, "../artifacts/website-check")).FullName;
if (!File.Exists(Path.Join(publish, ".nojekyll")) ||
    Directory.EnumerateFiles(publish, "*", SearchOption.AllDirectories)
        .Any(file => Path.GetExtension(file) is ".wasm" or ".dll" or ".br" or ".map"))
    throw new InvalidDataException("Unexpected static site contents.");
using (var zip = ZipFile.OpenRead(Path.Join(here, "../artifacts/SharpJs-website.zip")))
{
    var paths = Directory.EnumerateFiles(publish, "*", SearchOption.AllDirectories)
        .ToDictionary(file => Path.GetRelativePath(publish, file).Replace('\\', '/'), StringComparer.Ordinal);
    if (!paths.Keys.Order(StringComparer.Ordinal).SequenceEqual(zip.Entries.Select(entry => entry.FullName)))
        throw new InvalidDataException("Archive file list differs from the website.");
    foreach (var entry in zip.Entries)
    {
        using var file = File.OpenRead(paths[entry.FullName]);
        using var compressed = entry.Open();
        if (!SHA256.HashData(file).AsSpan().SequenceEqual(SHA256.HashData(compressed)))
            throw new InvalidDataException("Archive file differs from website " + entry.FullName);
    }
    Console.WriteLine($"PASS {paths.Count} archive entries.");
}
var graphs = new Dictionary<string, BrowserGraph>(StringComparer.Ordinal);
foreach (var (route, project) in new[] { ("shadcn", "ShadcnGallery"), ("workspace", "WorkspaceApp") })
{
    // 从同一组 MSBuild 项读取动态块和许可证。wwwroot 中未登记的用户文件不应被发布。
    var info = new ProcessStartInfo("dotnet") { RedirectStandardOutput = true };
    foreach (string argument in new[] { "msbuild", Path.Join(here, "../samples/AwAUI", project),
        "-p:Configuration=Release", "-t:ReadBrowserFiles", "-getItem:BrowserAsset", "-getProperty:BrowserFiles" })
        info.ArgumentList.Add(argument);
    using var process = Process.Start(info)!;
    string json = await process.StandardOutput.ReadToEndAsync();
    await process.WaitForExitAsync();
    if (process.ExitCode != 0) throw new InvalidDataException($"Cannot read {project} browser files.\n{json}");
    using var build = JsonDocument.Parse(json);
    string manifest = build.RootElement.GetProperty("Properties").GetProperty("BrowserFiles").GetString()!;
    graphs.Add(route, new BrowserGraph(manifest + ".json"));
    var expected = File.ReadLines(manifest).Where(path => !path.EndsWith(".br", StringComparison.Ordinal))
        .ToDictionary(path => Path.GetFileName(path), StringComparer.Ordinal);
    foreach (var asset in build.RootElement.GetProperty("Items").GetProperty("BrowserAsset").EnumerateArray())
        expected.Add(asset.GetProperty("TargetPath").GetString()!, asset.GetProperty("FullPath").GetString()!);
    string target = Path.Join(publish, route);
    var published = Directory.EnumerateFiles(target, "*", SearchOption.AllDirectories).Select(path => Path.GetRelativePath(target, path));
    if (!expected.Keys.Order(StringComparer.Ordinal).SequenceEqual(published.Order(StringComparer.Ordinal)))
        throw new InvalidDataException("Unexpected published files for " + project);
    foreach (var (name, path) in expected)
        if (!File.ReadAllBytes(path).AsSpan().SequenceEqual(File.ReadAllBytes(Path.Join(target, name))))
            throw new InvalidDataException("File differs from the sample build " + path);
    Console.WriteLine($"PASS {project} {expected.Count} static files.");
}
await using var app = Preview.Create(0);
await app.StartAsync();
string origin = app.Urls.Single() + "/SharpJs/";
using var playwright = await Playwright.CreateAsync();
await using (var browser = await playwright.Chromium.LaunchAsync(new()
{
    ExecutablePath = Path.GetFullPath(chrome),
    Args = ["--enable-unsafe-swiftshader"]
}))
{
    foreach (int width in new[] { 1366, 390, 320, 1024 })
        await CheckViewport(browser, width, software: false);
}
if (args is [_, "--engines"])
{
    foreach (var engine in new[] { playwright.Firefox, playwright.Webkit })
    {
        await using var browser = await engine.LaunchAsync();
        await CheckViewport(browser, 1366, software: true);
    }
}

async Task CheckViewport(IBrowser browser, int width, bool software)
{
    Console.WriteLine($"{browser.BrowserType.Name} {browser.Version}, {width}px");
    bool clipboard = browser.BrowserType == playwright.Chromium;
    bool mobile = width < 600;
    string folder = software ? Directory.CreateDirectory(Path.Join(screenshots, browser.BrowserType.Name)).FullName : screenshots;
    await using var context = await browser.NewContextAsync(new()
    {
        ViewportSize = new() { Width = width, Height = mobile ? 844 : 768 },
        IsMobile = mobile, HasTouch = mobile,
        Permissions = clipboard ? ["clipboard-read", "clipboard-write"] : null
    });
    var page = await context.NewPageAsync();
    page.SetDefaultTimeout(45000);
    var errors = new List<string>();
    var requests = new List<string>();
    page.Console += (_, message) => { if (message.Type == "error") errors.Add(message.Text); };
    page.PageError += (_, message) => errors.Add(message);
    page.RequestFailed += (_, request) => errors.Add(request.Url);
    page.Request += (_, request) => requests.Add(request.Url);
    page.Response += (_, response) => { if (response.Status >= 400) errors.Add(response.Url); };
    await page.AddInitScriptAsync("""
        new MutationObserver((_, observer) => {
            if (document.querySelector("output")?.value !== "Hello, Ada") return;
            observer.disconnect();
            requestAnimationFrame(() => requestAnimationFrame(() => window.greetingFrame = performance.now()));
        }).observe(document, { childList: true, subtree: true });
        """);
    await page.GotoAsync(origin);
    await page.WaitForFunctionAsync("() => document.querySelector('output').value === 'Hello, Ada'");
    await page.WaitForFunctionAsync("() => !!window.greetingFrame");
    Console.WriteLine($"{width}px greeting frame {await page.EvaluateAsync<int>("Math.round(window.greetingFrame)")} ms.");
    await Capture("zh");
    foreach (var code in new[] { "module", "types" })
    {
        await page.Locator($"[aria-controls={code}]").ClickAsync();
        string file = code == "module" ? "greetings.js" : "greetings.d.ts";
        string expected = File.ReadAllText(Path.Join(publish, "features", file)).TrimEnd().ReplaceLineEndings("\n");
        var target = page.Locator("#" + code);
        if (!await target.IsVisibleAsync() || await target.TextContentAsync() != expected)
            throw new InvalidDataException("Displayed code differs from " + file);
        await Copy(code);
    }
    await Copy("source");
    await Copy("commands");
    await page.Locator("#name").FillAsync("小明 <&>");
    if (await page.Locator("output").TextContentAsync() != "Hello, 小明 <&>")
        throw new InvalidDataException("Unexpected greeting.");
    await page.Locator("#language").ClickAsync();
    await page.ReloadAsync();
    await page.WaitForSelectorAsync("html[lang=en]");
    await Capture("en");
    if (requests.Any(url => !url.StartsWith(origin, StringComparison.Ordinal) ||
            url.StartsWith(origin + "shadcn/") || url.StartsWith(origin + "workspace/")) ||
        !requests.Contains(origin + "features/greetings.js"))
        throw new InvalidDataException("Home page loaded the wrong modules: " + string.Join(", ", requests));
    // 两种语言共用静态文件。滚动到预览图后按 URL 去重，始终统计未压缩大小，避免刷新和缓存影响字节数。
    var home = requests.Distinct(StringComparer.Ordinal).ToArray();
    long bytes = home.Sum(url => new FileInfo(Path.Join(publish, url == origin ? "index.html" : url[origin.Length..])).Length);
    Console.WriteLine($"PASS {width}px, languages, code, live output{(clipboard ? ", copy" : "")}, {home.Length} home resources, {bytes} bytes.");

    if (width == 1366 || mobile)
    {
        foreach (var (selector, route, ready) in new[] { (".primary", "shadcn", "sg-page-title"), (".workspace", "workspace", "dash-open-projects") })
        {
            requests.Clear();
            string address = origin + route + "/";
            var link = page.Locator(selector);
            if (await link.EvaluateAsync<string>("link => link.href") != address)
                throw new InvalidDataException("Wrong example link for " + route);
            if (software) await page.GotoAsync(address + "?renderer=software");
            else
            {
                if (mobile) await link.TapAsync();
                else await link.ClickAsync();
                await page.WaitForURLAsync(address);
            }
            await page.Locator($"[data-awaui-id={ready}]").WaitForAsync();
            await page.Locator("#loading").WaitForAsync(new() { State = WaitForSelectorState.Detached });
            string renderer = software ? "2d" : "webgl2";
            if (!await page.EvaluateAsync<bool>("type => !!document.querySelector('#app').getContext(type)", renderer))
                throw new InvalidDataException($"Expected {renderer} in {route}.");
            // 点击靠下的链接会先滚动首页，触发仍未加载的预览图。以应用文档为界，
            // 只允许此前已经核对过的首页资源出现在导航之前。
            int document = requests.IndexOf(address + (software ? "?renderer=software" : ""));
            if (document < 0 || requests.Take(document).Except(home, StringComparer.Ordinal).Any())
                throw new InvalidDataException("Unexpected requests before opening " + route);
            requests.RemoveRange(0, document);
            var graph = graphs[route];
            graph.CheckStartup(address, requests, software);
            int initial = requests.Count;
            string shot = mobile ? $"{route}-{width}" : route;
            await page.ScreenshotAsync(new() { Path = Path.Join(folder, shot + ".png") });
            // 手机版没有常驻侧栏。通过页面实际提供的按钮触发加载，坐标来自画布的无障碍树。
            var (target, expected, entry) = (route, mobile) switch
            {
                ("shadcn", true) => ("[data-awaui-id=sg-next]", "[data-awaui-id=sg-page-title][aria-label=Introduction]", "introduction"),
                ("shadcn", false) => ("[role=button][aria-label=Charts]", "[data-awaui-id=sg-page-title][aria-label='Charts Showcase']", "charts-showcase"),
                _ => (mobile ? "[data-awaui-id=dash-open-projects]" : "[data-awaui-id=ws-nav-projects]", "[aria-label='Filter rows']", "projects")
            };
            var rect = await page.Locator("[data-awaui-a11y] " + target).First.BoundingBoxAsync()
                ?? throw new InvalidDataException("Missing button " + target);
            float x = rect.X + rect.Width / 2;
            float y = rect.Y + rect.Height / 2;
            if (mobile) await page.Touchscreen.TapAsync(x, y);
            else await page.Mouse.ClickAsync(x, y);
            await page.Locator("[data-awaui-a11y] " + expected).First.WaitForAsync();
            graph.CheckNavigation(address, entry, requests, initial);
            Console.WriteLine($"PASS {route} {renderer} launch and {entry} navigation under /SharpJs/");
            await page.GotoAsync(origin);
        }
    }
    if (mobile)
    {
        // 站点嵌入受限环境时仍能切换语言、操作示例和选中代码。
        await page.AddInitScriptAsync("""
            Object.defineProperty(window, "localStorage", {get() {throw new DOMException("disabled", "SecurityError")}});
            Object.defineProperty(navigator, "clipboard", {get() {return undefined}});
            """);
        await page.ReloadAsync();
        await page.Locator("#language").TapAsync();
        await page.WaitForSelectorAsync("html[lang=en]");
        string name = new('W', 40);
        await page.Locator("#name").FillAsync(name);
        if (await page.Locator("output").TextContentAsync() != "Hello, " + name ||
            await page.EvaluateAsync<bool>("document.documentElement.scrollWidth > innerWidth"))
            throw new InvalidDataException("Long input broke the mobile layout.");
        await page.Locator("[data-copy=source]").TapAsync();
        await page.WaitForFunctionAsync("() => window.getSelection().toString() === document.querySelector('#source').textContent");
        Console.WriteLine($"PASS {width}px, blocked storage and clipboard, long input.");
    }
    if (width == 1024 && clipboard)
    {
        // 浏览器窗口在断点两侧只差一个像素时，代码区可能溢出而整页没有滚动条。
        // 复用已加载的页面，断网后只用键盘切换语言、代码和输入，确保交互不依赖网络。
        int before = requests.Count;
        await page.EmulateMediaAsync(new() { ReducedMotion = ReducedMotion.Reduce });
        await context.SetOfflineAsync(true);
        foreach (string language in new[] { "zh-CN", "en" })
        {
            await page.Locator("#language").PressAsync("Enter");
            await page.WaitForSelectorAsync($"html[lang='{language}']");
            foreach (int size in new[] { 320, 360, 370, 371, 390, 540, 541, 768, 850, 851, 960, 1024, 1040, 1041, 1160, 1280, 1366, 1600 })
            {
                await page.SetViewportSizeAsync(size, 768);
                string[] overflow = await page.EvaluateAsync<string[]>("""
                    () => Array.from(document.querySelectorAll('html,nav,.filebar,.actions,.run,.terminal pre,.editor pre,h1'))
                        .filter(item => item.clientWidth && item.scrollWidth > item.clientWidth + 1)
                        .map(item => item.id || item.className || item.tagName)
                    """);
                if (overflow.Length > 0)
                    throw new InvalidDataException($"Overflow at {size}px ({language}): {string.Join(", ", overflow)}");
            }
            await page.Locator("[aria-controls=types]").PressAsync("Space");
            await page.Locator("#types").WaitForAsync();
            await page.Locator("[aria-controls=module]").PressAsync("Enter");
            await page.Locator("#module").WaitForAsync();
            await page.Locator("#name").FocusAsync();
            await page.Keyboard.PressAsync("ControlOrMeta+a");
            await page.Keyboard.InsertTextAsync("SharpJs 🧩");
            if (await page.Locator("output").TextContentAsync() != "Hello, SharpJs 🧩" || requests.Count != before)
                throw new InvalidDataException("Unexpected offline interaction or request.");
        }
        Console.WriteLine("PASS 36 layouts, reduced motion, offline keyboard and Unicode input.");
    }
    if (errors.Count > 0) throw new InvalidDataException(string.Join("\n", errors));

    async Task Copy(string code)
    {
        if (!clipboard) return;
        string expected = (await page.Locator("#" + code).TextContentAsync())!;
        await page.Locator($"button[data-copy={code}]").ClickAsync();
        await page.WaitForFunctionAsync("async text => await navigator.clipboard.readText() === text", expected);
    }

    async Task Capture(string language)
    {
        await page.Locator("#examples").ScrollIntoViewIfNeededAsync();
        await page.EvaluateAsync("async () => { await Promise.all(Array.from(document.images, img => img.decode())); scrollTo(0, 0); }");
        await page.EvaluateAsync("() => new Promise(done => requestAnimationFrame(() => requestAnimationFrame(() => done())))");
        await page.ScreenshotAsync(new() { Path = Path.Join(folder, $"{width}-{language}.png"), FullPage = true });
        if (await page.EvaluateAsync<bool>("document.documentElement.scrollWidth > innerWidth"))
            throw new InvalidDataException($"Horizontal overflow at {width}px ({language}).");
    }
}
