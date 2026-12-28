using System.Collections.Concurrent;
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using SharpJs.Compiler.Bindings;

namespace SharpJs.Analyzer;

/// <summary>
/// Editor-time Roslyn pre-diagnostic analyzer mirroring SharpJs.Compiler's deterministic
/// contract checks (<c>SJS0001</c>–<c>SJS0003</c>, <c>SJS0007</c>–<c>SJS0009</c>).
/// The CIL compiler remains authoritative for reachability, dispatch, TDZ and TLA cycles.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed partial class ModuleContractAnalyzer : DiagnosticAnalyzer
{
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

                if (type.BaseType is { SpecialType: not SpecialType.System_Object } parent &&
                    FrameworkWhiteList.IsFramework(symbolContext.Compilation, parent) &&
                    WhiteList.NativeAliases.Contains(CilSignature.Definition(parent)))
                    symbolContext.ReportDiagnostic(Diagnostic.Create(DiagnosticDescriptors.BlockedApiInModule,
                        type.Locations.FirstOrDefault(), parent.ToDisplayString(),
                        "native JS projections cannot serve as a managed base class"));

                var moduleAttr = ContractMetadata.FindAttribute(type, ContractNames.ESModuleAttribute);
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
                    if (!ModuleOutputPath.TryNormalize(path, out var normalizedPath, out var reason, [WhiteList.RuntimePath]))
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

            compilationContext.RegisterOperationAction(AnalyzeBlockedApi,
                OperationKind.Invocation, OperationKind.ObjectCreation, OperationKind.MethodReference,
                OperationKind.PropertyReference, OperationKind.FieldReference, OperationKind.EventAssignment,
                OperationKind.Binary, OperationKind.Unary, OperationKind.Increment, OperationKind.Decrement,
                OperationKind.CompoundAssignment, OperationKind.Conversion);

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

    private static Location GetPrimaryLocation(AttributeData attribute, ISymbol fallback)
        => attribute.ApplicationSyntaxReference?.GetSyntax().GetLocation()
           ?? fallback.Locations.FirstOrDefault()
           ?? Location.None;
}
