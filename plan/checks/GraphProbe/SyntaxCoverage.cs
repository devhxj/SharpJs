using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using System.Reflection;

namespace GraphProbe;

internal static class SyntaxCoverage
{
    private sealed record Evidence(string Stage, string Location);

    public static int Check(string directory, CSharpCompilation main, CSharpCompilation legacy, bool inventory)
    {
        Dictionary<SyntaxKind, Evidence> kinds = [];
        Dictionary<string, SyntaxTree> sources = [];
        List<string> methods = [];
        int accepted = 0;
        foreach (var compilation in new[] { main, legacy })
        {
            if (compilation.LanguageVersion != LanguageVersion.CSharp15)
            {
                throw new InvalidOperationException($"Expected C# 15, got {compilation.LanguageVersion}");
            }
            var emit = compilation.Emit(Stream.Null);
            if (!emit.Success)
            {
                throw new InvalidOperationException(string.Join("\n", emit.Diagnostics));
            }
            foreach (var tree in compilation.SyntaxTrees.OrderBy(t => t.FilePath, StringComparer.Ordinal))
            {
                string file = Path.GetRelativePath(directory, tree.FilePath).Replace('\\', '/');
                if (file.Contains('/') && file != "../LegacyInterface/Legacy.cs")
                {
                    continue; // Exclude generated SDK files.
                }
                Collect(tree, "项目", file);
                sources.Add(file, tree);
                var model = compilation.GetSemanticModel(tree);
                foreach (var invocation in tree.GetRoot().DescendantNodes().OfType<InvocationExpressionSyntax>())
                {
                    if (invocation.Expression is IdentifierNameSyntax { Identifier.ValueText: "nameof" } &&
                        model.GetOperation(invocation) is INameOfOperation)
                    {
                        kinds.TryAdd(SyntaxKind.NameOfKeyword, new("绑定", At(file, invocation.GetLocation())));
                    }
                }
                foreach (var text in tree.GetRoot().DescendantNodes().OfType<InterpolatedStringExpressionSyntax>())
                {
                    if (SyntaxFactory.ParseTokens(text.ToString()).First().IsKind(SyntaxKind.InterpolatedStringToken))
                    {
                        kinds.TryAdd(SyntaxKind.InterpolatedStringToken, new("词法", At(file, text.GetLocation())));
                    }
                }
                foreach (var syntax in tree.GetRoot().DescendantNodes().OfType<MethodDeclarationSyntax>())
                {
                    var symbol = model.GetDeclaredSymbol(syntax) ?? throw new InvalidOperationException(file);
                    string method = symbol.ToDisplayString();
                    string result;
                    try
                    {
                        var report = new Analysis(compilation, directory, AllocationMode.Recent, CallMode.Refined).Analyze(symbol);
                        result = $"图 {report.Exits.Length} 正常 {report.Throws.Length} 异常";
                        accepted++;
                    }
                    catch (Unsupported reason)
                    {
                        result = "拒绝 " + reason.Message.Replace('\\', '/');
                    }
                    methods.Add($"方法\t{method}\t{result}\t{At(file, syntax.GetLocation())}");
                }
            }
        }

        int features = CheckFeatures(directory, sources);
        // Supplemental inputs are never included as successes in the compiled corpus.
        Parse("脚本", "Script", "#r \"a.dll\"\n#load \"b.csx\"\n1+1", [], SourceCodeKind.Script);
        Parse("文件指令", "FileApp", "#!/usr/bin/env dotnet\n#:property LangVersion=15.0\nConsole.WriteLine(42);",
            ["CS9314", "CS9298"]);
        Parse("诊断", "Directives", "#error stop\n#warning warn\n#unknown\n", ["CS1029", "CS1030", "CS1024"]);
        Parse("诊断", "Token", "\\ $ @", ["CS1056", "CS1646"]);
        Parse("诊断", "Conflict", "<<<<<<< HEAD\n=======\n>>>>>>> branch\n", ["CS8300"]);
        Parse("诊断", "Incomplete", "class C { int P { have; } public static }", ["CS1014", "CS1519"]);

        const string preview = "class C { int P => unsafe(42); safe int M() => 3; }";
        Parse("预览", "UnsafeEvolution", preview, []);
        CheckVersion(main, preview, LanguageVersion.CSharp15, "CS8652");
        CheckVersion(main, preview, LanguageVersion.Preview, null);
        // The syntax tree alone cannot identify this error.
        CheckVersion(main, "class C { int M() => \"x\"; }", LanguageVersion.CSharp15, "CS0029");
        CheckVersion(legacy, "public interface I { public static int Answer() => 42; }",
            LanguageVersion.CSharp14, "CS9327");
        CheckVersion(legacy, "public interface I { public static int Answer() => 42; }",
            LanguageVersion.CSharp15, null);
        foreach (var code in new[]
        {
            "public union U(int, string);",
            "public closed class Shape; public sealed class Square : Shape;",
            "public static class E { extension(string s) { public char this[uint i] => s[(int)i]; } }",
            "class C { void M() { outer: while (true) { break outer; } } }",
            "class C { void M(bool b) { outer: while (b) { continue outer; } } }",
            "class C { System.Collections.Generic.List<int> P => [with(capacity: 4), 42]; }"
        })
        {
            CheckVersion(main, code, LanguageVersion.CSharp14, code.StartsWith("public union", StringComparison.Ordinal)
                ? "CS1001" : "CS9327");
            CheckVersion(main, code, LanguageVersion.CSharp15, null);
        }

        // Keep explicit exceptions small. New compiler kinds must fail closed.
        kinds.Add(SyntaxKind.None, new("非源码", "无种类哨兵"));
        kinds.Add(SyntaxKind.List, new("非源码", "内部列表"));
        kinds.Add(SyntaxKind.DollarToken, new("非独立词元", "插值开始符的一部分，单独出现见 Token"));
        kinds.Add(SyntaxKind.BackslashToken, new("非独立词元", "转义的一部分，单独出现见 Token"));
        kinds.Add(SyntaxKind.RazorContentToken, new("非源码", "Razor 宿主内容"));
        var all = Enum.GetValues<SyntaxKind>();
        var missing = all.Except(kinds.Keys).ToArray();
        if (missing.Length > 0)
        {
            Console.Error.WriteLine("Missing kinds: " + string.Join(", ", missing));
            return 1;
        }
        var forms = SyntaxForms.Inspect(main, sources, out int observed);
        var lines = new[] { "类别\t名称\t结果\t证据" }.Concat(all.Select(k =>
            $"语法\t{k}\t{kinds[k].Stage}\t{kinds[k].Location}")).Concat(forms).Concat(methods).ToArray();
        if (inventory)
        {
            foreach (string line in lines)
            {
                Console.WriteLine(line);
            }
            return 0;
        }
        var expected = File.ReadAllLines(Path.Combine(directory, "Coverage.tsv"));
        if (!expected.SequenceEqual(lines))
        {
            foreach (var line in expected.Except(lines).Take(10)) Console.Error.WriteLine("- " + line);
            foreach (var line in lines.Except(expected).Take(10)) Console.Error.WriteLine("+ " + line);
            Console.Error.WriteLine("Coverage differs from Coverage.tsv. Review --inventory before updating it.");
            return 1;
        }
        Console.WriteLine($"C# 15 PASS: {all.Length} kinds accounted for, {kinds.Count(k => k.Value.Stage == "项目")} in compiled syntax trees");
        Console.WriteLine($"Versions PASS: {features} feature anchors, 7 C# 14/15 comparisons, preview boundary and diagnostic cases");
        Console.WriteLine($"Forms PASS: {observed} observed child properties and {forms.Count - observed} negative probes");
        Console.WriteLine($"Graph survey: {accepted} analyzed, {methods.Count - accepted} rejected, {methods.Count} method declarations");
        return 0;

        static string At(string name, Location location) =>
            $"{name}:{location.GetLineSpan().StartLinePosition.Line + 1}";

        void Collect(SyntaxTree tree, string stage, string name)
        {
            var root = tree.GetRoot();
            foreach (var item in root.DescendantNodesAndTokensAndSelf(descendIntoTrivia: true))
            {
                if (!item.IsMissing && !kinds.ContainsKey(item.Kind()))
                {
                    kinds.Add(item.Kind(), new(stage, At(name, item.GetLocation()!)));
                }
            }
            foreach (var trivia in root.DescendantTrivia(descendIntoTrivia: true))
            {
                if (!kinds.ContainsKey(trivia.Kind()))
                {
                    kinds.Add(trivia.Kind(), new(stage, At(name, trivia.GetLocation())));
                }
            }
        }

        void Parse(string stage, string name, string source, string[] ids, SourceCodeKind mode = SourceCodeKind.Regular)
        {
            var tree = CSharpSyntaxTree.ParseText(source,
                new CSharpParseOptions(LanguageVersion.CSharp15, DocumentationMode.Diagnose, mode));
            var actual = tree.GetDiagnostics().Select(d => d.Id).ToHashSet();
            if (!actual.SetEquals(ids))
            {
                throw new InvalidOperationException($"{name}: {string.Join(", ", actual)}");
            }
            Collect(tree, stage, name);
        }
    }

    // Test-only cross-check for the pinned Roslyn build. The compiler does not
    // expose a public list of feature gates. A changed contract requires review.
    private static int CheckFeatures(string directory, Dictionary<string, SyntaxTree> sources)
    {
        var assembly = typeof(SyntaxKind).Assembly;
        var ids = assembly.GetType("Microsoft.CodeAnalysis.CSharp.MessageID", throwOnError: true)!;
        var lookup = assembly.GetType("Microsoft.CodeAnalysis.CSharp.MessageIDExtensions", throwOnError: true)!
            .GetMethod("RequiredVersion", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic,
                [ids]) ?? throw new MissingMethodException("RequiredVersion");
        Dictionary<string, string> expected = [];
        foreach (var id in Enum.GetValues(ids))
        {
            try
            {
                var version = (LanguageVersion)lookup.Invoke(null, [id])!;
                if (version != LanguageVersion.Preview)
                {
                    expected.Add(id.ToString()!, version.ToString());
                }
            }
            catch (TargetInvocationException error) when (error.InnerException is InvalidOperationException)
            {
                // Message identifiers without a language version.
            }
        }
        int count = expected.Count;
        foreach (string line in File.ReadLines(Path.Combine(directory, "Features.tsv")).Skip(1))
        {
            var fields = line.Split('\t');
            if (fields.Length != 4)
            {
                throw new InvalidDataException("Malformed feature row: " + line);
            }
            var location = fields[2].Split(':');
            if (location.Length != 2 || !int.TryParse(location[1], out int number) || number < 1 ||
                !expected.Remove(fields[1], out string? version) || version != fields[0] ||
                !sources.TryGetValue(location[0], out var tree) ||
                number > tree.GetText().Lines.Count || tree.GetText().Lines[number - 1].ToString().Trim() != fields[3])
            {
                throw new InvalidOperationException("Feature evidence changed: " + line);
            }
        }
        if (expected.Count != 0)
        {
            throw new InvalidOperationException("Missing feature anchors: " + string.Join(", ", expected.Keys));
        }
        return count;
    }

    private static void CheckVersion(CSharpCompilation project, string source, LanguageVersion version, string? expected)
    {
        var tree = CSharpSyntaxTree.ParseText(source, new CSharpParseOptions(version));
        var compilation = project.RemoveAllSyntaxTrees().WithOptions(
            project.Options.WithOutputKind(OutputKind.DynamicallyLinkedLibrary)).AddSyntaxTrees(tree);
        var errors = compilation.GetDiagnostics().Where(d => d.Severity == DiagnosticSeverity.Error).ToArray();
        if (expected == null ? errors.Length != 0 : !errors.Any(e => e.Id == expected))
        {
            throw new InvalidOperationException($"{version} expected {expected ?? "success"} for {source}\n" +
                string.Join("\n", errors.Select(d => d.ToString())));
        }
    }
}
