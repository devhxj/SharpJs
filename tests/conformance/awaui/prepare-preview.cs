#!/usr/bin/env dotnet
#:property PublishAot=false

// 展示页与正式对照使用相同的工程相对布局。只在展示用的生成器输入里更换平台名，
// 官方项目、用于逐字节比较的 DLL、截图和 SharpJs 的输出都不在此目录里修改。
const string source = "tests/conformance/awaui";
const string target = "artifacts/awaui/preview-build";
const string page = "official/MainPage.awaui";
const string label = " · WebAssembly</text>";

if (!File.Exists(source + "/obj/interop/Callbacks.g.cs"))
    throw new FileNotFoundException("Run prepare-interop.cs before building the preview.");

string markup = File.ReadAllText(source + "/" + page);
int offset = markup.IndexOf(label, StringComparison.Ordinal);
if (offset < 0 || offset != markup.LastIndexOf(label, StringComparison.Ordinal))
    throw new InvalidDataException("Expected exactly one platform badge in the official template.");

foreach (string folder in new[] { "official", "native", "interop", "obj/interop" })
{
    foreach (string file in Directory.EnumerateFiles(source + "/" + folder, "*", SearchOption.AllDirectories))
    {
        string relative = Path.GetRelativePath(source, file).Replace('\\', '/');
        if (relative == page || relative.Contains("/bin/") || relative.Contains("/obj/")) continue;
        string destination = Path.Combine(target, relative);
        Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
        // 展示入口沿用同一个 SharpJs.targets、应用和互操作源码，单独选择站点的打包目标。
        string input = relative == "native/BrowserEntry.targets" ? source + "/Preview.targets" : file;
        if (!File.Exists(destination) || !File.ReadAllBytes(input).AsSpan().SequenceEqual(File.ReadAllBytes(destination)))
            File.Copy(input, destination, overwrite: true);
    }
}
string preview = markup.Replace(label, " · SharpJs</text>", StringComparison.Ordinal);
if (!File.Exists(target + "/" + page) || File.ReadAllText(target + "/" + page) != preview)
    File.WriteAllText(target + "/" + page, preview);
Console.WriteLine($"Prepared {target}/native with the SharpJs badge.");
