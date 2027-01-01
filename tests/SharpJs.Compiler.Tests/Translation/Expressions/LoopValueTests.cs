using Acornima;
using Acornima.Ast;
using SharpJs.Compiler.Tests.Infrastructure;
using Xunit;

namespace SharpJs.Compiler.Tests.Translation;

/// <summary>循环中的数值表示和控制转移。结构检查与 CoreCLR 对照共用输入，避免只验证打印结果。</summary>
public sealed class LoopValueTests : TranslationTest
{
    [Fact]
    public Task TypedItemsKeepTheirReadSemanticsAndCleanup() => CompareExports("""
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            public static int Each(int x)
            {
                int sum = 0;
                foreach (int item in new[] { 0, x, 1, x + 1, 2 })
                {
                    try
                    {
                        if (item == 1) break;
                        sum = sum * 7 + item + 1;
                    }
                    finally { sum += 13; }
                }
                return sum;
            }
            public static int Narrow(int x)
            {
                int sum = 0;
                foreach (var item in new byte[] { 0, (byte)x, 1, (byte)(x + 1), 2 })
                {
                    if (item <= 1) continue;
                    sum += item + 100;
                }
                return sum;
            }
            public static int Signed(int x)
            {
                int sum = 0;
                foreach (uint item in new[] { (uint)x, uint.MaxValue, 1u })
                {
                    try
                    {
                        if ((int)item < 0) sum++;
                        else sum += 100;
                    }
                    finally { sum += 13; }
                }
                return sum;
            }
            public static int Switch(int x)
            {
                int sum = 0;
                for (int i = 0; i < 5; i++)
                {
                    try
                    {
                        switch ((i ^ x) & 3)
                        {
                            case 0: continue;
                            case 1: sum += 30; break;
                            case 2: sum += 20; break;
                            default: sum += 10; break;
                        }
                    }
                    finally { sum++; }
                    sum += 100;
                }
                return sum;
            }
        }
        """, [int.MinValue, -2, -1, 0, 1, 2, 255, 256, int.MaxValue], module =>
        {
            var functions = Functions(module);
            foreach (string name in new[] { "Each", "Narrow" })
            {
                var loop = Assert.Single(Nodes(functions[name]).OfType<ForOfStatement>());
                Assert.DoesNotContain(Nodes(loop), node => node is BinaryExpression
                    { Left: BinaryExpression { Operator: Operator.BitwiseOr }, Right: NumericLiteral { Value: 1 } });
                Assert.DoesNotContain(Nodes(loop), node => node is ContinueStatement);
            }
            foreach (string name in new[] { "Each", "Signed" })
                Assert.IsType<ArrayExpression>(Assert.Single(Nodes(functions[name]).OfType<ForOfStatement>()).Right);
            var narrow = Assert.Single(Nodes(functions["Narrow"]).OfType<ForOfStatement>());
            Assert.IsType<CallExpression>(narrow.Right);
            Assert.Contains(Nodes(narrow.Right), node => node is Identifier { Name: "Uint8Array" });
            Assert.Contains(Nodes(functions["Switch"]), node => node is ContinueStatement);
            Assert.DoesNotContain(Nodes(functions["Switch"]), node => node is LabeledStatement);
        });

    [Fact]
    public Task IterationKeepsObservableStorageAndEagerEvaluation() => CompareExports("""
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            static int trace;
            static int Mark(int digit) { trace = trace * 10 + digit; return digit; }
            public static int Eager(int x)
            {
                trace = 0;
                int total = 0;
                foreach (int item in new[] { Mark(1), Mark(2), Mark(3) })
                {
                    total += item;
                    if (item >= x) break;
                }
                return trace * 100 + total;
            }
            public static int Empty(int x)
            {
                trace = 0;
                int total = 0;
                foreach (int item in new int[Mark(3) - 3]) total += item;
                return total + trace;
            }
            public static int Reuse(int x)
            {
                int total = 0;
                uint[] values = { (uint)x, uint.MaxValue, 1u };
                foreach (uint item in values)
                {
                    try
                    {
                        if ((int)item < 0) total++;
                        else total += 100;
                    }
                    finally { total += 13; }
                }
                return total + (int)values[0];
            }
            public static int Overwrite(int x)
            {
                int total = 0;
                int[] values = { 0, x, 2 };
                foreach (int item in values)
                {
                    total = total * 10 + item;
                    values[1] = x + 1;
                }
                return total;
            }
            public static int Truncate(int x)
            {
                int total = 0;
                foreach (int item in new[] { x + 1, (x == 0 ? 1 : 0), x - 1 })
                    total = total * 10 + (item < 0 ? 1 : 2);
                return total;
            }
        }
        """, [int.MinValue, -1, 0, 1, 2, 3, 4, int.MaxValue], module =>
        {
            var functions = Functions(module);
            var eager = Assert.Single(Nodes(functions["Eager"]).OfType<ForOfStatement>());
            Assert.Equal(3, Calls(Assert.IsType<ArrayExpression>(eager.Right), "Mark").Count());
            Assert.Single(Calls(functions["Empty"], "Mark"));
            var reused = Assert.Single(Nodes(functions["Reuse"]).OfType<ForOfStatement>());
            Assert.IsType<Identifier>(reused.Right);
            Assert.Contains(Nodes(reused), node => node is BinaryExpression
                { Operator: Operator.BitwiseOr, Right: NumericLiteral { Value: 0 } });
            Assert.Contains(Nodes(functions["Overwrite"]), n => n is Identifier { Name: "Int32Array" });
        });

    [Fact]
    public Task PostTestRequiresANonWrappingFirstStepAndTheNewValue() => CompareExports("""
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            public static int Totals(int x)
            {
                int sum = 0, i = 0;
                do
                {
                    try
                    {
                        if ((i & 1) != 0) continue;
                        sum = sum * 7 + i + 1;
                    }
                    finally { sum += 13; }
                } while (++i < x);
                return sum;
            }
            public static int Down(int x)
            {
                int sum = 0, i = 5;
                do { sum += i; } while (--i > x);
                return sum - i;
            }
            public static int Wrap(int x)
            {
                int i = int.MaxValue;
                do { x++; } while (++i < int.MinValue + 1);
                return i + x;
            }
            public static int Post(int x)
            {
                int sum = 0, i = 0;
                do { sum += i; } while (i++ < x);
                return sum + i;
            }
            public static int Bounded(int x)
            {
                int i = 0, sum = 0;
                do { sum += i; } while (i++ < (x & 7));
                return sum + i;
            }
            public static int LastUp(int x)
            {
                int i = int.MaxValue - 1;
                do { x++; } while (i++ < int.MaxValue);
                return i < 0 ? x : -x;
            }
            public static int LastDown(int x)
            {
                int i = int.MinValue + 1;
                do { x++; } while (i-- > int.MinValue);
                return i > 0 ? x : -x;
            }
            public static int Parameter(int x)
            {
                int sum = 0;
                do { sum += x; } while (--x > 0);
                return sum + x;
            }
            public static int Cleanup(int x)
            {
                int sum = 0, i = 0;
                do
                {
                    try { if (i == 1) break; sum += i; }
                    finally { sum += 13; }
                } while (++i < x);
                return sum + i;
            }
            public static int Two(int x)
            {
                int sum = 0, i = 0;
                do { sum += i; } while ((i += 2) < x);
                return sum + i;
            }
        }
        """, [-4, -1, 0, 1, 2, 3, 6, 8], module =>
        {
            var functions = Functions(module);
            foreach (var (name, op) in new[] { ("Totals", Operator.Increment), ("Down", Operator.Decrement),
                ("Cleanup", Operator.Increment), ("Bounded", Operator.Increment) })
            {
                var loop = Assert.Single(Nodes(functions[name]).OfType<DoWhileStatement>());
                var step = Assert.IsType<UpdateExpression>(Assert.IsAssignableFrom<BinaryExpression>(loop.Test).Left);
                Assert.Equal(op, step.Operator);
                Assert.Equal(name != "Bounded", step.Prefix);
                Assert.Equal(2, Nodes(functions[name]).OfType<VariableDeclarator>().Count());
            }
            Assert.Single(Nodes(functions["Parameter"]).OfType<VariableDeclarator>());
            foreach (string name in new[] { "Wrap", "Post", "Two", "LastUp", "LastDown", "Parameter" })
                Assert.DoesNotContain(Nodes(Assert.Single(Nodes(functions[name]).OfType<DoWhileStatement>()).Test),
                    n => n is UpdateExpression);
        });
}
