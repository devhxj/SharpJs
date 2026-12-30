using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax;

public sealed class TypeConstraintTests : SyntaxTest
{
    [Fact]
    public Task ClassCall() => Check(
        """
        interface I
        {
            int Get();
        }

        class C : I
        {
            public int N;
            public virtual int Get() => N++;
        }

        sealed class D : C
        {
            public override int Get() => base.Get() * 2;
        }

        struct S : I
        {
            public int N;
            public int Get() => N++;
        }

        static int Read<T>(T a)
            where T : class, I, new()
        {
            return a.Get() + a.Get();
        }

        public static int Run(int x)
        {
            C item = new C
            {
                N = x
            };
            return Read<C>(item) * 11 + item.Get();
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          N = 0;
          Get() {
            const n = this.N;
            this.N = n + 1 | 0;
            return n;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $i$Example_Probe_2FI$Get() {
            return this.Get();
          }
        }

        function Read(a) {
          return EnsureNotNull(a).$i$Example_Probe_2FI$Get() + EnsureNotNull(a).$i$Example_Probe_2FI$Get() | 0;
        }
        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.N = x | 0;
          return Math.imul(Read(c), 11) + c.Get() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ClassBox() => Check(
        """
        interface I
        {
            int Get();
        }

        class C : I
        {
            public int N;
            public virtual int Get() => N++;
        }

        sealed class D : C
        {
            public override int Get() => base.Get() * 2;
        }

        struct S : I
        {
            public int N;
            public int Get() => N++;
        }

        static int Read<T>(T a)
            where T : class, I, new()
        {
            object o = a;
            return ((I)o).Get() * 10 + a.Get();
        }

        public static int Run(int x)
        {
            C item = new C
            {
                N = x
            };
            return Read<C>(item) * 11 + item.Get();
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CastClass, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          N = 0;
          Get() {
            const n = this.N;
            this.N = n + 1 | 0;
            return n;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $i$Example_Probe_2FI$Get() {
            return this.Get();
          }
        }

        function Read(a) {
          return Math.imul(EnsureNotNull(CastClass(a, "Probe/I")).$i$Example_Probe_2FI$Get(), 10) + EnsureNotNull(a).$i$Example_Probe_2FI$Get() | 0;
        }
        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.N = x | 0;
          return Math.imul(Read(c), 11) + c.Get() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ClassAs() => Check(
        """
        interface I
        {
            int Get();
        }

        class C : I
        {
            public int N;
            public virtual int Get() => N++;
        }

        sealed class D : C
        {
            public override int Get() => base.Get() * 2;
        }

        struct S : I
        {
            public int N;
            public int Get() => N++;
        }

        static int Read<T>(T a)
            where T : class, I, new()
        {
            object o = a;
            return (o as C)?.Get() ?? 7;
        }

        public static int Run(int x)
        {
            C item = new C
            {
                N = x
            };
            return Read<C>(item) * 11 + item.Get();
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          N = 0;
          Get() {
            const n = this.N;
            this.N = n + 1 | 0;
            return n;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        function Read(a) {
          return IsInstance(a, "Probe/C")?.Get() ?? 7;
        }
        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.N = x | 0;
          return Math.imul(Read(c), 11) + c.Get() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ClassTest() => Check(
        """
        interface I
        {
            int Get();
        }

        class C : I
        {
            public int N;
            public virtual int Get() => N++;
        }

        sealed class D : C
        {
            public override int Get() => base.Get() * 2;
        }

        struct S : I
        {
            public int N;
            public int Get() => N++;
        }

        static int Read<T>(T a)
            where T : class, I, new()
        {
            return a is C ? 1 : 2;
        }

        public static int Run(int x)
        {
            C item = new C
            {
                N = x
            };
            return Read<C>(item) * 11 + item.Get();
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          N = 0;
          Get() {
            const n = this.N;
            this.N = n + 1 | 0;
            return n;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        function Read(a) {
          return IsInstance(a, "Probe/C") === null ? 2 : 1;
        }
        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.N = x | 0;
          return Math.imul(Read(c), 11) + c.Get() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ClassType() => Check(
        """
        interface I
        {
            int Get();
        }

        class C : I
        {
            public int N;
            public virtual int Get() => N++;
        }

        sealed class D : C
        {
            public override int Get() => base.Get() * 2;
        }

        struct S : I
        {
            public int N;
            public int Get() => N++;
        }

        static int Read<T>(T a)
            where T : class, I, new()
        {
            return typeof(T) == typeof(S) ? 1 : 2;
        }

        public static int Run(int x)
        {
            C item = new C
            {
                N = x
            };
            return Read<C>(item) * 11 + item.Get();
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { TypeHandle } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          N = 0;
          Get() {
            const n = this.N;
            this.N = n + 1 | 0;
            return n;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        function Read(a) {
          return TypeHandle("Probe/C") !== TypeHandle("Probe/S") ? 2 : 1;
        }
        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.N = x | 0;
          return Math.imul(Read(c), 11) + c.Get() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ClassDelegate() => Check(
        """
        interface I
        {
            int Get();
        }

        class C : I
        {
            public int N;
            public virtual int Get() => N++;
        }

        sealed class D : C
        {
            public override int Get() => base.Get() * 2;
        }

        struct S : I
        {
            public int N;
            public int Get() => N++;
        }

        static int Read<T>(T a)
            where T : class, I, new()
        {
            Func<int> f = a.Get;
            return f() * 10 + f();
        }

        public static int Run(int x)
        {
            C item = new C
            {
                N = x
            };
            return Read<C>(item) * 11 + item.Get();
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          N = 0;
          Get() {
            const n = this.N;
            this.N = n + 1 | 0;
            return n;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $i$Example_Probe_2FI$Get() {
            return this.Get();
          }
        }

        function Read(a) {
          const callback = CreateDelegate(EnsureNotNull(a), ($t, ...$a) => EnsureNotNull($t).$i$Example_Probe_2FI$Get(...$a), "[Example]Probe/I::Get|32/0/0/int32|", "System.Func<System.Int32>", 1, 0);
          return Math.imul(callback(), 10) + callback() | 0;
        }
        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.N = x | 0;
          return Math.imul(Read(c), 11) + c.Get() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ClassLambda() => Check(
        """
        interface I
        {
            int Get();
        }

        class C : I
        {
            public int N;
            public virtual int Get() => N++;
        }

        sealed class D : C
        {
            public override int Get() => base.Get() * 2;
        }

        struct S : I
        {
            public int N;
            public int Get() => N++;
        }

        static int Read<T>(T a)
            where T : class, I, new()
        {
            Func<int> f = () => a.Get();
            return f() * 10 + f();
        }

        public static int Run(int x)
        {
            C item = new C
            {
                N = x
            };
            return Read<C>(item) * 11 + item.Get();
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure4_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass4_0<Probe/C>", "System.Object"], Probe$Closure4_0.prototype, null);
          }
          a = null;
          static $new() {
            const $o = new Probe$Closure4_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Read$0() {
            return EnsureNotNull(EnsureNotNull(this).a).$i$Example_Probe_2FI$Get();
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          N = 0;
          Get() {
            const n = this.N;
            this.N = n + 1 | 0;
            return n;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $i$Example_Probe_2FI$Get() {
            return this.Get();
          }
        }

        function Read(a) {
          const value = Probe$Closure4_0.$new();
          value.a = a;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure4_0.prototype.$lambda$Read$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass4_0`1::<Read>b__0|32/0/0/int32|<[Example]Probe/C>", "System.Func<System.Int32>", 1, 0);
          return Math.imul(callback(), 10) + callback() | 0;
        }
        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.N = x | 0;
          return Math.imul(Read(c), 11) + c.Get() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ClassArray() => Check(
        """
        interface I
        {
            int Get();
        }

        class C : I
        {
            public int N;
            public virtual int Get() => N++;
        }

        sealed class D : C
        {
            public override int Get() => base.Get() * 2;
        }

        struct S : I
        {
            public int N;
            public int Get() => N++;
        }

        static int Read<T>(T a)
            where T : class, I, new()
        {
            T[] data = [a];
            return data[0].Get() + data[0].Get();
        }

        public static int Run(int x)
        {
            C item = new C
            {
                N = x
            };
            return Read<C>(item) * 11 + item.Get();
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          N = 0;
          Get() {
            const n = this.N;
            this.N = n + 1 | 0;
            return n;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $i$Example_Probe_2FI$Get() {
            return this.Get();
          }
        }

        function Read(a) {
          const array = CreateArray(null, 1, "Probe/C", null);
          SetArrayElement(array, 0, a, false);
          return EnsureNotNull(GetArrayElement(array, 0, false)).$i$Example_Probe_2FI$Get() + EnsureNotNull(GetArrayElement(array, 0, false)).$i$Example_Probe_2FI$Get() | 0;
        }
        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.N = x | 0;
          return Math.imul(Read(c), 11) + c.Get() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ClassLocal() => Check(
        """
        interface I
        {
            int Get();
        }

        class C : I
        {
            public int N;
            public virtual int Get() => N++;
        }

        sealed class D : C
        {
            public override int Get() => base.Get() * 2;
        }

        struct S : I
        {
            public int N;
            public int Get() => N++;
        }

        static int Read<T>(T a)
            where T : class, I, new()
        {
            int Read() => a.Get();
            return Read() * 10 + Read();
        }

        public static int Run(int x)
        {
            C item = new C
            {
                N = x
            };
            return Read<C>(item) * 11 + item.Get();
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure4_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass4_0<Probe/C>", "System.ValueType", "System.Object"], Probe$Closure4_0.prototype, Probe$Closure4_0.$copy);
          }
          a = null;
          static $copy($source, $c) {
            $c ??= new Probe$Closure4_0;
            $c.a = $source.a;
            return $c;
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          N = 0;
          Get() {
            const n = this.N;
            this.N = n + 1 | 0;
            return n;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $i$Example_Probe_2FI$Get() {
            return this.Get();
          }
        }

        function $local$Read$Read$4_0(arg0) {
          return EnsureNotNull(arg0.get().a).$i$Example_Probe_2FI$Get();
        }
        function Read(a) {
          let value = new Probe$Closure4_0;
          value.a = a;
          return Math.imul($local$Read$Read$4_0(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })), 10) + $local$Read$Read$4_0(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) | 0;
        }
        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.N = x | 0;
          return Math.imul(Read(c), 11) + c.Get() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ClassLock() => Check(
        """
        interface I
        {
            int Get();
        }

        class C : I
        {
            public int N;
            public virtual int Get() => N++;
        }

        sealed class D : C
        {
            public override int Get() => base.Get() * 2;
        }

        struct S : I
        {
            public int N;
            public int Get() => N++;
        }

        static int Read<T>(T a)
            where T : class, I, new()
        {
            lock ((object)a)
            {
                return a.Get();
            }
        }

        public static int Run(int x)
        {
            C item = new C
            {
                N = x
            };
            return Read<C>(item) * 11 + item.Get();
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { MonitorAcquire, MonitorExit } from "./bcl/MonitorModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          N = 0;
          Get() {
            const n = this.N;
            this.N = n + 1 | 0;
            return n;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $i$Example_Probe_2FI$Get() {
            return this.Get();
          }
        }

        function Read(a) {
          const value = a;
          MonitorAcquire(value);
          try {
            return EnsureNotNull(a).$i$Example_Probe_2FI$Get();
          } finally {
            MonitorExit(value);
          }
        }
        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.N = x | 0;
          return Math.imul(Read(c), 11) + c.Get() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ClassDefault() => Check(
        """
        interface I
        {
            int Get();
        }

        class C : I
        {
            public int N;
            public virtual int Get() => N++;
        }

        sealed class D : C
        {
            public override int Get() => base.Get() * 2;
        }

        struct S : I
        {
            public int N;
            public int Get() => N++;
        }

        static int Read<T>(T a)
            where T : class, I, new()
        {
            T b = default(T);
            return b is null ? a.Get() : b.Get();
        }

        public static int Run(int x)
        {
            C item = new C
            {
                N = x
            };
            return Read<C>(item) * 11 + item.Get();
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          N = 0;
          Get() {
            const n = this.N;
            this.N = n + 1 | 0;
            return n;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $i$Example_Probe_2FI$Get() {
            return this.Get();
          }
        }

        function Read(a) {
          const value = null;
          return value?.$i$Example_Probe_2FI$Get() ?? EnsureNotNull(a).$i$Example_Probe_2FI$Get();
        }
        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.N = x | 0;
          return Math.imul(Read(c), 11) + c.Get() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ClassTuple() => Check(
        """
        interface I
        {
            int Get();
        }

        class C : I
        {
            public int N;
            public virtual int Get() => N++;
        }

        sealed class D : C
        {
            public override int Get() => base.Get() * 2;
        }

        struct S : I
        {
            public int N;
            public int Get() => N++;
        }

        static int Read<T>(T a)
            where T : class, I, new()
        {
            var pair = (a, a);
            return pair.Item1.Get() + pair.Item2.Get();
        }

        public static int Run(int x)
        {
            C item = new C
            {
                N = x
            };
            return Read<C>(item) * 11 + item.Get();
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          N = 0;
          Get() {
            const n = this.N;
            this.N = n + 1 | 0;
            return n;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $i$Example_Probe_2FI$Get() {
            return this.Get();
          }
        }

        function Read(a) {
          const value = TupleCreate("System.ValueTuple<Probe/C, Probe/C>", 0, [a, a]);
          return EnsureNotNull(TupleGet(value, 1)).$i$Example_Probe_2FI$Get() + EnsureNotNull(TupleGet(value, 2)).$i$Example_Probe_2FI$Get() | 0;
        }
        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.N = x | 0;
          return Math.imul(Read(c), 11) + c.Get() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StructCall() => Check(
        """
        interface I
        {
            int Get();
        }

        class C : I
        {
            public int N;
            public virtual int Get() => N++;
        }

        sealed class D : C
        {
            public override int Get() => base.Get() * 2;
        }

        struct S : I
        {
            public int N;
            public int Get() => N++;
        }

        static int Read<T>(T a)
            where T : struct, I
        {
            return a.Get() + a.Get();
        }

        public static int Run(int x)
        {
            S item = new S
            {
                N = x
            };
            return Read<S>(item) * 11 + item.Get();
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
          Get() {
            const reference = CreateReference(() => this, $v => {
              Clone($v, this);
            });
            const n = reference.get().N;
            reference.get().N = n + 1 | 0;
            return n;
          }
        }

        function Read(a) {
          return a.Get() + a.Get() | 0;
        }
        export function Run(x) {
          x = x | 0;
          let s2 = new S;
          s2.N = x | 0;
          let s = Clone(s2);
          return Math.imul(Read(Clone(s)), 11) + s.Get() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StructBox() => Check(
        """
        interface I
        {
            int Get();
        }

        class C : I
        {
            public int N;
            public virtual int Get() => N++;
        }

        sealed class D : C
        {
            public override int Get() => base.Get() * 2;
        }

        struct S : I
        {
            public int N;
            public int Get() => N++;
        }

        static int Read<T>(T a)
            where T : struct, I
        {
            object o = a;
            return ((I)o).Get() * 10 + a.Get();
        }

        public static int Run(int x)
        {
            S item = new S
            {
                N = x
            };
            return Read<S>(item) * 11 + item.Get();
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Box, CastClass, Clone, CreateReference } from "./bcl/RuntimeModule.js";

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
          Get() {
            const reference = CreateReference(() => this, $v => {
              Clone($v, this);
            });
            const n = reference.get().N;
            reference.get().N = n + 1 | 0;
            return n;
          }
          $i$Example_Probe_2FI$Get() {
            return this.Get();
          }
        }

        function Read(a) {
          return Math.imul(CastClass(Box("Probe/S", a, true), "Probe/I").$i$Example_Probe_2FI$Get(), 10) + a.Get() | 0;
        }
        export function Run(x) {
          x = x | 0;
          let s2 = new S;
          s2.N = x | 0;
          let s = Clone(s2);
          return Math.imul(Read(Clone(s)), 11) + s.Get() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StructAs() => Check(
        """
        interface I
        {
            int Get();
        }

        class C : I
        {
            public int N;
            public virtual int Get() => N++;
        }

        sealed class D : C
        {
            public override int Get() => base.Get() * 2;
        }

        struct S : I
        {
            public int N;
            public int Get() => N++;
        }

        static int Read<T>(T a)
            where T : struct, I
        {
            object o = a;
            return (o as C)?.Get() ?? 7;
        }

        public static int Run(int x)
        {
            S item = new S
            {
                N = x
            };
            return Read<S>(item) * 11 + item.Get();
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Box, Clone, CreateReference, IsInstance } from "./bcl/RuntimeModule.js";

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
          Get() {
            const reference = CreateReference(() => this, $v => {
              Clone($v, this);
            });
            const n = reference.get().N;
            reference.get().N = n + 1 | 0;
            return n;
          }
        }

        function Read(a) {
          return IsInstance(Box("Probe/S", a, true), "Probe/C")?.Get() ?? 7;
        }
        export function Run(x) {
          x = x | 0;
          let s2 = new S;
          s2.N = x | 0;
          let s = Clone(s2);
          return Math.imul(Read(Clone(s)), 11) + s.Get() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StructTest() => Check(
        """
        interface I
        {
            int Get();
        }

        class C : I
        {
            public int N;
            public virtual int Get() => N++;
        }

        sealed class D : C
        {
            public override int Get() => base.Get() * 2;
        }

        struct S : I
        {
            public int N;
            public int Get() => N++;
        }

        static int Read<T>(T a)
            where T : struct, I
        {
            return a is C ? 1 : 2;
        }

        public static int Run(int x)
        {
            S item = new S
            {
                N = x
            };
            return Read<S>(item) * 11 + item.Get();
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
          Get() {
            const reference = CreateReference(() => this, $v => {
              Clone($v, this);
            });
            const n = reference.get().N;
            reference.get().N = n + 1 | 0;
            return n;
          }
        }

        function Read(a) {
          return 2;
        }
        export function Run(x) {
          x = x | 0;
          let s2 = new S;
          s2.N = x | 0;
          let s = Clone(s2);
          return Math.imul(Read(Clone(s)), 11) + s.Get() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StructType() => Check(
        """
        interface I
        {
            int Get();
        }

        class C : I
        {
            public int N;
            public virtual int Get() => N++;
        }

        sealed class D : C
        {
            public override int Get() => base.Get() * 2;
        }

        struct S : I
        {
            public int N;
            public int Get() => N++;
        }

        static int Read<T>(T a)
            where T : struct, I
        {
            return typeof(T) == typeof(S) ? 1 : 2;
        }

        public static int Run(int x)
        {
            S item = new S
            {
                N = x
            };
            return Read<S>(item) * 11 + item.Get();
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, TypeHandle } from "./bcl/RuntimeModule.js";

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
          Get() {
            const reference = CreateReference(() => this, $v => {
              Clone($v, this);
            });
            const n = reference.get().N;
            reference.get().N = n + 1 | 0;
            return n;
          }
        }

        function Read(a) {
          return TypeHandle("Probe/S") !== TypeHandle("Probe/S") ? 2 : 1;
        }
        export function Run(x) {
          x = x | 0;
          let s2 = new S;
          s2.N = x | 0;
          let s = Clone(s2);
          return Math.imul(Read(Clone(s)), 11) + s.Get() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StructDelegate() => Check(
        """
        interface I
        {
            int Get();
        }

        class C : I
        {
            public int N;
            public virtual int Get() => N++;
        }

        sealed class D : C
        {
            public override int Get() => base.Get() * 2;
        }

        struct S : I
        {
            public int N;
            public int Get() => N++;
        }

        static int Read<T>(T a)
            where T : struct, I
        {
            Func<int> f = a.Get;
            return f() * 10 + f();
        }

        public static int Run(int x)
        {
            S item = new S
            {
                N = x
            };
            return Read<S>(item) * 11 + item.Get();
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Box, Clone, CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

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
          Get() {
            const reference = CreateReference(() => this, $v => {
              Clone($v, this);
            });
            const n = reference.get().N;
            reference.get().N = n + 1 | 0;
            return n;
          }
          $i$Example_Probe_2FI$Get() {
            return this.Get();
          }
        }

        function Read(a) {
          const callback = CreateDelegate(Box("Probe/S", a, true), ($t, ...$a) => EnsureNotNull($t).$i$Example_Probe_2FI$Get(...$a), "[Example]Probe/I::Get|32/0/0/int32|", "System.Func<System.Int32>", 1, 0);
          return Math.imul(callback(), 10) + callback() | 0;
        }
        export function Run(x) {
          x = x | 0;
          let s2 = new S;
          s2.N = x | 0;
          let s = Clone(s2);
          return Math.imul(Read(Clone(s)), 11) + s.Get() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StructLambda() => Check(
        """
        interface I
        {
            int Get();
        }

        class C : I
        {
            public int N;
            public virtual int Get() => N++;
        }

        sealed class D : C
        {
            public override int Get() => base.Get() * 2;
        }

        struct S : I
        {
            public int N;
            public int Get() => N++;
        }

        static int Read<T>(T a)
            where T : struct, I
        {
            Func<int> f = () => a.Get();
            return f() * 10 + f();
        }

        public static int Run(int x)
        {
            S item = new S
            {
                N = x
            };
            return Read<S>(item) * 11 + item.Get();
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure4_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass4_0<Probe/S>", "System.Object"], Probe$Closure4_0.prototype, null);
          }
          a = new S;
          static $new() {
            const $o = new Probe$Closure4_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Read$0() {
            return EnsureNotNull(this).a.Get();
          }
        }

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
          Get() {
            const reference = CreateReference(() => this, $v => {
              Clone($v, this);
            });
            const n = reference.get().N;
            reference.get().N = n + 1 | 0;
            return n;
          }
        }

        function Read(a) {
          const value2 = Probe$Closure4_0.$new();
          const value = Clone(a);
          value2.a = Clone(value, value2.a);
          const callback = CreateDelegate(value2, ($t, ...$a) => Probe$Closure4_0.prototype.$lambda$Read$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass4_0`1::<Read>b__0|32/0/0/int32|<[Example]Probe/S>", "System.Func<System.Int32>", 1, 0);
          return Math.imul(callback(), 10) + callback() | 0;
        }
        export function Run(x) {
          x = x | 0;
          let s2 = new S;
          s2.N = x | 0;
          let s = Clone(s2);
          return Math.imul(Read(Clone(s)), 11) + s.Get() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StructArray() => Check(
        """
        interface I
        {
            int Get();
        }

        class C : I
        {
            public int N;
            public virtual int Get() => N++;
        }

        sealed class D : C
        {
            public override int Get() => base.Get() * 2;
        }

        struct S : I
        {
            public int N;
            public int Get() => N++;
        }

        static int Read<T>(T a)
            where T : struct, I
        {
            T[] data = [a];
            return data[0].Get() + data[0].Get();
        }

        public static int Run(int x)
        {
            S item = new S
            {
                N = x
            };
            return Read<S>(item) * 11 + item.Get();
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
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
          Get() {
            const reference = CreateReference(() => this, $v => {
              Clone($v, this);
            });
            const n = reference.get().N;
            reference.get().N = n + 1 | 0;
            return n;
          }
        }

        function Read(a) {
          const array = CreateArray(null, 1, "Probe/S", () => new S);
          SetArrayElement(array, 0, a, true);
          return GetArrayElement(array, 0, false).Get() + GetArrayElement(array, 0, false).Get() | 0;
        }
        export function Run(x) {
          x = x | 0;
          let s2 = new S;
          s2.N = x | 0;
          let s = Clone(s2);
          return Math.imul(Read(Clone(s)), 11) + s.Get() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StructLocal() => Check(
        """
        interface I
        {
            int Get();
        }

        class C : I
        {
            public int N;
            public virtual int Get() => N++;
        }

        sealed class D : C
        {
            public override int Get() => base.Get() * 2;
        }

        struct S : I
        {
            public int N;
            public int Get() => N++;
        }

        static int Read<T>(T a)
            where T : struct, I
        {
            int Read() => a.Get();
            return Read() * 10 + Read();
        }

        public static int Run(int x)
        {
            S item = new S
            {
                N = x
            };
            return Read<S>(item) * 11 + item.Get();
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class Probe$Closure4_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass4_0<Probe/S>", "System.ValueType", "System.Object"], Probe$Closure4_0.prototype, Probe$Closure4_0.$copy);
          }
          a = new S;
          static $copy($source, $c) {
            $c ??= new Probe$Closure4_0;
            $c.a = Clone($source.a, $c.a);
            return $c;
          }
        }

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
          Get() {
            const reference = CreateReference(() => this, $v => {
              Clone($v, this);
            });
            const n = reference.get().N;
            reference.get().N = n + 1 | 0;
            return n;
          }
        }

        function $local$Read$Read$4_0(arg0) {
          return arg0.get().a.Get();
        }
        function Read(a) {
          let value = new Probe$Closure4_0;
          value.a = Clone(a, value.a);
          return Math.imul($local$Read$Read$4_0(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })), 10) + $local$Read$Read$4_0(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) | 0;
        }
        export function Run(x) {
          x = x | 0;
          let s2 = new S;
          s2.N = x | 0;
          let s = Clone(s2);
          return Math.imul(Read(Clone(s)), 11) + s.Get() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StructLock() => Check(
        """
        interface I
        {
            int Get();
        }

        class C : I
        {
            public int N;
            public virtual int Get() => N++;
        }

        sealed class D : C
        {
            public override int Get() => base.Get() * 2;
        }

        struct S : I
        {
            public int N;
            public int Get() => N++;
        }

        static int Read<T>(T a)
            where T : struct, I
        {
            lock ((object)a)
            {
                return a.Get();
            }
        }

        public static int Run(int x)
        {
            S item = new S
            {
                N = x
            };
            return Read<S>(item) * 11 + item.Get();
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { MonitorAcquire, MonitorExit } from "./bcl/MonitorModule.js";
        import { Box, Clone, CreateReference } from "./bcl/RuntimeModule.js";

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
          Get() {
            const reference = CreateReference(() => this, $v => {
              Clone($v, this);
            });
            const n = reference.get().N;
            reference.get().N = n + 1 | 0;
            return n;
          }
        }

        function Read(a) {
          const value = Box("Probe/S", a, true);
          MonitorAcquire(value);
          try {
            return a.Get();
          } finally {
            MonitorExit(value);
          }
        }
        export function Run(x) {
          x = x | 0;
          let s2 = new S;
          s2.N = x | 0;
          let s = Clone(s2);
          return Math.imul(Read(Clone(s)), 11) + s.Get() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StructTuple() => Check(
        """
        interface I
        {
            int Get();
        }

        class C : I
        {
            public int N;
            public virtual int Get() => N++;
        }

        sealed class D : C
        {
            public override int Get() => base.Get() * 2;
        }

        struct S : I
        {
            public int N;
            public int Get() => N++;
        }

        static int Read<T>(T a)
            where T : struct, I
        {
            var pair = (a, a);
            return pair.Item1.Get() + pair.Item2.Get();
        }

        public static int Run(int x)
        {
            S item = new S
            {
                N = x
            };
            return Read<S>(item) * 11 + item.Get();
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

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
          Get() {
            const reference = CreateReference(() => this, $v => {
              Clone($v, this);
            });
            const n = reference.get().N;
            reference.get().N = n + 1 | 0;
            return n;
          }
        }

        function Read(a) {
          let value = TupleCreate("System.ValueTuple<Probe/S, Probe/S>", 3, [Clone(a), Clone(a)]);
          return TupleGet(value, 1).Get() + TupleGet(value, 2).Get() | 0;
        }
        export function Run(x) {
          x = x | 0;
          let s2 = new S;
          s2.N = x | 0;
          let s = Clone(s2);
          return Math.imul(Read(Clone(s)), 11) + s.Get() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task InterfaceCall() => Check(
        """
        interface I
        {
            int Get();
        }

        class C : I
        {
            public int N;
            public virtual int Get() => N++;
        }

        sealed class D : C
        {
            public override int Get() => base.Get() * 2;
        }

        struct S : I
        {
            public int N;
            public int Get() => N++;
        }

        static int Read<T>(T a)
            where T : I
        {
            return a.Get() + a.Get();
        }

        public static int Run(int x)
        {
            I item = x < 0 ? (I)new C
            {
                N = x
            }

            : new S
            {
                N = x
            };
            return Read<I>(item) * 11 + item.Get();
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Box, Clone, CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          N = 0;
          Get() {
            const n = this.N;
            this.N = n + 1 | 0;
            return n;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $i$Example_Probe_2FI$Get() {
            return this.Get();
          }
        }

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
          Get() {
            const reference = CreateReference(() => this, $v => {
              Clone($v, this);
            });
            const n = reference.get().N;
            reference.get().N = n + 1 | 0;
            return n;
          }
          $i$Example_Probe_2FI$Get() {
            return this.Get();
          }
        }

        function Read(a) {
          return EnsureNotNull(CreateReference(() => a, $v => {
            a = $v;
          }).get()).$i$Example_Probe_2FI$Get() + EnsureNotNull(CreateReference(() => a, $v => {
            a = $v;
          }).get()).$i$Example_Probe_2FI$Get() | 0;
        }
        export function Run(x) {
          x = x | 0;
          let copy = new S;
          let merged;
          if (x >= 0) {
            copy = Clone(new S, copy);
            copy.N = x | 0;
            merged = Box("Probe/S", copy, true);
          } else {
            const c = C.$new();
            c.N = x | 0;
            merged = c;
          }
          const value = merged;
          return Math.imul(Read(value), 11) + EnsureNotNull(value).$i$Example_Probe_2FI$Get() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task InterfaceBox() => Check(
        """
        interface I
        {
            int Get();
        }

        class C : I
        {
            public int N;
            public virtual int Get() => N++;
        }

        sealed class D : C
        {
            public override int Get() => base.Get() * 2;
        }

        struct S : I
        {
            public int N;
            public int Get() => N++;
        }

        static int Read<T>(T a)
            where T : I
        {
            object o = a;
            return ((I)o).Get() * 10 + a.Get();
        }

        public static int Run(int x)
        {
            I item = x < 0 ? (I)new C
            {
                N = x
            }

            : new S
            {
                N = x
            };
            return Read<I>(item) * 11 + item.Get();
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Box, CastClass, Clone, CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          N = 0;
          Get() {
            const n = this.N;
            this.N = n + 1 | 0;
            return n;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $i$Example_Probe_2FI$Get() {
            return this.Get();
          }
        }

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
          Get() {
            const reference = CreateReference(() => this, $v => {
              Clone($v, this);
            });
            const n = reference.get().N;
            reference.get().N = n + 1 | 0;
            return n;
          }
          $i$Example_Probe_2FI$Get() {
            return this.Get();
          }
        }

        function Read(a) {
          return Math.imul(EnsureNotNull(CastClass(a, "Probe/I")).$i$Example_Probe_2FI$Get(), 10) + EnsureNotNull(CreateReference(() => a, $v => {
            a = $v;
          }).get()).$i$Example_Probe_2FI$Get() | 0;
        }
        export function Run(x) {
          x = x | 0;
          let copy = new S;
          let merged;
          if (x >= 0) {
            copy = Clone(new S, copy);
            copy.N = x | 0;
            merged = Box("Probe/S", copy, true);
          } else {
            const c = C.$new();
            c.N = x | 0;
            merged = c;
          }
          const value = merged;
          return Math.imul(Read(value), 11) + EnsureNotNull(value).$i$Example_Probe_2FI$Get() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task InterfaceAs() => Check(
        """
        interface I
        {
            int Get();
        }

        class C : I
        {
            public int N;
            public virtual int Get() => N++;
        }

        sealed class D : C
        {
            public override int Get() => base.Get() * 2;
        }

        struct S : I
        {
            public int N;
            public int Get() => N++;
        }

        static int Read<T>(T a)
            where T : I
        {
            object o = a;
            return (o as C)?.Get() ?? 7;
        }

        public static int Run(int x)
        {
            I item = x < 0 ? (I)new C
            {
                N = x
            }

            : new S
            {
                N = x
            };
            return Read<I>(item) * 11 + item.Get();
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Box, Clone, CreateReference, EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          N = 0;
          Get() {
            const n = this.N;
            this.N = n + 1 | 0;
            return n;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $i$Example_Probe_2FI$Get() {
            return this.Get();
          }
        }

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
          Get() {
            const reference = CreateReference(() => this, $v => {
              Clone($v, this);
            });
            const n = reference.get().N;
            reference.get().N = n + 1 | 0;
            return n;
          }
          $i$Example_Probe_2FI$Get() {
            return this.Get();
          }
        }

        function Read(a) {
          return IsInstance(a, "Probe/C")?.Get() ?? 7;
        }
        export function Run(x) {
          x = x | 0;
          let copy = new S;
          let merged;
          if (x >= 0) {
            copy = Clone(new S, copy);
            copy.N = x | 0;
            merged = Box("Probe/S", copy, true);
          } else {
            const c = C.$new();
            c.N = x | 0;
            merged = c;
          }
          const value = merged;
          return Math.imul(Read(value), 11) + EnsureNotNull(value).$i$Example_Probe_2FI$Get() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task InterfaceTest() => Check(
        """
        interface I
        {
            int Get();
        }

        class C : I
        {
            public int N;
            public virtual int Get() => N++;
        }

        sealed class D : C
        {
            public override int Get() => base.Get() * 2;
        }

        struct S : I
        {
            public int N;
            public int Get() => N++;
        }

        static int Read<T>(T a)
            where T : I
        {
            return a is C ? 1 : 2;
        }

        public static int Run(int x)
        {
            I item = x < 0 ? (I)new C
            {
                N = x
            }

            : new S
            {
                N = x
            };
            return Read<I>(item) * 11 + item.Get();
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Box, Clone, CreateReference, EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          N = 0;
          Get() {
            const n = this.N;
            this.N = n + 1 | 0;
            return n;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $i$Example_Probe_2FI$Get() {
            return this.Get();
          }
        }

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
          Get() {
            const reference = CreateReference(() => this, $v => {
              Clone($v, this);
            });
            const n = reference.get().N;
            reference.get().N = n + 1 | 0;
            return n;
          }
          $i$Example_Probe_2FI$Get() {
            return this.Get();
          }
        }

        function Read(a) {
          return IsInstance(a, "Probe/C") === null ? 2 : 1;
        }
        export function Run(x) {
          x = x | 0;
          let copy = new S;
          let merged;
          if (x >= 0) {
            copy = Clone(new S, copy);
            copy.N = x | 0;
            merged = Box("Probe/S", copy, true);
          } else {
            const c = C.$new();
            c.N = x | 0;
            merged = c;
          }
          const value = merged;
          return Math.imul(Read(value), 11) + EnsureNotNull(value).$i$Example_Probe_2FI$Get() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task InterfaceType() => Check(
        """
        interface I
        {
            int Get();
        }

        class C : I
        {
            public int N;
            public virtual int Get() => N++;
        }

        sealed class D : C
        {
            public override int Get() => base.Get() * 2;
        }

        struct S : I
        {
            public int N;
            public int Get() => N++;
        }

        static int Read<T>(T a)
            where T : I
        {
            return typeof(T) == typeof(S) ? 1 : 2;
        }

        public static int Run(int x)
        {
            I item = x < 0 ? (I)new C
            {
                N = x
            }

            : new S
            {
                N = x
            };
            return Read<I>(item) * 11 + item.Get();
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Box, Clone, CreateReference, EnsureNotNull, TypeHandle } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          N = 0;
          Get() {
            const n = this.N;
            this.N = n + 1 | 0;
            return n;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $i$Example_Probe_2FI$Get() {
            return this.Get();
          }
        }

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
          Get() {
            const reference = CreateReference(() => this, $v => {
              Clone($v, this);
            });
            const n = reference.get().N;
            reference.get().N = n + 1 | 0;
            return n;
          }
          $i$Example_Probe_2FI$Get() {
            return this.Get();
          }
        }

        function Read(a) {
          return TypeHandle("Probe/I") !== TypeHandle("Probe/S") ? 2 : 1;
        }
        export function Run(x) {
          x = x | 0;
          let copy = new S;
          let merged;
          if (x >= 0) {
            copy = Clone(new S, copy);
            copy.N = x | 0;
            merged = Box("Probe/S", copy, true);
          } else {
            const c = C.$new();
            c.N = x | 0;
            merged = c;
          }
          const value = merged;
          return Math.imul(Read(value), 11) + EnsureNotNull(value).$i$Example_Probe_2FI$Get() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task InterfaceDelegate() => Check(
        """
        interface I
        {
            int Get();
        }

        class C : I
        {
            public int N;
            public virtual int Get() => N++;
        }

        sealed class D : C
        {
            public override int Get() => base.Get() * 2;
        }

        struct S : I
        {
            public int N;
            public int Get() => N++;
        }

        static int Read<T>(T a)
            where T : I
        {
            Func<int> f = a.Get;
            return f() * 10 + f();
        }

        public static int Run(int x)
        {
            I item = x < 0 ? (I)new C
            {
                N = x
            }

            : new S
            {
                N = x
            };
            return Read<I>(item) * 11 + item.Get();
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Box, Clone, CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          N = 0;
          Get() {
            const n = this.N;
            this.N = n + 1 | 0;
            return n;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $i$Example_Probe_2FI$Get() {
            return this.Get();
          }
        }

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
          Get() {
            const reference = CreateReference(() => this, $v => {
              Clone($v, this);
            });
            const n = reference.get().N;
            reference.get().N = n + 1 | 0;
            return n;
          }
          $i$Example_Probe_2FI$Get() {
            return this.Get();
          }
        }

        function Read(a) {
          const callback = CreateDelegate(EnsureNotNull(a), ($t, ...$a) => EnsureNotNull($t).$i$Example_Probe_2FI$Get(...$a), "[Example]Probe/I::Get|32/0/0/int32|", "System.Func<System.Int32>", 1, 0);
          return Math.imul(callback(), 10) + callback() | 0;
        }
        export function Run(x) {
          x = x | 0;
          let copy = new S;
          let merged;
          if (x >= 0) {
            copy = Clone(new S, copy);
            copy.N = x | 0;
            merged = Box("Probe/S", copy, true);
          } else {
            const c = C.$new();
            c.N = x | 0;
            merged = c;
          }
          const value = merged;
          return Math.imul(Read(value), 11) + EnsureNotNull(value).$i$Example_Probe_2FI$Get() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task InterfaceLambda() => Check(
        """
        interface I
        {
            int Get();
        }

        class C : I
        {
            public int N;
            public virtual int Get() => N++;
        }

        sealed class D : C
        {
            public override int Get() => base.Get() * 2;
        }

        struct S : I
        {
            public int N;
            public int Get() => N++;
        }

        static int Read<T>(T a)
            where T : I
        {
            Func<int> f = () => a.Get();
            return f() * 10 + f();
        }

        public static int Run(int x)
        {
            I item = x < 0 ? (I)new C
            {
                N = x
            }

            : new S
            {
                N = x
            };
            return Read<I>(item) * 11 + item.Get();
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Box, Clone, CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure4_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass4_0<Probe/I>", "System.Object"], Probe$Closure4_0.prototype, null);
          }
          a = null;
          static $new() {
            const $o = new Probe$Closure4_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Read$0() {
            return EnsureNotNull(($r => CreateReference(() => $r.a, $v => {
              $r.a = $v;
            }))(EnsureNotNull(this)).get()).$i$Example_Probe_2FI$Get();
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          N = 0;
          Get() {
            const n = this.N;
            this.N = n + 1 | 0;
            return n;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $i$Example_Probe_2FI$Get() {
            return this.Get();
          }
        }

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
          Get() {
            const reference = CreateReference(() => this, $v => {
              Clone($v, this);
            });
            const n = reference.get().N;
            reference.get().N = n + 1 | 0;
            return n;
          }
          $i$Example_Probe_2FI$Get() {
            return this.Get();
          }
        }

        function Read(a) {
          const value = Probe$Closure4_0.$new();
          value.a = a;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure4_0.prototype.$lambda$Read$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass4_0`1::<Read>b__0|32/0/0/int32|<[Example]Probe/I>", "System.Func<System.Int32>", 1, 0);
          return Math.imul(callback(), 10) + callback() | 0;
        }
        export function Run(x) {
          x = x | 0;
          let copy = new S;
          let merged;
          if (x >= 0) {
            copy = Clone(new S, copy);
            copy.N = x | 0;
            merged = Box("Probe/S", copy, true);
          } else {
            const c = C.$new();
            c.N = x | 0;
            merged = c;
          }
          const value = merged;
          return Math.imul(Read(value), 11) + EnsureNotNull(value).$i$Example_Probe_2FI$Get() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task InterfaceArray() => Check(
        """
        interface I
        {
            int Get();
        }

        class C : I
        {
            public int N;
            public virtual int Get() => N++;
        }

        sealed class D : C
        {
            public override int Get() => base.Get() * 2;
        }

        struct S : I
        {
            public int N;
            public int Get() => N++;
        }

        static int Read<T>(T a)
            where T : I
        {
            T[] data = [a];
            return data[0].Get() + data[0].Get();
        }

        public static int Run(int x)
        {
            I item = x < 0 ? (I)new C
            {
                N = x
            }

            : new S
            {
                N = x
            };
            return Read<I>(item) * 11 + item.Get();
        }
        """,
        """
        import { CreateArray, GetArrayElementReference, SetArrayElement } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Box, Clone, CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          N = 0;
          Get() {
            const n = this.N;
            this.N = n + 1 | 0;
            return n;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $i$Example_Probe_2FI$Get() {
            return this.Get();
          }
        }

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
          Get() {
            const reference = CreateReference(() => this, $v => {
              Clone($v, this);
            });
            const n = reference.get().N;
            reference.get().N = n + 1 | 0;
            return n;
          }
          $i$Example_Probe_2FI$Get() {
            return this.Get();
          }
        }

        function Read(a) {
          const array = CreateArray(null, 1, "Probe/I", null);
          SetArrayElement(array, 0, a, false);
          return EnsureNotNull(GetArrayElementReference(array, 0, false).get()).$i$Example_Probe_2FI$Get() + EnsureNotNull(GetArrayElementReference(array, 0, false).get()).$i$Example_Probe_2FI$Get() | 0;
        }
        export function Run(x) {
          x = x | 0;
          let copy = new S;
          let merged;
          if (x >= 0) {
            copy = Clone(new S, copy);
            copy.N = x | 0;
            merged = Box("Probe/S", copy, true);
          } else {
            const c = C.$new();
            c.N = x | 0;
            merged = c;
          }
          const value = merged;
          return Math.imul(Read(value), 11) + EnsureNotNull(value).$i$Example_Probe_2FI$Get() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task InterfaceLocal() => Check(
        """
        interface I
        {
            int Get();
        }

        class C : I
        {
            public int N;
            public virtual int Get() => N++;
        }

        sealed class D : C
        {
            public override int Get() => base.Get() * 2;
        }

        struct S : I
        {
            public int N;
            public int Get() => N++;
        }

        static int Read<T>(T a)
            where T : I
        {
            int Read() => a.Get();
            return Read() * 10 + Read();
        }

        public static int Run(int x)
        {
            I item = x < 0 ? (I)new C
            {
                N = x
            }

            : new S
            {
                N = x
            };
            return Read<I>(item) * 11 + item.Get();
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Box, Clone, CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure4_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass4_0<Probe/I>", "System.ValueType", "System.Object"], Probe$Closure4_0.prototype, Probe$Closure4_0.$copy);
          }
          a = null;
          static $copy($source, $c) {
            $c ??= new Probe$Closure4_0;
            $c.a = $source.a;
            return $c;
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          N = 0;
          Get() {
            const n = this.N;
            this.N = n + 1 | 0;
            return n;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $i$Example_Probe_2FI$Get() {
            return this.Get();
          }
        }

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
          Get() {
            const reference = CreateReference(() => this, $v => {
              Clone($v, this);
            });
            const n = reference.get().N;
            reference.get().N = n + 1 | 0;
            return n;
          }
          $i$Example_Probe_2FI$Get() {
            return this.Get();
          }
        }

        function $local$Read$Read$4_0(arg0) {
          return EnsureNotNull(($r => CreateReference(() => $r.get().a, $v => {
            $r.get().a = $v;
          }))(arg0).get()).$i$Example_Probe_2FI$Get();
        }
        function Read(a) {
          let value = new Probe$Closure4_0;
          value.a = a;
          return Math.imul($local$Read$Read$4_0(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })), 10) + $local$Read$Read$4_0(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) | 0;
        }
        export function Run(x) {
          x = x | 0;
          let copy = new S;
          let merged;
          if (x >= 0) {
            copy = Clone(new S, copy);
            copy.N = x | 0;
            merged = Box("Probe/S", copy, true);
          } else {
            const c = C.$new();
            c.N = x | 0;
            merged = c;
          }
          const value = merged;
          return Math.imul(Read(value), 11) + EnsureNotNull(value).$i$Example_Probe_2FI$Get() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task InterfaceLock() => Check(
        """
        interface I
        {
            int Get();
        }

        class C : I
        {
            public int N;
            public virtual int Get() => N++;
        }

        sealed class D : C
        {
            public override int Get() => base.Get() * 2;
        }

        struct S : I
        {
            public int N;
            public int Get() => N++;
        }

        static int Read<T>(T a)
            where T : I
        {
            lock ((object)a)
            {
                return a.Get();
            }
        }

        public static int Run(int x)
        {
            I item = x < 0 ? (I)new C
            {
                N = x
            }

            : new S
            {
                N = x
            };
            return Read<I>(item) * 11 + item.Get();
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { MonitorAcquire, MonitorExit } from "./bcl/MonitorModule.js";
        import { Box, Clone, CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          N = 0;
          Get() {
            const n = this.N;
            this.N = n + 1 | 0;
            return n;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $i$Example_Probe_2FI$Get() {
            return this.Get();
          }
        }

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
          Get() {
            const reference = CreateReference(() => this, $v => {
              Clone($v, this);
            });
            const n = reference.get().N;
            reference.get().N = n + 1 | 0;
            return n;
          }
          $i$Example_Probe_2FI$Get() {
            return this.Get();
          }
        }

        function Read(a) {
          const value = a;
          MonitorAcquire(value);
          try {
            return EnsureNotNull(CreateReference(() => a, $v => {
              a = $v;
            }).get()).$i$Example_Probe_2FI$Get();
          } finally {
            MonitorExit(value);
          }
        }
        export function Run(x) {
          x = x | 0;
          let copy = new S;
          let merged;
          if (x >= 0) {
            copy = Clone(new S, copy);
            copy.N = x | 0;
            merged = Box("Probe/S", copy, true);
          } else {
            const c = C.$new();
            c.N = x | 0;
            merged = c;
          }
          const value = merged;
          return Math.imul(Read(value), 11) + EnsureNotNull(value).$i$Example_Probe_2FI$Get() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task InterfaceDefault() => Check(
        """
        interface I
        {
            int Get();
        }

        class C : I
        {
            public int N;
            public virtual int Get() => N++;
        }

        sealed class D : C
        {
            public override int Get() => base.Get() * 2;
        }

        struct S : I
        {
            public int N;
            public int Get() => N++;
        }

        static int Read<T>(T a)
            where T : I
        {
            T b = default(T);
            return b is null ? a.Get() : b.Get();
        }

        public static int Run(int x)
        {
            I item = x < 0 ? (I)new C
            {
                N = x
            }

            : new S
            {
                N = x
            };
            return Read<I>(item) * 11 + item.Get();
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { NullableRead } from "./bcl/NullableModule.js";
        import { Box, Clone, CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          N = 0;
          Get() {
            const n = this.N;
            this.N = n + 1 | 0;
            return n;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $i$Example_Probe_2FI$Get() {
            return this.Get();
          }
        }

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
          Get() {
            const reference = CreateReference(() => this, $v => {
              Clone($v, this);
            });
            const n = reference.get().N;
            reference.get().N = n + 1 | 0;
            return n;
          }
          $i$Example_Probe_2FI$Get() {
            return this.Get();
          }
        }

        function Read(a) {
          let value = null;
          value = null;
          return ($nullExit => {
            try {
              return EnsureNotNull(NullableRead(CreateReference(() => value, $v => {
                value = $v;
              }), true, true, false, $nullExit).get()).$i$Example_Probe_2FI$Get();
            } catch ($nullError) {
              if ($nullError === $nullExit) {
                return null;
              }
              throw $nullError;
            }
          })({}) ?? EnsureNotNull(CreateReference(() => a, $v => {
            a = $v;
          }).get()).$i$Example_Probe_2FI$Get();
        }
        export function Run(x) {
          x = x | 0;
          let copy = new S;
          let merged;
          if (x >= 0) {
            copy = Clone(new S, copy);
            copy.N = x | 0;
            merged = Box("Probe/S", copy, true);
          } else {
            const c = C.$new();
            c.N = x | 0;
            merged = c;
          }
          const value = merged;
          return Math.imul(Read(value), 11) + EnsureNotNull(value).$i$Example_Probe_2FI$Get() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task InterfaceTuple() => Check(
        """
        interface I
        {
            int Get();
        }

        class C : I
        {
            public int N;
            public virtual int Get() => N++;
        }

        sealed class D : C
        {
            public override int Get() => base.Get() * 2;
        }

        struct S : I
        {
            public int N;
            public int Get() => N++;
        }

        static int Read<T>(T a)
            where T : I
        {
            var pair = (a, a);
            return pair.Item1.Get() + pair.Item2.Get();
        }

        public static int Run(int x)
        {
            I item = x < 0 ? (I)new C
            {
                N = x
            }

            : new S
            {
                N = x
            };
            return Read<I>(item) * 11 + item.Get();
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Box, Clone, CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { TupleAddress, TupleCreate } from "./bcl/ValueTupleModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          N = 0;
          Get() {
            const n = this.N;
            this.N = n + 1 | 0;
            return n;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $i$Example_Probe_2FI$Get() {
            return this.Get();
          }
        }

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
          Get() {
            const reference = CreateReference(() => this, $v => {
              Clone($v, this);
            });
            const n = reference.get().N;
            reference.get().N = n + 1 | 0;
            return n;
          }
          $i$Example_Probe_2FI$Get() {
            return this.Get();
          }
        }

        function Read(a) {
          let value = TupleCreate("System.ValueTuple<Probe/I, Probe/I>", 0, [a, a]);
          return EnsureNotNull(TupleAddress(value, 1, 0).get()).$i$Example_Probe_2FI$Get() + EnsureNotNull(TupleAddress(value, 2, 0).get()).$i$Example_Probe_2FI$Get() | 0;
        }
        export function Run(x) {
          x = x | 0;
          let copy = new S;
          let merged;
          if (x >= 0) {
            copy = Clone(new S, copy);
            copy.N = x | 0;
            merged = Box("Probe/S", copy, true);
          } else {
            const c = C.$new();
            c.N = x | 0;
            merged = c;
          }
          const value = merged;
          return Math.imul(Read(value), 11) + EnsureNotNull(value).$i$Example_Probe_2FI$Get() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task DerivedCall() => Check(
        """
        interface I
        {
            int Get();
        }

        class C : I
        {
            public int N;
            public virtual int Get() => N++;
        }

        sealed class D : C
        {
            public override int Get() => base.Get() * 2;
        }

        struct S : I
        {
            public int N;
            public int Get() => N++;
        }

        static int Read<T>(T a)
            where T : C, new()
        {
            return a.Get() + a.Get();
        }

        public static int Run(int x)
        {
            D item = new D
            {
                N = x
            };
            return Read<D>(item) * 11 + item.Get();
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          N = 0;
          Get() {
            const n = EnsureNotNull(this).N;
            EnsureNotNull(this).N = n + 1 | 0;
            return n;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        class D extends C {
          constructor() {
            super();
            RegisterType(this, ["Probe/D", "Probe/C", "Probe/I", "System.Object"], D.prototype, null);
          }
          Get() {
            return Math.imul(C.prototype.Get.call(this), 2);
          }
          static $new() {
            const $o = new D;
            $o.$ctor();
            return $o;
          }
          $ctor() {
            C.prototype.$ctor.call(this);
          }
        }

        function Read(a) {
          return EnsureNotNull(a).Get() + EnsureNotNull(a).Get() | 0;
        }
        export function Run(x) {
          x = x | 0;
          const d = D.$new();
          d.N = x | 0;
          return Math.imul(Read(d), 11) + d.Get() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task DerivedBox() => Check(
        """
        interface I
        {
            int Get();
        }

        class C : I
        {
            public int N;
            public virtual int Get() => N++;
        }

        sealed class D : C
        {
            public override int Get() => base.Get() * 2;
        }

        struct S : I
        {
            public int N;
            public int Get() => N++;
        }

        static int Read<T>(T a)
            where T : C, new()
        {
            object o = a;
            return ((I)o).Get() * 10 + a.Get();
        }

        public static int Run(int x)
        {
            D item = new D
            {
                N = x
            };
            return Read<D>(item) * 11 + item.Get();
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CastClass, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          N = 0;
          Get() {
            const n = EnsureNotNull(this).N;
            EnsureNotNull(this).N = n + 1 | 0;
            return n;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        class D extends C {
          constructor() {
            super();
            RegisterType(this, ["Probe/D", "Probe/C", "Probe/I", "System.Object"], D.prototype, null);
          }
          Get() {
            return Math.imul(C.prototype.Get.call(this), 2);
          }
          static $new() {
            const $o = new D;
            $o.$ctor();
            return $o;
          }
          $ctor() {
            C.prototype.$ctor.call(this);
          }
          $i$Example_Probe_2FI$Get() {
            return this.Get();
          }
        }

        function Read(a) {
          return Math.imul(EnsureNotNull(CastClass(a, "Probe/I")).$i$Example_Probe_2FI$Get(), 10) + EnsureNotNull(a).Get() | 0;
        }
        export function Run(x) {
          x = x | 0;
          const d = D.$new();
          d.N = x | 0;
          return Math.imul(Read(d), 11) + d.Get() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task DerivedAs() => Check(
        """
        interface I
        {
            int Get();
        }

        class C : I
        {
            public int N;
            public virtual int Get() => N++;
        }

        sealed class D : C
        {
            public override int Get() => base.Get() * 2;
        }

        struct S : I
        {
            public int N;
            public int Get() => N++;
        }

        static int Read<T>(T a)
            where T : C, new()
        {
            object o = a;
            return (o as C)?.Get() ?? 7;
        }

        public static int Run(int x)
        {
            D item = new D
            {
                N = x
            };
            return Read<D>(item) * 11 + item.Get();
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          N = 0;
          Get() {
            const n = EnsureNotNull(this).N;
            EnsureNotNull(this).N = n + 1 | 0;
            return n;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        class D extends C {
          constructor() {
            super();
            RegisterType(this, ["Probe/D", "Probe/C", "Probe/I", "System.Object"], D.prototype, null);
          }
          Get() {
            return Math.imul(C.prototype.Get.call(this), 2);
          }
          static $new() {
            const $o = new D;
            $o.$ctor();
            return $o;
          }
          $ctor() {
            C.prototype.$ctor.call(this);
          }
        }

        function Read(a) {
          return IsInstance(a, "Probe/C")?.Get() ?? 7;
        }
        export function Run(x) {
          x = x | 0;
          const d = D.$new();
          d.N = x | 0;
          return Math.imul(Read(d), 11) + d.Get() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task DerivedTest() => Check(
        """
        interface I
        {
            int Get();
        }

        class C : I
        {
            public int N;
            public virtual int Get() => N++;
        }

        sealed class D : C
        {
            public override int Get() => base.Get() * 2;
        }

        struct S : I
        {
            public int N;
            public int Get() => N++;
        }

        static int Read<T>(T a)
            where T : C, new()
        {
            return a is C ? 1 : 2;
        }

        public static int Run(int x)
        {
            D item = new D
            {
                N = x
            };
            return Read<D>(item) * 11 + item.Get();
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          N = 0;
          Get() {
            const n = EnsureNotNull(this).N;
            EnsureNotNull(this).N = n + 1 | 0;
            return n;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        class D extends C {
          constructor() {
            super();
            RegisterType(this, ["Probe/D", "Probe/C", "Probe/I", "System.Object"], D.prototype, null);
          }
          Get() {
            return Math.imul(C.prototype.Get.call(this), 2);
          }
          static $new() {
            const $o = new D;
            $o.$ctor();
            return $o;
          }
          $ctor() {
            C.prototype.$ctor.call(this);
          }
        }

        function Read(a) {
          return (a ?? null) === null ? 2 : 1;
        }
        export function Run(x) {
          x = x | 0;
          const d = D.$new();
          d.N = x | 0;
          return Math.imul(Read(d), 11) + d.Get() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task DerivedType() => Check(
        """
        interface I
        {
            int Get();
        }

        class C : I
        {
            public int N;
            public virtual int Get() => N++;
        }

        sealed class D : C
        {
            public override int Get() => base.Get() * 2;
        }

        struct S : I
        {
            public int N;
            public int Get() => N++;
        }

        static int Read<T>(T a)
            where T : C, new()
        {
            return typeof(T) == typeof(S) ? 1 : 2;
        }

        public static int Run(int x)
        {
            D item = new D
            {
                N = x
            };
            return Read<D>(item) * 11 + item.Get();
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull, TypeHandle } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          N = 0;
          Get() {
            const n = EnsureNotNull(this).N;
            EnsureNotNull(this).N = n + 1 | 0;
            return n;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        class D extends C {
          constructor() {
            super();
            RegisterType(this, ["Probe/D", "Probe/C", "Probe/I", "System.Object"], D.prototype, null);
          }
          Get() {
            return Math.imul(C.prototype.Get.call(this), 2);
          }
          static $new() {
            const $o = new D;
            $o.$ctor();
            return $o;
          }
          $ctor() {
            C.prototype.$ctor.call(this);
          }
        }

        function Read(a) {
          return TypeHandle("Probe/D") !== TypeHandle("Probe/S") ? 2 : 1;
        }
        export function Run(x) {
          x = x | 0;
          const d = D.$new();
          d.N = x | 0;
          return Math.imul(Read(d), 11) + d.Get() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task DerivedDelegate() => Check(
        """
        interface I
        {
            int Get();
        }

        class C : I
        {
            public int N;
            public virtual int Get() => N++;
        }

        sealed class D : C
        {
            public override int Get() => base.Get() * 2;
        }

        struct S : I
        {
            public int N;
            public int Get() => N++;
        }

        static int Read<T>(T a)
            where T : C, new()
        {
            Func<int> f = a.Get;
            return f() * 10 + f();
        }

        public static int Run(int x)
        {
            D item = new D
            {
                N = x
            };
            return Read<D>(item) * 11 + item.Get();
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          N = 0;
          Get() {
            const n = EnsureNotNull(this).N;
            EnsureNotNull(this).N = n + 1 | 0;
            return n;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        class D extends C {
          constructor() {
            super();
            RegisterType(this, ["Probe/D", "Probe/C", "Probe/I", "System.Object"], D.prototype, null);
          }
          Get() {
            return Math.imul(C.prototype.Get.call(this), 2);
          }
          static $new() {
            const $o = new D;
            $o.$ctor();
            return $o;
          }
          $ctor() {
            C.prototype.$ctor.call(this);
          }
        }

        function Read(a) {
          const callback = CreateDelegate(EnsureNotNull(a), ($t, ...$a) => EnsureNotNull($t).Get(...$a), "[Example]Probe/C::Get|32/0/0/int32|", "System.Func<System.Int32>", 1, 0);
          return Math.imul(callback(), 10) + callback() | 0;
        }
        export function Run(x) {
          x = x | 0;
          const d = D.$new();
          d.N = x | 0;
          return Math.imul(Read(d), 11) + d.Get() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task DerivedLambda() => Check(
        """
        interface I
        {
            int Get();
        }

        class C : I
        {
            public int N;
            public virtual int Get() => N++;
        }

        sealed class D : C
        {
            public override int Get() => base.Get() * 2;
        }

        struct S : I
        {
            public int N;
            public int Get() => N++;
        }

        static int Read<T>(T a)
            where T : C, new()
        {
            Func<int> f = () => a.Get();
            return f() * 10 + f();
        }

        public static int Run(int x)
        {
            D item = new D
            {
                N = x
            };
            return Read<D>(item) * 11 + item.Get();
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure4_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass4_0<Probe/D>", "System.Object"], Probe$Closure4_0.prototype, null);
          }
          a = null;
          static $new() {
            const $o = new Probe$Closure4_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Read$0() {
            return EnsureNotNull(EnsureNotNull(this).a).Get();
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          N = 0;
          Get() {
            const n = EnsureNotNull(this).N;
            EnsureNotNull(this).N = n + 1 | 0;
            return n;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        class D extends C {
          constructor() {
            super();
            RegisterType(this, ["Probe/D", "Probe/C", "Probe/I", "System.Object"], D.prototype, null);
          }
          Get() {
            return Math.imul(C.prototype.Get.call(this), 2);
          }
          static $new() {
            const $o = new D;
            $o.$ctor();
            return $o;
          }
          $ctor() {
            C.prototype.$ctor.call(this);
          }
        }

        function Read(a) {
          const value = Probe$Closure4_0.$new();
          value.a = a;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure4_0.prototype.$lambda$Read$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass4_0`1::<Read>b__0|32/0/0/int32|<[Example]Probe/D>", "System.Func<System.Int32>", 1, 0);
          return Math.imul(callback(), 10) + callback() | 0;
        }
        export function Run(x) {
          x = x | 0;
          const d = D.$new();
          d.N = x | 0;
          return Math.imul(Read(d), 11) + d.Get() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task DerivedArray() => Check(
        """
        interface I
        {
            int Get();
        }

        class C : I
        {
            public int N;
            public virtual int Get() => N++;
        }

        sealed class D : C
        {
            public override int Get() => base.Get() * 2;
        }

        struct S : I
        {
            public int N;
            public int Get() => N++;
        }

        static int Read<T>(T a)
            where T : C, new()
        {
            T[] data = [a];
            return data[0].Get() + data[0].Get();
        }

        public static int Run(int x)
        {
            D item = new D
            {
                N = x
            };
            return Read<D>(item) * 11 + item.Get();
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          N = 0;
          Get() {
            const n = EnsureNotNull(this).N;
            EnsureNotNull(this).N = n + 1 | 0;
            return n;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        class D extends C {
          constructor() {
            super();
            RegisterType(this, ["Probe/D", "Probe/C", "Probe/I", "System.Object"], D.prototype, null);
          }
          Get() {
            return Math.imul(C.prototype.Get.call(this), 2);
          }
          static $new() {
            const $o = new D;
            $o.$ctor();
            return $o;
          }
          $ctor() {
            C.prototype.$ctor.call(this);
          }
        }

        function Read(a) {
          const array = CreateArray(null, 1, "Probe/D", null);
          SetArrayElement(array, 0, a, false);
          return EnsureNotNull(GetArrayElement(array, 0, false)).Get() + EnsureNotNull(GetArrayElement(array, 0, false)).Get() | 0;
        }
        export function Run(x) {
          x = x | 0;
          const d = D.$new();
          d.N = x | 0;
          return Math.imul(Read(d), 11) + d.Get() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task DerivedLocal() => Check(
        """
        interface I
        {
            int Get();
        }

        class C : I
        {
            public int N;
            public virtual int Get() => N++;
        }

        sealed class D : C
        {
            public override int Get() => base.Get() * 2;
        }

        struct S : I
        {
            public int N;
            public int Get() => N++;
        }

        static int Read<T>(T a)
            where T : C, new()
        {
            int Read() => a.Get();
            return Read() * 10 + Read();
        }

        public static int Run(int x)
        {
            D item = new D
            {
                N = x
            };
            return Read<D>(item) * 11 + item.Get();
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure4_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass4_0<Probe/D>", "System.ValueType", "System.Object"], Probe$Closure4_0.prototype, Probe$Closure4_0.$copy);
          }
          a = null;
          static $copy($source, $c) {
            $c ??= new Probe$Closure4_0;
            $c.a = $source.a;
            return $c;
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          N = 0;
          Get() {
            const n = EnsureNotNull(this).N;
            EnsureNotNull(this).N = n + 1 | 0;
            return n;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        class D extends C {
          constructor() {
            super();
            RegisterType(this, ["Probe/D", "Probe/C", "Probe/I", "System.Object"], D.prototype, null);
          }
          Get() {
            return Math.imul(C.prototype.Get.call(this), 2);
          }
          static $new() {
            const $o = new D;
            $o.$ctor();
            return $o;
          }
          $ctor() {
            C.prototype.$ctor.call(this);
          }
        }

        function $local$Read$Read$4_0(arg0) {
          return EnsureNotNull(arg0.get().a).Get();
        }
        function Read(a) {
          let value = new Probe$Closure4_0;
          value.a = a;
          return Math.imul($local$Read$Read$4_0(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })), 10) + $local$Read$Read$4_0(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) | 0;
        }
        export function Run(x) {
          x = x | 0;
          const d = D.$new();
          d.N = x | 0;
          return Math.imul(Read(d), 11) + d.Get() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task DerivedLock() => Check(
        """
        interface I
        {
            int Get();
        }

        class C : I
        {
            public int N;
            public virtual int Get() => N++;
        }

        sealed class D : C
        {
            public override int Get() => base.Get() * 2;
        }

        struct S : I
        {
            public int N;
            public int Get() => N++;
        }

        static int Read<T>(T a)
            where T : C, new()
        {
            lock ((object)a)
            {
                return a.Get();
            }
        }

        public static int Run(int x)
        {
            D item = new D
            {
                N = x
            };
            return Read<D>(item) * 11 + item.Get();
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { MonitorAcquire, MonitorExit } from "./bcl/MonitorModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          N = 0;
          Get() {
            const n = EnsureNotNull(this).N;
            EnsureNotNull(this).N = n + 1 | 0;
            return n;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        class D extends C {
          constructor() {
            super();
            RegisterType(this, ["Probe/D", "Probe/C", "Probe/I", "System.Object"], D.prototype, null);
          }
          Get() {
            return Math.imul(C.prototype.Get.call(this), 2);
          }
          static $new() {
            const $o = new D;
            $o.$ctor();
            return $o;
          }
          $ctor() {
            C.prototype.$ctor.call(this);
          }
        }

        function Read(a) {
          const value = a;
          MonitorAcquire(value);
          try {
            return EnsureNotNull(a).Get();
          } finally {
            MonitorExit(value);
          }
        }
        export function Run(x) {
          x = x | 0;
          const d = D.$new();
          d.N = x | 0;
          return Math.imul(Read(d), 11) + d.Get() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task DerivedDefault() => Check(
        """
        interface I
        {
            int Get();
        }

        class C : I
        {
            public int N;
            public virtual int Get() => N++;
        }

        sealed class D : C
        {
            public override int Get() => base.Get() * 2;
        }

        struct S : I
        {
            public int N;
            public int Get() => N++;
        }

        static int Read<T>(T a)
            where T : C, new()
        {
            T b = default(T);
            return b is null ? a.Get() : b.Get();
        }

        public static int Run(int x)
        {
            D item = new D
            {
                N = x
            };
            return Read<D>(item) * 11 + item.Get();
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          N = 0;
          Get() {
            const n = EnsureNotNull(this).N;
            EnsureNotNull(this).N = n + 1 | 0;
            return n;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        class D extends C {
          constructor() {
            super();
            RegisterType(this, ["Probe/D", "Probe/C", "Probe/I", "System.Object"], D.prototype, null);
          }
          Get() {
            return Math.imul(C.prototype.Get.call(this), 2);
          }
          static $new() {
            const $o = new D;
            $o.$ctor();
            return $o;
          }
          $ctor() {
            C.prototype.$ctor.call(this);
          }
        }

        function Read(a) {
          const value = null;
          return value?.Get() ?? EnsureNotNull(a).Get();
        }
        export function Run(x) {
          x = x | 0;
          const d = D.$new();
          d.N = x | 0;
          return Math.imul(Read(d), 11) + d.Get() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task DerivedTuple() => Check(
        """
        interface I
        {
            int Get();
        }

        class C : I
        {
            public int N;
            public virtual int Get() => N++;
        }

        sealed class D : C
        {
            public override int Get() => base.Get() * 2;
        }

        struct S : I
        {
            public int N;
            public int Get() => N++;
        }

        static int Read<T>(T a)
            where T : C, new()
        {
            var pair = (a, a);
            return pair.Item1.Get() + pair.Item2.Get();
        }

        public static int Run(int x)
        {
            D item = new D
            {
                N = x
            };
            return Read<D>(item) * 11 + item.Get();
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          N = 0;
          Get() {
            const n = EnsureNotNull(this).N;
            EnsureNotNull(this).N = n + 1 | 0;
            return n;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        class D extends C {
          constructor() {
            super();
            RegisterType(this, ["Probe/D", "Probe/C", "Probe/I", "System.Object"], D.prototype, null);
          }
          Get() {
            return Math.imul(C.prototype.Get.call(this), 2);
          }
          static $new() {
            const $o = new D;
            $o.$ctor();
            return $o;
          }
          $ctor() {
            C.prototype.$ctor.call(this);
          }
        }

        function Read(a) {
          const value = TupleCreate("System.ValueTuple<Probe/D, Probe/D>", 0, [a, a]);
          return EnsureNotNull(TupleGet(value, 1)).Get() + EnsureNotNull(TupleGet(value, 2)).Get() | 0;
        }
        export function Run(x) {
          x = x | 0;
          const d = D.$new();
          d.N = x | 0;
          return Math.imul(Read(d), 11) + d.Get() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task UnmanagedCall() => Check(
        """
        interface I
        {
            int Get();
        }

        class C : I
        {
            public int N;
            public virtual int Get() => N++;
        }

        sealed class D : C
        {
            public override int Get() => base.Get() * 2;
        }

        struct S : I
        {
            public int N;
            public int Get() => N++;
        }

        static int Read<T>(T a)
            where T : unmanaged, I
        {
            return a.Get() + a.Get();
        }

        public static int Run(int x)
        {
            S item = new S
            {
                N = x
            };
            return Read<S>(item) * 11 + item.Get();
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
          Get() {
            const reference = CreateReference(() => this, $v => {
              Clone($v, this);
            });
            const n = reference.get().N;
            reference.get().N = n + 1 | 0;
            return n;
          }
        }

        function Read(a) {
          return a.Get() + a.Get() | 0;
        }
        export function Run(x) {
          x = x | 0;
          let s2 = new S;
          s2.N = x | 0;
          let s = Clone(s2);
          return Math.imul(Read(Clone(s)), 11) + s.Get() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task UnmanagedBox() => Check(
        """
        interface I
        {
            int Get();
        }

        class C : I
        {
            public int N;
            public virtual int Get() => N++;
        }

        sealed class D : C
        {
            public override int Get() => base.Get() * 2;
        }

        struct S : I
        {
            public int N;
            public int Get() => N++;
        }

        static int Read<T>(T a)
            where T : unmanaged, I
        {
            object o = a;
            return ((I)o).Get() * 10 + a.Get();
        }

        public static int Run(int x)
        {
            S item = new S
            {
                N = x
            };
            return Read<S>(item) * 11 + item.Get();
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Box, CastClass, Clone, CreateReference } from "./bcl/RuntimeModule.js";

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
          Get() {
            const reference = CreateReference(() => this, $v => {
              Clone($v, this);
            });
            const n = reference.get().N;
            reference.get().N = n + 1 | 0;
            return n;
          }
          $i$Example_Probe_2FI$Get() {
            return this.Get();
          }
        }

        function Read(a) {
          return Math.imul(CastClass(Box("Probe/S", a, true), "Probe/I").$i$Example_Probe_2FI$Get(), 10) + a.Get() | 0;
        }
        export function Run(x) {
          x = x | 0;
          let s2 = new S;
          s2.N = x | 0;
          let s = Clone(s2);
          return Math.imul(Read(Clone(s)), 11) + s.Get() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task UnmanagedAs() => Check(
        """
        interface I
        {
            int Get();
        }

        class C : I
        {
            public int N;
            public virtual int Get() => N++;
        }

        sealed class D : C
        {
            public override int Get() => base.Get() * 2;
        }

        struct S : I
        {
            public int N;
            public int Get() => N++;
        }

        static int Read<T>(T a)
            where T : unmanaged, I
        {
            object o = a;
            return (o as C)?.Get() ?? 7;
        }

        public static int Run(int x)
        {
            S item = new S
            {
                N = x
            };
            return Read<S>(item) * 11 + item.Get();
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Box, Clone, CreateReference, IsInstance } from "./bcl/RuntimeModule.js";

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
          Get() {
            const reference = CreateReference(() => this, $v => {
              Clone($v, this);
            });
            const n = reference.get().N;
            reference.get().N = n + 1 | 0;
            return n;
          }
        }

        function Read(a) {
          return IsInstance(Box("Probe/S", a, true), "Probe/C")?.Get() ?? 7;
        }
        export function Run(x) {
          x = x | 0;
          let s2 = new S;
          s2.N = x | 0;
          let s = Clone(s2);
          return Math.imul(Read(Clone(s)), 11) + s.Get() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task UnmanagedTest() => Check(
        """
        interface I
        {
            int Get();
        }

        class C : I
        {
            public int N;
            public virtual int Get() => N++;
        }

        sealed class D : C
        {
            public override int Get() => base.Get() * 2;
        }

        struct S : I
        {
            public int N;
            public int Get() => N++;
        }

        static int Read<T>(T a)
            where T : unmanaged, I
        {
            return a is C ? 1 : 2;
        }

        public static int Run(int x)
        {
            S item = new S
            {
                N = x
            };
            return Read<S>(item) * 11 + item.Get();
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
          Get() {
            const reference = CreateReference(() => this, $v => {
              Clone($v, this);
            });
            const n = reference.get().N;
            reference.get().N = n + 1 | 0;
            return n;
          }
        }

        function Read(a) {
          return 2;
        }
        export function Run(x) {
          x = x | 0;
          let s2 = new S;
          s2.N = x | 0;
          let s = Clone(s2);
          return Math.imul(Read(Clone(s)), 11) + s.Get() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task UnmanagedType() => Check(
        """
        interface I
        {
            int Get();
        }

        class C : I
        {
            public int N;
            public virtual int Get() => N++;
        }

        sealed class D : C
        {
            public override int Get() => base.Get() * 2;
        }

        struct S : I
        {
            public int N;
            public int Get() => N++;
        }

        static int Read<T>(T a)
            where T : unmanaged, I
        {
            return typeof(T) == typeof(S) ? 1 : 2;
        }

        public static int Run(int x)
        {
            S item = new S
            {
                N = x
            };
            return Read<S>(item) * 11 + item.Get();
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, TypeHandle } from "./bcl/RuntimeModule.js";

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
          Get() {
            const reference = CreateReference(() => this, $v => {
              Clone($v, this);
            });
            const n = reference.get().N;
            reference.get().N = n + 1 | 0;
            return n;
          }
        }

        function Read(a) {
          return TypeHandle("Probe/S") !== TypeHandle("Probe/S") ? 2 : 1;
        }
        export function Run(x) {
          x = x | 0;
          let s2 = new S;
          s2.N = x | 0;
          let s = Clone(s2);
          return Math.imul(Read(Clone(s)), 11) + s.Get() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task UnmanagedDelegate() => Check(
        """
        interface I
        {
            int Get();
        }

        class C : I
        {
            public int N;
            public virtual int Get() => N++;
        }

        sealed class D : C
        {
            public override int Get() => base.Get() * 2;
        }

        struct S : I
        {
            public int N;
            public int Get() => N++;
        }

        static int Read<T>(T a)
            where T : unmanaged, I
        {
            Func<int> f = a.Get;
            return f() * 10 + f();
        }

        public static int Run(int x)
        {
            S item = new S
            {
                N = x
            };
            return Read<S>(item) * 11 + item.Get();
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Box, Clone, CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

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
          Get() {
            const reference = CreateReference(() => this, $v => {
              Clone($v, this);
            });
            const n = reference.get().N;
            reference.get().N = n + 1 | 0;
            return n;
          }
          $i$Example_Probe_2FI$Get() {
            return this.Get();
          }
        }

        function Read(a) {
          const callback = CreateDelegate(Box("Probe/S", a, true), ($t, ...$a) => EnsureNotNull($t).$i$Example_Probe_2FI$Get(...$a), "[Example]Probe/I::Get|32/0/0/int32|", "System.Func<System.Int32>", 1, 0);
          return Math.imul(callback(), 10) + callback() | 0;
        }
        export function Run(x) {
          x = x | 0;
          let s2 = new S;
          s2.N = x | 0;
          let s = Clone(s2);
          return Math.imul(Read(Clone(s)), 11) + s.Get() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task UnmanagedLambda() => Check(
        """
        interface I
        {
            int Get();
        }

        class C : I
        {
            public int N;
            public virtual int Get() => N++;
        }

        sealed class D : C
        {
            public override int Get() => base.Get() * 2;
        }

        struct S : I
        {
            public int N;
            public int Get() => N++;
        }

        static int Read<T>(T a)
            where T : unmanaged, I
        {
            Func<int> f = () => a.Get();
            return f() * 10 + f();
        }

        public static int Run(int x)
        {
            S item = new S
            {
                N = x
            };
            return Read<S>(item) * 11 + item.Get();
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure4_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass4_0<Probe/S>", "System.Object"], Probe$Closure4_0.prototype, null);
          }
          a = new S;
          static $new() {
            const $o = new Probe$Closure4_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Read$0() {
            return EnsureNotNull(this).a.Get();
          }
        }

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
          Get() {
            const reference = CreateReference(() => this, $v => {
              Clone($v, this);
            });
            const n = reference.get().N;
            reference.get().N = n + 1 | 0;
            return n;
          }
        }

        function Read(a) {
          const value2 = Probe$Closure4_0.$new();
          const value = Clone(a);
          value2.a = Clone(value, value2.a);
          const callback = CreateDelegate(value2, ($t, ...$a) => Probe$Closure4_0.prototype.$lambda$Read$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass4_0`1::<Read>b__0|32/0/0/int32|<[Example]Probe/S>", "System.Func<System.Int32>", 1, 0);
          return Math.imul(callback(), 10) + callback() | 0;
        }
        export function Run(x) {
          x = x | 0;
          let s2 = new S;
          s2.N = x | 0;
          let s = Clone(s2);
          return Math.imul(Read(Clone(s)), 11) + s.Get() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task UnmanagedArray() => Check(
        """
        interface I
        {
            int Get();
        }

        class C : I
        {
            public int N;
            public virtual int Get() => N++;
        }

        sealed class D : C
        {
            public override int Get() => base.Get() * 2;
        }

        struct S : I
        {
            public int N;
            public int Get() => N++;
        }

        static int Read<T>(T a)
            where T : unmanaged, I
        {
            T[] data = [a];
            return data[0].Get() + data[0].Get();
        }

        public static int Run(int x)
        {
            S item = new S
            {
                N = x
            };
            return Read<S>(item) * 11 + item.Get();
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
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
          Get() {
            const reference = CreateReference(() => this, $v => {
              Clone($v, this);
            });
            const n = reference.get().N;
            reference.get().N = n + 1 | 0;
            return n;
          }
        }

        function Read(a) {
          const array = CreateArray(null, 1, "Probe/S", () => new S);
          SetArrayElement(array, 0, a, true);
          return GetArrayElement(array, 0, false).Get() + GetArrayElement(array, 0, false).Get() | 0;
        }
        export function Run(x) {
          x = x | 0;
          let s2 = new S;
          s2.N = x | 0;
          let s = Clone(s2);
          return Math.imul(Read(Clone(s)), 11) + s.Get() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task UnmanagedLocal() => Check(
        """
        interface I
        {
            int Get();
        }

        class C : I
        {
            public int N;
            public virtual int Get() => N++;
        }

        sealed class D : C
        {
            public override int Get() => base.Get() * 2;
        }

        struct S : I
        {
            public int N;
            public int Get() => N++;
        }

        static int Read<T>(T a)
            where T : unmanaged, I
        {
            int Read() => a.Get();
            return Read() * 10 + Read();
        }

        public static int Run(int x)
        {
            S item = new S
            {
                N = x
            };
            return Read<S>(item) * 11 + item.Get();
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class Probe$Closure4_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass4_0<Probe/S>", "System.ValueType", "System.Object"], Probe$Closure4_0.prototype, Probe$Closure4_0.$copy);
          }
          a = new S;
          static $copy($source, $c) {
            $c ??= new Probe$Closure4_0;
            $c.a = Clone($source.a, $c.a);
            return $c;
          }
        }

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
          Get() {
            const reference = CreateReference(() => this, $v => {
              Clone($v, this);
            });
            const n = reference.get().N;
            reference.get().N = n + 1 | 0;
            return n;
          }
        }

        function $local$Read$Read$4_0(arg0) {
          return arg0.get().a.Get();
        }
        function Read(a) {
          let value = new Probe$Closure4_0;
          value.a = Clone(a, value.a);
          return Math.imul($local$Read$Read$4_0(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })), 10) + $local$Read$Read$4_0(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) | 0;
        }
        export function Run(x) {
          x = x | 0;
          let s2 = new S;
          s2.N = x | 0;
          let s = Clone(s2);
          return Math.imul(Read(Clone(s)), 11) + s.Get() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task UnmanagedLock() => Check(
        """
        interface I
        {
            int Get();
        }

        class C : I
        {
            public int N;
            public virtual int Get() => N++;
        }

        sealed class D : C
        {
            public override int Get() => base.Get() * 2;
        }

        struct S : I
        {
            public int N;
            public int Get() => N++;
        }

        static int Read<T>(T a)
            where T : unmanaged, I
        {
            lock ((object)a)
            {
                return a.Get();
            }
        }

        public static int Run(int x)
        {
            S item = new S
            {
                N = x
            };
            return Read<S>(item) * 11 + item.Get();
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { MonitorAcquire, MonitorExit } from "./bcl/MonitorModule.js";
        import { Box, Clone, CreateReference } from "./bcl/RuntimeModule.js";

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
          Get() {
            const reference = CreateReference(() => this, $v => {
              Clone($v, this);
            });
            const n = reference.get().N;
            reference.get().N = n + 1 | 0;
            return n;
          }
        }

        function Read(a) {
          const value = Box("Probe/S", a, true);
          MonitorAcquire(value);
          try {
            return a.Get();
          } finally {
            MonitorExit(value);
          }
        }
        export function Run(x) {
          x = x | 0;
          let s2 = new S;
          s2.N = x | 0;
          let s = Clone(s2);
          return Math.imul(Read(Clone(s)), 11) + s.Get() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task UnmanagedTuple() => Check(
        """
        interface I
        {
            int Get();
        }

        class C : I
        {
            public int N;
            public virtual int Get() => N++;
        }

        sealed class D : C
        {
            public override int Get() => base.Get() * 2;
        }

        struct S : I
        {
            public int N;
            public int Get() => N++;
        }

        static int Read<T>(T a)
            where T : unmanaged, I
        {
            var pair = (a, a);
            return pair.Item1.Get() + pair.Item2.Get();
        }

        public static int Run(int x)
        {
            S item = new S
            {
                N = x
            };
            return Read<S>(item) * 11 + item.Get();
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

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
          Get() {
            const reference = CreateReference(() => this, $v => {
              Clone($v, this);
            });
            const n = reference.get().N;
            reference.get().N = n + 1 | 0;
            return n;
          }
        }

        function Read(a) {
          let value = TupleCreate("System.ValueTuple<Probe/S, Probe/S>", 3, [Clone(a), Clone(a)]);
          return TupleGet(value, 1).Get() + TupleGet(value, 2).Get() | 0;
        }
        export function Run(x) {
          x = x | 0;
          let s2 = new S;
          s2.N = x | 0;
          let s = Clone(s2);
          return Math.imul(Read(Clone(s)), 11) + s.Get() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);
}
