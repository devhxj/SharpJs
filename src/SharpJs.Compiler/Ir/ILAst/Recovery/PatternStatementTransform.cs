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
    /// <summary>识别从零开始、每次加一且严格小于同一数组长度的循环。计数器在循环体中不能被改写。</summary>
    internal static LdLoc? ArrayLimit(For loop)
    {
        var guard = loop.Condition;
        if (loop.Start.Variable is not { StoreCount: 2, AddressCount: 0 } index ||
            loop.Start.Value is not Instruction { Operation: BoundLoadConst { Value: 0 } } ||
            loop.Step.Value is not Instruction { Operation: BoundBinary { Type: StackType.Int32, Op: IrBinaryOp.Add },
                Children: [_, Instruction { Operation: BoundLoadConst { Value: 1 } }] } ||
            guard.Test.End is not Comparison { OperandType: StackType.Int32 } comparison ||
            comparison.Kind != (guard.Positive ? IrCmpKind.Lt : IrCmpKind.Ge) ||
            guard.Test.Children is not [LdLoc counter,
                Instruction { Operation: BoundConv { Kind: IrConvKind.I4 },
                    Children: [Instruction { Operation: BoundArrayLength, Children: [LdLoc array] }] }] ||
            counter.Variable != index || array.Variable is not
                { Kind: VariableKind.Local or VariableKind.StackSlot, IsSingleDefinition: true })
            return null;
        return array;
    }

    /// <summary>仅将从零开始、逐项访问固定长度类型化数组的循环恢复为 for-of。</summary>
    /// <remarks>元素读取不能越过可能抛出异常或有副作用的操作。无符号数组仍需保留 CIL 加载时的符号解释。</remarks>
    private static ForEach? MatchArrayIteration(StructuredMethodIr function, ILBlock prefix, For loop)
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

        var first = FlowSequence.First(loop.Body);
        if (first is not Operations { Block.Statements: [var statement, ..] } ||
            FindElement(statement) is not { } location) return null;

        var (parent, position) = location;
        var element = (Instruction)parent.Children[position];
        var load = (BoundLoadElem)element.Operation;
        var item = new ILVariable(VariableKind.StackSlot, load.Type)
        {
            DeclareAtStore = true, IsIterationVariable = true, StoreCount = 1, LoadCount = 1
        };
        function.Temporaries.Add(item);
        ILInstruction operand = new LdLoc(item, element.Origin);
        if (layout.Storage.ReadCoercion(load.CoerceKind) == "i4")
            operand = new Instruction(new BoundConv(load.Type, IrConvKind.I4, load.Type), load.Type, [operand], element.Origin);
        parent.Children[position] = operand;
        index.StoreCount = index.LoadCount = 0;
        source.LoadCount--;
        return new ForEach([item], array, loop.Body);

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
