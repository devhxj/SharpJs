using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax;

public sealed class AsyncTests : SyntaxTest
{
    [Fact]
    public Task CompletedTask() => Check(
        """
        public static async Task<int> Run(int x) => await Task.FromResult(x + 1);
        """,
        """
        import { GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, TagTask, TaskFromResult } from "./bcl/TaskModule.js";

        export async function Run(x) {
          x |= 0;
          const awaiter = GetAwaiter(TagTask(TaskFromResult(x + 1 | 0), "System.Threading.Tasks.Task<System.Int32>"));
          if (!IsAwaiterCompleted(awaiter)) {
            try {
              await awaiter.$task;
            } catch { }
          }
          return GetAwaiterResult(awaiter);
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task YieldThenReturn() => Check(
        """
        public static async Task<int> Run(int x)
        {
            int n = x + 1;
            await Task.Yield();
            return n * 2;
        }
        """,
        """
        export async function Run(x) {
          x |= 0;
          await 0;
          return (x + 1) * 2 | 0;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task MultipleAwaits() => Check(
        """
        public static async Task<int> Run(int x)
        {
            int a = await Task.FromResult(x);
            await Task.Yield();
            return a + await Task.FromResult(x + 1);
        }
        """,
        """
        import { GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, TagTask, TaskFromResult } from "./bcl/TaskModule.js";

        export async function Run(x) {
          x |= 0;
          const awaiter2 = GetAwaiter(TagTask(TaskFromResult(x), "System.Threading.Tasks.Task<System.Int32>"));
          if (!IsAwaiterCompleted(awaiter2)) {
            try {
              await awaiter2.$task;
            } catch { }
          }
          const a = GetAwaiterResult(awaiter2);
          await 0;
          const awaiter = GetAwaiter(TagTask(TaskFromResult(x + 1 | 0), "System.Threading.Tasks.Task<System.Int32>"));
          if (!IsAwaiterCompleted(awaiter)) {
            try {
              await awaiter.$task;
            } catch { }
          }
          return a + GetAwaiterResult(awaiter) | 0;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task ConfigureAwait() => Check(
        """
        public static async Task<int> Run(int x) => await Task.FromResult(x).ConfigureAwait(false);
        """,
        """
        import { ConfigureAwait, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, TagTask, TaskFromResult } from "./bcl/TaskModule.js";

        export async function Run(x) {
          x |= 0;
          const awaiter = GetAwaiter(ConfigureAwait(TagTask(TaskFromResult(x), "System.Threading.Tasks.Task<System.Int32>"), 0));
          if (!IsAwaiterCompleted(awaiter)) {
            try {
              await awaiter.$task;
            } catch { }
          }
          return GetAwaiterResult(awaiter);
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task ValueTask() => Check(
        """
        public static async Task<int> Run(int x) => await new ValueTask<int>(x);
        """,
        """
        import { GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, TaskFromResult } from "./bcl/TaskModule.js";

        export async function Run(x) {
          x |= 0;
          const awaiter = GetAwaiter(TaskFromResult(x));
          if (!IsAwaiterCompleted(awaiter)) {
            try {
              await awaiter.$task;
            } catch { }
          }
          return GetAwaiterResult(awaiter);
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task ConditionalAwait() => Check(
        """
        public static async Task<int> Run(int x) => x < 0 ? await Task.FromResult(-x) : x;
        """,
        """
        import { GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, TagTask, TaskFromResult } from "./bcl/TaskModule.js";

        export async function Run(x) {
          x |= 0;
          let result;
          if (x < 0) {
            const awaiter = GetAwaiter(TagTask(TaskFromResult(-x | 0), "System.Threading.Tasks.Task<System.Int32>"));
            if (!IsAwaiterCompleted(awaiter)) {
              try {
                await awaiter.$task;
              } catch { }
            }
            result = GetAwaiterResult(awaiter);
          } else {
            result = x;
          }
          return result;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task LoopWithAwait() => Check(
        """
        public static async Task<int> Run(int x)
        {
            int n = 0;
            for (int i = 0; i < x; i++)
                n += await Task.FromResult(i);
            return n;
        }
        """,
        """
        import { GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, TagTask, TaskFromResult } from "./bcl/TaskModule.js";

        export async function Run(x) {
          x |= 0;
          let total = 0;
          for (let i = 0; i < x; i++) {
            const awaiter = GetAwaiter(TagTask(TaskFromResult(i), "System.Threading.Tasks.Task<System.Int32>"));
            if (!IsAwaiterCompleted(awaiter)) {
              try {
                await awaiter.$task;
              } catch { }
            }
            total = total + GetAwaiterResult(awaiter) | 0;
          }
          return total;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task FaultedTask() => Check(
        """
        public static async Task<int> Run(int x)
        {
            try
            {
                return await Task.FromException<int>(new InvalidOperationException());
            }
            catch (InvalidOperationException)
            {
                return x + 3;
            }
        }
        """,
        """
        import { CreateException } from "./bcl/ExceptionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";
        import { GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, TagTask, TaskFromException } from "./bcl/TaskModule.js";

        export async function Run(x) {
          x |= 0;
          try {
            const awaiter = GetAwaiter(TagTask(TaskFromException(CreateException(["System.InvalidOperationException", "System.SystemException", "System.Exception", "System.Object"], "Operation is not valid due to the current state of the object.", null, null)), "System.Threading.Tasks.Task<System.Int32>"));
            if (!IsAwaiterCompleted(awaiter)) {
              try {
                await awaiter.$task;
              } catch { }
            }
            return GetAwaiterResult(awaiter);
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              return x + 3 | 0;
            } else
              throw $caught;
          }
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task AwaitInCatch() => Check(
        """
        public static async Task<int> Run(int x)
        {
            try
            {
                if (x < 0)
                    throw new Exception();
                return x;
            }
            catch
            {
                return await Task.FromResult(5);
            }
        }
        """,
        """
        import { CreateException } from "./bcl/ExceptionModule.js";
        import { GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, TagTask, TaskFromResult } from "./bcl/TaskModule.js";

        export async function Run(x) {
          x |= 0;
          try {
            if (x < 0) {
              throw CreateException(["System.Exception", "System.Object"], "Exception of type 'System.Exception' was thrown.", null, null);
            } else {
              return x;
            }
          } catch ($caught) {
            const awaiter = GetAwaiter(TagTask(TaskFromResult(5), "System.Threading.Tasks.Task<System.Int32>"));
            if (!IsAwaiterCompleted(awaiter)) {
              try {
                await awaiter.$task;
              } catch { }
            }
            return GetAwaiterResult(awaiter);
          }
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task AwaitInFinally() => Check(
        """
        public static async Task<int> Run(int x)
        {
            int n = x;
            try
            {
                n++;
            }
            finally
            {
                n += await Task.FromResult(3);
            }

            return n;
        }
        """,
        """
        import { GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, TagTask, TaskFromResult } from "./bcl/TaskModule.js";

        export async function Run(x) {
          x |= 0;
          let value;
          let total = x;
          try {
            total = total + 1 | 0;
          } finally {
            const awaiter = GetAwaiter(TagTask(TaskFromResult(3), "System.Threading.Tasks.Task<System.Int32>"));
            if (!IsAwaiterCompleted(awaiter)) {
              try {
                await awaiter.$task;
              } catch { }
            }
            value = total + GetAwaiterResult(awaiter) | 0;
          }
          return value;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task AsyncLambda() => Check(
        """
        public static async Task<int> Run(int x)
        {
            Func<int, Task<int>> f = async n =>
            {
                await Task.Yield();
                return n + x;
            };
            return await f(3);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          $lambda$Run$0(n) {
            let value = new _3C_3CRun_3Eb__0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.n = n | 0;
            value.$state = -1;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        class _3C_3CRun_3Eb__0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>b__0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eb__0_3Ed.prototype, _3C_3CRun_3Eb__0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          n = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eb__0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c.n = $source.n;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              if (value) {
                result = GetAwaiter(Yield());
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
                this.$state = -1;
              }
              GetAwaiterResult(result);
              value3 = this.n + EnsureNotNull(value2).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2;
            SetAsyncResult(this.$builder, value3);
          }
        }

        export async function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          const awaiter = GetAwaiter(value.$lambda$Run$0(3));
          if (!IsAwaiterCompleted(awaiter)) {
            try {
              await awaiter.$task;
            } catch { }
          }
          return GetAwaiterResult(awaiter);
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task AsyncLocalFunction() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async Task<int> Get()
            {
                await Task.Yield();
                return x;
            }

            return await Get() + 1;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          $local$Run$Get$0() {
            let value = new _3C_3CRun_3Eg__Get_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.$state = -1;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        class _3C_3CRun_3Eg__Get_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__Get|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__Get_7C0_3Ed.prototype, _3C_3CRun_3Eg__Get_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__Get_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            return $c;
          }
          MoveNext() {
            let x;
            let result;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              if (value) {
                result = GetAwaiter(Yield());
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
                this.$state = -1;
              }
              GetAwaiterResult(result);
              x = EnsureNotNull(value2).x;
            } catch ($caught) {
              const value3 = $caught;
              this.$state = -2;
              SetAsyncException(this.$builder, value3);
              return;
            }
            this.$state = -2;
            SetAsyncResult(this.$builder, x);
          }
        }

        export async function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          const awaiter = GetAwaiter(value.$local$Run$Get$0());
          if (!IsAwaiterCompleted(awaiter)) {
            try {
              await awaiter.$task;
            } catch { }
          }
          return GetAwaiterResult(awaiter) + 1 | 0;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task AwaitUsing() => Check(
        """
        static int n;

        sealed class D : IAsyncDisposable
        {
            public ValueTask DisposeAsync()
            {
                n++;
                return default;
            }
        }

        public static async Task<int> Run(int x)
        {
            n = x;
            await using (var d = new D())
            {
                n *= 2;
            }

            return n;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateCompletedTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted } from "./bcl/TaskModule.js";

        class D {
          constructor() {
            RegisterType(this, ["Probe/D", "System.IAsyncDisposable", "System.Object"], D.prototype, null);
          }
          DisposeAsync() {
            n = n + 1 | 0;
            return CreateCompletedTask();
          }
        }

        let n = 0;

        export async function Run(x) {
          x |= 0;
          n = x;
          const d = new D;
          try {
            n = n * 2 | 0;
          } finally {
            if (d !== null) {
              const awaiter = GetAwaiter(d.DisposeAsync());
              if (!IsAwaiterCompleted(awaiter)) {
                try {
                  await awaiter.$task;
                } catch { }
              }
              GetAwaiterResult(awaiter);
            }
          }
          return n;
        }

        """u8,
        [-3, 0, 1, 4]);
}
