using static SharpJs.Compiler.Ir.MethodStructurer;

namespace SharpJs.Compiler.Ir.ILAst;

internal sealed partial class EnumeratorRecovery
{
    /// <summary>等待窗口和连续写入完成改写后，再决定是否能把独占的列表移入循环头。</summary>
    internal void FoldSources(LocalSpanAccess? spans)
    {
        if (!ListsChanged && spans?.HasListWindows != true) return;
        int before = function.Rewrites;
        function.Body = Fold(function.Body!);
        if (function.Rewrites != before) new VariableAnalysis(function).Recount();

        Flow Fold(Flow flow)
        {
            if (flow is Protected) protectedDepth++;
            flow = RewriteChildren(flow, Fold);
            if (flow is Protected) protectedDepth--;
            if (flow is not Sequence(Operations { Block: { Statements: var stores, Exit.End: FallThrough } } head, var tail) ||
                (tail is Sequence part ? part.First : tail) is not ForEach
                    { Await: false, Bindings: [var item], Source: LdLoc load } iteration ||
                load.Variable.Definitions is not [var definition]) return flow;
            spans?.FoldWindow(stores, load.Variable, definition, item);
            if (definition.Value is not ArrayValues values || !MoveSource(stores, load, values)) return flow;
            function.Rewrites++;
            var direct = iteration with { Source = values };
            Flow result = tail is Sequence rest ? new Sequence(direct, rest.Next) : direct;
            return stores.Count == 0 ? result : new Sequence(head, result);
        }
    }

    private bool MoveSource(List<StLoc> stores, ILInstruction input, ILInstruction source)
    {
        if (input is not LdLoc { IsAddress: false, Variable: { IsSingleDefinition: true, LoadCount: 1,
            DeclareAtStore: true, Definitions: [var store] } }) return false;
        int position = stores.IndexOf(store);
        // 即使中间只写入纯值，异常处理器也能观察到源分配失败时该写入是否已发生。
        if (position < 0 || position + 1 < stores.Count && protectedDepth != 0 &&
            !SemanticHelper.IsPure(source.Flags)) return false;
        for (int i = position + 1; i < stores.Count; i++)
        {
            var next = stores[i];
            if (!SemanticHelper.IsPure(next.Value.Flags) || !SemanticHelper.MayReorder(source, next.Value) ||
                next.Variable is { } slot && (slot.AddressCount != 0 || source.Reads(slot))) return false;
        }
        stores.RemoveAt(position);
        return true;
    }

    /// <summary>把只开一次游标的投影移入固定长度向量的消费循环。每轮都在过滤或选取前执行自己的局部写入。</summary>
    /// <remarks>仅允许已验证的直接工厂转发。声明与枚举间不能有输入写入或其他观察者，
    /// 也不能把源的异常推迟到另一条路径。迭代器、未知长度源和需要装箱的元素保留原协议。</remarks>
    private ForEach? ProjectVector(ForEach loop, Instruction factory, List<StLoc> stores)
    {
        if (loop.Bindings is not [var item] || VectorQuery.Match(function, factory) is not { } projection) return null;
        var (source, vector, first) = projection;
        var storage = vector.Layout.Storage;
        if (loop.Source != factory && !MoveSource(stores, loop.Source, source)) return null;

        var element = first.PreservesInput ? item : IterationVariable(first.Callback.Parameters[0].Name,
            storage.TruncatesInt32 ? StackType.Int32 : storage.IsInt64 ? StackType.Int64 : StackType.Float64);
        var index = first.IndexName is { } name ? IterationVariable(name, StackType.Int32) : null;
        element.IterationRange = projection.ElementRange;
        if (index != null) index.IterationRange = projection.IndexRange;
        if (element != item) function.Temporaries.Add(element);
        bool readsIndex = false;
        var projected = Apply(first, element);
        if (readsIndex) function.Temporaries.Add(index!);
        else index = null;
        function.Rewrites++;
        source = LoopRecovery.IterationSource(source, element, storage.LoadCoercion);
        return new ForEach(index == null ? [element] : [index, element], source, projected) { Entries = index != null };

        // 同一项按源顺序执行回调。过滤失败时连后续回调的局部写入也必须跳过。
        Flow Apply(VectorQuery.Stage step, ILVariable input)
        {
            List<StLoc> prefix = [];
            var body = step.Callback.SubstituteInputs((position, origin) =>
            {
                if (position == 0) return new LdLoc(input, origin);
                readsIndex = true;
                return new LdLoc(index!, origin);
            }, prefix);
            Flow rest;
            if (step.Filter)
            {
                var test = body is ComparisonValue comparison ? (Transfer)comparison.Children[0] :
                    new Transfer(new Predicate(true), [body], body.Origin);
                rest = new Choice(test, step.Next == null ? loop.Body : Apply(step.Next, input), null);
            }
            else
            {
                // Select 对每个输入只求值一次。即使忽略 Current 或在下一段多次读取引用，
                // 也不能丢弃、复制或跳过构造和调用。
                var output = item;
                if (step.Next is { PreservesInput: false } next)
                {
                    output = IterationVariable(next.Callback.Parameters[0].Name, body.ResultType!.Value);
                    function.Temporaries.Add(output);
                }
                if (step.Next != null || !InlineCurrent(loop.Body, item, body))
                    prefix.Add(new(output, body, body.Origin));
                rest = step.Next == null ? loop.Body : Apply(step.Next, output);
            }
            return prefix.Count == 0 ? rest :
                new Sequence(new Operations(new(prefix, new(new FallThrough(), [], body.Origin))), rest);
        }

        static ILVariable IterationVariable(string name, StackType type) =>
            new(VariableKind.StackSlot, type) { Name = name, IsIterationVariable = true, DeclareAtStore = true };

        // ElementRead 只替换唯一的 Current 读取。仅在首条指令必经且保留求值顺序时消去这个别名。
        static bool InlineCurrent(Flow body, ILVariable item, ILInstruction value)
        {
            var first = FlowSequence.Entry(body) switch
            {
                Operations { Block.Statements: [var store, ..] } => (ILInstruction)store,
                Operations { Block.Exit: { End: MethodReturn } exit } => exit,
                Choice choice => choice.Test,
                _ => null
            };
            return first != null && ILInlining.TryInline(first, item, value);
        }
    }
}
