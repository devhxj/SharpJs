// Copyright (c) 2011 AlphaSierraPapa for the SharpDevelop Team
//
// Permission is hereby granted, free of charge, to any person obtaining a copy of this
// software and associated documentation files (the "Software"), to deal in the Software
// without restriction, including without limitation the rights to use, copy, modify, merge,
// publish, distribute, sublicense, and/or sell copies of the Software, and to permit persons
// to whom the Software is furnished to do so, subject to the following conditions:
//
// The above copyright notice and this permission notice shall be included in all copies or
// substantial portions of the Software.
//
// THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR IMPLIED,
// INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY, FITNESS FOR A PARTICULAR
// PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE AUTHORS OR COPYRIGHT HOLDERS BE LIABLE
// FOR ANY CLAIM, DAMAGES OR OTHER LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR
// OTHERWISE, ARISING FROM, OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER
// DEALINGS IN THE SOFTWARE.


// Adapted from ILSpy PatternStatementTransform's indexed foreach recognition.
using static SharpJs.Compiler.Ir.MethodStructurer;

namespace SharpJs.Compiler.Ir.ILAst;

internal static partial class LoopRecovery
{
    /// <summary>识别从零开始、每次加一且严格小于上限的循环。计数器在循环体中不能被改写。</summary>
    internal static ILInstruction? IndexLimit(For loop)
    {
        var guard = loop.Condition;
        if (loop.Start.Variable is not { StoreCount: 2, AddressCount: 0 } index ||
            loop.Start.Value is not Instruction { Operation: BoundLoadConst { Value: 0 } } ||
            loop.Step.Variable != index ||
            loop.Step.Value is not Instruction { Operation: BoundBinary { Type: StackType.Int32, Op: IrBinaryOp.Add },
                Children: [LdLoc step, Instruction { Operation: BoundLoadConst { Value: 1 } }] } || step.Variable != index ||
            guard.Test.End is not Comparison { OperandType: StackType.Int32 } comparison ||
            comparison.Kind != (guard.Positive ? IrCmpKind.Lt : IrCmpKind.Ge) ||
            guard.Test.Children is not [LdLoc counter, var limit] || counter.Variable != index) return null;
        return limit;
    }

    internal static LdLoc? ArrayLimit(For loop) => LengthFacts.Vector(IndexLimit(loop)) is
        LdLoc { IsAddress: false, Variable.StableObject: true } array
        ? array : null;

    /// <summary>仅将从零开始、逐项访问固定长度类型化数组的循环恢复为 for-of。</summary>
    /// <remarks>元素读取不能越过可能抛出异常或有副作用的操作。无符号数组仍需保留 CIL 加载时的符号解释。</remarks>
    private static Flow? MatchArrayIteration(StructuredMethodIr function, ILBlock prefix, For loop)
    {
        if (loop.Start.Variable is not { LoadCount: 3 } index || ArrayLimit(loop) is not { } array) return null;
        var source = array.Variable;
        // A fresh typed array has fixed length and a known element
        // representation. An unconstrained JS input can be null or iterable
        // with different semantics, even if the body never calls a method.
        var stores = prefix.Statements;
        int allocation = stores.Count - 1;
        while (allocation >= 0 && stores[allocation] is { Variable: null,
            Value: Instruction { Operation: BoundStoreElem { CloneStruct: false }, Children: [LdLoc receiver, ..] } } &&
            receiver.Variable == source) allocation--;
        if (allocation < 0 || stores[allocation].Variable != source) return null;
        // Roslyn copies the array to an iteration local after a fill loop.
        // Follow only single-definition, non-addressable local aliases.
        var definition = stores[allocation].Value;
        var visited = new HashSet<ILVariable>();
        while (definition is LdLoc { Variable: { Kind: VariableKind.Local or VariableKind.StackSlot, IsSingleDefinition: true,
                Definitions: [var store] } alias } && visited.Add(alias))
            definition = store.Value;
        if (definition is not Instruction { Operation: BoundNewArray { Rank: 1, Layout: { TypedArrayCtor: not null } layout } }) return null;

        var first = FlowSequence.Entry(loop.Body);
        if (first is not Operations { Block.Statements: [var statement, ..] } ||
            FindElement(statement) is not { } location) return null;

        var (parent, position) = location;
        var element = (Instruction)parent.Children[position];
        var load = (BoundLoadElem)element.Operation;
        var item = new ILVariable(VariableKind.StackSlot, load.Type)
        {
            DeclareAtStore = true, IsIterationVariable = true, StoreCount = 1, LoadCount = 1,
            IterationCoercion = layout.Storage.ReadCoercion(load.CoerceKind),
            IterationRange = load.Type == StackType.Int32 ? Int32Range.VectorItem(layout, load.CoerceKind) : null
        };
        function.Temporaries.Add(item);
        parent.Children[position] = new LdLoc(item, element.Origin);
        index.StoreCount = index.LoadCount = 0;
        source.LoadCount--;
        var iterable = IterationSource(function, stores, allocation, array, item, load);
        // 只有独占的常量零长度分配可以整个消除。即使没有元素，动态长度、检查及
        // 生成源数组的调用仍必须执行，不能用“推断长度为零”代替无副作用证明。
        if (iterable is Instruction { Operation: BoundNewArray { InitializerCount: 0 },
                Children: [Instruction { Operation: BoundLoadConst { Value: 0 } }] })
            return new Operations(new ILBlock([], new Transfer(new FallThrough(), [], null)));
        return new ForEach([item], iterable, loop.Body);

        (ILInstruction, int)? FindElement(ILInstruction node)
        {
            for (int i = 0; i < node.Children.Length; i++)
            {
                var child = node.Children[i];
                if (child is Instruction { Operation: BoundLoadElem { CloneStruct: false },
                    Children: [LdLoc buffer, LdLoc offset] } && buffer.Variable == source && offset.Variable == index)
                    return (node, i);
                if (child is Instruction { Operation: BoundBinary or BoundUnary or BoundConv } && child.Reads(index))
                    return FindElement(child);
                if (!SemanticHelper.IsPure(child.Flags)) break;
            }
            return null;
        }
    }

    private static ILInstruction IterationSource(StructuredMethodIr function, List<StLoc> stores,
        int allocation, LdLoc array, ILVariable item, BoundLoadElem load)
    {
        // 仅合并紧邻循环的唯一分配。初始化器全部先于第一轮求值，元素有副作用时
        // 也不会因 break 而跳过。其他读者、取址、别名及中间写入均保留原存储。
        var source = array.Variable;
        if (!source.IsSingleDefinition || source.LoadCount != stores.Count - allocation ||
            source.Kind == VariableKind.Local && source.Index == function.CapturedLocal ||
            stores[allocation].Value is not Instruction { Operation: BoundNewArray } literal) return array;
        if (source.LoadCount > 1)
            source.LoadCount -= VectorInitializer.FoldAt(function, stores, allocation, local: true, soleConsumer: true);
        if (source.LoadCount != 1) return array;

        stores.RemoveAt(allocation);
        source.LoadCount = source.StoreCount = 0;
        function.Rewrites++;
        return IterationSource(literal, item, load.CoerceKind);
    }

    /// <summary>数组循环和一次性查询共享原地初始化的元素列表。整字 i4 写入再读取的结果与
    /// 有符号栈槽相同，包括 uint 的高位。窄元素、浮点、共享向量和重解释读取保留原存储。</summary>
    internal static ILInstruction IterationSource(ILInstruction source, ILVariable item, string? coercion)
    {
        if (source is not Instruction { Operation: BoundNewArray { Rank: 1, InitializerCount: > 0,
                Layout.Storage: { TruncatesInt32: true, IsNarrowInteger: false } storage } } literal ||
            item.StackType != StackType.Int32 || coercion != storage.LoadCoercion ||
            !literal.Children.All(v => v.ResultType == StackType.Int32)) return source;
        item.IterationCoercion = null;
        return new ArrayValues(Array.ConvertAll(literal.Children, Int32Representation.StoreValue), literal.Origin);
    }

    // An enumerator loop stays an explicit while loop: MoveNext, Current and
    // the surrounding Dispose region are observable CLR calls. Marking the
    // single iteration binding preserves source naming without changing that
    // protocol. The loop is recognized only when its test invokes MoveNext on
    // an exact local receiver.
    internal static Flow AnnotateEnumeratorIteration(StructuredMethodIr function, While loop)
    {
        if (MoveNextReceiver(loop.Condition.Test) is not { } enumerator) return loop;
        var item = FindCurrentStore(loop.Body, enumerator);
        if (item is null) return loop;
        if (item.AddressCount != 0 || item.StoreCount != 1 || item.Kind == VariableKind.Merge) return loop;
        item.IsIterationVariable = true;
        function.Rewrites++;
        if (!function.Decisions.Contains("foreach: enumerator protocol"))
            function.Decisions.Add("foreach: enumerator protocol");
        return loop;
    }

    private static ILVariable? MoveNextReceiver(Transfer test)
    {
        if (test.Children is [ComparisonValue comparison]) test = (Transfer)comparison.Children[0];
        if (test.Children is [Instruction { Operation: BoundCall call, Children: [LdLoc receiver] }] &&
            CallTargetFacts.IsInstanceCall(call, nameof(System.Collections.IEnumerator.MoveNext))) return receiver.Variable;
        return null;
    }

    private static ILVariable? FindCurrentStore(Flow body, ILVariable enumerator)
    {
        body = FlowSequence.First(body);
        StLoc? store = body switch
        {
            Operations { Block.Statements: [var first, ..] } => first,
            AssignValue assignment => assignment.Store,
            _ => null
        };
        if (store is not { Variable: { } item, Value: Instruction value } ||
            value.Children is not [LdLoc receiver] || receiver.Variable != enumerator) return null;
        if (value.Operation is BoundCall call && CallTargetFacts.IsInstanceCall(call, "get_Current")) return item;
        // ILInlining may fold a trivial Current getter into its backing field.
        if (value.Operation is BoundLoadField) return item;
        return null;
    }
}
