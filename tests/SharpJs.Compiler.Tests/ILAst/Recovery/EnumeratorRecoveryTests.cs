using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Dispatching;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Ir.ILAst;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Tests.Infrastructure;
using Xunit;
using static SharpJs.Compiler.Ir.MethodStructurer;

namespace SharpJs.Compiler.Tests;

/// <summary>从已编译生成器取得实际接口身份。每次只改一个观察点，确认不完整的协议不会被吞掉。</summary>
public sealed class EnumeratorRecoveryTests : TranslationTest
{
    [Fact]
    public void AsyncProtocolRequiresTheSameCursorTokenAwaiterAndCleanup() => WithSource(true, fixture =>
    {
        var valid = new Loop(fixture);
        Assert.True(valid.Recover());
        Assert.True(valid.Native);

        // 取消令牌不能来自另一个槽，即使它的值看起来也是默认值。
        Reject(loop => loop.Method.Suspension = null);
        Reject(loop => loop.Start.RemoveAt(1));
        Reject(loop => loop.Start[1].Children[0] = Constant());
        Reject(loop => loop.Start[1].Children[0] = DefaultOf(typeof(int)));
        Reject(loop => loop.Start[1].Children[0] = DefaultOf(typeof(CancellationToken), Constant()));
        Reject(loop => loop.Start[1].Children[0] = Invoke(new BoundCall(StackType.Object, fixture.Factory.Target, 0, false)));
        Reject(loop => loop.Open.Children[1] = Constant());
        Reject(loop => loop.Open.Children[1] = new LdLoc(loop.Source));
        Reject(loop => loop.Open.Rewrite(((BoundCall)loop.Open.Operation) with { DispatchSlot = "alternate" }));
        Reject(loop => loop.Open.Rewrite(((BoundCall)loop.Open.Operation) with { CloneReturn = true }));
        Reject(loop => loop.Open.Rewrite(((BoundCall)loop.Open.Operation) with { Target = fixture.Factory.Target }));
        Reject(loop => loop.Open.Rewrite(((BoundCall)loop.Open.Operation) with { Target = Instance(fixture.Protocol!.Move) }));
        Reject(loop => loop.Release.RemoveAt(1));
        Reject(loop => loop.Release[2].Variable = loop.Token);
        Reject(loop => loop.Release[0].Children[0] = Constant());
        Reject(loop => loop.Close.Children[0] = Constant());
        Reject(loop => loop.Close.Children[0] = new LdLoc(loop.Source));
        Reject(loop => loop.Release[0].Children[0] = Runtime(RuntimeOp.AwaiterGetResult, loop.Close));
        Reject(loop => loop.Release[0].Children[0] = Runtime(RuntimeOp.TaskGetAwaiter, Constant()));
        Reject(loop => loop.Close.Rewrite(((BoundCall)loop.Close.Operation) with { Target = Instance(fixture.Protocol!.Current) }));
        Reject(loop => loop.Release[1].Children[0] = Invoke(new BoundSuspend(SuspensionPoint.Tick)));
        Reject(loop => loop.Release[1].Value.Children[0] = Runtime(RuntimeOp.AwaiterPromise, new LdLoc(loop.Awaiter)));
        Reject(loop => loop.Release[1].Value.Children[1] = Runtime(RuntimeOp.AwaiterPromise, new LdLoc(loop.Token)));
        Reject(loop => loop.Release[2].Children[0] = Runtime(RuntimeOp.AwaiterIsCompleted, new LdLoc(loop.Awaiter)));
        Reject(loop => loop.Body = Block());
        Reject(loop => loop.Head.Block.Statements.RemoveAt(1));
        Reject(loop => loop.Head.Block.Statements[0].Children[0] = Constant());
        Reject(loop => loop.Decision.Test.Children[0] = Runtime(RuntimeOp.AwaiterPromise, new LdLoc(loop.MoveAwaiter)));
        Reject(loop => loop.Decision.Test.Children[0] = Constant());
        Reject(loop => loop.Body = new Sequence(loop.Head, loop.Decision with
            { Test = new Transfer(new Predicate(false), loop.Decision.Test.Children, null) }));

        void Reject(Action<Loop> change)
        {
            var loop = new Loop(fixture);
            change(loop);
            Assert.False(loop.Recover());
            Assert.False(loop.Native);
            Assert.IsType<Protected>(Assert.IsType<Sequence>(loop.Method.Body).Next);
        }
    });

    [Fact]
    public void NativeIterationCannotDropVirtualDispatchCloningOrObservableCleanup() => WithSource(false, fixture =>
    {
        var valid = new Loop(fixture);
        Assert.True(valid.Recover());
        Assert.True(valid.Native);
        var unused = new Loop(fixture);
        unused.Reads.Block.Statements.Clear();
        Assert.True(unused.Recover());
        var escaped = new Loop(fixture);
        escaped.Start.Insert(1, new StLoc(null, new LdLoc(escaped.Source), null));
        Assert.True(escaped.Recover());
        Assert.False(escaped.Native);

        Reject(loop => loop.Open.Rewrite(new BoundRuntimeCall(StackType.Object, RuntimeOp.CollectionCurrent, 1, false)));
        Reject(loop => loop.Open.Children[0] = Constant());
        Reject(loop => loop.Release.Clear());
        Reject(loop => loop.Release.Add(new StLoc(null, Constant(), null)));
        Reject(loop => loop.Release[0].Variable = loop.Token);
        Reject(loop => loop.Release[0].Children[0] = Constant());
        Reject(loop => loop.Release[0].Children[0] = Runtime(RuntimeOp.CollectionMoveNext, new LdLoc(loop.Cursor)));
        Reject(loop => loop.Release[0].Children[0] = Runtime(RuntimeOp.CollectionDispose, new LdLoc(loop.Source)));
        Reject(loop => loop.Release[0].Children[0] = Runtime(RuntimeOp.CollectionDispose, Constant()));
        Reject(loop => loop.Release[0].Children[0] = Runtime(RuntimeOp.CollectionDispose, new LdLoc(loop.Cursor), Constant()));
        Reject(loop => loop.Release[0].Children[0] = Invoke(new BoundLoadIndirect(StackType.Object, false), new LdLoc(loop.Cursor)));
        Reject(loop => loop.Current.Rewrite(((BoundRuntimeCall)loop.Current.Operation) with { CloneReturn = true }));
        var owned = new Loop(fixture);
        owned.Current.Rewrite(((BoundRuntimeCall)owned.Current.Operation) with { DispatchSlot = "alternate" });
        Assert.True(owned.Recover());
        Assert.True(owned.Native);
        Reject(loop => loop.Open.Rewrite(((BoundDispatchCall)loop.Open.Operation) with { DispatchSlot = "alternate" }));
        Reject(loop => loop.Reads.Block.Statements.Add(new StLoc(null, new LdLoc(loop.Cursor), null)));
        Reject(loop => loop.Decision.Test.Children[0] = Runtime(RuntimeOp.CollectionCurrent, new LdLoc(loop.Cursor)));
        Reject(loop => loop.Body = Block());
        Reject(loop => loop.Body = new While(new(loop.Decision.Test, false), loop.Reads));
        Reject(loop => loop.Body = new While(new(loop.Decision.Test, true), new Protected(loop.Reads, [], Block())));
        Reject(loop => loop.Method.Temporaries.Add(loop.Guard.Variable = new(VariableKind.StackSlot, StackType.Object)));

        void Reject(Action<Loop> change)
        {
            var loop = new Loop(fixture);
            change(loop);
            Assert.False(loop.Recover());
            Assert.False(loop.Native);
        }
    });

    private static void WithSource(bool asynchronous, Action<Fixture> test)
    {
        var compiled = CompileApplication("""
            using System.Collections.Generic;
            using System.Threading.Tasks;
            [SharpJs.Web.Chunk("probe.js")]
            public static class Probe
            {
                static int trace;
                static IEnumerable<int> Values()
                {
                    try { yield return 1; } finally { trace++; }
                }
                static async IAsyncEnumerable<int> Later()
                {
                    try { await Task.Yield(); yield return 1; } finally { trace++; }
                }
                public static int Sum()
                {
                    int result = 0;
                    foreach (var i in Values()) result += i;
                    return result;
                }
                public static async Task<int> SumLater()
                {
                    int result = 0;
                    await foreach (var i in Later()) result += i;
                    return result;
                }
            }
            """, set =>
        {
            List<Fixture> fixtures = [];
            using var session = new CompilationSession(set, observeBaseline: method =>
            {
                if (!method.Stages.Contains(nameof(EnumeratorRecovery))) return;
                var loops = new LoopSources();
                loops.Scan(method.Body!);
                foreach (var source in loops.Sources)
                    if (source.Operation is BoundCall { Target: IrModuleCallTarget target } factory &&
                        method.Bindings!.Iterator(target) is { } info && asynchronous == (info.Async != null))
                        fixtures.Add(new(method, factory with { Target = target with { NativeIteration = false } }, info.Async));
            });
            var result = session.Emit();
            Assert.True(result.Success, string.Join("\n", result.Diagnostics));
            test(Assert.Single(fixtures));
            return result;
        });
        Assert.True(compiled.Success);
    }

    private sealed class LoopSources : LexicalFlowVisitor
    {
        internal List<Instruction> Sources { get; } = [];
        internal void Scan(Flow flow) => Visit(flow, Root);
        protected override void Read(ILInstruction instruction, Scope scope) { }
        protected override void ReadIterationSource(ILInstruction array, Scope scope) =>
            Sources.Add(Assert.IsType<Instruction>(array));
    }

    private sealed record Fixture(StructuredMethodIr Method, BoundCall Factory, AsyncIterationProtocol? Protocol);

    private sealed class Loop
    {
        internal readonly StructuredMethodIr Method;
        internal readonly List<StLoc> Start = [], Release = [];
        internal readonly ILVariable Source = Slot(), Token = Slot(), Cursor = Slot(), Awaiter = Slot(), MoveAwaiter = Slot();
        internal readonly Operations Head = Block(), Reads = Block();
        internal readonly LdLoc Guard;
        internal readonly Instruction Open, Current;
        internal readonly Choice Decision;
        internal Flow Body;
        internal Instruction Close => (Instruction)Release[0].Value.Children[0];
        private readonly Instruction factory;
        internal bool Native => factory.Operation is BoundCall { Target: IrModuleCallTarget { NativeIteration: true } };

        internal Loop(Fixture fixture)
        {
            Method = new(fixture.Method.Method) { Bindings = fixture.Method.Bindings, Suspension = fixture.Method.Suspension };
            Method.Temporaries.AddRange([Source, Token, Cursor, Awaiter, MoveAwaiter]);
            Guard = new LdLoc(Cursor);
            factory = Invoke(fixture.Factory);
            Start.Add(new(Source, factory, null));
            Instruction move;
            if (fixture.Protocol is { } protocol)
            {
                Start.Add(new(Token, DefaultOf(typeof(CancellationToken)), null));
                Open = Member(protocol.Open, new LdLoc(Source), new LdLoc(Token));
                Current = Member(protocol.Current, new LdLoc(Cursor));
                move = Wait(Head.Block.Statements, MoveAwaiter, protocol.Move);
                var close = Wait(Release, Awaiter, protocol.Close);
                Release.Add(new(null, close, null));
            }
            else
            {
                Open = Runtime(RuntimeOp.CollectionGetEnumerator, new LdLoc(Source));
                Current = Runtime(RuntimeOp.CollectionCurrent, new LdLoc(Cursor));
                move = Runtime(RuntimeOp.CollectionMoveNext, new LdLoc(Cursor));
                Release.Add(new(null, Runtime(RuntimeOp.CollectionDispose, new LdLoc(Cursor)), null));
            }
            Start.Add(new(Cursor, Open, null));
            Reads.Block.Statements.Add(new(null, Current, null));
            Decision = new(new Transfer(new Predicate(true), [move], null), Reads, null);
            Body = fixture.Protocol == null ? Decision : new Sequence(Head, Decision);
        }

        internal bool Recover()
        {
            var cleanup = new Choice(new Transfer(new Predicate(true, StackType.Object), [Guard], null),
                Block(Release), null);
            Method.Body = new Sequence(Block(Start), new Protected(Body, [], cleanup));
            new VariableAnalysis(Method).Recount();
            return new EnumeratorRecovery(Method).Run();
        }

        private Instruction Wait(List<StLoc> steps, ILVariable awaiter, MethodDispatch.Method method)
        {
            steps.Add(new(awaiter, Runtime(RuntimeOp.TaskGetAwaiter, Member(method, new LdLoc(Cursor))), null));
            steps.Add(new(null, Invoke(new BoundSuspend(SuspensionPoint.Task),
                Runtime(RuntimeOp.AwaiterIsCompleted, new LdLoc(awaiter)),
                Runtime(RuntimeOp.AwaiterPromise, new LdLoc(awaiter))), null));
            return Runtime(RuntimeOp.AwaiterGetResult, new LdLoc(awaiter));
        }

        private static ILVariable Slot() => new(VariableKind.StackSlot, StackType.Object) { DeclareAtStore = true };
    }

    private static Operations Block(List<StLoc>? stores = null) => new(new ILBlock(stores ?? [], new(new FallThrough(), [], null)));
    private static Instruction Invoke(BoundOperation op, params ILInstruction[] args) => new(op, op.Representation, args, null);
    private static Instruction Constant() => Invoke(new BoundLoadConst(StackType.Object, null));
    private static Instruction DefaultOf(Type type, params ILInstruction[] args) =>
        Invoke(new BoundCall(StackType.Object, new IrBoundCallTarget(new BindingEntry("default", "default", "test")
            { DefaultValueFor = type.FullName }), args.Length, false), args);
    private static Instruction Runtime(RuntimeOp op, params ILInstruction[] args) =>
        Invoke(new BoundRuntimeCall(StackType.Object, op, args.Length, false), args);
    private static IrInstanceCallTarget Instance(MethodDispatch.Method method) =>
        new(method.Owner.Assembly, method.Handle, method.Owner.ClassKey, method.Name, true, false, false, false, null, false, false);
    private static Instruction Member(MethodDispatch.Method method, params ILInstruction[] args) =>
        Invoke(new BoundCall(StackType.Object, Instance(method), args.Length, false), args);
}
