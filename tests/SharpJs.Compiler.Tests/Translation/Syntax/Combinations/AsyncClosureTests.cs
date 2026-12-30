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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let value4;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              if (value) {
                value4 = Yield();
                result = GetAwaiter(value4);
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
              value3 = EnsureNotNull(value2).x + this.y | 0;
            } catch ($caught) {
              const value5 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value5);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0));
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0(y) {
            let value = new _3C_3CRun_3Eb__0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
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
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eb__0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let value4;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              if (value) {
                value4 = Yield();
                result = GetAwaiter(value4);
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
              value3 = EnsureNotNull(value2).x + this.y | 0;
            } catch ($caught) {
              const value5 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value5);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $local$F$2 = null;
          $state = 0;
          _3C_3E7__wrap2 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$local$F$2 = $source.$local$F$2;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap2 = $source._3C_3E7__wrap2;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  this.$local$F$2 = CreateDelegate(this._3C_3E8__1, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/System.Threading.Tasks.Task`1<int32><int32>|", "System.Func<System.Int32, System.Threading.Tasks.Task<System.Int32>>", 2, 1);
                  result = GetAwaiter(EnsureNotNull(this.$local$F$2)(0));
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
                this._3C_3E7__wrap2 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this.$local$F$2)(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap2 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              this.$local$F$2 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
            this.$local$F$2 = null;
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
        import { ExceptionCapture, ExceptionDispatchThrow } from "./bcl/ExceptionModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          _3C_3E7__wrap1 = null;
          _3C_3E7__wrap2 = 0;
          _3C_3E7__wrap3 = 0;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E7__wrap2 = $source._3C_3E7__wrap2;
            $c._3C_3E7__wrap3 = $source._3C_3E7__wrap3;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let value4;
            let value7;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              if (value) {
                this._3C_3E7__wrap1 = null;
                this._3C_3E7__wrap2 = 0;
                try {
                  this._3C_3E7__wrap3 = EnsureNotNull(value2).x + this.y | 0;
                  this._3C_3E7__wrap2 = 1;
                } catch ($caught) {
                  this._3C_3E7__wrap1 = $caught;
                }
                value4 = Yield();
                result = GetAwaiter(value4);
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
              const x = EnsureNotNull(value2).x;
              EnsureNotNull(value2).x = x + 1 | 0;
              const value6 = this._3C_3E7__wrap1;
              if ((value6 ?? null) !== null) {
                ExceptionDispatchThrow(ExceptionCapture(IsInstance(value6, "System.Exception") ?? (value7 = EnsureNotNull(value6), (() => {
                  throw value7;
                })())));
              }
              if ((this._3C_3E7__wrap2 | 0) !== 1) {
                this._3C_3E7__wrap1 = null;
                throw EnsureNotNull(null);
              }
              value3 = this._3C_3E7__wrap3;
            } catch ($caught) {
              const value5 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value5);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0));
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { CreateReference, EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let result;
            let result2;
            let value3;
            let value5;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              $exit2: {
                $join1: {
                  $join0: {
                    if (!value) {
                      result2 = this.$awaiter1;
                      this.$awaiter1 = null;
                      this.$state = -1 | 0;
                      break $join1;
                    }
                    try {
                      result = DivideInt32(6, this.y);
                    } catch ($caught) {
                      if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                        value5 = 1;
                        break $join0;
                      } else
                        throw $caught;
                    }
                    break $exit2;
                  }
                  if (value5 === 1) {
                    value3 = Yield();
                    result2 = GetAwaiter(value3);
                    if (!IsAwaiterCompleted(result2)) {
                      this.$state = 0;
                      this.$awaiter1 = result2;
                      AwaitAsync(CreateReference(() => this.$builder, $v => {
                        this.$builder = $v;
                      }), CreateReference(() => result2, $v => {
                        result2 = $v;
                      }), this, $sm => $sm.MoveNext());
                      return;
                    }
                    break $join1;
                  }
                  throw EnsureNotNull(null);
                }
                GetAwaiterResult(result2);
                result = EnsureNotNull(value2).x + this.y | 0;
              }
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, result);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0));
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return GetAsyncTask(value.$builder);
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let value4;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              if (value) {
                value4 = Yield();
                result = GetAwaiter(value4);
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
              value3 = EnsureNotNull(value2).x + this.y | 0;
            } catch ($caught) {
              const value5 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value5);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            let result2;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result2 = EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0);
                  result = GetAwaiter(result2);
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result2 = EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2);
                result = GetAwaiter(result2);
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, TaskFromResult } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let result2;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              $join0: {
                if (value) {
                  if (this.y) {
                    result = EnsureNotNull(value2).x;
                    break $join0;
                  }
                  result2 = GetAwaiter(TagTask(TaskFromResult(EnsureNotNull(value2).x + this.y | 0), "System.Threading.Tasks.Task<System.Int32>"));
                  if (!IsAwaiterCompleted(result2)) {
                    this.$state = 0;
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
                  this.$state = -1 | 0;
                }
                result = GetAwaiterResult(result2);
              }
              value3 = result;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0));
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
          }
          $local$Run$G$1(arg1) {
            return EnsureNotNull(this).x + arg1.get().y | 0;
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          _3C_3E8__1 = new Probe$Closure0_1;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c._3C_3E8__1 = Clone($source._3C_3E8__1, $c._3C_3E8__1);
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let value4;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              if (value) {
                this._3C_3E8__1.y = this.y | 0;
                value4 = Yield();
                result = GetAwaiter(value4);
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
              value3 = Probe$Closure0_0.prototype.$local$Run$G$1.call(value2, CreateReference(() => this._3C_3E8__1, $v => {
                this._3C_3E8__1 = Clone($v, this._3C_3E8__1);
              }));
            } catch ($caught) {
              const value5 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value5);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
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

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0));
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, ConfigureAwait, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, TaskFromResult } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let value4;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              if (value) {
                value4 = ConfigureAwait(TagTask(TaskFromResult(EnsureNotNull(value2).x + this.y | 0), "System.Threading.Tasks.Task<System.Int32>"), 0);
                result = GetAwaiter(value4);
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
              value3 = GetAwaiterResult(result);
            } catch ($caught) {
              const value5 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value5);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0));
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let value4;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              if (value) {
                value4 = Yield();
                result = GetAwaiter(value4);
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
              const x = EnsureNotNull(value2).x;
              EnsureNotNull(value2).x = x + 1 | 0;
              value3 = x + this.y | 0;
            } catch ($caught) {
              const value5 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value5);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0));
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0(y) {
            let value = new _3C_3CRun_3Eb__0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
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
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eb__0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let value4;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              if (value) {
                value4 = Yield();
                result = GetAwaiter(value4);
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
              const x = EnsureNotNull(value2).x;
              EnsureNotNull(value2).x = x + 1 | 0;
              value3 = x + this.y | 0;
            } catch ($caught) {
              const value5 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value5);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $local$F$2 = null;
          $state = 0;
          _3C_3E7__wrap2 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$local$F$2 = $source.$local$F$2;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap2 = $source._3C_3E7__wrap2;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  this.$local$F$2 = CreateDelegate(this._3C_3E8__1, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/System.Threading.Tasks.Task`1<int32><int32>|", "System.Func<System.Int32, System.Threading.Tasks.Task<System.Int32>>", 2, 1);
                  result = GetAwaiter(EnsureNotNull(this.$local$F$2)(0));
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
                this._3C_3E7__wrap2 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this.$local$F$2)(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap2 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              this.$local$F$2 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
            this.$local$F$2 = null;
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
        import { ExceptionCapture, ExceptionDispatchThrow } from "./bcl/ExceptionModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          _3C_3E7__wrap1 = null;
          _3C_3E7__wrap2 = 0;
          _3C_3E7__wrap3 = 0;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E7__wrap2 = $source._3C_3E7__wrap2;
            $c._3C_3E7__wrap3 = $source._3C_3E7__wrap3;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let value4;
            let value7;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              if (value) {
                this._3C_3E7__wrap1 = null;
                this._3C_3E7__wrap2 = 0;
                try {
                  const x2 = EnsureNotNull(value2).x;
                  EnsureNotNull(value2).x = x2 + 1 | 0;
                  const value8 = x2 + this.y | 0;
                  this._3C_3E7__wrap3 = value8 | 0;
                  this._3C_3E7__wrap2 = 1;
                } catch ($caught) {
                  this._3C_3E7__wrap1 = $caught;
                }
                value4 = Yield();
                result = GetAwaiter(value4);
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
              const x = EnsureNotNull(value2).x;
              EnsureNotNull(value2).x = x + 1 | 0;
              const value6 = this._3C_3E7__wrap1;
              if ((value6 ?? null) !== null) {
                ExceptionDispatchThrow(ExceptionCapture(IsInstance(value6, "System.Exception") ?? (value7 = EnsureNotNull(value6), (() => {
                  throw value7;
                })())));
              }
              if ((this._3C_3E7__wrap2 | 0) !== 1) {
                this._3C_3E7__wrap1 = null;
                throw EnsureNotNull(null);
              }
              value3 = this._3C_3E7__wrap3;
            } catch ($caught) {
              const value5 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value5);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0));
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { CreateReference, EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let result;
            let result2;
            let value3;
            let value5;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              $exit2: {
                $join1: {
                  $join0: {
                    if (!value) {
                      result2 = this.$awaiter1;
                      this.$awaiter1 = null;
                      this.$state = -1 | 0;
                      break $join1;
                    }
                    try {
                      result = DivideInt32(6, this.y);
                    } catch ($caught) {
                      if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                        value5 = 1;
                        break $join0;
                      } else
                        throw $caught;
                    }
                    break $exit2;
                  }
                  if (value5 === 1) {
                    value3 = Yield();
                    result2 = GetAwaiter(value3);
                    if (!IsAwaiterCompleted(result2)) {
                      this.$state = 0;
                      this.$awaiter1 = result2;
                      AwaitAsync(CreateReference(() => this.$builder, $v => {
                        this.$builder = $v;
                      }), CreateReference(() => result2, $v => {
                        result2 = $v;
                      }), this, $sm => $sm.MoveNext());
                      return;
                    }
                    break $join1;
                  }
                  throw EnsureNotNull(null);
                }
                GetAwaiterResult(result2);
                const x = EnsureNotNull(value2).x;
                EnsureNotNull(value2).x = x + 1 | 0;
                result = x + this.y | 0;
              }
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, result);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0));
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return GetAsyncTask(value.$builder);
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let value4;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              if (value) {
                value4 = Yield();
                result = GetAwaiter(value4);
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
              const x = EnsureNotNull(value2).x;
              EnsureNotNull(value2).x = x + 1 | 0;
              value3 = x + this.y | 0;
            } catch ($caught) {
              const value5 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value5);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            let result2;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result2 = EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0);
                  result = GetAwaiter(result2);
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result2 = EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2);
                result = GetAwaiter(result2);
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, TaskFromResult } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let result2;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              $join0: {
                if (value) {
                  if (this.y) {
                    result = EnsureNotNull(value2).x;
                    break $join0;
                  }
                  const x = EnsureNotNull(value2).x;
                  EnsureNotNull(value2).x = x + 1 | 0;
                  result2 = GetAwaiter(TagTask(TaskFromResult(x + this.y | 0), "System.Threading.Tasks.Task<System.Int32>"));
                  if (!IsAwaiterCompleted(result2)) {
                    this.$state = 0;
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
                  this.$state = -1 | 0;
                }
                result = GetAwaiterResult(result2);
              }
              value3 = result;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0));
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
          }
          $local$Run$G$1(arg1) {
            const x = EnsureNotNull(this).x;
            EnsureNotNull(this).x = x + 1 | 0;
            return x + arg1.get().y | 0;
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          _3C_3E8__1 = new Probe$Closure0_1;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c._3C_3E8__1 = Clone($source._3C_3E8__1, $c._3C_3E8__1);
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let value4;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              if (value) {
                this._3C_3E8__1.y = this.y | 0;
                value4 = Yield();
                result = GetAwaiter(value4);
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
              value3 = Probe$Closure0_0.prototype.$local$Run$G$1.call(value2, CreateReference(() => this._3C_3E8__1, $v => {
                this._3C_3E8__1 = Clone($v, this._3C_3E8__1);
              }));
            } catch ($caught) {
              const value5 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value5);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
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

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0));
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, ConfigureAwait, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, TaskFromResult } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let value4;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              if (value) {
                const x = EnsureNotNull(value2).x;
                EnsureNotNull(value2).x = x + 1 | 0;
                value4 = ConfigureAwait(TagTask(TaskFromResult(x + this.y | 0), "System.Threading.Tasks.Task<System.Int32>"), 0);
                result = GetAwaiter(value4);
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
              value3 = GetAwaiterResult(result);
            } catch ($caught) {
              const value5 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value5);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0));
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
    public Task LocalMultiply() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async Task<int> F(int y)
            {
                await Task.Yield();
                return x *= y;
            }

            int first = await F(0);
            return first * 10 + await F(2) + x;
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
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let value4;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              if (value) {
                value4 = Yield();
                result = GetAwaiter(value4);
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
              const value7 = Math.imul(EnsureNotNull(value2).x, this.y);
              const value5 = value7;
              EnsureNotNull(value2).x = value7 | 0;
              value3 = value5;
            } catch ($caught) {
              const value6 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value6);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0));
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
    public Task LambdaMultiply() => Check(
        """
        public static async Task<int> Run(int x)
        {
            Func<int, Task<int>> F = async y =>
            {
                await Task.Yield();
                return x *= y;
            };
            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0(y) {
            let value = new _3C_3CRun_3Eb__0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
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
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eb__0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let value4;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              if (value) {
                value4 = Yield();
                result = GetAwaiter(value4);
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
              const value7 = Math.imul(EnsureNotNull(value2).x, this.y);
              const value5 = value7;
              EnsureNotNull(value2).x = value7 | 0;
              value3 = value5;
            } catch ($caught) {
              const value6 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value6);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $local$F$2 = null;
          $state = 0;
          _3C_3E7__wrap2 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$local$F$2 = $source.$local$F$2;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap2 = $source._3C_3E7__wrap2;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  this.$local$F$2 = CreateDelegate(this._3C_3E8__1, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/System.Threading.Tasks.Task`1<int32><int32>|", "System.Func<System.Int32, System.Threading.Tasks.Task<System.Int32>>", 2, 1);
                  result = GetAwaiter(EnsureNotNull(this.$local$F$2)(0));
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
                this._3C_3E7__wrap2 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this.$local$F$2)(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap2 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              this.$local$F$2 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
            this.$local$F$2 = null;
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

            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        import { ExceptionCapture, ExceptionDispatchThrow } from "./bcl/ExceptionModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          _3C_3E7__wrap1 = null;
          _3C_3E7__wrap2 = 0;
          _3C_3E7__wrap3 = 0;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E7__wrap2 = $source._3C_3E7__wrap2;
            $c._3C_3E7__wrap3 = $source._3C_3E7__wrap3;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let value5;
            let value8;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              if (value) {
                this._3C_3E7__wrap1 = null;
                this._3C_3E7__wrap2 = 0;
                try {
                  const value9 = Math.imul(EnsureNotNull(value2).x, this.y);
                  const value4 = value9;
                  EnsureNotNull(value2).x = value9 | 0;
                  this._3C_3E7__wrap3 = value4 | 0;
                  this._3C_3E7__wrap2 = 1;
                } catch ($caught) {
                  this._3C_3E7__wrap1 = $caught;
                }
                value5 = Yield();
                result = GetAwaiter(value5);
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
              const x = EnsureNotNull(value2).x;
              EnsureNotNull(value2).x = x + 1 | 0;
              const value7 = this._3C_3E7__wrap1;
              if ((value7 ?? null) !== null) {
                ExceptionDispatchThrow(ExceptionCapture(IsInstance(value7, "System.Exception") ?? (value8 = EnsureNotNull(value7), (() => {
                  throw value8;
                })())));
              }
              if ((this._3C_3E7__wrap2 | 0) !== 1) {
                this._3C_3E7__wrap1 = null;
                throw EnsureNotNull(null);
              }
              value3 = this._3C_3E7__wrap3;
            } catch ($caught) {
              const value6 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value6);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0));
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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

            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { CreateReference, EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let result;
            let result2;
            let value3;
            let value6;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              $exit2: {
                $join1: {
                  $join0: {
                    if (!value) {
                      result2 = this.$awaiter1;
                      this.$awaiter1 = null;
                      this.$state = -1 | 0;
                      break $join1;
                    }
                    try {
                      result = DivideInt32(6, this.y);
                    } catch ($caught) {
                      if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                        value6 = 1;
                        break $join0;
                      } else
                        throw $caught;
                    }
                    break $exit2;
                  }
                  if (value6 === 1) {
                    value3 = Yield();
                    result2 = GetAwaiter(value3);
                    if (!IsAwaiterCompleted(result2)) {
                      this.$state = 0;
                      this.$awaiter1 = result2;
                      AwaitAsync(CreateReference(() => this.$builder, $v => {
                        this.$builder = $v;
                      }), CreateReference(() => result2, $v => {
                        result2 = $v;
                      }), this, $sm => $sm.MoveNext());
                      return;
                    }
                    break $join1;
                  }
                  throw EnsureNotNull(null);
                }
                GetAwaiterResult(result2);
                const value7 = Math.imul(EnsureNotNull(value2).x, this.y);
                const value4 = value7;
                EnsureNotNull(value2).x = value7 | 0;
                result = value4;
              }
            } catch ($caught) {
              const value5 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value5);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, result);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0));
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
    public Task ValueTaskMultiply() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async ValueTask<int> F(int y)
            {
                await Task.Yield();
                return x *= y;
            }

            int first = await F(0);
            return first * 10 + await F(2) + x;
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
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return GetAsyncTask(value.$builder);
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let value4;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              if (value) {
                value4 = Yield();
                result = GetAwaiter(value4);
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
              const value7 = Math.imul(EnsureNotNull(value2).x, this.y);
              const value5 = value7;
              EnsureNotNull(value2).x = value7 | 0;
              value3 = value5;
            } catch ($caught) {
              const value6 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value6);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            let result2;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result2 = EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0);
                  result = GetAwaiter(result2);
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result2 = EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2);
                result = GetAwaiter(result2);
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
    public Task ConditionalMultiply() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async Task<int> F(int y) => y == 0 ? await Task.FromResult(x *= y) : x;
            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, TaskFromResult } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let result2;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              $join0: {
                if (value) {
                  if (this.y) {
                    result = EnsureNotNull(value2).x;
                    break $join0;
                  }
                  const value6 = Math.imul(EnsureNotNull(value2).x, this.y);
                  const value4 = value6;
                  EnsureNotNull(value2).x = value6 | 0;
                  result2 = GetAwaiter(TagTask(TaskFromResult(value4), "System.Threading.Tasks.Task<System.Int32>"));
                  if (!IsAwaiterCompleted(result2)) {
                    this.$state = 0;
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
                  this.$state = -1 | 0;
                }
                result = GetAwaiterResult(result2);
              }
              value3 = result;
            } catch ($caught) {
              const value5 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value5);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0));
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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

            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
          }
          $local$Run$G$1(arg1) {
            const value2 = Math.imul(EnsureNotNull(this).x, arg1.get().y);
            const value = value2;
            EnsureNotNull(this).x = value2 | 0;
            return value;
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          _3C_3E8__1 = new Probe$Closure0_1;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c._3C_3E8__1 = Clone($source._3C_3E8__1, $c._3C_3E8__1);
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let value4;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              if (value) {
                this._3C_3E8__1.y = this.y | 0;
                value4 = Yield();
                result = GetAwaiter(value4);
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
              value3 = Probe$Closure0_0.prototype.$local$Run$G$1.call(value2, CreateReference(() => this._3C_3E8__1, $v => {
                this._3C_3E8__1 = Clone($v, this._3C_3E8__1);
              }));
            } catch ($caught) {
              const value5 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value5);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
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

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0));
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
    public Task ConfiguredMultiply() => Check(
        """
        public static async Task<int> Run(int x)
        {
            async Task<int> F(int y) => await Task.FromResult(x *= y).ConfigureAwait(false);
            int first = await F(0);
            return first * 10 + await F(2) + x;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, ConfigureAwait, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, TaskFromResult } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let value5;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              if (value) {
                const value7 = Math.imul(EnsureNotNull(value2).x, this.y);
                const value4 = value7;
                EnsureNotNull(value2).x = value7 | 0;
                value5 = ConfigureAwait(TagTask(TaskFromResult(value4), "System.Threading.Tasks.Task<System.Int32>"), 0);
                result = GetAwaiter(value5);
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
              value3 = GetAwaiterResult(result);
            } catch ($caught) {
              const value6 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value6);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0));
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let value4;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              if (value) {
                value4 = Yield();
                result = GetAwaiter(value4);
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
              const value7 = EnsureNotNull(value2).x + (this.y + 1 | 0) | 0;
              const value5 = value7;
              EnsureNotNull(value2).x = value7 | 0;
              value3 = value5;
            } catch ($caught) {
              const value6 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value6);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0));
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0(y) {
            let value = new _3C_3CRun_3Eb__0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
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
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eb__0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let value4;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              if (value) {
                value4 = Yield();
                result = GetAwaiter(value4);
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
              const value7 = EnsureNotNull(value2).x + (this.y + 1 | 0) | 0;
              const value5 = value7;
              EnsureNotNull(value2).x = value7 | 0;
              value3 = value5;
            } catch ($caught) {
              const value6 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value6);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $local$F$2 = null;
          $state = 0;
          _3C_3E7__wrap2 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$local$F$2 = $source.$local$F$2;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap2 = $source._3C_3E7__wrap2;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  this.$local$F$2 = CreateDelegate(this._3C_3E8__1, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/System.Threading.Tasks.Task`1<int32><int32>|", "System.Func<System.Int32, System.Threading.Tasks.Task<System.Int32>>", 2, 1);
                  result = GetAwaiter(EnsureNotNull(this.$local$F$2)(0));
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
                this._3C_3E7__wrap2 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this.$local$F$2)(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap2 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              this.$local$F$2 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
            this.$local$F$2 = null;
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
        import { ExceptionCapture, ExceptionDispatchThrow } from "./bcl/ExceptionModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          _3C_3E7__wrap1 = null;
          _3C_3E7__wrap2 = 0;
          _3C_3E7__wrap3 = 0;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E7__wrap2 = $source._3C_3E7__wrap2;
            $c._3C_3E7__wrap3 = $source._3C_3E7__wrap3;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let value5;
            let value8;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              if (value) {
                this._3C_3E7__wrap1 = null;
                this._3C_3E7__wrap2 = 0;
                try {
                  const value9 = EnsureNotNull(value2).x + (this.y + 1 | 0) | 0;
                  const value4 = value9;
                  EnsureNotNull(value2).x = value9 | 0;
                  this._3C_3E7__wrap3 = value4 | 0;
                  this._3C_3E7__wrap2 = 1;
                } catch ($caught) {
                  this._3C_3E7__wrap1 = $caught;
                }
                value5 = Yield();
                result = GetAwaiter(value5);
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
              const x = EnsureNotNull(value2).x;
              EnsureNotNull(value2).x = x + 1 | 0;
              const value7 = this._3C_3E7__wrap1;
              if ((value7 ?? null) !== null) {
                ExceptionDispatchThrow(ExceptionCapture(IsInstance(value7, "System.Exception") ?? (value8 = EnsureNotNull(value7), (() => {
                  throw value8;
                })())));
              }
              if ((this._3C_3E7__wrap2 | 0) !== 1) {
                this._3C_3E7__wrap1 = null;
                throw EnsureNotNull(null);
              }
              value3 = this._3C_3E7__wrap3;
            } catch ($caught) {
              const value6 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value6);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0));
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { CreateReference, EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let result;
            let result2;
            let value3;
            let value6;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              $exit2: {
                $join1: {
                  $join0: {
                    if (!value) {
                      result2 = this.$awaiter1;
                      this.$awaiter1 = null;
                      this.$state = -1 | 0;
                      break $join1;
                    }
                    try {
                      result = DivideInt32(6, this.y);
                    } catch ($caught) {
                      if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                        value6 = 1;
                        break $join0;
                      } else
                        throw $caught;
                    }
                    break $exit2;
                  }
                  if (value6 === 1) {
                    value3 = Yield();
                    result2 = GetAwaiter(value3);
                    if (!IsAwaiterCompleted(result2)) {
                      this.$state = 0;
                      this.$awaiter1 = result2;
                      AwaitAsync(CreateReference(() => this.$builder, $v => {
                        this.$builder = $v;
                      }), CreateReference(() => result2, $v => {
                        result2 = $v;
                      }), this, $sm => $sm.MoveNext());
                      return;
                    }
                    break $join1;
                  }
                  throw EnsureNotNull(null);
                }
                GetAwaiterResult(result2);
                const value7 = EnsureNotNull(value2).x + (this.y + 1 | 0) | 0;
                const value4 = value7;
                EnsureNotNull(value2).x = value7 | 0;
                result = value4;
              }
            } catch ($caught) {
              const value5 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value5);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, result);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0));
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return GetAsyncTask(value.$builder);
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let value4;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              if (value) {
                value4 = Yield();
                result = GetAwaiter(value4);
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
              const value7 = EnsureNotNull(value2).x + (this.y + 1 | 0) | 0;
              const value5 = value7;
              EnsureNotNull(value2).x = value7 | 0;
              value3 = value5;
            } catch ($caught) {
              const value6 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value6);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            let result2;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result2 = EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0);
                  result = GetAwaiter(result2);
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result2 = EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2);
                result = GetAwaiter(result2);
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, TaskFromResult } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let result2;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              $join0: {
                if (value) {
                  if (this.y) {
                    result = EnsureNotNull(value2).x;
                    break $join0;
                  }
                  const value6 = EnsureNotNull(value2).x + (this.y + 1 | 0) | 0;
                  const value4 = value6;
                  EnsureNotNull(value2).x = value6 | 0;
                  result2 = GetAwaiter(TagTask(TaskFromResult(value4), "System.Threading.Tasks.Task<System.Int32>"));
                  if (!IsAwaiterCompleted(result2)) {
                    this.$state = 0;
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
                  this.$state = -1 | 0;
                }
                result = GetAwaiterResult(result2);
              }
              value3 = result;
            } catch ($caught) {
              const value5 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value5);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0));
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
          }
          $local$Run$G$1(arg1) {
            const value2 = EnsureNotNull(this).x + (arg1.get().y + 1 | 0) | 0;
            const value = value2;
            EnsureNotNull(this).x = value2 | 0;
            return value;
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          _3C_3E8__1 = new Probe$Closure0_1;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c._3C_3E8__1 = Clone($source._3C_3E8__1, $c._3C_3E8__1);
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let value4;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              if (value) {
                this._3C_3E8__1.y = this.y | 0;
                value4 = Yield();
                result = GetAwaiter(value4);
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
              value3 = Probe$Closure0_0.prototype.$local$Run$G$1.call(value2, CreateReference(() => this._3C_3E8__1, $v => {
                this._3C_3E8__1 = Clone($v, this._3C_3E8__1);
              }));
            } catch ($caught) {
              const value5 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value5);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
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

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0));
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, ConfigureAwait, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, TaskFromResult } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let value5;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              if (value) {
                const value7 = EnsureNotNull(value2).x + (this.y + 1 | 0) | 0;
                const value4 = value7;
                EnsureNotNull(value2).x = value7 | 0;
                value5 = ConfigureAwait(TagTask(TaskFromResult(value4), "System.Threading.Tasks.Task<System.Int32>"), 0);
                result = GetAwaiter(value5);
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
              value3 = GetAwaiterResult(result);
            } catch ($caught) {
              const value6 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value6);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0));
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let value4;
            let merged;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              $join0: {
                if (value) {
                  value4 = Yield();
                  result = GetAwaiter(value4);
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
                if (!((EnsureNotNull(value2).x | 0) <= 0)) {
                  const value6 = EnsureNotNull(value2).x + 1 | 0;
                  EnsureNotNull(value2).x = value6 | 0;
                  if (value6 > 1) {
                    merged = this.y;
                    break $join0;
                  }
                }
                merged = EnsureNotNull(value2).x;
              }
              value3 = merged;
            } catch ($caught) {
              const value5 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value5);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0));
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0(y) {
            let value = new _3C_3CRun_3Eb__0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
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
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eb__0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let value4;
            let merged;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              $join0: {
                if (value) {
                  value4 = Yield();
                  result = GetAwaiter(value4);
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
                if (!((EnsureNotNull(value2).x | 0) <= 0)) {
                  const value6 = EnsureNotNull(value2).x + 1 | 0;
                  EnsureNotNull(value2).x = value6 | 0;
                  if (value6 > 1) {
                    merged = this.y;
                    break $join0;
                  }
                }
                merged = EnsureNotNull(value2).x;
              }
              value3 = merged;
            } catch ($caught) {
              const value5 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value5);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $local$F$2 = null;
          $state = 0;
          _3C_3E7__wrap2 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$local$F$2 = $source.$local$F$2;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap2 = $source._3C_3E7__wrap2;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  this.$local$F$2 = CreateDelegate(this._3C_3E8__1, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/System.Threading.Tasks.Task`1<int32><int32>|", "System.Func<System.Int32, System.Threading.Tasks.Task<System.Int32>>", 2, 1);
                  result = GetAwaiter(EnsureNotNull(this.$local$F$2)(0));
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
                this._3C_3E7__wrap2 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this.$local$F$2)(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap2 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              this.$local$F$2 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
            this.$local$F$2 = null;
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
        import { ExceptionCapture, ExceptionDispatchThrow } from "./bcl/ExceptionModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          _3C_3E7__wrap1 = null;
          _3C_3E7__wrap2 = 0;
          _3C_3E7__wrap3 = 0;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E7__wrap2 = $source._3C_3E7__wrap2;
            $c._3C_3E7__wrap3 = $source._3C_3E7__wrap3;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let value4;
            let merged;
            let value7;
            let reference;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              if (value) {
                this._3C_3E7__wrap1 = null;
                this._3C_3E7__wrap2 = 0;
                try {
                  $join0: {
                    reference = CreateReference(() => this, $v => {
                      Clone($v, this);
                    });
                    if (!((EnsureNotNull(value2).x | 0) <= 0)) {
                      const value8 = EnsureNotNull(value2).x + 1 | 0;
                      EnsureNotNull(value2).x = value8 | 0;
                      if (value8 > 1) {
                        merged = this.y;
                        break $join0;
                      }
                    }
                    merged = EnsureNotNull(value2).x;
                  }
                  reference.get()._3C_3E7__wrap3 = merged | 0;
                  this._3C_3E7__wrap2 = 1;
                } catch ($caught) {
                  this._3C_3E7__wrap1 = $caught;
                }
                value4 = Yield();
                result = GetAwaiter(value4);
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
              const x = EnsureNotNull(value2).x;
              EnsureNotNull(value2).x = x + 1 | 0;
              const value6 = this._3C_3E7__wrap1;
              if ((value6 ?? null) !== null) {
                ExceptionDispatchThrow(ExceptionCapture(IsInstance(value6, "System.Exception") ?? (value7 = EnsureNotNull(value6), (() => {
                  throw value7;
                })())));
              }
              if ((this._3C_3E7__wrap2 | 0) !== 1) {
                this._3C_3E7__wrap1 = null;
                throw EnsureNotNull(null);
              }
              value3 = this._3C_3E7__wrap3;
            } catch ($caught) {
              const value5 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value5);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0));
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { CreateReference, EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let result;
            let result2;
            let value3;
            let value5;
            let merged;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              $exit3: {
                $join2: {
                  $join1: {
                    $join0: {
                      if (!value) {
                        result2 = this.$awaiter1;
                        this.$awaiter1 = null;
                        this.$state = -1 | 0;
                        break $join1;
                      }
                      try {
                        result = DivideInt32(6, this.y);
                      } catch ($caught) {
                        if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                          value5 = 1;
                          break $join0;
                        } else
                          throw $caught;
                      }
                      break $exit3;
                    }
                    if (value5 === 1) {
                      value3 = Yield();
                      result2 = GetAwaiter(value3);
                      if (!IsAwaiterCompleted(result2)) {
                        this.$state = 0;
                        this.$awaiter1 = result2;
                        AwaitAsync(CreateReference(() => this.$builder, $v => {
                          this.$builder = $v;
                        }), CreateReference(() => result2, $v => {
                          result2 = $v;
                        }), this, $sm => $sm.MoveNext());
                        return;
                      }
                      break $join1;
                    }
                    throw EnsureNotNull(null);
                  }
                  GetAwaiterResult(result2);
                  if (!((EnsureNotNull(value2).x | 0) <= 0)) {
                    const value6 = EnsureNotNull(value2).x + 1 | 0;
                    EnsureNotNull(value2).x = value6 | 0;
                    if (value6 > 1) {
                      merged = this.y;
                      break $join2;
                    }
                  }
                  merged = EnsureNotNull(value2).x;
                }
                result = merged;
              }
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, result);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0));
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return GetAsyncTask(value.$builder);
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let value4;
            let merged;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              $join0: {
                if (value) {
                  value4 = Yield();
                  result = GetAwaiter(value4);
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
                if (!((EnsureNotNull(value2).x | 0) <= 0)) {
                  const value6 = EnsureNotNull(value2).x + 1 | 0;
                  EnsureNotNull(value2).x = value6 | 0;
                  if (value6 > 1) {
                    merged = this.y;
                    break $join0;
                  }
                }
                merged = EnsureNotNull(value2).x;
              }
              value3 = merged;
            } catch ($caught) {
              const value5 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value5);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            let result2;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result2 = EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0);
                  result = GetAwaiter(result2);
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result2 = EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2);
                result = GetAwaiter(result2);
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, TaskFromResult } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let result2;
            let merged;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              $join2: {
                $join1: {
                  $join0: {
                    if (value) {
                      if (!this.y) {
                        if (!((EnsureNotNull(value2).x | 0) <= 0)) {
                          const value5 = EnsureNotNull(value2).x + 1 | 0;
                          EnsureNotNull(value2).x = value5 | 0;
                          if (value5 > 1) {
                            merged = this.y;
                            break $join0;
                          }
                        }
                        merged = EnsureNotNull(value2).x;
                        break $join0;
                      }
                      result = EnsureNotNull(value2).x;
                      break $join2;
                    }
                    result2 = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join1;
                  }
                  result2 = GetAwaiter(TagTask(TaskFromResult(merged), "System.Threading.Tasks.Task<System.Int32>"));
                  if (!IsAwaiterCompleted(result2)) {
                    this.$state = 0;
                    this.$awaiter1 = result2;
                    AwaitAsync(CreateReference(() => this.$builder, $v => {
                      this.$builder = $v;
                    }), CreateReference(() => result2, $v => {
                      result2 = $v;
                    }), this, $sm => $sm.MoveNext());
                    return;
                  }
                }
                result = GetAwaiterResult(result2);
              }
              value3 = result;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0));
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
          }
          $local$Run$G$1(arg1) {
            if (!((EnsureNotNull(this).x | 0) <= 0)) {
              const value = EnsureNotNull(this).x + 1 | 0;
              EnsureNotNull(this).x = value | 0;
              if (value > 1) {
                return arg1.get().y;
              }
            }
            return EnsureNotNull(this).x;
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          _3C_3E8__1 = new Probe$Closure0_1;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c._3C_3E8__1 = Clone($source._3C_3E8__1, $c._3C_3E8__1);
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let value4;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              if (value) {
                this._3C_3E8__1.y = this.y | 0;
                value4 = Yield();
                result = GetAwaiter(value4);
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
              value3 = Probe$Closure0_0.prototype.$local$Run$G$1.call(value2, CreateReference(() => this._3C_3E8__1, $v => {
                this._3C_3E8__1 = Clone($v, this._3C_3E8__1);
              }));
            } catch ($caught) {
              const value5 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value5);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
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

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0));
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, ConfigureAwait, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, TaskFromResult } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let value4;
            let merged;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              $join1: {
                $join0: {
                  if (value) {
                    if (!((EnsureNotNull(value2).x | 0) <= 0)) {
                      const value6 = EnsureNotNull(value2).x + 1 | 0;
                      EnsureNotNull(value2).x = value6 | 0;
                      if (value6 > 1) {
                        merged = this.y;
                        break $join0;
                      }
                    }
                    merged = EnsureNotNull(value2).x;
                    break $join0;
                  }
                  result = this.$awaiter1;
                  this.$awaiter1 = null;
                  this.$state = -1 | 0;
                  break $join1;
                }
                value4 = ConfigureAwait(TagTask(TaskFromResult(merged), "System.Threading.Tasks.Task<System.Int32>"), 0);
                result = GetAwaiter(value4);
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
              }
              value3 = GetAwaiterResult(result);
            } catch ($caught) {
              const value5 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value5);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0));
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let value4;
            let merged;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              if (value) {
                value4 = Yield();
                result = GetAwaiter(value4);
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
              if ((this.y | 0) <= 0) {
                const value6 = EnsureNotNull(value2).x - 1 | 0;
                EnsureNotNull(value2).x = value6 | 0;
                merged = value6;
              } else {
                const x = EnsureNotNull(value2).x;
                EnsureNotNull(value2).x = x + 1 | 0;
                merged = x;
              }
              value3 = merged;
            } catch ($caught) {
              const value5 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value5);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0));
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0(y) {
            let value = new _3C_3CRun_3Eb__0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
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
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eb__0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let value4;
            let merged;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              if (value) {
                value4 = Yield();
                result = GetAwaiter(value4);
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
              if ((this.y | 0) <= 0) {
                const value6 = EnsureNotNull(value2).x - 1 | 0;
                EnsureNotNull(value2).x = value6 | 0;
                merged = value6;
              } else {
                const x = EnsureNotNull(value2).x;
                EnsureNotNull(value2).x = x + 1 | 0;
                merged = x;
              }
              value3 = merged;
            } catch ($caught) {
              const value5 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value5);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $local$F$2 = null;
          $state = 0;
          _3C_3E7__wrap2 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$local$F$2 = $source.$local$F$2;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap2 = $source._3C_3E7__wrap2;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  this.$local$F$2 = CreateDelegate(this._3C_3E8__1, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/System.Threading.Tasks.Task`1<int32><int32>|", "System.Func<System.Int32, System.Threading.Tasks.Task<System.Int32>>", 2, 1);
                  result = GetAwaiter(EnsureNotNull(this.$local$F$2)(0));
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
                this._3C_3E7__wrap2 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this.$local$F$2)(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap2 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              this.$local$F$2 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
            this.$local$F$2 = null;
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
        import { ExceptionCapture, ExceptionDispatchThrow } from "./bcl/ExceptionModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          _3C_3E7__wrap1 = null;
          _3C_3E7__wrap2 = 0;
          _3C_3E7__wrap3 = 0;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E7__wrap2 = $source._3C_3E7__wrap2;
            $c._3C_3E7__wrap3 = $source._3C_3E7__wrap3;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let value4;
            let merged;
            let value7;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              if (value) {
                this._3C_3E7__wrap1 = null;
                this._3C_3E7__wrap2 = 0;
                try {
                  const reference = CreateReference(() => this, $v => {
                    Clone($v, this);
                  });
                  if ((this.y | 0) <= 0) {
                    const value8 = EnsureNotNull(value2).x - 1 | 0;
                    EnsureNotNull(value2).x = value8 | 0;
                    merged = value8;
                  } else {
                    const x2 = EnsureNotNull(value2).x;
                    EnsureNotNull(value2).x = x2 + 1 | 0;
                    merged = x2;
                  }
                  reference.get()._3C_3E7__wrap3 = merged | 0;
                  this._3C_3E7__wrap2 = 1;
                } catch ($caught) {
                  this._3C_3E7__wrap1 = $caught;
                }
                value4 = Yield();
                result = GetAwaiter(value4);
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
              const x = EnsureNotNull(value2).x;
              EnsureNotNull(value2).x = x + 1 | 0;
              const value6 = this._3C_3E7__wrap1;
              if ((value6 ?? null) !== null) {
                ExceptionDispatchThrow(ExceptionCapture(IsInstance(value6, "System.Exception") ?? (value7 = EnsureNotNull(value6), (() => {
                  throw value7;
                })())));
              }
              if ((this._3C_3E7__wrap2 | 0) !== 1) {
                this._3C_3E7__wrap1 = null;
                throw EnsureNotNull(null);
              }
              value3 = this._3C_3E7__wrap3;
            } catch ($caught) {
              const value5 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value5);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0));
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { CreateReference, EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let result;
            let result2;
            let value3;
            let value5;
            let merged;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              $exit2: {
                $join1: {
                  $join0: {
                    if (!value) {
                      result2 = this.$awaiter1;
                      this.$awaiter1 = null;
                      this.$state = -1 | 0;
                      break $join1;
                    }
                    try {
                      result = DivideInt32(6, this.y);
                    } catch ($caught) {
                      if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                        value5 = 1;
                        break $join0;
                      } else
                        throw $caught;
                    }
                    break $exit2;
                  }
                  if (value5 === 1) {
                    value3 = Yield();
                    result2 = GetAwaiter(value3);
                    if (!IsAwaiterCompleted(result2)) {
                      this.$state = 0;
                      this.$awaiter1 = result2;
                      AwaitAsync(CreateReference(() => this.$builder, $v => {
                        this.$builder = $v;
                      }), CreateReference(() => result2, $v => {
                        result2 = $v;
                      }), this, $sm => $sm.MoveNext());
                      return;
                    }
                    break $join1;
                  }
                  throw EnsureNotNull(null);
                }
                GetAwaiterResult(result2);
                if ((this.y | 0) <= 0) {
                  const value6 = EnsureNotNull(value2).x - 1 | 0;
                  EnsureNotNull(value2).x = value6 | 0;
                  merged = value6;
                } else {
                  const x = EnsureNotNull(value2).x;
                  EnsureNotNull(value2).x = x + 1 | 0;
                  merged = x;
                }
                result = merged;
              }
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, result);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0));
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return GetAsyncTask(value.$builder);
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let value4;
            let merged;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              if (value) {
                value4 = Yield();
                result = GetAwaiter(value4);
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
              if ((this.y | 0) <= 0) {
                const value6 = EnsureNotNull(value2).x - 1 | 0;
                EnsureNotNull(value2).x = value6 | 0;
                merged = value6;
              } else {
                const x = EnsureNotNull(value2).x;
                EnsureNotNull(value2).x = x + 1 | 0;
                merged = x;
              }
              value3 = merged;
            } catch ($caught) {
              const value5 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value5);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            let result2;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result2 = EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0);
                  result = GetAwaiter(result2);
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result2 = EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2);
                result = GetAwaiter(result2);
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, TaskFromResult } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let result2;
            let merged;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              $join0: {
                if (value) {
                  if (this.y) {
                    result = EnsureNotNull(value2).x;
                    break $join0;
                  }
                  if ((this.y | 0) <= 0) {
                    const value5 = EnsureNotNull(value2).x - 1 | 0;
                    EnsureNotNull(value2).x = value5 | 0;
                    merged = value5;
                  } else {
                    const x = EnsureNotNull(value2).x;
                    EnsureNotNull(value2).x = x + 1 | 0;
                    merged = x;
                  }
                  result2 = GetAwaiter(TagTask(TaskFromResult(merged), "System.Threading.Tasks.Task<System.Int32>"));
                  if (!IsAwaiterCompleted(result2)) {
                    this.$state = 0;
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
                  this.$state = -1 | 0;
                }
                result = GetAwaiterResult(result2);
              }
              value3 = result;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0));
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
          }
          $local$Run$G$1(arg1) {
            if ((arg1.get().y | 0) <= 0) {
              const value = EnsureNotNull(this).x - 1 | 0;
              EnsureNotNull(this).x = value | 0;
              return value;
            } else {
              const x = EnsureNotNull(this).x;
              EnsureNotNull(this).x = x + 1 | 0;
              return x;
            }
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          _3C_3E8__1 = new Probe$Closure0_1;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c._3C_3E8__1 = Clone($source._3C_3E8__1, $c._3C_3E8__1);
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let value4;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              if (value) {
                this._3C_3E8__1.y = this.y | 0;
                value4 = Yield();
                result = GetAwaiter(value4);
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
              value3 = Probe$Closure0_0.prototype.$local$Run$G$1.call(value2, CreateReference(() => this._3C_3E8__1, $v => {
                this._3C_3E8__1 = Clone($v, this._3C_3E8__1);
              }));
            } catch ($caught) {
              const value5 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value5);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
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

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0));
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, ConfigureAwait, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, TaskFromResult } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let value4;
            let merged;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              if (value) {
                if ((this.y | 0) <= 0) {
                  const value6 = EnsureNotNull(value2).x - 1 | 0;
                  EnsureNotNull(value2).x = value6 | 0;
                  merged = value6;
                } else {
                  const x = EnsureNotNull(value2).x;
                  EnsureNotNull(value2).x = x + 1 | 0;
                  merged = x;
                }
                value4 = ConfigureAwait(TagTask(TaskFromResult(merged), "System.Threading.Tasks.Task<System.Int32>"), 0);
                result = GetAwaiter(value4);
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
              value3 = GetAwaiterResult(result);
            } catch ($caught) {
              const value5 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value5);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0));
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let value4;
            let result2;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              if (value) {
                value4 = Yield();
                result = GetAwaiter(value4);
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
              switch (this.y | 0) {
                case 0:
                  result2 = EnsureNotNull(value2).x;
                  break;
                case 1: {
                  const value7 = EnsureNotNull(value2).x + 1 | 0;
                  EnsureNotNull(value2).x = value7 | 0;
                  result2 = value7;
                  break;
                }
                default: {
                  const value6 = EnsureNotNull(value2).x - 1 | 0;
                  EnsureNotNull(value2).x = value6 | 0;
                  result2 = value6;
                  break;
                }
              }
              value3 = result2;
            } catch ($caught) {
              const value5 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value5);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0));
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0(y) {
            let value = new _3C_3CRun_3Eb__0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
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
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eb__0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let value4;
            let result2;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              if (value) {
                value4 = Yield();
                result = GetAwaiter(value4);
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
              switch (this.y | 0) {
                case 0:
                  result2 = EnsureNotNull(value2).x;
                  break;
                case 1: {
                  const value7 = EnsureNotNull(value2).x + 1 | 0;
                  EnsureNotNull(value2).x = value7 | 0;
                  result2 = value7;
                  break;
                }
                default: {
                  const value6 = EnsureNotNull(value2).x - 1 | 0;
                  EnsureNotNull(value2).x = value6 | 0;
                  result2 = value6;
                  break;
                }
              }
              value3 = result2;
            } catch ($caught) {
              const value5 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value5);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $local$F$2 = null;
          $state = 0;
          _3C_3E7__wrap2 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$local$F$2 = $source.$local$F$2;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap2 = $source._3C_3E7__wrap2;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  this.$local$F$2 = CreateDelegate(this._3C_3E8__1, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/System.Threading.Tasks.Task`1<int32><int32>|", "System.Func<System.Int32, System.Threading.Tasks.Task<System.Int32>>", 2, 1);
                  result = GetAwaiter(EnsureNotNull(this.$local$F$2)(0));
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
                this._3C_3E7__wrap2 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this.$local$F$2)(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap2 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              this.$local$F$2 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
            this.$local$F$2 = null;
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
        import { ExceptionCapture, ExceptionDispatchThrow } from "./bcl/ExceptionModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          _3C_3E7__wrap1 = null;
          _3C_3E7__wrap2 = 0;
          _3C_3E7__wrap3 = 0;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E7__wrap2 = $source._3C_3E7__wrap2;
            $c._3C_3E7__wrap3 = $source._3C_3E7__wrap3;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let result2;
            let value4;
            let value7;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              if (value) {
                this._3C_3E7__wrap1 = null;
                this._3C_3E7__wrap2 = 0;
                try {
                  switch (this.y | 0) {
                    case 0:
                      result = EnsureNotNull(value2).x;
                      break;
                    case 1: {
                      const value9 = EnsureNotNull(value2).x + 1 | 0;
                      EnsureNotNull(value2).x = value9 | 0;
                      result = value9;
                      break;
                    }
                    default: {
                      const value8 = EnsureNotNull(value2).x - 1 | 0;
                      EnsureNotNull(value2).x = value8 | 0;
                      result = value8;
                      break;
                    }
                  }
                  this._3C_3E7__wrap3 = result | 0;
                  this._3C_3E7__wrap2 = 1;
                } catch ($caught) {
                  this._3C_3E7__wrap1 = $caught;
                }
                value4 = Yield();
                result2 = GetAwaiter(value4);
                if (!IsAwaiterCompleted(result2)) {
                  this.$state = 0;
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
                this.$state = -1 | 0;
              }
              GetAwaiterResult(result2);
              const x = EnsureNotNull(value2).x;
              EnsureNotNull(value2).x = x + 1 | 0;
              const value6 = this._3C_3E7__wrap1;
              if ((value6 ?? null) !== null) {
                ExceptionDispatchThrow(ExceptionCapture(IsInstance(value6, "System.Exception") ?? (value7 = EnsureNotNull(value6), (() => {
                  throw value7;
                })())));
              }
              if ((this._3C_3E7__wrap2 | 0) !== 1) {
                this._3C_3E7__wrap1 = null;
                throw EnsureNotNull(null);
              }
              value3 = this._3C_3E7__wrap3;
            } catch ($caught) {
              const value5 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value5);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0));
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { CreateReference, EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let result;
            let result2;
            let value3;
            let result3;
            let value5;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              $exit2: {
                $join1: {
                  $join0: {
                    if (!value) {
                      result2 = this.$awaiter1;
                      this.$awaiter1 = null;
                      this.$state = -1 | 0;
                      break $join1;
                    }
                    try {
                      result = DivideInt32(6, this.y);
                    } catch ($caught) {
                      if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                        value5 = 1;
                        break $join0;
                      } else
                        throw $caught;
                    }
                    break $exit2;
                  }
                  if (value5 === 1) {
                    value3 = Yield();
                    result2 = GetAwaiter(value3);
                    if (!IsAwaiterCompleted(result2)) {
                      this.$state = 0;
                      this.$awaiter1 = result2;
                      AwaitAsync(CreateReference(() => this.$builder, $v => {
                        this.$builder = $v;
                      }), CreateReference(() => result2, $v => {
                        result2 = $v;
                      }), this, $sm => $sm.MoveNext());
                      return;
                    }
                    break $join1;
                  }
                  throw EnsureNotNull(null);
                }
                GetAwaiterResult(result2);
                switch (this.y | 0) {
                  case 0:
                    result3 = EnsureNotNull(value2).x;
                    break;
                  case 1: {
                    const value7 = EnsureNotNull(value2).x + 1 | 0;
                    EnsureNotNull(value2).x = value7 | 0;
                    result3 = value7;
                    break;
                  }
                  default: {
                    const value6 = EnsureNotNull(value2).x - 1 | 0;
                    EnsureNotNull(value2).x = value6 | 0;
                    result3 = value6;
                    break;
                  }
                }
                result = result3;
              }
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, result);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0));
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return GetAsyncTask(value.$builder);
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let value4;
            let result2;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              if (value) {
                value4 = Yield();
                result = GetAwaiter(value4);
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
              switch (this.y | 0) {
                case 0:
                  result2 = EnsureNotNull(value2).x;
                  break;
                case 1: {
                  const value7 = EnsureNotNull(value2).x + 1 | 0;
                  EnsureNotNull(value2).x = value7 | 0;
                  result2 = value7;
                  break;
                }
                default: {
                  const value6 = EnsureNotNull(value2).x - 1 | 0;
                  EnsureNotNull(value2).x = value6 | 0;
                  result2 = value6;
                  break;
                }
              }
              value3 = result2;
            } catch ($caught) {
              const value5 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value5);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            let result2;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result2 = EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0);
                  result = GetAwaiter(result2);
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result2 = EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2);
                result = GetAwaiter(result2);
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, TaskFromResult } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let result2;
            let result3;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              $join0: {
                if (value) {
                  if (this.y) {
                    result = EnsureNotNull(value2).x;
                    break $join0;
                  }
                  switch (this.y | 0) {
                    case 0:
                      result2 = EnsureNotNull(value2).x;
                      break;
                    case 1: {
                      const value6 = EnsureNotNull(value2).x + 1 | 0;
                      EnsureNotNull(value2).x = value6 | 0;
                      result2 = value6;
                      break;
                    }
                    default: {
                      const value5 = EnsureNotNull(value2).x - 1 | 0;
                      EnsureNotNull(value2).x = value5 | 0;
                      result2 = value5;
                      break;
                    }
                  }
                  result3 = GetAwaiter(TagTask(TaskFromResult(result2), "System.Threading.Tasks.Task<System.Int32>"));
                  if (!IsAwaiterCompleted(result3)) {
                    this.$state = 0;
                    this.$awaiter1 = result3;
                    AwaitAsync(CreateReference(() => this.$builder, $v => {
                      this.$builder = $v;
                    }), CreateReference(() => result3, $v => {
                      result3 = $v;
                    }), this, $sm => $sm.MoveNext());
                    return;
                  }
                } else {
                  result3 = this.$awaiter1;
                  this.$awaiter1 = null;
                  this.$state = -1 | 0;
                }
                result = GetAwaiterResult(result3);
              }
              value3 = result;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0));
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
          }
          $local$Run$G$1(arg1) {
            switch (arg1.get().y | 0) {
              case 0:
                return EnsureNotNull(this).x;
              case 1: {
                const value2 = EnsureNotNull(this).x + 1 | 0;
                EnsureNotNull(this).x = value2 | 0;
                return value2;
              }
              default: {
                const value = EnsureNotNull(this).x - 1 | 0;
                EnsureNotNull(this).x = value | 0;
                return value;
              }
            }
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          _3C_3E8__1 = new Probe$Closure0_1;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c._3C_3E8__1 = Clone($source._3C_3E8__1, $c._3C_3E8__1);
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let value4;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              if (value) {
                this._3C_3E8__1.y = this.y | 0;
                value4 = Yield();
                result = GetAwaiter(value4);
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
              value3 = Probe$Closure0_0.prototype.$local$Run$G$1.call(value2, CreateReference(() => this._3C_3E8__1, $v => {
                this._3C_3E8__1 = Clone($v, this._3C_3E8__1);
              }));
            } catch ($caught) {
              const value5 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value5);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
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

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0));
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, ConfigureAwait, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, TaskFromResult } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let result2;
            let value4;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              if (value) {
                switch (this.y | 0) {
                  case 0:
                    result = EnsureNotNull(value2).x;
                    break;
                  case 1: {
                    const value7 = EnsureNotNull(value2).x + 1 | 0;
                    EnsureNotNull(value2).x = value7 | 0;
                    result = value7;
                    break;
                  }
                  default: {
                    const value6 = EnsureNotNull(value2).x - 1 | 0;
                    EnsureNotNull(value2).x = value6 | 0;
                    result = value6;
                    break;
                  }
                }
                value4 = ConfigureAwait(TagTask(TaskFromResult(result), "System.Threading.Tasks.Task<System.Int32>"), 0);
                result2 = GetAwaiter(value4);
                if (!IsAwaiterCompleted(result2)) {
                  this.$state = 0;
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
                this.$state = -1 | 0;
              }
              value3 = GetAwaiterResult(result2);
            } catch ($caught) {
              const value5 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value5);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0));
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let value4;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              if (value) {
                value4 = Yield();
                result = GetAwaiter(value4);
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
              value3 = Math.imul(EnsureNotNull(value2).x + this.y | 0, EnsureNotNull(value2).x - this.y | 0);
            } catch ($caught) {
              const value5 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value5);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0));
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0(y) {
            let value = new _3C_3CRun_3Eb__0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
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
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eb__0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let value4;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              if (value) {
                value4 = Yield();
                result = GetAwaiter(value4);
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
              value3 = Math.imul(EnsureNotNull(value2).x + this.y | 0, EnsureNotNull(value2).x - this.y | 0);
            } catch ($caught) {
              const value5 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value5);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $local$F$2 = null;
          $state = 0;
          _3C_3E7__wrap2 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$local$F$2 = $source.$local$F$2;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap2 = $source._3C_3E7__wrap2;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  this.$local$F$2 = CreateDelegate(this._3C_3E8__1, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/System.Threading.Tasks.Task`1<int32><int32>|", "System.Func<System.Int32, System.Threading.Tasks.Task<System.Int32>>", 2, 1);
                  result = GetAwaiter(EnsureNotNull(this.$local$F$2)(0));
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
                this._3C_3E7__wrap2 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this.$local$F$2)(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap2 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              this.$local$F$2 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
            this.$local$F$2 = null;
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
        import { ExceptionCapture, ExceptionDispatchThrow } from "./bcl/ExceptionModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          _3C_3E7__wrap1 = null;
          _3C_3E7__wrap2 = 0;
          _3C_3E7__wrap3 = 0;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E7__wrap2 = $source._3C_3E7__wrap2;
            $c._3C_3E7__wrap3 = $source._3C_3E7__wrap3;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let value4;
            let value7;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              if (value) {
                this._3C_3E7__wrap1 = null;
                this._3C_3E7__wrap2 = 0;
                try {
                  this._3C_3E7__wrap3 = Math.imul(EnsureNotNull(value2).x + this.y | 0, EnsureNotNull(value2).x - this.y | 0) | 0;
                  this._3C_3E7__wrap2 = 1;
                } catch ($caught) {
                  this._3C_3E7__wrap1 = $caught;
                }
                value4 = Yield();
                result = GetAwaiter(value4);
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
              const x = EnsureNotNull(value2).x;
              EnsureNotNull(value2).x = x + 1 | 0;
              const value6 = this._3C_3E7__wrap1;
              if ((value6 ?? null) !== null) {
                ExceptionDispatchThrow(ExceptionCapture(IsInstance(value6, "System.Exception") ?? (value7 = EnsureNotNull(value6), (() => {
                  throw value7;
                })())));
              }
              if ((this._3C_3E7__wrap2 | 0) !== 1) {
                this._3C_3E7__wrap1 = null;
                throw EnsureNotNull(null);
              }
              value3 = this._3C_3E7__wrap3;
            } catch ($caught) {
              const value5 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value5);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0));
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { CreateReference, EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let result;
            let result2;
            let value3;
            let value5;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              $exit2: {
                $join1: {
                  $join0: {
                    if (!value) {
                      result2 = this.$awaiter1;
                      this.$awaiter1 = null;
                      this.$state = -1 | 0;
                      break $join1;
                    }
                    try {
                      result = DivideInt32(6, this.y);
                    } catch ($caught) {
                      if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                        value5 = 1;
                        break $join0;
                      } else
                        throw $caught;
                    }
                    break $exit2;
                  }
                  if (value5 === 1) {
                    value3 = Yield();
                    result2 = GetAwaiter(value3);
                    if (!IsAwaiterCompleted(result2)) {
                      this.$state = 0;
                      this.$awaiter1 = result2;
                      AwaitAsync(CreateReference(() => this.$builder, $v => {
                        this.$builder = $v;
                      }), CreateReference(() => result2, $v => {
                        result2 = $v;
                      }), this, $sm => $sm.MoveNext());
                      return;
                    }
                    break $join1;
                  }
                  throw EnsureNotNull(null);
                }
                GetAwaiterResult(result2);
                result = Math.imul(EnsureNotNull(value2).x + this.y | 0, EnsureNotNull(value2).x - this.y | 0);
              }
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, result);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0));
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return GetAsyncTask(value.$builder);
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let value4;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              if (value) {
                value4 = Yield();
                result = GetAwaiter(value4);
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
              value3 = Math.imul(EnsureNotNull(value2).x + this.y | 0, EnsureNotNull(value2).x - this.y | 0);
            } catch ($caught) {
              const value5 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value5);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            let result2;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result2 = EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0);
                  result = GetAwaiter(result2);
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result2 = EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2);
                result = GetAwaiter(result2);
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, TaskFromResult } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let result2;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              $join0: {
                if (value) {
                  if (this.y) {
                    result = EnsureNotNull(value2).x;
                    break $join0;
                  }
                  result2 = GetAwaiter(TagTask(TaskFromResult(Math.imul(EnsureNotNull(value2).x + this.y | 0, EnsureNotNull(value2).x - this.y | 0)), "System.Threading.Tasks.Task<System.Int32>"));
                  if (!IsAwaiterCompleted(result2)) {
                    this.$state = 0;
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
                  this.$state = -1 | 0;
                }
                result = GetAwaiterResult(result2);
              }
              value3 = result;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0));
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
          }
          $local$Run$G$1(arg1) {
            return Math.imul(EnsureNotNull(this).x + arg1.get().y | 0, EnsureNotNull(this).x - arg1.get().y | 0);
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          _3C_3E8__1 = new Probe$Closure0_1;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c._3C_3E8__1 = Clone($source._3C_3E8__1, $c._3C_3E8__1);
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let value4;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              if (value) {
                this._3C_3E8__1.y = this.y | 0;
                value4 = Yield();
                result = GetAwaiter(value4);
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
              value3 = Probe$Closure0_0.prototype.$local$Run$G$1.call(value2, CreateReference(() => this._3C_3E8__1, $v => {
                this._3C_3E8__1 = Clone($v, this._3C_3E8__1);
              }));
            } catch ($caught) {
              const value5 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value5);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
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

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0));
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, ConfigureAwait, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, TaskFromResult } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let value4;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              if (value) {
                value4 = ConfigureAwait(TagTask(TaskFromResult(Math.imul(EnsureNotNull(value2).x + this.y | 0, EnsureNotNull(value2).x - this.y | 0)), "System.Threading.Tasks.Task<System.Int32>"), 0);
                result = GetAwaiter(value4);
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
              value3 = GetAwaiterResult(result);
            } catch ($caught) {
              const value5 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value5);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0));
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { NullableDefault } from "./bcl/NullableModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let value4;
            let result2 = null;
            let merged;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              if (value) {
                value4 = Yield();
                result = GetAwaiter(value4);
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
              if ((EnsureNotNull(value2).x | 0) >= 0) {
                merged = EnsureNotNull(value2).x;
              } else {
                result2 = null;
                merged = result2;
              }
              result2 = merged;
              value3 = NullableDefault(result2, this.y);
            } catch ($caught) {
              const value5 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value5);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0));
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { NullableDefault } from "./bcl/NullableModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0(y) {
            let value = new _3C_3CRun_3Eb__0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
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
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eb__0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let value4;
            let result2 = null;
            let merged;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              if (value) {
                value4 = Yield();
                result = GetAwaiter(value4);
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
              if ((EnsureNotNull(value2).x | 0) >= 0) {
                merged = EnsureNotNull(value2).x;
              } else {
                result2 = null;
                merged = result2;
              }
              result2 = merged;
              value3 = NullableDefault(result2, this.y);
            } catch ($caught) {
              const value5 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value5);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $local$F$2 = null;
          $state = 0;
          _3C_3E7__wrap2 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$local$F$2 = $source.$local$F$2;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap2 = $source._3C_3E7__wrap2;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  this.$local$F$2 = CreateDelegate(this._3C_3E8__1, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/System.Threading.Tasks.Task`1<int32><int32>|", "System.Func<System.Int32, System.Threading.Tasks.Task<System.Int32>>", 2, 1);
                  result = GetAwaiter(EnsureNotNull(this.$local$F$2)(0));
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
                this._3C_3E7__wrap2 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this.$local$F$2)(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap2 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              this.$local$F$2 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
            this.$local$F$2 = null;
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
        import { ExceptionCapture, ExceptionDispatchThrow } from "./bcl/ExceptionModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { NullableDefault } from "./bcl/NullableModule.js";
        import { Clone, CreateReference, EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          _3C_3E7__wrap1 = null;
          _3C_3E7__wrap2 = 0;
          _3C_3E7__wrap3 = 0;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E7__wrap2 = $source._3C_3E7__wrap2;
            $c._3C_3E7__wrap3 = $source._3C_3E7__wrap3;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result = null;
            let result2;
            let value4;
            let merged;
            let value7;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              if (value) {
                this._3C_3E7__wrap1 = null;
                this._3C_3E7__wrap2 = 0;
                try {
                  const reference = CreateReference(() => this, $v => {
                    Clone($v, this);
                  });
                  if ((EnsureNotNull(value2).x | 0) >= 0) {
                    merged = EnsureNotNull(value2).x;
                  } else {
                    result = null;
                    merged = result;
                  }
                  result = merged;
                  const value8 = NullableDefault(result, this.y);
                  reference.get()._3C_3E7__wrap3 = value8 | 0;
                  this._3C_3E7__wrap2 = 1;
                } catch ($caught) {
                  this._3C_3E7__wrap1 = $caught;
                }
                value4 = Yield();
                result2 = GetAwaiter(value4);
                if (!IsAwaiterCompleted(result2)) {
                  this.$state = 0;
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
                this.$state = -1 | 0;
              }
              GetAwaiterResult(result2);
              const x = EnsureNotNull(value2).x;
              EnsureNotNull(value2).x = x + 1 | 0;
              const value6 = this._3C_3E7__wrap1;
              if ((value6 ?? null) !== null) {
                ExceptionDispatchThrow(ExceptionCapture(IsInstance(value6, "System.Exception") ?? (value7 = EnsureNotNull(value6), (() => {
                  throw value7;
                })())));
              }
              if ((this._3C_3E7__wrap2 | 0) !== 1) {
                this._3C_3E7__wrap1 = null;
                throw EnsureNotNull(null);
              }
              value3 = this._3C_3E7__wrap3;
            } catch ($caught) {
              const value5 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value5);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0));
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { NullableDefault } from "./bcl/NullableModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { CreateReference, EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let result;
            let result2;
            let value3;
            let result3 = null;
            let value5;
            let merged;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              $exit2: {
                $join1: {
                  $join0: {
                    if (!value) {
                      result2 = this.$awaiter1;
                      this.$awaiter1 = null;
                      this.$state = -1 | 0;
                      break $join1;
                    }
                    try {
                      result = DivideInt32(6, this.y);
                    } catch ($caught) {
                      if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                        value5 = 1;
                        break $join0;
                      } else
                        throw $caught;
                    }
                    break $exit2;
                  }
                  if (value5 === 1) {
                    value3 = Yield();
                    result2 = GetAwaiter(value3);
                    if (!IsAwaiterCompleted(result2)) {
                      this.$state = 0;
                      this.$awaiter1 = result2;
                      AwaitAsync(CreateReference(() => this.$builder, $v => {
                        this.$builder = $v;
                      }), CreateReference(() => result2, $v => {
                        result2 = $v;
                      }), this, $sm => $sm.MoveNext());
                      return;
                    }
                    break $join1;
                  }
                  throw EnsureNotNull(null);
                }
                GetAwaiterResult(result2);
                if ((EnsureNotNull(value2).x | 0) >= 0) {
                  merged = EnsureNotNull(value2).x;
                } else {
                  result3 = null;
                  merged = result3;
                }
                result3 = merged;
                result = NullableDefault(result3, this.y);
              }
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, result);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0));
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { NullableDefault } from "./bcl/NullableModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return GetAsyncTask(value.$builder);
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let value4;
            let result2 = null;
            let merged;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              if (value) {
                value4 = Yield();
                result = GetAwaiter(value4);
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
              if ((EnsureNotNull(value2).x | 0) >= 0) {
                merged = EnsureNotNull(value2).x;
              } else {
                result2 = null;
                merged = result2;
              }
              result2 = merged;
              value3 = NullableDefault(result2, this.y);
            } catch ($caught) {
              const value5 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value5);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            let result2;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result2 = EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0);
                  result = GetAwaiter(result2);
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result2 = EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2);
                result = GetAwaiter(result2);
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { NullableDefault } from "./bcl/NullableModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, TaskFromResult } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let result2;
            let result3 = null;
            let merged;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              $join0: {
                if (value) {
                  if (this.y) {
                    result = EnsureNotNull(value2).x;
                    break $join0;
                  }
                  if ((EnsureNotNull(value2).x | 0) >= 0) {
                    merged = EnsureNotNull(value2).x;
                  } else {
                    result3 = null;
                    merged = result3;
                  }
                  result3 = merged;
                  result2 = GetAwaiter(TagTask(TaskFromResult(NullableDefault(result3, this.y)), "System.Threading.Tasks.Task<System.Int32>"));
                  if (!IsAwaiterCompleted(result2)) {
                    this.$state = 0;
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
                  this.$state = -1 | 0;
                }
                result = GetAwaiterResult(result2);
              }
              value3 = result;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0));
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
          }
          $local$Run$G$1(arg1) {
            let result = null;
            let merged;
            if ((EnsureNotNull(this).x | 0) >= 0) {
              merged = EnsureNotNull(this).x;
            } else {
              result = null;
              merged = result;
            }
            result = merged;
            return NullableDefault(result, arg1.get().y);
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          _3C_3E8__1 = new Probe$Closure0_1;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c._3C_3E8__1 = Clone($source._3C_3E8__1, $c._3C_3E8__1);
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let value4;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              if (value) {
                this._3C_3E8__1.y = this.y | 0;
                value4 = Yield();
                result = GetAwaiter(value4);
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
              value3 = Probe$Closure0_0.prototype.$local$Run$G$1.call(value2, CreateReference(() => this._3C_3E8__1, $v => {
                this._3C_3E8__1 = Clone($v, this._3C_3E8__1);
              }));
            } catch ($caught) {
              const value5 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value5);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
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

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0));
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { NullableDefault } from "./bcl/NullableModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, ConfigureAwait, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, TaskFromResult } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let result2 = null;
            let value4;
            let merged;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              if (value) {
                if ((EnsureNotNull(value2).x | 0) >= 0) {
                  merged = EnsureNotNull(value2).x;
                } else {
                  result2 = null;
                  merged = result2;
                }
                result2 = merged;
                value4 = ConfigureAwait(TagTask(TaskFromResult(NullableDefault(result2, this.y)), "System.Threading.Tasks.Task<System.Int32>"), 0);
                result = GetAwaiter(value4);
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
              value3 = GetAwaiterResult(result);
            } catch ($caught) {
              const value5 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value5);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0));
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let value4;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              if (value) {
                value4 = Yield();
                result = GetAwaiter(value4);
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
              const x = EnsureNotNull(value2).x;
              EnsureNotNull(value2).x = x + 1 | 0;
              value3 = TupleGet(TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, this.y]), 1) + this.y | 0;
            } catch ($caught) {
              const value5 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value5);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0));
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0(y) {
            let value = new _3C_3CRun_3Eb__0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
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
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eb__0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let value4;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              if (value) {
                value4 = Yield();
                result = GetAwaiter(value4);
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
              const x = EnsureNotNull(value2).x;
              EnsureNotNull(value2).x = x + 1 | 0;
              value3 = TupleGet(TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, this.y]), 1) + this.y | 0;
            } catch ($caught) {
              const value5 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value5);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $local$F$2 = null;
          $state = 0;
          _3C_3E7__wrap2 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$local$F$2 = $source.$local$F$2;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap2 = $source._3C_3E7__wrap2;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  this.$local$F$2 = CreateDelegate(this._3C_3E8__1, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/System.Threading.Tasks.Task`1<int32><int32>|", "System.Func<System.Int32, System.Threading.Tasks.Task<System.Int32>>", 2, 1);
                  result = GetAwaiter(EnsureNotNull(this.$local$F$2)(0));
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
                this._3C_3E7__wrap2 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this.$local$F$2)(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap2 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              this.$local$F$2 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
            this.$local$F$2 = null;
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
        import { ExceptionCapture, ExceptionDispatchThrow } from "./bcl/ExceptionModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          _3C_3E7__wrap1 = null;
          _3C_3E7__wrap2 = 0;
          _3C_3E7__wrap3 = 0;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E7__wrap2 = $source._3C_3E7__wrap2;
            $c._3C_3E7__wrap3 = $source._3C_3E7__wrap3;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let value4;
            let value7;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              if (value) {
                this._3C_3E7__wrap1 = null;
                this._3C_3E7__wrap2 = 0;
                try {
                  const x2 = EnsureNotNull(value2).x;
                  EnsureNotNull(value2).x = x2 + 1 | 0;
                  const value8 = TupleGet(TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x2, this.y]), 1) + this.y | 0;
                  this._3C_3E7__wrap3 = value8 | 0;
                  this._3C_3E7__wrap2 = 1;
                } catch ($caught) {
                  this._3C_3E7__wrap1 = $caught;
                }
                value4 = Yield();
                result = GetAwaiter(value4);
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
              const x = EnsureNotNull(value2).x;
              EnsureNotNull(value2).x = x + 1 | 0;
              const value6 = this._3C_3E7__wrap1;
              if ((value6 ?? null) !== null) {
                ExceptionDispatchThrow(ExceptionCapture(IsInstance(value6, "System.Exception") ?? (value7 = EnsureNotNull(value6), (() => {
                  throw value7;
                })())));
              }
              if ((this._3C_3E7__wrap2 | 0) !== 1) {
                this._3C_3E7__wrap1 = null;
                throw EnsureNotNull(null);
              }
              value3 = this._3C_3E7__wrap3;
            } catch ($caught) {
              const value5 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value5);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0));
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { CreateReference, EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let result;
            let result2;
            let value3;
            let value5;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              $exit2: {
                $join1: {
                  $join0: {
                    if (!value) {
                      result2 = this.$awaiter1;
                      this.$awaiter1 = null;
                      this.$state = -1 | 0;
                      break $join1;
                    }
                    try {
                      result = DivideInt32(6, this.y);
                    } catch ($caught) {
                      if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                        value5 = 1;
                        break $join0;
                      } else
                        throw $caught;
                    }
                    break $exit2;
                  }
                  if (value5 === 1) {
                    value3 = Yield();
                    result2 = GetAwaiter(value3);
                    if (!IsAwaiterCompleted(result2)) {
                      this.$state = 0;
                      this.$awaiter1 = result2;
                      AwaitAsync(CreateReference(() => this.$builder, $v => {
                        this.$builder = $v;
                      }), CreateReference(() => result2, $v => {
                        result2 = $v;
                      }), this, $sm => $sm.MoveNext());
                      return;
                    }
                    break $join1;
                  }
                  throw EnsureNotNull(null);
                }
                GetAwaiterResult(result2);
                const x = EnsureNotNull(value2).x;
                EnsureNotNull(value2).x = x + 1 | 0;
                result = TupleGet(TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, this.y]), 1) + this.y | 0;
              }
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, result);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0));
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return GetAsyncTask(value.$builder);
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let value4;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              if (value) {
                value4 = Yield();
                result = GetAwaiter(value4);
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
              const x = EnsureNotNull(value2).x;
              EnsureNotNull(value2).x = x + 1 | 0;
              value3 = TupleGet(TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, this.y]), 1) + this.y | 0;
            } catch ($caught) {
              const value5 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value5);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            let result2;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result2 = EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0);
                  result = GetAwaiter(result2);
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result2 = EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2);
                result = GetAwaiter(result2);
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, TaskFromResult } from "./bcl/TaskModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let result2;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              $join0: {
                if (value) {
                  if (this.y) {
                    result = EnsureNotNull(value2).x;
                    break $join0;
                  }
                  const x = EnsureNotNull(value2).x;
                  EnsureNotNull(value2).x = x + 1 | 0;
                  result2 = GetAwaiter(TagTask(TaskFromResult(TupleGet(TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, this.y]), 1) + this.y | 0), "System.Threading.Tasks.Task<System.Int32>"));
                  if (!IsAwaiterCompleted(result2)) {
                    this.$state = 0;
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
                  this.$state = -1 | 0;
                }
                result = GetAwaiterResult(result2);
              }
              value3 = result;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0));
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
          }
          $local$Run$G$1(arg1) {
            const x = EnsureNotNull(this).x;
            EnsureNotNull(this).x = x + 1 | 0;
            return TupleGet(TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, arg1.get().y]), 1) + arg1.get().y | 0;
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          _3C_3E8__1 = new Probe$Closure0_1;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c._3C_3E8__1 = Clone($source._3C_3E8__1, $c._3C_3E8__1);
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let value4;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              if (value) {
                this._3C_3E8__1.y = this.y | 0;
                value4 = Yield();
                result = GetAwaiter(value4);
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
              value3 = Probe$Closure0_0.prototype.$local$Run$G$1.call(value2, CreateReference(() => this._3C_3E8__1, $v => {
                this._3C_3E8__1 = Clone($v, this._3C_3E8__1);
              }));
            } catch ($caught) {
              const value5 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value5);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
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

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0));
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, ConfigureAwait, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, TaskFromResult } from "./bcl/TaskModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let value4;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              if (value) {
                const x = EnsureNotNull(value2).x;
                EnsureNotNull(value2).x = x + 1 | 0;
                value4 = ConfigureAwait(TagTask(TaskFromResult(TupleGet(TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, this.y]), 1) + this.y | 0), "System.Threading.Tasks.Task<System.Int32>"), 0);
                result = GetAwaiter(value4);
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
              value3 = GetAwaiterResult(result);
            } catch ($caught) {
              const value5 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value5);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0));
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let value4;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              if (value) {
                value4 = Yield();
                result = GetAwaiter(value4);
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
              value3 = EnsureNotNull(value2).x << this.y ^ EnsureNotNull(value2).x;
            } catch ($caught) {
              const value5 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value5);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0));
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0(y) {
            let value = new _3C_3CRun_3Eb__0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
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
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eb__0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let value4;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              if (value) {
                value4 = Yield();
                result = GetAwaiter(value4);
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
              value3 = EnsureNotNull(value2).x << this.y ^ EnsureNotNull(value2).x;
            } catch ($caught) {
              const value5 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value5);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $local$F$2 = null;
          $state = 0;
          _3C_3E7__wrap2 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$local$F$2 = $source.$local$F$2;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap2 = $source._3C_3E7__wrap2;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  this.$local$F$2 = CreateDelegate(this._3C_3E8__1, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/System.Threading.Tasks.Task`1<int32><int32>|", "System.Func<System.Int32, System.Threading.Tasks.Task<System.Int32>>", 2, 1);
                  result = GetAwaiter(EnsureNotNull(this.$local$F$2)(0));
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
                this._3C_3E7__wrap2 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this.$local$F$2)(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap2 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              this.$local$F$2 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
            this.$local$F$2 = null;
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
        import { ExceptionCapture, ExceptionDispatchThrow } from "./bcl/ExceptionModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          _3C_3E7__wrap1 = null;
          _3C_3E7__wrap2 = 0;
          _3C_3E7__wrap3 = 0;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E7__wrap2 = $source._3C_3E7__wrap2;
            $c._3C_3E7__wrap3 = $source._3C_3E7__wrap3;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let value4;
            let value7;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              if (value) {
                this._3C_3E7__wrap1 = null;
                this._3C_3E7__wrap2 = 0;
                try {
                  this._3C_3E7__wrap3 = EnsureNotNull(value2).x << this.y ^ EnsureNotNull(value2).x;
                  this._3C_3E7__wrap2 = 1;
                } catch ($caught) {
                  this._3C_3E7__wrap1 = $caught;
                }
                value4 = Yield();
                result = GetAwaiter(value4);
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
              const x = EnsureNotNull(value2).x;
              EnsureNotNull(value2).x = x + 1 | 0;
              const value6 = this._3C_3E7__wrap1;
              if ((value6 ?? null) !== null) {
                ExceptionDispatchThrow(ExceptionCapture(IsInstance(value6, "System.Exception") ?? (value7 = EnsureNotNull(value6), (() => {
                  throw value7;
                })())));
              }
              if ((this._3C_3E7__wrap2 | 0) !== 1) {
                this._3C_3E7__wrap1 = null;
                throw EnsureNotNull(null);
              }
              value3 = this._3C_3E7__wrap3;
            } catch ($caught) {
              const value5 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value5);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0));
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { CreateReference, EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let result;
            let result2;
            let value3;
            let value5;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              $exit2: {
                $join1: {
                  $join0: {
                    if (!value) {
                      result2 = this.$awaiter1;
                      this.$awaiter1 = null;
                      this.$state = -1 | 0;
                      break $join1;
                    }
                    try {
                      result = DivideInt32(6, this.y);
                    } catch ($caught) {
                      if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                        value5 = 1;
                        break $join0;
                      } else
                        throw $caught;
                    }
                    break $exit2;
                  }
                  if (value5 === 1) {
                    value3 = Yield();
                    result2 = GetAwaiter(value3);
                    if (!IsAwaiterCompleted(result2)) {
                      this.$state = 0;
                      this.$awaiter1 = result2;
                      AwaitAsync(CreateReference(() => this.$builder, $v => {
                        this.$builder = $v;
                      }), CreateReference(() => result2, $v => {
                        result2 = $v;
                      }), this, $sm => $sm.MoveNext());
                      return;
                    }
                    break $join1;
                  }
                  throw EnsureNotNull(null);
                }
                GetAwaiterResult(result2);
                result = EnsureNotNull(value2).x << this.y ^ EnsureNotNull(value2).x;
              }
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, result);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0));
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return GetAsyncTask(value.$builder);
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let value4;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              if (value) {
                value4 = Yield();
                result = GetAwaiter(value4);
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
              value3 = EnsureNotNull(value2).x << this.y ^ EnsureNotNull(value2).x;
            } catch ($caught) {
              const value5 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value5);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            let result2;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result2 = EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0);
                  result = GetAwaiter(result2);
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result2 = EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2);
                result = GetAwaiter(result2);
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, TaskFromResult } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let result2;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              $join0: {
                if (value) {
                  if (this.y) {
                    result = EnsureNotNull(value2).x;
                    break $join0;
                  }
                  result2 = GetAwaiter(TagTask(TaskFromResult(EnsureNotNull(value2).x << this.y ^ EnsureNotNull(value2).x), "System.Threading.Tasks.Task<System.Int32>"));
                  if (!IsAwaiterCompleted(result2)) {
                    this.$state = 0;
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
                  this.$state = -1 | 0;
                }
                result = GetAwaiterResult(result2);
              }
              value3 = result;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0));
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
          }
          $local$Run$G$1(arg1) {
            return EnsureNotNull(this).x << arg1.get().y ^ EnsureNotNull(this).x;
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          _3C_3E8__1 = new Probe$Closure0_1;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c._3C_3E8__1 = Clone($source._3C_3E8__1, $c._3C_3E8__1);
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let value4;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              if (value) {
                this._3C_3E8__1.y = this.y | 0;
                value4 = Yield();
                result = GetAwaiter(value4);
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
              value3 = Probe$Closure0_0.prototype.$local$Run$G$1.call(value2, CreateReference(() => this._3C_3E8__1, $v => {
                this._3C_3E8__1 = Clone($v, this._3C_3E8__1);
              }));
            } catch ($caught) {
              const value5 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value5);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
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

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0));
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, ConfigureAwait, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, TaskFromResult } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let value4;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              if (value) {
                value4 = ConfigureAwait(TagTask(TaskFromResult(EnsureNotNull(value2).x << this.y ^ EnsureNotNull(value2).x), "System.Threading.Tasks.Task<System.Int32>"), 0);
                result = GetAwaiter(value4);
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
              value3 = GetAwaiterResult(result);
            } catch ($caught) {
              const value5 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value5);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0));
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let value4;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              if (value) {
                value4 = Yield();
                result = GetAwaiter(value4);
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
              value3 = !((EnsureNotNull(value2).x | 0) < 0) && (EnsureNotNull(value2).x | 0) < 3 ? this.y : EnsureNotNull(value2).x;
            } catch ($caught) {
              const value5 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value5);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0));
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0(y) {
            let value = new _3C_3CRun_3Eb__0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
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
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eb__0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let value4;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              if (value) {
                value4 = Yield();
                result = GetAwaiter(value4);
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
              value3 = !((EnsureNotNull(value2).x | 0) < 0) && (EnsureNotNull(value2).x | 0) < 3 ? this.y : EnsureNotNull(value2).x;
            } catch ($caught) {
              const value5 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value5);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $local$F$2 = null;
          $state = 0;
          _3C_3E7__wrap2 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$local$F$2 = $source.$local$F$2;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap2 = $source._3C_3E7__wrap2;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  this.$local$F$2 = CreateDelegate(this._3C_3E8__1, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/System.Threading.Tasks.Task`1<int32><int32>|", "System.Func<System.Int32, System.Threading.Tasks.Task<System.Int32>>", 2, 1);
                  result = GetAwaiter(EnsureNotNull(this.$local$F$2)(0));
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
                this._3C_3E7__wrap2 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this.$local$F$2)(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap2 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              this.$local$F$2 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
            this.$local$F$2 = null;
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
        import { ExceptionCapture, ExceptionDispatchThrow } from "./bcl/ExceptionModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          _3C_3E7__wrap1 = null;
          _3C_3E7__wrap2 = 0;
          _3C_3E7__wrap3 = 0;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E7__wrap2 = $source._3C_3E7__wrap2;
            $c._3C_3E7__wrap3 = $source._3C_3E7__wrap3;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let value4;
            let value7;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              if (value) {
                this._3C_3E7__wrap1 = null;
                this._3C_3E7__wrap2 = 0;
                try {
                  const reference = CreateReference(() => this, $v => {
                    Clone($v, this);
                  });
                  const result2 = !((EnsureNotNull(value2).x | 0) < 0) && (EnsureNotNull(value2).x | 0) < 3 ? this.y : EnsureNotNull(value2).x;
                  reference.get()._3C_3E7__wrap3 = result2 | 0;
                  this._3C_3E7__wrap2 = 1;
                } catch ($caught) {
                  this._3C_3E7__wrap1 = $caught;
                }
                value4 = Yield();
                result = GetAwaiter(value4);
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
              const x = EnsureNotNull(value2).x;
              EnsureNotNull(value2).x = x + 1 | 0;
              const value6 = this._3C_3E7__wrap1;
              if ((value6 ?? null) !== null) {
                ExceptionDispatchThrow(ExceptionCapture(IsInstance(value6, "System.Exception") ?? (value7 = EnsureNotNull(value6), (() => {
                  throw value7;
                })())));
              }
              if ((this._3C_3E7__wrap2 | 0) !== 1) {
                this._3C_3E7__wrap1 = null;
                throw EnsureNotNull(null);
              }
              value3 = this._3C_3E7__wrap3;
            } catch ($caught) {
              const value5 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value5);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0));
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { CreateReference, EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let result;
            let result2;
            let value3;
            let value5;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              $exit2: {
                $join1: {
                  $join0: {
                    if (!value) {
                      result2 = this.$awaiter1;
                      this.$awaiter1 = null;
                      this.$state = -1 | 0;
                      break $join1;
                    }
                    try {
                      result = DivideInt32(6, this.y);
                    } catch ($caught) {
                      if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                        value5 = 1;
                        break $join0;
                      } else
                        throw $caught;
                    }
                    break $exit2;
                  }
                  if (value5 === 1) {
                    value3 = Yield();
                    result2 = GetAwaiter(value3);
                    if (!IsAwaiterCompleted(result2)) {
                      this.$state = 0;
                      this.$awaiter1 = result2;
                      AwaitAsync(CreateReference(() => this.$builder, $v => {
                        this.$builder = $v;
                      }), CreateReference(() => result2, $v => {
                        result2 = $v;
                      }), this, $sm => $sm.MoveNext());
                      return;
                    }
                    break $join1;
                  }
                  throw EnsureNotNull(null);
                }
                GetAwaiterResult(result2);
                result = !((EnsureNotNull(value2).x | 0) < 0) && (EnsureNotNull(value2).x | 0) < 3 ? this.y : EnsureNotNull(value2).x;
              }
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, result);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0));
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return GetAsyncTask(value.$builder);
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let value4;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              if (value) {
                value4 = Yield();
                result = GetAwaiter(value4);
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
              value3 = !((EnsureNotNull(value2).x | 0) < 0) && (EnsureNotNull(value2).x | 0) < 3 ? this.y : EnsureNotNull(value2).x;
            } catch ($caught) {
              const value5 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value5);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            let result2;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result2 = EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0);
                  result = GetAwaiter(result2);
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result2 = EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2);
                result = GetAwaiter(result2);
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, TaskFromResult } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let result2;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              $join0: {
                if (value) {
                  if (this.y) {
                    result = EnsureNotNull(value2).x;
                    break $join0;
                  }
                  result2 = GetAwaiter(TagTask(TaskFromResult(!((EnsureNotNull(value2).x | 0) < 0) && (EnsureNotNull(value2).x | 0) < 3 ? this.y : EnsureNotNull(value2).x), "System.Threading.Tasks.Task<System.Int32>"));
                  if (!IsAwaiterCompleted(result2)) {
                    this.$state = 0;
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
                  this.$state = -1 | 0;
                }
                result = GetAwaiterResult(result2);
              }
              value3 = result;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0));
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
          }
          $local$Run$G$1(arg1) {
            return (EnsureNotNull(this).x | 0) < 0 || (EnsureNotNull(this).x | 0) >= 3 ? EnsureNotNull(this).x : arg1.get().y;
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          _3C_3E8__1 = new Probe$Closure0_1;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c._3C_3E8__1 = Clone($source._3C_3E8__1, $c._3C_3E8__1);
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let value4;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              if (value) {
                this._3C_3E8__1.y = this.y | 0;
                value4 = Yield();
                result = GetAwaiter(value4);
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
              value3 = Probe$Closure0_0.prototype.$local$Run$G$1.call(value2, CreateReference(() => this._3C_3E8__1, $v => {
                this._3C_3E8__1 = Clone($v, this._3C_3E8__1);
              }));
            } catch ($caught) {
              const value5 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value5);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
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

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0));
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, ConfigureAwait, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, TaskFromResult } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let value4;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              if (value) {
                value4 = ConfigureAwait(TagTask(TaskFromResult(!((EnsureNotNull(value2).x | 0) < 0) && (EnsureNotNull(value2).x | 0) < 3 ? this.y : EnsureNotNull(value2).x), "System.Threading.Tasks.Task<System.Int32>"), 0);
                result = GetAwaiter(value4);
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
              value3 = GetAwaiterResult(result);
            } catch ($caught) {
              const value5 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value5);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0));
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let value4;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              if (value) {
                value4 = Yield();
                result = GetAwaiter(value4);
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
              const x = EnsureNotNull(value2).x;
              EnsureNotNull(value2).x = x + 1 | 0;
              const value6 = Math.imul(x, 10);
              const value7 = EnsureNotNull(value2).x + this.y | 0;
              EnsureNotNull(value2).x = value7 | 0;
              value3 = value6 + value7 | 0;
            } catch ($caught) {
              const value5 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value5);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0));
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0(y) {
            let value = new _3C_3CRun_3Eb__0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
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
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eb__0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let value4;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              if (value) {
                value4 = Yield();
                result = GetAwaiter(value4);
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
              const x = EnsureNotNull(value2).x;
              EnsureNotNull(value2).x = x + 1 | 0;
              const value6 = Math.imul(x, 10);
              const value7 = EnsureNotNull(value2).x + this.y | 0;
              EnsureNotNull(value2).x = value7 | 0;
              value3 = value6 + value7 | 0;
            } catch ($caught) {
              const value5 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value5);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $local$F$2 = null;
          $state = 0;
          _3C_3E7__wrap2 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$local$F$2 = $source.$local$F$2;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap2 = $source._3C_3E7__wrap2;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  this.$local$F$2 = CreateDelegate(this._3C_3E8__1, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/System.Threading.Tasks.Task`1<int32><int32>|", "System.Func<System.Int32, System.Threading.Tasks.Task<System.Int32>>", 2, 1);
                  result = GetAwaiter(EnsureNotNull(this.$local$F$2)(0));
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
                this._3C_3E7__wrap2 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this.$local$F$2)(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap2 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              this.$local$F$2 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
            this.$local$F$2 = null;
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
        import { ExceptionCapture, ExceptionDispatchThrow } from "./bcl/ExceptionModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          _3C_3E7__wrap1 = null;
          _3C_3E7__wrap2 = 0;
          _3C_3E7__wrap3 = 0;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E7__wrap2 = $source._3C_3E7__wrap2;
            $c._3C_3E7__wrap3 = $source._3C_3E7__wrap3;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let value4;
            let value7;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              if (value) {
                this._3C_3E7__wrap1 = null;
                this._3C_3E7__wrap2 = 0;
                try {
                  const x2 = EnsureNotNull(value2).x;
                  EnsureNotNull(value2).x = x2 + 1 | 0;
                  const value10 = Math.imul(x2, 10);
                  const value9 = EnsureNotNull(value2).x + this.y | 0;
                  EnsureNotNull(value2).x = value9 | 0;
                  const value8 = value10 + value9 | 0;
                  this._3C_3E7__wrap3 = value8 | 0;
                  this._3C_3E7__wrap2 = 1;
                } catch ($caught) {
                  this._3C_3E7__wrap1 = $caught;
                }
                value4 = Yield();
                result = GetAwaiter(value4);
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
              const x = EnsureNotNull(value2).x;
              EnsureNotNull(value2).x = x + 1 | 0;
              const value6 = this._3C_3E7__wrap1;
              if ((value6 ?? null) !== null) {
                ExceptionDispatchThrow(ExceptionCapture(IsInstance(value6, "System.Exception") ?? (value7 = EnsureNotNull(value6), (() => {
                  throw value7;
                })())));
              }
              if ((this._3C_3E7__wrap2 | 0) !== 1) {
                this._3C_3E7__wrap1 = null;
                throw EnsureNotNull(null);
              }
              value3 = this._3C_3E7__wrap3;
            } catch ($caught) {
              const value5 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value5);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0));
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { CreateReference, EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let result;
            let result2;
            let value3;
            let value5;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              $exit2: {
                $join1: {
                  $join0: {
                    if (!value) {
                      result2 = this.$awaiter1;
                      this.$awaiter1 = null;
                      this.$state = -1 | 0;
                      break $join1;
                    }
                    try {
                      result = DivideInt32(6, this.y);
                    } catch ($caught) {
                      if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                        value5 = 1;
                        break $join0;
                      } else
                        throw $caught;
                    }
                    break $exit2;
                  }
                  if (value5 === 1) {
                    value3 = Yield();
                    result2 = GetAwaiter(value3);
                    if (!IsAwaiterCompleted(result2)) {
                      this.$state = 0;
                      this.$awaiter1 = result2;
                      AwaitAsync(CreateReference(() => this.$builder, $v => {
                        this.$builder = $v;
                      }), CreateReference(() => result2, $v => {
                        result2 = $v;
                      }), this, $sm => $sm.MoveNext());
                      return;
                    }
                    break $join1;
                  }
                  throw EnsureNotNull(null);
                }
                GetAwaiterResult(result2);
                const x = EnsureNotNull(value2).x;
                EnsureNotNull(value2).x = x + 1 | 0;
                const value7 = Math.imul(x, 10);
                const value6 = EnsureNotNull(value2).x + this.y | 0;
                EnsureNotNull(value2).x = value6 | 0;
                result = value7 + value6 | 0;
              }
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, result);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0));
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return GetAsyncTask(value.$builder);
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let value4;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              if (value) {
                value4 = Yield();
                result = GetAwaiter(value4);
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
              const x = EnsureNotNull(value2).x;
              EnsureNotNull(value2).x = x + 1 | 0;
              const value6 = Math.imul(x, 10);
              const value7 = EnsureNotNull(value2).x + this.y | 0;
              EnsureNotNull(value2).x = value7 | 0;
              value3 = value6 + value7 | 0;
            } catch ($caught) {
              const value5 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value5);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            let result2;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result2 = EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0);
                  result = GetAwaiter(result2);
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result2 = EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2);
                result = GetAwaiter(result2);
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, TaskFromResult } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let result2;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              $join0: {
                if (value) {
                  if (this.y) {
                    result = EnsureNotNull(value2).x;
                    break $join0;
                  }
                  const x = EnsureNotNull(value2).x;
                  EnsureNotNull(value2).x = x + 1 | 0;
                  const value6 = Math.imul(x, 10);
                  const value5 = EnsureNotNull(value2).x + this.y | 0;
                  EnsureNotNull(value2).x = value5 | 0;
                  result2 = GetAwaiter(TagTask(TaskFromResult(value6 + value5 | 0), "System.Threading.Tasks.Task<System.Int32>"));
                  if (!IsAwaiterCompleted(result2)) {
                    this.$state = 0;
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
                  this.$state = -1 | 0;
                }
                result = GetAwaiterResult(result2);
              }
              value3 = result;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0));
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
          }
          $local$Run$G$1(arg1) {
            const x = EnsureNotNull(this).x;
            EnsureNotNull(this).x = x + 1 | 0;
            const value2 = Math.imul(x, 10);
            const value = EnsureNotNull(this).x + arg1.get().y | 0;
            EnsureNotNull(this).x = value | 0;
            return value2 + value | 0;
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          _3C_3E8__1 = new Probe$Closure0_1;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c._3C_3E8__1 = Clone($source._3C_3E8__1, $c._3C_3E8__1);
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let value4;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              if (value) {
                this._3C_3E8__1.y = this.y | 0;
                value4 = Yield();
                result = GetAwaiter(value4);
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
              value3 = Probe$Closure0_0.prototype.$local$Run$G$1.call(value2, CreateReference(() => this._3C_3E8__1, $v => {
                this._3C_3E8__1 = Clone($v, this._3C_3E8__1);
              }));
            } catch ($caught) {
              const value5 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value5);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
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

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0));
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, ConfigureAwait, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, TaskFromResult } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let value4;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              if (value) {
                const x = EnsureNotNull(value2).x;
                EnsureNotNull(value2).x = x + 1 | 0;
                const value7 = Math.imul(x, 10);
                const value6 = EnsureNotNull(value2).x + this.y | 0;
                EnsureNotNull(value2).x = value6 | 0;
                value4 = ConfigureAwait(TagTask(TaskFromResult(value7 + value6 | 0), "System.Threading.Tasks.Task<System.Int32>"), 0);
                result = GetAwaiter(value4);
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
              value3 = GetAwaiterResult(result);
            } catch ($caught) {
              const value5 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value5);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0));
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let value4;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              if (value) {
                value4 = Yield();
                result = GetAwaiter(value4);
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
              value3 = this.y ? DivideInt32(EnsureNotNull(value2).x, this.y) : EnsureNotNull(value2).x;
            } catch ($caught) {
              const value5 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value5);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0));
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0(y) {
            let value = new _3C_3CRun_3Eb__0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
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
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eb__0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let value4;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              if (value) {
                value4 = Yield();
                result = GetAwaiter(value4);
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
              value3 = this.y ? DivideInt32(EnsureNotNull(value2).x, this.y) : EnsureNotNull(value2).x;
            } catch ($caught) {
              const value5 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value5);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $local$F$2 = null;
          $state = 0;
          _3C_3E7__wrap2 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$local$F$2 = $source.$local$F$2;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap2 = $source._3C_3E7__wrap2;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  this.$local$F$2 = CreateDelegate(this._3C_3E8__1, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/System.Threading.Tasks.Task`1<int32><int32>|", "System.Func<System.Int32, System.Threading.Tasks.Task<System.Int32>>", 2, 1);
                  result = GetAwaiter(EnsureNotNull(this.$local$F$2)(0));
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
                this._3C_3E7__wrap2 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this.$local$F$2)(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap2 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              this.$local$F$2 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
            this.$local$F$2 = null;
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
        import { ExceptionCapture, ExceptionDispatchThrow } from "./bcl/ExceptionModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { Clone, CreateReference, EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          _3C_3E7__wrap1 = null;
          _3C_3E7__wrap2 = 0;
          _3C_3E7__wrap3 = 0;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E7__wrap2 = $source._3C_3E7__wrap2;
            $c._3C_3E7__wrap3 = $source._3C_3E7__wrap3;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let value4;
            let value7;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              if (value) {
                this._3C_3E7__wrap1 = null;
                this._3C_3E7__wrap2 = 0;
                try {
                  const reference = CreateReference(() => this, $v => {
                    Clone($v, this);
                  });
                  const result2 = this.y ? DivideInt32(EnsureNotNull(value2).x, this.y) : EnsureNotNull(value2).x;
                  reference.get()._3C_3E7__wrap3 = result2 | 0;
                  this._3C_3E7__wrap2 = 1;
                } catch ($caught) {
                  this._3C_3E7__wrap1 = $caught;
                }
                value4 = Yield();
                result = GetAwaiter(value4);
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
              const x = EnsureNotNull(value2).x;
              EnsureNotNull(value2).x = x + 1 | 0;
              const value6 = this._3C_3E7__wrap1;
              if ((value6 ?? null) !== null) {
                ExceptionDispatchThrow(ExceptionCapture(IsInstance(value6, "System.Exception") ?? (value7 = EnsureNotNull(value6), (() => {
                  throw value7;
                })())));
              }
              if ((this._3C_3E7__wrap2 | 0) !== 1) {
                this._3C_3E7__wrap1 = null;
                throw EnsureNotNull(null);
              }
              value3 = this._3C_3E7__wrap3;
            } catch ($caught) {
              const value5 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value5);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0));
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { CreateReference, EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let result;
            let result2;
            let value3;
            let value5;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              $exit2: {
                $join1: {
                  $join0: {
                    if (!value) {
                      result2 = this.$awaiter1;
                      this.$awaiter1 = null;
                      this.$state = -1 | 0;
                      break $join1;
                    }
                    try {
                      result = DivideInt32(6, this.y);
                    } catch ($caught) {
                      if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                        value5 = 1;
                        break $join0;
                      } else
                        throw $caught;
                    }
                    break $exit2;
                  }
                  if (value5 === 1) {
                    value3 = Yield();
                    result2 = GetAwaiter(value3);
                    if (!IsAwaiterCompleted(result2)) {
                      this.$state = 0;
                      this.$awaiter1 = result2;
                      AwaitAsync(CreateReference(() => this.$builder, $v => {
                        this.$builder = $v;
                      }), CreateReference(() => result2, $v => {
                        result2 = $v;
                      }), this, $sm => $sm.MoveNext());
                      return;
                    }
                    break $join1;
                  }
                  throw EnsureNotNull(null);
                }
                GetAwaiterResult(result2);
                result = this.y ? DivideInt32(EnsureNotNull(value2).x, this.y) : EnsureNotNull(value2).x;
              }
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, result);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0));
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return GetAsyncTask(value.$builder);
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let value4;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              if (value) {
                value4 = Yield();
                result = GetAwaiter(value4);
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
              value3 = this.y ? DivideInt32(EnsureNotNull(value2).x, this.y) : EnsureNotNull(value2).x;
            } catch ($caught) {
              const value5 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value5);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            let result2;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result2 = EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0);
                  result = GetAwaiter(result2);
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result2 = EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2);
                result = GetAwaiter(result2);
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, TaskFromResult } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let result2;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              $join0: {
                if (value) {
                  if (this.y) {
                    result = EnsureNotNull(value2).x;
                    break $join0;
                  }
                  result2 = GetAwaiter(TagTask(TaskFromResult(this.y ? DivideInt32(EnsureNotNull(value2).x, this.y) : EnsureNotNull(value2).x), "System.Threading.Tasks.Task<System.Int32>"));
                  if (!IsAwaiterCompleted(result2)) {
                    this.$state = 0;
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
                  this.$state = -1 | 0;
                }
                result = GetAwaiterResult(result2);
              }
              value3 = result;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0));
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
          }
          $local$Run$G$1(arg1) {
            return arg1.get().y ? DivideInt32(EnsureNotNull(this).x, arg1.get().y) : EnsureNotNull(this).x;
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          _3C_3E8__1 = new Probe$Closure0_1;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c._3C_3E8__1 = Clone($source._3C_3E8__1, $c._3C_3E8__1);
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let value4;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              if (value) {
                this._3C_3E8__1.y = this.y | 0;
                value4 = Yield();
                result = GetAwaiter(value4);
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
              value3 = Probe$Closure0_0.prototype.$local$Run$G$1.call(value2, CreateReference(() => this._3C_3E8__1, $v => {
                this._3C_3E8__1 = Clone($v, this._3C_3E8__1);
              }));
            } catch ($caught) {
              const value5 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value5);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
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

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0));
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, ConfigureAwait, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, TaskFromResult } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$F$0(y) {
            let value = new _3C_3CRun_3Eg__F_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.y = y | 0;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
          }
        }

        class _3C_3CRun_3Eg__F_7C0_3Ed {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0/<<Run>g__F|0>d", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], _3C_3CRun_3Eg__F_7C0_3Ed.prototype, _3C_3CRun_3Eg__F_7C0_3Ed.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          y = 0;
          static $copy($source, $c) {
            $c ??= new _3C_3CRun_3Eg__F_7C0_3Ed;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            $c.y = $source.y;
            return $c;
          }
          MoveNext() {
            let value3;
            let result;
            let value4;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              if (value) {
                value4 = ConfigureAwait(TagTask(TaskFromResult(this.y ? DivideInt32(EnsureNotNull(value2).x, this.y) : EnsureNotNull(value2).x), "System.Threading.Tasks.Task<System.Int32>"), 0);
                result = GetAwaiter(value4);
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
              value3 = GetAwaiterResult(result);
            } catch ($caught) {
              const value5 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value5);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value3);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E8__1 = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E8__1 = $source._3C_3E8__1;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result = this.$awaiter1;
                    this.$awaiter1 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  this._3C_3E8__1 = Probe$Closure0_0.$new();
                  const value5 = this._3C_3E8__1;
                  const x = this.x;
                  EnsureNotNull(value5).x = x | 0;
                  result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(0));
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
                this._3C_3E7__wrap1 = Math.imul(GetAwaiterResult(result), 10) | 0;
                result = GetAwaiter(EnsureNotNull(this._3C_3E8__1).$local$Run$F$0(2));
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 1;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              const value3 = GetAwaiterResult(result);
              value2 = (this._3C_3E7__wrap1 + value3 | 0) + EnsureNotNull(this._3C_3E8__1).x | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              this._3C_3E8__1 = null;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            this._3C_3E8__1 = null;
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
}
