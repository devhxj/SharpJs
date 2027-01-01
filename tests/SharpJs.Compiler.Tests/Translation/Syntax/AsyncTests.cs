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
        export async function Run(x) {
          x |= 0;
          return x + 1 | 0;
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
        export async function Run(x) {
          x |= 0;
          await 0;
          return x + (x + 1) | 0;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task ConfigureAwait() => Check(
        """
        public static async Task<int> Run(int x) => await Task.FromResult(x).ConfigureAwait(false);
        """,
        """
        export async function Run(x) {
          x |= 0;
          return x;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task ValueTask() => Check(
        """
        public static async Task<int> Run(int x) => await new ValueTask<int>(x);
        """,
        """
        export async function Run(x) {
          x |= 0;
          return x;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task ConditionalAwait() => Check(
        """
        public static async Task<int> Run(int x) => x < 0 ? await Task.FromResult(-x) : x;
        """,
        """
        export async function Run(x) {
          x |= 0;
          return x < 0 ? -x | 0 : x;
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
        export async function Run(x) {
          x |= 0;
          let total = 0;
          for (let i = 0; i < x; i++) {
            total = total + i | 0;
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

        export async function Run(x) {
          x |= 0;
          try {
            if (x < 0) {
              throw CreateException(["System.Exception", "System.Object"], "Exception of type 'System.Exception' was thrown.", null, null);
            } else {
              return x;
            }
          } catch ($caught) {
            return 5;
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
        export async function Run(x) {
          x |= 0;
          let value;
          let total = x;
          try {
            total = total + 1 | 0;
          } finally {
            value = total + 3 | 0;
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
        export async function Run(x) {
          x |= 0;
          return await (async n => {
            await 0;
            return n + x | 0;
          })(3);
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
        export async function Run(x) {
          x |= 0;
          return await (async () => {
            await 0;
            return x;
          })() + 1 | 0;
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
