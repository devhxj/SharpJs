using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax;

public sealed class AsyncClosureTests : SyntaxTest
{
    [Fact]
    public Task LocalRead() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async Task<int> F(int y)
            {
                await Task.Yield();
                return x + y;
            }

            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        export async function Run(x) {
          x |= 0;
          const F = async y => {
            await 0;
            return x + y | 0;
          };
          return await F(0) * 10 + await F(2) + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LambdaRead() => Check(
        """
        public static async Task<int> Run(int x)
        {
            Func<int, Task<int>> F = async y =>
            {
                await Task.Yield();
                return x + y;
            };
            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        export async function Run(x) {
          x |= 0;
          const callback = async y => {
            await 0;
            return x + y | 0;
          };
          return await callback(0) * 10 + await callback(2) + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FinallyRead() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async Task<int> F(int y)
            {
                try
                {
                    return x + y;
                }
                finally
                {
                    await Task.Yield();
                    x++;
                }
            }

            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        import { GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, StartAsync, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          x = 0;
          $local$Run$F$0(y) {
            return StartAsync(function*() {
              let value;
              try {
                value = this.x + y | 0;
              } finally {
                yield Yield();
                const x = this.x;
                this.x = x + 1 | 0;
              }
              return value;
            }.call(this), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        export async function Run(x) {
          x |= 0;
          const value2 = new Probe$Closure0_0;
          value2.x = x;
          const awaiter2 = GetAwaiter(value2.$local$Run$F$0(0));
          if (!IsAwaiterCompleted(awaiter2)) {
            try {
              await awaiter2.$task;
            } catch { }
          }
          const value = GetAwaiterResult(awaiter2) * 10 | 0;
          const awaiter = GetAwaiter(value2.$local$Run$F$0(2));
          if (!IsAwaiterCompleted(awaiter)) {
            try {
              await awaiter.$task;
            } catch { }
          }
          return value + GetAwaiterResult(awaiter) + value2.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CatchRead() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async Task<int> F(int y)
            {
                try
                {
                    return 6 / y;
                }
                catch (DivideByZeroException)
                {
                    await Task.Yield();
                    return x + y;
                }
            }

            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";
        import { GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, StartAsync, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          x = 0;
          $local$Run$F$0(y) {
            return StartAsync(function*() {
              try {
                return DivideInt32(6, y);
              } catch ($caught) {
                if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                  yield Yield();
                  return this.x + y | 0;
                } else
                  throw $caught;
              }
            }.call(this), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        export async function Run(x) {
          x |= 0;
          const value2 = new Probe$Closure0_0;
          value2.x = x;
          const awaiter2 = GetAwaiter(value2.$local$Run$F$0(0));
          if (!IsAwaiterCompleted(awaiter2)) {
            try {
              await awaiter2.$task;
            } catch { }
          }
          const value = GetAwaiterResult(awaiter2) * 10 | 0;
          const awaiter = GetAwaiter(value2.$local$Run$F$0(2));
          if (!IsAwaiterCompleted(awaiter)) {
            try {
              await awaiter.$task;
            } catch { }
          }
          return value + GetAwaiterResult(awaiter) + value2.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ValueTaskRead() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async ValueTask<int> F(int y)
            {
                await Task.Yield();
                return x + y;
            }

            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        export async function Run(x) {
          x |= 0;
          const F = async y => {
            await 0;
            return x + y | 0;
          };
          return await F(0) * 10 + await F(2) + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ConditionalRead() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async Task<int> F(int y) => y == 0 ? await Task.FromResult(x + y) : x;
            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        export async function Run(x) {
          x |= 0;
          const F = y => y ? x : x + y | 0;
          return F(0) * 10 + F(2) + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NestedRead() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async Task<int> F(int y)
            {
                int G() => x + y;
                await Task.Yield();
                return G();
            }

            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, StartAsync, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          x = 0;
          $local$Run$F$0(y) {
            return StartAsync(function*() {
              let value = new Probe$Closure0_1;
              value.y = y | 0;
              yield Yield();
              return this.$local$Run$G$1(CreateReference(() => value, $v => {
                value = Clone($v, value);
              }));
            }.call(this), "System.Threading.Tasks.Task<System.Int32>");
          }
          $local$Run$G$1(arg1) {
            return EnsureNotNull(this).x + arg1.get().y | 0;
          }
        }

        class Probe$Closure0_1 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_1", "System.ValueType", "System.Object"], Probe$Closure0_1.prototype, Probe$Closure0_1.$copy);
          }
          y = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_1;
            $c.y = $source.y;
            return $c;
          }
        }

        export async function Run(x) {
          x |= 0;
          const value2 = new Probe$Closure0_0;
          value2.x = x;
          const awaiter2 = GetAwaiter(value2.$local$Run$F$0(0));
          if (!IsAwaiterCompleted(awaiter2)) {
            try {
              await awaiter2.$task;
            } catch { }
          }
          const value = GetAwaiterResult(awaiter2) * 10 | 0;
          const awaiter = GetAwaiter(value2.$local$Run$F$0(2));
          if (!IsAwaiterCompleted(awaiter)) {
            try {
              await awaiter.$task;
            } catch { }
          }
          return value + GetAwaiterResult(awaiter) + value2.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ConfiguredRead() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async Task<int> F(int y) => await Task.FromResult(x + y).ConfigureAwait(false);
            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        export async function Run(x) {
          x |= 0;
          const F = y => x + y | 0;
          return F(0) * 10 + F(2) + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LocalPostInc() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async Task<int> F(int y)
            {
                await Task.Yield();
                return x++ + y;
            }

            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        export async function Run(x) {
          x |= 0;
          const F = async y => {
            await 0;
            const value = x;
            x = value + 1 | 0;
            return value + y | 0;
          };
          return await F(0) * 10 + await F(2) + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LambdaPostInc() => Check(
        """
        public static async Task<int> Run(int x)
        {
            Func<int, Task<int>> F = async y =>
            {
                await Task.Yield();
                return x++ + y;
            };
            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        export async function Run(x) {
          x |= 0;
          const callback = async y => {
            await 0;
            const value = x;
            x = value + 1 | 0;
            return value + y | 0;
          };
          return await callback(0) * 10 + await callback(2) + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FinallyPostInc() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async Task<int> F(int y)
            {
                try
                {
                    return x++ + y;
                }
                finally
                {
                    await Task.Yield();
                    x++;
                }
            }

            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        import { GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, StartAsync, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          x = 0;
          $local$Run$F$0(y) {
            return StartAsync(function*() {
              let value;
              try {
                const x2 = this.x;
                this.x = x2 + 1 | 0;
                value = x2 + y | 0;
              } finally {
                yield Yield();
                const x = this.x;
                this.x = x + 1 | 0;
              }
              return value;
            }.call(this), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        export async function Run(x) {
          x |= 0;
          const value2 = new Probe$Closure0_0;
          value2.x = x;
          const awaiter2 = GetAwaiter(value2.$local$Run$F$0(0));
          if (!IsAwaiterCompleted(awaiter2)) {
            try {
              await awaiter2.$task;
            } catch { }
          }
          const value = GetAwaiterResult(awaiter2) * 10 | 0;
          const awaiter = GetAwaiter(value2.$local$Run$F$0(2));
          if (!IsAwaiterCompleted(awaiter)) {
            try {
              await awaiter.$task;
            } catch { }
          }
          return value + GetAwaiterResult(awaiter) + value2.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CatchPostInc() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async Task<int> F(int y)
            {
                try
                {
                    return 6 / y;
                }
                catch (DivideByZeroException)
                {
                    await Task.Yield();
                    return x++ + y;
                }
            }

            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";
        import { GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, StartAsync, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          x = 0;
          $local$Run$F$0(y) {
            return StartAsync(function*() {
              try {
                return DivideInt32(6, y);
              } catch ($caught) {
                if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                  yield Yield();
                  const x = this.x;
                  this.x = x + 1 | 0;
                  return x + y | 0;
                } else
                  throw $caught;
              }
            }.call(this), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        export async function Run(x) {
          x |= 0;
          const value2 = new Probe$Closure0_0;
          value2.x = x;
          const awaiter2 = GetAwaiter(value2.$local$Run$F$0(0));
          if (!IsAwaiterCompleted(awaiter2)) {
            try {
              await awaiter2.$task;
            } catch { }
          }
          const value = GetAwaiterResult(awaiter2) * 10 | 0;
          const awaiter = GetAwaiter(value2.$local$Run$F$0(2));
          if (!IsAwaiterCompleted(awaiter)) {
            try {
              await awaiter.$task;
            } catch { }
          }
          return value + GetAwaiterResult(awaiter) + value2.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ValueTaskPostInc() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async ValueTask<int> F(int y)
            {
                await Task.Yield();
                return x++ + y;
            }

            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        export async function Run(x) {
          x |= 0;
          const F = async y => {
            await 0;
            const value = x;
            x = value + 1 | 0;
            return value + y | 0;
          };
          return await F(0) * 10 + await F(2) + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ConditionalPostInc() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async Task<int> F(int y) => y == 0 ? await Task.FromResult(x++ + y) : x;
            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        import { GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, StartAsync } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          x = 0;
          $local$Run$F$0(y) {
            return StartAsync(function*() {
              let result;
              if (y) {
                result = this.x;
              } else {
                const x = this.x;
                this.x = x + 1 | 0;
                result = x + y | 0;
              }
              return result;
            }.call(this), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        export async function Run(x) {
          x |= 0;
          const value2 = new Probe$Closure0_0;
          value2.x = x;
          const awaiter2 = GetAwaiter(value2.$local$Run$F$0(0));
          if (!IsAwaiterCompleted(awaiter2)) {
            try {
              await awaiter2.$task;
            } catch { }
          }
          const value = GetAwaiterResult(awaiter2) * 10 | 0;
          const awaiter = GetAwaiter(value2.$local$Run$F$0(2));
          if (!IsAwaiterCompleted(awaiter)) {
            try {
              await awaiter.$task;
            } catch { }
          }
          return value + GetAwaiterResult(awaiter) + value2.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NestedPostInc() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async Task<int> F(int y)
            {
                int G() => x++ + y;
                await Task.Yield();
                return G();
            }

            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, StartAsync, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          x = 0;
          $local$Run$F$0(y) {
            return StartAsync(function*() {
              let value = new Probe$Closure0_1;
              value.y = y | 0;
              yield Yield();
              return this.$local$Run$G$1(CreateReference(() => value, $v => {
                value = Clone($v, value);
              }));
            }.call(this), "System.Threading.Tasks.Task<System.Int32>");
          }
          $local$Run$G$1(arg1) {
            const x = EnsureNotNull(this).x;
            this.x = x + 1 | 0;
            return x + arg1.get().y | 0;
          }
        }

        class Probe$Closure0_1 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_1", "System.ValueType", "System.Object"], Probe$Closure0_1.prototype, Probe$Closure0_1.$copy);
          }
          y = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_1;
            $c.y = $source.y;
            return $c;
          }
        }

        export async function Run(x) {
          x |= 0;
          const value2 = new Probe$Closure0_0;
          value2.x = x;
          const awaiter2 = GetAwaiter(value2.$local$Run$F$0(0));
          if (!IsAwaiterCompleted(awaiter2)) {
            try {
              await awaiter2.$task;
            } catch { }
          }
          const value = GetAwaiterResult(awaiter2) * 10 | 0;
          const awaiter = GetAwaiter(value2.$local$Run$F$0(2));
          if (!IsAwaiterCompleted(awaiter)) {
            try {
              await awaiter.$task;
            } catch { }
          }
          return value + GetAwaiterResult(awaiter) + value2.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ConfiguredPostInc() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async Task<int> F(int y) => await Task.FromResult(x++ + y).ConfigureAwait(false);
            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        export async function Run(x) {
          x |= 0;
          const F = y => {
            const value = x;
            x = value + 1 | 0;
            return value + y | 0;
          };
          return F(0) * 10 + F(2) + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LocalMultiply() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async Task<int> F(int y)
            {
                await Task.Yield();
                return x *= y;
            }

            int first = await F(x & 3);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        export async function Run(x) {
          x |= 0;
          const F = async y => {
            await 0;
            return x = Math.imul(x, y);
          };
          return await F(x & 3) * 10 + await F(2) + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LambdaMultiply() => Check(
        """
        public static async Task<int> Run(int x)
        {
            Func<int, Task<int>> F = async y =>
            {
                await Task.Yield();
                return x *= y;
            };
            int first = await F(x & 3);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        export async function Run(x) {
          x |= 0;
          const callback = async y => {
            await 0;
            return x = Math.imul(x, y);
          };
          return await callback(x & 3) * 10 + await callback(2) + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FinallyMultiply() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async Task<int> F(int y)
            {
                try
                {
                    return x *= y;
                }
                finally
                {
                    await Task.Yield();
                    x++;
                }
            }

            int first = await F(x & 3);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        import { GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, StartAsync, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          x = 0;
          $local$Run$F$0(y) {
            return StartAsync(function*() {
              let value;
              try {
                const value2 = Math.imul(this.x, y);
                this.x = value2;
                value = value2;
              } finally {
                yield Yield();
                const x = this.x;
                this.x = x + 1 | 0;
              }
              return value;
            }.call(this), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        export async function Run(x) {
          x |= 0;
          const value2 = new Probe$Closure0_0;
          value2.x = x;
          const value3 = value2.x & 3;
          const awaiter2 = GetAwaiter(value2.$local$Run$F$0(value3));
          if (!IsAwaiterCompleted(awaiter2)) {
            try {
              await awaiter2.$task;
            } catch { }
          }
          const value = GetAwaiterResult(awaiter2) * 10 | 0;
          const awaiter = GetAwaiter(value2.$local$Run$F$0(2));
          if (!IsAwaiterCompleted(awaiter)) {
            try {
              await awaiter.$task;
            } catch { }
          }
          return value + GetAwaiterResult(awaiter) + value2.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CatchMultiply() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async Task<int> F(int y)
            {
                try
                {
                    return 6 / y;
                }
                catch (DivideByZeroException)
                {
                    await Task.Yield();
                    return x *= y;
                }
            }

            int first = await F(x & 3);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";
        import { GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, StartAsync, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          x = 0;
          $local$Run$F$0(y) {
            return StartAsync(function*() {
              try {
                return DivideInt32(6, y);
              } catch ($caught) {
                if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                  yield Yield();
                  return this.x = Math.imul(this.x, y);
                } else
                  throw $caught;
              }
            }.call(this), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        export async function Run(x) {
          x |= 0;
          const value2 = new Probe$Closure0_0;
          value2.x = x;
          const value3 = value2.x & 3;
          const awaiter2 = GetAwaiter(value2.$local$Run$F$0(value3));
          if (!IsAwaiterCompleted(awaiter2)) {
            try {
              await awaiter2.$task;
            } catch { }
          }
          const value = GetAwaiterResult(awaiter2) * 10 | 0;
          const awaiter = GetAwaiter(value2.$local$Run$F$0(2));
          if (!IsAwaiterCompleted(awaiter)) {
            try {
              await awaiter.$task;
            } catch { }
          }
          return value + GetAwaiterResult(awaiter) + value2.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ValueTaskMultiply() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async ValueTask<int> F(int y)
            {
                await Task.Yield();
                return x *= y;
            }

            int first = await F(x & 3);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        export async function Run(x) {
          x |= 0;
          const F = async y => {
            await 0;
            return x = Math.imul(x, y);
          };
          return await F(x & 3) * 10 + await F(2) + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ConditionalMultiply() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async Task<int> F(int y) => y == 0 ? await Task.FromResult(x *= y) : x;
            int first = await F(x & 3);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        import { GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, StartAsync } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          x = 0;
          $local$Run$F$0(y) {
            return StartAsync(function*() {
              let result;
              if (y) {
                result = this.x;
              } else {
                const value = Math.imul(this.x, y);
                this.x = value;
                result = value;
              }
              return result;
            }.call(this), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        export async function Run(x) {
          x |= 0;
          const value2 = new Probe$Closure0_0;
          value2.x = x;
          const value3 = value2.x & 3;
          const awaiter2 = GetAwaiter(value2.$local$Run$F$0(value3));
          if (!IsAwaiterCompleted(awaiter2)) {
            try {
              await awaiter2.$task;
            } catch { }
          }
          const value = GetAwaiterResult(awaiter2) * 10 | 0;
          const awaiter = GetAwaiter(value2.$local$Run$F$0(2));
          if (!IsAwaiterCompleted(awaiter)) {
            try {
              await awaiter.$task;
            } catch { }
          }
          return value + GetAwaiterResult(awaiter) + value2.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NestedMultiply() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async Task<int> F(int y)
            {
                int G() => x *= y;
                await Task.Yield();
                return G();
            }

            int first = await F(x & 3);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, StartAsync, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          x = 0;
          $local$Run$F$0(y) {
            return StartAsync(function*() {
              let value = new Probe$Closure0_1;
              value.y = y | 0;
              yield Yield();
              return this.$local$Run$G$1(CreateReference(() => value, $v => {
                value = Clone($v, value);
              }));
            }.call(this), "System.Threading.Tasks.Task<System.Int32>");
          }
          $local$Run$G$1(arg1) {
            return this.x = Math.imul(EnsureNotNull(this).x, arg1.get().y);
          }
        }

        class Probe$Closure0_1 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_1", "System.ValueType", "System.Object"], Probe$Closure0_1.prototype, Probe$Closure0_1.$copy);
          }
          y = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_1;
            $c.y = $source.y;
            return $c;
          }
        }

        export async function Run(x) {
          x |= 0;
          const value2 = new Probe$Closure0_0;
          value2.x = x;
          const value3 = value2.x & 3;
          const awaiter2 = GetAwaiter(value2.$local$Run$F$0(value3));
          if (!IsAwaiterCompleted(awaiter2)) {
            try {
              await awaiter2.$task;
            } catch { }
          }
          const value = GetAwaiterResult(awaiter2) * 10 | 0;
          const awaiter = GetAwaiter(value2.$local$Run$F$0(2));
          if (!IsAwaiterCompleted(awaiter)) {
            try {
              await awaiter.$task;
            } catch { }
          }
          return value + GetAwaiterResult(awaiter) + value2.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ConfiguredMultiply() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async Task<int> F(int y) => await Task.FromResult(x *= y).ConfigureAwait(false);
            int first = await F(x & 3);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        export async function Run(x) {
          x |= 0;
          const F = y => x = Math.imul(x, y);
          return F(x & 3) * 10 + F(2) + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LocalCaptureWrite() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async Task<int> F(int y)
            {
                await Task.Yield();
                return x += y + 1;
            }

            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        export async function Run(x) {
          x |= 0;
          const F = async y => {
            await 0;
            return x = x + (y + 1) | 0;
          };
          return await F(0) * 10 + await F(2) + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LambdaCaptureWrite() => Check(
        """
        public static async Task<int> Run(int x)
        {
            Func<int, Task<int>> F = async y =>
            {
                await Task.Yield();
                return x += y + 1;
            };
            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        export async function Run(x) {
          x |= 0;
          const callback = async y => {
            await 0;
            return x = x + (y + 1) | 0;
          };
          return await callback(0) * 10 + await callback(2) + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FinallyCaptureWrite() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async Task<int> F(int y)
            {
                try
                {
                    return x += y + 1;
                }
                finally
                {
                    await Task.Yield();
                    x++;
                }
            }

            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        import { GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, StartAsync, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          x = 0;
          $local$Run$F$0(y) {
            return StartAsync(function*() {
              let value;
              try {
                const value2 = this.x + (y + 1) | 0;
                this.x = value2;
                value = value2;
              } finally {
                yield Yield();
                const x = this.x;
                this.x = x + 1 | 0;
              }
              return value;
            }.call(this), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        export async function Run(x) {
          x |= 0;
          const value2 = new Probe$Closure0_0;
          value2.x = x;
          const awaiter2 = GetAwaiter(value2.$local$Run$F$0(0));
          if (!IsAwaiterCompleted(awaiter2)) {
            try {
              await awaiter2.$task;
            } catch { }
          }
          const value = GetAwaiterResult(awaiter2) * 10 | 0;
          const awaiter = GetAwaiter(value2.$local$Run$F$0(2));
          if (!IsAwaiterCompleted(awaiter)) {
            try {
              await awaiter.$task;
            } catch { }
          }
          return value + GetAwaiterResult(awaiter) + value2.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CatchCaptureWrite() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async Task<int> F(int y)
            {
                try
                {
                    return 6 / y;
                }
                catch (DivideByZeroException)
                {
                    await Task.Yield();
                    return x += y + 1;
                }
            }

            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";
        import { GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, StartAsync, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          x = 0;
          $local$Run$F$0(y) {
            return StartAsync(function*() {
              try {
                return DivideInt32(6, y);
              } catch ($caught) {
                if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                  yield Yield();
                  return this.x = this.x + (y + 1) | 0;
                } else
                  throw $caught;
              }
            }.call(this), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        export async function Run(x) {
          x |= 0;
          const value2 = new Probe$Closure0_0;
          value2.x = x;
          const awaiter2 = GetAwaiter(value2.$local$Run$F$0(0));
          if (!IsAwaiterCompleted(awaiter2)) {
            try {
              await awaiter2.$task;
            } catch { }
          }
          const value = GetAwaiterResult(awaiter2) * 10 | 0;
          const awaiter = GetAwaiter(value2.$local$Run$F$0(2));
          if (!IsAwaiterCompleted(awaiter)) {
            try {
              await awaiter.$task;
            } catch { }
          }
          return value + GetAwaiterResult(awaiter) + value2.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ValueTaskCaptureWrite() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async ValueTask<int> F(int y)
            {
                await Task.Yield();
                return x += y + 1;
            }

            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        export async function Run(x) {
          x |= 0;
          const F = async y => {
            await 0;
            return x = x + (y + 1) | 0;
          };
          return await F(0) * 10 + await F(2) + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ConditionalCaptureWrite() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async Task<int> F(int y) => y == 0 ? await Task.FromResult(x += y + 1) : x;
            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        import { GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, StartAsync } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          x = 0;
          $local$Run$F$0(y) {
            return StartAsync(function*() {
              let result;
              if (y) {
                result = this.x;
              } else {
                const value = this.x + (y + 1) | 0;
                this.x = value;
                result = value;
              }
              return result;
            }.call(this), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        export async function Run(x) {
          x |= 0;
          const value2 = new Probe$Closure0_0;
          value2.x = x;
          const awaiter2 = GetAwaiter(value2.$local$Run$F$0(0));
          if (!IsAwaiterCompleted(awaiter2)) {
            try {
              await awaiter2.$task;
            } catch { }
          }
          const value = GetAwaiterResult(awaiter2) * 10 | 0;
          const awaiter = GetAwaiter(value2.$local$Run$F$0(2));
          if (!IsAwaiterCompleted(awaiter)) {
            try {
              await awaiter.$task;
            } catch { }
          }
          return value + GetAwaiterResult(awaiter) + value2.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NestedCaptureWrite() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async Task<int> F(int y)
            {
                int G() => x += y + 1;
                await Task.Yield();
                return G();
            }

            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, StartAsync, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          x = 0;
          $local$Run$F$0(y) {
            return StartAsync(function*() {
              let value = new Probe$Closure0_1;
              value.y = y | 0;
              yield Yield();
              return this.$local$Run$G$1(CreateReference(() => value, $v => {
                value = Clone($v, value);
              }));
            }.call(this), "System.Threading.Tasks.Task<System.Int32>");
          }
          $local$Run$G$1(arg1) {
            return this.x = EnsureNotNull(this).x + (arg1.get().y + 1) | 0;
          }
        }

        class Probe$Closure0_1 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_1", "System.ValueType", "System.Object"], Probe$Closure0_1.prototype, Probe$Closure0_1.$copy);
          }
          y = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_1;
            $c.y = $source.y;
            return $c;
          }
        }

        export async function Run(x) {
          x |= 0;
          const value2 = new Probe$Closure0_0;
          value2.x = x;
          const awaiter2 = GetAwaiter(value2.$local$Run$F$0(0));
          if (!IsAwaiterCompleted(awaiter2)) {
            try {
              await awaiter2.$task;
            } catch { }
          }
          const value = GetAwaiterResult(awaiter2) * 10 | 0;
          const awaiter = GetAwaiter(value2.$local$Run$F$0(2));
          if (!IsAwaiterCompleted(awaiter)) {
            try {
              await awaiter.$task;
            } catch { }
          }
          return value + GetAwaiterResult(awaiter) + value2.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ConfiguredCaptureWrite() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async Task<int> F(int y) => await Task.FromResult(x += y + 1).ConfigureAwait(false);
            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        export async function Run(x) {
          x |= 0;
          const F = y => x = x + (y + 1) | 0;
          return F(0) * 10 + F(2) + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LocalShortCircuit() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async Task<int> F(int y)
            {
                await Task.Yield();
                return x > 0 && ++x > 1 ? y : x;
            }

            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        import { GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, StartAsync, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          x = 0;
          $local$Run$F$0(y) {
            return StartAsync(function*() {
              let merged;
              $join0: {
                yield Yield();
                if ((this.x | 0) > 0) {
                  const value = this.x + 1 | 0;
                  this.x = value;
                  if (value > 1) {
                    merged = y;
                    break $join0;
                  }
                }
                merged = this.x;
              }
              return merged;
            }.call(this), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        export async function Run(x) {
          x |= 0;
          const value2 = new Probe$Closure0_0;
          value2.x = x;
          const awaiter2 = GetAwaiter(value2.$local$Run$F$0(0));
          if (!IsAwaiterCompleted(awaiter2)) {
            try {
              await awaiter2.$task;
            } catch { }
          }
          const value = GetAwaiterResult(awaiter2) * 10 | 0;
          const awaiter = GetAwaiter(value2.$local$Run$F$0(2));
          if (!IsAwaiterCompleted(awaiter)) {
            try {
              await awaiter.$task;
            } catch { }
          }
          return value + GetAwaiterResult(awaiter) + value2.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LambdaShortCircuit() => Check(
        """
        public static async Task<int> Run(int x)
        {
            Func<int, Task<int>> F = async y =>
            {
                await Task.Yield();
                return x > 0 && ++x > 1 ? y : x;
            };
            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        import { GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, StartAsync, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          x = 0;
          $lambda$Run$0(y) {
            return StartAsync(function*() {
              let merged;
              $join0: {
                yield Yield();
                if ((this.x | 0) > 0) {
                  const value = this.x + 1 | 0;
                  this.x = value;
                  if (value > 1) {
                    merged = y;
                    break $join0;
                  }
                }
                merged = this.x;
              }
              return merged;
            }.call(this), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        export async function Run(x) {
          x |= 0;
          const value2 = new Probe$Closure0_0;
          value2.x = x;
          const awaiter2 = GetAwaiter(value2.$lambda$Run$0(0));
          if (!IsAwaiterCompleted(awaiter2)) {
            try {
              await awaiter2.$task;
            } catch { }
          }
          const value = GetAwaiterResult(awaiter2) * 10 | 0;
          const awaiter = GetAwaiter(value2.$lambda$Run$0(2));
          if (!IsAwaiterCompleted(awaiter)) {
            try {
              await awaiter.$task;
            } catch { }
          }
          return value + GetAwaiterResult(awaiter) + value2.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FinallyShortCircuit() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async Task<int> F(int y)
            {
                try
                {
                    return x > 0 && ++x > 1 ? y : x;
                }
                finally
                {
                    await Task.Yield();
                    x++;
                }
            }

            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        import { GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, StartAsync, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          x = 0;
          $local$Run$F$0(y) {
            return StartAsync(function*() {
              let value;
              let merged;
              try {
                $join0: {
                  if ((this.x | 0) > 0) {
                    const value2 = this.x + 1 | 0;
                    this.x = value2;
                    if (value2 > 1) {
                      merged = y;
                      break $join0;
                    }
                  }
                  merged = this.x;
                }
                value = merged;
              } finally {
                yield Yield();
                const x = this.x;
                this.x = x + 1 | 0;
              }
              return value;
            }.call(this), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        export async function Run(x) {
          x |= 0;
          const value2 = new Probe$Closure0_0;
          value2.x = x;
          const awaiter2 = GetAwaiter(value2.$local$Run$F$0(0));
          if (!IsAwaiterCompleted(awaiter2)) {
            try {
              await awaiter2.$task;
            } catch { }
          }
          const value = GetAwaiterResult(awaiter2) * 10 | 0;
          const awaiter = GetAwaiter(value2.$local$Run$F$0(2));
          if (!IsAwaiterCompleted(awaiter)) {
            try {
              await awaiter.$task;
            } catch { }
          }
          return value + GetAwaiterResult(awaiter) + value2.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CatchShortCircuit() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async Task<int> F(int y)
            {
                try
                {
                    return 6 / y;
                }
                catch (DivideByZeroException)
                {
                    await Task.Yield();
                    return x > 0 && ++x > 1 ? y : x;
                }
            }

            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";
        import { GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, StartAsync, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          x = 0;
          $local$Run$F$0(y) {
            return StartAsync(function*() {
              let merged;
              try {
                return DivideInt32(6, y);
              } catch ($caught) {
                if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                  $join0: {
                    yield Yield();
                    if ((this.x | 0) > 0) {
                      const value = this.x + 1 | 0;
                      this.x = value;
                      if (value > 1) {
                        merged = y;
                        break $join0;
                      }
                    }
                    merged = this.x;
                  }
                  return merged;
                } else
                  throw $caught;
              }
            }.call(this), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        export async function Run(x) {
          x |= 0;
          const value2 = new Probe$Closure0_0;
          value2.x = x;
          const awaiter2 = GetAwaiter(value2.$local$Run$F$0(0));
          if (!IsAwaiterCompleted(awaiter2)) {
            try {
              await awaiter2.$task;
            } catch { }
          }
          const value = GetAwaiterResult(awaiter2) * 10 | 0;
          const awaiter = GetAwaiter(value2.$local$Run$F$0(2));
          if (!IsAwaiterCompleted(awaiter)) {
            try {
              await awaiter.$task;
            } catch { }
          }
          return value + GetAwaiterResult(awaiter) + value2.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ValueTaskShortCircuit() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async ValueTask<int> F(int y)
            {
                await Task.Yield();
                return x > 0 && ++x > 1 ? y : x;
            }

            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        import { GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, StartAsync, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          x = 0;
          $local$Run$F$0(y) {
            return StartAsync(function*() {
              let merged;
              $join0: {
                yield Yield();
                if ((this.x | 0) > 0) {
                  const value = this.x + 1 | 0;
                  this.x = value;
                  if (value > 1) {
                    merged = y;
                    break $join0;
                  }
                }
                merged = this.x;
              }
              return merged;
            }.call(this));
          }
        }

        export async function Run(x) {
          x |= 0;
          const value2 = new Probe$Closure0_0;
          value2.x = x;
          const awaiter2 = GetAwaiter(value2.$local$Run$F$0(0));
          if (!IsAwaiterCompleted(awaiter2)) {
            try {
              await awaiter2.$task;
            } catch { }
          }
          const value = GetAwaiterResult(awaiter2) * 10 | 0;
          const awaiter = GetAwaiter(value2.$local$Run$F$0(2));
          if (!IsAwaiterCompleted(awaiter)) {
            try {
              await awaiter.$task;
            } catch { }
          }
          return value + GetAwaiterResult(awaiter) + value2.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ConditionalShortCircuit() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async Task<int> F(int y) => y == 0 ? await Task.FromResult(x > 0 && ++x > 1 ? y : x) : x;
            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        import { GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, StartAsync } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          x = 0;
          $local$Run$F$0(y) {
            return StartAsync(function*() {
              let result;
              let merged;
              $join1: {
                $join0: {
                  if (!y) {
                    if ((this.x | 0) > 0) {
                      const value = this.x + 1 | 0;
                      this.x = value;
                      if (value > 1) {
                        merged = y;
                        break $join0;
                      }
                    }
                    merged = this.x;
                    break $join0;
                  }
                  result = this.x;
                  break $join1;
                }
                result = merged;
              }
              return result;
            }.call(this), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        export async function Run(x) {
          x |= 0;
          const value2 = new Probe$Closure0_0;
          value2.x = x;
          const awaiter2 = GetAwaiter(value2.$local$Run$F$0(0));
          if (!IsAwaiterCompleted(awaiter2)) {
            try {
              await awaiter2.$task;
            } catch { }
          }
          const value = GetAwaiterResult(awaiter2) * 10 | 0;
          const awaiter = GetAwaiter(value2.$local$Run$F$0(2));
          if (!IsAwaiterCompleted(awaiter)) {
            try {
              await awaiter.$task;
            } catch { }
          }
          return value + GetAwaiterResult(awaiter) + value2.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NestedShortCircuit() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async Task<int> F(int y)
            {
                int G() => x > 0 && ++x > 1 ? y : x;
                await Task.Yield();
                return G();
            }

            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, StartAsync, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          x = 0;
          $local$Run$F$0(y) {
            return StartAsync(function*() {
              let value = new Probe$Closure0_1;
              value.y = y | 0;
              yield Yield();
              return this.$local$Run$G$1(CreateReference(() => value, $v => {
                value = Clone($v, value);
              }));
            }.call(this), "System.Threading.Tasks.Task<System.Int32>");
          }
          $local$Run$G$1(arg1) {
            if ((EnsureNotNull(this).x | 0) > 0) {
              const value = EnsureNotNull(this).x + 1 | 0;
              this.x = value;
              if (value > 1) {
                return arg1.get().y;
              }
            }
            return EnsureNotNull(this).x;
          }
        }

        class Probe$Closure0_1 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_1", "System.ValueType", "System.Object"], Probe$Closure0_1.prototype, Probe$Closure0_1.$copy);
          }
          y = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_1;
            $c.y = $source.y;
            return $c;
          }
        }

        export async function Run(x) {
          x |= 0;
          const value2 = new Probe$Closure0_0;
          value2.x = x;
          const awaiter2 = GetAwaiter(value2.$local$Run$F$0(0));
          if (!IsAwaiterCompleted(awaiter2)) {
            try {
              await awaiter2.$task;
            } catch { }
          }
          const value = GetAwaiterResult(awaiter2) * 10 | 0;
          const awaiter = GetAwaiter(value2.$local$Run$F$0(2));
          if (!IsAwaiterCompleted(awaiter)) {
            try {
              await awaiter.$task;
            } catch { }
          }
          return value + GetAwaiterResult(awaiter) + value2.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ConfiguredShortCircuit() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async Task<int> F(int y) => await Task.FromResult(x > 0 && ++x > 1 ? y : x).ConfigureAwait(false);
            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        import { GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, StartAsync } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          x = 0;
          $local$Run$F$0(y) {
            return StartAsync(function*() {
              let merged;
              $join0: {
                if ((this.x | 0) > 0) {
                  const value = this.x + 1 | 0;
                  this.x = value;
                  if (value > 1) {
                    merged = y;
                    break $join0;
                  }
                }
                merged = this.x;
              }
              return merged;
            }.call(this), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        export async function Run(x) {
          x |= 0;
          const value2 = new Probe$Closure0_0;
          value2.x = x;
          const awaiter2 = GetAwaiter(value2.$local$Run$F$0(0));
          if (!IsAwaiterCompleted(awaiter2)) {
            try {
              await awaiter2.$task;
            } catch { }
          }
          const value = GetAwaiterResult(awaiter2) * 10 | 0;
          const awaiter = GetAwaiter(value2.$local$Run$F$0(2));
          if (!IsAwaiterCompleted(awaiter)) {
            try {
              await awaiter.$task;
            } catch { }
          }
          return value + GetAwaiterResult(awaiter) + value2.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LocalConditional() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async Task<int> F(int y)
            {
                await Task.Yield();
                return y > 0 ? x++ : --x;
            }

            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        import { GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, StartAsync } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          x = 0;
          $local$Run$F$0(y) {
            return StartAsync(() => {
              let merged;
              if ((y | 0) <= 0) {
                const value = this.x - 1 | 0;
                this.x = value;
                merged = value;
              } else {
                const x = this.x;
                this.x = x + 1 | 0;
                merged = x;
              }
              return merged;
            }, "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        export async function Run(x) {
          x |= 0;
          const value2 = new Probe$Closure0_0;
          value2.x = x;
          const awaiter2 = GetAwaiter(value2.$local$Run$F$0(0));
          if (!IsAwaiterCompleted(awaiter2)) {
            try {
              await awaiter2.$task;
            } catch { }
          }
          const value = GetAwaiterResult(awaiter2) * 10 | 0;
          const awaiter = GetAwaiter(value2.$local$Run$F$0(2));
          if (!IsAwaiterCompleted(awaiter)) {
            try {
              await awaiter.$task;
            } catch { }
          }
          return value + GetAwaiterResult(awaiter) + value2.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LambdaConditional() => Check(
        """
        public static async Task<int> Run(int x)
        {
            Func<int, Task<int>> F = async y =>
            {
                await Task.Yield();
                return y > 0 ? x++ : --x;
            };
            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        import { GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, StartAsync } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          x = 0;
          $lambda$Run$0(y) {
            return StartAsync(() => {
              let merged;
              if ((y | 0) <= 0) {
                const value = this.x - 1 | 0;
                this.x = value;
                merged = value;
              } else {
                const x = this.x;
                this.x = x + 1 | 0;
                merged = x;
              }
              return merged;
            }, "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        export async function Run(x) {
          x |= 0;
          const value2 = new Probe$Closure0_0;
          value2.x = x;
          const awaiter2 = GetAwaiter(value2.$lambda$Run$0(0));
          if (!IsAwaiterCompleted(awaiter2)) {
            try {
              await awaiter2.$task;
            } catch { }
          }
          const value = GetAwaiterResult(awaiter2) * 10 | 0;
          const awaiter = GetAwaiter(value2.$lambda$Run$0(2));
          if (!IsAwaiterCompleted(awaiter)) {
            try {
              await awaiter.$task;
            } catch { }
          }
          return value + GetAwaiterResult(awaiter) + value2.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FinallyConditional() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async Task<int> F(int y)
            {
                try
                {
                    return y > 0 ? x++ : --x;
                }
                finally
                {
                    await Task.Yield();
                    x++;
                }
            }

            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        import { GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, StartAsync, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          x = 0;
          $local$Run$F$0(y) {
            return StartAsync(function*() {
              let result;
              try {
                if ((y | 0) <= 0) {
                  const value = this.x - 1 | 0;
                  this.x = value;
                  result = value;
                } else {
                  const x2 = this.x;
                  this.x = x2 + 1 | 0;
                  result = x2;
                }
              } finally {
                yield Yield();
                const x = this.x;
                this.x = x + 1 | 0;
              }
              return result;
            }.call(this), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        export async function Run(x) {
          x |= 0;
          const value2 = new Probe$Closure0_0;
          value2.x = x;
          const awaiter2 = GetAwaiter(value2.$local$Run$F$0(0));
          if (!IsAwaiterCompleted(awaiter2)) {
            try {
              await awaiter2.$task;
            } catch { }
          }
          const value = GetAwaiterResult(awaiter2) * 10 | 0;
          const awaiter = GetAwaiter(value2.$local$Run$F$0(2));
          if (!IsAwaiterCompleted(awaiter)) {
            try {
              await awaiter.$task;
            } catch { }
          }
          return value + GetAwaiterResult(awaiter) + value2.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CatchConditional() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async Task<int> F(int y)
            {
                try
                {
                    return 6 / y;
                }
                catch (DivideByZeroException)
                {
                    await Task.Yield();
                    return y > 0 ? x++ : --x;
                }
            }

            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";
        import { GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, StartAsync, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          x = 0;
          $local$Run$F$0(y) {
            return StartAsync(function*() {
              let merged;
              try {
                return DivideInt32(6, y);
              } catch ($caught) {
                if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                  yield Yield();
                  if ((y | 0) <= 0) {
                    const value = this.x - 1 | 0;
                    this.x = value;
                    merged = value;
                  } else {
                    const x = this.x;
                    this.x = x + 1 | 0;
                    merged = x;
                  }
                  return merged;
                } else
                  throw $caught;
              }
            }.call(this), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        export async function Run(x) {
          x |= 0;
          const value2 = new Probe$Closure0_0;
          value2.x = x;
          const awaiter2 = GetAwaiter(value2.$local$Run$F$0(0));
          if (!IsAwaiterCompleted(awaiter2)) {
            try {
              await awaiter2.$task;
            } catch { }
          }
          const value = GetAwaiterResult(awaiter2) * 10 | 0;
          const awaiter = GetAwaiter(value2.$local$Run$F$0(2));
          if (!IsAwaiterCompleted(awaiter)) {
            try {
              await awaiter.$task;
            } catch { }
          }
          return value + GetAwaiterResult(awaiter) + value2.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ValueTaskConditional() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async ValueTask<int> F(int y)
            {
                await Task.Yield();
                return y > 0 ? x++ : --x;
            }

            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        import { GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, StartAsync } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          x = 0;
          $local$Run$F$0(y) {
            return StartAsync(() => {
              let merged;
              if ((y | 0) <= 0) {
                const value = this.x - 1 | 0;
                this.x = value;
                merged = value;
              } else {
                const x = this.x;
                this.x = x + 1 | 0;
                merged = x;
              }
              return merged;
            });
          }
        }

        export async function Run(x) {
          x |= 0;
          const value2 = new Probe$Closure0_0;
          value2.x = x;
          const awaiter2 = GetAwaiter(value2.$local$Run$F$0(0));
          if (!IsAwaiterCompleted(awaiter2)) {
            try {
              await awaiter2.$task;
            } catch { }
          }
          const value = GetAwaiterResult(awaiter2) * 10 | 0;
          const awaiter = GetAwaiter(value2.$local$Run$F$0(2));
          if (!IsAwaiterCompleted(awaiter)) {
            try {
              await awaiter.$task;
            } catch { }
          }
          return value + GetAwaiterResult(awaiter) + value2.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ConditionalConditional() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async Task<int> F(int y) => y == 0 ? await Task.FromResult(y > 0 ? x++ : --x) : x;
            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        import { GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, StartAsync } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          x = 0;
          $local$Run$F$0(y) {
            return StartAsync(function*() {
              let result;
              let merged;
              if (y) {
                result = this.x;
              } else {
                if ((y | 0) <= 0) {
                  const value = this.x - 1 | 0;
                  this.x = value;
                  merged = value;
                } else {
                  const x = this.x;
                  this.x = x + 1 | 0;
                  merged = x;
                }
                result = merged;
              }
              return result;
            }.call(this), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        export async function Run(x) {
          x |= 0;
          const value2 = new Probe$Closure0_0;
          value2.x = x;
          const awaiter2 = GetAwaiter(value2.$local$Run$F$0(0));
          if (!IsAwaiterCompleted(awaiter2)) {
            try {
              await awaiter2.$task;
            } catch { }
          }
          const value = GetAwaiterResult(awaiter2) * 10 | 0;
          const awaiter = GetAwaiter(value2.$local$Run$F$0(2));
          if (!IsAwaiterCompleted(awaiter)) {
            try {
              await awaiter.$task;
            } catch { }
          }
          return value + GetAwaiterResult(awaiter) + value2.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NestedConditional() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async Task<int> F(int y)
            {
                int G() => y > 0 ? x++ : --x;
                await Task.Yield();
                return G();
            }

            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, StartAsync, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          x = 0;
          $local$Run$F$0(y) {
            return StartAsync(function*() {
              let value = new Probe$Closure0_1;
              value.y = y | 0;
              yield Yield();
              return this.$local$Run$G$1(CreateReference(() => value, $v => {
                value = Clone($v, value);
              }));
            }.call(this), "System.Threading.Tasks.Task<System.Int32>");
          }
          $local$Run$G$1(arg1) {
            if ((arg1.get().y | 0) <= 0) {
              return this.x = EnsureNotNull(this).x - 1 | 0;
            } else {
              const x = EnsureNotNull(this).x;
              this.x = x + 1 | 0;
              return x;
            }
          }
        }

        class Probe$Closure0_1 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_1", "System.ValueType", "System.Object"], Probe$Closure0_1.prototype, Probe$Closure0_1.$copy);
          }
          y = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_1;
            $c.y = $source.y;
            return $c;
          }
        }

        export async function Run(x) {
          x |= 0;
          const value2 = new Probe$Closure0_0;
          value2.x = x;
          const awaiter2 = GetAwaiter(value2.$local$Run$F$0(0));
          if (!IsAwaiterCompleted(awaiter2)) {
            try {
              await awaiter2.$task;
            } catch { }
          }
          const value = GetAwaiterResult(awaiter2) * 10 | 0;
          const awaiter = GetAwaiter(value2.$local$Run$F$0(2));
          if (!IsAwaiterCompleted(awaiter)) {
            try {
              await awaiter.$task;
            } catch { }
          }
          return value + GetAwaiterResult(awaiter) + value2.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ConfiguredConditional() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async Task<int> F(int y) => await Task.FromResult(y > 0 ? x++ : --x).ConfigureAwait(false);
            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        import { GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, StartAsync } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          x = 0;
          $local$Run$F$0(y) {
            return StartAsync(function*() {
              let merged;
              if ((y | 0) <= 0) {
                const value = this.x - 1 | 0;
                this.x = value;
                merged = value;
              } else {
                const x = this.x;
                this.x = x + 1 | 0;
                merged = x;
              }
              return merged;
            }.call(this), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        export async function Run(x) {
          x |= 0;
          const value2 = new Probe$Closure0_0;
          value2.x = x;
          const awaiter2 = GetAwaiter(value2.$local$Run$F$0(0));
          if (!IsAwaiterCompleted(awaiter2)) {
            try {
              await awaiter2.$task;
            } catch { }
          }
          const value = GetAwaiterResult(awaiter2) * 10 | 0;
          const awaiter = GetAwaiter(value2.$local$Run$F$0(2));
          if (!IsAwaiterCompleted(awaiter)) {
            try {
              await awaiter.$task;
            } catch { }
          }
          return value + GetAwaiterResult(awaiter) + value2.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LocalSwitch() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async Task<int> F(int y)
            {
                await Task.Yield();
                return y switch
                {
                    0 => x,
                    1 => ++x,
                    _ => --x
                };
            }

            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        import { GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, StartAsync } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          x = 0;
          $local$Run$F$0(y) {
            return StartAsync(() => {
              switch (y | 0) {
                case 0:
                  return this.x;
                case 1: {
                  const value2 = this.x + 1 | 0;
                  this.x = value2;
                  return value2;
                }
                default: {
                  const value = this.x - 1 | 0;
                  this.x = value;
                  return value;
                }
              }
            }, "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        export async function Run(x) {
          x |= 0;
          const value2 = new Probe$Closure0_0;
          value2.x = x;
          const awaiter2 = GetAwaiter(value2.$local$Run$F$0(0));
          if (!IsAwaiterCompleted(awaiter2)) {
            try {
              await awaiter2.$task;
            } catch { }
          }
          const value = GetAwaiterResult(awaiter2) * 10 | 0;
          const awaiter = GetAwaiter(value2.$local$Run$F$0(2));
          if (!IsAwaiterCompleted(awaiter)) {
            try {
              await awaiter.$task;
            } catch { }
          }
          return value + GetAwaiterResult(awaiter) + value2.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LambdaSwitch() => Check(
        """
        public static async Task<int> Run(int x)
        {
            Func<int, Task<int>> F = async y =>
            {
                await Task.Yield();
                return y switch
                {
                    0 => x,
                    1 => ++x,
                    _ => --x
                };
            };
            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        import { GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, StartAsync } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          x = 0;
          $lambda$Run$0(y) {
            return StartAsync(() => {
              switch (y | 0) {
                case 0:
                  return this.x;
                case 1: {
                  const value2 = this.x + 1 | 0;
                  this.x = value2;
                  return value2;
                }
                default: {
                  const value = this.x - 1 | 0;
                  this.x = value;
                  return value;
                }
              }
            }, "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        export async function Run(x) {
          x |= 0;
          const value2 = new Probe$Closure0_0;
          value2.x = x;
          const awaiter2 = GetAwaiter(value2.$lambda$Run$0(0));
          if (!IsAwaiterCompleted(awaiter2)) {
            try {
              await awaiter2.$task;
            } catch { }
          }
          const value = GetAwaiterResult(awaiter2) * 10 | 0;
          const awaiter = GetAwaiter(value2.$lambda$Run$0(2));
          if (!IsAwaiterCompleted(awaiter)) {
            try {
              await awaiter.$task;
            } catch { }
          }
          return value + GetAwaiterResult(awaiter) + value2.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FinallySwitch() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async Task<int> F(int y)
            {
                try
                {
                    return y switch
                    {
                        0 => x,
                        1 => ++x,
                        _ => --x
                    };
                }
                finally
                {
                    await Task.Yield();
                    x++;
                }
            }

            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        import { GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, StartAsync, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          x = 0;
          $local$Run$F$0(y) {
            return StartAsync(function*() {
              let result;
              try {
                switch (y | 0) {
                  case 0:
                    result = this.x;
                    break;
                  case 1: {
                    const value2 = this.x + 1 | 0;
                    this.x = value2;
                    result = value2;
                    break;
                  }
                  default: {
                    const value = this.x - 1 | 0;
                    this.x = value;
                    result = value;
                  }
                }
              } finally {
                yield Yield();
                const x = this.x;
                this.x = x + 1 | 0;
              }
              return result;
            }.call(this), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        export async function Run(x) {
          x |= 0;
          const value2 = new Probe$Closure0_0;
          value2.x = x;
          const awaiter2 = GetAwaiter(value2.$local$Run$F$0(0));
          if (!IsAwaiterCompleted(awaiter2)) {
            try {
              await awaiter2.$task;
            } catch { }
          }
          const value = GetAwaiterResult(awaiter2) * 10 | 0;
          const awaiter = GetAwaiter(value2.$local$Run$F$0(2));
          if (!IsAwaiterCompleted(awaiter)) {
            try {
              await awaiter.$task;
            } catch { }
          }
          return value + GetAwaiterResult(awaiter) + value2.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CatchSwitch() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async Task<int> F(int y)
            {
                try
                {
                    return 6 / y;
                }
                catch (DivideByZeroException)
                {
                    await Task.Yield();
                    return y switch
                    {
                        0 => x,
                        1 => ++x,
                        _ => --x
                    };
                }
            }

            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";
        import { GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, StartAsync, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          x = 0;
          $local$Run$F$0(y) {
            return StartAsync(function*() {
              try {
                return DivideInt32(6, y);
              } catch ($caught) {
                if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                  yield Yield();
                  switch (y | 0) {
                    case 0:
                      return this.x;
                    case 1: {
                      const value2 = this.x + 1 | 0;
                      this.x = value2;
                      return value2;
                    }
                    default: {
                      const value = this.x - 1 | 0;
                      this.x = value;
                      return value;
                    }
                  }
                } else
                  throw $caught;
              }
            }.call(this), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        export async function Run(x) {
          x |= 0;
          const value2 = new Probe$Closure0_0;
          value2.x = x;
          const awaiter2 = GetAwaiter(value2.$local$Run$F$0(0));
          if (!IsAwaiterCompleted(awaiter2)) {
            try {
              await awaiter2.$task;
            } catch { }
          }
          const value = GetAwaiterResult(awaiter2) * 10 | 0;
          const awaiter = GetAwaiter(value2.$local$Run$F$0(2));
          if (!IsAwaiterCompleted(awaiter)) {
            try {
              await awaiter.$task;
            } catch { }
          }
          return value + GetAwaiterResult(awaiter) + value2.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ValueTaskSwitch() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async ValueTask<int> F(int y)
            {
                await Task.Yield();
                return y switch
                {
                    0 => x,
                    1 => ++x,
                    _ => --x
                };
            }

            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        import { GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, StartAsync } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          x = 0;
          $local$Run$F$0(y) {
            return StartAsync(() => {
              switch (y | 0) {
                case 0:
                  return this.x;
                case 1: {
                  const value2 = this.x + 1 | 0;
                  this.x = value2;
                  return value2;
                }
                default: {
                  const value = this.x - 1 | 0;
                  this.x = value;
                  return value;
                }
              }
            });
          }
        }

        export async function Run(x) {
          x |= 0;
          const value2 = new Probe$Closure0_0;
          value2.x = x;
          const awaiter2 = GetAwaiter(value2.$local$Run$F$0(0));
          if (!IsAwaiterCompleted(awaiter2)) {
            try {
              await awaiter2.$task;
            } catch { }
          }
          const value = GetAwaiterResult(awaiter2) * 10 | 0;
          const awaiter = GetAwaiter(value2.$local$Run$F$0(2));
          if (!IsAwaiterCompleted(awaiter)) {
            try {
              await awaiter.$task;
            } catch { }
          }
          return value + GetAwaiterResult(awaiter) + value2.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ConditionalSwitch() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async Task<int> F(int y) => y == 0 ? await Task.FromResult(y switch
            {
                0 => x,
                1 => ++x,
                _ => --x
            }) : x;
            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        import { GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, StartAsync } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          x = 0;
          $local$Run$F$0(y) {
            return StartAsync(function*() {
              let result;
              let result2;
              if (y) {
                result2 = this.x;
              } else {
                switch (y | 0) {
                  case 0:
                    result = this.x;
                    break;
                  case 1: {
                    const value2 = this.x + 1 | 0;
                    this.x = value2;
                    result = value2;
                    break;
                  }
                  default: {
                    const value = this.x - 1 | 0;
                    this.x = value;
                    result = value;
                  }
                }
                result2 = result;
              }
              return result2;
            }.call(this), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        export async function Run(x) {
          x |= 0;
          const value2 = new Probe$Closure0_0;
          value2.x = x;
          const awaiter2 = GetAwaiter(value2.$local$Run$F$0(0));
          if (!IsAwaiterCompleted(awaiter2)) {
            try {
              await awaiter2.$task;
            } catch { }
          }
          const value = GetAwaiterResult(awaiter2) * 10 | 0;
          const awaiter = GetAwaiter(value2.$local$Run$F$0(2));
          if (!IsAwaiterCompleted(awaiter)) {
            try {
              await awaiter.$task;
            } catch { }
          }
          return value + GetAwaiterResult(awaiter) + value2.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NestedSwitch() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async Task<int> F(int y)
            {
                int G() => y switch
                {
                    0 => x,
                    1 => ++x,
                    _ => --x
                };
                await Task.Yield();
                return G();
            }

            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, StartAsync, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          x = 0;
          $local$Run$F$0(y) {
            return StartAsync(function*() {
              let value = new Probe$Closure0_1;
              value.y = y | 0;
              yield Yield();
              return this.$local$Run$G$1(CreateReference(() => value, $v => {
                value = Clone($v, value);
              }));
            }.call(this), "System.Threading.Tasks.Task<System.Int32>");
          }
          $local$Run$G$1(arg1) {
            switch (arg1.get().y | 0) {
              case 0:
                return EnsureNotNull(this).x;
              case 1:
                return this.x = EnsureNotNull(this).x + 1 | 0;
              default:
                return this.x = EnsureNotNull(this).x - 1 | 0;
            }
          }
        }

        class Probe$Closure0_1 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_1", "System.ValueType", "System.Object"], Probe$Closure0_1.prototype, Probe$Closure0_1.$copy);
          }
          y = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_1;
            $c.y = $source.y;
            return $c;
          }
        }

        export async function Run(x) {
          x |= 0;
          const value2 = new Probe$Closure0_0;
          value2.x = x;
          const awaiter2 = GetAwaiter(value2.$local$Run$F$0(0));
          if (!IsAwaiterCompleted(awaiter2)) {
            try {
              await awaiter2.$task;
            } catch { }
          }
          const value = GetAwaiterResult(awaiter2) * 10 | 0;
          const awaiter = GetAwaiter(value2.$local$Run$F$0(2));
          if (!IsAwaiterCompleted(awaiter)) {
            try {
              await awaiter.$task;
            } catch { }
          }
          return value + GetAwaiterResult(awaiter) + value2.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ConfiguredSwitch() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async Task<int> F(int y) => await Task.FromResult(y switch
            {
                0 => x,
                1 => ++x,
                _ => --x
            }).ConfigureAwait(false);
            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        import { GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, StartAsync } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          x = 0;
          $local$Run$F$0(y) {
            return StartAsync(function*() {
              switch (y | 0) {
                case 0:
                  return this.x;
                case 1: {
                  const value2 = this.x + 1 | 0;
                  this.x = value2;
                  return value2;
                }
                default: {
                  const value = this.x - 1 | 0;
                  this.x = value;
                  return value;
                }
              }
            }.call(this), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        export async function Run(x) {
          x |= 0;
          const value2 = new Probe$Closure0_0;
          value2.x = x;
          const awaiter2 = GetAwaiter(value2.$local$Run$F$0(0));
          if (!IsAwaiterCompleted(awaiter2)) {
            try {
              await awaiter2.$task;
            } catch { }
          }
          const value = GetAwaiterResult(awaiter2) * 10 | 0;
          const awaiter = GetAwaiter(value2.$local$Run$F$0(2));
          if (!IsAwaiterCompleted(awaiter)) {
            try {
              await awaiter.$task;
            } catch { }
          }
          return value + GetAwaiterResult(awaiter) + value2.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LocalNested() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async Task<int> F(int y)
            {
                await Task.Yield();
                return (x + y) * (x - y);
            }

            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        export async function Run(x) {
          x |= 0;
          const F = async y => {
            await 0;
            return Math.imul(x + y, x - y);
          };
          return await F(0) * 10 + await F(2) + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LambdaNested() => Check(
        """
        public static async Task<int> Run(int x)
        {
            Func<int, Task<int>> F = async y =>
            {
                await Task.Yield();
                return (x + y) * (x - y);
            };
            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        export async function Run(x) {
          x |= 0;
          const callback = async y => {
            await 0;
            return Math.imul(x + y, x - y);
          };
          return await callback(0) * 10 + await callback(2) + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FinallyNested() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async Task<int> F(int y)
            {
                try
                {
                    return (x + y) * (x - y);
                }
                finally
                {
                    await Task.Yield();
                    x++;
                }
            }

            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        import { GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, StartAsync, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          x = 0;
          $local$Run$F$0(y) {
            return StartAsync(function*() {
              let value;
              try {
                value = Math.imul(this.x + y, this.x - y);
              } finally {
                yield Yield();
                const x = this.x;
                this.x = x + 1 | 0;
              }
              return value;
            }.call(this), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        export async function Run(x) {
          x |= 0;
          const value2 = new Probe$Closure0_0;
          value2.x = x;
          const awaiter2 = GetAwaiter(value2.$local$Run$F$0(0));
          if (!IsAwaiterCompleted(awaiter2)) {
            try {
              await awaiter2.$task;
            } catch { }
          }
          const value = GetAwaiterResult(awaiter2) * 10 | 0;
          const awaiter = GetAwaiter(value2.$local$Run$F$0(2));
          if (!IsAwaiterCompleted(awaiter)) {
            try {
              await awaiter.$task;
            } catch { }
          }
          return value + GetAwaiterResult(awaiter) + value2.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CatchNested() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async Task<int> F(int y)
            {
                try
                {
                    return 6 / y;
                }
                catch (DivideByZeroException)
                {
                    await Task.Yield();
                    return (x + y) * (x - y);
                }
            }

            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";
        import { GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, StartAsync, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          x = 0;
          $local$Run$F$0(y) {
            return StartAsync(function*() {
              try {
                return DivideInt32(6, y);
              } catch ($caught) {
                if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                  yield Yield();
                  return Math.imul(this.x + y, this.x - y);
                } else
                  throw $caught;
              }
            }.call(this), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        export async function Run(x) {
          x |= 0;
          const value2 = new Probe$Closure0_0;
          value2.x = x;
          const awaiter2 = GetAwaiter(value2.$local$Run$F$0(0));
          if (!IsAwaiterCompleted(awaiter2)) {
            try {
              await awaiter2.$task;
            } catch { }
          }
          const value = GetAwaiterResult(awaiter2) * 10 | 0;
          const awaiter = GetAwaiter(value2.$local$Run$F$0(2));
          if (!IsAwaiterCompleted(awaiter)) {
            try {
              await awaiter.$task;
            } catch { }
          }
          return value + GetAwaiterResult(awaiter) + value2.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ValueTaskNested() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async ValueTask<int> F(int y)
            {
                await Task.Yield();
                return (x + y) * (x - y);
            }

            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        export async function Run(x) {
          x |= 0;
          const F = async y => {
            await 0;
            return Math.imul(x + y, x - y);
          };
          return await F(0) * 10 + await F(2) + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ConditionalNested() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async Task<int> F(int y) => y == 0 ? await Task.FromResult((x + y) * (x - y)) : x;
            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        export async function Run(x) {
          x |= 0;
          const F = y => y ? x : Math.imul(x + y, x - y);
          return F(0) * 10 + F(2) + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NestedNested() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async Task<int> F(int y)
            {
                int G() => (x + y) * (x - y);
                await Task.Yield();
                return G();
            }

            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, StartAsync, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          x = 0;
          $local$Run$F$0(y) {
            return StartAsync(function*() {
              let value = new Probe$Closure0_1;
              value.y = y | 0;
              yield Yield();
              return this.$local$Run$G$1(CreateReference(() => value, $v => {
                value = Clone($v, value);
              }));
            }.call(this), "System.Threading.Tasks.Task<System.Int32>");
          }
          $local$Run$G$1(arg1) {
            return Math.imul(EnsureNotNull(this).x + arg1.get().y, this.x - arg1.get().y);
          }
        }

        class Probe$Closure0_1 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_1", "System.ValueType", "System.Object"], Probe$Closure0_1.prototype, Probe$Closure0_1.$copy);
          }
          y = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_1;
            $c.y = $source.y;
            return $c;
          }
        }

        export async function Run(x) {
          x |= 0;
          const value2 = new Probe$Closure0_0;
          value2.x = x;
          const awaiter2 = GetAwaiter(value2.$local$Run$F$0(0));
          if (!IsAwaiterCompleted(awaiter2)) {
            try {
              await awaiter2.$task;
            } catch { }
          }
          const value = GetAwaiterResult(awaiter2) * 10 | 0;
          const awaiter = GetAwaiter(value2.$local$Run$F$0(2));
          if (!IsAwaiterCompleted(awaiter)) {
            try {
              await awaiter.$task;
            } catch { }
          }
          return value + GetAwaiterResult(awaiter) + value2.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ConfiguredNested() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async Task<int> F(int y) => await Task.FromResult((x + y) * (x - y)).ConfigureAwait(false);
            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        export async function Run(x) {
          x |= 0;
          const F = y => Math.imul(x + y, x - y);
          return F(0) * 10 + F(2) + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LocalCoalesce() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async Task<int> F(int y)
            {
                await Task.Yield();
                return (x < 0 ? (int? )null : x) ?? y;
            }

            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        import { GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, StartAsync } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          x = 0;
          $local$Run$F$0(y) {
            return StartAsync(() => ((this.x | 0) >= 0 ? this.x : null) ?? y, "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        export async function Run(x) {
          x |= 0;
          const value2 = new Probe$Closure0_0;
          value2.x = x;
          const awaiter2 = GetAwaiter(value2.$local$Run$F$0(0));
          if (!IsAwaiterCompleted(awaiter2)) {
            try {
              await awaiter2.$task;
            } catch { }
          }
          const value = GetAwaiterResult(awaiter2) * 10 | 0;
          const awaiter = GetAwaiter(value2.$local$Run$F$0(2));
          if (!IsAwaiterCompleted(awaiter)) {
            try {
              await awaiter.$task;
            } catch { }
          }
          return value + GetAwaiterResult(awaiter) + value2.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LambdaCoalesce() => Check(
        """
        public static async Task<int> Run(int x)
        {
            Func<int, Task<int>> F = async y =>
            {
                await Task.Yield();
                return (x < 0 ? (int? )null : x) ?? y;
            };
            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        import { GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, StartAsync } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          x = 0;
          $lambda$Run$0(y) {
            return StartAsync(() => ((this.x | 0) >= 0 ? this.x : null) ?? y, "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        export async function Run(x) {
          x |= 0;
          const value2 = new Probe$Closure0_0;
          value2.x = x;
          const awaiter2 = GetAwaiter(value2.$lambda$Run$0(0));
          if (!IsAwaiterCompleted(awaiter2)) {
            try {
              await awaiter2.$task;
            } catch { }
          }
          const value = GetAwaiterResult(awaiter2) * 10 | 0;
          const awaiter = GetAwaiter(value2.$lambda$Run$0(2));
          if (!IsAwaiterCompleted(awaiter)) {
            try {
              await awaiter.$task;
            } catch { }
          }
          return value + GetAwaiterResult(awaiter) + value2.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FinallyCoalesce() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async Task<int> F(int y)
            {
                try
                {
                    return (x < 0 ? (int? )null : x) ?? y;
                }
                finally
                {
                    await Task.Yield();
                    x++;
                }
            }

            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        import { GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, StartAsync, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          x = 0;
          $local$Run$F$0(y) {
            return StartAsync(function*() {
              let value;
              try {
                value = ((this.x | 0) >= 0 ? this.x : null) ?? y;
              } finally {
                yield Yield();
                const x = this.x;
                this.x = x + 1 | 0;
              }
              return value;
            }.call(this), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        export async function Run(x) {
          x |= 0;
          const value2 = new Probe$Closure0_0;
          value2.x = x;
          const awaiter2 = GetAwaiter(value2.$local$Run$F$0(0));
          if (!IsAwaiterCompleted(awaiter2)) {
            try {
              await awaiter2.$task;
            } catch { }
          }
          const value = GetAwaiterResult(awaiter2) * 10 | 0;
          const awaiter = GetAwaiter(value2.$local$Run$F$0(2));
          if (!IsAwaiterCompleted(awaiter)) {
            try {
              await awaiter.$task;
            } catch { }
          }
          return value + GetAwaiterResult(awaiter) + value2.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CatchCoalesce() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async Task<int> F(int y)
            {
                try
                {
                    return 6 / y;
                }
                catch (DivideByZeroException)
                {
                    await Task.Yield();
                    return (x < 0 ? (int? )null : x) ?? y;
                }
            }

            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";
        import { GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, StartAsync, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          x = 0;
          $local$Run$F$0(y) {
            return StartAsync(function*() {
              try {
                return DivideInt32(6, y);
              } catch ($caught) {
                if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                  yield Yield();
                  return ((this.x | 0) >= 0 ? this.x : null) ?? y;
                } else
                  throw $caught;
              }
            }.call(this), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        export async function Run(x) {
          x |= 0;
          const value2 = new Probe$Closure0_0;
          value2.x = x;
          const awaiter2 = GetAwaiter(value2.$local$Run$F$0(0));
          if (!IsAwaiterCompleted(awaiter2)) {
            try {
              await awaiter2.$task;
            } catch { }
          }
          const value = GetAwaiterResult(awaiter2) * 10 | 0;
          const awaiter = GetAwaiter(value2.$local$Run$F$0(2));
          if (!IsAwaiterCompleted(awaiter)) {
            try {
              await awaiter.$task;
            } catch { }
          }
          return value + GetAwaiterResult(awaiter) + value2.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ValueTaskCoalesce() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async ValueTask<int> F(int y)
            {
                await Task.Yield();
                return (x < 0 ? (int? )null : x) ?? y;
            }

            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        import { GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, StartAsync } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          x = 0;
          $local$Run$F$0(y) {
            return StartAsync(() => ((this.x | 0) >= 0 ? this.x : null) ?? y);
          }
        }

        export async function Run(x) {
          x |= 0;
          const value2 = new Probe$Closure0_0;
          value2.x = x;
          const awaiter2 = GetAwaiter(value2.$local$Run$F$0(0));
          if (!IsAwaiterCompleted(awaiter2)) {
            try {
              await awaiter2.$task;
            } catch { }
          }
          const value = GetAwaiterResult(awaiter2) * 10 | 0;
          const awaiter = GetAwaiter(value2.$local$Run$F$0(2));
          if (!IsAwaiterCompleted(awaiter)) {
            try {
              await awaiter.$task;
            } catch { }
          }
          return value + GetAwaiterResult(awaiter) + value2.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ConditionalCoalesce() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async Task<int> F(int y) => y == 0 ? await Task.FromResult((x < 0 ? (int? )null : x) ?? y) : x;
            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        import { GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, StartAsync } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          x = 0;
          $local$Run$F$0(y) {
            return StartAsync(function*() {
              let result;
              if (y) {
                result = this.x;
              } else {
                result = ((this.x | 0) >= 0 ? this.x : null) ?? y;
              }
              return result;
            }.call(this), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        export async function Run(x) {
          x |= 0;
          const value2 = new Probe$Closure0_0;
          value2.x = x;
          const awaiter2 = GetAwaiter(value2.$local$Run$F$0(0));
          if (!IsAwaiterCompleted(awaiter2)) {
            try {
              await awaiter2.$task;
            } catch { }
          }
          const value = GetAwaiterResult(awaiter2) * 10 | 0;
          const awaiter = GetAwaiter(value2.$local$Run$F$0(2));
          if (!IsAwaiterCompleted(awaiter)) {
            try {
              await awaiter.$task;
            } catch { }
          }
          return value + GetAwaiterResult(awaiter) + value2.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NestedCoalesce() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async Task<int> F(int y)
            {
                int G() => (x < 0 ? (int? )null : x) ?? y;
                await Task.Yield();
                return G();
            }

            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { NullableDefault } from "./bcl/NullableModule.js";
        import { Clone, CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, StartAsync, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          x = 0;
          $local$Run$F$0(y) {
            return StartAsync(function*() {
              let value = new Probe$Closure0_1;
              value.y = y | 0;
              yield Yield();
              return this.$local$Run$G$1(CreateReference(() => value, $v => {
                value = Clone($v, value);
              }));
            }.call(this), "System.Threading.Tasks.Task<System.Int32>");
          }
          $local$Run$G$1(arg1) {
            return NullableDefault((EnsureNotNull(this).x | 0) >= 0 ? this.x : null, arg1.get().y);
          }
        }

        class Probe$Closure0_1 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_1", "System.ValueType", "System.Object"], Probe$Closure0_1.prototype, Probe$Closure0_1.$copy);
          }
          y = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_1;
            $c.y = $source.y;
            return $c;
          }
        }

        export async function Run(x) {
          x |= 0;
          const value2 = new Probe$Closure0_0;
          value2.x = x;
          const awaiter2 = GetAwaiter(value2.$local$Run$F$0(0));
          if (!IsAwaiterCompleted(awaiter2)) {
            try {
              await awaiter2.$task;
            } catch { }
          }
          const value = GetAwaiterResult(awaiter2) * 10 | 0;
          const awaiter = GetAwaiter(value2.$local$Run$F$0(2));
          if (!IsAwaiterCompleted(awaiter)) {
            try {
              await awaiter.$task;
            } catch { }
          }
          return value + GetAwaiterResult(awaiter) + value2.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ConfiguredCoalesce() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async Task<int> F(int y) => await Task.FromResult((x < 0 ? (int? )null : x) ?? y).ConfigureAwait(false);
            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        import { GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, StartAsync } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          x = 0;
          $local$Run$F$0(y) {
            return StartAsync(function*() {
              return ((this.x | 0) >= 0 ? this.x : null) ?? y;
            }.call(this), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        export async function Run(x) {
          x |= 0;
          const value2 = new Probe$Closure0_0;
          value2.x = x;
          const awaiter2 = GetAwaiter(value2.$local$Run$F$0(0));
          if (!IsAwaiterCompleted(awaiter2)) {
            try {
              await awaiter2.$task;
            } catch { }
          }
          const value = GetAwaiterResult(awaiter2) * 10 | 0;
          const awaiter = GetAwaiter(value2.$local$Run$F$0(2));
          if (!IsAwaiterCompleted(awaiter)) {
            try {
              await awaiter.$task;
            } catch { }
          }
          return value + GetAwaiterResult(awaiter) + value2.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LocalTuple() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async Task<int> F(int y)
            {
                await Task.Yield();
                return (x++, y).Item1 + y;
            }

            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        export async function Run(x) {
          x |= 0;
          const F = async y => {
            await 0;
            const value = x;
            x = value + 1 | 0;
            return value + y | 0;
          };
          return await F(0) * 10 + await F(2) + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LambdaTuple() => Check(
        """
        public static async Task<int> Run(int x)
        {
            Func<int, Task<int>> F = async y =>
            {
                await Task.Yield();
                return (x++, y).Item1 + y;
            };
            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        export async function Run(x) {
          x |= 0;
          const callback = async y => {
            await 0;
            const value = x;
            x = value + 1 | 0;
            return value + y | 0;
          };
          return await callback(0) * 10 + await callback(2) + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FinallyTuple() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async Task<int> F(int y)
            {
                try
                {
                    return (x++, y).Item1 + y;
                }
                finally
                {
                    await Task.Yield();
                    x++;
                }
            }

            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        import { GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, StartAsync, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          x = 0;
          $local$Run$F$0(y) {
            return StartAsync(function*() {
              let value;
              try {
                const x2 = this.x;
                this.x = x2 + 1 | 0;
                value = x2 + y | 0;
              } finally {
                yield Yield();
                const x = this.x;
                this.x = x + 1 | 0;
              }
              return value;
            }.call(this), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        export async function Run(x) {
          x |= 0;
          const value2 = new Probe$Closure0_0;
          value2.x = x;
          const awaiter2 = GetAwaiter(value2.$local$Run$F$0(0));
          if (!IsAwaiterCompleted(awaiter2)) {
            try {
              await awaiter2.$task;
            } catch { }
          }
          const value = GetAwaiterResult(awaiter2) * 10 | 0;
          const awaiter = GetAwaiter(value2.$local$Run$F$0(2));
          if (!IsAwaiterCompleted(awaiter)) {
            try {
              await awaiter.$task;
            } catch { }
          }
          return value + GetAwaiterResult(awaiter) + value2.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CatchTuple() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async Task<int> F(int y)
            {
                try
                {
                    return 6 / y;
                }
                catch (DivideByZeroException)
                {
                    await Task.Yield();
                    return (x++, y).Item1 + y;
                }
            }

            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";
        import { GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, StartAsync, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          x = 0;
          $local$Run$F$0(y) {
            return StartAsync(function*() {
              try {
                return DivideInt32(6, y);
              } catch ($caught) {
                if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                  yield Yield();
                  const x = this.x;
                  this.x = x + 1 | 0;
                  return x + y | 0;
                } else
                  throw $caught;
              }
            }.call(this), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        export async function Run(x) {
          x |= 0;
          const value2 = new Probe$Closure0_0;
          value2.x = x;
          const awaiter2 = GetAwaiter(value2.$local$Run$F$0(0));
          if (!IsAwaiterCompleted(awaiter2)) {
            try {
              await awaiter2.$task;
            } catch { }
          }
          const value = GetAwaiterResult(awaiter2) * 10 | 0;
          const awaiter = GetAwaiter(value2.$local$Run$F$0(2));
          if (!IsAwaiterCompleted(awaiter)) {
            try {
              await awaiter.$task;
            } catch { }
          }
          return value + GetAwaiterResult(awaiter) + value2.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ValueTaskTuple() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async ValueTask<int> F(int y)
            {
                await Task.Yield();
                return (x++, y).Item1 + y;
            }

            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        export async function Run(x) {
          x |= 0;
          const F = async y => {
            await 0;
            const value = x;
            x = value + 1 | 0;
            return value + y | 0;
          };
          return await F(0) * 10 + await F(2) + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ConditionalTuple() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async Task<int> F(int y) => y == 0 ? await Task.FromResult((x++, y).Item1 + y) : x;
            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        import { GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, StartAsync } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          x = 0;
          $local$Run$F$0(y) {
            return StartAsync(function*() {
              let result;
              if (y) {
                result = this.x;
              } else {
                const x = this.x;
                this.x = x + 1 | 0;
                result = x + y | 0;
              }
              return result;
            }.call(this), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        export async function Run(x) {
          x |= 0;
          const value2 = new Probe$Closure0_0;
          value2.x = x;
          const awaiter2 = GetAwaiter(value2.$local$Run$F$0(0));
          if (!IsAwaiterCompleted(awaiter2)) {
            try {
              await awaiter2.$task;
            } catch { }
          }
          const value = GetAwaiterResult(awaiter2) * 10 | 0;
          const awaiter = GetAwaiter(value2.$local$Run$F$0(2));
          if (!IsAwaiterCompleted(awaiter)) {
            try {
              await awaiter.$task;
            } catch { }
          }
          return value + GetAwaiterResult(awaiter) + value2.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NestedTuple() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async Task<int> F(int y)
            {
                int G() => (x++, y).Item1 + y;
                await Task.Yield();
                return G();
            }

            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, StartAsync, Yield } from "./bcl/TaskModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        class Probe$Closure0_0 {
          x = 0;
          $local$Run$F$0(y) {
            return StartAsync(function*() {
              let value = new Probe$Closure0_1;
              value.y = y | 0;
              yield Yield();
              return this.$local$Run$G$1(CreateReference(() => value, $v => {
                value = Clone($v, value);
              }));
            }.call(this), "System.Threading.Tasks.Task<System.Int32>");
          }
          $local$Run$G$1(arg1) {
            const x = EnsureNotNull(this).x;
            this.x = x + 1 | 0;
            return TupleGet(TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, arg1.get().y]), 1) + arg1.get().y | 0;
          }
        }

        class Probe$Closure0_1 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_1", "System.ValueType", "System.Object"], Probe$Closure0_1.prototype, Probe$Closure0_1.$copy);
          }
          y = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_1;
            $c.y = $source.y;
            return $c;
          }
        }

        export async function Run(x) {
          x |= 0;
          const value2 = new Probe$Closure0_0;
          value2.x = x;
          const awaiter2 = GetAwaiter(value2.$local$Run$F$0(0));
          if (!IsAwaiterCompleted(awaiter2)) {
            try {
              await awaiter2.$task;
            } catch { }
          }
          const value = GetAwaiterResult(awaiter2) * 10 | 0;
          const awaiter = GetAwaiter(value2.$local$Run$F$0(2));
          if (!IsAwaiterCompleted(awaiter)) {
            try {
              await awaiter.$task;
            } catch { }
          }
          return value + GetAwaiterResult(awaiter) + value2.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ConfiguredTuple() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async Task<int> F(int y) => await Task.FromResult((x++, y).Item1 + y).ConfigureAwait(false);
            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        export async function Run(x) {
          x |= 0;
          const F = y => {
            const value = x;
            x = value + 1 | 0;
            return value + y | 0;
          };
          return F(0) * 10 + F(2) + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LocalMask() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async Task<int> F(int y)
            {
                await Task.Yield();
                return (x << y) ^ x;
            }

            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        export async function Run(x) {
          x |= 0;
          const F = async y => {
            await 0;
            return x << y ^ x;
          };
          return await F(0) * 10 + await F(2) + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LambdaMask() => Check(
        """
        public static async Task<int> Run(int x)
        {
            Func<int, Task<int>> F = async y =>
            {
                await Task.Yield();
                return (x << y) ^ x;
            };
            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        export async function Run(x) {
          x |= 0;
          const callback = async y => {
            await 0;
            return x << y ^ x;
          };
          return await callback(0) * 10 + await callback(2) + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FinallyMask() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async Task<int> F(int y)
            {
                try
                {
                    return (x << y) ^ x;
                }
                finally
                {
                    await Task.Yield();
                    x++;
                }
            }

            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        import { GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, StartAsync, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          x = 0;
          $local$Run$F$0(y) {
            return StartAsync(function*() {
              let value;
              try {
                value = this.x << y ^ this.x;
              } finally {
                yield Yield();
                const x = this.x;
                this.x = x + 1 | 0;
              }
              return value;
            }.call(this), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        export async function Run(x) {
          x |= 0;
          const value2 = new Probe$Closure0_0;
          value2.x = x;
          const awaiter2 = GetAwaiter(value2.$local$Run$F$0(0));
          if (!IsAwaiterCompleted(awaiter2)) {
            try {
              await awaiter2.$task;
            } catch { }
          }
          const value = GetAwaiterResult(awaiter2) * 10 | 0;
          const awaiter = GetAwaiter(value2.$local$Run$F$0(2));
          if (!IsAwaiterCompleted(awaiter)) {
            try {
              await awaiter.$task;
            } catch { }
          }
          return value + GetAwaiterResult(awaiter) + value2.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CatchMask() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async Task<int> F(int y)
            {
                try
                {
                    return 6 / y;
                }
                catch (DivideByZeroException)
                {
                    await Task.Yield();
                    return (x << y) ^ x;
                }
            }

            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";
        import { GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, StartAsync, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          x = 0;
          $local$Run$F$0(y) {
            return StartAsync(function*() {
              try {
                return DivideInt32(6, y);
              } catch ($caught) {
                if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                  yield Yield();
                  return this.x << y ^ this.x;
                } else
                  throw $caught;
              }
            }.call(this), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        export async function Run(x) {
          x |= 0;
          const value2 = new Probe$Closure0_0;
          value2.x = x;
          const awaiter2 = GetAwaiter(value2.$local$Run$F$0(0));
          if (!IsAwaiterCompleted(awaiter2)) {
            try {
              await awaiter2.$task;
            } catch { }
          }
          const value = GetAwaiterResult(awaiter2) * 10 | 0;
          const awaiter = GetAwaiter(value2.$local$Run$F$0(2));
          if (!IsAwaiterCompleted(awaiter)) {
            try {
              await awaiter.$task;
            } catch { }
          }
          return value + GetAwaiterResult(awaiter) + value2.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ValueTaskMask() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async ValueTask<int> F(int y)
            {
                await Task.Yield();
                return (x << y) ^ x;
            }

            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        export async function Run(x) {
          x |= 0;
          const F = async y => {
            await 0;
            return x << y ^ x;
          };
          return await F(0) * 10 + await F(2) + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ConditionalMask() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async Task<int> F(int y) => y == 0 ? await Task.FromResult((x << y) ^ x) : x;
            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        export async function Run(x) {
          x |= 0;
          const F = y => y ? x : x << y ^ x;
          return F(0) * 10 + F(2) + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NestedMask() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async Task<int> F(int y)
            {
                int G() => (x << y) ^ x;
                await Task.Yield();
                return G();
            }

            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, StartAsync, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          x = 0;
          $local$Run$F$0(y) {
            return StartAsync(function*() {
              let value = new Probe$Closure0_1;
              value.y = y | 0;
              yield Yield();
              return this.$local$Run$G$1(CreateReference(() => value, $v => {
                value = Clone($v, value);
              }));
            }.call(this), "System.Threading.Tasks.Task<System.Int32>");
          }
          $local$Run$G$1(arg1) {
            return EnsureNotNull(this).x << arg1.get().y ^ this.x;
          }
        }

        class Probe$Closure0_1 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_1", "System.ValueType", "System.Object"], Probe$Closure0_1.prototype, Probe$Closure0_1.$copy);
          }
          y = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_1;
            $c.y = $source.y;
            return $c;
          }
        }

        export async function Run(x) {
          x |= 0;
          const value2 = new Probe$Closure0_0;
          value2.x = x;
          const awaiter2 = GetAwaiter(value2.$local$Run$F$0(0));
          if (!IsAwaiterCompleted(awaiter2)) {
            try {
              await awaiter2.$task;
            } catch { }
          }
          const value = GetAwaiterResult(awaiter2) * 10 | 0;
          const awaiter = GetAwaiter(value2.$local$Run$F$0(2));
          if (!IsAwaiterCompleted(awaiter)) {
            try {
              await awaiter.$task;
            } catch { }
          }
          return value + GetAwaiterResult(awaiter) + value2.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ConfiguredMask() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async Task<int> F(int y) => await Task.FromResult((x << y) ^ x).ConfigureAwait(false);
            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        export async function Run(x) {
          x |= 0;
          const F = y => x << y ^ x;
          return F(0) * 10 + F(2) + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LocalPattern() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async Task<int> F(int y)
            {
                await Task.Yield();
                return x is >= 0 and < 3 ? y : x;
            }

            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        export async function Run(x) {
          x |= 0;
          const F = async y => {
            await 0;
            return x >= 0 && x < 3 ? y : x;
          };
          return await F(0) * 10 + await F(2) + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LambdaPattern() => Check(
        """
        public static async Task<int> Run(int x)
        {
            Func<int, Task<int>> F = async y =>
            {
                await Task.Yield();
                return x is >= 0 and < 3 ? y : x;
            };
            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        export async function Run(x) {
          x |= 0;
          const callback = async y => {
            await 0;
            return x >= 0 && x < 3 ? y : x;
          };
          return await callback(0) * 10 + await callback(2) + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FinallyPattern() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async Task<int> F(int y)
            {
                try
                {
                    return x is >= 0 and < 3 ? y : x;
                }
                finally
                {
                    await Task.Yield();
                    x++;
                }
            }

            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        import { GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, StartAsync, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          x = 0;
          $local$Run$F$0(y) {
            return StartAsync(function*() {
              let value;
              try {
                value = (this.x | 0) >= 0 && (this.x | 0) < 3 ? y : this.x;
              } finally {
                yield Yield();
                const x = this.x;
                this.x = x + 1 | 0;
              }
              return value;
            }.call(this), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        export async function Run(x) {
          x |= 0;
          const value2 = new Probe$Closure0_0;
          value2.x = x;
          const awaiter2 = GetAwaiter(value2.$local$Run$F$0(0));
          if (!IsAwaiterCompleted(awaiter2)) {
            try {
              await awaiter2.$task;
            } catch { }
          }
          const value = GetAwaiterResult(awaiter2) * 10 | 0;
          const awaiter = GetAwaiter(value2.$local$Run$F$0(2));
          if (!IsAwaiterCompleted(awaiter)) {
            try {
              await awaiter.$task;
            } catch { }
          }
          return value + GetAwaiterResult(awaiter) + value2.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CatchPattern() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async Task<int> F(int y)
            {
                try
                {
                    return 6 / y;
                }
                catch (DivideByZeroException)
                {
                    await Task.Yield();
                    return x is >= 0 and < 3 ? y : x;
                }
            }

            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";
        import { GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, StartAsync, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          x = 0;
          $local$Run$F$0(y) {
            return StartAsync(function*() {
              try {
                return DivideInt32(6, y);
              } catch ($caught) {
                if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                  yield Yield();
                  return (this.x | 0) >= 0 && (this.x | 0) < 3 ? y : this.x;
                } else
                  throw $caught;
              }
            }.call(this), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        export async function Run(x) {
          x |= 0;
          const value2 = new Probe$Closure0_0;
          value2.x = x;
          const awaiter2 = GetAwaiter(value2.$local$Run$F$0(0));
          if (!IsAwaiterCompleted(awaiter2)) {
            try {
              await awaiter2.$task;
            } catch { }
          }
          const value = GetAwaiterResult(awaiter2) * 10 | 0;
          const awaiter = GetAwaiter(value2.$local$Run$F$0(2));
          if (!IsAwaiterCompleted(awaiter)) {
            try {
              await awaiter.$task;
            } catch { }
          }
          return value + GetAwaiterResult(awaiter) + value2.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ValueTaskPattern() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async ValueTask<int> F(int y)
            {
                await Task.Yield();
                return x is >= 0 and < 3 ? y : x;
            }

            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        export async function Run(x) {
          x |= 0;
          const F = async y => {
            await 0;
            return x >= 0 && x < 3 ? y : x;
          };
          return await F(0) * 10 + await F(2) + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ConditionalPattern() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async Task<int> F(int y) => y == 0 ? await Task.FromResult(x is >= 0 and < 3 ? y : x) : x;
            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        import { GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, StartAsync } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          x = 0;
          $local$Run$F$0(y) {
            return StartAsync(function*() {
              let result;
              if (y) {
                result = this.x;
              } else {
                result = (this.x | 0) >= 0 && (this.x | 0) < 3 ? y : this.x;
              }
              return result;
            }.call(this), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        export async function Run(x) {
          x |= 0;
          const value2 = new Probe$Closure0_0;
          value2.x = x;
          const awaiter2 = GetAwaiter(value2.$local$Run$F$0(0));
          if (!IsAwaiterCompleted(awaiter2)) {
            try {
              await awaiter2.$task;
            } catch { }
          }
          const value = GetAwaiterResult(awaiter2) * 10 | 0;
          const awaiter = GetAwaiter(value2.$local$Run$F$0(2));
          if (!IsAwaiterCompleted(awaiter)) {
            try {
              await awaiter.$task;
            } catch { }
          }
          return value + GetAwaiterResult(awaiter) + value2.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NestedPattern() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async Task<int> F(int y)
            {
                int G() => x is >= 0 and < 3 ? y : x;
                await Task.Yield();
                return G();
            }

            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, StartAsync, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          x = 0;
          $local$Run$F$0(y) {
            return StartAsync(function*() {
              let value = new Probe$Closure0_1;
              value.y = y | 0;
              yield Yield();
              return this.$local$Run$G$1(CreateReference(() => value, $v => {
                value = Clone($v, value);
              }));
            }.call(this), "System.Threading.Tasks.Task<System.Int32>");
          }
          $local$Run$G$1(arg1) {
            return (EnsureNotNull(this).x | 0) < 0 || (this.x | 0) >= 3 ? this.x : arg1.get().y;
          }
        }

        class Probe$Closure0_1 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_1", "System.ValueType", "System.Object"], Probe$Closure0_1.prototype, Probe$Closure0_1.$copy);
          }
          y = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_1;
            $c.y = $source.y;
            return $c;
          }
        }

        export async function Run(x) {
          x |= 0;
          const value2 = new Probe$Closure0_0;
          value2.x = x;
          const awaiter2 = GetAwaiter(value2.$local$Run$F$0(0));
          if (!IsAwaiterCompleted(awaiter2)) {
            try {
              await awaiter2.$task;
            } catch { }
          }
          const value = GetAwaiterResult(awaiter2) * 10 | 0;
          const awaiter = GetAwaiter(value2.$local$Run$F$0(2));
          if (!IsAwaiterCompleted(awaiter)) {
            try {
              await awaiter.$task;
            } catch { }
          }
          return value + GetAwaiterResult(awaiter) + value2.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ConfiguredPattern() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async Task<int> F(int y) => await Task.FromResult(x is >= 0 and < 3 ? y : x).ConfigureAwait(false);
            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        export async function Run(x) {
          x |= 0;
          const F = y => x >= 0 && x < 3 ? y : x;
          return F(0) * 10 + F(2) + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LocalArgumentOrder() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async Task<int> F(int y)
            {
                await Task.Yield();
                return (x++ * 10) + (x += y);
            }

            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        export async function Run(x) {
          x |= 0;
          const F = async y => {
            await 0;
            const value2 = x;
            x = value2 + 1 | 0;
            const value = x + y | 0;
            x = value;
            return value2 * 10 + value | 0;
          };
          return await F(0) * 10 + await F(2) + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LambdaArgumentOrder() => Check(
        """
        public static async Task<int> Run(int x)
        {
            Func<int, Task<int>> F = async y =>
            {
                await Task.Yield();
                return (x++ * 10) + (x += y);
            };
            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        export async function Run(x) {
          x |= 0;
          const callback = async y => {
            await 0;
            const value2 = x;
            x = value2 + 1 | 0;
            const value = x + y | 0;
            x = value;
            return value2 * 10 + value | 0;
          };
          return await callback(0) * 10 + await callback(2) + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FinallyArgumentOrder() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async Task<int> F(int y)
            {
                try
                {
                    return (x++ * 10) + (x += y);
                }
                finally
                {
                    await Task.Yield();
                    x++;
                }
            }

            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        import { GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, StartAsync, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          x = 0;
          $local$Run$F$0(y) {
            return StartAsync(function*() {
              let value;
              try {
                const x2 = this.x;
                this.x = x2 + 1 | 0;
                const value2 = this.x + y | 0;
                this.x = value2;
                value = x2 * 10 + value2 | 0;
              } finally {
                yield Yield();
                const x = this.x;
                this.x = x + 1 | 0;
              }
              return value;
            }.call(this), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        export async function Run(x) {
          x |= 0;
          const value2 = new Probe$Closure0_0;
          value2.x = x;
          const awaiter2 = GetAwaiter(value2.$local$Run$F$0(0));
          if (!IsAwaiterCompleted(awaiter2)) {
            try {
              await awaiter2.$task;
            } catch { }
          }
          const value = GetAwaiterResult(awaiter2) * 10 | 0;
          const awaiter = GetAwaiter(value2.$local$Run$F$0(2));
          if (!IsAwaiterCompleted(awaiter)) {
            try {
              await awaiter.$task;
            } catch { }
          }
          return value + GetAwaiterResult(awaiter) + value2.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CatchArgumentOrder() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async Task<int> F(int y)
            {
                try
                {
                    return 6 / y;
                }
                catch (DivideByZeroException)
                {
                    await Task.Yield();
                    return (x++ * 10) + (x += y);
                }
            }

            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";
        import { GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, StartAsync, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          x = 0;
          $local$Run$F$0(y) {
            return StartAsync(function*() {
              try {
                return DivideInt32(6, y);
              } catch ($caught) {
                if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                  yield Yield();
                  const x = this.x;
                  this.x = x + 1 | 0;
                  const value = this.x + y | 0;
                  this.x = value;
                  return x * 10 + value | 0;
                } else
                  throw $caught;
              }
            }.call(this), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        export async function Run(x) {
          x |= 0;
          const value2 = new Probe$Closure0_0;
          value2.x = x;
          const awaiter2 = GetAwaiter(value2.$local$Run$F$0(0));
          if (!IsAwaiterCompleted(awaiter2)) {
            try {
              await awaiter2.$task;
            } catch { }
          }
          const value = GetAwaiterResult(awaiter2) * 10 | 0;
          const awaiter = GetAwaiter(value2.$local$Run$F$0(2));
          if (!IsAwaiterCompleted(awaiter)) {
            try {
              await awaiter.$task;
            } catch { }
          }
          return value + GetAwaiterResult(awaiter) + value2.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ValueTaskArgumentOrder() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async ValueTask<int> F(int y)
            {
                await Task.Yield();
                return (x++ * 10) + (x += y);
            }

            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        export async function Run(x) {
          x |= 0;
          const F = async y => {
            await 0;
            const value2 = x;
            x = value2 + 1 | 0;
            const value = x + y | 0;
            x = value;
            return value2 * 10 + value | 0;
          };
          return await F(0) * 10 + await F(2) + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ConditionalArgumentOrder() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async Task<int> F(int y) => y == 0 ? await Task.FromResult((x++ * 10) + (x += y)) : x;
            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        import { GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, StartAsync } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          x = 0;
          $local$Run$F$0(y) {
            return StartAsync(function*() {
              let result;
              if (y) {
                result = this.x;
              } else {
                const x = this.x;
                this.x = x + 1 | 0;
                const value = this.x + y | 0;
                this.x = value;
                result = x * 10 + value | 0;
              }
              return result;
            }.call(this), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        export async function Run(x) {
          x |= 0;
          const value2 = new Probe$Closure0_0;
          value2.x = x;
          const awaiter2 = GetAwaiter(value2.$local$Run$F$0(0));
          if (!IsAwaiterCompleted(awaiter2)) {
            try {
              await awaiter2.$task;
            } catch { }
          }
          const value = GetAwaiterResult(awaiter2) * 10 | 0;
          const awaiter = GetAwaiter(value2.$local$Run$F$0(2));
          if (!IsAwaiterCompleted(awaiter)) {
            try {
              await awaiter.$task;
            } catch { }
          }
          return value + GetAwaiterResult(awaiter) + value2.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NestedArgumentOrder() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async Task<int> F(int y)
            {
                int G() => (x++ * 10) + (x += y);
                await Task.Yield();
                return G();
            }

            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, StartAsync, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          x = 0;
          $local$Run$F$0(y) {
            return StartAsync(function*() {
              let value = new Probe$Closure0_1;
              value.y = y | 0;
              yield Yield();
              return this.$local$Run$G$1(CreateReference(() => value, $v => {
                value = Clone($v, value);
              }));
            }.call(this), "System.Threading.Tasks.Task<System.Int32>");
          }
          $local$Run$G$1(arg1) {
            const x = EnsureNotNull(this).x;
            this.x = x + 1 | 0;
            const value = this.x + arg1.get().y | 0;
            this.x = value;
            return x * 10 + value | 0;
          }
        }

        class Probe$Closure0_1 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_1", "System.ValueType", "System.Object"], Probe$Closure0_1.prototype, Probe$Closure0_1.$copy);
          }
          y = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_1;
            $c.y = $source.y;
            return $c;
          }
        }

        export async function Run(x) {
          x |= 0;
          const value2 = new Probe$Closure0_0;
          value2.x = x;
          const awaiter2 = GetAwaiter(value2.$local$Run$F$0(0));
          if (!IsAwaiterCompleted(awaiter2)) {
            try {
              await awaiter2.$task;
            } catch { }
          }
          const value = GetAwaiterResult(awaiter2) * 10 | 0;
          const awaiter = GetAwaiter(value2.$local$Run$F$0(2));
          if (!IsAwaiterCompleted(awaiter)) {
            try {
              await awaiter.$task;
            } catch { }
          }
          return value + GetAwaiterResult(awaiter) + value2.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ConfiguredArgumentOrder() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async Task<int> F(int y) => await Task.FromResult((x++ * 10) + (x += y)).ConfigureAwait(false);
            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        export async function Run(x) {
          x |= 0;
          const F = y => {
            const value2 = x;
            x = value2 + 1 | 0;
            const value = x + y | 0;
            x = value;
            return value2 * 10 + value | 0;
          };
          return F(0) * 10 + F(2) + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LocalDivide() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async Task<int> F(int y)
            {
                await Task.Yield();
                return y == 0 ? x : x / y;
            }

            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";

        export async function Run(x) {
          x |= 0;
          const F = async y => {
            await 0;
            return y ? DivideInt32(x, y) : x;
          };
          return await F(0) * 10 + await F(2) + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LambdaDivide() => Check(
        """
        public static async Task<int> Run(int x)
        {
            Func<int, Task<int>> F = async y =>
            {
                await Task.Yield();
                return y == 0 ? x : x / y;
            };
            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";

        export async function Run(x) {
          x |= 0;
          const callback = async y => {
            await 0;
            return y ? DivideInt32(x, y) : x;
          };
          return await callback(0) * 10 + await callback(2) + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FinallyDivide() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async Task<int> F(int y)
            {
                try
                {
                    return y == 0 ? x : x / y;
                }
                finally
                {
                    await Task.Yield();
                    x++;
                }
            }

            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, StartAsync, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          x = 0;
          $local$Run$F$0(y) {
            return StartAsync(function*() {
              let value;
              try {
                value = y ? DivideInt32(this.x, y) : this.x;
              } finally {
                yield Yield();
                const x = this.x;
                this.x = x + 1 | 0;
              }
              return value;
            }.call(this), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        export async function Run(x) {
          x |= 0;
          const value2 = new Probe$Closure0_0;
          value2.x = x;
          const awaiter2 = GetAwaiter(value2.$local$Run$F$0(0));
          if (!IsAwaiterCompleted(awaiter2)) {
            try {
              await awaiter2.$task;
            } catch { }
          }
          const value = GetAwaiterResult(awaiter2) * 10 | 0;
          const awaiter = GetAwaiter(value2.$local$Run$F$0(2));
          if (!IsAwaiterCompleted(awaiter)) {
            try {
              await awaiter.$task;
            } catch { }
          }
          return value + GetAwaiterResult(awaiter) + value2.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CatchDivide() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async Task<int> F(int y)
            {
                try
                {
                    return 6 / y;
                }
                catch (DivideByZeroException)
                {
                    await Task.Yield();
                    return y == 0 ? x : x / y;
                }
            }

            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";
        import { GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, StartAsync, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          x = 0;
          $local$Run$F$0(y) {
            return StartAsync(function*() {
              try {
                return DivideInt32(6, y);
              } catch ($caught) {
                if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                  yield Yield();
                  return y ? DivideInt32(this.x, y) : this.x;
                } else
                  throw $caught;
              }
            }.call(this), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        export async function Run(x) {
          x |= 0;
          const value2 = new Probe$Closure0_0;
          value2.x = x;
          const awaiter2 = GetAwaiter(value2.$local$Run$F$0(0));
          if (!IsAwaiterCompleted(awaiter2)) {
            try {
              await awaiter2.$task;
            } catch { }
          }
          const value = GetAwaiterResult(awaiter2) * 10 | 0;
          const awaiter = GetAwaiter(value2.$local$Run$F$0(2));
          if (!IsAwaiterCompleted(awaiter)) {
            try {
              await awaiter.$task;
            } catch { }
          }
          return value + GetAwaiterResult(awaiter) + value2.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ValueTaskDivide() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async ValueTask<int> F(int y)
            {
                await Task.Yield();
                return y == 0 ? x : x / y;
            }

            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";

        export async function Run(x) {
          x |= 0;
          const F = async y => {
            await 0;
            return y ? DivideInt32(x, y) : x;
          };
          return await F(0) * 10 + await F(2) + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ConditionalDivide() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async Task<int> F(int y) => y == 0 ? await Task.FromResult(y == 0 ? x : x / y) : x;
            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, StartAsync } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          x = 0;
          $local$Run$F$0(y) {
            return StartAsync(function*() {
              let result;
              if (y) {
                result = this.x;
              } else {
                result = y ? DivideInt32(this.x, y) : this.x;
              }
              return result;
            }.call(this), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        export async function Run(x) {
          x |= 0;
          const value2 = new Probe$Closure0_0;
          value2.x = x;
          const awaiter2 = GetAwaiter(value2.$local$Run$F$0(0));
          if (!IsAwaiterCompleted(awaiter2)) {
            try {
              await awaiter2.$task;
            } catch { }
          }
          const value = GetAwaiterResult(awaiter2) * 10 | 0;
          const awaiter = GetAwaiter(value2.$local$Run$F$0(2));
          if (!IsAwaiterCompleted(awaiter)) {
            try {
              await awaiter.$task;
            } catch { }
          }
          return value + GetAwaiterResult(awaiter) + value2.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NestedDivide() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async Task<int> F(int y)
            {
                int G() => y == 0 ? x : x / y;
                await Task.Yield();
                return G();
            }

            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { Clone, CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, StartAsync, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          x = 0;
          $local$Run$F$0(y) {
            return StartAsync(function*() {
              let value = new Probe$Closure0_1;
              value.y = y | 0;
              yield Yield();
              return this.$local$Run$G$1(CreateReference(() => value, $v => {
                value = Clone($v, value);
              }));
            }.call(this), "System.Threading.Tasks.Task<System.Int32>");
          }
          $local$Run$G$1(arg1) {
            return arg1.get().y ? DivideInt32(EnsureNotNull(this).x, arg1.get().y) : EnsureNotNull(this).x;
          }
        }

        class Probe$Closure0_1 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_1", "System.ValueType", "System.Object"], Probe$Closure0_1.prototype, Probe$Closure0_1.$copy);
          }
          y = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_1;
            $c.y = $source.y;
            return $c;
          }
        }

        export async function Run(x) {
          x |= 0;
          const value2 = new Probe$Closure0_0;
          value2.x = x;
          const awaiter2 = GetAwaiter(value2.$local$Run$F$0(0));
          if (!IsAwaiterCompleted(awaiter2)) {
            try {
              await awaiter2.$task;
            } catch { }
          }
          const value = GetAwaiterResult(awaiter2) * 10 | 0;
          const awaiter = GetAwaiter(value2.$local$Run$F$0(2));
          if (!IsAwaiterCompleted(awaiter)) {
            try {
              await awaiter.$task;
            } catch { }
          }
          return value + GetAwaiterResult(awaiter) + value2.x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ConfiguredDivide() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async Task<int> F(int y) => await Task.FromResult(y == 0 ? x : x / y).ConfigureAwait(false);
            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";

        export async function Run(x) {
          x |= 0;
          const F = y => y ? DivideInt32(x, y) : x;
          return F(0) * 10 + F(2) + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);
}
