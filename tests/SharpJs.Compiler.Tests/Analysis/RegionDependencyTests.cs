using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Ir.ILAst;
using static SharpJs.Compiler.Ir.MethodStructurer;
using Xunit;

namespace SharpJs.Compiler.Tests;

/// <summary>嵌在表达式内的词法区域与普通操作数使用相同的局部变量依赖规则。</summary>
public sealed class RegionDependencyTests
{
    [Fact]
    public void FiniteI4OffsetsWrapWhileOpenIntervalsRetainTheirSignedDomain()
    {
        Assert.Equal([(0x7ffffff0L, (long)int.MaxValue), ((long)int.MinValue, (long)int.MinValue + 16)],
            ILAstTranslation.SwitchRanges(StackType.Int32, 0x7ffffff0, 0x80000010));
        Assert.Equal([(-10L, -1L)], ILAstTranslation.SwitchRanges(StackType.Int32, 0xfffffff6, uint.MaxValue));
        Assert.Equal([((long)int.MinValue, -1L)], ILAstTranslation.SwitchRanges(StackType.Int32, long.MinValue, -1));
        Assert.Empty(ILAstTranslation.SwitchRanges(StackType.Int32, 0x80000000, long.MaxValue));
        Assert.Equal([(0L, long.MaxValue)], ILAstTranslation.SwitchRanges(StackType.Int64, 0, long.MaxValue));
    }
    [Fact]
    public void NestedStoresBlockOnlyDependentReads()
    {
        var written = new ILVariable(VariableKind.Local, StackType.Int32, 0);
        var source = new ILVariable(VariableKind.Local, StackType.Int32, 1);
        var other = new ILVariable(VariableKind.Local, StackType.Int32, 0);
        var assignment = new AssignValue(new StLoc(written, new LdLoc(source), null));
        var nested = new ContainerValue(new ReturnValue(new ContainerValue(assignment, StackType.Int32, null)),
            StackType.Int32, null);
        Assert.True(nested.Reads(source));
        Assert.False(nested.Reads(written));
        Assert.False(SemanticHelper.MayReorder(nested, new LdLoc(written)));
        Assert.False(SemanticHelper.MayReorder(new LdLoc(written), nested));
        Assert.True(SemanticHelper.MayReorder(new LdLoc(other), nested));
        other.AddressCount++;
        Assert.False(SemanticHelper.MayReorder(new LdLoc(other), nested));
    }
}
