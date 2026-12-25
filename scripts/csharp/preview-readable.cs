#!/usr/bin/env dotnet
#:project ../../src/SharpJs.Compiler/SharpJs.Compiler.csproj
#:include ToolingContract.cs
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
#:property PublishAot=false

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using SharpJs.Compiler;
using SharpJs.Compiler.Metadata;
using SharpJs.Tooling;

// Always emit to a separate directory. Review the full module diff before
// accepting changes to checked-in goldens. Mirror TranslationTest.EmitAssembly.
if (args.Length != 1) throw new ArgumentException("Expected a preview directory.");
var output = Path.GetFullPath(args[0]);
if (output.StartsWith(ToolingContract.Corpus.Root + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
    throw new ArgumentException("The preview directory must be outside tests/corpus.");
var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
    .Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries)
    .Where(p => Path.GetDirectoryName(p) == Path.TrimEndingDirectorySeparator(AssemblySet.FrameworkDirectory))
    .Append(typeof(SharpJs.Web.ESModuleAttribute).Assembly.Location)
    .Append(typeof(SharpJs.Runtime.RuntimeModule).Assembly.Location)
    .Distinct(StringComparer.Ordinal).Select(p => MetadataReference.CreateFromFile(p)).ToArray();
var sources = new[] {
    ("async-delegates-generics", "AsyncOrder.cs"),
    ("readable-structures", "ReadableStructures.cs"),
    ("high-level", "HighLevel.cs"),
    ("suspension", "Suspension.cs"),
    ("m12-types", "TypeScenarios.cs"),
    ("m13-composition", "Composition.cs"),
    ("m11-semantics", "Scenarios.cs"),
    ("m11-semantics", "AsyncInterfaces.cs")
};
foreach (var (name, file) in sources)
{
    var folder = Directory.CreateDirectory(Path.Combine(output, name, Path.GetFileNameWithoutExtension(file)));
    var path = Path.Combine(folder.FullName, "Example.dll");
    var source = File.ReadAllText(ToolingContract.Corpus.SourcePath(name, file));
    var tree = CSharpSyntaxTree.ParseText(source, new CSharpParseOptions(LanguageVersion.CSharp15),
        path: "Example0.cs", encoding: System.Text.Encoding.UTF8);
    var compilation = CSharpCompilation.Create("Example", [tree], references,
        new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary,
            optimizationLevel: OptimizationLevel.Release, deterministic: true));
    using (var stream = File.Create(path))
    {
        var emitted = compilation.Emit(stream);
        if (!emitted.Success) throw new InvalidOperationException(string.Join("\n", emitted.Diagnostics));
    }
    using var set = AssemblySet.Open(path, ToolingContract.Corpus.SearchDirectories(path, AssemblySet.FrameworkDirectory));
    var result = SharpJsCompiler.Compile(set);
    if (!result.Success)
    {
        Console.Error.WriteLine($"{name} failed\n{string.Join("\n", result.Diagnostics)}");
        Environment.ExitCode = 1;
        continue;
    }
    result.WriteTo(folder.FullName);
    foreach (var asset in result.Files) Console.WriteLine($"{name}/{asset.RelativePath}");
}
