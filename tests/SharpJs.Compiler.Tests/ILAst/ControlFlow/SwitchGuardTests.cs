using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Ir.ILAst;
using SharpJs.Compiler.Metadata;
using Xunit;
using static SharpJs.Compiler.Ir.MethodStructurer;

namespace SharpJs.Compiler.Tests;

public sealed class SwitchGuardTests
{
    private static readonly MarshalSpec Number = new(ValueKind.Int32, "number");
    private static readonly TypeInfo I4 = new("int32", TypeSource.Other);
    private readonly StructuredMethodIr _method = new(new MethodSignature("Choose", false, I4, Number,
        [new(0, "key", I4, StackType.Int32, Number, false, false, false),
         new(1, "other", I4, StackType.Int32, Number, false, false, false)], [], [], null));

    private LdLoc Key => new(_method.Parameters[0]);
    private LdLoc Other => new(_method.Parameters[1]);
    private static Instruction Constant(int value) => new(new BoundLoadConst(StackType.Int32, value), StackType.Int32, [], null);
    private static Instruction Binary(IrBinaryOp op, ILInstruction left, ILInstruction right) =>
        new(new BoundBinary(StackType.Int32, op, false), StackType.Int32, [left, right], null);
    private static Transfer Compare(ILInstruction value, IrCmpKind kind, ILInstruction bound) =>
        new(new Comparison(StackType.Int32, kind), [value, bound], null);

    private Flow Optimize(Transfer test, bool switchOnTrue = false)
    {
        var selection = new Selection(new Transfer(new SwitchTest(), [Key], null),
            [new SwitchArm([42], new ReturnValue(Constant(20)), false),
             new SwitchArm([], new ReturnValue(Constant(30)), false)]);
        var guard = new ReturnValue(Constant(10));
        _method.Body = switchOnTrue ? new Choice(test, selection, guard) : new Choice(test, guard, selection);
        FinishTranslation(_method);
        return _method.Body!;
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void AZeroGuardUsesTheCorrectArmForBothPolarities(bool positive)
    {
        var test = new Transfer(new Predicate(positive), [Key], null);
        var selection = Assert.IsType<Selection>(Optimize(test, switchOnTrue: positive));
        Assert.Equal([0], selection.Arms[0].Labels);
        Assert.Equal([42], selection.Arms[1].Labels);
        Assert.Empty(selection.Arms[2].Labels);
        var first = Assert.IsType<ReturnValue>(selection.Arms[0].Body);
        Assert.Equal(Constant(10).Operation, Assert.IsType<Instruction>(first.Value).Operation);
    }

    [Theory]
    [InlineData(IrBinaryOp.Sub, int.MaxValue)]
    [InlineData(IrBinaryOp.Add, -int.MaxValue)]
    public void GuardKeysWrapInTheInt32Domain(IrBinaryOp op, int offset)
    {
        var test = Compare(Binary(op, Key, Constant(offset)), IrCmpKind.LeUn, Constant(2));
        var selection = Assert.IsType<Selection>(Optimize(test));
        Assert.Equal([int.MinValue, int.MinValue + 1, int.MaxValue], selection.Arms[0].Labels);
        Assert.Same(_method.Parameters[0], Assert.IsType<LdLoc>(selection.Selector).Variable);
    }

    [Theory]
    [InlineData(0, false)]
    [InlineData(6, true)]
    [InlineData(7, false)]
    public void OnlySmallNonemptyRangesAreExpanded(int length, bool expand)
    {
        var body = Optimize(Compare(Key, IrCmpKind.LtUn, Constant(length)));
        if (expand)
            Assert.Equal(Enumerable.Range(0, length).Cast<int?>(), Assert.IsType<Selection>(body).Arms[0].Labels);
        else
            Assert.IsNotType<Selection>(body);
    }

    [Fact]
    public void OverlappingKeysKeepTheirOriginalPriority() =>
        Assert.IsNotType<Selection>(Optimize(Compare(Key, IrCmpKind.Eq, Constant(42))));

    [Fact]
    public void IndependentReadsCannotBeCombinedIntoOneSelection() =>
        Assert.IsNotType<Selection>(Optimize(Compare(Other, IrCmpKind.Eq, Constant(0))));

    [Fact]
    public void AVariableUpperBoundCannotBeExpanded() =>
        Assert.IsNotType<Selection>(Optimize(Compare(Key, IrCmpKind.LtUn, Other)));

    [Fact]
    public void AVariableOffsetCannotBeFolded() =>
        Assert.IsNotType<Selection>(Optimize(Compare(Binary(IrBinaryOp.Sub, Key, Other), IrCmpKind.Eq, Constant(0))));

    [Fact]
    public void MultiplicationIsNotAConstantShift() =>
        Assert.IsNotType<Selection>(Optimize(Compare(Binary(IrBinaryOp.Mul, Key, Constant(2)), IrCmpKind.Eq, Constant(0))));
}
