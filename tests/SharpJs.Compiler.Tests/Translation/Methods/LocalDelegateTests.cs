using Acornima.Ast;
using SharpJs.Compiler.Tests.Infrastructure;
using Xunit;

namespace SharpJs.Compiler.Tests.Translation;

public sealed class LocalDelegateTests : TranslationTest
{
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
            Assert.Single(Calls(functions["Identity"], "CreateDelegate"));
            Assert.Single(Calls(functions["Make"], "CreateDelegate"));
        });
}
