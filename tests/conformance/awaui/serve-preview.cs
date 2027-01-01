#!/usr/bin/env dotnet
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
#:include ../../../samples/AwAUI/interop/PreviewServer.cs

// 展示副本与正式的逐字节对照分开。只在本机提供该副本的页面和编译产物。
if (args is not ([] or ["--port", _])) throw new ArgumentException("Expected optional --port <number>.");
int port = args.Length == 0 ? 8127 : int.Parse(args[1]);
if (port is < 1 or > 65535) throw new ArgumentOutOfRangeException(nameof(port));
var directory = (string)AppContext.GetData("EntryPointFileDirectoryPath")!;
var root = Path.GetFullPath("../../../artifacts/awaui/preview-build/native/bin/Release/site", directory);
if (!File.Exists(Path.Combine(root, "browser.js.br")))
    throw new FileNotFoundException("Build artifacts/awaui/preview-build/native in Release first.");

var builder = WebApplication.CreateSlimBuilder();
builder.Logging.SetMinimumLevel(LogLevel.Warning);
await using var app = builder.Build();
PreviewServer.MapSite(app, root);
app.MapGet("/favicon.ico", () => Results.NoContent());
string address = $"http://127.0.0.1:{port}";
Console.WriteLine($"SharpJs preview at {address}/ and {address}/?renderer=software");
await app.RunAsync(address);
