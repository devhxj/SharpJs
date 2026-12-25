// Copyright (c) 2017 Siegfried Pammer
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


// Adapted from ILSpy InlineReturnTransform.CanModifyInstructions for reduced switch arms.
using SharpJs.Compiler.Ir.ILAst;

namespace SharpJs.Compiler.Ir;

internal static partial class MethodStructurer
{
    private static bool InlineReturns(StructuredMethodIr function, Selection selection, ILVariable variable)
    {
        if (variable is not { Kind: VariableKind.Local or VariableKind.Merge, LoadCount: 1, AddressCount: 0 })
            return false;

        // Each break is an edge to this exact return. Validate the entire join
        // before editing any arm. An existing throw or return needs no change.
        var stores = new List<(int Index, StLoc Store)>();
        for (int i = 0; i < selection.Arms.Length; i++)
        {
            var arm = selection.Arms[i];
            if (!arm.Break) continue;
            var tail = arm.Body;
            while (tail is Sequence sequence) tail = sequence.Next;
            var store = tail switch
            {
                Operations { Block: { Exit.End: FallThrough, Statements: [.., var last] } } => last,
                AssignValue assignment => assignment.Store,
                _ => null
            };
            if (store?.Variable != variable) return false;
            stores.Add((i, store));
        }
        if (stores.Count == 0 || stores.Count != variable.StoreCount) return false;

        foreach (var (index, store) in stores)
        {
            var arm = selection.Arms[index];
            store.Value.Origin ??= store.Origin;
            selection.Arms[index] = arm with { Body = ReplaceTail(arm.Body, new ReturnValue(store.Value)), Break = false };
        }
        variable.StoreCount = variable.LoadCount = 0;
        if (variable.Kind == VariableKind.Merge) function.Merges.Remove(variable);
        return true;

        static Flow ReplaceTail(Flow flow, ReturnValue result)
        {
            if (flow is Sequence sequence) return sequence with { Next = ReplaceTail(sequence.Next, result) };
            if (flow is Operations ops)
            {
                var statements = ops.Block.Statements;
                statements.RemoveAt(statements.Count - 1);
                if (statements.Count != 0) return new Sequence(ops, result);
            }
            return result;
        }
    }
}
