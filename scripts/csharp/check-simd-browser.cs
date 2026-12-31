#!/usr/bin/env dotnet
#:package Microsoft.Playwright@1.66.1
#:property PublishAot=false
using Microsoft.Playwright;

// 浏览器用 import map 解析与 Node 相同的包名。只提供本次输出和锁定的 npm 发布文件。
if (args.Length is < 1 or > 2 || (args.Length == 2 && args[1] is not ("--measure" or "--packed" or "--aot")))
    throw new ArgumentException("Pass Chrome's executable path, firefox or webkit, optionally followed by --measure, --packed or --aot.");
var root = Path.GetFullPath("tests/conformance");
var output = Directory.CreateDirectory("artifacts/simd").FullName;
const string origin = "https://simd.test/";
var files = new Dictionary<string, string>(StringComparer.Ordinal);
if (args is [_, "--measure"]) files.Add(origin + "artifacts/simd/measure.wasm", Path.Combine(output, "measure.wasm"));
foreach (var file in new[] { "simd/check.mjs", "simd/measure.mjs", "simd/bin/Release/float32.bin",
    "simd/bin/Release/float64.bin",
    "node_modules/@thi.ng/simd/index.js", "node_modules/@thi.ng/simd/binary.js", "node_modules/@thi.ng/simd/api.js",
    "node_modules/numpy-ts/dist/numpy-ts.browser.js" })
    files.Add(origin + file, Path.Combine(root, file));
foreach (var file in Directory.EnumerateFiles(Path.Combine(root, "simd/bin/Release/js"), "*.*", SearchOption.AllDirectories))
    if (Path.GetExtension(file) is ".js" or ".mjs")
        files.Add(origin + Path.GetRelativePath(root, file).Replace('\\', '/'), file);

using var playwright = await Playwright.CreateAsync();
var (engine, name, executable) = args[0] switch
{
    "firefox" => (playwright.Firefox, "firefox", (string?)null),
    "webkit" => (playwright.Webkit, "webkit", null),
    _ => (playwright.Chromium, "chrome", Path.GetFullPath(args[0])),
};
await using var browser = await engine.LaunchAsync(new() { ExecutablePath = executable });
var page = await browser.NewPageAsync();
var requests = new List<string>();
var errors = new List<string>();
page.PageError += (_, error) => errors.Add(error);
var messages = new List<string>();
page.Console += (_, message) =>
{
    messages.Add(message.Text);
    // Mono 可在动态代码生成失败后继续解释执行，退出码为零也不能代表 SIMD 计时有效。
    if (message.Type == "error" || message.Text.Contains("code generation failed", StringComparison.OrdinalIgnoreCase))
        errors.Add(message.Text);
    Console.WriteLine(message.Text);
};
// .NET 基线使用独立页面和资源白名单，确保 SharpJs 一侧绝不从 _framework 借用运行时。
if (args is [_, "--packed" or "--aot"])
{
    string mode = args[1][2..];
    var dir = Path.Combine(output, mode, "wwwroot", "_framework");
    var framework = Directory.GetFiles(dir).ToDictionary(path => origin + "_framework/" + Path.GetFileName(path));
    await page.RouteAsync("**/*", async route =>
    {
        var url = route.Request.Url;
        requests.Add(url);
        if (url == origin)
            await route.FulfillAsync(new() { Body = "<!doctype html><title>PackedSimd</title>", ContentType = "text/html" });
        else if (framework.TryGetValue(url, out var file))
            await route.FulfillAsync(new() { Path = file, ContentType = file.EndsWith(".wasm", StringComparison.Ordinal)
                ? "application/wasm" : "text/javascript" });
        else
        {
            errors.Add("Unexpected request " + url);
            await route.AbortAsync();
        }
    });
    await page.GotoAsync(origin);
    int exitCode = await page.EvaluateAsync<int>("""
        async () => {
            const { dotnet } = await import("./_framework/dotnet.js");
            const runtime = await dotnet.create();
            return await runtime.runMain(runtime.getConfig().mainAssemblyName, []);
        }
        """);
    File.WriteAllLines(Path.Combine(output, name + "-" + mode + ".txt"), messages);
    File.WriteAllLines(Path.Combine(output, name + "-" + mode + "-requests.txt"), requests);
    if (exitCode != 0 || errors.Count != 0 || messages.Count(m => m.StartsWith("PackedSimd ", StringComparison.Ordinal)) != 5)
        throw new InvalidDataException($"PackedSimd failed ({exitCode}) {string.Join("\n", errors)}");
    Console.WriteLine($"{name} {browser.Version} PASS {mode}");
    return;
}
await page.RouteAsync("**/*", async route =>
{
    var url = route.Request.Url;
    requests.Add(url);
    if (url == origin)
        await route.FulfillAsync(new()
        {
            Body = """
                <!doctype html><title>SIMD</title>
                <script type="importmap">
                {"imports":{"@thi.ng/simd":"/node_modules/@thi.ng/simd/index.js",
                    "numpy-ts":"/node_modules/numpy-ts/dist/numpy-ts.browser.js"}}
                </script>
                """,
            ContentType = "text/html",
        });
    else if (files.TryGetValue(url, out var file))
        await route.FulfillAsync(new()
        {
            Path = file,
            ContentType = Path.GetExtension(file) switch
            {
                ".json" => "application/json",
                ".bin" => "application/octet-stream",
                ".wasm" => "application/wasm",
                _ => "text/javascript"
            }
        });
    else
    {
        errors.Add("Unexpected request " + url);
        await route.AbortAsync();
    }
});
try
{
    await page.GotoAsync(origin);
    await page.EvaluateAsync("async () => { await import('./simd/check.mjs'); }");
    if (requests.Count(url => url.EndsWith("/@thi.ng/simd/binary.js", StringComparison.Ordinal)) != 1)
        throw new InvalidDataException("Expected one request for the npm package's embedded Wasm");
    if (args.Length == 2)
    {
        // 正确性检查替换了实例的导出表来计数。重新载入页面后再计时，排除记录器开销。
        await page.ReloadAsync();
        var json = await page.EvaluateAsync<string>("""
            async () => JSON.stringify((await import("./simd/measure.mjs")).report, null, 2)
            """);
        File.WriteAllText(Path.Combine(output, name + ".json"), json);
    }
}
finally
{
    File.WriteAllLines(Path.Combine(output, name + "-requests.txt"), requests);
    if (errors.Count != 0) throw new InvalidDataException(string.Join("\n", errors));
}
Console.WriteLine($"{name} {browser.Version} PASS");
