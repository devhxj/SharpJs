using Acornima.Ast;
using SharpJs.Compiler.Tests.Infrastructure;
using Xunit;

namespace SharpJs.Compiler.Tests.Translation;

public sealed class LocalFunctionTests : TranslationTest
{
    [Fact]
    public Task ConditionalCapturesUseOneBindingAndPreserveSnapshots() => CompareExports("""
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            sealed class Cell { public int? Value { get; set; } }
            static int trace;
            static int Record(int x) { trace = trace * 10 + (x & 7); return x; }
            public static int Lifted(int x)
            {
                int? m = x < 0 ? null : x;
                int? n = x == 0 ? null : 2;
                int? Sum() => m + n;
                return (Sum() ?? 17) * 11 + (Sum() ?? 7);
            }
            public static int Snapshot(int x)
            {
                trace = 0;
                var cell = new Cell { Value = x < 0 ? null : Record(x) };
                int? n = x == 0 ? null : Record(3);
                int? Next() => cell.Value + (cell.Value = n);
                int Read(int n) => (Next() ?? n) + n;
                return Read(17) * 11 + Read(7) + trace;
            }
            static void Replace(ref int? value) => value = (value ?? 1) + 3;
            public static int Address(int x)
            {
                int? n = x < 0 ? null : x;
                int Read() => n ?? 7;
                int before = Read();
                Replace(ref n);
                return before * 11 + Read();
            }
            public static int Reassigned(int x)
            {
                int? n = x < 0 ? null : x;
                int? Next() => n++;
                int Read() => n ?? 7;
                return (Next() ?? 17) * 11 + Read();
            }
            public static int Throwing(int x)
            {
                trace = 0;
                try
                {
                    int? n = x < 0 ? null : Record(3) / x;
                    int? m = Record(4);
                    int? Sum() => m + n;
                    return (Sum() ?? 1) + trace;
                }
                catch (System.DivideByZeroException) { return trace; }
            }
        }
        """, [int.MinValue, -1, 0, 1, 3, int.MaxValue], module =>
        {
            var methods = Functions(module);
            var sum = Assert.Single(methods["Lifted"].Body.ChildNodes.OfType<FunctionDeclaration>());
            Assert.Empty(sum.Params);
            Assert.IsType<ReturnStatement>(Assert.Single(sum.Body.Body));
            Assert.Empty(Calls(methods["Lifted"], "CreateReference"));
            Assert.Empty(Calls(methods["Snapshot"], "CreateReference"));
            Assert.Single(MemberCalls(methods["Snapshot"], "get_Value"));
            Assert.Equal(2, Calls(methods["Snapshot"], "Record").Count());
            Assert.NotEmpty(Calls(methods["Address"], "CreateReference"));
            AssertMutableCapture(methods["Reassigned"]);
        });

    private static void AssertMutableCapture(FunctionDeclaration method)
    {
        Assert.Empty(Calls(method, "CreateReference"));
        var writes = Nodes(method).OfType<AssignmentExpression>().Select(a => a.Left).OfType<Identifier>();
        Assert.Contains(method.Body.ChildNodes.OfType<VariableDeclaration>(), declaration =>
            declaration.Kind == VariableDeclarationKind.Let && declaration.Declarations.Any(d =>
                d.Id is Identifier target && d.Init != null && writes.Any(write => write.Name == target.Name)));
    }

    [Fact]
    public Task WritesShareOneBindingAndInvalidateInitializerFacts() => CompareExports("""
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            sealed class Cell { public int Value; }
            public static int Siblings(int seed)
            {
                var current = new Cell { Value = seed };
                int Read() => current.Value;
                void Replace() => current = null;
                int before = Read();
                Replace();
                try { return Read(); }
                catch (System.NullReferenceException) { return before + 17; }
            }
            public static int Recursive(int seed)
            {
                int x = seed + 1;
                int y = x + 3;
                int Step(int count) => count == 0 ? y++ : x++ + Step(count - 1) + x;
                return Step(2) * 13 + x + y;
            }
            public static int Storage(int seed)
            {
                bool add = seed > 0;
                float value = 16777216f;
                void Advance()
                {
                    value += add ? 1f : -1f;
                    add = !add;
                }
                int Read() => (int)value + (add ? 17 : 3);
                Advance();
                int first = Read();
                Advance();
                return first * 7 + Read();
            }
        }
        """, [int.MinValue, -5, 0, 4, int.MaxValue], module =>
        {
            var methods = Functions(module);
            foreach (var method in new[] { "Siblings", "Recursive", "Storage" })
                AssertMutableCapture(methods[method]);
            Assert.NotEmpty(Calls(methods["Siblings"], "EnsureNotNull"));
        });

    [Fact]
    public Task CapturedArrayElementsObserveCallsInInitializerOrder() => CompareExports("""
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            public static int Dense(int x)
            {
                int Add(int n) => x += n;
                int[] items = [x & 3, 1, 2];
                int result = 0;
                foreach (int item in items) result = result * 7 + Add(item);
                return result;
            }
            public static int Update(int x)
            {
                int Next() => x++;
                int[] items = [x, Next(), x];
                int result = 0;
                foreach (int item in items) result = result * 7 + item;
                return result;
            }
        }
        """, [int.MinValue, -5, 0, 1, 3, int.MaxValue], module =>
        {
            var methods = Functions(module);
            Assert.Single(MemberCalls(methods["Dense"], "of"));
            Assert.Single(Calls(methods["Update"], "Next"));
            Assert.Empty(Calls(module, "CreateReference"));
        });

    [Fact]
    public Task CapturedInitializersPreserveEscapeNullAndOperandEffects() => CompareExports("""
        using System.Threading.Tasks;
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            sealed class Local { public int Value; public int Read() => Value; }
            sealed class Published { public int Value; }
            sealed class Shared { public int Value; }
            static object saved;
            static int ReadSaved() => saved is Shared s ? s.Value : 456;
            static Local Create(int n) => n < 0 ? null : new Local { Value = n };
            public static async Task<int> Escape(int x)
            {
                var item = new Published { Value = x };
                void Save() => saved = item;
                await Task.Yield();
                Save();
                return saved is Published p ? p.Value : 123;
            }
            public static async Task<int> Publish(int x)
            {
                var item = new Shared { Value = x };
                void Save() => saved = item;
                await Task.Yield();
                Save();
                return ReadSaved();
            }
            public static async Task<int> Initializer(int x)
            {
                var item = new Local { Value = x };
                int Call(int n) => item.Read() * 13 + n;
                await Task.Yield();
                item.Value++;
                return Call(7);
            }
            public static async Task<int> MaybeNull(int x)
            {
                var item = Create(x);
                int Read() => item.Read();
                await Task.Yield();
                try { return Read(); }
                catch (System.NullReferenceException) { return -9; }
            }
            public static int Unselected(int x)
            {
                int Add(int y)
                {
                    int Next() => (x++, x += y).Item1;
                    return Next() * 11 + x;
                }
                return Add(3) + Add(9);
            }
        }
        """, [int.MinValue, -1, 0, 7, int.MaxValue], module =>
        {
            var methods = Functions(module);
            Assert.True(methods["Escape"].Async);
            Assert.Single(Calls(methods["Escape"], "IsInstance"));
            Assert.Single(methods["Escape"].Body.ChildNodes.OfType<FunctionDeclaration>());
            Assert.True(methods["Publish"].Async);
            Assert.Empty(Calls(methods["Publish"], "CreateReference"));
            Assert.Single(methods["Publish"].Body.ChildNodes.OfType<FunctionDeclaration>());
            Assert.Empty(Calls(methods["Initializer"], "CreateReference"));
            Assert.Empty(Calls(methods["Initializer"], "EnsureNotNull"));
            Assert.Single(Nodes(methods["Initializer"]).OfType<NewExpression>());
            Assert.NotEmpty(Calls(methods["MaybeNull"], "EnsureNotNull"));
            Assert.NotEmpty(Calls(module, "RegisterType"));
        });

    [Fact]
    public Task CapturedReferencesKeepIdentityAndDoNotShadowParameters() => CompareExports("""
        using System.Threading.Tasks;
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            sealed class Counter { public int Value; }
            struct Number { public int Value; }
            static int count;
            static Counter Make(int start) { count++; return new Counter { Value = start }; }
            public static async Task<int> Identity(int seed)
            {
                count = 0;
                var current = Make(seed);
                var alias = current;
                int Bump(int delta) => current.Value += delta;
                int before = Bump(3);
                await Task.Yield();
                alias.Value += 7;
                return Bump(-2) + before * 11 + count;
            }
            public static async Task<int> LocalName(int seed)
            {
                var current = Make(seed);
                int Next() => ++current.Value;
                int Use(int current) => current * 17 + Next();
                await Task.Yield();
                return Use(7) + Next();
            }
            public static async Task<int> Replace(int seed)
            {
                var current = Make(seed);
                int Read() => current.Value;
                int before = Read();
                await Task.Yield();
                current = Make(seed + 9);
                return Read() + before * 13;
            }
            public static async Task<int> Struct(int seed)
            {
                var current = new Number { Value = seed };
                int Bump() => ++current.Value;
                var original = current;
                await Task.Yield();
                return Bump() - original.Value;
            }
        }
        """, [int.MinValue, -7, 0, 3, int.MaxValue], module =>
        {
            var methods = Functions(module);
            foreach (var name in new[] { "Identity", "LocalName" })
            {
                Assert.Single(Calls(methods[name], "Make"));
                Assert.Empty(Calls(methods[name], "CreateReference"));
            }
            Assert.Equal(2, Calls(methods["Replace"], "Make").Count());
            AssertMutableCapture(methods["Replace"]);
            Assert.NotEmpty(Calls(methods["Struct"], "CreateReference"));
        });

    [Fact]
    public Task NativeAsyncCapturesKeepLexicalScopeAndExplicitMachinesKeepTheirCallers() => CompareExports("""
        using System.Threading.Tasks;
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            static void Bump(ref int v) => v += 7;
            public static async Task<int> Recursive(int value)
            {
                int Step(int n) => n == 0 ? value : value++ + Step(n - 1);
                int before = Step(2);
                await Task.Yield();
                return before * 11 + Step(3) + value;
            }
            public static async Task<int> Address(int value)
            {
                int Read() => value;
                int old = Read();
                await Task.Yield();
                Bump(ref value);
                return old * 13 + Read();
            }
            public static async Task<int> Shadow(int value)
            {
                int Next() => value++;
                int Forward(int value) => Next() + value;
                await Task.Yield();
                return Forward(3) * 7 + value;
            }
            static System.Func<int> saved;
            public static async Task<int> Escaped(int value)
            {
                int Next() => ++value;
                saved = Next;
                await Task.Yield();
                return saved() * 11 + Next();
            }
            public static async Task<int> Called(int value)
            {
                int Next() => value++;
                int old = Next();
                await Task.Yield();
                return Next() - 11 * old;
            }
            public static async Task<int> Relay(int value) => 3 * await Called(value + 2);
        }
        """, [int.MinValue, -7, 0, 3, int.MaxValue], module =>
        {
            var methods = Functions(module);
            var recursive = methods["Recursive"];
            Assert.True(recursive.Async);
            Assert.Empty(Calls(recursive, "CreateReference"));
            var step = Assert.Single(recursive.Body.ChildNodes.OfType<FunctionDeclaration>());
            Assert.Single(step.Params);
            Assert.Equal(3, Calls(recursive, "Step").Count());
            Assert.NotEmpty(Calls(methods["Address"], "CreateReference"));
            Assert.NotEmpty(Calls(methods["Shadow"], "CreateReference"));
            Assert.Empty(methods["Called"].Body.ChildNodes.OfType<FunctionDeclaration>());
            Assert.False(methods["Called"].Async);
            Assert.Single(Calls(methods["Relay"], "Called"));
        });

    [Fact]
    public Task DescendantsCaptureTheCorrectInvocationAcrossSuspension() => CompareExports("""
        using System.Threading.Tasks;
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            public static async Task<int> Deep(int seed)
            {
                int Outer(int left, int right)
                {
                    int Inner(int n) => n == 0 ? seed++ + left : right++ + Inner(n - 1);
                    return Inner(2) * 7 - Inner(1) + right;
                }
                int before = Outer(1, 3);
                await Task.Yield();
                return before * 5 + Outer(2, 4) + seed;
            }
            public static int Nested(int seed)
            {
                int First(int x)
                {
                    int Second(int y)
                    {
                        int Sum() => x + y + seed++;
                        return Sum() + Sum();
                    }
                    return Second(1) * 3 + Second(4);
                }
                return First(2) * 11 + First(3) + seed;
            }
        }
        """, [int.MinValue, -7, 0, 3, int.MaxValue], module =>
        {
            var methods = Functions(module);
            Assert.Empty(Calls(module, "CreateReference"));
            Assert.Empty(Calls(module, "Clone"));
            var outer = Assert.Single(methods["Deep"].Body.ChildNodes.OfType<FunctionDeclaration>());
            Assert.Equal(2, outer.Params.Count);
            var inner = Assert.Single(outer.Body.ChildNodes.OfType<FunctionDeclaration>());
            Assert.Single(inner.Params);
            var first = Assert.Single(methods["Nested"].Body.ChildNodes.OfType<FunctionDeclaration>());
            var second = Assert.Single(first.Body.ChildNodes.OfType<FunctionDeclaration>());
            var sum = Assert.Single(second.Body.ChildNodes.OfType<FunctionDeclaration>());
            Assert.Empty(sum.Params);
        });

    [Fact]
    public Task CapturesPreserveUpdatesAndSiblingCalls() => CompareExports("""
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            public static int WriteThrough(int value)
            {
                int Read() => value;
                void Add(int delta) => value += delta;
                int before = Read();
                Add(3);
                return before * 10 + Read();
            }
            public static int OwnerWrite(int value)
            {
                int Read() => value;
                int before = Read();
                value += 4;
                return before * 10 + Read();
            }
            public static int Siblings(int value)
            {
                static int Double(int n) => n * 2;
                int Offset(int n) => Double(n) + value;
                int Forward(int n) => Offset(n + 1);
                return Forward(3) + Offset(5);
            }
            public static int Scoped(int value)
            {
                if (value < 0)
                {
                    int delta = -value;
                    int Add(int n) => n + delta;
                    return Add(value + 3);
                }
                else
                {
                    int delta = value + 2;
                    int Add(int n) => n * delta;
                    return Add(value + 1);
                }
            }
        }
        """, [int.MinValue, -3, -1, 0, 4, int.MaxValue], module =>
    {
        var functions = Functions(module);
        foreach (var name in new[] { "WriteThrough", "OwnerWrite" })
        {
            var entry = functions[name];
            Assert.Empty(Calls(entry, "CreateReference"));
            Assert.Empty(Calls(entry, "Clone"));
            Assert.Equal(2, Calls(entry, "Read").Count());
            Assert.All(Calls(entry, "Read"), call => Assert.Empty(call.Arguments));
            Assert.Contains(Nodes(entry), n => n is AssignmentExpression { Left: Identifier { Name: "value" } });
        }
        var siblings = functions["Siblings"];
        var local = siblings.Body.ChildNodes.OfType<FunctionDeclaration>().ToDictionary(d => d.Id!.Name);
        Assert.Equal(3, local.Count);
        Assert.All(local.Values, declaration => Assert.Single(declaration.Params));
        Assert.Single(Calls(local["Forward"], "Offset"));
        Assert.Single(Calls(local["Offset"], "Double"));
        Assert.Empty(Calls(siblings, "CreateReference"));
        Assert.NotEmpty(Calls(functions["Scoped"], "CreateReference"));
    });

    [Fact]
    public Task MutableCapturesKeepSnapshotsRecursionAndExceptionalWrites() => CompareExports("""
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            static int Pair(int a, int b) => 31 * a + b;
            public static int Order(int value)
            {
                int Next() => value++;
                int Read() => value;
                int a = Pair(value, Next());
                int b = Pair(Next(), value);
                return a * 101 + b * 7 + Read();
            }
            public static int Recursive(int value)
            {
                int Next() => value++;
                int Step(int n) => n == 0 ? Next() : Pair(Next(), Step(n - 1)) + value;
                return Step(3) - value;
            }
            public static int Failure(int value)
            {
                int Next(int d) { value += 7; return value / d; }
                try { return Next(value & 1); }
                catch (System.DivideByZeroException) { return value - 1; }
            }
            static int Alternate(bool flag)
            {
                bool Flip() => flag = !flag;
                return (Flip() ? 100 : 1) + (Flip() ? 10 : 3) + (flag ? 5 : 0);
            }
            public static int Boolean(int value) => Alternate(value > 0);
        }
        """, [int.MinValue, -2, -1, 0, 1, 2, int.MaxValue - 1, int.MaxValue], module =>
        {
            Assert.Empty(Calls(module, "CreateReference"));
            Assert.Empty(Calls(module, "Clone"));
            var methods = Functions(module);
            Assert.All(Calls(methods["Order"], "Next"), call => Assert.Empty(call.Arguments));
            Assert.Equal(2, Calls(methods["Recursive"], "Step").Count());
            Assert.All(Calls(methods["Recursive"], "Step"), call => Assert.Single(call.Arguments));
            Assert.Single(Calls(methods["Failure"], "Next"));
            Assert.Equal(2, Calls(methods["Alternate"], "Flip").Count());
        });

    [Fact]
    public Task AddressEscapeOrShadowingRetainsTheWholeCaptureGroup() => CompareExports("""
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            static void Bump(ref int v) => v += 7;
            public static int Address(int value)
            {
                int Next() => value++;
                int Read() => value;
                int old = Next();
                Bump(ref value);
                return old * 13 + Read();
            }
            public static int Shadow(int value)
            {
                int Next() => value++;
                int Forward(int value) => Next() + value;
                return Forward(3) * 7 + value;
            }
            public static int Separate(int value)
            {
                int copy = value + 2;
                int Next() { copy += 7; return value++ + copy; }
                return Next() * 3 + Next() + value;
            }
        }
        """, [int.MinValue, -1, 0, 1, int.MaxValue], module =>
        {
            var methods = Functions(module);
            foreach (var name in new[] { "Address", "Shadow" })
                Assert.NotEmpty(Calls(methods[name], "CreateReference"));
            AssertMutableCapture(methods["Separate"]);
        });

    [Fact]
    public Task CapturedScalarsRetainTheirRepresentationAcrossRecursion() => CompareExports("""
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            private static long Integral(long value)
            {
                long Add(int depth) => depth == 0 ? value : Add(depth - 1) + 3L;
                return Add(2);
            }
            private static double Floating(double wide, float narrow)
            {
                double Subtract() => -wide + narrow;
                return Subtract();
            }
            private static int Conditional(bool flag, string label)
            {
                int Choose() => flag ? (label == null ? -1 : 2) : 3;
                return Choose();
            }
            public static int Run(int value) =>
                (int)Integral(value) + (int)Floating(value * 2.5, value * 0.5f) +
                Conditional(value < 1, value == 0 ? null : "nonempty");
        }
        """, [-4, 0, 2, 5], module =>
    {
        var functions = Functions(module);
        var add = Assert.Single(functions["Integral"].Body.ChildNodes.OfType<FunctionDeclaration>());
        Assert.Single(add.Params);
        Assert.Single(Calls(add, "Add"));
        var subtract = Assert.Single(functions["Floating"].Body.ChildNodes.OfType<FunctionDeclaration>());
        Assert.Empty(subtract.Params);
        Assert.Empty(Calls(functions["Floating"], "CreateReference"));
        Assert.NotEmpty(Nodes(functions["Conditional"]).OfType<ConditionalExpression>());
    });
}
