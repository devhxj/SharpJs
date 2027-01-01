using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Ir.ILAst;
using SharpJs.Compiler.Metadata;
using Xunit;
using static SharpJs.Compiler.Ir.MethodStructurer;

namespace SharpJs.Compiler.Tests;

/// <summary>直接验证优化器的宽度证明，覆盖 Roslyn 会在写入 CIL 之前消去的常量组合。</summary>
public sealed class IntegerProjectionTests
{
    private static Instruction Word(int value) => new(new BoundLoadConst(StackType.Int32, value), StackType.Int32, [], null);

    private static Instruction Convert(IrConvKind kind, ILInstruction value)
    {
        var target = NumericConversion.For(kind).Stack;
        return new(new BoundConv(target, kind, value.ResultType!.Value), target, [value], null);
    }

    private static Instruction? Project(Instruction conversion) =>
        (Instruction?)IntegerWidth.Narrow((BoundConv)conversion.Operation, conversion.Children[0], conversion);

    [Theory]
    [InlineData(IrConvKind.I8, -1L)]
    [InlineData(IrConvKind.U8, 4294967295L)]
    [InlineData(IrConvKind.I, -1L)]
    [InlineData(IrConvKind.U, 4294967295L)]
    public void ExtensionsCanShareTheLowWordButNotTheOrdering(IrConvKind kind, long expected)
    {
        var low = Word(-1);
        var wide = Convert(kind, low);
        Assert.Equal(-1L, IntegerWidth.Constant(low));
        Assert.Equal(expected, IntegerWidth.Constant(wide));
        Assert.Same(low, Project(Convert(IrConvKind.U4, wide)));
        Assert.Null(Project(Convert(IrConvKind.OvfI4, wide)));
        Assert.Null(Project(Convert(IrConvKind.OvfU4Un, wide)));
        var opposite = Convert(expected < 0 ? IrConvKind.U8 : IrConvKind.I8, Word(-1));
        Assert.Null(IntegerWidth.CommonWords(wide, opposite));
        Assert.Equal(expected > 0, IntegerWidth.CommonWords(wide, Word(1))!.Value.ZeroExtended);
    }

    [Theory]
    [InlineData(IrConvKind.R4, IrConvKind.I8, IrConvKind.R4)]
    [InlineData(IrConvKind.R4, IrConvKind.U8, IrConvKind.RUn)]
    [InlineData(IrConvKind.R8, IrConvKind.I8, IrConvKind.R8)]
    [InlineData(IrConvKind.R8, IrConvKind.U8, IrConvKind.RUn)]
    public void RemovingAnExtensionPreservesUnsignedInterpretationAndFloatRounding(
        IrConvKind result, IrConvKind extension, IrConvKind rewritten)
    {
        var argument = new LdLoc(new(VariableKind.Parameter, StackType.Int32));
        var projected = Project(Convert(result, Convert(extension, argument)));
        Assert.NotNull(projected);
        Assert.Same(argument, Assert.Single(projected.Children));
        Assert.Equal(new BoundConv(StackType.Float64, rewritten, StackType.Int32)
            { RoundToSingle = result == IrConvKind.R4 }, projected.Operation);
        // i8 的源可能有有效高位。即使目标只有 24 位有效数字也不能截掉整数的高位。
        Assert.Null(Project(Convert(result, new LdLoc(new(VariableKind.Parameter, StackType.Int64)))));
    }

    [Fact]
    public void BooleanComparisonAndNarrowStorageStillRequireTheirOwnCoercion()
    {
        var comparison = new Instruction(new BoundBinary(StackType.Int32, IrBinaryOp.Ceq, false),
            StackType.Int32, [Word(4), Word(4)], null);
        var wide = Convert(IrConvKind.I8, comparison);
        var number = Project(Convert(IrConvKind.I4, wide));
        Assert.NotNull(number);
        Assert.Equal(new BoundConv(StackType.Int32, IrConvKind.I4, StackType.Int32), number.Operation);
        Assert.Same(comparison, Assert.Single(number.Children));
        foreach (var kind in new[] { IrConvKind.I1, IrConvKind.U1, IrConvKind.I2, IrConvKind.U2 })
        {
            var narrow = Project(Convert(kind, Convert(IrConvKind.U8, Word(-1))));
            Assert.NotNull(narrow);
            Assert.Equal(new BoundConv(StackType.Int32, kind, StackType.Int32), narrow.Operation);
        }
    }

    [Theory]
    [InlineData(IrBinaryOp.Xor, -1, 5, -6)]
    [InlineData(IrBinaryOp.Shl, 1, 63, int.MinValue)]
    [InlineData(IrBinaryOp.Shr, int.MinValue, 33, -1073741824)]
    [InlineData(IrBinaryOp.ShrUn, int.MinValue, 33, 1073741824)]
    [InlineData(IrBinaryOp.Mul, int.MinValue, -1, int.MinValue)]
    public void PropagatedConstantsUseCilShiftMasksAndUncheckedWords(IrBinaryOp op, int left, int right, int expected)
    {
        var local = new ILVariable(VariableKind.StackSlot, StackType.Int32);
        var calculation = new Instruction(new BoundBinary(StackType.Int32, op, false),
            StackType.Int32, [new LdLoc(local), Word(right)], null);
        var block = new ILBlock([new(local, Word(left), null)], new Transfer(new MethodReturn(true), [calculation], null));
        var method = new StructuredMethodIr(new MethodSignature("Run", false, new("int32", TypeSource.Other),
            new(ValueKind.Int32, "number"), [], [], [], null)) { Body = new Operations(block) };
        method.Blocks.Add(block);
        method.Temporaries.Add(local);
        new VariableAnalysis(method).Recount();
        Assert.True(new Int32Folding(method).Run());
        var folded = Assert.IsType<Instruction>(Assert.Single(block.Exit.Children));
        Assert.Equal(new BoundLoadConst(StackType.Int32, expected), folded.Operation);
    }
}
