#!/usr/bin/env dotnet
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
#:property PublishAot=false
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

// 只检查直接决定语义的文本。签名声明、诊断消息、注释和模板正文均不参与。
// 不跟踪别名或分析数据流。经过变量、动态拼接或跨方法传递的判断仍要求人工评审。
if (args.Length > 1) throw new ArgumentException("Usage: audit-contracts.cs [src]");
var root = Path.GetFullPath(args.Length == 0 ? "src" : args[0]);
int files = 0, violations = 0, boundary = 0, scope = 0;
CheckDetector();
foreach (var file in Sources(root).Order(StringComparer.Ordinal))
{
    var path = Path.GetRelativePath(root, file).Replace('\\', '/');
    if (path.StartsWith("SharpJs.Web/webidl/generate/", StringComparison.Ordinal)) continue;
    var tree = CSharpSyntaxTree.ParseText(File.ReadAllText(file), new CSharpParseOptions(LanguageVersion.Preview), path);
    files++;
    foreach (var (node, reason, value) in Inspect(tree.GetRoot()))
    {
        // 只有签名形状解码器可以解释 ILAsm 的非命名类型后缀。
        if (path == "SharpJs.Compiler/Metadata/TypeShapeInfo.cs" && reason == "Display" &&
            node is InvocationExpressionSyntax && value is "[]" or "&" or "*" or "method ")
        {
            boundary++;
            continue;
        }
        // 核心库与门面按程序集简单名和公钥共同识别。限制到具体判断、声明位置和协议值。
        if (reason == "framework" && path == "SharpJs.Compiler/Metadata/FrameworkAssembly.cs" &&
            node.FirstAncestorOrSelf<MethodDeclarationSyntax>()?.Identifier.ValueText == "IsCore" &&
            value is "System.Private.CoreLib" or "System.Runtime")
        {
            scope++;
            continue;
        }
        Console.WriteLine($"{path}:{tree.GetLineSpan(node.Span).StartLinePosition.Line + 1} [{reason}] {node}");
        violations++;
    }
}
if (files == 0) throw new InvalidOperationException("No production source files found.");
Console.WriteLine($"files={files} shapeSyntax={boundary} assemblyScope={scope} violations={violations}");
return violations == 0 ? 0 : 1;

static IEnumerable<(SyntaxNode Node, string Reason, string? Value)> Inspect(SyntaxNode root)
{
    foreach (var node in root.DescendantNodes())
    {
        if (node is InvocationExpressionSyntax { Expression: MemberAccessExpressionSyntax member } call)
        {
            var name = member.Name.Identifier.ValueText;
            var arguments = call.ArgumentList.Arguments;
            if (name is "StartsWith" or "EndsWith" or "Contains")
            {
                var value = (arguments.FirstOrDefault()?.Expression as LiteralExpressionSyntax)?.Token.ValueText;
                if (Reason(member.Expression, value) is { } reason) yield return (call, reason, value);
            }
            else if (name == "Equals")
            {
                foreach (var argument in arguments)
                {
                    if (argument.Expression is not LiteralExpressionSyntax { Token.Value: string literal }) continue;
                    var suspect = Reason(member.Expression, literal) ??
                        arguments.Select(a => Reason(a.Expression, literal)).FirstOrDefault(s => s != null);
                    if (suspect != null) yield return (call, suspect, literal);
                }
            }
            continue;
        }
        if (node is not LiteralExpressionSyntax { Token.Value: string text } token) continue;

        // 只沿模式和括号向上走，不能把 switch 分支的返回值当成判断条件。
        SyntaxNode test = token;
        while (test.Parent is ParenthesizedExpressionSyntax or ConstantPatternSyntax or
            UnaryPatternSyntax or BinaryPatternSyntax or ParenthesizedPatternSyntax)
            test = test.Parent;
        ExpressionSyntax? operand = test.Parent switch
        {
            BinaryExpressionSyntax binary when binary.IsKind(SyntaxKind.EqualsExpression) ||
                binary.IsKind(SyntaxKind.NotEqualsExpression) => binary.Left == test ? binary.Right : binary.Left,
            IsPatternExpressionSyntax expression => expression.Expression,
            SubpatternSyntax sub => sub.ExpressionColon?.Expression,
            SwitchExpressionArmSyntax { Parent: SwitchExpressionSyntax expression } arm when arm.Pattern == test =>
                expression.GoverningExpression,
            CaseSwitchLabelSyntax or CasePatternSwitchLabelSyntax =>
                test.FirstAncestorOrSelf<SwitchStatementSyntax>()?.Expression,
            _ => null
        };
        if (operand != null && Reason(operand, text) is { } kind)
            yield return (token, kind, text);
    }

    static string? Reason(ExpressionSyntax expression, string? text)
    {
        if (expression is MemberAccessExpressionSyntax
            {
                Expression: InvocationExpressionSyntax { Expression: MemberAccessExpressionSyntax { Name.Identifier.ValueText: "GetType" } },
                Name.Identifier.ValueText: "Name" or "FullName"
            }) return "runtime-type-name";
        var selector = expression switch
        {
            MemberAccessExpressionSyntax access => access.Name.Identifier.ValueText,
            MemberBindingExpressionSyntax binding => binding.Name.Identifier.ValueText,
            IdentifierNameSyntax property when property.Parent is BaseExpressionColonSyntax => property.Identifier.ValueText,
            _ => null
        };
        return selector switch
        {
            "Display" or "FullSignature" or "DefinitionName" or "FullName" => selector,
            _ when text?.StartsWith("op_", StringComparison.Ordinal) == true => "operator",
            _ when text?.Contains("::", StringComparison.Ordinal) == true => "member",
            _ when text?.StartsWith("System.", StringComparison.Ordinal) == true => "framework",
            _ => null
        };
    }
}

// 验证主动拒绝的语法与相邻合法写法，避免扫描器在 Roslyn 变更后静默少报。
static void CheckDetector()
{
    const string sample = """
        class Contract
        {
            bool Test(dynamic t, string name) =>
                "System.Int32" == name || t.Display != "int32" || t.DefinitionName.Contains("T") ||
                name is not ("System.Action" or "System.Func") || t is { ReturnType.Display: "void" } ||
                string.Equals(t.FullSignature, "M") || t.GetType().Name is "Hidden" ||
                t.Signature.StartsWith("A::") || name.StartsWith("op_");
            string Label(string name) => name switch { "System.Object" => "System.Element", _ => "System.String" };
            int Code(string name) { switch (name) { case "System.Int64": return 1; } return 0; }
            // System.Boolean
            const string Declaration = "instance System.String System.String::ToString()";
            bool Allowed(dynamic t) => t.DefinitionName == typeof(string).FullName;
        }
        """;
    string[] expected = ["framework", "Display", "DefinitionName", "framework", "framework", "Display",
        "FullSignature", "runtime-type-name", "member", "operator", "framework", "framework"];
    var actual = Inspect(CSharpSyntaxTree.ParseText(sample).GetRoot()).Select(hit => hit.Reason).ToArray();
    if (!actual.SequenceEqual(expected))
        throw new InvalidOperationException($"Contract audit self-check failed: {string.Join(", ", actual)}.");
}

static IEnumerable<string> Sources(string directory)
{
    foreach (var file in Directory.EnumerateFiles(directory, "*.cs"))
        if (!file.EndsWith(".g.cs", StringComparison.Ordinal)) yield return file;
    foreach (var child in Directory.EnumerateDirectories(directory))
        if (Path.GetFileName(child) is not ("bin" or "obj" or "node_modules"))
            foreach (var file in Sources(child)) yield return file;
}
