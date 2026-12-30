using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax;

public sealed class PatternScopeTests : SyntaxTest
{
    [Fact]
    public Task RangeFilter() => Check(
        """
        public static int Run(int x)
        {
            int a = x;
            try
            {
                throw new Exception();
            }
            catch (Exception)when (a is >= 0 and < 3)
            {
                return x;
            }
            catch
            {
                return -7;
            }
        }
        """,
        """
        import { CreateException, EnterHandler, LeaveHandler, MatchHandler } from "./bcl/ExceptionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let merged;
          const value = x;
          {
            const $frame = EnterHandler($caught => {
              try {
                if ((() => {
                  if (IsInstance($caught, "System.Exception") === null) {
                    merged = 0;
                  } else {
                    merged = value >= 0 && value < 3 ? 1 : 0;
                  }
                  return merged;
                })()) {
                  return 0;
                }
              } catch { }
              return 1;
              return -1;
            });
            try {
              try {
                throw CreateException(["System.Exception", "System.Object"], "Exception of type 'System.Exception' was thrown.", null, null);
              } finally {
                LeaveHandler($frame);
              }
            } catch ($caught) {
              const $match = MatchHandler($frame, $caught);
              if ($match === 0) {
                return x;
              } else if ($match === 1) {
                return -7;
              } else
                throw $caught;
            }
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RangeLambda() => Check(
        """
        public static int Run(int x)
        {
            int a = x;
            Func<bool> match = () => a is >= 0 and < 3;
            return match() ? x : 7;
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          a = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0() {
            return (EnsureNotNull(this).a | 0) >= 0 && (EnsureNotNull(this).a | 0) < 3 ? 1 : 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.a = x | 0;
          return CreateDelegate(value, ($t, ...$a) => Boolean(Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a)), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/0/bool|", "System.Func<System.Boolean>", 1, 0)() ? x : 7;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RangeRepeat() => Check(
        """
        public static int Run(int x)
        {
            int a = x;
            int sum = 0;
            for (int i = 0; i < 3; i++)
            {
                if (a is >= 0 and < 3)
                    sum += i + x;
                else
                    sum--;
            }

            return sum;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          const value = x;
          let total = 0;
          for (let i = 0; i < 3; i++) {
            total = !(value < 0) && value < 3 ? total + (i + x | 0) | 0 : total - 1 | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RangeAssign() => Check(
        """
        public static int Run(int x)
        {
            int a = x;
            int y = 0;
            if (a is >= 0 and < 3)
                y = x++;
            else
                y = --x;
            return y * 10 + x;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let result;
          const value = x;
          if (!((value | 0) < 0) && (value | 0) < 3) {
            const value3 = x;
            x = value3 + 1 | 0;
            result = value3;
          } else {
            const value2 = x - 1 | 0;
            x = value2;
            result = value2;
          }
          return Math.imul(result, 10) + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RangeFinally() => Check(
        """
        public static int Run(int x)
        {
            int a = x;
            int v = x;
            try
            {
                v *= 2;
            }
            finally
            {
                if (a is >= 0 and < 3)
                    v++;
            }

            return v;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          const value = x;
          let total = x;
          try {
            total = Math.imul(total, 2);
          } finally {
            if (!(value < 0) && !(value >= 3)) {
              total = total + 1 | 0;
            }
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RangeAsync() => Check(
        """
        public static async Task<int> Run(int x)
        {
            int a = x;
            await Task.Yield();
            return a is >= 0 and < 3 ? x + 1 : -1;
        }
        """,
        """
        export async function Run(x) {
          x = x | 0;
          await 0;
          return !(x < 0) && x < 3 ? x + 1 | 0 : -1;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task UnionFilter() => Check(
        """
        public static int Run(int x)
        {
            int a = x;
            try
            {
                throw new Exception();
            }
            catch (Exception)when (a is -1 or 2 or 4)
            {
                return x;
            }
            catch
            {
                return -7;
            }
        }
        """,
        """
        import { CreateException, EnterHandler, LeaveHandler, MatchHandler } from "./bcl/ExceptionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let merged;
          const value = x;
          {
            const $frame = EnterHandler($caught => {
              try {
                if ((() => {
                  if (IsInstance($caught, "System.Exception") === null) {
                    merged = 0;
                  } else {
                    merged = value === 2 || value === 4 || value === -1 ? 1 : 0;
                  }
                  return merged;
                })()) {
                  return 0;
                }
              } catch { }
              return 1;
              return -1;
            });
            try {
              try {
                throw CreateException(["System.Exception", "System.Object"], "Exception of type 'System.Exception' was thrown.", null, null);
              } finally {
                LeaveHandler($frame);
              }
            } catch ($caught) {
              const $match = MatchHandler($frame, $caught);
              if ($match === 0) {
                return x;
              } else if ($match === 1) {
                return -7;
              } else
                throw $caught;
            }
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task UnionLambda() => Check(
        """
        public static int Run(int x)
        {
            int a = x;
            Func<bool> match = () => a is -1 or 2 or 4;
            return match() ? x : 7;
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          a = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0() {
            return (EnsureNotNull(this).a | 0) === 2 || (EnsureNotNull(this).a | 0) === 4 || (EnsureNotNull(this).a | 0) === -1 ? 1 : 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.a = x | 0;
          return CreateDelegate(value, ($t, ...$a) => Boolean(Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a)), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/0/bool|", "System.Func<System.Boolean>", 1, 0)() ? x : 7;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task UnionRepeat() => Check(
        """
        public static int Run(int x)
        {
            int a = x;
            int sum = 0;
            for (int i = 0; i < 3; i++)
            {
                if (a is -1 or 2 or 4)
                    sum += i + x;
                else
                    sum--;
            }

            return sum;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          const value = x;
          let total = 0;
          for (let i = 0; i < 3; i++) {
            total = value !== 2 && (value !== 4 && value !== -1) ? total - 1 | 0 : total + (i + x | 0) | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task UnionAssign() => Check(
        """
        public static int Run(int x)
        {
            int a = x;
            int y = 0;
            if (a is -1 or 2 or 4)
                y = x++;
            else
                y = --x;
            return y * 10 + x;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let result;
          const value = x;
          if ((value | 0) !== 2 && ((value | 0) !== 4 && (value | 0) !== -1)) {
            const value2 = x - 1 | 0;
            x = value2;
            result = value2;
          } else {
            const value3 = x;
            x = value3 + 1 | 0;
            result = value3;
          }
          return Math.imul(result, 10) + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task UnionFinally() => Check(
        """
        public static int Run(int x)
        {
            int a = x;
            int v = x;
            try
            {
                v *= 2;
            }
            finally
            {
                if (a is -1 or 2 or 4)
                    v++;
            }

            return v;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          const value = x;
          let total = x;
          try {
            total = Math.imul(total, 2);
          } finally {
            if (!(value !== 2 && (value !== 4 && value !== -1))) {
              total = total + 1 | 0;
            }
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task UnionAsync() => Check(
        """
        public static async Task<int> Run(int x)
        {
            int a = x;
            await Task.Yield();
            return a is -1 or 2 or 4 ? x + 1 : -1;
        }
        """,
        """
        export async function Run(x) {
          x = x | 0;
          await 0;
          return x !== 2 && (x !== 4 && x !== -1) ? -1 : x + 1 | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NotFilter() => Check(
        """
        public static int Run(int x)
        {
            int a = x;
            try
            {
                throw new Exception();
            }
            catch (Exception)when (a is not (0 or 1))
            {
                return x;
            }
            catch
            {
                return -7;
            }
        }
        """,
        """
        import { CreateException, EnterHandler, LeaveHandler, MatchHandler } from "./bcl/ExceptionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let merged;
          const value = x;
          {
            const $frame = EnterHandler($caught => {
              try {
                if ((() => {
                  if (IsInstance($caught, "System.Exception") === null) {
                    merged = 0;
                  } else {
                    merged = (value && value !== 1 ? 1 : 0) !== 0 ? 1 : 0;
                  }
                  return merged;
                })()) {
                  return 0;
                }
              } catch { }
              return 1;
              return -1;
            });
            try {
              try {
                throw CreateException(["System.Exception", "System.Object"], "Exception of type 'System.Exception' was thrown.", null, null);
              } finally {
                LeaveHandler($frame);
              }
            } catch ($caught) {
              const $match = MatchHandler($frame, $caught);
              if ($match === 0) {
                return x;
              } else if ($match === 1) {
                return -7;
              } else
                throw $caught;
            }
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NotLambda() => Check(
        """
        public static int Run(int x)
        {
            int a = x;
            Func<bool> match = () => a is not (0 or 1);
            return match() ? x : 7;
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          a = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0() {
            return EnsureNotNull(this).a && (EnsureNotNull(this).a | 0) !== 1 ? 1 : 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.a = x | 0;
          return CreateDelegate(value, ($t, ...$a) => Boolean(Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a)), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/0/bool|", "System.Func<System.Boolean>", 1, 0)() ? x : 7;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NotRepeat() => Check(
        """
        public static int Run(int x)
        {
            int a = x;
            int sum = 0;
            for (int i = 0; i < 3; i++)
            {
                if (a is not (0 or 1))
                    sum += i + x;
                else
                    sum--;
            }

            return sum;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          const value = x;
          let total = 0;
          for (let i = 0; i < 3; i++) {
            total = value && value !== 1 ? total + (i + x | 0) | 0 : total - 1 | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NotAssign() => Check(
        """
        public static int Run(int x)
        {
            int a = x;
            int y = 0;
            if (a is not (0 or 1))
                y = x++;
            else
                y = --x;
            return y * 10 + x;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let result;
          const value = x;
          if (value && (value | 0) !== 1) {
            const value3 = x;
            x = value3 + 1 | 0;
            result = value3;
          } else {
            const value2 = x - 1 | 0;
            x = value2;
            result = value2;
          }
          return Math.imul(result, 10) + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NotFinally() => Check(
        """
        public static int Run(int x)
        {
            int a = x;
            int v = x;
            try
            {
                v *= 2;
            }
            finally
            {
                if (a is not (0 or 1))
                    v++;
            }

            return v;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          const value = x;
          let total = x;
          try {
            total = Math.imul(total, 2);
          } finally {
            if (value && value !== 1) {
              total = total + 1 | 0;
            }
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NotAsync() => Check(
        """
        public static async Task<int> Run(int x)
        {
            int a = x;
            await Task.Yield();
            return a is not (0 or 1) ? x + 1 : -1;
        }
        """,
        """
        export async function Run(x) {
          x = x | 0;
          await 0;
          return x && x !== 1 ? x + 1 | 0 : -1;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NullableFilter() => Check(
        """
        public static int Run(int x)
        {
            int? a = x < 0 ? null : x;
            try
            {
                throw new Exception();
            }
            catch (Exception)when (a is> 0)
            {
                return x;
            }
            catch
            {
                return -7;
            }
        }
        """,
        """
        import { CreateException, EnterHandler, LeaveHandler, MatchHandler } from "./bcl/ExceptionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let merged;
          let value = x >= 0 ? x : null;
          {
            const $frame = EnterHandler($caught => {
              try {
                if ((() => {
                  if (IsInstance($caught, "System.Exception") === null) {
                    merged = 0;
                  } else {
                    merged = (value ?? null) !== null && ((value ?? 0) | 0) > 0 ? 1 : 0;
                  }
                  return merged;
                })()) {
                  return 0;
                }
              } catch { }
              return 1;
              return -1;
            });
            try {
              try {
                throw CreateException(["System.Exception", "System.Object"], "Exception of type 'System.Exception' was thrown.", null, null);
              } finally {
                LeaveHandler($frame);
              }
            } catch ($caught) {
              const $match = MatchHandler($frame, $caught);
              if ($match === 0) {
                return x;
              } else if ($match === 1) {
                return -7;
              } else
                throw $caught;
            }
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NullableLambda() => Check(
        """
        public static int Run(int x)
        {
            int? a = x < 0 ? null : x;
            Func<bool> match = () => a is> 0;
            return match() ? x : 7;
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          a = null;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0() {
            return (EnsureNotNull(this).a ?? null) !== null && ((EnsureNotNull(this).a ?? 0) | 0) > 0 ? 1 : 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value2 = Probe$Closure0_0.$new();
          const value = value2;
          const result = x >= 0 ? x : null;
          value.a = result;
          return CreateDelegate(value2, ($t, ...$a) => Boolean(Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a)), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/0/bool|", "System.Func<System.Boolean>", 1, 0)() ? x : 7;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NullableRepeat() => Check(
        """
        public static int Run(int x)
        {
            int? a = x < 0 ? null : x;
            int sum = 0;
            for (int i = 0; i < 3; i++)
            {
                if (a is> 0)
                    sum += i + x;
                else
                    sum--;
            }

            return sum;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let value = x >= 0 ? x : null;
          let total = 0;
          for (let i = 0; i < 3; i++) {
            total = (value ?? null) !== null && ((value ?? 0) | 0) > 0 ? total + (i + x | 0) | 0 : total - 1 | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NullableAssign() => Check(
        """
        public static int Run(int x)
        {
            int? a = x < 0 ? null : x;
            int y = 0;
            if (a is> 0)
                y = x++;
            else
                y = --x;
            return y * 10 + x;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let result;
          let value = (x | 0) >= 0 ? x : null;
          if ((value ?? null) !== null && ((value ?? 0) | 0) > 0) {
            const value3 = x;
            x = value3 + 1 | 0;
            result = value3;
          } else {
            const value2 = x - 1 | 0;
            x = value2;
            result = value2;
          }
          return Math.imul(result, 10) + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NullableFinally() => Check(
        """
        public static int Run(int x)
        {
            int? a = x < 0 ? null : x;
            int v = x;
            try
            {
                v *= 2;
            }
            finally
            {
                if (a is> 0)
                    v++;
            }

            return v;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let value = x >= 0 ? x : null;
          let total = x;
          try {
            total = Math.imul(total, 2);
          } finally {
            if ((value ?? null) !== null && !(((value ?? 0) | 0) <= 0)) {
              total = total + 1 | 0;
            }
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NullableAsync() => Check(
        """
        public static async Task<int> Run(int x)
        {
            int? a = x < 0 ? null : x;
            await Task.Yield();
            return a is> 0 ? x + 1 : -1;
        }
        """,
        """
        export async function Run(x) {
          x = x | 0;
          let a = x >= 0 ? x : null;
          await 0;
          return (a ?? null) !== null && ((a ?? 0) | 0) > 0 ? x + 1 | 0 : -1;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NullFilter() => Check(
        """
        public static int Run(int x)
        {
            int? a = x < 0 ? null : x;
            try
            {
                throw new Exception();
            }
            catch (Exception)when (a is null)
            {
                return x;
            }
            catch
            {
                return -7;
            }
        }
        """,
        """
        import { CreateException, EnterHandler, LeaveHandler, MatchHandler } from "./bcl/ExceptionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let value = x >= 0 ? x : null;
          {
            const $frame = EnterHandler($caught => {
              try {
                if ((() => {
                  const result = IsInstance($caught, "System.Exception") !== null && (value ?? null) === null ? 1 : 0;
                  return result;
                })()) {
                  return 0;
                }
              } catch { }
              return 1;
              return -1;
            });
            try {
              try {
                throw CreateException(["System.Exception", "System.Object"], "Exception of type 'System.Exception' was thrown.", null, null);
              } finally {
                LeaveHandler($frame);
              }
            } catch ($caught) {
              const $match = MatchHandler($frame, $caught);
              if ($match === 0) {
                return x;
              } else if ($match === 1) {
                return -7;
              } else
                throw $caught;
            }
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NullLambda() => Check(
        """
        public static int Run(int x)
        {
            int? a = x < 0 ? null : x;
            Func<bool> match = () => a is null;
            return match() ? x : 7;
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          a = null;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0() {
            return (EnsureNotNull(this).a ?? null) === null ? 1 : 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value2 = Probe$Closure0_0.$new();
          const value = value2;
          const result = x >= 0 ? x : null;
          value.a = result;
          return CreateDelegate(value2, ($t, ...$a) => Boolean(Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a)), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/0/bool|", "System.Func<System.Boolean>", 1, 0)() ? x : 7;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NullRepeat() => Check(
        """
        public static int Run(int x)
        {
            int? a = x < 0 ? null : x;
            int sum = 0;
            for (int i = 0; i < 3; i++)
            {
                if (a is null)
                    sum += i + x;
                else
                    sum--;
            }

            return sum;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let value = x >= 0 ? x : null;
          let total = 0;
          for (let i = 0; i < 3; i++) {
            total = (value ?? null) === null ? total + (i + x | 0) | 0 : total - 1 | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NullAssign() => Check(
        """
        public static int Run(int x)
        {
            int? a = x < 0 ? null : x;
            int y = 0;
            if (a is null)
                y = x++;
            else
                y = --x;
            return y * 10 + x;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let result;
          let value = (x | 0) >= 0 ? x : null;
          if ((value ?? null) === null) {
            const value3 = x;
            x = value3 + 1 | 0;
            result = value3;
          } else {
            const value2 = x - 1 | 0;
            x = value2;
            result = value2;
          }
          return Math.imul(result, 10) + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NullFinally() => Check(
        """
        public static int Run(int x)
        {
            int? a = x < 0 ? null : x;
            int v = x;
            try
            {
                v *= 2;
            }
            finally
            {
                if (a is null)
                    v++;
            }

            return v;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let value = x >= 0 ? x : null;
          let total = x;
          try {
            total = Math.imul(total, 2);
          } finally {
            if ((value ?? null) === null) {
              total = total + 1 | 0;
            }
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NullAsync() => Check(
        """
        public static async Task<int> Run(int x)
        {
            int? a = x < 0 ? null : x;
            await Task.Yield();
            return a is null ? x + 1 : -1;
        }
        """,
        """
        export async function Run(x) {
          x = x | 0;
          let a = x >= 0 ? x : null;
          await 0;
          return (a ?? null) !== null ? -1 : x + 1 | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task BoxFilter() => Check(
        """
        public static int Run(int x)
        {
            object a = x < 0 ? null : x;
            try
            {
                throw new Exception();
            }
            catch (Exception)when (a is int and > 0)
            {
                return x;
            }
            catch
            {
                return -7;
            }
        }
        """,
        """
        import { CreateException, EnterHandler, LeaveHandler, MatchHandler } from "./bcl/ExceptionModule.js";
        import { Box, IsInstance, UnboxAny } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let merged;
          const value = x >= 0 ? Box("System.Int32", x, true) : null;
          {
            const $frame = EnterHandler($caught => {
              try {
                if ((() => {
                  if (IsInstance($caught, "System.Exception") === null) {
                    merged = 0;
                  } else {
                    merged = IsInstance(value, "System.Int32") !== null && (UnboxAny(value, "System.Int32", true) | 0) > 0 ? 1 : 0;
                  }
                  return merged;
                })()) {
                  return 0;
                }
              } catch { }
              return 1;
              return -1;
            });
            try {
              try {
                throw CreateException(["System.Exception", "System.Object"], "Exception of type 'System.Exception' was thrown.", null, null);
              } finally {
                LeaveHandler($frame);
              }
            } catch ($caught) {
              const $match = MatchHandler($frame, $caught);
              if ($match === 0) {
                return x;
              } else if ($match === 1) {
                return -7;
              } else
                throw $caught;
            }
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task BoxLambda() => Check(
        """
        public static int Run(int x)
        {
            object a = x < 0 ? null : x;
            Func<bool> match = () => a is int and > 0;
            return match() ? x : 7;
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Box, EnsureNotNull, IsInstance, UnboxAny } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          a = null;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0() {
            return IsInstance(EnsureNotNull(this).a, "System.Int32") !== null && (UnboxAny(EnsureNotNull(this).a, "System.Int32", true) | 0) > 0 ? 1 : 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value2 = Probe$Closure0_0.$new();
          const value = value2;
          const result = x >= 0 ? Box("System.Int32", x, true) : null;
          value.a = result;
          return CreateDelegate(value2, ($t, ...$a) => Boolean(Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a)), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/0/bool|", "System.Func<System.Boolean>", 1, 0)() ? x : 7;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task BoxRepeat() => Check(
        """
        public static int Run(int x)
        {
            object a = x < 0 ? null : x;
            int sum = 0;
            for (int i = 0; i < 3; i++)
            {
                if (a is int and > 0)
                    sum += i + x;
                else
                    sum--;
            }

            return sum;
        }
        """,
        """
        import { Box, IsInstance, UnboxAny } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x >= 0 ? Box("System.Int32", x, true) : null;
          let total = 0;
          for (let i = 0; i < 3; i++) {
            total = IsInstance(value, "System.Int32") !== null && (UnboxAny(value, "System.Int32", true) | 0) > 0 ? total + (i + x | 0) | 0 : total - 1 | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task BoxAssign() => Check(
        """
        public static int Run(int x)
        {
            object a = x < 0 ? null : x;
            int y = 0;
            if (a is int and > 0)
                y = x++;
            else
                y = --x;
            return y * 10 + x;
        }
        """,
        """
        import { Box, IsInstance, UnboxAny } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let result;
          const value = (x | 0) >= 0 ? Box("System.Int32", x, true) : null;
          if (IsInstance(value, "System.Int32") !== null && (UnboxAny(value, "System.Int32", true) | 0) > 0) {
            const value3 = x;
            x = value3 + 1 | 0;
            result = value3;
          } else {
            const value2 = x - 1 | 0;
            x = value2;
            result = value2;
          }
          return Math.imul(result, 10) + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task BoxFinally() => Check(
        """
        public static int Run(int x)
        {
            object a = x < 0 ? null : x;
            int v = x;
            try
            {
                v *= 2;
            }
            finally
            {
                if (a is int and > 0)
                    v++;
            }

            return v;
        }
        """,
        """
        import { Box, IsInstance, UnboxAny } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x >= 0 ? Box("System.Int32", x, true) : null;
          let total = x;
          try {
            total = Math.imul(total, 2);
          } finally {
            if (IsInstance(value, "System.Int32") !== null && !((UnboxAny(value, "System.Int32", true) | 0) <= 0)) {
              total = total + 1 | 0;
            }
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task BoxAsync() => Check(
        """
        public static async Task<int> Run(int x)
        {
            object a = x < 0 ? null : x;
            await Task.Yield();
            return a is int and > 0 ? x + 1 : -1;
        }
        """,
        """
        import { Box, IsInstance, UnboxAny } from "./bcl/RuntimeModule.js";

        export async function Run(x) {
          x = x | 0;
          const a = x >= 0 ? Box("System.Int32", x, true) : null;
          await 0;
          return IsInstance(a, "System.Int32") !== null && (UnboxAny(a, "System.Int32", true) | 0) > 0 ? x + 1 | 0 : -1;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TextFilter() => Check(
        """
        public static int Run(int x)
        {
            object a = x < 0 ? null : x == 0 ? "" : "hi";
            try
            {
                throw new Exception();
            }
            catch (Exception)when (a is string { Length: > 0 })
            {
                return x;
            }
            catch
            {
                return -7;
            }
        }
        """,
        """
        import { CreateException, EnterHandler, LeaveHandler, MatchHandler } from "./bcl/ExceptionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          let text;
          let merged;
          let merged2;
          if (x >= 0) {
            merged = x ? "hi" : "";
          } else {
            merged = null;
          }
          const value = merged;
          {
            const $frame = EnterHandler($caught => {
              try {
                if ((() => {
                  if (IsInstance($caught, "System.Exception") === null) {
                    merged2 = 0;
                  } else {
                    const string = IsInstance(value, "System.String");
                    merged2 = ((string ?? null) !== null && (text = string, 1) && (_108a0cebdc4430d6(text) | 0) > 0 ? 1 : 0) !== 0 ? 1 : 0;
                  }
                  return merged2;
                })()) {
                  return 0;
                }
              } catch { }
              return 1;
              return -1;
            });
            try {
              try {
                throw CreateException(["System.Exception", "System.Object"], "Exception of type 'System.Exception' was thrown.", null, null);
              } finally {
                LeaveHandler($frame);
              }
            } catch ($caught) {
              const $match = MatchHandler($frame, $caught);
              if ($match === 0) {
                return x;
              } else if ($match === 1) {
                return -7;
              } else
                throw $caught;
            }
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TextLambda() => Check(
        """
        public static int Run(int x)
        {
            object a = x < 0 ? null : x == 0 ? "" : "hi";
            Func<bool> match = () => a is string { Length: > 0 };
            return match() ? x : 7;
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          a = null;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0() {
            let text;
            const string = IsInstance(EnsureNotNull(this).a, "System.String");
            return (string ?? null) !== null && (text = string, 1) && (_108a0cebdc4430d6(text) | 0) > 0 ? 1 : 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          let merged;
          const value2 = Probe$Closure0_0.$new();
          const value = value2;
          if (x >= 0) {
            merged = x ? "hi" : "";
          } else {
            merged = null;
          }
          value.a = merged;
          return CreateDelegate(value2, ($t, ...$a) => Boolean(Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a)), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/0/bool|", "System.Func<System.Boolean>", 1, 0)() ? x : 7;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TextRepeat() => Check(
        """
        public static int Run(int x)
        {
            object a = x < 0 ? null : x == 0 ? "" : "hi";
            int sum = 0;
            for (int i = 0; i < 3; i++)
            {
                if (a is string { Length: > 0 })
                    sum += i + x;
                else
                    sum--;
            }

            return sum;
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          let text;
          let merged;
          if (x >= 0) {
            merged = x ? "hi" : "";
          } else {
            merged = null;
          }
          const value = merged;
          let total = 0;
          for (let i = 0; i < 3; i++) {
            const string = IsInstance(value, "System.String");
            total = (string ?? null) !== null && (text = string, 1) && !((_108a0cebdc4430d6(text) | 0) <= 0) ? total + (i + x | 0) | 0 : total - 1 | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TextAssign() => Check(
        """
        public static int Run(int x)
        {
            object a = x < 0 ? null : x == 0 ? "" : "hi";
            int y = 0;
            if (a is string { Length: > 0 })
                y = x++;
            else
                y = --x;
            return y * 10 + x;
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          let text;
          let result;
          let merged;
          if ((x | 0) >= 0) {
            merged = x ? "hi" : "";
          } else {
            merged = null;
          }
          const string = IsInstance(merged, "System.String");
          if ((string ?? null) !== null && (text = string, 1) && (_108a0cebdc4430d6(text) | 0) > 0) {
            const value2 = x;
            x = value2 + 1 | 0;
            result = value2;
          } else {
            const value = x - 1 | 0;
            x = value;
            result = value;
          }
          return Math.imul(result, 10) + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TextFinally() => Check(
        """
        public static int Run(int x)
        {
            object a = x < 0 ? null : x == 0 ? "" : "hi";
            int v = x;
            try
            {
                v *= 2;
            }
            finally
            {
                if (a is string { Length: > 0 })
                    v++;
            }

            return v;
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          let text;
          let merged;
          if (x >= 0) {
            merged = x ? "hi" : "";
          } else {
            merged = null;
          }
          const value = merged;
          let total = x;
          try {
            total = Math.imul(total, 2);
          } finally {
            const string = IsInstance(value, "System.String");
            if ((string ?? null) !== null && (text = string, 1) && !((_108a0cebdc4430d6(text) | 0) <= 0)) {
              total = total + 1 | 0;
            }
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TextAsync() => Check(
        """
        public static async Task<int> Run(int x)
        {
            object a = x < 0 ? null : x == 0 ? "" : "hi";
            await Task.Yield();
            return a is string { Length: > 0 } ? x + 1 : -1;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, IsInstance } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $local$a$2 = null;
          $state = 0;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$local$a$2 = $source.$local$a$2;
            $c.$state = $source.$state;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            let value3;
            let text;
            let merged;
            const value = this.$state;
            try {
              if (value) {
                const reference = CreateReference(() => this, $v => {
                  Clone($v, this);
                });
                if ((this.x | 0) >= 0) {
                  merged = this.x ? "hi" : "";
                } else {
                  merged = null;
                }
                reference.get().$local$a$2 = merged;
                value3 = Yield();
                result = GetAwaiter(value3);
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 0;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              } else {
                result = this.$awaiter1;
                this.$awaiter1 = null;
                this.$state = -1 | 0;
              }
              GetAwaiterResult(result);
              const string = IsInstance(this.$local$a$2, "System.String");
              value2 = (string ?? null) !== null && (text = string, 1) && (_108a0cebdc4430d6(text) | 0) > 0 ? this.x + 1 | 0 : -1;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this.$local$a$2 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this.$local$a$2 = null;
            SetAsyncResult(this.$builder, value2);
          }
        }

        export function Run(x) {
          x = x | 0;
          let value = new Probe$Run$State0;
          value.$builder = CreateAsyncBuilder();
          value.x = x | 0;
          value.$state = -1 | 0;
          StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
            value.$builder = $v;
          }), value, $sm => $sm.MoveNext());
          return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TypeFilter() => Check(
        """
        public static int Run(int x)
        {
            object a = x < 0 ? "a" : x;
            try
            {
                throw new Exception();
            }
            catch (Exception)when (a is not string)
            {
                return x;
            }
            catch
            {
                return -7;
            }
        }
        """,
        """
        import { CreateException, EnterHandler, LeaveHandler, MatchHandler } from "./bcl/ExceptionModule.js";
        import { Box, IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x >= 0 ? Box("System.Int32", x, true) : "a";
          {
            const $frame = EnterHandler($caught => {
              try {
                if ((() => {
                  const result = IsInstance($caught, "System.Exception") !== null && IsInstance(value, "System.String") === null ? 1 : 0;
                  return result;
                })()) {
                  return 0;
                }
              } catch { }
              return 1;
              return -1;
            });
            try {
              try {
                throw CreateException(["System.Exception", "System.Object"], "Exception of type 'System.Exception' was thrown.", null, null);
              } finally {
                LeaveHandler($frame);
              }
            } catch ($caught) {
              const $match = MatchHandler($frame, $caught);
              if ($match === 0) {
                return x;
              } else if ($match === 1) {
                return -7;
              } else
                throw $caught;
            }
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TypeLambda() => Check(
        """
        public static int Run(int x)
        {
            object a = x < 0 ? "a" : x;
            Func<bool> match = () => a is not string;
            return match() ? x : 7;
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Box, EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          a = null;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0() {
            return IsInstance(EnsureNotNull(this).a, "System.String") === null ? 1 : 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value2 = Probe$Closure0_0.$new();
          const value = value2;
          const result = x >= 0 ? Box("System.Int32", x, true) : "a";
          value.a = result;
          return CreateDelegate(value2, ($t, ...$a) => Boolean(Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a)), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/0/bool|", "System.Func<System.Boolean>", 1, 0)() ? x : 7;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TypeRepeat() => Check(
        """
        public static int Run(int x)
        {
            object a = x < 0 ? "a" : x;
            int sum = 0;
            for (int i = 0; i < 3; i++)
            {
                if (a is not string)
                    sum += i + x;
                else
                    sum--;
            }

            return sum;
        }
        """,
        """
        import { Box, IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x >= 0 ? Box("System.Int32", x, true) : "a";
          let total = 0;
          for (let i = 0; i < 3; i++) {
            total = IsInstance(value, "System.String") === null ? total + (i + x | 0) | 0 : total - 1 | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TypeAssign() => Check(
        """
        public static int Run(int x)
        {
            object a = x < 0 ? "a" : x;
            int y = 0;
            if (a is not string)
                y = x++;
            else
                y = --x;
            return y * 10 + x;
        }
        """,
        """
        import { Box, IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let result;
          if (IsInstance((x | 0) >= 0 ? Box("System.Int32", x, true) : "a", "System.String") === null) {
            const value2 = x;
            x = value2 + 1 | 0;
            result = value2;
          } else {
            const value = x - 1 | 0;
            x = value;
            result = value;
          }
          return Math.imul(result, 10) + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TypeFinally() => Check(
        """
        public static int Run(int x)
        {
            object a = x < 0 ? "a" : x;
            int v = x;
            try
            {
                v *= 2;
            }
            finally
            {
                if (a is not string)
                    v++;
            }

            return v;
        }
        """,
        """
        import { Box, IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x >= 0 ? Box("System.Int32", x, true) : "a";
          let total = x;
          try {
            total = Math.imul(total, 2);
          } finally {
            if (IsInstance(value, "System.String") === null) {
              total = total + 1 | 0;
            }
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TypeAsync() => Check(
        """
        public static async Task<int> Run(int x)
        {
            object a = x < 0 ? "a" : x;
            await Task.Yield();
            return a is not string ? x + 1 : -1;
        }
        """,
        """
        import { Box, IsInstance } from "./bcl/RuntimeModule.js";

        export async function Run(x) {
          x = x | 0;
          const a = x >= 0 ? Box("System.Int32", x, true) : "a";
          await 0;
          return IsInstance(a, "System.String") === null ? x + 1 | 0 : -1;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TupleFilter() => Check(
        """
        public static int Run(int x)
        {
            var a = (x, x + 1);
            try
            {
                throw new Exception();
            }
            catch (Exception)when (a is (>= 0, < 4))
            {
                return x;
            }
            catch
            {
                return -7;
            }
        }
        """,
        """
        import { CreateException, EnterHandler, LeaveHandler, MatchHandler } from "./bcl/ExceptionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x = x | 0;
          let merged;
          let value = TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, x + 1 | 0]);
          {
            const $frame = EnterHandler($caught => {
              try {
                if ((() => {
                  if (IsInstance($caught, "System.Exception") === null) {
                    merged = 0;
                  } else {
                    merged = (TupleGet(value, 1) | 0) >= 0 && (TupleGet(value, 2) | 0) < 4 ? 1 : 0;
                  }
                  return merged;
                })()) {
                  return 0;
                }
              } catch { }
              return 1;
              return -1;
            });
            try {
              try {
                throw CreateException(["System.Exception", "System.Object"], "Exception of type 'System.Exception' was thrown.", null, null);
              } finally {
                LeaveHandler($frame);
              }
            } catch ($caught) {
              const $match = MatchHandler($frame, $caught);
              if ($match === 0) {
                return x;
              } else if ($match === 1) {
                return -7;
              } else
                throw $caught;
            }
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TupleLambda() => Check(
        """
        public static int Run(int x)
        {
            var a = (x, x + 1);
            Func<bool> match = () => a is (>= 0, < 4);
            return match() ? x : 7;
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          a = TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [0, 0]);
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0() {
            return (TupleGet(EnsureNotNull(this).a, 1) | 0) >= 0 && (TupleGet(EnsureNotNull(this).a, 2) | 0) < 4 ? 1 : 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value2 = Probe$Closure0_0.$new();
          const value = TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, x + 1 | 0]);
          value2.a = Clone(value, value2.a);
          return CreateDelegate(value2, ($t, ...$a) => Boolean(Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a)), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/0/bool|", "System.Func<System.Boolean>", 1, 0)() ? x : 7;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TupleRepeat() => Check(
        """
        public static int Run(int x)
        {
            var a = (x, x + 1);
            int sum = 0;
            for (int i = 0; i < 3; i++)
            {
                if (a is (>= 0, < 4))
                    sum += i + x;
                else
                    sum--;
            }

            return sum;
        }
        """,
        """
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x = x | 0;
          let value = TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, x + 1 | 0]);
          let total = 0;
          for (let i = 0; i < 3; i++) {
            total = !((TupleGet(value, 1) | 0) < 0) && (TupleGet(value, 2) | 0) < 4 ? total + (i + x | 0) | 0 : total - 1 | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TupleAssign() => Check(
        """
        public static int Run(int x)
        {
            var a = (x, x + 1);
            int y = 0;
            if (a is (>= 0, < 4))
                y = x++;
            else
                y = --x;
            return y * 10 + x;
        }
        """,
        """
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x = x | 0;
          let result;
          let value = TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, x + 1 | 0]);
          if (!((TupleGet(value, 1) | 0) < 0) && (TupleGet(value, 2) | 0) < 4) {
            const value3 = x;
            x = value3 + 1 | 0;
            result = value3;
          } else {
            const value2 = x - 1 | 0;
            x = value2;
            result = value2;
          }
          return Math.imul(result, 10) + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TupleFinally() => Check(
        """
        public static int Run(int x)
        {
            var a = (x, x + 1);
            int v = x;
            try
            {
                v *= 2;
            }
            finally
            {
                if (a is (>= 0, < 4))
                    v++;
            }

            return v;
        }
        """,
        """
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x = x | 0;
          const value = TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, x + 1 | 0]);
          let total = x;
          try {
            total = Math.imul(total, 2);
          } finally {
            if (!((TupleGet(value, 1) | 0) < 0) && !((TupleGet(value, 2) | 0) >= 4)) {
              total = total + 1 | 0;
            }
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TupleAsync() => Check(
        """
        public static async Task<int> Run(int x)
        {
            var a = (x, x + 1);
            await Task.Yield();
            return a is (>= 0, < 4) ? x + 1 : -1;
        }
        """,
        """
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export async function Run(x) {
          x = x | 0;
          let a = TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, x + 1 | 0]);
          await 0;
          return !((TupleGet(a, 1) | 0) < 0) && (TupleGet(a, 2) | 0) < 4 ? x + 1 | 0 : -1;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NestedTupleFilter() => Check(
        """
        public static int Run(int x)
        {
            var a = (x, (1, x - 1));
            try
            {
                throw new Exception();
            }
            catch (Exception)when (a is (_, (1, > 0)))
            {
                return x;
            }
            catch
            {
                return -7;
            }
        }
        """,
        """
        import { CreateException, EnterHandler, LeaveHandler, MatchHandler } from "./bcl/ExceptionModule.js";
        import { Clone, IsInstance } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x = x | 0;
          let copy;
          let merged;
          const value = TupleCreate("System.ValueTuple<System.Int32, System.ValueTuple<System.Int32, System.Int32>>", 2, [x, TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [1, x - 1 | 0])]);
          {
            const $frame = EnterHandler($caught => {
              try {
                if ((() => {
                  if (IsInstance($caught, "System.Exception") === null) {
                    merged = 0;
                  } else {
                    copy = Clone(TupleGet(value, 2), copy);
                    merged = (TupleGet(copy, 1) | 0) === 1 && (TupleGet(copy, 2) | 0) > 0 ? 1 : 0;
                  }
                  return merged;
                })()) {
                  return 0;
                }
              } catch { }
              return 1;
              return -1;
            });
            try {
              try {
                throw CreateException(["System.Exception", "System.Object"], "Exception of type 'System.Exception' was thrown.", null, null);
              } finally {
                LeaveHandler($frame);
              }
            } catch ($caught) {
              const $match = MatchHandler($frame, $caught);
              if ($match === 0) {
                return x;
              } else if ($match === 1) {
                return -7;
              } else
                throw $caught;
            }
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NestedTupleLambda() => Check(
        """
        public static int Run(int x)
        {
            var a = (x, (1, x - 1));
            Func<bool> match = () => a is (_, (1, > 0));
            return match() ? x : 7;
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          a = TupleCreate("System.ValueTuple<System.Int32, System.ValueTuple<System.Int32, System.Int32>>", 2, [0, TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [0, 0])]);
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0() {
            let value = Clone(TupleGet(EnsureNotNull(this).a, 2));
            return (TupleGet(value, 1) | 0) === 1 && (TupleGet(value, 2) | 0) > 0 ? 1 : 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value2 = Probe$Closure0_0.$new();
          const value = TupleCreate("System.ValueTuple<System.Int32, System.ValueTuple<System.Int32, System.Int32>>", 2, [x, TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [1, x - 1 | 0])]);
          value2.a = Clone(value, value2.a);
          return CreateDelegate(value2, ($t, ...$a) => Boolean(Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a)), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/0/bool|", "System.Func<System.Boolean>", 1, 0)() ? x : 7;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NestedTupleRepeat() => Check(
        """
        public static int Run(int x)
        {
            var a = (x, (1, x - 1));
            int sum = 0;
            for (int i = 0; i < 3; i++)
            {
                if (a is (_, (1, > 0)))
                    sum += i + x;
                else
                    sum--;
            }

            return sum;
        }
        """,
        """
        import { Clone } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x = x | 0;
          let copy;
          const value = TupleCreate("System.ValueTuple<System.Int32, System.ValueTuple<System.Int32, System.Int32>>", 2, [x, TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [1, x - 1 | 0])]);
          let total = 0;
          for (let i = 0; i < 3; i++) {
            copy = Clone(TupleGet(value, 2), copy);
            total = (TupleGet(copy, 1) | 0) === 1 && (TupleGet(copy, 2) | 0) > 0 ? total + (i + x | 0) | 0 : total - 1 | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NestedTupleAssign() => Check(
        """
        public static int Run(int x)
        {
            var a = (x, (1, x - 1));
            int y = 0;
            if (a is (_, (1, > 0)))
                y = x++;
            else
                y = --x;
            return y * 10 + x;
        }
        """,
        """
        import { Clone } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x = x | 0;
          let result;
          let value = Clone(TupleGet(TupleCreate("System.ValueTuple<System.Int32, System.ValueTuple<System.Int32, System.Int32>>", 2, [x, TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [1, x - 1 | 0])]), 2));
          if ((TupleGet(value, 1) | 0) === 1 && (TupleGet(value, 2) | 0) > 0) {
            const value3 = x;
            x = value3 + 1 | 0;
            result = value3;
          } else {
            const value2 = x - 1 | 0;
            x = value2;
            result = value2;
          }
          return Math.imul(result, 10) + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NestedTupleFinally() => Check(
        """
        public static int Run(int x)
        {
            var a = (x, (1, x - 1));
            int v = x;
            try
            {
                v *= 2;
            }
            finally
            {
                if (a is (_, (1, > 0)))
                    v++;
            }

            return v;
        }
        """,
        """
        import { Clone } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x = x | 0;
          const value = TupleCreate("System.ValueTuple<System.Int32, System.ValueTuple<System.Int32, System.Int32>>", 2, [x, TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [1, x - 1 | 0])]);
          let total = x;
          try {
            total = Math.imul(total, 2);
          } finally {
            const value2 = Clone(TupleGet(value, 2));
            if ((TupleGet(value2, 1) | 0) === 1 && !((TupleGet(value2, 2) | 0) <= 0)) {
              total = total + 1 | 0;
            }
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NestedTupleAsync() => Check(
        """
        public static async Task<int> Run(int x)
        {
            var a = (x, (1, x - 1));
            await Task.Yield();
            return a is (_, (1, > 0)) ? x + 1 : -1;
        }
        """,
        """
        import { Clone } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export async function Run(x) {
          x = x | 0;
          let a = TupleCreate("System.ValueTuple<System.Int32, System.ValueTuple<System.Int32, System.Int32>>", 2, [x, TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [1, x - 1 | 0])]);
          await 0;
          let V_4 = Clone(TupleGet(a, 2));
          return (TupleGet(V_4, 1) | 0) === 1 && (TupleGet(V_4, 2) | 0) > 0 ? x + 1 | 0 : -1;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ExactFilter() => Check(
        """
        public static int Run(int x)
        {
            int[] a = [x, 2, x + 1];
            try
            {
                throw new Exception();
            }
            catch (Exception)when (a is [>= 0, 2, > 1])
            {
                return x;
            }
            catch
            {
                return -7;
            }
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { CreateException, EnterHandler, LeaveHandler, MatchHandler } from "./bcl/ExceptionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let merged;
          const array2 = CreateArray(Int32Array, 3, "System.Int32", null);
          array2[0] = x;
          array2[1] = 2;
          array2[2] = x + 1 | 0;
          const array = array2;
          {
            const $frame = EnterHandler($caught => {
              try {
                if ((() => {
                  if (IsInstance($caught, "System.Exception") === null) {
                    merged = 0;
                  } else {
                    merged = (array ?? null) !== null && ((array.length | 0) === 3 && ((array[0] | 0) >= 0 && (array[1] | 0) === 2)) && (array[2] | 0) > 1 ? 1 : 0;
                  }
                  return merged;
                })()) {
                  return 0;
                }
              } catch { }
              return 1;
              return -1;
            });
            try {
              try {
                throw CreateException(["System.Exception", "System.Object"], "Exception of type 'System.Exception' was thrown.", null, null);
              } finally {
                LeaveHandler($frame);
              }
            } catch ($caught) {
              const $match = MatchHandler($frame, $caught);
              if ($match === 0) {
                return x;
              } else if ($match === 1) {
                return -7;
              } else
                throw $caught;
            }
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ExactLambda() => Check(
        """
        public static int Run(int x)
        {
            int[] a = [x, 2, x + 1];
            Func<bool> match = () => a is [>= 0, 2, > 1];
            return match() ? x : 7;
        }
        """,
        """
        import { CreateArray, GetArrayElement } from "./bcl/ArrayModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          a = null;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0() {
            return (EnsureNotNull(this).a ?? null) !== null && ((EnsureNotNull(EnsureNotNull(this).a).length | 0) === 3 && (!((GetArrayElement(EnsureNotNull(this).a, 0, false) | 0) < 0) && (GetArrayElement(EnsureNotNull(this).a, 1, false) | 0) === 2)) && (GetArrayElement(EnsureNotNull(this).a, 2, false) | 0) > 1 ? 1 : 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          const array = CreateArray(Int32Array, 3, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          array[2] = x + 1 | 0;
          value.a = array;
          return CreateDelegate(value, ($t, ...$a) => Boolean(Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a)), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/0/bool|", "System.Func<System.Boolean>", 1, 0)() ? x : 7;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ExactRepeat() => Check(
        """
        public static int Run(int x)
        {
            int[] a = [x, 2, x + 1];
            int sum = 0;
            for (int i = 0; i < 3; i++)
            {
                if (a is [>= 0, 2, > 1])
                    sum += i + x;
                else
                    sum--;
            }

            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Int32Array, 3, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          array[2] = x + 1 | 0;
          let total = 0;
          for (let i = 0; i < 3; i++) {
            total = (array ?? null) !== null && ((array.length | 0) === 3 && (!((array[0] | 0) < 0) && ((array[1] | 0) === 2 && (array[2] | 0) > 1))) ? total + (i + x | 0) | 0 : total - 1 | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ExactAssign() => Check(
        """
        public static int Run(int x)
        {
            int[] a = [x, 2, x + 1];
            int y = 0;
            if (a is [>= 0, 2, > 1])
                y = x++;
            else
                y = --x;
            return y * 10 + x;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          let result;
          const array = CreateArray(Int32Array, 3, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          array[2] = x + 1 | 0;
          if ((array ?? null) !== null && ((array.length | 0) === 3 && ((array[0] | 0) >= 0 && ((array[1] | 0) === 2 && (array[2] | 0) > 1)))) {
            const value2 = x;
            x = value2 + 1 | 0;
            result = value2;
          } else {
            const value = x - 1 | 0;
            x = value;
            result = value;
          }
          return Math.imul(result, 10) + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ExactFinally() => Check(
        """
        public static int Run(int x)
        {
            int[] a = [x, 2, x + 1];
            int v = x;
            try
            {
                v *= 2;
            }
            finally
            {
                if (a is [>= 0, 2, > 1])
                    v++;
            }

            return v;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const array2 = CreateArray(Int32Array, 3, "System.Int32", null);
          array2[0] = x;
          array2[1] = 2;
          array2[2] = x + 1 | 0;
          const array = array2;
          let total = x;
          try {
            total = Math.imul(total, 2);
          } finally {
            if ((array ?? null) !== null && ((array.length | 0) === 3 && (!((array[0] | 0) < 0) && ((array[1] | 0) === 2 && !((array[2] | 0) <= 1))))) {
              total = total + 1 | 0;
            }
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ExactAsync() => Check(
        """
        public static async Task<int> Run(int x)
        {
            int[] a = [x, 2, x + 1];
            await Task.Yield();
            return a is [>= 0, 2, > 1] ? x + 1 : -1;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";

        export async function Run(x) {
          x = x | 0;
          const a = CreateArray(Int32Array, 3, "System.Int32", null);
          a[0] = x;
          a[1] = 2;
          a[2] = x + 1 | 0;
          await 0;
          return (a ?? null) !== null && ((a.length | 0) === 3 && ((a[0] | 0) >= 0 && ((a[1] | 0) === 2 && (a[2] | 0) > 1))) ? x + 1 | 0 : -1;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SliceFilter() => Check(
        """
        public static int Run(int x)
        {
            int[] a = x < 0 ? [] : [1, x, 2];
            try
            {
                throw new Exception();
            }
            catch (Exception)when (a is [1, .., 2])
            {
                return x;
            }
            catch
            {
                return -7;
            }
        }
        """,
        """
        import { CreateArray, Empty, GetArrayElement } from "./bcl/ArrayModule.js";
        import { CreateException, EnterHandler, LeaveHandler, MatchHandler } from "./bcl/ExceptionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let merged;
          let merged2;
          let merged3;
          if (x >= 0) {
            const array2 = CreateArray(Int32Array, 3, "System.Int32", null);
            array2[0] = 1;
            array2[1] = x;
            array2[2] = 2;
            merged = array2;
          } else {
            merged = Empty("System.Int32[]", $array$int32);
          }
          const array = merged;
          {
            const $frame = EnterHandler($caught => {
              try {
                if ((() => {
                  $join1: {
                    $join0: {
                      if (IsInstance($caught, "System.Exception") === null) {
                        merged2 = 0;
                        break $join1;
                      }
                      if ((array ?? null) !== null) {
                        const value = array.length;
                        if ((value | 0) >= 2 && (GetArrayElement(array, 0, false) | 0) === 1) {
                          merged3 = (GetArrayElement(array, value - 1 | 0, false) | 0) === 2 ? 1 : 0;
                          break $join0;
                        }
                      }
                      merged3 = 0;
                    }
                    merged2 = (merged3 | 0) !== 0 ? 1 : 0;
                  }
                  return merged2;
                })()) {
                  return 0;
                }
              } catch { }
              return 1;
              return -1;
            });
            try {
              try {
                throw CreateException(["System.Exception", "System.Object"], "Exception of type 'System.Exception' was thrown.", null, null);
              } finally {
                LeaveHandler($frame);
              }
            } catch ($caught) {
              const $match = MatchHandler($frame, $caught);
              if ($match === 0) {
                return x;
              } else if ($match === 1) {
                return -7;
              } else
                throw $caught;
            }
          }
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SliceLambda() => Check(
        """
        public static int Run(int x)
        {
            int[] a = x < 0 ? [] : [1, x, 2];
            Func<bool> match = () => a is [1, .., 2];
            return match() ? x : 7;
        }
        """,
        """
        import { CreateArray, Empty, GetArrayElement } from "./bcl/ArrayModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          a = null;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0() {
            if ((EnsureNotNull(this).a ?? null) !== null) {
              const value = EnsureNotNull(EnsureNotNull(this).a).length;
              if (!((value | 0) < 2) && (GetArrayElement(EnsureNotNull(this).a, 0, false) | 0) === 1) {
                return (GetArrayElement(EnsureNotNull(this).a, value - 1 | 0, false) | 0) === 2 ? 1 : 0;
              }
            }
            return 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          let merged;
          const value = Probe$Closure0_0.$new();
          const value2 = value;
          if (x >= 0) {
            const array = CreateArray(Int32Array, 3, "System.Int32", null);
            array[0] = 1;
            array[1] = x;
            array[2] = 2;
            merged = array;
          } else {
            merged = Empty("System.Int32[]", $array$int32);
          }
          value2.a = merged;
          return CreateDelegate(value, ($t, ...$a) => Boolean(Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a)), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/0/bool|", "System.Func<System.Boolean>", 1, 0)() ? x : 7;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SliceRepeat() => Check(
        """
        public static int Run(int x)
        {
            int[] a = x < 0 ? [] : [1, x, 2];
            int sum = 0;
            for (int i = 0; i < 3; i++)
            {
                if (a is [1, .., 2])
                    sum += i + x;
                else
                    sum--;
            }

            return sum;
        }
        """,
        """
        import { CreateArray, Empty, GetArrayElement } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          let merged;
          if (x >= 0) {
            const array2 = CreateArray(Int32Array, 3, "System.Int32", null);
            array2[0] = 1;
            array2[1] = x;
            array2[2] = 2;
            merged = array2;
          } else {
            merged = Empty("System.Int32[]", $array$int32);
          }
          const array = merged;
          let total = 0;
          for (let i = 0; i < 3; i++) {
            if ((array ?? null) !== null) {
              const value = array.length;
              if (!((value | 0) < 2) && ((GetArrayElement(array, 0, false) | 0) === 1 && (GetArrayElement(array, value - 1 | 0, false) | 0) === 2)) {
                total = total + (i + x | 0) | 0;
                continue;
              }
            }
            total = total - 1 | 0;
          }
          return total;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SliceAssign() => Check(
        """
        public static int Run(int x)
        {
            int[] a = x < 0 ? [] : [1, x, 2];
            int y = 0;
            if (a is [1, .., 2])
                y = x++;
            else
                y = --x;
            return y * 10 + x;
        }
        """,
        """
        import { CreateArray, Empty, GetArrayElement } from "./bcl/ArrayModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let result;
          let merged;
          $join0: {
            if ((x | 0) >= 0) {
              const array2 = CreateArray(Int32Array, 3, "System.Int32", null);
              array2[0] = 1;
              array2[1] = x;
              array2[2] = 2;
              merged = array2;
            } else {
              merged = Empty("System.Int32[]", $array$int32);
            }
            const array = merged;
            if ((array ?? null) !== null) {
              const value = EnsureNotNull(array).length;
              if ((value | 0) >= 2 && ((GetArrayElement(array, 0, false) | 0) === 1 && (GetArrayElement(array, value - 1 | 0, false) | 0) === 2)) {
                const value3 = x;
                x = value3 + 1 | 0;
                result = value3;
                break $join0;
              }
            }
            const value2 = x - 1 | 0;
            x = value2;
            result = value2;
          }
          return Math.imul(result, 10) + x | 0;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SliceFinally() => Check(
        """
        public static int Run(int x)
        {
            int[] a = x < 0 ? [] : [1, x, 2];
            int v = x;
            try
            {
                v *= 2;
            }
            finally
            {
                if (a is [1, .., 2])
                    v++;
            }

            return v;
        }
        """,
        """
        import { CreateArray, Empty, GetArrayElement } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          let merged;
          if (x >= 0) {
            const array2 = CreateArray(Int32Array, 3, "System.Int32", null);
            array2[0] = 1;
            array2[1] = x;
            array2[2] = 2;
            merged = array2;
          } else {
            merged = Empty("System.Int32[]", $array$int32);
          }
          const array = merged;
          let total = x;
          try {
            total = Math.imul(total, 2);
          } finally {
            if ((array ?? null) !== null) {
              const value = array.length;
              if (!((value | 0) < 2) && ((GetArrayElement(array, 0, false) | 0) === 1 && (GetArrayElement(array, value - 1 | 0, false) | 0) === 2)) {
                total = total + 1 | 0;
              }
            }
          }
          return total;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SliceAsync() => Check(
        """
        public static async Task<int> Run(int x)
        {
            int[] a = x < 0 ? [] : [1, x, 2];
            await Task.Yield();
            return a is [1, .., 2] ? x + 1 : -1;
        }
        """,
        """
        import { CreateArray, Empty, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        export async function Run(x) {
          x = x | 0;
          let merged;
          let merged2;
          $join0: {
            if (x >= 0) {
              merged = CreateArray(Int32Array, 3, "System.Int32", null);
              SetArrayElement(merged, 0, 1, false);
              SetArrayElement(merged, 1, x | 0, false);
              SetArrayElement(merged, 2, 2, false);
            } else {
              merged = Empty("System.Int32[]", $array$int32);
            }
            const a = merged;
            await 0;
            if ((a ?? null) !== null) {
              const V_4 = EnsureNotNull(a).length;
              if ((V_4 | 0) >= 2 && ((GetArrayElement(a, 0, false) | 0) === 1 && (GetArrayElement(a, V_4 - 1 | 0, false) | 0) === 2)) {
                merged2 = x + 1 | 0;
                break $join0;
              }
            }
            merged2 = -1;
          }
          return merged2;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LengthFilter() => Check(
        """
        public static int Run(int x)
        {
            int[] a = x < 0 ? null : x == 0 ? [] : [x];
            try
            {
                throw new Exception();
            }
            catch (Exception)when (a is { Length: 1 })
            {
                return x;
            }
            catch
            {
                return -7;
            }
        }
        """,
        """
        import { CreateArray, Empty } from "./bcl/ArrayModule.js";
        import { CreateException, EnterHandler, LeaveHandler, MatchHandler } from "./bcl/ExceptionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let merged;
          let merged2;
          if (x >= 0) {
            if (x) {
              const array2 = CreateArray(Int32Array, 1, "System.Int32", null);
              array2[0] = x;
              merged = array2;
            } else {
              merged = Empty("System.Int32[]", $array$int32);
            }
          } else {
            merged = null;
          }
          const array = merged;
          {
            const $frame = EnterHandler($caught => {
              try {
                if ((() => {
                  if (IsInstance($caught, "System.Exception") === null) {
                    merged2 = 0;
                  } else {
                    merged2 = (array ?? null) !== null && (array.length | 0) === 1 ? 1 : 0;
                  }
                  return merged2;
                })()) {
                  return 0;
                }
              } catch { }
              return 1;
              return -1;
            });
            try {
              try {
                throw CreateException(["System.Exception", "System.Object"], "Exception of type 'System.Exception' was thrown.", null, null);
              } finally {
                LeaveHandler($frame);
              }
            } catch ($caught) {
              const $match = MatchHandler($frame, $caught);
              if ($match === 0) {
                return x;
              } else if ($match === 1) {
                return -7;
              } else
                throw $caught;
            }
          }
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LengthLambda() => Check(
        """
        public static int Run(int x)
        {
            int[] a = x < 0 ? null : x == 0 ? [] : [x];
            Func<bool> match = () => a is { Length: 1 };
            return match() ? x : 7;
        }
        """,
        """
        import { CreateArray, Empty } from "./bcl/ArrayModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          a = null;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0() {
            return (EnsureNotNull(this).a ?? null) !== null && (EnsureNotNull(EnsureNotNull(this).a).length | 0) === 1 ? 1 : 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          let merged;
          const value = Probe$Closure0_0.$new();
          const value2 = value;
          if (x >= 0) {
            if (x) {
              const array = CreateArray(Int32Array, 1, "System.Int32", null);
              array[0] = x;
              merged = array;
            } else {
              merged = Empty("System.Int32[]", $array$int32);
            }
          } else {
            merged = null;
          }
          value2.a = merged;
          return CreateDelegate(value, ($t, ...$a) => Boolean(Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a)), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/0/bool|", "System.Func<System.Boolean>", 1, 0)() ? x : 7;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LengthRepeat() => Check(
        """
        public static int Run(int x)
        {
            int[] a = x < 0 ? null : x == 0 ? [] : [x];
            int sum = 0;
            for (int i = 0; i < 3; i++)
            {
                if (a is { Length: 1 })
                    sum += i + x;
                else
                    sum--;
            }

            return sum;
        }
        """,
        """
        import { CreateArray, Empty } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          let merged;
          if (x >= 0) {
            if (x) {
              const array2 = CreateArray(Int32Array, 1, "System.Int32", null);
              array2[0] = x;
              merged = array2;
            } else {
              merged = Empty("System.Int32[]", $array$int32);
            }
          } else {
            merged = null;
          }
          const array = merged;
          let total = 0;
          for (let i = 0; i < 3; i++) {
            total = (array ?? null) !== null && (array.length | 0) === 1 ? total + (i + x | 0) | 0 : total - 1 | 0;
          }
          return total;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LengthAssign() => Check(
        """
        public static int Run(int x)
        {
            int[] a = x < 0 ? null : x == 0 ? [] : [x];
            int y = 0;
            if (a is { Length: 1 })
                y = x++;
            else
                y = --x;
            return y * 10 + x;
        }
        """,
        """
        import { CreateArray, Empty } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          let result;
          let merged;
          if ((x | 0) >= 0) {
            if (x) {
              const array2 = CreateArray(Int32Array, 1, "System.Int32", null);
              array2[0] = x;
              merged = array2;
            } else {
              merged = Empty("System.Int32[]", $array$int32);
            }
          } else {
            merged = null;
          }
          const array = merged;
          if ((array ?? null) !== null && (array.length | 0) === 1) {
            const value2 = x;
            x = value2 + 1 | 0;
            result = value2;
          } else {
            const value = x - 1 | 0;
            x = value;
            result = value;
          }
          return Math.imul(result, 10) + x | 0;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LengthFinally() => Check(
        """
        public static int Run(int x)
        {
            int[] a = x < 0 ? null : x == 0 ? [] : [x];
            int v = x;
            try
            {
                v *= 2;
            }
            finally
            {
                if (a is { Length: 1 })
                    v++;
            }

            return v;
        }
        """,
        """
        import { CreateArray, Empty } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          let merged;
          if (x >= 0) {
            if (x) {
              const array2 = CreateArray(Int32Array, 1, "System.Int32", null);
              array2[0] = x;
              merged = array2;
            } else {
              merged = Empty("System.Int32[]", $array$int32);
            }
          } else {
            merged = null;
          }
          const array = merged;
          let total = x;
          try {
            total = Math.imul(total, 2);
          } finally {
            if ((array ?? null) !== null && (array.length | 0) === 1) {
              total = total + 1 | 0;
            }
          }
          return total;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LengthAsync() => Check(
        """
        public static async Task<int> Run(int x)
        {
            int[] a = x < 0 ? null : x == 0 ? [] : [x];
            await Task.Yield();
            return a is { Length: 1 } ? x + 1 : -1;
        }
        """,
        """
        import { CreateArray, Empty, SetArrayElement } from "./bcl/ArrayModule.js";

        export async function Run(x) {
          x = x | 0;
          let merged;
          if (x >= 0) {
            if (x) {
              merged = CreateArray(Int32Array, 1, "System.Int32", null);
              SetArrayElement(merged, 0, x | 0, false);
            } else {
              merged = Empty("System.Int32[]", $array$int32);
            }
          } else {
            merged = null;
          }
          const a = merged;
          await 0;
          return (a ?? null) !== null && (a.length | 0) === 1 ? x + 1 | 0 : -1;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ListFilter() => Check(
        """
        public static int Run(int x)
        {
            List<int> a = new()
            {
                x,
                2
            };
            try
            {
                throw new Exception();
            }
            catch (Exception)when (a is [1 or 2, ..])
            {
                return x;
            }
            catch
            {
                return -7;
            }
        }
        """,
        """
        import { CreateException, EnterHandler, LeaveHandler, MatchHandler } from "./bcl/ExceptionModule.js";
        import { Add, Count, Create, GetItem } from "./bcl/ListT1Module.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let merged;
          const value2 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value2, x);
          Add(value2, 2);
          const value = value2;
          {
            const $frame = EnterHandler($caught => {
              try {
                if ((() => {
                  if (IsInstance($caught, "System.Exception") === null) {
                    merged = 0;
                  } else {
                    merged = (value ?? null) !== null && ((Count(value) | 0) >= 1 && (GetItem(value, 0) - 1 | 0) >>> 0 <= 1) ? 1 : 0;
                  }
                  return merged;
                })()) {
                  return 0;
                }
              } catch { }
              return 1;
              return -1;
            });
            try {
              try {
                throw CreateException(["System.Exception", "System.Object"], "Exception of type 'System.Exception' was thrown.", null, null);
              } finally {
                LeaveHandler($frame);
              }
            } catch ($caught) {
              const $match = MatchHandler($frame, $caught);
              if ($match === 0) {
                return x;
              } else if ($match === 1) {
                return -7;
              } else
                throw $caught;
            }
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ListLambda() => Check(
        """
        public static int Run(int x)
        {
            List<int> a = new()
            {
                x,
                2
            };
            Func<bool> match = () => a is [1 or 2, ..];
            return match() ? x : 7;
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Add, Count, Create, GetItem } from "./bcl/ListT1Module.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          a = null;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0() {
            if ((EnsureNotNull(this).a ?? null) !== null && !((Count(EnsureNotNull(this).a) | 0) < 1)) {
              if ((GetItem(EnsureNotNull(this).a, 0) - 1 | 0) >>> 0 <= 1) {
                return 1;
              }
            }
            return 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value2 = Probe$Closure0_0.$new();
          const value = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value, x);
          Add(value, 2);
          value2.a = value;
          return CreateDelegate(value2, ($t, ...$a) => Boolean(Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a)), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/0/bool|", "System.Func<System.Boolean>", 1, 0)() ? x : 7;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ListRepeat() => Check(
        """
        public static int Run(int x)
        {
            List<int> a = new()
            {
                x,
                2
            };
            int sum = 0;
            for (int i = 0; i < 3; i++)
            {
                if (a is [1 or 2, ..])
                    sum += i + x;
                else
                    sum--;
            }

            return sum;
        }
        """,
        """
        import { Add, Count, Create, GetItem } from "./bcl/ListT1Module.js";

        export function Run(x) {
          x = x | 0;
          let flag;
          const value2 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value2, x);
          Add(value2, 2);
          const value = value2;
          let total = 0;
          let total2 = 0;
          while (total2 < 3) {
            $join0: {
              if ((value ?? null) !== null && !((Count(value) | 0) < 1)) {
                if ((GetItem(value, 0) - 1 | 0) >>> 0 <= 1) {
                  flag = 1;
                  break $join0;
                }
              }
              flag = 0;
            }
            total = flag ? total + (total2 + x | 0) | 0 : total - 1 | 0;
            total2 = total2 + 1 | 0;
            continue;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ListAssign() => Check(
        """
        public static int Run(int x)
        {
            List<int> a = new()
            {
                x,
                2
            };
            int y = 0;
            if (a is [1 or 2, ..])
                y = x++;
            else
                y = --x;
            return y * 10 + x;
        }
        """,
        """
        import { Add, Count, Create, GetItem } from "./bcl/ListT1Module.js";

        export function Run(x) {
          x = x | 0;
          let flag;
          let result;
          $join0: {
            const value4 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
            Add(value4, x);
            Add(value4, 2);
            const value = value4;
            if ((value ?? null) !== null && !((Count(value) | 0) < 1)) {
              if ((GetItem(value, 0) - 1 | 0) >>> 0 <= 1) {
                flag = 1;
                break $join0;
              }
            }
            flag = 0;
          }
          if (flag) {
            const value3 = x;
            x = value3 + 1 | 0;
            result = value3;
          } else {
            const value2 = x - 1 | 0;
            x = value2;
            result = value2;
          }
          return Math.imul(result, 10) + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ListFinally() => Check(
        """
        public static int Run(int x)
        {
            List<int> a = new()
            {
                x,
                2
            };
            int v = x;
            try
            {
                v *= 2;
            }
            finally
            {
                if (a is [1 or 2, ..])
                    v++;
            }

            return v;
        }
        """,
        """
        import { Add, Count, Create, GetItem } from "./bcl/ListT1Module.js";

        export function Run(x) {
          x = x | 0;
          let flag;
          const value2 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value2, x);
          Add(value2, 2);
          const value = value2;
          let total = x;
          try {
            total = Math.imul(total, 2);
          } finally {
            $join0: {
              if ((value ?? null) !== null && !((Count(value) | 0) < 1)) {
                if ((GetItem(value, 0) - 1 | 0) >>> 0 <= 1) {
                  flag = 1;
                  break $join0;
                }
              }
              flag = 0;
            }
            if (flag) {
              total = total + 1 | 0;
            }
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ListAsync() => Check(
        """
        public static async Task<int> Run(int x)
        {
            List<int> a = new()
            {
                x,
                2
            };
            await Task.Yield();
            return a is [1 or 2, ..] ? x + 1 : -1;
        }
        """,
        """
        import { Add, Count, Create, GetItem } from "./bcl/ListT1Module.js";

        export async function Run(x) {
          x = x | 0;
          let V_5;
          $join0: {
            const value = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
            Add(value, x);
            Add(value, 2);
            const a = value;
            await 0;
            if ((a ?? null) !== null && !((Count(a) | 0) < 1)) {
              if ((GetItem(a, 0) - 1 | 0) >>> 0 <= 1) {
                V_5 = 1;
                break $join0;
              }
            }
            V_5 = 0;
          }
          return V_5 ? x + 1 | 0 : -1;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PropertyFilter() => Check(
        """
        sealed class C
        {
            public int N;
        }

        public static int Run(int x)
        {
            C a = x < 0 ? null : new C
            {
                N = x
            };
            try
            {
                throw new Exception();
            }
            catch (Exception)when (a is { N: 1 or 2 })
            {
                return x;
            }
            catch
            {
                return -7;
            }
        }
        """,
        """
        import { CreateException, EnterHandler, LeaveHandler, MatchHandler } from "./bcl/ExceptionModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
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
          let c;
          let merged;
          if (x >= 0) {
            const c2 = C.$new();
            c2.N = x | 0;
            c = c2;
          } else {
            c = null;
          }
          const value = c;
          {
            const $frame = EnterHandler($caught => {
              try {
                if ((() => {
                  if (IsInstance($caught, "System.Exception") === null) {
                    merged = 0;
                  } else {
                    merged = (value ?? null) !== null && (value.N - 1 | 0) >>> 0 <= 1 ? 1 : 0;
                  }
                  return merged;
                })()) {
                  return 0;
                }
              } catch { }
              return 1;
              return -1;
            });
            try {
              try {
                throw CreateException(["System.Exception", "System.Object"], "Exception of type 'System.Exception' was thrown.", null, null);
              } finally {
                LeaveHandler($frame);
              }
            } catch ($caught) {
              const $match = MatchHandler($frame, $caught);
              if ($match === 0) {
                return x;
              } else if ($match === 1) {
                return -7;
              } else
                throw $caught;
            }
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PropertyLambda() => Check(
        """
        sealed class C
        {
            public int N;
        }

        public static int Run(int x)
        {
            C a = x < 0 ? null : new C
            {
                N = x
            };
            Func<bool> match = () => a is { N: 1 or 2 };
            return match() ? x : 7;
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
          a = null;
          static $new() {
            const $o = new Probe$Closure1_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0() {
            if ((EnsureNotNull(this).a ?? null) !== null) {
              if ((EnsureNotNull(EnsureNotNull(this).a).N - 1 | 0) >>> 0 <= 1) {
                return 1;
              }
            }
            return 0;
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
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
          let c;
          const value2 = Probe$Closure1_0.$new();
          const value = value2;
          if (x >= 0) {
            const c2 = C.$new();
            c2.N = x | 0;
            c = c2;
          } else {
            c = null;
          }
          value.a = c;
          return CreateDelegate(value2, ($t, ...$a) => Boolean(Probe$Closure1_0.prototype.$lambda$Run$0.call($t, ...$a)), "[Example]Probe/<>c__DisplayClass1_0::<Run>b__0|32/0/0/bool|", "System.Func<System.Boolean>", 1, 0)() ? x : 7;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PropertyRepeat() => Check(
        """
        sealed class C
        {
            public int N;
        }

        public static int Run(int x)
        {
            C a = x < 0 ? null : new C
            {
                N = x
            };
            int sum = 0;
            for (int i = 0; i < 3; i++)
            {
                if (a is { N: 1 or 2 })
                    sum += i + x;
                else
                    sum--;
            }

            return sum;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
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
          let flag;
          let c;
          if (x >= 0) {
            const c2 = C.$new();
            c2.N = x | 0;
            c = c2;
          } else {
            c = null;
          }
          const value = c;
          let total = 0;
          let total2 = 0;
          while (total2 < 3) {
            $join0: {
              if ((value ?? null) !== null) {
                if ((value.N - 1 | 0) >>> 0 <= 1) {
                  flag = 1;
                  break $join0;
                }
              }
              flag = 0;
            }
            total = flag ? total + (total2 + x | 0) | 0 : total - 1 | 0;
            total2 = total2 + 1 | 0;
            continue;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PropertyAssign() => Check(
        """
        sealed class C
        {
            public int N;
        }

        public static int Run(int x)
        {
            C a = x < 0 ? null : new C
            {
                N = x
            };
            int y = 0;
            if (a is { N: 1 or 2 })
                y = x++;
            else
                y = --x;
            return y * 10 + x;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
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
          let flag;
          let result;
          let c;
          $join0: {
            if ((x | 0) >= 0) {
              const c2 = C.$new();
              c2.N = x | 0;
              c = c2;
            } else {
              c = null;
            }
            const value = c;
            if ((value ?? null) !== null) {
              if ((EnsureNotNull(value).N - 1 | 0) >>> 0 <= 1) {
                flag = 1;
                break $join0;
              }
            }
            flag = 0;
          }
          if (flag) {
            const value3 = x;
            x = value3 + 1 | 0;
            result = value3;
          } else {
            const value2 = x - 1 | 0;
            x = value2;
            result = value2;
          }
          return Math.imul(result, 10) + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PropertyFinally() => Check(
        """
        sealed class C
        {
            public int N;
        }

        public static int Run(int x)
        {
            C a = x < 0 ? null : new C
            {
                N = x
            };
            int v = x;
            try
            {
                v *= 2;
            }
            finally
            {
                if (a is { N: 1 or 2 })
                    v++;
            }

            return v;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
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
          let flag;
          let c;
          if (x >= 0) {
            const c2 = C.$new();
            c2.N = x | 0;
            c = c2;
          } else {
            c = null;
          }
          const value = c;
          let total = x;
          try {
            total = Math.imul(total, 2);
          } finally {
            $join0: {
              if ((value ?? null) !== null) {
                if ((value.N - 1 | 0) >>> 0 <= 1) {
                  flag = 1;
                  break $join0;
                }
              }
              flag = 0;
            }
            if (flag) {
              total = total + 1 | 0;
            }
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PropertyAsync() => Check(
        """
        sealed class C
        {
            public int N;
        }

        public static async Task<int> Run(int x)
        {
            C a = x < 0 ? null : new C
            {
                N = x
            };
            await Task.Yield();
            return a is { N: 1 or 2 } ? x + 1 : -1;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          N = 0;
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export async function Run(x) {
          x = x | 0;
          let V_5;
          let c;
          $join0: {
            if (x >= 0) {
              c = C.$new();
              EnsureNotNull(c).N = x | 0;
            } else {
              c = null;
            }
            const a = c;
            await 0;
            if ((a ?? null) !== null) {
              if ((EnsureNotNull(a).N - 1 | 0) >>> 0 <= 1) {
                V_5 = 1;
                break $join0;
              }
            }
            V_5 = 0;
          }
          return V_5 ? x + 1 | 0 : -1;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ExtendedFilter() => Check(
        """
        sealed class C
        {
            public string S;
        }

        public static int Run(int x)
        {
            C a = x < 0 ? null : new C
            {
                S = x == 0 ? null : "a"
            };
            try
            {
                throw new Exception();
            }
            catch (Exception)when (a is { S.Length: 1 })
            {
                return x;
            }
            catch
            {
                return -7;
            }
        }
        """,
        """
        import { CreateException, EnterHandler, LeaveHandler, MatchHandler } from "./bcl/ExceptionModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          S = null;
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          let c;
          let merged;
          let merged2;
          if (x >= 0) {
            c = C.$new();
            const value2 = c;
            const result = x ? "a" : null;
            EnsureNotNull(value2).S = result;
          } else {
            c = null;
          }
          const value = c;
          {
            const $frame = EnterHandler($caught => {
              try {
                if ((() => {
                  $join1: {
                    $join0: {
                      if (IsInstance($caught, "System.Exception") === null) {
                        merged = 0;
                        break $join1;
                      }
                      if ((value ?? null) !== null) {
                        const s = value.S;
                        if ((s ?? null) !== null) {
                          merged2 = (_108a0cebdc4430d6(s) | 0) === 1 ? 1 : 0;
                          break $join0;
                        }
                      }
                      merged2 = 0;
                    }
                    merged = (merged2 | 0) !== 0 ? 1 : 0;
                  }
                  return merged;
                })()) {
                  return 0;
                }
              } catch { }
              return 1;
              return -1;
            });
            try {
              try {
                throw CreateException(["System.Exception", "System.Object"], "Exception of type 'System.Exception' was thrown.", null, null);
              } finally {
                LeaveHandler($frame);
              }
            } catch ($caught) {
              const $match = MatchHandler($frame, $caught);
              if ($match === 0) {
                return x;
              } else if ($match === 1) {
                return -7;
              } else
                throw $caught;
            }
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ExtendedLambda() => Check(
        """
        sealed class C
        {
            public string S;
        }

        public static int Run(int x)
        {
            C a = x < 0 ? null : new C
            {
                S = x == 0 ? null : "a"
            };
            Func<bool> match = () => a is { S.Length: 1 };
            return match() ? x : 7;
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        class Probe$Closure1_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass1_0", "System.Object"], Probe$Closure1_0.prototype, null);
          }
          a = null;
          static $new() {
            const $o = new Probe$Closure1_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0() {
            if ((EnsureNotNull(this).a ?? null) !== null) {
              const s = EnsureNotNull(EnsureNotNull(this).a).S;
              if ((s ?? null) !== null) {
                return (_108a0cebdc4430d6(s) | 0) === 1 ? 1 : 0;
              }
            }
            return 0;
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          S = null;
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          let c;
          const value3 = Probe$Closure1_0.$new();
          const value2 = value3;
          if (x >= 0) {
            c = C.$new();
            const value = c;
            const result = x ? "a" : null;
            EnsureNotNull(value).S = result;
          } else {
            c = null;
          }
          value2.a = c;
          return CreateDelegate(value3, ($t, ...$a) => Boolean(Probe$Closure1_0.prototype.$lambda$Run$0.call($t, ...$a)), "[Example]Probe/<>c__DisplayClass1_0::<Run>b__0|32/0/0/bool|", "System.Func<System.Boolean>", 1, 0)() ? x : 7;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ExtendedRepeat() => Check(
        """
        sealed class C
        {
            public string S;
        }

        public static int Run(int x)
        {
            C a = x < 0 ? null : new C
            {
                S = x == 0 ? null : "a"
            };
            int sum = 0;
            for (int i = 0; i < 3; i++)
            {
                if (a is { S.Length: 1 })
                    sum += i + x;
                else
                    sum--;
            }

            return sum;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          S = null;
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          let c;
          if (x >= 0) {
            c = C.$new();
            const value2 = c;
            const result = x ? "a" : null;
            EnsureNotNull(value2).S = result;
          } else {
            c = null;
          }
          const value = c;
          let total = 0;
          for (let i = 0; i < 3; i++) {
            if ((value ?? null) !== null) {
              const s = value.S;
              if ((s ?? null) !== null && (_108a0cebdc4430d6(s) | 0) === 1) {
                total = total + (i + x | 0) | 0;
                continue;
              }
            }
            total = total - 1 | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ExtendedAssign() => Check(
        """
        sealed class C
        {
            public string S;
        }

        public static int Run(int x)
        {
            C a = x < 0 ? null : new C
            {
                S = x == 0 ? null : "a"
            };
            int y = 0;
            if (a is { S.Length: 1 })
                y = x++;
            else
                y = --x;
            return y * 10 + x;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          S = null;
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          let result;
          let c;
          $join0: {
            if ((x | 0) >= 0) {
              c = C.$new();
              const value4 = c;
              const result2 = x ? "a" : null;
              EnsureNotNull(value4).S = result2;
            } else {
              c = null;
            }
            const value = c;
            if ((value ?? null) !== null) {
              const s = EnsureNotNull(value).S;
              if ((s ?? null) !== null && (_108a0cebdc4430d6(s) | 0) === 1) {
                const value3 = x;
                x = value3 + 1 | 0;
                result = value3;
                break $join0;
              }
            }
            const value2 = x - 1 | 0;
            x = value2;
            result = value2;
          }
          return Math.imul(result, 10) + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ExtendedFinally() => Check(
        """
        sealed class C
        {
            public string S;
        }

        public static int Run(int x)
        {
            C a = x < 0 ? null : new C
            {
                S = x == 0 ? null : "a"
            };
            int v = x;
            try
            {
                v *= 2;
            }
            finally
            {
                if (a is { S.Length: 1 })
                    v++;
            }

            return v;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          S = null;
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          let c;
          if (x >= 0) {
            c = C.$new();
            const value2 = c;
            const result = x ? "a" : null;
            EnsureNotNull(value2).S = result;
          } else {
            c = null;
          }
          const value = c;
          let total = x;
          try {
            total = Math.imul(total, 2);
          } finally {
            if ((value ?? null) !== null) {
              const s = value.S;
              if ((s ?? null) !== null && (_108a0cebdc4430d6(s) | 0) === 1) {
                total = total + 1 | 0;
              }
            }
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ExtendedAsync() => Check(
        """
        sealed class C
        {
            public string S;
        }

        public static async Task<int> Run(int x)
        {
            C a = x < 0 ? null : new C
            {
                S = x == 0 ? null : "a"
            };
            await Task.Yield();
            return a is { S.Length: 1 } ? x + 1 : -1;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          S = null;
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export async function Run(x) {
          x = x | 0;
          let c;
          let merged;
          $join0: {
            if (x >= 0) {
              c = C.$new();
              const value = c;
              const result = x ? "a" : null;
              EnsureNotNull(value).S = result;
            } else {
              c = null;
            }
            const a = c;
            await 0;
            if ((a ?? null) !== null) {
              const V_4 = EnsureNotNull(a).S;
              if ((V_4 ?? null) !== null && (_108a0cebdc4430d6(V_4) | 0) === 1) {
                merged = x + 1 | 0;
                break $join0;
              }
            }
            merged = -1;
          }
          return merged;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PositionalFilter() => Check(
        """
        record C(int Left, int Right);

        public static int Run(int x)
        {
            C a = x < 0 ? null : new C(x, 2);
            try
            {
                throw new Exception();
            }
            catch (Exception)when (a is (> 0, 2))
            {
                return x;
            }
            catch
            {
                return -7;
            }
        }
        """,
        """
        import { CreateException, EnterHandler, LeaveHandler, MatchHandler } from "./bcl/ExceptionModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.IEquatable<Probe/C>", "System.Object"], C.prototype, null);
          }
          $backing$Left = 0;
          $backing$Right = 0;
          static $new$3644c7285def9590(Left, Right) {
            const $o = new C;
            $o.$ctor$3644c7285def9590(Left, Right);
            return $o;
          }
          $ctor$3644c7285def9590(Left, Right) {
            this.$backing$Left = Left | 0;
            this.$backing$Right = Right | 0;
          }
          get_Left() {
            return EnsureNotNull(this).$backing$Left;
          }
          get_Right() {
            return EnsureNotNull(this).$backing$Right;
          }
          Deconstruct(Left, Right) {
            const left = C.prototype.get_Left.call(this);
            Left.set(left | 0);
            const right = C.prototype.get_Right.call(this);
            Right.set(right | 0);
          }
        }

        export function Run(x) {
          x = x | 0;
          let value2;
          let value3;
          let merged;
          let merged2;
          const value = x >= 0 ? C.$new$3644c7285def9590(x, 2) : null;
          {
            const $frame = EnterHandler($caught => {
              try {
                if ((() => {
                  $join1: {
                    $join0: {
                      if (IsInstance($caught, "System.Exception") === null) {
                        merged = 0;
                        break $join1;
                      }
                      if ((value ?? null) !== null) {
                        const reference2 = CreateReference(() => value2, $v => {
                          value2 = $v | 0;
                        });
                        const reference = CreateReference(() => value3, $v => {
                          value3 = $v | 0;
                        });
                        value.Deconstruct(reference2, reference);
                        if ((value2 | 0) > 0) {
                          merged2 = (value3 | 0) === 2 ? 1 : 0;
                          break $join0;
                        }
                      }
                      merged2 = 0;
                    }
                    merged = (merged2 | 0) !== 0 ? 1 : 0;
                  }
                  return merged;
                })()) {
                  return 0;
                }
              } catch { }
              return 1;
              return -1;
            });
            try {
              try {
                throw CreateException(["System.Exception", "System.Object"], "Exception of type 'System.Exception' was thrown.", null, null);
              } finally {
                LeaveHandler($frame);
              }
            } catch ($caught) {
              const $match = MatchHandler($frame, $caught);
              if ($match === 0) {
                return x;
              } else if ($match === 1) {
                return -7;
              } else
                throw $caught;
            }
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PositionalLambda() => Check(
        """
        record C(int Left, int Right);

        public static int Run(int x)
        {
            C a = x < 0 ? null : new C(x, 2);
            Func<bool> match = () => a is (> 0, 2);
            return match() ? x : 7;
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure1_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass1_0", "System.Object"], Probe$Closure1_0.prototype, null);
          }
          a = null;
          static $new() {
            const $o = new Probe$Closure1_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0() {
            let value;
            let value2;
            if ((EnsureNotNull(this).a ?? null) !== null) {
              const a = EnsureNotNull(this).a;
              const reference2 = CreateReference(() => value, $v => {
                value = $v | 0;
              });
              const reference = CreateReference(() => value2, $v => {
                value2 = $v | 0;
              });
              EnsureNotNull(a).Deconstruct(reference2, reference);
              if ((value | 0) > 0) {
                return (value2 | 0) === 2 ? 1 : 0;
              }
            }
            return 0;
          }
        }

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.IEquatable<Probe/C>", "System.Object"], C.prototype, null);
          }
          $backing$Left = 0;
          $backing$Right = 0;
          static $new$3644c7285def9590(Left, Right) {
            const $o = new C;
            $o.$ctor$3644c7285def9590(Left, Right);
            return $o;
          }
          $ctor$3644c7285def9590(Left, Right) {
            this.$backing$Left = Left | 0;
            this.$backing$Right = Right | 0;
          }
          get_Left() {
            return EnsureNotNull(this).$backing$Left;
          }
          get_Right() {
            return EnsureNotNull(this).$backing$Right;
          }
          Deconstruct(Left, Right) {
            const left = C.prototype.get_Left.call(this);
            Left.set(left | 0);
            const right = C.prototype.get_Right.call(this);
            Right.set(right | 0);
          }
        }

        export function Run(x) {
          x = x | 0;
          const value2 = Probe$Closure1_0.$new();
          const value = value2;
          const result = x >= 0 ? C.$new$3644c7285def9590(x, 2) : null;
          value.a = result;
          return CreateDelegate(value2, ($t, ...$a) => Boolean(Probe$Closure1_0.prototype.$lambda$Run$0.call($t, ...$a)), "[Example]Probe/<>c__DisplayClass1_0::<Run>b__0|32/0/0/bool|", "System.Func<System.Boolean>", 1, 0)() ? x : 7;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PositionalRepeat() => Check(
        """
        record C(int Left, int Right);

        public static int Run(int x)
        {
            C a = x < 0 ? null : new C(x, 2);
            int sum = 0;
            for (int i = 0; i < 3; i++)
            {
                if (a is (> 0, 2))
                    sum += i + x;
                else
                    sum--;
            }

            return sum;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.IEquatable<Probe/C>", "System.Object"], C.prototype, null);
          }
          $backing$Left = 0;
          $backing$Right = 0;
          static $new$3644c7285def9590(Left, Right) {
            const $o = new C;
            $o.$ctor$3644c7285def9590(Left, Right);
            return $o;
          }
          $ctor$3644c7285def9590(Left, Right) {
            this.$backing$Left = Left | 0;
            this.$backing$Right = Right | 0;
          }
          get_Left() {
            return EnsureNotNull(this).$backing$Left;
          }
          get_Right() {
            return EnsureNotNull(this).$backing$Right;
          }
          Deconstruct(Left, Right) {
            const left = C.prototype.get_Left.call(this);
            Left.set(left | 0);
            const right = C.prototype.get_Right.call(this);
            Right.set(right | 0);
          }
        }

        export function Run(x) {
          x = x | 0;
          let value2;
          let value3;
          const value = x >= 0 ? C.$new$3644c7285def9590(x, 2) : null;
          let total = 0;
          for (let i = 0; i < 3; i++) {
            if ((value ?? null) !== null) {
              const reference2 = CreateReference(() => value2, $v => {
                value2 = $v | 0;
              });
              const reference = CreateReference(() => value3, $v => {
                value3 = $v | 0;
              });
              value.Deconstruct(reference2, reference);
              if ((value2 | 0) > 0 && (value3 | 0) === 2) {
                total = total + (i + x | 0) | 0;
                continue;
              }
            }
            total = total - 1 | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PositionalAssign() => Check(
        """
        record C(int Left, int Right);

        public static int Run(int x)
        {
            C a = x < 0 ? null : new C(x, 2);
            int y = 0;
            if (a is (> 0, 2))
                y = x++;
            else
                y = --x;
            return y * 10 + x;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.IEquatable<Probe/C>", "System.Object"], C.prototype, null);
          }
          $backing$Left = 0;
          $backing$Right = 0;
          static $new$3644c7285def9590(Left, Right) {
            const $o = new C;
            $o.$ctor$3644c7285def9590(Left, Right);
            return $o;
          }
          $ctor$3644c7285def9590(Left, Right) {
            this.$backing$Left = Left | 0;
            this.$backing$Right = Right | 0;
          }
          get_Left() {
            return EnsureNotNull(this).$backing$Left;
          }
          get_Right() {
            return EnsureNotNull(this).$backing$Right;
          }
          Deconstruct(Left, Right) {
            const left = C.prototype.get_Left.call(this);
            Left.set(left | 0);
            const right = C.prototype.get_Right.call(this);
            Right.set(right | 0);
          }
        }

        export function Run(x) {
          x = x | 0;
          let value2 = 0;
          let value3 = 0;
          let result;
          $join0: {
            const value = (x | 0) >= 0 ? C.$new$3644c7285def9590(x, 2) : null;
            if ((value ?? null) !== null) {
              const reference2 = CreateReference(() => value2, $v => {
                value2 = $v | 0;
              });
              const reference = CreateReference(() => value3, $v => {
                value3 = $v | 0;
              });
              EnsureNotNull(value).Deconstruct(reference2, reference);
              if ((value2 | 0) > 0 && (value3 | 0) === 2) {
                const value5 = x;
                x = value5 + 1 | 0;
                result = value5;
                break $join0;
              }
            }
            const value4 = x - 1 | 0;
            x = value4;
            result = value4;
          }
          return Math.imul(result, 10) + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PositionalFinally() => Check(
        """
        record C(int Left, int Right);

        public static int Run(int x)
        {
            C a = x < 0 ? null : new C(x, 2);
            int v = x;
            try
            {
                v *= 2;
            }
            finally
            {
                if (a is (> 0, 2))
                    v++;
            }

            return v;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.IEquatable<Probe/C>", "System.Object"], C.prototype, null);
          }
          $backing$Left = 0;
          $backing$Right = 0;
          static $new$3644c7285def9590(Left, Right) {
            const $o = new C;
            $o.$ctor$3644c7285def9590(Left, Right);
            return $o;
          }
          $ctor$3644c7285def9590(Left, Right) {
            this.$backing$Left = Left | 0;
            this.$backing$Right = Right | 0;
          }
          get_Left() {
            return EnsureNotNull(this).$backing$Left;
          }
          get_Right() {
            return EnsureNotNull(this).$backing$Right;
          }
          Deconstruct(Left, Right) {
            const left = C.prototype.get_Left.call(this);
            Left.set(left | 0);
            const right = C.prototype.get_Right.call(this);
            Right.set(right | 0);
          }
        }

        export function Run(x) {
          x = x | 0;
          let value2;
          let value3;
          const value = x >= 0 ? C.$new$3644c7285def9590(x, 2) : null;
          let total = x;
          try {
            total = Math.imul(total, 2);
          } finally {
            if ((value ?? null) !== null) {
              const reference2 = CreateReference(() => value2, $v => {
                value2 = $v | 0;
              });
              const reference = CreateReference(() => value3, $v => {
                value3 = $v | 0;
              });
              value.Deconstruct(reference2, reference);
              if ((value2 | 0) > 0 && (value3 | 0) === 2) {
                total = total + 1 | 0;
              }
            }
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PositionalAsync() => Check(
        """
        record C(int Left, int Right);

        public static async Task<int> Run(int x)
        {
            C a = x < 0 ? null : new C(x, 2);
            await Task.Yield();
            return a is (> 0, 2) ? x + 1 : -1;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.IEquatable<Probe/C>", "System.Object"], C.prototype, null);
          }
          $backing$Left = 0;
          $backing$Right = 0;
          static $new$3644c7285def9590(Left, Right) {
            const $o = new C;
            $o.$ctor$3644c7285def9590(Left, Right);
            return $o;
          }
          $ctor$3644c7285def9590(Left, Right) {
            this.$backing$Left = Left | 0;
            this.$backing$Right = Right | 0;
          }
          get_Left() {
            return EnsureNotNull(this).$backing$Left;
          }
          get_Right() {
            return EnsureNotNull(this).$backing$Right;
          }
          Deconstruct(Left, Right) {
            const left = C.prototype.get_Left.call(this);
            Left.set(left | 0);
            const right = C.prototype.get_Right.call(this);
            Right.set(right | 0);
          }
        }

        export async function Run(x) {
          x = x | 0;
          let V_5;
          let V_4;
          let merged;
          $join0: {
            const a = x >= 0 ? C.$new$3644c7285def9590(x, 2) : null;
            await 0;
            if ((a ?? null) !== null) {
              const reference2 = CreateReference(() => V_4, $v => {
                V_4 = $v | 0;
              });
              const reference = CreateReference(() => V_5, $v => {
                V_5 = $v | 0;
              });
              EnsureNotNull(a).Deconstruct(reference2, reference);
              if ((V_4 | 0) > 0 && (V_5 | 0) === 2) {
                merged = x + 1 | 0;
                break $join0;
              }
            }
            merged = -1;
          }
          return merged;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task EnumFilter() => Check(
        """
        enum Mode
        {
            Off,
            On,
            Auto
        }

        public static int Run(int x)
        {
            Mode a = (Mode)x;
            try
            {
                throw new Exception();
            }
            catch (Exception)when (a is Mode.On or Mode.Auto)
            {
                return x;
            }
            catch
            {
                return -7;
            }
        }
        """,
        """
        import { CreateException, EnterHandler, LeaveHandler, MatchHandler } from "./bcl/ExceptionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let merged;
          const value = x;
          {
            const $frame = EnterHandler($caught => {
              try {
                if ((() => {
                  if (IsInstance($caught, "System.Exception") === null) {
                    merged = 0;
                  } else {
                    merged = value === 1 || value === 2 ? 1 : 0;
                  }
                  return merged;
                })()) {
                  return 0;
                }
              } catch { }
              return 1;
              return -1;
            });
            try {
              try {
                throw CreateException(["System.Exception", "System.Object"], "Exception of type 'System.Exception' was thrown.", null, null);
              } finally {
                LeaveHandler($frame);
              }
            } catch ($caught) {
              const $match = MatchHandler($frame, $caught);
              if ($match === 0) {
                return x;
              } else if ($match === 1) {
                return -7;
              } else
                throw $caught;
            }
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task EnumLambda() => Check(
        """
        enum Mode
        {
            Off,
            On,
            Auto
        }

        public static int Run(int x)
        {
            Mode a = (Mode)x;
            Func<bool> match = () => a is Mode.On or Mode.Auto;
            return match() ? x : 7;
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
          a = 0;
          static $new() {
            const $o = new Probe$Closure1_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0() {
            return (EnsureNotNull(this).a | 0) === 1 || (EnsureNotNull(this).a | 0) === 2 ? 1 : 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure1_0.$new();
          value.a = x;
          return CreateDelegate(value, ($t, ...$a) => Boolean(Probe$Closure1_0.prototype.$lambda$Run$0.call($t, ...$a)), "[Example]Probe/<>c__DisplayClass1_0::<Run>b__0|32/0/0/bool|", "System.Func<System.Boolean>", 1, 0)() ? x : 7;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task EnumRepeat() => Check(
        """
        enum Mode
        {
            Off,
            On,
            Auto
        }

        public static int Run(int x)
        {
            Mode a = (Mode)x;
            int sum = 0;
            for (int i = 0; i < 3; i++)
            {
                if (a is Mode.On or Mode.Auto)
                    sum += i + x;
                else
                    sum--;
            }

            return sum;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          const value = x;
          let total = 0;
          for (let i = 0; i < 3; i++) {
            total = value !== 1 && value !== 2 ? total - 1 | 0 : total + (i + x | 0) | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task EnumAssign() => Check(
        """
        enum Mode
        {
            Off,
            On,
            Auto
        }

        public static int Run(int x)
        {
            Mode a = (Mode)x;
            int y = 0;
            if (a is Mode.On or Mode.Auto)
                y = x++;
            else
                y = --x;
            return y * 10 + x;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let result;
          const value = x;
          if ((value | 0) !== 1 && (value | 0) !== 2) {
            const value2 = x - 1 | 0;
            x = value2;
            result = value2;
          } else {
            const value3 = x;
            x = value3 + 1 | 0;
            result = value3;
          }
          return Math.imul(result, 10) + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task EnumFinally() => Check(
        """
        enum Mode
        {
            Off,
            On,
            Auto
        }

        public static int Run(int x)
        {
            Mode a = (Mode)x;
            int v = x;
            try
            {
                v *= 2;
            }
            finally
            {
                if (a is Mode.On or Mode.Auto)
                    v++;
            }

            return v;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          const value = x;
          let total = x;
          try {
            total = Math.imul(total, 2);
          } finally {
            if (!(value !== 1 && value !== 2)) {
              total = total + 1 | 0;
            }
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task EnumAsync() => Check(
        """
        enum Mode
        {
            Off,
            On,
            Auto
        }

        public static async Task<int> Run(int x)
        {
            Mode a = (Mode)x;
            await Task.Yield();
            return a is Mode.On or Mode.Auto ? x + 1 : -1;
        }
        """,
        """
        export async function Run(x) {
          x = x | 0;
          const a = x;
          await 0;
          return a !== 1 && a !== 2 ? -1 : x + 1 | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StringListFilter() => Check(
        """
        public static int Run(int x)
        {
            string a = x < 0 ? null : x == 0 ? "" : "ab";
            try
            {
                throw new Exception();
            }
            catch (Exception)when (a is ['a', ..])
            {
                return x;
            }
            catch
            {
                return -7;
            }
        }
        """,
        """
        import { CreateException, EnterHandler, LeaveHandler, MatchHandler } from "./bcl/ExceptionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6, _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          let merged;
          let merged2;
          if (x >= 0) {
            merged = x ? "ab" : "";
          } else {
            merged = null;
          }
          const text = merged;
          {
            const $frame = EnterHandler($caught => {
              try {
                if ((() => {
                  if (IsInstance($caught, "System.Exception") === null) {
                    merged2 = 0;
                  } else {
                    merged2 = (text ?? null) !== null && (_108a0cebdc4430d6(text) | 0) >= 1 && (_c1eba4adc0194ef4(text, 0) | 0) === 97 ? 1 : 0;
                  }
                  return merged2;
                })()) {
                  return 0;
                }
              } catch { }
              return 1;
              return -1;
            });
            try {
              try {
                throw CreateException(["System.Exception", "System.Object"], "Exception of type 'System.Exception' was thrown.", null, null);
              } finally {
                LeaveHandler($frame);
              }
            } catch ($caught) {
              const $match = MatchHandler($frame, $caught);
              if ($match === 0) {
                return x;
              } else if ($match === 1) {
                return -7;
              } else
                throw $caught;
            }
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StringListLambda() => Check(
        """
        public static int Run(int x)
        {
            string a = x < 0 ? null : x == 0 ? "" : "ab";
            Func<bool> match = () => a is ['a', ..];
            return match() ? x : 7;
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6, _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          a = null;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0() {
            return (EnsureNotNull(this).a ?? null) !== null && (_108a0cebdc4430d6(EnsureNotNull(this).a) | 0) >= 1 && (_c1eba4adc0194ef4(EnsureNotNull(this).a, 0) | 0) === 97 ? 1 : 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          let merged;
          const value2 = Probe$Closure0_0.$new();
          const value = value2;
          if (x >= 0) {
            merged = x ? "ab" : "";
          } else {
            merged = null;
          }
          value.a = merged;
          return CreateDelegate(value2, ($t, ...$a) => Boolean(Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a)), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/0/bool|", "System.Func<System.Boolean>", 1, 0)() ? x : 7;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StringListRepeat() => Check(
        """
        public static int Run(int x)
        {
            string a = x < 0 ? null : x == 0 ? "" : "ab";
            int sum = 0;
            for (int i = 0; i < 3; i++)
            {
                if (a is ['a', ..])
                    sum += i + x;
                else
                    sum--;
            }

            return sum;
        }
        """,
        """
        import { _108a0cebdc4430d6, _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          let merged;
          if (x >= 0) {
            merged = x ? "ab" : "";
          } else {
            merged = null;
          }
          const text = merged;
          let total = 0;
          for (let i = 0; i < 3; i++) {
            total = (text ?? null) !== null && (!((_108a0cebdc4430d6(text) | 0) < 1) && (_c1eba4adc0194ef4(text, 0) | 0) === 97) ? total + (i + x | 0) | 0 : total - 1 | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StringListAssign() => Check(
        """
        public static int Run(int x)
        {
            string a = x < 0 ? null : x == 0 ? "" : "ab";
            int y = 0;
            if (a is ['a', ..])
                y = x++;
            else
                y = --x;
            return y * 10 + x;
        }
        """,
        """
        import { _108a0cebdc4430d6, _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          let result;
          let merged;
          if ((x | 0) >= 0) {
            merged = x ? "ab" : "";
          } else {
            merged = null;
          }
          const text = merged;
          if ((text ?? null) !== null && ((_108a0cebdc4430d6(text) | 0) >= 1 && (_c1eba4adc0194ef4(text, 0) | 0) === 97)) {
            const value2 = x;
            x = value2 + 1 | 0;
            result = value2;
          } else {
            const value = x - 1 | 0;
            x = value;
            result = value;
          }
          return Math.imul(result, 10) + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StringListFinally() => Check(
        """
        public static int Run(int x)
        {
            string a = x < 0 ? null : x == 0 ? "" : "ab";
            int v = x;
            try
            {
                v *= 2;
            }
            finally
            {
                if (a is ['a', ..])
                    v++;
            }

            return v;
        }
        """,
        """
        import { _108a0cebdc4430d6, _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          let merged;
          if (x >= 0) {
            merged = x ? "ab" : "";
          } else {
            merged = null;
          }
          const text = merged;
          let total = x;
          try {
            total = Math.imul(total, 2);
          } finally {
            if ((text ?? null) !== null && (!((_108a0cebdc4430d6(text) | 0) < 1) && (_c1eba4adc0194ef4(text, 0) | 0) === 97)) {
              total = total + 1 | 0;
            }
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StringListAsync() => Check(
        """
        public static async Task<int> Run(int x)
        {
            string a = x < 0 ? null : x == 0 ? "" : "ab";
            await Task.Yield();
            return a is ['a', ..] ? x + 1 : -1;
        }
        """,
        """
        import { _108a0cebdc4430d6, _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        export async function Run(x) {
          x = x | 0;
          let merged;
          if (x >= 0) {
            merged = x ? "ab" : "";
          } else {
            merged = null;
          }
          const a = merged;
          await 0;
          return (a ?? null) !== null && ((_108a0cebdc4430d6(a) | 0) >= 1 && (_c1eba4adc0194ef4(a, 0) | 0) === 97) ? x + 1 | 0 : -1;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NestedListFilter() => Check(
        """
        public static int Run(int x)
        {
            int[][] a = [[x], [1, 2]];
            try
            {
                throw new Exception();
            }
            catch (Exception)when (a is [ [> 0], [1, ..]])
            {
                return x;
            }
            catch
            {
                return -7;
            }
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { CreateException, EnterHandler, LeaveHandler, MatchHandler } from "./bcl/ExceptionModule.js";
        import { EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let merged;
          let merged2;
          const array6 = CreateArray(null, 2, "System.Int32[]", null);
          const array5 = CreateArray(Int32Array, 1, "System.Int32", null);
          array5[0] = x;
          SetArrayElement(array6, 0, array5, false);
          const array4 = CreateArray(Int32Array, 2, "System.Int32", null);
          array4[0] = 1;
          array4[1] = 2;
          SetArrayElement(array6, 1, array4, false);
          const array = array6;
          {
            const $frame = EnterHandler($caught => {
              try {
                if ((() => {
                  $join1: {
                    $join0: {
                      if (IsInstance($caught, "System.Exception") === null) {
                        merged = 0;
                        break $join1;
                      }
                      if ((array ?? null) !== null && (array.length | 0) === 2) {
                        const array2 = GetArrayElement(array, 0, false);
                        if ((array2 ?? null) !== null && ((EnsureNotNull(array2).length | 0) === 1 && !((GetArrayElement(array2, 0, false) | 0) <= 0))) {
                          const array3 = GetArrayElement(array, 1, false);
                          if ((array3 ?? null) !== null && (EnsureNotNull(array3).length | 0) >= 1) {
                            merged2 = (GetArrayElement(array3, 0, false) | 0) === 1 ? 1 : 0;
                            break $join0;
                          }
                        }
                      }
                      merged2 = 0;
                    }
                    merged = (merged2 | 0) !== 0 ? 1 : 0;
                  }
                  return merged;
                })()) {
                  return 0;
                }
              } catch { }
              return 1;
              return -1;
            });
            try {
              try {
                throw CreateException(["System.Exception", "System.Object"], "Exception of type 'System.Exception' was thrown.", null, null);
              } finally {
                LeaveHandler($frame);
              }
            } catch ($caught) {
              const $match = MatchHandler($frame, $caught);
              if ($match === 0) {
                return x;
              } else if ($match === 1) {
                return -7;
              } else
                throw $caught;
            }
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NestedListLambda() => Check(
        """
        public static int Run(int x)
        {
            int[][] a = [[x], [1, 2]];
            Func<bool> match = () => a is [ [> 0], [1, ..]];
            return match() ? x : 7;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          a = null;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0() {
            if ((EnsureNotNull(this).a ?? null) !== null && (EnsureNotNull(EnsureNotNull(this).a).length | 0) === 2) {
              const array = GetArrayElement(EnsureNotNull(this).a, 0, false);
              if ((array ?? null) !== null && ((EnsureNotNull(array).length | 0) === 1 && !((GetArrayElement(array, 0, false) | 0) <= 0))) {
                const array2 = GetArrayElement(EnsureNotNull(this).a, 1, false);
                if ((array2 ?? null) !== null && (EnsureNotNull(array2).length | 0) >= 1) {
                  return (GetArrayElement(array2, 0, false) | 0) === 1 ? 1 : 0;
                }
              }
            }
            return 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          const array3 = CreateArray(null, 2, "System.Int32[]", null);
          const array2 = CreateArray(Int32Array, 1, "System.Int32", null);
          array2[0] = x;
          SetArrayElement(array3, 0, array2, false);
          const array = CreateArray(Int32Array, 2, "System.Int32", null);
          array[0] = 1;
          array[1] = 2;
          SetArrayElement(array3, 1, array, false);
          value.a = array3;
          return CreateDelegate(value, ($t, ...$a) => Boolean(Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a)), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/0/bool|", "System.Func<System.Boolean>", 1, 0)() ? x : 7;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NestedListRepeat() => Check(
        """
        public static int Run(int x)
        {
            int[][] a = [[x], [1, 2]];
            int sum = 0;
            for (int i = 0; i < 3; i++)
            {
                if (a is [ [> 0], [1, ..]])
                    sum += i + x;
                else
                    sum--;
            }

            return sum;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const array6 = CreateArray(null, 2, "System.Int32[]", null);
          const array5 = CreateArray(Int32Array, 1, "System.Int32", null);
          array5[0] = x;
          SetArrayElement(array6, 0, array5, false);
          const array4 = CreateArray(Int32Array, 2, "System.Int32", null);
          array4[0] = 1;
          array4[1] = 2;
          SetArrayElement(array6, 1, array4, false);
          const array = array6;
          let total = 0;
          for (let i = 0; i < 3; i++) {
            if ((array ?? null) !== null && (array.length | 0) === 2) {
              const array2 = GetArrayElement(array, 0, false);
              if ((array2 ?? null) !== null && ((EnsureNotNull(array2).length | 0) === 1 && !((GetArrayElement(array2, 0, false) | 0) <= 0))) {
                const array3 = GetArrayElement(array, 1, false);
                if ((array3 ?? null) !== null && (!((EnsureNotNull(array3).length | 0) < 1) && (GetArrayElement(array3, 0, false) | 0) === 1)) {
                  total = total + (i + x | 0) | 0;
                  continue;
                }
              }
            }
            total = total - 1 | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NestedListAssign() => Check(
        """
        public static int Run(int x)
        {
            int[][] a = [[x], [1, 2]];
            int y = 0;
            if (a is [ [> 0], [1, ..]])
                y = x++;
            else
                y = --x;
            return y * 10 + x;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let result;
          $join0: {
            const array6 = CreateArray(null, 2, "System.Int32[]", null);
            const array5 = CreateArray(Int32Array, 1, "System.Int32", null);
            array5[0] = x;
            SetArrayElement(array6, 0, array5, false);
            const array4 = CreateArray(Int32Array, 2, "System.Int32", null);
            array4[0] = 1;
            array4[1] = 2;
            SetArrayElement(array6, 1, array4, false);
            const array = array6;
            if ((array ?? null) !== null && (array.length | 0) === 2) {
              const array2 = GetArrayElement(array, 0, false);
              if ((array2 ?? null) !== null && ((EnsureNotNull(array2).length | 0) === 1 && !((GetArrayElement(array2, 0, false) | 0) <= 0))) {
                const array3 = GetArrayElement(array, 1, false);
                if ((array3 ?? null) !== null && ((EnsureNotNull(array3).length | 0) >= 1 && (GetArrayElement(array3, 0, false) | 0) === 1)) {
                  const value2 = x;
                  x = value2 + 1 | 0;
                  result = value2;
                  break $join0;
                }
              }
            }
            const value = x - 1 | 0;
            x = value;
            result = value;
          }
          return Math.imul(result, 10) + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NestedListFinally() => Check(
        """
        public static int Run(int x)
        {
            int[][] a = [[x], [1, 2]];
            int v = x;
            try
            {
                v *= 2;
            }
            finally
            {
                if (a is [ [> 0], [1, ..]])
                    v++;
            }

            return v;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const array6 = CreateArray(null, 2, "System.Int32[]", null);
          const array5 = CreateArray(Int32Array, 1, "System.Int32", null);
          array5[0] = x;
          SetArrayElement(array6, 0, array5, false);
          const array4 = CreateArray(Int32Array, 2, "System.Int32", null);
          array4[0] = 1;
          array4[1] = 2;
          SetArrayElement(array6, 1, array4, false);
          const array = array6;
          let total = x;
          try {
            total = Math.imul(total, 2);
          } finally {
            if ((array ?? null) !== null && (array.length | 0) === 2) {
              const array2 = GetArrayElement(array, 0, false);
              if ((array2 ?? null) !== null && ((EnsureNotNull(array2).length | 0) === 1 && !((GetArrayElement(array2, 0, false) | 0) <= 0))) {
                const array3 = GetArrayElement(array, 1, false);
                if ((array3 ?? null) !== null && (!((EnsureNotNull(array3).length | 0) < 1) && (GetArrayElement(array3, 0, false) | 0) === 1)) {
                  total = total + 1 | 0;
                }
              }
            }
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NestedListAsync() => Check(
        """
        public static async Task<int> Run(int x)
        {
            int[][] a = [[x], [1, 2]];
            await Task.Yield();
            return a is [ [> 0], [1, ..]] ? x + 1 : -1;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        export async function Run(x) {
          x = x | 0;
          let merged;
          $join0: {
            const array3 = CreateArray(null, 2, "System.Int32[]", null);
            const array2 = CreateArray(Int32Array, 1, "System.Int32", null);
            array2[0] = x;
            SetArrayElement(array3, 0, array2, false);
            const array = CreateArray(Int32Array, 2, "System.Int32", null);
            array[0] = 1;
            array[1] = 2;
            SetArrayElement(array3, 1, array, false);
            const a = array3;
            await 0;
            if ((a ?? null) !== null && (a.length | 0) === 2) {
              const V_4 = GetArrayElement(a, 0, false);
              if ((V_4 ?? null) !== null && ((EnsureNotNull(V_4).length | 0) === 1 && !((GetArrayElement(V_4, 0, false) | 0) <= 0))) {
                const V_5 = GetArrayElement(a, 1, false);
                if ((V_5 ?? null) !== null && ((EnsureNotNull(V_5).length | 0) >= 1 && (GetArrayElement(V_5, 0, false) | 0) === 1)) {
                  merged = x + 1 | 0;
                  break $join0;
                }
              }
            }
            merged = -1;
          }
          return merged;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);
}
