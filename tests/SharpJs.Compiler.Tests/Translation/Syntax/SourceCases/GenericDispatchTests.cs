using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax.SourceCases;

public sealed class GenericDispatchTests : SyntaxTest
{
    [Fact]
    public Task StaticAbstract() => Check(
        """
        interface I<T>
            where T : I<T>
        {
            static abstract int Project(int n);
        }

        struct V : I<V>
        {
            public static int Project(int n) => n + 3;
        }

        static int Project<T>(int n)
            where T : I<T> => T.Project(n);

        public static int Run(int x) => Project<V>(x);
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class V {
          constructor() {
            RegisterType(this, ["Probe/V", "Probe/I<Probe/V>", "System.ValueType", "System.Object"], V.prototype, V.$copy);
          }
          static $copy($source, $c) {
            $c ??= new V;
            return $c;
          }
          static Project(n) {
            return n + 3 | 0;
          }
        }

        function Project(n) {
          return V.Project(n);
        }
        export function Run(x) {
          x = x | 0;
          return Project(x);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StaticVirtual() => Check(
        """
        interface I<T>
            where T : I<T>
        {
            static virtual int Project(int n) => n * 3;
        }

        struct V : I<V>
        {
        }

        static int Project<T>(int n)
            where T : I<T> => T.Project(n);

        public static int Run(int x) => Project<V>(x);
        """,
        """
        class I {
          static Project(n) {
            return Math.imul(n, 3);
          }
        }

        function Project(n) {
          return I.Project(n);
        }
        export function Run(x) {
          x = x | 0;
          return Project(x);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StaticOperator() => Check(
        """
        interface I<T>
            where T : I<T>
        {
            static abstract T operator +(T a, T b);
        }

        record struct V(int N) : I<V>
        {
            public static V operator +(V a, V b) => new V(a.N + b.N);
        }

        static T Add<T>(T a, T b)
            where T : I<T> => a + b;

        public static int Run(int x) => Add(new V(x), new V(2)).N;
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class V {
          constructor() {
            RegisterType(this, ["Probe/V", "Probe/I<Probe/V>", "System.IEquatable<Probe/V>", "System.ValueType", "System.Object"], V.prototype, V.$copy);
          }
          $backing$N = 0;
          static $copy($source, $c) {
            $c ??= new V;
            $c.$backing$N = $source.$backing$N;
            return $c;
          }
          static $new(N) {
            const $o = new V;
            $o.$ctor(N);
            return $o;
          }
          $ctor(N) {
            this.$backing$N = N | 0;
          }
          get_N() {
            return this.$backing$N;
          }
          static op_Addition(a, b) {
            return V.$new(a.get_N() + b.get_N() | 0);
          }
        }

        function Add(a, b) {
          return Clone(V.op_Addition(Clone(a), Clone(b)));
        }
        export function Run(x) {
          x = x | 0;
          let v = Clone(Add(V.$new(x), V.$new(2)));
          return v.get_N();
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task VirtualOverride() => Check(
        """
        class A
        {
            public virtual T Get<T>(T value) => value;
        }

        class B : A
        {
            public override T Get<T>(T value) => default;
        }

        public static int Run(int x)
        {
            A obj = x < 0 ? new A() : new B();
            return obj.Get(x);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class A {
          constructor() {
            RegisterType(this, ["Probe/A", "System.Object"], A.prototype, null);
          }
          Get(value) {
            return value;
          }
          static $new() {
            const $o = new A;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        class B extends A {
          constructor() {
            super();
            RegisterType(this, ["Probe/B", "Probe/A", "System.Object"], B.prototype, null);
          }
          Get(value) {
            return 0;
          }
          static $new() {
            const $o = new B;
            $o.$ctor();
            return $o;
          }
          $ctor() {
            A.prototype.$ctor.call(this);
          }
        }

        export function Run(x) {
          x = x | 0;
          return (x >= 0 ? B.$new() : A.$new()).Get(x);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ExplicitGeneric() => Check(
        """
        interface I
        {
            T Identity<T>(T value);
        }

        class C : I
        {
            T I.Identity<T>(T value) => value;
            public T Identity<T>(T value) => default;
        }

        public static int Run(int x)
        {
            var c = new C();
            return c.Identity(x) * 10 + ((I)c).Identity(x);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          Probe_2EI_2EIdentity(value) {
            return value;
          }
          Identity(value) {
            return 0;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $i$Example_Probe_2FI$Identity($a0) {
            return this.Probe_2EI_2EIdentity($a0);
          }
        }

        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          return Math.imul(c.Identity(x), 10) + c.$i$Example_Probe_2FI$Identity(x) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task Multiple() => Check(
        """
        interface I
        {
            int A();
        }

        interface J
        {
            int B();
        }

        struct S(int n) : I, J
        {
            public int A() => n;
            public int B() => n + 1;
        }

        static int Call<T>(T v)
            where T : struct, I, J => v.A() * 10 + v.B();

        public static int Run(int x) => Call(new S(x));
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class S {
          constructor() {
            RegisterType(this, ["Probe/S", "Probe/I", "Probe/J", "System.ValueType", "System.Object"], S.prototype, S.$copy);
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
          A() {
            return this._3Cn_3EP;
          }
          B() {
            return this._3Cn_3EP + 1 | 0;
          }
        }

        function Call(v) {
          return Math.imul(v.A(), 10) + v.B() | 0;
        }
        export function Run(x) {
          x = x | 0;
          return Call(S.$new(x));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);
}
