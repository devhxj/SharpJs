namespace SharpJs.Compiler.Ir.ILAst;

/// <summary>单次向量投影所需的共同证明。消费方仍须排除重枚举、可观察的数组身份和求值时机变化。</summary>
/// <remarks>回调必须已消除委托适配，元素直接具有 CIL 需要的表示。无符号整字视图的读值
/// 需要恢复符号，原生整数视图还需转换字节，这些情况仍使用自举的迭代协议。</remarks>
internal readonly record struct VectorQuery(ILInstruction Source, BoundNewArray Vector, VectorQuery.Stage First)
{
    /// <summary>按枚举时的调用顺序连接回调。连续过滤共享本轮元素，只有 Select 创建新值。</summary>
    internal sealed class Stage(ExpressionFactoryValue callback, RuntimeCallFacts.Projection shape, Stage? next)
    {
        internal ExpressionFactoryValue Callback => callback;
        internal bool Filter => shape.Filter;
        internal Stage? Next => next;
        internal bool PreservesInput { get; } = shape.Filter && (next?.PreservesInput ?? true);
        internal string? IndexName { get; } = shape.Indexed ? callback.Parameters[1].Name : next?.IndexName;
    }

    internal Int32Range? ElementRange => Int32Range.VectorItem(Vector.Layout);
    internal Int32Range? IndexRange => Vector.InitializerCount > 0 ? new(0, Vector.InitializerCount - 1) : null;

    /// <summary>仅在确定采用原生向量方法之后标记本次独占的回调表达式。</summary>
    internal void BindInputs(ILInstruction node)
    {
        if (node is CapturedValue { CallbackIndex: { } index } input)
            input.InputRange = index == 0 ? ElementRange : IndexRange;
        foreach (var child in node.Children) BindInputs(child);
    }

    internal static VectorQuery? Match(StructuredMethodIr function, Instruction factory)
    {
        Stage? first = null;
        while (factory.Children is [var source, ExpressionFactoryValue { Kind: LambdaKind.Callback,
                   Creation: not null } callback] &&
               function.Bindings?.Runtime?.QueryProjection(factory.Operation) is { } shape)
        {
            if (callback.Parameters.Length != (shape.Indexed ? 2 : 1) ||
                (shape.Filter ? callback.Creation.Boundary?.Result.Kind != Emit.ValueKind.Boolean
                              : callback.Creation.Boundary != null)) return null;
            // Where 后的索引只数已通过的项，不能用原数组的 entries() 代替。
            // 中间投影只允许直接传递的标量和引用，不能丢弃结构体的复制语义。
            if (first != null && (shape.Filter ? first.IndexName != null :
                callback.Body.ResultType is not (StackType.Int32 or StackType.Int64 or StackType.Float64 or StackType.Object)))
                return null;
            first = new(callback, shape, first);

            // 只穿过直接嵌套的工厂。局部查询可能被保存、重枚举，或在创建之后改变捕获值。
            if (source is Instruction { Operation: BoundCall } nested)
            {
                factory = nested;
                continue;
            }
            var allocation = source is LdLoc { IsAddress: false, Variable: { IsSingleDefinition: true,
                DeclareAtStore: true, Definitions: [var local] } } ? local.Value : source;
            if (allocation is not Instruction { Operation: BoundNewArray { Rank: 1, Layout.Storage: var storage } vector } ||
                storage.TypedArray == null || storage.NeedsSignedRead || storage.RequiresByteConversion) return null;
            return new(source, vector, first);
        }
        return null;
    }
}
