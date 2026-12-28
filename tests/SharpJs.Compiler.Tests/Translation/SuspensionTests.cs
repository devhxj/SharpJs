using Acornima.Ast;
using SharpJs.Compiler.Tests.Infrastructure;
using Xunit;

namespace SharpJs.Compiler.Tests.Translation;

/// <summary>核实挂起前后的值、清理顺序和最终生成器与任务的调用结构。</summary>
public sealed class SuspensionTests : TranslationTest
{
    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public async Task IteratorCleanupUsesTheOriginalMethodForEachFinally(bool optimize, bool maps)
    {
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            var result = CompileCase(dir, "IteratorCleanup", optimize, maps, "async-iterators");
            var module = Parse(result, "probe.js");
            Assert.Empty(Nodes(module).OfType<ClassDeclaration>());
            var functions = Functions(module);
            var nested = functions["Nested"];
            Assert.Equal(3, Nodes(nested).OfType<YieldExpression>().Count());
            Assert.Equal(5, Calls(nested, "Next").Count());
            var scopes = Nodes(nested).OfType<TryStatement>().ToArray();
            Assert.Equal(2, scopes.Length);
            Assert.Same(scopes[1], Assert.Single(Nodes(scopes[0].Block).OfType<TryStatement>()));
            Assert.All(scopes, scope => Assert.Single(Calls(scope.Finalizer!, "Next")));
            var sequential = Nodes(functions["Sequential"]).OfType<TryStatement>().ToArray();
            Assert.Equal(2, sequential.Length);
            Assert.All(sequential, scope => Assert.Single(Calls(scope.Finalizer!, "Mark")));
            var fault = Assert.Single(Nodes(functions["Fault"]).OfType<TryStatement>());
            Assert.Single(Calls(fault.Block, "EnsureNotNull"));
            Assert.Single(Calls(fault.Finalizer!, "Mark"));
            await Expect(dir, result, 43, maps ? """
                import { readFileSync } from "node:fs";
                import { SourceMap } from "node:module";
                const lines = readFileSync(new URL("./probe.js", import.meta.url), "utf8").split("\n");
                const map = new SourceMap(JSON.parse(readFileSync(new URL("./probe.js.map", import.meta.url), "utf8")));
                for (const [statement, sourceLine, sourceColumn] of [
                    ["yield Next(1);", 24, 17], ["Next(3);", 29, 17], ["Next(5);", 35, 13],
                    ["Mark(1);", 45, 13], ["Mark(2);", 50, 13], ["throw EnsureNotNull(null);", 59, 13],
                    ["Mark(6);", 63, 13], ["trace = trace + 1 | 0;", 64, 13]
                ]) {
                    const row = lines.findIndex(line => line.trim() === statement);
                    assert.ok(row >= 0, statement);
                    const col = lines[row].indexOf(statement);
                    const hit = map.findEntry(row, col);
                    assert.match(hit.originalSource, /Example0\.cs$/, statement);
                    assert.deepEqual([hit.generatedLine, hit.generatedColumn, hit.originalLine + 1, hit.originalColumn + 1],
                        [row, col, sourceLine, sourceColumn], statement);
                }
                """ : "");
        }
        finally { dir.Delete(true); }
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public async Task CancellationRetainsTokenIdentityAndReleasesTimersAndCallbacks(bool optimize, bool maps)
    {
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Expect(dir, CompileCase(dir, "Cancellation", optimize, maps, "async-iterators"), 40);
            var identity = CompileCase(dir, "TokenIdentity", optimize, maps, "async-iterators");
            await Expect(dir, identity, 36, """
                import { GetNone, CreateToken, CreateSourceDelay, GetSourceToken, TokenEqualsObject,
                         TokenHash, ThrowIfCancellationRequested, ExceptionToken } from "./clr/CancellationTokenModule.js";
                const token = GetSourceToken(CreateSourceDelay(0));
                assert.equal(GetNone(), CreateToken(false));
                assert.equal(CreateToken(true), CreateToken(true));
                assert.notEqual(token, CreateToken(true));
                assert.equal(typeof TokenHash(token), "number");
                assert.ok(!TokenEqualsObject(token, { value: token, $type: "System.Threading.CancellationToken" }));
                assert.throws(() => ThrowIfCancellationRequested(token), e => ExceptionToken(e) === token);
                """);
            var callbacks = CompileCase(dir, "TokenCallbacks", optimize, maps, "async-iterators");
            var runtime = Functions(Parse(callbacks, "runtime.mjs"));
            Assert.Single(Calls(runtime["DelayTaskWithCancellation"], "Deref"));
            Assert.Single(Calls(runtime["DelayTaskWithCancellation"], "AddTokenCallback"));
            Assert.Single(Calls(runtime["RegisterTokenCallback"], "AddTokenCallback"));
            Assert.Single(Calls(runtime["CompleteDelay"], "UnregisterTokenCallback"));
            Assert.Single(Calls(runtime["CancelDelay"], "ClearTimer"));
            var asyncCancel = runtime["CancelCancellationTokenSourceAsync"];
            Assert.Single(Calls(asyncCancel, "queueMicrotask"));
            Assert.Empty(Calls(asyncCancel, "InvokeCancellationCallbacks"));
            await Expect(dir, callbacks, 344, """
                import { CreateSource, GetSourceToken, Register, RegisteredToken, Unregister,
                         Cancel, CancelAfter, CancelAsync, IsSourceCancellationRequested } from "./clr/CancellationTokenModule.js";
                import { CreateReference, DelayTaskWithCancellation } from "./runtime.mjs";
                const source = CreateSource(), token = GetSourceToken(source);
                let reads = 0;
                const slot = CreateReference(() => { reads++; return token; }, () => assert.fail());
                const done = DelayTaskWithCancellation(1, slot);
                const registration = done.$registration;
                assert.equal(reads, 1);
                assert.equal(source.$callbacks.size, 1);
                await done;
                assert.equal(source.$callbacks.size, 0);
                assert.equal(done.$registration, null);
                assert.equal(done.$timerId, null);
                assert.equal(registration.$callback, null);
                assert.equal(registration.$state, null);
                assert.equal(RegisteredToken(registration), token);
                const pending = DelayTaskWithCancellation(60000, token);
                CancelAfter(source, 0);
                assert.ok(!IsSourceCancellationRequested(source));
                await assert.rejects(pending, e => e.$cancellationToken === token);
                assert.equal(pending.$timerId, null);
                assert.equal(pending.$registration, null);
                assert.equal(source.$callbacks, null);
                const next = CreateSource();
                const order = [];
                const first = Register(GetSourceToken(next), () => order.push(1));
                Register(GetSourceToken(next), () => order.push(2));
                const result = CancelAsync(next);
                assert.ok(IsSourceCancellationRequested(next));
                assert.deepEqual(order, []);
                assert.ok(Unregister(first));
                await result;
                assert.deepEqual(order, [2]);
                assert.equal(result.$callbacks, null);
                Cancel(next);
                assert.deepEqual(order, [2]);
                """);
        }
        finally { dir.Delete(true); }
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public async Task TaskWrappersReadOnceAndIteratorCallsRemainLazy(bool optimize, bool maps)
    {
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            var states = CompileCase(dir, "ValueTaskStates", optimize, maps, "async-iterators");
            var runtime = Functions(Parse(states, "runtime.mjs"));
            var preserved = runtime["PreserveTask"];
            Assert.Single(Calls(preserved, "Deref"));
            Assert.Empty(Calls(preserved, "CreateTask"));
            var result = Assert.Single(Calls(runtime["ValueTaskResult"], "CompletedResult"));
            Assert.Single(Calls(result, "Deref"));
            Assert.Contains(Calls(Parse(states, "probe.js"), "Clone"),
                c => c.Arguments[0] is CallExpression { Callee: Identifier { Name: "ValueTaskResult" } });
            await Expect(dir, states, 27, """
                import { CreateReference, TaskFromResult, PreserveTask, ValueTaskResult } from "./runtime.mjs";
                const task = TaskFromResult(7);
                let reads = 0;
                const ref = CreateReference(() => { reads++; return task; }, () => assert.fail());
                assert.equal(PreserveTask(ref), task);
                assert.equal(reads, 1);
                assert.equal(ValueTaskResult(ref), 7);
                assert.equal(reads, 2);
                """);
            var args = CompileCase(dir, "TaskArguments", optimize, maps, "async-iterators");
            var activities = Functions(Parse(args, "probe.js"))["TwoTasks"];
            Assert.True(Nodes(activities).OfType<YieldExpression>().ToArray() is
                [{ Argument: CallExpression { Callee: Identifier { Name: "CreateCompletedTask" } } },
                 { Argument: NullLiteral }]);
            await Expect(dir, args, 31);
            var sequence = CompileCase(dir, "IteratorCalls", optimize, maps, "async-iterators");
            var functions = Functions(Parse(sequence, "probe.js"));
            var rows = functions["Rows"];
            var yields = Nodes(rows).OfType<YieldExpression>().ToArray();
            Assert.Equal(2, yields.Length);
            Assert.Equal(2, Calls(rows, "Tick").Count());
            Assert.All(yields, y => Assert.True(y.Argument is ObjectExpression { Properties:
                [ObjectProperty { Key: Identifier { Name: "Number" }, Value: CallExpression { Callee: Identifier { Name: "Tick" } } }] }));
            Assert.Equal(2, Calls(functions["Numbers"], "Tick").Count());
            await Expect(dir, sequence, 42);
        }
        finally { dir.Delete(true); }
    }
}
