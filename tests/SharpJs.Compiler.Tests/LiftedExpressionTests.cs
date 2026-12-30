using ICSharpCode.Decompiler.TypeSystem;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Ir.ILAst;
using SharpJs.Compiler.Tests.Infrastructure;
using Xunit;
using IL = ICSharpCode.Decompiler.IL;
using static SharpJs.Compiler.Tests.Infrastructure.FunctionTranslation;

namespace SharpJs.Compiler.Tests;

/// <summary>直接检查 ILSpy 提升运算的真值表。优化后的分支排列可以变化，缺值和求值次数必须不变。</summary>
public sealed class LiftedExpressionTests
{
    private static class Operators
    {
        public static bool Equal(int? a, int? b) => Left(a) == Right(b);
        private static int? Left(int? value) => value;
        private static int? Right(int? value) => value;
        public static int? Add(int? a, int? b) => a + b;
        public static Measure? Sum(Measure? a, Measure? b) => a + b;
        public static Measure? Negative(Measure? a) => -a;
        public static int? Complement(int? a) => ~a;
        public static long? Widen(int? a) => (long?)a;
    }

    private readonly struct Measure(int value)
    {
        private readonly int _value = value;
        public static Measure operator +(Measure a, Measure b) => new(a._value + b._value);
        public static Measure operator -(Measure a) => new(-a._value);
    }

    // ILSpy 对外公开提升后的方法契约。使用测试程序集的实际运算符，保留方法定义和原始参数。
    private sealed class LiftedMethod : ICSharpCode.Decompiler.TypeSystem.Implementation.SpecializedMethod,
        ICSharpCode.Decompiler.CSharp.Resolver.ILiftedOperator
    {
        public LiftedMethod(IMethod method) : base(method, method.Substitution)
        {
            NonLiftedParameters = method.Parameters;
            NonLiftedReturnType = method.ReturnType;
            Parameters = CreateParameters(type => NullableType.Create(method.Compilation, type));
            ReturnType = NullableType.Create(method.Compilation, method.ReturnType);
        }

        public IReadOnlyList<IParameter> NonLiftedParameters { get; }
        public IType NonLiftedReturnType { get; }
    }

    [Theory]
    [InlineData("Negative", 1)]
    [InlineData("Sum", 2)]
    public void UserDefinedOperatorOnlyExecutesForPresentOperands(string method, int count)
    {
        using var fixture = new FunctionTranslation(typeof(Operators));
        var (tree, bound) = fixture.Read(method);
        var original = Assert.Single(tree.Function!.Descendants.OfType<IL.Call>(), c => c.Method.IsOperator);
        var call = new IL.Call(new LiftedMethod(original.Method));
        for (int i = 0; i < count; i++) call.Arguments.Add(Parameter(tree, i));
        var whenPresent = Lifted(tree, bound, call, op => op is BoundCall { Target: IrInternalStaticCallTarget });
        Assert.Null(Constant(whenPresent.WhenFalse));
        if (count == 2)
        {
            whenPresent = Assert.IsType<ConditionalValue>(whenPresent.WhenTrue);
            Assert.Null(Constant(whenPresent.WhenFalse));
        }
        var invocation = Assert.IsType<Instruction>(whenPresent.WhenTrue);
        Assert.Equal(count, Assert.IsType<BoundCall>(invocation.Operation).Arity);
        Assert.Equal(count, invocation.Children.Length);
    }

    [Theory]
    [InlineData(IL.ComparisonKind.Equality, 1, 0)]
    [InlineData(IL.ComparisonKind.Inequality, 0, 1)]
    [InlineData(IL.ComparisonKind.LessThan, 0, 0)]
    public void NullComparisonKeepsBothOperandsEager(IL.ComparisonKind kind, int bothMissing, int oneMissing)
    {
        using var fixture = new FunctionTranslation(typeof(Operators));
        var (tree, bound) = fixture.Read("Equal");
        var calls = tree.Function!.Descendants.OfType<IL.Call>().Where(c => c.Method.Name is "Left" or "Right").ToArray();
        Assert.Equal(2, calls.Length);
        var ret = Return(tree);
        var entry = Assert.IsType<IL.BlockContainer>(tree.Function.Body).EntryPoint;
        entry.Instructions.Clear();
        entry.Instructions.Add(ret);
        // 保留原始调用和位置，只将 C# 的 HasValue 分支收缩成 ILSpy 的提升比较。
        foreach (var call in calls) call.ReplaceWith(new IL.Nop());
        Return(tree).Value = new IL.Comp(kind, IL.ComparisonLiftingKind.CSharp, IL.StackType.I4, Sign.Signed,
            calls[0], calls[1]);
        var method = Translate(tree, bound);
        var block = Assert.Single(method.Blocks);
        var outer = Assert.IsType<ConditionalValue>(Assert.Single(block.Exit.Children));
        var present = Assert.IsType<ConditionalValue>(outer.WhenTrue);
        var comparison = Assert.IsType<ComparisonValue>(present.WhenTrue);
        var operands = Assert.IsType<Transfer>(Assert.Single(comparison.Children)).Children;
        Assert.Equal(2, block.Statements.Count);
        for (int i = 0; i < 2; i++)
        {
            var call = Assert.IsType<Instruction>(block.Statements[i].Value);
            Assert.IsType<BoundCall>(call.Operation);
            Assert.Same(method.Parameters[i], Assert.IsType<LdLoc>(Assert.Single(call.Children)).Variable);
            Assert.Same(block.Statements[i].Variable, Assert.IsType<LdLoc>(operands[i]).Variable);
        }
        Assert.Equal(oneMissing, Constant(present.WhenFalse));
        if (kind == IL.ComparisonKind.LessThan) Assert.Equal(0, Constant(outer.WhenFalse));
        else
        {
            var missing = Assert.IsType<ConditionalValue>(outer.WhenFalse);
            Assert.Equal(oneMissing, Constant(missing.WhenTrue));
            Assert.Equal(bothMissing, Constant(missing.WhenFalse));
        }
    }

    [Fact]
    public void ArithmeticAndConversionOnlyRunWhenAllValuesArePresent()
    {
        using var fixture = new FunctionTranslation(typeof(Operators));
        var (tree, bound) = fixture.Read("Add");
        var add = new IL.BinaryNumericInstruction(IL.BinaryNumericOperator.Add,
            Parameter(tree, 0), Parameter(tree, 1), IL.StackType.I4, IL.StackType.I4, false, Sign.Signed, true);
        var first = Lifted(tree, bound, add, operation => operation is BoundBinary { Op: IrBinaryOp.Add });
        var second = Assert.IsType<ConditionalValue>(first.WhenTrue);
        Assert.Null(Constant(first.WhenFalse));
        Assert.Null(Constant(second.WhenFalse));
        Assert.IsType<BoundBinary>(Assert.IsType<Instruction>(second.WhenTrue).Operation);

        (tree, bound) = fixture.Read("Complement");
        var unary = Lifted(tree, bound, new IL.BitNot(Parameter(tree, 0), true, IL.StackType.I4),
            operation => operation is BoundUnary { Op: IrUnaryOp.Not });
        Assert.Null(Constant(unary.WhenFalse));
        Assert.IsType<BoundUnary>(Assert.IsType<Instruction>(unary.WhenTrue).Operation);

        (tree, bound) = fixture.Read("Widen");
        var conversion = Lifted(tree, bound, new IL.Conv(Parameter(tree, 0), IL.StackType.I4,
            Sign.Signed, IL.PrimitiveType.I8, false, true), operation => operation is BoundConv { Kind: IrConvKind.I8 });
        Assert.Null(Constant(conversion.WhenFalse));
        Assert.IsType<BoundConv>(Assert.IsType<Instruction>(conversion.WhenTrue).Operation);
    }

    private static IL.LdLoc Parameter(ILAstMethodResult tree, int index) => new(Assert.Single(
        tree.Function!.Variables, v => v.Kind == IL.VariableKind.Parameter && v.Index == index));

    private static ConditionalValue Lifted(ILAstMethodResult tree, BoundMethod bound,
        IL.ILInstruction operation, Func<BoundOperation, bool> matches)
    {
        var offset = Assert.Single(bound.Sites, site => site.Value.Any(matches)).Key;
        tree.OriginalRanges[operation] = (offset, offset + 1);
        var block = Assert.IsType<IL.BlockContainer>(tree.Function!.Body);
        block.EntryPoint.Instructions.Clear();
        block.EntryPoint.Instructions.Add(new IL.Leave(block, operation));
        return Assert.IsType<ConditionalValue>(Result(tree, bound));
    }

    private static object? Constant(ILInstruction value) =>
        Assert.IsType<BoundLoadConst>(Assert.IsType<Instruction>(value).Operation).Value;
}
