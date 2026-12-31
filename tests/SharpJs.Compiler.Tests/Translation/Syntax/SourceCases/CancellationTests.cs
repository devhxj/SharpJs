using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax.SourceCases;

public sealed class CancellationTests : SyntaxTest
{
    [Fact]
    public Task BeforeAwait() => Check(
        """
        public static async Task<int> Run(int x)
        {
            using var cts = new System.Threading.CancellationTokenSource();
            var token = cts.Token;
            int trace = 0;
            try
            {
                if (x < 0)
                    cts.Cancel();
                token.ThrowIfCancellationRequested();
                return await Task.FromResult(x);
            }
            catch (OperationCanceledException e)
            {
                return e.CancellationToken == token ? trace + 11 : -1;
            }
        }
        """,
        """
        import { Cancel, CreateSource, DisposeSource, ExceptionToken, GetSourceToken, ThrowIfCancellationRequested, TokenEquals } from "./bcl/CancellationTokenModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";
        import { GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, TagTask, TaskFromResult } from "./bcl/TaskModule.js";

        export async function Run(x) {
          x |= 0;
          const cts = CreateSource();
          try {
            const token = GetSourceToken(cts);
            const trace = 0;
            try {
              if (x < 0) {
                Cancel(cts);
              }
              ThrowIfCancellationRequested(token);
              const awaiter = GetAwaiter(TagTask(TaskFromResult(x), "System.Threading.Tasks.Task<System.Int32>"));
              if (!IsAwaiterCompleted(awaiter)) {
                try {
                  await awaiter.$task;
                } catch { }
              }
              return GetAwaiterResult(awaiter);
            } catch ($caught) {
              if (IsInstance($caught, "System.OperationCanceledException") !== null) {
                return TokenEquals(ExceptionToken($caught), token) ? trace + 11 : -1;
              } else
                throw $caught;
            }
          } finally {
            if ((cts ?? null) !== null) {
              DisposeSource(cts);
            }
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AfterAwait() => Check(
        """
        public static async Task<int> Run(int x)
        {
            using var cts = new System.Threading.CancellationTokenSource();
            var token = cts.Token;
            int trace = 0;
            try
            {
                await Task.Yield();
                if (x <= 0)
                    cts.Cancel();
                token.ThrowIfCancellationRequested();
                return x;
            }
            catch (OperationCanceledException e)
            {
                return e.CancellationToken == token ? trace + 11 : -1;
            }
        }
        """,
        """
        import { Cancel, CreateSource, DisposeSource, ExceptionToken, GetSourceToken, ThrowIfCancellationRequested, TokenEquals } from "./bcl/CancellationTokenModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export async function Run(x) {
          x |= 0;
          const cts = CreateSource();
          try {
            const token = GetSourceToken(cts);
            const trace = 0;
            try {
              await 0;
              if (x <= 0) {
                Cancel(cts);
              }
              ThrowIfCancellationRequested(token);
              return x;
            } catch ($caught) {
              if (IsInstance($caught, "System.OperationCanceledException") !== null) {
                return TokenEquals(ExceptionToken($caught), token) ? trace + 11 : -1;
              } else
                throw $caught;
            }
          } finally {
            if ((cts ?? null) !== null) {
              DisposeSource(cts);
            }
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CancelTask() => Check(
        """
        public static async Task<int> Run(int x)
        {
            using var cts = new System.Threading.CancellationTokenSource();
            var token = cts.Token;
            int trace = 0;
            try
            {
                var source = new TaskCompletionSource<int>();
                if (x < 0)
                {
                    cts.Cancel();
                    source.SetCanceled(token);
                }
                else
                    source.SetResult(x);
                return await source.Task;
            }
            catch (OperationCanceledException e)
            {
                return e.CancellationToken == token ? trace + 11 : -1;
            }
        }
        """,
        """
        import { Cancel, CreateSource, DisposeSource, ExceptionToken, GetSourceToken, TokenEquals } from "./bcl/CancellationTokenModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";
        import { CancelWithToken, CreateTypedCompletionSource, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetResult, SourceTask, TagTask } from "./bcl/TaskModule.js";

        export async function Run(x) {
          x |= 0;
          const cts = CreateSource();
          try {
            const token = GetSourceToken(cts);
            const trace = 0;
            try {
              const value = CreateTypedCompletionSource("System.Threading.Tasks.TaskCompletionSource<System.Int32>", "System.Int32");
              if (x < 0) {
                Cancel(cts);
                CancelWithToken(value, token);
              } else {
                SetResult(value, x);
              }
              const awaiter = GetAwaiter(TagTask(SourceTask(value), "System.Threading.Tasks.Task<System.Int32>"));
              if (!IsAwaiterCompleted(awaiter)) {
                try {
                  await awaiter.$task;
                } catch { }
              }
              return GetAwaiterResult(awaiter);
            } catch ($caught) {
              if (IsInstance($caught, "System.OperationCanceledException") !== null) {
                return TokenEquals(ExceptionToken($caught), token) ? trace + 11 : -1;
              } else
                throw $caught;
            }
          } finally {
            if ((cts ?? null) !== null) {
              DisposeSource(cts);
            }
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AwaitCanceled() => Check(
        """
        public static async Task<int> Run(int x)
        {
            using var cts = new System.Threading.CancellationTokenSource();
            var token = cts.Token;
            int trace = 0;
            try
            {
                if (x >= 0)
                    return x;
                cts.Cancel();
                return await Task.FromCanceled<int>(token);
            }
            catch (OperationCanceledException e)
            {
                return e.CancellationToken == token ? trace + 11 : -1;
            }
        }
        """,
        """
        import { Cancel, CreateSource, DisposeSource, ExceptionToken, GetSourceToken, TokenEquals } from "./bcl/CancellationTokenModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";
        import { GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, TagTask, TaskFromCanceled } from "./bcl/TaskModule.js";

        export async function Run(x) {
          x |= 0;
          const cts = CreateSource();
          try {
            const token = GetSourceToken(cts);
            const trace = 0;
            try {
              if (x >= 0) {
                return x;
              }
              Cancel(cts);
              const awaiter = GetAwaiter(TagTask(TaskFromCanceled(token), "System.Threading.Tasks.Task<System.Int32>"));
              if (!IsAwaiterCompleted(awaiter)) {
                try {
                  await awaiter.$task;
                } catch { }
              }
              return GetAwaiterResult(awaiter);
            } catch ($caught) {
              if (IsInstance($caught, "System.OperationCanceledException") !== null) {
                return TokenEquals(ExceptionToken($caught), token) ? trace + 11 : -1;
              } else
                throw $caught;
            }
          } finally {
            if ((cts ?? null) !== null) {
              DisposeSource(cts);
            }
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task Linked() => Check(
        """
        public static async Task<int> Run(int x)
        {
            using var cts = new System.Threading.CancellationTokenSource();
            var token = cts.Token;
            int trace = 0;
            try
            {
                using var linked = System.Threading.CancellationTokenSource.CreateLinkedTokenSource(token);
                if (x == 0)
                    cts.Cancel();
                await Task.Yield();
                return linked.IsCancellationRequested ? 7 : x;
            }
            catch (OperationCanceledException e)
            {
                return e.CancellationToken == token ? trace + 11 : -1;
            }
        }
        """,
        """
        import { Cancel, CreateSource, DisposeSource, ExceptionToken, GetSourceToken, IsSourceCancellationRequested, LinkToken, TokenEquals } from "./bcl/CancellationTokenModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export async function Run(x) {
          x |= 0;
          const cts = CreateSource();
          try {
            const token = GetSourceToken(cts);
            const trace = 0;
            try {
              const linked = LinkToken(token);
              try {
                if (!x) {
                  Cancel(cts);
                }
                await 0;
                return IsSourceCancellationRequested(linked) ? 7 : x;
              } finally {
                if ((linked ?? null) !== null) {
                  DisposeSource(linked);
                }
              }
            } catch ($caught) {
              if (IsInstance($caught, "System.OperationCanceledException") !== null) {
                return TokenEquals(ExceptionToken($caught), token) ? trace + 11 : -1;
              } else
                throw $caught;
            }
          } finally {
            if ((cts ?? null) !== null) {
              DisposeSource(cts);
            }
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task Cleanup() => Check(
        """
        public static async Task<int> Run(int x)
        {
            using var cts = new System.Threading.CancellationTokenSource();
            var token = cts.Token;
            int trace = 0;
            try
            {
                try
                {
                    if (x < 0)
                        cts.Cancel();
                    await Task.Yield();
                    token.ThrowIfCancellationRequested();
                    return x;
                }
                finally
                {
                    await Task.Yield();
                    trace++;
                }
            }
            catch (OperationCanceledException e)
            {
                return e.CancellationToken == token ? trace + 11 : -1;
            }
        }
        """,
        """
        import { Cancel, CreateSource, DisposeSource, ExceptionToken, GetSourceToken, ThrowIfCancellationRequested, TokenEquals } from "./bcl/CancellationTokenModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export async function Run(x) {
          x |= 0;
          let value;
          const cts = CreateSource();
          try {
            const token = GetSourceToken(cts);
            let trace = 0;
            try {
              try {
                if (x < 0) {
                  Cancel(cts);
                }
                await 0;
                ThrowIfCancellationRequested(token);
                value = x;
              } finally {
                await 0;
                trace = trace + 1 | 0;
              }
              return value;
            } catch ($caught) {
              if (IsInstance($caught, "System.OperationCanceledException") !== null) {
                return TokenEquals(ExceptionToken($caught), token) ? trace + 11 | 0 : -1;
              } else
                throw $caught;
            }
          } finally {
            if ((cts ?? null) !== null) {
              DisposeSource(cts);
            }
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task Registration() => Check(
        """
        public static async Task<int> Run(int x)
        {
            using var cts = new System.Threading.CancellationTokenSource();
            var token = cts.Token;
            int trace = 0;
            try
            {
                using var r = token.Register(() => trace += 7);
                if (x <= 0)
                    cts.Cancel();
                await Task.Yield();
                return trace + x;
            }
            catch (OperationCanceledException e)
            {
                return e.CancellationToken == token ? trace + 11 : -1;
            }
        }
        """,
        """
        import { Cancel, CreateSource, DisposeRegistration, DisposeSource, ExceptionToken, GetSourceToken, Register, TokenEquals } from "./bcl/CancellationTokenModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          trace = 0;
          $lambda$Run$0() {
            const trace = EnsureNotNull(this).trace;
            EnsureNotNull(this).trace = trace + 7 | 0;
          }
        }

        export async function Run(x) {
          x |= 0;
          let token;
          const value = new Probe$Closure0_0;
          const cts = CreateSource();
          try {
            token = GetSourceToken(cts);
            value.trace = 0;
            try {
              const r = Register(CreateReference(() => token, $v => {
                token = $v;
              }), CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/0/void|", "System.Action", 1, 0));
              try {
                if (x <= 0) {
                  Cancel(cts);
                }
                await 0;
                return value.trace + x | 0;
              } finally {
                DisposeRegistration(r);
              }
            } catch ($caught) {
              if (IsInstance($caught, "System.OperationCanceledException") !== null) {
                return TokenEquals(ExceptionToken($caught), token) ? value.trace + 11 | 0 : -1;
              } else
                throw $caught;
            }
          } finally {
            if ((cts ?? null) !== null) {
              DisposeSource(cts);
            }
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task Unregister() => Check(
        """
        public static async Task<int> Run(int x)
        {
            using var cts = new System.Threading.CancellationTokenSource();
            var token = cts.Token;
            int trace = 0;
            try
            {
                var r = token.Register(() => trace++);
                if (x < 0)
                    r.Dispose();
                cts.Cancel();
                await Task.Yield();
                return trace;
            }
            catch (OperationCanceledException e)
            {
                return e.CancellationToken == token ? trace + 11 : -1;
            }
        }
        """,
        """
        import { Cancel, CreateSource, DisposeRegistration, DisposeSource, ExceptionToken, GetSourceToken, Register, TokenEquals } from "./bcl/CancellationTokenModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          trace = 0;
          $lambda$Run$0() {
            const trace = EnsureNotNull(this).trace;
            EnsureNotNull(this).trace = trace + 1 | 0;
          }
        }

        export async function Run(x) {
          x |= 0;
          let token;
          const value2 = new Probe$Closure0_0;
          const cts = CreateSource();
          try {
            token = GetSourceToken(cts);
            value2.trace = 0;
            try {
              const value = Register(CreateReference(() => token, $v => {
                token = $v;
              }), CreateDelegate(value2, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/0/void|", "System.Action", 1, 0));
              if (x < 0) {
                DisposeRegistration(value);
              }
              Cancel(cts);
              await 0;
              return value2.trace;
            } catch ($caught) {
              if (IsInstance($caught, "System.OperationCanceledException") !== null) {
                return TokenEquals(ExceptionToken($caught), token) ? value2.trace + 11 | 0 : -1;
              } else
                throw $caught;
            }
          } finally {
            if ((cts ?? null) !== null) {
              DisposeSource(cts);
            }
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);
}
