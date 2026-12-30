using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using SharpJs.Compiler.Bindings;

namespace SharpJs.Analyzer;

public sealed partial class ModuleContractAnalyzer
{
    private static void AnalyzeExportedMembers(SymbolAnalysisContext context, INamedTypeSymbol type, string typeDisplayName)
    {
        foreach (var member in type.GetMembers())
        {
            if (member is not (IMethodSymbol or IFieldSymbol) || !member.IsStatic)
                continue;
            if (member is IMethodSymbol { MethodKind: MethodKind.StaticConstructor or MethodKind.Constructor })
                continue;

            var location = member.Locations.FirstOrDefault() ?? type.Locations.FirstOrDefault() ?? Location.None;
            if (member is IMethodSymbol { Arity: > 0, DeclaredAccessibility: Accessibility.Public } method)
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
            // 名称冲突由编译器在完整的模块作用域中分配。编辑期只校验显式拼写。
            if (alias != null && !string.IsNullOrWhiteSpace(alias) && !JsIdentifier.IsIdentifierName(alias))
                context.ReportDiagnostic(Diagnostic.Create(DiagnosticDescriptors.EmptyContractArgument,
                    location, ContractMetadata.WireLabel, ContractMetadata.WireParameter));
        }

        static string? Alias(ISymbol symbol)
        {
            var attribute = ContractMetadata.FindAttribute(symbol, ContractNames.WireAttribute);
            return ContractMetadata.ReadStringArgument(attribute);
        }
    }
}
