using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using SharpJs.Compiler.Bindings;

namespace SharpJs.Analyzer;

public sealed partial class ContractAttributeAnalyzer
{
    /// <summary>按声明核对引用语义和键。实际的构造器赋值与基类转发由编译器检查 ILAst。</summary>
    private static void AnalyzeShape(SymbolAnalysisContext context)
    {
        var type = (INamedTypeSymbol)context.Symbol;
        if (type.TypeKind is not (TypeKind.Class or TypeKind.Struct)) return;
        var shape = IsShape(type);
        var parent = type.BaseType;
        if (!shape)
        {
            if (parent != null && IsShape(parent)) Report(type, "值对象的派生类也需要显式声明布局");
            foreach (var member in type.GetMembers())
                if (member is IPropertySymbol && ContractMetadata.FindAttribute(member, ContractNames.SpreadAttribute) != null)
                    Report(member, "[Spread] 只能用于值对象属性");
            return;
        }

        if (type.TypeKind != TypeKind.Class || type.IsAbstract || type.IsRecord)
        {
            Report(type, "需要可实例化的普通类");
            return;
        }
        if (parent is { SpecialType: not SpecialType.System_Object } && !IsShape(parent))
        {
            Report(type, "基类也必须声明值对象布局");
            return;
        }
        if (type.StaticConstructors.Length != 0) Report(type, "不能省略静态初始化器 .cctor");
        var contract = new ShapeContract();
        var ancestors = new Stack<INamedTypeSymbol>();
        for (var current = type; current is { SpecialType: not SpecialType.System_Object }; current = current.BaseType)
            ancestors.Push(current);
        while (ancestors.Count > 0)
        {
            var owner = ancestors.Pop();
            var declaredHere = SymbolEqualityComparer.Default.Equals(owner, type);
            var fields = owner.GetMembers().OfType<IFieldSymbol>().Where(f => !f.IsConst);
            var automatic = new HashSet<ISymbol>(SymbolEqualityComparer.Default);
            foreach (var field in fields)
            {
                if (field.AssociatedSymbol is IPropertySymbol property) automatic.Add(property);
                else if (declaredHere) Report(field, $"字段 {field.Name} 没有对应的自动属性");
            }
            foreach (var property in owner.GetMembers().OfType<IPropertySymbol>())
            {
                if (declaredHere && (property.IsStatic || property.GetMethod?.DeclaredAccessibility != Accessibility.Public ||
                    !automatic.Contains(property)))
                {
                    Report(property, $"属性 {property.Name} 必须是公开的实例自动属性");
                    continue;
                }
                var key = ContractMetadata.ReadStringArgument(ContractMetadata.FindAttribute(property, ContractNames.WireAttribute));
                var spread = ContractMetadata.FindAttribute(property, ContractNames.SpreadAttribute) != null;
                if (contract.Add(property.Name, key ?? property.Name, spread) is { } problem && declaredHere)
                    Report(property, problem);
            }
        }

        static bool IsShape(INamedTypeSymbol type) =>
            ContractMetadata.FindAttribute(type, ContractNames.ShapeAttribute) != null ||
            type.AllInterfaces.Any(i => i.ContainingAssembly.Name == ContractNames.WebAssembly &&
                ContractMetadata.Is(i, ContractNames.IShapeObject));

        void Report(ISymbol symbol, string message) => context.ReportDiagnostic(Diagnostic.Create(
            DiagnosticDescriptors.EmptyContractArgument, symbol.Locations.FirstOrDefault(), "Shape", message));
    }
}
