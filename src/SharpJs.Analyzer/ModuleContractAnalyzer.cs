using System.Collections.Concurrent;
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;
using SharpJs.Compiler.Bindings;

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

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics =>
    [
        DiagnosticDescriptors.ModuleWithoutPath,
        DiagnosticDescriptors.ModuleNotStaticClass,
        DiagnosticDescriptors.DuplicateModulePath,
        DiagnosticDescriptors.ExportedGenericMethod,
        DiagnosticDescriptors.ExportedMethodOverload,
        DiagnosticDescriptors.EmptyContractArgument,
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
                    if (!ModuleOutputPath.TryNormalize(path, out var normalizedPath, out var reason))
                    {
                        symbolContext.ReportDiagnostic(Diagnostic.Create(
                            DiagnosticDescriptors.ModuleWithoutPath,
                            location,
                            displayName,
                            reason));
                    }
                    else
                    {
                        modulePaths.Add((normalizedPath, displayName, location));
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

                    if (IsDiscarded(method))
                    {
                        opContext.ReportDiagnostic(Diagnostic.Create(
                            DiagnosticDescriptors.BlockedApiInModule, invocation.Syntax.GetLocation(),
                            method.ToDisplayString(SymbolDisplayFormat.CSharpShortErrorMessageFormat),
                            "the binding module explicitly rejects this overload"));
                    }
                    else if (IsBlockingAwaitOrWaitCall(method))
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
                foreach (var (path, owners) in ModuleOutputPath.FindConflicts(modulePaths, static entry => entry.Path))
                {
                    var ordered = owners.OrderBy(static entry => entry.TypeName, StringComparer.Ordinal).ToArray();
                    var allNames = string.Join(", ", ordered.Select(static entry => entry.TypeName));
                    foreach (var entry in ordered)
                    {
                        endContext.ReportDiagnostic(Diagnostic.Create(
                            DiagnosticDescriptors.DuplicateModulePath,
                            entry.Location,
                            path,
                            allNames));
                    }
                }
            });
        });
    }

    private static void AnalyzeExportedMembers(SymbolAnalysisContext context, INamedTypeSymbol type, string typeDisplayName)
    {
        var seenExportNames = new HashSet<string>(StringComparer.Ordinal);

        foreach (var member in type.GetMembers())
        {
            if (member is not (IMethodSymbol or IFieldSymbol) || !member.IsStatic || member.DeclaredAccessibility != Accessibility.Public)
                continue;
            if (member is IMethodSymbol { MethodKind: MethodKind.StaticConstructor or MethodKind.Constructor })
                continue;

            var location = member.Locations.FirstOrDefault() ?? type.Locations.FirstOrDefault() ?? Location.None;
            if (member is IMethodSymbol { Arity: > 0 } method)
            {
                context.ReportDiagnostic(Diagnostic.Create(
                    DiagnosticDescriptors.ExportedGenericMethod,
                    location,
                    typeDisplayName,
                    method.Name));
            }

            var alias = Alias(member);
            if (alias is null && member is IMethodSymbol { AssociatedSymbol: IPropertySymbol property } accessor &&
                Alias(property) is { } propertyName)
                alias = (accessor.MethodKind == MethodKind.PropertyGet ? "get_" : "set_") + propertyName;
            var jsName = JsIdentifier.ModuleMember(alias ?? member.Name);
            if (!string.IsNullOrWhiteSpace(alias) && alias != jsName && type.ContainingAssembly.Name != "SharpJs.Runtime")
                context.ReportDiagnostic(Diagnostic.Create(DiagnosticDescriptors.EmptyContractArgument,
                    location, "ESName", "name"));
            if (!seenExportNames.Add(jsName))
            {
                context.ReportDiagnostic(Diagnostic.Create(
                    DiagnosticDescriptors.ExportedMethodOverload,
                    location,
                    typeDisplayName,
                    jsName));
            }
        }

        static string? Alias(ISymbol symbol)
        {
            var attribute = FindAttribute(symbol, "SharpJs.Web.ESNameAttribute");
            return attribute?.ConstructorArguments.Length == 1 ? attribute.ConstructorArguments[0].Value as string : null;
        }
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

    private static bool IsDiscarded(IMethodSymbol method)
    {
        var definition = (method.ReducedFrom ?? method).OriginalDefinition;
        var owner = definition.ContainingType;
        if (owner.Locations.Any(location => location.IsInSource) || !WhiteList.DiscardNames.Contains(definition.MetadataName)) return false;
        var name = owner.ContainingNamespace.ToDisplayString() + "." + owner.Name;
        if (owner.Arity > 0) name += "<" + string.Join(", ", owner.TypeParameters.Select(p => p.Name)) + ">";
        var prefix = definition.Arity == 0 ? "" : $"generic<{definition.Arity}> ";
        if (!definition.IsStatic) prefix += "instance ";
        var args = string.Join(", ", definition.Parameters.Select(p => CilType(p.Type) + (p.RefKind == RefKind.None ? "" : "&")));
        var key = $"{prefix}{CilType(definition.ReturnType)} {name}::{definition.MetadataName}({args})";
        return WhiteList.Members.TryGetValue(key, out var operation) && operation == "Discard";
    }

    private static string CilType(ITypeSymbol type) => type.SpecialType switch
    {
        SpecialType.System_SByte => "int8",
        SpecialType.System_Byte => "uint8",
        SpecialType.System_Int16 => "int16",
        SpecialType.System_UInt16 => "uint16",
        SpecialType.System_Int32 => "int32",
        SpecialType.System_UInt32 => "uint32",
        SpecialType.System_Int64 => "int64",
        SpecialType.System_UInt64 => "uint64",
        SpecialType.System_Single => "float32",
        SpecialType.System_Double => "float64",
        SpecialType.System_Decimal => "System.Decimal",
        _ when type is IArrayTypeSymbol { Rank: 1 } array => CilType(array.ElementType) + "[]",
        _ => type.ToDisplayString(SymbolDisplayFormat.CSharpErrorMessageFormat
            .WithMiscellaneousOptions(SymbolDisplayMiscellaneousOptions.UseSpecialTypes))
    };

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
