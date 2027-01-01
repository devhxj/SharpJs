#!/usr/bin/env dotnet
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
#:property PublishAot=false
#:include HostFont.cs
#:include ../../../samples/AwAUI/interop/BrowserBindings.cs
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text.Json;

// 只为固定版本的 Browser 宿主生成构建副本。原版项目和 NuGet 缓存始终只读。
// 先校验源码，再应用可审查的封送补丁，最后转换互操作声明。--check 只比较，不覆盖现有文件。
const string commit = "70a74661b4ff827a5be137ce0a0a56527e7c7e6b";
const string root = "tests/conformance/awaui";
const string output = root + "/obj/interop";
const string cache = "artifacts/awaui/upstream";
if (args is not ([] or ["--check"])) throw new ArgumentException("Expected optional --check.");
bool check = args.Length != 0;
var assets = JsonSerializer.Deserialize<JsonElement>(File.ReadAllText(root + "/official/obj/project.assets.json"));
using var client = new HttpClient
{
    BaseAddress = new Uri($"https://raw.githubusercontent.com/AwAUI/AwAUI/{commit}/"),
    Timeout = TimeSpan.FromSeconds(30)
};
client.DefaultRequestHeaders.UserAgent.ParseAdd("SharpJs-AwAUI-Conformance");
var hashes = File.ReadLines(root + "/interop/sources.sha256").ToDictionary(line => line[66..], line => line[..64]);
var staging = root + "/obj/interop-" + Guid.NewGuid().ToString("N");
var bindings = new BrowserBindings();
try
{
    await Parallel.ForEachAsync(hashes, new ParallelOptions { MaxDegreeOfParallelism = 6 }, Load);
    using var apply = Process.Start(new ProcessStartInfo("git")
    {
        ArgumentList = { "apply", "--no-index", "--directory=" + staging, "samples/AwAUI/interop/marshal.patch", root + "/interop/netwasm.patch" }
    })!;
    await apply.WaitForExitAsync();
    if (apply.ExitCode != 0) throw new InvalidDataException("The interop patch did not apply.");

    foreach (string name in hashes.Keys.Where(n => n.EndsWith(".cs", StringComparison.Ordinal)).Order(StringComparer.Ordinal))
        bindings.Project(staging + "/" + name);
    if (bindings.Imports != 76 || bindings.Callbacks != 29)
        throw new InvalidDataException($"Unexpected interop surface ({bindings.Imports} imports, {bindings.Callbacks} callbacks).");

    File.WriteAllText(staging + "/Callbacks.g.cs", bindings.CallbackModule());
    File.WriteAllBytes(staging + "/" + HostFont.Name,
        HostFont.Read(Package("AwAUI.Browser.App", "lib/net10.0-browser1.0/AwAUI.Browser.App.dll")));
    var expected = hashes.Keys.Append("Callbacks.g.cs").Append(HostFont.Name).ToHashSet(StringComparer.Ordinal);
    if (Directory.Exists(output))
        foreach (string file in Directory.EnumerateFiles(output, "*", SearchOption.AllDirectories))
            if (!expected.Contains(Path.GetRelativePath(output, file).Replace('\\', '/')))
                throw new InvalidDataException("Unexpected staged file " + file);
    int changed = 0;
    foreach (string name in expected)
    {
        byte[] content = File.ReadAllBytes(staging + "/" + name);
        if (hashes.TryGetValue(name, out var original) && Hash(content) != original) changed++;
        string path = output + "/" + name;
        if (File.Exists(path) && content.AsSpan().SequenceEqual(File.ReadAllBytes(path))) continue;
        if (check) throw new InvalidDataException("Missing or modified host input " + name);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllBytes(path, content);
    }
    Console.WriteLine($"PASS {hashes.Count} pinned inputs, {changed} interop files, {bindings.Imports} imports, {bindings.Callbacks} callbacks, original font");
}
finally
{
    if (Directory.Exists(staging)) Directory.Delete(staging, recursive: true);
}

async ValueTask Load(KeyValuePair<string, string> entry, CancellationToken token)
{
    var (name, expected) = entry;
    string path = name switch
    {
        "js/awaui-browser.js" => Package("AwAUI.Browser", "staticwebassets/awaui-browser.js"),
        "js/awaui-webgl.js" => Package("AwAUI.Rhi.WebGL", "staticwebassets/awaui-webgl.js"),
        _ when name.StartsWith("src/", StringComparison.Ordinal) && name.EndsWith(".cs", StringComparison.Ordinal) => cache + "/" + name,
        _ => throw new InvalidDataException(name)
    };
    bool cached = File.Exists(path);
    if (!cached && (check || !name.StartsWith("src/", StringComparison.Ordinal))) throw new FileNotFoundException(path);
    var bytes = cached ? await File.ReadAllBytesAsync(path, token) : await Download(name, token);
    if (Hash(bytes) != expected) throw new InvalidDataException("Unexpected upstream input " + name);
    Directory.CreateDirectory(Path.GetDirectoryName(staging + "/" + name)!);
    await File.WriteAllBytesAsync(staging + "/" + name, bytes, token);
    if (!cached)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.Copy(staging + "/" + name, path);
    }
}

async Task<byte[]> Download(string name, CancellationToken token)
{
    try
    {
        return await client.GetByteArrayAsync(name, token);
    }
    catch (Exception error) when (!token.IsCancellationRequested && error is TaskCanceledException or HttpRequestException)
    {
        // 单个 raw 请求可能超时。仅重试同一提交的同一路径，字节仍须通过 Load 的固定摘要校验。
        Console.Error.WriteLine($"Retrying {name} via GitHub Contents API ({error.Message})");
        var url = $"https://api.github.com/repos/AwAUI/AwAUI/contents/{name}?ref={commit}";
        using var request = new HttpRequestMessage(HttpMethod.Get, url);
        request.Headers.Accept.ParseAdd("application/vnd.github.raw+json");
        using var response = await client.SendAsync(request, token);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadAsByteArrayAsync(token);
    }
}

string Package(string id, string file)
{
    string folder = assets.GetProperty("libraries").GetProperty(id + "/0.4.0").GetProperty("path").GetString()!;
    return assets.GetProperty("packageFolders").EnumerateObject()
        .Select(package => Path.Combine(package.Name, folder, file)).First(File.Exists);
}

static string Hash(byte[] bytes) => Convert.ToHexStringLower(SHA256.HashData(bytes));
