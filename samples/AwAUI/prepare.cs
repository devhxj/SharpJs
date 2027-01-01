#!/usr/bin/env dotnet
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
#:property PublishAot=false
#:include interop/BrowserBindings.cs
using System.Diagnostics;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using System.Xml.Linq;

// 在仓库根目录运行。只复制和修改浏览器宿主，应用和生成器项目直接引用已校验的源码。
if (args is not ([] or ["--check"])) throw new ArgumentException("Expected optional --check.");
bool check = args.Length != 0;
const string root = "samples/AwAUI";
var config = XDocument.Load(root + "/Directory.Build.props").Root!.Element("PropertyGroup")!;
string commit = config.Element("AwAUICommit")!.Value;
string cache = "artifacts/awaui/v" + config.Element("AwAUIVersion")!.Value;
string upstream = cache + "/AwAUI-" + commit;
string archive = cache + "/upstream.zip";
const string output = root + "/obj/interop";
string stage = output + "-" + Guid.NewGuid().ToString("N");
try
{
    if (!File.Exists(archive) && !check)
    {
        Directory.CreateDirectory(cache);
        using var client = new HttpClient { Timeout = TimeSpan.FromMinutes(3) };
        var bytes = await client.GetByteArrayAsync($"https://codeload.github.com/AwAUI/AwAUI/zip/{commit}");
        using var zip = new ZipArchive(new MemoryStream(bytes));
        Verify(zip);
        File.WriteAllBytes(archive, bytes);
    }
    using var source = ZipFile.OpenRead(archive);
    Verify(source);
    foreach (var file in source.Entries.Where(e => e.Name.Length != 0))
    {
        string path = cache + "/" + file.FullName;
        if (!File.Exists(path))
        {
            if (check) throw new FileNotFoundException(path);
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            file.ExtractToFile(path);
        }
        else
        {
            using var original = file.Open();
            using var actual = File.OpenRead(path);
            if (!SHA256.HashData(original).SequenceEqual(SHA256.HashData(actual)))
                throw new InvalidDataException("Changed upstream input " + path);
        }

        string name = Path.GetRelativePath(upstream, path).Replace('\\', '/');
        if (name.StartsWith("src/Browser/AwAUI.Browser/", StringComparison.Ordinal)
            || name.StartsWith("src/Rhi/AwAUI.Rhi.WebGL/", StringComparison.Ordinal))
        {
            // JS 数组取代线性内存，堆视图同步模块不进入 SharpJs 编译。
            if (name.EndsWith("/NetWasmHeap.cs", StringComparison.Ordinal)) continue;
            if (name.EndsWith(".js", StringComparison.Ordinal)) name = "js/" + Path.GetFileName(name);
            else if (!name.EndsWith(".cs", StringComparison.Ordinal)) continue;
            Directory.CreateDirectory(Path.GetDirectoryName(stage + "/" + name)!);
            File.Copy(path, stage + "/" + name);
        }
    }

    using var apply = Process.Start(new ProcessStartInfo("git")
    {
        ArgumentList = { "apply", "--no-index", "--directory=" + stage,
            root + "/interop/marshal.patch", root + "/interop/netwasm.patch" }
    })!;
    await apply.WaitForExitAsync();
    if (apply.ExitCode != 0) throw new InvalidDataException("Could not apply the browser interop patches.");
    var bindings = new BrowserBindings();
    foreach (string path in Directory.EnumerateFiles(stage + "/src", "*.cs", SearchOption.AllDirectories).Order(StringComparer.Ordinal))
        bindings.Project(path);
    if (bindings.Imports != 79 || bindings.Callbacks != 29)
        throw new InvalidDataException($"Unexpected host surface ({bindings.Imports} imports, {bindings.Callbacks} callbacks).");
    File.WriteAllText(stage + "/Callbacks.g.cs", bindings.CallbackModule());

    foreach (var app in new[] { "WorkspaceApp", "ShadcnGallery" })
    {
        string host = $"{upstream}/samples/{app}/{app}.NetWasm";
        Directory.CreateDirectory(stage + "/" + app);
        File.WriteAllText($"{stage}/{app}/Program.cs", BrowserBindings.Entry(host + "/Program.cs"));
        string html = File.ReadAllText(host + "/wwwroot/index.html")
            .Replace($"browser/{app}.NetWasm.mjs", "browser.js", StringComparison.Ordinal)
            .Replace("NetWasm", "SharpJs", StringComparison.Ordinal);
        File.WriteAllText($"{stage}/{app}/index.html", html);
    }

    if (Directory.Exists(output))
        foreach (string path in Directory.EnumerateFiles(output, "*", SearchOption.AllDirectories))
            if (!File.Exists(Path.Combine(stage, Path.GetRelativePath(output, path))))
                throw new InvalidDataException("Unexpected host file " + path);
    foreach (string path in Directory.EnumerateFiles(stage, "*", SearchOption.AllDirectories))
    {
        string target = Path.Combine(output, Path.GetRelativePath(stage, path));
        if (File.Exists(target) && File.ReadAllBytes(path).AsSpan().SequenceEqual(File.ReadAllBytes(target))) continue;
        if (check) throw new InvalidDataException("Missing or changed host file " + target);
        Directory.CreateDirectory(Path.GetDirectoryName(target)!);
        File.Copy(path, target, overwrite: true);
    }
    Console.WriteLine($"PASS AwAUI {commit}, {bindings.Imports} imports, {bindings.Callbacks} callbacks, WorkspaceApp + ShadcnGallery");
}
finally
{
    if (Directory.Exists(stage)) Directory.Delete(stage, recursive: true);
}

// ZIP 压缩和时间戳可以变化。固定相对路径（含提交标识）和每个源文件的内容，校验通过后才解压。
static void Verify(ZipArchive zip)
{
    using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
    foreach (var file in zip.Entries.Where(e => e.Name.Length != 0).OrderBy(e => e.FullName, StringComparer.Ordinal))
    {
        hash.AppendData(Encoding.UTF8.GetBytes(file.FullName + '\0'));
        using var stream = file.Open();
        hash.AppendData(SHA256.HashData(stream));
    }
    if (Convert.ToHexStringLower(hash.GetHashAndReset()) != "40ef4204338bbf2d26515cfabb4c936cc08048dbe23928bf0cdc25fdeb9f34c5")
        throw new InvalidDataException("Unexpected AwAUI archive contents.");
}
