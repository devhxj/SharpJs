#!/usr/bin/env dotnet
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
#:package Acornima@1.9.7
#:property PublishAot=false

using System.Diagnostics;
using System.Formats.Tar;
using System.Text;
using Acornima.Ast;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

// Measure the exact entry scripts checked by SyntaxTest. Execution against both runtimes
// remains part of the test run. This tool never rewrites an expectation.
const string directory = "tests/SharpJs.Compiler.Tests/Translation/Syntax";
var language = new CSharpParseOptions(LanguageVersion.CSharp15);
var parser = new Acornima.Parser();
if (args is not ([] or ["--baseline", _]) || args.Length == 2 && args[1].StartsWith('-'))
    throw new ArgumentException("Usage: measure-syntax.cs [--baseline <git-revision>]");

var current = Read(Directory.EnumerateFiles(directory, "*.cs", SearchOption.AllDirectories)
    .Select(path => (path.Replace('\\', '/'), File.ReadAllText(path))));
var samples = current.Values.ToArray();
Console.WriteLine($"cases={samples.Length} classes={samples.Select(s => s.Class).Distinct().Count()} " +
    $"sources={samples.Select(s => s.Tokens).Distinct().Count()} scripts={samples.Select(s => s.Script).Distinct().Count()} " +
    $"nodes={samples.SelectMany(s => s.Kinds).Distinct().Count()}");
Print("current", samples);
if (args.Length == 0) return;

var baseline = Read(Archive(args[1]));
var common = current.Keys.Intersect(baseline.Keys).Order(StringComparer.Ordinal).ToArray();
var same = common.Where(id => current[id].Source == baseline[id].Source).ToArray();
Console.WriteLine($"baseline={args[1]} added={current.Count - common.Length} removed={baseline.Count - common.Length} " +
    $"changedSource={common.Length - same.Length} identicalSource={same.Length}");
if (same.Length == 0) throw new InvalidDataException("No comparable syntax samples.");
Print("before", same.Select(id => baseline[id]).ToArray());
Print("after", same.Select(id => current[id]).ToArray());
var larger = same.Where(id => current[id].Bytes > baseline[id].Bytes).ToArray();
var smaller = same.Count(id => current[id].Bytes < baseline[id].Bytes);
Console.WriteLine($"smaller={smaller} larger={larger.Length} unchangedSize={same.Length - smaller - larger.Length}");
foreach (var id in larger) Console.WriteLine($"{id} {baseline[id].Bytes} -> {current[id].Bytes}");

static void Print(string label, Sample[] items) =>
    Console.WriteLine($"{label} bytes={items.Sum(s => s.Bytes)} variables={items.Sum(s => s.Variables)} " +
        $"identifierInitializers={items.Sum(s => s.Aliases)} namedImports={items.Sum(s => s.Imports)} " +
        $"mathImul={items.Sum(s => s.Products)}");

Dictionary<string, Sample> Read(IEnumerable<(string Path, string Code)> files)
{
    var result = new Dictionary<string, Sample>(StringComparer.Ordinal);
    foreach (var (path, code) in files)
    {
        var tree = CSharpSyntaxTree.ParseText(code, language).GetRoot();
        if (tree.ContainsDiagnostics) throw new InvalidDataException($"Invalid syntax test file {path}.");
        foreach (var method in tree.DescendantNodes().OfType<MethodDeclarationSyntax>())
        {
            if (!method.AttributeLists.SelectMany(list => list.Attributes).Any(a => a.Name.ToString() == "Fact")) continue;
            var owner = ((ClassDeclarationSyntax)method.Parent!).Identifier.ValueText;
            var id = owner + "." + method.Identifier.ValueText;
            if (method.ExpressionBody?.Expression is not InvocationExpressionSyntax call ||
                call.Expression.ToString() is not ("Check" or "CheckProgram") ||
                call.ArgumentList.Arguments is not [{ Expression: LiteralExpressionSyntax input },
                    { Expression: LiteralExpressionSyntax output }, _, ..])
                throw new InvalidDataException($"Missing source or entry script in {id}.");
            var source = input.Token.ValueText.ReplaceLineEndings("\n");
            var script = output.Token.ValueText.ReplaceLineEndings("\n");
            var unit = call.Expression.ToString() == "Check" ? "class Probe {\n" + source + "\n}" : source;
            var root = CSharpSyntaxTree.ParseText(unit, language).GetRoot();
            if (root.ContainsDiagnostics || string.IsNullOrWhiteSpace(source) || string.IsNullOrWhiteSpace(script))
                throw new InvalidDataException($"Invalid syntax sample {id} in {path}.");
            var tokens = string.Join('\u001f', root.DescendantTokens().Select(t => t.Text));
            var kinds = root.DescendantNodes().Where(n => n is StatementSyntax or ExpressionSyntax or PatternSyntax
                or MemberDeclarationSyntax or QueryClauseSyntax or SelectOrGroupClauseSyntax or TypeParameterConstraintSyntax
                or VariableDesignationSyntax or CollectionElementSyntax or SwitchLabelSyntax or InterpolatedStringContentSyntax)
                .Select(n => n.Kind()).ToHashSet();
            var nodes = Descendants(parser.ParseModule(script)).ToArray();
            var variables = nodes.OfType<VariableDeclarator>().ToArray();
            result.Add(id, new(owner, source, tokens, kinds, script, Encoding.UTF8.GetByteCount(script),
                variables.Length, variables.Count(v => v.Init is Identifier), nodes.OfType<ImportSpecifier>().Count(),
                nodes.OfType<CallExpression>().Count(c => c.Callee is MemberExpression
                    { Computed: false, Object: Identifier { Name: "Math" }, Property: Identifier { Name: "imul" } })));
        }
    }
    if (result.Count == 0) throw new InvalidDataException("No syntax samples found.");
    return result;
}

static IEnumerable<Node> Descendants(Node root)
{
    foreach (var child in root.ChildNodes)
    {
        yield return child;
        foreach (var node in Descendants(child)) yield return node;
    }
}

// A single archive also includes removed tests and leaves the working tree untouched.
static IEnumerable<(string Path, string Code)> Archive(string revision)
{
    using var git = Process.Start(new ProcessStartInfo("git")
    {
        ArgumentList = { "archive", "--format=tar", revision, "--", directory },
        RedirectStandardOutput = true
    })!;
    var output = git.StandardOutput.BaseStream;
    using var reader = new TarReader(output, leaveOpen: true);
    while (reader.GetNextEntry() is { } entry)
    {
        if (entry.DataStream == null || !entry.Name.EndsWith(".cs", StringComparison.Ordinal)) continue;
        using var source = new StreamReader(entry.DataStream, leaveOpen: true);
        yield return (entry.Name, source.ReadToEnd());
    }
    output.CopyTo(Stream.Null);
    git.WaitForExit();
    if (git.ExitCode != 0) throw new InvalidDataException($"Cannot read {directory} from {revision}.");
}

sealed record Sample(string Class, string Source, string Tokens, HashSet<SyntaxKind> Kinds,
    string Script, int Bytes, int Variables, int Aliases, int Imports, int Products);
