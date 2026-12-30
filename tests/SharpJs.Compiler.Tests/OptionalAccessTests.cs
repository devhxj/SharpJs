using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Ir.ILAst;
using SharpJs.Compiler.Metadata;
using Xunit;
using static SharpJs.Compiler.Ir.MethodStructurer;

namespace SharpJs.Compiler.Tests;

public sealed class OptionalAccessTests
{
    private static readonly TypeInfo Reference = new("object", TypeSource.Other);
    private static readonly MarshalSpec Object = new(ValueKind.Object, "object");
    private readonly StructuredMethodIr _method = new(new MethodSignature("Guard", false, Reference, Object,
        [new(0, "receiver", Reference, StackType.Object, Object, false, false, false),
         new(1, "other", Reference, StackType.Object, Object, false, false, false)], [], [], null));

    private ILVariable Receiver => _method.Parameters[0];
    private LdLoc Read => new(Receiver);
    private LdLoc Other => new(_method.Parameters[1]);
    private static Instruction Null => new(new BoundLoadConst(StackType.Object, null), StackType.Object, [], null);
    private Transfer Test(bool positive = true) => new(new Predicate(positive, StackType.Object), [Read], null);
    private static StLoc Effect(ILInstruction value) => new(null, value, null);
    private static Operations Block(TransferKind exit, params StLoc[] statements) =>
        new(new ILBlock([.. statements], new Transfer(exit, [], null)));

    private Flow? Rewrite(Transfer test, Flow next, params StLoc[] before)
    {
        var head = new ILBlock([.. before], test);
        _method.Body = new Sequence(new Operations(head), next);
        new VariableAnalysis(_method).Recount();
        return NullExpressionTransform.TryRewrite(_method, head, next);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void OptionalInvocationPreservesFallThroughAndEarlyReturns(bool positive)
    {
        var test = Test(positive);
        foreach (var exit in new TransferKind[] { new FallThrough(), new MethodReturn(false) })
        {
            var callback = new Instruction(new BoundInvokeDelegate(null, 0, false), null, [Read], null);
            var present = Block(exit, Effect(callback));
            var absent = Block(exit);
            var choice = positive ? new Choice(test, present, absent) : new Choice(test, absent, present);
            Assert.Same(present, Rewrite(test, choice));
            var access = Assert.IsType<OptionalAccess>(Assert.Single(present.Block.Statements).Value);
            Assert.Same(callback, access.Access);
            Assert.Same(exit, present.Block.Exit.End);
        }
    }

    [Fact]
    public void OptionalCallCannotSwallowAStatementOrChangeTheJoin()
    {
        var test = Test();
        var next = new FallThrough();
        var done = new MethodReturn(false);
        var callback = new Instruction(new BoundInvokeDelegate(null, 0, false), null, [Read], null);
        var present = Block(next, Effect(callback));
        void Retain(Flow whenPresent, Flow? absent)
        {
            Assert.Null(Rewrite(test, new Choice(test, whenPresent, absent)));
            Assert.Same(callback, Assert.Single(present.Block.Statements).Value);
        }
        Retain(present, Block(done));
        Retain(Block(done, Effect(callback)), null);
        Retain(Block(done, Effect(callback)), Block(next));
        Retain(present, Block(next, Effect(callback)));
        Retain(present, new ReturnValue(Null));
        Retain(Block(next), null);
        Retain(Block(next, Effect(new Instruction(new BoundThrow(), null, [Read], null))), null);
        Retain(Block(next, new StLoc(Receiver, callback, null)), null);
        Retain(Block(next, Effect(callback), Effect(callback)), null);
        Retain(Block(next, Effect(new Instruction(new BoundInvokeDelegate(null, 0, false), null, [Other], null))), null);
        Assert.Same(present, Rewrite(test, new Choice(test, present, null)));
    }

    [Fact]
    public void OnlyASingleUseDelegateArgumentMayMoveUnderTheGuard()
    {
        var spill = new ILVariable(VariableKind.StackSlot, StackType.Object);
        _method.Temporaries.Add(spill);
        var argument = new Instruction(new BoundLoadStaticField(StackType.Object, "arg", null, false, false, null, false),
            StackType.Object, [], null);
        var test = Test();
        Operations Arm(ILInstruction arg) => Block(new FallThrough(), new StLoc(spill, argument, null),
            Effect(new Instruction(new BoundInvokeDelegate(null, 1, false), null, [Read, arg], null)));
        var wrong = Arm(Other);
        Assert.Null(Rewrite(test, new Choice(test, wrong, null)));
        Assert.Equal(2, wrong.Block.Statements.Count);
        var arm = Arm(new LdLoc(spill));
        Assert.Same(arm, Rewrite(test, new Choice(test, arm, null)));
        Assert.Empty(_method.Temporaries);
        Assert.Same(argument, Assert.IsType<OptionalAccess>(Assert.Single(arm.Block.Statements).Value).Access.Children[1]);
    }

    [Fact]
    public void AnOptionalValueCannotSkipTheFallbackForARealNullResult()
    {
        var test = Test();
        var field = new BoundLoadField(StackType.Object, "child", false, false, false);
        Flow? Guard(BoundOperation op, ILInstruction target, ILInstruction missing) =>
            Rewrite(test, new ReturnValue(new ConditionalValue(test,
                new Instruction(op, StackType.Object, [target], null), missing)));
        Assert.Null(Guard(field, Read, Other));
        Assert.Null(Guard(field, Other, Null));
        Assert.Null(Guard(field, new Instruction(field, StackType.Object, [Read], null), Null));
        Assert.Null(Guard(field with { NeedsClone = true }, Read, Null));
        Assert.Null(Guard(field with { ReceiverIsByRef = true }, Read, Null));
        Assert.Null(Guard(field with { ReceiverIsValueType = true }, Read, Null));
        Assert.Null(Guard(new BoundInvokeDelegate(StackType.Object, 0, true), Read, Null));
        foreach (var operation in new BoundOperation[] { field, new BoundInvokeDelegate(StackType.Object, 0, false) })
        {
            var missing = Null;
            var result = Assert.IsType<ReturnValue>(Guard(operation, Read, missing));
            var pair = Assert.IsType<NullCoalescingValue>(result.Value);
            Assert.Same(operation, Assert.IsType<OptionalAccess>(pair.Children[0]).Access.Operation);
            Assert.Same(missing, pair.Children[1]);
        }
    }

    [Fact]
    public void OptionalMethodAccessCannotReplaceBaseCallsOrDispatchSlots()
    {
        using var set = AssemblySet.Open(typeof(object).Assembly.Location);
        Assert.True(set.Main.TryFindType("System.Object", out var type));
        var reader = set.Main.Metadata;
        IrInstanceCallTarget Member(string name) => new(set.Main,
            Assert.Single(reader.GetTypeDefinition(type).GetMethods(),
                h => reader.StringComparer.Equals(reader.GetMethodDefinition(h).Name, name)),
            "Object", name, false, false, false, false, null, false, true);
        var plain = Member("GetType");
        var call = new BoundCall(StackType.Object, plain, 1, false);
        Assert.True(CallTargetFacts.CanUseOptionalAccess(call));
        Assert.False(CallTargetFacts.CanUseOptionalAccess(call with { Target = Member("ToString") }));
        Assert.False(CallTargetFacts.CanUseOptionalAccess(call with { CloneReturn = true }));
        Assert.False(CallTargetFacts.CanUseOptionalAccess(call with { SpreadLast = true }));
        Assert.False(CallTargetFacts.CanUseOptionalAccess(call with { DispatchSlot = "slot" }));
        Assert.False(CallTargetFacts.CanUseOptionalAccess(call with { Target = plain with { ReceiverIsValueType = true } }));
        Assert.False(CallTargetFacts.CanUseOptionalAccess(call with { Target = plain with { ReceiverIsByRef = true } }));
        Assert.False(CallTargetFacts.CanUseOptionalAccess(call with { Target = plain with { ConstrainedNeedsBox = true } }));
        Assert.False(CallTargetFacts.CanUseOptionalAccess(call with { Target = plain with { IsConstructorCall = true } }));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void DirectReferenceChoiceCoalescesOnlyTheTestedVariable(bool positive)
    {
        var test = Test(positive);
        var kept = Read;
        var missing = Other;
        var a = new ReturnValue(kept);
        var b = new ReturnValue(missing);
        _method.Body = positive ? new Choice(test, a, b) : new Choice(test, b, a);
        FinishTranslation(_method);
        var result = Assert.IsType<NullCoalescingValue>(Assert.IsType<ReturnValue>(_method.Body).Value);
        Assert.Same(Receiver, Assert.IsType<LdLoc>(result.Children[0]).Variable);
        Assert.Same(missing, result.Children[1]);
    }

    [Fact]
    public void ACoalescingJoinMustTestTheSeedAndReplaceItWithAnIndependentObject()
    {
        var merge = new ILVariable(VariableKind.Merge, StackType.Object);
        _method.Merges.Add(merge);
        var seed = new StLoc(merge, Read, null);
        var test = Test();
        Flow? Join(Transfer branch, ILInstruction fallback) =>
            Rewrite(branch, new ReturnValue(new ConditionalValue(branch, new LdLoc(merge), fallback)), seed);
        Assert.Null(Join(new Transfer(new Predicate(true, StackType.Object), [Other], null), Null));
        Assert.Null(Join(new Transfer(new Predicate(true, StackType.Object), [Null], null), Null));
        Assert.Null(Join(new Transfer(new Predicate(true), [Read], null), Null));
        Assert.Null(Join(test, new LdLoc(merge)));
        Assert.Null(Join(test, new Instruction(new BoundLoadConst(StackType.Int32, 1), StackType.Int32, [], null)));
        Assert.Null(Rewrite(test, new ReturnValue(new LdLoc(merge)), seed));
        Assert.Null(Rewrite(test, new Choice(test, new ReturnValue(Other), new ReturnValue(new LdLoc(merge))), seed));
        Assert.Same(merge, Assert.Single(_method.Merges));
        Assert.IsType<NullCoalescingValue>(Assert.IsType<ReturnValue>(Join(test, Null)).Value);
        Assert.Empty(_method.Merges);
    }
}
