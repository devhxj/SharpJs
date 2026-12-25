using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;
using SharpJs.Compiler.Bindings;

namespace SharpJs.Analyzer;

public sealed partial class ModuleContractAnalyzer
{
    private const string JsImportAttributeName = "System.Runtime.InteropServices.JavaScript.JSImportAttribute";
    private const string BlockingReason = "blocking-over-async is not supported in JS runtimes";

    private static void AnalyzeBlockedApi(OperationAnalysisContext context)
    {
        if (!IsInsideEsModuleClass(context.ContainingSymbol)) return;

        if (context.Operation is IInvocationOperation invocation)
        {
            var method = invocation.TargetMethod;
            // 同一调用只报一次。显式契约拒绝比通用的同步等待限制更具体。
            if (ContractMetadata.FindAttribute(method, JsImportAttributeName) is not null)
                Report(method, "[JSImport] is rejected as a SharpJs contract (D2)");
            else if (IsDiscarded(method))
                Report(method, "the binding module explicitly rejects this overload");
            else if (IsBlockingAwaitOrWaitCall(method))
                Report(method, BlockingReason);
        }
        else if (context.Operation is IPropertyReferenceOperation property && IsBlockingTaskResultProperty(property.Property))
            Report(property.Property, BlockingReason);

        void Report(ISymbol symbol, string reason) =>
            context.ReportDiagnostic(Diagnostic.Create(DiagnosticDescriptors.BlockedApiInModule,
                context.Operation.Syntax.GetLocation(),
                symbol.ToDisplayString(SymbolDisplayFormat.CSharpShortErrorMessageFormat), reason));
    }

    private static bool IsInsideEsModuleClass(ISymbol? symbol)
    {
        for (var type = symbol?.ContainingType; type is not null; type = type.ContainingType)
        {
            if (type.TypeKind == TypeKind.Class &&
                ContractMetadata.FindAttribute(type, ContractNames.ESModuleAttribute) is not null)
                return true;
        }
        return false;
    }

    /// <summary>按生成器记录的开放定义匹配重载，扩展调用先还原静态接收者参数。</summary>
    private static bool IsDiscarded(IMethodSymbol method)
    {
        var definition = (method.ReducedFrom ?? method).OriginalDefinition;
        var owner = definition.ContainingType;
        // DiscardNames 只能排除不相关的方法。同名方法及其重载仍需按完整签名查表。
        if (owner.Locations.Any(location => location.IsInSource) || !WhiteList.DiscardNames.Contains(definition.MetadataName))
            return false;
        return WhiteList.DiscardedMembers.Contains(BindingSignature(definition));
    }

    private static string BindingSignature(IMethodSymbol definition)
    {
        var owner = definition.ContainingType;
        var name = owner.ContainingNamespace.ToDisplayString() + "." + owner.Name;
        if (owner.Arity > 0) name += "<" + string.Join(", ", owner.TypeParameters.Select(p => p.Name)) + ">";
        var prefix = definition.Arity == 0 ? "" : $"generic<{definition.Arity}> ";
        if (!definition.IsStatic) prefix += "instance ";
        var args = string.Join(", ", definition.Parameters.Select(p => CilType(p.Type) + (p.RefKind == RefKind.None ? "" : "&")));
        return $"{prefix}{CilType(definition.ReturnType)} {name}::{definition.MetadataName}({args})";
    }

    private static string CilType(ITypeSymbol type)
    {
        if (type is IArrayTypeSymbol array)
            return CilType(array.ElementType) + "[" + new string(',', array.Rank - 1) + "]";
        // Roslyn 的 SpecialType 排除用户定义的同名类型。原语的 CIL 拼写由生产签名表生成。
        if (type.SpecialType != SpecialType.None && WhiteList.PrimitiveNames.TryGetValue(type.MetadataName, out var keyword))
            return keyword;
        if (type.SpecialType == SpecialType.System_Decimal) return "System.Decimal";
        return type.ToDisplayString(SymbolDisplayFormat.CSharpErrorMessageFormat
            .WithMiscellaneousOptions(SymbolDisplayMiscellaneousOptions.UseSpecialTypes));
    }

    private static bool IsBlockingAwaitOrWaitCall(IMethodSymbol method)
    {
        var containingType = method.ContainingType.OriginalDefinition;
        if (containingType.Arity == 0 &&
            IsInNamespace(containingType, "System.Threading.Tasks") &&
            containingType.Name == "Task")
            return method.Name is "Wait" or "WaitAll" or "WaitAny";
        return method.Name == "GetResult" &&
            IsInNamespace(containingType, "System.Runtime.CompilerServices") &&
            containingType.Name is "TaskAwaiter" or "ValueTaskAwaiter" &&
            containingType.Arity <= 1;
    }

    private static bool IsBlockingTaskResultProperty(IPropertySymbol property)
    {
        if (property.Name != "Result")
            return false;
        var containingType = property.ContainingType.OriginalDefinition;
        return containingType.Arity == 1 &&
            IsInNamespace(containingType, "System.Threading.Tasks") &&
            containingType.Name is "Task" or "ValueTask";
    }

    private static bool IsInNamespace(INamedTypeSymbol type, string @namespace) =>
        string.Equals(type.ContainingNamespace.ToDisplayString(), @namespace, StringComparison.Ordinal);
}
