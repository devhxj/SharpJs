// Copyright (c) 2016 Daniel Grunwald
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


// Adapted from ILSpy SwitchAnalysis.AnalyzeBlock, SwitchDetection.UseCSharpSwitch
// and AdjustLabels. SharpJs partitions the signed i4 domain, including wraparound.
using SharpJs.Compiler.Ir.ILAst;

namespace SharpJs.Compiler.Ir;

internal static partial class MethodStructurer
{
    private static ILInstruction Unshift(ILInstruction selector, out int offset)
    {
        if (selector is Instruction { Operation: BoundBinary { Type: StackType.Int32,
                Op: IrBinaryOp.Add or IrBinaryOp.Sub } binary,
            Children: [var input, Instruction { Operation: BoundLoadConst { Value: int k } }] })
        {
            offset = binary.Op == IrBinaryOp.Add ? unchecked(-k) : k;
            return input;
        }
        offset = 0;
        return selector;
    }

    // 用半开区间表示 i4 域，最右端可以是 int.MaxValue + 1，不能先截断为 int。
    private readonly record struct Interval(long Start, long End);

    private static bool MatchComparison(Transfer test, ILVariable variable, out IrCmpKind kind,
        out int constant, out int offset)
    {
        constant = offset = 0;
        kind = default;
        switch (test)
        {
            case { End: Comparison { OperandType: StackType.Int32 } cmp,
                    Children: [_, Instruction { Operation: BoundLoadConst { Value: int k } }] }:
                kind = cmp.Kind;
                constant = k;
                break;
            case { End: Predicate { ConditionType: StackType.Int32 } branch }:
                kind = branch.BranchWhenTrue ? IrCmpKind.NeUn : IrCmpKind.Eq;
                break;
            default:
                return false;
        }
        return Unshift(test.Children[0], out offset) is LdLoc load && load.Variable == variable;
    }

    /// <summary>按 CIL 的有符号或无符号比较切分取值范围，供 MergeGuard 验证分支键互不重叠。</summary>
    private static void Partition(List<Interval> domain, IrCmpKind kind, int constant, int offset,
        List<Interval> yes, List<Interval> no)
    {
        // A comparison changes truth only at the comparison point, its
        // successor, or the signed/unsigned wrap point of (x - offset).
        Span<int> cuts = [offset, unchecked(int.MinValue + offset), unchecked(constant + offset),
            unchecked(constant + offset + 1)];
        cuts.Sort();
        foreach (var range in domain)
        {
            var start = range.Start;
            foreach (var cut in cuts)
            {
                if (cut <= start || cut >= range.End) continue;
                Add(start, cut);
                start = cut;
            }
            Add(start, range.End);
        }

        void Add(long start, long end)
        {
            var value = unchecked((int)start - offset);
            var match = kind switch
            {
                IrCmpKind.Eq => value == constant,
                IrCmpKind.NeUn => value != constant,
                IrCmpKind.Lt => value < constant,
                IrCmpKind.Le => value <= constant,
                IrCmpKind.Gt => value > constant,
                IrCmpKind.Ge => value >= constant,
                IrCmpKind.LtUn => (uint)value < (uint)constant,
                IrCmpKind.LeUn => (uint)value <= (uint)constant,
                IrCmpKind.GtUn => (uint)value > (uint)constant,
                IrCmpKind.GeUn => (uint)value >= (uint)constant,
                _ => throw new ArgumentOutOfRangeException(nameof(kind))
            };
            (match ? yes : no).Add(new Interval(start, end));
        }
    }
}
