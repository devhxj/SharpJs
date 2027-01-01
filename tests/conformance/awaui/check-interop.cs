#!/usr/bin/env dotnet
#:package Microsoft.Playwright@1.66.1
#:package AwAUI.Platform@0.4.0
#:package AwAUI.Render@0.4.0
#:property PublishAot=false
#:include ../../../samples/AwAUI/interop/Browser/FrameBytes.cs
#:include obj/interop/src/Rhi/AwAUI.Rhi.WebGL/Encoder/WebGLCommandWriter.cs
#:include obj/interop/src/Rhi/AwAUI.Rhi.WebGL/Encoder/WebGLEncoder.cs
#:include obj/interop/src/Rhi/AwAUI.Rhi.WebGL/Encoder/WebGLOpcode.cs
#:include obj/interop/src/Rhi/AwAUI.Rhi.WebGL/Encoder/WebGLPixelConverter.cs
#:include obj/interop/src/Rhi/AwAUI.Rhi.WebGL/WebGLShaderSources.cs
using System.Reflection;
using System.Runtime.InteropServices;
using AwAUI;
using AwAUI.Browser;
using AwAUI.Graphics;
using AwAUI.Render.Rhi;
using AwAUI.Rhi.WebGL;
using Microsoft.Playwright;

// 仅测互操作。CoreCLR 使用原版编码器，Chrome 直接载入构建副本中的模块。
// 不提供 callbacks.js，也不启动应用。完整入口和事件循环由 check-browser.cs 独立验收。
if (args is not [var chrome] || !File.Exists(chrome)) throw new ArgumentException("Expected Chrome executable path.");
const string root = "tests/conformance/awaui";
const string origin = "http://awaui.test/";
byte[] rgba = [255, 0, 0, 255, 0, 255, 0, 255, 0, 0, 255, 255, 11, 22, 33, 255];
byte[] padded = [.. rgba[..8], 90, 91, 92, 93, .. rgba[8..], 94, 95, 96, 97];
var pin = GCHandle.Alloc(padded, GCHandleType.Pinned);
try
{
    using var bitmap = Bitmap.Wrap(pin.AddrOfPinnedObject(), new PixelSize(2, 2), 12, PixelFormat.Rgba8888);
    if (!FrameBytes.Copy(bitmap).AsSpan().SequenceEqual(rgba)) throw new InvalidDataException("Row padding in RGBA payload.");
}
finally
{
    pin.Free();
}
Console.WriteLine("PASS FrameBytes.Copy on CoreCLR, 12-byte stride to 8-byte rows");

using var playwright = await Playwright.CreateAsync();
await using var browser = await playwright.Chromium.LaunchAsync(new()
{
    ExecutablePath = Path.GetFullPath(chrome), Headless = true, Args = ["--enable-unsafe-swiftshader"]
});
Console.WriteLine("Chrome " + browser.Version);
var page = await browser.NewPageAsync();
var failures = new List<string>();
page.PageError += (_, message) => failures.Add(message);
page.Console += (_, message) =>
{
    if (message.Type == "error") failures.Add(message.Text);
};
await page.RouteAsync("**/*", async route =>
{
    var url = route.Request.Url;
    if (url == origin)
        await route.FulfillAsync(new() { ContentType = "text/html", Body = "<!doctype html><title>Interop</title>" });
    else if (url is origin + "awaui-browser.js" or origin + "awaui-webgl.js")
        await route.FulfillAsync(new() { ContentType = "text/javascript", Path = root + "/obj/interop/js/" + new Uri(url).Segments[^1] });
    else
    {
        failures.Add("Unexpected request " + url);
        await route.AbortAsync();
    }
});
await page.GotoAsync(origin);
var imports = ReadImports().ToArray();
if (imports.Length != 78) throw new InvalidDataException("Expected 76 imports and 2 readback operations.");
var handle = await page.EvaluateAsync<int>(File.ReadAllText(root + "/interop/check.js"), new
{
    imports, rgba = rgba.Select(b => (int)b).ToArray(),
    vertex = WebGLShaderSources.VertexSource, fragment = WebGLShaderSources.FragmentSource,
    perspectiveVertex = WebGLShaderSources.PerspectiveVertexSource, perspectiveFragment = WebGLShaderSources.PerspectiveFragmentSource
});
if (handle <= 0) throw new InvalidDataException("Missing readback handle.");
Console.WriteLine($"PASS {imports.Length} ESM names, Canvas 2D pixels, clipboard staging and WebGL2 shader setup");

// 让原编码器写入 JS 实际分配的句柄。前置数据和行填充可区分数组起点、数据偏移与行距。
var encoder = new WebGLEncoder();
var region = new PixelRect(0, 0, 2, 2);
encoder.AppendData([88, 89]);
encoder.CreateTexture(1, 2, 2, GpuTextureFormat.Rgba8Unorm, GpuTextureUsage.RenderTarget);
encoder.UploadTexture(1, region, padded, 12, GpuTextureFormat.Rgba8Unorm);
encoder.ReadPixels(1, region, handle);
encoder.DestroyTexture(1);
encoder.Present();
await page.EvaluateAsync("([cmd, data]) => window.checkReadback(cmd, data)", new[]
{
    encoder.Commands.ToArray().Select(b => (int)b).ToArray(),
    encoder.Data.ToArray().Select(b => (int)b).ToArray()
});
// 回收后再次提交应沿用原解释器的失败状态，且不能写入旧数组。
if (failures.Count != 1 || !failures[0].StartsWith("AwAUI WebGL interpreter failed: RangeError: Invalid buffer range", StringComparison.Ordinal))
    throw new InvalidDataException("Expected only the released-handle diagnostic. " + string.Join("\n", failures));
failures.Clear();
Console.WriteLine("PASS WebGL2 texture upload and readback, released handle rejected");

var chooser = await page.RunAndWaitForFileChooserAsync(() => page.EvaluateAsync("() => window.chooseFile()"));
await chooser.SetFilesAsync(new FilePayload { Name = "pixels.bin", MimeType = "application/octet-stream", Buffer = rgba });
await page.EvaluateAsync("() => window.checkFileRead()");
// HTTP 测试页没有文件系统选择器，实际走下载分支。只读 Playwright 为本次检查创建的临时文件。
var download = await page.RunAndWaitForDownloadAsync(() => page.EvaluateAsync("() => window.checkFileWrite()"));
if (!File.ReadAllBytes(await download.PathAsync()).AsSpan().SequenceEqual(rgba))
    throw new InvalidDataException("Downloaded bytes differ.");
await download.DeleteAsync();
if (failures.Count != 0) throw new InvalidDataException(string.Join("\n", failures));
Console.WriteLine("PASS file read and download slices");

static IEnumerable<object> ReadImports()
{
    const string path = root + "/native/bin/Release/net11.0-browser/";
    foreach (string name in new[] { "AwAUI.Browser", "AwAUI.Rhi.WebGL" })
    {
        var assembly = Assembly.LoadFrom(Path.GetFullPath(path + name + ".dll"));
        foreach (var type in assembly.GetTypes())
        {
            var chunk = type.CustomAttributes.SingleOrDefault(a => a.AttributeType.FullName == "SharpJs.Web.ChunkAttribute");
            if (chunk == null) continue;
            var module = (string)chunk.NamedArguments.Single(a => a.MemberName == "Import").TypedValue.Value!;
            foreach (var method in type.GetMethods(BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public))
            {
                var wire = method.CustomAttributes.Single(a => a.AttributeType.FullName == "SharpJs.Web.WireAttribute");
                yield return new { module, name = (string)wire.ConstructorArguments.Single().Value! };
            }
        }
    }
}
