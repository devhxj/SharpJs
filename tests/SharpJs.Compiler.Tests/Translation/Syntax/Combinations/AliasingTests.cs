using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax;

public sealed class AliasingTests : SyntaxTest
{
    [Fact]
    public Task LocalWrite() => Check(
        """
        static void Set(ref int m, int v) => m = v;

        public static int Run(int x)
        {
            int k = 0;
            int a = x;
            Set(ref a, x + 2);
            return (a) * 11 + k * 19 + x;
        }
        """,
        """
        import { CreateReference } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          let value = x;
          Set(CreateReference(() => value, $v => {
            value = $v | 0;
          }), x + 2 | 0);
          return value * 11 + x | 0;
        }
        function Set(m, v) {
          m.set(v | 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LocalOut() => Check(
        """
        static void Set(int v, out int m) => m = v + 2;

        public static int Run(int x)
        {
            int k = 0;
            int a = x;
            Set(x, out a);
            return (a) * 11 + k * 19 + x;
        }
        """,
        """
        import { CreateReference } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          let value = x;
          Set(x, CreateReference(() => value, $v => {
            value = $v | 0;
          }));
          return value * 11 + x | 0;
        }
        function Set(v, m) {
          m.set(v + 2 | 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LocalIn() => Check(
        """
        static int Read(in int n) => n * 2;

        public static int Run(int x)
        {
            int k = 0;
            int a = x;
            x = Read(in a);
            return (a) * 11 + k * 19 + x;
        }
        """,
        """
        import { CreateReference } from "./bcl/RuntimeModule.js";

        function Read(n) {
          return n.get() * 2 | 0;
        }
        export function Run(x) {
          x |= 0;
          let value = x;
          const value2 = Read(CreateReference(() => value, $v => {
            value = $v | 0;
          }));
          return value * 11 + value2 | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LocalAlias() => Check(
        """
        static void Both(ref int a, ref int b)
        {
            a++;
            b *= 2;
        }

        public static int Run(int x)
        {
            int k = 0;
            int a = x;
            Both(ref a, ref a);
            return (a) * 11 + k * 19 + x;
        }
        """,
        """
        import { CreateReference } from "./bcl/RuntimeModule.js";

        function Both(a, b) {
          a.set(a.get() + 1 | 0);
          b.set(b.get() * 2 | 0);
        }
        export function Run(x) {
          x |= 0;
          let value = x;
          Both(CreateReference(() => value, $v => {
            value = $v | 0;
          }), CreateReference(() => value, $v => {
            value = $v | 0;
          }));
          return value * 11 + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LocalRefLocal() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int a = x;
            ref int v1 = ref a;
            v1 += x++;
            return (a) * 11 + k * 19 + x;
        }
        """,
        """
        import { CreateReference } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          let value = x;
          const reference = CreateReference(() => value, $v => {
            value = $v | 0;
          });
          const value2 = reference.get() + x | 0;
          reference.set(value2);
          return value * 11 + (x + 1) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LocalReadonly() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int a = x;
            ref readonly int v1 = ref a;
            a++;
            x = v1;
            return (a) * 11 + k * 19 + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const value = x + 1 | 0;
          return value * 11 + value | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LocalSwap() => Check(
        """
        static void Swap(ref int a, ref int b) => (b, a) = (a, b);

        public static int Run(int x)
        {
            int k = 0;
            int a = x;
            Swap(ref a, ref x);
            return (a) * 11 + k * 19 + x;
        }
        """,
        """
        import { CreateReference } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          let value = x;
          Swap(CreateReference(() => value, $v => {
            value = $v | 0;
          }), CreateReference(() => x, $v => {
            x = $v | 0;
          }));
          return value * 11 + x | 0;
        }
        function Swap(a, b) {
          const value = a.get();
          const value2 = b.get();
          b.set(value | 0);
          a.set(value2 | 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LocalGeneric() => Check(
        """
        static void Set<T>(ref T m, T v) => m = v;

        public static int Run(int x)
        {
            int k = 0;
            int a = x;
            Set(ref a, x + 1);
            return (a) * 11 + k * 19 + x;
        }
        """,
        """
        import { CreateReference } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          let value = x;
          Set(CreateReference(() => value, $v => {
            value = $v | 0;
          }), x + 1 | 0);
          return value * 11 + x | 0;
        }
        function Set(m, v) {
          m.set(v | 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LocalForward() => Check(
        """
        static ref int Pass(ref int m) => ref m;

        public static int Run(int x)
        {
            int k = 0;
            int a = x;
            Pass(ref a)++;
            return (a) * 11 + k * 19 + x;
        }
        """,
        """
        import { CreateReference } from "./bcl/RuntimeModule.js";

        function Pass(m) {
          return m;
        }
        export function Run(x) {
          x |= 0;
          let value = x;
          const reference = Pass(CreateReference(() => value, $v => {
            value = $v | 0;
          }));
          const value2 = reference.get();
          reference.set(value2 + 1 | 0);
          return value * 11 + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LocalBeforeWrite() => Check(
        """
        static int Get(in int a, int b) => a * 10 + b;

        public static int Run(int x)
        {
            int k = 0;
            int a = x;
            x = Get(in a, ++a);
            return (a) * 11 + k * 19 + x;
        }
        """,
        """
        import { CreateReference } from "./bcl/RuntimeModule.js";

        function Get(a, b) {
          return a.get() * 10 + b | 0;
        }
        export function Run(x) {
          x |= 0;
          let total = x;
          const reference = CreateReference(() => total, $v => {
            total = $v | 0;
          });
          const value2 = total + 1 | 0;
          total = value2;
          const value = Get(reference, value2);
          return total * 11 + value | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StaticFieldWrite() => Check(
        """
        static int a;

        static void Set(ref int m, int v) => m = v;

        public static int Run(int x)
        {
            int k = 0;
            a = x;
            Set(ref a, x + 2);
            return (a) * 11 + k * 19 + x;
        }
        """,
        """
        import { CreateReference } from "./bcl/RuntimeModule.js";

        let a = 0;

        export function Run(x) {
          x |= 0;
          a = x;
          Set(CreateReference(() => a, $v => {
            a = $v | 0;
          }), x + 2 | 0);
          return a * 11 + x | 0;
        }
        function Set(m, v) {
          m.set(v | 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StaticFieldOut() => Check(
        """
        static int a;

        static void Set(int v, out int m) => m = v + 2;

        public static int Run(int x)
        {
            int k = 0;
            a = x;
            Set(x, out a);
            return (a) * 11 + k * 19 + x;
        }
        """,
        """
        import { CreateReference } from "./bcl/RuntimeModule.js";

        let a = 0;

        export function Run(x) {
          x |= 0;
          a = x;
          Set(x, CreateReference(() => a, $v => {
            a = $v | 0;
          }));
          return a * 11 + x | 0;
        }
        function Set(v, m) {
          m.set(v + 2 | 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StaticFieldIn() => Check(
        """
        static int a;

        static int Read(in int n) => n * 2;

        public static int Run(int x)
        {
            int k = 0;
            a = x;
            x = Read(in a);
            return (a) * 11 + k * 19 + x;
        }
        """,
        """
        import { CreateReference } from "./bcl/RuntimeModule.js";

        let a = 0;

        function Read(n) {
          return n.get() * 2 | 0;
        }
        export function Run(x) {
          x |= 0;
          a = x;
          const value = Read(CreateReference(() => a, $v => {
            a = $v | 0;
          }));
          return a * 11 + value | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StaticFieldAlias() => Check(
        """
        static int a;

        static void Both(ref int a, ref int b)
        {
            a++;
            b *= 2;
        }

        public static int Run(int x)
        {
            int k = 0;
            a = x;
            Both(ref a, ref a);
            return (a) * 11 + k * 19 + x;
        }
        """,
        """
        import { CreateReference } from "./bcl/RuntimeModule.js";

        let a = 0;

        function Both(a$1, b) {
          a$1.set(a$1.get() + 1 | 0);
          b.set(b.get() * 2 | 0);
        }
        export function Run(x) {
          x |= 0;
          a = x;
          Both(CreateReference(() => a, $v => {
            a = $v | 0;
          }), CreateReference(() => a, $v => {
            a = $v | 0;
          }));
          return a * 11 + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StaticFieldRefLocal() => Check(
        """
        static int a;

        public static int Run(int x)
        {
            int k = 0;
            a = x;
            ref int v1 = ref a;
            v1 += x++;
            return (a) * 11 + k * 19 + x;
        }
        """,
        """
        import { CreateReference } from "./bcl/RuntimeModule.js";

        let a = 0;

        export function Run(x) {
          x |= 0;
          a = x;
          const reference = CreateReference(() => a, $v => {
            a = $v | 0;
          });
          const value = reference.get() + x | 0;
          reference.set(value);
          return a * 11 + (x + 1) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StaticFieldReadonly() => Check(
        """
        static int a;

        public static int Run(int x)
        {
            int k = 0;
            a = x;
            ref readonly int v1 = ref a;
            a++;
            x = v1;
            return (a) * 11 + k * 19 + x;
        }
        """,
        """
        import { CreateReference } from "./bcl/RuntimeModule.js";

        let a = 0;

        export function Run(x) {
          x |= 0;
          a = x;
          const reference = CreateReference(() => a, $v => {
            a = $v | 0;
          });
          a = a + 1 | 0;
          const value = reference.get();
          return a * 11 + value | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StaticFieldSwap() => Check(
        """
        static int a;

        static void Swap(ref int a, ref int b) => (b, a) = (a, b);

        public static int Run(int x)
        {
            int k = 0;
            a = x;
            Swap(ref a, ref x);
            return (a) * 11 + k * 19 + x;
        }
        """,
        """
        import { CreateReference } from "./bcl/RuntimeModule.js";

        let a = 0;

        export function Run(x) {
          x |= 0;
          a = x | 0;
          Swap(CreateReference(() => a, $v => {
            a = $v | 0;
          }), CreateReference(() => x, $v => {
            x = $v | 0;
          }));
          return a * 11 + x | 0;
        }
        function Swap(a$1, b) {
          const value = a$1.get();
          const value2 = b.get();
          b.set(value | 0);
          a$1.set(value2 | 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StaticFieldGeneric() => Check(
        """
        static int a;

        static void Set<T>(ref T m, T v) => m = v;

        public static int Run(int x)
        {
            int k = 0;
            a = x;
            Set(ref a, x + 1);
            return (a) * 11 + k * 19 + x;
        }
        """,
        """
        import { CreateReference } from "./bcl/RuntimeModule.js";

        let a = 0;

        export function Run(x) {
          x |= 0;
          a = x;
          Set(CreateReference(() => a, $v => {
            a = $v | 0;
          }), x + 1 | 0);
          return a * 11 + x | 0;
        }
        function Set(m, v) {
          m.set(v | 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StaticFieldForward() => Check(
        """
        static int a;

        static ref int Pass(ref int m) => ref m;

        public static int Run(int x)
        {
            int k = 0;
            a = x;
            Pass(ref a)++;
            return (a) * 11 + k * 19 + x;
        }
        """,
        """
        import { CreateReference } from "./bcl/RuntimeModule.js";

        let a = 0;

        function Pass(m) {
          return m;
        }
        export function Run(x) {
          x |= 0;
          a = x;
          const reference = Pass(CreateReference(() => a, $v => {
            a = $v | 0;
          }));
          const value = reference.get();
          reference.set(value + 1 | 0);
          return a * 11 + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StaticFieldBeforeWrite() => Check(
        """
        static int a;

        static int Get(in int a, int b) => a * 10 + b;

        public static int Run(int x)
        {
            int k = 0;
            a = x;
            x = Get(in a, ++a);
            return (a) * 11 + k * 19 + x;
        }
        """,
        """
        import { CreateReference } from "./bcl/RuntimeModule.js";

        let a = 0;

        function Get(a$1, b) {
          return a$1.get() * 10 + b | 0;
        }
        export function Run(x) {
          x |= 0;
          a = x;
          const reference = CreateReference(() => a, $v => {
            a = $v | 0;
          });
          const value2 = a + 1 | 0;
          a = value2;
          const value = Get(reference, value2);
          return a * 11 + value | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ArrayWrite() => Check(
        """
        static void Set(ref int m, int v) => m = v;

        public static int Run(int x)
        {
            int k = 0;
            int[] a = [x, 2];
            Set(ref a[k++], x + 2);
            return (a[0]) * 11 + k * 19 + x;
        }
        """,
        """
        import { GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2);
          Set(GetArrayElementReference(array, 0, false), x + 2 | 0);
          return array[0] * 11 + 19 + x | 0;
        }
        function Set(m, v) {
          m.set(v | 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ArrayOut() => Check(
        """
        static void Set(int v, out int m) => m = v + 2;

        public static int Run(int x)
        {
            int k = 0;
            int[] a = [x, 2];
            Set(x, out a[k++]);
            return (a[0]) * 11 + k * 19 + x;
        }
        """,
        """
        import { GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2);
          Set(x, GetArrayElementReference(array, 0, false));
          return array[0] * 11 + 19 + x | 0;
        }
        function Set(v, m) {
          m.set(v + 2 | 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ArrayIn() => Check(
        """
        static int Read(in int n) => n * 2;

        public static int Run(int x)
        {
            int k = 0;
            int[] a = [x, 2];
            x = Read(in a[k++]);
            return (a[0]) * 11 + k * 19 + x;
        }
        """,
        """
        import { GetArrayElementReference } from "./bcl/ArrayModule.js";

        function Read(n) {
          return n.get() * 2 | 0;
        }
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2);
          const value = Read(GetArrayElementReference(array, 0, false));
          return array[0] * 11 + 19 + value | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ArrayAlias() => Check(
        """
        static void Both(ref int a, ref int b)
        {
            a++;
            b *= 2;
        }

        public static int Run(int x)
        {
            int k = 0;
            int[] a = [x, 2];
            Both(ref a[k++], ref a[0]);
            return (a[0]) * 11 + k * 19 + x;
        }
        """,
        """
        import { GetArrayElementReference } from "./bcl/ArrayModule.js";

        function Both(a, b) {
          a.set(a.get() + 1 | 0);
          b.set(b.get() * 2 | 0);
        }
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2);
          Both(GetArrayElementReference(array, 0, false), GetArrayElementReference(array, 0, false));
          return array[0] * 11 + 19 + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ArrayRefLocal() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int[] a = [x, 2];
            ref int v1 = ref a[k++];
            v1 += x++;
            return (a[0]) * 11 + k * 19 + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2);
          array[0] += x;
          return array[0] * 11 + 19 + (x + 1) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ArrayReadonly() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int[] a = [x, 2];
            ref readonly int v1 = ref a[k++];
            a[0]++;
            x = v1;
            return (a[0]) * 11 + k * 19 + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2);
          array[0]++;
          const value = array[0];
          return array[0] * 11 + 19 + value | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ArraySwap() => Check(
        """
        static void Swap(ref int a, ref int b) => (b, a) = (a, b);

        public static int Run(int x)
        {
            int k = 0;
            int[] a = [x, 2];
            Swap(ref a[k++], ref x);
            return (a[0]) * 11 + k * 19 + x;
        }
        """,
        """
        import { GetArrayElementReference } from "./bcl/ArrayModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2);
          Swap(GetArrayElementReference(array, 0, false), CreateReference(() => x, $v => {
            x = $v | 0;
          }));
          return array[0] * 11 + 19 + x | 0;
        }
        function Swap(a, b) {
          const value = a.get();
          const value2 = b.get();
          b.set(value | 0);
          a.set(value2 | 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ArrayGeneric() => Check(
        """
        static void Set<T>(ref T m, T v) => m = v;

        public static int Run(int x)
        {
            int k = 0;
            int[] a = [x, 2];
            Set(ref a[k++], x + 1);
            return (a[0]) * 11 + k * 19 + x;
        }
        """,
        """
        import { GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2);
          Set(GetArrayElementReference(array, 0, false), x + 1 | 0);
          return array[0] * 11 + 19 + x | 0;
        }
        function Set(m, v) {
          m.set(v | 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ArrayForward() => Check(
        """
        static ref int Pass(ref int m) => ref m;

        public static int Run(int x)
        {
            int k = 0;
            int[] a = [x, 2];
            Pass(ref a[k++])++;
            return (a[0]) * 11 + k * 19 + x;
        }
        """,
        """
        import { GetArrayElementReference } from "./bcl/ArrayModule.js";

        function Pass(m) {
          return m;
        }
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2);
          const reference = Pass(GetArrayElementReference(array, 0, false));
          const value = reference.get();
          reference.set(value + 1 | 0);
          return array[0] * 11 + 19 + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ArrayBeforeWrite() => Check(
        """
        static int Get(in int a, int b) => a * 10 + b;

        public static int Run(int x)
        {
            int k = 0;
            int[] a = [x, 2];
            x = Get(in a[k++], ++a[0]);
            return (a[0]) * 11 + k * 19 + x;
        }
        """,
        """
        import { GetArrayElementReference } from "./bcl/ArrayModule.js";

        function Get(a, b) {
          return a.get() * 10 + b | 0;
        }
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2);
          const reference = GetArrayElementReference(array, 0, false);
          const value2 = array[0] + 1 | 0;
          array[0] = value2;
          const value = Get(reference, value2);
          return array[0] * 11 + 19 + value | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task MatrixWrite() => Check(
        """
        static void Set(ref int m, int v) => m = v;

        public static int Run(int x)
        {
            int k = 0;
            int[, ] a =
            {
                {
                    x,
                    2
                }
            };
            Set(ref a[0, k++], x + 2);
            return (a[0, 0]) * 11 + k * 19 + x;
        }
        """,
        """
        import { RectangularAddress, RectangularArray, RectangularGet, RectangularSet } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x |= 0;
          const array = RectangularArray("System.Int32", [1, 2], Int32Array, null);
          RectangularSet(array, [0, 0], x);
          RectangularSet(array, [0, 1], 2);
          Set(RectangularAddress(array, [0, 0]), x + 2 | 0);
          return RectangularGet(array, [0, 0]) * 11 + 19 + x | 0;
        }
        function Set(m, v) {
          m.set(v | 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task MatrixOut() => Check(
        """
        static void Set(int v, out int m) => m = v + 2;

        public static int Run(int x)
        {
            int k = 0;
            int[, ] a =
            {
                {
                    x,
                    2
                }
            };
            Set(x, out a[0, k++]);
            return (a[0, 0]) * 11 + k * 19 + x;
        }
        """,
        """
        import { RectangularAddress, RectangularArray, RectangularGet, RectangularSet } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x |= 0;
          const array = RectangularArray("System.Int32", [1, 2], Int32Array, null);
          RectangularSet(array, [0, 0], x);
          RectangularSet(array, [0, 1], 2);
          Set(x, RectangularAddress(array, [0, 0]));
          return RectangularGet(array, [0, 0]) * 11 + 19 + x | 0;
        }
        function Set(v, m) {
          m.set(v + 2 | 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task MatrixIn() => Check(
        """
        static int Read(in int n) => n * 2;

        public static int Run(int x)
        {
            int k = 0;
            int[, ] a =
            {
                {
                    x,
                    2
                }
            };
            x = Read(in a[0, k++]);
            return (a[0, 0]) * 11 + k * 19 + x;
        }
        """,
        """
        import { RectangularAddress, RectangularArray, RectangularGet, RectangularSet } from "./bcl/ArrayModule.js";

        function Read(n) {
          return n.get() * 2 | 0;
        }
        export function Run(x) {
          x |= 0;
          const array = RectangularArray("System.Int32", [1, 2], Int32Array, null);
          RectangularSet(array, [0, 0], x);
          RectangularSet(array, [0, 1], 2);
          const value = Read(RectangularAddress(array, [0, 0]));
          return RectangularGet(array, [0, 0]) * 11 + 19 + value | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task MatrixAlias() => Check(
        """
        static void Both(ref int a, ref int b)
        {
            a++;
            b *= 2;
        }

        public static int Run(int x)
        {
            int k = 0;
            int[, ] a =
            {
                {
                    x,
                    2
                }
            };
            Both(ref a[0, k++], ref a[0, 0]);
            return (a[0, 0]) * 11 + k * 19 + x;
        }
        """,
        """
        import { RectangularAddress, RectangularArray, RectangularGet, RectangularSet } from "./bcl/ArrayModule.js";

        function Both(a, b) {
          a.set(a.get() + 1 | 0);
          b.set(b.get() * 2 | 0);
        }
        export function Run(x) {
          x |= 0;
          const array = RectangularArray("System.Int32", [1, 2], Int32Array, null);
          RectangularSet(array, [0, 0], x);
          RectangularSet(array, [0, 1], 2);
          Both(RectangularAddress(array, [0, 0]), RectangularAddress(array, [0, 0]));
          return RectangularGet(array, [0, 0]) * 11 + 19 + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task MatrixRefLocal() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int[, ] a =
            {
                {
                    x,
                    2
                }
            };
            ref int v1 = ref a[0, k++];
            v1 += x++;
            return (a[0, 0]) * 11 + k * 19 + x;
        }
        """,
        """
        import { RectangularAddress, RectangularArray, RectangularGet, RectangularSet } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x |= 0;
          const array = RectangularArray("System.Int32", [1, 2], Int32Array, null);
          RectangularSet(array, [0, 0], x);
          RectangularSet(array, [0, 1], 2);
          const reference = RectangularAddress(array, [0, 0]);
          const value = reference.get() + x | 0;
          reference.set(value);
          return RectangularGet(array, [0, 0]) * 11 + 19 + (x + 1) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task MatrixReadonly() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int[, ] a =
            {
                {
                    x,
                    2
                }
            };
            ref readonly int v1 = ref a[0, k++];
            a[0, 0]++;
            x = v1;
            return (a[0, 0]) * 11 + k * 19 + x;
        }
        """,
        """
        import { RectangularAddress, RectangularArray, RectangularGet, RectangularSet } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x |= 0;
          let reference;
          const array = RectangularArray("System.Int32", [1, 2], Int32Array, null);
          RectangularSet(array, [0, 0], x);
          RectangularSet(array, [0, 1], 2);
          reference = RectangularAddress(array, [0, 0]);
          const reference2 = RectangularAddress(array, [0, 0]);
          const value2 = reference2.get();
          reference2.set(value2 + 1 | 0);
          const value = reference.get();
          return RectangularGet(array, [0, 0]) * 11 + 19 + value | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task MatrixSwap() => Check(
        """
        static void Swap(ref int a, ref int b) => (b, a) = (a, b);

        public static int Run(int x)
        {
            int k = 0;
            int[, ] a =
            {
                {
                    x,
                    2
                }
            };
            Swap(ref a[0, k++], ref x);
            return (a[0, 0]) * 11 + k * 19 + x;
        }
        """,
        """
        import { RectangularAddress, RectangularArray, RectangularGet, RectangularSet } from "./bcl/ArrayModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const array = RectangularArray("System.Int32", [1, 2], Int32Array, null);
          RectangularSet(array, [0, 0], x);
          RectangularSet(array, [0, 1], 2);
          Swap(RectangularAddress(array, [0, 0]), CreateReference(() => x, $v => {
            x = $v | 0;
          }));
          return RectangularGet(array, [0, 0]) * 11 + 19 + x | 0;
        }
        function Swap(a, b) {
          const value = a.get();
          const value2 = b.get();
          b.set(value | 0);
          a.set(value2 | 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task MatrixGeneric() => Check(
        """
        static void Set<T>(ref T m, T v) => m = v;

        public static int Run(int x)
        {
            int k = 0;
            int[, ] a =
            {
                {
                    x,
                    2
                }
            };
            Set(ref a[0, k++], x + 1);
            return (a[0, 0]) * 11 + k * 19 + x;
        }
        """,
        """
        import { RectangularAddress, RectangularArray, RectangularGet, RectangularSet } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x |= 0;
          const array = RectangularArray("System.Int32", [1, 2], Int32Array, null);
          RectangularSet(array, [0, 0], x);
          RectangularSet(array, [0, 1], 2);
          Set(RectangularAddress(array, [0, 0]), x + 1 | 0);
          return RectangularGet(array, [0, 0]) * 11 + 19 + x | 0;
        }
        function Set(m, v) {
          m.set(v | 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task MatrixForward() => Check(
        """
        static ref int Pass(ref int m) => ref m;

        public static int Run(int x)
        {
            int k = 0;
            int[, ] a =
            {
                {
                    x,
                    2
                }
            };
            Pass(ref a[0, k++])++;
            return (a[0, 0]) * 11 + k * 19 + x;
        }
        """,
        """
        import { RectangularAddress, RectangularArray, RectangularGet, RectangularSet } from "./bcl/ArrayModule.js";

        function Pass(m) {
          return m;
        }
        export function Run(x) {
          x |= 0;
          const array = RectangularArray("System.Int32", [1, 2], Int32Array, null);
          RectangularSet(array, [0, 0], x);
          RectangularSet(array, [0, 1], 2);
          const reference = Pass(RectangularAddress(array, [0, 0]));
          const value = reference.get();
          reference.set(value + 1 | 0);
          return RectangularGet(array, [0, 0]) * 11 + 19 + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task MatrixBeforeWrite() => Check(
        """
        static int Get(in int a, int b) => a * 10 + b;

        public static int Run(int x)
        {
            int k = 0;
            int[, ] a =
            {
                {
                    x,
                    2
                }
            };
            x = Get(in a[0, k++], ++a[0, 0]);
            return (a[0, 0]) * 11 + k * 19 + x;
        }
        """,
        """
        import { RectangularAddress, RectangularArray, RectangularGet, RectangularSet } from "./bcl/ArrayModule.js";

        function Get(a, b) {
          return a.get() * 10 + b | 0;
        }
        export function Run(x) {
          x |= 0;
          const array = RectangularArray("System.Int32", [1, 2], Int32Array, null);
          RectangularSet(array, [0, 0], x);
          RectangularSet(array, [0, 1], 2);
          const reference2 = RectangularAddress(array, [0, 0]);
          const reference = RectangularAddress(array, [0, 0]);
          const value2 = reference.get() + 1 | 0;
          reference.set(value2);
          const value = Get(reference2, value2);
          return RectangularGet(array, [0, 0]) * 11 + 19 + value | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task JaggedWrite() => Check(
        """
        static void Set(ref int m, int v) => m = v;

        public static int Run(int x)
        {
            int k = 0;
            int[][] a = [[x, 2]];
            Set(ref a[k++][0], x + 2);
            return (a[0][0]) * 11 + k * 19 + x;
        }
        """,
        """
        import { GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2);
          Set(GetArrayElementReference(array, 0, false), x + 2 | 0);
          return array[0] * 11 + 19 + x | 0;
        }
        function Set(m, v) {
          m.set(v | 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task JaggedOut() => Check(
        """
        static void Set(int v, out int m) => m = v + 2;

        public static int Run(int x)
        {
            int k = 0;
            int[][] a = [[x, 2]];
            Set(x, out a[k++][0]);
            return (a[0][0]) * 11 + k * 19 + x;
        }
        """,
        """
        import { GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2);
          Set(x, GetArrayElementReference(array, 0, false));
          return array[0] * 11 + 19 + x | 0;
        }
        function Set(v, m) {
          m.set(v + 2 | 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task JaggedIn() => Check(
        """
        static int Read(in int n) => n * 2;

        public static int Run(int x)
        {
            int k = 0;
            int[][] a = [[x, 2]];
            x = Read(in a[k++][0]);
            return (a[0][0]) * 11 + k * 19 + x;
        }
        """,
        """
        import { GetArrayElementReference } from "./bcl/ArrayModule.js";

        function Read(n) {
          return n.get() * 2 | 0;
        }
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2);
          const value = Read(GetArrayElementReference(array, 0, false));
          return array[0] * 11 + 19 + value | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task JaggedAlias() => Check(
        """
        static void Both(ref int a, ref int b)
        {
            a++;
            b *= 2;
        }

        public static int Run(int x)
        {
            int k = 0;
            int[][] a = [[x, 2]];
            Both(ref a[k++][0], ref a[0][0]);
            return (a[0][0]) * 11 + k * 19 + x;
        }
        """,
        """
        import { GetArrayElementReference } from "./bcl/ArrayModule.js";

        function Both(a, b) {
          a.set(a.get() + 1 | 0);
          b.set(b.get() * 2 | 0);
        }
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2);
          Both(GetArrayElementReference(array, 0, false), GetArrayElementReference(array, 0, false));
          return array[0] * 11 + 19 + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task JaggedRefLocal() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int[][] a = [[x, 2]];
            ref int v1 = ref a[k++][0];
            v1 += x++;
            return (a[0][0]) * 11 + k * 19 + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2);
          array[0] += x;
          return array[0] * 11 + 19 + (x + 1) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task JaggedReadonly() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int[][] a = [[x, 2]];
            ref readonly int v1 = ref a[k++][0];
            a[0][0]++;
            x = v1;
            return (a[0][0]) * 11 + k * 19 + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2);
          array[0]++;
          const value = array[0];
          return array[0] * 11 + 19 + value | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task JaggedSwap() => Check(
        """
        static void Swap(ref int a, ref int b) => (b, a) = (a, b);

        public static int Run(int x)
        {
            int k = 0;
            int[][] a = [[x, 2]];
            Swap(ref a[k++][0], ref x);
            return (a[0][0]) * 11 + k * 19 + x;
        }
        """,
        """
        import { GetArrayElementReference } from "./bcl/ArrayModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2);
          Swap(GetArrayElementReference(array, 0, false), CreateReference(() => x, $v => {
            x = $v | 0;
          }));
          return array[0] * 11 + 19 + x | 0;
        }
        function Swap(a, b) {
          const value = a.get();
          const value2 = b.get();
          b.set(value | 0);
          a.set(value2 | 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task JaggedGeneric() => Check(
        """
        static void Set<T>(ref T m, T v) => m = v;

        public static int Run(int x)
        {
            int k = 0;
            int[][] a = [[x, 2]];
            Set(ref a[k++][0], x + 1);
            return (a[0][0]) * 11 + k * 19 + x;
        }
        """,
        """
        import { GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2);
          Set(GetArrayElementReference(array, 0, false), x + 1 | 0);
          return array[0] * 11 + 19 + x | 0;
        }
        function Set(m, v) {
          m.set(v | 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task JaggedForward() => Check(
        """
        static ref int Pass(ref int m) => ref m;

        public static int Run(int x)
        {
            int k = 0;
            int[][] a = [[x, 2]];
            Pass(ref a[k++][0])++;
            return (a[0][0]) * 11 + k * 19 + x;
        }
        """,
        """
        import { GetArrayElementReference } from "./bcl/ArrayModule.js";

        function Pass(m) {
          return m;
        }
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2);
          const reference = Pass(GetArrayElementReference(array, 0, false));
          const value = reference.get();
          reference.set(value + 1 | 0);
          return array[0] * 11 + 19 + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task JaggedBeforeWrite() => Check(
        """
        static int Get(in int a, int b) => a * 10 + b;

        public static int Run(int x)
        {
            int k = 0;
            int[][] a = [[x, 2]];
            x = Get(in a[k++][0], ++a[0][0]);
            return (a[0][0]) * 11 + k * 19 + x;
        }
        """,
        """
        import { GetArrayElementReference } from "./bcl/ArrayModule.js";

        function Get(a, b) {
          return a.get() * 10 + b | 0;
        }
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2);
          const reference = GetArrayElementReference(array, 0, false);
          const value2 = array[0] + 1 | 0;
          array[0] = value2;
          const value = Get(reference, value2);
          return array[0] * 11 + 19 + value | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TupleWrite() => Check(
        """
        static void Set(ref int m, int v) => m = v;

        public static int Run(int x)
        {
            int k = 0;
            var a = (N: x, M: 2);
            Set(ref a.N, x + 2);
            return (a.N) * 11 + k * 19 + x;
        }
        """,
        """
        import { TupleAddress, TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x |= 0;
          const value = TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, 2]);
          Set(TupleAddress(value, 1, 0), x + 2 | 0);
          return TupleGet(value, 1) * 11 + x | 0;
        }
        function Set(m, v) {
          m.set(v | 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TupleOut() => Check(
        """
        static void Set(int v, out int m) => m = v + 2;

        public static int Run(int x)
        {
            int k = 0;
            var a = (N: x, M: 2);
            Set(x, out a.N);
            return (a.N) * 11 + k * 19 + x;
        }
        """,
        """
        import { TupleAddress, TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x |= 0;
          const value = TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, 2]);
          Set(x, TupleAddress(value, 1, 0));
          return TupleGet(value, 1) * 11 + x | 0;
        }
        function Set(v, m) {
          m.set(v + 2 | 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TupleIn() => Check(
        """
        static int Read(in int n) => n * 2;

        public static int Run(int x)
        {
            int k = 0;
            var a = (N: x, M: 2);
            x = Read(in a.N);
            return (a.N) * 11 + k * 19 + x;
        }
        """,
        """
        import { TupleAddress, TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        function Read(n) {
          return n.get() * 2 | 0;
        }
        export function Run(x) {
          x |= 0;
          const value = TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, 2]);
          const value2 = Read(TupleAddress(value, 1, 0));
          return TupleGet(value, 1) * 11 + value2 | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TupleAlias() => Check(
        """
        static void Both(ref int a, ref int b)
        {
            a++;
            b *= 2;
        }

        public static int Run(int x)
        {
            int k = 0;
            var a = (N: x, M: 2);
            Both(ref a.N, ref a.N);
            return (a.N) * 11 + k * 19 + x;
        }
        """,
        """
        import { TupleAddress, TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        function Both(a, b) {
          a.set(a.get() + 1 | 0);
          b.set(b.get() * 2 | 0);
        }
        export function Run(x) {
          x |= 0;
          const value = TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, 2]);
          Both(TupleAddress(value, 1, 0), TupleAddress(value, 1, 0));
          return TupleGet(value, 1) * 11 + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TupleRefLocal() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            var a = (N: x, M: 2);
            ref int v1 = ref a.N;
            v1 += x++;
            return (a.N) * 11 + k * 19 + x;
        }
        """,
        """
        import { TupleAddress, TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x |= 0;
          const value = TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, 2]);
          const reference = TupleAddress(value, 1, 0);
          const value2 = reference.get() + x | 0;
          reference.set(value2);
          return TupleGet(value, 1) * 11 + (x + 1) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TupleReadonly() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            var a = (N: x, M: 2);
            ref readonly int v1 = ref a.N;
            a.N++;
            x = v1;
            return (a.N) * 11 + k * 19 + x;
        }
        """,
        """
        import { TupleAddress, TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x |= 0;
          const value = TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, 2]);
          const reference2 = TupleAddress(value, 1, 0);
          const reference = TupleAddress(value, 1, 0);
          const value3 = reference.get() + 1 | 0;
          reference.set(value3);
          const value2 = reference2.get();
          return TupleGet(value, 1) * 11 + value2 | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TupleSwap() => Check(
        """
        static void Swap(ref int a, ref int b) => (b, a) = (a, b);

        public static int Run(int x)
        {
            int k = 0;
            var a = (N: x, M: 2);
            Swap(ref a.N, ref x);
            return (a.N) * 11 + k * 19 + x;
        }
        """,
        """
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { TupleAddress, TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x |= 0;
          const value = TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, 2]);
          Swap(TupleAddress(value, 1, 0), CreateReference(() => x, $v => {
            x = $v | 0;
          }));
          return TupleGet(value, 1) * 11 + x | 0;
        }
        function Swap(a, b) {
          const value = a.get();
          const value2 = b.get();
          b.set(value | 0);
          a.set(value2 | 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TupleGeneric() => Check(
        """
        static void Set<T>(ref T m, T v) => m = v;

        public static int Run(int x)
        {
            int k = 0;
            var a = (N: x, M: 2);
            Set(ref a.N, x + 1);
            return (a.N) * 11 + k * 19 + x;
        }
        """,
        """
        import { TupleAddress, TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x |= 0;
          const value = TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, 2]);
          Set(TupleAddress(value, 1, 0), x + 1 | 0);
          return TupleGet(value, 1) * 11 + x | 0;
        }
        function Set(m, v) {
          m.set(v | 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TupleForward() => Check(
        """
        static ref int Pass(ref int m) => ref m;

        public static int Run(int x)
        {
            int k = 0;
            var a = (N: x, M: 2);
            Pass(ref a.N)++;
            return (a.N) * 11 + k * 19 + x;
        }
        """,
        """
        import { TupleAddress, TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        function Pass(m) {
          return m;
        }
        export function Run(x) {
          x |= 0;
          const value = TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, 2]);
          const reference = Pass(TupleAddress(value, 1, 0));
          const value2 = reference.get() + 1 | 0;
          reference.set(value2);
          return TupleGet(value, 1) * 11 + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TupleBeforeWrite() => Check(
        """
        static int Get(in int a, int b) => a * 10 + b;

        public static int Run(int x)
        {
            int k = 0;
            var a = (N: x, M: 2);
            x = Get(in a.N, ++a.N);
            return (a.N) * 11 + k * 19 + x;
        }
        """,
        """
        import { TupleAddress, TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        function Get(a, b) {
          return a.get() * 10 + b | 0;
        }
        export function Run(x) {
          x |= 0;
          const value = TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, 2]);
          const reference2 = TupleAddress(value, 1, 0);
          const reference = TupleAddress(value, 1, 0);
          const value2 = reference.get() + 1 | 0;
          reference.set(value2);
          const value3 = Get(reference2, value2);
          return TupleGet(value, 1) * 11 + value3 | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SpanWrite() => Check(
        """
        static void Set(ref int m, int v) => m = v;

        public static int Run(int x)
        {
            int k = 0;
            Span<int> a = stackalloc int[]
            {
                x,
                2
            };
            Set(ref a[k++], x + 2);
            return (a[0]) * 11 + k * 19 + x;
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { GetSpanItemReference } from "./bcl/SpanModule.js";

        export function Run(x) {
          x |= 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(8);
            MemoryStore(value2, x, 4, "Int32");
            MemoryStore(value2 + 4, 2, 4, "Int32");
            const value = SpanFromPointer(value2, 2, 4, "Int32", Int32Array);
            Set(GetSpanItemReference(value, 0), x + 2 | 0);
            return GetSpanItemReference(value, 0).get() * 11 + 19 + x | 0;
          } finally {
            MemoryRelease($memoryMark);
          }
        }
        function Set(m, v) {
          m.set(v | 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SpanOut() => Check(
        """
        static void Set(int v, out int m) => m = v + 2;

        public static int Run(int x)
        {
            int k = 0;
            Span<int> a = stackalloc int[]
            {
                x,
                2
            };
            Set(x, out a[k++]);
            return (a[0]) * 11 + k * 19 + x;
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { GetSpanItemReference } from "./bcl/SpanModule.js";

        export function Run(x) {
          x |= 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(8);
            MemoryStore(value2, x, 4, "Int32");
            MemoryStore(value2 + 4, 2, 4, "Int32");
            const value = SpanFromPointer(value2, 2, 4, "Int32", Int32Array);
            Set(x, GetSpanItemReference(value, 0));
            return GetSpanItemReference(value, 0).get() * 11 + 19 + x | 0;
          } finally {
            MemoryRelease($memoryMark);
          }
        }
        function Set(v, m) {
          m.set(v + 2 | 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SpanIn() => Check(
        """
        static int Read(in int n) => n * 2;

        public static int Run(int x)
        {
            int k = 0;
            Span<int> a = stackalloc int[]
            {
                x,
                2
            };
            x = Read(in a[k++]);
            return (a[0]) * 11 + k * 19 + x;
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { GetSpanItemReference } from "./bcl/SpanModule.js";

        function Read(n) {
          return n.get() * 2 | 0;
        }
        export function Run(x) {
          x |= 0;
          const $memoryMark = MemoryMark();
          try {
            const value3 = LocAlloc(8);
            MemoryStore(value3, x, 4, "Int32");
            MemoryStore(value3 + 4, 2, 4, "Int32");
            const value = SpanFromPointer(value3, 2, 4, "Int32", Int32Array);
            const value2 = Read(GetSpanItemReference(value, 0));
            return GetSpanItemReference(value, 0).get() * 11 + 19 + value2 | 0;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SpanAlias() => Check(
        """
        static void Both(ref int a, ref int b)
        {
            a++;
            b *= 2;
        }

        public static int Run(int x)
        {
            int k = 0;
            Span<int> a = stackalloc int[]
            {
                x,
                2
            };
            Both(ref a[k++], ref a[0]);
            return (a[0]) * 11 + k * 19 + x;
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { GetSpanItemReference } from "./bcl/SpanModule.js";

        function Both(a, b) {
          a.set(a.get() + 1 | 0);
          b.set(b.get() * 2 | 0);
        }
        export function Run(x) {
          x |= 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(8);
            MemoryStore(value2, x, 4, "Int32");
            MemoryStore(value2 + 4, 2, 4, "Int32");
            const value = SpanFromPointer(value2, 2, 4, "Int32", Int32Array);
            Both(GetSpanItemReference(value, 0), GetSpanItemReference(value, 0));
            return GetSpanItemReference(value, 0).get() * 11 + 19 + x | 0;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SpanRefLocal() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            Span<int> a = stackalloc int[]
            {
                x,
                2
            };
            ref int v1 = ref a[k++];
            v1 += x++;
            return (a[0]) * 11 + k * 19 + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2);
          array[0] += x;
          return array[0] * 11 + 19 + (x + 1) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SpanReadonly() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            Span<int> a = stackalloc int[]
            {
                x,
                2
            };
            ref readonly int v1 = ref a[k++];
            a[0]++;
            x = v1;
            return (a[0]) * 11 + k * 19 + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2);
          array[0]++;
          const value = array[0];
          return array[0] * 11 + 19 + value | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SpanSwap() => Check(
        """
        static void Swap(ref int a, ref int b) => (b, a) = (a, b);

        public static int Run(int x)
        {
            int k = 0;
            Span<int> a = stackalloc int[]
            {
                x,
                2
            };
            Swap(ref a[k++], ref x);
            return (a[0]) * 11 + k * 19 + x;
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { GetSpanItemReference } from "./bcl/SpanModule.js";

        export function Run(x) {
          x |= 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(8);
            MemoryStore(value2, x, 4, "Int32");
            MemoryStore(value2 + 4, 2, 4, "Int32");
            const value = SpanFromPointer(value2, 2, 4, "Int32", Int32Array);
            Swap(GetSpanItemReference(value, 0), CreateReference(() => x, $v => {
              x = $v | 0;
            }));
            return GetSpanItemReference(value, 0).get() * 11 + 19 + x | 0;
          } finally {
            MemoryRelease($memoryMark);
          }
        }
        function Swap(a, b) {
          const value = a.get();
          const value2 = b.get();
          b.set(value | 0);
          a.set(value2 | 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SpanGeneric() => Check(
        """
        static void Set<T>(ref T m, T v) => m = v;

        public static int Run(int x)
        {
            int k = 0;
            Span<int> a = stackalloc int[]
            {
                x,
                2
            };
            Set(ref a[k++], x + 1);
            return (a[0]) * 11 + k * 19 + x;
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { GetSpanItemReference } from "./bcl/SpanModule.js";

        export function Run(x) {
          x |= 0;
          const $memoryMark = MemoryMark();
          try {
            const value2 = LocAlloc(8);
            MemoryStore(value2, x, 4, "Int32");
            MemoryStore(value2 + 4, 2, 4, "Int32");
            const value = SpanFromPointer(value2, 2, 4, "Int32", Int32Array);
            Set(GetSpanItemReference(value, 0), x + 1 | 0);
            return GetSpanItemReference(value, 0).get() * 11 + 19 + x | 0;
          } finally {
            MemoryRelease($memoryMark);
          }
        }
        function Set(m, v) {
          m.set(v | 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SpanForward() => Check(
        """
        static ref int Pass(ref int m) => ref m;

        public static int Run(int x)
        {
            int k = 0;
            Span<int> a = stackalloc int[]
            {
                x,
                2
            };
            Pass(ref a[k++])++;
            return (a[0]) * 11 + k * 19 + x;
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { GetSpanItemReference } from "./bcl/SpanModule.js";

        function Pass(m) {
          return m;
        }
        export function Run(x) {
          x |= 0;
          const $memoryMark = MemoryMark();
          try {
            const value3 = LocAlloc(8);
            MemoryStore(value3, x, 4, "Int32");
            MemoryStore(value3 + 4, 2, 4, "Int32");
            const value = SpanFromPointer(value3, 2, 4, "Int32", Int32Array);
            const reference = Pass(GetSpanItemReference(value, 0));
            const value2 = reference.get();
            reference.set(value2 + 1 | 0);
            return GetSpanItemReference(value, 0).get() * 11 + 19 + x | 0;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SpanBeforeWrite() => Check(
        """
        static int Get(in int a, int b) => a * 10 + b;

        public static int Run(int x)
        {
            int k = 0;
            Span<int> a = stackalloc int[]
            {
                x,
                2
            };
            x = Get(in a[k++], ++a[0]);
            return (a[0]) * 11 + k * 19 + x;
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { GetSpanItemReference } from "./bcl/SpanModule.js";

        function Get(a, b) {
          return a.get() * 10 + b | 0;
        }
        export function Run(x) {
          x |= 0;
          const $memoryMark = MemoryMark();
          try {
            const value4 = LocAlloc(8);
            MemoryStore(value4, x, 4, "Int32");
            MemoryStore(value4 + 4, 2, 4, "Int32");
            const value = SpanFromPointer(value4, 2, 4, "Int32", Int32Array);
            const reference2 = GetSpanItemReference(value, 0);
            const reference = GetSpanItemReference(value, 0);
            const value3 = reference.get() + 1 | 0;
            reference.set(value3);
            const value2 = Get(reference2, value3);
            return GetSpanItemReference(value, 0).get() * 11 + 19 + value2 | 0;
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FieldWrite() => Check(
        """
        sealed class C
        {
            public int N;
        }

        static void Set(ref int m, int v) => m = v;

        public static int Run(int x)
        {
            int k = 0;
            var a = new C
            {
                N = x
            };
            Set(ref a.N, x + 2);
            return (a.N) * 11 + k * 19 + x;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          N = 0;
        }

        export function Run(x) {
          x |= 0;
          const c = new C;
          c.N = x;
          Set(($r => CreateReference(() => $r.N, $v => {
            $r.N = $v | 0;
          }))(EnsureNotNull(c)), x + 2 | 0);
          return c.N * 11 + x | 0;
        }
        function Set(m, v) {
          m.set(v | 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FieldOut() => Check(
        """
        sealed class C
        {
            public int N;
        }

        static void Set(int v, out int m) => m = v + 2;

        public static int Run(int x)
        {
            int k = 0;
            var a = new C
            {
                N = x
            };
            Set(x, out a.N);
            return (a.N) * 11 + k * 19 + x;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          N = 0;
        }

        export function Run(x) {
          x |= 0;
          const c = new C;
          c.N = x;
          Set(x, ($r => CreateReference(() => $r.N, $v => {
            $r.N = $v | 0;
          }))(EnsureNotNull(c)));
          return c.N * 11 + x | 0;
        }
        function Set(v, m) {
          m.set(v + 2 | 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FieldIn() => Check(
        """
        sealed class C
        {
            public int N;
        }

        static int Read(in int n) => n * 2;

        public static int Run(int x)
        {
            int k = 0;
            var a = new C
            {
                N = x
            };
            x = Read(in a.N);
            return (a.N) * 11 + k * 19 + x;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          N = 0;
        }

        function Read(n) {
          return n.get() * 2 | 0;
        }
        export function Run(x) {
          x |= 0;
          const c = new C;
          c.N = x;
          const value = Read(($r => CreateReference(() => $r.N, $v => {
            $r.N = $v | 0;
          }))(EnsureNotNull(c)));
          return c.N * 11 + value | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FieldAlias() => Check(
        """
        sealed class C
        {
            public int N;
        }

        static void Both(ref int a, ref int b)
        {
            a++;
            b *= 2;
        }

        public static int Run(int x)
        {
            int k = 0;
            var a = new C
            {
                N = x
            };
            Both(ref a.N, ref a.N);
            return (a.N) * 11 + k * 19 + x;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          N = 0;
        }

        function Both(a, b) {
          a.set(a.get() + 1 | 0);
          b.set(b.get() * 2 | 0);
        }
        export function Run(x) {
          x |= 0;
          const c = new C;
          c.N = x;
          Both(($r => CreateReference(() => $r.N, $v => {
            $r.N = $v | 0;
          }))(EnsureNotNull(c)), ($r => CreateReference(() => $r.N, $v => {
            $r.N = $v | 0;
          }))(EnsureNotNull(c)));
          return c.N * 11 + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FieldRefLocal() => Check(
        """
        sealed class C
        {
            public int N;
        }

        public static int Run(int x)
        {
            int k = 0;
            var a = new C
            {
                N = x
            };
            ref int v1 = ref a.N;
            v1 += x++;
            return (a.N) * 11 + k * 19 + x;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          N = 0;
        }

        export function Run(x) {
          x |= 0;
          const c = new C;
          c.N = x;
          const reference = ($r => CreateReference(() => $r.N, $v => {
            $r.N = $v | 0;
          }))(EnsureNotNull(c));
          const value = reference.get() + x | 0;
          reference.set(value);
          return c.N * 11 + (x + 1) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FieldReadonly() => Check(
        """
        sealed class C
        {
            public int N;
        }

        public static int Run(int x)
        {
            int k = 0;
            var a = new C
            {
                N = x
            };
            ref readonly int v1 = ref a.N;
            a.N++;
            x = v1;
            return (a.N) * 11 + k * 19 + x;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          N = 0;
        }

        export function Run(x) {
          x |= 0;
          let reference;
          const c = new C;
          c.N = x;
          reference = ($r => CreateReference(() => $r.N, $v => {
            $r.N = $v | 0;
          }))(EnsureNotNull(c));
          const n = c.N;
          c.N = n + 1 | 0;
          const value = reference.get();
          return c.N * 11 + value | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FieldSwap() => Check(
        """
        sealed class C
        {
            public int N;
        }

        static void Swap(ref int a, ref int b) => (b, a) = (a, b);

        public static int Run(int x)
        {
            int k = 0;
            var a = new C
            {
                N = x
            };
            Swap(ref a.N, ref x);
            return (a.N) * 11 + k * 19 + x;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          N = 0;
        }

        export function Run(x) {
          x |= 0;
          const c = new C;
          c.N = x | 0;
          Swap(($r => CreateReference(() => $r.N, $v => {
            $r.N = $v | 0;
          }))(EnsureNotNull(c)), CreateReference(() => x, $v => {
            x = $v | 0;
          }));
          return c.N * 11 + x | 0;
        }
        function Swap(a, b) {
          const value = a.get();
          const value2 = b.get();
          b.set(value | 0);
          a.set(value2 | 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FieldGeneric() => Check(
        """
        sealed class C
        {
            public int N;
        }

        static void Set<T>(ref T m, T v) => m = v;

        public static int Run(int x)
        {
            int k = 0;
            var a = new C
            {
                N = x
            };
            Set(ref a.N, x + 1);
            return (a.N) * 11 + k * 19 + x;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          N = 0;
        }

        export function Run(x) {
          x |= 0;
          const c = new C;
          c.N = x;
          Set(($r => CreateReference(() => $r.N, $v => {
            $r.N = $v | 0;
          }))(EnsureNotNull(c)), x + 1 | 0);
          return c.N * 11 + x | 0;
        }
        function Set(m, v) {
          m.set(v | 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FieldForward() => Check(
        """
        sealed class C
        {
            public int N;
        }

        static ref int Pass(ref int m) => ref m;

        public static int Run(int x)
        {
            int k = 0;
            var a = new C
            {
                N = x
            };
            Pass(ref a.N)++;
            return (a.N) * 11 + k * 19 + x;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          N = 0;
        }

        function Pass(m) {
          return m;
        }
        export function Run(x) {
          x |= 0;
          const c = new C;
          c.N = x;
          const reference = Pass(($r => CreateReference(() => $r.N, $v => {
            $r.N = $v | 0;
          }))(EnsureNotNull(c)));
          const value = reference.get();
          reference.set(value + 1 | 0);
          return c.N * 11 + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FieldBeforeWrite() => Check(
        """
        sealed class C
        {
            public int N;
        }

        static int Get(in int a, int b) => a * 10 + b;

        public static int Run(int x)
        {
            int k = 0;
            var a = new C
            {
                N = x
            };
            x = Get(in a.N, ++a.N);
            return (a.N) * 11 + k * 19 + x;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          N = 0;
        }

        function Get(a, b) {
          return a.get() * 10 + b | 0;
        }
        export function Run(x) {
          x |= 0;
          const c = new C;
          c.N = x;
          const reference = ($r => CreateReference(() => $r.N, $v => {
            $r.N = $v | 0;
          }))(EnsureNotNull(c));
          const value2 = c.N + 1 | 0;
          c.N = value2;
          const value = Get(reference, value2);
          return c.N * 11 + value | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StructArrayWrite() => Check(
        """
        struct C
        {
            public int N;
        }

        static void Set(ref int m, int v) => m = v;

        public static int Run(int x)
        {
            int k = 0;
            C[] a = [new C
            {
                N = x
            }

            ];
            Set(ref a[k++].N, x + 2);
            return (a[0].N) * 11 + k * 19 + x;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.N = $source.N;
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          const array = CreateArray(null, 1, "Probe/C", () => new C);
          let c = new C;
          c.N = x;
          SetArrayElement(array, 0, c, true);
          Set(($r => CreateReference(() => $r.N, $v => {
            $r.N = $v | 0;
          }))(GetArrayElement(array, 0, false)), x + 2 | 0);
          return GetArrayElement(array, 0, false).N * 11 + 19 + x | 0;
        }
        function Set(m, v) {
          m.set(v | 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StructArrayOut() => Check(
        """
        struct C
        {
            public int N;
        }

        static void Set(int v, out int m) => m = v + 2;

        public static int Run(int x)
        {
            int k = 0;
            C[] a = [new C
            {
                N = x
            }

            ];
            Set(x, out a[k++].N);
            return (a[0].N) * 11 + k * 19 + x;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.N = $source.N;
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          const array = CreateArray(null, 1, "Probe/C", () => new C);
          let c = new C;
          c.N = x;
          SetArrayElement(array, 0, c, true);
          Set(x, ($r => CreateReference(() => $r.N, $v => {
            $r.N = $v | 0;
          }))(GetArrayElement(array, 0, false)));
          return GetArrayElement(array, 0, false).N * 11 + 19 + x | 0;
        }
        function Set(v, m) {
          m.set(v + 2 | 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StructArrayIn() => Check(
        """
        struct C
        {
            public int N;
        }

        static int Read(in int n) => n * 2;

        public static int Run(int x)
        {
            int k = 0;
            C[] a = [new C
            {
                N = x
            }

            ];
            x = Read(in a[k++].N);
            return (a[0].N) * 11 + k * 19 + x;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.N = $source.N;
            return $c;
          }
        }

        function Read(n) {
          return n.get() * 2 | 0;
        }
        export function Run(x) {
          x |= 0;
          const array = CreateArray(null, 1, "Probe/C", () => new C);
          let c = new C;
          c.N = x;
          SetArrayElement(array, 0, c, true);
          const value = Read(($r => CreateReference(() => $r.N, $v => {
            $r.N = $v | 0;
          }))(GetArrayElement(array, 0, false)));
          return GetArrayElement(array, 0, false).N * 11 + 19 + value | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StructArrayAlias() => Check(
        """
        struct C
        {
            public int N;
        }

        static void Both(ref int a, ref int b)
        {
            a++;
            b *= 2;
        }

        public static int Run(int x)
        {
            int k = 0;
            C[] a = [new C
            {
                N = x
            }

            ];
            Both(ref a[k++].N, ref a[0].N);
            return (a[0].N) * 11 + k * 19 + x;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.N = $source.N;
            return $c;
          }
        }

        function Both(a, b) {
          a.set(a.get() + 1 | 0);
          b.set(b.get() * 2 | 0);
        }
        export function Run(x) {
          x |= 0;
          const array = CreateArray(null, 1, "Probe/C", () => new C);
          let c = new C;
          c.N = x;
          SetArrayElement(array, 0, c, true);
          Both(($r => CreateReference(() => $r.N, $v => {
            $r.N = $v | 0;
          }))(GetArrayElement(array, 0, false)), ($r => CreateReference(() => $r.N, $v => {
            $r.N = $v | 0;
          }))(GetArrayElement(array, 0, false)));
          return GetArrayElement(array, 0, false).N * 11 + 19 + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StructArrayRefLocal() => Check(
        """
        struct C
        {
            public int N;
        }

        public static int Run(int x)
        {
            int k = 0;
            C[] a = [new C
            {
                N = x
            }

            ];
            ref int v1 = ref a[k++].N;
            v1 += x++;
            return (a[0].N) * 11 + k * 19 + x;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.N = $source.N;
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          const array = CreateArray(null, 1, "Probe/C", () => new C);
          let c = new C;
          c.N = x;
          SetArrayElement(array, 0, c, true);
          const value = GetArrayElement(array, 0, false);
          value.N = value.N + x | 0;
          return GetArrayElement(array, 0, false).N * 11 + 19 + (x + 1) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StructArrayReadonly() => Check(
        """
        struct C
        {
            public int N;
        }

        public static int Run(int x)
        {
            int k = 0;
            C[] a = [new C
            {
                N = x
            }

            ];
            ref readonly int v1 = ref a[k++].N;
            a[0].N++;
            x = v1;
            return (a[0].N) * 11 + k * 19 + x;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.N = $source.N;
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          const array = CreateArray(null, 1, "Probe/C", () => new C);
          let c = new C;
          c.N = x;
          SetArrayElement(array, 0, c, true);
          const value2 = GetArrayElement(array, 0, false);
          const value = GetArrayElement(array, 0, false);
          value.N = value.N + 1 | 0;
          const n = value2.N;
          return GetArrayElement(array, 0, false).N * 11 + 19 + n | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StructArraySwap() => Check(
        """
        struct C
        {
            public int N;
        }

        static void Swap(ref int a, ref int b) => (b, a) = (a, b);

        public static int Run(int x)
        {
            int k = 0;
            C[] a = [new C
            {
                N = x
            }

            ];
            Swap(ref a[k++].N, ref x);
            return (a[0].N) * 11 + k * 19 + x;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.N = $source.N;
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          const array = CreateArray(null, 1, "Probe/C", () => new C);
          let c = new C;
          c.N = x | 0;
          SetArrayElement(array, 0, c, true);
          Swap(($r => CreateReference(() => $r.N, $v => {
            $r.N = $v | 0;
          }))(GetArrayElement(array, 0, false)), CreateReference(() => x, $v => {
            x = $v | 0;
          }));
          return GetArrayElement(array, 0, false).N * 11 + 19 + x | 0;
        }
        function Swap(a, b) {
          const value = a.get();
          const value2 = b.get();
          b.set(value | 0);
          a.set(value2 | 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StructArrayGeneric() => Check(
        """
        struct C
        {
            public int N;
        }

        static void Set<T>(ref T m, T v) => m = v;

        public static int Run(int x)
        {
            int k = 0;
            C[] a = [new C
            {
                N = x
            }

            ];
            Set(ref a[k++].N, x + 1);
            return (a[0].N) * 11 + k * 19 + x;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.N = $source.N;
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          const array = CreateArray(null, 1, "Probe/C", () => new C);
          let c = new C;
          c.N = x;
          SetArrayElement(array, 0, c, true);
          Set(($r => CreateReference(() => $r.N, $v => {
            $r.N = $v | 0;
          }))(GetArrayElement(array, 0, false)), x + 1 | 0);
          return GetArrayElement(array, 0, false).N * 11 + 19 + x | 0;
        }
        function Set(m, v) {
          m.set(v | 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StructArrayForward() => Check(
        """
        struct C
        {
            public int N;
        }

        static ref int Pass(ref int m) => ref m;

        public static int Run(int x)
        {
            int k = 0;
            C[] a = [new C
            {
                N = x
            }

            ];
            Pass(ref a[k++].N)++;
            return (a[0].N) * 11 + k * 19 + x;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.N = $source.N;
            return $c;
          }
        }

        function Pass(m) {
          return m;
        }
        export function Run(x) {
          x |= 0;
          const array = CreateArray(null, 1, "Probe/C", () => new C);
          let c = new C;
          c.N = x;
          SetArrayElement(array, 0, c, true);
          const reference = Pass(($r => CreateReference(() => $r.N, $v => {
            $r.N = $v | 0;
          }))(GetArrayElement(array, 0, false)));
          const value = reference.get();
          reference.set(value + 1 | 0);
          return GetArrayElement(array, 0, false).N * 11 + 19 + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StructArrayBeforeWrite() => Check(
        """
        struct C
        {
            public int N;
        }

        static int Get(in int a, int b) => a * 10 + b;

        public static int Run(int x)
        {
            int k = 0;
            C[] a = [new C
            {
                N = x
            }

            ];
            x = Get(in a[k++].N, ++a[0].N);
            return (a[0].N) * 11 + k * 19 + x;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.N = $source.N;
            return $c;
          }
        }

        function Get(a, b) {
          return a.get() * 10 + b | 0;
        }
        export function Run(x) {
          x |= 0;
          const array = CreateArray(null, 1, "Probe/C", () => new C);
          let c = new C;
          c.N = x;
          SetArrayElement(array, 0, c, true);
          const reference = ($r => CreateReference(() => $r.N, $v => {
            $r.N = $v | 0;
          }))(GetArrayElement(array, 0, false));
          const value = GetArrayElement(array, 0, false);
          const value3 = value.N + 1 | 0;
          value.N = value3;
          const value2 = Get(reference, value3);
          return GetArrayElement(array, 0, false).N * 11 + 19 + value2 | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RefReturnWrite() => Check(
        """
        static ref int At(int[] a, int i) => ref a[i];

        static void Set(ref int m, int v) => m = v;

        public static int Run(int x)
        {
            int k = 0;
            int[] a = [x, 2];
            Set(ref At(a, k++), x + 2);
            return (a[0]) * 11 + k * 19 + x;
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        function At(a, i) {
          return GetArrayElementReference(a, i, false);
        }
        export function Run(x) {
          x |= 0;
          const array = CreateArray(Int32Array, 2, "System.Int32", [x, 2]);
          Set(At(array, 0), x + 2 | 0);
          return array[0] * 11 + 19 + x | 0;
        }
        function Set(m, v) {
          m.set(v | 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RefReturnOut() => Check(
        """
        static ref int At(int[] a, int i) => ref a[i];

        static void Set(int v, out int m) => m = v + 2;

        public static int Run(int x)
        {
            int k = 0;
            int[] a = [x, 2];
            Set(x, out At(a, k++));
            return (a[0]) * 11 + k * 19 + x;
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        function At(a, i) {
          return GetArrayElementReference(a, i, false);
        }
        export function Run(x) {
          x |= 0;
          const array = CreateArray(Int32Array, 2, "System.Int32", [x, 2]);
          Set(x, At(array, 0));
          return array[0] * 11 + 19 + x | 0;
        }
        function Set(v, m) {
          m.set(v + 2 | 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RefReturnIn() => Check(
        """
        static ref int At(int[] a, int i) => ref a[i];

        static int Read(in int n) => n * 2;

        public static int Run(int x)
        {
            int k = 0;
            int[] a = [x, 2];
            x = Read(in At(a, k++));
            return (a[0]) * 11 + k * 19 + x;
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        function At(a, i) {
          return GetArrayElementReference(a, i, false);
        }
        function Read(n) {
          return n.get() * 2 | 0;
        }
        export function Run(x) {
          x |= 0;
          const array = CreateArray(Int32Array, 2, "System.Int32", [x, 2]);
          const value = Read(At(array, 0));
          return array[0] * 11 + 19 + value | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RefReturnAlias() => Check(
        """
        static ref int At(int[] a, int i) => ref a[i];

        static void Both(ref int a, ref int b)
        {
            a++;
            b *= 2;
        }

        public static int Run(int x)
        {
            int k = 0;
            int[] a = [x, 2];
            Both(ref At(a, k++), ref a[0]);
            return (a[0]) * 11 + k * 19 + x;
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        function At(a, i) {
          return GetArrayElementReference(a, i, false);
        }
        function Both(a, b) {
          a.set(a.get() + 1 | 0);
          b.set(b.get() * 2 | 0);
        }
        export function Run(x) {
          x |= 0;
          const array = CreateArray(Int32Array, 2, "System.Int32", [x, 2]);
          Both(At(array, 0), GetArrayElementReference(array, 0, false));
          return array[0] * 11 + 19 + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RefReturnRefLocal() => Check(
        """
        static ref int At(int[] a, int i) => ref a[i];

        public static int Run(int x)
        {
            int k = 0;
            int[] a = [x, 2];
            ref int v1 = ref At(a, k++);
            v1 += x++;
            return (a[0]) * 11 + k * 19 + x;
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        function At(a, i) {
          return GetArrayElementReference(a, i, false);
        }
        export function Run(x) {
          x |= 0;
          const array = CreateArray(Int32Array, 2, "System.Int32", [x, 2]);
          const reference = At(array, 0);
          const value = reference.get() + x | 0;
          reference.set(value);
          return array[0] * 11 + 19 + (x + 1) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RefReturnReadonly() => Check(
        """
        static ref int At(int[] a, int i) => ref a[i];

        public static int Run(int x)
        {
            int k = 0;
            int[] a = [x, 2];
            ref readonly int v1 = ref At(a, k++);
            a[0]++;
            x = v1;
            return (a[0]) * 11 + k * 19 + x;
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        function At(a, i) {
          return GetArrayElementReference(a, i, false);
        }
        export function Run(x) {
          x |= 0;
          let reference;
          const array = CreateArray(Int32Array, 2, "System.Int32", [x, 2]);
          reference = At(array, 0);
          array[0]++;
          const value = reference.get();
          return array[0] * 11 + 19 + value | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RefReturnSwap() => Check(
        """
        static ref int At(int[] a, int i) => ref a[i];

        static void Swap(ref int a, ref int b) => (b, a) = (a, b);

        public static int Run(int x)
        {
            int k = 0;
            int[] a = [x, 2];
            Swap(ref At(a, k++), ref x);
            return (a[0]) * 11 + k * 19 + x;
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";

        function At(a, i) {
          return GetArrayElementReference(a, i, false);
        }
        export function Run(x) {
          x |= 0;
          const array = CreateArray(Int32Array, 2, "System.Int32", [x, 2]);
          Swap(At(array, 0), CreateReference(() => x, $v => {
            x = $v | 0;
          }));
          return array[0] * 11 + 19 + x | 0;
        }
        function Swap(a, b) {
          const value = a.get();
          const value2 = b.get();
          b.set(value | 0);
          a.set(value2 | 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RefReturnGeneric() => Check(
        """
        static ref int At(int[] a, int i) => ref a[i];

        static void Set<T>(ref T m, T v) => m = v;

        public static int Run(int x)
        {
            int k = 0;
            int[] a = [x, 2];
            Set(ref At(a, k++), x + 1);
            return (a[0]) * 11 + k * 19 + x;
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        function At(a, i) {
          return GetArrayElementReference(a, i, false);
        }
        export function Run(x) {
          x |= 0;
          const array = CreateArray(Int32Array, 2, "System.Int32", [x, 2]);
          Set(At(array, 0), x + 1 | 0);
          return array[0] * 11 + 19 + x | 0;
        }
        function Set(m, v) {
          m.set(v | 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RefReturnForward() => Check(
        """
        static ref int At(int[] a, int i) => ref a[i];

        static ref int Pass(ref int m) => ref m;

        public static int Run(int x)
        {
            int k = 0;
            int[] a = [x, 2];
            Pass(ref At(a, k++))++;
            return (a[0]) * 11 + k * 19 + x;
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        function At(a, i) {
          return GetArrayElementReference(a, i, false);
        }
        function Pass(m) {
          return m;
        }
        export function Run(x) {
          x |= 0;
          const array = CreateArray(Int32Array, 2, "System.Int32", [x, 2]);
          const reference = Pass(At(array, 0));
          const value = reference.get();
          reference.set(value + 1 | 0);
          return array[0] * 11 + 19 + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RefReturnBeforeWrite() => Check(
        """
        static ref int At(int[] a, int i) => ref a[i];

        static int Get(in int a, int b) => a * 10 + b;

        public static int Run(int x)
        {
            int k = 0;
            int[] a = [x, 2];
            x = Get(in At(a, k++), ++a[0]);
            return (a[0]) * 11 + k * 19 + x;
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        function At(a, i) {
          return GetArrayElementReference(a, i, false);
        }
        function Get(a, b) {
          return a.get() * 10 + b | 0;
        }
        export function Run(x) {
          x |= 0;
          const array = CreateArray(Int32Array, 2, "System.Int32", [x, 2]);
          const reference = At(array, 0);
          const value2 = array[0] + 1 | 0;
          array[0] = value2;
          const value = Get(reference, value2);
          return array[0] * 11 + 19 + value | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ConditionalRefWrite() => Check(
        """
        static void Set(ref int m, int v) => m = v;

        public static int Run(int x)
        {
            int k = 0;
            int a = x, b = 3;
            ref int v = ref (x > 0 ? ref a : ref b);
            Set(ref v, x + 2);
            return ((a * 10 + b)) * 11 + k * 19 + x;
        }
        """,
        """
        import { CreateReference } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const value = 0;
          let value2 = x;
          let value3 = 3;
          Set(x <= 0 ? CreateReference(() => value3, $v => {
            value3 = $v | 0;
          }) : CreateReference(() => value2, $v => {
            value2 = $v | 0;
          }), x + 2 | 0);
          return (value2 * 10 + value3) * 11 + value * 19 + x | 0;
        }
        function Set(m, v) {
          m.set(v | 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ConditionalRefOut() => Check(
        """
        static void Set(int v, out int m) => m = v + 2;

        public static int Run(int x)
        {
            int k = 0;
            int a = x, b = 3;
            ref int v = ref (x > 0 ? ref a : ref b);
            Set(x, out v);
            return ((a * 10 + b)) * 11 + k * 19 + x;
        }
        """,
        """
        import { CreateReference } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const value = 0;
          let value2 = x;
          let value3 = 3;
          Set(x, x <= 0 ? CreateReference(() => value3, $v => {
            value3 = $v | 0;
          }) : CreateReference(() => value2, $v => {
            value2 = $v | 0;
          }));
          return (value2 * 10 + value3) * 11 + value * 19 + x | 0;
        }
        function Set(v, m) {
          m.set(v + 2 | 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ConditionalRefIn() => Check(
        """
        static int Read(in int n) => n * 2;

        public static int Run(int x)
        {
            int k = 0;
            int a = x, b = 3;
            ref int v = ref (x > 0 ? ref a : ref b);
            x = Read(in v);
            return ((a * 10 + b)) * 11 + k * 19 + x;
        }
        """,
        """
        import { CreateReference } from "./bcl/RuntimeModule.js";

        function Read(n) {
          return n.get() * 2 | 0;
        }
        export function Run(x) {
          x |= 0;
          const value = 0;
          let value2 = x;
          let value3 = 3;
          const value4 = Read(x <= 0 ? CreateReference(() => value3, $v => {
            value3 = $v | 0;
          }) : CreateReference(() => value2, $v => {
            value2 = $v | 0;
          }));
          return (value2 * 10 + value3) * 11 + value * 19 + value4 | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ConditionalRefAlias() => Check(
        """
        static void Both(ref int a, ref int b)
        {
            a++;
            b *= 2;
        }

        public static int Run(int x)
        {
            int k = 0;
            int a = x, b = 3;
            ref int v = ref (x > 0 ? ref a : ref b);
            Both(ref v, ref v);
            return ((a * 10 + b)) * 11 + k * 19 + x;
        }
        """,
        """
        import { CreateReference } from "./bcl/RuntimeModule.js";

        function Both(a, b) {
          a.set(a.get() + 1 | 0);
          b.set(b.get() * 2 | 0);
        }
        export function Run(x) {
          x |= 0;
          const value = 0;
          let value2 = x;
          let value3 = 3;
          const result = x <= 0 ? CreateReference(() => value3, $v => {
            value3 = $v | 0;
          }) : CreateReference(() => value2, $v => {
            value2 = $v | 0;
          });
          Both(result, result);
          return (value2 * 10 + value3) * 11 + value * 19 + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ConditionalRefRefLocal() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int a = x, b = 3;
            ref int v = ref (x > 0 ? ref a : ref b);
            ref int v1 = ref v;
            v1 += x++;
            return ((a * 10 + b)) * 11 + k * 19 + x;
        }
        """,
        """
        import { CreateReference } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const value = 0;
          let value2 = x;
          let value3 = 3;
          const result = x <= 0 ? CreateReference(() => value3, $v => {
            value3 = $v | 0;
          }) : CreateReference(() => value2, $v => {
            value2 = $v | 0;
          });
          const value4 = result.get() + x | 0;
          result.set(value4);
          return (value2 * 10 + value3) * 11 + value * 19 + (x + 1) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ConditionalRefReadonly() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int a = x, b = 3;
            ref int v = ref (x > 0 ? ref a : ref b);
            ref readonly int v1 = ref v;
            v++;
            x = v1;
            return ((a * 10 + b)) * 11 + k * 19 + x;
        }
        """,
        """
        import { CreateReference } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          let reference;
          const value = 0;
          let value2 = x;
          let value3 = 3;
          const result = x <= 0 ? CreateReference(() => value3, $v => {
            value3 = $v | 0;
          }) : CreateReference(() => value2, $v => {
            value2 = $v | 0;
          });
          reference = result;
          const reference2 = result;
          const value5 = reference2.get();
          reference2.set(value5 + 1 | 0);
          const value4 = reference.get();
          return (value2 * 10 + value3) * 11 + value * 19 + value4 | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ConditionalRefSwap() => Check(
        """
        static void Swap(ref int a, ref int b) => (b, a) = (a, b);

        public static int Run(int x)
        {
            int k = 0;
            int a = x, b = 3;
            ref int v = ref (x > 0 ? ref a : ref b);
            Swap(ref v, ref x);
            return ((a * 10 + b)) * 11 + k * 19 + x;
        }
        """,
        """
        import { CreateReference } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const value = 0;
          let value2 = x;
          let value3 = 3;
          Swap((x | 0) <= 0 ? CreateReference(() => value3, $v => {
            value3 = $v | 0;
          }) : CreateReference(() => value2, $v => {
            value2 = $v | 0;
          }), CreateReference(() => x, $v => {
            x = $v | 0;
          }));
          return (value2 * 10 + value3) * 11 + value * 19 + x | 0;
        }
        function Swap(a, b) {
          const value = a.get();
          const value2 = b.get();
          b.set(value | 0);
          a.set(value2 | 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ConditionalRefGeneric() => Check(
        """
        static void Set<T>(ref T m, T v) => m = v;

        public static int Run(int x)
        {
            int k = 0;
            int a = x, b = 3;
            ref int v = ref (x > 0 ? ref a : ref b);
            Set(ref v, x + 1);
            return ((a * 10 + b)) * 11 + k * 19 + x;
        }
        """,
        """
        import { CreateReference } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const value = 0;
          let value2 = x;
          let value3 = 3;
          Set(x <= 0 ? CreateReference(() => value3, $v => {
            value3 = $v | 0;
          }) : CreateReference(() => value2, $v => {
            value2 = $v | 0;
          }), x + 1 | 0);
          return (value2 * 10 + value3) * 11 + value * 19 + x | 0;
        }
        function Set(m, v) {
          m.set(v | 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ConditionalRefForward() => Check(
        """
        static ref int Pass(ref int m) => ref m;

        public static int Run(int x)
        {
            int k = 0;
            int a = x, b = 3;
            ref int v = ref (x > 0 ? ref a : ref b);
            Pass(ref v)++;
            return ((a * 10 + b)) * 11 + k * 19 + x;
        }
        """,
        """
        import { CreateReference } from "./bcl/RuntimeModule.js";

        function Pass(m) {
          return m;
        }
        export function Run(x) {
          x |= 0;
          const value = 0;
          let value2 = x;
          let value3 = 3;
          const reference = Pass(x <= 0 ? CreateReference(() => value3, $v => {
            value3 = $v | 0;
          }) : CreateReference(() => value2, $v => {
            value2 = $v | 0;
          }));
          const value4 = reference.get();
          reference.set(value4 + 1 | 0);
          return (value2 * 10 + value3) * 11 + value * 19 + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ConditionalRefBeforeWrite() => Check(
        """
        static int Get(in int a, int b) => a * 10 + b;

        public static int Run(int x)
        {
            int k = 0;
            int a = x, b = 3;
            ref int v = ref (x > 0 ? ref a : ref b);
            x = Get(in v, ++v);
            return ((a * 10 + b)) * 11 + k * 19 + x;
        }
        """,
        """
        import { CreateReference } from "./bcl/RuntimeModule.js";

        function Get(a, b) {
          return a.get() * 10 + b | 0;
        }
        export function Run(x) {
          x |= 0;
          const value = 0;
          let value2 = x;
          let value3 = 3;
          const result = x <= 0 ? CreateReference(() => value3, $v => {
            value3 = $v | 0;
          }) : CreateReference(() => value2, $v => {
            value2 = $v | 0;
          });
          const reference = result;
          const value5 = reference.get() + 1 | 0;
          reference.set(value5);
          const value4 = Get(result, value5);
          return (value2 * 10 + value3) * 11 + value * 19 + value4 | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);
}
