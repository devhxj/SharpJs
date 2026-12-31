using SharpJs.Compiler.Bindings;
using static SharpJs.Compiler.Ir.MethodStructurer;

namespace SharpJs.Compiler.Ir.ILAst;

internal sealed partial class LocalArrayAccess
{
    private static readonly InlineTemplate Map = InlineTemplate.NativeMethod("map", 2);
    private static readonly InlineTemplate Filter = InlineTemplate.NativeMethod("filter", 2);
    private HashSet<Instruction>? _materializations, _nonEmpty;
    private List<(Instruction Array, Instruction Use, IrArrayLayout Layout, bool Endpoint)>? _bounded;
    private List<(Instruction Array, Action Replace)>? _addresses;

    private static IrArrayLayout ResultLayout(Instruction call) =>
        ((IrBoundCallTarget)((BoundCall)call.Operation).Target).ArrayFactory!;

    // if (a.Length == 0) return ...; 之后的同一词法序列位于唯一继续执行的分支。
    // 不沿可能重新汇合、跳转或从异常处理器恢复的路径传播条件。
    protected override void Visit(Flow? flow, Scope scope)
    {
        if (flow is Sequence(var first, var tail) && FlowSequence.Last(first) is Choice guard && (guard.Yes == null && Exits(guard.No) ||
            guard.No == null && Exits(guard.Yes)))
        {
            Visit(first, scope);
            Guarded(guard.Test, guard.Yes == null, () => Visit(tail, scope));
            return;
        }
        base.Visit(flow, scope);

        static bool Exits(Flow? arm) => arm is ReturnValue or Operations { Block.Exit.End: MethodReturn };
    }

    protected override void VisitStores(List<StLoc> stores, Scope scope)
    {
        base.VisitStores(stores, scope);
        if (_origins.Count == 0) return;
        foreach (var store in stores)
        {
            // ldelema 在取址时就检查下标。只有下标已证明有效且地址的全部使用都可恢复时，
            // 才能把复合赋值改成对原位置的直接读写。
            if (store.Value is not Instruction { Operation: BoundArrayElemRef address, Children: [LdLoc receiver, var index] } ||
                Origin(receiver) is not { } array || !ReferenceFacts.NonNull(receiver)) continue;
            var allocation = array.Operation as BoundNewArray;
            if (!InBounds(array, index) &&
                !(_nonEmpty?.Contains(array) == true && IsEndpoint(array, index))) continue;
            var layout = allocation?.Layout ?? ResultLayout(array);
            bool exact = layout.HasReferenceElements && ReferenceFacts.ExactAddress(function, layout, address);
            if (!layout.HasScalarElements && !exact) continue;
            if (CopyPropagation.BorrowElement(stores, store, access => RewriteElement(access, layout, true),
                    exactReference: exact) is not { } replace) continue;
            // 普通引用地址在 Read 中尚未计入。完整覆盖所有解引用后才可作为局部用途登记。
            if (exact) CountUse(receiver);
            (_addresses ??= []).Add((array, replace));
        }
    }

    private Instruction? LengthOf(ILInstruction value)
    {
        if (value is Instruction { Operation: BoundConv { Kind: IrConvKind.I4 or IrConvKind.U4 } })
            value = value.Children[0];
        return value is Instruction { Operation: BoundArrayLength, Children: [LdLoc { IsAddress: false } array] }
            ? Origin(array) : null;
    }

    private bool IsEndpoint(Instruction array, ILInstruction index) =>
        index is Instruction { Operation: BoundLoadConst { Value: 0 } } ||
        index is Instruction { Operation: BoundBinary { Type: StackType.Int32, Op: IrBinaryOp.Sub },
            Children: [var length, Instruction { Operation: BoundLoadConst { Value: 1 } }] } && LengthOf(length) == array;

    /// <summary>等待全部读点和别名被验证。外借到宿主的缓冲区可能被转移，不能跨调用复用长度。</summary>
    private void CompleteMaterializations(HashSet<Instruction> local)
    {
        if (_bounded != null)
        {
            foreach (var (array, use, layout, endpoint) in _bounded)
            {
                if (!local.Contains(array)) continue;
                if (endpoint && use.Children[1] is Instruction { Operation: BoundBinary subtraction } index)
                    Rewrite(index, subtraction with { FitsInt32 = true });
                RewriteElement(use, layout, true);
            }
        }
        if (_materializations != null)
            foreach (var result in _materializations) Materialize(result);

        // 先在原来的支配点消费全部证明，再让内联器移动表达式。
        if (_addresses == null) return;
        bool changed = false;
        foreach (var (array, replace) in _addresses)
            if (local.Contains(array)) { replace(); changed = true; }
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
            if (result.Children is not [Instruction query] || VectorQuery.Match(function, query) is not { } plan ||
                plan.Vector.Access == ArrayAccess.Managed || plan.Vector.Layout.Storage != ResultLayout(result).Storage)
                return;
            var target = new IrInlineCallTarget(plan.Shape.Filter ? Filter : Map);
            plan.BindInputs(plan.Callback.Body);
            result.Rewrite(new BoundCall(StackType.Object, target, 2, false), query.Children);
            function.Rewrites++;
        }
    }
}
