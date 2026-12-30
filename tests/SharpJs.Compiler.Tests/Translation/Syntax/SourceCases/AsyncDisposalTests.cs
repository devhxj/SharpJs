using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax.SourceCases;

public sealed class AsyncDisposalTests : SyntaxTest
{
    [Fact]
    public Task Nested() => Check(
        """
        static int trace;

        sealed class Lease(int id) : IAsyncDisposable, IDisposable
        {
            public void Dispose() => trace = trace * 10 + id;
            public async ValueTask DisposeAsync()
            {
                await Task.Yield();
                if (id < 0)
                    throw new InvalidOperationException();
                Dispose();
            }
        }

        public static async Task<int> Run(int x)
        {
            trace = x;
            try
            {
                await using var a = new Lease(1);
                await using var b = new Lease(2);
                await Task.Yield();
            }
            catch (ArgumentException)
            {
                trace += 100;
            }
            catch (InvalidOperationException)
            {
                trace += 200;
            }

            return trace;
        }
        """,
        """
        import { CreateException, ExceptionCapture, ExceptionDispatchThrow } from "./bcl/ExceptionModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CompleteAsyncBuilder, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Run$State2 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__2", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State2.prototype, Probe$Run$State2.$copy);
          }
          $awaiter1 = null;
          $awaiter2 = null;
          $builder = null;
          $local$a$2 = null;
          $local$b$3 = null;
          $state = 0;
          _3C_3E7__wrap3 = null;
          _3C_3E7__wrap4 = 0;
          _3C_3E7__wrap5 = null;
          _3C_3E7__wrap6 = 0;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State2;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$awaiter2 = $source.$awaiter2;
            $c.$builder = $source.$builder;
            $c.$local$a$2 = $source.$local$a$2;
            $c.$local$b$3 = $source.$local$b$3;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap3 = $source._3C_3E7__wrap3;
            $c._3C_3E7__wrap4 = $source._3C_3E7__wrap4;
            $c._3C_3E7__wrap5 = $source._3C_3E7__wrap5;
            $c._3C_3E7__wrap6 = $source._3C_3E7__wrap6;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let trace2;
            let result;
            let value2;
            let result2;
            let result3;
            let value6;
            let value7;
            const value = this.$state;
            try {
              if (!(value >>> 0 <= 2)) {
                __set_trace(this.x);
              }
              try {
                $join1: {
                  $join0: {
                    if (!(value >>> 0 <= 1)) {
                      if ((value | 0) === 2) {
                        result2 = this.$awaiter2;
                        this.$awaiter2 = null;
                        this.$state = -1 | 0;
                        break $join0;
                      }
                      this.$local$a$2 = Lease.$new(1);
                      this._3C_3E7__wrap3 = null;
                      this._3C_3E7__wrap4 = 0;
                    }
                    try {
                      $join3: {
                        $join2: {
                          if (value) {
                            if ((value | 0) === 1) {
                              result2 = this.$awaiter2;
                              this.$awaiter2 = null;
                              this.$state = -1 | 0;
                              break $join2;
                            }
                            this.$local$b$3 = Lease.$new(2);
                            this._3C_3E7__wrap5 = null;
                            this._3C_3E7__wrap6 = 0;
                          }
                          try {
                            if (value) {
                              value2 = Yield();
                              result = GetAwaiter(value2);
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
                          } catch ($caught) {
                            this._3C_3E7__wrap5 = $caught;
                          }
                          if ((this.$local$b$3 ?? null) !== null) {
                            result3 = EnsureNotNull(this.$local$b$3).DisposeAsync();
                            result2 = GetAwaiter(result3);
                            if (!IsAwaiterCompleted(result2)) {
                              this.$state = 1;
                              this.$awaiter2 = result2;
                              AwaitAsync(CreateReference(() => this.$builder, $v => {
                                this.$builder = $v;
                              }), CreateReference(() => result2, $v => {
                                result2 = $v;
                              }), this, $sm => $sm.MoveNext());
                              return;
                            }
                            break $join2;
                          }
                          break $join3;
                        }
                        GetAwaiterResult(result2);
                      }
                      const value4 = this._3C_3E7__wrap5;
                      if ((value4 ?? null) !== null) {
                        ExceptionDispatchThrow(ExceptionCapture(IsInstance(value4, "System.Exception") ?? (value7 = EnsureNotNull(value4), (() => {
                          throw value7;
                        })())));
                      }
                      this._3C_3E7__wrap5 = null;
                    } catch ($caught) {
                      this._3C_3E7__wrap3 = $caught;
                    }
                    if ((this.$local$a$2 ?? null) !== null) {
                      result3 = EnsureNotNull(this.$local$a$2).DisposeAsync();
                      result2 = GetAwaiter(result3);
                      if (!IsAwaiterCompleted(result2)) {
                        this.$state = 2;
                        this.$awaiter2 = result2;
                        AwaitAsync(CreateReference(() => this.$builder, $v => {
                          this.$builder = $v;
                        }), CreateReference(() => result2, $v => {
                          result2 = $v;
                        }), this, $sm => $sm.MoveNext());
                        return;
                      }
                      break $join0;
                    }
                    break $join1;
                  }
                  GetAwaiterResult(result2);
                }
                const value5 = this._3C_3E7__wrap3;
                if ((value5 ?? null) !== null) {
                  ExceptionDispatchThrow(ExceptionCapture(IsInstance(value5, "System.Exception") ?? (value6 = EnsureNotNull(value5), (() => {
                    throw value6;
                  })())));
                }
                this._3C_3E7__wrap3 = null;
                this.$local$a$2 = null;
                this.$local$b$3 = null;
              } catch ($caught) {
                if (IsInstance($caught, "System.ArgumentException") !== null) {
                  __set_trace(trace + 100 | 0);
                } else if (IsInstance($caught, "System.InvalidOperationException") !== null) {
                  __set_trace(trace + 200 | 0);
                } else
                  throw $caught;
              }
              trace2 = trace;
            } catch ($caught) {
              const value3 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value3);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, trace2);
          }
        }

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IAsyncDisposable", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          _3Cid_3EP = 0;
          static $new(id) {
            const $o = new Lease;
            $o.$ctor(id);
            return $o;
          }
          $ctor(id) {
            this._3Cid_3EP = id | 0;
          }
          Dispose() {
            __set_trace(Math.imul(trace, 10) + EnsureNotNull(this)._3Cid_3EP | 0);
          }
          DisposeAsync() {
            let value = new Probe_2FLease$DisposeAsync$State3;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return GetAsyncTask(value.$builder);
          }
        }

        class Probe_2FLease$DisposeAsync$State3 {
          constructor() {
            RegisterType(this, ["Probe/Lease/<DisposeAsync>d__3", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe_2FLease$DisposeAsync$State3.prototype, Probe_2FLease$DisposeAsync$State3.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          static $copy($source, $c) {
            $c ??= new Probe_2FLease$DisposeAsync$State3;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            return $c;
          }
          MoveNext() {
            let result;
            let value3;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              if (value) {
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
              if ((EnsureNotNull(value2)._3Cid_3EP | 0) < 0) {
                throw CreateException(["System.InvalidOperationException", "System.SystemException", "System.Exception", "System.Object"], "Operation is not valid due to the current state of the object.", null, null);
              }
              Lease.prototype.Dispose.call(value2);
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            CompleteAsyncBuilder(CreateReference(() => this.$builder, $v => {
              this.$builder = $v;
            }));
          }
        }

        let trace = 0;
        function __set_trace($v) {
          trace = $v | 0;
        }

        export function Run(x) {
          x = x | 0;
          let value = new Probe$Run$State2;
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
    public Task Throw() => Check(
        """
        static int trace;

        sealed class Lease(int id) : IAsyncDisposable, IDisposable
        {
            public void Dispose() => trace = trace * 10 + id;
            public async ValueTask DisposeAsync()
            {
                await Task.Yield();
                if (id < 0)
                    throw new InvalidOperationException();
                Dispose();
            }
        }

        public static async Task<int> Run(int x)
        {
            trace = x;
            try
            {
                await using var a = new Lease(1);
                if (x < 0)
                    throw new ArgumentException();
                await Task.Yield();
            }
            catch (ArgumentException)
            {
                trace += 100;
            }
            catch (InvalidOperationException)
            {
                trace += 200;
            }

            return trace;
        }
        """,
        """
        import { CreateException, ExceptionCapture, ExceptionDispatchThrow } from "./bcl/ExceptionModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CompleteAsyncBuilder, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Run$State2 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__2", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State2.prototype, Probe$Run$State2.$copy);
          }
          $awaiter1 = null;
          $awaiter2 = null;
          $builder = null;
          $local$a$2 = null;
          $state = 0;
          _3C_3E7__wrap2 = null;
          _3C_3E7__wrap3 = 0;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State2;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$awaiter2 = $source.$awaiter2;
            $c.$builder = $source.$builder;
            $c.$local$a$2 = $source.$local$a$2;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap2 = $source._3C_3E7__wrap2;
            $c._3C_3E7__wrap3 = $source._3C_3E7__wrap3;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let trace2;
            let result;
            let value2;
            let result2;
            let value3;
            let value6;
            const value = this.$state;
            try {
              if (!(value >>> 0 <= 1)) {
                __set_trace(this.x);
              }
              try {
                $join1: {
                  $join0: {
                    if (value) {
                      if ((value | 0) === 1) {
                        result2 = this.$awaiter2;
                        this.$awaiter2 = null;
                        this.$state = -1 | 0;
                        break $join0;
                      }
                      this.$local$a$2 = Lease.$new(1);
                      this._3C_3E7__wrap2 = null;
                      this._3C_3E7__wrap3 = 0;
                    }
                    try {
                      if (value) {
                        if ((this.x | 0) < 0) {
                          throw CreateException(["System.ArgumentException", "System.SystemException", "System.Exception", "System.Object"], "Value does not fall within the expected range.", null, null);
                        }
                        value2 = Yield();
                        result = GetAwaiter(value2);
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
                    } catch ($caught) {
                      this._3C_3E7__wrap2 = $caught;
                    }
                    if ((this.$local$a$2 ?? null) !== null) {
                      value3 = EnsureNotNull(this.$local$a$2).DisposeAsync();
                      result2 = GetAwaiter(value3);
                      if (!IsAwaiterCompleted(result2)) {
                        this.$state = 1;
                        this.$awaiter2 = result2;
                        AwaitAsync(CreateReference(() => this.$builder, $v => {
                          this.$builder = $v;
                        }), CreateReference(() => result2, $v => {
                          result2 = $v;
                        }), this, $sm => $sm.MoveNext());
                        return;
                      }
                      break $join0;
                    }
                    break $join1;
                  }
                  GetAwaiterResult(result2);
                }
                const value5 = this._3C_3E7__wrap2;
                if ((value5 ?? null) !== null) {
                  ExceptionDispatchThrow(ExceptionCapture(IsInstance(value5, "System.Exception") ?? (value6 = EnsureNotNull(value5), (() => {
                    throw value6;
                  })())));
                }
                this._3C_3E7__wrap2 = null;
                this.$local$a$2 = null;
              } catch ($caught) {
                if (IsInstance($caught, "System.ArgumentException") !== null) {
                  __set_trace(trace + 100 | 0);
                } else if (IsInstance($caught, "System.InvalidOperationException") !== null) {
                  __set_trace(trace + 200 | 0);
                } else
                  throw $caught;
              }
              trace2 = trace;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, trace2);
          }
        }

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IAsyncDisposable", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          _3Cid_3EP = 0;
          static $new(id) {
            const $o = new Lease;
            $o.$ctor(id);
            return $o;
          }
          $ctor(id) {
            this._3Cid_3EP = id | 0;
          }
          Dispose() {
            __set_trace(Math.imul(trace, 10) + EnsureNotNull(this)._3Cid_3EP | 0);
          }
          DisposeAsync() {
            let value = new Probe_2FLease$DisposeAsync$State3;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return GetAsyncTask(value.$builder);
          }
        }

        class Probe_2FLease$DisposeAsync$State3 {
          constructor() {
            RegisterType(this, ["Probe/Lease/<DisposeAsync>d__3", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe_2FLease$DisposeAsync$State3.prototype, Probe_2FLease$DisposeAsync$State3.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          static $copy($source, $c) {
            $c ??= new Probe_2FLease$DisposeAsync$State3;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            return $c;
          }
          MoveNext() {
            let result;
            let value3;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              if (value) {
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
              if ((EnsureNotNull(value2)._3Cid_3EP | 0) < 0) {
                throw CreateException(["System.InvalidOperationException", "System.SystemException", "System.Exception", "System.Object"], "Operation is not valid due to the current state of the object.", null, null);
              }
              Lease.prototype.Dispose.call(value2);
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            CompleteAsyncBuilder(CreateReference(() => this.$builder, $v => {
              this.$builder = $v;
            }));
          }
        }

        let trace = 0;
        function __set_trace($v) {
          trace = $v | 0;
        }

        export function Run(x) {
          x = x | 0;
          let value = new Probe$Run$State2;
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
    public Task Null() => Check(
        """
        static int trace;

        sealed class Lease(int id) : IAsyncDisposable, IDisposable
        {
            public void Dispose() => trace = trace * 10 + id;
            public async ValueTask DisposeAsync()
            {
                await Task.Yield();
                if (id < 0)
                    throw new InvalidOperationException();
                Dispose();
            }
        }

        public static async Task<int> Run(int x)
        {
            trace = x;
            try
            {
                await using Lease a = x == 0 ? null : new Lease(1);
                await Task.Yield();
            }
            catch (ArgumentException)
            {
                trace += 100;
            }
            catch (InvalidOperationException)
            {
                trace += 200;
            }

            return trace;
        }
        """,
        """
        import { CreateException, ExceptionCapture, ExceptionDispatchThrow } from "./bcl/ExceptionModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CompleteAsyncBuilder, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Run$State2 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__2", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State2.prototype, Probe$Run$State2.$copy);
          }
          $awaiter1 = null;
          $awaiter2 = null;
          $builder = null;
          $local$a$2 = null;
          $state = 0;
          _3C_3E7__wrap2 = null;
          _3C_3E7__wrap3 = 0;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State2;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$awaiter2 = $source.$awaiter2;
            $c.$builder = $source.$builder;
            $c.$local$a$2 = $source.$local$a$2;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap2 = $source._3C_3E7__wrap2;
            $c._3C_3E7__wrap3 = $source._3C_3E7__wrap3;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let trace2;
            let result;
            let value2;
            let result2;
            let value3;
            let value6;
            const value = this.$state;
            try {
              if (!(value >>> 0 <= 1)) {
                __set_trace(this.x);
              }
              try {
                $join1: {
                  $join0: {
                    if (value) {
                      if ((value | 0) === 1) {
                        result2 = this.$awaiter2;
                        this.$awaiter2 = null;
                        this.$state = -1 | 0;
                        break $join0;
                      }
                      const reference = CreateReference(() => this, $v => {
                        Clone($v, this);
                      });
                      const result3 = this.x ? Lease.$new(1) : null;
                      reference.get().$local$a$2 = result3;
                      this._3C_3E7__wrap2 = null;
                      this._3C_3E7__wrap3 = 0;
                    }
                    try {
                      if (value) {
                        value2 = Yield();
                        result = GetAwaiter(value2);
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
                    } catch ($caught) {
                      this._3C_3E7__wrap2 = $caught;
                    }
                    if ((this.$local$a$2 ?? null) !== null) {
                      value3 = EnsureNotNull(this.$local$a$2).DisposeAsync();
                      result2 = GetAwaiter(value3);
                      if (!IsAwaiterCompleted(result2)) {
                        this.$state = 1;
                        this.$awaiter2 = result2;
                        AwaitAsync(CreateReference(() => this.$builder, $v => {
                          this.$builder = $v;
                        }), CreateReference(() => result2, $v => {
                          result2 = $v;
                        }), this, $sm => $sm.MoveNext());
                        return;
                      }
                      break $join0;
                    }
                    break $join1;
                  }
                  GetAwaiterResult(result2);
                }
                const value5 = this._3C_3E7__wrap2;
                if ((value5 ?? null) !== null) {
                  ExceptionDispatchThrow(ExceptionCapture(IsInstance(value5, "System.Exception") ?? (value6 = EnsureNotNull(value5), (() => {
                    throw value6;
                  })())));
                }
                this._3C_3E7__wrap2 = null;
                this.$local$a$2 = null;
              } catch ($caught) {
                if (IsInstance($caught, "System.ArgumentException") !== null) {
                  __set_trace(trace + 100 | 0);
                } else if (IsInstance($caught, "System.InvalidOperationException") !== null) {
                  __set_trace(trace + 200 | 0);
                } else
                  throw $caught;
              }
              trace2 = trace;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, trace2);
          }
        }

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IAsyncDisposable", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          _3Cid_3EP = 0;
          static $new(id) {
            const $o = new Lease;
            $o.$ctor(id);
            return $o;
          }
          $ctor(id) {
            this._3Cid_3EP = id | 0;
          }
          Dispose() {
            __set_trace(Math.imul(trace, 10) + EnsureNotNull(this)._3Cid_3EP | 0);
          }
          DisposeAsync() {
            let value = new Probe_2FLease$DisposeAsync$State3;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return GetAsyncTask(value.$builder);
          }
        }

        class Probe_2FLease$DisposeAsync$State3 {
          constructor() {
            RegisterType(this, ["Probe/Lease/<DisposeAsync>d__3", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe_2FLease$DisposeAsync$State3.prototype, Probe_2FLease$DisposeAsync$State3.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          static $copy($source, $c) {
            $c ??= new Probe_2FLease$DisposeAsync$State3;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            return $c;
          }
          MoveNext() {
            let result;
            let value3;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              if (value) {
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
              if ((EnsureNotNull(value2)._3Cid_3EP | 0) < 0) {
                throw CreateException(["System.InvalidOperationException", "System.SystemException", "System.Exception", "System.Object"], "Operation is not valid due to the current state of the object.", null, null);
              }
              Lease.prototype.Dispose.call(value2);
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            CompleteAsyncBuilder(CreateReference(() => this.$builder, $v => {
              this.$builder = $v;
            }));
          }
        }

        let trace = 0;
        function __set_trace($v) {
          trace = $v | 0;
        }

        export function Run(x) {
          x = x | 0;
          let value = new Probe$Run$State2;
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
    public Task Loop() => Check(
        """
        static int trace;

        sealed class Lease(int id) : IAsyncDisposable, IDisposable
        {
            public void Dispose() => trace = trace * 10 + id;
            public async ValueTask DisposeAsync()
            {
                await Task.Yield();
                if (id < 0)
                    throw new InvalidOperationException();
                Dispose();
            }
        }

        public static async Task<int> Run(int x)
        {
            trace = x;
            try
            {
                for (int i = 0; i < 3; i++)
                {
                    await using var a = new Lease(i + 1);
                    if (i == x)
                        break;
                }
            }
            catch (ArgumentException)
            {
                trace += 100;
            }
            catch (InvalidOperationException)
            {
                trace += 200;
            }

            return trace;
        }
        """,
        """
        import { CreateException, ExceptionCapture, ExceptionDispatchThrow } from "./bcl/ExceptionModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CompleteAsyncBuilder, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Run$State2 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__2", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State2.prototype, Probe$Run$State2.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $local$i$2 = 0;
          $state = 0;
          _3C_3E7__wrap2 = null;
          _3C_3E7__wrap3 = 0;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State2;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$local$i$2 = $source.$local$i$2;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap2 = $source._3C_3E7__wrap2;
            $c._3C_3E7__wrap3 = $source._3C_3E7__wrap3;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let trace2;
            let result;
            let value3;
            let value5;
            const value = this.$state;
            try {
              if (value) {
                __set_trace(this.x);
              }
              try {
                $exit1: {
                  let $pc = 0;
                  $dispatch0: while (true) {
                    switch ($pc) {
                      case 0:
                        {
                          if (value) {
                            this.$local$i$2 = 0;
                            $pc = 3;
                            continue $dispatch0;
                          }
                          result = this.$awaiter1;
                          this.$awaiter1 = null;
                          this.$state = -1 | 0;
                          $pc = 1;
                          continue $dispatch0;
                        }
                        break $dispatch0;
                      case 1:
                        {
                          GetAwaiterResult(result);
                          $pc = 2;
                          continue $dispatch0;
                        }
                        break $dispatch0;
                      case 2:
                        {
                          const value2 = this._3C_3E7__wrap2;
                          if ((value2 ?? null) !== null) {
                            ExceptionDispatchThrow(ExceptionCapture(IsInstance(value2, "System.Exception") ?? (value5 = EnsureNotNull(value2), (() => {
                              throw value5;
                            })())));
                          }
                          if ((this._3C_3E7__wrap3 | 0) !== 1) {
                            this._3C_3E7__wrap2 = null;
                            this.$local$i$2 = this.$local$i$2 + 1 | 0;
                            $pc = 3;
                            continue $dispatch0;
                          }
                          break $exit1;
                        }
                        break $dispatch0;
                      case 3:
                        {
                          if ((this.$local$i$2 | 0) < 3) {
                            const lease = Lease.$new(this.$local$i$2 + 1 | 0);
                            this._3C_3E7__wrap2 = null;
                            this._3C_3E7__wrap3 = 0;
                            try {
                              if ((this.$local$i$2 | 0) === (this.x | 0)) {
                                this._3C_3E7__wrap3 = 1;
                              }
                            } catch ($caught) {
                              this._3C_3E7__wrap2 = $caught;
                            }
                            if ((lease ?? null) !== null) {
                              value3 = lease.DisposeAsync();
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
                              $pc = 1;
                              continue $dispatch0;
                            }
                            $pc = 2;
                            continue $dispatch0;
                          }
                          break $exit1;
                        }
                        break $dispatch0;
                    }
                  }
                }
              } catch ($caught) {
                if (IsInstance($caught, "System.ArgumentException") !== null) {
                  __set_trace(trace + 100 | 0);
                } else if (IsInstance($caught, "System.InvalidOperationException") !== null) {
                  __set_trace(trace + 200 | 0);
                } else
                  throw $caught;
              }
              trace2 = trace;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, trace2);
          }
        }

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IAsyncDisposable", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          _3Cid_3EP = 0;
          static $new(id) {
            const $o = new Lease;
            $o.$ctor(id);
            return $o;
          }
          $ctor(id) {
            this._3Cid_3EP = id | 0;
          }
          Dispose() {
            __set_trace(Math.imul(trace, 10) + EnsureNotNull(this)._3Cid_3EP | 0);
          }
          DisposeAsync() {
            let value = new Probe_2FLease$DisposeAsync$State3;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return GetAsyncTask(value.$builder);
          }
        }

        class Probe_2FLease$DisposeAsync$State3 {
          constructor() {
            RegisterType(this, ["Probe/Lease/<DisposeAsync>d__3", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe_2FLease$DisposeAsync$State3.prototype, Probe_2FLease$DisposeAsync$State3.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          static $copy($source, $c) {
            $c ??= new Probe_2FLease$DisposeAsync$State3;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            return $c;
          }
          MoveNext() {
            let result;
            let value3;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              if (value) {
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
              if ((EnsureNotNull(value2)._3Cid_3EP | 0) < 0) {
                throw CreateException(["System.InvalidOperationException", "System.SystemException", "System.Exception", "System.Object"], "Operation is not valid due to the current state of the object.", null, null);
              }
              Lease.prototype.Dispose.call(value2);
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            CompleteAsyncBuilder(CreateReference(() => this.$builder, $v => {
              this.$builder = $v;
            }));
          }
        }

        let trace = 0;
        function __set_trace($v) {
          trace = $v | 0;
        }

        export function Run(x) {
          x = x | 0;
          let value = new Probe$Run$State2;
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
    public Task Continue() => Check(
        """
        static int trace;

        sealed class Lease(int id) : IAsyncDisposable, IDisposable
        {
            public void Dispose() => trace = trace * 10 + id;
            public async ValueTask DisposeAsync()
            {
                await Task.Yield();
                if (id < 0)
                    throw new InvalidOperationException();
                Dispose();
            }
        }

        public static async Task<int> Run(int x)
        {
            trace = x;
            try
            {
                for (int i = 0; i < 3; i++)
                {
                    await using var a = new Lease(i + 1);
                    if (i == x)
                        continue;
                    trace += 3;
                }
            }
            catch (ArgumentException)
            {
                trace += 100;
            }
            catch (InvalidOperationException)
            {
                trace += 200;
            }

            return trace;
        }
        """,
        """
        import { CreateException, ExceptionCapture, ExceptionDispatchThrow } from "./bcl/ExceptionModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CompleteAsyncBuilder, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Run$State2 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__2", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State2.prototype, Probe$Run$State2.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $local$i$2 = 0;
          $state = 0;
          _3C_3E7__wrap2 = null;
          _3C_3E7__wrap3 = 0;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State2;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$local$i$2 = $source.$local$i$2;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap2 = $source._3C_3E7__wrap2;
            $c._3C_3E7__wrap3 = $source._3C_3E7__wrap3;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let trace2;
            let result;
            let value3;
            let value5;
            const value = this.$state;
            try {
              if (value) {
                __set_trace(this.x);
              }
              try {
                $exit1: {
                  let $pc = 0;
                  $dispatch0: while (true) {
                    switch ($pc) {
                      case 0:
                        {
                          if (value) {
                            this.$local$i$2 = 0;
                            $pc = 3;
                            continue $dispatch0;
                          }
                          result = this.$awaiter1;
                          this.$awaiter1 = null;
                          this.$state = -1 | 0;
                          $pc = 1;
                          continue $dispatch0;
                        }
                        break $dispatch0;
                      case 1:
                        {
                          GetAwaiterResult(result);
                          $pc = 2;
                          continue $dispatch0;
                        }
                        break $dispatch0;
                      case 2:
                        {
                          const value2 = this._3C_3E7__wrap2;
                          if ((value2 ?? null) !== null) {
                            ExceptionDispatchThrow(ExceptionCapture(IsInstance(value2, "System.Exception") ?? (value5 = EnsureNotNull(value2), (() => {
                              throw value5;
                            })())));
                          }
                          if ((this._3C_3E7__wrap3 | 0) !== 1) {
                            this._3C_3E7__wrap2 = null;
                          }
                          this.$local$i$2 = this.$local$i$2 + 1 | 0;
                          $pc = 3;
                          continue $dispatch0;
                        }
                        break $dispatch0;
                      case 3:
                        {
                          if ((this.$local$i$2 | 0) < 3) {
                            const lease = Lease.$new(this.$local$i$2 + 1 | 0);
                            this._3C_3E7__wrap2 = null;
                            this._3C_3E7__wrap3 = 0;
                            try {
                              if ((this.$local$i$2 | 0) !== (this.x | 0)) {
                                __set_trace(trace + 3 | 0);
                              } else {
                                this._3C_3E7__wrap3 = 1;
                              }
                            } catch ($caught) {
                              this._3C_3E7__wrap2 = $caught;
                            }
                            if ((lease ?? null) !== null) {
                              value3 = lease.DisposeAsync();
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
                              $pc = 1;
                              continue $dispatch0;
                            }
                            $pc = 2;
                            continue $dispatch0;
                          }
                          break $exit1;
                        }
                        break $dispatch0;
                    }
                  }
                }
              } catch ($caught) {
                if (IsInstance($caught, "System.ArgumentException") !== null) {
                  __set_trace(trace + 100 | 0);
                } else if (IsInstance($caught, "System.InvalidOperationException") !== null) {
                  __set_trace(trace + 200 | 0);
                } else
                  throw $caught;
              }
              trace2 = trace;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, trace2);
          }
        }

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IAsyncDisposable", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          _3Cid_3EP = 0;
          static $new(id) {
            const $o = new Lease;
            $o.$ctor(id);
            return $o;
          }
          $ctor(id) {
            this._3Cid_3EP = id | 0;
          }
          Dispose() {
            __set_trace(Math.imul(trace, 10) + EnsureNotNull(this)._3Cid_3EP | 0);
          }
          DisposeAsync() {
            let value = new Probe_2FLease$DisposeAsync$State3;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return GetAsyncTask(value.$builder);
          }
        }

        class Probe_2FLease$DisposeAsync$State3 {
          constructor() {
            RegisterType(this, ["Probe/Lease/<DisposeAsync>d__3", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe_2FLease$DisposeAsync$State3.prototype, Probe_2FLease$DisposeAsync$State3.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          static $copy($source, $c) {
            $c ??= new Probe_2FLease$DisposeAsync$State3;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            return $c;
          }
          MoveNext() {
            let result;
            let value3;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              if (value) {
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
              if ((EnsureNotNull(value2)._3Cid_3EP | 0) < 0) {
                throw CreateException(["System.InvalidOperationException", "System.SystemException", "System.Exception", "System.Object"], "Operation is not valid due to the current state of the object.", null, null);
              }
              Lease.prototype.Dispose.call(value2);
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            CompleteAsyncBuilder(CreateReference(() => this.$builder, $v => {
              this.$builder = $v;
            }));
          }
        }

        let trace = 0;
        function __set_trace($v) {
          trace = $v | 0;
        }

        export function Run(x) {
          x = x | 0;
          let value = new Probe$Run$State2;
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
    public Task Mixed() => Check(
        """
        static int trace;

        sealed class Lease(int id) : IAsyncDisposable, IDisposable
        {
            public void Dispose() => trace = trace * 10 + id;
            public async ValueTask DisposeAsync()
            {
                await Task.Yield();
                if (id < 0)
                    throw new InvalidOperationException();
                Dispose();
            }
        }

        public static async Task<int> Run(int x)
        {
            trace = x;
            try
            {
                using var a = new Lease(1);
                await using var b = new Lease(2);
                await Task.Yield();
            }
            catch (ArgumentException)
            {
                trace += 100;
            }
            catch (InvalidOperationException)
            {
                trace += 200;
            }

            return trace;
        }
        """,
        """
        import { CreateException, ExceptionCapture, ExceptionDispatchThrow } from "./bcl/ExceptionModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CompleteAsyncBuilder, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Run$State2 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__2", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State2.prototype, Probe$Run$State2.$copy);
          }
          $awaiter1 = null;
          $awaiter2 = null;
          $builder = null;
          $local$a$2 = null;
          $local$b$3 = null;
          $state = 0;
          _3C_3E7__wrap3 = null;
          _3C_3E7__wrap4 = 0;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State2;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$awaiter2 = $source.$awaiter2;
            $c.$builder = $source.$builder;
            $c.$local$a$2 = $source.$local$a$2;
            $c.$local$b$3 = $source.$local$b$3;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap3 = $source._3C_3E7__wrap3;
            $c._3C_3E7__wrap4 = $source._3C_3E7__wrap4;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let trace2;
            let result;
            let value;
            let result2;
            let value2;
            let value5;
            let total = this.$state;
            try {
              if (!(total >>> 0 <= 1)) {
                __set_trace(this.x);
              }
              try {
                if (!(total >>> 0 <= 1)) {
                  this.$local$a$2 = Lease.$new(1);
                }
                try {
                  $join1: {
                    $join0: {
                      if (total) {
                        if ((total | 0) === 1) {
                          result2 = this.$awaiter2;
                          this.$awaiter2 = null;
                          const value9 = -1;
                          total = value9;
                          this.$state = value9 | 0;
                          break $join0;
                        }
                        this.$local$b$3 = Lease.$new(2);
                        this._3C_3E7__wrap3 = null;
                        this._3C_3E7__wrap4 = 0;
                      }
                      try {
                        if (total) {
                          value = Yield();
                          result = GetAwaiter(value);
                          if (!IsAwaiterCompleted(result)) {
                            const value8 = 0;
                            total = value8;
                            this.$state = value8 | 0;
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
                          const value7 = -1;
                          total = value7;
                          this.$state = value7 | 0;
                        }
                        GetAwaiterResult(result);
                      } catch ($caught) {
                        this._3C_3E7__wrap3 = $caught;
                      }
                      if ((this.$local$b$3 ?? null) !== null) {
                        value2 = EnsureNotNull(this.$local$b$3).DisposeAsync();
                        result2 = GetAwaiter(value2);
                        if (!IsAwaiterCompleted(result2)) {
                          const value6 = 1;
                          total = value6;
                          this.$state = value6 | 0;
                          this.$awaiter2 = result2;
                          AwaitAsync(CreateReference(() => this.$builder, $v => {
                            this.$builder = $v;
                          }), CreateReference(() => result2, $v => {
                            result2 = $v;
                          }), this, $sm => $sm.MoveNext());
                          return;
                        }
                        break $join0;
                      }
                      break $join1;
                    }
                    GetAwaiterResult(result2);
                  }
                  const value4 = this._3C_3E7__wrap3;
                  if ((value4 ?? null) !== null) {
                    ExceptionDispatchThrow(ExceptionCapture(IsInstance(value4, "System.Exception") ?? (value5 = EnsureNotNull(value4), (() => {
                      throw value5;
                    })())));
                  }
                  this._3C_3E7__wrap3 = null;
                } finally {
                  if (!((total | 0) >= 0) && (this.$local$a$2 ?? null) !== null) {
                    EnsureNotNull(this.$local$a$2).$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
                  }
                }
                this.$local$a$2 = null;
                this.$local$b$3 = null;
              } catch ($caught) {
                if (IsInstance($caught, "System.ArgumentException") !== null) {
                  __set_trace(trace + 100 | 0);
                } else if (IsInstance($caught, "System.InvalidOperationException") !== null) {
                  __set_trace(trace + 200 | 0);
                } else
                  throw $caught;
              }
              trace2 = trace;
            } catch ($caught) {
              const value3 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value3);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, trace2);
          }
        }

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IAsyncDisposable", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          _3Cid_3EP = 0;
          static $new(id) {
            const $o = new Lease;
            $o.$ctor(id);
            return $o;
          }
          $ctor(id) {
            this._3Cid_3EP = id | 0;
          }
          Dispose() {
            __set_trace(Math.imul(trace, 10) + EnsureNotNull(this)._3Cid_3EP | 0);
          }
          DisposeAsync() {
            let value = new Probe_2FLease$DisposeAsync$State3;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return GetAsyncTask(value.$builder);
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        class Probe_2FLease$DisposeAsync$State3 {
          constructor() {
            RegisterType(this, ["Probe/Lease/<DisposeAsync>d__3", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe_2FLease$DisposeAsync$State3.prototype, Probe_2FLease$DisposeAsync$State3.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          static $copy($source, $c) {
            $c ??= new Probe_2FLease$DisposeAsync$State3;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            return $c;
          }
          MoveNext() {
            let result;
            let value3;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              if (value) {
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
              if ((EnsureNotNull(value2)._3Cid_3EP | 0) < 0) {
                throw CreateException(["System.InvalidOperationException", "System.SystemException", "System.Exception", "System.Object"], "Operation is not valid due to the current state of the object.", null, null);
              }
              Lease.prototype.Dispose.call(value2);
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            CompleteAsyncBuilder(CreateReference(() => this.$builder, $v => {
              this.$builder = $v;
            }));
          }
        }

        let trace = 0;
        function __set_trace($v) {
          trace = $v | 0;
        }

        export function Run(x) {
          x = x | 0;
          let value = new Probe$Run$State2;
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
    public Task CleanupThrows() => Check(
        """
        static int trace;

        sealed class Lease(int id) : IAsyncDisposable, IDisposable
        {
            public void Dispose() => trace = trace * 10 + id;
            public async ValueTask DisposeAsync()
            {
                await Task.Yield();
                if (id < 0)
                    throw new InvalidOperationException();
                Dispose();
            }
        }

        public static async Task<int> Run(int x)
        {
            trace = x;
            try
            {
                await using var a = new Lease(1);
                await using var b = new Lease(-2);
                if (x < 0)
                    throw new ArgumentException();
            }
            catch (ArgumentException)
            {
                trace += 100;
            }
            catch (InvalidOperationException)
            {
                trace += 200;
            }

            return trace;
        }
        """,
        """
        import { CreateException, ExceptionCapture, ExceptionDispatchThrow } from "./bcl/ExceptionModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CompleteAsyncBuilder, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

        class Probe$Run$State2 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__2", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State2.prototype, Probe$Run$State2.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $local$a$2 = null;
          $state = 0;
          _3C_3E7__wrap2 = null;
          _3C_3E7__wrap3 = 0;
          _3C_3E7__wrap4 = null;
          _3C_3E7__wrap5 = 0;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State2;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$local$a$2 = $source.$local$a$2;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap2 = $source._3C_3E7__wrap2;
            $c._3C_3E7__wrap3 = $source._3C_3E7__wrap3;
            $c._3C_3E7__wrap4 = $source._3C_3E7__wrap4;
            $c._3C_3E7__wrap5 = $source._3C_3E7__wrap5;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let trace2;
            let result;
            let result2;
            let value5;
            let value6;
            const value = this.$state;
            try {
              if (!(value >>> 0 <= 1)) {
                __set_trace(this.x);
              }
              try {
                $join1: {
                  $join0: {
                    if (value) {
                      if ((value | 0) === 1) {
                        result = this.$awaiter1;
                        this.$awaiter1 = null;
                        this.$state = -1 | 0;
                        break $join0;
                      }
                      this.$local$a$2 = Lease.$new(1);
                      this._3C_3E7__wrap2 = null;
                      this._3C_3E7__wrap3 = 0;
                    }
                    try {
                      $join2: {
                        if (value) {
                          const lease = Lease.$new(-2);
                          this._3C_3E7__wrap4 = null;
                          this._3C_3E7__wrap5 = 0;
                          try {
                            if ((this.x | 0) < 0) {
                              throw CreateException(["System.ArgumentException", "System.SystemException", "System.Exception", "System.Object"], "Value does not fall within the expected range.", null, null);
                            }
                          } catch ($caught) {
                            this._3C_3E7__wrap4 = $caught;
                          }
                          if ((lease ?? null) === null) {
                            break $join2;
                          }
                          result2 = lease.DisposeAsync();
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
                        GetAwaiterResult(result);
                      }
                      const value3 = this._3C_3E7__wrap4;
                      if ((value3 ?? null) !== null) {
                        ExceptionDispatchThrow(ExceptionCapture(IsInstance(value3, "System.Exception") ?? (value6 = EnsureNotNull(value3), (() => {
                          throw value6;
                        })())));
                      }
                      this._3C_3E7__wrap4 = null;
                    } catch ($caught) {
                      this._3C_3E7__wrap2 = $caught;
                    }
                    if ((this.$local$a$2 ?? null) !== null) {
                      result2 = EnsureNotNull(this.$local$a$2).DisposeAsync();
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
                      break $join0;
                    }
                    break $join1;
                  }
                  GetAwaiterResult(result);
                }
                const value4 = this._3C_3E7__wrap2;
                if ((value4 ?? null) !== null) {
                  ExceptionDispatchThrow(ExceptionCapture(IsInstance(value4, "System.Exception") ?? (value5 = EnsureNotNull(value4), (() => {
                    throw value5;
                  })())));
                }
                this._3C_3E7__wrap2 = null;
                this.$local$a$2 = null;
              } catch ($caught) {
                if (IsInstance($caught, "System.ArgumentException") !== null) {
                  __set_trace(trace + 100 | 0);
                } else if (IsInstance($caught, "System.InvalidOperationException") !== null) {
                  __set_trace(trace + 200 | 0);
                } else
                  throw $caught;
              }
              trace2 = trace;
            } catch ($caught) {
              const value2 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value2);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, trace2);
          }
        }

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IAsyncDisposable", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          _3Cid_3EP = 0;
          static $new(id) {
            const $o = new Lease;
            $o.$ctor(id);
            return $o;
          }
          $ctor(id) {
            this._3Cid_3EP = id | 0;
          }
          Dispose() {
            __set_trace(Math.imul(trace, 10) + EnsureNotNull(this)._3Cid_3EP | 0);
          }
          DisposeAsync() {
            let value = new Probe_2FLease$DisposeAsync$State3;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.$state = -1 | 0;
            StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
              value.$builder = $v;
            }), value, $sm => $sm.MoveNext());
            return GetAsyncTask(value.$builder);
          }
        }

        class Probe_2FLease$DisposeAsync$State3 {
          constructor() {
            RegisterType(this, ["Probe/Lease/<DisposeAsync>d__3", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe_2FLease$DisposeAsync$State3.prototype, Probe_2FLease$DisposeAsync$State3.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $receiver = null;
          $state = 0;
          static $copy($source, $c) {
            $c ??= new Probe_2FLease$DisposeAsync$State3;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$receiver = $source.$receiver;
            $c.$state = $source.$state;
            return $c;
          }
          MoveNext() {
            let result;
            let value3;
            const value = this.$state;
            const value2 = this.$receiver;
            try {
              if (value) {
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
              if ((EnsureNotNull(value2)._3Cid_3EP | 0) < 0) {
                throw CreateException(["System.InvalidOperationException", "System.SystemException", "System.Exception", "System.Object"], "Operation is not valid due to the current state of the object.", null, null);
              }
              Lease.prototype.Dispose.call(value2);
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            CompleteAsyncBuilder(CreateReference(() => this.$builder, $v => {
              this.$builder = $v;
            }));
          }
        }

        let trace = 0;
        function __set_trace($v) {
          trace = $v | 0;
        }

        export function Run(x) {
          x = x | 0;
          let value = new Probe$Run$State2;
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
