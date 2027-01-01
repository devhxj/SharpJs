using SharpJs.Compiler.Tests.Infrastructure;
using SharpJs.NodeHost;
using System.IO;
using Xunit;

namespace SharpJs.Compiler.Tests.Translation;

public sealed class StructuredMethodTests : TranslationTest
{
    [Fact]
    public Task AddressedFieldsKeepTheirValueAndLocation() => CompareExports("""
        using System;
        using System.Runtime.CompilerServices;

        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            private sealed class Box { internal int X; }
            private struct Pair
            {
                internal int Left, Right;
                internal bool Same(ref int value) => Unsafe.AreSame(ref Left, ref value);
                internal bool Reverse(ref int value) => Unsafe.AreSame(ref value, ref Left);
                internal bool Repeated() => Unsafe.AreSame(ref Left, ref Left);
                internal bool IsSelf(ref Pair value) => Unsafe.AreSame(ref this, ref value);
                internal bool AtOrigin(ref Pair value) =>
                    Unsafe.ByteOffset(ref value, ref this) == 0 && Unsafe.ByteOffset(ref this, ref value) == 0;
            }
            private sealed class Holder { internal Pair Item; }

            public static int ReadAgain(int x)
            {
                var owner = new Box { X = x };
                ref int field = ref owner.X;
                field += 2;
                owner.X++;
                return field * 10 + owner.X;
            }

            private static int Check(Box owner, ref int observed)
            {
                ref int value = ref owner.X;
                ++observed;
                return value;
            }

            public static int ReadNull(int x)
            {
                try { return Check(x == 0 ? null : new Box { X = x }, ref x); }
                catch (NullReferenceException) { return x - 1; }
            }

            private static int Advance(ref int value) => ++value;
            private static void Store(Box owner, ref int value) => owner.X = Advance(ref value);
            public static int WriteNull(int x)
            {
                var owner = x == 0 ? null : new Box();
                try { Store(owner, ref x); }
                catch (NullReferenceException) { return x; }
                owner.X += Advance(ref x);
                return owner.X * 10 + x;
            }

            private static ref int GetLeft(ref Pair pair) => ref pair.Left;
            private static ref int GetRight(ref Pair pair) => ref pair.Right;
            public static int Local(int x)
            {
                var pair = new Pair { Left = x };
                var copy = pair;
                ref int first = ref pair.Left;
                if (!Unsafe.AreSame(ref first, ref GetLeft(ref pair))) return -301;
                if (Unsafe.AreSame(ref first, ref GetLeft(ref copy))) return -302;
                if (!pair.Repeated()) return -303;
                if (!pair.Same(ref first)) return -304;
                if (copy.Same(ref first)) return -305;
                if (!pair.Reverse(ref first) || copy.Reverse(ref first)) return -306;
                if (!pair.IsSelf(ref pair) || copy.IsSelf(ref pair)) return -307;
                if (!pair.AtOrigin(ref pair)) return -308;
                pair = new Pair { Left = x + 1 };
                return first;
            }

            public static int Interior(int x)
            {
                var array = new Pair[2];
                array[0] = new Pair { Left = x, Right = x };
                ref int first = ref GetLeft(ref array[0]);
                if (!Unsafe.AreSame(ref first, ref GetLeft(ref array[0]))) return -101;
                if (Unsafe.AreSame(ref first, ref GetLeft(ref array[1]))) return -102;
                if (Unsafe.AreSame(ref first, ref GetRight(ref array[0]))) return -103;
                if (!array[0].Same(ref first) || array[1].Same(ref first)) return -104;
                if (!array[0].IsSelf(ref array[0]) || array[0].IsSelf(ref array[1])) return -105;
                if (!array[1].IsSelf(ref array[1]) || !array[1].AtOrigin(ref array[1])) return -106;
                ref Pair second = ref Unsafe.Add(ref array[0], 1);
                if (!array[1].IsSelf(ref second) || !second.IsSelf(ref array[1])) return -107;
                if (!second.AtOrigin(ref array[1]) || second.IsSelf(ref array[0])) return -108;
                if (Unsafe.ByteOffset(ref array[0], ref second) != 8) return -109;
                if (!second.Same(ref array[1].Left) || !array[1].Reverse(ref GetLeft(ref second))) return -110;
                if (!Unsafe.AreSame(ref GetLeft(ref second), ref GetLeft(ref array[1]))) return -111;
                if (array[1].IsSelf(ref Unsafe.Add(ref array[0], array.Length))) return -112;
                array[0] = new Pair { Left = x + 1 };
                return first;
            }

            public static int Nested(int x)
            {
                var a = new Holder { Item = new Pair { Left = x } };
                var b = new Holder { Item = new Pair { Left = x } };
                ref int first = ref a.Item.Left;
                ref int again = ref GetLeft(ref a.Item);
                if (!Unsafe.AreSame(ref first, ref again)) return -201;
                if (Unsafe.AreSame(ref first, ref GetLeft(ref b.Item))) return -202;
                if (!a.Item.Reverse(ref again) || b.Item.Reverse(ref first)) return -203;
                a.Item = new Pair { Left = x + 1 };
                return first * 10 + again;
            }
        }
        """, [-1, 0, 1, 42], module =>
        {
            var read = Functions(module)["ReadAgain"];
            Assert.Empty(MemberCalls(read, "get"));
            Assert.Empty(MemberCalls(read, "set"));
        });

    [Fact]
    public async Task ConstrainedReferenceReadsRespectArgumentSideEffects()
    {
        var result = Compile("""
            using System;
            [SharpJs.Web.Chunk("probe.js")]
            public static class Probe
            {
                private interface I { int Take(int delta); }
                private sealed class Counter : I
                {
                    internal int N;
                    public int Take(int delta) => N += delta;
                }
                private sealed class Box<T> { internal T Value; }
                private static int Parameter<T>(T value) where T : I => value.Take(1) + value.Take(2);
                private static int Field<T>(Box<T> box) where T : I => box.Value.Take(3);
                private static int Change<T>(Box<T> box, T next) { box.Value = next; return 4; }
                private static int Replace<T>(Box<T> box, T next) where T : I =>
                    box.Value.Take(Change(box, next));

                public static int Run()
                {
                    var old = new Counter();
                    var next = new Counter { N = 20 };
                    var box = new Box<I> { Value = old };
                    int result = Parameter(box.Value) + Field(box) + Replace(box, next);
                    return result * 10000 + old.N * 100 + next.N;
                }

                public static int CheckNull()
                {
                    var box = new Box<I>();
                    try { Field(box); }
                    catch (NullReferenceException) { return 1; }
                    return 0;
                }
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var functions = Functions(Parse(result, "probe.js"));
        Assert.Empty(MemberCalls(functions["Parameter"], "get"));
        Assert.Empty(MemberCalls(functions["Field"], "get"));
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import { Run, CheckNull } from "./probe.js";
                import assert from "node:assert/strict";
                assert.equal(Run(), 201020);
                assert.equal(CheckNull(), 1);
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task FieldReferencesFollowTheObjectSelectedAtAddressCreation()
    {
        var result = Compile("""
            using System;
            using System.Runtime.CompilerServices;
            [SharpJs.Web.Chunk("peer.js")]
            public static class Peer
            {
                public static int Total;
                public static bool IsTotal(ref int other) => Unsafe.AreSame(ref Total, ref other);
            }

            [SharpJs.Web.Chunk("probe.js")]
            public static class Probe
            {
                private sealed class Box { internal int A, B; }
                private static void Set(ref int x, ref int y) { x++; y += x; }
                private static ref int Slot(Box x) => ref x.A;
                private static bool Same(Box a, Box b) => Unsafe.AreSame(ref a.A, ref Slot(b));
                public static int Total;

                public static bool AcrossCalls()
                {
                    var a = new Box();
                    var b = new Box();
                    return Same(a, a) && !Same(a, b) &&
                        Unsafe.ByteOffset(ref Slot(a), ref a.A) == 0 &&
                        Unsafe.AreSame(ref Unsafe.As<int, uint>(ref Slot(a)), ref Unsafe.As<int, uint>(ref a.A)) &&
                        Peer.IsTotal(ref Peer.Total) && !Peer.IsTotal(ref Total);
                }

                public static bool Aliases()
                {
                    var a = new Box();
                    var b = new Box();
                    return Unsafe.AreSame(ref a.A, ref a.A) && !Unsafe.AreSame(ref a.A, ref a.B) &&
                        !Unsafe.AreSame(ref a.A, ref b.A);
                }

                public static int Changing()
                {
                    var first = new Box { A = 3 };
                    var current = first;
                    ref int saved = ref current.A;
                    current = new Box { A = 10 };
                    Set(ref saved, ref current.A);
                    return first.A * 100 + current.A;
                }

                public static int Iterations()
                {
                    int total = 0;
                    for (int i = 0; i < 4; ++i)
                    {
                        var target = new Box { A = i };
                        Set(ref target.A, ref target.A);
                        total += target.A;
                    }
                    return total;
                }

                private static int Later;
                private static int Ignore(ref int x, int y) => y;
                private static int ReadOnce(Box box) => Ignore(ref box.A, ++Later);
                public static int Missing()
                {
                    try { ReadOnce(null); }
                    catch (NullReferenceException) { return Later; }
                    return -1;
                }
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        // 字段位置只需要引用自身的私有槽。普通局部变量和字段不能再分别占用完整对象布局。
        var cells = Functions(Parse(result, "bcl/RuntimeModule.js"));
        Assert.Empty(Calls(cells["CreateStorageReference"], "Define"));
        Assert.Empty(Calls(cells["ReferenceCell"], "Define"));
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import { Aliases, AcrossCalls, Changing, Iterations, Missing } from "./probe.js";
                import assert from "node:assert/strict";
                assert.equal(Changing(), 414);
                assert.equal(Iterations(), 20);
                assert.equal(Missing(), 0);
                assert.equal(Aliases(), true);
                assert.equal(AcrossCalls(), true);
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public void TranslationReportsFollowCompletedBodiesAcrossLocalFunctions()
    {
        var result = Compile("""
            [SharpJs.Web.Chunk("order.js")]
            public static class Order
            {
                public static int First(int x) => x + 1;
                public static int Second(int x)
                {
                    int Add(int y) => x + y;
                    return Add(3) - Add(7);
                }
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var js = Assert.Single(result.Files, f => f.RelativePath == "order.js").Content;
        Assert.Contains("export function Second(x) {\n  x |= 0;\n  function Add(y)", js);
        // Nested bodies finish before their owner, even when planning visited the local method first.
        Assert.Collection(result.MethodTranslations.Where(m => m.Assembly == "Example"),
            first => Assert.Contains(" First(", first.Method),
            local => Assert.Contains("<Second>g__Add", local.Method),
            second => Assert.Contains(" Second(", second.Method));
    }

    [Fact]
    public Task SuspendedShortCircuitLoopKeepsTheSharedTail()
    {
        const string code = """
            using System.Collections.Generic;
            using System.Threading.Tasks;

            [SharpJs.Web.Chunk("probe.js")]
            public static class Probe
            {
                private static int reads, checks, cleanups;
                private static bool Enabled(int item, int mode)
                {
                    checks++;
                    return (mode & item) != 0;
                }
                private static async Task<int[]?> Read(int item, int mode)
                {
                    reads++;
                    if ((mode & 8) != 0) await Task.Yield();
                    if ((mode & 16) != 0 && item == 2) throw new System.InvalidOperationException();
                    return item == 2 ? null : new[] { item };
                }
                private static async Task<int> Collect(List<int> items, int mode)
                {
                    int sum = 0;
                    try
                    {
                        foreach (int item in items)
                            if (Enabled(item, mode) && await Read(item, mode).ConfigureAwait(true) is { } data)
                                sum = sum * 10 + data[0];
                    }
                    catch (System.InvalidOperationException) { sum += 50; }
                    finally { cleanups++; }
                    return sum;
                }
                public static async Task<int> Run(int x)
                {
                    reads = checks = cleanups = 0;
                    var list = new List<int>();
                    if (x >= 0) { list.Add(1); list.Add(2); list.Add(4); }
                    int sum = await Collect(list, x);
                    return cleanups * 10000 + checks * 1000 + reads * 100 + sum;
                }
            }
            """;
        var result = Compile(code);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var resume = Assert.Single(result.MethodTranslations, method =>
            method.Method.Contains("<Collect>", StringComparison.Ordinal) && method.Method.Contains(" MoveNext("));
        Assert.True(resume.Structured, resume.FallbackReason);
        Assert.Contains("await: short-circuit loop with shared condition", resume.Decisions);
        return CompareExports(code, [-1, 0, 1, 2, 4, 5, 7, 8, 9, 10, 12, 13, 15, 23, 31], module =>
            Assert.DoesNotContain(Nodes(module), node => node is Acornima.Ast.SwitchStatement
                { Discriminant: Acornima.Ast.Identifier { Name: "$pc" } }));
    }

    [Fact]
    public void AsyncEntryAndResumptionMatchCompleteModuleGoldens()
    {
        var directory = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../corpus/async-delegates-generics"));
        var result = Compile(File.ReadAllText(Path.Combine(directory, "AsyncOrder.cs")));
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var methods = result.MethodTranslations.Where(m => m.Assembly == "Example").ToArray();
        Assert.Equal("ILSpy", Assert.Single(methods, m => m.Method.Contains(" Compute(", StringComparison.Ordinal)).Provider);
        var resume = Assert.Single(methods, m => m.Method.Contains(" MoveNext(", StringComparison.Ordinal));
        Assert.Equal("ILSpy", resume.Provider);
        Assert.Contains("TryCatch", resume.VisitedNodes);
        Assert.Contains(resume.Protocols, p => p.Kind == "await.suspend");
        Assert.True(resume.Structured, resume.FallbackReason);
        const string name = "async-order.js";
        var actual = Assert.Single(result.Files, f => f.RelativePath == name).Content;
        Assert.DoesNotContain("$pc", actual);
        Assert.All(methods, m => Assert.Equal(0, m.UnresolvedStackSlots));
        AssertScriptEqual(File.ReadAllText(Path.Combine(directory, "golden", name)), actual);
    }

    [Fact]
    public void EmitsReadableStructuresAsACompleteModuleGolden()
    {
        var directory = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../corpus/readable-structures"));
        var result = Compile(File.ReadAllText(Path.Combine(directory, "ReadableStructures.cs")));
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var methods = result.MethodTranslations.Where(m => m.Assembly == "Example").ToArray();
        Assert.NotEmpty(methods);
        Assert.All(methods, m => Assert.True(m.Structured, m.Method + " " + m.FallbackReason));
        Assert.Contains(typeof(SharpJsCompiler).Assembly.GetReferencedAssemblies(), a => a.Name == "ICSharpCode.Decompiler");
        Assert.All(methods, m =>
        {
            Assert.Equal("ILSpy", m.Provider);
            Assert.Contains("ILFunction", m.VisitedNodes);
            Assert.Contains("ILSpyStatements", m.CompletedStages);
            Assert.DoesNotContain("ReadBlocks", m.CompletedStages);
            Assert.DoesNotContain("RecoverFlow", m.CompletedStages);
        });
        Assert.All(result.Files, file => Assert.DoesNotContain("ICSharpCode.Decompiler", file.Content));
        const string path = "readable-structures.js";
        var actual = Assert.Single(result.Files, f => f.RelativePath == path).Content;
        Assert.DoesNotContain("$pc", actual, StringComparison.Ordinal);
        Assert.All(methods, m => Assert.Equal(0, m.UnresolvedStackSlots));
        var expectedPath = Path.Combine(directory, "golden", path);
        AssertScriptEqual(File.ReadAllText(expectedPath), actual);
    }

    [Fact]
    public void ProductionVisitorPreservesSwitchAndLoopTransferTargets()
    {
        var directory = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../corpus/readable-structures"));
        var result = Compile(File.ReadAllText(Path.Combine(directory, "ReadableStructures.cs")));
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var method = Assert.Single(result.MethodTranslations, m => m.Method.Contains(" SwitchInLoop(", StringComparison.Ordinal));
        Assert.Equal("ILSpy", method.Provider);
        Assert.Contains("SwitchInstruction", method.VisitedNodes);
        Assert.Contains("Branch", method.VisitedNodes);
        Assert.Contains("Leave", method.VisitedNodes);
        var js = Assert.Single(result.Files, file => file.RelativePath == "readable-structures.js").Content;
        var module = new Acornima.Parser().ParseModule(js);
        var export = Assert.Single(module.Body.OfType<Acornima.Ast.ExportNamedDeclaration>(),
            e => e.Declaration is Acornima.Ast.FunctionDeclaration { Id.Name: "SwitchInLoop" });
        var nodes = Descendants(export).ToArray();
        var loop = Assert.Single(nodes.OfType<Acornima.Ast.WhileStatement>());
        var selection = Assert.Single(Descendants(loop).OfType<Acornima.Ast.SwitchStatement>());
        Assert.Contains(Descendants(selection), n => n is Acornima.Ast.ContinueStatement { Label: null });
        Assert.Contains(Descendants(selection), n => n is Acornima.Ast.BreakStatement { Label: null });
        Assert.Empty(nodes.OfType<Acornima.Ast.LabeledStatement>());
        var counted = Assert.Single(module.Body.OfType<Acornima.Ast.ExportNamedDeclaration>(),
            e => e.Declaration is Acornima.Ast.FunctionDeclaration { Id.Name: "SwitchWithStep" });
        var forLoop = Assert.Single(Descendants(counted).OfType<Acornima.Ast.ForStatement>());
        Assert.IsType<Acornima.Ast.UpdateExpression>(forLoop.Update);
        var body = Assert.IsAssignableFrom<Acornima.Ast.BlockStatement>(forLoop.Body);
        Assert.IsType<Acornima.Ast.SwitchStatement>(body.Body[0]);
        Assert.Single(Descendants(body.Body[1]).OfType<Acornima.Ast.CallExpression>(),
            call => call.Callee is Acornima.Ast.Identifier { Name: "Record" });

        static IEnumerable<Acornima.Ast.Node> Descendants(Acornima.Ast.Node root)
        {
            foreach (var child in root.ChildNodes)
            {
                yield return child;
                foreach (var nested in Descendants(child)) yield return nested;
            }
        }
    }

    [Fact]
    public async Task OptionalDelegateFieldCapturesAValueWithoutBindingItsOwner()
    {
        var result = Compile("""
            using SharpJs.Web;
            public sealed class Holder
            {
                public System.Action<int> Callback;
            }
            [Chunk("callbacks.js")]
            public static class Callbacks
            {
                public static void Run(Holder holder, int value) => holder.Callback?.Invoke(value);
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        using var fixture = new MetadataFixture();
        var directory = Path.GetDirectoryName(fixture.WriteAssembly("Runner", _ => { }))!;
        result.WriteTo(directory);
        var script = Path.Combine(directory, "run.mjs");
        var token = TestContext.Current.CancellationToken;
        await File.WriteAllTextAsync(script, """
            import { Run } from "./callbacks.js";
            const log = [];
            const holder = { get Callback() {
              log.push("get");
              return function (value) { log.push(this === undefined, value); };
            }};
            Run(holder, 42);
            Run({ Callback: null }, 1);
            Run({ Callback: undefined }, 2);
            try { Run(null, 3); } catch { log.push("null holder"); }
            try { Run({ Callback() { throw 4; } }, 5); } catch (error) { log.push(error); }
            process.stdout.write(JSON.stringify(log));
            """, token);
        var node = await NodeHostClient.RunFileAsync(script, cancellationToken: token);
        Assert.True(node.ExitCode == 0, node.Stderr);
        Assert.Equal("""["get",true,42,"null holder",4]""", node.Stdout);
    }

    [Fact]
    public void RecoversConstructorCallAsExpression()
    {
        var source = """
            using SharpJs.Web;

            public sealed class Holder
            {
                public int Value;
                public Holder(int value) => Value = value;
            }

            [Chunk("construct.js")]
            public static class Factory
            {
                public static Holder Create(int value) => new Holder(value);
            }
            """;

        AssertScriptEqual("""
            import { RegisterType } from "./bcl/MetadataModule.js";

            class Holder {
              constructor(value) {
                RegisterType(this, ["Holder", "System.Object"], Holder.prototype, null);
                this.Value = value | 0;
              }
              Value = 0;
            }

            export function Create(value) {
              value |= 0;
              return new Holder(value);
            }

            """, CompileAndEmit(source, "construct.js"));
    }

    [Fact]
    public void KeepsMultiUseCallResultInOneTemporary()
    {
        var source = """
            using SharpJs.Web;
            using System;

            [Chunk("effects.js")]
            public static class Effects
            {
                public static int ReadTwice(Func<int> getValue)
                {
                    var value = getValue();
                    return value + value;
                }
            }
            """;

        AssertScriptEqual("""
            import { EnsureNotNull } from "./bcl/RuntimeModule.js";

            export function ReadTwice(getValue) {
              const value = EnsureNotNull(getValue)();
              return value + value | 0;
            }

            """, CompileAndEmit(source, "effects.js"));
    }

    [Fact]
    public void InlinesSingleAssignmentLocalIntoReturnExpression()
    {
        var source = """
            using SharpJs.Web;
            [Chunk("local.js")]
            public static class Local
            {
                public static int Combine(int left, int right)
                {
                    var value = left + right;
                    return value;
                }
            }
            """;
        AssertScriptEqual("""
            export function Combine(left, right) {
              left |= 0;
              right |= 0;
              return left + right | 0;
            }

            """, CompileAndEmit(source, "local.js"));
    }

    [Fact]
    public void RecoversArithmeticAndBoxingAsExpressions()
    {
        var source = """
            using SharpJs.Web;

            [Chunk("structured.js")]
            public static class Structured
            {
                public static int Combine(int left, int right) => (left + right) * 2;
                public static int BoxRoundTrip(int value) => (int)(object)value;
            }
            """;

        AssertScriptEqual("""
            import { Box, UnboxAny } from "./bcl/RuntimeModule.js";

            export function BoxRoundTrip(value) {
              value |= 0;
              return UnboxAny(Box("System.Int32", value, true), "System.Int32", true);
            }
            export function Combine(left, right) {
              left |= 0;
              right |= 0;
              return (left + right) * 2 | 0;
            }

            """, CompileAndEmit(source, "structured.js"));
    }
}
