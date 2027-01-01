namespace SharpJs.Compiler.Ir.ILAst;

/// <summary>单次向量投影所需的共同证明。消费方仍须排除重枚举、可观察的数组身份和求值时机变化。</summary>
/// <remarks>回调必须已消除委托适配，元素直接具有 CIL 需要的表示。无符号整字视图的读值
/// 需要恢复符号，原生整数视图还需转换字节，这些情况仍使用自举的迭代协议。</remarks>
internal readonly record struct VectorQuery(ILInstruction Source, BoundNewArray Vector,
    ExpressionFactoryValue Callback, RuntimeCallFacts.Projection Shape)
{
    internal Int32Range? ElementRange => Vector.Layout.Storage.TruncatesInt32 ? new(int.MinValue, int.MaxValue) : null;
    internal Int32Range? IndexRange => Vector.InitializerCount > 0 ? new(0, Vector.InitializerCount - 1) : null;

    /// <summary>仅在确定采用原生向量方法之后标记本次独占的回调表达式。</summary>
    internal void BindInputs(ILInstruction node)
    {
        if (node is CapturedValue input)
            input.InputRange = input.Name == Callback.Parameters[0].Key ? ElementRange : IndexRange;
        foreach (var child in node.Children) BindInputs(child);
    }

    internal static VectorQuery? Match(StructuredMethodIr function, Instruction factory)
    {
        if (factory.Children is not [var source, ExpressionFactoryValue { Kind: LambdaKind.Callback } callback] ||
            function.Bindings?.Runtime?.QueryProjection(factory.Operation) is not { } shape ||
            callback.Parameters.Length != (shape.Indexed ? 2 : 1) ||
            (shape.Filter ? callback.Creation.Boundary?.Result.Kind != Emit.ValueKind.Boolean : callback.Creation.Boundary != null))
            return null;

        var allocation = source is LdLoc { IsAddress: false, Variable: { IsSingleDefinition: true,
            DeclareAtStore: true, Definitions: [var local] } } ? local.Value : source;
        if (allocation is not Instruction { Operation: BoundNewArray { Rank: 1, Layout.Storage: var storage } vector } ||
            storage.TypedArray == null || storage.NeedsSignedRead || storage.RequiresByteConversion) return null;
        return new(source, vector, callback, shape);
    }
}
