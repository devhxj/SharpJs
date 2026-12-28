using IL = ICSharpCode.Decompiler.IL;

namespace SharpJs.Compiler.Ir;

/// <summary>在 ILSpy 变换后的节点检查中记录动态站点和合成操作的运行时依赖。</summary>
/// <remarks>这些操作未必有单独的 CIL 站点。只发布完整树的结果，供闭包展开和分配导入别名使用。</remarks>
internal struct RecoveredDependencies
{
    private List<RuntimeOp>? helpers;
    private List<IL.DynamicInstruction>? dynamicSites;

    internal readonly IReadOnlyList<RuntimeOp> Helpers => helpers is null ? [] : helpers;
    internal readonly IReadOnlyList<IL.DynamicInstruction> DynamicSites => dynamicSites is null ? [] : dynamicSites;

    internal void Observe(IL.ILInstruction node)
    {
        if (node is IL.DynamicInstruction site) (dynamicSites ??= []).Add(site);
        if (node is IL.DynamicInstruction or IL.DynamicCompoundAssign or IL.ExpressionTreeCast)
        {
            foreach (var helper in ILAstTranslation.DynamicHelpers(node)) (helpers ??= []).Add(helper);
            return;
        }
        RuntimeOp? operation = node switch
        {
            IL.Conv { ILRangeIsEmpty: true } conversion => ILAstTranslation.ImplicitConversion(conversion)?.RequiredHelper,
            IL.ILFunction { Kind: IL.ILFunctionKind.ExpressionTree } => RuntimeOp.NullCheck,
            IL.BinaryNumericInstruction binary when InExpressionTree(binary) => ILAstTranslation.TreeArithmetic(binary).RequiredHelper,
            IL.Box { ILRangeIsEmpty: true } => RuntimeOp.Box,
            IL.LockInstruction => RuntimeOp.MonitorAcquire,
            IL.LocAllocSpan => RuntimeOp.MemoryLocAllocSpan,
            IL.LdStrUtf8 => RuntimeOp.MemoryUtf8,
            IL.PinnedRegion => RuntimeOp.MemoryPinnedReference,
            IL.GetPinnableReference => RuntimeOp.MemoryGetPinnableReference,
            IL.NullableUnwrap => RuntimeOp.NullableRead,
            IL.ThreeValuedBoolAnd => RuntimeOp.LiftedAnd,
            IL.ThreeValuedBoolOr => RuntimeOp.LiftedOr,
            IL.DefaultValue { Type.FullName: "System.Decimal" } or IL.LdcDecimal => RuntimeOp.DecimalConstant,
            _ => null
        };
        if (operation.HasValue) (helpers ??= []).Add(operation.Value);
    }

    // ILSpy 的 Descendants 按后序访问，算术节点先于所属的 lambda。用词法归属识别工厂生成的算术，
    // 避免同一方法里的普通运算继承表达式树的符号与位宽规则。
    private static bool InExpressionTree(IL.BinaryNumericInstruction binary)
    {
        for (var parent = binary.Parent; parent != null; parent = parent.Parent)
            if (parent is IL.ILFunction function) return function.Kind == IL.ILFunctionKind.ExpressionTree;
        return false;
    }
}
