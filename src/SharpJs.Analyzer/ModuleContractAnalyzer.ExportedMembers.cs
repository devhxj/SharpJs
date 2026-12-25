using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using SharpJs.Compiler.Bindings;

namespace SharpJs.Analyzer;

public sealed partial class ModuleContractAnalyzer
{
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

            // 访问器可以单独命名。只有缺省时才从属性别名派生 get_/set_，按最终 JS 名判重。
            var alias = Alias(member);
            if (alias is null && member is IMethodSymbol { AssociatedSymbol: IPropertySymbol property } accessor &&
                Alias(property) is { } propertyName)
                alias = (accessor.MethodKind == MethodKind.PropertyGet ? "get_" : "set_") + propertyName;
            var jsName = JsIdentifier.ModuleMember(alias ?? member.Name);
            if (!string.IsNullOrWhiteSpace(alias) && alias != jsName && type.ContainingAssembly.Name != ContractNames.RuntimeAssembly)
                context.ReportDiagnostic(Diagnostic.Create(DiagnosticDescriptors.EmptyContractArgument,
                    location, ContractMetadata.ESNameLabel, ContractMetadata.ESNameParameter));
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
            var attribute = ContractMetadata.FindAttribute(symbol, ContractNames.ESNameAttribute);
            return ContractMetadata.ReadStringArgument(attribute);
        }
    }
}
