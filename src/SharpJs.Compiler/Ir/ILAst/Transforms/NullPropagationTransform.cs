// Copyright (c) 2018 Daniel Grunwald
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


// Adapted from ILSpy NullPropagationTransform.TryNullPropagation,
// IsValidAccessChain and TryNullPropForVoidCall for reference receivers.
using static SharpJs.Compiler.Ir.MethodStructurer;

namespace SharpJs.Compiler.Ir.ILAst;

internal static partial class NullExpressionTransform
{
    private static Flow? TryNullPropagation(StructuredMethodIr function, ILBlock head, Flow next)
    {
        if (head.Exit is not { End: Predicate { ConditionType: StackType.Object } branch,
            Children: [LdLoc { Variable: { StackType: StackType.Object, AddressCount: 0 } tested }] } test)
            return null;

        switch (next)
        {
            case ReturnValue { Value: ConditionalValue value } when value.Test == test:
                return TryValue(value) is { } result ? new ReturnValue(result) : null;
            case AssignValue { Store: { Value: ConditionalValue value } store } when value.Test == test:
                return TryValue(value) is { } assigned
                    ? new AssignValue(new StLoc(store.Variable, assigned, store.Origin)) : null;
            case Choice choice when choice.Test == test:
                return TryVoidCall(branch.BranchWhenTrue ? choice.Yes : choice.No,
                    branch.BranchWhenTrue ? choice.No : choice.Yes);
            default:
                return null;
        }

        ILInstruction? TryValue(ConditionalValue value)
        {
            var present = branch.BranchWhenTrue ? value.WhenTrue : value.WhenFalse;
            var fallback = branch.BranchWhenTrue ? value.WhenFalse : value.WhenTrue;
            // A nullable member could trigger the fallback on a non-null receiver.
            // Also keep managed null distinct from JS undefined for reference results.
            if (present is not Instruction { Operation: BoundLoadField or BoundCall } access ||
                !(access.ResultType is StackType.Int32 or StackType.Int64 or StackType.Float64 or StackType.NativeInt ||
                  access.ResultType == StackType.Object &&
                  fallback is Instruction { Operation: BoundLoadConst { Value: null } }) ||
                fallback.ResultType != access.ResultType || !MatchReceiver(access)) return null;
            return new NullCoalescingValue(new OptionalAccess(access, test.Origin), fallback, test.Origin);
        }

        Flow? TryVoidCall(Flow? present, Flow? absent)
        {
            // A one-sided guard must rejoin. For two returning arms, preserve
            // the return even inside a loop or another conditional.
            if (present is not Operations { Block: var body } operations ||
                !(absent is null && body.Exit.End is FallThrough ||
                  absent is Operations { Block: { Statements.Count: 0, Exit.End: MethodReturn { HasValue: false } } }
                      && body.Exit.End is MethodReturn { HasValue: false } ||
                  absent is Operations { Block: { Statements.Count: 0, Exit.End: FallThrough jump } } && body.Exit.End == jump))
                return null;
            var stores = body.Statements;
            if (stores.LastOrDefault() is not { Variable: null,
                Value: Instruction { Operation: BoundCall or BoundInvokeDelegate } call } effect) return null;

            // An ordinary invocation snapshots an effectful argument before
            // checking the receiver. A guarded delegate has already passed the
            // check, and needs no method lookup before evaluating the argument.
            var argument = stores.Count == 2 ? stores[0] : null;
            if (stores.Count != 1 && !(argument is { Variable: { Kind: VariableKind.StackSlot,
                IsSingleDefinition: true, LoadCount: 1 } spill } && call is
                { Operation: BoundInvokeDelegate, Children: [_, LdLoc load] } && load.Variable == spill))
                return null;
            if (!MatchReceiver(call)) return null;
            if (argument?.Variable is { } temporary)
            {
                call.Children[1] = argument.Value;
                temporary.StoreCount = temporary.LoadCount = 0;
                function.Temporaries.Remove(temporary);
                stores.RemoveAt(0);
            }
            stores[0] = new StLoc(null, new OptionalAccess(call, test.Origin), effect.Origin);
            return operations;
        }

        bool MatchReceiver(Instruction access)
        {
            // Only the first access is guarded. Extending through an ordinary
            // dereference would suppress a managed NullReferenceException.
            if (access.Children is not [LdLoc receiver, ..] || access.Operation is not (
                BoundLoadField { ReceiverIsByRef: false, ReceiverIsValueType: false, NeedsClone: false } or
                BoundCall { CloneReturn: false, Target: IrInstanceCallTarget {
                    ReceiverIsValueType: false, ReceiverIsByRef: false, ConstrainedNeedsBox: false,
                    IsConstructorCall: false } } or BoundInvokeDelegate { CloneReturn: false })) return false;
            // Roslyn can emit call for a guarded nonvirtual method. A base
            // call to a virtual method must still name its declaring prototype.
            if (access.Operation is BoundCall { Target: IrInstanceCallTarget { RequiresNullCheck: false } method } &&
                method.Assembly.Metadata.GetMethodDefinition(method.Handle).Attributes
                    .HasFlag(System.Reflection.MethodAttributes.Virtual)) return false;
            if (receiver.Variable == tested)
            {
                tested.LoadCount--;
                return true;
            }
            // dup leaves the same object on the stack on both edges. Remove
            // the seed only when this access is its sole surviving reader.
            var merge = receiver.Variable;
            if (merge is not { Kind: VariableKind.Merge, StackType: StackType.Object, IsSingleDefinition: true, LoadCount: 1 } ||
                head.Statements.LastOrDefault() is not { Value: LdLoc copy } seed ||
                seed.Variable != merge || copy.Variable != tested) return false;
            access.Children[0] = ConsumeTestedValue(function, head.Statements, seed, tested);
            merge.LoadCount = merge.StoreCount = 0;
            function.Merges.Remove(merge);
            return true;
        }
    }
}
