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

// Adapted from ILSpy NullCoalescingTransform.TransformRefTypes. A CIL dup
// feeds both the branch test and a merge store in the verified stack graph.
using static SharpJs.Compiler.Ir.MethodStructurer;

namespace SharpJs.Compiler.Ir.ILAst;

/// <summary>把同一次对象测试及其受保护的操作恢复为短路表达式。</summary>
/// <remarks>先匹配写回，再匹配取值和可选访问。失败时保留原控制流及所有临时变量。</remarks>
internal static partial class NullExpressionTransform
{
    /// <summary>首个合流已恢复为表达式时，紧随其后的判空可直接消费该值。</summary>
    /// <remarks>只允许在空分支替换无地址的临时合流槽。可观察的局部赋值、
    /// 回退里的额外操作及对旧值的读取仍保留原控制流和异常时机。</remarks>
    internal static bool TryCoalesceMerge(StructuredMethodIr function, Flow head, Choice choice)
    {
        if (head is not AssignValue { Store: { Variable: { Kind: VariableKind.Merge, StackType: StackType.Object,
                AddressCount: 0, StoreCount: 2, LoadCount: 2 } slot, Value.ResultType: StackType.Object } seed } ||
            choice.Test is not { End: Predicate { ConditionType: StackType.Object } branch,
                Children: [LdLoc { IsAddress: false } test] } || test.Variable != slot ||
            (branch.BranchWhenTrue ? choice.Yes : choice.No) != null ||
            (branch.BranchWhenTrue ? choice.No : choice.Yes) is not Operations
                { Block: { Statements: [var replacement], Exit.End: FallThrough } } ||
            replacement.Variable != slot || replacement.Value.ResultType != StackType.Object ||
            replacement.Value.Reads(slot) || seed.Value.Reads(slot)) return false;

        seed.Children[0] = new NullCoalescingValue(seed.Value, replacement.Value, choice.Test.Origin);
        slot.StoreCount--;
        slot.LoadCount--;
        function.Rewrites++;
        return true;
    }

    internal static Flow? TryRewrite(StructuredMethodIr function, ILBlock head, Flow next) =>
        TryCoalescingAssignment(function, head, next) ??
        TryCoalesce(function, head, next) ??
        TryNullPropagation(function, head, next);

    private static Flow? TryCoalesce(StructuredMethodIr function, ILBlock block, Flow next)
    {
        var stores = block.Statements;
        if (stores.LastOrDefault() is not
            { Variable: { Kind: VariableKind.Merge, StackType: StackType.Object, LoadCount: 1 } merge,
              Value: LdLoc { Variable: { StackType: StackType.Object, AddressCount: 0 } source } } seed) return null;

        Transfer test;
        ILInstruction fallback;
        switch (next)
        {
            case Choice { Test.End: Predicate branch } choice:
                // Only the null edge may replace the seed. The fallback must
                // have no other statements, including a possible throw.
                if (merge.StoreCount != 2 || (branch.BranchWhenTrue ? choice.Yes : choice.No) is not null ||
                    (branch.BranchWhenTrue ? choice.No : choice.Yes) is not Operations
                        { Block: { Statements: [var replacement], Exit.End: FallThrough } } ||
                    replacement.Variable != merge) return null;
                test = choice.Test;
                fallback = replacement.Value;
                break;
            case ReturnValue { Value: ConditionalValue { Test.End: Predicate branch } result }:
                if (merge.StoreCount != 1 || (branch.BranchWhenTrue ? result.WhenTrue : result.WhenFalse)
                    is not LdLoc kept || kept.Variable != merge) return null;
                test = result.Test;
                fallback = branch.BranchWhenTrue ? result.WhenFalse : result.WhenTrue;
                break;
            default:
                return null;
        }

        if (test is not { End: Predicate { ConditionType: StackType.Object }, Children: [LdLoc condition] } ||
            condition.Variable != source || fallback.Reads(merge) || fallback.ResultType != StackType.Object)
            return null;

        var left = ConsumeTestedValue(function, stores, seed, source);
        var value = new NullCoalescingValue(left, fallback, test.Origin ?? left.Origin);
        merge.StoreCount--;
        if (next is Choice) return new AssignValue(new StLoc(merge, value, seed.Origin));
        merge.LoadCount--;
        function.Merges.Remove(merge);
        return new ReturnValue(value);
    }

    private static ILInstruction ConsumeTestedValue(StructuredMethodIr function, List<StLoc> stores,
        StLoc seed, ILVariable source)
    {
        stores.RemoveAt(stores.Count - 1);
        source.LoadCount--;
        // Consume a single-use spill only if nothing runs between the original
        // evaluation and this test. A getter or call must execute exactly once.
        if (source is { Kind: VariableKind.StackSlot, IsSingleDefinition: true, LoadCount: 1 } &&
            stores.LastOrDefault() is { } producer && producer.Variable == source)
        {
            stores.RemoveAt(stores.Count - 1);
            function.Temporaries.Remove(source);
            source.LoadCount = source.StoreCount = 0;
            return producer.Value;
        }
        return seed.Value;
    }
}
