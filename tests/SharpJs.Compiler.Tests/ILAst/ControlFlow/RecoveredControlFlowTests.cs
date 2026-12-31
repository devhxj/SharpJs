using ICSharpCode.Decompiler.Util;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Ir.ILAst;
using SharpJs.Compiler.Tests.Infrastructure;
using Xunit;
using IL = ICSharpCode.Decompiler.IL;
using static SharpJs.Compiler.Tests.Infrastructure.FunctionTranslation;

namespace SharpJs.Compiler.Tests;

/// <summary>检查恢复后可变的异常槽位、共享块与原始异常处理表之间的约束。</summary>
public sealed class RecoveredControlFlowTests
{
    [Fact]
    public void AFinallyMustRetainTheHandlerIdentity()
    {
        using var fixture = new FunctionTranslation(typeof(Source));
        var (tree, bound) = fixture.Read(nameof(Source.Cleanup), builtIns: true);
        var cleanup = Assert.Single(tree.Function!.Descendants.OfType<IL.TryFinally>());
        Assert.Contains("TryFinally", Translate(tree, bound).TranslatedNodes);
        cleanup.FinallyBlock.SetILRange(new Interval(1000, 1001));
        Assert.Contains("exception clause identity", Assert.Throws<ILAstTranslation.Rejected>(() => Translate(tree, bound)).Message);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void ReturningASwitchPreservesItsPrecedingEffects(bool prefix)
    {
        using var fixture = new FunctionTranslation(typeof(Source));
        var (tree, bound) = fixture.Read(nameof(Source.Identity));
        var leave = Return(tree);
        var block = Assert.IsType<IL.Block>(leave.Parent);
        if (prefix) block.Instructions.Insert(0, new IL.DebugBreak());
        var labels = new LongSet(0);
        var selection = new IL.SwitchInstruction(leave.Value.Clone());
        selection.SetResultType(tree.Function!.ReturnType);
        selection.Sections.Add(new IL.SwitchSection { Labels = labels, Body = new IL.LdcI4(7) });
        selection.Sections.Add(new IL.SwitchSection { Labels = labels.Invert(), Body = new IL.LdcI4(11) });
        leave.Value = selection;
        var method = Translate(tree, bound);
        Assert.Contains("SwitchInstruction", method.TranslatedNodes);
        Assert.Equal(prefix ? 1 : 0, method.Blocks.SelectMany(b => b.Statements)
            .Count(s => s.Value is Instruction { Operation: BoundDebugBreak }));
        if (prefix) Assert.Single(method.Blocks.First().Statements);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void AStatementConditionalMayBeANestedArm(bool alternate)
    {
        using var fixture = new FunctionTranslation(typeof(Source));
        var (tree, bound) = fixture.Read(nameof(Source.Identity));
        var leave = Return(tree);
        var block = Assert.IsType<IL.Block>(leave.Parent);
        var nested = new IL.IfInstruction(leave.Value.Clone(), new IL.Nop(), alternate ? new IL.DebugBreak() : new IL.Nop());
        block.Instructions.Insert(0, new IL.IfInstruction(leave.Value.Clone(), nested, new IL.Nop()));
        var method = Translate(tree, bound);
        Assert.Contains("Nop", method.TranslatedNodes);
        Assert.Equal(alternate ? 1 : 0, method.Blocks.SelectMany(b => b.Statements)
            .Count(s => s.Value is Instruction { Operation: BoundDebugBreak }));
    }

    [Fact]
    public void ABackEdgeOutsideTheOwningContainerCannotExpandAnUnboundedTree()
    {
        using var fixture = new FunctionTranslation(typeof(Source));
        var (tree, bound) = fixture.Read(nameof(Source.Identity));
        var block = Assert.IsType<IL.Block>(Return(tree).Parent);
        var arm = new IL.Block();
        arm.Instructions.Add(new IL.Branch(arm));
        block.Instructions.Insert(0, arm);
        Assert.Contains("unstructured backward edge", Assert.Throws<ILAstTranslation.Rejected>(() => Translate(tree, bound)).Message);
        arm.Instructions.Clear();
        for (var i = 0; i < 135; i++)
        {
            var next = new IL.Block();
            arm.Instructions.Add(next);
            arm = next;
        }
        Assert.Contains("shared or cyclic block expansion", Assert.Throws<ILAstTranslation.Rejected>(() => Translate(tree, bound)).Message);
    }

    private static class Source
    {
        public static int Catch(int x)
        {
            try { return 42 / x; }
            catch (Exception e) { return e.Message.Length; }
        }

        public static int Filter(int x)
        {
            try { return 42 / x; }
            catch (Exception e) when (x > 0) { return e.Message.Length; }
        }

        public static int Cleanup(int x)
        {
            try { return 42 / x; }
            finally { Console.WriteLine(x); }
        }

        public static int Identity(int x) => x;
    }

    [Theory]
    [InlineData(nameof(Source.Catch))]
    [InlineData(nameof(Source.Filter))]
    public void AChangedHandlerSlotCapturesTheExceptionBeforeItsFirstUse(string name)
    {
        using var fixture = new FunctionTranslation(typeof(Source));
        var (tree, bound) = fixture.Read(name, builtIns: true);
        var handler = Assert.Single(tree.Function!.Descendants.OfType<IL.TryCatchHandler>());
        var body = Assert.IsType<IL.BlockContainer>(handler.Body);
        // 一个被再次赋值的异常槽不能在每次读取时都替换为当前 catch 的隐式参数。
        body.EntryPoint.Instructions.Insert(0, new IL.StLoc(handler.Variable, new IL.LdLoc(handler.Variable)));
        if (name == nameof(Source.Filter)) handler.Filter = new IL.LdcI4(1);
        Assert.True(handler.Variable.StoreCount > 1);
        var method = Translate(tree, bound);
        Assert.Single(method.Blocks.SelectMany(b => b.Statements),
            s => s.Value is Instruction { Operation: BoundLoadException });
        body.SetILRange(new Interval(500, 501));
        Assert.Contains("catch clause identity", Assert.Throws<ILAstTranslation.Rejected>(() => Translate(tree, bound)).Message);
    }
}
