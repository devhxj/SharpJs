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
          a.set(a.get() + 3 | 0);
        }
        export function Run(x) {
          x |= 0;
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
          x |= 0;
          Write(CreateReference(() => x, $v => {
            x = $v | 0;
          }), CreateReference(() => x, $v => {
            x = $v | 0;
          }));
          return x;
        }
        function Write(a, b) {
          a.set(a.get() + 1 | 0);
          b.set(b.get() * 2 | 0);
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
          b.set(a * 2 | 0);
          return (a | 0) > 0 ? 1 : 0;
        }
        export function Run(x) {
          x |= 0;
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
          b.set(a * 2 | 0);
          return a + 1 | 0;
        }
        export function Run(x) {
          x |= 0;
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
          return a.get() * 3 | 0;
        }
        export function Run(x) {
          x |= 0;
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
          x |= 0;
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
          x |= 0;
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
          return x * 10 + value | 0;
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
        import { GetArrayElementReference } from "./bcl/ArrayModule.js";

        function Add(a, b) {
          a.set(a.get() + b | 0);
        }
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2);
          Add(GetArrayElementReference(array, 0, false), 1);
          return array[0] + 10 | 0;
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
          x |= 0;
          const array = CreateArray(Int32Array, 1, "System.Int32", [x]);
          const reference = First(array);
          const value = reference.get();
          reference.set(value + 5 | 0);
          return array[0];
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
          x |= 0;
          let reference;
          const array = CreateArray(Int32Array, 1, "System.Int32", [x]);
          reference = First(array);
          array[0]++;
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
        }

        function Change(n) {
          n.set(n.get() * 3 | 0);
        }
        export function Run(x) {
          x |= 0;
          const box = new Box;
          box.N = x;
          Change(($r => CreateReference(() => $r.N, $v => {
            $r.N = $v | 0;
          }))(EnsureNotNull(box)));
          return box.N;
        }

        """u8,
        [-3, 0, 1, 4]);
}
