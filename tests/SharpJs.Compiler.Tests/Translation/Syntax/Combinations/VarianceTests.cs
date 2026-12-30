using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax;

public sealed class VarianceTests : SyntaxTest
{
    [Fact]
    public Task CovariantDelegate() => Check(
        """
        class A
        {
            public int N;
            public virtual int Read() => N;
        }

        sealed class C : A
        {
            public override int Read() => base.Read() + 1;
        }

        interface Source<out T>
        {
            T Get();
        }

        interface Sink<in T>
        {
            void Put(T value);
        }

        sealed class Box(C v) : Source<C>
        {
            public C Get() => v;
        }

        sealed class Target : Sink<A>
        {
            public int N;
            public void Put(A v) => N = v.Read();
        }

        public static int Run(int x)
        {
            Func<C> f = () => new C
            {
                N = x
            };
            Func<A> g = f;
            return g().Read();
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure6_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass6_0", "System.Object"], Probe$Closure6_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure6_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0() {
            const c = C.$new();
            const x = EnsureNotNull(this).x;
            c.N = x | 0;
            return c;
          }
        }

        class A {
          constructor() {
            RegisterType(this, ["Probe/A", "System.Object"], A.prototype, null);
          }
          N = 0;
          Read() {
            return EnsureNotNull(this).N;
          }
          static $new() {
            const $o = new A;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        class C extends A {
          constructor() {
            super();
            RegisterType(this, ["Probe/C", "Probe/A", "System.Object"], C.prototype, null);
          }
          Read() {
            return A.prototype.Read.call(this) + 1 | 0;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() {
            A.prototype.$ctor.call(this);
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure6_0.$new();
          value.x = x | 0;
          return EnsureNotNull(CreateDelegate(value, ($t, ...$a) => Probe$Closure6_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass6_0::<Run>b__0|32/0/0/[Example]Probe/C|", "System.Func<Probe/C>", 1, 0)()).Read();
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ContravariantDelegate() => Check(
        """
        class A
        {
            public int N;
            public virtual int Read() => N;
        }

        sealed class C : A
        {
            public override int Read() => base.Read() + 1;
        }

        interface Source<out T>
        {
            T Get();
        }

        interface Sink<in T>
        {
            void Put(T value);
        }

        sealed class Box(C v) : Source<C>
        {
            public C Get() => v;
        }

        sealed class Target : Sink<A>
        {
            public int N;
            public void Put(A v) => N = v.Read();
        }

        public static int Run(int x)
        {
            int y = 0;
            Action<A> f = a => y = a.Read();
            Action<C> g = f;
            g(new C { N = x });
            return y;
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure6_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass6_0", "System.Object"], Probe$Closure6_0.prototype, null);
          }
          y = 0;
          static $new() {
            const $o = new Probe$Closure6_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0(a) {
            const value = EnsureNotNull(a).Read();
            EnsureNotNull(this).y = value | 0;
          }
        }

        class A {
          constructor() {
            RegisterType(this, ["Probe/A", "System.Object"], A.prototype, null);
          }
          N = 0;
          Read() {
            return EnsureNotNull(this).N;
          }
          static $new() {
            const $o = new A;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        class C extends A {
          constructor() {
            super();
            RegisterType(this, ["Probe/C", "Probe/A", "System.Object"], C.prototype, null);
          }
          Read() {
            return A.prototype.Read.call(this) + 1 | 0;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() {
            A.prototype.$ctor.call(this);
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure6_0.$new();
          value.y = 0;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure6_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass6_0::<Run>b__0|32/0/1/void<[Example]Probe/A>|", "System.Action<Probe/A>", 2, 1);
          const c = C.$new();
          c.N = x | 0;
          callback(c);
          return value.y;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CovariantArray() => Check(
        """
        class A
        {
            public int N;
            public virtual int Read() => N;
        }

        sealed class C : A
        {
            public override int Read() => base.Read() + 1;
        }

        interface Source<out T>
        {
            T Get();
        }

        interface Sink<in T>
        {
            void Put(T value);
        }

        sealed class Box(C v) : Source<C>
        {
            public C Get() => v;
        }

        sealed class Target : Sink<A>
        {
            public int N;
            public void Put(A v) => N = v.Read();
        }

        public static int Run(int x)
        {
            C[] values = [new C
            {
                N = x
            }

            ];
            A[] a = values;
            return a[0].Read();
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class A {
          constructor() {
            RegisterType(this, ["Probe/A", "System.Object"], A.prototype, null);
          }
          N = 0;
          Read() {
            return EnsureNotNull(this).N;
          }
          static $new() {
            const $o = new A;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        class C extends A {
          constructor() {
            super();
            RegisterType(this, ["Probe/C", "Probe/A", "System.Object"], C.prototype, null);
          }
          Read() {
            return A.prototype.Read.call(this) + 1 | 0;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() {
            A.prototype.$ctor.call(this);
          }
        }

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(null, 1, "Probe/C", null);
          const c = C.$new();
          c.N = x | 0;
          SetArrayElement(array, 0, c, false);
          return EnsureNotNull(GetArrayElement(array, 0, false)).Read();
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task Enumerable() => Check(
        """
        class A
        {
            public int N;
            public virtual int Read() => N;
        }

        sealed class C : A
        {
            public override int Read() => base.Read() + 1;
        }

        interface Source<out T>
        {
            T Get();
        }

        interface Sink<in T>
        {
            void Put(T value);
        }

        sealed class Box(C v) : Source<C>
        {
            public C Get() => v;
        }

        sealed class Target : Sink<A>
        {
            public int N;
            public void Put(A v) => N = v.Read();
        }

        public static int Run(int x)
        {
            IEnumerable<C> values = new[]
            {
                new C
                {
                    N = x
                }
            };
            IEnumerable<A> a = values;
            foreach (var v in a)
                return v.Read();
            return 7;
        }
        """,
        """
        import { CreateArray, SetArrayElement } from "./bcl/ArrayModule.js";
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class A {
          constructor() {
            RegisterType(this, ["Probe/A", "System.Object"], A.prototype, null);
          }
          N = 0;
          Read() {
            return EnsureNotNull(this).N;
          }
          static $new() {
            const $o = new A;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        class C extends A {
          constructor() {
            super();
            RegisterType(this, ["Probe/C", "Probe/A", "System.Object"], C.prototype, null);
          }
          Read() {
            return A.prototype.Read.call(this) + 1 | 0;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() {
            A.prototype.$ctor.call(this);
          }
        }

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(null, 1, "Probe/C", null);
          const c = C.$new();
          c.N = x | 0;
          SetArrayElement(array, 0, c, false);
          const value = GetCollectionEnumerator(array);
          try {
            if (MoveNextCollectionEnumerator(value)) {
              return EnsureNotNull(GetCollectionEnumeratorCurrent(value)).Read();
            }
          } finally {
            if ((value ?? null) !== null) {
              DisposeCollectionEnumerator(value);
            }
          }
          return 7;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ReadOnlyList() => Check(
        """
        class A
        {
            public int N;
            public virtual int Read() => N;
        }

        sealed class C : A
        {
            public override int Read() => base.Read() + 1;
        }

        interface Source<out T>
        {
            T Get();
        }

        interface Sink<in T>
        {
            void Put(T value);
        }

        sealed class Box(C v) : Source<C>
        {
            public C Get() => v;
        }

        sealed class Target : Sink<A>
        {
            public int N;
            public void Put(A v) => N = v.Read();
        }

        public static int Run(int x)
        {
            IReadOnlyList<C> values = new[]
            {
                new C
                {
                    N = x
                }
            };
            IReadOnlyList<A> a = values;
            return a[0].Read();
        }
        """,
        """
        import { CreateArray, SetArrayElement } from "./bcl/ArrayModule.js";
        import { GetItem } from "./bcl/IReadOnlyCollectionT1Module.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class A {
          constructor() {
            RegisterType(this, ["Probe/A", "System.Object"], A.prototype, null);
          }
          N = 0;
          Read() {
            return EnsureNotNull(this).N;
          }
          static $new() {
            const $o = new A;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        class C extends A {
          constructor() {
            super();
            RegisterType(this, ["Probe/C", "Probe/A", "System.Object"], C.prototype, null);
          }
          Read() {
            return A.prototype.Read.call(this) + 1 | 0;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() {
            A.prototype.$ctor.call(this);
          }
        }

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(null, 1, "Probe/C", null);
          const c = C.$new();
          c.N = x | 0;
          SetArrayElement(array, 0, c, false);
          return EnsureNotNull(GetItem(array, 0)).Read();
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CustomOut() => Check(
        """
        class A
        {
            public int N;
            public virtual int Read() => N;
        }

        sealed class C : A
        {
            public override int Read() => base.Read() + 1;
        }

        interface Source<out T>
        {
            T Get();
        }

        interface Sink<in T>
        {
            void Put(T value);
        }

        sealed class Box(C v) : Source<C>
        {
            public C Get() => v;
        }

        sealed class Target : Sink<A>
        {
            public int N;
            public void Put(A v) => N = v.Read();
        }

        public static int Run(int x)
        {
            Source<C> f = new Box(new C { N = x });
            Source<A> g = f;
            return g.Get().Read();
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class A {
          constructor() {
            RegisterType(this, ["Probe/A", "System.Object"], A.prototype, null);
          }
          N = 0;
          Read() {
            return EnsureNotNull(this).N;
          }
          static $new() {
            const $o = new A;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "Probe/Source<Probe/C>", "System.Object"], Box.prototype, null);
          }
          _3Cv_3EP = null;
          static $new(v) {
            const $o = new Box;
            $o.$ctor(v);
            return $o;
          }
          $ctor(v) {
            this._3Cv_3EP = v;
          }
          Get() {
            return this._3Cv_3EP;
          }
          $i$Example_Probe_2FSource_601___5BExample_5DProbe_2FA$Get() {
            return this.Get();
          }
        }

        class C extends A {
          constructor() {
            super();
            RegisterType(this, ["Probe/C", "Probe/A", "System.Object"], C.prototype, null);
          }
          Read() {
            return A.prototype.Read.call(this) + 1 | 0;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() {
            A.prototype.$ctor.call(this);
          }
        }

        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.N = x | 0;
          return EnsureNotNull(Box.$new(c).$i$Example_Probe_2FSource_601___5BExample_5DProbe_2FA$Get()).Read();
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CustomIn() => Check(
        """
        class A
        {
            public int N;
            public virtual int Read() => N;
        }

        sealed class C : A
        {
            public override int Read() => base.Read() + 1;
        }

        interface Source<out T>
        {
            T Get();
        }

        interface Sink<in T>
        {
            void Put(T value);
        }

        sealed class Box(C v) : Source<C>
        {
            public C Get() => v;
        }

        sealed class Target : Sink<A>
        {
            public int N;
            public void Put(A v) => N = v.Read();
        }

        public static int Run(int x)
        {
            var target = new Target();
            Sink<A> f = target;
            Sink<C> g = f;
            g.Put(new C { N = x });
            return target.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class A {
          constructor() {
            RegisterType(this, ["Probe/A", "System.Object"], A.prototype, null);
          }
          N = 0;
          Read() {
            return EnsureNotNull(this).N;
          }
          static $new() {
            const $o = new A;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        class C extends A {
          constructor() {
            super();
            RegisterType(this, ["Probe/C", "Probe/A", "System.Object"], C.prototype, null);
          }
          Read() {
            return A.prototype.Read.call(this) + 1 | 0;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() {
            A.prototype.$ctor.call(this);
          }
        }

        class Target {
          constructor() {
            RegisterType(this, ["Probe/Target", "Probe/Sink<Probe/A>", "System.Object"], Target.prototype, null);
          }
          N = 0;
          Put(v) {
            const value = EnsureNotNull(v).Read();
            this.N = value | 0;
          }
          static $new() {
            const $o = new Target;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $i$Example_Probe_2FSink_601___5BExample_5DProbe_2FC$Put($a0) {
            return this.Put($a0);
          }
        }

        export function Run(x) {
          x = x | 0;
          const target = Target.$new();
          const c = C.$new();
          c.N = x | 0;
          target.$i$Example_Probe_2FSink_601___5BExample_5DProbe_2FC$Put(c);
          return target.N;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);
}
