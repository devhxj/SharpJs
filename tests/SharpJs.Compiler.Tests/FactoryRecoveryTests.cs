using System.Linq.Expressions;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Ir.ILAst;
using SharpJs.Compiler.Tests.Infrastructure;
using Xunit;
using IL = ICSharpCode.Decompiler.IL;
using static SharpJs.Compiler.Tests.Infrastructure.FunctionTranslation;

namespace SharpJs.Compiler.Tests;

/// <summary>处理器和表达式工厂经过 ILSpy 恢复后，原调用的绑定与消费方式依然约束简化。</summary>
public sealed class FactoryRecoveryTests
{
    private static class Source
    {
        public static string Format(int n, string text) => $"#{n}={text}";
        public static int Execute(int n)
        {
            Expression<Func<int, int>> e = x => x + 1;
            return e.Compile()(n);
        }
        public static Expression<Func<int, int>> Escape() => x => x + 1;
        public static int Multiple(int n)
        {
            Expression<Func<int, int>> e = x => x * 2;
            return e.Compile()(n) + e.Compile()(n + 1);
        }
    }

    [Theory]
    [InlineData(".ctor")]
    [InlineData("AppendLiteral")]
    [InlineData("AppendFormatted")]
    [InlineData("ToStringAndClear")]
    public void InterpolationNeedsAnIntactBuiltInProtocol(string name)
    {
        using var fixture = new FunctionTranslation(typeof(Source));
        var (tree, bound) = fixture.Read(nameof(Source.Format), builtIns: true);
        Assert.IsType<InterpolatedStringValue>(Result(tree, bound));
        var entry = tree.OriginalMembers.First(p => p.Value.Name == name);
        var operations = bound.Sites[entry.Key];
        var call = Assert.Single(operations.OfType<BoundCall>());
        var target = Assert.IsType<IrBoundCallTarget>(call.Target);
        var binding = target.Binding;
        var index = Array.IndexOf(operations, call);
        foreach (var replacement in new[]
        {
            binding with { Scope = BindingScope.Explicit },
            binding with { SelfHosted = binding.SelfHosted! with { IsBuiltIn = false } }
        })
        {
            var next = call with { Target = target with { Binding = replacement } };
            operations[index] = next;
            // 多步展开按操作身份关联原始实参。替换目标后仍须给同一调用配上原参数映射。
            if (operations is [BoundBox, BoundCall])
            {
                Assert.Contains("expansion signature mismatch",
                    Assert.Throws<ILAstTranslation.Rejected>(() => Result(tree, bound)).Message);
                Assert.IsAssignableFrom<IDictionary<BoundOperation, int[]>>(bound.Arguments).Add(next, bound.Arguments[call]);
            }
            Assert.IsNotType<InterpolatedStringValue>(Result(tree, bound));
        }
    }

    [Fact]
    public void ARecoveredFactoryMustHaveOneReturnAndOnlySupportedOperands()
    {
        using var fixture = new FunctionTranslation(typeof(Source));
        var (tree, bound) = fixture.Read(nameof(Source.Execute), builtIns: true);
        var lambda = Assert.Single(tree.Function!.Descendants.OfType<IL.ILFunction>(),
            f => f.Kind == IL.ILFunctionKind.ExpressionTree);
        var block = Assert.Single(Assert.IsType<IL.BlockContainer>(lambda.Body).Blocks);
        var exit = Assert.IsType<IL.Leave>(Assert.Single(block.Instructions));
        Assert.Contains("ILFunction", Translate(tree, bound).TranslatedNodes);
        exit.Value = new IL.BitNot(exit.Value.Clone());
        Assert.Contains("unsupported expression tree operand",
            Assert.Throws<ILAstTranslation.Rejected>(() => Translate(tree, bound)).Message);
        block.Instructions.Insert(0, new IL.Nop());
        Assert.Contains("expression tree must be consumed by Compile()",
            Assert.Throws<ILAstTranslation.Rejected>(() => Translate(tree, bound)).Message);
    }

    [Fact]
    public void AFactoryCannotEscapeAsATranslatedDelegate()
    {
        using var fixture = new FunctionTranslation(typeof(Source));
        var (tree, bound) = fixture.Read(nameof(Source.Escape), builtIns: true);
        Assert.Contains("expression tree must be consumed by Compile()",
            Assert.Throws<ILAstTranslation.Rejected>(() => Translate(tree, bound)).Message);
    }

    [Fact]
    public void EveryReadOfTheStoredFactoryMustCompileIt()
    {
        using var fixture = new FunctionTranslation(typeof(Source));
        var (tree, bound) = fixture.Read(nameof(Source.Multiple), builtIns: true);
        var lambda = Assert.Single(tree.Function!.Descendants.OfType<IL.ILFunction>(),
            f => f.Kind == IL.ILFunctionKind.ExpressionTree);
        var store = Assert.IsType<IL.StLoc>(lambda.Parent);
        Assert.Equal(2, store.Variable.LoadCount);
        Assert.Contains("ILFunction", Translate(tree, bound).TranslatedNodes);
        var load = Assert.IsType<IL.LdLoc>(store.Variable.LoadInstructions.Last());
        load.Parent!.ReplaceWith(load.Clone());
        Assert.Contains("expression tree escapes Compile()",
            Assert.Throws<ILAstTranslation.Rejected>(() => Translate(tree, bound)).Message);
    }

    [Theory]
    [InlineData("type")]
    [InlineData("reference")]
    [InlineData("nullable")]
    [InlineData("receiver")]
    [InlineData("argument")]
    [InlineData("missingBox")]
    [InlineData("missingCall")]
    public void OnlyTheOriginalBoxCanBeEliminatedFromAnInterpolation(string change)
    {
        using var fixture = new FunctionTranslation(typeof(Source));
        var (tree, bound) = fixture.Read(nameof(Source.Format), builtIns: true);
        var site = Assert.Single(bound.Sites, pair => pair.Value is [BoundBox, BoundCall]);
        var box = Assert.IsType<BoundBox>(site.Value[0]);
        var call = Assert.IsType<BoundCall>(site.Value[1]);
        var map = Assert.IsAssignableFrom<IDictionary<BoundOperation, int[]>>(bound.Arguments);
        Assert.Equal([1], map[box]);
        Assert.Equal([0, -1], map[call]);
        if (change is "missingBox" or "missingCall")
        {
            map.Remove(change == "missingBox" ? box : call);
            Assert.Contains("expansion signature mismatch",
                Assert.Throws<ILAstTranslation.Rejected>(() => Result(tree, bound)).Message);
            return;
        }
        if (change == "receiver") map[box] = [0];
        else if (change == "argument") map[call] = [-1, 0];
        else
        {
            var replacement = change switch
            {
                "type" => box with { TypeTag = typeof(char).FullName! },
                "reference" => box with { IsValueType = false },
                "nullable" => box with { Nullable = true },
                _ => throw new ArgumentException(change)
            };
            site.Value[0] = replacement;
            map.Add(replacement, map[box]);
        }
        Assert.IsNotType<InterpolatedStringValue>(Result(tree, bound));
    }
}
