using Acornima;
using Acornima.Ast;
using SharpJs.Compiler.Tests.Infrastructure;
using Xunit;

namespace SharpJs.Compiler.Tests.Translation;

public sealed class LocalArrayAccessTests : TranslationTest
{
    [Fact]
    public Task IterationAndStackWindowsPreserveTheSignedStackBitsOfUnsignedArrays() => CompareExports("""
        using System;
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            public static int Wide(int x)
            {
                int sum = 0;
                foreach (var item in new[] { ulong.MaxValue, (ulong)x, 1UL << 63 })
                    sum += item == ulong.MaxValue ? 10 : (long)item < 0 ? 1 : 0;
                return sum;
            }
            public static int Word(int x)
            {
                int sum = 0;
                foreach (var item in new[] { uint.MaxValue, (uint)x, 1U << 31 })
                    sum += item == uint.MaxValue ? 10 : (int)item < 0 ? 1 : 0;
                return sum;
            }
            public static int Stack(int x)
            {
                Span<ulong> a = stackalloc ulong[] { (ulong)x, ulong.MaxValue };
                return (long)a[0] < 0 && a[1] == ulong.MaxValue ? 1 : 0;
            }
        }
        """, [int.MinValue, -1, 0, 1, int.MaxValue], module =>
        {
            var methods = Functions(module);
            Assert.Single(Nodes(methods["Wide"]).OfType<ForOfStatement>());
            Assert.Single(Nodes(methods["Word"]).OfType<ForOfStatement>());
            Assert.Empty(Calls(methods["Stack"], "LocAlloc"));
            Assert.Empty(module.Body.OfType<ImportDeclaration>());
        });

    [Fact]
    public Task LocalSliceCopiesRetainIdentityChecksAndRejectInvalidRanges() => CompareExports("""
        using System;
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            static object Publish(object value) => value;
            public static int Whole(int x)
            {
                int[] a = [1, x, 3];
                var b = a[..];
                b[1]++;
                return b[1] * 5 + a[1];
            }
            public static int Middle(int x)
            {
                int[] a = [1, x, 3, 4];
                var b = a[1..^1];
                var c = a[2..4];
                b[1] += x;
                return b[0] + c[0] * 10 + b[1];
            }
            public static int Empty(int x)
            {
                string[] a = ["a", "b"];
                return ReferenceEquals(a[1..1], Array.Empty<string>()) ? x : 19;
            }
            public static int Escaped(int x)
            {
                int[] a = [x, 2];
                var b = a[..];
                return Publish(b) is int[] ? b[1] : -1;
            }
            public static int Siblings(int x)
            {
                int[] a = [x, 2];
                var first = a[0..1];
                var second = a[..];
                return Publish(second) is int[] ? first[0] : -1;
            }
            public static int Invalid(int x)
            {
                int[] a = [x, 2];
                try
                {
                    var b = a[2..1];
                    return b.Length;
                }
                catch (ArgumentOutOfRangeException) { return x; }
            }
            public static int Variable(int x)
            {
                int[] a = [x, 2];
                try
                {
                    var b = a[x..2];
                    return b.Length;
                }
                catch (ArgumentOutOfRangeException) { return 41; }
            }
        }
        """, [-1, 0, 1, 2, 3, 15], module =>
        {
            var methods = Functions(module);
            Assert.Single(MemberCalls(methods["Whole"], "slice"));
            Assert.Equal(2, MemberCalls(methods["Middle"], "slice").Count());
            foreach (var name in new[] { "Whole", "Middle" })
                foreach (var helper in new[] { "GetSubArray", "CreateArray", "GetArrayElement", "SetArrayElement" })
                    Assert.Empty(Calls(methods[name], helper));
            foreach (var name in new[] { "Empty", "Escaped", "Invalid", "Variable" })
                Assert.Single(Calls(methods[name], "GetSubArray"));
            Assert.Equal(2, Calls(methods["Siblings"], "GetSubArray").Count());
        });

    [Fact]
    public Task OnlyStrictUnitStepLoopsMayUseConstantBounds() => CompareExports("""
        using System;
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            public static int Forward(int x)
            {
                string[] items = new string[4];
                for (int i = 0; i < 4; i++) items[i] = i < x ? "aa" : "b";
                int n = 0;
                for (int i = 3; i > -1; i--) n += items[i].Length;
                return n;
            }
            public static int Short(int x)
            {
                int[] a = new int[2];
                try { for (int i = 0; i < 3; i++) a[i] = x; }
                catch (IndexOutOfRangeException) { return a[1]; }
                return -1;
            }
            public static int Changed(int x)
            {
                int[] a = [1, x, 3];
                try
                {
                    for (int i = 0; i < 3; i++)
                    {
                        i += x;
                        a[i] = x;
                    }
                    return a[2];
                }
                catch (IndexOutOfRangeException) { return -2; }
            }
        }
        """, [0, 1, 2, 3, 7], module =>
        {
            var methods = Functions(module);
            Assert.Empty(Calls(methods["Forward"], "SetArrayElement"));
            Assert.Empty(Calls(methods["Forward"], "GetArrayElement"));
            Assert.Single(Calls(methods["Short"], "SetArrayElement"));
            Assert.Single(Calls(methods["Changed"], "SetArrayElement"));
        });

    [Fact]
    public Task ClosedFunctionsBorrowOnlyStableVectorsWithKnownStorage() => CompareExports("""
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            public static int Lifted(int x)
            {
                int?[] items = [x >= 0 ? x : null, x != 0 ? 2 : null];
                int? Update() => items[0] += items[1];
                int Read() => items[0] ?? 3;
                int first = Update() ?? 17;
                return Read() * 11 + first + (Update() ?? 5);
            }
            public static int Unsigned(int x)
            {
                uint[] items = [(uint)x, uint.MaxValue];
                int Read() => items[0] == uint.MaxValue ? 7 : (int)items[1];
                void Set() => items[0] = items[1];
                int first = Read();
                Set();
                return first * 13 + Read() + items.Length;
            }
            public static int Short(int x)
            {
                int[] items = [x, 2];
                int Read() => items[1];
                int first = Read();
                items = [x];
                try { return Read(); }
                catch (System.IndexOutOfRangeException) { return first; }
            }
            public static int Dynamic(int x)
            {
                int[] items = [x, 7];
                int Read(int i) => items[i];
                try { return Read(x); }
                catch (System.IndexOutOfRangeException) { return -1; }
            }
        }
        """, [int.MinValue, -1, 0, 1, 2, int.MaxValue], module =>
        {
            var methods = Functions(module);
            foreach (var name in new[] { "Lifted", "Unsigned" })
                foreach (var helper in new[] { "CreateReference", "CreateArray", "TagArray", "GetArrayElement",
                    "GetArrayElementReference", "SetArrayElement", "GetArrayLength" })
                    Assert.Empty(Calls(methods[name], helper));
            Assert.Single(Nodes(methods["Lifted"]).OfType<ArrayExpression>());
        });

    [Fact]
    public async Task EscapedVectorsCheckTheCurrentLengthAfterHostCalls()
    {
        var result = Compile("""
            using SharpJs.Web;
            [Chunk("borrow.js")]
            public static class Entry
            {
                [Snippet("__arg1.pop()")] private static extern void Shorten(string[] items);
                [Snippet("__arg1.buffer.transfer()")] private static extern void Detach(int[] items);
                public static string Read()
                {
                    string[] items = ["a", "b"];
                    var alias = items;
                    Shorten(alias);
                    return items[1];
                }
                public static int Write()
                {
                    string[] items = ["a", "b"];
                    Shorten(items);
                    items[1] = "new";
                    return items.Length;
                }
                public static int Transfer(bool write)
                {
                    int[] items = [1, 2];
                    Detach(items);
                    if (write) items[1] = 3;
                    return write ? items.Length : items[1];
                }
                public static int Sibling()
                {
                    int[] items = [1, 2];
                    int Read() => items[1];
                    void Release() => Detach(items);
                    Release();
                    return Read();
                }
                public static int Alias()
                {
                    int[] items = [1, 2];
                    var alias = items;
                    int Read() => items[1];
                    Detach(alias);
                    return Read();
                }
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import { Read, Write, Transfer, Sibling, Alias } from "./borrow.js";
                for (const run of [Read, Write, Sibling, Alias, () => Transfer(true), () => Transfer(false)])
                    assert.throws(run, { name: "System.IndexOutOfRangeException" });
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public Task WritesBeforeAFailedInitializerRemainVisibleToHandlers() => CompareExports("""
        using System;
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            static string Read(int n, int stop) =>
                n == stop ? throw new InvalidOperationException() : "ok";
            public static int Run(int x)
            {
                var items = new string[3];
                try
                {
                    items[0] = Read(1, x);
                    items[1] = Read(2, x);
                    items[2] = Read(3, x);
                }
                catch (InvalidOperationException) { }
                return (items[0] == null ? 1 : 0) + (items[1] == null ? 2 : 0) + (items[2] == null ? 4 : 0);
            }
        }
        """, [0, 1, 2, 3], module =>
        {
            var run = Functions(module)["Run"];
            Assert.Equal(3, Calls(run, "Read").Count());
            Assert.DoesNotContain(Nodes(run).OfType<ArrayExpression>(), a => Calls(a, "Read").Any());
        });

    [Fact]
    public Task LocalReferencesUseOrderedLiteralsAndOnlyProvenNonNullReads() => CompareExports("""
        using System;
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            sealed class Box { public int X; }
            static int trace;
            static string Mark(int n, int stop)
            {
                trace = trace * 10 + n;
                if (n == stop) throw new InvalidOperationException();
                return n == 1 ? "a" : "bb";
            }
            public static int Literal(int x)
            {
                string text = $"a{x}b";
                string[] items = [text, text + x];
                return items[x & 1].Length;
            }
            public static int Order(int x)
            {
                trace = 0;
                try
                {
                    string[] items = [Mark(1, x), Mark(2, x), Mark(3, x)];
                    return trace * 10 + items[x & 1].Length;
                }
                catch (InvalidOperationException) { return -trace; }
            }
            public static int Local(int x)
            {
                var value = new Box { X = x };
                Box[] items = [new Box { X = 8 }, value];
                items[x & 1].X++;
                return value.X;
            }
            public static int Objects(int x)
            {
                object[] items = ["hello", x];
                return items[x & 1] is string ? 11 : 23;
            }
            public static int Mutate(int x)
            {
                string[] items = ["a", "bb"];
                var alias = items;
                items[x & 1] = null!;
                try { return alias[1].Length; }
                catch (NullReferenceException) { return 31; }
            }
            public static int Bounds(int x)
            {
                string[] items = [null!, "ok"];
                try { return items[x].Length; }
                catch (NullReferenceException) { return 41; }
                catch (IndexOutOfRangeException) { return 43; }
            }
        }
        """, [-2, -1, 0, 1, 2, 3, 4], module =>
        {
            var functions = Functions(module);
            foreach (var name in new[] { "Literal", "Order", "Local", "Objects", "Mutate", "Bounds" })
            {
                Assert.Empty(Calls(functions[name], "CreateArray"));
                Assert.Empty(Calls(functions[name], "SetArrayElement"));
                if (name != "Bounds") Assert.Empty(Calls(functions[name], "GetArrayElement"));
            }
            var literal = functions["Literal"];
            Assert.Single(Nodes(literal).OfType<ArrayExpression>());
            Assert.DoesNotContain(Nodes(literal), n => n is LogicalExpression { Operator: Operator.NullishCoalescing });
            Assert.Contains(Nodes(literal), n => n is MemberExpression
                { Property: Identifier { Name: "length" }, Object: MemberExpression { Computed: true } });
            Assert.Equal(3, Calls(functions["Order"], "Mark").Count());
            Assert.Single(Calls(functions["Bounds"], "GetArrayElement"));
        });

    [Fact]
    public Task ReferenceStoresKeepLayoutWhenAliasesObserveTypeOrAddress() => CompareExports("""
        using System;
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            static int trace;
            static int Index(int x) { trace = trace * 10 + 1; return x; }
            static object Next(int x) { trace = trace * 10 + 2; return x == 0 ? "ok" : new object(); }
            static void Replace(ref object item) => item = "next";
            static object Publish(object[] items) => items;
            public static int Alias(int x)
            {
                trace = 0;
                string[] items = ["start", "other"];
                object[] view = items;
                try { view[Index(x)] = Next(x); return trace * 10 + items[0].Length; }
                catch (ArrayTypeMismatchException) { return trace * 10 + 1; }
                catch (IndexOutOfRangeException) { return trace * 10 + 2; }
            }
            public static int Address(int x)
            {
                object[] items = new string[1];
                try { Replace(ref items[0]); return x; }
                catch (ArrayTypeMismatchException) { return 33; }
            }
            public static int WrongElement(int x)
            {
                object[] items = new string[1];
                try
                {
                    ref object slot = ref items[0];
                    slot = "ok";
                    return ((string)slot).Length + x;
                }
                catch (ArrayTypeMismatchException) { return 37; }
            }
            public static int SameElement(int x)
            {
                string[] items = ["ab"];
                items[0] += x;
                return items[0].Length;
            }
            public static int Escape(int x)
            {
                string[] items = ["a", "b"];
                return Publish(items) is string[] ? items[x & 1].Length : -1;
            }
        }
        """, [-1, 0, 1, 2], module =>
        {
            var functions = Functions(module);
            foreach (var name in new[] { "Alias", "Address", "WrongElement", "Escape" })
                Assert.Single(Calls(functions[name], "CreateArray"));
            Assert.Single(Calls(functions["Alias"], "SetArrayElement"));
            Assert.Single(Calls(functions["Address"], "GetArrayElementReference"));
            Assert.Single(Calls(functions["WrongElement"], "GetArrayElementReference"));
            Assert.Empty(Calls(functions["SameElement"], "GetArrayElementReference"));
            Assert.Empty(Calls(functions["SameElement"], "CreateArray"));
        });

    [Fact]
    public Task FixedReferenceElementsPreserveEvaluationAndShareInnerStorage() => CompareExports("""
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            sealed class Box { public int X; }
            static int trace;
            static int Mark(int digit) { trace = trace * 10 + digit; return digit; }
            public static int Rows(int x)
            {
                trace = 0;
                int[][] rows = [[Mark(1)], [Mark(2), x], [Mark(3)]];
                var alias = rows[1];
                alias[1]++;
                return trace * 100 + rows[1][1] + rows[1][0];
            }
            public static int Receivers(int x)
            {
                var box = new Box { X = x };
                var items = new[] { box, box };
                ref var alias = ref items[0];
                alias.X += 3;
                return items[1].X + box.X;
            }
        }
        """, [int.MinValue, -3, 0, 1, int.MaxValue], module =>
        {
            var functions = Functions(module);
            foreach (var name in new[] { "Rows", "Receivers" })
                foreach (var helper in new[] { "CreateArray", "GetArrayElement", "SetArrayElement", "GetArrayElementReference" })
                    Assert.Empty(Calls(functions[name], helper));
            Assert.Equal(3, Calls(functions["Rows"], "Mark").Count());
        });

    [Fact]
    public Task MutableOrCovariantContainersAndInvalidAddressesKeepCheckedOperations() => CompareExports("""
        using System;
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            sealed class Box { public int X; }
            static void Replace(ref int[] row, int n) => row = [n];
            public static int ByRef(int x)
            {
                int[][] rows = [[x]];
                Replace(ref rows[0], x + 3);
                return rows[0][0];
            }
            public static int Write(int x)
            {
                int[][] rows = [[x], [x + 1]];
                rows[x & 1] = [42];
                return rows[0][0] + rows[1][0];
            }
            public static int Read(int x)
            {
                int[][] rows = [[x], [x + 1]];
                try { return rows[x][0]; }
                catch (IndexOutOfRangeException) { return 29; }
            }
            public static int Covariance(int x)
            {
                object[] boxes = new Box[1];
                try { boxes[0] = x < 1 ? new Box { X = x } : new object(); }
                catch (ArrayTypeMismatchException) { return 37; }
                return ((Box)boxes[0]).X;
            }
            public static int Address(int x)
            {
                int[][] rows = [[9]];
                try { rows[0][1] += x; }
                catch (IndexOutOfRangeException) { return x + 7; }
                return rows[0][0];
            }
        }
        """, [-1, 0, 1, 2, 3], module =>
        {
            var functions = Functions(module);
            Assert.Single(Calls(functions["ByRef"], "GetArrayElementReference"));
            Assert.NotEmpty(Calls(functions["Write"], "SetArrayElement"));
            Assert.NotEmpty(Calls(functions["Read"], "GetArrayElement"));
            Assert.NotEmpty(Calls(functions["Covariance"], "SetArrayElement"));
            Assert.Single(Calls(functions["Address"], "CheckArrayIndex"));
            Assert.Empty(Calls(functions["Address"], "GetArrayElementReference"));
        });

    [Fact]
    public Task PrivateVectorsUseTheShortestProvenLengthAndTheActualArgumentPosition() => CompareExports("""
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            static void Bump(int n, byte[] data, int[] other)
            {
                data[0]++;
                other[1] = data[0] + n;
            }
            static int Read(int n, params int[] a) => n + a[0] + a.Length;
            static int Empty(int n, params int[] a) => n + a.Length;
            static int Flags(bool[] flags, int?[] values) => flags[0] ? values[1] ?? 7 : 9;
            public static int Run(int x)
            {
                byte[] a = [(byte)x];
                int[] b = [0, x, 0];
                Bump(x, a, b);
                return Read(a[0], b[1]) + Read(b[1], x, x + 2) + Empty(x);
            }
            public static int Nullable(int x) => Flags([x < 2], [null, x == 0 ? null : x]);
        }
        """, [int.MinValue, -257, -1, 0, 1, 2, 255, int.MaxValue], module =>
        {
            Assert.Empty(module.Body.OfType<ImportDeclaration>());
            var functions = Functions(module);
            Assert.Contains(Nodes(functions["Bump"]).OfType<UpdateExpression>(), u => u.Operator == Operator.Increment);
            Assert.Equal(2, Calls(functions["Run"], "Read").Count());
            Assert.Single(Calls(functions["Run"], "Empty"));
        });

    [Fact]
    public Task VectorBorrowingRetainsIdentityEscapesAddressedMethodsAndBounds() => CompareExports("""
        using System;
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            static int hits;
            static int Mark(int n) { hits++; return n; }
            static int[] Escape(int[] a) => a;
            static int Count(int[] a) => a.Length;
            static int Length(params int[] a) => a.Length;
            static int Read(int[] a, int i) => a[i];
            static int Member(int[] a) => a[0];
            static void Write(int[] a) => a[1] += Mark(4);
            static bool Cached(params int[] a) => ReferenceEquals(a, Array.Empty<int>());
            static int Together(int[] values, int[] other) =>
                values[0] + (ReferenceEquals(other, Array.Empty<int>()) ? 33 : 5);
            public static int Alias(int x)
            {
                int[] data = [x];
                object target = Escape(data);
                return target is int[] && ReferenceEquals(target, data) ? Count(data) : 0;
            }
            public static int Missing(int x)
            {
                if (x > 0) return Length(x);
                try { return Length(null!); } catch (NullReferenceException) { return 37; }
            }
            public static int Bounds(int x)
            {
                try { return x < 1 ? Read([x], x) : Read([x, 40], x); }
                catch (IndexOutOfRangeException) { return 35; }
            }
            public static int Order(int x)
            {
                hits = 0;
                try
                {
                    if (x != 0) Write([x, x]); else Write([x]);
                    return hits;
                }
                catch (IndexOutOfRangeException) { return hits + 17; }
            }
            public static int Pointer(int x)
            {
                Func<int[], int> read = Member;
                try { return Member([x]) + read(Array.Empty<int>()); }
                catch (IndexOutOfRangeException) { return 19; }
            }
            public static int Identical(int x) => Together([x], Array.Empty<int>()) + (Cached() ? 1 : 2);
        }
        """, [-3, -1, 0, 1, 2, 3], module =>
        {
            var functions = Functions(module);
            Assert.Single(Calls(functions["Alias"], "CreateArray"));
            Assert.Single(Calls(functions["Length"], "EnsureNotNull"));
            Assert.Single(Calls(functions["Write"], "CheckArrayIndex"));
            Assert.Empty(Calls(functions["Write"], "GetArrayElementReference"));
            Assert.Single(Calls(functions["Member"], "GetArrayElement"));
            Assert.Single(Calls(functions["Together"], "Empty"));
            Assert.Empty(Calls(functions["Together"], "GetArrayElement"));
            Assert.Empty(Calls(functions["Read"], "GetArrayElement"));
        });

    [Fact]
    public Task ScalarArrayLiteralsKeepFalseZeroNullAndOutOfRangeDistinct() => CompareExports("""
        using System;
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            public static int Values(int x)
            {
                int?[] numbers = [x < 0 ? null : x, x == 0 ? 0 : null];
                bool[] flags = [x < 0, x == 0, false];
                bool?[] gates = [x < 0 ? null : x == 0, false];
                return (numbers[0] ?? 5) + (numbers[1] ?? 7) +
                    (flags[0] ? 11 : 0) + (flags[1] ? 13 : 0) + (flags[2] ? 17 : 0) +
                    (gates[0] == false ? 19 : 0) + (gates[1] ?? true ? 23 : 0);
            }
            public static int Bounds(int x)
            {
                var values = new int?[3];
                values[1] = 0;
                try { return values[x] ?? 19; }
                catch (IndexOutOfRangeException) { return 31; }
            }
            public static int Size(int x)
            {
                try
                {
                    var flags = new bool[x];
                    if (flags.Length == 0) return 71;
                    flags[0] = x > 1;
                    return flags[0] == flags[flags.Length - 1] ? 17 : 3;
                }
                catch (OverflowException) { return 41; }
            }
            static object Escaped(int x) => new int?[] { x, null };
            public static int Identity(int x) => Escaped(x) is int?[] a ? a[0] ?? 7 : 11;
            public static int Covariance(int x)
            {
                object[] array = new string[2];
                try { array[0] = x; return -1; }
                catch (ArrayTypeMismatchException) { return 67; }
            }
        }
        """, [-3, -1, 0, 1, 2, 3, 4], module =>
        {
            var methods = Functions(module);
            var values = methods["Values"];
            Assert.Empty(Calls(values, "CreateArray"));
            Assert.Empty(Calls(values, "GetArrayElement"));
            Assert.Empty(Calls(values, "SetArrayElement"));
            Assert.True(Nodes(values).OfType<ArrayExpression>().Count() >= 3);
            Assert.Single(Calls(methods["Bounds"], "GetArrayElement"));
            Assert.Single(Calls(methods["Size"], "CheckArrayLength"));
            Assert.Single(Calls(methods["Escaped"], "TagArray"));
            Assert.Single(Calls(methods["Covariance"], "SetArrayElement"));
        });

    [Fact]
    public Task LocalVectorsInlineOnlyProvenAccessesAndPreserveElementWidth() => CompareExports("""
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            public static int Prefix(int x)
            {
                int[] a = [x];
                int next = unchecked(++a[0]);
                return next == a[0] ? next : 7;
            }
            public static int Postfix(int x)
            {
                int[] a = [x];
                int before = unchecked(a[0]++);
                return before == x ? a[0] : 7;
            }
            public static int Compound(int x)
            {
                var a = new int[] { x, 2 };
                a[0]++;
                a[1] += x;
                return a[0] * 19 + a[1];
            }
            public static int Distinct(int x)
            {
                var a = new int[] { x, 2 };
                a[1] = a[0] + 1;
                a[0] *= 123456789;
                return a[0] ^ a[1];
            }
            public static int Narrow(int x)
            {
                var a = new byte[] { (byte)x, 0, 5, (byte)(x + 1) };
                a[0]--;
                a[3] += (byte)x;
                var b = new int[] { (byte)x, (sbyte)x };
                return a[0] * 101 + a[3] + b[0] * 11 + b[1];
            }
            public static int RightShift(int x)
            {
                var a = new uint[] { (uint)x, 0x80000000u };
                a[0] = (uint)((int)a[0] >> 2);
                a[1] >>= 2;
                return (int)(a[0] ^ a[1]);
            }
            public static int Bounds(int x)
            {
                int i = x & 3;
                var a = new int[i + 1];
                a[i] = x;
                return a[i] + a.Length;
            }
        }
        """, [int.MinValue, -257, -1, 0, 1, 127, 128, 255, 123456789, int.MaxValue], module =>
        {
            Assert.Empty(module.Body.OfType<ImportDeclaration>());
            var functions = Functions(module);
            var compound = functions["Compound"];
            Assert.Single(MemberCalls(compound, "of"));
            Assert.Contains(Nodes(compound).OfType<UpdateExpression>(), u => u.Operator == Operator.Increment);
            Assert.Contains(Nodes(compound).OfType<AssignmentExpression>(), a => a.Operator == Operator.AdditionAssignment);
            Assert.Single(MemberCalls(functions["Distinct"], "imul"));
            Assert.DoesNotContain(Nodes(functions["Distinct"]).OfType<UpdateExpression>(),
                u => u.Argument is MemberExpression);
        });

    [Fact]
    public Task CompoundDivisionRetainsItsOperandsAndSignedInterpretation() => CompareExports("""
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            public static int Signed(int x)
            {
                int[] a = [x, x];
                int n = (x & 2) + 1;
                a[0] /= n;
                a[1] %= n;
                return a[0] * 31 + a[1];
            }
            public static int Unsigned(int x)
            {
                uint[] a = [(uint)x, (uint)x];
                uint n = (uint)((x & 2) + 1);
                a[0] /= n;
                a[1] %= n;
                return (int)(a[0] * 31 + a[1]);
            }
            public static int Converted(int x)
            {
                uint[] a = [(uint)x];
                int[] b = [x];
                a[0] = (uint)((int)a[0] / 3);
                b[0] = (int)((uint)b[0] % 3u);
                return (int)a[0] * 31 + b[0];
            }
            public static int Nested(int x)
            {
                int[] a = [x];
                a[0] = a[0] / 3 + 1;
                return a[0];
            }
        }
        """, [int.MinValue, -129, -4, -3, -1, 0, 1, 3, 4, int.MaxValue], module =>
        {
            Assert.Empty(module.Body.OfType<ImportDeclaration>());
            var functions = Functions(module);
            foreach (var name in new[] { "Signed", "Unsigned" })
            {
                var assignments = Nodes(functions[name]).OfType<AssignmentExpression>()
                    .Where(a => a.Left is MemberExpression).Select(a => a.Operator);
                Assert.Equal([Operator.DivisionAssignment, Operator.RemainderAssignment], assignments);
            }
            Assert.DoesNotContain(Nodes(functions["Converted"]).OfType<AssignmentExpression>(),
                a => a.Operator is Operator.DivisionAssignment or Operator.RemainderAssignment);
        });

    [Fact]
    public Task StaticDataAndVariableElementsUseTheSameOrderedInitializer() => CompareExports("""
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            public static int Mixed(int x)
            {
                var a = new int[] { 0, -1, 2, 3, x, 0, x + 1, 0x11223344 };
                return a[0] ^ a[1] ^ a[2] ^ a[3] ^ a[4] ^ a[5] ^ a[6] ^ a[7];
            }
            public static int Small(int x)
            {
                var a = new short[] { -32768, 32767, 1234, -4 };
                var b = new ushort[] { 0, 65535, 42, 32768 };
                var c = new sbyte[] { -128, -1, 0, 127 };
                var d = new byte[] { 255, 128, 7, 16 };
                int i = x & 3;
                return (a[i] + b[i]) * 123 + c[i] - d[i];
            }
            public static int Fraction(int x)
            {
                var a = new float[] { 1.5f, -2.25f, 8.125f, -0.5f };
                var b = new double[] { 1.5, 0.125, -4.25, 0.75 };
                var c = new long[] { -1, 2, 4000000000, 3 };
                return (int)((a[x & 3] + b[x & 3]) * 8) ^ (int)c[x & 3];
            }
            public static int Sparse(int x)
            {
                var a = new int[50];
                a[4] = x;
                return a[4] + a[40];
            }
        }
        """, [-1, 0, 1, 2, 3, int.MaxValue], module =>
        {
            var functions = Functions(module);
            Assert.Single(MemberCalls(functions["Mixed"], "of"));
            Assert.Equal(4, MemberCalls(functions["Small"], "of").Count());
            Assert.Equal(3, MemberCalls(functions["Fraction"], "of").Count());
            Assert.Empty(MemberCalls(functions["Sparse"], "of"));
            Assert.Empty(Calls(module, "InitializeArray"));
        });

    [Fact]
    public async Task ExposedVectorsKeepTagsAndLengthAndIndexFailuresStayDistinct()
    {
        var result = Compile("""
            [SharpJs.Web.Chunk("array.js")]
            public static class Probe
            {
                private static bool IsIntegerArray(object o) => o is int[];
                public static bool Tagged(int x)
                {
                    var a = new int[] { x };
                    return IsIntegerArray(a) && a.Length == 1 && a[0] == x;
                }
                public static int Fetch(int x)
                {
                    var a = new int[x + 1];
                    return a[x] + a.Length;
                }
                public static double[] Doubles() => new double[] { -0.0, 1.5, -123.5, 3.0 };
                public static double[] Nan() => new double[] { 1, double.NaN, 2, 3 };
                public static long[] Wide() => new long[] { 1, 2, 3, 9007199254740993 };
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var functions = Functions(Parse(result, "array.js"));
        Assert.Single(Calls(functions["Tagged"], "CreateArray"));
        Assert.Empty(Calls(functions["Fetch"], "GetArrayElement"));
        Assert.Single(Calls(functions["Fetch"], "ThrowIndexOutOfRange"));
        Assert.Empty(Calls(functions["Doubles"], "InitializeArray"));
        Assert.Single(Calls(functions["Nan"], "InitializeArray"));
        Assert.Empty(Calls(functions["Wide"], "InitializeArray"));
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import * as a from "./array.js";
                for (const x of [-1, 0, 12, 2147483647]) assert.equal(a.Tagged(x), true);
                for (const x of [-2, 2147483647]) assert.throws(() => a.Fetch(x), { name: "System.OverflowException" });
                assert.throws(() => a.Fetch(-1), { name: "System.IndexOutOfRangeException" });
                assert.equal(a.Fetch(3), 4);
                assert.deepEqual([...a.Doubles()], [-0, 1.5, -123.5, 3]);
                assert.deepEqual([...a.Nan()], [1, NaN, 2, 3]);
                assert.deepEqual(a.Wide(), BigInt64Array.of(1n, 2n, 3n, 9007199254740993n));
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task UnsignedGuardsApplyOnlyToTheCheckedArrayAndStableIndex()
    {
        var result = Compile("""
            [SharpJs.Web.Chunk("guard.js")]
            public static class Guarded
            {
                public static int Fetch(int i)
                {
                    var values = new int[] { 10, 11 };
                    return (uint)i < (uint)values.Length ? values[i] : -1;
                }
                public static int Replace(int i, int value)
                {
                    var values = new int[2];
                    if ((uint)i < (uint)values.Length)
                    {
                        values[i] = value;
                        return values[i];
                    }
                    return 0;
                }
            }
            [SharpJs.Web.Chunk("unsafe.js")]
            public static class Unproven
            {
                public static int Other(int i)
                {
                    var a = new int[2];
                    var b = new int[1];
                    return (uint)i < (uint)a.Length ? b[i] : a[i];
                }
                public static int Changed(int i)
                {
                    var a = new int[2];
                    return (uint)i < (uint)a.Length ? a[++i] : -1;
                }
                public static int Signed(int i)
                {
                    var a = new int[2];
                    return i < a.Length ? a[i] : -1;
                }
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var js = Assert.Single(result.Files, f => f.RelativePath == "guard.js").Content;
        Assert.DoesNotContain("import ", js);
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import { Fetch, Replace } from "./guard.js";
                import { Changed, Other, Signed } from "./unsafe.js";
                for (const i of [-1, 0, 1, 2, 2147483647]) {
                  const valid = i === 0 || i === 1;
                  assert.equal(Fetch(i), valid ? 10 + i : -1);
                  assert.equal(Replace(i, -10), valid ? -10 : 0);
                }
                for (const run of [() => Other(1), () => Other(2), () => Changed(1), () => Signed(-1)])
                  assert.throws(run, { name: "System.IndexOutOfRangeException" });
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task BoundedLoopsUseTypedArrayAccessThroughLocalAliases()
    {
        var result = Compile("""
            [SharpJs.Web.Chunk("arrays.js")]
            public static class Arrays
            {
                public static int Sum(int x)
                {
                    var a = new int[3];
                    var alias = a;
                    for (int i = 0; i < alias.Length; i++) a[i] = x + i;
                    int sum = 0;
                    foreach (int n in a) sum += n;
                    return sum;
                }
                public static int Sign()
                {
                    var values = new uint[2];
                    values[1] = uint.MaxValue;
                    return (int)values[1];
                }
                public static int SignAt(int x)
                {
                    var values = new uint[2];
                    values[1] = uint.MaxValue;
                    return (int)values[x & 1];
                }
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var js = Assert.Single(result.Files, f => f.RelativePath == "arrays.js").Content;
        Assert.DoesNotContain("import ", js);
        Assert.Contains("new Int32Array(3)", js);
        Assert.Contains("function Sign() {\n  return -1;\n}", js);
        Assert.Contains("Uint32Array.of(0, -1)", js);
        Assert.Contains(".length", js);
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import { Sum, Sign, SignAt } from "./arrays.js";
                assert.equal(Sum(-2), -3);
                assert.equal(Sum(2147483647), -2147483648);
                assert.equal(Sign(), -1);
                assert.equal(SignAt(0), 0);
                assert.equal(SignAt(1), -1);
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task EscapedAliasesRetainIdentityAndInvalidStoresEvaluateBothOperands()
    {
        var result = Compile("""
            using System;
            [SharpJs.Web.Chunk("arrays.js")]
            public static class Arrays
            {
                public static int Trace;
                private static int Mark(int digit, int value)
                {
                    Trace = Trace * 10 + digit;
                    return value;
                }
                private static object Publish(int[] values) => values;
                public static int Run(int i)
                {
                    Trace = 0;
                    var a = new int[2];
                    var b = a;
                    object result = Publish(b);
                    a[Mark(1, i)] = Mark(2, i + 3);
                    if (!(result is int[])) return -1;
                    return b[Mark(3, i)];
                }
                public static int WrongLimit()
                {
                    var shortArray = new int[1];
                    var longArray = new int[2];
                    for (int i = 0; i < longArray.Length; i++) shortArray[i] = i;
                    return shortArray[0];
                }
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var js = Assert.Single(result.Files, f => f.RelativePath == "arrays.js").Content;
        Assert.Contains("CreateArray(Int32Array", js);
        Assert.Contains("SetArrayElement(", js);
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import * as a from "./arrays.js";
                assert.equal(a.Run(1), 4);
                assert.equal(a.Trace, 123);
                for (const i of [-1, 2]) {
                  assert.throws(() => a.Run(i), { name: "System.IndexOutOfRangeException" });
                  assert.equal(a.Trace, 12);
                }
                assert.throws(() => a.WrongLimit(), { name: "System.IndexOutOfRangeException" });
                """);
        }
        finally { dir.Delete(true); }
    }
}
