using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax;

public sealed class SpanTests : SyntaxTest
{
    [Fact]
    public Task StackAllocInitializer() => Check(
        """
        public static int Run(int x)
        {
            Span<int> s = stackalloc int[]
            {
                x,
                2,
                3
            };
            s[0] += s[2];
            return s[0];
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2, 3);
          array[0] += array[2];
          return array[0];
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task StackAllocLength() => Check(
        """
        public static int Run(int x)
        {
            Span<int> s = stackalloc int[x];
            s[^1] = x * 3;
            return s[x - 1];
        }
        """,
        """
        import { LocAllocSpan } from "./bcl/MemoryModule.js";
        import { GetSpanItemReference, GetSpanLength } from "./bcl/SpanModule.js";

        export function Run(x) {
          x |= 0;
          const value = LocAllocSpan(x, Int32Array);
          const reference = GetSpanItemReference(value, GetSpanLength(value) - 1 | 0);
          const value2 = x * 3 | 0;
          reference.set(value2);
          return GetSpanItemReference(value, x - 1 | 0).get();
        }

        """u8,
        [1, 2, 4, 8]);

    [Fact]
    public Task ArrayView() => Check(
        """
        public static int Run(int x)
        {
            int[] a = [x, 2];
            Span<int> s = a;
            s[0]++;
            return a[0];
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2);
          array[0]++;
          return array[0];
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task RangeView() => Check(
        """
        public static int Run(int x)
        {
            int[] a = [1, x, 3];
            Span<int> s = a.AsSpan()[1..^1];
            s[0] *= 3;
            return a[1];
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(1, x, 3);
          array[1] *= 3;
          return array[1];
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task ReadOnlyView() => Check(
        """
        public static int Run(int x)
        {
            int[] a = [x, 2];
            ReadOnlySpan<int> s = a;
            a[0]++;
            return s[0];
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2);
          array[0]++;
          return array[0];
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task RefForEach() => Check(
        """
        public static int Run(int x)
        {
            Span<int> a = stackalloc int[]
            {
                x,
                2
            };
            foreach (ref var n in a)
                n += x;
            return a[0] + a[1];
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2);
          for (let i = 0; i < 2; i++) {
            array[i] += x;
          }
          return array[0] + array[1] | 0;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task OverlappingCopy() => Check(
        """
        public static int Run(int x)
        {
            Span<int> s = stackalloc int[]
            {
                x,
                2,
                3
            };
            s[..2].CopyTo(s[1..]);
            return s[1] * 10 + s[2];
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2, 3);
          array.copyWithin(1, 0, 2);
          return array[1] * 10 + array[2] | 0;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task SliceAndFill() => Check(
        """
        public static int Run(int x)
        {
            Span<int> s = stackalloc int[]
            {
                x + 1,
                2,
                3
            };
            s.Slice(1, 2).Fill(x);
            return s[0] + s[1] + s[2];
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x + 1, 2, 3);
          array.fill(x, 1, 3);
          return array[0] + array[1] + array[2] | 0;
        }

        """u8,
        [-3, 0, 1, 4]);
}
