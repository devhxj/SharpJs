using Acornima.Ast;
using SharpJs.Compiler.Tests.Infrastructure;
using Xunit;

namespace SharpJs.Compiler.Tests.Translation;

public sealed class LocalDelegateTests : TranslationTest
{
    [Fact]
    public Task CapturedInitializerRetainsIdentityUntilASecondCallbackRebindsIt() => CompareExports("""
        using System;
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            sealed class Box
            {
                internal int Value;
                internal int Add(int n) => Value += n;
            }
            public static int Shared(int x)
            {
                var box = new Box { Value = x };
                Func<int, int> add = n => box.Add(n);
                return add(1) * 10 + add(2) + box.Value;
            }
            public static int Rebound(int x)
            {
                var box = new Box { Value = x };
                Func<int, int> add = n => box.Add(n);
                Action clear = () => box = null;
                var first = add(1);
                if (x < 0) clear();
                try { return first * 10 + add(2); }
                catch (NullReferenceException) { return first - 42; }
            }
        }
        """, [int.MinValue, -1, 0, 5, int.MaxValue], module =>
        {
            var functions = Functions(module);
            Assert.Single(Nodes(functions["Shared"]).OfType<NewExpression>());
            Assert.DoesNotContain(Nodes(functions["Shared"]).OfType<VariableDeclarator>(), v => v.Init is Identifier);
            Assert.Empty(Calls(functions["Shared"], "EnsureNotNull"));
            Assert.Single(Nodes(functions["Rebound"]).OfType<NewExpression>());
            Assert.NotEmpty(Calls(functions["Rebound"], "EnsureNotNull"));
        });

    [Fact]
    public Task CapturedLocalsHaveOneInitializerAndOneBindingAcrossAllCallbacks() => CompareExports("""
        using System;
        using System.Linq;
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            private static int calls;
            static int Next(int x) { calls++; return x + 1; }
            public static int Shared(int x)
            {
                calls = 0;
                int value = Next(x);
                Func<int, int> update = n => value += n;
                Func<int, int> read = n => value * n;
                int a = update(x) + read(2);
                value++;
                return read(3) + update(a) + value + calls;
            }
            public static int Deferred(int x)
            {
                int Select = 1;
                var q = new[] { x, 2 }.Select(v => v + Select++);
                int sum = 0;
                foreach (var v in q) sum += v;
                Select += 2;
                foreach (var v in q) sum = sum * 7 + v;
                return sum + Select;
            }
            public static int FirstOnly(int x)
            {
                int order = 0;
                var q = new[] { x, 2, 3, 0 }.Where(n => n > order++)
                    .Select(v => 30 / v + order++).Where(t => t > order++);
                foreach (var value in q) return value * 10 + order;
                return order;
            }
        }
        """, [int.MinValue, -2, 0, 1, 2, 6, int.MaxValue], module =>
        {
            var methods = Functions(module);
            Assert.Empty(Nodes(module).OfType<ClassDeclaration>());
            Assert.Empty(Calls(module, "CreateDelegate"));
            Assert.Single(Calls(methods["Shared"], "Next"));
            Assert.Single(Nodes(methods["Deferred"]).OfType<ArrowFunctionExpression>());
            Assert.Equal(2, Nodes(methods["Deferred"]).OfType<ForOfStatement>().Count());
            Assert.Single(Calls(methods["FirstOnly"], "DivideInt32"));
            var first = Assert.Single(Nodes(methods["FirstOnly"]).OfType<ForOfStatement>());
            Assert.Single(Nodes(first.Body).OfType<ReturnStatement>());
            Assert.Empty(Calls(first, "Select"));
            Assert.Empty(Calls(first, "Where"));
            Assert.Empty(Nodes(first).OfType<ArrowFunctionExpression>());
        });

    [Fact]
    public Task StaticMethodGroupsDropOnlyPrivateInvocationCaches() => CompareExports("""
        using System;
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            static int Add(int x) => x + 7;
            static int Add(string x) => x.Length;
            static int Twice(int x) => x * 2;
            static int Other(int x) => -x;
            static Func<int, int> saved;
            static Func<int, int> Get() => Other;
            public static int Once(int x)
            {
                Func<int, int> f = Add;
                return f(x);
            }
            public static int TwiceUsed(int x)
            {
                Func<int, int> f = Twice;
                return f(x++) - f(x);
            }
            public static int Observe(int x)
            {
                var f = Get();
                return ReferenceEquals(f, Get()) ? f(x) : 0;
            }
            public static int Reassigned(int x)
            {
                saved = (x & 1) == 0 ? null : Get();
                var f = saved ??= new Func<int, int>(Add);
                return f(x);
            }
        }
        """, [int.MinValue, -3, 0, 5, int.MaxValue], module =>
        {
            var functions = Functions(module);
            var direct = Assert.Single(Nodes(functions["Once"]).OfType<CallExpression>());
            Assert.Contains(Assert.IsType<Identifier>(direct.Callee).Name, functions.Keys);
            Assert.Equal(2, Calls(functions["TwiceUsed"], "Twice").Count());
            Assert.Single(Nodes(module).OfType<PropertyDefinition>());
            foreach (var name in new[] { "Once", "TwiceUsed" })
            {
                Assert.Empty(Calls(functions[name], "CreateDelegate"));
                Assert.DoesNotContain(Nodes(functions[name]), n => n is AssignmentExpression
                    { Operator: Acornima.Operator.NullishCoalescingAssignment });
            }
            Assert.Single(Calls(functions["Get"], "CreateDelegate"));
            Assert.Single(Calls(functions["Reassigned"], "CreateDelegate"));
        });

    [Fact]
    public Task ImmediateCallbacksSubstituteOnlyStableArguments() => CompareExports("""
        using System;
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            static int count;
            static int Next() => ++count;
            public static int Once(int x)
            {
                Func<int, int> twice = static n => n * 2;
                return twice(x);
            }
            public static int Capture(int x)
            {
                Func<int, int> add = n => x + n;
                return add(5);
            }
            public static int Many(int x)
            {
                Func<int, int> twice = static n => n * 2;
                return twice(x) + twice(x + 2);
            }
            public static int UnusedAndRepeatedArguments(int x)
            {
                count = x;
                Func<int, int, int> f = static (a, b) => a + a;
                return f(Next(), Next()) * 13 + count;
            }
            public static int AfterArguments(int x)
            {
                Func<int, int, int> f = (a, b) => x * 5 + b * 3 - a;
                return f(x++, x++) + x;
            }
        }
        """, [int.MinValue, -3, 0, 4, int.MaxValue], module =>
        {
            var functions = Functions(module);
            Assert.Empty(module.Body.OfType<ImportDeclaration>());
            Assert.Empty(Nodes(module).OfType<ClassDeclaration>());
            foreach (var name in new[] { "Once", "Capture" })
            {
                Assert.Empty(Nodes(functions[name]).OfType<ArrowFunctionExpression>());
                Assert.Empty(Nodes(functions[name]).OfType<CallExpression>());
            }
            Assert.Single(Nodes(functions["Many"]).OfType<ArrowFunctionExpression>());
            Assert.Equal(2, Calls(functions["UnusedAndRepeatedArguments"], "Next").Count());
        });

    [Fact]
    public Task BlockCallbacksKeepTheOriginalInvocationScope() => CompareExports("""
        using System;
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            public static int Block(int x)
            {
                Func<int, int, int> evaluate = static (a, b) =>
                {
                    int n = a + b;
                    return n * n;
                };
                return evaluate(x, 3);
            }
            public static int ReadBeforeAndAfter(int x)
            {
                Func<int> read = () => x;
                Action increment = () => x++;
                int before = read();
                increment();
                return before * 10 + read();
            }
            public static int Repeat(int x)
            {
                Action step = () => x++;
                step();
                int before = x;
                step();
                return before * 10 + x;
            }
            public static int Conditional(int x)
            {
                Func<int> step = () => x++ + x;
                bool selected = (x & 1) == 0 && step() > 0;
                return selected ? x : -x;
            }
            public static int Loop(int x)
            {
                Func<int> step = () => x++ * 3 + x;
                int sum = 0;
                for (int i = 0; i < 4; i++)
                {
                    int current = step();
                    sum += current;
                }
                return sum + x;
            }
            public static int AfterWrite(int x)
            {
                Func<int> step = () => x++ * 7 + x;
                return (x += 1) * 3 + step();
            }
        }
        """, [int.MinValue, -3, -2, 0, 1, 4, int.MaxValue], module =>
        {
            var functions = Functions(module);
            Assert.Empty(module.Body.OfType<ImportDeclaration>());
            Assert.Empty(Nodes(module).OfType<ClassDeclaration>());
            foreach (var name in new[] { "Block", "ReadBeforeAndAfter" })
            {
                Assert.Empty(Nodes(functions[name]).OfType<ArrowFunctionExpression>());
                Assert.Single(Nodes(functions[name]).OfType<VariableDeclaration>());
            }
            var step = Assert.Single(Nodes(functions["Repeat"]).OfType<ArrowFunctionExpression>());
            var block = Assert.IsAssignableFrom<BlockStatement>(step.Body);
            Assert.Empty(Nodes(block).OfType<ReturnStatement>());
        });

    [Fact]
    public Task InvocationOnlyCallbacksShareWritesAndKeepSnapshotsLocal() => CompareExports("""
        using System;
        using System.Threading.Tasks;
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            public static int Shared(int x)
            {
                Func<int, int> add = n => x += n;
                Func<int, int> read = n => x * n;
                int a = read(3) + add(x++);
                x ^= a;
                return add(read(4)) + read(2) + x;
            }
            public static int Snapshot(int value)
            {
                Func<int, int> step = n => value++ * 10 + (value += n);
                return step(1) + step(value++) * 100 + value;
            }
            public static async Task<int> PreIncrement(int x)
            {
                Func<Task<int>> next = async () =>
                {
                    await Task.Yield();
                    return ++x;
                };
                return await next() + await next();
            }
            public static async Task<int> AcrossAwait(int x)
            {
                int Next(int value) => x++ + value;
                Func<int, int> step = Next;
                int first = step(2);
                await Task.Yield();
                x += 3;
                return first + step(x) + x;
            }
        }
        """, [int.MinValue, -3, 0, 4, int.MaxValue], module =>
        {
            Assert.Empty(module.Body.OfType<ImportDeclaration>());
            Assert.Empty(Nodes(module).OfType<NewExpression>());
            var functions = Functions(module);
            Assert.Equal(2, Nodes(functions["Shared"]).OfType<ArrowFunctionExpression>().Count());
            foreach (var name in new[] { "Snapshot", "PreIncrement", "AcrossAwait" })
            {
                var arrow = Assert.Single(Nodes(functions[name]).OfType<ArrowFunctionExpression>());
                Assert.Contains(Assert.IsAssignableFrom<BlockStatement>(arrow.Body).Body, s => s is VariableDeclaration);
            }
        });

    [Fact]
    public Task EscapingSiblingsAndThrowingCallbacksKeepTheirState() => CompareExports("""
        using System;
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            static Func<int, int> saved;
            public static int Escape(int x)
            {
                Func<int, int> step = n => x += n;
                saved = n => x *= n;
                int before = step(1);
                return before + saved(3) + step(2) + x;
            }
            public static int Throws(int x)
            {
                Func<int, int> divide = n => x++ / n;
                int before = divide(2);
                try { return divide(0); }
                catch (DivideByZeroException) { return before + x; }
            }
        }
        """, [int.MinValue, -1, 0, 13, int.MaxValue], module =>
        {
            var functions = Functions(module);
            Assert.Single(Calls(functions["Escape"], "BindDelegate"));
            Assert.Single(Nodes(functions["Escape"]).OfType<NewExpression>());
            var throwing = functions["Throws"];
            Assert.Empty(Nodes(throwing).OfType<NewExpression>());
            var callback = Assert.Single(Nodes(throwing).OfType<ArrowFunctionExpression>());
            Assert.Single(Calls(callback, "DivideInt32"));
            Assert.Equal(2, Calls(throwing, "divide").Count());
        });

    [Fact]
    public Task DirectInvocationsPreserveCaptureEvaluationAndMutableState() => CompareExports("""
        using System;
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            private sealed class Counter(int value)
            {
                public int Next(int n) => value += n;
            }
            private static int Square(int n) => n * n;
            public static int Static(int x)
            {
                var call = new Func<int, int>(Square);
                return call(x) - call(x + 1);
            }
            public static int Instance(int x)
            {
                Func<int, int> call = new Counter(x++).Next;
                return call(x) + call(3);
            }
            public static int Captured(int x)
            {
                Func<int, int> call = y => x += y;
                int a = call(x++);
                return a * 7 + call(x + 1) - x;
            }
            public static int PerIteration(int x)
            {
                int sum = 0;
                for (int i = 0; i < 4; i++)
                {
                    Func<int, int> read = new Counter(i + x).Next;
                    sum += read(i) - read(x);
                }
                return sum;
            }
        }
        """, [int.MinValue, -3, 0, 4, int.MaxValue], module =>
        {
            Assert.Empty(Calls(module, "CreateDelegate"));
            Assert.DoesNotContain(module.Body.OfType<ImportDeclaration>(), d => d.Source.Value.EndsWith("/DelegateModule.js", StringComparison.Ordinal));
            var functions = Functions(module);
            Assert.Equal(2, Calls(functions["Static"], "Square").Count());
            Assert.Single(Nodes(functions["Instance"]).OfType<NewExpression>());
            Assert.Equal(2, MemberCalls(functions["Instance"], "Next").Count());
        });

    [Fact]
    public Task ObservableIdentityDispatchAndBoundaryConversionsKeepTheirAdapters() => CompareExports("""
        using System;
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            private class Base { public virtual int Read(int x) => x + 1; }
            private sealed class Child : Base { public override int Read(int x) => x + 2; }
            private static Func<int, int> Make(int x) => n => x += n;
            private static char Next(char c) => (char)(c + 1);
            public static int Virtual(int x)
            {
                Base b = (x & 1) == 0 ? new Base() : new Child();
                Func<int, int> f = b.Read;
                return f(x);
            }
            public static int Boundary(int x)
            {
                var f = new Func<char, char>(Next);
                return f((char)x);
            }
            public static int Identity(int x)
            {
                Func<int, int> f = y => x += y;
                Func<int, int> g = Make(x);
                var combined = f + g;
                return f == g ? -1 : combined(x) + x;
            }
        }
        """, [-1, 0, 1, 65, 65535], module =>
        {
            var functions = Functions(module);
            Assert.Single(Calls(functions["Virtual"], "CreateDelegate"));
            Assert.Single(Calls(functions["Boundary"], "CreateDelegate"));
            Assert.Single(Calls(functions["Identity"], "BindDelegate"));
            Assert.Single(Calls(functions["Make"], "BindDelegate"));
        });

    [Fact]
    public Task FixedSlotsBindOnceAndRetainTheirDelegateIdentity() => CompareExports("""
        using System;
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            private sealed class Counter(int value)
            {
                public int Next(int n) => value += n;
            }
            public static int SameTarget(int x)
            {
                var counter = new Counter(x);
                Func<int, int> first = counter.Next, second = counter.Next;
                if (first != second || ReferenceEquals(first, second)) return -1;
                return first(x) + second(3);
            }
            public static int DifferentTargets(int x)
            {
                Func<int, int> first = new Counter(x++).Next, second = new Counter(x++).Next;
                if (first == second) return -1;
                return first(x) * 10 + second(x);
            }
            public static int MutableCapture(int x)
            {
                int Add(int n) => x += n;
                return Add(1) * 10 + Add(2);
            }
        }
        """, [int.MinValue, -7, 0, 4, int.MaxValue], module =>
        {
            var functions = Functions(module);
            foreach (var name in new[] { "SameTarget", "DifferentTargets" })
            {
                var method = functions[name];
                Assert.Equal(2, Calls(method, "BindDelegate").Count());
                Assert.Empty(Nodes(method).OfType<ArrowFunctionExpression>());
                Assert.Equal(name == "SameTarget" ? 1 : 2, Nodes(method).OfType<NewExpression>().Count());
            }
            // 新的绑定依赖会让模块重新规划。缓存调用和重新生成的声明都必须省略捕获帧。
            var capture = functions["MutableCapture"];
            var add = Assert.Single(capture.Body.ChildNodes.OfType<FunctionDeclaration>());
            Assert.Single(add.Params);
            Assert.Equal(2, Calls(capture, add.Id!.Name).Count());
            Assert.All(Calls(capture, add.Id.Name), call => Assert.Single(call.Arguments));
        });
}
