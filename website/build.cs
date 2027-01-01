#!/usr/bin/env dotnet
#:property PublishAot=false
using System.Diagnostics;
using System.IO.Compression;
using System.Net;
using System.Security.Cryptography;
using System.Text.RegularExpressions;

// 从仓库根目录生成纯静态站点。每个项目发布到独立空目录，旧的哈希块和本地调试文件不会混入。
if (args is not ([] or ["--no-build"])) throw new ArgumentException("Expected optional --no-build.");
const string site = "artifacts/website";
const string package = "artifacts/SharpJs-website.zip";
bool build = args.Length == 0;
if (build)
{
    await Dotnet("build", "src/SharpJs.Sdk", "-c", "Release");
    await Dotnet("run", "--file", "samples/AwAUI/prepare.cs", "-c", "Release");
}

Directory.CreateDirectory("artifacts");
string stage = Path.GetFullPath("artifacts/website-" + Guid.NewGuid().ToString("N"));
string root = Directory.CreateDirectory(Path.Join(stage, "site")).FullName;
try
{
    await Publish("website/Example", "");
    await Publish("samples/AwAUI/ShadcnGallery", "shadcn");
    await Publish("samples/AwAUI/WorkspaceApp", "workspace");
    Directory.CreateDirectory(Path.Join(root, "assets"));
    foreach (var file in new[] { "site.css", "site.js", "assets/gallery.webp", "assets/workspace.webp" })
        File.Copy("website/" + file, Path.Join(root, file));
    File.Copy("docs/assets/sharpjs.svg", Path.Join(root, "assets/sharpjs.svg"));
    File.Copy("LICENSE", Path.Join(root, "LICENSE.txt"));
    File.WriteAllText(Path.Join(root, ".nojekyll"), "");

    // 代码、声明及命令取自本次构建和快速开始。仅去掉例子中的内部 XML 文档注释。
    string source = string.Join('\n', File.ReadLines("tests/corpus/greetings/Greetings.cs")
        .Where(line => !line.StartsWith("///", StringComparison.Ordinal)));
    string commands = QuickStartCommands();
    string html = File.ReadAllText("website/index.html")
        .Replace("{{SOURCE}}", Highlight(source))
        .Replace("{{MODULE}}", Highlight(File.ReadAllText(Path.Join(root, "features/greetings.js"))))
        .Replace("{{TYPES}}", Highlight(File.ReadAllText(Path.Join(root, "features/greetings.d.ts"))))
        .Replace("{{COMMANDS}}", WebUtility.HtmlEncode(commands));
    File.WriteAllText(Path.Join(root, "index.html"), html);
    string archive = Path.Join(stage, Path.GetFileName(package));
    CreateArchive(root, archive);
    if (Directory.Exists(site)) Directory.Delete(site, recursive: true);
    Directory.Move(root, site);
    File.Move(archive, package, overwrite: true);
    using var stream = File.OpenRead(package);
    Console.WriteLine($"Ready in {site}/");
    Console.WriteLine($"{package} ({stream.Length} bytes) SHA-256 {Convert.ToHexStringLower(SHA256.HashData(stream))}");
}
finally
{
    Directory.Delete(stage, recursive: true);
}

async Task Publish(string project, string route)
{
    string temp = Path.Join(stage, Path.GetFileName(project));
    await Dotnet(["publish", project, "-c", "Release", "-o", temp, .. build ? Array.Empty<string>() : ["--no-build"]]);
    string publish = Path.Join(temp, "sharpjs");
    string repository = Directory.GetCurrentDirectory() + Path.DirectorySeparatorChar;
    foreach (var file in Directory.EnumerateFiles(publish, "*", SearchOption.AllDirectories))
    {
        // Pages 直接加载标准 ESM，无需预览服务器的 Brotli 内容协商。
        if (file.EndsWith(".js.br", StringComparison.Ordinal)) continue;
        if (Path.GetExtension(file) is not (".html" or ".js" or ".mjs" or ".txt") &&
            !file.EndsWith(".d.ts", StringComparison.Ordinal))
            throw new InvalidDataException("Unexpected SharpJs output " + file);
        // 构建机的绝对路径可能经 CallerFilePath 进入字符串。连同 --no-build 复用的旧产物一起检查。
        if (Path.GetExtension(file) is ".js" or ".mjs")
        {
            string script = File.ReadAllText(file);
            if (script.Contains(repository.Replace('\\', '/'), StringComparison.Ordinal) ||
                script.Contains(repository.Replace("\\", "\\\\"), StringComparison.Ordinal))
                throw new InvalidDataException($"Local path in {file}. Check PathMap and rebuild the sample.");
        }
        string target = Path.Join(root, route, Path.GetRelativePath(publish, file));
        Directory.CreateDirectory(Path.GetDirectoryName(target)!);
        File.Copy(file, target);
    }
}

// ZIP 根目录与发布根目录一致。按规范化路径排序并使用 ZIP 能表示的最早日期，
// 避免工作目录、文件复制时间和遍历顺序改变同一组文件的归档摘要。
static void CreateArchive(string source, string path)
{
    using var zip = ZipFile.Open(path, ZipArchiveMode.Create);
    var names = Directory.EnumerateFiles(source, "*", SearchOption.AllDirectories)
        .Select(file => Path.GetRelativePath(source, file).Replace('\\', '/'));
    foreach (string name in names.Order(StringComparer.Ordinal))
    {
        var entry = zip.CreateEntry(name, CompressionLevel.Optimal);
        entry.LastWriteTime = new DateTimeOffset(1980, 1, 1, 0, 0, 0, TimeSpan.Zero);
        using var input = File.OpenRead(Path.Join(source, name));
        using var output = entry.Open();
        input.CopyTo(output);
    }
}

static async Task Dotnet(params string[] arguments)
{
    var info = new ProcessStartInfo("dotnet");
    foreach (string argument in arguments) info.ArgumentList.Add(argument);
    using var process = Process.Start(info)!;
    await process.WaitForExitAsync();
    if (process.ExitCode != 0) throw new InvalidOperationException("dotnet " + string.Join(' ', arguments) + " failed.");
}

// 只读取快速开始正文的命令。其他章节的 shell 示例和子标题下的调试命令不属于首页。
static string QuickStartCommands()
{
    var section = File.ReadLines("README.md").SkipWhile(line => line != "## 快速开始").Skip(1);
    List<string>? commands = null;
    foreach (string line in section)
    {
        if (commands is null)
        {
            if (line.StartsWith('#')) break;
            if (line == "```sh") commands = [];
        }
        else if (line == "```")
        {
            if (commands.Count > 0) return string.Join('\n', commands);
            break;
        }
        else commands.Add(line);
    }
    throw new InvalidDataException("Expected a fenced shell example under README.md / 快速开始.");
}

// 仅给只读示例着色。文本与代码均先转义，复制和运行仍使用未经修改的内容。
static string Highlight(string code) => Regex.Replace(code.TrimEnd().ReplaceLineEndings("\n"),
    """(?<literal>\$?"[^"\n]*")|(?<keyword>\b(?:using|public|static|class|string|export|function|return)\b)|(?<call>\b\w+(?=\())|(?<type>\b[A-Z]\w*)|.""",
    token =>
    {
        string value = WebUtility.HtmlEncode(token.Value);
        foreach (string group in new[] { "literal", "keyword", "call", "type" })
            if (token.Groups[group].Success) return $"<span class=\"{group}\">{value}</span>";
        return value;
    });
