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
          x = x | 0;
          const value = 0;
          let value2 = x;
          Set(CreateReference(() => value2, $v => {
            value2 = $v | 0;
          }), x + 2 | 0);
          return (Math.imul(value2, 11) + Math.imul(value, 19) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          let value2 = x;
          Set(x, CreateReference(() => value2, $v => {
            value2 = $v | 0;
          }));
          return (Math.imul(value2, 11) + Math.imul(value, 19) | 0) + x | 0;
        }
        function Set(v, m) {
          const value = v + 2 | 0;
          m.set(value | 0);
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
          return Math.imul(n.get(), 2);
        }
        export function Run(x) {
          x = x | 0;
          const value = 0;
          let value2 = x;
          x = Read(CreateReference(() => value2, $v => {
            value2 = $v | 0;
          }));
          return (Math.imul(value2, 11) + Math.imul(value, 19) | 0) + x | 0;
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
          const value2 = a.get();
          a.set(value2 + 1 | 0);
          const value = b.get();
          b.set(Math.imul(value, 2) | 0);
        }
        export function Run(x) {
          x = x | 0;
          const value = 0;
          let value2 = x;
          Both(CreateReference(() => value2, $v => {
            value2 = $v | 0;
          }), CreateReference(() => value2, $v => {
            value2 = $v | 0;
          }));
          return (Math.imul(value2, 11) + Math.imul(value, 19) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          let value2 = x;
          const reference = CreateReference(() => value2, $v => {
            value2 = $v | 0;
          });
          const value5 = reference.get();
          const value4 = x;
          x = value4 + 1 | 0;
          const value3 = value5 + value4 | 0;
          reference.set(value3 | 0);
          return (Math.imul(value2, 11) + Math.imul(value, 19) | 0) + x | 0;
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
        import { CreateReference } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = 0;
          let total = x;
          const reference = CreateReference(() => total, $v => {
            total = $v | 0;
          });
          total = total + 1 | 0;
          x = reference.get();
          return (Math.imul(total, 11) + Math.imul(value, 19) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          let value2 = x;
          Swap(CreateReference(() => value2, $v => {
            value2 = $v | 0;
          }), CreateReference(() => x, $v => {
            x = $v | 0;
          }));
          return (Math.imul(value2, 11) + Math.imul(value, 19) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          let value2 = x;
          Set(CreateReference(() => value2, $v => {
            value2 = $v | 0;
          }), x + 1 | 0);
          return (Math.imul(value2, 11) + Math.imul(value, 19) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          let value2 = x;
          const reference = Pass(CreateReference(() => value2, $v => {
            value2 = $v | 0;
          }));
          const value3 = reference.get();
          reference.set(value3 + 1 | 0);
          return (Math.imul(value2, 11) + Math.imul(value, 19) | 0) + x | 0;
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
          return Math.imul(a.get(), 10) + b | 0;
        }
        export function Run(x) {
          x = x | 0;
          const value = 0;
          let total = x;
          const reference = CreateReference(() => total, $v => {
            total = $v | 0;
          });
          const value2 = total + 1 | 0;
          total = value2;
          x = Get(reference, value2);
          return (Math.imul(total, 11) + Math.imul(value, 19) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          a = x | 0;
          Set(CreateReference(() => a, $v => {
            a = $v | 0;
          }), x + 2 | 0);
          return (Math.imul(a, 11) + Math.imul(value, 19) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          a = x | 0;
          Set(x, CreateReference(() => a, $v => {
            a = $v | 0;
          }));
          return (Math.imul(a, 11) + Math.imul(value, 19) | 0) + x | 0;
        }
        function Set(v, m) {
          const value = v + 2 | 0;
          m.set(value | 0);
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
          return Math.imul(n.get(), 2);
        }
        export function Run(x) {
          x = x | 0;
          const value = 0;
          a = x | 0;
          x = Read(CreateReference(() => a, $v => {
            a = $v | 0;
          }));
          return (Math.imul(a, 11) + Math.imul(value, 19) | 0) + x | 0;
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
          const value2 = a$1.get();
          a$1.set(value2 + 1 | 0);
          const value = b.get();
          b.set(Math.imul(value, 2) | 0);
        }
        export function Run(x) {
          x = x | 0;
          const value = 0;
          a = x | 0;
          Both(CreateReference(() => a, $v => {
            a = $v | 0;
          }), CreateReference(() => a, $v => {
            a = $v | 0;
          }));
          return (Math.imul(a, 11) + Math.imul(value, 19) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          a = x | 0;
          const reference = CreateReference(() => a, $v => {
            a = $v | 0;
          });
          const value4 = reference.get();
          const value3 = x;
          x = value3 + 1 | 0;
          const value2 = value4 + value3 | 0;
          reference.set(value2 | 0);
          return (Math.imul(a, 11) + Math.imul(value, 19) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          a = x | 0;
          const reference = CreateReference(() => a, $v => {
            a = $v | 0;
          });
          a = a + 1 | 0;
          x = reference.get();
          return (Math.imul(a, 11) + Math.imul(value, 19) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          a = x | 0;
          Swap(CreateReference(() => a, $v => {
            a = $v | 0;
          }), CreateReference(() => x, $v => {
            x = $v | 0;
          }));
          return (Math.imul(a, 11) + Math.imul(value, 19) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          a = x | 0;
          Set(CreateReference(() => a, $v => {
            a = $v | 0;
          }), x + 1 | 0);
          return (Math.imul(a, 11) + Math.imul(value, 19) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          a = x | 0;
          const reference = Pass(CreateReference(() => a, $v => {
            a = $v | 0;
          }));
          const value2 = reference.get();
          reference.set(value2 + 1 | 0);
          return (Math.imul(a, 11) + Math.imul(value, 19) | 0) + x | 0;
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
          return Math.imul(a$1.get(), 10) + b | 0;
        }
        export function Run(x) {
          x = x | 0;
          const value = 0;
          a = x | 0;
          const reference = CreateReference(() => a, $v => {
            a = $v | 0;
          });
          const value2 = a + 1 | 0;
          a = value2 | 0;
          x = Get(reference, value2);
          return (Math.imul(a, 11) + Math.imul(value, 19) | 0) + x | 0;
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
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const array = CreateArray(Int32Array, 2, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          const value4 = array;
          const value3 = value;
          const value2 = value3 + 1 | 0;
          Set(GetArrayElementReference(value4, value3, false), x + 2 | 0);
          return (Math.imul(value4[0], 11) + Math.imul(value2, 19) | 0) + x | 0;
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
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const array = CreateArray(Int32Array, 2, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          const value3 = value;
          const value2 = value3 + 1 | 0;
          Set(x, GetArrayElementReference(array, value3, false));
          return (Math.imul(array[0], 11) + Math.imul(value2, 19) | 0) + x | 0;
        }
        function Set(v, m) {
          const value = v + 2 | 0;
          m.set(value | 0);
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
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        function Read(n) {
          return Math.imul(n.get(), 2);
        }
        export function Run(x) {
          x = x | 0;
          const value = 0;
          const array = CreateArray(Int32Array, 2, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          const value4 = array;
          const value3 = value;
          const value2 = value3 + 1 | 0;
          x = Read(GetArrayElementReference(value4, value3, false));
          return (Math.imul(value4[0], 11) + Math.imul(value2, 19) | 0) + x | 0;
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
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        function Both(a, b) {
          const value2 = a.get();
          a.set(value2 + 1 | 0);
          const value = b.get();
          b.set(Math.imul(value, 2) | 0);
        }
        export function Run(x) {
          x = x | 0;
          const value = 0;
          const array = CreateArray(Int32Array, 2, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          const value3 = value;
          const value2 = value3 + 1 | 0;
          Both(GetArrayElementReference(array, value3, false), GetArrayElementReference(array, 0, false));
          return (Math.imul(array[0], 11) + Math.imul(value2, 19) | 0) + x | 0;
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
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const array = CreateArray(Int32Array, 2, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          const value7 = array;
          const value6 = value;
          const value2 = value6 + 1 | 0;
          const reference = GetArrayElementReference(value7, value6, false);
          const value5 = reference.get();
          const value4 = x;
          x = value4 + 1 | 0;
          const value3 = value5 + value4 | 0;
          reference.set(value3 | 0);
          return (Math.imul(value7[0], 11) + Math.imul(value2, 19) | 0) + x | 0;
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
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          let reference;
          let total = 0;
          const array = CreateArray(Int32Array, 2, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          const value3 = array;
          const value2 = total;
          total = value2 + 1 | 0;
          reference = GetArrayElementReference(value3, value2, false);
          const reference2 = GetArrayElementReference(value3, 0, false);
          const value = reference2.get();
          reference2.set(value + 1 | 0);
          x = reference.get();
          return (Math.imul(value3[0], 11) + Math.imul(total, 19) | 0) + x | 0;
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
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const array = CreateArray(Int32Array, 2, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          const value4 = array;
          const value3 = value;
          const value2 = value3 + 1 | 0;
          Swap(GetArrayElementReference(value4, value3, false), CreateReference(() => x, $v => {
            x = $v | 0;
          }));
          return (Math.imul(value4[0], 11) + Math.imul(value2, 19) | 0) + x | 0;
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
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const array = CreateArray(Int32Array, 2, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          const value4 = array;
          const value3 = value;
          const value2 = value3 + 1 | 0;
          Set(GetArrayElementReference(value4, value3, false), x + 1 | 0);
          return (Math.imul(value4[0], 11) + Math.imul(value2, 19) | 0) + x | 0;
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
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        function Pass(m) {
          return m;
        }
        export function Run(x) {
          x = x | 0;
          let total = 0;
          const array = CreateArray(Int32Array, 2, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          const value3 = array;
          const value2 = total;
          total = value2 + 1 | 0;
          const reference = Pass(GetArrayElementReference(value3, value2, false));
          const value = reference.get();
          reference.set(value + 1 | 0);
          return (Math.imul(value3[0], 11) + Math.imul(total, 19) | 0) + x | 0;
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
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        function Get(a, b) {
          return Math.imul(a.get(), 10) + b | 0;
        }
        export function Run(x) {
          x = x | 0;
          let total = 0;
          const array = CreateArray(Int32Array, 2, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          const value2 = total;
          total = value2 + 1 | 0;
          const reference2 = GetArrayElementReference(array, value2, false);
          const reference = GetArrayElementReference(array, 0, false);
          const value = reference.get() + 1 | 0;
          reference.set(value | 0);
          x = Get(reference2, value);
          return (Math.imul(array[0], 11) + Math.imul(total, 19) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          const array = RectangularArray("System.Int32", [1, 2], Int32Array, null);
          RectangularSet(array, [0, 0], x);
          RectangularSet(array, [0, 1], 2);
          const value3 = value;
          const value2 = value3 + 1 | 0;
          Set(RectangularAddress(array, [0, value3]), x + 2 | 0);
          return (Math.imul(RectangularGet(array, [0, 0]), 11) + Math.imul(value2, 19) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          const array = RectangularArray("System.Int32", [1, 2], Int32Array, null);
          RectangularSet(array, [0, 0], x);
          RectangularSet(array, [0, 1], 2);
          const value2 = array;
          const value4 = value;
          const value3 = value4 + 1 | 0;
          Set(x, RectangularAddress(value2, [0, value4]));
          return (Math.imul(RectangularGet(value2, [0, 0]), 11) + Math.imul(value3, 19) | 0) + x | 0;
        }
        function Set(v, m) {
          const value = v + 2 | 0;
          m.set(value | 0);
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
          return Math.imul(n.get(), 2);
        }
        export function Run(x) {
          x = x | 0;
          const value = 0;
          const array = RectangularArray("System.Int32", [1, 2], Int32Array, null);
          RectangularSet(array, [0, 0], x);
          RectangularSet(array, [0, 1], 2);
          const value3 = value;
          const value2 = value3 + 1 | 0;
          x = Read(RectangularAddress(array, [0, value3]));
          return (Math.imul(RectangularGet(array, [0, 0]), 11) + Math.imul(value2, 19) | 0) + x | 0;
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
          const value2 = a.get();
          a.set(value2 + 1 | 0);
          const value = b.get();
          b.set(Math.imul(value, 2) | 0);
        }
        export function Run(x) {
          x = x | 0;
          const value = 0;
          const array = RectangularArray("System.Int32", [1, 2], Int32Array, null);
          RectangularSet(array, [0, 0], x);
          RectangularSet(array, [0, 1], 2);
          const value2 = array;
          const value4 = value;
          const value3 = value4 + 1 | 0;
          Both(RectangularAddress(value2, [0, value4]), RectangularAddress(value2, [0, 0]));
          return (Math.imul(RectangularGet(value2, [0, 0]), 11) + Math.imul(value3, 19) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          const array = RectangularArray("System.Int32", [1, 2], Int32Array, null);
          RectangularSet(array, [0, 0], x);
          RectangularSet(array, [0, 1], 2);
          const value6 = value;
          const value2 = value6 + 1 | 0;
          const reference = RectangularAddress(array, [0, value6]);
          const value5 = reference.get();
          const value4 = x;
          x = value4 + 1 | 0;
          const value3 = value5 + value4 | 0;
          reference.set(value3 | 0);
          return (Math.imul(RectangularGet(array, [0, 0]), 11) + Math.imul(value2, 19) | 0) + x | 0;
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
          x = x | 0;
          let reference;
          let total = 0;
          const array = RectangularArray("System.Int32", [1, 2], Int32Array, null);
          RectangularSet(array, [0, 0], x);
          RectangularSet(array, [0, 1], 2);
          const value2 = total;
          total = value2 + 1 | 0;
          reference = RectangularAddress(array, [0, value2]);
          const reference2 = RectangularAddress(array, [0, 0]);
          const value = reference2.get();
          reference2.set(value + 1 | 0);
          x = reference.get();
          return (Math.imul(RectangularGet(array, [0, 0]), 11) + Math.imul(total, 19) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          const array = RectangularArray("System.Int32", [1, 2], Int32Array, null);
          RectangularSet(array, [0, 0], x);
          RectangularSet(array, [0, 1], 2);
          const value3 = value;
          const value2 = value3 + 1 | 0;
          Swap(RectangularAddress(array, [0, value3]), CreateReference(() => x, $v => {
            x = $v | 0;
          }));
          return (Math.imul(RectangularGet(array, [0, 0]), 11) + Math.imul(value2, 19) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          const array = RectangularArray("System.Int32", [1, 2], Int32Array, null);
          RectangularSet(array, [0, 0], x);
          RectangularSet(array, [0, 1], 2);
          const value3 = value;
          const value2 = value3 + 1 | 0;
          Set(RectangularAddress(array, [0, value3]), x + 1 | 0);
          return (Math.imul(RectangularGet(array, [0, 0]), 11) + Math.imul(value2, 19) | 0) + x | 0;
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
          x = x | 0;
          let total = 0;
          const array = RectangularArray("System.Int32", [1, 2], Int32Array, null);
          RectangularSet(array, [0, 0], x);
          RectangularSet(array, [0, 1], 2);
          const value2 = total;
          total = value2 + 1 | 0;
          const reference = Pass(RectangularAddress(array, [0, value2]));
          const value = reference.get();
          reference.set(value + 1 | 0);
          return (Math.imul(RectangularGet(array, [0, 0]), 11) + Math.imul(total, 19) | 0) + x | 0;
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
          return Math.imul(a.get(), 10) + b | 0;
        }
        export function Run(x) {
          x = x | 0;
          let total = 0;
          const array = RectangularArray("System.Int32", [1, 2], Int32Array, null);
          RectangularSet(array, [0, 0], x);
          RectangularSet(array, [0, 1], 2);
          const value = array;
          const value3 = total;
          total = value3 + 1 | 0;
          const reference2 = RectangularAddress(value, [0, value3]);
          const reference = RectangularAddress(value, [0, 0]);
          const value2 = reference.get() + 1 | 0;
          reference.set(value2 | 0);
          x = Get(reference2, value2);
          return (Math.imul(RectangularGet(value, [0, 0]), 11) + Math.imul(total, 19) | 0) + x | 0;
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
        import { CreateArray, GetArrayElement, GetArrayElementReference, SetArrayElement } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const array2 = CreateArray(null, 1, "System.Int32[]", null);
          const array = CreateArray(Int32Array, 2, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          SetArrayElement(array2, 0, array, false);
          const value4 = array2;
          const value3 = value;
          const value2 = value3 + 1 | 0;
          Set(GetArrayElementReference(GetArrayElement(value4, value3, false), 0, false), x + 2 | 0);
          return (Math.imul(GetArrayElement(GetArrayElement(value4, 0, false), 0, false) | 0, 11) + Math.imul(value2, 19) | 0) + x | 0;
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
        import { CreateArray, GetArrayElement, GetArrayElementReference, SetArrayElement } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const array3 = CreateArray(null, 1, "System.Int32[]", null);
          const array2 = CreateArray(Int32Array, 2, "System.Int32", null);
          array2[0] = x;
          array2[1] = 2;
          SetArrayElement(array3, 0, array2, false);
          const array = array3;
          const value3 = value;
          const value2 = value3 + 1 | 0;
          Set(x, GetArrayElementReference(GetArrayElement(array, value3, false), 0, false));
          return (Math.imul(GetArrayElement(GetArrayElement(array, 0, false), 0, false) | 0, 11) + Math.imul(value2, 19) | 0) + x | 0;
        }
        function Set(v, m) {
          const value = v + 2 | 0;
          m.set(value | 0);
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
        import { CreateArray, GetArrayElement, GetArrayElementReference, SetArrayElement } from "./bcl/ArrayModule.js";

        function Read(n) {
          return Math.imul(n.get(), 2);
        }
        export function Run(x) {
          x = x | 0;
          const value = 0;
          const array2 = CreateArray(null, 1, "System.Int32[]", null);
          const array = CreateArray(Int32Array, 2, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          SetArrayElement(array2, 0, array, false);
          const value4 = array2;
          const value3 = value;
          const value2 = value3 + 1 | 0;
          x = Read(GetArrayElementReference(GetArrayElement(value4, value3, false), 0, false));
          return (Math.imul(GetArrayElement(GetArrayElement(value4, 0, false), 0, false) | 0, 11) + Math.imul(value2, 19) | 0) + x | 0;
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
        import { CreateArray, GetArrayElement, GetArrayElementReference, SetArrayElement } from "./bcl/ArrayModule.js";

        function Both(a, b) {
          const value2 = a.get();
          a.set(value2 + 1 | 0);
          const value = b.get();
          b.set(Math.imul(value, 2) | 0);
        }
        export function Run(x) {
          x = x | 0;
          const value = 0;
          const array3 = CreateArray(null, 1, "System.Int32[]", null);
          const array2 = CreateArray(Int32Array, 2, "System.Int32", null);
          array2[0] = x;
          array2[1] = 2;
          SetArrayElement(array3, 0, array2, false);
          const array = array3;
          const value3 = value;
          const value2 = value3 + 1 | 0;
          Both(GetArrayElementReference(GetArrayElement(array, value3, false), 0, false), GetArrayElementReference(GetArrayElement(array, 0, false), 0, false));
          return (Math.imul(GetArrayElement(GetArrayElement(array, 0, false), 0, false) | 0, 11) + Math.imul(value2, 19) | 0) + x | 0;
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
        import { CreateArray, GetArrayElement, GetArrayElementReference, SetArrayElement } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const array2 = CreateArray(null, 1, "System.Int32[]", null);
          const array = CreateArray(Int32Array, 2, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          SetArrayElement(array2, 0, array, false);
          const value7 = array2;
          const value6 = value;
          const value2 = value6 + 1 | 0;
          const reference = GetArrayElementReference(GetArrayElement(value7, value6, false), 0, false);
          const value5 = reference.get();
          const value4 = x;
          x = value4 + 1 | 0;
          const value3 = value5 + value4 | 0;
          reference.set(value3 | 0);
          return (Math.imul(GetArrayElement(GetArrayElement(value7, 0, false), 0, false) | 0, 11) + Math.imul(value2, 19) | 0) + x | 0;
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
        import { CreateArray, GetArrayElement, GetArrayElementReference, SetArrayElement } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          let reference;
          let total = 0;
          const array2 = CreateArray(null, 1, "System.Int32[]", null);
          const array = CreateArray(Int32Array, 2, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          SetArrayElement(array2, 0, array, false);
          const value3 = array2;
          const value2 = total;
          total = value2 + 1 | 0;
          reference = GetArrayElementReference(GetArrayElement(value3, value2, false), 0, false);
          const reference2 = GetArrayElementReference(GetArrayElement(value3, 0, false), 0, false);
          const value = reference2.get();
          reference2.set(value + 1 | 0);
          x = reference.get();
          return (Math.imul(GetArrayElement(GetArrayElement(value3, 0, false), 0, false) | 0, 11) + Math.imul(total, 19) | 0) + x | 0;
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
        import { CreateArray, GetArrayElement, GetArrayElementReference, SetArrayElement } from "./bcl/ArrayModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const array2 = CreateArray(null, 1, "System.Int32[]", null);
          const array = CreateArray(Int32Array, 2, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          SetArrayElement(array2, 0, array, false);
          const value4 = array2;
          const value3 = value;
          const value2 = value3 + 1 | 0;
          Swap(GetArrayElementReference(GetArrayElement(value4, value3, false), 0, false), CreateReference(() => x, $v => {
            x = $v | 0;
          }));
          return (Math.imul(GetArrayElement(GetArrayElement(value4, 0, false), 0, false) | 0, 11) + Math.imul(value2, 19) | 0) + x | 0;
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
        import { CreateArray, GetArrayElement, GetArrayElementReference, SetArrayElement } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const array2 = CreateArray(null, 1, "System.Int32[]", null);
          const array = CreateArray(Int32Array, 2, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          SetArrayElement(array2, 0, array, false);
          const value4 = array2;
          const value3 = value;
          const value2 = value3 + 1 | 0;
          Set(GetArrayElementReference(GetArrayElement(value4, value3, false), 0, false), x + 1 | 0);
          return (Math.imul(GetArrayElement(GetArrayElement(value4, 0, false), 0, false) | 0, 11) + Math.imul(value2, 19) | 0) + x | 0;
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
        import { CreateArray, GetArrayElement, GetArrayElementReference, SetArrayElement } from "./bcl/ArrayModule.js";

        function Pass(m) {
          return m;
        }
        export function Run(x) {
          x = x | 0;
          let total = 0;
          const array2 = CreateArray(null, 1, "System.Int32[]", null);
          const array = CreateArray(Int32Array, 2, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          SetArrayElement(array2, 0, array, false);
          const value3 = array2;
          const value2 = total;
          total = value2 + 1 | 0;
          const reference = Pass(GetArrayElementReference(GetArrayElement(value3, value2, false), 0, false));
          const value = reference.get();
          reference.set(value + 1 | 0);
          return (Math.imul(GetArrayElement(GetArrayElement(value3, 0, false), 0, false) | 0, 11) + Math.imul(total, 19) | 0) + x | 0;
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
        import { CreateArray, GetArrayElement, GetArrayElementReference, SetArrayElement } from "./bcl/ArrayModule.js";

        function Get(a, b) {
          return Math.imul(a.get(), 10) + b | 0;
        }
        export function Run(x) {
          x = x | 0;
          let total = 0;
          const array3 = CreateArray(null, 1, "System.Int32[]", null);
          const array2 = CreateArray(Int32Array, 2, "System.Int32", null);
          array2[0] = x;
          array2[1] = 2;
          SetArrayElement(array3, 0, array2, false);
          const array = array3;
          const value2 = total;
          total = value2 + 1 | 0;
          const reference2 = GetArrayElementReference(GetArrayElement(array, value2, false), 0, false);
          const reference = GetArrayElementReference(GetArrayElement(array, 0, false), 0, false);
          const value = reference.get() + 1 | 0;
          reference.set(value | 0);
          x = Get(reference2, value);
          return (Math.imul(GetArrayElement(GetArrayElement(array, 0, false), 0, false) | 0, 11) + Math.imul(total, 19) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          let value2 = TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, 2]);
          Set(TupleAddress(value2, 1, 0), x + 2 | 0);
          return (Math.imul(TupleGet(value2, 1), 11) + Math.imul(value, 19) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          let value2 = TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, 2]);
          Set(x, TupleAddress(value2, 1, 0));
          return (Math.imul(TupleGet(value2, 1), 11) + Math.imul(value, 19) | 0) + x | 0;
        }
        function Set(v, m) {
          const value = v + 2 | 0;
          m.set(value | 0);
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
          return Math.imul(n.get(), 2);
        }
        export function Run(x) {
          x = x | 0;
          const value = 0;
          let value2 = TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, 2]);
          x = Read(TupleAddress(value2, 1, 0));
          return (Math.imul(TupleGet(value2, 1), 11) + Math.imul(value, 19) | 0) + x | 0;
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
          const value2 = a.get();
          a.set(value2 + 1 | 0);
          const value = b.get();
          b.set(Math.imul(value, 2) | 0);
        }
        export function Run(x) {
          x = x | 0;
          const value = 0;
          let value2 = TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, 2]);
          Both(TupleAddress(value2, 1, 0), TupleAddress(value2, 1, 0));
          return (Math.imul(TupleGet(value2, 1), 11) + Math.imul(value, 19) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          let value2 = TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, 2]);
          const reference = TupleAddress(value2, 1, 0);
          const value5 = reference.get();
          const value4 = x;
          x = value4 + 1 | 0;
          const value3 = value5 + value4 | 0;
          reference.set(value3 | 0);
          return (Math.imul(TupleGet(value2, 1), 11) + Math.imul(value, 19) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          let value2 = TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, 2]);
          const reference2 = TupleAddress(value2, 1, 0);
          const reference = TupleAddress(value2, 1, 0);
          const value3 = reference.get() + 1 | 0;
          reference.set(value3 | 0);
          x = reference2.get();
          return (Math.imul(TupleGet(value2, 1), 11) + Math.imul(value, 19) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          let value2 = TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, 2]);
          Swap(TupleAddress(value2, 1, 0), CreateReference(() => x, $v => {
            x = $v | 0;
          }));
          return (Math.imul(TupleGet(value2, 1), 11) + Math.imul(value, 19) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          let value2 = TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, 2]);
          Set(TupleAddress(value2, 1, 0), x + 1 | 0);
          return (Math.imul(TupleGet(value2, 1), 11) + Math.imul(value, 19) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          let value2 = TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, 2]);
          const reference = Pass(TupleAddress(value2, 1, 0));
          const value3 = reference.get() + 1 | 0;
          reference.set(value3 | 0);
          return (Math.imul(TupleGet(value2, 1), 11) + Math.imul(value, 19) | 0) + x | 0;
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
          return Math.imul(a.get(), 10) + b | 0;
        }
        export function Run(x) {
          x = x | 0;
          const value = 0;
          let value2 = TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, 2]);
          const reference2 = TupleAddress(value2, 1, 0);
          const reference = TupleAddress(value2, 1, 0);
          const value3 = reference.get() + 1 | 0;
          reference.set(value3 | 0);
          x = Get(reference2, value3);
          return (Math.imul(TupleGet(value2, 1), 11) + Math.imul(value, 19) | 0) + x | 0;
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
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { GetSpanItemReference } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            let total = 0;
            const value3 = LocAlloc(8);
            MemoryStore(value3, x, 4, "Int32");
            MemoryStore(value3 + 4, 2, 4, "Int32");
            let value = SpanFromPointer(value3, 2, 4, "Int32", Int32Array);
            const reference = CreateReference(() => value, $v => {
              value = $v;
            });
            const value2 = total;
            total = value2 + 1 | 0;
            Set(GetSpanItemReference(reference, value2), x + 2 | 0);
            return (Math.imul(GetSpanItemReference(value, 0).get(), 11) + Math.imul(total, 19) | 0) + x | 0;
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
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { GetSpanItemReference } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            let total = 0;
            const value3 = LocAlloc(8);
            MemoryStore(value3, x, 4, "Int32");
            MemoryStore(value3 + 4, 2, 4, "Int32");
            let value = SpanFromPointer(value3, 2, 4, "Int32", Int32Array);
            const reference = CreateReference(() => value, $v => {
              value = $v;
            });
            const value2 = total;
            total = value2 + 1 | 0;
            Set(x, GetSpanItemReference(reference, value2));
            return (Math.imul(GetSpanItemReference(value, 0).get(), 11) + Math.imul(total, 19) | 0) + x | 0;
          } finally {
            MemoryRelease($memoryMark);
          }
        }
        function Set(v, m) {
          const value = v + 2 | 0;
          m.set(value | 0);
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
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { GetSpanItemReference } from "./bcl/SpanModule.js";

        function Read(n) {
          return Math.imul(n.get(), 2);
        }
        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            let total = 0;
            const value3 = LocAlloc(8);
            MemoryStore(value3, x, 4, "Int32");
            MemoryStore(value3 + 4, 2, 4, "Int32");
            let value = SpanFromPointer(value3, 2, 4, "Int32", Int32Array);
            const reference = CreateReference(() => value, $v => {
              value = $v;
            });
            const value2 = total;
            total = value2 + 1 | 0;
            x = Read(GetSpanItemReference(reference, value2));
            return (Math.imul(GetSpanItemReference(value, 0).get(), 11) + Math.imul(total, 19) | 0) + x | 0;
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
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { GetSpanItemReference } from "./bcl/SpanModule.js";

        function Both(a, b) {
          const value2 = a.get();
          a.set(value2 + 1 | 0);
          const value = b.get();
          b.set(Math.imul(value, 2) | 0);
        }
        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            let total = 0;
            const value3 = LocAlloc(8);
            MemoryStore(value3, x, 4, "Int32");
            MemoryStore(value3 + 4, 2, 4, "Int32");
            let value = SpanFromPointer(value3, 2, 4, "Int32", Int32Array);
            const reference = CreateReference(() => value, $v => {
              value = $v;
            });
            const value2 = total;
            total = value2 + 1 | 0;
            Both(GetSpanItemReference(reference, value2), GetSpanItemReference(value, 0));
            return (Math.imul(GetSpanItemReference(value, 0).get(), 11) + Math.imul(total, 19) | 0) + x | 0;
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
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { GetSpanItemReference } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            let total = 0;
            const value6 = LocAlloc(8);
            MemoryStore(value6, x, 4, "Int32");
            MemoryStore(value6 + 4, 2, 4, "Int32");
            let value = SpanFromPointer(value6, 2, 4, "Int32", Int32Array);
            const reference2 = CreateReference(() => value, $v => {
              value = $v;
            });
            const value5 = total;
            total = value5 + 1 | 0;
            const reference = GetSpanItemReference(reference2, value5);
            const value4 = reference.get();
            const value3 = x;
            x = value3 + 1 | 0;
            const value2 = value4 + value3 | 0;
            reference.set(value2 | 0);
            return (Math.imul(GetSpanItemReference(value, 0).get(), 11) + Math.imul(total, 19) | 0) + x | 0;
          } finally {
            MemoryRelease($memoryMark);
          }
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
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { GetSpanItemReference } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            let total = 0;
            const value4 = LocAlloc(8);
            MemoryStore(value4, x, 4, "Int32");
            MemoryStore(value4 + 4, 2, 4, "Int32");
            let value = SpanFromPointer(value4, 2, 4, "Int32", Int32Array);
            const reference3 = CreateReference(() => value, $v => {
              value = $v;
            });
            const value3 = total;
            total = value3 + 1 | 0;
            const reference2 = GetSpanItemReference(reference3, value3);
            const reference = GetSpanItemReference(value, 0);
            const value2 = reference.get();
            reference.set(value2 + 1 | 0);
            x = reference2.get();
            return (Math.imul(GetSpanItemReference(value, 0).get(), 11) + Math.imul(total, 19) | 0) + x | 0;
          } finally {
            MemoryRelease($memoryMark);
          }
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
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            let total = 0;
            const value3 = LocAlloc(8);
            MemoryStore(value3, x, 4, "Int32");
            MemoryStore(value3 + 4, 2, 4, "Int32");
            let value = SpanFromPointer(value3, 2, 4, "Int32", Int32Array);
            const reference = CreateReference(() => value, $v => {
              value = $v;
            });
            const value2 = total;
            total = value2 + 1 | 0;
            Swap(GetSpanItemReference(reference, value2), CreateReference(() => x, $v => {
              x = $v | 0;
            }));
            return (Math.imul(GetSpanItemReference(value, 0).get(), 11) + Math.imul(total, 19) | 0) + x | 0;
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
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { GetSpanItemReference } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            let total = 0;
            const value3 = LocAlloc(8);
            MemoryStore(value3, x, 4, "Int32");
            MemoryStore(value3 + 4, 2, 4, "Int32");
            let value = SpanFromPointer(value3, 2, 4, "Int32", Int32Array);
            const reference = CreateReference(() => value, $v => {
              value = $v;
            });
            const value2 = total;
            total = value2 + 1 | 0;
            Set(GetSpanItemReference(reference, value2), x + 1 | 0);
            return (Math.imul(GetSpanItemReference(value, 0).get(), 11) + Math.imul(total, 19) | 0) + x | 0;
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
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { GetSpanItemReference } from "./bcl/SpanModule.js";

        function Pass(m) {
          return m;
        }
        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            let total = 0;
            const value4 = LocAlloc(8);
            MemoryStore(value4, x, 4, "Int32");
            MemoryStore(value4 + 4, 2, 4, "Int32");
            let value = SpanFromPointer(value4, 2, 4, "Int32", Int32Array);
            const reference2 = CreateReference(() => value, $v => {
              value = $v;
            });
            const value3 = total;
            total = value3 + 1 | 0;
            const reference = Pass(GetSpanItemReference(reference2, value3));
            const value2 = reference.get();
            reference.set(value2 + 1 | 0);
            return (Math.imul(GetSpanItemReference(value, 0).get(), 11) + Math.imul(total, 19) | 0) + x | 0;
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
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { GetSpanItemReference } from "./bcl/SpanModule.js";

        function Get(a, b) {
          return Math.imul(a.get(), 10) + b | 0;
        }
        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            let total = 0;
            const value4 = LocAlloc(8);
            MemoryStore(value4, x, 4, "Int32");
            MemoryStore(value4 + 4, 2, 4, "Int32");
            let value = SpanFromPointer(value4, 2, 4, "Int32", Int32Array);
            const reference3 = CreateReference(() => value, $v => {
              value = $v;
            });
            const value3 = total;
            total = value3 + 1 | 0;
            const reference2 = GetSpanItemReference(reference3, value3);
            const reference = GetSpanItemReference(value, 0);
            const value2 = reference.get() + 1 | 0;
            reference.set(value2 | 0);
            x = Get(reference2, value2);
            return (Math.imul(GetSpanItemReference(value, 0).get(), 11) + Math.imul(total, 19) | 0) + x | 0;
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
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const c = C.$new();
          c.N = x | 0;
          const value2 = c;
          Set(($r => CreateReference(() => $r.N, $v => {
            $r.N = $v | 0;
          }))(EnsureNotNull(value2)), x + 2 | 0);
          return (Math.imul(value2.N, 11) + Math.imul(value, 19) | 0) + x | 0;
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
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const c = C.$new();
          c.N = x | 0;
          Set(x, ($r => CreateReference(() => $r.N, $v => {
            $r.N = $v | 0;
          }))(EnsureNotNull(c)));
          return (Math.imul(c.N, 11) + Math.imul(value, 19) | 0) + x | 0;
        }
        function Set(v, m) {
          const value = v + 2 | 0;
          m.set(value | 0);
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
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        function Read(n) {
          return Math.imul(n.get(), 2);
        }
        export function Run(x) {
          x = x | 0;
          const value = 0;
          const c = C.$new();
          c.N = x | 0;
          const value2 = c;
          x = Read(($r => CreateReference(() => $r.N, $v => {
            $r.N = $v | 0;
          }))(EnsureNotNull(value2)));
          return (Math.imul(value2.N, 11) + Math.imul(value, 19) | 0) + x | 0;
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
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        function Both(a, b) {
          const value2 = a.get();
          a.set(value2 + 1 | 0);
          const value = b.get();
          b.set(Math.imul(value, 2) | 0);
        }
        export function Run(x) {
          x = x | 0;
          const value = 0;
          const c = C.$new();
          c.N = x | 0;
          Both(($r => CreateReference(() => $r.N, $v => {
            $r.N = $v | 0;
          }))(EnsureNotNull(c)), ($r => CreateReference(() => $r.N, $v => {
            $r.N = $v | 0;
          }))(EnsureNotNull(c)));
          return (Math.imul(c.N, 11) + Math.imul(value, 19) | 0) + x | 0;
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
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const c = C.$new();
          c.N = x | 0;
          const value5 = c;
          const reference = ($r => CreateReference(() => $r.N, $v => {
            $r.N = $v | 0;
          }))(EnsureNotNull(value5));
          const value4 = reference.get();
          const value3 = x;
          x = value3 + 1 | 0;
          const value2 = value4 + value3 | 0;
          reference.set(value2 | 0);
          return (Math.imul(value5.N, 11) + Math.imul(value, 19) | 0) + x | 0;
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
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          let reference;
          const value = 0;
          const c = C.$new();
          c.N = x | 0;
          const value3 = c;
          reference = ($r => CreateReference(() => $r.N, $v => {
            $r.N = $v | 0;
          }))(EnsureNotNull(value3));
          const value2 = value3;
          const n = value2.N;
          value2.N = n + 1 | 0;
          x = reference.get();
          return (Math.imul(value3.N, 11) + Math.imul(value, 19) | 0) + x | 0;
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
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const c = C.$new();
          const value2 = x;
          c.N = value2 | 0;
          const value3 = c;
          Swap(($r => CreateReference(() => $r.N, $v => {
            $r.N = $v | 0;
          }))(EnsureNotNull(value3)), CreateReference(() => x, $v => {
            x = $v | 0;
          }));
          return (Math.imul(value3.N, 11) + Math.imul(value, 19) | 0) + x | 0;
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
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const c = C.$new();
          c.N = x | 0;
          const value2 = c;
          Set(($r => CreateReference(() => $r.N, $v => {
            $r.N = $v | 0;
          }))(EnsureNotNull(value2)), x + 1 | 0);
          return (Math.imul(value2.N, 11) + Math.imul(value, 19) | 0) + x | 0;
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
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        function Pass(m) {
          return m;
        }
        export function Run(x) {
          x = x | 0;
          const value = 0;
          const c = C.$new();
          c.N = x | 0;
          const value3 = c;
          const reference = Pass(($r => CreateReference(() => $r.N, $v => {
            $r.N = $v | 0;
          }))(EnsureNotNull(value3)));
          const value2 = reference.get();
          reference.set(value2 + 1 | 0);
          return (Math.imul(value3.N, 11) + Math.imul(value, 19) | 0) + x | 0;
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
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        function Get(a, b) {
          return Math.imul(a.get(), 10) + b | 0;
        }
        export function Run(x) {
          x = x | 0;
          const value = 0;
          const c = C.$new();
          c.N = x | 0;
          const reference = ($r => CreateReference(() => $r.N, $v => {
            $r.N = $v | 0;
          }))(EnsureNotNull(c));
          const value3 = c;
          const value2 = value3.N + 1 | 0;
          value3.N = value2 | 0;
          x = Get(reference, value2);
          return (Math.imul(c.N, 11) + Math.imul(value, 19) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          const array = CreateArray(null, 1, "Probe/C", () => new C);
          let c = new C;
          c.N = x | 0;
          SetArrayElement(array, 0, c, true);
          const value3 = value;
          const value2 = value3 + 1 | 0;
          Set(($r => CreateReference(() => $r.N, $v => {
            $r.N = $v | 0;
          }))(GetArrayElement(array, value3, false)), x + 2 | 0);
          return (Math.imul(GetArrayElement(array, 0, false).N, 11) + Math.imul(value2, 19) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          const array2 = CreateArray(null, 1, "Probe/C", () => new C);
          let c = new C;
          c.N = x | 0;
          SetArrayElement(array2, 0, c, true);
          const array = array2;
          const value3 = value;
          const value2 = value3 + 1 | 0;
          Set(x, ($r => CreateReference(() => $r.N, $v => {
            $r.N = $v | 0;
          }))(GetArrayElement(array, value3, false)));
          return (Math.imul(GetArrayElement(array, 0, false).N, 11) + Math.imul(value2, 19) | 0) + x | 0;
        }
        function Set(v, m) {
          const value = v + 2 | 0;
          m.set(value | 0);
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
          return Math.imul(n.get(), 2);
        }
        export function Run(x) {
          x = x | 0;
          const value = 0;
          const array = CreateArray(null, 1, "Probe/C", () => new C);
          let c = new C;
          c.N = x | 0;
          SetArrayElement(array, 0, c, true);
          const value3 = value;
          const value2 = value3 + 1 | 0;
          x = Read(($r => CreateReference(() => $r.N, $v => {
            $r.N = $v | 0;
          }))(GetArrayElement(array, value3, false)));
          return (Math.imul(GetArrayElement(array, 0, false).N, 11) + Math.imul(value2, 19) | 0) + x | 0;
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
          const value2 = a.get();
          a.set(value2 + 1 | 0);
          const value = b.get();
          b.set(Math.imul(value, 2) | 0);
        }
        export function Run(x) {
          x = x | 0;
          const value = 0;
          const array2 = CreateArray(null, 1, "Probe/C", () => new C);
          let c = new C;
          c.N = x | 0;
          SetArrayElement(array2, 0, c, true);
          const array = array2;
          const value3 = value;
          const value2 = value3 + 1 | 0;
          Both(($r => CreateReference(() => $r.N, $v => {
            $r.N = $v | 0;
          }))(GetArrayElement(array, value3, false)), ($r => CreateReference(() => $r.N, $v => {
            $r.N = $v | 0;
          }))(GetArrayElement(array, 0, false)));
          return (Math.imul(GetArrayElement(array, 0, false).N, 11) + Math.imul(value2, 19) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          const array = CreateArray(null, 1, "Probe/C", () => new C);
          let c = new C;
          c.N = x | 0;
          SetArrayElement(array, 0, c, true);
          const value5 = value;
          const value2 = value5 + 1 | 0;
          const value3 = GetArrayElement(array, value5, false);
          const n = value3.N;
          const value4 = x;
          x = value4 + 1 | 0;
          value3.N = n + value4 | 0;
          return (Math.imul(GetArrayElement(array, 0, false).N, 11) + Math.imul(value2, 19) | 0) + x | 0;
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
          x = x | 0;
          let total = 0;
          const array = CreateArray(null, 1, "Probe/C", () => new C);
          let c = new C;
          c.N = x | 0;
          SetArrayElement(array, 0, c, true);
          const value3 = total;
          total = value3 + 1 | 0;
          const value2 = GetArrayElement(array, value3, false);
          const value = GetArrayElement(array, 0, false);
          value.N = value.N + 1 | 0;
          x = value2.N;
          return (Math.imul(GetArrayElement(array, 0, false).N, 11) + Math.imul(total, 19) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          const array = CreateArray(null, 1, "Probe/C", () => new C);
          let c = new C;
          c.N = x | 0;
          SetArrayElement(array, 0, c, true);
          const value3 = value;
          const value2 = value3 + 1 | 0;
          Swap(($r => CreateReference(() => $r.N, $v => {
            $r.N = $v | 0;
          }))(GetArrayElement(array, value3, false)), CreateReference(() => x, $v => {
            x = $v | 0;
          }));
          return (Math.imul(GetArrayElement(array, 0, false).N, 11) + Math.imul(value2, 19) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          const array = CreateArray(null, 1, "Probe/C", () => new C);
          let c = new C;
          c.N = x | 0;
          SetArrayElement(array, 0, c, true);
          const value3 = value;
          const value2 = value3 + 1 | 0;
          Set(($r => CreateReference(() => $r.N, $v => {
            $r.N = $v | 0;
          }))(GetArrayElement(array, value3, false)), x + 1 | 0);
          return (Math.imul(GetArrayElement(array, 0, false).N, 11) + Math.imul(value2, 19) | 0) + x | 0;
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
          x = x | 0;
          let total = 0;
          const array = CreateArray(null, 1, "Probe/C", () => new C);
          let c = new C;
          c.N = x | 0;
          SetArrayElement(array, 0, c, true);
          const value2 = total;
          total = value2 + 1 | 0;
          const reference = Pass(($r => CreateReference(() => $r.N, $v => {
            $r.N = $v | 0;
          }))(GetArrayElement(array, value2, false)));
          const value = reference.get();
          reference.set(value + 1 | 0);
          return (Math.imul(GetArrayElement(array, 0, false).N, 11) + Math.imul(total, 19) | 0) + x | 0;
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
          return Math.imul(a.get(), 10) + b | 0;
        }
        export function Run(x) {
          x = x | 0;
          let total = 0;
          const array2 = CreateArray(null, 1, "Probe/C", () => new C);
          let c = new C;
          c.N = x | 0;
          SetArrayElement(array2, 0, c, true);
          const array = array2;
          const value3 = total;
          total = value3 + 1 | 0;
          const reference = ($r => CreateReference(() => $r.N, $v => {
            $r.N = $v | 0;
          }))(GetArrayElement(array, value3, false));
          const value = GetArrayElement(array, 0, false);
          const value2 = value.N + 1 | 0;
          value.N = value2 | 0;
          x = Get(reference, value2);
          return (Math.imul(GetArrayElement(array, 0, false).N, 11) + Math.imul(total, 19) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          const array = CreateArray(Int32Array, 2, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          const value4 = array;
          const value3 = value;
          const value2 = value3 + 1 | 0;
          Set(At(value4, value3), x + 2 | 0);
          return (Math.imul(value4[0], 11) + Math.imul(value2, 19) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          const array = CreateArray(Int32Array, 2, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          const value3 = value;
          const value2 = value3 + 1 | 0;
          Set(x, At(array, value3));
          return (Math.imul(array[0], 11) + Math.imul(value2, 19) | 0) + x | 0;
        }
        function Set(v, m) {
          const value = v + 2 | 0;
          m.set(value | 0);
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
          return Math.imul(n.get(), 2);
        }
        export function Run(x) {
          x = x | 0;
          const value = 0;
          const array = CreateArray(Int32Array, 2, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          const value4 = array;
          const value3 = value;
          const value2 = value3 + 1 | 0;
          x = Read(At(value4, value3));
          return (Math.imul(value4[0], 11) + Math.imul(value2, 19) | 0) + x | 0;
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
          const value2 = a.get();
          a.set(value2 + 1 | 0);
          const value = b.get();
          b.set(Math.imul(value, 2) | 0);
        }
        export function Run(x) {
          x = x | 0;
          const value = 0;
          const array = CreateArray(Int32Array, 2, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          const value3 = value;
          const value2 = value3 + 1 | 0;
          Both(At(array, value3), GetArrayElementReference(array, 0, false));
          return (Math.imul(array[0], 11) + Math.imul(value2, 19) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          const array = CreateArray(Int32Array, 2, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          const value7 = array;
          const value6 = value;
          const value2 = value6 + 1 | 0;
          const reference = At(value7, value6);
          const value5 = reference.get();
          const value4 = x;
          x = value4 + 1 | 0;
          const value3 = value5 + value4 | 0;
          reference.set(value3 | 0);
          return (Math.imul(value7[0], 11) + Math.imul(value2, 19) | 0) + x | 0;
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
          x = x | 0;
          let reference;
          let total = 0;
          const array = CreateArray(Int32Array, 2, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          const value3 = array;
          const value2 = total;
          total = value2 + 1 | 0;
          reference = At(value3, value2);
          const reference2 = GetArrayElementReference(value3, 0, false);
          const value = reference2.get();
          reference2.set(value + 1 | 0);
          x = reference.get();
          return (Math.imul(value3[0], 11) + Math.imul(total, 19) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          const array = CreateArray(Int32Array, 2, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          const value4 = array;
          const value3 = value;
          const value2 = value3 + 1 | 0;
          Swap(At(value4, value3), CreateReference(() => x, $v => {
            x = $v | 0;
          }));
          return (Math.imul(value4[0], 11) + Math.imul(value2, 19) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          const array = CreateArray(Int32Array, 2, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          const value4 = array;
          const value3 = value;
          const value2 = value3 + 1 | 0;
          Set(At(value4, value3), x + 1 | 0);
          return (Math.imul(value4[0], 11) + Math.imul(value2, 19) | 0) + x | 0;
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
          x = x | 0;
          let total = 0;
          const array = CreateArray(Int32Array, 2, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          const value3 = array;
          const value2 = total;
          total = value2 + 1 | 0;
          const reference = Pass(At(value3, value2));
          const value = reference.get();
          reference.set(value + 1 | 0);
          return (Math.imul(value3[0], 11) + Math.imul(total, 19) | 0) + x | 0;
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
          return Math.imul(a.get(), 10) + b | 0;
        }
        export function Run(x) {
          x = x | 0;
          let total = 0;
          const array = CreateArray(Int32Array, 2, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          const value2 = total;
          total = value2 + 1 | 0;
          const reference2 = At(array, value2);
          const reference = GetArrayElementReference(array, 0, false);
          const value = reference.get() + 1 | 0;
          reference.set(value | 0);
          x = Get(reference2, value);
          return (Math.imul(array[0], 11) + Math.imul(total, 19) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          let value2 = x;
          let value3 = 3;
          Set(x <= 0 ? CreateReference(() => value3, $v => {
            value3 = $v | 0;
          }) : CreateReference(() => value2, $v => {
            value2 = $v | 0;
          }), x + 2 | 0);
          return (Math.imul(Math.imul(value2, 10) + value3 | 0, 11) + Math.imul(value, 19) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          let value2 = x;
          let value3 = 3;
          Set(x, x <= 0 ? CreateReference(() => value3, $v => {
            value3 = $v | 0;
          }) : CreateReference(() => value2, $v => {
            value2 = $v | 0;
          }));
          return (Math.imul(Math.imul(value2, 10) + value3 | 0, 11) + Math.imul(value, 19) | 0) + x | 0;
        }
        function Set(v, m) {
          const value = v + 2 | 0;
          m.set(value | 0);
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
          return Math.imul(n.get(), 2);
        }
        export function Run(x) {
          x = x | 0;
          const value = 0;
          let value2 = x;
          let value3 = 3;
          x = Read((x | 0) <= 0 ? CreateReference(() => value3, $v => {
            value3 = $v | 0;
          }) : CreateReference(() => value2, $v => {
            value2 = $v | 0;
          }));
          return (Math.imul(Math.imul(value2, 10) + value3 | 0, 11) + Math.imul(value, 19) | 0) + x | 0;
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
          const value2 = a.get();
          a.set(value2 + 1 | 0);
          const value = b.get();
          b.set(Math.imul(value, 2) | 0);
        }
        export function Run(x) {
          x = x | 0;
          const value = 0;
          let value2 = x;
          let value3 = 3;
          const result = x <= 0 ? CreateReference(() => value3, $v => {
            value3 = $v | 0;
          }) : CreateReference(() => value2, $v => {
            value2 = $v | 0;
          });
          Both(result, result);
          return (Math.imul(Math.imul(value2, 10) + value3 | 0, 11) + Math.imul(value, 19) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          let value2 = x;
          let value3 = 3;
          const result = x <= 0 ? CreateReference(() => value3, $v => {
            value3 = $v | 0;
          }) : CreateReference(() => value2, $v => {
            value2 = $v | 0;
          });
          const value6 = result.get();
          const value5 = x;
          x = value5 + 1 | 0;
          const value4 = value6 + value5 | 0;
          result.set(value4 | 0);
          return (Math.imul(Math.imul(value2, 10) + value3 | 0, 11) + Math.imul(value, 19) | 0) + x | 0;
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
          x = x | 0;
          let reference;
          const value = 0;
          let value2 = x;
          let value3 = 3;
          const result = (x | 0) <= 0 ? CreateReference(() => value3, $v => {
            value3 = $v | 0;
          }) : CreateReference(() => value2, $v => {
            value2 = $v | 0;
          });
          reference = result;
          const reference2 = result;
          const value4 = reference2.get();
          reference2.set(value4 + 1 | 0);
          x = reference.get();
          return (Math.imul(Math.imul(value2, 10) + value3 | 0, 11) + Math.imul(value, 19) | 0) + x | 0;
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
          x = x | 0;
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
          return (Math.imul(Math.imul(value2, 10) + value3 | 0, 11) + Math.imul(value, 19) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          let value2 = x;
          let value3 = 3;
          Set(x <= 0 ? CreateReference(() => value3, $v => {
            value3 = $v | 0;
          }) : CreateReference(() => value2, $v => {
            value2 = $v | 0;
          }), x + 1 | 0);
          return (Math.imul(Math.imul(value2, 10) + value3 | 0, 11) + Math.imul(value, 19) | 0) + x | 0;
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
          x = x | 0;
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
          return (Math.imul(Math.imul(value2, 10) + value3 | 0, 11) + Math.imul(value, 19) | 0) + x | 0;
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
          return Math.imul(a.get(), 10) + b | 0;
        }
        export function Run(x) {
          x = x | 0;
          const value = 0;
          let value2 = x;
          let value3 = 3;
          const result = (x | 0) <= 0 ? CreateReference(() => value3, $v => {
            value3 = $v | 0;
          }) : CreateReference(() => value2, $v => {
            value2 = $v | 0;
          });
          const reference = result;
          const value4 = reference.get() + 1 | 0;
          reference.set(value4 | 0);
          x = Get(result, value4);
          return (Math.imul(Math.imul(value2, 10) + value3 | 0, 11) + Math.imul(value, 19) | 0) + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);
}
