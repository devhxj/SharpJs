#nullable enable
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

// Adapted from HighLevelLoopTransform.MatchWhileLoop, MatchDoWhileLoop,
// MatchForLoop, MatchIncrement and UsingTransform.
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Ir.ILAst;

namespace SharpJs.Compiler.Ir;

internal static partial class MethodStructurer
{
    // Normalize innermost loops first, then match a preceding initializer and a
    // final numeric increment. Never change the lifetime of a captured counter.
    private static Flow HighLevelLoops(StructuredMethodIr function, Flow flow)
    {
        Flow Visit(Flow node) => HighLevelLoops(function, node);
        switch (flow)
        {
            case Sequence(var first, var next):
                var left = Visit(first);
                var right = Visit(next);
                if (Last(left) is { } prefix && TryFor(prefix, right, out var counted)) right = counted;
                if (Last(left) is { } resourcePrefix && TryUsing(function, resourcePrefix, right, out var usingFlow)) right = usingFlow;
                return new Sequence(left, right);
            case Choice choice:
                return choice with { Yes = choice.Yes is null ? null : Visit(choice.Yes), No = choice.No is null ? null : Visit(choice.No) };
            case For counter:
                return counter with { Body = Visit(counter.Body) };
            case ForEach iteration:
                return iteration with { Body = Visit(iteration.Body) };
            case DoWhile loop:
                return loop with { Body = Visit(loop.Body) };
            case While loop:
                return AnnotateEnumeratorIteration(function, loop with { Body = Visit(loop.Body) });
            case Forever forever:
                if (ExtractExit(forever.Body, out var guard, out var rest, out var exit) && rest != null)
                    return new Sequence(new While(guard, Visit(rest)), Visit(exit));
                return new Forever(Visit(forever.Body));
            case Selection selection:
                return selection with { Arms = [.. selection.Arms.Select(a => a with { Body = Visit(a.Body) })] };
            case Protected region:
                return RewriteChildren(region, Visit);
            case Label { Iteration: true, Body: Forever outer } label:
                return label with { Body = new Forever(Visit(outer.Body)) };
            case Label or Dispatch:
                return RewriteChildren(flow, Visit);
            default:
                return flow;
        }

        bool TryFor(ILBlock prefix, Flow following, out Flow result)
        {
            result = following;
            if (following is Sequence seq && TryFor(prefix, seq.First, out var start))
            {
                result = seq with { First = start };
                return true;
            }
            if (following is For translated)
            {
                result = (Flow?)MatchArrayIteration(function, prefix, translated) ?? translated;
                return true;
            }
            if (following is not While loop || ContainsContinue(loop.Body) || Last(loop.Body) is not { } tail ||
                tail.Statements.LastOrDefault() is not { Variable: { Kind: VariableKind.Local, AddressCount: 0,
                    StoreCount: 2, StackType: StackType.Int32 } variable,
                    Value: Instruction { Operation: BoundBinary { Op: IrBinaryOp.Add or IrBinaryOp.Sub },
                        Children: [LdLoc load, Instruction { Operation: BoundLoadConst }] } } step ||
                load.Variable != variable || !loop.Condition.Test.Reads(variable) ||
                prefix.Statements.LastOrDefault() is not { } init || init.Variable != variable || init.Reads(variable))
                return false;
            prefix.Statements.RemoveAt(prefix.Statements.Count - 1);
            tail.Statements.RemoveAt(tail.Statements.Count - 1);
            variable.IsCounter = true;
            var counted = new For(init, loop.Condition, step, loop.Body);
            result = (Flow?)MatchArrayIteration(function, prefix, counted) ?? counted;
            return true;
        }
        // A continue to the test must not start executing an extracted step.
        // A nested loop owns its own continue instructions.
        static ILBlock? Last(Flow node) => node switch
        {
            Sequence seq => Last(seq.Next),
            Operations ops => ops.Block,
            _ => null
        };
    }

    // Early returns can make a pre-test loop look infinite during region
    // reduction. Only a leading test with no preceding work can move to the
    // while header. Its return arm then becomes the loop's continuation.
    private static bool ExtractExit(Flow flow, out Guard guard, out Flow? rest, out Flow exit)
    {
        if (flow is Sequence(Operations { Block.Statements.Count: 0 }, Choice choice) &&
            (choice.Yes is null || choice.No is null) &&
            (choice.Yes ?? choice.No) is Operations { Block.Exit.End: MethodReturn } arm)
        {
            guard = new Guard(choice.Test, choice.Yes is null);
            rest = null;
            exit = arm;
            return true;
        }
        if (flow is Sequence(var first, var next) && ExtractExit(first, out guard, out rest, out exit))
        {
            rest = rest == null ? next : new Sequence(rest, next);
            return true;
        }
        guard = null!;
        rest = exit = null!;
        return false;
    }

    // A successful newobj cannot yield null. Elide only the null guard of a
    // known Dispose call. Every other resource keeps its guard and the exact
    // verified receiver. The protected region, including CLR search policy and
    // every other cleanup statement, remains verbatim.
    private static bool TryUsing(StructuredMethodIr function, ILBlock prefix, Flow following, out Flow result)
    {
        result = following;
        if (following is Sequence sequence)
        {
            if (!TryUsing(function, prefix, sequence.First, out var first)) return false;
            result = sequence with { First = first };
            return true;
        }
        if (following is not Protected { Fault: false, Cleanup: Sequence(
                Operations { Block.Statements.Count: 0 }, Choice choice) } region ||
            prefix.Statements.LastOrDefault() is not { } store ||
            store.Variable is not { AddressCount: 0, StoreCount: 1 } resource ||
            resource.Kind == VariableKind.Merge ||
            !TryGuardedDispose(choice, resource, out var dispose)) return false;

        if (store.Value is Instruction { Operation: BoundNewObj { IsValueType: false } })
        {
            result = region with { Cleanup = dispose };
            function.Rewrites++;
            function.Decisions.Add("using: non-null resource");
            return true;
        }
        return false;
    }

    private static bool TryGuardedDispose(Choice choice, ILVariable resource, out Flow dispose)
    {
        dispose = null!;
        if (choice.Test is not { End: Predicate { ConditionType: StackType.Object } check, Children: [LdLoc tested] } ||
            tested.Variable != resource) return false;

        Flow? present = check.BranchWhenTrue ? choice.Yes : choice.No;
        Flow? absent = check.BranchWhenTrue ? choice.No : choice.Yes;
        if (absent is Operations { Block.Statements.Count: 0, Block.Exit.End: FallThrough }) absent = null;
        if (absent is not null || present is not Operations { Block: {
                Statements: [{ Variable: null, Value: Instruction { Operation: BoundCall call, Children: [LdLoc receiver] } }],
                Exit.End: FallThrough } } ||
            receiver.Variable != resource || !IsDisposeCall(call, out _)) return false;

        dispose = present;
        return true;
    }

    internal static bool IsDisposeCall(BoundOperation operation, out BoundCall call)
    {
        call = null!;
        if (operation is not BoundCall { ResultType: null, Arity: 1 } candidate) return false;
        switch (candidate.Target)
        {
            case IrInstanceCallTarget target:
                var metadata = target.Assembly.Metadata;
                var definition = metadata.GetMethodDefinition(target.Handle);
                if (target.IsConstructorCall || target.ReceiverIsValueType || target.ReceiverIsByRef ||
                    !string.Equals(metadata.GetString(definition.Name), "Dispose", StringComparison.Ordinal) ||
                    definition.GetParameters().Count != 0) return false;
                call = candidate;
                return true;
            case IrBoundCallTarget bound:
                var signature = bound.Binding.FullSignature;
                if (bound.Binding.Status != BindingStatus.Bound ||
                    !signature.StartsWith("instance ", StringComparison.Ordinal) ||
                    !signature.EndsWith("::Dispose()", StringComparison.Ordinal)) return false;
                call = candidate;
                return true;
            default:
                return false;
        }
    }
}
