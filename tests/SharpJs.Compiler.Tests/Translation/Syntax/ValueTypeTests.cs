using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax;

public sealed class ValueTypeTests : SyntaxTest
{
    [Fact]
    public Task DefaultStruct() => Check(
        """
        struct Point
        {
            public int X, Y;
        }

        public static int Run(int x)
        {
            Point p = default;
            p.X = x;
            return p.X + p.Y;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Point {
          constructor() {
            RegisterType(this, ["Probe/Point", "System.ValueType", "System.Object"], Point.prototype, Point.$copy);
          }
          X = 0;
          Y = 0;
          static $copy($source, $c) {
            $c ??= new Point;
            $c.X = $source.X;
            $c.Y = $source.Y;
            return $c;
          }
        }

        export function Run(x) {
          x = x | 0;
          let point = new Point;
          point.X = x | 0;
          return point.X + point.Y | 0;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task ExplicitParameterlessConstructor() => Check(
        """
        struct S
        {
            public int N;
            public S()
            {
                N = 4;
            }
        }

        public static int Run(int x) => x + new S().N - default(S).N;
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class S {
          constructor() {
            RegisterType(this, ["Probe/S", "System.ValueType", "System.Object"], S.prototype, S.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new S;
            $c.N = $source.N;
            return $c;
          }
          static $new() {
            const $o = new S;
            $o.$ctor();
            return $o;
          }
          $ctor() {
            this.N = 4;
          }
        }

        export function Run(x) {
          x = x | 0;
          return (x + S.$new().N | 0) - (new S).N | 0;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task StructCopy() => Check(
        """
        struct S
        {
            public int N;
        }

        public static int Run(int x)
        {
            var a = new S
            {
                N = x
            };
            var b = a;
            b.N++;
            return a.N * 10 + b.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class S {
          constructor() {
            RegisterType(this, ["Probe/S", "System.ValueType", "System.Object"], S.prototype, S.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new S;
            $c.N = $source.N;
            return $c;
          }
        }

        export function Run(x) {
          x = x | 0;
          let s = new S;
          s.N = x | 0;
          const value = Clone(s);
          let copy = Clone(value);
          copy.N = copy.N + 1 | 0;
          return Math.imul(value.N, 10) + copy.N | 0;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task ByValueParameter() => Check(
        """
        struct S
        {
            public int N;
        }

        static int Inc(S s) => ++s.N;

        public static int Run(int x)
        {
            var a = new S
            {
                N = x
            };
            return Inc(a) + a.N * 10;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class S {
          constructor() {
            RegisterType(this, ["Probe/S", "System.ValueType", "System.Object"], S.prototype, S.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new S;
            $c.N = $source.N;
            return $c;
          }
        }

        function Inc(s) {
          const value = s.N + 1 | 0;
          s.N = value | 0;
          return value;
        }
        export function Run(x) {
          x = x | 0;
          let s2 = new S;
          s2.N = x | 0;
          const s = Clone(s2);
          return Inc(Clone(s)) + Math.imul(s.N, 10) | 0;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task MutableArrayElement() => Check(
        """
        struct S
        {
            public int N;
            public void Inc() => N++;
        }

        public static int Run(int x)
        {
            S[] a = [new S
            {
                N = x
            }

            ];
            a[0].Inc();
            return a[0].N;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";

        class S {
          constructor() {
            RegisterType(this, ["Probe/S", "System.ValueType", "System.Object"], S.prototype, S.$copy);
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

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(null, 1, "Probe/S", () => new S);
          let s = new S;
          s.N = x | 0;
          SetArrayElement(array, 0, s, true);
          GetArrayElement(array, 0, false).Inc();
          return GetArrayElement(array, 0, false).N;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task ReadonlyDefensiveCopy() => Check(
        """
        struct S
        {
            public int N;
            public int Inc() => ++N;
        }

        static int Read(in S s) => s.Inc() * 10 + s.N;

        public static int Run(int x) => Read(new S { N = x });
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class S {
          constructor() {
            RegisterType(this, ["Probe/S", "System.ValueType", "System.Object"], S.prototype, S.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new S;
            $c.N = $source.N;
            return $c;
          }
          Inc() {
            const value = this.N + 1 | 0;
            this.N = value | 0;
            return value;
          }
        }

        function Read(s) {
          let s2 = Clone(s.get());
          return Math.imul(s2.Inc(), 10) + s.get().N | 0;
        }
        export function Run(x) {
          x = x | 0;
          let s = new S;
          s.N = x | 0;
          return Read(CreateReference(() => s, $v => {
            s = Clone($v, s);
          }));
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task StructWith() => Check(
        """
        struct S
        {
            public int N;
        }

        public static int Run(int x)
        {
            var a = new S
            {
                N = x
            };
            var b = a with
            {
                N = x + 1
            };
            return a.N * 10 + b.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class S {
          constructor() {
            RegisterType(this, ["Probe/S", "System.ValueType", "System.Object"], S.prototype, S.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new S;
            $c.N = $source.N;
            return $c;
          }
        }

        export function Run(x) {
          x = x | 0;
          let s2 = new S;
          s2.N = x | 0;
          const value = Clone(s2);
          s2 = Clone(value, s2);
          s2.N = x + 1 | 0;
          const s = Clone(s2);
          return Math.imul(value.N, 10) + s.N | 0;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task OperatorOverload() => Check(
        """
        readonly struct Meter(int n)
        {
            public int Value => n;

            public static Meter operator +(Meter a, Meter b) => new(a.Value + b.Value);
        }

        public static int Run(int x) => (new Meter(x) + new Meter(2)).Value;
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class Meter {
          constructor() {
            RegisterType(this, ["Probe/Meter", "System.ValueType", "System.Object"], Meter.prototype, Meter.$copy);
          }
          _3Cn_3EP = 0;
          static $copy($source, $c) {
            $c ??= new Meter;
            $c._3Cn_3EP = $source._3Cn_3EP;
            return $c;
          }
          static $new(n) {
            const $o = new Meter;
            $o.$ctor(n);
            return $o;
          }
          $ctor(n) {
            this._3Cn_3EP = n | 0;
          }
          get_Value() {
            return this._3Cn_3EP;
          }
          static op_Addition(a, b) {
            return Meter.$new(a.get_Value() + b.get_Value() | 0);
          }
        }

        export function Run(x) {
          x = x | 0;
          let meter = Clone(Meter.op_Addition(Meter.$new(x), Meter.$new(2)));
          return meter.get_Value();
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task RecordClassWith() => Check(
        """
        sealed record Pair(int A, int B);

        public static int Run(int x)
        {
            var p = new Pair(x, 2);
            var q = p with
            {
                A = x + 1
            };
            return p.A * 10 + q.A;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Pair {
          constructor() {
            RegisterType(this, ["Probe/Pair", "System.IEquatable<Probe/Pair>", "System.Object"], Pair.prototype, null);
          }
          $backing$A = 0;
          $backing$B = 0;
          static $new$30c069385f8b5b36(A, B) {
            const $o = new Pair;
            $o.$ctor$30c069385f8b5b36(A, B);
            return $o;
          }
          $ctor$30c069385f8b5b36(A, B) {
            this.$backing$A = A | 0;
            this.$backing$B = B | 0;
          }
          get_A() {
            return this.$backing$A;
          }
          set_A(value) {
            this.$backing$A = value | 0;
          }
          _3CClone_3E$() {
            return Pair.$new$224e16e7764f9228(this);
          }
          static $new$224e16e7764f9228(original) {
            const $o = new Pair;
            $o.$ctor$224e16e7764f9228(original);
            return $o;
          }
          $ctor$224e16e7764f9228(original) {
            const a = EnsureNotNull(original).$backing$A;
            this.$backing$A = a | 0;
            const b = EnsureNotNull(original).$backing$B;
            this.$backing$B = b | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const pair = Pair.$new$30c069385f8b5b36(x, 2);
          const value2 = pair._3CClone_3E$();
          const value = x + 1 | 0;
          EnsureNotNull(value2).set_A(value);
          return Math.imul(pair.get_A(), 10) + EnsureNotNull(value2).get_A() | 0;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task RecordStructEquality() => Check(
        """
        readonly record struct Pair(int A, int B);

        public static bool Run(int x) => new Pair(x, 2) == new Pair(1, 2);
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class Pair {
          constructor() {
            RegisterType(this, ["Probe/Pair", "System.IEquatable<Probe/Pair>", "System.ValueType", "System.Object"], Pair.prototype, Pair.$copy);
          }
          $backing$A = 0;
          $backing$B = 0;
          static $copy($source, $c) {
            $c ??= new Pair;
            $c.$backing$A = $source.$backing$A;
            $c.$backing$B = $source.$backing$B;
            return $c;
          }
          static $new(A, B) {
            const $o = new Pair;
            $o.$ctor(A, B);
            return $o;
          }
          $ctor(A, B) {
            this.$backing$A = A | 0;
            this.$backing$B = B | 0;
          }
          static op_Equality(left, right) {
            return left.Equals$42d4d47e(Clone(right));
          }
          Equals$42d4d47e(other) {
            return this.$backing$A === other.$backing$A ? this.$backing$B === other.$backing$B : 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          return Boolean(Pair.op_Equality(Pair.$new(x, 2), Pair.$new(1, 2)));
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task RecordDeconstruction() => Check(
        """
        record Pair(int A, int B);

        public static int Run(int x)
        {
            var(a, b) = new Pair(x, 2);
            return a * 10 + b;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Pair {
          constructor() {
            RegisterType(this, ["Probe/Pair", "System.IEquatable<Probe/Pair>", "System.Object"], Pair.prototype, null);
          }
          $backing$A = 0;
          $backing$B = 0;
          static $new$30c069385f8b5b36(A, B) {
            const $o = new Pair;
            $o.$ctor$30c069385f8b5b36(A, B);
            return $o;
          }
          $ctor$30c069385f8b5b36(A, B) {
            this.$backing$A = A | 0;
            this.$backing$B = B | 0;
          }
          get_A() {
            return EnsureNotNull(this).$backing$A;
          }
          get_B() {
            return EnsureNotNull(this).$backing$B;
          }
          Deconstruct(A, B) {
            const a = Pair.prototype.get_A.call(this);
            A.set(a | 0);
            const b = Pair.prototype.get_B.call(this);
            B.set(b | 0);
          }
        }

        export function Run(x) {
          x = x | 0;
          let value;
          let value2;
          const pair = Pair.$new$30c069385f8b5b36(x, 2);
          const reference2 = CreateReference(() => value, $v => {
            value = $v | 0;
          });
          const reference = CreateReference(() => value2, $v => {
            value2 = $v | 0;
          });
          pair.Deconstruct(reference2, reference);
          return Math.imul(value, 10) + value2 | 0;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task EnumFlags() => Check(
        """
        enum Bits
        {
            A = 1,
            B = 2,
            C = 4
        }

        public static bool Run(int x) => ((Bits)x & (Bits.A | Bits.B)) != 0;
        """,
        """
        export function Run(x) {
          x = x | 0;
          return (x & 3) !== 0;
        }

        """u8,
        [-3, 0, 1, 4]);
}
