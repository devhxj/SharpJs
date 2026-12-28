using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Ir.ILAst;
using SharpJs.Compiler.Metadata;
using Xunit;
using static SharpJs.Compiler.Ir.MethodStructurer;

namespace SharpJs.Compiler.Tests;

// Feed the target pass its lexical input directly. These joins also occur
// when the upstream profile retains dup instead of producing a high-level
// expression. They must not depend on a particular Roslyn optimization.
public sealed class TargetTransformTests
{
    [Fact]
    public void SwitchGuardPartitionsTheFullInt32DomainWithoutEnumeratingWideRanges()
    {
        int[] bounds = [int.MinValue, int.MinValue + 1, -1, 0, 1, int.MaxValue - 1, int.MaxValue];
        foreach (var kind in Enum.GetValues<IrCmpKind>())
        foreach (var k in bounds)
        {
            var yes = GuardValues(kind, k, true);
            var no = GuardValues(kind, k, false);
            Assert.False(yes.Overlaps(no));
            Assert.Equal(1UL << 32, yes.Count() + no.Count());
            foreach (var x in bounds)
            {
                var expected = kind switch
                {
                    IrCmpKind.Eq => x == k,
                    IrCmpKind.NeUn => x != k,
                    IrCmpKind.Ge => x >= k,
                    IrCmpKind.Gt => x > k,
                    IrCmpKind.Le => x <= k,
                    IrCmpKind.Lt => x < k,
                    IrCmpKind.GeUn => (uint)x >= (uint)k,
                    IrCmpKind.GtUn => (uint)x > (uint)k,
                    IrCmpKind.LeUn => (uint)x <= (uint)k,
                    IrCmpKind.LtUn => (uint)x < (uint)k,
                    _ => throw new ArgumentOutOfRangeException(nameof(kind))
                };
                bool Matches(ICSharpCode.Decompiler.Util.LongSet values) =>
                    values.Contains(x) || values.Contains((uint)x);
                Assert.Equal(expected, Matches(yes));
                Assert.Equal(!expected, Matches(no));
            }
        }
    }

    private static readonly MarshalSpec Text = new(ValueKind.String, "string");
    private readonly StructuredMethodIr method = new(new MethodSignature(
        "Example", false, new("string", TypeSource.Other), Text,
        [new(0, "input", new("string", TypeSource.Other), StackType.Object, Text, false, false, false)],
        [], [], null));

    private ILVariable Variable(VariableKind kind)
    {
        var variable = new ILVariable(kind, StackType.Object);
        (kind == VariableKind.Merge ? method.Merges : method.Temporaries).Add(variable);
        return variable;
    }

    private Operations Group(Transfer? exit, params StLoc[] stores)
    {
        var block = new ILBlock([.. stores], exit ?? new Transfer(new FallThrough(), [], null));
        method.Blocks.Add(block);
        return new Operations(block);
    }

    private static Instruction Read(string name) =>
        new(new BoundLoadStaticField(StackType.Object, name, null, false, false, null, false),
            StackType.Object, [], null);

    private static StLoc Store(ILVariable? target, ILInstruction value) => new(target, value, null);
    private static Transfer Test(ILVariable variable, bool positive) =>
        new(new Predicate(positive, StackType.Object), [new LdLoc(variable)], null);

    private Flow Run(Flow body)
    {
        method.Body = body;
        FinishTranslation(method);
        return method.Body!;
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void OptionalFieldUsesTheDuplicatedReceiverOnlyWhenItWasTested(bool same)
    {
        var tested = Variable(VariableKind.StackSlot);
        var merge = Variable(VariableKind.Merge);
        var test = Test(tested, true);
        var read = Read("receiver");
        var head = Group(test, Store(tested, read), Store(merge, new LdLoc(same ? tested : method.Parameters[0])));
        var member = new Instruction(new BoundLoadField(StackType.Object, "Label", false, false, false),
            StackType.Object, [new LdLoc(merge)], null);
        var nil = new Instruction(new BoundLoadConst(StackType.Object, null), StackType.Object, [], null);
        var result = Run(new Sequence(head, new Choice(test, new ReturnValue(member), new ReturnValue(nil))));
        if (same)
        {
            var expression = Assert.IsType<NullCoalescingValue>(Assert.IsType<ReturnValue>(result).Value);
            var access = Assert.IsType<OptionalAccess>(expression.Children[0]).Access;
            Assert.Same(member, access);
            Assert.Same(read, Assert.Single(access.Children));
            Assert.Same(nil, expression.Children[1]);
            Assert.Empty(method.Merges);
            Assert.Empty(method.Temporaries);
        }
        else
        {
            Assert.IsType<Sequence>(result);
            Assert.Same(merge, Assert.IsType<LdLoc>(member.Children[0]).Variable);
            Assert.Same(method.Parameters[0], Assert.IsType<LdLoc>(head.Block.Statements[^1].Value).Variable);
        }
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void DiscardedCacheResultStillWritesOnlyOnNull(bool positive)
    {
        var tested = Variable(VariableKind.StackSlot);
        var test = Test(tested, positive);
        var read = Read("cache");
        var fresh = Read("fresh");
        var head = Group(test, Store(tested, read));
        var write = new Instruction(new BoundStoreStaticField("cache", "cache", null, false, false, null,
            StackType.Object, Text, false), null, [fresh], null);
        var arm = Group(null, Store(null, write));
        var choice = positive ? new Choice(test, null, arm) : new Choice(test, arm, null);
        var store = Assert.IsType<AssignValue>(Run(new Sequence(head, choice))).Store;
        Assert.Null(store.Variable);
        var expression = Assert.IsType<NullCoalescingStore>(store.Value);
        Assert.Same(read, expression.Children[0]);
        Assert.Same(fresh, expression.Children[1]);
        Assert.Empty(method.Temporaries);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void DirectCacheReadCannotWriteBackToAnotherField(bool positive)
    {
        var read = Read("cache");
        var test = new Transfer(new Predicate(positive, StackType.Object), [read], null);
        var head = Group(test);
        var write = new Instruction(new BoundStoreStaticField("other", "other", null, false, false, null,
            StackType.Object, Text, false), null, [Read("fresh")], null);
        var arm = Group(null, Store(null, write));
        var choice = positive ? new Choice(test, null, arm) : new Choice(test, arm, null);
        var kept = Assert.IsType<Choice>(Run(new Sequence(head, choice)));
        Assert.Same(read, Assert.Single(kept.Test.Children));
        Assert.Same(write, Assert.Single(Assert.IsType<Operations>(positive ? kept.No : kept.Yes).Block.Statements).Value);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void LoopHeaderExitKeepsReturnAfterItsLastTest(bool exitOnTrue)
    {
        var test = Test(method.Parameters[0], true);
        var finalRead = Read("exit");
        var exit = Group(new Transfer(new MethodReturn(true), [finalRead], null));
        var choice = exitOnTrue ? new Choice(test, exit, null) : new Choice(test, null, exit);
        var effect = Read("body");
        var loop = new Forever(new Sequence(new Sequence(Group(test), choice), Group(null, Store(null, effect))));
        var result = Assert.IsType<Sequence>(Run(loop));
        var header = Assert.IsType<While>(result.First);
        Assert.Equal(!exitOnTrue, header.Condition.Positive);
        Assert.Same(test, header.Condition.Test);
        Assert.Same(effect, Assert.Single(Assert.IsType<Operations>(header.Body).Block.Statements).Value);
        Assert.Same(finalRead, Assert.Single(Assert.IsType<Operations>(result.Next).Block.Exit.Children));
    }

    [Theory]
    [InlineData(true, false)]
    [InlineData(false, false)]
    [InlineData(true, true)]
    [InlineData(false, true)]
    public void CoalescingReturnKeepsTheOriginalReadAndOnlyEvaluatesTheMissingArm(bool positive, bool spill)
    {
        var source = spill ? Variable(VariableKind.StackSlot) : method.Parameters[0];
        var joined = Variable(VariableKind.Merge);
        var test = Test(source, positive);
        var present = new LdLoc(joined);
        var missing = Read("fallback");
        var read = Read("receiver");
        var seed = Store(joined, new LdLoc(source));
        var head = spill ? Group(test, Store(source, read), seed) : Group(test, seed);
        var arms = positive ? new Choice(test, new ReturnValue(present), new ReturnValue(missing))
            : new Choice(test, new ReturnValue(missing), new ReturnValue(present));

        var result = Assert.IsType<ReturnValue>(Run(new Sequence(head, arms)));
        var expression = Assert.IsType<NullCoalescingValue>(result.Value);
        if (spill) Assert.Same(read, expression.Children[0]);
        else Assert.Same(source, Assert.IsType<LdLoc>(expression.Children[0]).Variable);
        Assert.Same(missing, expression.Children[1]);
        Assert.Empty(head.Block.Statements);
        Assert.Empty(method.Merges);
        Assert.Empty(method.Temporaries);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void CoalescingJoinConsumesOnlyTheTestedDefinition(bool same)
    {
        var source = Variable(VariableKind.StackSlot);
        var joined = Variable(VariableKind.Merge);
        var test = Test(same ? source : method.Parameters[0], false);
        var read = Read("receiver");
        var fallback = Read("fallback");
        var head = Group(test, Store(source, read), Store(joined, new LdLoc(source)));
        var missing = Group(null, Store(joined, fallback));
        var body = new Sequence(new Sequence(head, new Choice(test, missing, null)), new ReturnValue(new LdLoc(joined)));
        var result = Run(body);
        if (same)
        {
            var value = Assert.IsType<NullCoalescingValue>(Assert.IsType<ReturnValue>(result).Value);
            Assert.Same(read, value.Children[0]);
            Assert.Same(fallback, value.Children[1]);
            Assert.Empty(method.Merges);
        }
        else
        {
            var original = Assert.IsType<Sequence>(Assert.IsType<Sequence>(result).First);
            Assert.Same(test, Assert.IsType<Choice>(original.Next).Test);
            Assert.Same(fallback, Assert.Single(missing.Block.Statements).Value);
            Assert.Same(joined, Assert.Single(method.Merges));
        }
    }

    [Theory]
    [InlineData("cache", false, false, true)]
    [InlineData("other", false, false, false)]
    [InlineData("cache", true, false, false)]
    [InlineData("cache", false, true, false)]
    public void DuplicatedCacheResultRequiresIdenticalLocalStorage(string destination, bool crossModule, bool clone, bool fold)
    {
        var tested = Variable(VariableKind.StackSlot);
        var created = Variable(VariableKind.StackSlot);
        var joined = Variable(VariableKind.Merge);
        var test = Test(tested, false);
        var read = Read("cache");
        var factory = Read("fresh");
        var write = new Instruction(new BoundStoreStaticField(destination, destination, null, crossModule,
            false, null, StackType.Object, Text, clone), null, [new LdLoc(created)], null);
        var head = Group(test, Store(tested, read), Store(joined, new LdLoc(tested)));
        var arm = Group(null, Store(created, factory), Store(null, write), Store(joined, new LdLoc(created)));
        var result = Run(new Sequence(new Sequence(head, new Choice(test, arm, null)), new ReturnValue(new LdLoc(joined))));
        if (fold)
        {
            var assignment = Assert.IsType<NullCoalescingStore>(Assert.IsType<ReturnValue>(result).Value);
            Assert.Same(read, assignment.Children[0]);
            Assert.Same(factory, assignment.Children[1]);
            Assert.Empty(method.Temporaries);
            Assert.Empty(method.Merges);
        }
        else
        {
            Assert.IsType<Choice>(Assert.IsType<Sequence>(Assert.IsType<Sequence>(result).First).Next);
            Assert.Same(write, arm.Block.Statements[1].Value);
            Assert.Same(factory, arm.Block.Statements[0].Value);
            Assert.Same(joined, Assert.Single(method.Merges));
        }
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void SwitchReturnIsCommittedOnlyWhenEveryBreakWritesTheReturnedValue(bool complete)
    {
        var joined = Variable(VariableKind.Merge);
        var prefix = Read("firstEffect");
        var left = Read("left");
        var right = Read("right");
        var first = Group(null, Store(null, prefix), Store(joined, left));
        var last = new AssignValue(Store(complete ? joined : method.Parameters[0], right));
        var selector = new Transfer(new SwitchTest(), [new LdLoc(method.Parameters[0])], null);
        var early = Read("early");
        var selection = new Selection(selector, [
            new SwitchArm([0], first, true, ["a"]),
            new SwitchArm([1], new ReturnValue(early), false, ["b"]),
            new SwitchArm([null], new Sequence(Group(null, Store(null, Read("otherEffect"))), last), true, [null])
        ]) { IsString = true };
        var result = Run(new Sequence(selection, new ReturnValue(new LdLoc(joined))));
        if (complete)
        {
            var reduced = Assert.IsType<Selection>(result);
            Assert.All(reduced.Arms, arm => Assert.False(arm.Break));
            var body = Assert.IsType<Sequence>(reduced.Arms[0].Body);
            Assert.Same(prefix, Assert.Single(Assert.IsType<Operations>(body.First).Block.Statements).Value);
            Assert.Same(left, Assert.IsType<ReturnValue>(body.Next).Value);
            Assert.Same(early, Assert.IsType<ReturnValue>(reduced.Arms[1].Body).Value);
            Assert.Same(right, Assert.IsType<ReturnValue>(Assert.IsType<Sequence>(reduced.Arms[2].Body).Next).Value);
            Assert.Empty(method.Merges);
        }
        else
        {
            var kept = Assert.IsType<Selection>(Assert.IsType<Sequence>(result).First);
            Assert.True(kept.Arms[0].Break);
            Assert.Same(left, first.Block.Statements[1].Value);
            Assert.Same(joined, first.Block.Statements[1].Variable);
        }
    }
}
