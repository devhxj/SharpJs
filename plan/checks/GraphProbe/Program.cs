using System.Text.Json;
using GraphProbe;
using Microsoft.Build.Locator;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.MSBuild;

bool check = args is [_, "--check"];
bool syntax = args is [_, "--syntax" or "--inventory"];
var allocation = args.Contains("--site") ? AllocationMode.Site :
    args.Contains("--pair") ? AllocationMode.Pair : AllocationMode.Recent;
var mode = args.Contains("--inline") ? CallMode.Inline :
    args.Contains("--ordered") ? CallMode.Ordered : CallMode.Refined;
var names = args.Skip(1).Where(a => a is not ("--site" or "--pair" or "--inline" or "--ordered")).ToArray();
if (names.Length == 0 || (args.Contains("--inline") && args.Contains("--ordered")) ||
    (args.Contains("--site") && args.Contains("--pair")) ||
    !check && !syntax && names.Any(n => n.StartsWith("--", StringComparison.Ordinal)) ||
    !File.Exists(args[0]) || !args[0].EndsWith(".csproj", StringComparison.Ordinal))
{
    Console.Error.WriteLine("GraphProbe <project.csproj> [--site | --pair] [--inline | --ordered] <Type.Method> [...] | --check | --syntax | --inventory");
    return 2;
}

MSBuildLocator.RegisterDefaults();
var projectPath = Path.GetFullPath(args[0]);
using var workspace = MSBuildWorkspace.Create(new Dictionary<string, string> { ["Configuration"] = "Release" });
workspace.LoadMetadataForReferencedProjects = syntax;
var project = await workspace.OpenProjectAsync(projectPath);
var compilation = await project.GetCompilationAsync() as CSharpCompilation;
foreach (var diagnostic in workspace.Diagnostics)
{
    Console.Error.WriteLine(diagnostic);
}
if (compilation == null || workspace.Diagnostics.Any(d => d.Kind == WorkspaceDiagnosticKind.Failure))
{
    Console.Error.WriteLine($"Project load failed: {projectPath}");
    return 2;
}
var errors = compilation.GetDiagnostics().Where(d => d.Severity == DiagnosticSeverity.Error).ToArray();
if (errors.Length > 0)
{
    foreach (var error in errors)
    {
        Console.Error.WriteLine(error);
    }
    return 2;
}

if (syntax)
{
    var directory = Path.GetDirectoryName(projectPath)!;
    var legacyPath = Path.GetFullPath(Path.Combine(directory, "../LegacyInterface/LegacyInterface.csproj"));
    var legacy = await workspace.OpenProjectAsync(legacyPath);
    if (await legacy.GetCompilationAsync() is not CSharpCompilation compatibility ||
        workspace.Diagnostics.Any(d => d.Kind == WorkspaceDiagnosticKind.Failure))
    {
        Console.Error.WriteLine($"Project load failed: {legacyPath}");
        return 2;
    }
    try
    {
        return SyntaxCoverage.Check(directory, compilation, compatibility, args[1] == "--inventory");
    }
    catch (Exception error) when (error is InvalidOperationException or IOException or InvalidDataException)
    {
        Console.Error.WriteLine(error.Message);
        return 1;
    }
}

Report Probe(string name, AllocationMode memory, CallMode callMode)
{
    var split = name.LastIndexOf('.');
    var type = split > 0 ? compilation.GetTypeByMetadataName(name[..split]) : null;
    var methods = type?.GetMembers(name[(split + 1)..]).OfType<IMethodSymbol>().ToArray();
    if (methods is not [{ DeclaringSyntaxReferences.Length: 1 } entry] ||
        entry.DeclaringSyntaxReferences[0].GetSyntax() is not MethodDeclarationSyntax)
    {
        throw new Unsupported(name, "expected one source method");
    }
    return new Analysis(compilation, Path.GetDirectoryName(projectPath)!, memory, callMode).Analyze(entry);
}

if (check)
{
    Checks.Run(Probe);
    return 0;
}

int result = 0;
foreach (string name in names)
{
    try
    {
        Console.WriteLine(JsonSerializer.Serialize(new { Method = name, Recency = allocation != AllocationMode.Site,
            Allocation = allocation.ToString(), CallMode = mode.ToString(), Graph = Probe(name, allocation, mode) }));
    }
    catch (Unsupported e)
    {
        Console.WriteLine(JsonSerializer.Serialize(new { Method = name, Unsupported = e.Message }));
        result = 1;
    }
}
return result;
