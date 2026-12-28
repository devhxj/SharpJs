#:package Microsoft.CodeAnalysis.CSharp@5.12.0
#:property PublishAot=false
using System.Security.Cryptography;
using System.Text.Json;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

// Run from the SharpJs repository root. The lock makes source updates reviewable.
if (args is not ["--check" or "--write", var internalDirectory])
    throw new ArgumentException("Expected --check|--write <Jazor/src/ECMAScript/internal>.");

var sourceRoot = Directory.GetParent(Path.GetFullPath(internalDirectory))!.FullName;
var adaptations = JsonSerializer.Deserialize<Adaptations>(File.ReadAllText("scripts/csharp/ecmascript-adaptations.json"),
    new JsonSerializerOptions { AllowDuplicateProperties = false }) ?? throw new InvalidDataException("Missing ECMAScript adaptations.");
var pins = new Dictionary<string, string>(StringComparer.Ordinal)
{
    ["Global.cs"] = "2b51680c20143015878fd1fc317473b28e20a19b9e8a27ada624cbcadfb13722",
    ["False.cs"] = "bbabb02f86a79deb7bed3ca773e44e3eebb8a3cc9eeb60f879a5a6a750a94f16",
    ["NullableValue.cs"] = "5effca48b036f562c4d4f6d497f556f1c540368c3bafee7eb48e0caedc76e7da",
    ["True.cs"] = "a54cf116103b1d7548e27d77a6536c87bb0d84904d905f6da8f31f101ec51045",
    ["internal/Array.cs"] = "4dbc2a9b52ec8d5a34207e8bad849eefaf776fe6640cf0e4fd2f6fd470d325cc",
    ["internal/ArrayBuffer.cs"] = "b0527e822f07f774de259b78bd063b3685dee5f855bb164b362bb33e7882d75f",
    ["internal/Atomics.cs"] = "046f688a101b358da4fa211ae2c9459fb10c8b086ecf2fefb3499a08d246411a",
    ["internal/BigInt.cs"] = "b1d4f067072a5a44692487f9bf5d2c88d8f32d21a15ec2d88fa9f4316b40be5f",
    ["internal/BrowserPropertyExtensions.cs"] = "15d593b382d4702512b8a933e7603c471053631240c910d41a8fe9fa85dece76",
    ["internal/Console.cs"] = "0d4a9aa58d86db9a32f13efed2b104336e0b413f248ff986f0d7342ffe0d807a",
    ["internal/Date.cs"] = "d5949210bd0424a7f69163d341462209b785bec8d785cf02f93d82c94efbef29",
    ["internal/DisposableStack.cs"] = "f8140d3814ae513508a0f9223d59e3c14b837893110cb4f6427b3dd90f6fc6c2",
    ["internal/Error.cs"] = "37f11cd2c56165d0cfa19d54640f43ce79c749e486f66b42eabb06f2ac834274",
    ["internal/EventType.cs"] = "a30c562a82a4f65ea6cc5aa418d8f8d7b33ee70999d00a9355bbeced7d6cdf1b",
    ["internal/FinalizationRegistry.cs"] = "cdad21fe804abf89d198baaa44b0d9823a572837598e99f33d3655fd25aa6004",
    ["internal/Intl.cs"] = "dc4b87225a112be30c1fb19f0185e94a97d009f4c127444bd4db3bd38139797d",
    ["internal/JSON.cs"] = "b46d5480e037127f9f22e23a6b8f3e309d33680b2d9795ac7a9f01dfd0a5df1f",
    ["internal/Map.cs"] = "76504b2010610eee8ce2dab2ca4597d15e47389f6bd520ea1801059e0dc859e5",
    ["internal/Math.cs"] = "622e875700d6095edd4d7fbae37901c0f3fe341d515f30155c8bba7fbe2a53d9",
    ["internal/Number.cs"] = "8b3ae7ff782ce7b0d38a897213a1b4a518eb838ced3d65afad3ad590baa0ec8d",
    ["internal/Object.cs"] = "bf3e547155a4b41c90b02385812289a9a9f4267f80aee4e2f6b0ef7dd5fbcbba",
    ["internal/Promise.cs"] = "68a2af51286a45e949f73432d8b7217e3f6d050d49adb50383de25046624b261",
    ["internal/Property.cs"] = "44863bc3c31e4dc04085eb55d4a8c75c24c6dcedf511a794809fb2fc87f6095d",
    ["internal/Proxy.cs"] = "b25d6b5ea102026daa90a9291607a8634e39a2acc09d7b30dc3a67dd6b20be51",
    ["internal/Reflect.cs"] = "bcc8bef164a2bc64304ec58937667c648aa922527e5c725cf563b4b42ea38381",
    ["internal/RegExp.cs"] = "636ba8ea269caf34b5ca9502b554de0d7bd36f2cc75e31ea201252d18858392b",
    ["internal/RegExpResult.cs"] = "5d66e8f6889f27a524c0c435adc79e7f2117bef2798c06d80add70b981023f0f",
    ["internal/Set.cs"] = "3cbf3e99d90f48541e86dfbd5c23ac10cc60c51d058f090515f76ae7d4fa239f",
    ["internal/String.cs"] = "36bebb987331e55891019e10de833538dd5746e69e0f871d7094d7b174ac0207",
    ["internal/Symbol.cs"] = "1c7c745a81dd512b14359df2b38baa47251a9aa5690da307645f25107ff86524",
    ["internal/UnionTypes.cs"] = "e43187dbc76f7cadc3c082398aed1ce998bf54c74940ea4ae11a19c6e67b9e17",
    ["internal/UnknownValue.cs"] = "c18e81b1cd019ab7b8b5a680e5ba8d2336ba1fbcc8909e5367546437546c15a2",
    ["internal/WeakRef.cs"] = "da2c7e13b870a9a4aa03f4819c907ed6004848b6c3e99ccd90dfec12561f17ce",
    ["internal/WindowProxy.cs"] = "7158b6db2585ea035f9d87c1d90426bf9071bd46d8f6f2e94eb8c176e673ff93",
};

var outputs = new Dictionary<string, string>(StringComparer.Ordinal);
var enumTokens = new Dictionary<string, string[]>(StringComparer.Ordinal);
foreach (var (relativePath, expectedDigest) in pins)
{
    var sourcePath = Path.Combine(sourceRoot, relativePath.Replace('/', Path.DirectorySeparatorChar));
    var bytes = File.ReadAllBytes(sourcePath);
    var digest = Convert.ToHexStringLower(SHA256.HashData(bytes));
    if (digest != expectedDigest)
        throw new InvalidDataException($"Review upstream changes before updating the pin for {relativePath}.");

    var root = SyntaxFactory.ParseCompilationUnit(File.ReadAllText(sourcePath).ReplaceLineEndings("\n"),
        options: new CSharpParseOptions(LanguageVersion.Preview));
    if (root.ContainsDiagnostics) throw new InvalidDataException($"Cannot parse {relativePath}: {root.GetDiagnostics().First()}");
    var rewritten = (CompilationUnitSyntax)new ProjectionRewriter(adaptations, enumTokens).Visit(root)!;
    foreach (var declaration in rewritten.DescendantNodes().OfType<EnumDeclarationSyntax>()
        .Where(e => e.AttributeLists.SelectMany(l => l.Attributes).Any(a => a.Name.ToString() == "String")))
    {
        var key = string.Join(".", declaration.AncestorsAndSelf().OfType<BaseTypeDeclarationSyntax>().Reverse().Select(t => t.Identifier.Text));
        enumTokens[key] = declaration.Members.Select(m => m.AttributeLists.SelectMany(l => l.Attributes)
            .FirstOrDefault(a => a.Name.ToString() == "ESName")?.ArgumentList?.Arguments.Single().Expression.ToString()
            ?? JsonSerializer.Serialize(m.Identifier.Text)).ToArray();
    }
    var outputPath = Path.Combine("src/SharpJs.Web/internal", Path.GetFileName(relativePath));
    var header = $"// Adapted from Jazor ECMAScript/{relativePath} by scripts/csharp/sync-ecmascript.cs.\n";
    outputs.Add(outputPath, header + string.Join("\n", rewritten.ToFullString().Replace("\t", "    ", StringComparison.Ordinal)
        .TrimEnd().Split('\n').Select(line => line.TrimEnd())) + "\n");
}

foreach (var (path, output) in outputs.OrderBy(static pair => pair.Key, StringComparer.Ordinal))
{
    if (args[0] == "--write") File.WriteAllText(path, output);
    else if (File.ReadAllText(path).ReplaceLineEndings("\n") != output) throw new InvalidDataException(path);
    Console.WriteLine($"{args[0]} {path}");
}

sealed record Adaptations(
    Dictionary<string, Dictionary<string, string>> RecordOptions,
    Dictionary<string, string> ManagedMethods,
    Dictionary<string, string> UnionGuards,
    Dictionary<string, string> ManagedConversions,
    Dictionary<string, string> StaticExtensionOwners,
    HashSet<string> PartialTypes,
    Dictionary<string, string> GetterTemplates,
    Dictionary<string, string> MethodTemplates,
    Dictionary<string, string> MethodNames,
    Dictionary<string, string> ConstructorTemplates,
    Dictionary<string, IndexerTemplate> IndexerTemplates,
    Dictionary<string, OperatorType> OperatorTypes,
    Dictionary<string, string> ConversionTemplates);

sealed record IndexerTemplate(string Get, string Set);
sealed record OperatorType(string One, string Equality, string Inequality);

sealed class ProjectionRewriter(Adaptations adaptations, Dictionary<string, string[]> enumTokens) : CSharpSyntaxRewriter
{
    private static readonly Dictionary<string, string> AttributeNames = new(StringComparer.Ordinal)
    {
        ["ECMAScript"] = "ESHost",
        ["ECMAScriptInline"] = "ESInline",
        ["Preserve"] = "ESPreserve",
    };

    public override SyntaxNode? VisitFileScopedNamespaceDeclaration(FileScopedNamespaceDeclarationSyntax node)
    {
        var result = (FileScopedNamespaceDeclarationSyntax)base.VisitFileScopedNamespaceDeclaration(node)!;
        return result.WithName(SyntaxFactory.ParseName("SharpJs.Web").WithTriviaFrom(node.Name));
    }

    public override SyntaxNode? VisitAttributeList(AttributeListSyntax node)
    {
        var attributes = new List<AttributeSyntax>();
        foreach (var attribute in node.Attributes)
        {
            var name = attribute.Name.ToString();
            if (name == "Jazor" && node.Parent is ClassDeclarationSyntax && attribute.ArgumentList is null ||
                name == "ECMAScriptIgnore") continue;
            if (name == "Jazor" && node.Parent is MethodDeclarationSyntax method)
            {
                var key = MethodKey(method);
                if (!adaptations.MethodTemplates.TryGetValue(key, out var template))
                    throw new InvalidDataException($"Unreviewed Jazor method {key}.");
                attributes.Add(Annotation("ESInline", template));
                continue;
            }
            if (name == "Description" &&
                attribute.ArgumentList?.Arguments is [{ Expression: LiteralExpressionSyntax literal }] &&
                literal.Token.ValueText.StartsWith("@#", StringComparison.Ordinal))
            {
                var wireName = literal.Token.ValueText[2..];
                if (node.Parent is MethodDeclarationSyntax { Parent: ExtensionBlockDeclarationSyntax block } methodDeclaration)
                    wireName = ExtensionOwner(block, methodDeclaration.Modifiers) + "." + wireName;
                attributes.Add(attribute
                    .ReplaceToken(literal.Token, SyntaxFactory.Literal(wireName))
                    .WithName(SyntaxFactory.IdentifierName("ESName")));
                continue;
            }
            if (!AttributeNames.ContainsKey(name) && name is not ("String" or "Spread" or "Boundary" or "ESInline" or "ESName" or "Category" or
                "EditorBrowsable" or "System.ComponentModel.EditorBrowsable" or "System.Diagnostics.CodeAnalysis.NotNullIfNotNull"))
                throw new InvalidDataException($"Unreviewed annotation {attribute}.");
            attributes.Add((AttributeSyntax)VisitAttribute(attribute)!);
        }
        return attributes.Count == 0 ? null : node.WithAttributes(SyntaxFactory.SeparatedList(attributes));
    }

    public override SyntaxNode? VisitAttribute(AttributeSyntax node)
    {
        var name = node.Name.ToString();
        return AttributeNames.TryGetValue(name, out var replacement)
            ? node.WithName(SyntaxFactory.IdentifierName(replacement).WithTriviaFrom(node.Name))
            : base.VisitAttribute(node);
    }

    public override SyntaxNode? VisitPropertyDeclaration(PropertyDeclarationSyntax node)
    {
        // 只读包装协议可直接投影值，JS 中没有对应的包装实例。
        if (node.Parent is TypeDeclarationSyntax container &&
            adaptations.GetterTemplates.TryGetValue($"{container.Identifier.Text}.{node.Identifier.Text}", out var template))
        {
            var property = (PropertyDeclarationSyntax)base.VisitPropertyDeclaration(node)!;
            var getter = property.AccessorList!.Accessors.Single(a => a.IsKind(SyntaxKind.GetAccessorDeclaration));
            return property.ReplaceNode(getter, getter.AddAttributeLists(List(Annotation("ESInline", template))));
        }
        if (node.Parent is ExtensionBlockDeclarationSyntax block)
        {
            var result = (PropertyDeclarationSyntax)base.VisitPropertyDeclaration(node)!;
            var name = result.AttributeLists.SelectMany(list => list.Attributes).Single(a => a.Name.ToString() == "ESName");
            var wire = ((LiteralExpressionSyntax)name.ArgumentList!.Arguments.Single().Expression).Token.ValueText;
            // CIL 只调用扩展块生成的静态方法。属性留在另一个标记类型上，方法没有 Property 行。
            // 在仍能区分读写时生成访问表达式，编译器不需要从 get_/set_ 猜测操作。
            var owner = ExtensionOwner(block, node.Modifiers);
            var access = (owner == "this" ? "__arg1" : owner) + "." + wire;
            return result.ReplaceNodes(result.AccessorList!.Accessors, (_, accessor) =>
            {
                var expression = accessor.IsKind(SyntaxKind.GetAccessorDeclaration)
                    ? access : access + (owner == "this" ? " = __arg2" : " = __arg1");
                return accessor.AddAttributeLists(List(Annotation("ESInline", expression)));
            });
        }
        var inline = node.AttributeLists.SelectMany(static list => list.Attributes)
            .Where(static attribute => attribute.Name.ToString() == "Jazor")
            .ToArray();
        if (inline.Length == 0) return base.VisitPropertyDeclaration(node);
        if (inline.Length != 1 || inline[0].ArgumentList?.Arguments is not [{ Expression: var expression }])
            throw new InvalidDataException($"Unreviewed property Jazor annotation on {node.Identifier}.");
        if (node.AccessorList is null) throw new InvalidDataException($"Jazor inline property {node.Identifier} has no accessor list.");

        var lists = node.AttributeLists.Select(list => list.WithAttributes(SyntaxFactory.SeparatedList(
            list.Attributes.Where(attribute => attribute.Name.ToString() != "Jazor")))).Where(static list => list.Attributes.Count > 0).ToArray();
        var accessors = node.AccessorList.Accessors.ToArray();
        var getterIndex = Array.FindIndex(accessors, static accessor => accessor.IsKind(SyntaxKind.GetAccessorDeclaration));
        if (getterIndex < 0) throw new InvalidDataException($"Jazor inline property {node.Identifier} has no getter.");
        var inlineList = List(Annotation("ESInline", ((LiteralExpressionSyntax)expression).Token.ValueText));
        accessors[getterIndex] = accessors[getterIndex].WithAttributeLists(accessors[getterIndex].AttributeLists.Add(inlineList));
        return (PropertyDeclarationSyntax)base.VisitPropertyDeclaration(node
            .WithAttributeLists(SyntaxFactory.List(lists))
            .WithAccessorList(node.AccessorList.WithAccessors(SyntaxFactory.List(accessors))))!;
    }

    string ExtensionOwner(ExtensionBlockDeclarationSyntax block, SyntaxTokenList modifiers)
    {
        if (!modifiers.Any(SyntaxKind.StaticKeyword)) return "this";
        var type = block.ParameterList!.Parameters.Single().Type!.ToString();
        return adaptations.StaticExtensionOwners.TryGetValue(type, out var owner)
            ? owner : throw new InvalidDataException($"Unknown extension receiver {type}.");
    }

    public override SyntaxNode? VisitConstructorDeclaration(ConstructorDeclarationSyntax node)
    {
        var result = (ConstructorDeclarationSyntax)base.VisitConstructorDeclaration(node)!;
        var key = $"{node.Identifier.Text}/{node.ParameterList.Parameters.Count}";
        var signature = $"{string.Join(".", node.Ancestors().OfType<TypeDeclarationSyntax>().Reverse().Select(t => t.Identifier.Text))}({string.Join(",", node.ParameterList.Parameters.Select(p => p.Type))})";
        return adaptations.ConstructorTemplates.TryGetValue(signature, out var template) ||
               adaptations.ConstructorTemplates.TryGetValue(key, out template)
            ? result.WithoutLeadingTrivia().AddAttributeLists(List(Annotation("ESInline", template)))
                .WithLeadingTrivia(result.GetLeadingTrivia())
            : result;
    }

    static AttributeSyntax Annotation(string name, string value) => SyntaxFactory.Attribute(SyntaxFactory.IdentifierName(name))
        .WithArgumentList(SyntaxFactory.AttributeArgumentList(SyntaxFactory.SingletonSeparatedList(
            SyntaxFactory.AttributeArgument(SyntaxFactory.LiteralExpression(SyntaxKind.StringLiteralExpression, SyntaxFactory.Literal(value))))));

    static AttributeListSyntax List(AttributeSyntax attr) =>
        SyntaxFactory.AttributeList(SyntaxFactory.SingletonSeparatedList(attr)).WithTrailingTrivia(SyntaxFactory.Space);

    public override SyntaxNode? VisitIdentifierName(IdentifierNameSyntax node) =>
        node.Identifier.Text == "ECMAScript" && node.Parent is QualifiedNameSyntax or MemberAccessExpressionSyntax
            ? SyntaxFactory.ParseName("SharpJs.Web").WithTriviaFrom(node) : base.VisitIdentifierName(node);

    public override SyntaxNode? VisitClassDeclaration(ClassDeclarationSyntax node)
    {
        var result = (ClassDeclarationSyntax)base.VisitClassDeclaration(node)!;
        // Promise 没有同步等待句柄或可轮询的完成标志。等待由 Global 的真实 C# 扩展提供。
        if (node.BaseList?.Types is [{ Type: IdentifierNameSyntax { Identifier.Text: "IAsyncResult" } }])
        {
            var end = result.TypeParameterList?.GetLastToken() ?? result.Identifier;
            return result.ReplaceToken(end, end.WithTrailingTrivia(SyntaxFactory.LineFeed))
                .WithBaseList(null).WithMembers(default);
        }
        // Jazor 在外层声明 ECMAScript 边界。嵌套的 extern 类也属于这个宿主，
        // 包括没有全局名称、只能从宿主方法返回的结果对象。普通选项记录不受影响。
        if (node.Parent is ClassDeclarationSyntax outer &&
            outer.AttributeLists.SelectMany(a => a.Attributes).Any(a => a.Name.ToString() == "ECMAScript") &&
            node.Members.Any(m => m.Modifiers.Any(SyntaxKind.ExternKeyword)) &&
            !result.AttributeLists.SelectMany(a => a.Attributes).Any(a => a.Name.ToString() == "ESHost"))
        {
            var host = List(SyntaxFactory.Attribute(SyntaxFactory.IdentifierName("ESHost"))).WithTrailingTrivia(
                SyntaxFactory.LineFeed, SyntaxFactory.Tab);
            var declaration = result.WithoutLeadingTrivia();
            result = declaration.WithAttributeLists(declaration.AttributeLists.Insert(0, host)).WithLeadingTrivia(result.GetLeadingTrivia());
        }
        return adaptations.PartialTypes.Contains(node.Identifier.Text) ? result.AddModifiers(Partial()) : result;
    }

    static SyntaxToken Partial() => SyntaxFactory.Token(SyntaxKind.PartialKeyword).WithTrailingTrivia(SyntaxFactory.Space);

    // 选项载体在 JS 里是引用对象。同步时给位置参数记录原名，复用普通 record 的投影。
    public override SyntaxNode? VisitRecordDeclaration(RecordDeclarationSyntax node)
    {
        var result = (RecordDeclarationSyntax)base.VisitRecordDeclaration(node)!;
        if (!adaptations.RecordOptions.TryGetValue(node.Identifier.Text, out var names)) return result;
        return result.ReplaceNodes(result.ParameterList!.Parameters, (p, _) =>
            p.AddAttributeLists(List(Annotation("ESName", names[p.Identifier.Text]))
                .WithTarget(SyntaxFactory.AttributeTargetSpecifier(SyntaxFactory.Token(SyntaxKind.PropertyKeyword))
                    .WithTrailingTrivia(SyntaxFactory.Space)))).WithClassOrStructKeyword(default);
    }

    // C# union 的合成构造器会包装并装箱 Value。宿主只接收分支值，故与 WebIDL 使用同样的 extern 表面。
    // 数值辅助转换保留其原始 IL，再由具体分支声明完成投影。
    public override SyntaxNode? VisitUnionDeclaration(UnionDeclarationSyntax node)
    {
        var name = node.Identifier.Text;
        var members = new System.Text.StringBuilder();
        members.AppendLine("[ESHost, System.Runtime.CompilerServices.Union]");
        members.AppendLine($"public readonly struct {name} : System.Runtime.CompilerServices.IUnion");
        members.AppendLine("{");
        members.AppendLine("    public extern object? Value { [ESInline(\"__arg1\")] get; }");
        foreach (var branch in node.ParameterList!.Parameters)
        {
            var type = branch.Type!.ToString();
            members.AppendLine($"    [ESInline(\"__arg1\")] public extern {name}({type} value);");
            members.AppendLine($"    [ESInline(\"__arg1\")] public static extern implicit operator {name}({type} value);");
        }
        foreach (var property in node.Members.OfType<PropertyDeclarationSyntax>())
        {
            var type = ((NullableTypeSyntax)property.Type).ElementType.ToString();
            var guard = enumTokens.TryGetValue(type, out var tokens)
                ? $"[{string.Join(", ", tokens)}].includes(__arg1)" : adaptations.UnionGuards[type];
            var inline = SyntaxFactory.Literal($"{guard} ? __arg1 : null").Text;
            members.Append(property.GetLeadingTrivia().ToFullString());
            members.AppendLine($"public extern {property.Type} {property.Identifier} {{ [ESInline({inline})] get; }}");
        }
        foreach (var conversion in node.Members.OfType<ConversionOperatorDeclarationSyntax>())
            members.Append(VisitConversionOperatorDeclaration(conversion)!.ToFullString());
        members.Append(node.CloseBraceToken.LeadingTrivia.ToFullString()).AppendLine("}");
        if (SyntaxFactory.ParseMemberDeclaration(members.ToString()) is not StructDeclarationSyntax { ContainsDiagnostics: false } result)
            throw new InvalidDataException($"Cannot project union {name}.");
        return result.WithLeadingTrivia(node.GetLeadingTrivia());
    }

    public override SyntaxNode? VisitStructDeclaration(StructDeclarationSyntax node)
    {
        var result = (StructDeclarationSyntax)base.VisitStructDeclaration(node)!;
        return adaptations.PartialTypes.Contains(node.Identifier.Text) ? result.AddModifiers(Partial()) : result;
    }

    public override SyntaxNode? VisitIndexerDeclaration(IndexerDeclarationSyntax node)
    {
        var result = (IndexerDeclarationSyntax)base.VisitIndexerDeclaration(node)!;
        if (node.Parent is not TypeDeclarationSyntax type || !adaptations.IndexerTemplates.TryGetValue(type.Identifier.Text, out var template))
            return result;
        return result.WithAccessorList(result.AccessorList!.WithAccessors(SyntaxFactory.List(result.AccessorList.Accessors.Select(
            accessor => accessor.AddAttributeLists(List(Annotation("ESInline", accessor.IsKind(SyntaxKind.GetAccessorDeclaration)
                ? template.Get : template.Set)))))));
    }

    public override SyntaxNode? VisitMethodDeclaration(MethodDeclarationSyntax node)
    {
        var result = (MethodDeclarationSyntax)base.VisitMethodDeclaration(node)!;
        // Date.Equals 使用引用相等。日期值可以变化，散列由弱引用表按对象身份分配。
        // Intl.NumberFormat 不提供 CLR 格式服务，按 IFormatProvider 的约定返回 null。
        var signature = $"{(node.Parent as TypeDeclarationSyntax)?.Identifier.Text}.{node.Identifier.Text}({string.Join(",", node.ParameterList.Parameters.Select(p => p.Type))})";
        if (adaptations.ManagedMethods.TryGetValue(signature, out var expression))
            return result.WithModifiers(SyntaxFactory.TokenList(result.Modifiers.Where(m => !m.IsKind(SyntaxKind.ExternKeyword))))
                .WithExpressionBody(SyntaxFactory.ArrowExpressionClause(SyntaxFactory.ParseExpression(expression)
                    .WithLeadingTrivia(SyntaxFactory.Space)).WithLeadingTrivia(SyntaxFactory.Space));
        var key = MethodKey(node);
        var annotation = adaptations.MethodNames.TryGetValue(key, out var name) ? Annotation("ESName", name)
            : adaptations.MethodTemplates.TryGetValue(signature, out var template) ||
              adaptations.MethodTemplates.TryGetValue(key, out template) ? Annotation("ESInline", template) : null;
        if (annotation == null || result.AttributeLists.SelectMany(static list => list.Attributes)
            .Any(a => a.Name.ToString() == annotation.Name.ToString())) return result;
        var declaration = result.WithoutLeadingTrivia();
        return declaration.WithAttributeLists(declaration.AttributeLists.Insert(0,
            List(annotation).WithTrailingTrivia(SyntaxFactory.LineFeed, SyntaxFactory.Tab)))
            .WithLeadingTrivia(result.GetLeadingTrivia());
    }

    static string MethodKey(MethodDeclarationSyntax method) =>
        $"{(method.Parent as TypeDeclarationSyntax)?.Identifier.Text}.{method.Identifier.Text}/{method.ParameterList.Parameters.Count}";

    public override SyntaxNode? VisitOperatorDeclaration(OperatorDeclarationSyntax node)
    {
        if (node.Parent is ExtensionBlockDeclarationSyntax receiver &&
            adaptations.OperatorTypes.TryGetValue(ExtensionOwner(receiver, node.Modifiers), out var extension))
            return ProjectOperator(node, extension);
        var owner = (node.Parent as TypeDeclarationSyntax)?.Identifier.Text;
        if (owner is null || !adaptations.OperatorTypes.TryGetValue(owner, out var type)) return base.VisitOperatorDeclaration(node);
        return ProjectOperator(node, type);
    }

    private static OperatorDeclarationSyntax ProjectOperator(OperatorDeclarationSyntax node, OperatorType type)
    {
        var op = node.OperatorToken.Text;
        var inline = op switch
        {
            "==" => $"__arg1 {type.Equality} __arg2",
            "!=" => $"__arg1 {type.Inequality} __arg2",
            "++" => $"__arg1 + {type.One}",
            "--" => $"__arg1 - {type.One}",
            _ when node.ParameterList.Parameters.Count == 1 => op + "__arg1",
            _ => "__arg1 " + op + " __arg2"
        };
        return node.WithoutLeadingTrivia().AddAttributeLists(List(Annotation("ESInline", inline))).WithLeadingTrivia(node.GetLeadingTrivia());
    }

    public override SyntaxNode? VisitConversionOperatorDeclaration(ConversionOperatorDeclarationSyntax node)
    {
        var result = (ConversionOperatorDeclarationSyntax)base.VisitConversionOperatorDeclaration(node)!;
        if (!node.Modifiers.Any(SyntaxKind.ExternKeyword)) return result;
        var owner = (node.Parent as TypeDeclarationSyntax)?.Identifier.Text;
        var source = node.ParameterList.Parameters.Single().Type!.ToString();
        var target = node.Type.ToString();
        if (adaptations.ManagedConversions.TryGetValue($"{owner}|{target}|{source}", out var expression))
        {
            var value = node.ParameterList.Parameters.Single().Identifier.Text;
            return result.WithModifiers(SyntaxFactory.TokenList(result.Modifiers.Where(m => !m.IsKind(SyntaxKind.ExternKeyword))))
                .WithExpressionBody(SyntaxFactory.ArrowExpressionClause(SyntaxFactory.ParseExpression(
                    expression.Replace("__arg1", value, StringComparison.Ordinal)).WithLeadingTrivia(SyntaxFactory.Space)).WithLeadingTrivia(SyntaxFactory.Space));
        }
        var templates = adaptations.ConversionTemplates;
        if (!templates.TryGetValue($"{owner}|{target}|{source}", out var inline) &&
            !templates.TryGetValue($"{owner}|{target}|*", out inline))
            templates.TryGetValue($"{owner}|*|*", out inline);
        return inline is null ? result : result.WithoutLeadingTrivia().AddAttributeLists(List(Annotation("ESInline", inline)))
            .WithLeadingTrivia(result.GetLeadingTrivia());
    }
}
