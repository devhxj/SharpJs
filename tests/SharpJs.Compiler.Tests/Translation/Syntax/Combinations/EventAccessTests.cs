using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax;

public sealed class EventAccessTests : SyntaxTest
{
    [Fact]
    public Task FieldEmpty() => Check(
        """
        sealed class C
        {
            public int Count;
            public event Action<int> Hit;
            public void Fire(int n)
            {
                Hit?.Invoke(n);
            }
        }

        public static int Run(int x)
        {
            var c = new C();
            int s = 1;
            Action<int> a = v => s += v;
            Action<int> b = v => s = s * 3 - v;
            c.Fire(x);
            return s * 11 + c.Count;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Probe$Closure1_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass1_0", "System.Object"], Probe$Closure1_0.prototype, null);
          }
          s = 0;
          static $new() {
            const $o = new Probe$Closure1_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          Count = 0;
          Hit = null;
          Fire(n) {
            (0, this.Hit)?.(n);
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
          const value = Probe$Closure1_0.$new();
          const c = C.$new();
          value.s = 1;
          c.Fire(x);
          return Math.imul(value.s, 11) + c.Count | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FieldSubscribe() => Check(
        """
        sealed class C
        {
            public int Count;
            public event Action<int> Hit;
            public void Fire(int n)
            {
                Hit?.Invoke(n);
            }
        }

        public static int Run(int x)
        {
            var c = new C();
            int s = 1;
            Action<int> a = v => s += v;
            Action<int> b = v => s = s * 3 - v;
            c.Hit += a;
            c.Fire(x);
            return s * 11 + c.Count;
        }
        """,
        """
        import { CombineDelegates, CreateDelegate } from "./bcl/DelegateModule.js";
        import { CompareExchange } from "./bcl/InterlockedModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CastClass, CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure1_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass1_0", "System.Object"], Probe$Closure1_0.prototype, null);
          }
          s = 0;
          static $new() {
            const $o = new Probe$Closure1_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0(v) {
            const s = EnsureNotNull(this).s;
            EnsureNotNull(this).s = s + v | 0;
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          Count = 0;
          Hit = null;
          add_Hit(value) {
            let value2;
            let result = this.Hit;
            do {
              value2 = result;
              const action = CastClass(CombineDelegates(value2, value), "System.Action<System.Int32>");
              result = CompareExchange(($r => CreateReference(() => $r.Hit, $v => {
                $r.Hit = $v;
              }))(EnsureNotNull(this)), action, value2);
            } while (result !== value2);
          }
          Fire(n) {
            (0, this.Hit)?.(n);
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
          const value = Probe$Closure1_0.$new();
          const c = C.$new();
          value.s = 1;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure1_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass1_0::<Run>b__0|32/0/1/void<int32>|", "System.Action<System.Int32>", 2, 1);
          c.add_Hit(callback);
          c.Fire(x);
          return Math.imul(value.s, 11) + c.Count | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FieldRemove() => Check(
        """
        sealed class C
        {
            public int Count;
            public event Action<int> Hit;
            public void Fire(int n)
            {
                Hit?.Invoke(n);
            }
        }

        public static int Run(int x)
        {
            var c = new C();
            int s = 1;
            Action<int> a = v => s += v;
            Action<int> b = v => s = s * 3 - v;
            c.Hit += a;
            c.Hit -= a;
            c.Fire(x);
            return s * 11 + c.Count;
        }
        """,
        """
        import { CombineDelegates, CreateDelegate, RemoveDelegate } from "./bcl/DelegateModule.js";
        import { CompareExchange } from "./bcl/InterlockedModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CastClass, CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure1_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass1_0", "System.Object"], Probe$Closure1_0.prototype, null);
          }
          s = 0;
          static $new() {
            const $o = new Probe$Closure1_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0(v) {
            const s = EnsureNotNull(this).s;
            EnsureNotNull(this).s = s + v | 0;
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          Count = 0;
          Hit = null;
          add_Hit(value) {
            let value2;
            let result = this.Hit;
            do {
              value2 = result;
              const action = CastClass(CombineDelegates(value2, value), "System.Action<System.Int32>");
              result = CompareExchange(($r => CreateReference(() => $r.Hit, $v => {
                $r.Hit = $v;
              }))(EnsureNotNull(this)), action, value2);
            } while (result !== value2);
          }
          remove_Hit(value) {
            let value2;
            let result = this.Hit;
            do {
              value2 = result;
              const action = CastClass(RemoveDelegate(value2, value), "System.Action<System.Int32>");
              result = CompareExchange(($r => CreateReference(() => $r.Hit, $v => {
                $r.Hit = $v;
              }))(EnsureNotNull(this)), action, value2);
            } while (result !== value2);
          }
          Fire(n) {
            (0, this.Hit)?.(n);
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
          const value = Probe$Closure1_0.$new();
          const c = C.$new();
          value.s = 1;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure1_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass1_0::<Run>b__0|32/0/1/void<int32>|", "System.Action<System.Int32>", 2, 1);
          c.add_Hit(callback);
          c.remove_Hit(callback);
          c.Fire(x);
          return Math.imul(value.s, 11) + c.Count | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FieldDouble() => Check(
        """
        sealed class C
        {
            public int Count;
            public event Action<int> Hit;
            public void Fire(int n)
            {
                Hit?.Invoke(n);
            }
        }

        public static int Run(int x)
        {
            var c = new C();
            int s = 1;
            Action<int> a = v => s += v;
            Action<int> b = v => s = s * 3 - v;
            c.Hit += a;
            c.Hit += a;
            c.Fire(x);
            return s * 11 + c.Count;
        }
        """,
        """
        import { CombineDelegates, CreateDelegate } from "./bcl/DelegateModule.js";
        import { CompareExchange } from "./bcl/InterlockedModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CastClass, CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure1_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass1_0", "System.Object"], Probe$Closure1_0.prototype, null);
          }
          s = 0;
          static $new() {
            const $o = new Probe$Closure1_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0(v) {
            const s = EnsureNotNull(this).s;
            EnsureNotNull(this).s = s + v | 0;
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          Count = 0;
          Hit = null;
          add_Hit(value) {
            let value2;
            let result = this.Hit;
            do {
              value2 = result;
              const action = CastClass(CombineDelegates(value2, value), "System.Action<System.Int32>");
              result = CompareExchange(($r => CreateReference(() => $r.Hit, $v => {
                $r.Hit = $v;
              }))(EnsureNotNull(this)), action, value2);
            } while (result !== value2);
          }
          Fire(n) {
            (0, this.Hit)?.(n);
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
          const value = Probe$Closure1_0.$new();
          const c = C.$new();
          value.s = 1;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure1_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass1_0::<Run>b__0|32/0/1/void<int32>|", "System.Action<System.Int32>", 2, 1);
          c.add_Hit(callback);
          c.add_Hit(callback);
          c.Fire(x);
          return Math.imul(value.s, 11) + c.Count | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FieldRemoveOne() => Check(
        """
        sealed class C
        {
            public int Count;
            public event Action<int> Hit;
            public void Fire(int n)
            {
                Hit?.Invoke(n);
            }
        }

        public static int Run(int x)
        {
            var c = new C();
            int s = 1;
            Action<int> a = v => s += v;
            Action<int> b = v => s = s * 3 - v;
            c.Hit += a;
            c.Hit += a;
            c.Hit -= a;
            c.Fire(x);
            return s * 11 + c.Count;
        }
        """,
        """
        import { CombineDelegates, CreateDelegate, RemoveDelegate } from "./bcl/DelegateModule.js";
        import { CompareExchange } from "./bcl/InterlockedModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CastClass, CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure1_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass1_0", "System.Object"], Probe$Closure1_0.prototype, null);
          }
          s = 0;
          static $new() {
            const $o = new Probe$Closure1_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0(v) {
            const s = EnsureNotNull(this).s;
            EnsureNotNull(this).s = s + v | 0;
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          Count = 0;
          Hit = null;
          add_Hit(value) {
            let value2;
            let result = this.Hit;
            do {
              value2 = result;
              const action = CastClass(CombineDelegates(value2, value), "System.Action<System.Int32>");
              result = CompareExchange(($r => CreateReference(() => $r.Hit, $v => {
                $r.Hit = $v;
              }))(EnsureNotNull(this)), action, value2);
            } while (result !== value2);
          }
          remove_Hit(value) {
            let value2;
            let result = this.Hit;
            do {
              value2 = result;
              const action = CastClass(RemoveDelegate(value2, value), "System.Action<System.Int32>");
              result = CompareExchange(($r => CreateReference(() => $r.Hit, $v => {
                $r.Hit = $v;
              }))(EnsureNotNull(this)), action, value2);
            } while (result !== value2);
          }
          Fire(n) {
            (0, this.Hit)?.(n);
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
          const value = Probe$Closure1_0.$new();
          const c = C.$new();
          value.s = 1;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure1_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass1_0::<Run>b__0|32/0/1/void<int32>|", "System.Action<System.Int32>", 2, 1);
          c.add_Hit(callback);
          c.add_Hit(callback);
          c.remove_Hit(callback);
          c.Fire(x);
          return Math.imul(value.s, 11) + c.Count | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FieldOrder() => Check(
        """
        sealed class C
        {
            public int Count;
            public event Action<int> Hit;
            public void Fire(int n)
            {
                Hit?.Invoke(n);
            }
        }

        public static int Run(int x)
        {
            var c = new C();
            int s = 1;
            Action<int> a = v => s += v;
            Action<int> b = v => s = s * 3 - v;
            c.Hit += a;
            c.Hit += b;
            c.Fire(x);
            return s * 11 + c.Count;
        }
        """,
        """
        import { CombineDelegates, CreateDelegate } from "./bcl/DelegateModule.js";
        import { CompareExchange } from "./bcl/InterlockedModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CastClass, CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure1_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass1_0", "System.Object"], Probe$Closure1_0.prototype, null);
          }
          s = 0;
          static $new() {
            const $o = new Probe$Closure1_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0(v) {
            const s = EnsureNotNull(this).s;
            EnsureNotNull(this).s = s + v | 0;
          }
          $lambda$Run$1(v) {
            const value = Math.imul(EnsureNotNull(this).s, 3) - v | 0;
            EnsureNotNull(this).s = value | 0;
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          Count = 0;
          Hit = null;
          add_Hit(value) {
            let value2;
            let result = this.Hit;
            do {
              value2 = result;
              const action = CastClass(CombineDelegates(value2, value), "System.Action<System.Int32>");
              result = CompareExchange(($r => CreateReference(() => $r.Hit, $v => {
                $r.Hit = $v;
              }))(EnsureNotNull(this)), action, value2);
            } while (result !== value2);
          }
          Fire(n) {
            (0, this.Hit)?.(n);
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
          const value = Probe$Closure1_0.$new();
          const c = C.$new();
          value.s = 1;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure1_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass1_0::<Run>b__0|32/0/1/void<int32>|", "System.Action<System.Int32>", 2, 1);
          const callback2 = CreateDelegate(value, ($t, ...$a) => Probe$Closure1_0.prototype.$lambda$Run$1.call($t, ...$a), "[Example]Probe/<>c__DisplayClass1_0::<Run>b__1|32/0/1/void<int32>|", "System.Action<System.Int32>", 2, 1);
          c.add_Hit(callback);
          c.add_Hit(callback2);
          c.Fire(x);
          return Math.imul(value.s, 11) + c.Count | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FieldReverse() => Check(
        """
        sealed class C
        {
            public int Count;
            public event Action<int> Hit;
            public void Fire(int n)
            {
                Hit?.Invoke(n);
            }
        }

        public static int Run(int x)
        {
            var c = new C();
            int s = 1;
            Action<int> a = v => s += v;
            Action<int> b = v => s = s * 3 - v;
            c.Hit += b;
            c.Hit += a;
            c.Fire(x);
            return s * 11 + c.Count;
        }
        """,
        """
        import { CombineDelegates, CreateDelegate } from "./bcl/DelegateModule.js";
        import { CompareExchange } from "./bcl/InterlockedModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CastClass, CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure1_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass1_0", "System.Object"], Probe$Closure1_0.prototype, null);
          }
          s = 0;
          static $new() {
            const $o = new Probe$Closure1_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0(v) {
            const s = EnsureNotNull(this).s;
            EnsureNotNull(this).s = s + v | 0;
          }
          $lambda$Run$1(v) {
            const value = Math.imul(EnsureNotNull(this).s, 3) - v | 0;
            EnsureNotNull(this).s = value | 0;
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          Count = 0;
          Hit = null;
          add_Hit(value) {
            let value2;
            let result = this.Hit;
            do {
              value2 = result;
              const action = CastClass(CombineDelegates(value2, value), "System.Action<System.Int32>");
              result = CompareExchange(($r => CreateReference(() => $r.Hit, $v => {
                $r.Hit = $v;
              }))(EnsureNotNull(this)), action, value2);
            } while (result !== value2);
          }
          Fire(n) {
            (0, this.Hit)?.(n);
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
          const value = Probe$Closure1_0.$new();
          const c = C.$new();
          value.s = 1;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure1_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass1_0::<Run>b__0|32/0/1/void<int32>|", "System.Action<System.Int32>", 2, 1);
          const callback2 = CreateDelegate(value, ($t, ...$a) => Probe$Closure1_0.prototype.$lambda$Run$1.call($t, ...$a), "[Example]Probe/<>c__DisplayClass1_0::<Run>b__1|32/0/1/void<int32>|", "System.Action<System.Int32>", 2, 1);
          c.add_Hit(callback2);
          c.add_Hit(callback);
          c.Fire(x);
          return Math.imul(value.s, 11) + c.Count | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FieldCombined() => Check(
        """
        sealed class C
        {
            public int Count;
            public event Action<int> Hit;
            public void Fire(int n)
            {
                Hit?.Invoke(n);
            }
        }

        public static int Run(int x)
        {
            var c = new C();
            int s = 1;
            Action<int> a = v => s += v;
            Action<int> b = v => s = s * 3 - v;
            c.Hit += a + b;
            c.Hit -= b;
            c.Fire(x);
            return s * 11 + c.Count;
        }
        """,
        """
        import { CombineDelegates, CreateDelegate, RemoveDelegate } from "./bcl/DelegateModule.js";
        import { CompareExchange } from "./bcl/InterlockedModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CastClass, CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure1_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass1_0", "System.Object"], Probe$Closure1_0.prototype, null);
          }
          s = 0;
          static $new() {
            const $o = new Probe$Closure1_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0(v) {
            const s = EnsureNotNull(this).s;
            EnsureNotNull(this).s = s + v | 0;
          }
          $lambda$Run$1(v) {
            const value = Math.imul(EnsureNotNull(this).s, 3) - v | 0;
            EnsureNotNull(this).s = value | 0;
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          Count = 0;
          Hit = null;
          add_Hit(value) {
            let value2;
            let result = this.Hit;
            do {
              value2 = result;
              const action = CastClass(CombineDelegates(value2, value), "System.Action<System.Int32>");
              result = CompareExchange(($r => CreateReference(() => $r.Hit, $v => {
                $r.Hit = $v;
              }))(EnsureNotNull(this)), action, value2);
            } while (result !== value2);
          }
          remove_Hit(value) {
            let value2;
            let result = this.Hit;
            do {
              value2 = result;
              const action = CastClass(RemoveDelegate(value2, value), "System.Action<System.Int32>");
              result = CompareExchange(($r => CreateReference(() => $r.Hit, $v => {
                $r.Hit = $v;
              }))(EnsureNotNull(this)), action, value2);
            } while (result !== value2);
          }
          Fire(n) {
            (0, this.Hit)?.(n);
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
          const value = Probe$Closure1_0.$new();
          const c = C.$new();
          value.s = 1;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure1_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass1_0::<Run>b__0|32/0/1/void<int32>|", "System.Action<System.Int32>", 2, 1);
          const callback2 = CreateDelegate(value, ($t, ...$a) => Probe$Closure1_0.prototype.$lambda$Run$1.call($t, ...$a), "[Example]Probe/<>c__DisplayClass1_0::<Run>b__1|32/0/1/void<int32>|", "System.Action<System.Int32>", 2, 1);
          const action = CastClass(CombineDelegates(callback, callback2), "System.Action<System.Int32>");
          c.add_Hit(action);
          c.remove_Hit(callback2);
          c.Fire(x);
          return Math.imul(value.s, 11) + c.Count | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FieldInside() => Check(
        """
        sealed class C
        {
            public int Count;
            public event Action<int> Hit;
            public void Fire(int n)
            {
                Hit?.Invoke(n);
            }
        }

        public static int Run(int x)
        {
            var c = new C();
            int s = 1;
            Action<int> a = v => s += v;
            Action<int> b = v => s = s * 3 - v;
            c.Hit += v => c.Hit -= a;
            c.Hit += a;
            c.Fire(x);
            c.Fire(x);
            return s * 11 + c.Count;
        }
        """,
        """
        import { CombineDelegates, CreateDelegate, RemoveDelegate } from "./bcl/DelegateModule.js";
        import { CompareExchange } from "./bcl/InterlockedModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CastClass, CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure1_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass1_0", "System.Object"], Probe$Closure1_0.prototype, null);
          }
          a = null;
          c = null;
          s = 0;
          static $new() {
            const $o = new Probe$Closure1_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0(v) {
            const s = EnsureNotNull(this).s;
            EnsureNotNull(this).s = s + v | 0;
          }
          $lambda$Run$2(v) {
            const c = EnsureNotNull(this).c;
            const a = EnsureNotNull(this).a;
            EnsureNotNull(c).remove_Hit(a);
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          Count = 0;
          Hit = null;
          add_Hit(value) {
            let value2;
            let result = this.Hit;
            do {
              value2 = result;
              const action = CastClass(CombineDelegates(value2, value), "System.Action<System.Int32>");
              result = CompareExchange(($r => CreateReference(() => $r.Hit, $v => {
                $r.Hit = $v;
              }))(EnsureNotNull(this)), action, value2);
            } while (result !== value2);
          }
          remove_Hit(value) {
            let value2;
            let result = this.Hit;
            do {
              value2 = result;
              const action = CastClass(RemoveDelegate(value2, value), "System.Action<System.Int32>");
              result = CompareExchange(($r => CreateReference(() => $r.Hit, $v => {
                $r.Hit = $v;
              }))(EnsureNotNull(this)), action, value2);
            } while (result !== value2);
          }
          Fire(n) {
            (0, this.Hit)?.(n);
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
          const value = Probe$Closure1_0.$new();
          const c3 = C.$new();
          value.c = c3;
          value.s = 1;
          const callback2 = CreateDelegate(value, ($t, ...$a) => Probe$Closure1_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass1_0::<Run>b__0|32/0/1/void<int32>|", "System.Action<System.Int32>", 2, 1);
          value.a = callback2;
          const c2 = value.c;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure1_0.prototype.$lambda$Run$2.call($t, ...$a), "[Example]Probe/<>c__DisplayClass1_0::<Run>b__2|32/0/1/void<int32>|", "System.Action<System.Int32>", 2, 1);
          EnsureNotNull(c2).add_Hit(callback);
          const c = value.c;
          const a = value.a;
          EnsureNotNull(c).add_Hit(a);
          EnsureNotNull(value.c).Fire(x);
          EnsureNotNull(value.c).Fire(x);
          return Math.imul(value.s, 11) + EnsureNotNull(value.c).Count | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FieldFinally() => Check(
        """
        sealed class C
        {
            public int Count;
            public event Action<int> Hit;
            public void Fire(int n)
            {
                Hit?.Invoke(n);
            }
        }

        public static int Run(int x)
        {
            var c = new C();
            int s = 1;
            Action<int> a = v => s += v;
            Action<int> b = v => s = s * 3 - v;
            try
            {
                c.Hit += a;
                c.Fire(x);
            }
            finally
            {
                c.Hit -= a;
            }

            c.Fire(x);
            return s * 11 + c.Count;
        }
        """,
        """
        import { CombineDelegates, CreateDelegate, RemoveDelegate } from "./bcl/DelegateModule.js";
        import { CompareExchange } from "./bcl/InterlockedModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CastClass, CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure1_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass1_0", "System.Object"], Probe$Closure1_0.prototype, null);
          }
          s = 0;
          static $new() {
            const $o = new Probe$Closure1_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0(v) {
            const s = EnsureNotNull(this).s;
            EnsureNotNull(this).s = s + v | 0;
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          Count = 0;
          Hit = null;
          add_Hit(value) {
            let value2;
            let result = this.Hit;
            do {
              value2 = result;
              const action = CastClass(CombineDelegates(value2, value), "System.Action<System.Int32>");
              result = CompareExchange(($r => CreateReference(() => $r.Hit, $v => {
                $r.Hit = $v;
              }))(EnsureNotNull(this)), action, value2);
            } while (result !== value2);
          }
          remove_Hit(value) {
            let value2;
            let result = this.Hit;
            do {
              value2 = result;
              const action = CastClass(RemoveDelegate(value2, value), "System.Action<System.Int32>");
              result = CompareExchange(($r => CreateReference(() => $r.Hit, $v => {
                $r.Hit = $v;
              }))(EnsureNotNull(this)), action, value2);
            } while (result !== value2);
          }
          Fire(n) {
            (0, this.Hit)?.(n);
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
          const value = Probe$Closure1_0.$new();
          const c = C.$new();
          value.s = 1;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure1_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass1_0::<Run>b__0|32/0/1/void<int32>|", "System.Action<System.Int32>", 2, 1);
          try {
            c.add_Hit(callback);
            c.Fire(x);
          } finally {
            c.remove_Hit(callback);
          }
          c.Fire(x);
          return Math.imul(value.s, 11) + c.Count | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FieldLocked() => Check(
        """
        sealed class C
        {
            public int Count;
            public event Action<int> Hit;
            public void Fire(int n)
            {
                Hit?.Invoke(n);
            }
        }

        public static int Run(int x)
        {
            var c = new C();
            int s = 1;
            Action<int> a = v => s += v;
            Action<int> b = v => s = s * 3 - v;
            lock (c)
            {
                c.Hit += a;
                c.Fire(x);
            }

            return s * 11 + c.Count;
        }
        """,
        """
        import { CombineDelegates, CreateDelegate } from "./bcl/DelegateModule.js";
        import { CompareExchange } from "./bcl/InterlockedModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { MonitorAcquire, MonitorExit } from "./bcl/MonitorModule.js";
        import { CastClass, CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure1_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass1_0", "System.Object"], Probe$Closure1_0.prototype, null);
          }
          s = 0;
          static $new() {
            const $o = new Probe$Closure1_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0(v) {
            const s = EnsureNotNull(this).s;
            EnsureNotNull(this).s = s + v | 0;
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          Count = 0;
          Hit = null;
          add_Hit(value) {
            let value2;
            let result = this.Hit;
            do {
              value2 = result;
              const action = CastClass(CombineDelegates(value2, value), "System.Action<System.Int32>");
              result = CompareExchange(($r => CreateReference(() => $r.Hit, $v => {
                $r.Hit = $v;
              }))(EnsureNotNull(this)), action, value2);
            } while (result !== value2);
          }
          Fire(n) {
            (0, this.Hit)?.(n);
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
          const value = Probe$Closure1_0.$new();
          const c = C.$new();
          value.s = 1;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure1_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass1_0::<Run>b__0|32/0/1/void<int32>|", "System.Action<System.Int32>", 2, 1);
          const value2 = c;
          MonitorAcquire(value2);
          try {
            c.add_Hit(callback);
            c.Fire(x);
          } finally {
            MonitorExit(value2);
          }
          return Math.imul(value.s, 11) + c.Count | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FieldAwait() => Check(
        """
        sealed class C
        {
            public int Count;
            public event Action<int> Hit;
            public void Fire(int n)
            {
                Hit?.Invoke(n);
            }
        }

        public static async Task<int> Run(int x)
        {
            var c = new C();
            int s = 1;
            Action<int> a = v => s += v;
            Action<int> b = v => s = s * 3 - v;
            c.Hit += a;
            await Task.Yield();
            c.Fire(x);
            return s * 11 + c.Count;
        }
        """,
        """
        import { CombineDelegates, CreateDelegate } from "./bcl/DelegateModule.js";
        import { CompareExchange } from "./bcl/InterlockedModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CastClass, CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure1_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass1_0", "System.Object"], Probe$Closure1_0.prototype, null);
          }
          s = 0;
          static $new() {
            const $o = new Probe$Closure1_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0(v) {
            const s = EnsureNotNull(this).s;
            EnsureNotNull(this).s = s + v | 0;
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          Count = 0;
          Hit = null;
          add_Hit(value) {
            let value2;
            let result = this.Hit;
            do {
              value2 = result;
              const action = CastClass(CombineDelegates(value2, value), "System.Action<System.Int32>");
              result = CompareExchange(($r => CreateReference(() => $r.Hit, $v => {
                $r.Hit = $v;
              }))(EnsureNotNull(this)), action, value2);
            } while (result !== value2);
          }
          Fire(n) {
            (0, this.Hit)?.(n);
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export async function Run(x) {
          x = x | 0;
          const I_0 = Probe$Closure1_0.$new();
          const c = C.$new();
          I_0.s = 1;
          const V_2 = CreateDelegate(I_0, ($t, ...$a) => Probe$Closure1_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass1_0::<Run>b__0|32/0/1/void<int32>|", "System.Action<System.Int32>", 2, 1);
          c.add_Hit(V_2);
          await 0;
          c.Fire(x);
          return Math.imul(I_0.s, 11) + c.Count | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CustomEmpty() => Check(
        """
        sealed class C
        {
            public int Count;
            Action<int> list;
            public event Action<int> Hit { add => list += value; remove => list -= value; }

            public void Fire(int n)
            {
                list?.Invoke(n);
            }
        }

        public static int Run(int x)
        {
            var c = new C();
            int s = 1;
            Action<int> a = v => s += v;
            Action<int> b = v => s = s * 3 - v;
            c.Fire(x);
            return s * 11 + c.Count;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Probe$Closure1_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass1_0", "System.Object"], Probe$Closure1_0.prototype, null);
          }
          s = 0;
          static $new() {
            const $o = new Probe$Closure1_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          Count = 0;
          list = null;
          Fire(n) {
            (0, this.list)?.(n);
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
          const value = Probe$Closure1_0.$new();
          const c = C.$new();
          value.s = 1;
          c.Fire(x);
          return Math.imul(value.s, 11) + c.Count | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CustomSubscribe() => Check(
        """
        sealed class C
        {
            public int Count;
            Action<int> list;
            public event Action<int> Hit { add => list += value; remove => list -= value; }

            public void Fire(int n)
            {
                list?.Invoke(n);
            }
        }

        public static int Run(int x)
        {
            var c = new C();
            int s = 1;
            Action<int> a = v => s += v;
            Action<int> b = v => s = s * 3 - v;
            c.Hit += a;
            c.Fire(x);
            return s * 11 + c.Count;
        }
        """,
        """
        import { CombineDelegates, CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CastClass, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure1_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass1_0", "System.Object"], Probe$Closure1_0.prototype, null);
          }
          s = 0;
          static $new() {
            const $o = new Probe$Closure1_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0(v) {
            const s = EnsureNotNull(this).s;
            EnsureNotNull(this).s = s + v | 0;
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          Count = 0;
          list = null;
          add_Hit(value) {
            const action = CastClass(CombineDelegates(this.list, value), "System.Action<System.Int32>");
            this.list = action;
          }
          Fire(n) {
            (0, this.list)?.(n);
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
          const value = Probe$Closure1_0.$new();
          const c = C.$new();
          value.s = 1;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure1_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass1_0::<Run>b__0|32/0/1/void<int32>|", "System.Action<System.Int32>", 2, 1);
          c.add_Hit(callback);
          c.Fire(x);
          return Math.imul(value.s, 11) + c.Count | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CustomRemove() => Check(
        """
        sealed class C
        {
            public int Count;
            Action<int> list;
            public event Action<int> Hit { add => list += value; remove => list -= value; }

            public void Fire(int n)
            {
                list?.Invoke(n);
            }
        }

        public static int Run(int x)
        {
            var c = new C();
            int s = 1;
            Action<int> a = v => s += v;
            Action<int> b = v => s = s * 3 - v;
            c.Hit += a;
            c.Hit -= a;
            c.Fire(x);
            return s * 11 + c.Count;
        }
        """,
        """
        import { CombineDelegates, CreateDelegate, RemoveDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CastClass, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure1_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass1_0", "System.Object"], Probe$Closure1_0.prototype, null);
          }
          s = 0;
          static $new() {
            const $o = new Probe$Closure1_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0(v) {
            const s = EnsureNotNull(this).s;
            EnsureNotNull(this).s = s + v | 0;
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          Count = 0;
          list = null;
          add_Hit(value) {
            const action = CastClass(CombineDelegates(this.list, value), "System.Action<System.Int32>");
            this.list = action;
          }
          remove_Hit(value) {
            const action = CastClass(RemoveDelegate(this.list, value), "System.Action<System.Int32>");
            this.list = action;
          }
          Fire(n) {
            (0, this.list)?.(n);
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
          const value = Probe$Closure1_0.$new();
          const c = C.$new();
          value.s = 1;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure1_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass1_0::<Run>b__0|32/0/1/void<int32>|", "System.Action<System.Int32>", 2, 1);
          c.add_Hit(callback);
          c.remove_Hit(callback);
          c.Fire(x);
          return Math.imul(value.s, 11) + c.Count | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CustomDouble() => Check(
        """
        sealed class C
        {
            public int Count;
            Action<int> list;
            public event Action<int> Hit { add => list += value; remove => list -= value; }

            public void Fire(int n)
            {
                list?.Invoke(n);
            }
        }

        public static int Run(int x)
        {
            var c = new C();
            int s = 1;
            Action<int> a = v => s += v;
            Action<int> b = v => s = s * 3 - v;
            c.Hit += a;
            c.Hit += a;
            c.Fire(x);
            return s * 11 + c.Count;
        }
        """,
        """
        import { CombineDelegates, CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CastClass, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure1_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass1_0", "System.Object"], Probe$Closure1_0.prototype, null);
          }
          s = 0;
          static $new() {
            const $o = new Probe$Closure1_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0(v) {
            const s = EnsureNotNull(this).s;
            EnsureNotNull(this).s = s + v | 0;
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          Count = 0;
          list = null;
          add_Hit(value) {
            const action = CastClass(CombineDelegates(this.list, value), "System.Action<System.Int32>");
            this.list = action;
          }
          Fire(n) {
            (0, this.list)?.(n);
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
          const value = Probe$Closure1_0.$new();
          const c = C.$new();
          value.s = 1;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure1_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass1_0::<Run>b__0|32/0/1/void<int32>|", "System.Action<System.Int32>", 2, 1);
          c.add_Hit(callback);
          c.add_Hit(callback);
          c.Fire(x);
          return Math.imul(value.s, 11) + c.Count | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CustomRemoveOne() => Check(
        """
        sealed class C
        {
            public int Count;
            Action<int> list;
            public event Action<int> Hit { add => list += value; remove => list -= value; }

            public void Fire(int n)
            {
                list?.Invoke(n);
            }
        }

        public static int Run(int x)
        {
            var c = new C();
            int s = 1;
            Action<int> a = v => s += v;
            Action<int> b = v => s = s * 3 - v;
            c.Hit += a;
            c.Hit += a;
            c.Hit -= a;
            c.Fire(x);
            return s * 11 + c.Count;
        }
        """,
        """
        import { CombineDelegates, CreateDelegate, RemoveDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CastClass, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure1_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass1_0", "System.Object"], Probe$Closure1_0.prototype, null);
          }
          s = 0;
          static $new() {
            const $o = new Probe$Closure1_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0(v) {
            const s = EnsureNotNull(this).s;
            EnsureNotNull(this).s = s + v | 0;
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          Count = 0;
          list = null;
          add_Hit(value) {
            const action = CastClass(CombineDelegates(this.list, value), "System.Action<System.Int32>");
            this.list = action;
          }
          remove_Hit(value) {
            const action = CastClass(RemoveDelegate(this.list, value), "System.Action<System.Int32>");
            this.list = action;
          }
          Fire(n) {
            (0, this.list)?.(n);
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
          const value = Probe$Closure1_0.$new();
          const c = C.$new();
          value.s = 1;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure1_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass1_0::<Run>b__0|32/0/1/void<int32>|", "System.Action<System.Int32>", 2, 1);
          c.add_Hit(callback);
          c.add_Hit(callback);
          c.remove_Hit(callback);
          c.Fire(x);
          return Math.imul(value.s, 11) + c.Count | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CustomOrder() => Check(
        """
        sealed class C
        {
            public int Count;
            Action<int> list;
            public event Action<int> Hit { add => list += value; remove => list -= value; }

            public void Fire(int n)
            {
                list?.Invoke(n);
            }
        }

        public static int Run(int x)
        {
            var c = new C();
            int s = 1;
            Action<int> a = v => s += v;
            Action<int> b = v => s = s * 3 - v;
            c.Hit += a;
            c.Hit += b;
            c.Fire(x);
            return s * 11 + c.Count;
        }
        """,
        """
        import { CombineDelegates, CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CastClass, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure1_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass1_0", "System.Object"], Probe$Closure1_0.prototype, null);
          }
          s = 0;
          static $new() {
            const $o = new Probe$Closure1_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0(v) {
            const s = EnsureNotNull(this).s;
            EnsureNotNull(this).s = s + v | 0;
          }
          $lambda$Run$1(v) {
            const value = Math.imul(EnsureNotNull(this).s, 3) - v | 0;
            EnsureNotNull(this).s = value | 0;
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          Count = 0;
          list = null;
          add_Hit(value) {
            const action = CastClass(CombineDelegates(this.list, value), "System.Action<System.Int32>");
            this.list = action;
          }
          Fire(n) {
            (0, this.list)?.(n);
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
          const value = Probe$Closure1_0.$new();
          const c = C.$new();
          value.s = 1;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure1_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass1_0::<Run>b__0|32/0/1/void<int32>|", "System.Action<System.Int32>", 2, 1);
          const callback2 = CreateDelegate(value, ($t, ...$a) => Probe$Closure1_0.prototype.$lambda$Run$1.call($t, ...$a), "[Example]Probe/<>c__DisplayClass1_0::<Run>b__1|32/0/1/void<int32>|", "System.Action<System.Int32>", 2, 1);
          c.add_Hit(callback);
          c.add_Hit(callback2);
          c.Fire(x);
          return Math.imul(value.s, 11) + c.Count | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CustomReverse() => Check(
        """
        sealed class C
        {
            public int Count;
            Action<int> list;
            public event Action<int> Hit { add => list += value; remove => list -= value; }

            public void Fire(int n)
            {
                list?.Invoke(n);
            }
        }

        public static int Run(int x)
        {
            var c = new C();
            int s = 1;
            Action<int> a = v => s += v;
            Action<int> b = v => s = s * 3 - v;
            c.Hit += b;
            c.Hit += a;
            c.Fire(x);
            return s * 11 + c.Count;
        }
        """,
        """
        import { CombineDelegates, CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CastClass, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure1_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass1_0", "System.Object"], Probe$Closure1_0.prototype, null);
          }
          s = 0;
          static $new() {
            const $o = new Probe$Closure1_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0(v) {
            const s = EnsureNotNull(this).s;
            EnsureNotNull(this).s = s + v | 0;
          }
          $lambda$Run$1(v) {
            const value = Math.imul(EnsureNotNull(this).s, 3) - v | 0;
            EnsureNotNull(this).s = value | 0;
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          Count = 0;
          list = null;
          add_Hit(value) {
            const action = CastClass(CombineDelegates(this.list, value), "System.Action<System.Int32>");
            this.list = action;
          }
          Fire(n) {
            (0, this.list)?.(n);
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
          const value = Probe$Closure1_0.$new();
          const c = C.$new();
          value.s = 1;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure1_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass1_0::<Run>b__0|32/0/1/void<int32>|", "System.Action<System.Int32>", 2, 1);
          const callback2 = CreateDelegate(value, ($t, ...$a) => Probe$Closure1_0.prototype.$lambda$Run$1.call($t, ...$a), "[Example]Probe/<>c__DisplayClass1_0::<Run>b__1|32/0/1/void<int32>|", "System.Action<System.Int32>", 2, 1);
          c.add_Hit(callback2);
          c.add_Hit(callback);
          c.Fire(x);
          return Math.imul(value.s, 11) + c.Count | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CustomCombined() => Check(
        """
        sealed class C
        {
            public int Count;
            Action<int> list;
            public event Action<int> Hit { add => list += value; remove => list -= value; }

            public void Fire(int n)
            {
                list?.Invoke(n);
            }
        }

        public static int Run(int x)
        {
            var c = new C();
            int s = 1;
            Action<int> a = v => s += v;
            Action<int> b = v => s = s * 3 - v;
            c.Hit += a + b;
            c.Hit -= b;
            c.Fire(x);
            return s * 11 + c.Count;
        }
        """,
        """
        import { CombineDelegates, CreateDelegate, RemoveDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CastClass, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure1_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass1_0", "System.Object"], Probe$Closure1_0.prototype, null);
          }
          s = 0;
          static $new() {
            const $o = new Probe$Closure1_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0(v) {
            const s = EnsureNotNull(this).s;
            EnsureNotNull(this).s = s + v | 0;
          }
          $lambda$Run$1(v) {
            const value = Math.imul(EnsureNotNull(this).s, 3) - v | 0;
            EnsureNotNull(this).s = value | 0;
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          Count = 0;
          list = null;
          add_Hit(value) {
            const action = CastClass(CombineDelegates(this.list, value), "System.Action<System.Int32>");
            this.list = action;
          }
          remove_Hit(value) {
            const action = CastClass(RemoveDelegate(this.list, value), "System.Action<System.Int32>");
            this.list = action;
          }
          Fire(n) {
            (0, this.list)?.(n);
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
          const value = Probe$Closure1_0.$new();
          const c = C.$new();
          value.s = 1;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure1_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass1_0::<Run>b__0|32/0/1/void<int32>|", "System.Action<System.Int32>", 2, 1);
          const callback2 = CreateDelegate(value, ($t, ...$a) => Probe$Closure1_0.prototype.$lambda$Run$1.call($t, ...$a), "[Example]Probe/<>c__DisplayClass1_0::<Run>b__1|32/0/1/void<int32>|", "System.Action<System.Int32>", 2, 1);
          const action = CastClass(CombineDelegates(callback, callback2), "System.Action<System.Int32>");
          c.add_Hit(action);
          c.remove_Hit(callback2);
          c.Fire(x);
          return Math.imul(value.s, 11) + c.Count | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CustomInside() => Check(
        """
        sealed class C
        {
            public int Count;
            Action<int> list;
            public event Action<int> Hit { add => list += value; remove => list -= value; }

            public void Fire(int n)
            {
                list?.Invoke(n);
            }
        }

        public static int Run(int x)
        {
            var c = new C();
            int s = 1;
            Action<int> a = v => s += v;
            Action<int> b = v => s = s * 3 - v;
            c.Hit += v => c.Hit -= a;
            c.Hit += a;
            c.Fire(x);
            c.Fire(x);
            return s * 11 + c.Count;
        }
        """,
        """
        import { CombineDelegates, CreateDelegate, RemoveDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CastClass, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure1_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass1_0", "System.Object"], Probe$Closure1_0.prototype, null);
          }
          a = null;
          c = null;
          s = 0;
          static $new() {
            const $o = new Probe$Closure1_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0(v) {
            const s = EnsureNotNull(this).s;
            EnsureNotNull(this).s = s + v | 0;
          }
          $lambda$Run$2(v) {
            const c = EnsureNotNull(this).c;
            const a = EnsureNotNull(this).a;
            EnsureNotNull(c).remove_Hit(a);
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          Count = 0;
          list = null;
          add_Hit(value) {
            const action = CastClass(CombineDelegates(this.list, value), "System.Action<System.Int32>");
            this.list = action;
          }
          remove_Hit(value) {
            const action = CastClass(RemoveDelegate(this.list, value), "System.Action<System.Int32>");
            this.list = action;
          }
          Fire(n) {
            (0, this.list)?.(n);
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
          const value = Probe$Closure1_0.$new();
          const c3 = C.$new();
          value.c = c3;
          value.s = 1;
          const callback2 = CreateDelegate(value, ($t, ...$a) => Probe$Closure1_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass1_0::<Run>b__0|32/0/1/void<int32>|", "System.Action<System.Int32>", 2, 1);
          value.a = callback2;
          const c2 = value.c;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure1_0.prototype.$lambda$Run$2.call($t, ...$a), "[Example]Probe/<>c__DisplayClass1_0::<Run>b__2|32/0/1/void<int32>|", "System.Action<System.Int32>", 2, 1);
          EnsureNotNull(c2).add_Hit(callback);
          const c = value.c;
          const a = value.a;
          EnsureNotNull(c).add_Hit(a);
          EnsureNotNull(value.c).Fire(x);
          EnsureNotNull(value.c).Fire(x);
          return Math.imul(value.s, 11) + EnsureNotNull(value.c).Count | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CustomFinally() => Check(
        """
        sealed class C
        {
            public int Count;
            Action<int> list;
            public event Action<int> Hit { add => list += value; remove => list -= value; }

            public void Fire(int n)
            {
                list?.Invoke(n);
            }
        }

        public static int Run(int x)
        {
            var c = new C();
            int s = 1;
            Action<int> a = v => s += v;
            Action<int> b = v => s = s * 3 - v;
            try
            {
                c.Hit += a;
                c.Fire(x);
            }
            finally
            {
                c.Hit -= a;
            }

            c.Fire(x);
            return s * 11 + c.Count;
        }
        """,
        """
        import { CombineDelegates, CreateDelegate, RemoveDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CastClass, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure1_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass1_0", "System.Object"], Probe$Closure1_0.prototype, null);
          }
          s = 0;
          static $new() {
            const $o = new Probe$Closure1_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0(v) {
            const s = EnsureNotNull(this).s;
            EnsureNotNull(this).s = s + v | 0;
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          Count = 0;
          list = null;
          add_Hit(value) {
            const action = CastClass(CombineDelegates(this.list, value), "System.Action<System.Int32>");
            this.list = action;
          }
          remove_Hit(value) {
            const action = CastClass(RemoveDelegate(this.list, value), "System.Action<System.Int32>");
            this.list = action;
          }
          Fire(n) {
            (0, this.list)?.(n);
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
          const value = Probe$Closure1_0.$new();
          const c = C.$new();
          value.s = 1;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure1_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass1_0::<Run>b__0|32/0/1/void<int32>|", "System.Action<System.Int32>", 2, 1);
          try {
            c.add_Hit(callback);
            c.Fire(x);
          } finally {
            c.remove_Hit(callback);
          }
          c.Fire(x);
          return Math.imul(value.s, 11) + c.Count | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CustomLocked() => Check(
        """
        sealed class C
        {
            public int Count;
            Action<int> list;
            public event Action<int> Hit { add => list += value; remove => list -= value; }

            public void Fire(int n)
            {
                list?.Invoke(n);
            }
        }

        public static int Run(int x)
        {
            var c = new C();
            int s = 1;
            Action<int> a = v => s += v;
            Action<int> b = v => s = s * 3 - v;
            lock (c)
            {
                c.Hit += a;
                c.Fire(x);
            }

            return s * 11 + c.Count;
        }
        """,
        """
        import { CombineDelegates, CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { MonitorAcquire, MonitorExit } from "./bcl/MonitorModule.js";
        import { CastClass, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure1_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass1_0", "System.Object"], Probe$Closure1_0.prototype, null);
          }
          s = 0;
          static $new() {
            const $o = new Probe$Closure1_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0(v) {
            const s = EnsureNotNull(this).s;
            EnsureNotNull(this).s = s + v | 0;
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          Count = 0;
          list = null;
          add_Hit(value) {
            const action = CastClass(CombineDelegates(this.list, value), "System.Action<System.Int32>");
            this.list = action;
          }
          Fire(n) {
            (0, this.list)?.(n);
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
          const value = Probe$Closure1_0.$new();
          const c = C.$new();
          value.s = 1;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure1_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass1_0::<Run>b__0|32/0/1/void<int32>|", "System.Action<System.Int32>", 2, 1);
          const value2 = c;
          MonitorAcquire(value2);
          try {
            c.add_Hit(callback);
            c.Fire(x);
          } finally {
            MonitorExit(value2);
          }
          return Math.imul(value.s, 11) + c.Count | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CustomAwait() => Check(
        """
        sealed class C
        {
            public int Count;
            Action<int> list;
            public event Action<int> Hit { add => list += value; remove => list -= value; }

            public void Fire(int n)
            {
                list?.Invoke(n);
            }
        }

        public static async Task<int> Run(int x)
        {
            var c = new C();
            int s = 1;
            Action<int> a = v => s += v;
            Action<int> b = v => s = s * 3 - v;
            c.Hit += a;
            await Task.Yield();
            c.Fire(x);
            return s * 11 + c.Count;
        }
        """,
        """
        import { CombineDelegates, CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CastClass, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure1_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass1_0", "System.Object"], Probe$Closure1_0.prototype, null);
          }
          s = 0;
          static $new() {
            const $o = new Probe$Closure1_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0(v) {
            const s = EnsureNotNull(this).s;
            EnsureNotNull(this).s = s + v | 0;
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          Count = 0;
          list = null;
          add_Hit(value) {
            const action = CastClass(CombineDelegates(this.list, value), "System.Action<System.Int32>");
            this.list = action;
          }
          Fire(n) {
            (0, this.list)?.(n);
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export async function Run(x) {
          x = x | 0;
          const I_0 = Probe$Closure1_0.$new();
          const c = C.$new();
          I_0.s = 1;
          const V_2 = CreateDelegate(I_0, ($t, ...$a) => Probe$Closure1_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass1_0::<Run>b__0|32/0/1/void<int32>|", "System.Action<System.Int32>", 2, 1);
          c.add_Hit(V_2);
          await 0;
          c.Fire(x);
          return Math.imul(I_0.s, 11) + c.Count | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CountedEmpty() => Check(
        """
        sealed class C
        {
            public int Count;
            Action<int> list;
            public event Action<int> Hit
            {
                add
                {
                    Count++;
                    list += value;
                }

                remove
                {
                    Count--;
                    list -= value;
                }
            }

            public void Fire(int n)
            {
                list?.Invoke(n);
            }
        }

        public static int Run(int x)
        {
            var c = new C();
            int s = 1;
            Action<int> a = v => s += v;
            Action<int> b = v => s = s * 3 - v;
            c.Fire(x);
            return s * 11 + c.Count;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Probe$Closure1_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass1_0", "System.Object"], Probe$Closure1_0.prototype, null);
          }
          s = 0;
          static $new() {
            const $o = new Probe$Closure1_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          Count = 0;
          list = null;
          Fire(n) {
            (0, this.list)?.(n);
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
          const value = Probe$Closure1_0.$new();
          const c = C.$new();
          value.s = 1;
          c.Fire(x);
          return Math.imul(value.s, 11) + c.Count | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CountedSubscribe() => Check(
        """
        sealed class C
        {
            public int Count;
            Action<int> list;
            public event Action<int> Hit
            {
                add
                {
                    Count++;
                    list += value;
                }

                remove
                {
                    Count--;
                    list -= value;
                }
            }

            public void Fire(int n)
            {
                list?.Invoke(n);
            }
        }

        public static int Run(int x)
        {
            var c = new C();
            int s = 1;
            Action<int> a = v => s += v;
            Action<int> b = v => s = s * 3 - v;
            c.Hit += a;
            c.Fire(x);
            return s * 11 + c.Count;
        }
        """,
        """
        import { CombineDelegates, CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CastClass, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure1_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass1_0", "System.Object"], Probe$Closure1_0.prototype, null);
          }
          s = 0;
          static $new() {
            const $o = new Probe$Closure1_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0(v) {
            const s = EnsureNotNull(this).s;
            EnsureNotNull(this).s = s + v | 0;
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          Count = 0;
          list = null;
          add_Hit(value) {
            const count = this.Count;
            this.Count = count + 1 | 0;
            const action = CastClass(CombineDelegates(this.list, value), "System.Action<System.Int32>");
            this.list = action;
          }
          Fire(n) {
            (0, this.list)?.(n);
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
          const value = Probe$Closure1_0.$new();
          const c = C.$new();
          value.s = 1;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure1_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass1_0::<Run>b__0|32/0/1/void<int32>|", "System.Action<System.Int32>", 2, 1);
          c.add_Hit(callback);
          c.Fire(x);
          return Math.imul(value.s, 11) + c.Count | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CountedRemove() => Check(
        """
        sealed class C
        {
            public int Count;
            Action<int> list;
            public event Action<int> Hit
            {
                add
                {
                    Count++;
                    list += value;
                }

                remove
                {
                    Count--;
                    list -= value;
                }
            }

            public void Fire(int n)
            {
                list?.Invoke(n);
            }
        }

        public static int Run(int x)
        {
            var c = new C();
            int s = 1;
            Action<int> a = v => s += v;
            Action<int> b = v => s = s * 3 - v;
            c.Hit += a;
            c.Hit -= a;
            c.Fire(x);
            return s * 11 + c.Count;
        }
        """,
        """
        import { CombineDelegates, CreateDelegate, RemoveDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CastClass, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure1_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass1_0", "System.Object"], Probe$Closure1_0.prototype, null);
          }
          s = 0;
          static $new() {
            const $o = new Probe$Closure1_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0(v) {
            const s = EnsureNotNull(this).s;
            EnsureNotNull(this).s = s + v | 0;
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          Count = 0;
          list = null;
          add_Hit(value) {
            const count = this.Count;
            this.Count = count + 1 | 0;
            const action = CastClass(CombineDelegates(this.list, value), "System.Action<System.Int32>");
            this.list = action;
          }
          remove_Hit(value) {
            const count = this.Count;
            this.Count = count - 1 | 0;
            const action = CastClass(RemoveDelegate(this.list, value), "System.Action<System.Int32>");
            this.list = action;
          }
          Fire(n) {
            (0, this.list)?.(n);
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
          const value = Probe$Closure1_0.$new();
          const c = C.$new();
          value.s = 1;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure1_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass1_0::<Run>b__0|32/0/1/void<int32>|", "System.Action<System.Int32>", 2, 1);
          c.add_Hit(callback);
          c.remove_Hit(callback);
          c.Fire(x);
          return Math.imul(value.s, 11) + c.Count | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CountedDouble() => Check(
        """
        sealed class C
        {
            public int Count;
            Action<int> list;
            public event Action<int> Hit
            {
                add
                {
                    Count++;
                    list += value;
                }

                remove
                {
                    Count--;
                    list -= value;
                }
            }

            public void Fire(int n)
            {
                list?.Invoke(n);
            }
        }

        public static int Run(int x)
        {
            var c = new C();
            int s = 1;
            Action<int> a = v => s += v;
            Action<int> b = v => s = s * 3 - v;
            c.Hit += a;
            c.Hit += a;
            c.Fire(x);
            return s * 11 + c.Count;
        }
        """,
        """
        import { CombineDelegates, CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CastClass, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure1_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass1_0", "System.Object"], Probe$Closure1_0.prototype, null);
          }
          s = 0;
          static $new() {
            const $o = new Probe$Closure1_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0(v) {
            const s = EnsureNotNull(this).s;
            EnsureNotNull(this).s = s + v | 0;
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          Count = 0;
          list = null;
          add_Hit(value) {
            const count = this.Count;
            this.Count = count + 1 | 0;
            const action = CastClass(CombineDelegates(this.list, value), "System.Action<System.Int32>");
            this.list = action;
          }
          Fire(n) {
            (0, this.list)?.(n);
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
          const value = Probe$Closure1_0.$new();
          const c = C.$new();
          value.s = 1;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure1_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass1_0::<Run>b__0|32/0/1/void<int32>|", "System.Action<System.Int32>", 2, 1);
          c.add_Hit(callback);
          c.add_Hit(callback);
          c.Fire(x);
          return Math.imul(value.s, 11) + c.Count | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CountedRemoveOne() => Check(
        """
        sealed class C
        {
            public int Count;
            Action<int> list;
            public event Action<int> Hit
            {
                add
                {
                    Count++;
                    list += value;
                }

                remove
                {
                    Count--;
                    list -= value;
                }
            }

            public void Fire(int n)
            {
                list?.Invoke(n);
            }
        }

        public static int Run(int x)
        {
            var c = new C();
            int s = 1;
            Action<int> a = v => s += v;
            Action<int> b = v => s = s * 3 - v;
            c.Hit += a;
            c.Hit += a;
            c.Hit -= a;
            c.Fire(x);
            return s * 11 + c.Count;
        }
        """,
        """
        import { CombineDelegates, CreateDelegate, RemoveDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CastClass, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure1_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass1_0", "System.Object"], Probe$Closure1_0.prototype, null);
          }
          s = 0;
          static $new() {
            const $o = new Probe$Closure1_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0(v) {
            const s = EnsureNotNull(this).s;
            EnsureNotNull(this).s = s + v | 0;
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          Count = 0;
          list = null;
          add_Hit(value) {
            const count = this.Count;
            this.Count = count + 1 | 0;
            const action = CastClass(CombineDelegates(this.list, value), "System.Action<System.Int32>");
            this.list = action;
          }
          remove_Hit(value) {
            const count = this.Count;
            this.Count = count - 1 | 0;
            const action = CastClass(RemoveDelegate(this.list, value), "System.Action<System.Int32>");
            this.list = action;
          }
          Fire(n) {
            (0, this.list)?.(n);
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
          const value = Probe$Closure1_0.$new();
          const c = C.$new();
          value.s = 1;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure1_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass1_0::<Run>b__0|32/0/1/void<int32>|", "System.Action<System.Int32>", 2, 1);
          c.add_Hit(callback);
          c.add_Hit(callback);
          c.remove_Hit(callback);
          c.Fire(x);
          return Math.imul(value.s, 11) + c.Count | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CountedOrder() => Check(
        """
        sealed class C
        {
            public int Count;
            Action<int> list;
            public event Action<int> Hit
            {
                add
                {
                    Count++;
                    list += value;
                }

                remove
                {
                    Count--;
                    list -= value;
                }
            }

            public void Fire(int n)
            {
                list?.Invoke(n);
            }
        }

        public static int Run(int x)
        {
            var c = new C();
            int s = 1;
            Action<int> a = v => s += v;
            Action<int> b = v => s = s * 3 - v;
            c.Hit += a;
            c.Hit += b;
            c.Fire(x);
            return s * 11 + c.Count;
        }
        """,
        """
        import { CombineDelegates, CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CastClass, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure1_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass1_0", "System.Object"], Probe$Closure1_0.prototype, null);
          }
          s = 0;
          static $new() {
            const $o = new Probe$Closure1_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0(v) {
            const s = EnsureNotNull(this).s;
            EnsureNotNull(this).s = s + v | 0;
          }
          $lambda$Run$1(v) {
            const value = Math.imul(EnsureNotNull(this).s, 3) - v | 0;
            EnsureNotNull(this).s = value | 0;
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          Count = 0;
          list = null;
          add_Hit(value) {
            const count = this.Count;
            this.Count = count + 1 | 0;
            const action = CastClass(CombineDelegates(this.list, value), "System.Action<System.Int32>");
            this.list = action;
          }
          Fire(n) {
            (0, this.list)?.(n);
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
          const value = Probe$Closure1_0.$new();
          const c = C.$new();
          value.s = 1;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure1_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass1_0::<Run>b__0|32/0/1/void<int32>|", "System.Action<System.Int32>", 2, 1);
          const callback2 = CreateDelegate(value, ($t, ...$a) => Probe$Closure1_0.prototype.$lambda$Run$1.call($t, ...$a), "[Example]Probe/<>c__DisplayClass1_0::<Run>b__1|32/0/1/void<int32>|", "System.Action<System.Int32>", 2, 1);
          c.add_Hit(callback);
          c.add_Hit(callback2);
          c.Fire(x);
          return Math.imul(value.s, 11) + c.Count | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CountedReverse() => Check(
        """
        sealed class C
        {
            public int Count;
            Action<int> list;
            public event Action<int> Hit
            {
                add
                {
                    Count++;
                    list += value;
                }

                remove
                {
                    Count--;
                    list -= value;
                }
            }

            public void Fire(int n)
            {
                list?.Invoke(n);
            }
        }

        public static int Run(int x)
        {
            var c = new C();
            int s = 1;
            Action<int> a = v => s += v;
            Action<int> b = v => s = s * 3 - v;
            c.Hit += b;
            c.Hit += a;
            c.Fire(x);
            return s * 11 + c.Count;
        }
        """,
        """
        import { CombineDelegates, CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CastClass, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure1_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass1_0", "System.Object"], Probe$Closure1_0.prototype, null);
          }
          s = 0;
          static $new() {
            const $o = new Probe$Closure1_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0(v) {
            const s = EnsureNotNull(this).s;
            EnsureNotNull(this).s = s + v | 0;
          }
          $lambda$Run$1(v) {
            const value = Math.imul(EnsureNotNull(this).s, 3) - v | 0;
            EnsureNotNull(this).s = value | 0;
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          Count = 0;
          list = null;
          add_Hit(value) {
            const count = this.Count;
            this.Count = count + 1 | 0;
            const action = CastClass(CombineDelegates(this.list, value), "System.Action<System.Int32>");
            this.list = action;
          }
          Fire(n) {
            (0, this.list)?.(n);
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
          const value = Probe$Closure1_0.$new();
          const c = C.$new();
          value.s = 1;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure1_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass1_0::<Run>b__0|32/0/1/void<int32>|", "System.Action<System.Int32>", 2, 1);
          const callback2 = CreateDelegate(value, ($t, ...$a) => Probe$Closure1_0.prototype.$lambda$Run$1.call($t, ...$a), "[Example]Probe/<>c__DisplayClass1_0::<Run>b__1|32/0/1/void<int32>|", "System.Action<System.Int32>", 2, 1);
          c.add_Hit(callback2);
          c.add_Hit(callback);
          c.Fire(x);
          return Math.imul(value.s, 11) + c.Count | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CountedCombined() => Check(
        """
        sealed class C
        {
            public int Count;
            Action<int> list;
            public event Action<int> Hit
            {
                add
                {
                    Count++;
                    list += value;
                }

                remove
                {
                    Count--;
                    list -= value;
                }
            }

            public void Fire(int n)
            {
                list?.Invoke(n);
            }
        }

        public static int Run(int x)
        {
            var c = new C();
            int s = 1;
            Action<int> a = v => s += v;
            Action<int> b = v => s = s * 3 - v;
            c.Hit += a + b;
            c.Hit -= b;
            c.Fire(x);
            return s * 11 + c.Count;
        }
        """,
        """
        import { CombineDelegates, CreateDelegate, RemoveDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CastClass, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure1_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass1_0", "System.Object"], Probe$Closure1_0.prototype, null);
          }
          s = 0;
          static $new() {
            const $o = new Probe$Closure1_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0(v) {
            const s = EnsureNotNull(this).s;
            EnsureNotNull(this).s = s + v | 0;
          }
          $lambda$Run$1(v) {
            const value = Math.imul(EnsureNotNull(this).s, 3) - v | 0;
            EnsureNotNull(this).s = value | 0;
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          Count = 0;
          list = null;
          add_Hit(value) {
            const count = this.Count;
            this.Count = count + 1 | 0;
            const action = CastClass(CombineDelegates(this.list, value), "System.Action<System.Int32>");
            this.list = action;
          }
          remove_Hit(value) {
            const count = this.Count;
            this.Count = count - 1 | 0;
            const action = CastClass(RemoveDelegate(this.list, value), "System.Action<System.Int32>");
            this.list = action;
          }
          Fire(n) {
            (0, this.list)?.(n);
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
          const value = Probe$Closure1_0.$new();
          const c = C.$new();
          value.s = 1;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure1_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass1_0::<Run>b__0|32/0/1/void<int32>|", "System.Action<System.Int32>", 2, 1);
          const callback2 = CreateDelegate(value, ($t, ...$a) => Probe$Closure1_0.prototype.$lambda$Run$1.call($t, ...$a), "[Example]Probe/<>c__DisplayClass1_0::<Run>b__1|32/0/1/void<int32>|", "System.Action<System.Int32>", 2, 1);
          const action = CastClass(CombineDelegates(callback, callback2), "System.Action<System.Int32>");
          c.add_Hit(action);
          c.remove_Hit(callback2);
          c.Fire(x);
          return Math.imul(value.s, 11) + c.Count | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CountedInside() => Check(
        """
        sealed class C
        {
            public int Count;
            Action<int> list;
            public event Action<int> Hit
            {
                add
                {
                    Count++;
                    list += value;
                }

                remove
                {
                    Count--;
                    list -= value;
                }
            }

            public void Fire(int n)
            {
                list?.Invoke(n);
            }
        }

        public static int Run(int x)
        {
            var c = new C();
            int s = 1;
            Action<int> a = v => s += v;
            Action<int> b = v => s = s * 3 - v;
            c.Hit += v => c.Hit -= a;
            c.Hit += a;
            c.Fire(x);
            c.Fire(x);
            return s * 11 + c.Count;
        }
        """,
        """
        import { CombineDelegates, CreateDelegate, RemoveDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CastClass, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure1_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass1_0", "System.Object"], Probe$Closure1_0.prototype, null);
          }
          a = null;
          c = null;
          s = 0;
          static $new() {
            const $o = new Probe$Closure1_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0(v) {
            const s = EnsureNotNull(this).s;
            EnsureNotNull(this).s = s + v | 0;
          }
          $lambda$Run$2(v) {
            const c = EnsureNotNull(this).c;
            const a = EnsureNotNull(this).a;
            EnsureNotNull(c).remove_Hit(a);
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          Count = 0;
          list = null;
          add_Hit(value) {
            const count = this.Count;
            this.Count = count + 1 | 0;
            const action = CastClass(CombineDelegates(this.list, value), "System.Action<System.Int32>");
            this.list = action;
          }
          remove_Hit(value) {
            const count = this.Count;
            this.Count = count - 1 | 0;
            const action = CastClass(RemoveDelegate(this.list, value), "System.Action<System.Int32>");
            this.list = action;
          }
          Fire(n) {
            (0, this.list)?.(n);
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
          const value = Probe$Closure1_0.$new();
          const c3 = C.$new();
          value.c = c3;
          value.s = 1;
          const callback2 = CreateDelegate(value, ($t, ...$a) => Probe$Closure1_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass1_0::<Run>b__0|32/0/1/void<int32>|", "System.Action<System.Int32>", 2, 1);
          value.a = callback2;
          const c2 = value.c;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure1_0.prototype.$lambda$Run$2.call($t, ...$a), "[Example]Probe/<>c__DisplayClass1_0::<Run>b__2|32/0/1/void<int32>|", "System.Action<System.Int32>", 2, 1);
          EnsureNotNull(c2).add_Hit(callback);
          const c = value.c;
          const a = value.a;
          EnsureNotNull(c).add_Hit(a);
          EnsureNotNull(value.c).Fire(x);
          EnsureNotNull(value.c).Fire(x);
          return Math.imul(value.s, 11) + EnsureNotNull(value.c).Count | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CountedFinally() => Check(
        """
        sealed class C
        {
            public int Count;
            Action<int> list;
            public event Action<int> Hit
            {
                add
                {
                    Count++;
                    list += value;
                }

                remove
                {
                    Count--;
                    list -= value;
                }
            }

            public void Fire(int n)
            {
                list?.Invoke(n);
            }
        }

        public static int Run(int x)
        {
            var c = new C();
            int s = 1;
            Action<int> a = v => s += v;
            Action<int> b = v => s = s * 3 - v;
            try
            {
                c.Hit += a;
                c.Fire(x);
            }
            finally
            {
                c.Hit -= a;
            }

            c.Fire(x);
            return s * 11 + c.Count;
        }
        """,
        """
        import { CombineDelegates, CreateDelegate, RemoveDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CastClass, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure1_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass1_0", "System.Object"], Probe$Closure1_0.prototype, null);
          }
          s = 0;
          static $new() {
            const $o = new Probe$Closure1_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0(v) {
            const s = EnsureNotNull(this).s;
            EnsureNotNull(this).s = s + v | 0;
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          Count = 0;
          list = null;
          add_Hit(value) {
            const count = this.Count;
            this.Count = count + 1 | 0;
            const action = CastClass(CombineDelegates(this.list, value), "System.Action<System.Int32>");
            this.list = action;
          }
          remove_Hit(value) {
            const count = this.Count;
            this.Count = count - 1 | 0;
            const action = CastClass(RemoveDelegate(this.list, value), "System.Action<System.Int32>");
            this.list = action;
          }
          Fire(n) {
            (0, this.list)?.(n);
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
          const value = Probe$Closure1_0.$new();
          const c = C.$new();
          value.s = 1;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure1_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass1_0::<Run>b__0|32/0/1/void<int32>|", "System.Action<System.Int32>", 2, 1);
          try {
            c.add_Hit(callback);
            c.Fire(x);
          } finally {
            c.remove_Hit(callback);
          }
          c.Fire(x);
          return Math.imul(value.s, 11) + c.Count | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CountedLocked() => Check(
        """
        sealed class C
        {
            public int Count;
            Action<int> list;
            public event Action<int> Hit
            {
                add
                {
                    Count++;
                    list += value;
                }

                remove
                {
                    Count--;
                    list -= value;
                }
            }

            public void Fire(int n)
            {
                list?.Invoke(n);
            }
        }

        public static int Run(int x)
        {
            var c = new C();
            int s = 1;
            Action<int> a = v => s += v;
            Action<int> b = v => s = s * 3 - v;
            lock (c)
            {
                c.Hit += a;
                c.Fire(x);
            }

            return s * 11 + c.Count;
        }
        """,
        """
        import { CombineDelegates, CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { MonitorAcquire, MonitorExit } from "./bcl/MonitorModule.js";
        import { CastClass, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure1_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass1_0", "System.Object"], Probe$Closure1_0.prototype, null);
          }
          s = 0;
          static $new() {
            const $o = new Probe$Closure1_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0(v) {
            const s = EnsureNotNull(this).s;
            EnsureNotNull(this).s = s + v | 0;
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          Count = 0;
          list = null;
          add_Hit(value) {
            const count = this.Count;
            this.Count = count + 1 | 0;
            const action = CastClass(CombineDelegates(this.list, value), "System.Action<System.Int32>");
            this.list = action;
          }
          Fire(n) {
            (0, this.list)?.(n);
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
          const value = Probe$Closure1_0.$new();
          const c = C.$new();
          value.s = 1;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure1_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass1_0::<Run>b__0|32/0/1/void<int32>|", "System.Action<System.Int32>", 2, 1);
          const value2 = c;
          MonitorAcquire(value2);
          try {
            c.add_Hit(callback);
            c.Fire(x);
          } finally {
            MonitorExit(value2);
          }
          return Math.imul(value.s, 11) + c.Count | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CountedAwait() => Check(
        """
        sealed class C
        {
            public int Count;
            Action<int> list;
            public event Action<int> Hit
            {
                add
                {
                    Count++;
                    list += value;
                }

                remove
                {
                    Count--;
                    list -= value;
                }
            }

            public void Fire(int n)
            {
                list?.Invoke(n);
            }
        }

        public static async Task<int> Run(int x)
        {
            var c = new C();
            int s = 1;
            Action<int> a = v => s += v;
            Action<int> b = v => s = s * 3 - v;
            c.Hit += a;
            await Task.Yield();
            c.Fire(x);
            return s * 11 + c.Count;
        }
        """,
        """
        import { CombineDelegates, CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CastClass, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure1_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass1_0", "System.Object"], Probe$Closure1_0.prototype, null);
          }
          s = 0;
          static $new() {
            const $o = new Probe$Closure1_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0(v) {
            const s = EnsureNotNull(this).s;
            EnsureNotNull(this).s = s + v | 0;
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          Count = 0;
          list = null;
          add_Hit(value) {
            const count = this.Count;
            this.Count = count + 1 | 0;
            const action = CastClass(CombineDelegates(this.list, value), "System.Action<System.Int32>");
            this.list = action;
          }
          Fire(n) {
            (0, this.list)?.(n);
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export async function Run(x) {
          x = x | 0;
          const I_0 = Probe$Closure1_0.$new();
          const c = C.$new();
          I_0.s = 1;
          const V_2 = CreateDelegate(I_0, ($t, ...$a) => Probe$Closure1_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass1_0::<Run>b__0|32/0/1/void<int32>|", "System.Action<System.Int32>", 2, 1);
          c.add_Hit(V_2);
          await 0;
          c.Fire(x);
          return Math.imul(I_0.s, 11) + c.Count | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);
}
