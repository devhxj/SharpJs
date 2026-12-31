using ICSharpCode.Decompiler.Util;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Ir.ILAst;
using SharpJs.Compiler.Tests.Infrastructure;
using Xunit;
using IL = ICSharpCode.Decompiler.IL;
using static SharpJs.Compiler.Tests.Infrastructure.FunctionTranslation;

namespace SharpJs.Compiler.Tests;

public sealed class HighLevelBindingTests
{
    private sealed class Flag
    {
        public int Value;
        public static Flag operator ++(Flag item) => new() { Value = item.Value + 1 };
        public static bool operator true(Flag item) => item.Value > 0;
        public static bool operator false(Flag item) => item.Value <= 0;
        public static Flag operator &(Flag a, Flag b) => new() { Value = a.Value & b.Value };
        public static Flag operator |(Flag a, Flag b) => new() { Value = a.Value | b.Value };
    }

    private class Point
    {
        public int Value;
        public Flag Item { get; set; } = new();
        public virtual int Read() => Value;
        public void Deconstruct(out int left, out int right) { left = Value; right = Value + 1; }
    }

    private static class Source
    {
        public static Flag And(Flag a, Flag b) => a && b;
        public static Flag Either(Flag a, Flag b) => a || b;
        public static Flag Both(Flag a, Flag b)
        {
            var first = a && b;
            var second = a || b;
            return first & second;
        }
        public static int Deconstruct(Point pair)
        {
            var (left, right) = pair;
            return left + right;
        }
        public static int Pattern(object value) => value is int n ? n + 2 : 0;
        public static void Increment(Point point) => point.Value++;
        public static void IncrementItem(Point point) => point.Item++;
        public static void Narrow(byte[] data) => data[0]++;
        public static Func<int> Virtual(Point instance) => instance.Read;
    }

    [Theory]
    [InlineData("And")]
    [InlineData("Either")]
    [InlineData("Both")]
    public void LogicalOperatorBindsItsOwnOperands(string name)
    {
        using var fixture = new FunctionTranslation(typeof(Source));
        var (tree, bound) = fixture.Read(name);
        var logic = tree.Function!.Descendants.OfType<IL.UserDefinedLogicOperator>().ToArray();
        Assert.NotEmpty(logic);
        var result = Translate(tree, bound);
        Assert.Contains("UserDefinedLogicOperator", result.TranslatedNodes);
        Assert.Equal(name == "Both" ? 2 : 1, logic.Length);
        var predicate = Assert.Single(tree.OriginalMembers,
            entry => entry.Value.Name == (name == "Either" ? "op_True" : "op_False"));
        bound.Sites.Remove(predicate.Key);
        Assert.Contains("missing short circuit binding",
            Assert.Throws<ILAstTranslation.Rejected>(() => Translate(tree, bound)).Message);
    }

    [Fact]
    public void ClonedLogicOperandsMustStillReferToTheSameOriginalEvaluation()
    {
        using var fixture = new FunctionTranslation(typeof(Source));
        var (tree, bound) = fixture.Read("And");
        var logic = Assert.Single(tree.Function!.Descendants.OfType<IL.UserDefinedLogicOperator>());
        var combine = Assert.Single(tree.OriginalRanges,
            p => p.Key is IL.Call call && call.Method.Equals(logic.Method));
        var original = Assert.IsType<IL.Call>(combine.Key);
        var right = original.Arguments[1];
        var copy = right.Clone();
        copy.SetILRange(right);
        logic.Right = copy;
        Assert.Contains("UserDefinedLogicOperator", Translate(tree, bound).TranslatedNodes);
        var interval = tree.OriginalRanges[right];
        tree.OriginalRanges[right] = (interval.End, interval.End + 1);
        void Missing() => Assert.Contains("missing short circuit binding",
            Assert.Throws<ILAstTranslation.Rejected>(() => Translate(tree, bound)).Message);
        Missing();
        tree.OriginalRanges.Remove(right);
        Assert.Contains("UserDefinedLogicOperator", Translate(tree, bound).TranslatedNodes);
        copy.SetILRange(new Interval(interval.End, interval.End + 1));
        Missing();
        copy.SetILRange(new Interval(0, 0));
        Missing();

        // 真值调用与合并调用也可以同时包含在折叠范围中，此时不依赖临时量名称。
        logic.SetILRange(new Interval(0, combine.Value.End));
        Assert.Contains("UserDefinedLogicOperator", Translate(tree, bound).TranslatedNodes);
        var duplicate = combine.Value.End;
        logic.SetILRange(new Interval(0, duplicate + 1));
        var members = tree.OriginalMembers.ToDictionary();
        tree = tree with { OriginalMembers = members };
        members[duplicate] = logic.Method;
        bound.Sites[duplicate] = bound.Sites[combine.Value.Start];
        Assert.Contains("ambiguous binary operator", Assert.Throws<ILAstTranslation.Rejected>(() => Translate(tree, bound)).Message);
        var check = Assert.Single(members, p => p.Value.Name == "op_False");
        members[duplicate] = check.Value;
        bound.Sites[duplicate] = bound.Sites[check.Key];
        Assert.Contains("ambiguous truth operator", Assert.Throws<ILAstTranslation.Rejected>(() => Translate(tree, bound)).Message);
    }

    [Fact]
    public void LocalFoldingPreservesOutArgumentIdentity()
    {
        using var fixture = new FunctionTranslation(typeof(Source));
        var (tree, bound) = fixture.Read("Deconstruct");
        var node = Assert.Single(tree.Function!.Descendants.OfType<IL.DeconstructInstruction>());
        Assert.Contains("deconstruction without method", Assert.Throws<ILAstTranslation.Rejected>(
            () => Translate(tree with { Recovery = null }, bound)).Message);
        var sites = tree.Recovery!;
        var original = Assert.Single(sites.Deconstructors);
        Assert.Contains("DeconstructInstruction", Translate(tree, bound).TranslatedNodes);
        sites.Deconstructors.Clear();
        Assert.Contains("missing original out arguments",
            Assert.Throws<ILAstTranslation.Rejected>(() => Translate(tree, bound)).Message);
        sites.Deconstructors.Add(original);
        sites.Deconstructors.Add(original);
        Assert.Contains("ambiguous Deconstruct", Assert.Throws<ILAstTranslation.Rejected>(() => Translate(tree, bound)).Message);
        sites.Deconstructors.RemoveAt(1);
        node.Pattern.TestedOperand = node.Pattern.TestedOperand.Clone();
        Assert.Contains("DeconstructInstruction", Translate(tree, bound).TranslatedNodes);
        var key = tree.OriginalRanges[original].Start;
        bound.Sites.Remove(key);
        Assert.Contains("original storage", Assert.Throws<ILAstTranslation.Rejected>(() => Translate(tree, bound)).Message);
    }

    [Fact]
    public void TypePatternNeedsBothATestAndTheCorrespondingUnbox()
    {
        using var fixture = new FunctionTranslation(typeof(Source));
        var (tree, bound) = fixture.Read("Pattern");
        var check = Assert.Single(bound.Sites, site => site.Value is [BoundIsInst]);
        var read = Assert.Single(bound.Sites, site => site.Value is [BoundUnboxAny]);
        Assert.Contains("MatchInstruction", Translate(tree, bound).TranslatedNodes);
        bound.Sites.Remove(read.Key);
        Assert.Contains("no verified unbox", Assert.Throws<ILAstTranslation.Rejected>(() => Translate(tree, bound)).Message);
        bound.Sites.Remove(check.Key);
        Assert.Contains("no verified pattern type", Assert.Throws<ILAstTranslation.Rejected>(() => Translate(tree, bound)).Message);
    }

    [Fact]
    public void VirtualDelegateRequiresBothThePointerAndConstructorAtUniqueSites()
    {
        using var fixture = new FunctionTranslation(typeof(Source));
        var (tree, bound) = fixture.Read("Virtual");
        var creation = Assert.Single(tree.Function!.Descendants.OfType<IL.LdVirtDelegate>());
        var pointer = Assert.Single(bound.Sites, site => site.Value is [BoundLoadFunction]);
        var constructor = Assert.Single(bound.Sites, site => site.Value is [BoundNewDelegate]);
        Assert.IsType<DelegateValue>(Result(tree, bound));
        void Reject(string reason) =>
            Assert.Contains(reason, Assert.Throws<ILAstTranslation.Rejected>(() => Result(tree, bound)).Message);
        bound.Sites.Remove(pointer.Key);
        Reject("unverified virtual delegate");
        bound.Sites[pointer.Key] = pointer.Value;
        bound.Sites.Remove(constructor.Key);
        Reject("unverified virtual delegate");
        bound.Sites[constructor.Key] = constructor.Value;
        int extra = creation.EndILOffset + 1;
        creation.SetILRange(new Interval(creation.StartILOffset, extra + 1));
        bound.Sites.Add(extra, constructor.Value);
        Reject("ambiguous delegate constructor");
        bound.Sites[extra] = pointer.Value;
        var members = new Dictionary<int, ICSharpCode.Decompiler.TypeSystem.IMember>(tree.OriginalMembers)
            { [extra] = creation.Method };
        tree = tree with { OriginalMembers = members };
        Reject("ambiguous virtual delegate");
    }

    [Fact]
    public void ARecoveredNarrowIncrementKeepsTheConversionBeforeWriting()
    {
        using var fixture = new FunctionTranslation(typeof(Source));
        var (tree, bound) = fixture.Read("Narrow");
        Assert.Contains("NumericCompoundAssign", Translate(tree, bound).TranslatedNodes);
        var conversion = Assert.Single(bound.Sites, site => site.Value is [BoundConv { Kind: IrConvKind.U1 }]);
        bound.Sites.Remove(conversion.Key);
        Assert.Contains("missing narrowing conversion",
            Assert.Throws<ILAstTranslation.Rejected>(() => Translate(tree, bound)).Message);
    }

    [Fact]
    public void ACompoundWriteCannotReuseAnUnrelatedOperatorOrStore()
    {
        using var fixture = new FunctionTranslation(typeof(Source));
        var (tree, bound) = fixture.Read("Increment");
        Assert.Contains("NumericCompoundAssign", Translate(tree, bound).TranslatedNodes);
        Assert.Contains("missing assignment recovery", Assert.Throws<ILAstTranslation.Rejected>(
            () => Translate(tree with { Recovery = null }, bound)).Message);
        var write = Assert.Single(bound.Sites, pair => pair.Value is [BoundStoreField]);
        var op = Assert.Single(bound.Sites, pair => pair.Value is [BoundBinary]);
        void Reject(string reason) =>
            Assert.Contains(reason, Assert.Throws<ILAstTranslation.Rejected>(() => Translate(tree, bound)).Message);
        bound.Sites.Remove(write.Key);
        Reject("lost verified operation");
        bound.Sites[write.Key] = [new BoundStoreIndirect(false, bound.Signature.ReturnMarshal)];
        Reject("unsupported storage");
        bound.Sites[write.Key] = write.Value;
        bound.Sites.Remove(op.Key);
        Reject("lost verified operator");
        bound.Sites[op.Key] = op.Value;
        Assert.Contains("NumericCompoundAssign", Translate(tree, bound).TranslatedNodes);
    }

    [Fact]
    public void UnaryUpdateUsesTheVerifiedGetterOperatorAndSetterExactlyOnce()
    {
        using var fixture = new FunctionTranslation(typeof(Source));
        var (tree, bound) = fixture.Read("IncrementItem");
        Assert.Contains("UserDefinedCompoundAssign", Translate(tree, bound).TranslatedNodes);

        void RejectArity(string member, int arity, string reason)
        {
            var site = Assert.Single(tree.OriginalMembers, p => p.Value.Name == member);
            var original = bound.Sites[site.Key];
            var call = Assert.IsType<BoundCall>(Assert.Single(original));
            bound.Sites[site.Key] = [call with { Arity = arity }];
            Assert.Contains(reason, Assert.Throws<ILAstTranslation.Rejected>(() => Translate(tree, bound)).Message);
            bound.Sites[site.Key] = original;
        }

        RejectArity("get_Item", 0, "compound assignment arity mismatch");
        RejectArity("set_Item", 1, "compound assignment arity mismatch");
        RejectArity("op_Increment", 0, "compound assignment operator arity mismatch");
        RejectArity("op_Increment", 3, "compound assignment operator arity mismatch");
    }
}
