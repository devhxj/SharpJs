using System.Collections.Concurrent;
using System.Collections.Immutable;
using System.Globalization;
using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;

namespace SharpJs.Analyzer;

/// <summary>
/// Editor-time Roslyn pre-diagnostic analyzer mirroring SharpJs.Compiler's deterministic
/// contract checks (<c>SJS0001</c>–<c>SJS0003</c>, <c>SJS0007</c>–<c>SJS0009</c>).
/// IL-level, unmapped-API, TDZ, and TLA-cycle checks remain authoritative in SharpJs.Compiler.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class ModuleContractAnalyzer : DiagnosticAnalyzer
{
    private const string EsModuleAttributeName = "SharpJs.Web.ESModuleAttribute";
    private const string JsImportAttributeName = "System.Runtime.InteropServices.JavaScript.JSImportAttribute";

    private static readonly HashSet<string> ReservedWords = new(StringComparer.Ordinal)
    {
        "break", "case", "catch", "class", "const", "continue", "debugger", "default",
        "delete", "do", "else", "enum", "export", "extends", "false", "finally", "for",
        "function", "if", "import", "in", "instanceof", "new", "null", "return", "super",
        "switch", "this", "throw", "true", "try", "typeof", "var", "void", "while", "with",
        "yield", "let", "static", "implements", "interface", "package", "private",
        "protected", "public", "await", "arguments", "eval",
    };

    private static readonly string[] CompilerPrefixes = ["__set_", "$pc", "$type"];

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics =>
    [
        DiagnosticDescriptors.ModuleWithoutPath,
        DiagnosticDescriptors.ModuleNotStaticClass,
        DiagnosticDescriptors.DuplicateModulePath,
        DiagnosticDescriptors.ExportedGenericMethod,
        DiagnosticDescriptors.ExportedMethodOverload,
        DiagnosticDescriptors.BlockedApiInModule,
    ];

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();

        context.RegisterCompilationStartAction(static compilationContext =>
        {
            var modulePaths = new ConcurrentBag<(string Path, string TypeName, Location Location)>();

            compilationContext.RegisterSymbolAction(symbolContext =>
            {
                var type = (INamedTypeSymbol)symbolContext.Symbol;
                if (type.TypeKind != TypeKind.Class)
                    return;

                var moduleAttr = FindAttribute(type, EsModuleAttributeName);
                if (moduleAttr is null)
                    return;

                var location = GetPrimaryLocation(moduleAttr, type);
                var displayName = type.ToDisplayString(SymbolDisplayFormat.MinimallyQualifiedFormat);

                if (!type.IsStatic)
                {
                    symbolContext.ReportDiagnostic(Diagnostic.Create(
                        DiagnosticDescriptors.ModuleNotStaticClass,
                        location,
                        displayName));
                }

                if (TryGetModulePath(moduleAttr, out var path))
                {
                    if (string.IsNullOrWhiteSpace(path))
                    {
                        symbolContext.ReportDiagnostic(Diagnostic.Create(
                            DiagnosticDescriptors.ModuleWithoutPath,
                            location,
                            displayName));
                    }
                    else
                    {
                        modulePaths.Add((path!, displayName, location));
                    }
                }

                AnalyzeExportedMembers(symbolContext, type, displayName);
            }, SymbolKind.NamedType);

            compilationContext.RegisterOperationAction(static opContext =>
            {
                if (!IsInsideEsModuleClass(opContext.ContainingSymbol))
                    return;

                if (opContext.Operation is IInvocationOperation invocation)
                {
                    var method = invocation.TargetMethod;
                    if (FindAttribute(method, JsImportAttributeName) is not null)
                    {
                        opContext.ReportDiagnostic(Diagnostic.Create(
                            DiagnosticDescriptors.BlockedApiInModule,
                            invocation.Syntax.GetLocation(),
                            method.ToDisplayString(SymbolDisplayFormat.CSharpShortErrorMessageFormat),
                            "[JSImport] is rejected as a SharpJs contract (D2)"));
                        return;
                    }

                    if (IsBlockingAwaitOrWaitCall(method))
                    {
                        opContext.ReportDiagnostic(Diagnostic.Create(
                            DiagnosticDescriptors.BlockedApiInModule,
                            invocation.Syntax.GetLocation(),
                            method.ToDisplayString(SymbolDisplayFormat.CSharpShortErrorMessageFormat),
                            "blocking-over-async is not supported in JS runtimes"));
                    }
                }
                else if (opContext.Operation is IPropertyReferenceOperation propRef &&
                         IsBlockingTaskResultProperty(propRef.Property))
                {
                    opContext.ReportDiagnostic(Diagnostic.Create(
                        DiagnosticDescriptors.BlockedApiInModule,
                        propRef.Syntax.GetLocation(),
                        propRef.Property.ToDisplayString(SymbolDisplayFormat.CSharpShortErrorMessageFormat),
                        "blocking-over-async is not supported in JS runtimes"));
                }
            }, OperationKind.Invocation, OperationKind.PropertyReference);

            compilationContext.RegisterCompilationEndAction(endContext =>
            {
                var groups = modulePaths
                    .GroupBy(static entry => entry.Path, StringComparer.Ordinal)
                    .Where(static group => group.Count() > 1)
                    .OrderBy(static group => group.Key, StringComparer.Ordinal);

                foreach (var group in groups)
                {
                    var ordered = group.OrderBy(static entry => entry.TypeName, StringComparer.Ordinal).ToArray();
                    var allNames = string.Join(", ", ordered.Select(static entry => entry.TypeName));
                    foreach (var entry in ordered)
                    {
                        endContext.ReportDiagnostic(Diagnostic.Create(
                            DiagnosticDescriptors.DuplicateModulePath,
                            entry.Location,
                            group.Key,
                            allNames));
                    }
                }
            });
        });
    }

    private static void AnalyzeExportedMembers(SymbolAnalysisContext context, INamedTypeSymbol type, string typeDisplayName)
    {
        var seenExportNames = new Dictionary<string, IMethodSymbol>(StringComparer.Ordinal);

        foreach (var member in type.GetMembers())
        {
            if (member is not IMethodSymbol method)
                continue;
            if (!method.IsStatic || method.DeclaredAccessibility != Accessibility.Public)
                continue;
            if (method.MethodKind is MethodKind.StaticConstructor or MethodKind.Constructor)
                continue;

            var location = method.Locations.FirstOrDefault() ?? type.Locations.FirstOrDefault() ?? Location.None;
            if (method.Arity > 0)
            {
                context.ReportDiagnostic(Diagnostic.Create(
                    DiagnosticDescriptors.ExportedGenericMethod,
                    location,
                    typeDisplayName,
                    method.Name));
            }

            var jsName = EscapeIdentifier(method.Name);
            if (seenExportNames.ContainsKey(jsName))
            {
                context.ReportDiagnostic(Diagnostic.Create(
                    DiagnosticDescriptors.ExportedMethodOverload,
                    location,
                    typeDisplayName,
                    jsName));
            }
            else
            {
                seenExportNames.Add(jsName, method);
            }
        }
    }

    // Mirrors SharpJs.Compiler.Emit.JsNaming.EscapeIdentifier so escaped-name collisions match.
    private static string EscapeIdentifier(string name)
    {
        if (string.IsNullOrEmpty(name)) return "$empty";
        var builder = new StringBuilder(name.Length);
        foreach (var c in name)
        {
            if (c is (>= 'A' and <= 'Z') or (>= 'a' and <= 'z') or (>= '0' and <= '9') or '_' or '$')
                builder.Append(c);
            else
                builder.Append('_').Append(((int)c).ToString("X2", CultureInfo.InvariantCulture));
        }

        var encoded = builder.ToString();
        if (encoded[0] is >= '0' and <= '9') return "$" + encoded;
        if (ReservedWords.Contains(encoded)) return "$" + encoded;
        foreach (var prefix in CompilerPrefixes)
            if (encoded.StartsWith(prefix, StringComparison.Ordinal)) return "$" + encoded;
        return encoded;
    }

    private static bool IsInsideEsModuleClass(ISymbol? symbol)
    {
        for (var type = symbol?.ContainingType; type is not null; type = type.ContainingType)
        {
            if (type.TypeKind == TypeKind.Class && FindAttribute(type, EsModuleAttributeName) is not null)
                return true;
        }
        return false;
    }

    private static bool IsBlockingAwaitOrWaitCall(IMethodSymbol method)
    {
        var containingType = method.ContainingType.OriginalDefinition.ToDisplayString();
        return containingType switch
        {
            "System.Threading.Tasks.Task" => method.Name is "Wait" or "WaitAll" or "WaitAny",
            "System.Runtime.CompilerServices.TaskAwaiter" => method.Name == "GetResult",
            "System.Runtime.CompilerServices.TaskAwaiter<TResult>" => method.Name == "GetResult",
            "System.Runtime.CompilerServices.ValueTaskAwaiter" => method.Name == "GetResult",
            "System.Runtime.CompilerServices.ValueTaskAwaiter<TResult>" => method.Name == "GetResult",
            _ => false,
        };
    }

    private static bool IsBlockingTaskResultProperty(IPropertySymbol property)
    {
        if (property.Name != "Result")
            return false;
        var containingType = property.ContainingType.OriginalDefinition.ToDisplayString();
        return containingType is "System.Threading.Tasks.Task<TResult>" or "System.Threading.Tasks.ValueTask<TResult>";
    }

    private static bool TryGetModulePath(AttributeData attribute, out string? path)
    {
        if (attribute.ConstructorArguments.Length == 0)
        {
            path = null;
            return true;
        }

        var arg = attribute.ConstructorArguments[0];
        if (arg.Kind == TypedConstantKind.Primitive && arg.Value is null or string)
        {
            path = (string?)arg.Value;
            return true;
        }

        path = null;
        return false;
    }

    private static AttributeData? FindAttribute(ISymbol symbol, string fullMetadataName)
    {
        foreach (var attr in symbol.GetAttributes())
        {
            if (attr.AttributeClass?.ToDisplayString() == fullMetadataName)
                return attr;
        }
        return null;
    }

    private static Location GetPrimaryLocation(AttributeData attribute, ISymbol fallback)
        => attribute.ApplicationSyntaxReference?.GetSyntax().GetLocation()
           ?? fallback.Locations.FirstOrDefault()
           ?? Location.None;
}
