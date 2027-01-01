using SharpJs.Compiler.Bindings;
using static SharpJs.Compiler.Ir.MethodStructurer;

namespace SharpJs.Compiler.Ir.ILAst;

internal sealed partial class LocalArrayAccess
{
    private static readonly InlineTemplate Map = InlineTemplate.NativeMethod("map", 2);
    private static readonly InlineTemplate Filter = InlineTemplate.NativeMethod("filter", 2);
    private HashSet<Instruction>? _materializations;
    private List<(Instruction Array, Instruction Use, IrArrayLayout Layout, bool FromEnd)>? _bounded;

    private static IrArrayLayout ResultLayout(Instruction call) =>
        ((IrBoundCallTarget)((BoundCall)call.Operation).Target).ArrayFactory!;

    // if (a.Length == 0) return ...; 之后的同一词法序列位于唯一继续执行的分支。
    // 不沿可能重新汇合、跳转或从异常处理器恢复的路径传播条件。
    protected override void Visit(Flow? flow, Scope scope)
    {
        // for-of 会在进入和离开循环时隐式调用迭代协议，单看循环体的指令不足以证明纯度。
        if (_guard != null && flow is ForEach) InvalidateGuards();
        if (VisitGuardedTail(flow, scope)) return;
        int before = _positionsSeen;
        base.Visit(flow, scope);
        if (flow is not Operations(var block)) return;
        ObserveAddresses(block);
        if (_positionsSeen - before > 1) (_repeatedAccesses ??= []).Add(block);
    }

    /// <summary>等待全部读点和别名被验证。外借到宿主的缓冲区可能被转移，不能跨调用复用长度。</summary>
    private void CompleteMaterializations(HashSet<Instruction> local)
    {
        if (_bounded != null)
        {
            foreach (var (array, use, layout, fromEnd) in _bounded)
            {
                if (!local.Contains(array)) continue;
                if (fromEnd) MarkDistance(use.Children[1]);
                RewriteElement(use, layout, true);
            }
        }
        if (_materializations != null)
            foreach (var result in _materializations) Materialize(result);

        // 先在原来的支配点消费全部证明，再让内联器移动表达式。
        bool changed = ReplaceAddresses(local);
        if (_repeatedAccesses != null)
            foreach (var block in _repeatedAccesses) changed |= ReuseChecks(block);
        if (_updates != null)
            foreach (var block in _updates) changed |= VectorUpdates.Fold(function, block);
        if (changed)
        {
            var variables = new VariableAnalysis(function);
            variables.Recount();
            new ILInlining.Neighbors(function, _ => false).Run();
            variables.Recount();
        }

        void Materialize(Instruction result)
        {
            // TypedArray.map/filter 使用源的构造器。只有源和目标布局一致且两个向量都不暴露
            // CLR 身份时才可使用。直接嵌套保证回调在 ToArray 处执行一次，延迟查询不能提前执行。
            // 多段惰性查询不能改为连续的 map/filter，否则提前执行前一段的全部回调。
            if (result.Children is not [Instruction query] || VectorQuery.Match(function, query) is not { First.Next: null } plan ||
                plan.Vector.Access == ArrayAccess.Managed || plan.Vector.Layout.Storage != ResultLayout(result).Storage)
                return;
            var target = new IrInlineCallTarget(plan.First.Filter ? Filter : Map);
            plan.BindInputs(plan.First.Callback.Body);
            result.Rewrite(new BoundCall(StackType.Object, target, 2, false), query.Children);
            function.Rewrites++;
        }
    }
}
