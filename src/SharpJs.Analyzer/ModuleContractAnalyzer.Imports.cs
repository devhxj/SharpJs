using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using SharpJs.Compiler.Bindings;

namespace SharpJs.Analyzer;

public sealed partial class ModuleContractAnalyzer
{
    /// <summary>外部方法没有待翻译的泛型方法体。按被引用的 ESM 声明校验方法和只读属性。</summary>
    private static void AnalyzeExternalMembers(SymbolAnalysisContext context, INamedTypeSymbol type)
    {
        foreach (var member in type.GetMembers())
        {
            if (member is IFieldSymbol { IsImplicitlyDeclared: false })
                Report(member, ExternalModule.InvalidDeclaration);
            if (member is not IMethodSymbol method) continue;
            var property = method.AssociatedSymbol as IPropertySymbol;
            if (method.MethodKind == MethodKind.PropertySet && property?.GetMethod != null) continue;
            var name = Alias(method) ?? (property != null ? Alias(property) ?? property.MetadataName : method.MetadataName);
            var valid = method.IsStatic && method.IsExtern && method.GetDllImportData() == null &&
                (method.MethodKind == MethodKind.Ordinary || method.MethodKind == MethodKind.PropertyGet &&
                    method.Parameters.IsEmpty && property?.SetMethod == null);
            var inline = ContractMetadata.FindAttribute(method, ContractNames.SnippetAttribute) != null;
            var byRef = method.RefKind != RefKind.None || method.Parameters.Any(p => p.RefKind != RefKind.None);
            if (ExternalModule.CheckMember(valid, inline, byRef, name) is { } error)
                Report(property as ISymbol ?? method, error);
        }

        static string? Alias(ISymbol symbol) => ContractMetadata.ReadStringArgument(
            ContractMetadata.FindAttribute(symbol, ContractNames.WireAttribute));

        void Report(ISymbol symbol, string reason) => context.ReportDiagnostic(Diagnostic.Create(
            DiagnosticDescriptors.EmptyContractArgument, symbol.Locations.FirstOrDefault() ?? type.Locations.FirstOrDefault(),
            ExternalModule.Import, reason));
    }
}
