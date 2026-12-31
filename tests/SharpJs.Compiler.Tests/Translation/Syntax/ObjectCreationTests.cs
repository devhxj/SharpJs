using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax;

public sealed class ObjectCreationTests : SyntaxTest
{
    [Fact]
    public Task TargetTypedNew() => Check(
        """
        sealed class Box(int n)
        {
            public int N = n;
        }

        public static int Run(int x)
        {
            Box b = new(x);
            return b.N;
        }
        """,
        """
        class Box {
          constructor(n) {
            this.N = n | 0;
          }
          N = 0;
        }

        export function Run(x) {
          x |= 0;
          return new Box(x).N;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task ConstructorChain() => Check(
        """
        sealed class Box
        {
            public readonly int N;
            public Box() : this(3)
            {
            }

            public Box(int n)
            {
                N = n;
            }
        }

        public static int Run(int x) => new Box().N + new Box(x).N;
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.Object"], Box.prototype, null);
          }
          N = 0;
          static $new$d852f4746238e4fd() {
            const $o = new Box;
            $o.$ctor$d852f4746238e4fd();
            return $o;
          }
          $ctor$d852f4746238e4fd() {
            Box.prototype.$ctor$35299c1c32020173.call(this, 3);
          }
          static $new$35299c1c32020173(n) {
            const $o = new Box;
            $o.$ctor$35299c1c32020173(n);
            return $o;
          }
          $ctor$35299c1c32020173(n) {
            EnsureNotNull(this).N = n | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          return Box.$new$d852f4746238e4fd().N + Box.$new$35299c1c32020173(x).N | 0;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task FieldInitializerOrder() => Check(
        """
        sealed class Box(int x)
        {
            public int A = x++;
            public int B = x++;
        }

        public static int Run(int x)
        {
            var b = new Box(x);
            return b.A * 10 + b.B;
        }
        """,
        """
        class Box {
          constructor(x) {
            this.A = x | 0;
            this.B = x + 1 | 0;
          }
          A = 0;
          B = 0;
        }

        export function Run(x) {
          x |= 0;
          const box = new Box(x);
          return box.A * 10 + box.B | 0;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task RequiredInit() => Check(
        """
        sealed class Box
        {
            public required int N { get; init; }
        }

        public static int Run(int x) => new Box
        {
            N = x
        }.N;
        """,
        """
        class Box {
          $backing$N = 0;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const box = new Box;
          box.set_N(x);
          return box.get_N();
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task ObjectInitializerOrder() => Check(
        """
        sealed class Box
        {
            public int A;
            public int B;
        }

        public static int Run(int x)
        {
            var b = new Box
            {
                A = x++,
                B = x++
            };
            return b.A * 10 + b.B;
        }
        """,
        """
        class Box {
          A = 0;
          B = 0;
        }

        export function Run(x) {
          x |= 0;
          const box = new Box;
          box.A = x;
          box.B = x + 1 | 0;
          return box.A * 10 + box.B | 0;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task NestedObjectInitializer() => Check(
        """
        sealed class Box
        {
            public int N;
        }

        sealed class Outer
        {
            public Box Inner { get; } = new();
        }

        public static int Run(int x) => new Outer
        {
            Inner =
            {
                N = x
            }
        }.Inner.N;
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.Object"], Box.prototype, null);
          }
          N = 0;
        }

        class Outer {
          constructor() {
            const box = new Box;
            this.$backing$Inner = box;
          }
          $backing$Inner = null;
          get_Inner() {
            return this.$backing$Inner;
          }
        }

        export function Run(x) {
          x |= 0;
          const outer = new Outer;
          EnsureNotNull(outer.get_Inner()).N = x;
          return EnsureNotNull(outer.get_Inner()).N;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task AnonymousProperties() => Check(
        """
        public static int Run(int x)
        {
            var obj = new
            {
                x,
                Next = x + 1
            };
            return obj.x * 10 + obj.Next;
        }
        """,
        """
        class _3C_3Ef__AnonymousType0 {
          constructor(x, Next) {
            this._3Cx_3Ei__Field = x | 0;
            this._3CNext_3Ei__Field = Next | 0;
          }
          _3CNext_3Ei__Field = 0;
          _3Cx_3Ei__Field = 0;
          get_x() {
            return this._3Cx_3Ei__Field;
          }
          get_Next() {
            return this._3CNext_3Ei__Field;
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new _3C_3Ef__AnonymousType0(x, x + 1 | 0);
          return value.get_x() * 10 + value.get_Next() | 0;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task AnonymousWith() => Check(
        """
        public static int Run(int x)
        {
            var a = new
            {
                x,
                Y = 2
            };
            var b = a with
            {
                Y = x + 1
            };
            return a.Y * 10 + b.Y;
        }
        """,
        """
        class _3C_3Ef__AnonymousType0 {
          constructor(x, Y) {
            this._3Cx_3Ei__Field = x | 0;
            this._3CY_3Ei__Field = Y | 0;
          }
          _3CY_3Ei__Field = 0;
          _3Cx_3Ei__Field = 0;
          get_x() {
            return this._3Cx_3Ei__Field;
          }
          get_Y() {
            return this._3CY_3Ei__Field;
          }
        }

        export function Run(x) {
          x |= 0;
          const value2 = new _3C_3Ef__AnonymousType0(x, 2);
          const value = new _3C_3Ef__AnonymousType0(value2.get_x(), x + 1 | 0);
          return value2.get_Y() * 10 + value.get_Y() | 0;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task StaticConstructor() => Check(
        """
        static int n;

        static Probe()
        {
            n = 5;
        }

        public static int Run(int x) => n += x;
        """,
        """
        import { CreateTypeInitializationError } from "./bcl/ExceptionModule.js";

        let n = 0;
        (() => {
          try {
            n = 5;
          } catch ($initCause) {
            throw CreateTypeInitializationError("Probe", $initCause);
          }
        })();

        export function Run(x) {
          x |= 0;
          const value = n + x | 0;
          n = value;
          return value;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task ReferenceIdentity() => Check(
        """
        sealed class Box(int n)
        {
            public int N = n;
        }

        public static bool Run(int x)
        {
            var a = new Box(x);
            var b = x == 0 ? a : new Box(x);
            return a == b;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Box {
          constructor(n) {
            RegisterType(this, ["Probe/Box", "System.Object"], Box.prototype, null);
            this.N = n | 0;
          }
          N = 0;
        }

        export function Run(x) {
          x |= 0;
          const box = new Box(x);
          return box === (x ? new Box(x) : box);
        }

        """u8,
        [-3, 0, 1, 4]);
}
