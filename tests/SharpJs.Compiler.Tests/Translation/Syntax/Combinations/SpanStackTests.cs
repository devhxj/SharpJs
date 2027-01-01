using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax;

public sealed class SpanStackTests : SyntaxTest
{
    [Fact]
    public Task SbyteOverlapRight() => Check(
        """
        public static int Run(int x)
        {
            Span<sbyte> s = stackalloc sbyte[]
            {
                (sbyte)x,
                (sbyte)2,
                (sbyte)3,
                (sbyte)(x + 1)
            };
            s[..3].CopyTo(s[1..]);
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int8Array.of(x, 2, 3, x + 1);
          array.copyWithin(1, 0, 3);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 31 + array[i] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task SbyteOverlapLeft() => Check(
        """
        public static int Run(int x)
        {
            Span<sbyte> s = stackalloc sbyte[]
            {
                (sbyte)x,
                (sbyte)2,
                (sbyte)3,
                (sbyte)(x + 1)
            };
            s[1..].CopyTo(s);
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int8Array.of(x, 2, 3, x + 1);
          array.copyWithin(0, 1, 4);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 31 + array[i] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task SbyteFill() => Check(
        """
        public static int Run(int x)
        {
            Span<sbyte> s = stackalloc sbyte[]
            {
                (sbyte)x,
                (sbyte)2,
                (sbyte)3,
                (sbyte)(x + 1)
            };
            s.Slice(1, 2).Fill((sbyte)x);
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int8Array.of(x, 2, 3, x + 1);
          array.fill(x << 24 >> 24, 1, 3);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 31 + array[i] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task SbyteByRef() => Check(
        """
        public static int Run(int x)
        {
            Span<sbyte> s = stackalloc sbyte[]
            {
                (sbyte)x,
                (sbyte)2,
                (sbyte)3,
                (sbyte)(x + 1)
            };
            foreach (ref var v in s)
                v++;
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int8Array.of(x, 2, 3, x + 1);
          for (let i = 0; i < 4; i++) {
            array[i]++;
          }
          let total = 0;
          for (let j = 0; j < 4; j++) {
            total = total * 31 + array[j] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task SbyteRange() => Check(
        """
        public static int Run(int x)
        {
            Span<sbyte> s = stackalloc sbyte[]
            {
                (sbyte)x,
                (sbyte)2,
                (sbyte)3,
                (sbyte)(x + 1)
            };
            Range r = 1..^1;
            s[r][0] = s[0];
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int8Array.of(x, 2, 3, x + 1);
          array[1] = array[0];
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 31 + array[i] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task SbyteReadonly() => Check(
        """
        public static int Run(int x)
        {
            Span<sbyte> s = stackalloc sbyte[]
            {
                (sbyte)x,
                (sbyte)2,
                (sbyte)3,
                (sbyte)(x + 1)
            };
            ReadOnlySpan<sbyte> view = s;
            s[0]++;
            return (int)view[0];
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int8Array.of(x, 2, 3, x + 1);
          array[0]++;
          return array[0];
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task SbyteIndex() => Check(
        """
        public static int Run(int x)
        {
            Span<sbyte> s = stackalloc sbyte[]
            {
                (sbyte)x,
                (sbyte)2,
                (sbyte)3,
                (sbyte)(x + 1)
            };
            Index i = ^(1 + (x & 1));
            s[i] = s[0];
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int8Array.of(x, 2, 3, x + 1);
          array[3 - (x & 1)] = array[0];
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 31 + array[i] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task SbyteSnapshot() => Check(
        """
        public static int Run(int x)
        {
            Span<sbyte> s = stackalloc sbyte[]
            {
                (sbyte)x,
                (sbyte)2,
                (sbyte)3,
                (sbyte)(x + 1)
            };
            var copy = s.ToArray();
            s[0]++;
            return (int)copy[0] * 10 + (int)s[0];
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int8Array.of(x, 2, 3, x + 1);
          const value = array.slice();
          array[0]++;
          return value[0] * 10 + array[0] | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task SbyteAlias() => Check(
        """
        public static int Run(int x)
        {
            Span<sbyte> s = stackalloc sbyte[]
            {
                (sbyte)x,
                (sbyte)2,
                (sbyte)3,
                (sbyte)(x + 1)
            };
            ref sbyte v = ref s[1];
            s[1] = s[0];
            v++;
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int8Array.of(x, 2, 3, x + 1);
          array[1] = array[0];
          array[1]++;
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 31 + array[i] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task SbyteReverseLoop() => Check(
        """
        public static int Run(int x)
        {
            Span<sbyte> s = stackalloc sbyte[]
            {
                (sbyte)x,
                (sbyte)2,
                (sbyte)3,
                (sbyte)(x + 1)
            };
            for (int i = s.Length - 1; i > 0; i--)
                s[i] = s[i - 1];
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int8Array.of(x, 2, 3, x + 1);
          for (let i = 3; i > 0; i--) {
            array[i] = array[i - 1];
          }
          let total = 0;
          for (let j = 0; j < 4; j++) {
            total = total * 31 + array[j] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task SbyteRebind() => Check(
        """
        public static int Run(int x)
        {
            Span<sbyte> s = stackalloc sbyte[]
            {
                (sbyte)x,
                (sbyte)2,
                (sbyte)3,
                (sbyte)(x + 1)
            };
            var old = s;
            s = s[1..];
            s[0] = old[0];
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int8Array.of(x, 2, 3, x + 1);
          array[1] = array[0];
          let total = 0;
          for (let i = 0; i < 3; i++) {
            total = total * 31 + array[i + 1] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ByteOverlapRight() => Check(
        """
        public static int Run(int x)
        {
            Span<byte> s = stackalloc byte[]
            {
                (byte)x,
                (byte)2,
                (byte)3,
                (byte)(x + 1)
            };
            s[..3].CopyTo(s[1..]);
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Uint8Array.of(x, 2, 3, x + 1);
          array.copyWithin(1, 0, 3);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 31 + array[i] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ByteOverlapLeft() => Check(
        """
        public static int Run(int x)
        {
            Span<byte> s = stackalloc byte[]
            {
                (byte)x,
                (byte)2,
                (byte)3,
                (byte)(x + 1)
            };
            s[1..].CopyTo(s);
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Uint8Array.of(x, 2, 3, x + 1);
          array.copyWithin(0, 1, 4);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 31 + array[i] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ByteFill() => Check(
        """
        public static int Run(int x)
        {
            Span<byte> s = stackalloc byte[]
            {
                (byte)x,
                (byte)2,
                (byte)3,
                (byte)(x + 1)
            };
            s.Slice(1, 2).Fill((byte)x);
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Uint8Array.of(x, 2, 3, x + 1);
          array.fill(x & 255, 1, 3);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 31 + array[i] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ByteByRef() => Check(
        """
        public static int Run(int x)
        {
            Span<byte> s = stackalloc byte[]
            {
                (byte)x,
                (byte)2,
                (byte)3,
                (byte)(x + 1)
            };
            foreach (ref var v in s)
                v++;
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Uint8Array.of(x, 2, 3, x + 1);
          for (let i = 0; i < 4; i++) {
            array[i]++;
          }
          let total = 0;
          for (let j = 0; j < 4; j++) {
            total = total * 31 + array[j] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ByteRange() => Check(
        """
        public static int Run(int x)
        {
            Span<byte> s = stackalloc byte[]
            {
                (byte)x,
                (byte)2,
                (byte)3,
                (byte)(x + 1)
            };
            Range r = 1..^1;
            s[r][0] = s[0];
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Uint8Array.of(x, 2, 3, x + 1);
          array[1] = array[0];
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 31 + array[i] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ByteReadonly() => Check(
        """
        public static int Run(int x)
        {
            Span<byte> s = stackalloc byte[]
            {
                (byte)x,
                (byte)2,
                (byte)3,
                (byte)(x + 1)
            };
            ReadOnlySpan<byte> view = s;
            s[0]++;
            return (int)view[0];
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Uint8Array.of(x, 2, 3, x + 1);
          array[0]++;
          return array[0];
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ByteIndex() => Check(
        """
        public static int Run(int x)
        {
            Span<byte> s = stackalloc byte[]
            {
                (byte)x,
                (byte)2,
                (byte)3,
                (byte)(x + 1)
            };
            Index i = ^(1 + (x & 1));
            s[i] = s[0];
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Uint8Array.of(x, 2, 3, x + 1);
          array[3 - (x & 1)] = array[0];
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 31 + array[i] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ByteSnapshot() => Check(
        """
        public static int Run(int x)
        {
            Span<byte> s = stackalloc byte[]
            {
                (byte)x,
                (byte)2,
                (byte)3,
                (byte)(x + 1)
            };
            var copy = s.ToArray();
            s[0]++;
            return (int)copy[0] * 10 + (int)s[0];
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Uint8Array.of(x, 2, 3, x + 1);
          const value = array.slice();
          array[0]++;
          return value[0] * 10 + array[0] | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ByteAlias() => Check(
        """
        public static int Run(int x)
        {
            Span<byte> s = stackalloc byte[]
            {
                (byte)x,
                (byte)2,
                (byte)3,
                (byte)(x + 1)
            };
            ref byte v = ref s[1];
            s[1] = s[0];
            v++;
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Uint8Array.of(x, 2, 3, x + 1);
          array[1] = array[0];
          array[1]++;
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 31 + array[i] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ByteReverseLoop() => Check(
        """
        public static int Run(int x)
        {
            Span<byte> s = stackalloc byte[]
            {
                (byte)x,
                (byte)2,
                (byte)3,
                (byte)(x + 1)
            };
            for (int i = s.Length - 1; i > 0; i--)
                s[i] = s[i - 1];
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Uint8Array.of(x, 2, 3, x + 1);
          for (let i = 3; i > 0; i--) {
            array[i] = array[i - 1];
          }
          let total = 0;
          for (let j = 0; j < 4; j++) {
            total = total * 31 + array[j] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ByteRebind() => Check(
        """
        public static int Run(int x)
        {
            Span<byte> s = stackalloc byte[]
            {
                (byte)x,
                (byte)2,
                (byte)3,
                (byte)(x + 1)
            };
            var old = s;
            s = s[1..];
            s[0] = old[0];
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Uint8Array.of(x, 2, 3, x + 1);
          array[1] = array[0];
          let total = 0;
          for (let i = 0; i < 3; i++) {
            total = total * 31 + array[i + 1] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ShortOverlapRight() => Check(
        """
        public static int Run(int x)
        {
            Span<short> s = stackalloc short[]
            {
                (short)x,
                (short)2,
                (short)3,
                (short)(x + 1)
            };
            s[..3].CopyTo(s[1..]);
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int16Array.of(x, 2, 3, x + 1);
          array.copyWithin(1, 0, 3);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 31 + array[i] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ShortOverlapLeft() => Check(
        """
        public static int Run(int x)
        {
            Span<short> s = stackalloc short[]
            {
                (short)x,
                (short)2,
                (short)3,
                (short)(x + 1)
            };
            s[1..].CopyTo(s);
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int16Array.of(x, 2, 3, x + 1);
          array.copyWithin(0, 1, 4);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 31 + array[i] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ShortFill() => Check(
        """
        public static int Run(int x)
        {
            Span<short> s = stackalloc short[]
            {
                (short)x,
                (short)2,
                (short)3,
                (short)(x + 1)
            };
            s.Slice(1, 2).Fill((short)x);
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int16Array.of(x, 2, 3, x + 1);
          array.fill(x << 16 >> 16, 1, 3);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 31 + array[i] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ShortByRef() => Check(
        """
        public static int Run(int x)
        {
            Span<short> s = stackalloc short[]
            {
                (short)x,
                (short)2,
                (short)3,
                (short)(x + 1)
            };
            foreach (ref var v in s)
                v++;
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int16Array.of(x, 2, 3, x + 1);
          for (let i = 0; i < 4; i++) {
            array[i]++;
          }
          let total = 0;
          for (let j = 0; j < 4; j++) {
            total = total * 31 + array[j] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ShortRange() => Check(
        """
        public static int Run(int x)
        {
            Span<short> s = stackalloc short[]
            {
                (short)x,
                (short)2,
                (short)3,
                (short)(x + 1)
            };
            Range r = 1..^1;
            s[r][0] = s[0];
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int16Array.of(x, 2, 3, x + 1);
          array[1] = array[0];
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 31 + array[i] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ShortReadonly() => Check(
        """
        public static int Run(int x)
        {
            Span<short> s = stackalloc short[]
            {
                (short)x,
                (short)2,
                (short)3,
                (short)(x + 1)
            };
            ReadOnlySpan<short> view = s;
            s[0]++;
            return (int)view[0];
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int16Array.of(x, 2, 3, x + 1);
          array[0]++;
          return array[0];
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ShortIndex() => Check(
        """
        public static int Run(int x)
        {
            Span<short> s = stackalloc short[]
            {
                (short)x,
                (short)2,
                (short)3,
                (short)(x + 1)
            };
            Index i = ^(1 + (x & 1));
            s[i] = s[0];
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int16Array.of(x, 2, 3, x + 1);
          array[3 - (x & 1)] = array[0];
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 31 + array[i] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ShortSnapshot() => Check(
        """
        public static int Run(int x)
        {
            Span<short> s = stackalloc short[]
            {
                (short)x,
                (short)2,
                (short)3,
                (short)(x + 1)
            };
            var copy = s.ToArray();
            s[0]++;
            return (int)copy[0] * 10 + (int)s[0];
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int16Array.of(x, 2, 3, x + 1);
          const value = array.slice();
          array[0]++;
          return value[0] * 10 + array[0] | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ShortAlias() => Check(
        """
        public static int Run(int x)
        {
            Span<short> s = stackalloc short[]
            {
                (short)x,
                (short)2,
                (short)3,
                (short)(x + 1)
            };
            ref short v = ref s[1];
            s[1] = s[0];
            v++;
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int16Array.of(x, 2, 3, x + 1);
          array[1] = array[0];
          array[1]++;
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 31 + array[i] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ShortReverseLoop() => Check(
        """
        public static int Run(int x)
        {
            Span<short> s = stackalloc short[]
            {
                (short)x,
                (short)2,
                (short)3,
                (short)(x + 1)
            };
            for (int i = s.Length - 1; i > 0; i--)
                s[i] = s[i - 1];
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int16Array.of(x, 2, 3, x + 1);
          for (let i = 3; i > 0; i--) {
            array[i] = array[i - 1];
          }
          let total = 0;
          for (let j = 0; j < 4; j++) {
            total = total * 31 + array[j] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ShortRebind() => Check(
        """
        public static int Run(int x)
        {
            Span<short> s = stackalloc short[]
            {
                (short)x,
                (short)2,
                (short)3,
                (short)(x + 1)
            };
            var old = s;
            s = s[1..];
            s[0] = old[0];
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int16Array.of(x, 2, 3, x + 1);
          array[1] = array[0];
          let total = 0;
          for (let i = 0; i < 3; i++) {
            total = total * 31 + array[i + 1] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UshortOverlapRight() => Check(
        """
        public static int Run(int x)
        {
            Span<ushort> s = stackalloc ushort[]
            {
                (ushort)x,
                (ushort)2,
                (ushort)3,
                (ushort)(x + 1)
            };
            s[..3].CopyTo(s[1..]);
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Uint16Array.of(x, 2, 3, x + 1);
          array.copyWithin(1, 0, 3);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 31 + array[i] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UshortOverlapLeft() => Check(
        """
        public static int Run(int x)
        {
            Span<ushort> s = stackalloc ushort[]
            {
                (ushort)x,
                (ushort)2,
                (ushort)3,
                (ushort)(x + 1)
            };
            s[1..].CopyTo(s);
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Uint16Array.of(x, 2, 3, x + 1);
          array.copyWithin(0, 1, 4);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 31 + array[i] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UshortFill() => Check(
        """
        public static int Run(int x)
        {
            Span<ushort> s = stackalloc ushort[]
            {
                (ushort)x,
                (ushort)2,
                (ushort)3,
                (ushort)(x + 1)
            };
            s.Slice(1, 2).Fill((ushort)x);
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Uint16Array.of(x, 2, 3, x + 1);
          array.fill(x & 65535, 1, 3);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 31 + array[i] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UshortByRef() => Check(
        """
        public static int Run(int x)
        {
            Span<ushort> s = stackalloc ushort[]
            {
                (ushort)x,
                (ushort)2,
                (ushort)3,
                (ushort)(x + 1)
            };
            foreach (ref var v in s)
                v++;
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Uint16Array.of(x, 2, 3, x + 1);
          for (let i = 0; i < 4; i++) {
            array[i]++;
          }
          let total = 0;
          for (let j = 0; j < 4; j++) {
            total = total * 31 + array[j] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UshortRange() => Check(
        """
        public static int Run(int x)
        {
            Span<ushort> s = stackalloc ushort[]
            {
                (ushort)x,
                (ushort)2,
                (ushort)3,
                (ushort)(x + 1)
            };
            Range r = 1..^1;
            s[r][0] = s[0];
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Uint16Array.of(x, 2, 3, x + 1);
          array[1] = array[0];
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 31 + array[i] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UshortReadonly() => Check(
        """
        public static int Run(int x)
        {
            Span<ushort> s = stackalloc ushort[]
            {
                (ushort)x,
                (ushort)2,
                (ushort)3,
                (ushort)(x + 1)
            };
            ReadOnlySpan<ushort> view = s;
            s[0]++;
            return (int)view[0];
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Uint16Array.of(x, 2, 3, x + 1);
          array[0]++;
          return array[0];
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UshortIndex() => Check(
        """
        public static int Run(int x)
        {
            Span<ushort> s = stackalloc ushort[]
            {
                (ushort)x,
                (ushort)2,
                (ushort)3,
                (ushort)(x + 1)
            };
            Index i = ^(1 + (x & 1));
            s[i] = s[0];
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Uint16Array.of(x, 2, 3, x + 1);
          array[3 - (x & 1)] = array[0];
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 31 + array[i] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UshortSnapshot() => Check(
        """
        public static int Run(int x)
        {
            Span<ushort> s = stackalloc ushort[]
            {
                (ushort)x,
                (ushort)2,
                (ushort)3,
                (ushort)(x + 1)
            };
            var copy = s.ToArray();
            s[0]++;
            return (int)copy[0] * 10 + (int)s[0];
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Uint16Array.of(x, 2, 3, x + 1);
          const value = array.slice();
          array[0]++;
          return value[0] * 10 + array[0] | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UshortAlias() => Check(
        """
        public static int Run(int x)
        {
            Span<ushort> s = stackalloc ushort[]
            {
                (ushort)x,
                (ushort)2,
                (ushort)3,
                (ushort)(x + 1)
            };
            ref ushort v = ref s[1];
            s[1] = s[0];
            v++;
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Uint16Array.of(x, 2, 3, x + 1);
          array[1] = array[0];
          array[1]++;
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 31 + array[i] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UshortReverseLoop() => Check(
        """
        public static int Run(int x)
        {
            Span<ushort> s = stackalloc ushort[]
            {
                (ushort)x,
                (ushort)2,
                (ushort)3,
                (ushort)(x + 1)
            };
            for (int i = s.Length - 1; i > 0; i--)
                s[i] = s[i - 1];
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Uint16Array.of(x, 2, 3, x + 1);
          for (let i = 3; i > 0; i--) {
            array[i] = array[i - 1];
          }
          let total = 0;
          for (let j = 0; j < 4; j++) {
            total = total * 31 + array[j] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UshortRebind() => Check(
        """
        public static int Run(int x)
        {
            Span<ushort> s = stackalloc ushort[]
            {
                (ushort)x,
                (ushort)2,
                (ushort)3,
                (ushort)(x + 1)
            };
            var old = s;
            s = s[1..];
            s[0] = old[0];
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Uint16Array.of(x, 2, 3, x + 1);
          array[1] = array[0];
          let total = 0;
          for (let i = 0; i < 3; i++) {
            total = total * 31 + array[i + 1] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task CharOverlapRight() => Check(
        """
        public static int Run(int x)
        {
            Span<char> s = stackalloc char[]
            {
                (char)x,
                (char)2,
                (char)3,
                (char)(x + 1)
            };
            s[..3].CopyTo(s[1..]);
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Uint16Array.of(x, 2, 3, x + 1);
          array.copyWithin(1, 0, 3);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 31 + array[i] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task CharOverlapLeft() => Check(
        """
        public static int Run(int x)
        {
            Span<char> s = stackalloc char[]
            {
                (char)x,
                (char)2,
                (char)3,
                (char)(x + 1)
            };
            s[1..].CopyTo(s);
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Uint16Array.of(x, 2, 3, x + 1);
          array.copyWithin(0, 1, 4);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 31 + array[i] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task CharFill() => Check(
        """
        public static int Run(int x)
        {
            Span<char> s = stackalloc char[]
            {
                (char)x,
                (char)2,
                (char)3,
                (char)(x + 1)
            };
            s.Slice(1, 2).Fill((char)x);
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Uint16Array.of(x, 2, 3, x + 1);
          array.fill(x & 65535, 1, 3);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 31 + array[i] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task CharByRef() => Check(
        """
        public static int Run(int x)
        {
            Span<char> s = stackalloc char[]
            {
                (char)x,
                (char)2,
                (char)3,
                (char)(x + 1)
            };
            foreach (ref var v in s)
                v++;
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Uint16Array.of(x, 2, 3, x + 1);
          for (let i = 0; i < 4; i++) {
            array[i]++;
          }
          let total = 0;
          for (let j = 0; j < 4; j++) {
            total = total * 31 + array[j] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task CharRange() => Check(
        """
        public static int Run(int x)
        {
            Span<char> s = stackalloc char[]
            {
                (char)x,
                (char)2,
                (char)3,
                (char)(x + 1)
            };
            Range r = 1..^1;
            s[r][0] = s[0];
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Uint16Array.of(x, 2, 3, x + 1);
          array[1] = array[0];
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 31 + array[i] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task CharReadonly() => Check(
        """
        public static int Run(int x)
        {
            Span<char> s = stackalloc char[]
            {
                (char)x,
                (char)2,
                (char)3,
                (char)(x + 1)
            };
            ReadOnlySpan<char> view = s;
            s[0]++;
            return (int)view[0];
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Uint16Array.of(x, 2, 3, x + 1);
          array[0]++;
          return array[0];
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task CharIndex() => Check(
        """
        public static int Run(int x)
        {
            Span<char> s = stackalloc char[]
            {
                (char)x,
                (char)2,
                (char)3,
                (char)(x + 1)
            };
            Index i = ^(1 + (x & 1));
            s[i] = s[0];
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Uint16Array.of(x, 2, 3, x + 1);
          array[3 - (x & 1)] = array[0];
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 31 + array[i] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task CharSnapshot() => Check(
        """
        public static int Run(int x)
        {
            Span<char> s = stackalloc char[]
            {
                (char)x,
                (char)2,
                (char)3,
                (char)(x + 1)
            };
            var copy = s.ToArray();
            s[0]++;
            return (int)copy[0] * 10 + (int)s[0];
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Uint16Array.of(x, 2, 3, x + 1);
          const value = array.slice();
          array[0]++;
          return value[0] * 10 + array[0] | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task CharAlias() => Check(
        """
        public static int Run(int x)
        {
            Span<char> s = stackalloc char[]
            {
                (char)x,
                (char)2,
                (char)3,
                (char)(x + 1)
            };
            ref char v = ref s[1];
            s[1] = s[0];
            v++;
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Uint16Array.of(x, 2, 3, x + 1);
          array[1] = array[0];
          array[1]++;
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 31 + array[i] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task CharReverseLoop() => Check(
        """
        public static int Run(int x)
        {
            Span<char> s = stackalloc char[]
            {
                (char)x,
                (char)2,
                (char)3,
                (char)(x + 1)
            };
            for (int i = s.Length - 1; i > 0; i--)
                s[i] = s[i - 1];
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Uint16Array.of(x, 2, 3, x + 1);
          for (let i = 3; i > 0; i--) {
            array[i] = array[i - 1];
          }
          let total = 0;
          for (let j = 0; j < 4; j++) {
            total = total * 31 + array[j] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task CharRebind() => Check(
        """
        public static int Run(int x)
        {
            Span<char> s = stackalloc char[]
            {
                (char)x,
                (char)2,
                (char)3,
                (char)(x + 1)
            };
            var old = s;
            s = s[1..];
            s[0] = old[0];
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Uint16Array.of(x, 2, 3, x + 1);
          array[1] = array[0];
          let total = 0;
          for (let i = 0; i < 3; i++) {
            total = total * 31 + array[i + 1] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IntOverlapRight() => Check(
        """
        public static int Run(int x)
        {
            Span<int> s = stackalloc int[]
            {
                (int)x,
                (int)2,
                (int)3,
                (int)(x + 1)
            };
            s[..3].CopyTo(s[1..]);
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2, 3, x + 1);
          array.copyWithin(1, 0, 3);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 31 + array[i] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IntOverlapLeft() => Check(
        """
        public static int Run(int x)
        {
            Span<int> s = stackalloc int[]
            {
                (int)x,
                (int)2,
                (int)3,
                (int)(x + 1)
            };
            s[1..].CopyTo(s);
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2, 3, x + 1);
          array.copyWithin(0, 1, 4);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 31 + array[i] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IntFill() => Check(
        """
        public static int Run(int x)
        {
            Span<int> s = stackalloc int[]
            {
                (int)x,
                (int)2,
                (int)3,
                (int)(x + 1)
            };
            s.Slice(1, 2).Fill((int)x);
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2, 3, x + 1);
          array.fill(x, 1, 3);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 31 + array[i] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IntByRef() => Check(
        """
        public static int Run(int x)
        {
            Span<int> s = stackalloc int[]
            {
                (int)x,
                (int)2,
                (int)3,
                (int)(x + 1)
            };
            foreach (ref var v in s)
                v++;
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2, 3, x + 1);
          for (let i = 0; i < 4; i++) {
            array[i]++;
          }
          let total = 0;
          for (let j = 0; j < 4; j++) {
            total = total * 31 + array[j] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IntRange() => Check(
        """
        public static int Run(int x)
        {
            Span<int> s = stackalloc int[]
            {
                (int)x,
                (int)2,
                (int)3,
                (int)(x + 1)
            };
            Range r = 1..^1;
            s[r][0] = s[0];
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2, 3, x + 1);
          array[1] = array[0];
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 31 + array[i] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IntReadonly() => Check(
        """
        public static int Run(int x)
        {
            Span<int> s = stackalloc int[]
            {
                (int)x,
                (int)2,
                (int)3,
                (int)(x + 1)
            };
            ReadOnlySpan<int> view = s;
            s[0]++;
            return (int)view[0];
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2, 3, x + 1);
          array[0]++;
          return array[0];
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IntIndex() => Check(
        """
        public static int Run(int x)
        {
            Span<int> s = stackalloc int[]
            {
                (int)x,
                (int)2,
                (int)3,
                (int)(x + 1)
            };
            Index i = ^(1 + (x & 1));
            s[i] = s[0];
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2, 3, x + 1);
          array[3 - (x & 1)] = array[0];
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 31 + array[i] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IntSnapshot() => Check(
        """
        public static int Run(int x)
        {
            Span<int> s = stackalloc int[]
            {
                (int)x,
                (int)2,
                (int)3,
                (int)(x + 1)
            };
            var copy = s.ToArray();
            s[0]++;
            return (int)copy[0] * 10 + (int)s[0];
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2, 3, x + 1);
          const value = array.slice();
          array[0]++;
          return value[0] * 10 + array[0] | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IntAlias() => Check(
        """
        public static int Run(int x)
        {
            Span<int> s = stackalloc int[]
            {
                (int)x,
                (int)2,
                (int)3,
                (int)(x + 1)
            };
            ref int v = ref s[1];
            s[1] = s[0];
            v++;
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2, 3, x + 1);
          array[1] = array[0];
          array[1]++;
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 31 + array[i] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IntReverseLoop() => Check(
        """
        public static int Run(int x)
        {
            Span<int> s = stackalloc int[]
            {
                (int)x,
                (int)2,
                (int)3,
                (int)(x + 1)
            };
            for (int i = s.Length - 1; i > 0; i--)
                s[i] = s[i - 1];
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2, 3, x + 1);
          for (let i = 3; i > 0; i--) {
            array[i] = array[i - 1];
          }
          let total = 0;
          for (let j = 0; j < 4; j++) {
            total = total * 31 + array[j] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IntRebind() => Check(
        """
        public static int Run(int x)
        {
            Span<int> s = stackalloc int[]
            {
                (int)x,
                (int)2,
                (int)3,
                (int)(x + 1)
            };
            var old = s;
            s = s[1..];
            s[0] = old[0];
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2, 3, x + 1);
          array[1] = array[0];
          let total = 0;
          for (let i = 0; i < 3; i++) {
            total = total * 31 + array[i + 1] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UintOverlapRight() => Check(
        """
        public static int Run(int x)
        {
            Span<uint> s = stackalloc uint[]
            {
                (uint)x,
                (uint)2,
                (uint)3,
                (uint)(x + 1)
            };
            s[..3].CopyTo(s[1..]);
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Uint32Array.of(x, 2, 3, x + 1);
          array.copyWithin(1, 0, 3);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 31 + array[i] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UintOverlapLeft() => Check(
        """
        public static int Run(int x)
        {
            Span<uint> s = stackalloc uint[]
            {
                (uint)x,
                (uint)2,
                (uint)3,
                (uint)(x + 1)
            };
            s[1..].CopyTo(s);
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Uint32Array.of(x, 2, 3, x + 1);
          array.copyWithin(0, 1, 4);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 31 + array[i] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UintFill() => Check(
        """
        public static int Run(int x)
        {
            Span<uint> s = stackalloc uint[]
            {
                (uint)x,
                (uint)2,
                (uint)3,
                (uint)(x + 1)
            };
            s.Slice(1, 2).Fill((uint)x);
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Uint32Array.of(x, 2, 3, x + 1);
          array.fill(x, 1, 3);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 31 + array[i] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UintByRef() => Check(
        """
        public static int Run(int x)
        {
            Span<uint> s = stackalloc uint[]
            {
                (uint)x,
                (uint)2,
                (uint)3,
                (uint)(x + 1)
            };
            foreach (ref var v in s)
                v++;
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Uint32Array.of(x, 2, 3, x + 1);
          for (let i = 0; i < 4; i++) {
            array[i]++;
          }
          let total = 0;
          for (let j = 0; j < 4; j++) {
            total = total * 31 + array[j] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UintRange() => Check(
        """
        public static int Run(int x)
        {
            Span<uint> s = stackalloc uint[]
            {
                (uint)x,
                (uint)2,
                (uint)3,
                (uint)(x + 1)
            };
            Range r = 1..^1;
            s[r][0] = s[0];
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Uint32Array.of(x, 2, 3, x + 1);
          array[1] = array[0];
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 31 + array[i] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UintReadonly() => Check(
        """
        public static int Run(int x)
        {
            Span<uint> s = stackalloc uint[]
            {
                (uint)x,
                (uint)2,
                (uint)3,
                (uint)(x + 1)
            };
            ReadOnlySpan<uint> view = s;
            s[0]++;
            return (int)view[0];
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Uint32Array.of(x, 2, 3, x + 1);
          array[0]++;
          return array[0] | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UintIndex() => Check(
        """
        public static int Run(int x)
        {
            Span<uint> s = stackalloc uint[]
            {
                (uint)x,
                (uint)2,
                (uint)3,
                (uint)(x + 1)
            };
            Index i = ^(1 + (x & 1));
            s[i] = s[0];
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Uint32Array.of(x, 2, 3, x + 1);
          array[3 - (x & 1)] = array[0];
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 31 + array[i] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UintSnapshot() => Check(
        """
        public static int Run(int x)
        {
            Span<uint> s = stackalloc uint[]
            {
                (uint)x,
                (uint)2,
                (uint)3,
                (uint)(x + 1)
            };
            var copy = s.ToArray();
            s[0]++;
            return (int)copy[0] * 10 + (int)s[0];
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Uint32Array.of(x, 2, 3, x + 1);
          const value = array.slice();
          array[0]++;
          return value[0] * 10 + array[0] | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UintAlias() => Check(
        """
        public static int Run(int x)
        {
            Span<uint> s = stackalloc uint[]
            {
                (uint)x,
                (uint)2,
                (uint)3,
                (uint)(x + 1)
            };
            ref uint v = ref s[1];
            s[1] = s[0];
            v++;
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Uint32Array.of(x, 2, 3, x + 1);
          array[1] = array[0];
          array[1]++;
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 31 + array[i] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UintReverseLoop() => Check(
        """
        public static int Run(int x)
        {
            Span<uint> s = stackalloc uint[]
            {
                (uint)x,
                (uint)2,
                (uint)3,
                (uint)(x + 1)
            };
            for (int i = s.Length - 1; i > 0; i--)
                s[i] = s[i - 1];
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Uint32Array.of(x, 2, 3, x + 1);
          for (let i = 3; i > 0; i--) {
            array[i] = array[i - 1];
          }
          let total = 0;
          for (let j = 0; j < 4; j++) {
            total = total * 31 + array[j] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UintRebind() => Check(
        """
        public static int Run(int x)
        {
            Span<uint> s = stackalloc uint[]
            {
                (uint)x,
                (uint)2,
                (uint)3,
                (uint)(x + 1)
            };
            var old = s;
            s = s[1..];
            s[0] = old[0];
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Uint32Array.of(x, 2, 3, x + 1);
          array[1] = array[0];
          let total = 0;
          for (let i = 0; i < 3; i++) {
            total = total * 31 + array[i + 1] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LongOverlapRight() => Check(
        """
        public static int Run(int x)
        {
            Span<long> s = stackalloc long[]
            {
                (long)x,
                (long)2,
                (long)3,
                (long)(x + 1)
            };
            s[..3].CopyTo(s[1..]);
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = BigInt64Array.of(BigInt(x), 2n, 3n, BigInt(x + 1 | 0));
          array.copyWithin(1, 0, 3);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 31 + Number(BigInt.asIntN(32, array[i])) | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LongOverlapLeft() => Check(
        """
        public static int Run(int x)
        {
            Span<long> s = stackalloc long[]
            {
                (long)x,
                (long)2,
                (long)3,
                (long)(x + 1)
            };
            s[1..].CopyTo(s);
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = BigInt64Array.of(BigInt(x), 2n, 3n, BigInt(x + 1 | 0));
          array.copyWithin(0, 1, 4);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 31 + Number(BigInt.asIntN(32, array[i])) | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LongFill() => Check(
        """
        public static int Run(int x)
        {
            Span<long> s = stackalloc long[]
            {
                (long)x,
                (long)2,
                (long)3,
                (long)(x + 1)
            };
            s.Slice(1, 2).Fill((long)x);
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = BigInt64Array.of(BigInt(x), 2n, 3n, BigInt(x + 1 | 0));
          array.fill(BigInt(x), 1, 3);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 31 + Number(BigInt.asIntN(32, array[i])) | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LongByRef() => Check(
        """
        public static int Run(int x)
        {
            Span<long> s = stackalloc long[]
            {
                (long)x,
                (long)2,
                (long)3,
                (long)(x + 1)
            };
            foreach (ref var v in s)
                v++;
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = BigInt64Array.of(BigInt(x), 2n, 3n, BigInt(x + 1 | 0));
          for (let i = 0; i < 4; i++) {
            array[i]++;
          }
          let total = 0;
          for (let j = 0; j < 4; j++) {
            total = total * 31 + Number(BigInt.asIntN(32, array[j])) | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LongRange() => Check(
        """
        public static int Run(int x)
        {
            Span<long> s = stackalloc long[]
            {
                (long)x,
                (long)2,
                (long)3,
                (long)(x + 1)
            };
            Range r = 1..^1;
            s[r][0] = s[0];
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = BigInt64Array.of(BigInt(x), 2n, 3n, BigInt(x + 1 | 0));
          array[1] = array[0];
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 31 + Number(BigInt.asIntN(32, array[i])) | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LongReadonly() => Check(
        """
        public static int Run(int x)
        {
            Span<long> s = stackalloc long[]
            {
                (long)x,
                (long)2,
                (long)3,
                (long)(x + 1)
            };
            ReadOnlySpan<long> view = s;
            s[0]++;
            return (int)view[0];
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = BigInt64Array.of(BigInt(x), 2n, 3n, BigInt(x + 1 | 0));
          array[0]++;
          return Number(BigInt.asIntN(32, array[0]));
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LongIndex() => Check(
        """
        public static int Run(int x)
        {
            Span<long> s = stackalloc long[]
            {
                (long)x,
                (long)2,
                (long)3,
                (long)(x + 1)
            };
            Index i = ^(1 + (x & 1));
            s[i] = s[0];
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = BigInt64Array.of(BigInt(x), 2n, 3n, BigInt(x + 1 | 0));
          array[3 - (x & 1)] = array[0];
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 31 + Number(BigInt.asIntN(32, array[i])) | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LongSnapshot() => Check(
        """
        public static int Run(int x)
        {
            Span<long> s = stackalloc long[]
            {
                (long)x,
                (long)2,
                (long)3,
                (long)(x + 1)
            };
            var copy = s.ToArray();
            s[0]++;
            return (int)copy[0] * 10 + (int)s[0];
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = BigInt64Array.of(BigInt(x), 2n, 3n, BigInt(x + 1 | 0));
          const value = array.slice();
          array[0]++;
          return Number(BigInt.asIntN(32, value[0])) * 10 + Number(BigInt.asIntN(32, array[0])) | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LongAlias() => Check(
        """
        public static int Run(int x)
        {
            Span<long> s = stackalloc long[]
            {
                (long)x,
                (long)2,
                (long)3,
                (long)(x + 1)
            };
            ref long v = ref s[1];
            s[1] = s[0];
            v++;
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = BigInt64Array.of(BigInt(x), 2n, 3n, BigInt(x + 1 | 0));
          array[1] = array[0];
          array[1]++;
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 31 + Number(BigInt.asIntN(32, array[i])) | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LongReverseLoop() => Check(
        """
        public static int Run(int x)
        {
            Span<long> s = stackalloc long[]
            {
                (long)x,
                (long)2,
                (long)3,
                (long)(x + 1)
            };
            for (int i = s.Length - 1; i > 0; i--)
                s[i] = s[i - 1];
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = BigInt64Array.of(BigInt(x), 2n, 3n, BigInt(x + 1 | 0));
          for (let i = 3; i > 0; i--) {
            array[i] = array[i - 1];
          }
          let total = 0;
          for (let j = 0; j < 4; j++) {
            total = total * 31 + Number(BigInt.asIntN(32, array[j])) | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LongRebind() => Check(
        """
        public static int Run(int x)
        {
            Span<long> s = stackalloc long[]
            {
                (long)x,
                (long)2,
                (long)3,
                (long)(x + 1)
            };
            var old = s;
            s = s[1..];
            s[0] = old[0];
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = BigInt64Array.of(BigInt(x), 2n, 3n, BigInt(x + 1 | 0));
          array[1] = array[0];
          let total = 0;
          for (let i = 0; i < 3; i++) {
            total = total * 31 + Number(BigInt.asIntN(32, array[i + 1])) | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UlongOverlapRight() => Check(
        """
        public static int Run(int x)
        {
            Span<ulong> s = stackalloc ulong[]
            {
                (ulong)x,
                (ulong)2,
                (ulong)3,
                (ulong)(x + 1)
            };
            s[..3].CopyTo(s[1..]);
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = BigUint64Array.of(BigInt(x), 2n, 3n, BigInt(x + 1 | 0));
          array.copyWithin(1, 0, 3);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 31 + Number(BigInt.asIntN(32, array[i])) | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UlongOverlapLeft() => Check(
        """
        public static int Run(int x)
        {
            Span<ulong> s = stackalloc ulong[]
            {
                (ulong)x,
                (ulong)2,
                (ulong)3,
                (ulong)(x + 1)
            };
            s[1..].CopyTo(s);
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = BigUint64Array.of(BigInt(x), 2n, 3n, BigInt(x + 1 | 0));
          array.copyWithin(0, 1, 4);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 31 + Number(BigInt.asIntN(32, array[i])) | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UlongFill() => Check(
        """
        public static int Run(int x)
        {
            Span<ulong> s = stackalloc ulong[]
            {
                (ulong)x,
                (ulong)2,
                (ulong)3,
                (ulong)(x + 1)
            };
            s.Slice(1, 2).Fill((ulong)x);
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = BigUint64Array.of(BigInt(x), 2n, 3n, BigInt(x + 1 | 0));
          array.fill(BigInt(x), 1, 3);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 31 + Number(BigInt.asIntN(32, array[i])) | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UlongByRef() => Check(
        """
        public static int Run(int x)
        {
            Span<ulong> s = stackalloc ulong[]
            {
                (ulong)x,
                (ulong)2,
                (ulong)3,
                (ulong)(x + 1)
            };
            foreach (ref var v in s)
                v++;
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = BigUint64Array.of(BigInt(x), 2n, 3n, BigInt(x + 1 | 0));
          for (let i = 0; i < 4; i++) {
            array[i]++;
          }
          let total = 0;
          for (let j = 0; j < 4; j++) {
            total = total * 31 + Number(BigInt.asIntN(32, array[j])) | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UlongRange() => Check(
        """
        public static int Run(int x)
        {
            Span<ulong> s = stackalloc ulong[]
            {
                (ulong)x,
                (ulong)2,
                (ulong)3,
                (ulong)(x + 1)
            };
            Range r = 1..^1;
            s[r][0] = s[0];
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = BigUint64Array.of(BigInt(x), 2n, 3n, BigInt(x + 1 | 0));
          array[1] = array[0];
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 31 + Number(BigInt.asIntN(32, array[i])) | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UlongReadonly() => Check(
        """
        public static int Run(int x)
        {
            Span<ulong> s = stackalloc ulong[]
            {
                (ulong)x,
                (ulong)2,
                (ulong)3,
                (ulong)(x + 1)
            };
            ReadOnlySpan<ulong> view = s;
            s[0]++;
            return (int)view[0];
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = BigUint64Array.of(BigInt(x), 2n, 3n, BigInt(x + 1 | 0));
          array[0]++;
          return Number(BigInt.asIntN(32, array[0]));
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UlongIndex() => Check(
        """
        public static int Run(int x)
        {
            Span<ulong> s = stackalloc ulong[]
            {
                (ulong)x,
                (ulong)2,
                (ulong)3,
                (ulong)(x + 1)
            };
            Index i = ^(1 + (x & 1));
            s[i] = s[0];
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = BigUint64Array.of(BigInt(x), 2n, 3n, BigInt(x + 1 | 0));
          array[3 - (x & 1)] = array[0];
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 31 + Number(BigInt.asIntN(32, array[i])) | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UlongSnapshot() => Check(
        """
        public static int Run(int x)
        {
            Span<ulong> s = stackalloc ulong[]
            {
                (ulong)x,
                (ulong)2,
                (ulong)3,
                (ulong)(x + 1)
            };
            var copy = s.ToArray();
            s[0]++;
            return (int)copy[0] * 10 + (int)s[0];
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = BigUint64Array.of(BigInt(x), 2n, 3n, BigInt(x + 1 | 0));
          const value = array.slice();
          array[0]++;
          return Number(BigInt.asIntN(32, value[0])) * 10 + Number(BigInt.asIntN(32, array[0])) | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UlongAlias() => Check(
        """
        public static int Run(int x)
        {
            Span<ulong> s = stackalloc ulong[]
            {
                (ulong)x,
                (ulong)2,
                (ulong)3,
                (ulong)(x + 1)
            };
            ref ulong v = ref s[1];
            s[1] = s[0];
            v++;
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = BigUint64Array.of(BigInt(x), 2n, 3n, BigInt(x + 1 | 0));
          array[1] = array[0];
          array[1]++;
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 31 + Number(BigInt.asIntN(32, array[i])) | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UlongReverseLoop() => Check(
        """
        public static int Run(int x)
        {
            Span<ulong> s = stackalloc ulong[]
            {
                (ulong)x,
                (ulong)2,
                (ulong)3,
                (ulong)(x + 1)
            };
            for (int i = s.Length - 1; i > 0; i--)
                s[i] = s[i - 1];
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = BigUint64Array.of(BigInt(x), 2n, 3n, BigInt(x + 1 | 0));
          for (let i = 3; i > 0; i--) {
            array[i] = array[i - 1];
          }
          let total = 0;
          for (let j = 0; j < 4; j++) {
            total = total * 31 + Number(BigInt.asIntN(32, array[j])) | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UlongRebind() => Check(
        """
        public static int Run(int x)
        {
            Span<ulong> s = stackalloc ulong[]
            {
                (ulong)x,
                (ulong)2,
                (ulong)3,
                (ulong)(x + 1)
            };
            var old = s;
            s = s[1..];
            s[0] = old[0];
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = BigUint64Array.of(BigInt(x), 2n, 3n, BigInt(x + 1 | 0));
          array[1] = array[0];
          let total = 0;
          for (let i = 0; i < 3; i++) {
            total = total * 31 + Number(BigInt.asIntN(32, array[i + 1])) | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task FloatOverlapRight() => Check(
        """
        public static int Run(int x)
        {
            Span<float> s = stackalloc float[]
            {
                (float)x,
                (float)2,
                (float)3,
                (float)(x + 1)
            };
            s[..3].CopyTo(s[1..]);
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Float32Array.of(x, 2, 3, x + 1 | 0);
          array.copyWithin(1, 0, 3);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 31 + (Math.min(Math.max(array[i], -2147483648), 2147483647) | 0) | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task FloatOverlapLeft() => Check(
        """
        public static int Run(int x)
        {
            Span<float> s = stackalloc float[]
            {
                (float)x,
                (float)2,
                (float)3,
                (float)(x + 1)
            };
            s[1..].CopyTo(s);
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Float32Array.of(x, 2, 3, x + 1 | 0);
          array.copyWithin(0, 1, 4);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 31 + (Math.min(Math.max(array[i], -2147483648), 2147483647) | 0) | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task FloatFill() => Check(
        """
        public static int Run(int x)
        {
            Span<float> s = stackalloc float[]
            {
                (float)x,
                (float)2,
                (float)3,
                (float)(x + 1)
            };
            s.Slice(1, 2).Fill((float)x);
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Float32Array.of(x, 2, 3, x + 1 | 0);
          array.fill(Math.fround(x), 1, 3);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 31 + (Math.min(Math.max(array[i], -2147483648), 2147483647) | 0) | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task FloatByRef() => Check(
        """
        public static int Run(int x)
        {
            Span<float> s = stackalloc float[]
            {
                (float)x,
                (float)2,
                (float)3,
                (float)(x + 1)
            };
            foreach (ref var v in s)
                v++;
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Float32Array.of(x, 2, 3, x + 1 | 0);
          for (let i = 0; i < 4; i++) {
            array[i]++;
          }
          let total = 0;
          for (let j = 0; j < 4; j++) {
            total = total * 31 + (Math.min(Math.max(array[j], -2147483648), 2147483647) | 0) | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task FloatRange() => Check(
        """
        public static int Run(int x)
        {
            Span<float> s = stackalloc float[]
            {
                (float)x,
                (float)2,
                (float)3,
                (float)(x + 1)
            };
            Range r = 1..^1;
            s[r][0] = s[0];
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Float32Array.of(x, 2, 3, x + 1 | 0);
          array[1] = array[0];
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 31 + (Math.min(Math.max(array[i], -2147483648), 2147483647) | 0) | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task FloatReadonly() => Check(
        """
        public static int Run(int x)
        {
            Span<float> s = stackalloc float[]
            {
                (float)x,
                (float)2,
                (float)3,
                (float)(x + 1)
            };
            ReadOnlySpan<float> view = s;
            s[0]++;
            return (int)view[0];
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Float32Array.of(x, 2, 3, x + 1 | 0);
          array[0]++;
          return Math.min(Math.max(array[0], -2147483648), 2147483647) | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task FloatIndex() => Check(
        """
        public static int Run(int x)
        {
            Span<float> s = stackalloc float[]
            {
                (float)x,
                (float)2,
                (float)3,
                (float)(x + 1)
            };
            Index i = ^(1 + (x & 1));
            s[i] = s[0];
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Float32Array.of(x, 2, 3, x + 1 | 0);
          array[3 - (x & 1)] = array[0];
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 31 + (Math.min(Math.max(array[i], -2147483648), 2147483647) | 0) | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task FloatSnapshot() => Check(
        """
        public static int Run(int x)
        {
            Span<float> s = stackalloc float[]
            {
                (float)x,
                (float)2,
                (float)3,
                (float)(x + 1)
            };
            var copy = s.ToArray();
            s[0]++;
            return (int)copy[0] * 10 + (int)s[0];
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Float32Array.of(x, 2, 3, x + 1 | 0);
          const value = array.slice();
          array[0]++;
          return (Math.min(Math.max(value[0], -2147483648), 2147483647) | 0) * 10 + (Math.min(Math.max(array[0], -2147483648), 2147483647) | 0) | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task FloatAlias() => Check(
        """
        public static int Run(int x)
        {
            Span<float> s = stackalloc float[]
            {
                (float)x,
                (float)2,
                (float)3,
                (float)(x + 1)
            };
            ref float v = ref s[1];
            s[1] = s[0];
            v++;
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Float32Array.of(x, 2, 3, x + 1 | 0);
          array[1] = array[0];
          array[1]++;
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 31 + (Math.min(Math.max(array[i], -2147483648), 2147483647) | 0) | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task FloatReverseLoop() => Check(
        """
        public static int Run(int x)
        {
            Span<float> s = stackalloc float[]
            {
                (float)x,
                (float)2,
                (float)3,
                (float)(x + 1)
            };
            for (int i = s.Length - 1; i > 0; i--)
                s[i] = s[i - 1];
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Float32Array.of(x, 2, 3, x + 1 | 0);
          for (let i = 3; i > 0; i--) {
            array[i] = array[i - 1];
          }
          let total = 0;
          for (let j = 0; j < 4; j++) {
            total = total * 31 + (Math.min(Math.max(array[j], -2147483648), 2147483647) | 0) | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task FloatRebind() => Check(
        """
        public static int Run(int x)
        {
            Span<float> s = stackalloc float[]
            {
                (float)x,
                (float)2,
                (float)3,
                (float)(x + 1)
            };
            var old = s;
            s = s[1..];
            s[0] = old[0];
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Float32Array.of(x, 2, 3, x + 1 | 0);
          array[1] = array[0];
          let total = 0;
          for (let i = 0; i < 3; i++) {
            total = total * 31 + (Math.min(Math.max(array[i + 1], -2147483648), 2147483647) | 0) | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task DoubleOverlapRight() => Check(
        """
        public static int Run(int x)
        {
            Span<double> s = stackalloc double[]
            {
                (double)x,
                (double)2,
                (double)3,
                (double)(x + 1)
            };
            s[..3].CopyTo(s[1..]);
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Float64Array.of(x, 2, 3, x + 1 | 0);
          array.copyWithin(1, 0, 3);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 31 + (Math.min(Math.max(array[i], -2147483648), 2147483647) | 0) | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task DoubleOverlapLeft() => Check(
        """
        public static int Run(int x)
        {
            Span<double> s = stackalloc double[]
            {
                (double)x,
                (double)2,
                (double)3,
                (double)(x + 1)
            };
            s[1..].CopyTo(s);
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Float64Array.of(x, 2, 3, x + 1 | 0);
          array.copyWithin(0, 1, 4);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 31 + (Math.min(Math.max(array[i], -2147483648), 2147483647) | 0) | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task DoubleFill() => Check(
        """
        public static int Run(int x)
        {
            Span<double> s = stackalloc double[]
            {
                (double)x,
                (double)2,
                (double)3,
                (double)(x + 1)
            };
            s.Slice(1, 2).Fill((double)x);
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Float64Array.of(x, 2, 3, x + 1 | 0);
          array.fill(x, 1, 3);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 31 + (Math.min(Math.max(array[i], -2147483648), 2147483647) | 0) | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task DoubleByRef() => Check(
        """
        public static int Run(int x)
        {
            Span<double> s = stackalloc double[]
            {
                (double)x,
                (double)2,
                (double)3,
                (double)(x + 1)
            };
            foreach (ref var v in s)
                v++;
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Float64Array.of(x, 2, 3, x + 1 | 0);
          for (let i = 0; i < 4; i++) {
            array[i]++;
          }
          let total = 0;
          for (let j = 0; j < 4; j++) {
            total = total * 31 + (Math.min(Math.max(array[j], -2147483648), 2147483647) | 0) | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task DoubleRange() => Check(
        """
        public static int Run(int x)
        {
            Span<double> s = stackalloc double[]
            {
                (double)x,
                (double)2,
                (double)3,
                (double)(x + 1)
            };
            Range r = 1..^1;
            s[r][0] = s[0];
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Float64Array.of(x, 2, 3, x + 1 | 0);
          array[1] = array[0];
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 31 + (Math.min(Math.max(array[i], -2147483648), 2147483647) | 0) | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task DoubleReadonly() => Check(
        """
        public static int Run(int x)
        {
            Span<double> s = stackalloc double[]
            {
                (double)x,
                (double)2,
                (double)3,
                (double)(x + 1)
            };
            ReadOnlySpan<double> view = s;
            s[0]++;
            return (int)view[0];
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Float64Array.of(x, 2, 3, x + 1 | 0);
          array[0]++;
          return Math.min(Math.max(array[0], -2147483648), 2147483647) | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task DoubleIndex() => Check(
        """
        public static int Run(int x)
        {
            Span<double> s = stackalloc double[]
            {
                (double)x,
                (double)2,
                (double)3,
                (double)(x + 1)
            };
            Index i = ^(1 + (x & 1));
            s[i] = s[0];
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Float64Array.of(x, 2, 3, x + 1 | 0);
          array[3 - (x & 1)] = array[0];
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 31 + (Math.min(Math.max(array[i], -2147483648), 2147483647) | 0) | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task DoubleSnapshot() => Check(
        """
        public static int Run(int x)
        {
            Span<double> s = stackalloc double[]
            {
                (double)x,
                (double)2,
                (double)3,
                (double)(x + 1)
            };
            var copy = s.ToArray();
            s[0]++;
            return (int)copy[0] * 10 + (int)s[0];
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Float64Array.of(x, 2, 3, x + 1 | 0);
          const value = array.slice();
          array[0]++;
          return (Math.min(Math.max(value[0], -2147483648), 2147483647) | 0) * 10 + (Math.min(Math.max(array[0], -2147483648), 2147483647) | 0) | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task DoubleAlias() => Check(
        """
        public static int Run(int x)
        {
            Span<double> s = stackalloc double[]
            {
                (double)x,
                (double)2,
                (double)3,
                (double)(x + 1)
            };
            ref double v = ref s[1];
            s[1] = s[0];
            v++;
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Float64Array.of(x, 2, 3, x + 1 | 0);
          array[1] = array[0];
          array[1]++;
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 31 + (Math.min(Math.max(array[i], -2147483648), 2147483647) | 0) | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task DoubleReverseLoop() => Check(
        """
        public static int Run(int x)
        {
            Span<double> s = stackalloc double[]
            {
                (double)x,
                (double)2,
                (double)3,
                (double)(x + 1)
            };
            for (int i = s.Length - 1; i > 0; i--)
                s[i] = s[i - 1];
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Float64Array.of(x, 2, 3, x + 1 | 0);
          for (let i = 3; i > 0; i--) {
            array[i] = array[i - 1];
          }
          let total = 0;
          for (let j = 0; j < 4; j++) {
            total = total * 31 + (Math.min(Math.max(array[j], -2147483648), 2147483647) | 0) | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task DoubleRebind() => Check(
        """
        public static int Run(int x)
        {
            Span<double> s = stackalloc double[]
            {
                (double)x,
                (double)2,
                (double)3,
                (double)(x + 1)
            };
            var old = s;
            s = s[1..];
            s[0] = old[0];
            int sum = 0;
            foreach (var z in s)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Float64Array.of(x, 2, 3, x + 1 | 0);
          array[1] = array[0];
          let total = 0;
          for (let i = 0; i < 3; i++) {
            total = total * 31 + (Math.min(Math.max(array[i + 1], -2147483648), 2147483647) | 0) | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);
}
