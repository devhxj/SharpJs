using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax;

public sealed class GenericTests : SyntaxTest
{
    [Fact]
    public Task ClosedType() => Check(
        """
        sealed class Box<T>(T v)
        {
            public T Value = v;
        }

        public static int Run(int x) => new Box<int>(x).Value;
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box<System.Int32>", "System.Object"], Box.prototype, null, "Probe/Box<int32>");
          }
          Value = 0;
          static $new(v) {
            const $o = new Box;
            $o.$ctor(v);
            return $o;
          }
          $ctor(v) {
            this.Value = v | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          return Box.$new(x).Value;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task DefaultValue() => Check(
        """
        static T Reset<T>(T n, bool reset) => reset ? default : n;

        public static int Run(int x) => Reset(x, x < 0);
        """,
        """
        function Reset(n, reset) {
          if (!reset) {
            return n;
          }
          return 0;
        }
        export function Run(x) {
          x = x | 0;
          return Reset(x, x < 0 ? 1 : 0);
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task TypeTest() => Check(
        """
        static bool Is<T>(object v) => v is T;

        public static bool Run(int x) => Is<int>(x < 0 ? "s" : x);
        """,
        """
        import { Box, IsInstance } from "./bcl/RuntimeModule.js";

        function Is(v) {
          return IsInstance(v, "System.Int32") !== null ? 1 : 0;
        }
        export function Run(x) {
          x = x | 0;
          return Boolean(Is(x >= 0 ? Box("System.Int32", x, true) : "s"));
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task StaticPerType() => Check(
        """
        static class Cache<T>
        {
            public static int Value;
        }

        public static int Run(int x)
        {
            Cache<int>.Value = x;
            Cache<string>.Value = 3;
            return Cache<int>.Value * 10 + Cache<string>.Value;
        }
        """,
        """
        import { Cache as Cache$1 } from "./Cache.js";

        class Cache {
          static Value = 0;
        }

        export function Run(x) {
          x = x | 0;
          Cache.Value = x | 0;
          Cache$1.Value = 3;
          return Math.imul(Cache.Value, 10) + Cache$1.Value | 0;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task StructConstraint() => Check(
        """
        interface I
        {
            int Get();
        }

        struct S(int n) : I
        {
            public int Get() => n;
        }

        static int Read<T>(T item)
            where T : struct, I => item.Get();

        public static int Run(int x) => Read(new S(x));
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class S {
          constructor() {
            RegisterType(this, ["Probe/S", "Probe/I", "System.ValueType", "System.Object"], S.prototype, S.$copy);
          }
          _3Cn_3EP = 0;
          static $copy($source, $c) {
            $c ??= new S;
            $c._3Cn_3EP = $source._3Cn_3EP;
            return $c;
          }
          static $new(n) {
            const $o = new S;
            $o.$ctor(n);
            return $o;
          }
          $ctor(n) {
            this._3Cn_3EP = n | 0;
          }
          Get() {
            return this._3Cn_3EP;
          }
        }

        function Read(item) {
          return item.Get();
        }
        export function Run(x) {
          x = x | 0;
          return Read(S.$new(x));
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task RefConstrainedCall() => Check(
        """
        interface I
        {
            void Inc();
        }

        struct S : I
        {
            public int N;
            public void Inc() => N++;
        }

        static void Change<T>(ref T item)
            where T : I => item.Inc();

        public static int Run(int x)
        {
            var s = new S
            {
                N = x
            };
            Change(ref s);
            return s.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class S {
          constructor() {
            RegisterType(this, ["Probe/S", "Probe/I", "System.ValueType", "System.Object"], S.prototype, S.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new S;
            $c.N = $source.N;
            return $c;
          }
          Inc() {
            this.N = this.N + 1 | 0;
          }
        }

        function Change(item) {
          item.get().Inc();
        }
        export function Run(x) {
          x = x | 0;
          let s2 = new S;
          s2.N = x | 0;
          let s = Clone(s2);
          Change(CreateReference(() => s, $v => {
            s = Clone($v, s);
          }));
          return s.N;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task GenericMath() => Check(
        """
        static T Add<T>(T a, T b)
            where T : System.Numerics.IAdditionOperators<T, T, T> => a + b;

        public static int Run(int x) => Add(x, 2);
        """,
        """
        function Add(a, b) {
          return a + b | 0;
        }
        export function Run(x) {
          x = x | 0;
          return Add(x, 2);
        }

        """u8,
        [-3, 0, 1, 4]);
}
