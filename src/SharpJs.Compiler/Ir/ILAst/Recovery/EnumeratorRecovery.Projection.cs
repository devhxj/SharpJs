using static SharpJs.Compiler.Ir.MethodStructurer;

namespace SharpJs.Compiler.Ir.ILAst;

internal sealed partial class EnumeratorRecovery
{
    /// <summary>把只开一次游标的无状态投影移入固定长度向量的消费循环。</summary>
    /// <remarks>仅允许已验证的直接工厂转发。声明与枚举间不能有输入写入或其他观察者，
    /// 也不能把源的异常推迟到另一条路径。迭代器、未知长度源和需要装箱的元素保留原协议。</remarks>
    private ForEach? ProjectVector(ForEach loop, Instruction factory, List<StLoc> stores)
    {
        if (loop.Bindings is not [var item] || VectorQuery.Match(function, factory) is not { } projection) return null;
        var (source, vector, callback, shape) = projection;
        var storage = vector.Layout.Storage;
        if (loop.Source != factory)
        {
            if (loop.Source is not LdLoc { Variable: { LoadCount: 1, Definitions: [var store] } }) return null;
            int position = stores.IndexOf(store);
            // 即使中间只写入纯值，异常处理器也能观察到源分配失败时该写入是否已发生。
            if (position < 0 || position + 1 < stores.Count && protectedDepth != 0 &&
                !SemanticHelper.IsPure(source.Flags)) return null;
            for (int i = position + 1; i < stores.Count; i++)
            {
                var next = stores[i];
                if (!SemanticHelper.IsPure(next.Value.Flags) || !SemanticHelper.MayReorder(source, next.Value) ||
                    next.Variable is { } slot && (slot.AddressCount != 0 || source.Reads(slot))) return null;
            }
            stores.RemoveAt(position);
        }

        var element = shape.Filter ? item : IterationVariable(callback.Parameters[0].Name,
            storage.TruncatesInt32 ? StackType.Int32 : StackType.Float64);
        var index = shape.Indexed ? IterationVariable(callback.Parameters[1].Name, StackType.Int32) : null;
        element.IterationRange = projection.ElementRange;
        if (index != null) index.IterationRange = projection.IndexRange;
        var body = Substitute(callback.Body);
        Flow projected;
        if (shape.Filter)
        {
            var test = body is ComparisonValue comparison ? (Transfer)comparison.Children[0] :
                new Transfer(new Predicate(true), [body], body.Origin);
            projected = new Choice(test, loop.Body, null);
        }
        else
        {
            // select 在每次进入循环体之前求一次值。即使调用方忽略 Current 也不能提前跳过。
            function.Temporaries.Add(element);
            var assignment = new ILBlock([new StLoc(item, body, body.Origin)], new(new FallThrough(), [], body.Origin));
            projected = new Sequence(new Operations(assignment), loop.Body);
        }
        if (index != null && body.Reads(index)) function.Temporaries.Add(index);
        else index = null;
        function.Rewrites++;
        return new ForEach(index == null ? [element] : [index, element], source, projected) { Entries = index != null };

        static ILVariable IterationVariable(string name, StackType type) =>
            new(VariableKind.StackSlot, type) { Name = name, IsIterationVariable = true, DeclareAtStore = true };

        // Callback 持有本次调用独占的表达式。只替换形参，外层词法捕获保留在每次推进时读取。
        ILInstruction Substitute(ILInstruction value)
        {
            if (value is CapturedValue argument)
                return new LdLoc(argument.Name == callback.Parameters[0].Key ? element : index!, value.Origin);
            for (int i = 0; i < value.Children.Length; i++)
                value.Children[i] = Substitute(value.Children[i]);
            return value;
        }
    }
}
