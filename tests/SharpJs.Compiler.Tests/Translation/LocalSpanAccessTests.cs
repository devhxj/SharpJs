using Acornima.Ast;
using SharpJs.Compiler.Tests.Infrastructure;
using Xunit;

namespace SharpJs.Compiler.Tests.Translation;

/// <summary>验证局部数值窗口的别名、重叠复制、地址与异常时机，并检查入口实际使用的依赖。</summary>
public sealed class LocalSpanAccessTests : TranslationTest
{
    private static readonly int[] Inputs = [int.MinValue, -257, -1, 0, 1, 2, 3, 4, 255, int.MaxValue];

    [Fact]
    public Task EmptyCopiesKeepSharedIdentityAndEvaluateTheDestination() => CompareExports("""
        using System;
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            private static int hits;
            private static int Position(int x) { hits++; return x; }
            public static int Local(int x)
            {
                int[] merged = [x++, ..Array.Empty<int>(), x++];
                return merged[0] + merged[1] * 3;
            }
            public static int Shared(int x)
            {
                var empty = Array.Empty<int>();
                int[] merged = [x, ..empty, x + 1];
                return ReferenceEquals(empty, Array.Empty<int>()) ? merged[1] : 0;
            }
            public static int Checked(int x)
            {
                hits = 0;
                var buffer = new int[] { 23, 42 };
                try
                {
                    ReadOnlySpan<int> source = Array.Empty<int>();
                    source.CopyTo(buffer.AsSpan().Slice(Position(x), 0));
                    return hits * 101 + buffer[0];
                }
                catch (ArgumentOutOfRangeException) { return hits * 101 + buffer[1]; }
            }
        }
        """, Inputs, module =>
        {
            var methods = Functions(module);
            Assert.Empty(Calls(methods["Local"], "Empty"));
            Assert.Empty(Calls(methods["Local"], "CopySpanTo"));
            Assert.Empty(MemberCalls(methods["Local"], "set"));
            Assert.Equal(2, Calls(methods["Shared"], "Empty").Count());
            Assert.Single(Calls(methods["Checked"], "Position"));
        });

    [Fact]
    public Task SameBufferCopiesAndSeparateTargetsRespectOffsetsAndOriginalAliases() => CompareExports("""
        using System;
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            public static int Copy(int x)
            {
                int[] a = [x, 3, 7, 11];
                int[] b = [23, 29, 31, 37, 41];
                Span<int> source = a;
                Span<int> target = b;
                source[..3].CopyTo(target[1..]);
                target.Slice(x & 1, 2).Clear();
                return b[0] * 11 + b[1] * 7 + b[2] * 5 + b[3] * 3 + b[4];
            }
            public static int Rebind(int x)
            {
                Span<int> s = stackalloc int[] { 2, x, 3, 17 };
                var before = s;
                s = s[1..];
                ref int first = ref s[0];
                s.CopyTo(before);
                first++;
                return before[0] + 13 * first + 31 * before[2];
            }
            public static int FromEnd(int x)
            {
                int[] a = [5, 7, 11, 13, x];
                Span<int> s = a.AsSpan(1);
                Index i = ^(1 + (x & 1));
                var r = 1..^1;
                s[i] = s[r][0];
                return a[2] * 61 + a[3] * 11 + a[4];
            }
            public static int ThroughLoop(int x)
            {
                byte[] a = [(byte)x, 255, 2, 0];
                Span<byte> s = a.AsSpan(1);
                foreach (ref byte cell in s) cell++;
                return a[0] + 7 * a[1] + 19 * a[2] + 31 * a[3];
            }
        }
        """, Inputs, module =>
        {
            var functions = Functions(module);
            Assert.Empty(module.Body.OfType<ImportDeclaration>());
            Assert.Single(MemberCalls(functions["Copy"], "set"));
            Assert.Single(MemberCalls(functions["Copy"], "fill"));
            Assert.Single(MemberCalls(functions["Rebind"], "copyWithin"));
            Assert.Empty(MemberCalls(functions["FromEnd"], "subarray"));
            Assert.Single(Nodes(functions["ThroughLoop"]).OfType<ForStatement>());
        });

    [Fact]
    public Task RejectedWindowsKeepInvalidEndpointsAndSideEffectsObservable() => CompareExports("""
        using System;
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            static int count;
            static int Observe(int x) { count++; return x; }
            static int Read(int[] a) => a[0];
            public static int Escaped(int x)
            {
                int[] a = [x, 4, 5];
                Span<int> s = a;
                s.Fill(8);
                return Read(a) + s[2];
            }
            public static int Index(int x)
            {
                int[] a = [x, 3, 7];
                Span<int> s = a;
                try { return s[new Index(x, true)]; }
                catch (ArgumentOutOfRangeException) { return -1; }
                catch (IndexOutOfRangeException) { return -2; }
            }
            public static int Range(int x)
            {
                int[] a = [x, 3, 7];
                Span<int> s = a;
                try { s[2..1].Fill(x); }
                catch (ArgumentOutOfRangeException) { return 101 + a[0]; }
                return -1;
            }
            public static int Empty(int x)
            {
                count = 0;
                int[] a = [x, 2];
                Span<int> s = a;
                s[1..1].Fill(Observe(x));
                return 10 * count + a[1];
            }
            public static int CheckedRead(int x)
            {
                Span<int> s = stackalloc int[] { 2, 5, 7, 11 };
                try { return s[1..3][x]; }
                catch (IndexOutOfRangeException) { return -1; }
            }
        }
        """, Inputs, module =>
        {
            var functions = Functions(module);
            Assert.Single(Calls(functions["Escaped"], "WritableSpan"));
            Assert.Single(Calls(functions["Range"], "SliceSpan"));
            Assert.Single(Calls(functions["Empty"], "Observe"));
            Assert.Single(Calls(functions["CheckedRead"], "ThrowIndexOutOfRange"));
        });

    [Fact]
    public Task StackAndVectorViewsUseNativeStorageAndSeparateCopies() => CompareExports("""
        using System;
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            public static int Stack(int x)
            {
                Span<int> a = stackalloc int[] { x, 2, x + 1 };
                ref int item = ref a[1];
                a[1] = a[0];
                item++;
                int sum = 0;
                foreach (int i in a) sum = sum * 31 + i;
                return sum;
            }
            public static int Snapshot(int x)
            {
                byte[] a = [0, (byte)x, 2, 3];
                Span<byte> s = a.AsSpan(1);
                ReadOnlySpan<byte> alias = s;
                var copy = s.ToArray();
                s[0]++;
                return 10000 * copy[0] + 100 * a[1] + alias[0];
            }
            public static int Overlap(int x)
            {
                int[] a = [x, 2, 3, x + 1];
                Span<int> s = a;
                s[..3].CopyTo(s[1..]);
                return a[0] * 103 + a[1] * 37 + a[2] * 13 + a[3];
            }
            public static int Reverse(int x)
            {
                uint[] a = [(uint)x, 7, 13, 42];
                Span<uint> s = a;
                for (int i = s.Length - 1; i > 0; i--) s[i] = s[i - 1];
                return (int)a[1] / 3 + (int)a[3];
            }
            public static int Fill(int x)
            {
                int[] a = [1, 2, 3, 4];
                Span<int> s = a;
                s.Slice(1, 2).Fill(x + 1);
                return 101 * a[0] + 13 * a[1] + a[2] + 37 * a[3];
            }
        }
        """, Inputs, module =>
        {
            Assert.Empty(module.Body.OfType<ImportDeclaration>());
            Assert.Empty(Nodes(module).OfType<ArrowFunctionExpression>());
            var functions = Functions(module);
            Assert.Single(MemberCalls(functions["Stack"], "of"));
            Assert.Single(MemberCalls(functions["Snapshot"], "slice"));
            Assert.Single(MemberCalls(functions["Overlap"], "copyWithin"));
            Assert.Single(MemberCalls(functions["Fill"], "fill"));
        });

    [Fact]
    public Task UnknownConsumersAndThrowingAddressCreationRetainRuntimeContracts() => CompareExports("""
        using System;
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            static int hits;
            static int Mark(int x) { hits++; return x; }
            static int Read(Span<int> view) => view[0] + view.Length;
            public static int Unknown(int x)
            {
                int[] a = [x, x + 1];
                Span<int> s = a;
                s[0]++;
                return Read(s);
            }
            public static int Short(int x)
            {
                Span<int> a = stackalloc int[] { x, 1 };
                try { a.CopyTo(a.Slice(1)); }
                catch (ArgumentException) { return a[0] + 101; }
                return -1;
            }
            public static int Bounds(int x)
            {
                hits = 0;
                int[] a = [11, 22];
                Span<int> s = a;
                try { s[x] = Mark(x); }
                catch (IndexOutOfRangeException) { return 100 + hits; }
                return 11 * a[0] + a[1] + hits;
            }
            public static int Offset(int x)
            {
                int[] a = [x, 5];
                try { return a.AsSpan(x).Length; }
                catch (ArgumentOutOfRangeException) { return 501; }
            }
            public static unsafe int Pointer(int x)
            {
                int* p = stackalloc int[2];
                p[0] = x;
                p[1] = 3;
                Span<int> s = new Span<int>(p, 2);
                p[0]++;
                return s[0] + p[1];
            }
        }
        """, Inputs, module =>
        {
            var functions = Functions(module);
            Assert.Single(Calls(functions["Unknown"], "WritableSpan"));
            Assert.Single(Calls(functions["Short"], "CopySpanTo"));
            Assert.Single(Calls(functions["Bounds"], "GetSpanItemReference"));
            Assert.Single(Calls(functions["Bounds"], "Mark"));
            Assert.Single(Calls(functions["Offset"], "WritableFrom"));
            Assert.Single(Calls(functions["Pointer"], "MemoryRelease"));
        });
}
