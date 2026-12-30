using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax;

public sealed class DeclarationFormsTests : SyntaxTest
{
    [Fact]
    public Task QualifiedAlias() => Check(
        """
        public static int Run(int x) => global::System.Math.Abs(x);
        """,
        """
        import { CreateException } from "./bcl/ExceptionModule.js";
        import { NegationOverflow } from "./bcl/SRModule.js";

        class Math {
          static Abs$816af3d95a8bf233(value) {
            if (!((value | 0) >= 0)) {
              value = -value | 0;
              if (!((value | 0) >= 0)) {
                Math.ThrowNegateTwosCompOverflow();
              }
            }
            return value;
          }
          static ThrowNegateTwosCompOverflow() {
            const value = NegationOverflow();
            throw CreateException(["System.OverflowException", "System.ArithmeticException", "System.SystemException", "System.Exception", "System.Object"], value ?? "Arithmetic operation resulted in an overflow.", null, null);
          }
        }

        export function Run(x) {
          x = x | 0;
          return Math.Abs$816af3d95a8bf233(x);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ClassConstraint() => Check(
        """
        static int Get<T>(T obj)
            where T : class => obj == null ? 0 : 1;

        public static int Run(int x) => Get<string>(x < 0 ? null : "x");
        """,
        """
        function Get(obj) {
          return (obj ?? null) !== null ? 1 : 0;
        }
        export function Run(x) {
          x = x | 0;
          return Get(x >= 0 ? "x" : null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task Delegate() => Check(
        """
        delegate int F(int n);

        public static int Run(int x)
        {
            F f = n => x + n;
            return f(2);
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure1_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass1_0", "System.Object"], Probe$Closure1_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure1_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0(n) {
            return EnsureNotNull(this).x + n | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure1_0.$new();
          value.x = x | 0;
          return CreateDelegate(value, ($t, ...$a) => Probe$Closure1_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass1_0::<Run>b__0|32/0/1/int32<int32>|", "Probe/F", 2, 1)(2);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FinalizerDeclaration() => Check(
        """
        sealed class Lease
        {
            public int N;
            ~Lease()
            {
                N = 0;
            }
        }

        public static int Run(int x) => new Lease
        {
            N = x
        }.N;
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.Object"], Lease.prototype, null);
          }
          N = 0;
          static $new() {
            const $o = new Lease;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const lease = Lease.$new();
          lease.N = x | 0;
          return lease.N;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task EmptyBody() => Check(
        """
        public static int Run(int x)
        {
            int i = 0;
            while (i++ < x)
                ;
            return i;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let value;
          let total = 0;
          do {
            value = total;
            total = value + 1 | 0;
          } while ((value | 0) < x);
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ExtensionBlock() => Check(
        """
        extension(int n)
        {
            private int Double() => n * 2;
        }

        public static int Run(int x) => x.Double();
        """,
        """
        function Double(n) {
          return Math.imul(n, 2);
        }
        export function Run(x) {
          x = x | 0;
          return Double(x);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FieldKeyword() => Check(
        """
        sealed class Box
        {
            public int N { get; set => field = value + 2; }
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
            const value2 = value + 2 | 0;
            this.$backing$N = value2 | 0;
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
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task IndirectCall() => Check(
        """
        static int Next(int n) => n + 1;

        public static unsafe int Run(int x)
        {
            delegate*<int, int> f = &Next;
            return f(x);
        }
        """,
        """
        import { ResolveFunctionPointer } from "./bcl/MemoryModule.js";

        function Next(n) {
          return n + 1 | 0;
        }
        export function Run(x) {
          x = x | 0;
          return ResolveFunctionPointer({
            fn: Next,
            arity: 1,
            key: "[Example]Probe::Next|0/0/1/int32<int32>|"
          })(x);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FunctionPointerSize() => Check(
        """
        public static unsafe int Run(int x) => x + sizeof(delegate*<int, int> );
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x + 8 | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NullForgiving() => Check(
        """
        public static int Run(int x)
        {
            string? s = x == 0 ? null : "abc";
            return s == null ? 5 : s!.Length;
        }
        """,
        """
        import { NullableRead } from "./bcl/NullableModule.js";
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          const result = x ? "abc" : null;
          return ($nullExit => {
            try {
              return _108a0cebdc4430d6(NullableRead(result, false, false, false, $nullExit));
            } catch ($nullError) {
              if ($nullError === $nullExit) {
                return null;
              }
              throw $nullError;
            }
          })({}) ?? 5;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TypeOf() => Check(
        """
        public static bool Run(int x) => (x < 0 ? typeof(string) : typeof(int)) == typeof(int);
        """,
        """
        import { TypeHandle } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          return (x >= 0 ? TypeHandle("System.Int32") : TypeHandle("System.String")) === TypeHandle("System.Int32");
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task UnaryPlus() => Check(
        """
        public static int Run(int x) => +x + (+x);
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task UncheckedBlock() => Check(
        """
        public static int Run(int x)
        {
            unchecked
            {
                int n = x + 1;
                return n * 2;
            }
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return Math.imul(x + 1 | 0, 2);
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task Union() => Check(
        """
        public readonly union Choice(int, string);

        public static int Run(int x)
        {
            Choice a = x;
            return a.Value is int n ? n : 0;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Box, IsInstance, UnboxAny } from "./bcl/RuntimeModule.js";

        class Choice {
          constructor() {
            RegisterType(this, ["Probe/Choice", "System.Runtime.CompilerServices.IUnion", "System.ValueType", "System.Object"], Choice.prototype, Choice.$copy);
          }
          $backing$Value = null;
          static $copy($source, $c) {
            $c ??= new Choice;
            $c.$backing$Value = $source.$backing$Value;
            return $c;
          }
          get_Value() {
            return this.$backing$Value;
          }
          static $new$fef4babf65c6f40b(value) {
            const $o = new Choice;
            $o.$ctor$fef4babf65c6f40b(value);
            return $o;
          }
          $ctor$fef4babf65c6f40b(value) {
            this.$backing$Value = Box("System.Int32", value, true);
          }
        }

        export function Run(x) {
          x = x | 0;
          let choice = new Choice;
          choice.$ctor$fef4babf65c6f40b(x);
          const value = choice.get_Value();
          return IsInstance(value, "System.Int32") === null ? 0 : UnboxAny(value, "System.Int32", true);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NewConstraintFactory() => Check(
        """
        static int Get<T>(T n)
            where T : class, new() => n == null ? 0 : 1;

        public static int Run(int x) => Get(x == 0 ? null : new object ());
        """,
        """
        import { CreateObject } from "./bcl/RuntimeModule.js";

        function Get(n) {
          return (n ?? null) !== null ? 1 : 0;
        }
        export function Run(x) {
          x = x | 0;
          return Get(x ? CreateObject() : null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task GenericDelegate() => Check(
        """
        delegate T Map<T>(T n);

        public static int Run(int x)
        {
            Map<int> m = static n => n + 1;
            return m(x);
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Probe$Lambdas {
          constructor() {
            RegisterType(this, ["Probe/<>c", "System.Object"], Probe$Lambdas.prototype, null);
          }
          static $callback1_0 = null;
          static $singleton = null;
          static {
            Probe$Lambdas.$singleton = Probe$Lambdas.$new();
          }
          static $new() {
            const $o = new Probe$Lambdas;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$1_0(n) {
            return n + 1 | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          return (Probe$Lambdas.$callback1_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$1_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__1_0|32/0/1/int32<int32>|", "Probe/Map<System.Int32>", 2, 1))(x);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RefDelegate() => Check(
        """
        delegate void Change(ref int n);

        public static int Run(int x)
        {
            Change f = static (ref int n) => n++;
            f(ref x);
            return x;
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";

        class Probe$Lambdas {
          constructor() {
            RegisterType(this, ["Probe/<>c", "System.Object"], Probe$Lambdas.prototype, null);
          }
          static $callback1_0 = null;
          static $singleton = null;
          static {
            Probe$Lambdas.$singleton = Probe$Lambdas.$new();
          }
          static $new() {
            const $o = new Probe$Lambdas;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$1_0(n) {
            const value = n.get();
            n.set(value + 1 | 0);
          }
        }

        export function Run(x) {
          x = x | 0;
          const callback = Probe$Lambdas.$callback1_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$1_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__1_0|32/0/1/void<int32&>|", "Probe/Change", 2, 1);
          const reference = CreateReference(() => x, $v => {
            x = $v | 0;
          });
          callback(reference);
          return x;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PartialMethods() => Check(
        """
        partial class C
        {
            public partial int Get(int n);
        }

        partial class C
        {
            public partial int Get(int n) => n + 1;
        }

        public static int Run(int x) => new C().Get(x);
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          Get(n) {
            return n + 1 | 0;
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
          return C.$new().Get(x);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PartialProperties() => Check(
        """
        partial class C
        {
            public partial int N { get; set; }
        }

        partial class C
        {
            public partial int N { get => field; set => field = value * 2; }
        }

        public static int Run(int x) => new C
        {
            N = x
        }.N;
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            const value2 = Math.imul(value, 2);
            this.$backing$N = value2 | 0;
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
          return c.get_N();
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PartialConstructor() => Check(
        """
        partial class C
        {
            public partial C(int n);
            public int N;
        }

        partial class C
        {
            public partial C(int n)
            {
                N = n;
            }
        }

        public static int Run(int x) => new C(x).N;
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          N = 0;
          static $new(n) {
            const $o = new C;
            $o.$ctor(n);
            return $o;
          }
          $ctor(n) {
            this.N = n | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          return C.$new(x).N;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RefStruct() => Check(
        """
        ref struct Window
        {
            Span<int> items;
            public Window(Span<int> s)
            {
                items = s;
            }

            public int First => items[0];
        }

        public static int Run(int x)
        {
            Span<int> data = stackalloc int[]
            {
                x,
                1
            };
            return new Window(data).First;
        }
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateEmptySpan, GetSpanItemReference } from "./bcl/SpanModule.js";

        class Window {
          constructor() {
            RegisterType(this, ["Probe/Window", "System.ValueType", "System.Object"], Window.prototype, Window.$copy);
          }
          items = CreateEmptySpan();
          static $copy($source, $c) {
            $c ??= new Window;
            $c.items = $source.items;
            return $c;
          }
          static $new(s) {
            const $o = new Window;
            $o.$ctor(s);
            return $o;
          }
          $ctor(s) {
            this.items = s;
          }
          get_First() {
            return GetSpanItemReference(this.items, 0).get();
          }
        }

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value = LocAlloc(8);
            MemoryStore(value, x, 4, "Int32");
            MemoryStore(value + 4, 1, 4, "Int32");
            let window = Window.$new(SpanFromPointer(value, 2, 4, "Int32", Int32Array));
            return window.get_First();
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ScopedParameter() => Check(
        """
        static int Read(scoped ReadOnlySpan<int> s) => s[0];

        public static int Run(int x) => Read(stackalloc int[] { x, 2 });
        """,
        """
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { GetSpanItemReference } from "./bcl/SpanModule.js";

        function Read(s) {
          return GetSpanItemReference(s, 0).get();
        }
        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value = LocAlloc(8);
            MemoryStore(value, x, 4, "Int32");
            MemoryStore(value + 4, 2, 4, "Int32");
            return Read(SpanFromPointer(value, 2, 4, "Int32", Int32Array));
          } finally {
            MemoryRelease($memoryMark);
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RefField() => Check(
        """
        ref struct Slot
        {
            public ref int N;
            public Slot(ref int n)
            {
                N = ref n;
            }
        }

        public static int Run(int x)
        {
            Slot s = new(ref x);
            s.N++;
            return x;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";

        class Slot {
          constructor() {
            RegisterType(this, ["Probe/Slot", "System.ValueType", "System.Object"], Slot.prototype, Slot.$copy);
          }
          N = null;
          static $copy($source, $c) {
            $c ??= new Slot;
            $c.N = $source.N;
            return $c;
          }
          static $new(n) {
            const $o = new Slot;
            $o.$ctor(n);
            return $o;
          }
          $ctor(n) {
            this.N = n;
          }
        }

        export function Run(x) {
          x = x | 0;
          let slot = Slot.$new(CreateReference(() => x, $v => {
            x = $v | 0;
          }));
          const n = slot.N;
          const value = n.get();
          n.set(value + 1 | 0);
          return x;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ParamsSpan() => Check(
        """
        static int First(params ReadOnlySpan<int> values) => values[0];

        public static int Run(int x) => First(x, 1, 2);
        """,
        """
        import { CreateInlineArray, GetInlineArrayElementReference, GetSpanItemReference, InlineArrayAsReadOnlySpan } from "./bcl/SpanModule.js";

        function First(values) {
          return GetSpanItemReference(values, 0).get();
        }
        export function Run(x) {
          x = x | 0;
          let value = CreateInlineArray(3, 0, false);
          GetInlineArrayElementReference(value, 0).set(x | 0);
          GetInlineArrayElementReference(value, 1).set(1);
          GetInlineArrayElementReference(value, 2).set(2);
          return First(InlineArrayAsReadOnlySpan(value, 3));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FirstClassSpan() => Check(
        """
        static int Length(ReadOnlySpan<int> values) => values.Length;

        public static int Run(int x)
        {
            int[] a = [x, 1];
            return Length(a) + x;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetSpanLength, SpanFromArray } from "./bcl/SpanModule.js";

        function Length(values) {
          return GetSpanLength(values);
        }
        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Int32Array, 2, "System.Int32", null);
          array[0] = x;
          array[1] = 1;
          return Length(SpanFromArray(array)) + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task UnmanagedConstraint() => Check(
        """
        static unsafe int Width<T>()
            where T : unmanaged => sizeof(T);

        public static int Run(int x) => x + Width<int>();
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x + Width() | 0;
        }
        function Width() {
          return 4;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AliasType() => Check(
        """
        public static int Run(int x)
        {
            System.Int32 n = x;
            return n + 1;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x + 1 | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NativeInteger() => Check(
        """
        public static int Run(int x)
        {
            nint a = x;
            nuint b = (nuint)a;
            return (int)(b >> 1);
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return Number(BigInt.asIntN(32, BigInt.asUintN(64, BigInt(x)) >> BigInt(1 & 63)));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);
}
