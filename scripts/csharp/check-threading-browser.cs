#!/usr/bin/env dotnet
#:sdk Microsoft.NET.Sdk.Web
#:package Microsoft.Playwright@1.66.1
#:property PublishAot=false
using Microsoft.Playwright;

// 使用与驱动相同的浏览器版本，避免依赖系统的 Node 包或全局工具。
if (args is ["--install", .. var engines])
{
    Environment.ExitCode = Microsoft.Playwright.Program.Main(["install", "--with-deps", "--only-shell", .. engines]);
    return;
}

// 模块 Worker 的 import 与页面加载必须经过同一个隔离源。只提供这次验证用到的文件。
if (args is not [var browserName])
    throw new ArgumentException("Pass firefox, webkit, chromium or a Chromium executable path.");
var root = Path.GetFullPath(Path.Combine(AppContext.GetData("EntryPointFileDirectoryPath") as string
    ?? Path.GetFullPath("scripts/csharp"), "../.."));
const string release = "src/SharpJs.Threading.Wasm/target/release";
const string tests = "tests/conformance/threading";
var files = new Dictionary<string, string>(StringComparer.Ordinal);
foreach (var name in new[] { "host.mjs", "worker.mjs", "heap.mjs", "managed.mjs", "pool.mjs", "threading.wasm" }) Add($"{release}/{name}");
foreach (var name in new[] { "check.mjs", "entries.mjs" }) Add($"{tests}/{name}");
foreach (var file in Directory.EnumerateFiles(Path.Combine(root, tests, "bin/Release/js"), "*.js", SearchOption.AllDirectories))
    Add(Path.GetRelativePath(root, file));
// Int64 以文本送达页面。Playwright 序列化成 JS number 会在断言前就丢失低位。
var expected = File.ReadAllText(Path.Combine(root, tests, "bin/Release/net11.0/reference.txt"));

var builder = WebApplication.CreateSlimBuilder();
builder.Logging.ClearProviders();
await using var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");
app.Run(async context =>
{
    var response = context.Response;
    string path = context.Request.Path.Value!;
    if (path != "/unisolated")
    {
        response.Headers["Cross-Origin-Opener-Policy"] = "same-origin";
        response.Headers["Cross-Origin-Embedder-Policy"] = "require-corp";
    }
    if (path is "/" or "/unisolated")
    {
        response.ContentType = "text/html";
        await response.WriteAsync("<!doctype html><title>SharpJs.Threading.Wasm</title><link rel=icon href=data:,>");
    }
    else if (files.TryGetValue(path, out var file))
    {
        response.ContentType = Path.GetExtension(file) == ".wasm" ? "application/wasm" : "text/javascript";
        await response.SendFileAsync(file);
    }
    else response.StatusCode = 404;
});
await app.StartAsync();
var origin = app.Urls.Single();
using var playwright = await Playwright.CreateAsync();
var (engine, executable) = browserName switch
{
    "firefox" => (playwright.Firefox, (string?)null),
    "webkit" => (playwright.Webkit, null),
    "chromium" => (playwright.Chromium, null),
    _ => (playwright.Chromium, Path.GetFullPath(browserName))
};
await using var browser = await engine.LaunchAsync(new() { ExecutablePath = executable });
var page = await browser.NewPageAsync();
var errors = new List<string>();
page.PageError += (_, error) => errors.Add(error);
page.Console += (_, message) => Console.WriteLine(message.Text);
await page.GotoAsync(origin + "/unisolated");
await page.EvaluateAsync("""
    async url => {
        const { createThreading } = await import(url);
        try { await createThreading(); }
        catch (error) { if (String(error).includes("COOP")) return; throw error; }
        throw new Error("Threading started without origin isolation");
    }
    """, $"/{release}/host.mjs");
await page.GotoAsync(origin);
var result = await page.EvaluateAsync<string>("""
    async ({ url, expected }) => {
        if (!crossOriginIsolated) throw new Error("COOP/COEP isolation is missing");
        return (await import(url)).check({}, expected);
    }
    """, new { url = $"/{tests}/check.mjs", expected }).WaitAsync(TimeSpan.FromSeconds(90));
if (errors.Count > 0) throw new InvalidDataException(string.Join("\n", errors));
Console.WriteLine($"{engine.Name} {browser.Version} PASS {result}");
await app.StopAsync();

void Add(string path)
{
    var file = Path.Combine(root, path);
    if (!File.Exists(file)) throw new FileNotFoundException("Missing browser input", file);
    files.Add("/" + path.Replace('\\', '/'), file);
}
