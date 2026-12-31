#!/usr/bin/env dotnet
#:project ../../../src/SharpJs.Compiler/SharpJs.Compiler.csproj
#:property PublishAot=false
#:include HostFont.cs
using System.Reflection;
using System.Reflection.Metadata;
using System.Security.Cryptography;
using Acornima;
using Acornima.Ast;
using SharpJs.Compiler;
using SharpJs.Compiler.Diagnostics;

// 清单取自 AwAUI.Templates 0.4.0 用 net11.0 和默认选项生成的项目。检查新增文件，避免
// 额外 partial、生成器输入或替换后的浏览器脚本在模板内容相同的情况下混入构建。
const string root = "tests/conformance/awaui";
const string official = root + "/official";
const string target = "net11.0-browser";
const string native = root + "/native";
const string app = "AwAUIBrowserApp";
const string release = "/bin/Release/" + target;
const string output = "artifacts/awaui/interop";
const string browser = "AwAUI.Browser";
const string webgl = "AwAUI.Rhi.WebGL";
const string builder = "AwAUI.Browser.App";
var manifest = new Dictionary<string, string>(StringComparer.Ordinal)
{
    ["AwAUIBrowserApp.csproj"] = "df888370d6e5fd669a8a57edf86be8bce0e70a833923c0802b62919cf3c5a462",
    ["Program.cs"] = "e6be4dc269ba1888558de1f1fdab61d19cb0096e234b1ce33b1ad38ddb72fd17",
    ["MainPage.awaui"] = "f7e3d7a82e454ee68f9ad8f31a2713ca6da93efaa8b200ad9107101bc9652c4f",
    ["_Imports.awaui"] = "d29ab2a6f335b8e1f7abcbda9569a3beea741dffb052de1ee501297134c4e31d",
    ["wwwroot/index.html"] = "e3a85408827964e708c2119bff76d87f3823f7369d5a1e0d5f31e5799b0db06e",
    ["wwwroot/main.js"] = "e93e6d14e134f78fa396866a3a4c313d2d62a1a318b05921e257fc81f8efb1cf",
    ["README.md"] = "16af151d8ecacf6d0cbbb059e3eabfaf4b0b44041a4208a298a03f7ad7fc846c"
};
var paths = Directory.EnumerateFiles(official, "*", SearchOption.AllDirectories)
    .Select(path => Path.GetRelativePath(official, path).Replace('\\', '/'))
    .Where(path => !path.StartsWith("bin/") && !path.StartsWith("obj/")).ToHashSet(StringComparer.Ordinal);
if (!paths.SetEquals(manifest.Keys)) throw new InvalidDataException("Unexpected template file set.");
foreach (var (name, expected) in manifest)
{
    // Git 在部分平台检出 CRLF。只规范化换行，保留空格和文件结尾。
    string text = File.ReadAllText(Path.Combine(official, name)).ReplaceLineEndings("\n");
    if (Convert.ToHexStringLower(SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(text))) != expected)
        throw new InvalidDataException("Modified template file " + name);
}
Console.WriteLine($"PASS {paths.Count} official template files");
if (args is ["--template"]) return 0;
if (args.Length != 0) throw new ArgumentException("Expected optional --template.");

// 与 SDK 共享本轮 MSBuild 选择的引用目录及 NuGet 运行时资产。失败构建也会产生 inputs 清单。
string[] inputs = File.ReadAllLines(native + "/obj/Release/" + target + "/Browser.csproj.SharpJs.inputs");
var references = inputs.Where(s => s.StartsWith("reference=", StringComparison.Ordinal)).Select(s => s[10..]).ToArray();
if (!inputs.Contains("tfm=" + target) || !inputs.Contains("rid=") || references.Length == 0)
    throw new InvalidDataException("Unexpected SDK inputs.");
Directory.CreateDirectory(output);
var tools = new List<string>();
foreach (var file in new[] { "SharpJs.Compiler.dll", "SharpJs.BCL.dll" })
{
    var sdkFile = inputs.Single(path => Path.GetFileName(path) == file);
    var digest = Hash(sdkFile);
    if (Hash(Path.Combine(AppContext.BaseDirectory, file)) != digest)
        throw new InvalidDataException($"Analysis and SDK disagree on {file}. Rebuild src/SharpJs.Sdk and native first.");
    tools.Add($"{digest}  {file}");
}
File.WriteAllLines(output + "/tools.sha256", tools);
Console.WriteLine("PASS same compiler and BCL as SDK");
var input = new ApplicationInput(native + release + "/Browser.dll", references, native + "/obj/project.assets.json", target);
using var set = input.Open();
var closure = SharpJsCompiler.Analyze(set);
File.WriteAllLines(output + "/methods.tsv", closure.Methods.Select(m =>
    $"{m.Assembly.Name}\t{m.DisplayName}\t{m.Inst.Key}\t{m.Reason}"));
File.WriteAllLines(output + "/external.tsv", closure.ExternalReferences.Select(r => $"{r.Assembly}\t{r.Kind}\t{r.FullName}"));
File.WriteAllLines(output + "/analysis.log", closure.Diagnostics.Select(d => d.ToString()));
foreach (var diagnostic in closure.Diagnostics) Console.Error.WriteLine(diagnostic);

// 用 SDK 清单核对全部输入，再核对分析阶段实际打开的映像。未被加载的包不能计为可达。
var hosts = new Dictionary<string, string>(StringComparer.Ordinal)
{
    [builder] = "App", [browser] = "Browser", [webgl] = "WebGL"
};
var files = Directory.GetFiles(official + release, "AwAUI*.dll").Order(StringComparer.Ordinal).ToArray();
var sdk = inputs.Where(p => Path.GetFileName(p).StartsWith("AwAUI", StringComparison.Ordinal) &&
    p.EndsWith(".dll", StringComparison.Ordinal)).Distinct().ToDictionary(p => Path.GetFileNameWithoutExtension(p));
if (files.Length != 20 || sdk.Count != files.Length || !hosts.Keys.All(sdk.ContainsKey) ||
    set.Assemblies.Any(a => a.Name.StartsWith("AwAUI", StringComparison.Ordinal) && !sdk.ContainsKey(a.Name)))
    throw new InvalidDataException("Unexpected AwAUI assembly set.");
var evidence = new List<string>();
foreach (var file in files)
{
    string name = Path.GetFileNameWithoutExtension(file);
    string actual = sdk[name];
    string expected = hosts.TryGetValue(name, out var host)
        ? $"{root}/interop/{host}{release}/{name}.dll" : file;
    var baseline = AssemblyName.GetAssemblyName(file);
    string hash = Hash(actual);
    if (baseline.Name != name || AssemblyName.GetAssemblyName(actual).FullName != baseline.FullName ||
        hash != Hash(expected) || set.Find(name) is { } loaded && Hash(loaded.Path) != hash)
        throw new InvalidDataException($"Unexpected assembly {actual}, expected {baseline.FullName} from {expected}");
    if (name == builder && !HostFont.Read(file).AsSpan().SequenceEqual(HostFont.Read(actual)))
        throw new InvalidDataException("Modified font in Browser.App.");
    evidence.Add($"{hash}  {name}.dll");
}
File.WriteAllLines(output + "/inputs.sha256", evidence);
Console.WriteLine($"PASS {files.Length - hosts.Count} unchanged assemblies, {hosts.Count} rebuilt hosts, original font");
Console.WriteLine($"{closure.Methods.Length} reachable methods, {closure.InstantiatedMethods} generic instances");
var start = closure.Modules.Single(m => m.OutputPath == "browser.js");
var callbacks = closure.Modules.Single(m => m.OutputPath == "callbacks.js");
if (closure.Modules.Length != 2 || start.Exports.Values.Single().Name != "Start" ||
    callbacks.Exports.Count != 29 || callbacks.Exports.Any(e => e.Key.Kind != HandleKind.MethodDefinition ||
        !set.Main.Metadata.StringComparer.Equals(set.Main.Metadata.GetMethodDefinition((MethodDefinitionHandle)e.Key).Name, e.Value.Name)))
    throw new InvalidDataException("Unexpected ESM entry or renamed callback.");
var called = new HashSet<string>(StringComparer.Ordinal);
foreach (var name in new[] { "awaui-browser.js", "awaui-webgl.js" })
{
    // 上游的两个模块通过 cb 访问导出表。只计调用表达式，避免注释或 typeof 检查掩盖错拼的回调。
    var nodes = new Stack<Node>();
    nodes.Push(new Parser().ParseModule(File.ReadAllText(root + "/obj/interop/js/" + name)));
    while (nodes.TryPop(out var node))
    {
        if (node is CallExpression { Callee: MemberExpression { Object: Identifier { Name: "cb" },
            Computed: false, Property: Identifier property } }) called.Add(property.Name);
        foreach (var child in node.ChildNodes) nodes.Push(child);
    }
}
if (!called.SetEquals(callbacks.Exports.Values.Select(e => e.Name)))
    throw new InvalidDataException("Browser callback calls and compiler exports disagree.");
File.WriteAllLines(output + "/callbacks.txt", called.Order(StringComparer.Ordinal));
Console.WriteLine("PASS Start and 29 callback names match JavaScript call sites");
var component = set.Find(app) ?? throw new InvalidDataException("Missing official application.");
if (!component.TryFindType("AwAUIBrowserApp.MainPage", out var page))
    throw new InvalidDataException("Missing generated component.");
foreach (var (assembly, type, method) in new[]
{
    ("Browser", "Entry", "Start"),
    (app, "AwAUIBrowserApp.Program", "Main"),
    (builder, "AwAUI.Browser.BrowserAppBuilder", "RunAsync"),
    (builder, "AwAUI.Browser.BrowserAppBuilder", "RunApplicationAsync"),
    (builder, "AwAUI.Browser.BrowserAppBuilder", "GetLocationSearch"),
    (builder, "AwAUI.Browser.BrowserAppBuilder", "SoftwareRequested"),
    (app, "AwAUIBrowserApp.MainPage", "Build"),
    (app, "AwAUIBrowserApp.MainPage", "Increment"),
    (app, "AwAUIBrowserApp.MainPage", "set_Count"),
    (app, "AwAUIBrowserApp.MainPage", "get_StatusText"),
    (builder, "AwAUI.Browser.BrowserAppBuilder", "CreateFontCollection"),
    (browser, "AwAUI.Browser.BrowserPlatform", "CreateAsync"),
    (browser, "AwAUI.Browser.Interop.BrowserCallbacks", "OnPointer"),
    (browser, "AwAUI.Browser.Interop.BrowserCallbacks", "OnFrame"),
    (browser, "AwAUI.Browser.Interop.BrowserCallbacks", "OnResize"),
    (browser, "AwAUI.Browser.BrowserWindow", "HandlePointer"),
    (browser, "AwAUI.Browser.BrowserWindow", "HandleAnimationFrame"),
    (browser, "AwAUI.Browser.BrowserWindow", "HandleResize"),
    (browser, "AwAUI.Browser.FrameBytes", "Copy"),
    (webgl, "AwAUI.Rhi.WebGL.WebGLRenderer", "CreateAsync"),
    (webgl, "AwAUI.Rhi.WebGL.Interop.WebGLCallbacks", "OnContextLost"),
    (webgl, "AwAUI.Rhi.WebGL.WebGLDevice", "Submit"),
    ("AwAUI.Render", "AwAUI.Render.Raster.Vector128Kernels", "FillPixels"),
    ("AwAUI.UI", "AwAUI.UI.InputManager", "ObserveDragEnd"),
    ("AwAUI.UI", "AwAUI.UI.InputManager", "CompletedEffect"),
})
{
    var image = set.Find(assembly) ?? throw new InvalidDataException("Missing assembly " + assembly);
    if (!image.TryFindType(type, out var owner) || !closure.Methods.Any(m => m.Assembly == image &&
        image.Metadata.GetMethodDefinition(m.Handle).GetDeclaringType() == owner &&
        image.Metadata.StringComparer.Equals(image.Metadata.GetMethodDefinition(m.Handle).Name, method) &&
        (method != "RunAsync" || m.Inst.MethodArgs is [var arg] && arg.Owner == component && arg.Handle == page)))
        throw new InvalidDataException("Unreachable " + type + "." + method);
    Console.WriteLine($"PASS reachable {type}.{method}" + (method == "RunAsync" ? "<MainPage>" : ""));
}
const string wasm = "System.Runtime.InteropServices.JavaScript";
if (closure.Methods.Any(m => m.Assembly.Name == wasm) || closure.Types.Any(t => t.Assembly.Name == wasm) ||
    closure.ExternalReferences.Any(r => r.Assembly == wasm))
    throw new InvalidDataException("Unexpected .NET WASM interop reference.");
Console.WriteLine("PASS no reachable " + wasm);
// 两条平台检查仍在宿主中。这里仅验证构建机的 CoreLib 实现没有进入托管闭包。
// JS 返回值和同名业务方法由 ManagedFrameworkPipelineTests 在发射后单独验证。
var core = set.Find("System.Private.CoreLib") ?? throw new InvalidDataException("Missing CoreLib.");
if (!core.TryFindType("System.OperatingSystem", out var os))
    throw new InvalidDataException("Missing System.OperatingSystem.");
var isBrowser = core.Metadata.GetTypeDefinition(os).GetMethods().Single(handle =>
    core.Metadata.StringComparer.Equals(core.Metadata.GetMethodDefinition(handle).Name, "IsBrowser"));
if (closure.Methods.Any(m => m.Assembly == core && m.Handle == isBrowser))
    throw new InvalidDataException("The build host's OperatingSystem.IsBrowser body is reachable.");
Console.WriteLine("PASS no build-host OperatingSystem.IsBrowser body in the managed closure");
Console.WriteLine($"{closure.Diagnostics.Length} reachability diagnostics");
return closure.Diagnostics.Any(d => d.Severity == DiagnosticSeverity.Error) ? 1 : 0;

static string Hash(string path)
{
    using var stream = File.OpenRead(path);
    return Convert.ToHexStringLower(SHA256.HashData(stream));
}
