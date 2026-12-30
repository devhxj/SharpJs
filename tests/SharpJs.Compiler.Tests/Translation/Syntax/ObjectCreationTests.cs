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
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.Object"], Box.prototype, null);
          }
          N = 0;
          static $new(n) {
            const $o = new Box;
            $o.$ctor(n);
            return $o;
          }
          $ctor(n) {
            this.N = n | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          return Box.$new(x).N;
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
          x = x | 0;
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
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.Object"], Box.prototype, null);
          }
          A = 0;
          B = 0;
          static $new(x) {
            const $o = new Box;
            $o.$ctor(x);
            return $o;
          }
          $ctor(x) {
            const value2 = x;
            x = value2 + 1 | 0;
            this.A = value2 | 0;
            const value = x;
            x = value + 1 | 0;
            this.B = value | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const box = Box.$new(x);
          return Math.imul(box.A, 10) + box.B | 0;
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
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.Object"], Box.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          static $new() {
            const $o = new Box;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const box = Box.$new();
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
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.Object"], Box.prototype, null);
          }
          A = 0;
          B = 0;
          static $new() {
            const $o = new Box;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const box = Box.$new();
          const value3 = x;
          x = value3 + 1 | 0;
          box.A = value3 | 0;
          const value2 = x;
          x = value2 + 1 | 0;
          box.B = value2 | 0;
          const value = box;
          return Math.imul(value.A, 10) + value.B | 0;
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
          static $new() {
            const $o = new Box;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        class Outer {
          constructor() {
            RegisterType(this, ["Probe/Outer", "System.Object"], Outer.prototype, null);
          }
          $backing$Inner = null;
          get_Inner() {
            return this.$backing$Inner;
          }
          static $new() {
            const $o = new Outer;
            $o.$ctor();
            return $o;
          }
          $ctor() {
            const box = Box.$new();
            this.$backing$Inner = box;
          }
        }

        export function Run(x) {
          x = x | 0;
          const outer = Outer.$new();
          EnsureNotNull(outer.get_Inner()).N = x | 0;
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
        import { RegisterType } from "./bcl/MetadataModule.js";

        class _3C_3Ef__AnonymousType0 {
          constructor() {
            RegisterType(this, ["<>f__AnonymousType0<System.Int32, System.Int32>", "System.Object"], _3C_3Ef__AnonymousType0.prototype, null, "<>f__AnonymousType0<int32, int32>");
          }
          _3CNext_3Ei__Field = 0;
          _3Cx_3Ei__Field = 0;
          get_x() {
            return this._3Cx_3Ei__Field;
          }
          get_Next() {
            return this._3CNext_3Ei__Field;
          }
          static $new(x, Next) {
            const $o = new _3C_3Ef__AnonymousType0;
            $o.$ctor(x, Next);
            return $o;
          }
          $ctor(x, Next) {
            this._3Cx_3Ei__Field = x | 0;
            this._3CNext_3Ei__Field = Next | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = _3C_3Ef__AnonymousType0.$new(x, x + 1 | 0);
          return Math.imul(value.get_x(), 10) + value.get_Next() | 0;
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
        import { RegisterType } from "./bcl/MetadataModule.js";

        class _3C_3Ef__AnonymousType0 {
          constructor() {
            RegisterType(this, ["<>f__AnonymousType0<System.Int32, System.Int32>", "System.Object"], _3C_3Ef__AnonymousType0.prototype, null, "<>f__AnonymousType0<int32, int32>");
          }
          _3CY_3Ei__Field = 0;
          _3Cx_3Ei__Field = 0;
          get_x() {
            return this._3Cx_3Ei__Field;
          }
          get_Y() {
            return this._3CY_3Ei__Field;
          }
          static $new(x, Y) {
            const $o = new _3C_3Ef__AnonymousType0;
            $o.$ctor(x, Y);
            return $o;
          }
          $ctor(x, Y) {
            this._3Cx_3Ei__Field = x | 0;
            this._3CY_3Ei__Field = Y | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value2 = _3C_3Ef__AnonymousType0.$new(x, 2);
          const value = _3C_3Ef__AnonymousType0.$new(value2.get_x(), x + 1 | 0);
          return Math.imul(value2.get_Y(), 10) + value.get_Y() | 0;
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
          x = x | 0;
          const value = n + x | 0;
          n = value | 0;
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
          constructor() {
            RegisterType(this, ["Probe/Box", "System.Object"], Box.prototype, null);
          }
          N = 0;
          static $new(n) {
            const $o = new Box;
            $o.$ctor(n);
            return $o;
          }
          $ctor(n) {
            this.N = n | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const box = Box.$new(x);
          return box === (x ? Box.$new(x) : box);
        }

        """u8,
        [-3, 0, 1, 4]);
}
