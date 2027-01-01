#!/usr/bin/env dotnet
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

// 展示副本与正式的逐字节对照分开。只在本机提供该副本的页面和编译产物。
var directory = (string)AppContext.GetData("EntryPointFileDirectoryPath")!;
var root = Path.GetFullPath("../../../artifacts/awaui/preview-build/native/bin/Release/wwwroot", directory);
if (!File.Exists(Path.Combine(root, "browser.js")))
    throw new FileNotFoundException("Build artifacts/awaui/preview-build/native in Release first.");

var builder = WebApplication.CreateSlimBuilder(new WebApplicationOptions { WebRootPath = root });
builder.Logging.SetMinimumLevel(LogLevel.Warning);
await using var app = builder.Build();
app.UseDefaultFiles();
app.UseStaticFiles(new StaticFileOptions
{
    // 重编后即使模块路径相同也要重新核对内容。
    OnPrepareResponse = context => context.Context.Response.Headers.CacheControl = "no-cache"
});
app.MapGet("/favicon.ico", () => Results.NoContent());
const string address = "http://127.0.0.1:8127";
Console.WriteLine($"SharpJs preview at {address}/ and {address}/?renderer=software");
await app.RunAsync(address);
