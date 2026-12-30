using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax;

public sealed class ReceiverStorageTests : SyntaxTest
{
    [Fact]
    public Task ClassDelegate() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        sealed class C : I
        {
            public int N;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            Func<int, int> b = a.Next;
            int r = b(1) * 10 + b(2);
            return r * 10 + a.N;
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
          Next(v) {
            const value2 = this.N + v | 0;
            const value = value2;
            this.N = value2 | 0;
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.N = x | 0;
          const callback = CreateDelegate(c, ($t, ...$a) => EnsureNotNull($t).Next(...$a), "[Example]Probe/C::Next|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          return Math.imul(Math.imul(callback(1), 10) + callback(2) | 0, 10) + c.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ClassClosure() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        sealed class C : I
        {
            public int N;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            Func<int, int> b = v => a.Next(v);
            int r = b(1) * 10 + b(2);
            return r * 10 + a.N;
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure2_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass2_0", "System.Object"], Probe$Closure2_0.prototype, null);
          }
          a = null;
          static $new() {
            const $o = new Probe$Closure2_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0(v) {
            return EnsureNotNull(EnsureNotNull(this).a).Next(v);
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          N = 0;
          Next(v) {
            const value2 = this.N + v | 0;
            const value = value2;
            this.N = value2 | 0;
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure2_0.$new();
          const c = C.$new();
          c.N = x | 0;
          value.a = c;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure2_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass2_0::<Run>b__0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          return Math.imul(Math.imul(callback(1), 10) + callback(2) | 0, 10) + EnsureNotNull(value.a).N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ClassLocal() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        sealed class C : I
        {
            public int N;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int Call() => a.Next(x);
            int r = Call() + Call();
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure2_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass2_0", "System.ValueType", "System.Object"], Probe$Closure2_0.prototype, Probe$Closure2_0.$copy);
          }
          a = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure2_0;
            $c.a = $source.a;
            $c.x = $source.x;
            return $c;
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          N = 0;
          Next(v) {
            const value2 = this.N + v | 0;
            const value = value2;
            this.N = value2 | 0;
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          function Call(arg0) {
            const a = arg0.get().a;
            const x = arg0.get().x;
            return EnsureNotNull(a).Next(x);
          }
          let value = new Probe$Closure2_0;
          value.x = x | 0;
          const c = C.$new();
          const x2 = value.x;
          c.N = x2 | 0;
          value.a = c;
          return Math.imul(Call(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) + Call(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) | 0, 10) + EnsureNotNull(value.a).N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ClassForeach() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        sealed class C : I
        {
            public int N;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = 0;
            foreach (var b in new[]
            {
                a,
                a
            }

            )
                r += b.Next(1);
            return r * 10 + a.N;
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
          Next(v) {
            const value2 = this.N + v | 0;
            const value = value2;
            this.N = value2 | 0;
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.N = x | 0;
          let total = 0;
          const array = CreateArray(null, 2, "Probe/C", null);
          SetArrayElement(array, 0, c, false);
          SetArrayElement(array, 1, c, false);
          for (let i = 0; i < (array.length | 0); i++) {
            total = total + EnsureNotNull(GetArrayElement(array, i, false)).Next(1) | 0;
          }
          return Math.imul(total, 10) + c.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ClassElement() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        sealed class C : I
        {
            public int N;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            C[] items = [a];
            int r = items[0].Next(2) * 10 + items[0].N;
            return r * 10 + a.N;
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
          Next(v) {
            const value2 = this.N + v | 0;
            const value = value2;
            this.N = value2 | 0;
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.N = x | 0;
          const array = CreateArray(null, 1, "Probe/C", null);
          SetArrayElement(array, 0, c, false);
          return Math.imul(Math.imul(EnsureNotNull(GetArrayElement(array, 0, false)).Next(2), 10) + EnsureNotNull(GetArrayElement(array, 0, false)).N | 0, 10) + c.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ClassArrayRef() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        sealed class C : I
        {
            public int N;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            C[] items = [a];
            ref var b = ref items[0];
            int r = b.Next(3) + items[0].N;
            return r * 10 + a.N;
        }
        """,
        """
        import { CreateArray, GetArrayElement, GetArrayElementReference, SetArrayElement } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          N = 0;
          Next(v) {
            const value2 = this.N + v | 0;
            const value = value2;
            this.N = value2 | 0;
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.N = x | 0;
          const array = CreateArray(null, 1, "Probe/C", null);
          SetArrayElement(array, 0, c, false);
          return Math.imul(EnsureNotNull(GetArrayElementReference(array, 0, false, "Probe/C").get()).Next(3) + EnsureNotNull(GetArrayElement(array, 0, false)).N | 0, 10) + c.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ClassList() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        sealed class C : I
        {
            public int N;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            List<C> items = new()
            {
                a
            };
            int r = items[0].Next(2) * 10 + items[0].N;
            return r * 10 + a.N;
        }
        """,
        """
        import { Add, Create, GetItem } from "./bcl/ListT1Module.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          N = 0;
          Next(v) {
            const value2 = this.N + v | 0;
            const value = value2;
            this.N = value2 | 0;
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.N = x | 0;
          const value2 = Create("System.Collections.Generic.List<Probe/C>", null);
          Add(value2, c);
          const value = value2;
          return Math.imul(Math.imul(EnsureNotNull(GetItem(value, 0)).Next(2), 10) + EnsureNotNull(GetItem(value, 0)).N | 0, 10) + c.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ClassTuple() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        sealed class C : I
        {
            public int N;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            var b = (Item: a, Delta: 2);
            int r = b.Item.Next(b.Delta) * 10 + b.Item.N;
            return r * 10 + a.N;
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
          Next(v) {
            const value2 = this.N + v | 0;
            const value = value2;
            this.N = value2 | 0;
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.N = x | 0;
          const value = TupleCreate("System.ValueTuple<Probe/C, System.Int32>", 0, [c, 2]);
          const value3 = TupleGet(value, 1);
          const value2 = TupleGet(value, 2);
          return Math.imul(Math.imul(EnsureNotNull(value3).Next(value2), 10) + EnsureNotNull(TupleGet(value, 1)).N | 0, 10) + c.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ClassIndexer() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        sealed class C : I
        {
            public int N;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = a[x++] += x;
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          N = 0;
          get_Item(i) {
            return this.N + i | 0;
          }
          set_Item(i, value) {
            const value2 = value - i | 0;
            this.N = value2 | 0;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.N = x | 0;
          const value = c;
          const value5 = x;
          x = value5 + 1 | 0;
          const value2 = value5;
          const value4 = value.get_Item(value2) + x | 0;
          const value3 = value4;
          value.set_Item(value2, value4);
          return Math.imul(value3, 10) + c.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ClassProperty() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        sealed class C : I
        {
            public int N;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = a.N++ + ++a.N;
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          N = 0;
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.N = x | 0;
          const value4 = c;
          const n = value4.N;
          value4.N = n + 1 | 0;
          const value = n;
          const value3 = c;
          const value2 = value3.N + 1 | 0;
          value3.N = value2 | 0;
          return Math.imul(value + value2 | 0, 10) + c.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ClassArgumentOrder() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        sealed class C : I
        {
            public int N;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = a.Next(a.N++);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          N = 0;
          Next(v) {
            const value2 = this.N + v | 0;
            const value = value2;
            this.N = value2 | 0;
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.N = x | 0;
          const value = c;
          const n = value.N;
          value.N = n + 1 | 0;
          return Math.imul(c.Next(n), 10) + c.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ClassReceiverReplacement() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        sealed class C : I
        {
            public int N;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = a.Next((a = new C { N = 7 }).N);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          N = 0;
          Next(v) {
            const value2 = this.N + v | 0;
            const value = value2;
            this.N = value2 | 0;
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.N = x | 0;
          const c2 = C.$new();
          c2.N = 7;
          const value2 = c2;
          const value = value2;
          const n = value2.N;
          return Math.imul(c.Next(n), 10) + value.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StructDelegate() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        struct C : I
        {
            public int N;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            Func<int, int> b = a.Next;
            int r = b(1) * 10 + b(2);
            return r * 10 + a.N;
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Box, Clone, UnboxReference } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.N = $source.N;
            return $c;
          }
          Next(v) {
            const value2 = this.N + v | 0;
            const value = value2;
            this.N = value2 | 0;
            return value;
          }
        }

        export function Run(x) {
          x = x | 0;
          let c2 = new C;
          c2.N = x | 0;
          let c = Clone(c2);
          const callback = CreateDelegate(Box("Probe/C", c, true), ($t, $p1) => {
            const $v0 = UnboxReference($t, "Probe/C");
            return $v0.get().Next($p1);
          }, "[Example]Probe/C::Next|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          return Math.imul(Math.imul(callback(1), 10) + callback(2) | 0, 10) + c.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StructClosure() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        struct C : I
        {
            public int N;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            Func<int, int> b = v => a.Next(v);
            int r = b(1) * 10 + b(2);
            return r * 10 + a.N;
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure2_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass2_0", "System.Object"], Probe$Closure2_0.prototype, null);
          }
          a = new C;
          static $new() {
            const $o = new Probe$Closure2_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0(v) {
            return EnsureNotNull(this).a.Next(v);
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.N = $source.N;
            return $c;
          }
          Next(v) {
            const value2 = this.N + v | 0;
            const value = value2;
            this.N = value2 | 0;
            return value;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure2_0.$new();
          let c = new C;
          c.N = x | 0;
          const value2 = Clone(c);
          value.a = Clone(value2, value.a);
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure2_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass2_0::<Run>b__0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          return Math.imul(Math.imul(callback(1), 10) + callback(2) | 0, 10) + value.a.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StructLocal() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        struct C : I
        {
            public int N;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int Call() => a.Next(x);
            int r = Call() + Call();
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class Probe$Closure2_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass2_0", "System.ValueType", "System.Object"], Probe$Closure2_0.prototype, Probe$Closure2_0.$copy);
          }
          a = new C;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure2_0;
            $c.a = Clone($source.a, $c.a);
            $c.x = $source.x;
            return $c;
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.N = $source.N;
            return $c;
          }
          Next(v) {
            const value2 = this.N + v | 0;
            const value = value2;
            this.N = value2 | 0;
            return value;
          }
        }

        export function Run(x) {
          x = x | 0;
          function Call(arg0) {
            return arg0.get().a.Next(arg0.get().x);
          }
          let value = new Probe$Closure2_0;
          value.x = x | 0;
          let c = new C;
          c.N = value.x | 0;
          value.a = Clone(c, value.a);
          return Math.imul(Call(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) + Call(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) | 0, 10) + value.a.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StructForeach() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        struct C : I
        {
            public int N;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = 0;
            foreach (var b in new[]
            {
                a,
                a
            }

            )
                r += b.Next(1);
            return r * 10 + a.N;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.N = $source.N;
            return $c;
          }
          Next(v) {
            const value2 = this.N + v | 0;
            const value = value2;
            this.N = value2 | 0;
            return value;
          }
        }

        export function Run(x) {
          x = x | 0;
          let copy = new C;
          let c2 = new C;
          c2.N = x | 0;
          const c = Clone(c2);
          let total = 0;
          const array = CreateArray(null, 2, "Probe/C", () => new C);
          SetArrayElement(array, 0, c, true);
          SetArrayElement(array, 1, c, true);
          for (let i = 0; i < (array.length | 0); i++) {
            copy = Clone(GetArrayElement(array, i, false), copy);
            total = total + copy.Next(1) | 0;
          }
          return Math.imul(total, 10) + c.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StructElement() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        struct C : I
        {
            public int N;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            C[] items = [a];
            int r = items[0].Next(2) * 10 + items[0].N;
            return r * 10 + a.N;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.N = $source.N;
            return $c;
          }
          Next(v) {
            const value2 = this.N + v | 0;
            const value = value2;
            this.N = value2 | 0;
            return value;
          }
        }

        export function Run(x) {
          x = x | 0;
          let c2 = new C;
          c2.N = x | 0;
          const c = Clone(c2);
          const array = CreateArray(null, 1, "Probe/C", () => new C);
          SetArrayElement(array, 0, c, true);
          return Math.imul(Math.imul(GetArrayElement(array, 0, false).Next(2), 10) + GetArrayElement(array, 0, false).N | 0, 10) + c.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StructArrayRef() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        struct C : I
        {
            public int N;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            C[] items = [a];
            ref var b = ref items[0];
            int r = b.Next(3) + items[0].N;
            return r * 10 + a.N;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.N = $source.N;
            return $c;
          }
          Next(v) {
            const value2 = this.N + v | 0;
            const value = value2;
            this.N = value2 | 0;
            return value;
          }
        }

        export function Run(x) {
          x = x | 0;
          let c2 = new C;
          c2.N = x | 0;
          const c = Clone(c2);
          const array = CreateArray(null, 1, "Probe/C", () => new C);
          SetArrayElement(array, 0, c, true);
          return Math.imul(GetArrayElement(array, 0, false).Next(3) + GetArrayElement(array, 0, false).N | 0, 10) + c.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StructList() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        struct C : I
        {
            public int N;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            List<C> items = new()
            {
                a
            };
            int r = items[0].Next(2) * 10 + items[0].N;
            return r * 10 + a.N;
        }
        """,
        """
        import { Add, Create, GetItem } from "./bcl/ListT1Module.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.N = $source.N;
            return $c;
          }
          Next(v) {
            const value2 = this.N + v | 0;
            const value = value2;
            this.N = value2 | 0;
            return value;
          }
        }

        export function Run(x) {
          x = x | 0;
          let c2 = new C;
          c2.N = x | 0;
          const c = Clone(c2);
          const value2 = Create("System.Collections.Generic.List<Probe/C>", "Probe/C");
          Add(value2, Clone(c));
          const value = value2;
          c2 = Clone(GetItem(value, 0), c2);
          return Math.imul(Math.imul(c2.Next(2), 10) + GetItem(value, 0).N | 0, 10) + c.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StructTuple() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        struct C : I
        {
            public int N;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            var b = (Item: a, Delta: 2);
            int r = b.Item.Next(b.Delta) * 10 + b.Item.N;
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.N = $source.N;
            return $c;
          }
          Next(v) {
            const value2 = this.N + v | 0;
            const value = value2;
            this.N = value2 | 0;
            return value;
          }
        }

        export function Run(x) {
          x = x | 0;
          let c2 = new C;
          c2.N = x | 0;
          const c = Clone(c2);
          let value = TupleCreate("System.ValueTuple<Probe/C, System.Int32>", 1, [Clone(c), 2]);
          return Math.imul(Math.imul(TupleGet(value, 1).Next(TupleGet(value, 2)), 10) + TupleGet(value, 1).N | 0, 10) + c.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StructIndexer() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        struct C : I
        {
            public int N;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = a[x++] += x;
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.N = $source.N;
            return $c;
          }
          get_Item(i) {
            return this.N + i | 0;
          }
          set_Item(i, value) {
            this.N = value - i | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          let c2 = new C;
          c2.N = x | 0;
          let c = Clone(c2);
          const value4 = x;
          x = value4 + 1 | 0;
          const value = value4;
          const value3 = c.get_Item(value) + x | 0;
          const value2 = value3;
          c.set_Item(value, value3);
          return Math.imul(value2, 10) + c.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StructProperty() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        struct C : I
        {
            public int N;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = a.N++ + ++a.N;
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.N = $source.N;
            return $c;
          }
        }

        export function Run(x) {
          x = x | 0;
          let c2 = new C;
          c2.N = x | 0;
          let c = Clone(c2);
          const n = c.N;
          c.N = n + 1 | 0;
          const value = n;
          const value2 = c.N + 1 | 0;
          c.N = value2 | 0;
          return Math.imul(value + value2 | 0, 10) + c.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StructArgumentOrder() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        struct C : I
        {
            public int N;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = a.Next(a.N++);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.N = $source.N;
            return $c;
          }
          Next(v) {
            const value2 = this.N + v | 0;
            const value = value2;
            this.N = value2 | 0;
            return value;
          }
        }

        export function Run(x) {
          x = x | 0;
          let c2 = new C;
          c2.N = x | 0;
          let c = Clone(c2);
          const n = c.N;
          c.N = n + 1 | 0;
          return Math.imul(c.Next(n), 10) + c.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StructReceiverReplacement() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        struct C : I
        {
            public int N;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = a.Next((a = new C { N = 7 }).N);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.N = $source.N;
            return $c;
          }
          Next(v) {
            const value2 = this.N + v | 0;
            const value = value2;
            this.N = value2 | 0;
            return value;
          }
        }

        export function Run(x) {
          x = x | 0;
          let c2 = new C;
          c2.N = x | 0;
          let c = Clone(c2);
          c2 = Clone(new C, c2);
          c2.N = 7;
          const value = Clone(c2);
          c = Clone(value, c);
          return Math.imul(c.Next(value.N), 10) + c.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordDelegate() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        sealed record C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            Func<int, int> b = a.Next;
            int r = b(1) * 10 + b(2);
            return r * 10 + a.N;
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.IEquatable<Probe/C>", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return EnsureNotNull(this).$backing$N;
          }
          set_N(value) {
            EnsureNotNull(this).$backing$N = value | 0;
          }
          Next(v) {
            const value2 = C.prototype.get_N.call(this) + v | 0;
            const value = value2;
            C.prototype.set_N.call(this, value2);
            return value;
          }
          static $new$db48b6597e68412d() {
            const $o = new C;
            $o.$ctor$db48b6597e68412d();
            return $o;
          }
          $ctor$db48b6597e68412d() { }
        }

        export function Run(x) {
          x = x | 0;
          const c = C.$new$db48b6597e68412d();
          c.set_N(x);
          const callback = CreateDelegate(c, ($t, ...$a) => EnsureNotNull($t).Next(...$a), "[Example]Probe/C::Next|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          return Math.imul(Math.imul(callback(1), 10) + callback(2) | 0, 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordClosure() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        sealed record C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            Func<int, int> b = v => a.Next(v);
            int r = b(1) * 10 + b(2);
            return r * 10 + a.N;
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure2_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass2_0", "System.Object"], Probe$Closure2_0.prototype, null);
          }
          a = null;
          static $new() {
            const $o = new Probe$Closure2_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0(v) {
            return EnsureNotNull(EnsureNotNull(this).a).Next(v);
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.IEquatable<Probe/C>", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return EnsureNotNull(this).$backing$N;
          }
          set_N(value) {
            EnsureNotNull(this).$backing$N = value | 0;
          }
          Next(v) {
            const value2 = C.prototype.get_N.call(this) + v | 0;
            const value = value2;
            C.prototype.set_N.call(this, value2);
            return value;
          }
          static $new$db48b6597e68412d() {
            const $o = new C;
            $o.$ctor$db48b6597e68412d();
            return $o;
          }
          $ctor$db48b6597e68412d() { }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure2_0.$new();
          const c = C.$new$db48b6597e68412d();
          c.set_N(x);
          value.a = c;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure2_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass2_0::<Run>b__0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          return Math.imul(Math.imul(callback(1), 10) + callback(2) | 0, 10) + EnsureNotNull(value.a).get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordLocal() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        sealed record C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int Call() => a.Next(x);
            int r = Call() + Call();
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure2_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass2_0", "System.ValueType", "System.Object"], Probe$Closure2_0.prototype, Probe$Closure2_0.$copy);
          }
          a = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure2_0;
            $c.a = $source.a;
            $c.x = $source.x;
            return $c;
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.IEquatable<Probe/C>", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return EnsureNotNull(this).$backing$N;
          }
          set_N(value) {
            EnsureNotNull(this).$backing$N = value | 0;
          }
          Next(v) {
            const value2 = C.prototype.get_N.call(this) + v | 0;
            const value = value2;
            C.prototype.set_N.call(this, value2);
            return value;
          }
          static $new$db48b6597e68412d() {
            const $o = new C;
            $o.$ctor$db48b6597e68412d();
            return $o;
          }
          $ctor$db48b6597e68412d() { }
        }

        export function Run(x) {
          x = x | 0;
          function Call(arg0) {
            const a = arg0.get().a;
            const x = arg0.get().x;
            return EnsureNotNull(a).Next(x);
          }
          let value = new Probe$Closure2_0;
          value.x = x | 0;
          const c = C.$new$db48b6597e68412d();
          const x2 = value.x;
          c.set_N(x2);
          value.a = c;
          return Math.imul(Call(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) + Call(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) | 0, 10) + EnsureNotNull(value.a).get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordForeach() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        sealed record C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = 0;
            foreach (var b in new[]
            {
                a,
                a
            }

            )
                r += b.Next(1);
            return r * 10 + a.N;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.IEquatable<Probe/C>", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return EnsureNotNull(this).$backing$N;
          }
          set_N(value) {
            EnsureNotNull(this).$backing$N = value | 0;
          }
          Next(v) {
            const value2 = C.prototype.get_N.call(this) + v | 0;
            const value = value2;
            C.prototype.set_N.call(this, value2);
            return value;
          }
          static $new$db48b6597e68412d() {
            const $o = new C;
            $o.$ctor$db48b6597e68412d();
            return $o;
          }
          $ctor$db48b6597e68412d() { }
        }

        export function Run(x) {
          x = x | 0;
          const c = C.$new$db48b6597e68412d();
          c.set_N(x);
          let total = 0;
          const array = CreateArray(null, 2, "Probe/C", null);
          SetArrayElement(array, 0, c, false);
          SetArrayElement(array, 1, c, false);
          for (let i = 0; i < (array.length | 0); i++) {
            total = total + EnsureNotNull(GetArrayElement(array, i, false)).Next(1) | 0;
          }
          return Math.imul(total, 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordElement() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        sealed record C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            C[] items = [a];
            int r = items[0].Next(2) * 10 + items[0].N;
            return r * 10 + a.N;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.IEquatable<Probe/C>", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return EnsureNotNull(this).$backing$N;
          }
          set_N(value) {
            EnsureNotNull(this).$backing$N = value | 0;
          }
          Next(v) {
            const value2 = C.prototype.get_N.call(this) + v | 0;
            const value = value2;
            C.prototype.set_N.call(this, value2);
            return value;
          }
          static $new$db48b6597e68412d() {
            const $o = new C;
            $o.$ctor$db48b6597e68412d();
            return $o;
          }
          $ctor$db48b6597e68412d() { }
        }

        export function Run(x) {
          x = x | 0;
          const c = C.$new$db48b6597e68412d();
          c.set_N(x);
          const array = CreateArray(null, 1, "Probe/C", null);
          SetArrayElement(array, 0, c, false);
          return Math.imul(Math.imul(EnsureNotNull(GetArrayElement(array, 0, false)).Next(2), 10) + EnsureNotNull(GetArrayElement(array, 0, false)).get_N() | 0, 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordArrayRef() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        sealed record C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            C[] items = [a];
            ref var b = ref items[0];
            int r = b.Next(3) + items[0].N;
            return r * 10 + a.N;
        }
        """,
        """
        import { CreateArray, GetArrayElement, GetArrayElementReference, SetArrayElement } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.IEquatable<Probe/C>", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return EnsureNotNull(this).$backing$N;
          }
          set_N(value) {
            EnsureNotNull(this).$backing$N = value | 0;
          }
          Next(v) {
            const value2 = C.prototype.get_N.call(this) + v | 0;
            const value = value2;
            C.prototype.set_N.call(this, value2);
            return value;
          }
          static $new$db48b6597e68412d() {
            const $o = new C;
            $o.$ctor$db48b6597e68412d();
            return $o;
          }
          $ctor$db48b6597e68412d() { }
        }

        export function Run(x) {
          x = x | 0;
          const c = C.$new$db48b6597e68412d();
          c.set_N(x);
          const array = CreateArray(null, 1, "Probe/C", null);
          SetArrayElement(array, 0, c, false);
          return Math.imul(EnsureNotNull(GetArrayElementReference(array, 0, false, "Probe/C").get()).Next(3) + EnsureNotNull(GetArrayElement(array, 0, false)).get_N() | 0, 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordList() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        sealed record C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            List<C> items = new()
            {
                a
            };
            int r = items[0].Next(2) * 10 + items[0].N;
            return r * 10 + a.N;
        }
        """,
        """
        import { Add, Create, GetItem } from "./bcl/ListT1Module.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.IEquatable<Probe/C>", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return EnsureNotNull(this).$backing$N;
          }
          set_N(value) {
            EnsureNotNull(this).$backing$N = value | 0;
          }
          Next(v) {
            const value2 = C.prototype.get_N.call(this) + v | 0;
            const value = value2;
            C.prototype.set_N.call(this, value2);
            return value;
          }
          static $new$db48b6597e68412d() {
            const $o = new C;
            $o.$ctor$db48b6597e68412d();
            return $o;
          }
          $ctor$db48b6597e68412d() { }
        }

        export function Run(x) {
          x = x | 0;
          const c = C.$new$db48b6597e68412d();
          c.set_N(x);
          const value2 = Create("System.Collections.Generic.List<Probe/C>", null);
          Add(value2, c);
          const value = value2;
          return Math.imul(Math.imul(EnsureNotNull(GetItem(value, 0)).Next(2), 10) + EnsureNotNull(GetItem(value, 0)).get_N() | 0, 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordTuple() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        sealed record C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            var b = (Item: a, Delta: 2);
            int r = b.Item.Next(b.Delta) * 10 + b.Item.N;
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.IEquatable<Probe/C>", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return EnsureNotNull(this).$backing$N;
          }
          set_N(value) {
            EnsureNotNull(this).$backing$N = value | 0;
          }
          Next(v) {
            const value2 = C.prototype.get_N.call(this) + v | 0;
            const value = value2;
            C.prototype.set_N.call(this, value2);
            return value;
          }
          static $new$db48b6597e68412d() {
            const $o = new C;
            $o.$ctor$db48b6597e68412d();
            return $o;
          }
          $ctor$db48b6597e68412d() { }
        }

        export function Run(x) {
          x = x | 0;
          const c = C.$new$db48b6597e68412d();
          c.set_N(x);
          const value = TupleCreate("System.ValueTuple<Probe/C, System.Int32>", 0, [c, 2]);
          const value3 = TupleGet(value, 1);
          const value2 = TupleGet(value, 2);
          return Math.imul(Math.imul(EnsureNotNull(value3).Next(value2), 10) + EnsureNotNull(TupleGet(value, 1)).get_N() | 0, 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordIndexer() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        sealed record C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = a[x++] += x;
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.IEquatable<Probe/C>", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return EnsureNotNull(this).$backing$N;
          }
          set_N(value) {
            EnsureNotNull(this).$backing$N = value | 0;
          }
          get_Item(i) {
            return C.prototype.get_N.call(this) + i | 0;
          }
          set_Item(i, value) {
            C.prototype.set_N.call(this, value - i | 0);
          }
          static $new$db48b6597e68412d() {
            const $o = new C;
            $o.$ctor$db48b6597e68412d();
            return $o;
          }
          $ctor$db48b6597e68412d() { }
        }

        export function Run(x) {
          x = x | 0;
          const c = C.$new$db48b6597e68412d();
          c.set_N(x);
          const value = c;
          const value5 = x;
          x = value5 + 1 | 0;
          const value2 = value5;
          const value4 = value.get_Item(value2) + x | 0;
          const value3 = value4;
          value.set_Item(value2, value4);
          return Math.imul(value3, 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordProperty() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        sealed record C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = a.N++ + ++a.N;
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.IEquatable<Probe/C>", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          static $new$db48b6597e68412d() {
            const $o = new C;
            $o.$ctor$db48b6597e68412d();
            return $o;
          }
          $ctor$db48b6597e68412d() { }
        }

        export function Run(x) {
          x = x | 0;
          const c = C.$new$db48b6597e68412d();
          c.set_N(x);
          const value4 = c;
          const n = value4.get_N();
          value4.set_N(n + 1 | 0);
          const value = n;
          const value3 = c;
          const value2 = value3.get_N() + 1 | 0;
          value3.set_N(value2);
          return Math.imul(value + value2 | 0, 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordArgumentOrder() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        sealed record C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = a.Next(a.N++);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.IEquatable<Probe/C>", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return EnsureNotNull(this).$backing$N;
          }
          set_N(value) {
            EnsureNotNull(this).$backing$N = value | 0;
          }
          Next(v) {
            const value2 = C.prototype.get_N.call(this) + v | 0;
            const value = value2;
            C.prototype.set_N.call(this, value2);
            return value;
          }
          static $new$db48b6597e68412d() {
            const $o = new C;
            $o.$ctor$db48b6597e68412d();
            return $o;
          }
          $ctor$db48b6597e68412d() { }
        }

        export function Run(x) {
          x = x | 0;
          const c = C.$new$db48b6597e68412d();
          c.set_N(x);
          const value = c;
          const n = value.get_N();
          value.set_N(n + 1 | 0);
          return Math.imul(c.Next(n), 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordReceiverReplacement() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        sealed record C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = a.Next((a = new C { N = 7 }).N);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.IEquatable<Probe/C>", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return EnsureNotNull(this).$backing$N;
          }
          set_N(value) {
            EnsureNotNull(this).$backing$N = value | 0;
          }
          Next(v) {
            const value2 = C.prototype.get_N.call(this) + v | 0;
            const value = value2;
            C.prototype.set_N.call(this, value2);
            return value;
          }
          static $new$db48b6597e68412d() {
            const $o = new C;
            $o.$ctor$db48b6597e68412d();
            return $o;
          }
          $ctor$db48b6597e68412d() { }
        }

        export function Run(x) {
          x = x | 0;
          const c = C.$new$db48b6597e68412d();
          c.set_N(x);
          const c2 = C.$new$db48b6597e68412d();
          c2.set_N(7);
          const value2 = c2;
          const value = value2;
          const n = value2.get_N();
          return Math.imul(c.Next(n), 10) + value.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordStructDelegate() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        record struct C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            Func<int, int> b = a.Next;
            int r = b(1) * 10 + b(2);
            return r * 10 + a.N;
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Box, Clone, UnboxReference } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.IEquatable<Probe/C>", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          $backing$N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.$backing$N = $source.$backing$N;
            return $c;
          }
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          Next(v) {
            const value2 = this.get_N() + v | 0;
            const value = value2;
            this.set_N(value2);
            return value;
          }
        }

        export function Run(x) {
          x = x | 0;
          let c2 = new C;
          c2.set_N(x);
          let c = Clone(c2);
          const callback = CreateDelegate(Box("Probe/C", c, true), ($t, $p1) => {
            const $v0 = UnboxReference($t, "Probe/C");
            return $v0.get().Next($p1);
          }, "[Example]Probe/C::Next|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          return Math.imul(Math.imul(callback(1), 10) + callback(2) | 0, 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordStructClosure() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        record struct C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            Func<int, int> b = v => a.Next(v);
            int r = b(1) * 10 + b(2);
            return r * 10 + a.N;
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure2_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass2_0", "System.Object"], Probe$Closure2_0.prototype, null);
          }
          a = new C;
          static $new() {
            const $o = new Probe$Closure2_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0(v) {
            return EnsureNotNull(this).a.Next(v);
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.IEquatable<Probe/C>", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          $backing$N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.$backing$N = $source.$backing$N;
            return $c;
          }
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          Next(v) {
            const value2 = this.get_N() + v | 0;
            const value = value2;
            this.set_N(value2);
            return value;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure2_0.$new();
          let c = new C;
          c.set_N(x);
          const value2 = Clone(c);
          value.a = Clone(value2, value.a);
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure2_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass2_0::<Run>b__0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          return Math.imul(Math.imul(callback(1), 10) + callback(2) | 0, 10) + value.a.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordStructLocal() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        record struct C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int Call() => a.Next(x);
            int r = Call() + Call();
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class Probe$Closure2_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass2_0", "System.ValueType", "System.Object"], Probe$Closure2_0.prototype, Probe$Closure2_0.$copy);
          }
          a = new C;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure2_0;
            $c.a = Clone($source.a, $c.a);
            $c.x = $source.x;
            return $c;
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.IEquatable<Probe/C>", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          $backing$N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.$backing$N = $source.$backing$N;
            return $c;
          }
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          Next(v) {
            const value2 = this.get_N() + v | 0;
            const value = value2;
            this.set_N(value2);
            return value;
          }
        }

        export function Run(x) {
          x = x | 0;
          function Call(arg0) {
            return arg0.get().a.Next(arg0.get().x);
          }
          let value = new Probe$Closure2_0;
          value.x = x | 0;
          let c = new C;
          c.set_N(value.x);
          value.a = Clone(c, value.a);
          return Math.imul(Call(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) + Call(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) | 0, 10) + value.a.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordStructForeach() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        record struct C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = 0;
            foreach (var b in new[]
            {
                a,
                a
            }

            )
                r += b.Next(1);
            return r * 10 + a.N;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.IEquatable<Probe/C>", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          $backing$N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.$backing$N = $source.$backing$N;
            return $c;
          }
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          Next(v) {
            const value2 = this.get_N() + v | 0;
            const value = value2;
            this.set_N(value2);
            return value;
          }
        }

        export function Run(x) {
          x = x | 0;
          let copy = new C;
          let c2 = new C;
          c2.set_N(x);
          let c = Clone(c2);
          let total = 0;
          const array = CreateArray(null, 2, "Probe/C", () => new C);
          SetArrayElement(array, 0, c, true);
          SetArrayElement(array, 1, c, true);
          for (let i = 0; i < (array.length | 0); i++) {
            copy = Clone(GetArrayElement(array, i, false), copy);
            total = total + copy.Next(1) | 0;
          }
          return Math.imul(total, 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordStructElement() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        record struct C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            C[] items = [a];
            int r = items[0].Next(2) * 10 + items[0].N;
            return r * 10 + a.N;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.IEquatable<Probe/C>", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          $backing$N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.$backing$N = $source.$backing$N;
            return $c;
          }
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          Next(v) {
            const value2 = this.get_N() + v | 0;
            const value = value2;
            this.set_N(value2);
            return value;
          }
        }

        export function Run(x) {
          x = x | 0;
          let c2 = new C;
          c2.set_N(x);
          let c = Clone(c2);
          const array = CreateArray(null, 1, "Probe/C", () => new C);
          SetArrayElement(array, 0, c, true);
          return Math.imul(Math.imul(GetArrayElement(array, 0, false).Next(2), 10) + GetArrayElement(array, 0, false).get_N() | 0, 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordStructArrayRef() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        record struct C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            C[] items = [a];
            ref var b = ref items[0];
            int r = b.Next(3) + items[0].N;
            return r * 10 + a.N;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.IEquatable<Probe/C>", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          $backing$N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.$backing$N = $source.$backing$N;
            return $c;
          }
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          Next(v) {
            const value2 = this.get_N() + v | 0;
            const value = value2;
            this.set_N(value2);
            return value;
          }
        }

        export function Run(x) {
          x = x | 0;
          let c2 = new C;
          c2.set_N(x);
          let c = Clone(c2);
          const array = CreateArray(null, 1, "Probe/C", () => new C);
          SetArrayElement(array, 0, c, true);
          return Math.imul(GetArrayElement(array, 0, false).Next(3) + GetArrayElement(array, 0, false).get_N() | 0, 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordStructList() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        record struct C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            List<C> items = new()
            {
                a
            };
            int r = items[0].Next(2) * 10 + items[0].N;
            return r * 10 + a.N;
        }
        """,
        """
        import { Add, Create, GetItem } from "./bcl/ListT1Module.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.IEquatable<Probe/C>", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          $backing$N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.$backing$N = $source.$backing$N;
            return $c;
          }
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          Next(v) {
            const value2 = this.get_N() + v | 0;
            const value = value2;
            this.set_N(value2);
            return value;
          }
        }

        export function Run(x) {
          x = x | 0;
          let c2 = new C;
          c2.set_N(x);
          let c = Clone(c2);
          const value3 = Create("System.Collections.Generic.List<Probe/C>", "Probe/C");
          Add(value3, Clone(c));
          const value = value3;
          c2 = Clone(GetItem(value, 0), c2);
          const value2 = Math.imul(c2.Next(2), 10);
          c2 = Clone(GetItem(value, 0), c2);
          return Math.imul(value2 + c2.get_N() | 0, 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordStructTuple() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        record struct C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            var b = (Item: a, Delta: 2);
            int r = b.Item.Next(b.Delta) * 10 + b.Item.N;
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.IEquatable<Probe/C>", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          $backing$N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.$backing$N = $source.$backing$N;
            return $c;
          }
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          Next(v) {
            const value2 = this.get_N() + v | 0;
            const value = value2;
            this.set_N(value2);
            return value;
          }
        }

        export function Run(x) {
          x = x | 0;
          let c2 = new C;
          c2.set_N(x);
          let c = Clone(c2);
          let value = TupleCreate("System.ValueTuple<Probe/C, System.Int32>", 1, [Clone(c), 2]);
          return Math.imul(Math.imul(TupleGet(value, 1).Next(TupleGet(value, 2)), 10) + TupleGet(value, 1).get_N() | 0, 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordStructIndexer() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        record struct C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = a[x++] += x;
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.IEquatable<Probe/C>", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          $backing$N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.$backing$N = $source.$backing$N;
            return $c;
          }
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          get_Item(i) {
            return this.get_N() + i | 0;
          }
          set_Item(i, value) {
            this.set_N(value - i | 0);
          }
        }

        export function Run(x) {
          x = x | 0;
          let c2 = new C;
          c2.set_N(x);
          let c = Clone(c2);
          const value4 = x;
          x = value4 + 1 | 0;
          const value = value4;
          const value3 = c.get_Item(value) + x | 0;
          const value2 = value3;
          c.set_Item(value, value3);
          return Math.imul(value2, 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordStructProperty() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        record struct C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = a.N++ + ++a.N;
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.IEquatable<Probe/C>", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          $backing$N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.$backing$N = $source.$backing$N;
            return $c;
          }
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          let c2 = new C;
          c2.set_N(x);
          let c = Clone(c2);
          const n = c.get_N();
          c.set_N(n + 1 | 0);
          const value = n;
          const value2 = c.get_N() + 1 | 0;
          c.set_N(value2);
          return Math.imul(value + value2 | 0, 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordStructArgumentOrder() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        record struct C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = a.Next(a.N++);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.IEquatable<Probe/C>", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          $backing$N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.$backing$N = $source.$backing$N;
            return $c;
          }
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          Next(v) {
            const value2 = this.get_N() + v | 0;
            const value = value2;
            this.set_N(value2);
            return value;
          }
        }

        export function Run(x) {
          x = x | 0;
          let c2 = new C;
          c2.set_N(x);
          let c = Clone(c2);
          const n = c.get_N();
          c.set_N(n + 1 | 0);
          return Math.imul(c.Next(n), 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordStructReceiverReplacement() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        record struct C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = a.Next((a = new C { N = 7 }).N);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.IEquatable<Probe/C>", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          $backing$N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.$backing$N = $source.$backing$N;
            return $c;
          }
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          Next(v) {
            const value2 = this.get_N() + v | 0;
            const value = value2;
            this.set_N(value2);
            return value;
          }
        }

        export function Run(x) {
          x = x | 0;
          let c2 = new C;
          c2.set_N(x);
          let c = Clone(c2);
          c2 = Clone(new C, c2);
          c2.set_N(7);
          const value = Clone(c2);
          c = Clone(value, c);
          c2 = Clone(value, c2);
          return Math.imul(c.Next(c2.get_N()), 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PropertyDelegate() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            Func<int, int> b = a.Next;
            int r = b(1) * 10 + b(2);
            return r * 10 + a.N;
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
          $backing$N = 0;
          get_N() {
            return EnsureNotNull(this).$backing$N;
          }
          set_N(value) {
            EnsureNotNull(this).$backing$N = value | 0;
          }
          Next(v) {
            const value2 = C.prototype.get_N.call(this) + v | 0;
            const value = value2;
            C.prototype.set_N.call(this, value2);
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.set_N(x);
          const callback = CreateDelegate(c, ($t, ...$a) => EnsureNotNull($t).Next(...$a), "[Example]Probe/C::Next|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          return Math.imul(Math.imul(callback(1), 10) + callback(2) | 0, 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PropertyClosure() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            Func<int, int> b = v => a.Next(v);
            int r = b(1) * 10 + b(2);
            return r * 10 + a.N;
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure2_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass2_0", "System.Object"], Probe$Closure2_0.prototype, null);
          }
          a = null;
          static $new() {
            const $o = new Probe$Closure2_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0(v) {
            return EnsureNotNull(EnsureNotNull(this).a).Next(v);
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return EnsureNotNull(this).$backing$N;
          }
          set_N(value) {
            EnsureNotNull(this).$backing$N = value | 0;
          }
          Next(v) {
            const value2 = C.prototype.get_N.call(this) + v | 0;
            const value = value2;
            C.prototype.set_N.call(this, value2);
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure2_0.$new();
          const c = C.$new();
          c.set_N(x);
          value.a = c;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure2_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass2_0::<Run>b__0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          return Math.imul(Math.imul(callback(1), 10) + callback(2) | 0, 10) + EnsureNotNull(value.a).get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PropertyLocal() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int Call() => a.Next(x);
            int r = Call() + Call();
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure2_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass2_0", "System.ValueType", "System.Object"], Probe$Closure2_0.prototype, Probe$Closure2_0.$copy);
          }
          a = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure2_0;
            $c.a = $source.a;
            $c.x = $source.x;
            return $c;
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return EnsureNotNull(this).$backing$N;
          }
          set_N(value) {
            EnsureNotNull(this).$backing$N = value | 0;
          }
          Next(v) {
            const value2 = C.prototype.get_N.call(this) + v | 0;
            const value = value2;
            C.prototype.set_N.call(this, value2);
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          function Call(arg0) {
            const a = arg0.get().a;
            const x = arg0.get().x;
            return EnsureNotNull(a).Next(x);
          }
          let value = new Probe$Closure2_0;
          value.x = x | 0;
          const c = C.$new();
          const x2 = value.x;
          c.set_N(x2);
          value.a = c;
          return Math.imul(Call(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) + Call(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) | 0, 10) + EnsureNotNull(value.a).get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PropertyForeach() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = 0;
            foreach (var b in new[]
            {
                a,
                a
            }

            )
                r += b.Next(1);
            return r * 10 + a.N;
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
          $backing$N = 0;
          get_N() {
            return EnsureNotNull(this).$backing$N;
          }
          set_N(value) {
            EnsureNotNull(this).$backing$N = value | 0;
          }
          Next(v) {
            const value2 = C.prototype.get_N.call(this) + v | 0;
            const value = value2;
            C.prototype.set_N.call(this, value2);
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.set_N(x);
          let total = 0;
          const array = CreateArray(null, 2, "Probe/C", null);
          SetArrayElement(array, 0, c, false);
          SetArrayElement(array, 1, c, false);
          for (let i = 0; i < (array.length | 0); i++) {
            total = total + EnsureNotNull(GetArrayElement(array, i, false)).Next(1) | 0;
          }
          return Math.imul(total, 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PropertyElement() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            C[] items = [a];
            int r = items[0].Next(2) * 10 + items[0].N;
            return r * 10 + a.N;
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
          $backing$N = 0;
          get_N() {
            return EnsureNotNull(this).$backing$N;
          }
          set_N(value) {
            EnsureNotNull(this).$backing$N = value | 0;
          }
          Next(v) {
            const value2 = C.prototype.get_N.call(this) + v | 0;
            const value = value2;
            C.prototype.set_N.call(this, value2);
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.set_N(x);
          const array = CreateArray(null, 1, "Probe/C", null);
          SetArrayElement(array, 0, c, false);
          return Math.imul(Math.imul(EnsureNotNull(GetArrayElement(array, 0, false)).Next(2), 10) + EnsureNotNull(GetArrayElement(array, 0, false)).get_N() | 0, 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PropertyArrayRef() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            C[] items = [a];
            ref var b = ref items[0];
            int r = b.Next(3) + items[0].N;
            return r * 10 + a.N;
        }
        """,
        """
        import { CreateArray, GetArrayElement, GetArrayElementReference, SetArrayElement } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return EnsureNotNull(this).$backing$N;
          }
          set_N(value) {
            EnsureNotNull(this).$backing$N = value | 0;
          }
          Next(v) {
            const value2 = C.prototype.get_N.call(this) + v | 0;
            const value = value2;
            C.prototype.set_N.call(this, value2);
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.set_N(x);
          const array = CreateArray(null, 1, "Probe/C", null);
          SetArrayElement(array, 0, c, false);
          return Math.imul(EnsureNotNull(GetArrayElementReference(array, 0, false, "Probe/C").get()).Next(3) + EnsureNotNull(GetArrayElement(array, 0, false)).get_N() | 0, 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PropertyList() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            List<C> items = new()
            {
                a
            };
            int r = items[0].Next(2) * 10 + items[0].N;
            return r * 10 + a.N;
        }
        """,
        """
        import { Add, Create, GetItem } from "./bcl/ListT1Module.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return EnsureNotNull(this).$backing$N;
          }
          set_N(value) {
            EnsureNotNull(this).$backing$N = value | 0;
          }
          Next(v) {
            const value2 = C.prototype.get_N.call(this) + v | 0;
            const value = value2;
            C.prototype.set_N.call(this, value2);
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.set_N(x);
          const value2 = Create("System.Collections.Generic.List<Probe/C>", null);
          Add(value2, c);
          const value = value2;
          return Math.imul(Math.imul(EnsureNotNull(GetItem(value, 0)).Next(2), 10) + EnsureNotNull(GetItem(value, 0)).get_N() | 0, 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PropertyTuple() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            var b = (Item: a, Delta: 2);
            int r = b.Item.Next(b.Delta) * 10 + b.Item.N;
            return r * 10 + a.N;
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
          $backing$N = 0;
          get_N() {
            return EnsureNotNull(this).$backing$N;
          }
          set_N(value) {
            EnsureNotNull(this).$backing$N = value | 0;
          }
          Next(v) {
            const value2 = C.prototype.get_N.call(this) + v | 0;
            const value = value2;
            C.prototype.set_N.call(this, value2);
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.set_N(x);
          const value = TupleCreate("System.ValueTuple<Probe/C, System.Int32>", 0, [c, 2]);
          const value3 = TupleGet(value, 1);
          const value2 = TupleGet(value, 2);
          return Math.imul(Math.imul(EnsureNotNull(value3).Next(value2), 10) + EnsureNotNull(TupleGet(value, 1)).get_N() | 0, 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PropertyIndexer() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = a[x++] += x;
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return EnsureNotNull(this).$backing$N;
          }
          set_N(value) {
            EnsureNotNull(this).$backing$N = value | 0;
          }
          get_Item(i) {
            return C.prototype.get_N.call(this) + i | 0;
          }
          set_Item(i, value) {
            C.prototype.set_N.call(this, value - i | 0);
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.set_N(x);
          const value = c;
          const value5 = x;
          x = value5 + 1 | 0;
          const value2 = value5;
          const value4 = value.get_Item(value2) + x | 0;
          const value3 = value4;
          value.set_Item(value2, value4);
          return Math.imul(value3, 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PropertyProperty() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = a.N++ + ++a.N;
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.set_N(x);
          const value4 = c;
          const n = value4.get_N();
          value4.set_N(n + 1 | 0);
          const value = n;
          const value3 = c;
          const value2 = value3.get_N() + 1 | 0;
          value3.set_N(value2);
          return Math.imul(value + value2 | 0, 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PropertyArgumentOrder() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = a.Next(a.N++);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return EnsureNotNull(this).$backing$N;
          }
          set_N(value) {
            EnsureNotNull(this).$backing$N = value | 0;
          }
          Next(v) {
            const value2 = C.prototype.get_N.call(this) + v | 0;
            const value = value2;
            C.prototype.set_N.call(this, value2);
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.set_N(x);
          const value = c;
          const n = value.get_N();
          value.set_N(n + 1 | 0);
          return Math.imul(c.Next(n), 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PropertyReceiverReplacement() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = a.Next((a = new C { N = 7 }).N);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return EnsureNotNull(this).$backing$N;
          }
          set_N(value) {
            EnsureNotNull(this).$backing$N = value | 0;
          }
          Next(v) {
            const value2 = C.prototype.get_N.call(this) + v | 0;
            const value = value2;
            C.prototype.set_N.call(this, value2);
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.set_N(x);
          const c2 = C.$new();
          c2.set_N(7);
          const value2 = c2;
          const value = value2;
          const n = value2.get_N();
          return Math.imul(c.Next(n), 10) + value.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ValuePropertyDelegate() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        struct C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            Func<int, int> b = a.Next;
            int r = b(1) * 10 + b(2);
            return r * 10 + a.N;
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Box, Clone, UnboxReference } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          $backing$N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.$backing$N = $source.$backing$N;
            return $c;
          }
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          Next(v) {
            const value2 = this.get_N() + v | 0;
            const value = value2;
            this.set_N(value2);
            return value;
          }
        }

        export function Run(x) {
          x = x | 0;
          let c2 = new C;
          c2.set_N(x);
          let c = Clone(c2);
          const callback = CreateDelegate(Box("Probe/C", c, true), ($t, $p1) => {
            const $v0 = UnboxReference($t, "Probe/C");
            return $v0.get().Next($p1);
          }, "[Example]Probe/C::Next|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          return Math.imul(Math.imul(callback(1), 10) + callback(2) | 0, 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ValuePropertyClosure() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        struct C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            Func<int, int> b = v => a.Next(v);
            int r = b(1) * 10 + b(2);
            return r * 10 + a.N;
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure2_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass2_0", "System.Object"], Probe$Closure2_0.prototype, null);
          }
          a = new C;
          static $new() {
            const $o = new Probe$Closure2_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0(v) {
            return EnsureNotNull(this).a.Next(v);
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          $backing$N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.$backing$N = $source.$backing$N;
            return $c;
          }
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          Next(v) {
            const value2 = this.get_N() + v | 0;
            const value = value2;
            this.set_N(value2);
            return value;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure2_0.$new();
          let c = new C;
          c.set_N(x);
          const value2 = Clone(c);
          value.a = Clone(value2, value.a);
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure2_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass2_0::<Run>b__0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          return Math.imul(Math.imul(callback(1), 10) + callback(2) | 0, 10) + value.a.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ValuePropertyLocal() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        struct C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int Call() => a.Next(x);
            int r = Call() + Call();
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class Probe$Closure2_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass2_0", "System.ValueType", "System.Object"], Probe$Closure2_0.prototype, Probe$Closure2_0.$copy);
          }
          a = new C;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure2_0;
            $c.a = Clone($source.a, $c.a);
            $c.x = $source.x;
            return $c;
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          $backing$N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.$backing$N = $source.$backing$N;
            return $c;
          }
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          Next(v) {
            const value2 = this.get_N() + v | 0;
            const value = value2;
            this.set_N(value2);
            return value;
          }
        }

        export function Run(x) {
          x = x | 0;
          function Call(arg0) {
            return arg0.get().a.Next(arg0.get().x);
          }
          let value = new Probe$Closure2_0;
          value.x = x | 0;
          let c = new C;
          c.set_N(value.x);
          value.a = Clone(c, value.a);
          return Math.imul(Call(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) + Call(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) | 0, 10) + value.a.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ValuePropertyForeach() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        struct C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = 0;
            foreach (var b in new[]
            {
                a,
                a
            }

            )
                r += b.Next(1);
            return r * 10 + a.N;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          $backing$N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.$backing$N = $source.$backing$N;
            return $c;
          }
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          Next(v) {
            const value2 = this.get_N() + v | 0;
            const value = value2;
            this.set_N(value2);
            return value;
          }
        }

        export function Run(x) {
          x = x | 0;
          let copy = new C;
          let c2 = new C;
          c2.set_N(x);
          let c = Clone(c2);
          let total = 0;
          const array = CreateArray(null, 2, "Probe/C", () => new C);
          SetArrayElement(array, 0, c, true);
          SetArrayElement(array, 1, c, true);
          for (let i = 0; i < (array.length | 0); i++) {
            copy = Clone(GetArrayElement(array, i, false), copy);
            total = total + copy.Next(1) | 0;
          }
          return Math.imul(total, 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ValuePropertyElement() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        struct C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            C[] items = [a];
            int r = items[0].Next(2) * 10 + items[0].N;
            return r * 10 + a.N;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          $backing$N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.$backing$N = $source.$backing$N;
            return $c;
          }
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          Next(v) {
            const value2 = this.get_N() + v | 0;
            const value = value2;
            this.set_N(value2);
            return value;
          }
        }

        export function Run(x) {
          x = x | 0;
          let c2 = new C;
          c2.set_N(x);
          let c = Clone(c2);
          const array = CreateArray(null, 1, "Probe/C", () => new C);
          SetArrayElement(array, 0, c, true);
          return Math.imul(Math.imul(GetArrayElement(array, 0, false).Next(2), 10) + GetArrayElement(array, 0, false).get_N() | 0, 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ValuePropertyArrayRef() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        struct C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            C[] items = [a];
            ref var b = ref items[0];
            int r = b.Next(3) + items[0].N;
            return r * 10 + a.N;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          $backing$N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.$backing$N = $source.$backing$N;
            return $c;
          }
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          Next(v) {
            const value2 = this.get_N() + v | 0;
            const value = value2;
            this.set_N(value2);
            return value;
          }
        }

        export function Run(x) {
          x = x | 0;
          let c2 = new C;
          c2.set_N(x);
          let c = Clone(c2);
          const array = CreateArray(null, 1, "Probe/C", () => new C);
          SetArrayElement(array, 0, c, true);
          return Math.imul(GetArrayElement(array, 0, false).Next(3) + GetArrayElement(array, 0, false).get_N() | 0, 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ValuePropertyList() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        struct C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            List<C> items = new()
            {
                a
            };
            int r = items[0].Next(2) * 10 + items[0].N;
            return r * 10 + a.N;
        }
        """,
        """
        import { Add, Create, GetItem } from "./bcl/ListT1Module.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          $backing$N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.$backing$N = $source.$backing$N;
            return $c;
          }
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          Next(v) {
            const value2 = this.get_N() + v | 0;
            const value = value2;
            this.set_N(value2);
            return value;
          }
        }

        export function Run(x) {
          x = x | 0;
          let c2 = new C;
          c2.set_N(x);
          let c = Clone(c2);
          const value3 = Create("System.Collections.Generic.List<Probe/C>", "Probe/C");
          Add(value3, Clone(c));
          const value = value3;
          c2 = Clone(GetItem(value, 0), c2);
          const value2 = Math.imul(c2.Next(2), 10);
          c2 = Clone(GetItem(value, 0), c2);
          return Math.imul(value2 + c2.get_N() | 0, 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ValuePropertyTuple() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        struct C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            var b = (Item: a, Delta: 2);
            int r = b.Item.Next(b.Delta) * 10 + b.Item.N;
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          $backing$N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.$backing$N = $source.$backing$N;
            return $c;
          }
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          Next(v) {
            const value2 = this.get_N() + v | 0;
            const value = value2;
            this.set_N(value2);
            return value;
          }
        }

        export function Run(x) {
          x = x | 0;
          let c2 = new C;
          c2.set_N(x);
          let c = Clone(c2);
          let value = TupleCreate("System.ValueTuple<Probe/C, System.Int32>", 1, [Clone(c), 2]);
          return Math.imul(Math.imul(TupleGet(value, 1).Next(TupleGet(value, 2)), 10) + TupleGet(value, 1).get_N() | 0, 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ValuePropertyIndexer() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        struct C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = a[x++] += x;
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          $backing$N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.$backing$N = $source.$backing$N;
            return $c;
          }
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          get_Item(i) {
            return this.get_N() + i | 0;
          }
          set_Item(i, value) {
            this.set_N(value - i | 0);
          }
        }

        export function Run(x) {
          x = x | 0;
          let c2 = new C;
          c2.set_N(x);
          let c = Clone(c2);
          const value4 = x;
          x = value4 + 1 | 0;
          const value = value4;
          const value3 = c.get_Item(value) + x | 0;
          const value2 = value3;
          c.set_Item(value, value3);
          return Math.imul(value2, 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ValuePropertyProperty() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        struct C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = a.N++ + ++a.N;
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          $backing$N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.$backing$N = $source.$backing$N;
            return $c;
          }
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          let c2 = new C;
          c2.set_N(x);
          let c = Clone(c2);
          const n = c.get_N();
          c.set_N(n + 1 | 0);
          const value = n;
          const value2 = c.get_N() + 1 | 0;
          c.set_N(value2);
          return Math.imul(value + value2 | 0, 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ValuePropertyArgumentOrder() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        struct C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = a.Next(a.N++);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          $backing$N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.$backing$N = $source.$backing$N;
            return $c;
          }
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          Next(v) {
            const value2 = this.get_N() + v | 0;
            const value = value2;
            this.set_N(value2);
            return value;
          }
        }

        export function Run(x) {
          x = x | 0;
          let c2 = new C;
          c2.set_N(x);
          let c = Clone(c2);
          const n = c.get_N();
          c.set_N(n + 1 | 0);
          return Math.imul(c.Next(n), 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ValuePropertyReceiverReplacement() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        struct C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = a.Next((a = new C { N = 7 }).N);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          $backing$N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.$backing$N = $source.$backing$N;
            return $c;
          }
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          Next(v) {
            const value2 = this.get_N() + v | 0;
            const value = value2;
            this.set_N(value2);
            return value;
          }
        }

        export function Run(x) {
          x = x | 0;
          let c2 = new C;
          c2.set_N(x);
          let c = Clone(c2);
          c2 = Clone(new C, c2);
          c2.set_N(7);
          const value = Clone(c2);
          c = Clone(value, c);
          c2 = Clone(value, c2);
          return Math.imul(c.Next(c2.get_N()), 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AccessorDelegate() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C : I
        {
            int value;
            public int N { get => value + 1; set => this.value = value * 2; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            Func<int, int> b = a.Next;
            int r = b(1) * 10 + b(2);
            return r * 10 + a.N;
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
          value = 0;
          get_N() {
            return EnsureNotNull(this).value + 1 | 0;
          }
          set_N(value) {
            const value2 = Math.imul(value, 2);
            EnsureNotNull(this).value = value2 | 0;
          }
          Next(v) {
            const value2 = C.prototype.get_N.call(this) + v | 0;
            const value = value2;
            C.prototype.set_N.call(this, value2);
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.set_N(x);
          const callback = CreateDelegate(c, ($t, ...$a) => EnsureNotNull($t).Next(...$a), "[Example]Probe/C::Next|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          return Math.imul(Math.imul(callback(1), 10) + callback(2) | 0, 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AccessorClosure() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C : I
        {
            int value;
            public int N { get => value + 1; set => this.value = value * 2; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            Func<int, int> b = v => a.Next(v);
            int r = b(1) * 10 + b(2);
            return r * 10 + a.N;
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure2_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass2_0", "System.Object"], Probe$Closure2_0.prototype, null);
          }
          a = null;
          static $new() {
            const $o = new Probe$Closure2_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0(v) {
            return EnsureNotNull(EnsureNotNull(this).a).Next(v);
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          value = 0;
          get_N() {
            return EnsureNotNull(this).value + 1 | 0;
          }
          set_N(value) {
            const value2 = Math.imul(value, 2);
            EnsureNotNull(this).value = value2 | 0;
          }
          Next(v) {
            const value2 = C.prototype.get_N.call(this) + v | 0;
            const value = value2;
            C.prototype.set_N.call(this, value2);
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure2_0.$new();
          const c = C.$new();
          c.set_N(x);
          value.a = c;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure2_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass2_0::<Run>b__0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          return Math.imul(Math.imul(callback(1), 10) + callback(2) | 0, 10) + EnsureNotNull(value.a).get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AccessorLocal() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C : I
        {
            int value;
            public int N { get => value + 1; set => this.value = value * 2; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int Call() => a.Next(x);
            int r = Call() + Call();
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure2_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass2_0", "System.ValueType", "System.Object"], Probe$Closure2_0.prototype, Probe$Closure2_0.$copy);
          }
          a = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure2_0;
            $c.a = $source.a;
            $c.x = $source.x;
            return $c;
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          value = 0;
          get_N() {
            return EnsureNotNull(this).value + 1 | 0;
          }
          set_N(value) {
            const value2 = Math.imul(value, 2);
            EnsureNotNull(this).value = value2 | 0;
          }
          Next(v) {
            const value2 = C.prototype.get_N.call(this) + v | 0;
            const value = value2;
            C.prototype.set_N.call(this, value2);
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          function Call(arg0) {
            const a = arg0.get().a;
            const x = arg0.get().x;
            return EnsureNotNull(a).Next(x);
          }
          let value = new Probe$Closure2_0;
          value.x = x | 0;
          const c = C.$new();
          const x2 = value.x;
          c.set_N(x2);
          value.a = c;
          return Math.imul(Call(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) + Call(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) | 0, 10) + EnsureNotNull(value.a).get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AccessorForeach() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C : I
        {
            int value;
            public int N { get => value + 1; set => this.value = value * 2; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = 0;
            foreach (var b in new[]
            {
                a,
                a
            }

            )
                r += b.Next(1);
            return r * 10 + a.N;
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
          value = 0;
          get_N() {
            return EnsureNotNull(this).value + 1 | 0;
          }
          set_N(value) {
            const value2 = Math.imul(value, 2);
            EnsureNotNull(this).value = value2 | 0;
          }
          Next(v) {
            const value2 = C.prototype.get_N.call(this) + v | 0;
            const value = value2;
            C.prototype.set_N.call(this, value2);
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.set_N(x);
          let total = 0;
          const array = CreateArray(null, 2, "Probe/C", null);
          SetArrayElement(array, 0, c, false);
          SetArrayElement(array, 1, c, false);
          for (let i = 0; i < (array.length | 0); i++) {
            total = total + EnsureNotNull(GetArrayElement(array, i, false)).Next(1) | 0;
          }
          return Math.imul(total, 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AccessorElement() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C : I
        {
            int value;
            public int N { get => value + 1; set => this.value = value * 2; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            C[] items = [a];
            int r = items[0].Next(2) * 10 + items[0].N;
            return r * 10 + a.N;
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
          value = 0;
          get_N() {
            return EnsureNotNull(this).value + 1 | 0;
          }
          set_N(value) {
            const value2 = Math.imul(value, 2);
            EnsureNotNull(this).value = value2 | 0;
          }
          Next(v) {
            const value2 = C.prototype.get_N.call(this) + v | 0;
            const value = value2;
            C.prototype.set_N.call(this, value2);
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.set_N(x);
          const array = CreateArray(null, 1, "Probe/C", null);
          SetArrayElement(array, 0, c, false);
          return Math.imul(Math.imul(EnsureNotNull(GetArrayElement(array, 0, false)).Next(2), 10) + EnsureNotNull(GetArrayElement(array, 0, false)).get_N() | 0, 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AccessorArrayRef() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C : I
        {
            int value;
            public int N { get => value + 1; set => this.value = value * 2; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            C[] items = [a];
            ref var b = ref items[0];
            int r = b.Next(3) + items[0].N;
            return r * 10 + a.N;
        }
        """,
        """
        import { CreateArray, GetArrayElement, GetArrayElementReference, SetArrayElement } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          value = 0;
          get_N() {
            return EnsureNotNull(this).value + 1 | 0;
          }
          set_N(value) {
            const value2 = Math.imul(value, 2);
            EnsureNotNull(this).value = value2 | 0;
          }
          Next(v) {
            const value2 = C.prototype.get_N.call(this) + v | 0;
            const value = value2;
            C.prototype.set_N.call(this, value2);
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.set_N(x);
          const array = CreateArray(null, 1, "Probe/C", null);
          SetArrayElement(array, 0, c, false);
          return Math.imul(EnsureNotNull(GetArrayElementReference(array, 0, false, "Probe/C").get()).Next(3) + EnsureNotNull(GetArrayElement(array, 0, false)).get_N() | 0, 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AccessorList() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C : I
        {
            int value;
            public int N { get => value + 1; set => this.value = value * 2; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            List<C> items = new()
            {
                a
            };
            int r = items[0].Next(2) * 10 + items[0].N;
            return r * 10 + a.N;
        }
        """,
        """
        import { Add, Create, GetItem } from "./bcl/ListT1Module.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          value = 0;
          get_N() {
            return EnsureNotNull(this).value + 1 | 0;
          }
          set_N(value) {
            const value2 = Math.imul(value, 2);
            EnsureNotNull(this).value = value2 | 0;
          }
          Next(v) {
            const value2 = C.prototype.get_N.call(this) + v | 0;
            const value = value2;
            C.prototype.set_N.call(this, value2);
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.set_N(x);
          const value2 = Create("System.Collections.Generic.List<Probe/C>", null);
          Add(value2, c);
          const value = value2;
          return Math.imul(Math.imul(EnsureNotNull(GetItem(value, 0)).Next(2), 10) + EnsureNotNull(GetItem(value, 0)).get_N() | 0, 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AccessorTuple() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C : I
        {
            int value;
            public int N { get => value + 1; set => this.value = value * 2; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            var b = (Item: a, Delta: 2);
            int r = b.Item.Next(b.Delta) * 10 + b.Item.N;
            return r * 10 + a.N;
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
          value = 0;
          get_N() {
            return EnsureNotNull(this).value + 1 | 0;
          }
          set_N(value) {
            const value2 = Math.imul(value, 2);
            EnsureNotNull(this).value = value2 | 0;
          }
          Next(v) {
            const value2 = C.prototype.get_N.call(this) + v | 0;
            const value = value2;
            C.prototype.set_N.call(this, value2);
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.set_N(x);
          const value = TupleCreate("System.ValueTuple<Probe/C, System.Int32>", 0, [c, 2]);
          const value3 = TupleGet(value, 1);
          const value2 = TupleGet(value, 2);
          return Math.imul(Math.imul(EnsureNotNull(value3).Next(value2), 10) + EnsureNotNull(TupleGet(value, 1)).get_N() | 0, 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AccessorIndexer() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C : I
        {
            int value;
            public int N { get => value + 1; set => this.value = value * 2; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = a[x++] += x;
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          value = 0;
          get_N() {
            return EnsureNotNull(this).value + 1 | 0;
          }
          set_N(value) {
            const value2 = Math.imul(value, 2);
            EnsureNotNull(this).value = value2 | 0;
          }
          get_Item(i) {
            return C.prototype.get_N.call(this) + i | 0;
          }
          set_Item(i, value) {
            C.prototype.set_N.call(this, value - i | 0);
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.set_N(x);
          const value = c;
          const value5 = x;
          x = value5 + 1 | 0;
          const value2 = value5;
          const value4 = value.get_Item(value2) + x | 0;
          const value3 = value4;
          value.set_Item(value2, value4);
          return Math.imul(value3, 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AccessorProperty() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C : I
        {
            int value;
            public int N { get => value + 1; set => this.value = value * 2; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = a.N++ + ++a.N;
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          value = 0;
          get_N() {
            return this.value + 1 | 0;
          }
          set_N(value) {
            const value2 = Math.imul(value, 2);
            this.value = value2 | 0;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.set_N(x);
          const value4 = c;
          const n = value4.get_N();
          value4.set_N(n + 1 | 0);
          const value = n;
          const value3 = c;
          const value2 = value3.get_N() + 1 | 0;
          value3.set_N(value2);
          return Math.imul(value + value2 | 0, 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AccessorArgumentOrder() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C : I
        {
            int value;
            public int N { get => value + 1; set => this.value = value * 2; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = a.Next(a.N++);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          value = 0;
          get_N() {
            return EnsureNotNull(this).value + 1 | 0;
          }
          set_N(value) {
            const value2 = Math.imul(value, 2);
            EnsureNotNull(this).value = value2 | 0;
          }
          Next(v) {
            const value2 = C.prototype.get_N.call(this) + v | 0;
            const value = value2;
            C.prototype.set_N.call(this, value2);
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.set_N(x);
          const value = c;
          const n = value.get_N();
          value.set_N(n + 1 | 0);
          return Math.imul(c.Next(n), 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AccessorReceiverReplacement() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C : I
        {
            int value;
            public int N { get => value + 1; set => this.value = value * 2; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = a.Next((a = new C { N = 7 }).N);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          value = 0;
          get_N() {
            return EnsureNotNull(this).value + 1 | 0;
          }
          set_N(value) {
            const value2 = Math.imul(value, 2);
            EnsureNotNull(this).value = value2 | 0;
          }
          Next(v) {
            const value2 = C.prototype.get_N.call(this) + v | 0;
            const value = value2;
            C.prototype.set_N.call(this, value2);
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.set_N(x);
          const c2 = C.$new();
          c2.set_N(7);
          const value2 = c2;
          const value = value2;
          const n = value2.get_N();
          return Math.imul(c.Next(n), 10) + value.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PrimaryDelegate() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C(int seed = 2) : I
        {
            public int N = seed;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            Func<int, int> b = a.Next;
            int r = b(1) * 10 + b(2);
            return r * 10 + a.N;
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
          static $new(seed) {
            const $o = new C;
            $o.$ctor(seed);
            return $o;
          }
          $ctor(seed) {
            this.N = seed | 0;
          }
          Next(v) {
            const value2 = this.N + v | 0;
            const value = value2;
            this.N = value2 | 0;
            return value;
          }
        }

        export function Run(x) {
          x = x | 0;
          const c = C.$new(2);
          c.N = x | 0;
          const callback = CreateDelegate(c, ($t, ...$a) => EnsureNotNull($t).Next(...$a), "[Example]Probe/C::Next|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          return Math.imul(Math.imul(callback(1), 10) + callback(2) | 0, 10) + c.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PrimaryClosure() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C(int seed = 2) : I
        {
            public int N = seed;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            Func<int, int> b = v => a.Next(v);
            int r = b(1) * 10 + b(2);
            return r * 10 + a.N;
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure2_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass2_0", "System.Object"], Probe$Closure2_0.prototype, null);
          }
          a = null;
          static $new() {
            const $o = new Probe$Closure2_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0(v) {
            return EnsureNotNull(EnsureNotNull(this).a).Next(v);
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          N = 0;
          static $new(seed) {
            const $o = new C;
            $o.$ctor(seed);
            return $o;
          }
          $ctor(seed) {
            this.N = seed | 0;
          }
          Next(v) {
            const value2 = this.N + v | 0;
            const value = value2;
            this.N = value2 | 0;
            return value;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure2_0.$new();
          const c = C.$new(2);
          c.N = x | 0;
          value.a = c;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure2_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass2_0::<Run>b__0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          return Math.imul(Math.imul(callback(1), 10) + callback(2) | 0, 10) + EnsureNotNull(value.a).N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PrimaryLocal() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C(int seed = 2) : I
        {
            public int N = seed;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int Call() => a.Next(x);
            int r = Call() + Call();
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure2_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass2_0", "System.ValueType", "System.Object"], Probe$Closure2_0.prototype, Probe$Closure2_0.$copy);
          }
          a = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure2_0;
            $c.a = $source.a;
            $c.x = $source.x;
            return $c;
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          N = 0;
          static $new(seed) {
            const $o = new C;
            $o.$ctor(seed);
            return $o;
          }
          $ctor(seed) {
            this.N = seed | 0;
          }
          Next(v) {
            const value2 = this.N + v | 0;
            const value = value2;
            this.N = value2 | 0;
            return value;
          }
        }

        export function Run(x) {
          x = x | 0;
          function Call(arg0) {
            const a = arg0.get().a;
            const x = arg0.get().x;
            return EnsureNotNull(a).Next(x);
          }
          let value = new Probe$Closure2_0;
          value.x = x | 0;
          const c = C.$new(2);
          const x2 = value.x;
          c.N = x2 | 0;
          value.a = c;
          return Math.imul(Call(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) + Call(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) | 0, 10) + EnsureNotNull(value.a).N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PrimaryForeach() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C(int seed = 2) : I
        {
            public int N = seed;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = 0;
            foreach (var b in new[]
            {
                a,
                a
            }

            )
                r += b.Next(1);
            return r * 10 + a.N;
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
          static $new(seed) {
            const $o = new C;
            $o.$ctor(seed);
            return $o;
          }
          $ctor(seed) {
            this.N = seed | 0;
          }
          Next(v) {
            const value2 = this.N + v | 0;
            const value = value2;
            this.N = value2 | 0;
            return value;
          }
        }

        export function Run(x) {
          x = x | 0;
          const c = C.$new(2);
          c.N = x | 0;
          let total = 0;
          const array = CreateArray(null, 2, "Probe/C", null);
          SetArrayElement(array, 0, c, false);
          SetArrayElement(array, 1, c, false);
          for (let i = 0; i < (array.length | 0); i++) {
            total = total + EnsureNotNull(GetArrayElement(array, i, false)).Next(1) | 0;
          }
          return Math.imul(total, 10) + c.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PrimaryElement() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C(int seed = 2) : I
        {
            public int N = seed;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            C[] items = [a];
            int r = items[0].Next(2) * 10 + items[0].N;
            return r * 10 + a.N;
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
          static $new(seed) {
            const $o = new C;
            $o.$ctor(seed);
            return $o;
          }
          $ctor(seed) {
            this.N = seed | 0;
          }
          Next(v) {
            const value2 = this.N + v | 0;
            const value = value2;
            this.N = value2 | 0;
            return value;
          }
        }

        export function Run(x) {
          x = x | 0;
          const c = C.$new(2);
          c.N = x | 0;
          const array = CreateArray(null, 1, "Probe/C", null);
          SetArrayElement(array, 0, c, false);
          return Math.imul(Math.imul(EnsureNotNull(GetArrayElement(array, 0, false)).Next(2), 10) + EnsureNotNull(GetArrayElement(array, 0, false)).N | 0, 10) + c.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PrimaryArrayRef() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C(int seed = 2) : I
        {
            public int N = seed;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            C[] items = [a];
            ref var b = ref items[0];
            int r = b.Next(3) + items[0].N;
            return r * 10 + a.N;
        }
        """,
        """
        import { CreateArray, GetArrayElement, GetArrayElementReference, SetArrayElement } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          N = 0;
          static $new(seed) {
            const $o = new C;
            $o.$ctor(seed);
            return $o;
          }
          $ctor(seed) {
            this.N = seed | 0;
          }
          Next(v) {
            const value2 = this.N + v | 0;
            const value = value2;
            this.N = value2 | 0;
            return value;
          }
        }

        export function Run(x) {
          x = x | 0;
          const c = C.$new(2);
          c.N = x | 0;
          const array = CreateArray(null, 1, "Probe/C", null);
          SetArrayElement(array, 0, c, false);
          return Math.imul(EnsureNotNull(GetArrayElementReference(array, 0, false, "Probe/C").get()).Next(3) + EnsureNotNull(GetArrayElement(array, 0, false)).N | 0, 10) + c.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PrimaryList() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C(int seed = 2) : I
        {
            public int N = seed;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            List<C> items = new()
            {
                a
            };
            int r = items[0].Next(2) * 10 + items[0].N;
            return r * 10 + a.N;
        }
        """,
        """
        import { Add, Create, GetItem } from "./bcl/ListT1Module.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          N = 0;
          static $new(seed) {
            const $o = new C;
            $o.$ctor(seed);
            return $o;
          }
          $ctor(seed) {
            this.N = seed | 0;
          }
          Next(v) {
            const value2 = this.N + v | 0;
            const value = value2;
            this.N = value2 | 0;
            return value;
          }
        }

        export function Run(x) {
          x = x | 0;
          const c = C.$new(2);
          c.N = x | 0;
          const value2 = Create("System.Collections.Generic.List<Probe/C>", null);
          Add(value2, c);
          const value = value2;
          return Math.imul(Math.imul(EnsureNotNull(GetItem(value, 0)).Next(2), 10) + EnsureNotNull(GetItem(value, 0)).N | 0, 10) + c.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PrimaryTuple() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C(int seed = 2) : I
        {
            public int N = seed;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            var b = (Item: a, Delta: 2);
            int r = b.Item.Next(b.Delta) * 10 + b.Item.N;
            return r * 10 + a.N;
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
          static $new(seed) {
            const $o = new C;
            $o.$ctor(seed);
            return $o;
          }
          $ctor(seed) {
            this.N = seed | 0;
          }
          Next(v) {
            const value2 = this.N + v | 0;
            const value = value2;
            this.N = value2 | 0;
            return value;
          }
        }

        export function Run(x) {
          x = x | 0;
          const c = C.$new(2);
          c.N = x | 0;
          const value = TupleCreate("System.ValueTuple<Probe/C, System.Int32>", 0, [c, 2]);
          const value3 = TupleGet(value, 1);
          const value2 = TupleGet(value, 2);
          return Math.imul(Math.imul(EnsureNotNull(value3).Next(value2), 10) + EnsureNotNull(TupleGet(value, 1)).N | 0, 10) + c.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PrimaryIndexer() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C(int seed = 2) : I
        {
            public int N = seed;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = a[x++] += x;
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          N = 0;
          static $new(seed) {
            const $o = new C;
            $o.$ctor(seed);
            return $o;
          }
          $ctor(seed) {
            this.N = seed | 0;
          }
          get_Item(i) {
            return this.N + i | 0;
          }
          set_Item(i, value) {
            const value2 = value - i | 0;
            this.N = value2 | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const c = C.$new(2);
          c.N = x | 0;
          const value = c;
          const value5 = x;
          x = value5 + 1 | 0;
          const value2 = value5;
          const value4 = value.get_Item(value2) + x | 0;
          const value3 = value4;
          value.set_Item(value2, value4);
          return Math.imul(value3, 10) + c.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PrimaryProperty() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C(int seed = 2) : I
        {
            public int N = seed;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = a.N++ + ++a.N;
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          N = 0;
          static $new(seed) {
            const $o = new C;
            $o.$ctor(seed);
            return $o;
          }
          $ctor(seed) {
            this.N = seed | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const c = C.$new(2);
          c.N = x | 0;
          const value4 = c;
          const n = value4.N;
          value4.N = n + 1 | 0;
          const value = n;
          const value3 = c;
          const value2 = value3.N + 1 | 0;
          value3.N = value2 | 0;
          return Math.imul(value + value2 | 0, 10) + c.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PrimaryArgumentOrder() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C(int seed = 2) : I
        {
            public int N = seed;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = a.Next(a.N++);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          N = 0;
          static $new(seed) {
            const $o = new C;
            $o.$ctor(seed);
            return $o;
          }
          $ctor(seed) {
            this.N = seed | 0;
          }
          Next(v) {
            const value2 = this.N + v | 0;
            const value = value2;
            this.N = value2 | 0;
            return value;
          }
        }

        export function Run(x) {
          x = x | 0;
          const c = C.$new(2);
          c.N = x | 0;
          const value = c;
          const n = value.N;
          value.N = n + 1 | 0;
          return Math.imul(c.Next(n), 10) + c.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PrimaryReceiverReplacement() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C(int seed = 2) : I
        {
            public int N = seed;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = a.Next((a = new C { N = 7 }).N);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          N = 0;
          static $new(seed) {
            const $o = new C;
            $o.$ctor(seed);
            return $o;
          }
          $ctor(seed) {
            this.N = seed | 0;
          }
          Next(v) {
            const value2 = this.N + v | 0;
            const value = value2;
            this.N = value2 | 0;
            return value;
          }
        }

        export function Run(x) {
          x = x | 0;
          const c = C.$new(2);
          c.N = x | 0;
          const c2 = C.$new(2);
          c2.N = 7;
          const value2 = c2;
          const value = value2;
          const n = value2.N;
          return Math.imul(c.Next(n), 10) + value.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task VirtualDelegate() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C : I
        {
            public virtual int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            Func<int, int> b = a.Next;
            int r = b(1) * 10 + b(2);
            return r * 10 + a.N;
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
          $backing$N = 0;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          Next(v) {
            const value2 = this.get_N() + v | 0;
            const value = value2;
            this.set_N(value2);
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.set_N(x);
          const callback = CreateDelegate(c, ($t, ...$a) => EnsureNotNull($t).Next(...$a), "[Example]Probe/C::Next|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          return Math.imul(Math.imul(callback(1), 10) + callback(2) | 0, 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task VirtualClosure() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C : I
        {
            public virtual int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            Func<int, int> b = v => a.Next(v);
            int r = b(1) * 10 + b(2);
            return r * 10 + a.N;
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure2_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass2_0", "System.Object"], Probe$Closure2_0.prototype, null);
          }
          a = null;
          static $new() {
            const $o = new Probe$Closure2_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0(v) {
            return EnsureNotNull(EnsureNotNull(this).a).Next(v);
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          Next(v) {
            const value2 = this.get_N() + v | 0;
            const value = value2;
            this.set_N(value2);
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure2_0.$new();
          const c = C.$new();
          c.set_N(x);
          value.a = c;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure2_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass2_0::<Run>b__0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          return Math.imul(Math.imul(callback(1), 10) + callback(2) | 0, 10) + EnsureNotNull(value.a).get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task VirtualLocal() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C : I
        {
            public virtual int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int Call() => a.Next(x);
            int r = Call() + Call();
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure2_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass2_0", "System.ValueType", "System.Object"], Probe$Closure2_0.prototype, Probe$Closure2_0.$copy);
          }
          a = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure2_0;
            $c.a = $source.a;
            $c.x = $source.x;
            return $c;
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          Next(v) {
            const value2 = this.get_N() + v | 0;
            const value = value2;
            this.set_N(value2);
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          function Call(arg0) {
            const a = arg0.get().a;
            const x = arg0.get().x;
            return EnsureNotNull(a).Next(x);
          }
          let value = new Probe$Closure2_0;
          value.x = x | 0;
          const c = C.$new();
          const x2 = value.x;
          c.set_N(x2);
          value.a = c;
          return Math.imul(Call(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) + Call(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) | 0, 10) + EnsureNotNull(value.a).get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task VirtualForeach() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C : I
        {
            public virtual int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = 0;
            foreach (var b in new[]
            {
                a,
                a
            }

            )
                r += b.Next(1);
            return r * 10 + a.N;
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
          $backing$N = 0;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          Next(v) {
            const value2 = this.get_N() + v | 0;
            const value = value2;
            this.set_N(value2);
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.set_N(x);
          let total = 0;
          const array = CreateArray(null, 2, "Probe/C", null);
          SetArrayElement(array, 0, c, false);
          SetArrayElement(array, 1, c, false);
          for (let i = 0; i < (array.length | 0); i++) {
            total = total + EnsureNotNull(GetArrayElement(array, i, false)).Next(1) | 0;
          }
          return Math.imul(total, 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task VirtualElement() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C : I
        {
            public virtual int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            C[] items = [a];
            int r = items[0].Next(2) * 10 + items[0].N;
            return r * 10 + a.N;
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
          $backing$N = 0;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          Next(v) {
            const value2 = this.get_N() + v | 0;
            const value = value2;
            this.set_N(value2);
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.set_N(x);
          const array = CreateArray(null, 1, "Probe/C", null);
          SetArrayElement(array, 0, c, false);
          return Math.imul(Math.imul(EnsureNotNull(GetArrayElement(array, 0, false)).Next(2), 10) + EnsureNotNull(GetArrayElement(array, 0, false)).get_N() | 0, 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task VirtualArrayRef() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C : I
        {
            public virtual int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            C[] items = [a];
            ref var b = ref items[0];
            int r = b.Next(3) + items[0].N;
            return r * 10 + a.N;
        }
        """,
        """
        import { CreateArray, GetArrayElement, GetArrayElementReference, SetArrayElement } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          Next(v) {
            const value2 = this.get_N() + v | 0;
            const value = value2;
            this.set_N(value2);
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.set_N(x);
          const array = CreateArray(null, 1, "Probe/C", null);
          SetArrayElement(array, 0, c, false);
          return Math.imul(EnsureNotNull(GetArrayElementReference(array, 0, false, "Probe/C").get()).Next(3) + EnsureNotNull(GetArrayElement(array, 0, false)).get_N() | 0, 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task VirtualList() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C : I
        {
            public virtual int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            List<C> items = new()
            {
                a
            };
            int r = items[0].Next(2) * 10 + items[0].N;
            return r * 10 + a.N;
        }
        """,
        """
        import { Add, Create, GetItem } from "./bcl/ListT1Module.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          Next(v) {
            const value2 = this.get_N() + v | 0;
            const value = value2;
            this.set_N(value2);
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.set_N(x);
          const value2 = Create("System.Collections.Generic.List<Probe/C>", null);
          Add(value2, c);
          const value = value2;
          return Math.imul(Math.imul(EnsureNotNull(GetItem(value, 0)).Next(2), 10) + EnsureNotNull(GetItem(value, 0)).get_N() | 0, 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task VirtualTuple() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C : I
        {
            public virtual int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            var b = (Item: a, Delta: 2);
            int r = b.Item.Next(b.Delta) * 10 + b.Item.N;
            return r * 10 + a.N;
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
          $backing$N = 0;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          Next(v) {
            const value2 = this.get_N() + v | 0;
            const value = value2;
            this.set_N(value2);
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.set_N(x);
          const value = TupleCreate("System.ValueTuple<Probe/C, System.Int32>", 0, [c, 2]);
          const value3 = TupleGet(value, 1);
          const value2 = TupleGet(value, 2);
          return Math.imul(Math.imul(EnsureNotNull(value3).Next(value2), 10) + EnsureNotNull(TupleGet(value, 1)).get_N() | 0, 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task VirtualIndexer() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C : I
        {
            public virtual int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = a[x++] += x;
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          get_Item(i) {
            return this.get_N() + i | 0;
          }
          set_Item(i, value) {
            const value2 = value - i | 0;
            this.set_N(value2);
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.set_N(x);
          const value = c;
          const value5 = x;
          x = value5 + 1 | 0;
          const value2 = value5;
          const value4 = value.get_Item(value2) + x | 0;
          const value3 = value4;
          value.set_Item(value2, value4);
          return Math.imul(value3, 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task VirtualProperty() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C : I
        {
            public virtual int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = a.N++ + ++a.N;
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.set_N(x);
          const value4 = c;
          const n = value4.get_N();
          value4.set_N(n + 1 | 0);
          const value = n;
          const value3 = c;
          const value2 = value3.get_N() + 1 | 0;
          value3.set_N(value2);
          return Math.imul(value + value2 | 0, 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task VirtualArgumentOrder() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C : I
        {
            public virtual int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = a.Next(a.N++);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          Next(v) {
            const value2 = this.get_N() + v | 0;
            const value = value2;
            this.set_N(value2);
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.set_N(x);
          const value = c;
          const n = value.get_N();
          value.set_N(n + 1 | 0);
          return Math.imul(c.Next(n), 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task VirtualReceiverReplacement() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C : I
        {
            public virtual int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = a.Next((a = new C { N = 7 }).N);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          Next(v) {
            const value2 = this.get_N() + v | 0;
            const value = value2;
            this.set_N(value2);
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.set_N(x);
          const c2 = C.$new();
          c2.set_N(7);
          const value2 = c2;
          const value = value2;
          const n = value2.get_N();
          return Math.imul(c.Next(n), 10) + value.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task GenericDelegate() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C<T> : I
        {
            public int N;
            public T Data;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C<int>
            {
                N = x
            };
            Func<int, int> b = a.Next;
            int r = b(1) * 10 + b(2);
            return r * 10 + a.N;
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C<System.Int32>", "Probe/I", "System.Object"], C.prototype, null, "Probe/C<int32>");
          }
          Data = 0;
          N = 0;
          Next(v) {
            const value2 = this.N + v | 0;
            const value = value2;
            this.N = value2 | 0;
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.N = x | 0;
          const callback = CreateDelegate(c, ($t, ...$a) => EnsureNotNull($t).Next(...$a), "[Example]Probe/C`1::Next|32/0/1/int32<int32>|<int32>", "System.Func<System.Int32, System.Int32>", 2, 1);
          return Math.imul(Math.imul(callback(1), 10) + callback(2) | 0, 10) + c.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task GenericClosure() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C<T> : I
        {
            public int N;
            public T Data;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C<int>
            {
                N = x
            };
            Func<int, int> b = v => a.Next(v);
            int r = b(1) * 10 + b(2);
            return r * 10 + a.N;
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure2_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass2_0", "System.Object"], Probe$Closure2_0.prototype, null);
          }
          a = null;
          static $new() {
            const $o = new Probe$Closure2_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0(v) {
            return EnsureNotNull(EnsureNotNull(this).a).Next(v);
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C<System.Int32>", "Probe/I", "System.Object"], C.prototype, null, "Probe/C<int32>");
          }
          Data = 0;
          N = 0;
          Next(v) {
            const value2 = this.N + v | 0;
            const value = value2;
            this.N = value2 | 0;
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure2_0.$new();
          const c = C.$new();
          c.N = x | 0;
          value.a = c;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure2_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass2_0::<Run>b__0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          return Math.imul(Math.imul(callback(1), 10) + callback(2) | 0, 10) + EnsureNotNull(value.a).N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task GenericLocal() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C<T> : I
        {
            public int N;
            public T Data;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C<int>
            {
                N = x
            };
            int Call() => a.Next(x);
            int r = Call() + Call();
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure2_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass2_0", "System.ValueType", "System.Object"], Probe$Closure2_0.prototype, Probe$Closure2_0.$copy);
          }
          a = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure2_0;
            $c.a = $source.a;
            $c.x = $source.x;
            return $c;
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C<System.Int32>", "Probe/I", "System.Object"], C.prototype, null, "Probe/C<int32>");
          }
          Data = 0;
          N = 0;
          Next(v) {
            const value2 = this.N + v | 0;
            const value = value2;
            this.N = value2 | 0;
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          function Call(arg0) {
            const a = arg0.get().a;
            const x = arg0.get().x;
            return EnsureNotNull(a).Next(x);
          }
          let value = new Probe$Closure2_0;
          value.x = x | 0;
          const c = C.$new();
          const x2 = value.x;
          c.N = x2 | 0;
          value.a = c;
          return Math.imul(Call(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) + Call(CreateReference(() => value, $v => {
            value = Clone($v, value);
          })) | 0, 10) + EnsureNotNull(value.a).N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task GenericForeach() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C<T> : I
        {
            public int N;
            public T Data;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C<int>
            {
                N = x
            };
            int r = 0;
            foreach (var b in new[]
            {
                a,
                a
            }

            )
                r += b.Next(1);
            return r * 10 + a.N;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C<System.Int32>", "Probe/I", "System.Object"], C.prototype, null, "Probe/C<int32>");
          }
          Data = 0;
          N = 0;
          Next(v) {
            const value2 = this.N + v | 0;
            const value = value2;
            this.N = value2 | 0;
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.N = x | 0;
          let total = 0;
          const array = CreateArray(null, 2, "Probe/C<System.Int32>", null);
          SetArrayElement(array, 0, c, false);
          SetArrayElement(array, 1, c, false);
          for (let i = 0; i < (array.length | 0); i++) {
            total = total + EnsureNotNull(GetArrayElement(array, i, false)).Next(1) | 0;
          }
          return Math.imul(total, 10) + c.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task GenericElement() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C<T> : I
        {
            public int N;
            public T Data;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C<int>
            {
                N = x
            };
            C<int>[] items = [a];
            int r = items[0].Next(2) * 10 + items[0].N;
            return r * 10 + a.N;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C<System.Int32>", "Probe/I", "System.Object"], C.prototype, null, "Probe/C<int32>");
          }
          Data = 0;
          N = 0;
          Next(v) {
            const value2 = this.N + v | 0;
            const value = value2;
            this.N = value2 | 0;
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.N = x | 0;
          const array = CreateArray(null, 1, "Probe/C<System.Int32>", null);
          SetArrayElement(array, 0, c, false);
          return Math.imul(Math.imul(EnsureNotNull(GetArrayElement(array, 0, false)).Next(2), 10) + EnsureNotNull(GetArrayElement(array, 0, false)).N | 0, 10) + c.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task GenericArrayRef() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C<T> : I
        {
            public int N;
            public T Data;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C<int>
            {
                N = x
            };
            C<int>[] items = [a];
            ref var b = ref items[0];
            int r = b.Next(3) + items[0].N;
            return r * 10 + a.N;
        }
        """,
        """
        import { CreateArray, GetArrayElement, GetArrayElementReference, SetArrayElement } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C<System.Int32>", "Probe/I", "System.Object"], C.prototype, null, "Probe/C<int32>");
          }
          Data = 0;
          N = 0;
          Next(v) {
            const value2 = this.N + v | 0;
            const value = value2;
            this.N = value2 | 0;
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.N = x | 0;
          const array = CreateArray(null, 1, "Probe/C<System.Int32>", null);
          SetArrayElement(array, 0, c, false);
          return Math.imul(EnsureNotNull(GetArrayElementReference(array, 0, false, "Probe/C<System.Int32>").get()).Next(3) + EnsureNotNull(GetArrayElement(array, 0, false)).N | 0, 10) + c.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task GenericList() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C<T> : I
        {
            public int N;
            public T Data;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C<int>
            {
                N = x
            };
            List<C<int>> items = new()
            {
                a
            };
            int r = items[0].Next(2) * 10 + items[0].N;
            return r * 10 + a.N;
        }
        """,
        """
        import { Add, Create, GetItem } from "./bcl/ListT1Module.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C<System.Int32>", "Probe/I", "System.Object"], C.prototype, null, "Probe/C<int32>");
          }
          Data = 0;
          N = 0;
          Next(v) {
            const value2 = this.N + v | 0;
            const value = value2;
            this.N = value2 | 0;
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.N = x | 0;
          const value2 = Create("System.Collections.Generic.List<Probe/C<System.Int32>>", null);
          Add(value2, c);
          const value = value2;
          return Math.imul(Math.imul(EnsureNotNull(GetItem(value, 0)).Next(2), 10) + EnsureNotNull(GetItem(value, 0)).N | 0, 10) + c.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task GenericTuple() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C<T> : I
        {
            public int N;
            public T Data;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C<int>
            {
                N = x
            };
            var b = (Item: a, Delta: 2);
            int r = b.Item.Next(b.Delta) * 10 + b.Item.N;
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C<System.Int32>", "Probe/I", "System.Object"], C.prototype, null, "Probe/C<int32>");
          }
          Data = 0;
          N = 0;
          Next(v) {
            const value2 = this.N + v | 0;
            const value = value2;
            this.N = value2 | 0;
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.N = x | 0;
          const value = TupleCreate("System.ValueTuple<Probe/C<System.Int32>, System.Int32>", 0, [c, 2]);
          const value3 = TupleGet(value, 1);
          const value2 = TupleGet(value, 2);
          return Math.imul(Math.imul(EnsureNotNull(value3).Next(value2), 10) + EnsureNotNull(TupleGet(value, 1)).N | 0, 10) + c.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task GenericIndexer() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C<T> : I
        {
            public int N;
            public T Data;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C<int>
            {
                N = x
            };
            int r = a[x++] += x;
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C<System.Int32>", "Probe/I", "System.Object"], C.prototype, null, "Probe/C<int32>");
          }
          Data = 0;
          N = 0;
          get_Item(i) {
            return this.N + i | 0;
          }
          set_Item(i, value) {
            const value2 = value - i | 0;
            this.N = value2 | 0;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.N = x | 0;
          const value = c;
          const value5 = x;
          x = value5 + 1 | 0;
          const value2 = value5;
          const value4 = value.get_Item(value2) + x | 0;
          const value3 = value4;
          value.set_Item(value2, value4);
          return Math.imul(value3, 10) + c.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task GenericProperty() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C<T> : I
        {
            public int N;
            public T Data;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C<int>
            {
                N = x
            };
            int r = a.N++ + ++a.N;
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C<System.Int32>", "Probe/I", "System.Object"], C.prototype, null, "Probe/C<int32>");
          }
          Data = 0;
          N = 0;
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.N = x | 0;
          const value4 = c;
          const n = value4.N;
          value4.N = n + 1 | 0;
          const value = n;
          const value3 = c;
          const value2 = value3.N + 1 | 0;
          value3.N = value2 | 0;
          return Math.imul(value + value2 | 0, 10) + c.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task GenericArgumentOrder() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C<T> : I
        {
            public int N;
            public T Data;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C<int>
            {
                N = x
            };
            int r = a.Next(a.N++);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C<System.Int32>", "Probe/I", "System.Object"], C.prototype, null, "Probe/C<int32>");
          }
          Data = 0;
          N = 0;
          Next(v) {
            const value2 = this.N + v | 0;
            const value = value2;
            this.N = value2 | 0;
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.N = x | 0;
          const value = c;
          const n = value.N;
          value.N = n + 1 | 0;
          return Math.imul(c.Next(n), 10) + c.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task GenericReceiverReplacement() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C<T> : I
        {
            public int N;
            public T Data;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C<int>
            {
                N = x
            };
            int r = a.Next((a = new C<int> { N = 7 }).N);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C<System.Int32>", "Probe/I", "System.Object"], C.prototype, null, "Probe/C<int32>");
          }
          Data = 0;
          N = 0;
          Next(v) {
            const value2 = this.N + v | 0;
            const value = value2;
            this.N = value2 | 0;
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.N = x | 0;
          const c2 = C.$new();
          c2.N = 7;
          const value2 = c2;
          const value = value2;
          const n = value2.N;
          return Math.imul(c.Next(n), 10) + value.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);
}
