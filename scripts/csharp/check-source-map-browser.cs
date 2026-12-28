#!/usr/bin/env dotnet
#:package Microsoft.Playwright@1.65.1
#:include ToolingContract.cs
#:property PublishAot=false
using System.Text.Json;
using Microsoft.Playwright;
using SharpJs.Tooling;

// Optional local smoke test. Run the mapped differential corpus first.
if (args.Length != 1 || !File.Exists(args[0]))
    throw new ArgumentException("Pass the path to a Chrome or Chromium executable.");

const string site = "https://sharpjs.test/";
const string module = "features/greetings.js";
var root = ToolingContract.DifferentialPaths.MappedSharpJsCase("greetings");
var timeout = TimeSpan.FromSeconds(12);
using var playwright = await Playwright.CreateAsync();
await using var browser = await playwright.Chromium.LaunchAsync(new()
{
    ExecutablePath = Path.GetFullPath(args[0]),
    Headless = true
});
var page = await browser.NewPageAsync();
var assets = Directory.EnumerateFiles(root, "*", SearchOption.AllDirectories)
    .Where(path => Path.GetExtension(path) is ".js" or ".mjs" or ".map")
    .ToDictionary(path => site + Path.GetRelativePath(root, path).Replace('\\', '/'), StringComparer.Ordinal);
await page.RouteAsync("**/*", route => route.Request.Url switch
{
    site => route.FulfillAsync(new() { ContentType = "text/html", Body = "<!doctype html><title>SharpJs</title>" }),
    var url when assets.TryGetValue(url, out var path) => route.FulfillAsync(new()
    {
        ContentType = route.Request.Url.EndsWith(".map", StringComparison.Ordinal) ? "application/json" : "text/javascript",
        Body = File.ReadAllText(path)
    }),
    _ => route.AbortAsync()
});
await page.GotoAsync(site);
var session = await page.Context.NewCDPSessionAsync(page);
var parsed = new TaskCompletionSource<JsonElement>(TaskCreationOptions.RunContinuationsAsynchronously);
var paused = new TaskCompletionSource<JsonElement>(TaskCreationOptions.RunContinuationsAsynchronously);
session.Event("Debugger.scriptParsed").OnEvent += (_, data) =>
{
    if (data is { } script && script.GetProperty("url").GetString() == site + module)
        parsed.TrySetResult(script.Clone());
};
session.Event("Debugger.paused").OnEvent += (_, data) =>
{
    if (data is { } hit) paused.TrySetResult(hit.Clone());
};
await session.SendAsync("Debugger.enable");
await page.EvaluateAsync("async path => { window.api = await import(path); }", site + module);
var info = await parsed.Task.WaitAsync(timeout);
var mapUri = new Uri(new Uri(site + module), info.GetProperty("sourceMapURL").GetString());
if (mapUri.AbsoluteUri != site + module + ".map") throw new InvalidDataException("Wrong sourceMappingURL");
var map = await page.EvaluateAsync<JsonElement>("async url => (await fetch(url)).json()", mapUri.AbsoluteUri);
if (map.GetProperty("version").GetInt32() != 3 || map.GetProperty("file").GetString() != "greetings.js")
    throw new InvalidDataException("Expected a Source Map v3 for greetings.js");
var (line, column) = FindStatement(map, "Greetings.cs", 7, 49);
var scriptId = info.GetProperty("scriptId").GetString()!;
var bp = (await session.SendAsync("Debugger.setBreakpoint", new()
{
    ["location"] = new { scriptId, lineNumber = line, columnNumber = column }
}))!.Value;
var run = page.EvaluateAsync<string>("() => window.api.Create('SharpJs')");
try
{
    var hit = await paused.Task.WaitAsync(timeout);
    var frame = hit.GetProperty("callFrames")[0];
    var location = frame.GetProperty("location");
    if (hit.GetProperty("hitBreakpoints")[0].GetString() != bp.GetProperty("breakpointId").GetString() ||
        frame.GetProperty("functionName").GetString() != "Create" ||
        location.GetProperty("scriptId").GetString() != scriptId ||
        location.GetProperty("lineNumber").GetInt32() != line ||
        location.GetProperty("columnNumber").GetInt32() != column)
        throw new InvalidDataException($"Unexpected pause at {location}, expected {line}:{column}");
    var value = await session.SendAsync("Debugger.evaluateOnCallFrame", new()
    {
        ["callFrameId"] = frame.GetProperty("callFrameId").GetString()!,
        ["expression"] = "name"
    });
    if (value!.Value.GetProperty("result").GetProperty("value").GetString() != "SharpJs")
        throw new InvalidDataException("Wrong argument in Create");
}
finally
{
    if (paused.Task.IsCompletedSuccessfully) await session.SendAsync("Debugger.resume");
    await session.SendAsync("Debugger.disable");
}
if (await run.WaitAsync(timeout) != "Hello, SharpJs") throw new InvalidDataException("Unexpected result");
Console.WriteLine($"Chrome {browser.Version} Greetings.cs(7,49) -> {module}({line + 1},{column + 1}) Create(SharpJs) PASS");

// Source Map v3 uses zero-based delta-encoded positions. Only the generated column resets per line.
static (int, int) FindStatement(JsonElement map, string file, int line, int column)
{
    int source = 0, originalLine = 0, originalColumn = 0, generatedLine = 0;
    foreach (var row in map.GetProperty("mappings").GetString()!.Split(';'))
    {
        var generatedColumn = 0;
        foreach (var segment in row.Split(',', StringSplitOptions.RemoveEmptyEntries))
        {
            var cursor = 0;
            generatedColumn += Decode();
            if (cursor == segment.Length) continue;
            source += Decode();
            originalLine += Decode();
            originalColumn += Decode();
            if (originalLine + 1 == line && originalColumn + 1 == column &&
                map.GetProperty("sources")[source].GetString()!.EndsWith("/" + file, StringComparison.Ordinal))
                return (generatedLine, generatedColumn);

            int Decode()
            {
                const string digits = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789+/";
                var value = 0;
                for (int shift = 0; shift <= 30 && cursor < segment.Length; shift += 5)
                {
                    var digit = digits.IndexOf(segment[cursor++]);
                    if (digit < 0) break;
                    value |= (digit & 31) << shift;
                    if (digit < 32) return (value & 1) == 0 ? value >>> 1 : -(value >>> 1);
                }
                throw new InvalidDataException("Invalid source map segment");
            }
        }
        generatedLine++;
    }
    throw new InvalidDataException($"Missing mapping for {file}({line},{column})");
}
