using Acornima;
using Acornima.Ast;
using SharpJs.Compiler.Tests.Infrastructure;
using Xunit;

namespace SharpJs.Compiler.Tests.Translation;

/// <summary>对照同一 Release 映像的 CoreCLR 结果，并从入口 AST 检查实际消掉的写入。</summary>
public sealed class ScalarEvaluationTests : TranslationTest
{
    private static readonly int[] Edges = [int.MinValue, -33, -1, 0, 1, 31, 32, int.MaxValue - 1, int.MaxValue];

    [Fact]
    public Task ConversionChainsKeepOnlyObservableTruncationRoundingAndChecks() => CompareExports("""
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            public static int Low(int x) => unchecked((byte)(short)x);
            public static int Signed(int x) => unchecked((short)(ushort)x);
            public static int PreserveSign(int x) => unchecked((ushort)(sbyte)x);
            public static int Exact(int x) => (int)(double)x;
            public static int Mask(int x) => (int)(float)(x & 0xFFFFFF);
            public static int Rounded(int x) => (int)(float)(x & 0x1FFFFFF);
            public static int Full(int x) => unchecked((int)(float)x);
            public static int Unsigned(int x) => unchecked((int)(double)(uint)x);
            public static int ExactChecked(int x) => checked((short)(float)unchecked((byte)x));
            public static int CheckedFirst(int x)
            {
                try { return unchecked((byte)checked((short)x)); }
                catch (System.OverflowException) { return -1; }
            }
            public static int CheckedLast(int x)
            {
                try { return checked((byte)(float)unchecked((short)x)); }
                catch (System.OverflowException) { return -1; }
            }
        }
        """, [.. Edges, -16777217, -32769, -128, 128, 255, 256, 32768, 16777216, 16777217, 33554431], module =>
        {
            var methods = Functions(module);
            foreach (var name in new[] { "Exact", "Mask", "ExactChecked" })
                Assert.Empty(Nodes(methods[name]).OfType<CallExpression>());
            foreach (var name in new[] { "Rounded", "Full" })
                Assert.Single(MemberCalls(methods[name], "fround"));
            Assert.Single(Nodes(methods["Low"]).OfType<BinaryExpression>());
            Assert.DoesNotContain(Nodes(methods["Signed"]), n => n is BinaryExpression { Operator: Operator.BitwiseAnd });
            Assert.Contains(Nodes(methods["PreserveSign"]), n => n is BinaryExpression { Operator: Operator.RightShift });
        });

    [Fact]
    public Task ReturnedFieldWritesKeepOverflowChecksAndReceiverOrder() => CompareExports("""
        using SharpJs.Web;
        public sealed class Cell
        {
            public int Value;
            public long Wide;
            public int Add(int n) => Value += n;
            public int CheckedAdd(int n) => Value = checked(Value + n);
            public long Increment() => ++Wide;
        }
        [Chunk("other.js")]
        public static class Other { public static int Field; }
        [Chunk("probe.js")]
        public static class Probe
        {
            static int number;
            public static int Local(int x) => number = x * 2;
            public static int Cross(int x) => Other.Field = x + 1;
            public static int Instance(int x) => new Cell { Value = x }.Add(1);
            public static int Wide(int x) => (int)new Cell { Wide = x }.Increment();
            public static int Checked(int x)
            {
                var cell = new Cell { Value = x };
                try { return cell.CheckedAdd(1); }
                catch (System.OverflowException) { return cell.Value; }
            }
            public static int Fault(int x)
            {
                number = 1;
                Cell cell = x < 0 ? null : new();
                try { return cell.Value = ++number; }
                catch (System.NullReferenceException) { return number * 7; }
            }
        }
        """, Edges, module =>
        {
            var methods = Functions(module);
            static void CheckReturn(Node method)
            {
                Assert.Empty(Nodes(method).OfType<VariableDeclarator>());
                Assert.IsType<AssignmentExpression>(Assert.Single(Nodes(method).OfType<ReturnStatement>()).Argument);
            }
            CheckReturn(methods["Local"]);
            foreach (var key in new[] { "Add", "CheckedAdd", "Increment" })
                CheckReturn(Assert.Single(Nodes(module).OfType<MethodDefinition>(),
                    method => method.Key is Identifier id && id.Name == key));
            Assert.IsNotType<AssignmentExpression>(Assert.Single(Nodes(methods["Cross"]).OfType<ReturnStatement>()).Argument);
        });

    [Fact]
    public Task ParameterSnapshotsRespectWritesAndCheckedUpdates() => CompareExports("""
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            static void Step(ref int x) => x++;
            public static int Branch(int x)
            {
                int result;
                if (x is >= 0 and < 32) result = x++;
                else result = --x;
                return result * 17 + x;
            }
            public static int Checked(int x)
            {
                int result = 71;
                try { result = checked(x++); }
                catch (System.OverflowException) { return result; }
                return result * 17 + x;
            }
            public static int ByRef(int x)
            {
                int old = x;
                Step(ref x);
                return old * 17 + x;
            }
            public static int AfterWrite(int x)
            {
                int old = x;
                if (old is >= 0 and < 32) x += 5;
                return old * 17 + x;
            }
        }
        """, Edges, module =>
        {
            var methods = Functions(module);
            Assert.DoesNotContain(Nodes(methods["Branch"]), node => node is VariableDeclarator { Init: Identifier });
            Assert.Single(Calls(methods["ByRef"], "Step"));
            Assert.Contains(Nodes(methods["Checked"]), node => node is CatchClause);
        });

    [Fact]
    public Task PatternLocalsBorrowOnlyUnmodifiedIterationCounters() => CompareExports("""
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            static void Step(ref int i) => i++;
            public static int Nested(int x)
            {
                int total = 0;
                for (int i = 0; i < (x & 7); i++)
                    for (int j = 0; j <= i; j++)
                        if (i is > 0 and < 5 && j is > 0 and < 3) total += i * 7 + j;
                return total;
            }
            public static int Written(int x)
            {
                int total = 0;
                for (int i = 0; i < (x & 7); i++)
                {
                    int old = i;
                    i++;
                    total += old * 7 + i;
                }
                return total;
            }
            public static int Address(int x)
            {
                int total = 0;
                for (int i = 0; i < (x & 7); i++)
                {
                    int old = i;
                    Step(ref i);
                    total += old * 7 + i;
                }
                return total;
            }
        }
        """, [-1, 0, 1, 2, 3, 5, 6, 7], module =>
        {
            var methods = Functions(module);
            Assert.Equal(2, Nodes(methods["Nested"]).OfType<ForStatement>().Count());
            Assert.DoesNotContain(Nodes(methods["Nested"]), node => node is VariableDeclarator { Init: Identifier });
            Assert.Single(Calls(methods["Address"], "Step"));
        });

    [Fact]
    public Task ForwardedReceiversFollowTheWholeCallChainAndRespectBaseSlots() => CompareExports("""
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            class Parent
            {
                public int N;
                public virtual int Read() => N + 1;
                public int Twice() => N * 2;
                public int Call() => Twice();
            }
            sealed class Child : Parent
            {
                public override int Read() => base.Read() + 3;
                public new int Twice() => N * 5;
                int Left(int i) => i == 0 ? Read() : Right(i - 1);
                int Right(int i) => i == 0 ? Call() : Left(i - 1);
                public int Sum() => Left(3) + Right(3) + Twice();
            }
            public static int Run(int x) => new Child { N = x }.Sum();
        }
        """, Edges, module =>
        {
            Assert.DoesNotContain(Calls(module, "EnsureNotNull"), call => call.Arguments is [ThisExpression]);
            Assert.Contains(MemberCalls(module, "call"), call => call.Arguments is [ThisExpression]);
            Assert.NotEmpty(MemberCalls(module, "Left"));
        });

    [Fact]
    public Task ConstructedDelegateTargetsSurviveInterveningBranches() => CompareExports("""
        using System;
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            sealed class Box
            {
                public int N;
                int Read() => N;
                public int Forward() => Read();
            }
            public static int Local(int x)
            {
                var box = new Box { N = x };
                if (x > 2) box.N++;
                Func<int> read = box.Forward;
                return read();
            }
            public static int Stack(int x)
            {
                int? n = x < 0 ? null : x;
                Func<bool> match = () => n is > 0;
                return match() ? x : 7;
            }
        }
        """, Edges, module =>
        {
            Assert.DoesNotContain(Calls(module, "EnsureNotNull"), call => call.Arguments is [ThisExpression]);
            Assert.Contains(Nodes(module), node => node is MemberExpression { Object: ThisExpression });
        });

    [Fact]
    public Task StaticFunctionPointersKeepTheArgumentOrderAndReferenceIdentity() => CompareExports("""
        [SharpJs.Web.Chunk("probe.js")]
        public static unsafe class Probe
        {
            static int Pair(int left, int right) => left * 17 + right;
            static void Add(ref int left, int right) => left += right;
            static int Minus(int left, int right) => left - right;
            public static int Twice(int x)
            {
                delegate*<int, int, int> f = &Pair;
                return f(x++, x++) + f(x++, x);
            }
            public static int Update(int x)
            {
                delegate*<ref int, int, void> f = &Add;
                f(ref x, ++x);
                return x;
            }
            public static int Pick(int x)
            {
                delegate*<int, int, int> f = x < 0 ? &Minus : &Pair;
                return f(x, x + 1);
            }
        }
        """, Edges, module =>
        {
            var methods = Functions(module);
            Assert.Equal(2, Calls(methods["Twice"], "Pair").Count());
            Assert.Single(Calls(methods["Update"], "Add"));
            Assert.Contains(Nodes(methods["Pick"]), node => node is CallExpression { Callee: ConditionalExpression });
            Assert.DoesNotContain(Nodes(module).OfType<Identifier>(), id => id.Name == "ResolveFunctionPointer");
            Assert.Empty(Nodes(module).OfType<ObjectExpression>());
        });

    [Fact]
    public void UnprovenFunctionPointerSignaturesKeepTheResolver()
    {
        // 仅检查发射形态。将 int 函数重新解释为 uint 函数后调用不属于可移植的托管行为。
        var result = Compile("""
            [SharpJs.Web.Chunk("probe.js")]
            public static unsafe class Probe
            {
                static int Read(int x) => x;
                public static int Reinterpret(uint x)
                {
                    delegate*<int, int> f = &Read;
                    return ((delegate*<uint, int>)f)(x);
                }
                public static int Maybe(int x)
                {
                    delegate*<int, int> f = x == 0 ? null : &Read;
                    return f(x);
                }
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var methods = Functions(Parse(result, "probe.js"));
        Assert.Single(Calls(methods["Reinterpret"], "ResolveFunctionPointer"));
        Assert.Single(Calls(methods["Maybe"], "ResolveFunctionPointer"));
    }

    [Fact]
    public Task DelegateCreationChecksOnlyTheClosedInstanceAtTheOriginalSite() => CompareExports("""
        using System;
        static class Extensions
        {
            internal static int ReadOrDefault(this string? value) => value == null ? 29 : value.Length;
        }
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            class Box
            {
                public int N;
                public int Read() => N;
                public virtual int ReadVirtual() => N;
            }
            public static int Run(int x)
            {
                Box? box = null;
                if (x >= 0) box = new Box { N = x };
                int phase = 0;
                try
                {
                    Func<int> read = box!.Read;
                    phase = 1;
                    return read();
                }
                catch (ArgumentException) { return -42 + phase; }
            }
            public static int Virtual(int x)
            {
                Box? box = x < 0 ? null : new Box { N = x };
                try
                {
                    Func<int> read = box!.ReadVirtual;
                    return read();
                }
                catch (NullReferenceException) { return -43; }
            }
            public static int Extension(int x)
            {
                string? text = x < 0 ? null : "abc";
                Func<int> read = text.ReadOrDefault;
                return read();
            }
            public static int Capture(int x)
            {
                string? text = x < 0 ? null : "abcdef";
                Func<int> read = text.ReadOrDefault;
                text = "xyz";
                return read() * 17 + text.Length + read();
            }
        }
        """, Edges, module =>
        {
            var methods = Functions(module);
            Assert.Single(Calls(methods["Run"], "CreateDelegate"));
            Assert.Single(Calls(methods["Virtual"], "EnsureNotNull"));
            Assert.Empty(Calls(methods["Extension"], "EnsureNotNull"));
            Assert.Empty(Calls(methods["Extension"], "CreateDelegate"));
            Assert.Empty(Calls(methods["Capture"], "CreateDelegate"));
            Assert.Equal(2, MemberCalls(methods["Capture"], "ReadOrDefault").Count());
        });

    [Fact]
    public Task ClosedDelegateChecksItsTargetBeforeRecursiveForwarding() => CompareExports("""
        using System;
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            sealed class Box
            {
                public int N;
                int Read() => N;
                int Visit(int depth) => depth == 0 ? Read() : Visit(depth - 1);
                public int Start() => Visit(2);
            }
            static Func<int> Bind(Box input) => input.Start;
            public static int Run(int x)
            {
                try { return Bind(x < 0 ? null! : new Box { N = x })(); }
                catch (ArgumentException) { return -78; }
            }
        }
        """, Edges, module =>
        {
            Assert.DoesNotContain(Calls(module, "EnsureNotNull"), call => call.Arguments is [ThisExpression]);
            Assert.Single(Calls(module, "CreateDelegate"));
        });

    [Fact]
    public Task LiftedIntegersCombineOnlyMatchingStatesAndSideEffectFreeOperands() => CompareExports("""
        using System;
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            static int hits;
            static int Next(int x) { hits++; return x; }
            public static int Match(int x)
            {
                int? a = x < 0 ? null : x;
                int? b = x <= 0 ? null : 1;
                return a == b ? 2 : 3;
            }
            public static int Range(int x)
            {
                int? a = x == 1 ? null : x;
                int? b = x < -2 ? null : 0;
                return (a >= b ? 10 : 1) + (a <= 0 ? 6 : 3);
            }
            public static int Unsigned(int x)
            {
                uint? a = x == 1 ? null : (uint)x;
                uint? b = x == 0 ? null : 2;
                return a >= b ? 10 : 1;
            }
            public static int Eager(int x)
            {
                hits = 0;
                int? a = x == 0 ? null : x;
                return (a > Next(-2) ? 5 : 2) + hits * 31;
            }
            public static int Independent(int x)
            {
                int? a = x <= 0 ? null : x;
                int? b = x == -1 ? null : 0;
                return (a.GetValueOrDefault(3) == b.GetValueOrDefault(4)) & (a.HasValue == b.HasValue) ? 2 : 3;
            }
            public static int Boxed(int x)
            {
                int? a = x == 0 ? null : x;
                return (int?)(object?)a ?? 75;
            }
            public static int WrongTag(int x)
            {
                int? a = x == 0 ? null : x;
                try { return (int)((long?)(object?)a ?? 79); }
                catch (InvalidCastException) { return 81; }
            }
            public static int Floating(int x)
            {
                double? a = x == 0 ? null : x < 0 ? double.NaN : x;
                double? b = x == 1 ? null : x < 0 ? double.NaN : x;
                return (a == b ? 1 : 2) + (a < b ? 3 : 4);
            }
        }
        """, Edges, module =>
        {
            var methods = Functions(module);
            Assert.DoesNotContain(Nodes(methods["Match"]).OfType<BinaryExpression>(), n => n.Operator == Operator.BitwiseAnd);
            Assert.Single(Nodes(methods["Match"]).OfType<BinaryExpression>(), n =>
                n.Operator is Operator.StrictEquality or Operator.StrictInequality && n.Left is Identifier && n.Right is Identifier);
            Assert.Single(Calls(methods["Eager"], "Next"));
            Assert.Empty(Calls(methods["Boxed"], "NullableBox"));
            Assert.Empty(Calls(methods["Boxed"], "NullableUnbox"));
            Assert.Single(Calls(methods["WrongTag"], "NullableUnbox"));
        });

    [Fact]
    public Task NullableAssignmentsOnlyEvaluateTheMissingArmAndRetainLaterChecks() => CompareExports("""
        using System;
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            static int hits;
            static int? Next(int x) { hits++; return x < 0 ? null : x + 1; }
            public static int Increment(int x)
            {
                int? value = x > 0 ? null : x;
                value ??= ++x;
                return value.Value * 11 + x;
            }
            public static int Conditional(int x)
            {
                hits = 0;
                int? a = x == 1 ? 0 : null;
                int? result = a ??= Next(x);
                return (result ?? 3) * 11 + (a ?? 5) + hits * 71;
            }
            public static int Reset(int x)
            {
                int? a = x == 0 ? null : x;
                a ??= ++x;
                if (x > 0) a = null;
                try { return a.Value; }
                catch (InvalidOperationException) { return 9; }
            }
            public static int Ignored(int x)
            {
                hits = 0;
                int? a = x <= 0 ? null : x;
                _ = a.GetValueOrDefault(Next(x) ?? 9);
                return hits * 37 + (a ?? 12);
            }
        }
        """, Edges, module =>
        {
            var methods = Functions(module);
            Assert.Single(Nodes(methods["Increment"]).OfType<AssignmentExpression>(),
                assignment => assignment.Operator == Operator.NullishCoalescingAssignment);
            Assert.Empty(Calls(methods["Increment"], "NullableValue"));
            Assert.Single(Calls(methods["Conditional"], "Next"));
            Assert.Single(Calls(methods["Reset"], "NullableValue"));
            Assert.Single(Calls(methods["Ignored"], "Next"));
        });

    [Fact]
    public Task NullableGuardsApplyOnlyToTheirOriginalReceiver() => CompareExports("""
        using System;
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            struct Point { public int X; }
            static int hits;
            static int Next(int x) { hits++; return x + 5; }
            static int Reset(ref int? x) { x = null; return 41; }
            public static int Guard(int x)
            {
                int? value = x < 0 ? null : x;
                return value.HasValue ? value.Value : 7;
            }
            public static int Pair(int x)
            {
                int? left = x < 0 ? null : x, right = (x & 1) == 0 ? 2 : null;
                return (left + right) ?? 7;
            }
            public static int Eager(int x)
            {
                hits = 0;
                int? value = x < 0 ? null : x;
                int result = value.GetValueOrDefault(Next(x));
                return result + hits * 17;
            }
            public static int Alias(int x)
            {
                int? value = x;
                return value.GetValueOrDefault(Reset(ref value));
            }
            public static int Snapshot(int x)
            {
                Point? point = x < 0 ? null : new Point { X = x };
                if (!point.HasValue) return 3;
                var copy = point.Value;
                copy.X += 11;
                return point.GetValueOrDefault().X * 3 + copy.X;
            }
            public static int Changed(int x)
            {
                int? value = x;
                if (!value.HasValue) return 0;
                if (x < 0) value = null;
                try { return value!.Value; }
                catch (InvalidOperationException) { return 73; }
            }
            public static int Cleanup(int x)
            {
                int? value = null;
                hits = 0;
                try
                {
                    value = x;
                    if (x < 0) throw new InvalidOperationException();
                    value = null;
                }
                catch (InvalidOperationException) { hits++; }
                finally { hits += value ?? 29; }
                return hits;
            }
        }
        """, Edges, module =>
        {
            var methods = Functions(module);
            Assert.Empty(Calls(methods["Guard"], "NullableValue"));
            Assert.Empty(Calls(methods["Pair"], "NullableDefault"));
            Assert.Empty(Nodes(methods["Pair"]).OfType<IfStatement>());
            Assert.Single(Calls(methods["Eager"], "Next"));
            Assert.Single(Calls(methods["Alias"], "Reset"));
            Assert.Single(Calls(methods["Changed"], "NullableValue"));
        });

    [Fact]
    public Task SaturatingConversionsInlineOnceAndCheckedConversionsStillThrow() => CompareExports("""
        using System;
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            static int calls;
            static double Sample(int x) { calls++; return 1.5 * x / (x & 1); }
            public static int Once(int x)
            {
                calls = 0;
                int value = (int)Sample(x);
                return calls * 17 + value;
            }
            public static int Signed(int x) => (sbyte)(x * 9.5) + (short)(x * 1200.5);
            public static int Unsigned(int x) => (byte)(x * 9.5) + (ushort)(x * 3000.5) + (int)(uint)(x * 5.5);
            public static int Checked(int x)
            {
                try { return checked((int)(x * 2.5)); }
                catch (OverflowException) { return 41; }
            }
        }
        """, Edges, module =>
        {
            var methods = Functions(module);
            Assert.Empty(Calls(module, "FloatToInt32"));
            Assert.Single(Calls(methods["Once"], "Sample"));
            Assert.Empty(Nodes(methods["Once"]).OfType<ArrowFunctionExpression>());
            Assert.Single(MemberCalls(methods["Once"], "min"));
            Assert.Single(MemberCalls(methods["Once"], "max"));
            Assert.Single(Calls(methods["Checked"], "ConvertChecked"));
        });

    [Fact]
    public Task ReorderedArgumentsReuseTheVersionReadAtEachCallSite() => CompareExports("""
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            private static int Pair(int left, int right) => left * 10 + right;
            private static int Three(int first, int second, int third) => first * 101 + second * 7 + third;
            public static int Reorder(int x) => Pair(right: x++, left: x++);
            public static int ReadAfter(int x) => Pair(right: x++, left: x++) * 3 + x;
            public static int Chain(int x) => Three(third: --x, first: x++, second: ++x);
            public static int Aliases(int x)
            {
                int a = x, b = ++x;
                return Three(second: a++, third: b--, first: x += b) + a - b;
            }
            public static int Conditional(int x) => Pair(right: x > 0 ? x++ : --x, left: x++);
        }
        """, Edges, module =>
        {
            Assert.Empty(module.Body.OfType<ImportDeclaration>());
            var function = Functions(module)["Reorder"];
            Assert.Empty(Nodes(function).OfType<VariableDeclarator>());
            Assert.Single(Nodes(function).OfType<AssignmentExpression>());
            Assert.Single(Calls(function, "Pair"));
        });

    [Fact]
    public Task SpreadDiscardsOnlyUnobservedPureUpdates() => CompareExports("""
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            private static int hits;
            private static int Mark(int x) { hits++; return x; }
            public static int Spread(int x)
            {
                var input = x < 0 ? new[] { x } : new[] { 1, x };
                int[] result = [x++, ..input, x++];
                return result[0] * 17 + result[^1];
            }
            private static int Overflow(int x)
            {
                var input = x < 0 ? new[] { x } : new[] { 1, x };
                int[] result = [x++, ..input, checked(x++)];
                return result[0] * 17 + result[^1];
            }
            public static int Observe(int x)
            {
                try { return Overflow(x); }
                catch (System.OverflowException) { return 137; }
            }
            public static int SideEffect(int x)
            {
                hits = 0;
                var input = x < 0 ? new[] { x } : new[] { 1, x };
                int[] result = [Mark(x++), ..input, Mark(x++)];
                return result[0] * 17 + result[^1] + hits;
            }
        }
        """, Edges, module =>
        {
            var methods = Functions(module);
            var names = Nodes(methods["Spread"]).OfType<Identifier>().ToLookup(id => id.Name);
            foreach (var local in Nodes(methods["Spread"]).OfType<VariableDeclarator>())
                Assert.True(names[Assert.IsType<Identifier>(local.Id).Name].Count() > 1, "Unused spread temporary");
            Assert.Single(Calls(methods["Overflow"], "AddCheckedInt32"));
            Assert.Equal(2, Calls(methods["SideEffect"], "Mark").Count());
        });

    [Fact]
    public Task ObservedMutationsAndThrowingOperationsStayInOrder() => CompareExports("""
        using System;
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            private static int trace;
            private static int Mark(int v) { trace = trace * 31 + v; return v; }
            private static int Next(ref int n) => n++;
            private static int Pair(int left, int right) => left * 10 + right;
            public static int Argument(int x)
            {
                trace = 0;
                int r = Pair(right: Mark(x++), left: Mark(x++));
                return r + trace;
            }
            public static int Address(int x) => Pair(right: Next(ref x), left: ++x) - x;
            public static int Capture(int x)
            {
                Func<int> read = () => x;
                return Pair(right: x++, left: read()) + x++;
            }
            public static int Cleanup(int x)
            {
                trace = 0;
                try
                {
                    try { trace = Pair(right: checked(x++), left: checked(x++)); }
                    finally { trace ^= x; }
                }
                catch (OverflowException) { return trace + 5; }
                return trace;
            }
            public static int Checked(int x)
            {
                try { return checked(checked(x + 1) - 1); }
                catch (OverflowException) { return -100; }
            }
        }
        """, Edges, module =>
        {
            var functions = Functions(module);
            Assert.Equal(2, Calls(functions["Argument"], "Mark").Count());
            Assert.Single(Calls(functions["Address"], "CreateReference"));
            Assert.NotEmpty(Nodes(functions["Cleanup"]).OfType<TryStatement>());
            Assert.NotEmpty(Calls(functions["Checked"], "AddCheckedInt32"));
        });

    [Fact]
    public Task FactsDoNotCrossLoopBackEdgesOrAlternativePredecessors() => CompareExports("""
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            public static int Counted(int x)
            {
                int sum = 0;
                for (int i = 0; i < (x & 7); i++)
                {
                    if (i > 8) return -1;
                    if ((i & 1) == 0) continue;
                    sum += i;
                }
                return sum;
            }
            public static int PostTest(int x)
            {
                int again = x & 1, iterations = 0;
                do
                {
                    if (++iterations > 4) return -1;
                    if (iterations == 1) continue;
                    again = 0;
                } while (again != 0);
                return iterations;
            }
            public static int Merge(int x)
            {
                int n = 3;
                if (x < 0) { n = 9; x += n; }
                else if (x > 0) { x -= n; n = 5; }
                return n * x;
            }
            public static int Handler(int x)
            {
                int n = 2;
                try { x = checked(x + n); n = 7; }
                catch (System.OverflowException) { x = -n; }
                return x + n;
            }
        }
        """, Edges, module =>
        {
            var loop = Assert.Single(Nodes(Functions(module)["Counted"]).OfType<ForStatement>());
            var counter = Assert.IsType<Identifier>(Assert.Single(Nodes(loop.Init!).OfType<VariableDeclarator>()).Id);
            Assert.Contains(Nodes(loop.Test!).OfType<Identifier>(), id => id.Name == counter.Name);
        });

    [Fact]
    public Task ProvedDivisorsInlineAndThrowingCasesKeepManagedExceptions() => CompareExports("""
        using System;
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            public static int Signed(int x) => (x + 1) / 3 + x % -2;
            public static int Unsigned(int x) => (int)((uint)x / 3u + (uint)x % 17u);
            public static int Bounded(int x) => x / ((x & 7) + 1) + (x & 15) % -1;
            public static int FromArray(int x) => (int)new uint[] { (uint)x }[0] / 5;
            public static int Quotient(int x)
            {
                try { return int.MinValue / x; }
                catch (DivideByZeroException) { return 101; }
                catch (OverflowException) { return 102; }
            }
            public static int Remainder(int x)
            {
                try { return int.MinValue % x; }
                catch (DivideByZeroException) { return 201; }
                catch (OverflowException) { return 202; }
            }
            public static int Negative(int x)
            {
                try { return x % -1; }
                catch (OverflowException) { return 301; }
            }
            public static int MaybeZero(int x)
            {
                try { return (int)((uint)x / ((uint)x & 3)); }
                catch (DivideByZeroException) { return 401; }
            }
        }
        """, Edges, module =>
        {
            var functions = Functions(module);
            foreach (string name in new[] { "Signed", "Unsigned", "Bounded", "FromArray" })
            {
                Assert.Contains(Nodes(functions[name]).OfType<NonLogicalBinaryExpression>(),
                    b => b.Operator == Acornima.Operator.Division);
                Assert.DoesNotContain(Nodes(functions[name]).OfType<CallExpression>(), c => c.Callee is Identifier);
            }
            Assert.Single(Calls(functions["Quotient"], "DivideInt32"));
            Assert.Single(Calls(functions["Remainder"], "RemainderInt32"));
            Assert.Single(Calls(functions["Negative"], "RemainderInt32"));
            Assert.Single(Calls(functions["MaybeZero"], "DivideUInt32"));
        });

    [Fact]
    public Task ReusingAWritePreservesSnapshotsAcrossLaterMutations() => CompareExports("""
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            private static int Next(ref int x) => x++;
            private static int Pair(int a, int b) => a * 101 + b;
            public static int Prefix(int x) => ++x > 0 ? x : 1 - x;
            public static int Later(int x) => Pair(++x, x += 2) + x;
            public static int Earlier(int x) => Pair(x = x + 1, Next(ref x)) ^ x;
            public static int Branch(int x)
            {
                var saved = x += 5;
                if ((x & 1) != 0) x = -x;
                return saved * x;
            }
        }
        """, Edges, module =>
        {
            var functions = Functions(module);
            Assert.Empty(Nodes(functions["Prefix"]).OfType<VariableDeclarator>());
            Assert.Single(Calls(functions["Earlier"], "Next"));
        });

    [Fact]
    public Task IntegerProductsUseThePrecisionOfTheWholeExpression() => CompareExports("""
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            public static int Twice(int x) => x * 2;
            public static int Scale(int x) => -3 * (x + 1) + x * 10;
            public static int Mask(int x) => (x & 65535) * (x >>> 5);
            public static int Limit(int x) => x * 4194304;
            public static int Left(int x) => x * 4194304 - 1;
            public static int Right(int x) => 1 - x * 4194304;
            public static int Both(int x) => x * 4194304 + (x ^ 1) * 4194304;
            public static int Beyond(int x) => x * 4194305;
            public static int Square(int x) => x * x;
            public static int Nested(int x) => (x * 12345 + 17) * 98765;
            public static int Unsigned(int x)
            {
                uint[] a = [(uint)x];
                return (int)(a[0] * 4194303u) + 1;
            }
        }
        """, [.. Edges, -2147483647, -123456789, 123456789], module =>
        {
            var functions = Functions(module);
            foreach (var name in new[] { "Twice", "Scale", "Mask", "Limit", "Left", "Right", "Both" })
            {
                Assert.Empty(MemberCalls(functions[name], "imul"));
                Assert.Contains(Nodes(functions[name]), node => node is BinaryExpression { Operator: Operator.Multiplication });
            }
            foreach (var name in new[] { "Beyond", "Square", "Nested" })
                Assert.Single(MemberCalls(functions[name], "imul"));
            Assert.Single(Nodes(functions["Scale"]).OfType<BinaryExpression>(), b => b.Operator == Operator.BitwiseOr);
        });

    [Fact]
    public Task IntegerProductsPreserveZeroEffectsAndCheckedBoundaries() => CompareExports("""
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            static int calls;
            static int Step(int x) { calls++; return x; }
            public static int NegativeZero(int x) => -x * 2;
            public static int Zero(int x) { int zero = 0; return -zero * 2; }
            public static int SideEffect(int x)
            {
                calls = 0;
                int zero = 0;
                return Step(x) * zero + calls;
            }
            public static int Checked(int x)
            {
                try { return checked((x * 2) + 1); }
                catch (System.OverflowException) { return -51; }
            }
            public static int Narrow(int x)
            {
                int[] values = [x, 1];
                values[0] *= 3;
                return values[0] / 7;
            }
        }
        """, Edges, module =>
        {
            var functions = Functions(module);
            Assert.Single(Calls(functions["SideEffect"], "Step"));
            Assert.Single(Calls(functions["Checked"], "MultiplyCheckedInt32"));
            Assert.DoesNotContain(Nodes(functions["Zero"]), node => node is BinaryExpression or CallExpression);
            Assert.Contains(Nodes(functions["Narrow"]), node => node is AssignmentExpression { Operator: Operator.MultiplicationAssignment });
        });

    [Fact]
    public Task LowBitConsumersRespectPrecisionMasksAndIntermediateComparisons() => CompareExports($$"""
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            public static int Deep(int x) => {{string.Join(" + ", Enumerable.Repeat("x", 45))}} + 1;
            public static int Mix(int x) => (x + 8 - 3 + x - 5) ^ (x * 123456789);
            public static int Low(int x) => (x + 1) << (x & 63);
            public static int Mask(int x) => (x + 1) >>> (x & 7);
            public static int Signed(int x) => ((x + 1) >> 1) - (x + 1 < 0 ? 2 : 0);
            public static int Divide(int x) => (x + 1) / 3 + x % 7;
            public static int Compare(int x)
            {
                double y = x;
                double v = y / y;
                return v <= 1 ? 3 : 7;
            }
        }
        """, Edges, module =>
        {
            var functions = Functions(module);
            Assert.Single(MemberCalls(functions["Mix"], "imul"));
            Assert.DoesNotContain(Nodes(functions["Low"]).OfType<NonLogicalBinaryExpression>(),
                b => b.Operator == Acornima.Operator.BitwiseAnd);
            Assert.Contains(Nodes(functions["Mask"]).OfType<NonLogicalBinaryExpression>(),
                b => b.Operator == Acornima.Operator.BitwiseAnd);
        });
}
