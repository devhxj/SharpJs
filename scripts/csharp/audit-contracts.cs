#!/usr/bin/env dotnet
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
#:property PublishAot=false
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

// 只审查生产源码中的直接片段匹配。语法树能排除注释、模板正文与规范签名常量。
// 变量经过别名传递、动态组装字符串、分散的相等判断仍须按 M16 规则清单评审。
if (args.Length > 1) throw new ArgumentException("Usage: audit-contracts.cs [src]");
var root = Path.GetFullPath(args.Length == 0 ? "src" : args[0]);
int files = 0, violations = 0, boundary = 0;
foreach (var file in Sources(root).Order(StringComparer.Ordinal))
{
    var path = Path.GetRelativePath(root, file).Replace('\\', '/');
    if (path.StartsWith("SharpJs.Web/webidl/generate/", StringComparison.Ordinal)) continue;
    var tree = CSharpSyntaxTree.ParseText(File.ReadAllText(file), new CSharpParseOptions(LanguageVersion.Preview), path);
    files++;
    foreach (var call in tree.GetRoot().DescendantNodes().OfType<InvocationExpressionSyntax>())
    {
        if (call.Expression is not MemberAccessExpressionSyntax member ||
            member.Name.Identifier.ValueText is not ("StartsWith" or "EndsWith" or "Contains")) continue;
        var receiver = (member.Expression as MemberAccessExpressionSyntax)?.Name.Identifier.ValueText;
        var literal = (call.ArgumentList.Arguments.FirstOrDefault()?.Expression as LiteralExpressionSyntax)?.Token.ValueText;
        string? reason = receiver switch
        {
            "Display" or "FullSignature" or "DefinitionName" => receiver,
            _ when literal?.StartsWith("op_", StringComparison.Ordinal) == true => "operator",
            _ when literal?.Contains("::", StringComparison.Ordinal) == true => "member",
            _ when literal?.StartsWith("System.", StringComparison.Ordinal) == true => "framework",
            _ => null
        };
        if (reason == null) continue;

        // TypeNameFormatter 对非命名类型使用 ILAsm 外形。只有形状解码器能解释相应的语法。
        if (path == "SharpJs.Compiler/Metadata/TypeShapeInfo.cs" && reason == "Display" &&
            literal is "[]" or "&" or "*" or "method ")
        {
            boundary++;
            continue;
        }
        Console.WriteLine($"{path}:{tree.GetLineSpan(call.Span).StartLinePosition.Line + 1} [{reason}] {call}");
        violations++;
    }
}
if (files == 0) throw new InvalidOperationException("No production source files found.");
Console.WriteLine($"files={files} shapeSyntax={boundary} violations={violations}");
return violations == 0 ? 0 : 1;

static IEnumerable<string> Sources(string directory)
{
    foreach (var file in Directory.EnumerateFiles(directory, "*.cs"))
        if (!file.EndsWith(".g.cs", StringComparison.Ordinal)) yield return file;
    foreach (var child in Directory.EnumerateDirectories(directory))
        if (Path.GetFileName(child) is not ("bin" or "obj" or "node_modules"))
            foreach (var file in Sources(child)) yield return file;
}
