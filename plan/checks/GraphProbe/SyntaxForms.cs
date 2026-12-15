using System.Collections;
using System.Reflection;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace GraphProbe;

internal static class SyntaxForms
{
    // C# exposes syntactic child properties even for productions that the
    // compiler rejects. Keep these probes separate from the positive corpus.
    private static readonly Dictionary<string, string> Probes = new()
    {
        ["AnonymousMethodExpression.ExpressionBody"] = "class C { Func<int> F = delegate() => 42; }",
        ["Block.AttributeLists"] = "[A] { }",
        ["BreakStatement.AttributeLists"] = "while (true) { [A] break; }",
        ["CheckedStatement.AttributeLists"] = "[A] checked { }",
        ["ContinueStatement.AttributeLists"] = "while (true) { [A] continue; }",
        ["DoStatement.AttributeLists"] = "[A] do { } while (false);",
        ["EmptyStatement.AttributeLists"] = "[A] ;",
        ["EnumMemberDeclaration.Modifiers"] = "enum E { public A }",
        ["EventDeclaration.SemicolonToken"] = "class C { public event Action X { add { } remove { } }; }",
        ["ExpressionStatement.AttributeLists"] = "[A] Console.WriteLine();",
        ["ExtensionBlockDeclaration.Identifier"] = "static class C { extension Named(int x) { public int P => x; } }",
        ["ExtensionBlockDeclaration.BaseList"] = "static class C { extension(int x) : IDisposable { public int P => x; } }",
        ["ExtensionBlockDeclaration.AttributeLists"] = "static class C { [A] extension(int x) { public int P => x; } }",
        ["ExtensionBlockDeclaration.Modifiers"] = "static class C { public extension(int x) { public int P => x; } }",
        ["FileScopedNamespaceDeclaration.AttributeLists"] = "[A] namespace N;",
        ["FileScopedNamespaceDeclaration.Modifiers"] = "public namespace N;",
        ["FixedStatement.AttributeLists"] = "unsafe { int[] a = [1]; [A] fixed (int* p = a) { } }",
        ["ForEachStatement.AttributeLists"] = "[A] foreach (int x in new[] { 1 }) { }",
        ["ForEachVariableStatement.AttributeLists"] = "[A] foreach (var (a,b) in new[] { (1,2) }) { }",
        ["ForStatement.AttributeLists"] = "[A] for (;;) { break; }",
        ["FunctionPointerParameter.AttributeLists"] = "unsafe class C { public delegate*<[A] int, void> P; }",
        ["GlobalStatement.AttributeLists"] = "[A] Console.WriteLine();",
        ["GlobalStatement.Modifiers"] = "public Console.WriteLine();",
        ["GotoStatement.AttributeLists"] = "[A] goto target; target: ;",
        ["IfStatement.AttributeLists"] = "[A] if (true) { }",
        ["InterfaceDeclaration.ParameterList"] = "interface I(int value) { }",
        ["LabeledStatement.AttributeLists"] = "[A] label: ;",
        ["LocalDeclarationStatement.AttributeLists"] = "[A] int n = 1;",
        ["LockStatement.AttributeLists"] = "[A] lock(new object()) { }",
        ["NamespaceDeclaration.AttributeLists"] = "[A] namespace N { }",
        ["NamespaceDeclaration.Modifiers"] = "public namespace N { }",
        ["ReturnStatement.AttributeLists"] = "[A] return;",
        ["SimpleLambdaExpression.AttributeLists"] = "class C { Func<int, int> F = [A] x => x; }",
        ["SwitchStatement.AttributeLists"] = "[A] switch (1) { case 1: break; }",
        ["ThrowStatement.AttributeLists"] = "[A] throw new Exception();",
        ["TryStatement.AttributeLists"] = "[A] try { } finally { }",
        ["UnsafeStatement.AttributeLists"] = "[A] unsafe { }",
        ["UsingStatement.AttributeLists"] = "[A] using (new System.IO.MemoryStream()) { }",
        ["WhileStatement.AttributeLists"] = "[A] while (false) { }",
        ["YieldStatement.AttributeLists"] = "class C { System.Collections.IEnumerable M() { [A] yield break; } }"
    };

    public static List<string> Inspect(CSharpCompilation compilation,
        IReadOnlyDictionary<string, SyntaxTree> sources, out int observed)
    {
        observed = 0;
        List<string> evidence = [];
        var files = sources.ToDictionary(pair => pair.Value, pair => pair.Key);
        var groups = sources.OrderBy(pair => pair.Key, StringComparer.Ordinal)
            .SelectMany(pair => pair.Value.GetRoot().DescendantNodesAndSelf(descendIntoTrivia: true))
            .GroupBy(n => n.GetType()).OrderBy(g => g.Key.Name, StringComparer.Ordinal);
        HashSet<string> untested = [.. Probes.Keys];
        var options = new CSharpParseOptions(LanguageVersion.CSharp15);
        var attributes = CSharpSyntaxTree.ParseText(
            "global using System; class AAttribute : Attribute { }", options);
        var baseline = compilation.RemoveAllSyntaxTrees().AddSyntaxTrees(attributes);
        foreach (var group in groups)
        {
            foreach (var child in group.Key.GetProperties(BindingFlags.Instance | BindingFlags.Public)
                .Where(IsChild).OrderBy(p => p.Name, StringComparer.Ordinal))
            {
                string name = group.Key.Name[..^"Syntax".Length] + "." + child.Name;
                var example = group.FirstOrDefault(n => Present(child.GetValue(n)));
                if (example != null)
                {
                    observed++;
                    int line = example.GetLocation().GetLineSpan().StartLinePosition.Line + 1;
                    evidence.Add($"变体\t{name}\t项目\t{files[example.SyntaxTree]}:{line}");
                    continue;
                }
                if (!untested.Remove(name))
                {
                    throw new InvalidOperationException("Missing child example: " + name);
                }
                var tree = CSharpSyntaxTree.ParseText(Probes[name], options);
                var kind = tree.GetRoot().ChildNodes().Any(n => n.IsKind(SyntaxKind.GlobalStatement))
                    ? OutputKind.ConsoleApplication : OutputKind.DynamicallyLinkedLibrary;
                var errors = baseline.WithOptions(baseline.Options.WithOutputKind(kind)).AddSyntaxTrees(tree)
                    .GetDiagnostics().Where(d => d.DefaultSeverity == DiagnosticSeverity.Error && d.Location.SourceTree == tree)
                    .Select(d => d.Id).Distinct().Order(StringComparer.Ordinal).ToArray();
                if (errors.Length == 0)
                {
                    throw new InvalidOperationException("Move this form to the positive corpus: " + name);
                }
                evidence.Add($"变体\t{name}\t{string.Join(",", errors)}\t{Probes[name]}");
            }
        }
        if (untested.Count > 0)
        {
            throw new InvalidOperationException("Stale negative probes: " + string.Join(", ", untested));
        }
        return evidence;
    }

    private static bool IsChild(PropertyInfo property)
    {
        Type type = property.PropertyType;
        return property.DeclaringType != typeof(SyntaxNode) && property.DeclaringType != typeof(CSharpSyntaxNode) &&
            !property.IsDefined(typeof(ObsoleteAttribute)) &&
            (type.IsSubclassOf(typeof(SyntaxNode)) || type == typeof(SyntaxToken) || type == typeof(SyntaxTokenList) ||
             type.IsGenericType && (type.GetGenericTypeDefinition() == typeof(SyntaxList<>) ||
                 type.GetGenericTypeDefinition() == typeof(SeparatedSyntaxList<>)));
    }

    private static bool Present(object? value) => value switch
    {
        SyntaxToken token => token.RawKind != 0 && !token.IsMissing,
        SyntaxNode node => !node.IsMissing,
        IEnumerable items => items.Cast<object>().Any(),
        _ => false
    };
}
