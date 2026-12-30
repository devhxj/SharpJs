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
          x = x | 0;
          let total = 0;
          const value = CreateObject();
          try {
            for (let i = 0; i < 3; i++) {
              const value2 = value;
              MonitorAcquire(value2);
              try {
                if (x < 0) {
                  return x;
                }
                total = total + i | 0;
              } finally {
                MonitorExit(value2);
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { MonitorAcquire, MonitorExit } from "./bcl/MonitorModule.js";
        import { Clone, CreateObject, CreateReference } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          gate = null;
          sum = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.gate = $source.gate;
            $c.sum = $source.sum;
            return $c;
          }
        }

        export function Run(x) {
          x = x | 0;
          function Read(arg0) {
            const sum = arg0.get().sum;
            arg0.get().sum = sum + 1 | 0;
            return arg0.get().gate;
          }
          let value = new Probe$Closure0_0;
          value.sum = 0;
          value.gate = CreateObject();
          try {
            for (let i = 0; i < 3; i++) {
              const value4 = Read(CreateReference(() => value, $v => {
                value = Clone($v, value);
              }));
              MonitorAcquire(value4);
              try {
                if (x < 0) {
                  return x;
                }
                const value3 = value;
                value3.sum = value3.sum + i | 0;
              } finally {
                MonitorExit(value4);
              }
            }
          } catch ($caught) {
            const value2 = value;
            value2.sum = value2.sum - 11 | 0;
          }
          return value.sum;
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
          x = x | 0;
          let total = 0;
          const value = x >= 0 ? CreateObject() : null;
          try {
            for (let i = 0; i < 3; i++) {
              const value2 = value;
              MonitorAcquire(value2);
              try {
                if (x < 0) {
                  return x;
                }
                total = total + i | 0;
              } finally {
                MonitorExit(value2);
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
          x = x | 0;
          let total = 0;
          const value = CreateObject();
          try {
            for (let i = 0; i < 3; i++) {
              const value2 = value;
              MonitorAcquire(value2);
              try {
                if (x === i) {
                  break;
                }
                total = total + i | 0;
                continue;
              } finally {
                MonitorExit(value2);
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { MonitorAcquire, MonitorExit } from "./bcl/MonitorModule.js";
        import { Clone, CreateObject, CreateReference } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          gate = null;
          sum = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.gate = $source.gate;
            $c.sum = $source.sum;
            return $c;
          }
        }

        export function Run(x) {
          x = x | 0;
          function Read(arg0) {
            const sum = arg0.get().sum;
            arg0.get().sum = sum + 1 | 0;
            return arg0.get().gate;
          }
          let value = new Probe$Closure0_0;
          value.sum = 0;
          value.gate = CreateObject();
          try {
            for (let i = 0; i < 3; i++) {
              const value4 = Read(CreateReference(() => value, $v => {
                value = Clone($v, value);
              }));
              MonitorAcquire(value4);
              try {
                if (x === i) {
                  break;
                }
                const value3 = value;
                value3.sum = value3.sum + i | 0;
                continue;
              } finally {
                MonitorExit(value4);
              }
            }
          } catch ($caught) {
            const value2 = value;
            value2.sum = value2.sum - 11 | 0;
          }
          return value.sum;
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
          x = x | 0;
          let total = 0;
          const value = x >= 0 ? CreateObject() : null;
          try {
            for (let i = 0; i < 3; i++) {
              const value2 = value;
              MonitorAcquire(value2);
              try {
                if (x === i) {
                  break;
                }
                total = total + i | 0;
                continue;
              } finally {
                MonitorExit(value2);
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
          x = x | 0;
          let total = 0;
          const value = CreateObject();
          try {
            for (let i = 0; i < 3; i++) {
              const value2 = value;
              MonitorAcquire(value2);
              try {
                if (x !== i) {
                  total = total + i | 0;
                }
              } finally {
                MonitorExit(value2);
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { MonitorAcquire, MonitorExit } from "./bcl/MonitorModule.js";
        import { Clone, CreateObject, CreateReference } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          gate = null;
          sum = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.gate = $source.gate;
            $c.sum = $source.sum;
            return $c;
          }
        }

        export function Run(x) {
          x = x | 0;
          function Read(arg0) {
            const sum = arg0.get().sum;
            arg0.get().sum = sum + 1 | 0;
            return arg0.get().gate;
          }
          let value = new Probe$Closure0_0;
          value.sum = 0;
          value.gate = CreateObject();
          try {
            for (let i = 0; i < 3; i++) {
              const value4 = Read(CreateReference(() => value, $v => {
                value = Clone($v, value);
              }));
              MonitorAcquire(value4);
              try {
                if (x !== i) {
                  const value3 = value;
                  value3.sum = value3.sum + i | 0;
                }
              } finally {
                MonitorExit(value4);
              }
            }
          } catch ($caught) {
            const value2 = value;
            value2.sum = value2.sum - 11 | 0;
          }
          return value.sum;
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
          x = x | 0;
          let total = 0;
          const value = x >= 0 ? CreateObject() : null;
          try {
            for (let i = 0; i < 3; i++) {
              const value2 = value;
              MonitorAcquire(value2);
              try {
                if (x !== i) {
                  total = total + i | 0;
                }
              } finally {
                MonitorExit(value2);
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
          x = x | 0;
          let total = 0;
          const value = CreateObject();
          try {
            for (let i = 0; i < 3; i++) {
              const value2 = value;
              MonitorAcquire(value2);
              try {
                if (x === i) {
                  break;
                }
                total = total + i | 0;
                continue;
              } finally {
                MonitorExit(value2);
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { MonitorAcquire, MonitorExit } from "./bcl/MonitorModule.js";
        import { Clone, CreateObject, CreateReference } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          gate = null;
          sum = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.gate = $source.gate;
            $c.sum = $source.sum;
            return $c;
          }
        }

        export function Run(x) {
          x = x | 0;
          function Read(arg0) {
            const sum = arg0.get().sum;
            arg0.get().sum = sum + 1 | 0;
            return arg0.get().gate;
          }
          let value = new Probe$Closure0_0;
          value.sum = 0;
          value.gate = CreateObject();
          try {
            for (let i = 0; i < 3; i++) {
              const value4 = Read(CreateReference(() => value, $v => {
                value = Clone($v, value);
              }));
              MonitorAcquire(value4);
              try {
                if (x === i) {
                  break;
                }
                const value3 = value;
                value3.sum = value3.sum + i | 0;
                continue;
              } finally {
                MonitorExit(value4);
              }
            }
          } catch ($caught) {
            const value2 = value;
            value2.sum = value2.sum - 11 | 0;
          }
          return value.sum;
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
          x = x | 0;
          let total = 0;
          const value = x >= 0 ? CreateObject() : null;
          try {
            for (let i = 0; i < 3; i++) {
              const value2 = value;
              MonitorAcquire(value2);
              try {
                if (x === i) {
                  break;
                }
                total = total + i | 0;
                continue;
              } finally {
                MonitorExit(value2);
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
          x = x | 0;
          let total = 0;
          const value = CreateObject();
          try {
            for (let i = 0; i < 3; i++) {
              const value2 = value;
              MonitorAcquire(value2);
              try {
                try {
                  total = total + DivideInt32(12, x) | 0;
                } catch ($caught) {
                  total = total + 1 | 0;
                  throw $caught;
                }
              } finally {
                MonitorExit(value2);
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { MonitorAcquire, MonitorExit } from "./bcl/MonitorModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { Clone, CreateObject, CreateReference } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          gate = null;
          sum = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.gate = $source.gate;
            $c.sum = $source.sum;
            return $c;
          }
        }

        export function Run(x) {
          x = x | 0;
          function Read(arg0) {
            const sum = arg0.get().sum;
            arg0.get().sum = sum + 1 | 0;
            return arg0.get().gate;
          }
          let value = new Probe$Closure0_0;
          value.sum = 0;
          value.gate = CreateObject();
          try {
            for (let i = 0; i < 3; i++) {
              const value5 = Read(CreateReference(() => value, $v => {
                value = Clone($v, value);
              }));
              MonitorAcquire(value5);
              try {
                try {
                  const value4 = value;
                  value4.sum = value4.sum + DivideInt32(12, x) | 0;
                } catch ($caught) {
                  const value3 = value;
                  value3.sum = value3.sum + 1 | 0;
                  throw $caught;
                }
              } finally {
                MonitorExit(value5);
              }
            }
          } catch ($caught) {
            const value2 = value;
            value2.sum = value2.sum - 11 | 0;
          }
          return value.sum;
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
          x = x | 0;
          let total = 0;
          const value = x >= 0 ? CreateObject() : null;
          try {
            for (let i = 0; i < 3; i++) {
              const value2 = value;
              MonitorAcquire(value2);
              try {
                try {
                  total = total + DivideInt32(12, x) | 0;
                } catch ($caught) {
                  total = total + 1 | 0;
                  throw $caught;
                }
              } finally {
                MonitorExit(value2);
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
          x = x | 0;
          let total = 0;
          const value = CreateObject();
          try {
            for (let i = 0; i < 3; i++) {
              const value3 = value;
              MonitorAcquire(value3);
              try {
                const value2 = value;
                MonitorAcquire(value2);
                try {
                  total = total + (x + i | 0) | 0;
                } finally {
                  MonitorExit(value2);
                }
              } finally {
                MonitorExit(value3);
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { MonitorAcquire, MonitorExit } from "./bcl/MonitorModule.js";
        import { Clone, CreateObject, CreateReference } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          gate = null;
          sum = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.gate = $source.gate;
            $c.sum = $source.sum;
            return $c;
          }
        }

        export function Run(x) {
          x = x | 0;
          function Read(arg0) {
            const sum = arg0.get().sum;
            arg0.get().sum = sum + 1 | 0;
            return arg0.get().gate;
          }
          let value = new Probe$Closure0_0;
          value.sum = 0;
          value.gate = CreateObject();
          try {
            for (let i = 0; i < 3; i++) {
              const value4 = Read(CreateReference(() => value, $v => {
                value = Clone($v, value);
              }));
              MonitorAcquire(value4);
              try {
                const gate = value.gate;
                MonitorAcquire(gate);
                try {
                  const value3 = value;
                  value3.sum = value3.sum + (x + i | 0) | 0;
                } finally {
                  MonitorExit(gate);
                }
              } finally {
                MonitorExit(value4);
              }
            }
          } catch ($caught) {
            const value2 = value;
            value2.sum = value2.sum - 11 | 0;
          }
          return value.sum;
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
          x = x | 0;
          let total = 0;
          const value = x >= 0 ? CreateObject() : null;
          try {
            for (let i = 0; i < 3; i++) {
              const value3 = value;
              MonitorAcquire(value3);
              try {
                const value2 = value;
                MonitorAcquire(value2);
                try {
                  total = total + (x + i | 0) | 0;
                } finally {
                  MonitorExit(value2);
                }
              } finally {
                MonitorExit(value3);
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
          x = x | 0;
          let total = 0;
          const value = CreateObject();
          try {
            for (let i = 0; i < 3; i++) {
              const value2 = value;
              MonitorAcquire(value2);
              try {
                if (!(x < 0) && i === 1) {
                  total = total + x | 0;
                }
              } finally {
                MonitorExit(value2);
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { MonitorAcquire, MonitorExit } from "./bcl/MonitorModule.js";
        import { Clone, CreateObject, CreateReference } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          gate = null;
          sum = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.gate = $source.gate;
            $c.sum = $source.sum;
            return $c;
          }
        }

        export function Run(x) {
          x = x | 0;
          function Read(arg0) {
            const sum = arg0.get().sum;
            arg0.get().sum = sum + 1 | 0;
            return arg0.get().gate;
          }
          let value = new Probe$Closure0_0;
          value.sum = 0;
          value.gate = CreateObject();
          try {
            for (let i = 0; i < 3; i++) {
              const value4 = Read(CreateReference(() => value, $v => {
                value = Clone($v, value);
              }));
              MonitorAcquire(value4);
              try {
                if (!(x < 0) && i === 1) {
                  const value3 = value;
                  value3.sum = value3.sum + x | 0;
                }
              } finally {
                MonitorExit(value4);
              }
            }
          } catch ($caught) {
            const value2 = value;
            value2.sum = value2.sum - 11 | 0;
          }
          return value.sum;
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
          x = x | 0;
          let total = 0;
          const value = x >= 0 ? CreateObject() : null;
          try {
            for (let i = 0; i < 3; i++) {
              const value2 = value;
              MonitorAcquire(value2);
              try {
                if (!(x < 0) && i === 1) {
                  total = total + x | 0;
                }
              } finally {
                MonitorExit(value2);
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
          x = x | 0;
          let total = 0;
          const value = CreateObject();
          try {
            for (let i = 0; i < 3; i++) {
              const value2 = value;
              MonitorAcquire(value2);
              try {
                try {
                  if (x !== i) { }
                } finally {
                  total = total + x | 0;
                }
              } finally {
                MonitorExit(value2);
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { MonitorAcquire, MonitorExit } from "./bcl/MonitorModule.js";
        import { Clone, CreateObject, CreateReference } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          gate = null;
          sum = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.gate = $source.gate;
            $c.sum = $source.sum;
            return $c;
          }
        }

        export function Run(x) {
          x = x | 0;
          function Read(arg0) {
            const sum = arg0.get().sum;
            arg0.get().sum = sum + 1 | 0;
            return arg0.get().gate;
          }
          let value = new Probe$Closure0_0;
          value.sum = 0;
          value.gate = CreateObject();
          try {
            for (let i = 0; i < 3; i++) {
              const value4 = Read(CreateReference(() => value, $v => {
                value = Clone($v, value);
              }));
              MonitorAcquire(value4);
              try {
                try {
                  if (x !== i) { }
                } finally {
                  const value3 = value;
                  value3.sum = value3.sum + x | 0;
                }
              } finally {
                MonitorExit(value4);
              }
            }
          } catch ($caught) {
            const value2 = value;
            value2.sum = value2.sum - 11 | 0;
          }
          return value.sum;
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
          x = x | 0;
          let total = 0;
          const value = x >= 0 ? CreateObject() : null;
          try {
            for (let i = 0; i < 3; i++) {
              const value2 = value;
              MonitorAcquire(value2);
              try {
                try {
                  if (x !== i) { }
                } finally {
                  total = total + x | 0;
                }
              } finally {
                MonitorExit(value2);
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
          x = x | 0;
          let total = 0;
          const value = CreateObject();
          try {
            for (let i = 0; i < 3; i++) {
              const value2 = value;
              MonitorAcquire(value2);
              try {
                if (!x) {
                  total = total + i | 0;
                }
                total = total + 1 | 0;
              } finally {
                MonitorExit(value2);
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { MonitorAcquire, MonitorExit } from "./bcl/MonitorModule.js";
        import { Clone, CreateObject, CreateReference } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          gate = null;
          sum = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.gate = $source.gate;
            $c.sum = $source.sum;
            return $c;
          }
        }

        export function Run(x) {
          x = x | 0;
          function Read(arg0) {
            const sum = arg0.get().sum;
            arg0.get().sum = sum + 1 | 0;
            return arg0.get().gate;
          }
          let value = new Probe$Closure0_0;
          value.sum = 0;
          value.gate = CreateObject();
          try {
            for (let i = 0; i < 3; i++) {
              const value5 = Read(CreateReference(() => value, $v => {
                value = Clone($v, value);
              }));
              MonitorAcquire(value5);
              try {
                if (!x) {
                  const value4 = value;
                  value4.sum = value4.sum + i | 0;
                }
                const value3 = value;
                value3.sum = value3.sum + 1 | 0;
              } finally {
                MonitorExit(value5);
              }
            }
          } catch ($caught) {
            const value2 = value;
            value2.sum = value2.sum - 11 | 0;
          }
          return value.sum;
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
          x = x | 0;
          let total = 0;
          const value = x >= 0 ? CreateObject() : null;
          try {
            for (let i = 0; i < 3; i++) {
              const value2 = value;
              MonitorAcquire(value2);
              try {
                if (!x) {
                  total = total + i | 0;
                }
                total = total + 1 | 0;
              } finally {
                MonitorExit(value2);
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
          x = x | 0;
          let total = 0;
          const value = CreateObject();
          try {
            for (let i = 0; i < 3; i++) {
              const value2 = value;
              MonitorAcquire(value2);
              try {
                total = AddCheckedInt32(total, x);
              } finally {
                MonitorExit(value2);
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { MonitorAcquire, MonitorExit } from "./bcl/MonitorModule.js";
        import { AddCheckedInt32 } from "./bcl/NumericModule.js";
        import { Clone, CreateObject, CreateReference } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          gate = null;
          sum = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.gate = $source.gate;
            $c.sum = $source.sum;
            return $c;
          }
        }

        export function Run(x) {
          x = x | 0;
          function Read(arg0) {
            const sum = arg0.get().sum;
            arg0.get().sum = sum + 1 | 0;
            return arg0.get().gate;
          }
          let value = new Probe$Closure0_0;
          value.sum = 0;
          value.gate = CreateObject();
          try {
            for (let i = 0; i < 3; i++) {
              const value4 = Read(CreateReference(() => value, $v => {
                value = Clone($v, value);
              }));
              MonitorAcquire(value4);
              try {
                const value3 = value;
                value3.sum = AddCheckedInt32(value3.sum, x) | 0;
              } finally {
                MonitorExit(value4);
              }
            }
          } catch ($caught) {
            const value2 = value;
            value2.sum = value2.sum - 11 | 0;
          }
          return value.sum;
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
          x = x | 0;
          let total = 0;
          const value = x >= 0 ? CreateObject() : null;
          try {
            for (let i = 0; i < 3; i++) {
              const value2 = value;
              MonitorAcquire(value2);
              try {
                total = AddCheckedInt32(total, x);
              } finally {
                MonitorExit(value2);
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
