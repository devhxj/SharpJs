using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;
using SharpJs.Compiler.Bindings;

namespace SharpJs.Analyzer;

public sealed partial class ModuleContractAnalyzer
{
    private const string JsImportAttributeName = "System.Runtime.InteropServices.JavaScript.JSImportAttribute";

    private static void AnalyzeBlockedApi(OperationAnalysisContext context, ModuleUsage usage)
    {
        var operation = context.Operation;
        for (var parent = operation.Parent; parent != null; parent = parent.Parent)
            if (parent is INameOfOperation) return;

        var requiresModule = false;
        var requiresCompletion = false;
        switch (operation)
        {
            case IPropertyReferenceOperation property:
                // 数组的 Length 发射 ldlen。静态类型 System.Array 的同名属性仍需查表。
                if (property.Instance?.Type is IArrayTypeSymbol &&
                    property.Property is { Name: nameof(Array.Length), ContainingType.SpecialType: SpecialType.System_Array })
                    return;
                var (read, write) = Access(property);
                var symbol = property.Property;
                if (symbol.RefKind != RefKind.None) (read, write) = (true, false);
                // 复合赋值需要两个访问器，任一缺失就拒绝，但在同一个源码位置只报告一次。
                var reason = read ? Check(symbol.GetMethod) : null;
                if (write) reason ??= Check(symbol.SetMethod);
                if (read && reason == null &&
                    FrameworkWhiteList.CompletionEffect(context.Compilation, symbol.GetMethod) == TaskEffect.ReadResult)
                {
                    usage.Tasks.RecordBody(context);
                    requiresCompletion = true;
                    requiresModule = true;
                    reason = TaskFacts.Reason;
                }
                Report(symbol, reason);
                return;
            case IFieldReferenceOperation field:
                var (load, store) = Access(field);
                usage.Reference(context.ContainingSymbol, field.Field);
                var address = TakesAddress(field, context.ContainingSymbol);
                var error = load ? FrameworkWhiteList.Check(context.Compilation, field.Field, false, address) : null;
                if (store) error ??= FrameworkWhiteList.Check(context.Compilation, field.Field, true, false);
                Report(field.Field, error);
                return;
        }

        var method = operation switch
        {
            IInvocationOperation call => call.TargetMethod,
            IObjectCreationOperation creation => creation.Constructor,
            IMethodReferenceOperation reference => reference.Method,
            IEventAssignmentOperation { EventReference: IEventReferenceOperation ev } assignment =>
                assignment.Adds ? ev.Event.AddMethod : ev.Event.RemoveMethod,
            IBinaryOperation binary => binary.OperatorMethod,
            IUnaryOperation unary => unary.OperatorMethod,
            IIncrementOrDecrementOperation update => update.OperatorMethod,
            ICompoundAssignmentOperation compound => compound.OperatorMethod,
            IConversionOperation conversion => conversion.OperatorMethod ?? DecimalConversion(conversion),
            _ => null
        };
        if (method != null)
        {
            if (operation is IInvocationOperation or IMethodReferenceOperation)
                usage.Tasks.RecordCall(context, method);
            Report(method, Check(method));
        }

        string? Check(IMethodSymbol? member)
        {
            if (member?.ContainingType == null) return null;
            usage.Reference(context.ContainingSymbol, member);
            if (ContractMetadata.FindAttribute(member, JsImportAttributeName) != null)
            {
                requiresModule = true;
                return "[JSImport] is rejected as a SharpJs contract (D2)";
            }
            return FrameworkWhiteList.Check(context.Compilation, member, out requiresModule);
        }

        void Report(ISymbol target, string? reason)
        {
            if (reason == null) return;
            var diagnostic = Diagnostic.Create(DiagnosticDescriptors.BlockedApiInModule,
                operation.Syntax.GetLocation(), target.ToDisplayString(SymbolDisplayFormat.CSharpShortErrorMessageFormat), reason);
            if (requiresModule) usage.Defer(context.ContainingSymbol, diagnostic, requiresCompletion);
            else context.ReportDiagnostic(diagnostic);
        }
    }

    // C# 将 decimal 视作内建数值类型，Roslyn 不提供 OperatorMethod；CIL 仍调用 Decimal
    // 的转换运算符。不同目标类型可能只有返回类型不同，必须同时核对输入和输出。
    private static IMethodSymbol? DecimalConversion(IConversionOperation conversion)
    {
        if (conversion.ConstantValue.HasValue || !conversion.Conversion.IsNumeric ||
            conversion.Operand.Type is not { } source || conversion.Type is not { } target) return null;
        var owner = source.SpecialType == SpecialType.System_Decimal ? source : target;
        if (owner.SpecialType != SpecialType.System_Decimal) return null;
        foreach (var member in owner.GetMembers())
            if (member is IMethodSymbol { MethodKind: MethodKind.Conversion, Parameters.Length: 1 } method &&
                SymbolEqualityComparer.Default.Equals(method.Parameters[0].Type, source) &&
                SymbolEqualityComparer.Default.Equals(method.ReturnType, target))
                return method;
        return null;
    }

    private static (bool Read, bool Write) Access(IOperation reference) => reference.Parent switch
    {
        ISimpleAssignmentOperation assignment when assignment.Target == reference => (false, true),
        IAssignmentOperation assignment when assignment.Target == reference => (true, true),
        IIncrementOrDecrementOperation => (true, true),
        _ => (true, false)
    };

    // 只有直接引用字段存储才对应 ldflda/ldsflda。值转换或隐式临时变量切断地址传播。
    private static bool TakesAddress(IFieldReferenceOperation field, ISymbol owner) => field.Parent switch
    {
        IAddressOfOperation or IArgumentOperation { Parameter.RefKind: not RefKind.None } => true,
        ISimpleAssignmentOperation { IsRef: true } => true,
        IVariableInitializerOperation { Parent: IVariableDeclaratorOperation { Symbol.RefKind: not RefKind.None } } => true,
        IReturnOperation => owner is IMethodSymbol { RefKind: not RefKind.None } or IPropertySymbol { RefKind: not RefKind.None },
        _ => false
    };
}
