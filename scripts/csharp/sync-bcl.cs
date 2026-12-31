#!/usr/bin/env dotnet
#:sdk Microsoft.NET.Sdk.Web
#:property RunWorkingDirectory=$(MSBuildStartupDirectory)
#:project ../../src/SharpJs.Web/SharpJs.Web.csproj
#:include JazorTypeAliases.cs
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
#:property PublishAot=false
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

if (args is not ["--check" or "--write", var directory])
    throw new ArgumentException("Expected --check|--write <Jazor/src/Jazor.CLR/module>");
var inputs = JsonSerializer.Deserialize<Selection[]>(File.ReadAllText("scripts/csharp/bcl-mappings.json"),
    new JsonSerializerOptions { AllowDuplicateProperties = false, UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow })
    ?? throw new InvalidDataException();
var compilation = CSharpCompilation.Create("Bindings", references:
    [MetadataReference.CreateFromFile(typeof(object).Assembly.Location)]);
// Jazor.Common.Format.NameFormat for the public static methods selected here.
var format = new SymbolDisplayFormat(
    typeQualificationStyle: SymbolDisplayTypeQualificationStyle.NameAndContainingTypesAndNamespaces,
    genericsOptions: SymbolDisplayGenericsOptions.IncludeTypeParameters,
    memberOptions: SymbolDisplayMemberOptions.IncludeModifiers | SymbolDisplayMemberOptions.IncludeParameters |
        SymbolDisplayMemberOptions.IncludeContainingType | SymbolDisplayMemberOptions.IncludeRef,
    parameterOptions: SymbolDisplayParameterOptions.IncludeType | SymbolDisplayParameterOptions.IncludeModifiers |
        SymbolDisplayParameterOptions.IncludeParamsRefOut,
    miscellaneousOptions: SymbolDisplayMiscellaneousOptions.UseSpecialTypes | SymbolDisplayMiscellaneousOptions.EscapeKeywordIdentifiers);
var result = new StringBuilder("""
    // Adapted from Jazor.CLR (10dc49ac) by scripts/csharp/sync-bcl.cs.
    // See docs/Jazor-LICENSE.txt. Edit scripts/csharp/bcl-mappings.json to refresh.
    #nullable enable
    using SharpJs.BCL.Contracts;

    namespace SharpJs.BCL;

    """);
foreach (var (module, type, digest, tests, refused, exclusions, optimizations) in inputs)
{
    var optimized = optimizations ?? [];
    if (optimized.Keys.Any(key => !tests.ContainsKey(key)))
        throw new InvalidDataException($"Optimization without evidence in {module}.");
    var discarded = exclusions ?? [];
    var source = Path.Combine(directory, module + "Module.cs");
    if (Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(source))) != digest)
        throw new InvalidDataException($"Review {source} before updating the source pin.");
    var root = SyntaxFactory.ParseCompilationUnit(File.ReadAllText(source), options: new CSharpParseOptions(LanguageVersion.Preview));
    var declaration = root.DescendantNodes().OfType<ClassDeclarationSyntax>().Single(c => c.Identifier.Text == module + "Module");
    var alias = Attributes(declaration).Single();
    var symbol = compilation.GetTypeByMetadataName(type) ?? throw new InvalidDataException(type);
    if (alias is not ["Alias", _, var runtimeName] || alias[1] != symbol.ToDisplayString(format))
        throw new InvalidDataException($"Unexpected type mapping on {module}.");
    result.AppendLine().AppendLine($"[Jazor(Op.Alias, \"{type}\", \"{runtimeName}\")]")
        .AppendLine($"internal static partial class {module}Module").AppendLine("{");
    var upstream = declaration.Members.OfType<MethodDeclarationSyntax>().SelectMany(Attributes).Where(a => a.Length >= 2)
        .ToLookup(a => a[1], StringComparer.Ordinal);
    foreach (var method in symbol.GetMembers().OfType<IMethodSymbol>().Where(m => m.IsStatic && m.DeclaredAccessibility == Accessibility.Public)
                 .OrderBy(m => m.ToDisplayString(format), StringComparer.Ordinal))
    {
        var key = method.ToDisplayString(format);
        var implemented = tests.Remove(key, out var test);
        var reject = refused.Remove(key, out var rejection);
        var discard = discarded.Remove(key, out var exclusion);
        if (!implemented && !reject && !discard) continue;
        var reason = rejection ?? exclusion;
        var mapping = upstream[key].Single();
        if (reject && discard || implemented && (reject || discard) ||
            (implemented ? string.IsNullOrWhiteSpace(test) || mapping[0] == "Discard" : string.IsNullOrWhiteSpace(reason)))
            throw new InvalidDataException($"Invalid review decision for {key}.");
        var signature = $"{Cil(method.ReturnType)} {type}::{method.MetadataName}({string.Join(", ", method.Parameters.Select(p => Cil(p.Type)))})";
        var name = "_" + Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(signature)).AsSpan(0, 8));
        var parameters = string.Join(", ", method.Parameters.Select((p, i) => $"{p.Type.ToDisplayString(format)} arg{i}"));
        var op = reject ? "Reject" : discard ? "Discard" : mapping[0];
        var target = implemented && mapping.Length == 3 ? ", " + SymbolDisplay.FormatLiteral(mapping[2], true) : "";
        var evidence = reason != null ? ", Note = " + SymbolDisplay.FormatLiteral(reason, true)
            : ", DifferentialCase = " + SymbolDisplay.FormatLiteral(test!, true);
        // 上游提供 API 和原始映射。可选操作由审核清单选择，编译器只按已证明的 CIL 语义改写。
        if (optimized.TryGetValue(key, out var operation))
        {
            if (mapping is not ["Inline", _, _] || !SyntaxFacts.IsValidIdentifier(operation))
                throw new InvalidDataException($"Invalid optimization declaration for {key}.");
            target = ", Optimize = ScalarRewrite." + operation;
        }
        result.AppendLine($"    [Jazor(Op.{op}, \"{signature}\"{target}{evidence})]")
            .AppendLine($"    public static extern {method.ReturnType.ToDisplayString(format)} {name}({parameters});");
    }
    if (tests.Count != 0 || refused.Count != 0 || discarded.Count != 0)
        throw new InvalidDataException("Unmatched framework methods: " + string.Join(", ", tests.Keys.Concat(refused.Keys).Concat(discarded.Keys)));
    result.AppendLine("}");
}
var aliases = JazorTypeAliases.Generate(directory);
Sync("src/SharpJs.BCL/module/BclMappings.g.cs", result.ToString());
Sync("src/SharpJs.BCL/Contracts/JsTypeFamilies.g.cs", aliases);

void Sync(string path, string content)
{
    var output = content.ReplaceLineEndings("\n");
    if (args[0] == "--write") File.WriteAllText(path, output);
    else if (output != File.ReadAllText(path).ReplaceLineEndings("\n")) throw new InvalidDataException(path);
    Console.WriteLine($"{args[0]} {path}");
}

static IEnumerable<string[]> Attributes(MemberDeclarationSyntax member)
{
    foreach (var attr in member.AttributeLists.SelectMany(a => a.Attributes))
    {
        if (attr.Name.ToString() != "Jazor" || attr.ArgumentList is not { } list) continue;
        if (list.Arguments[0].Expression is not MemberAccessExpressionSyntax op) continue;
        if (op.Name.Identifier.Text is not ("Alias" or "Inline" or "Discard")) continue;
        yield return [op.Name.Identifier.Text, .. list.Arguments.Skip(1).Select(arg =>
            arg.Expression is LiteralExpressionSyntax literal ? literal.Token.ValueText : throw new InvalidDataException(attr.ToString()))];
    }
}

static string Cil(ITypeSymbol type) => type.SpecialType switch
{
    SpecialType.System_Double => "float64",
    SpecialType.System_Single => "float32",
    SpecialType.System_Boolean => "bool",
    SpecialType.System_String => "string",
    _ => throw new InvalidDataException(type.ToDisplayString()),
};

record Selection(string Module, string Type, string Digest, Dictionary<string, string> Tests,
    Dictionary<string, string> Refused, Dictionary<string, string>? Discarded = null,
    Dictionary<string, string>? Optimizations = null);
