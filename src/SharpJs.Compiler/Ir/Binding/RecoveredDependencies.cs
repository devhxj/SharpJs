using System.Reflection.Metadata;
using ICSharpCode.Decompiler.TypeSystem;
using SharpJs.Compiler.Metadata;
using IL = ICSharpCode.Decompiler.IL;

namespace SharpJs.Compiler.Ir;

/// <summary>在 ILSpy 变换后的节点检查中记录动态站点和合成操作的运行时依赖。</summary>
/// <remarks>这些操作未必有单独的 CIL 站点。只发布完整树的结果，供闭包展开和分配导入别名使用。</remarks>
internal struct RecoveredDependencies
{
    private List<RuntimeOp>? helpers;
    private List<(IL.DynamicInstruction Site, RuntimeOp Operation)>? dynamicSites;
    private List<IL.ExpressionTreeCast>? typed;
    private Dictionary<IL.ILInstruction, int>? treeSites;

    /// <summary>合成节点没有独立 IL 偏移。只在同一棵恢复树内按节点身份关联验证结果。</summary>
    internal readonly int? TreeIndex(IL.ILInstruction node) =>
        treeSites != null && treeSites.TryGetValue(node, out var index) ? index : null;

    internal readonly int TreeSiteCount => treeSites?.Count ?? 0;

    /// <summary>可达性与验证用同一份操作数。为诊断保留所属 lambda 的原始工厂位置。</summary>
    internal readonly IEnumerable<TreeSite> TreeSites(ILSpySignature types)
    {
        if (treeSites == null) yield break;
        foreach (var (node, index) in treeSites)
        {
            var lambda = node.Ancestors.OfType<IL.ILFunction>().FirstOrDefault(f => !f.ILRangeIsEmpty);
            var offset = lambda?.StartILOffset ?? 0;
            yield return node switch
            {
                IL.CallInstruction call => new TreeSite(index, offset, call is IL.NewObj ? ILOpCode.Newobj :
                    call is IL.CallVirt ? ILOpCode.Callvirt : ILOpCode.Call, Call: types.Method(call.Method)),
                IL.ILFunction { DelegateType: { } target } function => new(index, offset, ILOpCode.Newobj,
                    types.Close(function.Kind == IL.ILFunctionKind.ExpressionTree ? target.TypeArguments[0] : target)),
                IL.NewArr array => new(index, offset, ILOpCode.Newarr, types.Close(array.Type)),
                IL.LdObj load => new(index, offset, ILOpCode.Ldelem, types.Close(load.Type)),
                IL.StObj store => new(index, offset, ILOpCode.Stelem, types.Close(store.Type)),
                IL.IsInst test => new(index, offset, ILOpCode.Isinst, types.Close(test.Type)),
                IL.Box box => new(index, offset, ILOpCode.Box, types.Close(box.Type)),
                _ => throw new InvalidOperationException(node.GetType().Name)
            };
        }
    }

    internal readonly record struct TreeSite(int Index, int Offset, ILOpCode Code, TypeInfo? Type = null, RawCall? Call = null);

    /// <summary>恢复树可被不同泛型实例复用。转换的具体操作在闭合后确定。</summary>
    internal readonly IReadOnlyList<RuntimeOp> Helpers(ILSpySignature types)
    {
        if (typed == null) return helpers is null ? [] : helpers;
        var result = helpers == null ? [] : new List<RuntimeOp>(helpers);
        foreach (var node in typed)
            ILAstTranslation.AddTreeHelpers(node, types, result);
        return result;
    }
    /// <summary>复合赋值的读写共享同一目标节点。两次访问都要向可达性分析登记相应的访问器。</summary>
    internal readonly IReadOnlyList<(IL.DynamicInstruction Site, RuntimeOp Operation)> DynamicSites =>
        dynamicSites is null ? [] : dynamicSites;

    private void ObserveDynamic(IL.DynamicInstruction site, RuntimeOp operation)
    {
        (dynamicSites ??= []).Add((site, operation));
        (helpers ??= []).Add(operation);
    }

    internal void Observe(IL.ILInstruction node)
    {
        if (node is IL.DynamicInstruction site)
        {
            ObserveDynamic(site, ILAstTranslation.DynamicOperation(site));
            if (site is IL.DynamicLogicOperatorInstruction logic) helpers!.Add(ILAstTranslation.ShortCircuit(logic));
            return;
        }
        if (node is IL.ExpressionTreeCast cast)
        {
            (typed ??= []).Add(cast);
            return;
        }
        // Lambda 工厂保留原始位置，但 Compile 产生的委托构造没有自己的 newobj。
        if (node is IL.ILFunction { DelegateType: not null } lambda &&
            (lambda.Kind == IL.ILFunctionKind.ExpressionTree || lambda.Kind == IL.ILFunctionKind.Delegate && InExpressionTree(lambda)))
        {
            (treeSites ??= new(ReferenceEqualityComparer.Instance)).Add(node, treeSites.Count);
            if (lambda.Kind == IL.ILFunctionKind.ExpressionTree) (helpers ??= []).Add(RuntimeOp.NullCheck);
            return;
        }
        if (node.ILRangeIsEmpty && node is (IL.CallInstruction or IL.NewArr { Indices.Count: 1 } or
            IL.LdObj { Target: IL.LdElema { Indices.Count: 1 } } or IL.StObj { Target: IL.LdElema { Indices.Count: 1 } }
            or IL.IsInst or IL.Box) && InExpressionTree(node))
        {
            treeSites ??= new(ReferenceEqualityComparer.Instance);
            treeSites.Add(node, treeSites.Count);
            return;
        }
        if (node is IL.DynamicCompoundAssign assignment)
        {
            var plan = ILAstTranslation.DynamicAssignment(assignment);
            (helpers ??= []).Add(plan.Compute);
            if (plan.Write is { } write) ObserveDynamic((IL.DynamicInstruction)assignment.Target, write);
            return;
        }
        RuntimeOp? operation = node switch
        {
            IL.Conv { ILRangeIsEmpty: true } conversion => ILAstTranslation.IsNativeReference(conversion)
                ? RuntimeOp.MemoryReference : ILAstTranslation.ImplicitConversion(conversion)?.RequiredHelper,
            IL.BinaryNumericInstruction binary when InExpressionTree(binary) => ILAstTranslation.TreeArithmetic(binary).RequiredHelper,
            IL.LockInstruction => RuntimeOp.MonitorAcquire,
            IL.LocAllocSpan => RuntimeOp.MemoryLocAllocSpan,
            IL.LdStrUtf8 => RuntimeOp.MemoryUtf8,
            IL.PinnedRegion => RuntimeOp.MemoryPinnedReference,
            IL.GetPinnableReference => RuntimeOp.MemoryGetPinnableReference,
            IL.NullableUnwrap => RuntimeOp.NullableRead,
            IL.ThreeValuedBoolAnd => RuntimeOp.LiftedAnd,
            IL.ThreeValuedBoolOr => RuntimeOp.LiftedOr,
            IL.DefaultValue value when value.Type.IsKnownType(KnownTypeCode.Decimal) => RuntimeOp.DecimalConstant,
            IL.LdcDecimal => RuntimeOp.DecimalConstant,
            _ => null
        };
        if (operation.HasValue) (helpers ??= []).Add(operation.Value);
    }

    // ILSpy 的 Descendants 按后序访问，算术节点先于所属的 lambda。用词法归属识别工厂生成的算术，
    // 避免同一方法里的普通运算继承表达式树的符号与位宽规则。
    private static bool InExpressionTree(IL.ILInstruction node)
    {
        for (var parent = node.Parent; parent != null; parent = parent.Parent)
            if (parent is IL.ILFunction { Kind: IL.ILFunctionKind.ExpressionTree }) return true;
        return false;
    }
}
