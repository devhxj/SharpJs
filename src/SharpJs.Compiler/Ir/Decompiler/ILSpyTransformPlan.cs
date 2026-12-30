using System.Collections.Immutable;
using ICSharpCode.Decompiler.CSharp;
using ICSharpCode.Decompiler.IL;
using ICSharpCode.Decompiler.IL.ControlFlow;
using ICSharpCode.Decompiler.IL.Transforms;
using Transforms = ICSharpCode.Decompiler.IL.Transforms;

namespace SharpJs.Compiler.Ir;

internal sealed partial class ILAstPipeline
{
    private static IEnumerable<string> Describe(object transform)
    {
        yield return transform is EarlyExpressionTransforms ? nameof(EarlyExpressionTransforms) : transform.GetType().Name;
        if (transform is BlockILTransform block)
            foreach (var child in block.PreOrderTransforms.Concat(block.PostOrderTransforms).SelectMany(Describe)) yield return child;
    }

    private sealed record TransformStep(IILTransform Transform, string Stage);
    private sealed record TransformPlan(ImmutableArray<TransformStep> Steps);

    private readonly HighLevelStatements recovery = new();

    /// <summary>按执行顺序展开块变换，保留重复阶段。语句组作为一个阶段报告。</summary>
    internal static IEnumerable<string> PlanStages(bool conservative) =>
        BuildTransformPlan(true, conservative, new HighLevelStatements()).SelectMany(step => Describe(step.Transform));

    /// <summary>检查模式沿用 ILSpy 的完整计划，执行模式保留已验证的调用和存储边界。</summary>
    /// <remarks>从上游计划按原顺序筛选。每个计划独占可变的块变换，防止保守重试改写常规计划。</remarks>
    private static ImmutableArray<TransformStep> BuildTransformPlan(bool execution, bool conservative, HighLevelStatements recovery,
        bool recoverStateMachine = false)
    {
        var steps = ImmutableArray.CreateBuilder<TransformStep>();
        foreach (var transform in CSharpDecompiler.GetILTransforms())
        {
            if (execution)
            {
                if (transform is EarlyExpressionTransforms)
                {
                    if (!conservative) steps.Add(new TransformStep(new EarlyValues(), nameof(EarlyExpressionTransforms)));
                    continue;
                }
                if (transform is YieldReturnDecompiler or AsyncAwaitDecompiler ? !recoverStateMachine : ExcludeFromExecution(transform, conservative)) continue;
                // 恢复树的站点分别属于 MoveNext 和清理方法。入口没有可供合并读写的原始赋值证据。
                if (transform is BlockILTransform group && group.PostOrderTransforms.Any(t => t is StatementTransform))
                    ConfigureStatements(group, conservative, recoverStateMachine, recovery);
            }
            var stage = transform is BlockILTransform block ? block.ToString() : transform.GetType().Name;
            steps.Add(new TransformStep(transform, stage));
        }
        return steps.ToImmutable();
    }

    private static bool ExcludeFromExecution(IILTransform transform, bool conservative)
    {
        // 闭包和状态机还原会吞掉原始调用。目标端还要按地址判断值复制，
        // 并在确定词法作用域之后独立命名局部变量。
        if (transform is DetectCatchWhenConditionBlocks
            or SwitchOnNullableTransform or FixRemainingIncrements or DelegateConstruction
            or LocalFunctionDecompiler or TransformDisplayClassUsage or Transforms.CopyPropagation
            or Transforms.AssignVariableNames or IntroduceDynamicTypeOnLocals or IntroduceRefReadOnlyModifierOnLocals)
            return true;
        if (conservative && transform is DetectPinnedRegions or RemoveDeadVariableInit or SwitchOnStringTransform
            or SwitchDetection or HighLevelLoopTransform or ReduceNestingTransform or ExpandNestedConditionals)
            return true;

        var type = transform.GetType();
        if (type.IsVisible) return false;
        return PrivateStages.Rules[type] switch
        {
            StageUse.Exclude => true,
            StageUse.Normal => conservative,
            _ => false
        };
    }

    internal enum StageUse { Always, Normal, Exclude }

    private static class PrivateStages
    {
        internal static readonly IReadOnlyDictionary<Type, StageUse> Rules =
            ResolvePrivateStages(CSharpDecompiler.GetILTransforms());
    }

    /// <summary>ILSpy 不公开这些变换的类型。启动执行计划时在真实上游计划中连接一次，执行只按 Type 身份查询。</summary>
    /// <remarks>缺失、新增或移到另一程序集的内部变换需要先复核。默认放行可能抹去调用和地址证据。</remarks>
    internal static IReadOnlyDictionary<Type, StageUse> ResolvePrivateStages(IEnumerable<IILTransform> stages)
    {
        var hidden = stages.Select(t => t.GetType()).Where(t => !t.IsVisible)
            .Distinct().ToDictionary(t => t.FullName!, StringComparer.Ordinal);
        var rules = new Dictionary<Type, StageUse>();
        Register(typeof(SplitVariables), "InlineReturnTransform", StageUse.Always);
        Register(typeof(SplitVariables), "RemoveInfeasiblePathTransform", StageUse.Always);
        Register(typeof(SplitVariables), "LdLocaDupInitObjTransform", StageUse.Exclude);
        Register(typeof(SplitVariables), "PatternMatchingTransform", StageUse.Normal);
        Register(typeof(SplitVariables), "ProxyCallReplacer", StageUse.Exclude);
        Register(typeof(DetectExitPoints), "RemoveRedundantReturn", StageUse.Always);
        Register(typeof(IntroduceDynamicTypeOnLocals), "IntroduceNativeIntTypeOnLocals", StageUse.Exclude);
        Register(typeof(IntroduceDynamicTypeOnLocals), "IntroduceScopedModifierOnLocals", StageUse.Exclude);
        if (hidden.Count != 0)
            throw new InvalidOperationException($"Unexpected internal ILSpy transforms: {string.Join(", ", hidden.Keys)}.");
        return rules;

        void Register(Type peer, string name, StageUse use)
        {
            var key = $"{peer.Namespace}.{name}";
            if (!hidden.Remove(key, out var type) || type.Assembly != peer.Assembly)
                throw new InvalidOperationException($"Missing internal ILSpy transform {key} in {peer.Assembly.GetName().Name}.");
            rules.Add(type, use);
        }
    }

    private static void ConfigureStatements(BlockILTransform group, bool conservative, bool recoverStateMachine,
        HighLevelStatements recovery)
    {
        // 先识别控制流和资源的 finally，再做表达式内联。完整语句组可能抹去
        // 已验证的写入位置，仅留给 HighLevelStatements 处理解构候选。
        var postOrder = group.PostOrderTransforms;
        var conditions = postOrder.OfType<ConditionDetection>().Single();
        var resources = postOrder.OfType<UsingTransform>().Single();
        var locks = postOrder.OfType<LockTransform>().Single();
        recovery.Upstream ??= postOrder.OfType<StatementTransform>().Single();
        postOrder.Clear();
        postOrder.Add(conditions);
        if (conservative || recoverStateMachine)
        {
            postOrder.Add(new StatementTransform(new ILInlining()));
            if (recoverStateMachine) postOrder.Add(new StateMachineTrees());
            return;
        }
        postOrder.Add(locks);
        postOrder.Add(resources);
        postOrder.Add(new StatementTransform(new ILInlining(), new NullCoalescingTransform(),
            new NullableLiftingStatementTransform(), new NullPropagationStatementTransform()));
        postOrder.Add(recovery);
    }

    private TransformPlan GetTransformPlan(bool conservative, bool recoverStateMachine)
    {
        // Inspection mode ignores conservative; execution mode keeps separate
        // transform instances because its selected transform set differs.
        var key = (execution && conservative, execution && recoverStateMachine);
        if (transformPlans.TryGetValue(key, out var plan)) return plan;
        plan = new TransformPlan(BuildTransformPlan(execution, conservative, recovery, recoverStateMachine));
        TransformPlanBuildCount++;
        transformPlans.Add(key, plan);
        return plan;
    }
}
