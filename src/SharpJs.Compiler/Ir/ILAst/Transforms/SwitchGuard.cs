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

using ICSharpCode.Decompiler.Util;
using SharpJs.Compiler.Ir.ILAst;

namespace SharpJs.Compiler.Ir;

internal static partial class MethodStructurer
{
    // ILSpy 已完成 switch 识别。有时仍会留下一个短区间守卫，如 (uint)(x + 2) <= 1。
    // 只合入同一不可变读上的少量互斥标签，较大区间仍保留一次比较。
    private static Selection? MergeGuard(Transfer test, Flow yes, Flow no)
    {
        if ((yes as Selection ?? no as Selection) is not { IsString: false, IsWide: false, Selector: LdLoc selector } sw ||
            selector.Variable.AddressCount != 0 ||
            !MatchComparison(test, selector.Variable, out var kind, out int constant, out int offset)) return null;
        var values = GuardValues(kind, constant, yes != sw);
        if (values.Count() is 0 or > 6) return null;
        // 先在比较域中取值，最后按 CIL 的 i4 回绕还原原始键。对 64 位区间先平移会丢失回绕。
        var keys = values.Values.Select(v => (int?)unchecked((int)v + offset)).Order().ToArray();
        if (sw.Arms.Any(a => a.Labels.Intersect(keys).Any())) return null;
        return sw with { Arms = [new SwitchArm(keys, yes == sw ? no : yes, false), .. sw.Arms] };
    }

    internal static LongSet GuardValues(IrCmpKind kind, int constant, bool taken)
    {
        bool unsigned = kind is IrCmpKind.LtUn or IrCmpKind.LeUn or IrCmpKind.GtUn or IrCmpKind.GeUn;
        long min = unsigned ? 0 : int.MinValue;
        long end = unsigned ? (long)uint.MaxValue + 1 : (long)int.MaxValue + 1;
        long k = unsigned ? (uint)constant : constant;
        var range = kind switch
        {
            IrCmpKind.Eq or IrCmpKind.NeUn => new LongSet(k),
            IrCmpKind.Lt or IrCmpKind.LtUn or IrCmpKind.Ge or IrCmpKind.GeUn => new LongSet(new LongInterval(min, k)),
            IrCmpKind.Le or IrCmpKind.LeUn or IrCmpKind.Gt or IrCmpKind.GtUn => new LongSet(new LongInterval(min, k + 1)),
            _ => throw new ArgumentOutOfRangeException(nameof(kind))
        };
        bool inverse = kind is IrCmpKind.NeUn or IrCmpKind.Ge or IrCmpKind.GeUn or IrCmpKind.Gt or IrCmpKind.GtUn;
        return taken != inverse ? range : new LongSet(new LongInterval(min, end)).ExceptWith(range);
    }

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
}
