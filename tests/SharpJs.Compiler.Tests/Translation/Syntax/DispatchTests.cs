using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax;

public sealed class DispatchTests : SyntaxTest
{
    [Fact]
    public Task VirtualOverride() => Check(
        """
        class A
        {
            public virtual int Get() => 1;
        }

        sealed class B : A
        {
            public override int Get() => 2;
        }

        public static int Run(int x)
        {
            A a = x < 0 ? new A() : new B();
            return a.Get();
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class A {
          constructor() {
            RegisterType(this, ["Probe/A", "System.Object"], A.prototype, null);
          }
          Get() {
            return 1;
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
          Get() {
            return 2;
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
          return (x >= 0 ? B.$new() : A.$new()).Get();
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task BaseCall() => Check(
        """
        class A
        {
            public virtual int Get(int n) => n + 1;
        }

        sealed class B : A
        {
            public override int Get(int n) => base.Get(n) * 2;
        }

        public static int Run(int x) => new B().Get(x);
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class A {
          constructor() {
            RegisterType(this, ["Probe/A", "System.Object"], A.prototype, null);
          }
          Get(n) {
            return n + 1 | 0;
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
          Get(n) {
            return Math.imul(A.prototype.Get.call(this, n), 2);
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
          return B.$new().Get(x);
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task HiddenMethod() => Check(
        """
        class A
        {
            public int Get() => 1;
        }

        sealed class B : A
        {
            public new int Get() => 2;
        }

        public static int Run(int x)
        {
            var b = new B();
            return ((A)b).Get() * 10 + b.Get() + x;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class A {
          constructor() {
            RegisterType(this, ["Probe/A", "System.Object"], A.prototype, null);
          }
          Get() {
            return 1;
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
          Get$f3eb3a7b() {
            return 2;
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
          const b = B.$new();
          return (Math.imul(b.Get(), 10) + b.Get$f3eb3a7b() | 0) + x | 0;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task AbstractMember() => Check(
        """
        abstract class A
        {
            public abstract int N { get; }
        }

        sealed class B(int n) : A
        {
            public override int N => n;
        }

        public static int Run(int x)
        {
            A a = new B(x);
            return a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class A {
          $ctor() { }
        }

        class B extends A {
          constructor() {
            super();
            RegisterType(this, ["Probe/B", "Probe/A", "System.Object"], B.prototype, null);
          }
          _3Cn_3EP = 0;
          static $new(n) {
            const $o = new B;
            $o.$ctor(n);
            return $o;
          }
          $ctor(n) {
            this._3Cn_3EP = n | 0;
            A.prototype.$ctor.call(this);
          }
          get_N() {
            return this._3Cn_3EP;
          }
        }

        export function Run(x) {
          x = x | 0;
          return B.$new(x).get_N();
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task ExplicitInterface() => Check(
        """
        interface I
        {
            int Get();
        }

        sealed class C(int n) : I
        {
            int I.Get() => n + 1;
            public int Get() => n;
        }

        public static int Run(int x)
        {
            var c = new C(x);
            return c.Get() * 10 + ((I)c).Get();
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          _3Cn_3EP = 0;
          static $new(n) {
            const $o = new C;
            $o.$ctor(n);
            return $o;
          }
          $ctor(n) {
            this._3Cn_3EP = n | 0;
          }
          Probe_2EI_2EGet() {
            return this._3Cn_3EP + 1 | 0;
          }
          Get() {
            return this._3Cn_3EP;
          }
          $i$Example_Probe_2FI$Get() {
            return this.Probe_2EI_2EGet();
          }
        }

        export function Run(x) {
          x = x | 0;
          const c = C.$new(x);
          return Math.imul(c.Get(), 10) + c.$i$Example_Probe_2FI$Get() | 0;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task DefaultInterfaceMethod() => Check(
        """
        interface I
        {
            int N { get; }

            int Get() => N + 1;
        }

        sealed class C(int n) : I
        {
            public int N => n;
        }

        public static int Run(int x)
        {
            I item = new C(x);
            return item.Get();
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          _3Cn_3EP = 0;
          static $new(n) {
            const $o = new C;
            $o.$ctor(n);
            return $o;
          }
          $ctor(n) {
            this._3Cn_3EP = n | 0;
          }
          get_N() {
            return this._3Cn_3EP;
          }
          $i$Example_Probe_2FI$Get() {
            return I.prototype.$i$Example_Probe_2FI$Get.call(this);
          }
          $i$Example_Probe_2FI$get_N() {
            return this.get_N();
          }
        }

        class I {
          $i$Example_Probe_2FI$Get() {
            return this.$i$Example_Probe_2FI$get_N() + 1 | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          return C.$new(x).$i$Example_Probe_2FI$Get();
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task AsAndNull() => Check(
        """
        class A
        {
        }

        sealed class B(int n) : A
        {
            public int N = n;
        }

        public static int Run(int x)
        {
            A a = x < 0 ? new A() : new B(x);
            return (a as B)?.N ?? 7;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        class A {
          constructor() {
            RegisterType(this, ["Probe/A", "System.Object"], A.prototype, null);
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
          N = 0;
          static $new(n) {
            const $o = new B;
            $o.$ctor(n);
            return $o;
          }
          $ctor(n) {
            this.N = n | 0;
            A.prototype.$ctor.call(this);
          }
        }

        export function Run(x) {
          x = x | 0;
          const result = x >= 0 ? B.$new(x) : A.$new();
          return IsInstance(result, "Probe/B")?.N ?? 7;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task BoxedStructMutation() => Check(
        """
        interface I
        {
            int Next();
        }

        struct S : I
        {
            public int N;
            public int Next() => ++N;
        }

        public static int Run(int x)
        {
            var s = new S
            {
                N = x
            };
            I i = s;
            return i.Next() * 10 + s.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Box, Clone } from "./bcl/RuntimeModule.js";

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
          Next() {
            const value = this.N + 1 | 0;
            this.N = value | 0;
            return value;
          }
          $i$Example_Probe_2FI$Next() {
            return this.Next();
          }
        }

        export function Run(x) {
          x = x | 0;
          let s2 = new S;
          s2.N = x | 0;
          const s = Clone(s2);
          return Math.imul(Box("Probe/S", s, true).$i$Example_Probe_2FI$Next(), 10) + s.N | 0;
        }

        """u8,
        [-3, 0, 1, 4]);
}
