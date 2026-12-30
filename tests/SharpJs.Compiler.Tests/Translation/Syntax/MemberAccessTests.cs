using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax;

public sealed class MemberAccessTests : SyntaxTest
{
    [Fact]
    public Task PropertyUpdate() => Check(
        """
        sealed class Box
        {
            public int Value { get; set; }
        }

        public static int Run(int x)
        {
            var b = new Box
            {
                Value = x
            };
            int old = b.Value++;
            return old * 10 + b.Value;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.Object"], Box.prototype, null);
          }
          $backing$Value = 0;
          get_Value() {
            return this.$backing$Value;
          }
          set_Value(value) {
            this.$backing$Value = value | 0;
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
          box.set_Value(x);
          const value2 = box;
          const value = value2.get_Value();
          value2.set_Value(value + 1 | 0);
          return Math.imul(value, 10) + box.get_Value() | 0;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task CustomAccessor() => Check(
        """
        sealed class Box
        {
            int n;
            public int Value { get => n + 1; set => n = value * 2; }
        }

        public static int Run(int x)
        {
            var b = new Box
            {
                Value = x
            };
            b.Value += 2;
            return b.Value;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.Object"], Box.prototype, null);
          }
          n = 0;
          get_Value() {
            return this.n + 1 | 0;
          }
          set_Value(value) {
            const value2 = Math.imul(value, 2);
            this.n = value2 | 0;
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
          box.set_Value(x);
          const value3 = box;
          const value2 = value3;
          const value = value2.get_Value();
          value2.set_Value(value + 2 | 0);
          return value3.get_Value();
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task IndexerAssignment() => Check(
        """
        sealed class Box
        {
            int n;
            public int this[int i] { get => n + i; set => n = value - i; }
        }

        public static int Run(int x)
        {
            var b = new Box();
            b[x] = 12;
            return b[1];
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.Object"], Box.prototype, null);
          }
          n = 0;
          get_Item(i) {
            return this.n + i | 0;
          }
          set_Item(i, value) {
            const value2 = value - i | 0;
            this.n = value2 | 0;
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
          box.set_Item(x, 12);
          return box.get_Item(1);
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task CompoundIndexer() => Check(
        """
        sealed class Box
        {
            int n;
            public int this[int i] { get => n + i; set => n = value - i; }
        }

        public static int Run(int x)
        {
            var b = new Box();
            b[x++] += x;
            return b[0] * 10 + x;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.Object"], Box.prototype, null);
          }
          n = 0;
          get_Item(i) {
            return this.n + i | 0;
          }
          set_Item(i, value) {
            const value2 = value - i | 0;
            this.n = value2 | 0;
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
          let box;
          let value;
          const value3 = box = Box.$new();
          const value2 = x;
          x = value2 + 1 | 0;
          value = value2;
          const item = EnsureNotNull(box).get_Item(value);
          EnsureNotNull(box).set_Item(value, item + x | 0);
          return Math.imul(EnsureNotNull(value3).get_Item(0), 10) + x | 0;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task StaticProperty() => Check(
        """
        static int Value { get; set; } = 1;

        public static int Run(int x)
        {
            Value += x;
            return Value;
        }
        """,
        """
        import { CreateTypeInitializationError } from "./bcl/ExceptionModule.js";

        let $backing$Value = 0;
        (() => {
          try {
            $backing$Value = 1;
          } catch ($initCause) {
            throw CreateTypeInitializationError("Probe", $initCause);
          }
        })();

        export function Run(x) {
          x = x | 0;
          set_Value(get_Value() + x | 0);
          return get_Value();
        }
        function get_Value() {
          return $backing$Value;
        }
        function set_Value(value) {
          $backing$Value = value | 0;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task EventSubscription() => Check(
        """
        static event Action<int> Changed;

        public static int Run(int x)
        {
            int n = 0;
            void Add(int y) => n += y;
            Changed += Add;
            Changed?.Invoke(x);
            Changed -= Add;
            Changed?.Invoke(5);
            return n;
        }
        """,
        """
        import { CombineDelegates, CreateDelegate, RemoveDelegate } from "./bcl/DelegateModule.js";
        import { CompareExchange } from "./bcl/InterlockedModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CastClass, CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure3_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass3_0", "System.Object"], Probe$Closure3_0.prototype, null);
          }
          n = 0;
          static $new() {
            const $o = new Probe$Closure3_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$Add$0(y) {
            const n = EnsureNotNull(this).n;
            EnsureNotNull(this).n = n + y | 0;
          }
        }

        let Changed = null;

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure3_0.$new();
          value.n = 0;
          add_Changed(CreateDelegate(value, ($t, ...$a) => Probe$Closure3_0.prototype.$local$Run$Add$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass3_0::<Run>g__Add|0|32/0/1/void<int32>|", "System.Action<System.Int32>", 2, 1));
          Changed?.(x);
          remove_Changed(CreateDelegate(value, ($t, ...$a) => Probe$Closure3_0.prototype.$local$Run$Add$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass3_0::<Run>g__Add|0|32/0/1/void<int32>|", "System.Action<System.Int32>", 2, 1));
          Changed?.(5);
          return value.n;
        }
        function add_Changed(value) {
          let value2;
          let result = Changed;
          do {
            value2 = result;
            const action = CastClass(CombineDelegates(value2, value), "System.Action<System.Int32>");
            result = CompareExchange(CreateReference(() => Changed, $v => {
              Changed = $v;
            }), action, value2);
          } while (result !== value2);
        }
        function remove_Changed(value) {
          let value2;
          let result = Changed;
          do {
            value2 = result;
            const action = CastClass(RemoveDelegate(value2, value), "System.Action<System.Int32>");
            result = CompareExchange(CreateReference(() => Changed, $v => {
              Changed = $v;
            }), action, value2);
          } while (result !== value2);
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task CustomEvent() => Check(
        """
        static Action<int> handlers;

        static event Action<int> Changed { add => handlers += value; remove => handlers -= value; }

        public static int Run(int x)
        {
            int n = 0;
            Action<int> f = v => n += v;
            Changed += f;
            handlers(x);
            Changed -= f;
            return n;
        }
        """,
        """
        import { CombineDelegates, CreateDelegate, RemoveDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CastClass, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure4_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass4_0", "System.Object"], Probe$Closure4_0.prototype, null);
          }
          n = 0;
          static $new() {
            const $o = new Probe$Closure4_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0(v) {
            const n = EnsureNotNull(this).n;
            EnsureNotNull(this).n = n + v | 0;
          }
        }

        let handlers = null;

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure4_0.$new();
          value.n = 0;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure4_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass4_0::<Run>b__0|32/0/1/void<int32>|", "System.Action<System.Int32>", 2, 1);
          add_Changed(callback);
          EnsureNotNull(handlers)(x);
          remove_Changed(callback);
          return value.n;
        }
        function add_Changed(value) {
          handlers = CastClass(CombineDelegates(handlers, value), "System.Action<System.Int32>");
        }
        function remove_Changed(value) {
          handlers = CastClass(RemoveDelegate(handlers, value), "System.Action<System.Int32>");
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task NullConditionalWrite() => Check(
        """
        sealed class Box
        {
            public int N;
        }

        public static int Run(int x)
        {
            Box b = x < 0 ? null : new Box();
            b?.N = x++;
            return (b?.N ?? 7) + 10 * x;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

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

        export function Run(x) {
          x = x | 0;
          const result = x >= 0 ? Box.$new() : null;
          const value2 = result;
          if ((value2 ?? null) !== null) {
            const value = x;
            x = value + 1 | 0;
            value2.N = value | 0;
          }
          return (result?.N ?? 7) + Math.imul(10, x) | 0;
        }

        """u8,
        [-3, 0, 1, 4]);
}
