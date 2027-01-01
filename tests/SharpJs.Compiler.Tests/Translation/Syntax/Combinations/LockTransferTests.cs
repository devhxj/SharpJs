using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax;

public sealed class LockTransferTests : SyntaxTest
{
    [Fact]
    public Task LocalEarlyReturn() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            object gate = new();
            try
            {
                for (int i = 0; i < 3; i++)
                    lock (gate)
                    {
                        if (x < 0)
                            return x;
                        sum += i;
                    }
            }
            catch (Exception)
            {
                sum -= 11;
            }

            return sum;
        }
        """,
        """
        import { MonitorAcquire, MonitorExit } from "./bcl/MonitorModule.js";
        import { CreateObject } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          let total = 0;
          const value = CreateObject();
          try {
            for (let i = 0; i < 3; i++) {
              MonitorAcquire(value);
              try {
                if (x < 0) {
                  return x;
                }
                total = total + i | 0;
              } finally {
                MonitorExit(value);
              }
            }
          } catch ($caught) {
            total = total - 11 | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task PropertyEarlyReturn() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            object gate = new();
            object Read()
            {
                sum++;
                return gate;
            }

            try
            {
                for (int i = 0; i < 3; i++)
                    lock (Read())
                    {
                        if (x < 0)
                            return x;
                        sum += i;
                    }
            }
            catch (Exception)
            {
                sum -= 11;
            }

            return sum;
        }
        """,
        """
        import { MonitorAcquire, MonitorExit } from "./bcl/MonitorModule.js";
        import { CreateObject } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          function Read() {
            sum = sum + 1 | 0;
            return gate;
          }
          let sum = 0;
          const gate = CreateObject();
          try {
            for (let i = 0; i < 3; i++) {
              const value = Read();
              MonitorAcquire(value);
              try {
                if (x < 0) {
                  return x;
                }
                sum = sum + i | 0;
              } finally {
                MonitorExit(value);
              }
            }
          } catch ($caught) {
            sum = sum - 11 | 0;
          }
          return sum;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task NullableEarlyReturn() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            object gate = x < 0 ? null : new object ();
            try
            {
                for (int i = 0; i < 3; i++)
                    lock (gate)
                    {
                        if (x < 0)
                            return x;
                        sum += i;
                    }
            }
            catch (Exception)
            {
                sum -= 11;
            }

            return sum;
        }
        """,
        """
        import { MonitorAcquire, MonitorExit } from "./bcl/MonitorModule.js";
        import { CreateObject } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          let total = 0;
          const value = x >= 0 ? CreateObject() : null;
          try {
            for (let i = 0; i < 3; i++) {
              MonitorAcquire(value);
              try {
                if (x < 0) {
                  return x;
                }
                total = total + i | 0;
              } finally {
                MonitorExit(value);
              }
            }
          } catch ($caught) {
            total = total - 11 | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LocalBreak() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            object gate = new();
            try
            {
                for (int i = 0; i < 3; i++)
                    lock (gate)
                    {
                        if (x == i)
                            break;
                        sum += i;
                    }
            }
            catch (Exception)
            {
                sum -= 11;
            }

            return sum;
        }
        """,
        """
        import { MonitorAcquire, MonitorExit } from "./bcl/MonitorModule.js";
        import { CreateObject } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          let total = 0;
          const value = CreateObject();
          try {
            for (let i = 0; i < 3; i++) {
              MonitorAcquire(value);
              try {
                if (x === i) {
                  break;
                }
                total = total + i | 0;
              } finally {
                MonitorExit(value);
              }
            }
          } catch ($caught) {
            total = total - 11 | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task PropertyBreak() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            object gate = new();
            object Read()
            {
                sum++;
                return gate;
            }

            try
            {
                for (int i = 0; i < 3; i++)
                    lock (Read())
                    {
                        if (x == i)
                            break;
                        sum += i;
                    }
            }
            catch (Exception)
            {
                sum -= 11;
            }

            return sum;
        }
        """,
        """
        import { MonitorAcquire, MonitorExit } from "./bcl/MonitorModule.js";
        import { CreateObject } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          function Read() {
            sum = sum + 1 | 0;
            return gate;
          }
          let sum = 0;
          const gate = CreateObject();
          try {
            for (let i = 0; i < 3; i++) {
              const value = Read();
              MonitorAcquire(value);
              try {
                if (x === i) {
                  break;
                }
                sum = sum + i | 0;
              } finally {
                MonitorExit(value);
              }
            }
          } catch ($caught) {
            sum = sum - 11 | 0;
          }
          return sum;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task NullableBreak() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            object gate = x < 0 ? null : new object ();
            try
            {
                for (int i = 0; i < 3; i++)
                    lock (gate)
                    {
                        if (x == i)
                            break;
                        sum += i;
                    }
            }
            catch (Exception)
            {
                sum -= 11;
            }

            return sum;
        }
        """,
        """
        import { MonitorAcquire, MonitorExit } from "./bcl/MonitorModule.js";
        import { CreateObject } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          let total = 0;
          const value = x >= 0 ? CreateObject() : null;
          try {
            for (let i = 0; i < 3; i++) {
              MonitorAcquire(value);
              try {
                if (x === i) {
                  break;
                }
                total = total + i | 0;
              } finally {
                MonitorExit(value);
              }
            }
          } catch ($caught) {
            total = total - 11 | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LocalContinue() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            object gate = new();
            try
            {
                for (int i = 0; i < 3; i++)
                    lock (gate)
                    {
                        if (x == i)
                            continue;
                        sum += i;
                    }
            }
            catch (Exception)
            {
                sum -= 11;
            }

            return sum;
        }
        """,
        """
        import { MonitorAcquire, MonitorExit } from "./bcl/MonitorModule.js";
        import { CreateObject } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          let total = 0;
          const value = CreateObject();
          try {
            for (let i = 0; i < 3; i++) {
              MonitorAcquire(value);
              try {
                if (x !== i) {
                  total = total + i | 0;
                }
              } finally {
                MonitorExit(value);
              }
            }
          } catch ($caught) {
            total = total - 11 | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task PropertyContinue() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            object gate = new();
            object Read()
            {
                sum++;
                return gate;
            }

            try
            {
                for (int i = 0; i < 3; i++)
                    lock (Read())
                    {
                        if (x == i)
                            continue;
                        sum += i;
                    }
            }
            catch (Exception)
            {
                sum -= 11;
            }

            return sum;
        }
        """,
        """
        import { MonitorAcquire, MonitorExit } from "./bcl/MonitorModule.js";
        import { CreateObject } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          function Read() {
            sum = sum + 1 | 0;
            return gate;
          }
          let sum = 0;
          const gate = CreateObject();
          try {
            for (let i = 0; i < 3; i++) {
              const value = Read();
              MonitorAcquire(value);
              try {
                if (x !== i) {
                  sum = sum + i | 0;
                }
              } finally {
                MonitorExit(value);
              }
            }
          } catch ($caught) {
            sum = sum - 11 | 0;
          }
          return sum;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task NullableContinue() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            object gate = x < 0 ? null : new object ();
            try
            {
                for (int i = 0; i < 3; i++)
                    lock (gate)
                    {
                        if (x == i)
                            continue;
                        sum += i;
                    }
            }
            catch (Exception)
            {
                sum -= 11;
            }

            return sum;
        }
        """,
        """
        import { MonitorAcquire, MonitorExit } from "./bcl/MonitorModule.js";
        import { CreateObject } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          let total = 0;
          const value = x >= 0 ? CreateObject() : null;
          try {
            for (let i = 0; i < 3; i++) {
              MonitorAcquire(value);
              try {
                if (x !== i) {
                  total = total + i | 0;
                }
              } finally {
                MonitorExit(value);
              }
            }
          } catch ($caught) {
            total = total - 11 | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LocalGoto() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            object gate = new();
            try
            {
                for (int i = 0; i < 3; i++)
                    lock (gate)
                    {
                        if (x == i)
                            goto Done;
                        sum += i;
                    }
            }
            catch (Exception)
            {
                sum -= 11;
            }

            Done:
                return sum;
        }
        """,
        """
        import { MonitorAcquire, MonitorExit } from "./bcl/MonitorModule.js";
        import { CreateObject } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          let total = 0;
          const value = CreateObject();
          try {
            for (let i = 0; i < 3; i++) {
              MonitorAcquire(value);
              try {
                if (x === i) {
                  break;
                }
                total = total + i | 0;
              } finally {
                MonitorExit(value);
              }
            }
          } catch ($caught) {
            total = total - 11 | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task PropertyGoto() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            object gate = new();
            object Read()
            {
                sum++;
                return gate;
            }

            try
            {
                for (int i = 0; i < 3; i++)
                    lock (Read())
                    {
                        if (x == i)
                            goto Done;
                        sum += i;
                    }
            }
            catch (Exception)
            {
                sum -= 11;
            }

            Done:
                return sum;
        }
        """,
        """
        import { MonitorAcquire, MonitorExit } from "./bcl/MonitorModule.js";
        import { CreateObject } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          function Read() {
            sum = sum + 1 | 0;
            return gate;
          }
          let sum = 0;
          const gate = CreateObject();
          try {
            for (let i = 0; i < 3; i++) {
              const value = Read();
              MonitorAcquire(value);
              try {
                if (x === i) {
                  break;
                }
                sum = sum + i | 0;
              } finally {
                MonitorExit(value);
              }
            }
          } catch ($caught) {
            sum = sum - 11 | 0;
          }
          return sum;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task NullableGoto() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            object gate = x < 0 ? null : new object ();
            try
            {
                for (int i = 0; i < 3; i++)
                    lock (gate)
                    {
                        if (x == i)
                            goto Done;
                        sum += i;
                    }
            }
            catch (Exception)
            {
                sum -= 11;
            }

            Done:
                return sum;
        }
        """,
        """
        import { MonitorAcquire, MonitorExit } from "./bcl/MonitorModule.js";
        import { CreateObject } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          let total = 0;
          const value = x >= 0 ? CreateObject() : null;
          try {
            for (let i = 0; i < 3; i++) {
              MonitorAcquire(value);
              try {
                if (x === i) {
                  break;
                }
                total = total + i | 0;
              } finally {
                MonitorExit(value);
              }
            }
          } catch ($caught) {
            total = total - 11 | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LocalRethrow() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            object gate = new();
            try
            {
                for (int i = 0; i < 3; i++)
                    lock (gate)
                    {
                        try
                        {
                            sum += 12 / x;
                        }
                        catch
                        {
                            sum++;
                            throw;
                        }
                    }
            }
            catch (Exception)
            {
                sum -= 11;
            }

            return sum;
        }
        """,
        """
        import { MonitorAcquire, MonitorExit } from "./bcl/MonitorModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { CreateObject } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          let total = 0;
          const value = CreateObject();
          try {
            for (let i = 0; i < 3; i++) {
              MonitorAcquire(value);
              try {
                try {
                  total = total + DivideInt32(12, x) | 0;
                } catch ($caught) {
                  total = total + 1 | 0;
                  throw $caught;
                }
              } finally {
                MonitorExit(value);
              }
            }
          } catch ($caught) {
            total = total - 11 | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task PropertyRethrow() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            object gate = new();
            object Read()
            {
                sum++;
                return gate;
            }

            try
            {
                for (int i = 0; i < 3; i++)
                    lock (Read())
                    {
                        try
                        {
                            sum += 12 / x;
                        }
                        catch
                        {
                            sum++;
                            throw;
                        }
                    }
            }
            catch (Exception)
            {
                sum -= 11;
            }

            return sum;
        }
        """,
        """
        import { MonitorAcquire, MonitorExit } from "./bcl/MonitorModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { CreateObject } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          function Read() {
            sum = sum + 1 | 0;
            return gate;
          }
          let sum = 0;
          const gate = CreateObject();
          try {
            for (let i = 0; i < 3; i++) {
              const value = Read();
              MonitorAcquire(value);
              try {
                try {
                  sum = sum + DivideInt32(12, x) | 0;
                } catch ($caught) {
                  sum = sum + 1 | 0;
                  throw $caught;
                }
              } finally {
                MonitorExit(value);
              }
            }
          } catch ($caught) {
            sum = sum - 11 | 0;
          }
          return sum;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task NullableRethrow() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            object gate = x < 0 ? null : new object ();
            try
            {
                for (int i = 0; i < 3; i++)
                    lock (gate)
                    {
                        try
                        {
                            sum += 12 / x;
                        }
                        catch
                        {
                            sum++;
                            throw;
                        }
                    }
            }
            catch (Exception)
            {
                sum -= 11;
            }

            return sum;
        }
        """,
        """
        import { MonitorAcquire, MonitorExit } from "./bcl/MonitorModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { CreateObject } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          let total = 0;
          const value = x >= 0 ? CreateObject() : null;
          try {
            for (let i = 0; i < 3; i++) {
              MonitorAcquire(value);
              try {
                try {
                  total = total + DivideInt32(12, x) | 0;
                } catch ($caught) {
                  total = total + 1 | 0;
                  throw $caught;
                }
              } finally {
                MonitorExit(value);
              }
            }
          } catch ($caught) {
            total = total - 11 | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LocalNested() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            object gate = new();
            try
            {
                for (int i = 0; i < 3; i++)
                    lock (gate)
                    {
                        lock (gate)
                        {
                            sum += x + i;
                        }
                    }
            }
            catch (Exception)
            {
                sum -= 11;
            }

            return sum;
        }
        """,
        """
        import { MonitorAcquire, MonitorExit } from "./bcl/MonitorModule.js";
        import { CreateObject } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          let total = 0;
          const value = CreateObject();
          try {
            for (let i = 0; i < 3; i++) {
              MonitorAcquire(value);
              try {
                MonitorAcquire(value);
                try {
                  total = total + (x + i) | 0;
                } finally {
                  MonitorExit(value);
                }
              } finally {
                MonitorExit(value);
              }
            }
          } catch ($caught) {
            total = total - 11 | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task PropertyNested() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            object gate = new();
            object Read()
            {
                sum++;
                return gate;
            }

            try
            {
                for (int i = 0; i < 3; i++)
                    lock (Read())
                    {
                        lock (gate)
                        {
                            sum += x + i;
                        }
                    }
            }
            catch (Exception)
            {
                sum -= 11;
            }

            return sum;
        }
        """,
        """
        import { MonitorAcquire, MonitorExit } from "./bcl/MonitorModule.js";
        import { CreateObject } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          function Read() {
            sum = sum + 1 | 0;
            return gate;
          }
          let sum = 0;
          const gate = CreateObject();
          try {
            for (let i = 0; i < 3; i++) {
              const value = Read();
              MonitorAcquire(value);
              try {
                MonitorAcquire(gate);
                try {
                  sum = sum + (x + i) | 0;
                } finally {
                  MonitorExit(gate);
                }
              } finally {
                MonitorExit(value);
              }
            }
          } catch ($caught) {
            sum = sum - 11 | 0;
          }
          return sum;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task NullableNested() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            object gate = x < 0 ? null : new object ();
            try
            {
                for (int i = 0; i < 3; i++)
                    lock (gate)
                    {
                        lock (gate)
                        {
                            sum += x + i;
                        }
                    }
            }
            catch (Exception)
            {
                sum -= 11;
            }

            return sum;
        }
        """,
        """
        import { MonitorAcquire, MonitorExit } from "./bcl/MonitorModule.js";
        import { CreateObject } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          let total = 0;
          const value = x >= 0 ? CreateObject() : null;
          try {
            for (let i = 0; i < 3; i++) {
              MonitorAcquire(value);
              try {
                MonitorAcquire(value);
                try {
                  total = total + (x + i) | 0;
                } finally {
                  MonitorExit(value);
                }
              } finally {
                MonitorExit(value);
              }
            }
          } catch ($caught) {
            total = total - 11 | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LocalGuard() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            object gate = new();
            try
            {
                for (int i = 0; i < 3; i++)
                    lock (gate)
                    {
                        if (!(x < 0) && i == 1)
                            sum += x;
                    }
            }
            catch (Exception)
            {
                sum -= 11;
            }

            return sum;
        }
        """,
        """
        import { MonitorAcquire, MonitorExit } from "./bcl/MonitorModule.js";
        import { CreateObject } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          let total = 0;
          const value = CreateObject();
          try {
            for (let i = 0; i < 3; i++) {
              MonitorAcquire(value);
              try {
                if (x >= 0 && i === 1) {
                  total = total + x | 0;
                }
              } finally {
                MonitorExit(value);
              }
            }
          } catch ($caught) {
            total = total - 11 | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task PropertyGuard() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            object gate = new();
            object Read()
            {
                sum++;
                return gate;
            }

            try
            {
                for (int i = 0; i < 3; i++)
                    lock (Read())
                    {
                        if (!(x < 0) && i == 1)
                            sum += x;
                    }
            }
            catch (Exception)
            {
                sum -= 11;
            }

            return sum;
        }
        """,
        """
        import { MonitorAcquire, MonitorExit } from "./bcl/MonitorModule.js";
        import { CreateObject } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          function Read() {
            sum = sum + 1 | 0;
            return gate;
          }
          let sum = 0;
          const gate = CreateObject();
          try {
            for (let i = 0; i < 3; i++) {
              const value = Read();
              MonitorAcquire(value);
              try {
                if (x >= 0 && i === 1) {
                  sum = sum + x | 0;
                }
              } finally {
                MonitorExit(value);
              }
            }
          } catch ($caught) {
            sum = sum - 11 | 0;
          }
          return sum;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task NullableGuard() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            object gate = x < 0 ? null : new object ();
            try
            {
                for (int i = 0; i < 3; i++)
                    lock (gate)
                    {
                        if (!(x < 0) && i == 1)
                            sum += x;
                    }
            }
            catch (Exception)
            {
                sum -= 11;
            }

            return sum;
        }
        """,
        """
        import { MonitorAcquire, MonitorExit } from "./bcl/MonitorModule.js";
        import { CreateObject } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          let total = 0;
          const value = x >= 0 ? CreateObject() : null;
          try {
            for (let i = 0; i < 3; i++) {
              MonitorAcquire(value);
              try {
                if (x >= 0 && i === 1) {
                  total = total + x | 0;
                }
              } finally {
                MonitorExit(value);
              }
            }
          } catch ($caught) {
            total = total - 11 | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LocalFinally() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            object gate = new();
            try
            {
                for (int i = 0; i < 3; i++)
                    lock (gate)
                    {
                        try
                        {
                            if (x == i)
                                continue;
                        }
                        finally
                        {
                            sum += x;
                        }
                    }
            }
            catch (Exception)
            {
                sum -= 11;
            }

            return sum;
        }
        """,
        """
        import { MonitorAcquire, MonitorExit } from "./bcl/MonitorModule.js";
        import { CreateObject } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          let total = 0;
          const value = CreateObject();
          try {
            for (let i = 0; i < 3; i++) {
              MonitorAcquire(value);
              try {
                total = total + x | 0;
              } finally {
                MonitorExit(value);
              }
            }
          } catch ($caught) {
            total = total - 11 | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task PropertyFinally() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            object gate = new();
            object Read()
            {
                sum++;
                return gate;
            }

            try
            {
                for (int i = 0; i < 3; i++)
                    lock (Read())
                    {
                        try
                        {
                            if (x == i)
                                continue;
                        }
                        finally
                        {
                            sum += x;
                        }
                    }
            }
            catch (Exception)
            {
                sum -= 11;
            }

            return sum;
        }
        """,
        """
        import { MonitorAcquire, MonitorExit } from "./bcl/MonitorModule.js";
        import { CreateObject } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          function Read() {
            sum = sum + 1 | 0;
            return gate;
          }
          let sum = 0;
          const gate = CreateObject();
          try {
            for (let i = 0; i < 3; i++) {
              const value = Read();
              MonitorAcquire(value);
              try {
                sum = sum + x | 0;
              } finally {
                MonitorExit(value);
              }
            }
          } catch ($caught) {
            sum = sum - 11 | 0;
          }
          return sum;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task NullableFinally() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            object gate = x < 0 ? null : new object ();
            try
            {
                for (int i = 0; i < 3; i++)
                    lock (gate)
                    {
                        try
                        {
                            if (x == i)
                                continue;
                        }
                        finally
                        {
                            sum += x;
                        }
                    }
            }
            catch (Exception)
            {
                sum -= 11;
            }

            return sum;
        }
        """,
        """
        import { MonitorAcquire, MonitorExit } from "./bcl/MonitorModule.js";
        import { CreateObject } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          let total = 0;
          const value = x >= 0 ? CreateObject() : null;
          try {
            for (let i = 0; i < 3; i++) {
              MonitorAcquire(value);
              try {
                total = total + x | 0;
              } finally {
                MonitorExit(value);
              }
            }
          } catch ($caught) {
            total = total - 11 | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LocalSwitch() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            object gate = new();
            try
            {
                for (int i = 0; i < 3; i++)
                    lock (gate)
                    {
                        switch (x)
                        {
                            case 0:
                                sum += i;
                                goto default;
                            default:
                                sum++;
                                break;
                        }
                    }
            }
            catch (Exception)
            {
                sum -= 11;
            }

            return sum;
        }
        """,
        """
        import { MonitorAcquire, MonitorExit } from "./bcl/MonitorModule.js";
        import { CreateObject } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          let total = 0;
          const value = CreateObject();
          try {
            for (let i = 0; i < 3; i++) {
              MonitorAcquire(value);
              try {
                if (!x) {
                  total = total + i | 0;
                }
                total = total + 1 | 0;
              } finally {
                MonitorExit(value);
              }
            }
          } catch ($caught) {
            total = total - 11 | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task PropertySwitch() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            object gate = new();
            object Read()
            {
                sum++;
                return gate;
            }

            try
            {
                for (int i = 0; i < 3; i++)
                    lock (Read())
                    {
                        switch (x)
                        {
                            case 0:
                                sum += i;
                                goto default;
                            default:
                                sum++;
                                break;
                        }
                    }
            }
            catch (Exception)
            {
                sum -= 11;
            }

            return sum;
        }
        """,
        """
        import { MonitorAcquire, MonitorExit } from "./bcl/MonitorModule.js";
        import { CreateObject } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          function Read() {
            sum = sum + 1 | 0;
            return gate;
          }
          let sum = 0;
          const gate = CreateObject();
          try {
            for (let i = 0; i < 3; i++) {
              const value = Read();
              MonitorAcquire(value);
              try {
                if (!x) {
                  sum = sum + i | 0;
                }
                sum = sum + 1 | 0;
              } finally {
                MonitorExit(value);
              }
            }
          } catch ($caught) {
            sum = sum - 11 | 0;
          }
          return sum;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task NullableSwitch() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            object gate = x < 0 ? null : new object ();
            try
            {
                for (int i = 0; i < 3; i++)
                    lock (gate)
                    {
                        switch (x)
                        {
                            case 0:
                                sum += i;
                                goto default;
                            default:
                                sum++;
                                break;
                        }
                    }
            }
            catch (Exception)
            {
                sum -= 11;
            }

            return sum;
        }
        """,
        """
        import { MonitorAcquire, MonitorExit } from "./bcl/MonitorModule.js";
        import { CreateObject } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          let total = 0;
          const value = x >= 0 ? CreateObject() : null;
          try {
            for (let i = 0; i < 3; i++) {
              MonitorAcquire(value);
              try {
                if (!x) {
                  total = total + i | 0;
                }
                total = total + 1 | 0;
              } finally {
                MonitorExit(value);
              }
            }
          } catch ($caught) {
            total = total - 11 | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LocalOverflow() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            object gate = new();
            try
            {
                for (int i = 0; i < 3; i++)
                    lock (gate)
                    {
                        sum = checked(sum + x);
                    }
            }
            catch (Exception)
            {
                sum -= 11;
            }

            return sum;
        }
        """,
        """
        import { MonitorAcquire, MonitorExit } from "./bcl/MonitorModule.js";
        import { AddCheckedInt32 } from "./bcl/NumericModule.js";
        import { CreateObject } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          let total = 0;
          const value = CreateObject();
          try {
            for (let i = 0; i < 3; i++) {
              MonitorAcquire(value);
              try {
                total = AddCheckedInt32(total, x);
              } finally {
                MonitorExit(value);
              }
            }
          } catch ($caught) {
            total = total - 11 | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task PropertyOverflow() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            object gate = new();
            object Read()
            {
                sum++;
                return gate;
            }

            try
            {
                for (int i = 0; i < 3; i++)
                    lock (Read())
                    {
                        sum = checked(sum + x);
                    }
            }
            catch (Exception)
            {
                sum -= 11;
            }

            return sum;
        }
        """,
        """
        import { MonitorAcquire, MonitorExit } from "./bcl/MonitorModule.js";
        import { AddCheckedInt32 } from "./bcl/NumericModule.js";
        import { CreateObject } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          function Read() {
            sum = sum + 1 | 0;
            return gate;
          }
          let sum = 0;
          const gate = CreateObject();
          try {
            for (let i = 0; i < 3; i++) {
              const value = Read();
              MonitorAcquire(value);
              try {
                sum = AddCheckedInt32(sum, x);
              } finally {
                MonitorExit(value);
              }
            }
          } catch ($caught) {
            sum = sum - 11 | 0;
          }
          return sum;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task NullableOverflow() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            object gate = x < 0 ? null : new object ();
            try
            {
                for (int i = 0; i < 3; i++)
                    lock (gate)
                    {
                        sum = checked(sum + x);
                    }
            }
            catch (Exception)
            {
                sum -= 11;
            }

            return sum;
        }
        """,
        """
        import { MonitorAcquire, MonitorExit } from "./bcl/MonitorModule.js";
        import { AddCheckedInt32 } from "./bcl/NumericModule.js";
        import { CreateObject } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          let total = 0;
          const value = x >= 0 ? CreateObject() : null;
          try {
            for (let i = 0; i < 3; i++) {
              MonitorAcquire(value);
              try {
                total = AddCheckedInt32(total, x);
              } finally {
                MonitorExit(value);
              }
            }
          } catch ($caught) {
            total = total - 11 | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);
}
