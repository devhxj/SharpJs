using static SharpJs.Compiler.Ir.MethodStructurer;

namespace SharpJs.Compiler.Ir.ILAst;

internal sealed partial class ComponentProjection
{
    // 编译器在保护区前可能先把数组交给另一局部。等别名和复制点确定后再核对完整生命周期。
    private Flow RecoverIterations(Flow flow)
    {
        flow = RewriteChildren(flow, RecoverIterations);
        if (flow is not Sequence(Operations { Block: { Exit.End: FallThrough, Statements: var prefix } } first, var next) ||
            (next is Sequence part ? part.First : next) is not For loop ||
            loop.Start.Variable is not { LoadCount: 3 } index || LoopRecovery.ArrayLimit(loop) is not { } array ||
            MatchTupleIteration(prefix, loop, array.Variable, index) is not { } iteration) return flow;
        changed = true;
        Flow tail = next is Sequence remainder ? new Sequence(iteration, remainder.Next) : iteration;
        return prefix.Count == 0 ? tail : new Sequence(first, tail);
    }

    /// <summary>连续构造且只按分量遍历一次的值元组数组可以直接解构。</summary>
    /// <remarks>所有实参仍在第一轮迭代前按序求值。数组的读取恰好是初始化、长度和取元素，
    /// 元组的每次使用都是不需要复制的字段读取。任何额外观察者都需要保留 CLR 容器与值复制。</remarks>
    private ForEach? MatchTupleIteration(List<StLoc> stores, For loop,
        ILVariable source, ILVariable index)
    {
        int length = source.LoadCount - 2;
        // 非循环标签只允许向外 break，不提供绕过首项读取的入口。
        var start = FlowSequence.First(loop.Body);
        while (start is Label { Iteration: false } block) start = FlowSequence.First(block.Body);
        if (length is <= 0 or > VectorInitializer.MaxElements || length >= stores.Count ||
            stores[^(length + 1)] is not { Variable: var array, Value: Instruction
                { Operation: BoundNewArray { Rank: 1, InitializerCount: 0, Layout.ElementDefault: not null },
                  Children: [Instruction { Operation: BoundLoadConst { Value: int size } }] } allocation } ||
            size != length || array != source ||
            start is not Operations { Block.Statements: [var read, ..] statements } ||
            read is not { Variable: { IsSingleDefinition: true, LoadCount: > 0 } tuple,
                Value: Instruction { Operation: BoundLoadElem { CloneStruct: true },
                    Children: [LdLoc buffer, LdLoc offset] } } || buffer.Variable != source || offset.Variable != index)
            return null;

        var rows = new ILInstruction[length];
        for (int i = 0; i < length; i++)
        {
            var store = stores[stores.Count - length + i];
            if (store is not { Variable: null, Value: Instruction { Operation: BoundStoreElem { CloneStruct: true },
                    Children: [LdLoc receiver, Instruction { Operation: BoundLoadConst { Value: int position } }, var row] } }
                || receiver.Variable != source || position != i || !ComponentProjection.ScalarTuple(row) ||
                row.Children.Length < 4 || i > 0 && row.Children.Length != rows[0].Children.Length + 2) return null;
            rows[i] = new IterationValues(row.Children[2..], row.Origin);
        }

        var fields = new TupleReads(tuple, rows[0].Children.Length);
        if (fields.Replace(loop.Body) is not { } items) return null;
        statements.RemoveAt(0);
        stores.RemoveRange(stores.Count - length - 1, length + 1);
        // 发射器按表达式栈的逆序分配临时变量，解构按源顺序取得名称。
        function.Temporaries.AddRange(items.Reverse());
        source.LoadCount = source.StoreCount = tuple.LoadCount = tuple.StoreCount = index.StoreCount = index.LoadCount = 0;
        function.Rewrites++;
        return new ForEach(items, new IterationValues(rows, allocation.Origin), loop.Body);
    }

    private sealed class TupleReads(ILVariable tuple, int arity) : LexicalFlowVisitor
    {
        private readonly List<(ILInstruction Parent, int Operand, int Index)> reads = [];
        private readonly ILVariable[] fields = new ILVariable[arity];

        internal ILVariable[]? Replace(Flow body)
        {
            Visit(body, Root);
            if (reads.Count != tuple.LoadCount || fields.Any(field => field == null)) return null;
            foreach (var (parent, operand, index) in reads)
                parent.Children[operand] = new LdLoc(fields[index], parent.Children[operand].Origin);
            return fields;
        }

        protected override void Read(ILInstruction parent, Scope scope)
        {
            if (parent is ContainerValue or ExpressionFactoryValue or OptionalAccess) return;
            for (int i = 0; i < parent.Children.Length; i++)
            {
                var child = parent.Children[i];
                if (ComponentProjection.TupleField(child) is { } field && field <= arity &&
                    child.Children[0] is LdLoc { IsAddress: false } load && load.Variable == tuple &&
                    child.ResultType is { } type)
                {
                    var variable = fields[field - 1] ??= new(VariableKind.StackSlot, type)
                        { DeclareAtStore = true, IsIterationVariable = true, StoreCount = 1 };
                    if (type != variable.StackType) continue;
                    variable.LoadCount++;
                    reads.Add((parent, i, field - 1));
                }
                else Read(child, scope);
            }
        }
    }
}
