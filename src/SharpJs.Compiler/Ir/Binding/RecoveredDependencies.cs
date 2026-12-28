using IL = ICSharpCode.Decompiler.IL;

namespace SharpJs.Compiler.Ir;

/// <summary>收集 ILSpy 变换新引入的运行时依赖。</summary>
/// <remarks>
/// 这些操作未必对应独立的 CIL 指令。模块规划必须在分配导入别名前遍历与翻译共用的树，
/// 否则目标表达式可能使用未声明的名称。
/// </remarks>
internal static class RecoveredDependencies
{
    internal static IEnumerable<RuntimeOp> Collect(IL.ILFunction function)
    {
        foreach (var node in function.Descendants)
        {
            if (node is IL.DynamicInstruction or IL.DynamicCompoundAssign
                or IL.ExpressionTreeCast)
                foreach (var helper in ILAstTranslation.DynamicHelpers(node)) yield return helper;
            switch (node)
            {
                case IL.Conv { ILRangeIsEmpty: true } conversion:
                    if (ILAstTranslation.ImplicitConversion(conversion)?.RequiredHelper is { } adapter)
                        yield return adapter;
                    break;
                case IL.ILFunction { Kind: IL.ILFunctionKind.ExpressionTree } lambda:
                    foreach (var binary in lambda.Descendants.OfType<IL.BinaryNumericInstruction>())
                    {
                        var operation = ILAstTranslation.TreeArithmetic(binary);
                        if (operation.RequiredHelper is { } helper) yield return helper;
                    }
                    yield return RuntimeOp.NullCheck; break;
                case IL.Box { ILRangeIsEmpty: true }: yield return RuntimeOp.Box; break;
                case IL.LockInstruction: yield return RuntimeOp.MonitorAcquire; break;
                case IL.LocAllocSpan: yield return RuntimeOp.MemoryLocAllocSpan; break;
                case IL.LdStrUtf8: yield return RuntimeOp.MemoryUtf8; break;
                case IL.PinnedRegion: yield return RuntimeOp.MemoryPinnedReference; break;
                case IL.GetPinnableReference: yield return RuntimeOp.MemoryGetPinnableReference; break;
                case IL.NullableUnwrap: yield return RuntimeOp.NullableRead; break;
                case IL.ThreeValuedBoolAnd: yield return RuntimeOp.LiftedAnd; break;
                case IL.ThreeValuedBoolOr: yield return RuntimeOp.LiftedOr; break;
                case IL.DefaultValue { Type.FullName: "System.Decimal" }:
                case IL.LdcDecimal: yield return RuntimeOp.DecimalConstant; break;
            }
        }
    }
}
