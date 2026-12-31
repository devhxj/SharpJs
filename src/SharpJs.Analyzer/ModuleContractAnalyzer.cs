using System.Collections.Concurrent;
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Metadata;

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
        DiagnosticDescriptors.EmptyContractArgument,
        DiagnosticDescriptors.BlockedApiInModule,
    ];

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();

        context.RegisterCompilationStartAction(static compilationContext =>
        {
            var usage = new ModuleUsage();
            var imports = new ConcurrentBag<Declaration>();
            var modulePaths = new ConcurrentBag<Declaration>();

            compilationContext.RegisterSymbolAction(symbolContext =>
            {
                var type = (INamedTypeSymbol)symbolContext.Symbol;
                if (type.TypeKind != TypeKind.Class)
                    return;

                if (type.BaseType is { SpecialType: not SpecialType.System_Object } parent &&
                    (FrameworkWhiteList.IsFramework(symbolContext.Compilation, parent) &&
                        WhiteList.NativeAliases.Contains(CilSignature.Definition(parent)) ||
                     parent.ContainingAssembly.Name == ContractNames.WebAssembly &&
                        !SymbolEqualityComparer.Default.Equals(parent.ContainingAssembly, symbolContext.Compilation.Assembly) &&
                        WebPlatform.NativeBases.Contains(CilSignature.Definition(parent))))
                    symbolContext.ReportDiagnostic(Diagnostic.Create(DiagnosticDescriptors.BlockedApiInModule,
                        type.Locations.FirstOrDefault(), parent.ToDisplayString(),
                        "native JS projections cannot serve as a managed base class"));

                var moduleAttr = ContractMetadata.FindAttribute(type, ContractNames.ChunkAttribute);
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

                if (moduleAttr.NamedArguments.FirstOrDefault(pair => pair.Key == ExternalModule.Import) is
                    { Key: ExternalModule.Import, Value: var import })
                {
                    if (!ExternalModule.TryRead(!moduleAttr.ConstructorArguments.IsEmpty, import.Value as string,
                            out var source, out var reason))
                        symbolContext.ReportDiagnostic(Diagnostic.Create(DiagnosticDescriptors.ModuleWithoutPath,
                            location, displayName, reason));
                    else
                    {
                        if (source.StartsWith("./", StringComparison.Ordinal))
                            imports.Add(new Declaration(source.Substring(2), displayName, location, null));
                        AnalyzeExternalMembers(symbolContext, type);
                    }
                    return;
                }

                if (TryGetModulePath(type, moduleAttr, out var path, out var document))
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
                        modulePaths.Add(new Declaration(normalizedPath, displayName, location, document));
                    }
                }

                AnalyzeExportedMembers(symbolContext, type, displayName);
            }, SymbolKind.NamedType);

            compilationContext.RegisterOperationAction(operation => AnalyzeBlockedApi(operation, usage),
                OperationKind.Invocation, OperationKind.ObjectCreation, OperationKind.MethodReference,
                OperationKind.PropertyReference, OperationKind.FieldReference, OperationKind.EventAssignment,
                OperationKind.Binary, OperationKind.Unary, OperationKind.Increment, OperationKind.Decrement,
                OperationKind.CompoundAssignment, OperationKind.Conversion);

            compilationContext.RegisterCompilationEndAction(endContext =>
            {
                usage.Report(endContext);
                var files = ModuleOutputPath.GroupFiles(modulePaths, static entry => (entry.Path, entry.Document));
                foreach (var (path, owners) in ModuleOutputPath.FindConflicts(files, static file => file[0].Path,
                             external: imports.OrderBy(entry => entry.TypeName, StringComparer.Ordinal).Select(entry => new[] { entry })))
                {
                    var ordered = owners.SelectMany(file => file).OrderBy(static entry => entry.TypeName, StringComparer.Ordinal).ToArray();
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

    private sealed class Declaration(string path, string typeName, Location location, string? document)
    {
        internal string Path { get; } = path;
        internal string TypeName { get; } = typeName;
        internal Location Location { get; } = location;
        internal string? Document { get; } = document;
    }

    private static bool TryGetModulePath(INamedTypeSymbol type, AttributeData attribute, out string? path, out string? document)
    {
        document = null;
        if (attribute.ConstructorArguments.Length == 0)
        {
            var parts = new Stack<string>();
            for (var ns = type.ContainingNamespace; !ns.IsGlobalNamespace; ns = ns.ContainingNamespace)
                parts.Push(ns.Name);
            var source = ModuleOutputPath.FromSource(string.Join(".", parts), type.Name,
                type.DeclaringSyntaxReferences.Select(declaration => declaration.SyntaxTree.FilePath));
            path = source?.Path;
            document = source?.Document;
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
