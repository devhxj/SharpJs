using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax.SourceCases;

public sealed class DelegateSequenceTests : SyntaxTest
{
    [Fact]
    public Task StopOnThrow() => Check(
        """
        public static int Run(int x)
        {
            int trace = 0;
            Action first = () => trace = trace * 10 + 1;
            Action last = () => trace = trace * 10 + 2;
            Action fail = () =>
            {
                if (x < 0)
                    throw new InvalidOperationException();
                trace += x;
            };
            try
            {
                Action f = first + fail + last;
                f();
            }
            catch (InvalidOperationException)
            {
                trace += 100;
            }

            return trace;
        }
        """,
        """
        import { CombineDelegates, CreateDelegate } from "./bcl/DelegateModule.js";
        import { CreateException } from "./bcl/ExceptionModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CastClass, EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          trace = 0;
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0() {
            const value = Math.imul(EnsureNotNull(this).trace, 10) + 1 | 0;
            EnsureNotNull(this).trace = value | 0;
          }
          $lambda$Run$1() {
            const value = Math.imul(EnsureNotNull(this).trace, 10) + 2 | 0;
            EnsureNotNull(this).trace = value | 0;
          }
          $lambda$Run$2() {
            if ((EnsureNotNull(this).x | 0) < 0) {
              throw CreateException(["System.InvalidOperationException", "System.SystemException", "System.Exception", "System.Object"], "Operation is not valid due to the current state of the object.", null, null);
            }
            const trace = EnsureNotNull(this).trace;
            EnsureNotNull(this).trace = trace + EnsureNotNull(this).x | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          value.trace = 0;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/0/void|", "System.Action", 1, 0);
          const callback2 = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$1.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__1|32/0/0/void|", "System.Action", 1, 0);
          const callback3 = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$2.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__2|32/0/0/void|", "System.Action", 1, 0);
          try {
            EnsureNotNull(CastClass(CombineDelegates(CastClass(CombineDelegates(callback, callback3), "System.Action"), callback2), "System.Action"))();
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              const trace = value.trace;
              value.trace = trace + 100 | 0;
            } else
              throw $caught;
          }
          return value.trace;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RemoveFail() => Check(
        """
        public static int Run(int x)
        {
            int trace = 0;
            Action first = () => trace = trace * 10 + 1;
            Action last = () => trace = trace * 10 + 2;
            Action fail = () =>
            {
                if (x < 0)
                    throw new InvalidOperationException();
                trace += x;
            };
            try
            {
                Action f = first + fail + last;
                f -= fail;
                f();
            }
            catch (InvalidOperationException)
            {
                trace += 100;
            }

            return trace;
        }
        """,
        """
        import { CombineDelegates, CreateDelegate, RemoveDelegate } from "./bcl/DelegateModule.js";
        import { CreateException } from "./bcl/ExceptionModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CastClass, EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          trace = 0;
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0() {
            const value = Math.imul(EnsureNotNull(this).trace, 10) + 1 | 0;
            EnsureNotNull(this).trace = value | 0;
          }
          $lambda$Run$1() {
            const value = Math.imul(EnsureNotNull(this).trace, 10) + 2 | 0;
            EnsureNotNull(this).trace = value | 0;
          }
          $lambda$Run$2() {
            if ((EnsureNotNull(this).x | 0) < 0) {
              throw CreateException(["System.InvalidOperationException", "System.SystemException", "System.Exception", "System.Object"], "Operation is not valid due to the current state of the object.", null, null);
            }
            const trace = EnsureNotNull(this).trace;
            EnsureNotNull(this).trace = trace + EnsureNotNull(this).x | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          value.trace = 0;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/0/void|", "System.Action", 1, 0);
          const callback2 = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$1.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__1|32/0/0/void|", "System.Action", 1, 0);
          const callback3 = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$2.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__2|32/0/0/void|", "System.Action", 1, 0);
          try {
            EnsureNotNull(CastClass(RemoveDelegate(CastClass(CombineDelegates(CastClass(CombineDelegates(callback, callback3), "System.Action"), callback2), "System.Action"), callback3), "System.Action"))();
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              const trace = value.trace;
              value.trace = trace + 100 | 0;
            } else
              throw $caught;
          }
          return value.trace;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RemoveLastMatch() => Check(
        """
        public static int Run(int x)
        {
            int trace = 0;
            Action first = () => trace = trace * 10 + 1;
            Action last = () => trace = trace * 10 + 2;
            Action fail = () =>
            {
                if (x < 0)
                    throw new InvalidOperationException();
                trace += x;
            };
            try
            {
                Action f = first + last + first;
                f -= first;
                f();
            }
            catch (InvalidOperationException)
            {
                trace += 100;
            }

            return trace;
        }
        """,
        """
        import { CombineDelegates, CreateDelegate, RemoveDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CastClass, EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          trace = 0;
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0() {
            const value = Math.imul(EnsureNotNull(this).trace, 10) + 1 | 0;
            EnsureNotNull(this).trace = value | 0;
          }
          $lambda$Run$1() {
            const value = Math.imul(EnsureNotNull(this).trace, 10) + 2 | 0;
            EnsureNotNull(this).trace = value | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          value.trace = 0;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/0/void|", "System.Action", 1, 0);
          const callback2 = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$1.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__1|32/0/0/void|", "System.Action", 1, 0);
          try {
            EnsureNotNull(CastClass(RemoveDelegate(CastClass(CombineDelegates(CastClass(CombineDelegates(callback, callback2), "System.Action"), callback), "System.Action"), callback), "System.Action"))();
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              const trace = value.trace;
              value.trace = trace + 100 | 0;
            } else
              throw $caught;
          }
          return value.trace;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RemoveGroup() => Check(
        """
        public static int Run(int x)
        {
            int trace = 0;
            Action first = () => trace = trace * 10 + 1;
            Action last = () => trace = trace * 10 + 2;
            Action fail = () =>
            {
                if (x < 0)
                    throw new InvalidOperationException();
                trace += x;
            };
            try
            {
                Action f = first + last + first + last;
                f -= first + last;
                f();
            }
            catch (InvalidOperationException)
            {
                trace += 100;
            }

            return trace;
        }
        """,
        """
        import { CombineDelegates, CreateDelegate, RemoveDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CastClass, EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          trace = 0;
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0() {
            const value = Math.imul(EnsureNotNull(this).trace, 10) + 1 | 0;
            EnsureNotNull(this).trace = value | 0;
          }
          $lambda$Run$1() {
            const value = Math.imul(EnsureNotNull(this).trace, 10) + 2 | 0;
            EnsureNotNull(this).trace = value | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          value.trace = 0;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/0/void|", "System.Action", 1, 0);
          const callback2 = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$1.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__1|32/0/0/void|", "System.Action", 1, 0);
          try {
            EnsureNotNull(CastClass(RemoveDelegate(CastClass(CombineDelegates(CastClass(CombineDelegates(CastClass(CombineDelegates(callback, callback2), "System.Action"), callback), "System.Action"), callback2), "System.Action"), CastClass(CombineDelegates(callback, callback2), "System.Action")), "System.Action"))();
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              const trace = value.trace;
              value.trace = trace + 100 | 0;
            } else
              throw $caught;
          }
          return value.trace;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task DuringInvoke() => Check(
        """
        public static int Run(int x)
        {
            int trace = 0;
            Action first = () => trace = trace * 10 + 1;
            Action last = () => trace = trace * 10 + 2;
            Action fail = () =>
            {
                if (x < 0)
                    throw new InvalidOperationException();
                trace += x;
            };
            try
            {
                Action f = first;
                f += () => f -= last;
                f += last;
                f();
                f();
            }
            catch (InvalidOperationException)
            {
                trace += 100;
            }

            return trace;
        }
        """,
        """
        import { CombineDelegates, CreateDelegate, RemoveDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CastClass, EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          last = null;
          trace = 0;
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0() {
            const value = Math.imul(EnsureNotNull(this).trace, 10) + 1 | 0;
            EnsureNotNull(this).trace = value | 0;
          }
          $lambda$Run$1() {
            const value = Math.imul(EnsureNotNull(this).trace, 10) + 2 | 0;
            EnsureNotNull(this).trace = value | 0;
          }
        }

        class Probe$Closure0_1 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_1", "System.Object"], Probe$Closure0_1.prototype, null);
          }
          CS$_3C_3E8__locals1 = null;
          f = null;
          static $new() {
            const $o = new Probe$Closure0_1;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$3() {
            const action = CastClass(RemoveDelegate(EnsureNotNull(this).f, EnsureNotNull(EnsureNotNull(this).CS$_3C_3E8__locals1).last), "System.Action");
            EnsureNotNull(this).f = action;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          value.trace = 0;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/0/void|", "System.Action", 1, 0);
          const callback2 = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$1.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__1|32/0/0/void|", "System.Action", 1, 0);
          value.last = callback2;
          try {
            const value2 = Probe$Closure0_1.$new();
            value2.CS$_3C_3E8__locals1 = value;
            value2.f = callback;
            const action2 = CastClass(CombineDelegates(value2.f, CreateDelegate(value2, ($t, ...$a) => Probe$Closure0_1.prototype.$lambda$Run$3.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_1::<Run>b__3|32/0/0/void|", "System.Action", 1, 0)), "System.Action");
            value2.f = action2;
            const action = CastClass(CombineDelegates(value2.f, EnsureNotNull(value2.CS$_3C_3E8__locals1).last), "System.Action");
            value2.f = action;
            EnsureNotNull(value2.f)();
            EnsureNotNull(value2.f)();
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              const trace = value.trace;
              value.trace = trace + 100 | 0;
            } else
              throw $caught;
          }
          return value.trace;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task Snapshot() => Check(
        """
        public static int Run(int x)
        {
            int trace = 0;
            Action first = () => trace = trace * 10 + 1;
            Action last = () => trace = trace * 10 + 2;
            Action fail = () =>
            {
                if (x < 0)
                    throw new InvalidOperationException();
                trace += x;
            };
            try
            {
                Action f = first + last;
                var snapshot = f;
                f -= first;
                snapshot();
                f();
            }
            catch (InvalidOperationException)
            {
                trace += 100;
            }

            return trace;
        }
        """,
        """
        import { CombineDelegates, CreateDelegate, RemoveDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CastClass, EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          trace = 0;
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0() {
            const value = Math.imul(EnsureNotNull(this).trace, 10) + 1 | 0;
            EnsureNotNull(this).trace = value | 0;
          }
          $lambda$Run$1() {
            const value = Math.imul(EnsureNotNull(this).trace, 10) + 2 | 0;
            EnsureNotNull(this).trace = value | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          value.trace = 0;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/0/void|", "System.Action", 1, 0);
          const callback2 = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$1.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__1|32/0/0/void|", "System.Action", 1, 0);
          try {
            const action2 = CastClass(CombineDelegates(callback, callback2), "System.Action");
            const value2 = action2;
            const action = CastClass(RemoveDelegate(action2, callback), "System.Action");
            EnsureNotNull(value2)();
            EnsureNotNull(action)();
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              const trace = value.trace;
              value.trace = trace + 100 | 0;
            } else
              throw $caught;
          }
          return value.trace;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task InvocationList() => Check(
        """
        public static int Run(int x)
        {
            int trace = 0;
            Action first = () => trace = trace * 10 + 1;
            Action last = () => trace = trace * 10 + 2;
            Action fail = () =>
            {
                if (x < 0)
                    throw new InvalidOperationException();
                trace += x;
            };
            try
            {
                Action f = first + fail + last;
                foreach (Action entry in f.GetInvocationList())
                {
                    try
                    {
                        entry();
                    }
                    catch (InvalidOperationException)
                    {
                        trace += 7;
                    }
                }
            }
            catch (InvalidOperationException)
            {
                trace += 100;
            }

            return trace;
        }
        """,
        """
        import { CreateArray, GetArrayElement } from "./bcl/ArrayModule.js";
        import { CombineDelegates, CreateDelegate, InvocationList } from "./bcl/DelegateModule.js";
        import { CreateException } from "./bcl/ExceptionModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CastClass, EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          trace = 0;
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0() {
            const value = Math.imul(EnsureNotNull(this).trace, 10) + 1 | 0;
            EnsureNotNull(this).trace = value | 0;
          }
          $lambda$Run$1() {
            const value = Math.imul(EnsureNotNull(this).trace, 10) + 2 | 0;
            EnsureNotNull(this).trace = value | 0;
          }
          $lambda$Run$2() {
            if ((EnsureNotNull(this).x | 0) < 0) {
              throw CreateException(["System.InvalidOperationException", "System.SystemException", "System.Exception", "System.Object"], "Operation is not valid due to the current state of the object.", null, null);
            }
            const trace = EnsureNotNull(this).trace;
            EnsureNotNull(this).trace = trace + EnsureNotNull(this).x | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          value.trace = 0;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/0/void|", "System.Action", 1, 0);
          const callback2 = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$1.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__1|32/0/0/void|", "System.Action", 1, 0);
          const callback3 = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$2.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__2|32/0/0/void|", "System.Action", 1, 0);
          try {
            const array = InvocationList(CastClass(CombineDelegates(CastClass(CombineDelegates(callback, callback3), "System.Action"), callback2), "System.Action"), "System.Delegate[]", $array$System_2EDelegate);
            for (let i = 0; i < (EnsureNotNull(array).length | 0); i++) {
              const action = CastClass(GetArrayElement(array, i, false), "System.Action");
              try {
                EnsureNotNull(action)();
              } catch ($caught) {
                if (IsInstance($caught, "System.InvalidOperationException") !== null) {
                  const trace2 = value.trace;
                  value.trace = trace2 + 7 | 0;
                } else
                  throw $caught;
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              const trace = value.trace;
              value.trace = trace + 100 | 0;
            } else
              throw $caught;
          }
          return value.trace;
        }

        function $array$System_2EDelegate($length) {
          return CreateArray(null, $length, "System.Delegate", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);
}
