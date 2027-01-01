using ICSharpCode.Decompiler.TypeSystem;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Ir.ILAst;
using SharpJs.Compiler.Tests.Infrastructure;
using Xunit;
using IL = ICSharpCode.Decompiler.IL;
using static SharpJs.Compiler.Tests.Infrastructure.FunctionTranslation;

namespace SharpJs.Compiler.Tests;

/// <summary>ILSpy 引入的无来源节点只能使用已证明的表示。带原始 CIL 位置的操作仍须按站点绑定。</summary>
public sealed class SyntheticValueTests
{
    private readonly struct Pair(int value)
    {
        public readonly int Value = value;
    }

    private static class Shapes
    {
        public static int Integer(int value) => value;
        public static long Long(long value) => value;
        public static nint Native(nint value) => value;
        public static float Single(float value) => value;
        public static double Double(double value) => value;
        public static object Reference(object value) => value;
        public static int? Nullable(int? value) => value;
        public static decimal Decimal(decimal value) => value;
        public static Pair Struct(Pair value) => value;
        public static Span<Pair> Span(Span<Pair> value) => value;
    }

    [Theory]
    [InlineData("Integer", StackType.Int32, 0)]
    [InlineData("Long", StackType.Int64, 0L)]
    [InlineData("Native", StackType.NativeInt, 0)]
    [InlineData("Single", StackType.Float64, 0d)]
    [InlineData("Double", StackType.Float64, 0d)]
    [InlineData("Reference", StackType.Object, null)]
    [InlineData("Nullable", StackType.ValueType, null)]
    public void SyntheticDefaultPreservesTheStackRepresentation(string method, StackType type, object? value)
    {
        using var fixture = new FunctionTranslation(typeof(Shapes));
        var (tree, bound) = fixture.Read(method);
        Return(tree).Value = new IL.DefaultValue(tree.Function!.ReturnType);
        var literal = Assert.IsType<Instruction>(Result(tree, bound));
        Assert.Equal(new BoundLoadConst(type, value), literal.Operation);
        Assert.Equal(type, literal.ResultType);
    }

    [Fact]
    public void DecimalAndCustomStructDefaultsCannotUseAnIntegerZero()
    {
        using var fixture = new FunctionTranslation(typeof(Shapes));
        var (tree, bound) = fixture.Read("Decimal");
        Return(tree).Value = new IL.DefaultValue(tree.Function!.ReturnType);
        var value = Assert.IsType<Instruction>(Result(tree, bound));
        Assert.Equal(RuntimeOp.DecimalConstant, value.Operation.RuntimeOperation);
        Assert.Equal([0, 0, 0, 0], value.Children.Select(child =>
            Assert.IsType<BoundLoadConst>(Assert.IsType<Instruction>(child).Operation).Value));
        (tree, bound) = fixture.Read("Struct");
        Return(tree).Value = new IL.DefaultValue(tree.Function!.ReturnType);
        Assert.Contains("closed struct initializer", Assert.Throws<ILAstTranslation.Rejected>(() => Result(tree, bound)).Message);
    }

    [Fact]
    public void ADefaultWithoutARangeMayUseItsEnclosingStore()
    {
        using var fixture = new FunctionTranslation(typeof(Shapes));
        var (tree, bound) = fixture.Read("Struct");
        var type = tree.Function!.ReturnType;
        var variable = tree.Function.RegisterVariable(IL.VariableKind.StackSlot, type, "initialized");
        var store = new IL.StLoc(variable, new IL.DefaultValue(type));
        var block = Assert.IsType<IL.BlockContainer>(tree.Function.Body).EntryPoint;
        block.Instructions.Insert(0, store);
        Return(tree).Value = new IL.LdLoc(variable);
        tree.OriginalRanges[store] = (16, 17);
        bound.Sites.Add(16, [new BoundInitObj("Pair", true)]);
        Assert.Equal(new BoundInitObj("Pair", false), Assert.IsType<Instruction>(Result(tree, bound)).Operation);
    }

    [Fact]
    public void SizeOfAndStackAllocationNeedAKnownLayout()
    {
        using var fixture = new FunctionTranslation(typeof(Shapes));
        var (tree, bound) = fixture.Read("Integer");
        Return(tree).Value = new IL.SizeOf(tree.Function!.ReturnType);
        Assert.Equal(new BoundLoadConst(StackType.Int32, 4), Assert.IsType<Instruction>(Result(tree, bound)).Operation);
        var pair = fixture.Read("Struct").Source.Function!.ReturnType;
        Return(tree).Value = new IL.SizeOf(pair);
        Assert.Contains("missing verified layout", Assert.Throws<ILAstTranslation.Rejected>(() => Result(tree, bound)).Message);
        (tree, bound) = fixture.Read("Span");
        Return(tree).Value = new IL.LocAllocSpan(new IL.LdcI4(4), tree.Function!.ReturnType);
        Assert.Contains("span element width", Assert.Throws<ILAstTranslation.Rejected>(() => Result(tree, bound)).Message);
    }

    [Theory]
    [InlineData(IL.PrimitiveType.I4, IrConvKind.I4)]
    [InlineData(IL.PrimitiveType.I, IrConvKind.I)]
    [InlineData(IL.PrimitiveType.R4, IrConvKind.R4)]
    [InlineData(IL.PrimitiveType.R8, IrConvKind.R8)]
    public void ImplicitConversionsAcrossStackDomainsRetainTargetWidth(IL.PrimitiveType type, IrConvKind kind)
    {
        var conversion = new IL.Conv(new IL.LdcI8(1), type, false, Sign.Signed);
        var op = ILAstTranslation.ImplicitConversion(conversion);
        Assert.NotNull(op);
        Assert.Equal(StackType.Int64, op.SourceType);
        Assert.Equal(kind, op.Kind);
        Assert.Null(ILAstTranslation.ImplicitConversion(new IL.Conv(new IL.LdcI4(1), IL.PrimitiveType.I4, false, Sign.Signed)));
    }
}
