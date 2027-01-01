using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax.SourceCases;

public sealed class SliceMutationTests : SyntaxTest
{
    [Fact]
    public Task ByteStackClear() => Check(
        """
        public static int Run(int x)
        {
            Span<byte> s = stackalloc byte[]
            {
                (byte)x,
                (byte)1,
                (byte)2,
                (byte)3
            };
            s.Slice(x & 1, 2).Clear();
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Uint8Array.of(x, 1, 2, 3);
          const value = x & 1;
          array.fill(0, value, value + 2);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 17 + array[i] | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ByteStackFill() => Check(
        """
        public static int Run(int x)
        {
            Span<byte> s = stackalloc byte[]
            {
                (byte)x,
                (byte)1,
                (byte)2,
                (byte)3
            };
            s[1..^1].Fill((byte)x);
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Uint8Array.of(x, 1, 2, 3);
          array.fill(x & 255, 1, 3);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 17 + array[i] | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ByteStackEmpty() => Check(
        """
        public static int Run(int x)
        {
            Span<byte> s = stackalloc byte[]
            {
                (byte)x,
                (byte)1,
                (byte)2,
                (byte)3
            };
            s[(x & 3)..(x & 3)].Clear();
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Uint8Array.of(x, 1, 2, 3);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 17 + array[i] | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ByteStackAlias() => Check(
        """
        public static int Run(int x)
        {
            Span<byte> s = stackalloc byte[]
            {
                (byte)x,
                (byte)1,
                (byte)2,
                (byte)3
            };
            ref byte v = ref s[x & 1];
            s[..2].Clear();
            v++;
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace * 17 + (int)s[x & 3];
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Uint8Array.of(x, 1, 2, 3);
          array.fill(0, 0, 2);
          array[x & 1]++;
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 17 + array[i] | 0;
          }
          return total * 17 + array[x & 3] | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ByteConstantClear() => Check(
        """
        public static int Run(int x)
        {
            Span<byte> s = stackalloc byte[]
            {
                (byte)1,
                (byte)2,
                (byte)3,
                (byte)4
            };
            s.Slice(x & 1, 2).Clear();
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Uint8Array.of(1, 2, 3, 4);
          const value = x & 1;
          array.fill(0, value, value + 2);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 17 + array[i] | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ByteConstantFill() => Check(
        """
        public static int Run(int x)
        {
            Span<byte> s = stackalloc byte[]
            {
                (byte)1,
                (byte)2,
                (byte)3,
                (byte)4
            };
            s[1..^1].Fill((byte)x);
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Uint8Array.of(1, 2, 3, 4);
          array.fill(x & 255, 1, 3);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 17 + array[i] | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ByteConstantEmpty() => Check(
        """
        public static int Run(int x)
        {
            Span<byte> s = stackalloc byte[]
            {
                (byte)1,
                (byte)2,
                (byte)3,
                (byte)4
            };
            s[(x & 3)..(x & 3)].Clear();
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace * 17 + (int)s[x & 3];
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Uint8Array.of(1, 2, 3, 4);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 17 + array[i] | 0;
          }
          return total * 17 + array[x & 3] | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ByteConstantAlias() => Check(
        """
        public static int Run(int x)
        {
            Span<byte> s = stackalloc byte[]
            {
                (byte)1,
                (byte)2,
                (byte)3,
                (byte)4
            };
            ref byte v = ref s[x & 1];
            s[..2].Clear();
            v++;
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace * 17 + (int)s[x & 3];
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Uint8Array.of(1, 2, 3, 4);
          array.fill(0, 0, 2);
          array[x & 1]++;
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 17 + array[i] | 0;
          }
          return total * 17 + array[x & 3] | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ByteArrayClear() => Check(
        """
        public static int Run(int x)
        {
            byte[] a = [(byte)x, (byte)1, (byte)2, (byte)3];
            Span<byte> s = a;
            s.Slice(x & 1, 2).Clear();
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Uint8Array.of(x, 1, 2, 3);
          const value = x & 1;
          array.fill(0, value, value + 2);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 17 + array[i] | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ByteArrayFill() => Check(
        """
        public static int Run(int x)
        {
            byte[] a = [(byte)x, (byte)1, (byte)2, (byte)3];
            Span<byte> s = a;
            s[1..^1].Fill((byte)x);
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Uint8Array.of(x, 1, 2, 3);
          array.fill(x & 255, 1, 3);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 17 + array[i] | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ByteArrayEmpty() => Check(
        """
        public static int Run(int x)
        {
            byte[] a = [(byte)x, (byte)1, (byte)2, (byte)3];
            Span<byte> s = a;
            s[(x & 3)..(x & 3)].Clear();
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Uint8Array.of(x, 1, 2, 3);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 17 + array[i] | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ByteArrayAlias() => Check(
        """
        public static int Run(int x)
        {
            byte[] a = [(byte)x, (byte)1, (byte)2, (byte)3];
            Span<byte> s = a;
            ref byte v = ref s[x & 1];
            s[..2].Clear();
            v++;
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace * 17 + (int)s[x & 3];
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Uint8Array.of(x, 1, 2, 3);
          array.fill(0, 0, 2);
          array[x & 1]++;
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 17 + array[i] | 0;
          }
          return total * 17 + array[x & 3] | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ShortStackClear() => Check(
        """
        public static int Run(int x)
        {
            Span<short> s = stackalloc short[]
            {
                (short)x,
                (short)1,
                (short)2,
                (short)3
            };
            s.Slice(x & 1, 2).Clear();
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int16Array.of(x, 1, 2, 3);
          const value = x & 1;
          array.fill(0, value, value + 2);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 17 + array[i] | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ShortStackFill() => Check(
        """
        public static int Run(int x)
        {
            Span<short> s = stackalloc short[]
            {
                (short)x,
                (short)1,
                (short)2,
                (short)3
            };
            s[1..^1].Fill((short)x);
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int16Array.of(x, 1, 2, 3);
          array.fill(x << 16 >> 16, 1, 3);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 17 + array[i] | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ShortStackEmpty() => Check(
        """
        public static int Run(int x)
        {
            Span<short> s = stackalloc short[]
            {
                (short)x,
                (short)1,
                (short)2,
                (short)3
            };
            s[(x & 3)..(x & 3)].Clear();
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int16Array.of(x, 1, 2, 3);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 17 + array[i] | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ShortStackAlias() => Check(
        """
        public static int Run(int x)
        {
            Span<short> s = stackalloc short[]
            {
                (short)x,
                (short)1,
                (short)2,
                (short)3
            };
            ref short v = ref s[x & 1];
            s[..2].Clear();
            v++;
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace * 17 + (int)s[x & 3];
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int16Array.of(x, 1, 2, 3);
          array.fill(0, 0, 2);
          array[x & 1]++;
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 17 + array[i] | 0;
          }
          return total * 17 + array[x & 3] | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ShortConstantClear() => Check(
        """
        public static int Run(int x)
        {
            Span<short> s = stackalloc short[]
            {
                (short)1,
                (short)2,
                (short)3,
                (short)4
            };
            s.Slice(x & 1, 2).Clear();
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int16Array.of(1, 2, 3, 4);
          const value = x & 1;
          array.fill(0, value, value + 2);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 17 + array[i] | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ShortConstantFill() => Check(
        """
        public static int Run(int x)
        {
            Span<short> s = stackalloc short[]
            {
                (short)1,
                (short)2,
                (short)3,
                (short)4
            };
            s[1..^1].Fill((short)x);
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int16Array.of(1, 2, 3, 4);
          array.fill(x << 16 >> 16, 1, 3);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 17 + array[i] | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ShortConstantEmpty() => Check(
        """
        public static int Run(int x)
        {
            Span<short> s = stackalloc short[]
            {
                (short)1,
                (short)2,
                (short)3,
                (short)4
            };
            s[(x & 3)..(x & 3)].Clear();
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace * 17 + (int)s[x & 3];
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int16Array.of(1, 2, 3, 4);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 17 + array[i] | 0;
          }
          return total * 17 + array[x & 3] | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ShortConstantAlias() => Check(
        """
        public static int Run(int x)
        {
            Span<short> s = stackalloc short[]
            {
                (short)1,
                (short)2,
                (short)3,
                (short)4
            };
            ref short v = ref s[x & 1];
            s[..2].Clear();
            v++;
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace * 17 + (int)s[x & 3];
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int16Array.of(1, 2, 3, 4);
          array.fill(0, 0, 2);
          array[x & 1]++;
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 17 + array[i] | 0;
          }
          return total * 17 + array[x & 3] | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ShortArrayClear() => Check(
        """
        public static int Run(int x)
        {
            short[] a = [(short)x, (short)1, (short)2, (short)3];
            Span<short> s = a;
            s.Slice(x & 1, 2).Clear();
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int16Array.of(x, 1, 2, 3);
          const value = x & 1;
          array.fill(0, value, value + 2);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 17 + array[i] | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ShortArrayFill() => Check(
        """
        public static int Run(int x)
        {
            short[] a = [(short)x, (short)1, (short)2, (short)3];
            Span<short> s = a;
            s[1..^1].Fill((short)x);
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int16Array.of(x, 1, 2, 3);
          array.fill(x << 16 >> 16, 1, 3);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 17 + array[i] | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ShortArrayEmpty() => Check(
        """
        public static int Run(int x)
        {
            short[] a = [(short)x, (short)1, (short)2, (short)3];
            Span<short> s = a;
            s[(x & 3)..(x & 3)].Clear();
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int16Array.of(x, 1, 2, 3);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 17 + array[i] | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ShortArrayAlias() => Check(
        """
        public static int Run(int x)
        {
            short[] a = [(short)x, (short)1, (short)2, (short)3];
            Span<short> s = a;
            ref short v = ref s[x & 1];
            s[..2].Clear();
            v++;
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace * 17 + (int)s[x & 3];
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int16Array.of(x, 1, 2, 3);
          array.fill(0, 0, 2);
          array[x & 1]++;
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 17 + array[i] | 0;
          }
          return total * 17 + array[x & 3] | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CharStackClear() => Check(
        """
        public static int Run(int x)
        {
            Span<char> s = stackalloc char[]
            {
                (char)x,
                (char)1,
                (char)2,
                (char)3
            };
            s.Slice(x & 1, 2).Clear();
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Uint16Array.of(x, 1, 2, 3);
          const value = x & 1;
          array.fill(0, value, value + 2);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 17 + array[i] | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CharStackFill() => Check(
        """
        public static int Run(int x)
        {
            Span<char> s = stackalloc char[]
            {
                (char)x,
                (char)1,
                (char)2,
                (char)3
            };
            s[1..^1].Fill((char)x);
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Uint16Array.of(x, 1, 2, 3);
          array.fill(x & 65535, 1, 3);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 17 + array[i] | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CharStackEmpty() => Check(
        """
        public static int Run(int x)
        {
            Span<char> s = stackalloc char[]
            {
                (char)x,
                (char)1,
                (char)2,
                (char)3
            };
            s[(x & 3)..(x & 3)].Clear();
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Uint16Array.of(x, 1, 2, 3);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 17 + array[i] | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CharStackAlias() => Check(
        """
        public static int Run(int x)
        {
            Span<char> s = stackalloc char[]
            {
                (char)x,
                (char)1,
                (char)2,
                (char)3
            };
            ref char v = ref s[x & 1];
            s[..2].Clear();
            v++;
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace * 17 + (int)s[x & 3];
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Uint16Array.of(x, 1, 2, 3);
          array.fill(0, 0, 2);
          array[x & 1]++;
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 17 + array[i] | 0;
          }
          return total * 17 + array[x & 3] | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CharConstantClear() => Check(
        """
        public static int Run(int x)
        {
            Span<char> s = stackalloc char[]
            {
                (char)1,
                (char)2,
                (char)3,
                (char)4
            };
            s.Slice(x & 1, 2).Clear();
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Uint16Array.of(1, 2, 3, 4);
          const value = x & 1;
          array.fill(0, value, value + 2);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 17 + array[i] | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CharConstantFill() => Check(
        """
        public static int Run(int x)
        {
            Span<char> s = stackalloc char[]
            {
                (char)1,
                (char)2,
                (char)3,
                (char)4
            };
            s[1..^1].Fill((char)x);
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Uint16Array.of(1, 2, 3, 4);
          array.fill(x & 65535, 1, 3);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 17 + array[i] | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CharConstantEmpty() => Check(
        """
        public static int Run(int x)
        {
            Span<char> s = stackalloc char[]
            {
                (char)1,
                (char)2,
                (char)3,
                (char)4
            };
            s[(x & 3)..(x & 3)].Clear();
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace * 17 + (int)s[x & 3];
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Uint16Array.of(1, 2, 3, 4);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 17 + array[i] | 0;
          }
          return total * 17 + array[x & 3] | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CharConstantAlias() => Check(
        """
        public static int Run(int x)
        {
            Span<char> s = stackalloc char[]
            {
                (char)1,
                (char)2,
                (char)3,
                (char)4
            };
            ref char v = ref s[x & 1];
            s[..2].Clear();
            v++;
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace * 17 + (int)s[x & 3];
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Uint16Array.of(1, 2, 3, 4);
          array.fill(0, 0, 2);
          array[x & 1]++;
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 17 + array[i] | 0;
          }
          return total * 17 + array[x & 3] | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CharArrayClear() => Check(
        """
        public static int Run(int x)
        {
            char[] a = [(char)x, (char)1, (char)2, (char)3];
            Span<char> s = a;
            s.Slice(x & 1, 2).Clear();
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Uint16Array.of(x, 1, 2, 3);
          const value = x & 1;
          array.fill(0, value, value + 2);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 17 + array[i] | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CharArrayFill() => Check(
        """
        public static int Run(int x)
        {
            char[] a = [(char)x, (char)1, (char)2, (char)3];
            Span<char> s = a;
            s[1..^1].Fill((char)x);
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Uint16Array.of(x, 1, 2, 3);
          array.fill(x & 65535, 1, 3);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 17 + array[i] | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CharArrayEmpty() => Check(
        """
        public static int Run(int x)
        {
            char[] a = [(char)x, (char)1, (char)2, (char)3];
            Span<char> s = a;
            s[(x & 3)..(x & 3)].Clear();
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Uint16Array.of(x, 1, 2, 3);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 17 + array[i] | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CharArrayAlias() => Check(
        """
        public static int Run(int x)
        {
            char[] a = [(char)x, (char)1, (char)2, (char)3];
            Span<char> s = a;
            ref char v = ref s[x & 1];
            s[..2].Clear();
            v++;
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace * 17 + (int)s[x & 3];
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Uint16Array.of(x, 1, 2, 3);
          array.fill(0, 0, 2);
          array[x & 1]++;
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 17 + array[i] | 0;
          }
          return total * 17 + array[x & 3] | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task IntStackClear() => Check(
        """
        public static int Run(int x)
        {
            Span<int> s = stackalloc int[]
            {
                (int)x,
                (int)1,
                (int)2,
                (int)3
            };
            s.Slice(x & 1, 2).Clear();
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 1, 2, 3);
          const value = x & 1;
          array.fill(0, value, value + 2);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 17 + array[i] | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task IntStackFill() => Check(
        """
        public static int Run(int x)
        {
            Span<int> s = stackalloc int[]
            {
                (int)x,
                (int)1,
                (int)2,
                (int)3
            };
            s[1..^1].Fill((int)x);
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 1, 2, 3);
          array.fill(x, 1, 3);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 17 + array[i] | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task IntStackEmpty() => Check(
        """
        public static int Run(int x)
        {
            Span<int> s = stackalloc int[]
            {
                (int)x,
                (int)1,
                (int)2,
                (int)3
            };
            s[(x & 3)..(x & 3)].Clear();
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 1, 2, 3);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 17 + array[i] | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task IntStackAlias() => Check(
        """
        public static int Run(int x)
        {
            Span<int> s = stackalloc int[]
            {
                (int)x,
                (int)1,
                (int)2,
                (int)3
            };
            ref int v = ref s[x & 1];
            s[..2].Clear();
            v++;
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace * 17 + (int)s[x & 3];
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 1, 2, 3);
          array.fill(0, 0, 2);
          array[x & 1]++;
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 17 + array[i] | 0;
          }
          return total * 17 + array[x & 3] | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task IntConstantClear() => Check(
        """
        public static int Run(int x)
        {
            Span<int> s = stackalloc int[]
            {
                (int)1,
                (int)2,
                (int)3,
                (int)4
            };
            s.Slice(x & 1, 2).Clear();
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(1, 2, 3, 4);
          const value = x & 1;
          array.fill(0, value, value + 2);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 17 + array[i] | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task IntConstantFill() => Check(
        """
        public static int Run(int x)
        {
            Span<int> s = stackalloc int[]
            {
                (int)1,
                (int)2,
                (int)3,
                (int)4
            };
            s[1..^1].Fill((int)x);
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(1, 2, 3, 4);
          array.fill(x, 1, 3);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 17 + array[i] | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task IntConstantEmpty() => Check(
        """
        public static int Run(int x)
        {
            Span<int> s = stackalloc int[]
            {
                (int)1,
                (int)2,
                (int)3,
                (int)4
            };
            s[(x & 3)..(x & 3)].Clear();
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace * 17 + (int)s[x & 3];
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(1, 2, 3, 4);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 17 + array[i] | 0;
          }
          return total * 17 + array[x & 3] | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task IntConstantAlias() => Check(
        """
        public static int Run(int x)
        {
            Span<int> s = stackalloc int[]
            {
                (int)1,
                (int)2,
                (int)3,
                (int)4
            };
            ref int v = ref s[x & 1];
            s[..2].Clear();
            v++;
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace * 17 + (int)s[x & 3];
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(1, 2, 3, 4);
          array.fill(0, 0, 2);
          array[x & 1]++;
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 17 + array[i] | 0;
          }
          return total * 17 + array[x & 3] | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task IntArrayClear() => Check(
        """
        public static int Run(int x)
        {
            int[] a = [(int)x, (int)1, (int)2, (int)3];
            Span<int> s = a;
            s.Slice(x & 1, 2).Clear();
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 1, 2, 3);
          const value = x & 1;
          array.fill(0, value, value + 2);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 17 + array[i] | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task IntArrayFill() => Check(
        """
        public static int Run(int x)
        {
            int[] a = [(int)x, (int)1, (int)2, (int)3];
            Span<int> s = a;
            s[1..^1].Fill((int)x);
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 1, 2, 3);
          array.fill(x, 1, 3);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 17 + array[i] | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task IntArrayEmpty() => Check(
        """
        public static int Run(int x)
        {
            int[] a = [(int)x, (int)1, (int)2, (int)3];
            Span<int> s = a;
            s[(x & 3)..(x & 3)].Clear();
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 1, 2, 3);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 17 + array[i] | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task IntArrayAlias() => Check(
        """
        public static int Run(int x)
        {
            int[] a = [(int)x, (int)1, (int)2, (int)3];
            Span<int> s = a;
            ref int v = ref s[x & 1];
            s[..2].Clear();
            v++;
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace * 17 + (int)s[x & 3];
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 1, 2, 3);
          array.fill(0, 0, 2);
          array[x & 1]++;
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 17 + array[i] | 0;
          }
          return total * 17 + array[x & 3] | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LongStackClear() => Check(
        """
        public static int Run(int x)
        {
            Span<long> s = stackalloc long[]
            {
                (long)x,
                (long)1,
                (long)2,
                (long)3
            };
            s.Slice(x & 1, 2).Clear();
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = BigInt64Array.of(BigInt(x), 1n, 2n, 3n);
          const value = x & 1;
          array.fill(0n, value, value + 2);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 17 + Number(BigInt.asIntN(32, array[i])) | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LongStackFill() => Check(
        """
        public static int Run(int x)
        {
            Span<long> s = stackalloc long[]
            {
                (long)x,
                (long)1,
                (long)2,
                (long)3
            };
            s[1..^1].Fill((long)x);
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = BigInt64Array.of(BigInt(x), 1n, 2n, 3n);
          array.fill(BigInt(x), 1, 3);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 17 + Number(BigInt.asIntN(32, array[i])) | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LongStackEmpty() => Check(
        """
        public static int Run(int x)
        {
            Span<long> s = stackalloc long[]
            {
                (long)x,
                (long)1,
                (long)2,
                (long)3
            };
            s[(x & 3)..(x & 3)].Clear();
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = BigInt64Array.of(BigInt(x), 1n, 2n, 3n);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 17 + Number(BigInt.asIntN(32, array[i])) | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LongStackAlias() => Check(
        """
        public static int Run(int x)
        {
            Span<long> s = stackalloc long[]
            {
                (long)x,
                (long)1,
                (long)2,
                (long)3
            };
            ref long v = ref s[x & 1];
            s[..2].Clear();
            v++;
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace * 17 + (int)s[x & 3];
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = BigInt64Array.of(BigInt(x), 1n, 2n, 3n);
          array.fill(0n, 0, 2);
          array[x & 1]++;
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 17 + Number(BigInt.asIntN(32, array[i])) | 0;
          }
          return total * 17 + Number(BigInt.asIntN(32, array[x & 3])) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LongConstantClear() => Check(
        """
        public static int Run(int x)
        {
            Span<long> s = stackalloc long[]
            {
                (long)1,
                (long)2,
                (long)3,
                (long)4
            };
            s.Slice(x & 1, 2).Clear();
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = BigInt64Array.of(1n, 2n, 3n, 4n);
          const value = x & 1;
          array.fill(0n, value, value + 2);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 17 + Number(BigInt.asIntN(32, array[i])) | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LongConstantFill() => Check(
        """
        public static int Run(int x)
        {
            Span<long> s = stackalloc long[]
            {
                (long)1,
                (long)2,
                (long)3,
                (long)4
            };
            s[1..^1].Fill((long)x);
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = BigInt64Array.of(1n, 2n, 3n, 4n);
          array.fill(BigInt(x), 1, 3);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 17 + Number(BigInt.asIntN(32, array[i])) | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LongConstantEmpty() => Check(
        """
        public static int Run(int x)
        {
            Span<long> s = stackalloc long[]
            {
                (long)1,
                (long)2,
                (long)3,
                (long)4
            };
            s[(x & 3)..(x & 3)].Clear();
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace * 17 + (int)s[x & 3];
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = BigInt64Array.of(1n, 2n, 3n, 4n);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 17 + Number(BigInt.asIntN(32, array[i])) | 0;
          }
          return total * 17 + Number(BigInt.asIntN(32, array[x & 3])) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LongConstantAlias() => Check(
        """
        public static int Run(int x)
        {
            Span<long> s = stackalloc long[]
            {
                (long)1,
                (long)2,
                (long)3,
                (long)4
            };
            ref long v = ref s[x & 1];
            s[..2].Clear();
            v++;
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace * 17 + (int)s[x & 3];
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = BigInt64Array.of(1n, 2n, 3n, 4n);
          array.fill(0n, 0, 2);
          array[x & 1]++;
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 17 + Number(BigInt.asIntN(32, array[i])) | 0;
          }
          return total * 17 + Number(BigInt.asIntN(32, array[x & 3])) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LongArrayClear() => Check(
        """
        public static int Run(int x)
        {
            long[] a = [(long)x, (long)1, (long)2, (long)3];
            Span<long> s = a;
            s.Slice(x & 1, 2).Clear();
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = BigInt64Array.of(BigInt(x), 1n, 2n, 3n);
          const value = x & 1;
          array.fill(0n, value, value + 2);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 17 + Number(BigInt.asIntN(32, array[i])) | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LongArrayFill() => Check(
        """
        public static int Run(int x)
        {
            long[] a = [(long)x, (long)1, (long)2, (long)3];
            Span<long> s = a;
            s[1..^1].Fill((long)x);
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = BigInt64Array.of(BigInt(x), 1n, 2n, 3n);
          array.fill(BigInt(x), 1, 3);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 17 + Number(BigInt.asIntN(32, array[i])) | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LongArrayEmpty() => Check(
        """
        public static int Run(int x)
        {
            long[] a = [(long)x, (long)1, (long)2, (long)3];
            Span<long> s = a;
            s[(x & 3)..(x & 3)].Clear();
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = BigInt64Array.of(BigInt(x), 1n, 2n, 3n);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 17 + Number(BigInt.asIntN(32, array[i])) | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LongArrayAlias() => Check(
        """
        public static int Run(int x)
        {
            long[] a = [(long)x, (long)1, (long)2, (long)3];
            Span<long> s = a;
            ref long v = ref s[x & 1];
            s[..2].Clear();
            v++;
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace * 17 + (int)s[x & 3];
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = BigInt64Array.of(BigInt(x), 1n, 2n, 3n);
          array.fill(0n, 0, 2);
          array[x & 1]++;
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 17 + Number(BigInt.asIntN(32, array[i])) | 0;
          }
          return total * 17 + Number(BigInt.asIntN(32, array[x & 3])) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FloatStackClear() => Check(
        """
        public static int Run(int x)
        {
            Span<float> s = stackalloc float[]
            {
                (float)x,
                (float)1,
                (float)2,
                (float)3
            };
            s.Slice(x & 1, 2).Clear();
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Float32Array.of(x, 1, 2, 3);
          const value = x & 1;
          array.fill(0, value, value + 2);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 17 + (Math.min(Math.max(array[i], -2147483648), 2147483647) | 0) | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FloatStackFill() => Check(
        """
        public static int Run(int x)
        {
            Span<float> s = stackalloc float[]
            {
                (float)x,
                (float)1,
                (float)2,
                (float)3
            };
            s[1..^1].Fill((float)x);
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Float32Array.of(x, 1, 2, 3);
          array.fill(Math.fround(x), 1, 3);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 17 + (Math.min(Math.max(array[i], -2147483648), 2147483647) | 0) | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FloatStackEmpty() => Check(
        """
        public static int Run(int x)
        {
            Span<float> s = stackalloc float[]
            {
                (float)x,
                (float)1,
                (float)2,
                (float)3
            };
            s[(x & 3)..(x & 3)].Clear();
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Float32Array.of(x, 1, 2, 3);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 17 + (Math.min(Math.max(array[i], -2147483648), 2147483647) | 0) | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FloatStackAlias() => Check(
        """
        public static int Run(int x)
        {
            Span<float> s = stackalloc float[]
            {
                (float)x,
                (float)1,
                (float)2,
                (float)3
            };
            ref float v = ref s[x & 1];
            s[..2].Clear();
            v++;
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace * 17 + (int)s[x & 3];
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Float32Array.of(x, 1, 2, 3);
          array.fill(0, 0, 2);
          array[x & 1]++;
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 17 + (Math.min(Math.max(array[i], -2147483648), 2147483647) | 0) | 0;
          }
          return total * 17 + (Math.min(Math.max(array[x & 3], -2147483648), 2147483647) | 0) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FloatConstantClear() => Check(
        """
        public static int Run(int x)
        {
            Span<float> s = stackalloc float[]
            {
                (float)1,
                (float)2,
                (float)3,
                (float)4
            };
            s.Slice(x & 1, 2).Clear();
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Float32Array.of(1, 2, 3, 4);
          const value = x & 1;
          array.fill(0, value, value + 2);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 17 + (Math.min(Math.max(array[i], -2147483648), 2147483647) | 0) | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FloatConstantFill() => Check(
        """
        public static int Run(int x)
        {
            Span<float> s = stackalloc float[]
            {
                (float)1,
                (float)2,
                (float)3,
                (float)4
            };
            s[1..^1].Fill((float)x);
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Float32Array.of(1, 2, 3, 4);
          array.fill(Math.fround(x), 1, 3);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 17 + (Math.min(Math.max(array[i], -2147483648), 2147483647) | 0) | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FloatConstantEmpty() => Check(
        """
        public static int Run(int x)
        {
            Span<float> s = stackalloc float[]
            {
                (float)1,
                (float)2,
                (float)3,
                (float)4
            };
            s[(x & 3)..(x & 3)].Clear();
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace * 17 + (int)s[x & 3];
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Float32Array.of(1, 2, 3, 4);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 17 + (Math.min(Math.max(array[i], -2147483648), 2147483647) | 0) | 0;
          }
          return total * 17 + (Math.min(Math.max(array[x & 3], -2147483648), 2147483647) | 0) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FloatConstantAlias() => Check(
        """
        public static int Run(int x)
        {
            Span<float> s = stackalloc float[]
            {
                (float)1,
                (float)2,
                (float)3,
                (float)4
            };
            ref float v = ref s[x & 1];
            s[..2].Clear();
            v++;
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace * 17 + (int)s[x & 3];
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Float32Array.of(1, 2, 3, 4);
          array.fill(0, 0, 2);
          array[x & 1]++;
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 17 + (Math.min(Math.max(array[i], -2147483648), 2147483647) | 0) | 0;
          }
          return total * 17 + (Math.min(Math.max(array[x & 3], -2147483648), 2147483647) | 0) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FloatArrayClear() => Check(
        """
        public static int Run(int x)
        {
            float[] a = [(float)x, (float)1, (float)2, (float)3];
            Span<float> s = a;
            s.Slice(x & 1, 2).Clear();
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Float32Array.of(x, 1, 2, 3);
          const value = x & 1;
          array.fill(0, value, value + 2);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 17 + (Math.min(Math.max(array[i], -2147483648), 2147483647) | 0) | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FloatArrayFill() => Check(
        """
        public static int Run(int x)
        {
            float[] a = [(float)x, (float)1, (float)2, (float)3];
            Span<float> s = a;
            s[1..^1].Fill((float)x);
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Float32Array.of(x, 1, 2, 3);
          array.fill(Math.fround(x), 1, 3);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 17 + (Math.min(Math.max(array[i], -2147483648), 2147483647) | 0) | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FloatArrayEmpty() => Check(
        """
        public static int Run(int x)
        {
            float[] a = [(float)x, (float)1, (float)2, (float)3];
            Span<float> s = a;
            s[(x & 3)..(x & 3)].Clear();
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Float32Array.of(x, 1, 2, 3);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 17 + (Math.min(Math.max(array[i], -2147483648), 2147483647) | 0) | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FloatArrayAlias() => Check(
        """
        public static int Run(int x)
        {
            float[] a = [(float)x, (float)1, (float)2, (float)3];
            Span<float> s = a;
            ref float v = ref s[x & 1];
            s[..2].Clear();
            v++;
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace * 17 + (int)s[x & 3];
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Float32Array.of(x, 1, 2, 3);
          array.fill(0, 0, 2);
          array[x & 1]++;
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 17 + (Math.min(Math.max(array[i], -2147483648), 2147483647) | 0) | 0;
          }
          return total * 17 + (Math.min(Math.max(array[x & 3], -2147483648), 2147483647) | 0) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task DoubleStackClear() => Check(
        """
        public static int Run(int x)
        {
            Span<double> s = stackalloc double[]
            {
                (double)x,
                (double)1,
                (double)2,
                (double)3
            };
            s.Slice(x & 1, 2).Clear();
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Float64Array.of(x, 1, 2, 3);
          const value = x & 1;
          array.fill(0, value, value + 2);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 17 + (Math.min(Math.max(array[i], -2147483648), 2147483647) | 0) | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task DoubleStackFill() => Check(
        """
        public static int Run(int x)
        {
            Span<double> s = stackalloc double[]
            {
                (double)x,
                (double)1,
                (double)2,
                (double)3
            };
            s[1..^1].Fill((double)x);
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Float64Array.of(x, 1, 2, 3);
          array.fill(x, 1, 3);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 17 + (Math.min(Math.max(array[i], -2147483648), 2147483647) | 0) | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task DoubleStackEmpty() => Check(
        """
        public static int Run(int x)
        {
            Span<double> s = stackalloc double[]
            {
                (double)x,
                (double)1,
                (double)2,
                (double)3
            };
            s[(x & 3)..(x & 3)].Clear();
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Float64Array.of(x, 1, 2, 3);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 17 + (Math.min(Math.max(array[i], -2147483648), 2147483647) | 0) | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task DoubleStackAlias() => Check(
        """
        public static int Run(int x)
        {
            Span<double> s = stackalloc double[]
            {
                (double)x,
                (double)1,
                (double)2,
                (double)3
            };
            ref double v = ref s[x & 1];
            s[..2].Clear();
            v++;
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace * 17 + (int)s[x & 3];
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Float64Array.of(x, 1, 2, 3);
          array.fill(0, 0, 2);
          array[x & 1]++;
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 17 + (Math.min(Math.max(array[i], -2147483648), 2147483647) | 0) | 0;
          }
          return total * 17 + (Math.min(Math.max(array[x & 3], -2147483648), 2147483647) | 0) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task DoubleConstantClear() => Check(
        """
        public static int Run(int x)
        {
            Span<double> s = stackalloc double[]
            {
                (double)1,
                (double)2,
                (double)3,
                (double)4
            };
            s.Slice(x & 1, 2).Clear();
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Float64Array.of(1, 2, 3, 4);
          const value = x & 1;
          array.fill(0, value, value + 2);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 17 + (Math.min(Math.max(array[i], -2147483648), 2147483647) | 0) | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task DoubleConstantFill() => Check(
        """
        public static int Run(int x)
        {
            Span<double> s = stackalloc double[]
            {
                (double)1,
                (double)2,
                (double)3,
                (double)4
            };
            s[1..^1].Fill((double)x);
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Float64Array.of(1, 2, 3, 4);
          array.fill(x, 1, 3);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 17 + (Math.min(Math.max(array[i], -2147483648), 2147483647) | 0) | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task DoubleConstantEmpty() => Check(
        """
        public static int Run(int x)
        {
            Span<double> s = stackalloc double[]
            {
                (double)1,
                (double)2,
                (double)3,
                (double)4
            };
            s[(x & 3)..(x & 3)].Clear();
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace * 17 + (int)s[x & 3];
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Float64Array.of(1, 2, 3, 4);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 17 + (Math.min(Math.max(array[i], -2147483648), 2147483647) | 0) | 0;
          }
          return total * 17 + (Math.min(Math.max(array[x & 3], -2147483648), 2147483647) | 0) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task DoubleConstantAlias() => Check(
        """
        public static int Run(int x)
        {
            Span<double> s = stackalloc double[]
            {
                (double)1,
                (double)2,
                (double)3,
                (double)4
            };
            ref double v = ref s[x & 1];
            s[..2].Clear();
            v++;
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace * 17 + (int)s[x & 3];
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Float64Array.of(1, 2, 3, 4);
          array.fill(0, 0, 2);
          array[x & 1]++;
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 17 + (Math.min(Math.max(array[i], -2147483648), 2147483647) | 0) | 0;
          }
          return total * 17 + (Math.min(Math.max(array[x & 3], -2147483648), 2147483647) | 0) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task DoubleArrayClear() => Check(
        """
        public static int Run(int x)
        {
            double[] a = [(double)x, (double)1, (double)2, (double)3];
            Span<double> s = a;
            s.Slice(x & 1, 2).Clear();
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Float64Array.of(x, 1, 2, 3);
          const value = x & 1;
          array.fill(0, value, value + 2);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 17 + (Math.min(Math.max(array[i], -2147483648), 2147483647) | 0) | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task DoubleArrayFill() => Check(
        """
        public static int Run(int x)
        {
            double[] a = [(double)x, (double)1, (double)2, (double)3];
            Span<double> s = a;
            s[1..^1].Fill((double)x);
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Float64Array.of(x, 1, 2, 3);
          array.fill(x, 1, 3);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 17 + (Math.min(Math.max(array[i], -2147483648), 2147483647) | 0) | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task DoubleArrayEmpty() => Check(
        """
        public static int Run(int x)
        {
            double[] a = [(double)x, (double)1, (double)2, (double)3];
            Span<double> s = a;
            s[(x & 3)..(x & 3)].Clear();
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Float64Array.of(x, 1, 2, 3);
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 17 + (Math.min(Math.max(array[i], -2147483648), 2147483647) | 0) | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task DoubleArrayAlias() => Check(
        """
        public static int Run(int x)
        {
            double[] a = [(double)x, (double)1, (double)2, (double)3];
            Span<double> s = a;
            ref double v = ref s[x & 1];
            s[..2].Clear();
            v++;
            int trace = 0;
            foreach (var value in s)
                trace = trace * 17 + (int)value;
            return trace * 17 + (int)s[x & 3];
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Float64Array.of(x, 1, 2, 3);
          array.fill(0, 0, 2);
          array[x & 1]++;
          let total = 0;
          for (let i = 0; i < 4; i++) {
            total = total * 17 + (Math.min(Math.max(array[i], -2147483648), 2147483647) | 0) | 0;
          }
          return total * 17 + (Math.min(Math.max(array[x & 3], -2147483648), 2147483647) | 0) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);
}
