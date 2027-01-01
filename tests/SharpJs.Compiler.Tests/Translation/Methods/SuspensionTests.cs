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
    public async Task SourcesAreLazyForManagedCallersAndPromisesForScript(bool maps, bool runtimeAsync)
    {
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Expect(dir, CompileCase(dir, "ValueTaskSource", maps, "audit/boundary", runtimeAsync), 500);
            await Expect(dir, CompileCase(dir, "VoidValueTaskSource", maps, "audit/boundary", runtimeAsync), 600);
            var exports = CompileCase(dir, "ValueTaskExports", maps, "audit/boundary", runtimeAsync);
            var declarations = Assert.Single(exports.Files, f => f.RelativePath == "provider.d.ts").Content;
            Assert.Contains("export function Letter(c: string): Promise<string>;", declarations);
            Assert.Contains("export function Flag(flag: boolean): Promise<boolean>;", declarations);
            Assert.Contains("export function Letter$managed(): number;", declarations);
            Assert.DoesNotContain("Letter$managed$1", declarations);
            var methods = Functions(Parse(exports, "provider.js"));
            Assert.DoesNotContain("Direct$managed", methods.Keys);
            Assert.Single(Calls(methods["Direct"], "PreserveTask"));
            Assert.Contains("Cleanup$managed", methods.Keys);
            await Expect(dir, exports, 700, """
                import { Letter, Flag, Saved, Letter$managed, Reads, Direct, Cleanup, AtCleanup } from "./provider.js";
                const before = Reads;
                const letter = Letter("M");
                assert.ok(letter instanceof Promise);
                assert.equal(await letter, "M");
                assert.equal(await letter, "M");
                assert.equal(Reads, before + 1);
                assert.equal(await Flag(false), false);
                assert.equal(await Flag(true), true);
                assert.equal(await Saved("P"), "P");
                assert.equal(Reads, before + 4);
                assert.equal(Letter$managed(), 73);
                assert.equal(await Direct("X"), "X");
                assert.equal(await Cleanup("Y"), "Y");
                assert.equal(AtCleanup, before + 5);
                assert.equal(Reads, before + 6);
                """);
        }
        finally { dir.Delete(true); }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task InstanceIteratorsCaptureTheirReceiverAtTheRightTime(bool maps)
    {
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            var result = CompileCase(dir, "IteratorReceivers", maps, "async-iterators");
            var module = Parse(result, "probe.js");
            var methods = Nodes(module).OfType<MethodDefinition>().ToArray();
            var step = Assert.Single(methods, m => m.Key is Identifier { Name: "Step" });
            var read = Assert.Single(methods, m => m.Key is Identifier { Name: "Read" });
            Assert.True(Assert.Single(MemberCalls(read, "bind")).Arguments is [ThisExpression]);
            Assert.Empty(Calls(read, "Clone"));
            var snapshot = Assert.Single(Nodes(step).OfType<VariableDeclarator>(),
                d => d.Init is CallExpression { Callee: Identifier { Name: "Clone" }, Arguments: [ThisExpression] });
            var name = Assert.IsType<Identifier>(snapshot.Id).Name;
            Assert.True(Assert.Single(MemberCalls(step, "call")).Arguments is [
                CallExpression { Callee: Identifier { Name: "Clone" }, Arguments: [Identifier capture] }] && capture.Name == name);
            var yields = Nodes(step).OfType<YieldExpression>().ToArray();
            Assert.Equal(2, yields.Length);
            Assert.All(yields, y => Assert.True(y.Argument is CallExpression
                { Callee: Identifier { Name: "Clone" }, Arguments: [ThisExpression] }));
            Assert.Empty(Calls(module, "IteratorCursor"));
            var echo = Functions(module)["Echo"];
            Assert.Equal("Symbol", Assert.IsType<Identifier>(Assert.Single(echo.Params)).Name);
            Assert.Single(Nodes(echo).OfType<MemberExpression>(), member =>
                member is { Object: Identifier { Name: "globalThis" }, Property: Identifier { Name: "Symbol" } });
            Assert.All(result.MethodTranslations.Where(t => t.CompletedStages.Contains("NativeIterator")), t =>
            {
                Assert.Single(t.CompletedStages, stage => stage == "ILReader");
                Assert.Single(t.CompletedStages, stage => stage == "YieldReturnDecompiler");
                Assert.Single(t.CompletedStages, stage => stage == "StateMachineRecovery");
            });
            await Expect(dir, result, 106);
        }
        finally { dir.Delete(true); }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task DirectAndReusableCursorsKeepTheNativeAndManagedProtocols(bool maps)
    {
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            var result = CompileCase(dir, "IteratorCursors", maps, "async-iterators");
            var module = Parse(result, "probe.js");
            var functions = Functions(module);
            var attach = ImportedName(module, "./bcl/CollectionModule.js", "IteratorCursor");
            var cursor = Assert.Single(Calls(functions["Cursor"], attach));
            Assert.True(cursor.Arguments is [CallExpression { Callee: FunctionExpression { Generator: true } },
                BooleanLiteral { Value: false }, _, StringLiteral { Value: "System.Int32" }, NumericLiteral { Value: 0 }]);
            Assert.Empty(Calls(functions["Cursor"], "Box"));
            Assert.Single(Calls(functions["Boxed"], "Box"));
            Assert.True(Assert.Single(Calls(functions["Colors"], attach)).Arguments is
                [ObjectExpression, BooleanLiteral { Value: true }, _, Identifier, NullLiteral]);
            var declarations = Assert.Single(result.Files, f => f.RelativePath == "probe.d.ts").Content;
            Assert.Contains("Cursor(x: number): IterableIterator<number>", declarations);
            Assert.Contains("Boxed(x: number): IterableIterator<unknown>", declarations);
            Assert.Contains("Objects(x: number): Iterable<unknown>", declarations);
            await Expect(dir, result, 107, """
                import { Cursor, Objects } from "./probe.js";
                import { MoveNextCollectionEnumerator as move, GetCollectionEnumeratorCurrent as current, DisposeCollectionEnumerator as close } from "./bcl/CollectionModule.js";
                const a = Cursor(8);
                assert.strictEqual(a[Symbol.iterator](), a);
                assert.deepEqual(a.next(), { value: 8, done: false });
                assert.ok(move(a));
                assert.equal(current(a), 9);
                close(a);
                assert.equal(a.next().done, true);
                const b = Cursor(5);
                assert.ok(move(b));
                assert.equal(b.next().value, 6);
                assert.equal(b.return().done, true);
                assert.ok(!move(b));
                const items = Objects(3);
                assert.notStrictEqual(items[Symbol.iterator](), items[Symbol.iterator]());
                """);
        }
        finally { dir.Delete(true); }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task EmptyAndIdenticalCleanupBodiesKeepTheirOwnSourceLocations(bool maps)
    {
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            var result = CompileCase(dir, "IteratorCompletion", maps, "async-iterators");
            var functions = Functions(Parse(result, "probe.js"));
            var empty = Assert.Single(Nodes(functions["Empty"]).OfType<FunctionExpression>());
            Assert.True(empty.Generator);
            Assert.Empty(Nodes(empty).OfType<YieldExpression>());
            var scope = Assert.Single(Nodes(empty).OfType<TryStatement>());
            Assert.Single(Nodes(scope.Finalizer!).OfType<AssignmentExpression>());
            var sequential = Nodes(functions["Sequential"]).OfType<TryStatement>().ToArray();
            Assert.Equal(2, sequential.Length);
            Assert.All(sequential, block => Assert.Single(Calls(block.Finalizer!, "Mark")));
            Assert.Equal(2, Nodes(functions["Nested"]).OfType<TryStatement>().Count());
            var deep = Nodes(functions["Deep"]).OfType<TryStatement>().ToArray();
            Assert.Equal(3, deep.Length);
            Assert.All(deep, block => Assert.Single(Calls(block.Finalizer!, "Mark")));
            Assert.Equal(2, Nodes(deep[0].Block).OfType<TryStatement>().Count());
            var branches = Nodes(functions["Branches"]).OfType<TryStatement>().ToArray();
            Assert.Equal(2, branches.Length);
            Assert.True(branches[0].End < branches[1].Start);
            Assert.All(branches, block =>
            {
                Assert.Single(Nodes(block.Block).OfType<YieldExpression>());
                Assert.Single(Calls(block.Finalizer!, "Mark"));
            });
            var joined = Nodes(functions["Joined"]).OfType<TryStatement>().ToArray();
            Assert.Equal(3, joined.Length);
            Assert.Equal(2, joined[0].Block.Body.OfType<TryStatement>().Count());
            await Expect(dir, result, 108, maps ? """
                import { readFileSync } from "node:fs";
                import { SourceMap } from "node:module";
                const lines = readFileSync(new URL("./probe.js", import.meta.url), "utf8").split("\n");
                const map = new SourceMap(JSON.parse(readFileSync(new URL("./probe.js.map", import.meta.url), "utf8")));
                const positions = statement => lines.flatMap((line, row) => {
                    if (line.trim() !== statement) return [];
                    const hit = map.findEntry(row, line.indexOf(statement));
                    assert.equal(hit.generatedLine, row);
                    assert.match(hit.originalSource, /Example0\.cs$/);
                    return [hit.originalLine + 1];
                });
                // 按生成函数顺序核对 Branches、Deep、Joined 和 Sequential 的每个清理点。
                assert.deepEqual(positions("Mark();"), [69, 74, 57, 59, 61, 83, 85, 87, 31, 36]);
                assert.deepEqual(positions("trace = trace + 4 | 0;"), [22]);
                assert.deepEqual(positions("trace = trace + 2 | 0;"), [45]);
                assert.deepEqual(positions("trace = trace + 3 | 0;"), [46]);
                """ : "");
        }
        finally { dir.Delete(true); }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task MutableStructParametersAndYieldedValuesHaveSeparateStorage(bool maps)
    {
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            var result = CompileCase(dir, "IteratorValues", maps, "async-iterators");
            var module = Parse(result, "probe.js");
            var functions = Functions(module);
            var rows = functions["Rows"];
            var invoke = Assert.Single(Nodes(rows).OfType<CallExpression>(), c => c.Callee is FunctionExpression);
            var generator = Assert.IsType<FunctionExpression>(invoke.Callee);
            Assert.True(generator.Generator);
            Assert.True(invoke.Arguments is [CallExpression { Callee: Identifier { Name: "Clone" },
                Arguments: [Identifier { Name: "cell" }] }]);
            var scope = Assert.Single(Nodes(generator).OfType<TryStatement>());
            var yields = Nodes(scope.Block).OfType<YieldExpression>().ToArray();
            Assert.Equal(3, yields.Length);
            Assert.All(yields, item => Assert.True(item.Argument is CallExpression
                { Callee: Identifier { Name: "Clone" }, Arguments: [Identifier { Name: "cell" }] }));
            var replace = Assert.Single(Calls(scope.Block, "Replace"));
            Assert.Single(Calls(replace, "CreateReference"));
            Assert.Single(MemberCalls(scope.Block, "set_N"));
            Assert.Single(MemberCalls(scope.Finalizer!, "set_N"));
            Assert.Contains(Nodes(scope.Finalizer!).OfType<AssignmentExpression>(),
                assignment => assignment.Left is Identifier { Name: "closed" });
            Assert.Equal(2, Calls(functions["Boxes"], "Box").Count());
            Assert.Empty(Calls(functions["Optional"], "Box"));
            await Expect(dir, result, 103);
        }
        finally { dir.Delete(true); }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ClosedIteratorUsesTheActualElementTypeAndCapturesReadOnlyArguments(bool maps)
    {
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            var result = CompileCase(dir, "IteratorClosed", maps, "async-iterators");
            var functions = Functions(Parse(result, "probe.js"));
            Assert.Single(Calls(functions["Run"], "GetCollectionEnumerator"));
            var runtime = Functions(Parse(result, "bcl/CollectionModule.js"));
            Assert.DoesNotContain("IteratorCursor", runtime.Keys);
            Assert.DoesNotContain("RegisterCursor", runtime.Keys);
            Assert.DoesNotContain("OpenIteratorCursor", runtime.Keys);
            string[] elements = ["[IteratorClosed]Entry/Cell", "[IteratorClosed]Entry/Item", "int32"];
            var rows = elements.Select(type => functions[ClosedName(result, "Rows", type)]).ToArray();
            Assert.Equal(3, rows.Length);
            foreach (var function in rows)
            {
                var method = Assert.Single(Nodes(function).OfType<ObjectProperty>());
                Assert.True(method.Computed && method.Method);
                var generator = Assert.IsType<FunctionExpression>(method.Value);
                Assert.True(generator.Generator);
                Assert.Empty(generator.Params);
                Assert.Empty(Nodes(function).OfType<ArrowFunctionExpression>());
            }
            var defaults = rows.Select(p => Nodes(p).OfType<YieldExpression>().Last().Argument).ToArray();
            Assert.Single(defaults, n => n is NewExpression);
            Assert.Single(defaults, n => n is NullLiteral);
            Assert.Single(defaults, n => n is NumericLiteral { Value: 0 });
            Assert.Equal(2, rows.Count(p => !Calls(p, "Clone").Any()));
            var reads = elements.Select(type => functions[ClosedName(result, "Elements", type)])
                .Select(p => Assert.Single(Calls(p, "GetArrayElement"))).ToArray();
            Assert.Equal(3, reads.Length);
            Assert.Single(reads, call => call.Arguments[2] is BooleanLiteral { Value: true });
            Assert.Equal(2, reads.Count(call => call.Arguments[2] is BooleanLiteral { Value: false }));
            await Expect(dir, result, 104);
        }
        finally { dir.Delete(true); }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task RecoveredStorageUsesVerifiedArrayConversionsAndCheckedOperations(bool maps)
    {
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            var result = CompileCase(dir, "IteratorStorage", maps, "async-iterators");
            var functions = Functions(Parse(result, "probe.js"));
            var checkedBody = functions["Checked"];
            var scopes = Nodes(checkedBody).OfType<TryStatement>().ToArray();
            Assert.Equal(2, scopes.Length);
            Assert.Single(Calls(scopes[1].Finalizer!, "DisposeCollectionEnumerator"));
            Assert.Single(Calls(scopes[1].Block, "AddCheckedInt32"));
            Assert.Empty(Nodes(checkedBody).OfType<NewExpression>());
            var items = functions["Items"];
            Assert.Equal(2, Calls(items, "SetArrayElement").Count());
            Assert.Single(Nodes(items).OfType<MemberExpression>(), member =>
                member is { Computed: false, Property: Identifier { Name: "length" } });
            Assert.Empty(Calls(items, "Number"));
            Assert.Single(MemberCalls(functions["Numbers"], "asIntN"));
            Assert.Equal(2, Nodes(functions["Numbers"]).OfType<YieldExpression>().Count());
            await Expect(dir, result, 105);
        }
        finally { dir.Delete(true); }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task IteratorCleanupUsesTheOriginalMethodForEachFinally(bool maps)
    {
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            var result = CompileCase(dir, "IteratorCleanup", maps, "async-iterators");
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
    [InlineData(false)]
    [InlineData(true)]
    public async Task CancellationRetainsTokenIdentityAndReleasesTimersAndCallbacks(bool maps)
    {
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Expect(dir, CompileCase(dir, "Cancellation", maps, "async-iterators"), 40);
            var identity = CompileCase(dir, "TokenIdentity", maps, "async-iterators");
            await Expect(dir, identity, 36, """
                import { GetNone, CreateToken, CreateSourceDelay, GetSourceToken, TokenEqualsObject,
                         TokenHash, ThrowIfCancellationRequested, ExceptionToken } from "./bcl/CancellationTokenModule.js";
                const token = GetSourceToken(CreateSourceDelay(0));
                assert.equal(GetNone(), CreateToken(false));
                assert.equal(CreateToken(true), CreateToken(true));
                assert.notEqual(token, CreateToken(true));
                assert.equal(typeof TokenHash(token), "number");
                assert.ok(!TokenEqualsObject(token, { value: token, $type: "System.Threading.CancellationToken" }));
                assert.throws(() => ThrowIfCancellationRequested(token), e => ExceptionToken(e) === token);
                """);
            var callbacks = CompileCase(dir, "TokenCallbacks", maps, "async-iterators");
            var runtime = Functions(Parse(callbacks, "bcl/TaskModule.js"));
            Assert.Single(Calls(runtime["DelayTaskWithCancellation"], "Deref"));
            Assert.Single(Calls(runtime["DelayTaskWithCancellation"], "AddTokenCallback"));
            var tokens = Functions(Parse(callbacks, "bcl/CancellationTokenModule.js"));
            Assert.Single(Calls(tokens["RegisterState"], "AddTokenCallback"));
            Assert.Single(Calls(runtime["CompleteDelay"], "Unregister"));
            Assert.Single(Calls(runtime["CancelDelay"], "ClearTimer"));
            var asyncCancel = tokens["CancelAsync"];
            Assert.Single(Calls(asyncCancel, "queueMicrotask"));
            Assert.Empty(Calls(asyncCancel, "InvokeCancellationCallbacks"));
            await Expect(dir, callbacks, 344, """
                import { CreateSource, GetSourceToken, Register, RegisteredToken, Unregister,
                         Cancel, CancelAfter, CancelAsync, IsSourceCancellationRequested } from "./bcl/CancellationTokenModule.js";
                import { CreateReference } from "./bcl/RuntimeModule.js";
                import { DelayTaskWithCancellation } from "./bcl/TaskModule.js";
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
    [InlineData(false)]
    [InlineData(true)]
    public async Task TaskWrappersReadOnceAndIteratorCallsRemainLazy(bool maps)
    {
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            var states = CompileCase(dir, "ValueTaskStates", maps, "async-iterators");
            var runtime = Functions(Parse(states, "bcl/TaskModule.js"));
            var preserved = runtime["PreserveTask"];
            Assert.Single(Calls(preserved, "Deref"));
            Assert.Empty(Calls(preserved, "CreateTask"));
            var result = Assert.Single(Calls(runtime["ValueTaskResult"], "CompletedResult"));
            Assert.Single(Calls(result, "Deref"));
            Assert.Contains(Calls(Parse(states, "probe.js"), "Clone"),
                c => c.Arguments[0] is CallExpression { Callee: Identifier { Name: "ValueTaskResult" } });
            await Expect(dir, states, 27, """
                import { CreateReference } from "./bcl/RuntimeModule.js";
                import { TaskFromResult, PreserveTask, ValueTaskResult } from "./bcl/TaskModule.js";
                const task = TaskFromResult(7);
                let reads = 0;
                const ref = CreateReference(() => { reads++; return task; }, () => assert.fail());
                assert.equal(PreserveTask(ref), task);
                assert.equal(reads, 1);
                assert.equal(ValueTaskResult(ref), 7);
                assert.equal(reads, 2);
                """);
            var args = CompileCase(dir, "TaskArguments", maps, "async-iterators");
            var activities = Functions(Parse(args, "probe.js"))["TwoTasks"];
            Assert.True(Nodes(activities).OfType<YieldExpression>().ToArray() is
                [{ Argument: CallExpression { Callee: Identifier { Name: "CreateCompletedTask" } } },
                 { Argument: NullLiteral }]);
            await Expect(dir, args, 31);
            var sequence = CompileCase(dir, "IteratorCalls", maps, "async-iterators");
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
