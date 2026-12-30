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
        import { Cancel, CreateSource, DisposeSource, ExceptionToken, GetNone, GetSourceToken, ThrowIfCancellationRequested, TokenEquals } from "./bcl/CancellationTokenModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, IsInstance } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, TaskFromResult } from "./bcl/TaskModule.js";

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $local$cts$2 = null;
          $local$token$3 = GetNone();
          $local$trace$4 = 0;
          $state = 0;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$local$cts$2 = $source.$local$cts$2;
            $c.$local$token$3 = $source.$local$token$3;
            $c.$local$trace$4 = $source.$local$trace$4;
            $c.$state = $source.$state;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let result;
            let result2;
            let total = this.$state;
            try {
              if (total) {
                this.$local$cts$2 = CreateSource();
              }
              try {
                if (total) {
                  this.$local$token$3 = GetSourceToken(this.$local$cts$2);
                  this.$local$trace$4 = 0;
                }
                try {
                  if (total) {
                    if (!((this.x | 0) >= 0)) {
                      Cancel(this.$local$cts$2);
                    }
                    ThrowIfCancellationRequested(this.$local$token$3);
                    result2 = GetAwaiter(TagTask(TaskFromResult(this.x), "System.Threading.Tasks.Task<System.Int32>"));
                    if (!IsAwaiterCompleted(result2)) {
                      const value3 = 0;
                      total = value3;
                      this.$state = value3 | 0;
                      this.$awaiter1 = result2;
                      AwaitAsync(CreateReference(() => this.$builder, $v => {
                        this.$builder = $v;
                      }), CreateReference(() => result2, $v => {
                        result2 = $v;
                      }), this, $sm => $sm.MoveNext());
                      return;
                    }
                  } else {
                    result2 = this.$awaiter1;
                    this.$awaiter1 = null;
                    const value2 = -1;
                    total = value2;
                    this.$state = value2 | 0;
                  }
                  result = GetAwaiterResult(result2);
                } catch ($caught) {
                  if (IsInstance($caught, "System.OperationCanceledException") !== null) {
                    result = TokenEquals(ExceptionToken($caught), this.$local$token$3) ? this.$local$trace$4 + 11 | 0 : -1;
                  } else
                    throw $caught;
                }
              } finally {
                if (!((total | 0) >= 0) && (this.$local$cts$2 ?? null) !== null) {
                  DisposeSource(this.$local$cts$2);
                }
              }
            } catch ($caught) {
              const value = $caught;
              this.$state = -2 | 0;
              this.$local$cts$2 = null;
              this.$local$token$3 = GetNone();
              SetAsyncException(this.$builder, value);
              return;
            }
            this.$state = -2 | 0;
            this.$local$cts$2 = null;
            this.$local$token$3 = GetNone();
            SetAsyncResult(this.$builder, result);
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
          x = x | 0;
          let token;
          const cts = CreateSource();
          try {
            token = GetSourceToken(cts);
            const trace = 0;
            try {
              await 0;
              if (!(x > 0)) {
                Cancel(cts);
              }
              ThrowIfCancellationRequested(token);
              return x;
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
        import { Cancel, CreateSource, DisposeSource, ExceptionToken, GetNone, GetSourceToken, TokenEquals } from "./bcl/CancellationTokenModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, IsInstance } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CancelWithToken, CreateAsyncBuilder, CreateTypedCompletionSource, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, SetResult, SourceTask, StartAsyncBuilder, TagTask } from "./bcl/TaskModule.js";

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $local$cts$2 = null;
          $local$token$3 = GetNone();
          $local$trace$4 = 0;
          $state = 0;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$local$cts$2 = $source.$local$cts$2;
            $c.$local$token$3 = $source.$local$token$3;
            $c.$local$trace$4 = $source.$local$trace$4;
            $c.$state = $source.$state;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let result;
            let result2;
            let total = this.$state;
            try {
              if (total) {
                this.$local$cts$2 = CreateSource();
              }
              try {
                if (total) {
                  this.$local$token$3 = GetSourceToken(this.$local$cts$2);
                  this.$local$trace$4 = 0;
                }
                try {
                  if (total) {
                    const value = CreateTypedCompletionSource("System.Threading.Tasks.TaskCompletionSource<System.Int32>", "System.Int32");
                    if ((this.x | 0) < 0) {
                      Cancel(this.$local$cts$2);
                      CancelWithToken(value, this.$local$token$3);
                    } else {
                      SetResult(value, this.x);
                    }
                    result2 = GetAwaiter(TagTask(SourceTask(value), "System.Threading.Tasks.Task<System.Int32>"));
                    if (!IsAwaiterCompleted(result2)) {
                      const value4 = 0;
                      total = value4;
                      this.$state = value4 | 0;
                      this.$awaiter1 = result2;
                      AwaitAsync(CreateReference(() => this.$builder, $v => {
                        this.$builder = $v;
                      }), CreateReference(() => result2, $v => {
                        result2 = $v;
                      }), this, $sm => $sm.MoveNext());
                      return;
                    }
                  } else {
                    result2 = this.$awaiter1;
                    this.$awaiter1 = null;
                    const value3 = -1;
                    total = value3;
                    this.$state = value3 | 0;
                  }
                  result = GetAwaiterResult(result2);
                } catch ($caught) {
                  if (IsInstance($caught, "System.OperationCanceledException") !== null) {
                    result = TokenEquals(ExceptionToken($caught), this.$local$token$3) ? this.$local$trace$4 + 11 | 0 : -1;
                  } else
                    throw $caught;
                }
              } finally {
                if (!((total | 0) >= 0) && (this.$local$cts$2 ?? null) !== null) {
                  DisposeSource(this.$local$cts$2);
                }
              }
            } catch ($caught) {
              const value2 = $caught;
              this.$state = -2 | 0;
              this.$local$cts$2 = null;
              this.$local$token$3 = GetNone();
              SetAsyncException(this.$builder, value2);
              return;
            }
            this.$state = -2 | 0;
            this.$local$cts$2 = null;
            this.$local$token$3 = GetNone();
            SetAsyncResult(this.$builder, result);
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
        import { Cancel, CreateSource, DisposeSource, ExceptionToken, GetNone, GetSourceToken, TokenEquals } from "./bcl/CancellationTokenModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, IsInstance } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, TaskFromCanceled } from "./bcl/TaskModule.js";

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $local$cts$2 = null;
          $local$token$3 = GetNone();
          $local$trace$4 = 0;
          $state = 0;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$local$cts$2 = $source.$local$cts$2;
            $c.$local$token$3 = $source.$local$token$3;
            $c.$local$trace$4 = $source.$local$trace$4;
            $c.$state = $source.$state;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let result;
            let result2;
            let total = this.$state;
            try {
              if (total) {
                this.$local$cts$2 = CreateSource();
              }
              try {
                if (total) {
                  this.$local$token$3 = GetSourceToken(this.$local$cts$2);
                  this.$local$trace$4 = 0;
                }
                try {
                  $exit1: {
                    $join0: {
                      if (!total) {
                        result2 = this.$awaiter1;
                        this.$awaiter1 = null;
                        const value3 = -1;
                        total = value3;
                        this.$state = value3 | 0;
                        break $join0;
                      }
                      if ((this.x | 0) < 0) {
                        Cancel(this.$local$cts$2);
                        result2 = GetAwaiter(TagTask(TaskFromCanceled(this.$local$token$3), "System.Threading.Tasks.Task<System.Int32>"));
                        if (!IsAwaiterCompleted(result2)) {
                          const value2 = 0;
                          total = value2;
                          this.$state = value2 | 0;
                          this.$awaiter1 = result2;
                          AwaitAsync(CreateReference(() => this.$builder, $v => {
                            this.$builder = $v;
                          }), CreateReference(() => result2, $v => {
                            result2 = $v;
                          }), this, $sm => $sm.MoveNext());
                          return;
                        }
                        break $join0;
                      }
                      result = this.x;
                      break $exit1;
                    }
                    result = GetAwaiterResult(result2);
                  }
                } catch ($caught) {
                  if (IsInstance($caught, "System.OperationCanceledException") !== null) {
                    result = TokenEquals(ExceptionToken($caught), this.$local$token$3) ? this.$local$trace$4 + 11 | 0 : -1;
                  } else
                    throw $caught;
                }
              } finally {
                if (!((total | 0) >= 0) && (this.$local$cts$2 ?? null) !== null) {
                  DisposeSource(this.$local$cts$2);
                }
              }
            } catch ($caught) {
              const value = $caught;
              this.$state = -2 | 0;
              this.$local$cts$2 = null;
              this.$local$token$3 = GetNone();
              SetAsyncException(this.$builder, value);
              return;
            }
            this.$state = -2 | 0;
            this.$local$cts$2 = null;
            this.$local$token$3 = GetNone();
            SetAsyncResult(this.$builder, result);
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
          x = x | 0;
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
          x = x | 0;
          let I_2;
          let token;
          const cts = CreateSource();
          try {
            token = GetSourceToken(cts);
            let trace = 0;
            try {
              try {
                if (!(x >= 0)) {
                  Cancel(cts);
                }
                await 0;
                ThrowIfCancellationRequested(token);
                I_2 = x;
              } finally {
                await 0;
                trace = trace + 1 | 0;
              }
              return I_2;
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
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0() {
            const trace = EnsureNotNull(this).trace;
            EnsureNotNull(this).trace = trace + 7 | 0;
          }
        }

        export async function Run(x) {
          x = x | 0;
          let r;
          let token;
          const I_0 = Probe$Closure0_0.$new();
          const cts = CreateSource();
          try {
            token = GetSourceToken(cts);
            I_0.trace = 0;
            try {
              r = Register(CreateReference(() => token, $v => {
                token = $v;
              }), CreateDelegate(I_0, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/0/void|", "System.Action", 1, 0));
              try {
                if (!(x > 0)) {
                  Cancel(cts);
                }
                await 0;
                return I_0.trace + x | 0;
              } finally {
                DisposeRegistration(r);
              }
            } catch ($caught) {
              if (IsInstance($caught, "System.OperationCanceledException") !== null) {
                return TokenEquals(ExceptionToken($caught), token) ? I_0.trace + 11 | 0 : -1;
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
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0() {
            const trace = EnsureNotNull(this).trace;
            EnsureNotNull(this).trace = trace + 1 | 0;
          }
        }

        export async function Run(x) {
          x = x | 0;
          let V_2;
          let token;
          const I_0 = Probe$Closure0_0.$new();
          const cts = CreateSource();
          try {
            token = GetSourceToken(cts);
            I_0.trace = 0;
            try {
              V_2 = Register(CreateReference(() => token, $v => {
                token = $v;
              }), CreateDelegate(I_0, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/0/void|", "System.Action", 1, 0));
              if (!(x >= 0)) {
                DisposeRegistration(V_2);
              }
              Cancel(cts);
              await 0;
              return I_0.trace;
            } catch ($caught) {
              if (IsInstance($caught, "System.OperationCanceledException") !== null) {
                return TokenEquals(ExceptionToken($caught), token) ? I_0.trace + 11 | 0 : -1;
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
