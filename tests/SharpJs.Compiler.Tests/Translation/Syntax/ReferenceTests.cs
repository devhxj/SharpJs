using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax;

public sealed class ReferenceTests : SyntaxTest
{
    [Fact]
    public Task RefArgument() => Check(
        """
        static void Bump(ref int a) => a += 3;

        public static int Run(int x)
        {
            Bump(ref x);
            return x;
        }
        """,
        """
        import { CreateReference } from "./bcl/RuntimeModule.js";

        function Bump(a) {
          const value = a.get();
          a.set(value + 3 | 0);
        }
        export function Run(x) {
          x = x | 0;
          Bump(CreateReference(() => x, $v => {
            x = $v | 0;
          }));
          return x;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task AliasedArguments() => Check(
        """
        static void Write(ref int a, ref int b)
        {
            a++;
            b *= 2;
        }

        public static int Run(int x)
        {
            Write(ref x, ref x);
            return x;
        }
        """,
        """
        import { CreateReference } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          Write(CreateReference(() => x, $v => {
            x = $v | 0;
          }), CreateReference(() => x, $v => {
            x = $v | 0;
          }));
          return x;
        }
        function Write(a, b) {
          const value2 = a.get();
          a.set(value2 + 1 | 0);
          const value = b.get();
          b.set(Math.imul(value, 2) | 0);
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task OutDeclaration() => Check(
        """
        static bool Get(int a, out int b)
        {
            b = a * 2;
            return a > 0;
        }

        public static int Run(int x) => Get(x, out var n) ? n : n + 1;
        """,
        """
        import { CreateReference } from "./bcl/RuntimeModule.js";

        function Get(a, b) {
          const value = Math.imul(a, 2);
          b.set(value | 0);
          return (a | 0) > 0 ? 1 : 0;
        }
        export function Run(x) {
          x = x | 0;
          let value;
          return Get(x, CreateReference(() => value, $v => {
            value = $v | 0;
          })) ? value : value + 1 | 0;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task OutDiscard() => Check(
        """
        static int Get(int a, out int b)
        {
            b = a * 2;
            return a + 1;
        }

        public static int Run(int x) => Get(x, out _);
        """,
        """
        import { CreateReference } from "./bcl/RuntimeModule.js";

        function Get(a, b) {
          const value = Math.imul(a, 2);
          b.set(value | 0);
          return a + 1 | 0;
        }
        export function Run(x) {
          x = x | 0;
          let value = 0;
          return Get(x, CreateReference(() => value, $v => {
            value = $v | 0;
          }));
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task InReadonly() => Check(
        """
        static int Read(in int a) => a * 3;

        public static int Run(int x) => Read(in x) + Read(x + 1);
        """,
        """
        import { CreateReference } from "./bcl/RuntimeModule.js";

        function Read(a) {
          return Math.imul(a.get(), 3);
        }
        export function Run(x) {
          x = x | 0;
          const value2 = Read(CreateReference(() => x, $v => {
            x = $v | 0;
          }));
          let value = x + 1 | 0;
          return value2 + Read(CreateReference(() => value, $v => {
            value = $v | 0;
          })) | 0;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task RefLocal() => Check(
        """
        public static int Run(int x)
        {
            ref int slot = ref x;
            slot += 3;
            return x;
        }
        """,
        """
        import { CreateReference } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const reference = CreateReference(() => x, $v => {
            x = $v | 0;
          });
          const value = reference.get();
          reference.set(value + 3 | 0);
          return x;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task RefReassignment() => Check(
        """
        public static int Run(int x)
        {
            int y = 2;
            ref int n = ref x;
            n++;
            n = ref y;
            n += x;
            return x * 10 + y;
        }
        """,
        """
        import { CreateReference } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let value = 2;
          const reference2 = CreateReference(() => x, $v => {
            x = $v | 0;
          });
          const value3 = reference2.get();
          reference2.set(value3 + 1 | 0);
          const reference = CreateReference(() => value, $v => {
            value = $v | 0;
          });
          const value2 = reference.get();
          reference.set(value2 + x | 0);
          return Math.imul(x, 10) + value | 0;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task ArrayElement() => Check(
        """
        static void Add(ref int a, int b) => a += b;

        public static int Run(int x)
        {
            int[] a = [x, 2];
            int i = 0;
            Add(ref a[i++], i);
            return a[0] + i * 10;
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        function Add(a, b) {
          const value = a.get();
          a.set(value + b | 0);
        }
        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Int32Array, 2, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          const value3 = array;
          const value2 = 0;
          const value = value2 + 1 | 0;
          Add(GetArrayElementReference(value3, value2, false), value);
          return value3[0] + Math.imul(value, 10) | 0;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task RefReturn() => Check(
        """
        static ref int First(int[] a) => ref a[0];

        public static int Run(int x)
        {
            int[] a = [x];
            First(a) += 5;
            return a[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        function First(a) {
          return GetArrayElementReference(a, 0, false);
        }
        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Int32Array, 1, "System.Int32", null);
          array[0] = x;
          const value2 = array;
          const reference = First(value2);
          const value = reference.get();
          reference.set(value + 5 | 0);
          return value2[0];
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task RefReadonlyReturn() => Check(
        """
        static ref readonly int First(int[] a) => ref a[0];

        public static int Run(int x)
        {
            int[] a = [x];
            ref readonly int n = ref First(a);
            a[0]++;
            return n;
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        function First(a) {
          return GetArrayElementReference(a, 0, false);
        }
        export function Run(x) {
          x = x | 0;
          let reference;
          const array = CreateArray(Int32Array, 1, "System.Int32", null);
          array[0] = x;
          const value2 = array;
          reference = First(value2);
          const reference2 = GetArrayElementReference(value2, 0, false);
          const value = reference2.get();
          reference2.set(value + 1 | 0);
          return reference.get();
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task RefFieldOnObject() => Check(
        """
        sealed class Box
        {
            public int N;
        }

        static void Change(ref int n) => n *= 3;

        public static int Run(int x)
        {
            var b = new Box
            {
                N = x
            };
            Change(ref b.N);
            return b.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.Object"], Box.prototype, null);
          }
          N = 0;
          static $new() {
            const $o = new Box;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        function Change(n) {
          const value = n.get();
          n.set(Math.imul(value, 3) | 0);
        }
        export function Run(x) {
          x = x | 0;
          const box = Box.$new();
          box.N = x | 0;
          const value = box;
          Change(($r => CreateReference(() => $r.N, $v => {
            $r.N = $v | 0;
          }))(EnsureNotNull(value)));
          return value.N;
        }

        """u8,
        [-3, 0, 1, 4]);
}
