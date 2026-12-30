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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, TaskFromResult } from "./bcl/TaskModule.js";

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              if (value) {
                result = GetAwaiter(TagTask(TaskFromResult(this.x + 1 | 0), "System.Threading.Tasks.Task<System.Int32>"));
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
              value2 = GetAwaiterResult(result);
            } catch ($caught) {
              const value3 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value3);
              return;
            }
            this.$state = -2 | 0;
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
          x = x | 0;
          const n = x + 1 | 0;
          await 0;
          return Math.imul(n, 2);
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, TaskFromResult, Yield } from "./bcl/TaskModule.js";

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $awaiter2 = null;
          $builder = null;
          $local$a$2 = 0;
          $state = 0;
          _3C_3E7__wrap2 = 0;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$awaiter2 = $source.$awaiter2;
            $c.$builder = $source.$builder;
            $c.$local$a$2 = $source.$local$a$2;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap2 = $source._3C_3E7__wrap2;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let total;
            let result;
            let result2;
            let result3;
            let value5;
            let reference;
            let value6;
            let reference2;
            const value = this.$state;
            try {
              switch (value | 0) {
                case 0:
                  result = this.$awaiter1;
                  this.$awaiter1 = null;
                  this.$state = -1 | 0;
                  total = GetAwaiterResult(result);
                  this.$local$a$2 = total | 0;
                  result3 = Yield();
                  result2 = GetAwaiter(result3);
                  if (!IsAwaiterCompleted(result2)) {
                    reference2 = CreateReference(() => this, $v => {
                      Clone($v, this);
                    });
                    value6 = 1;
                    reference2.get().$state = value6 | 0;
                    this.$awaiter2 = result2;
                    AwaitAsync(CreateReference(() => this.$builder, $v => {
                      this.$builder = $v;
                    }), CreateReference(() => result2, $v => {
                      result2 = $v;
                    }), this, $sm => $sm.MoveNext());
                    return;
                  }
                  GetAwaiterResult(result2);
                  this._3C_3E7__wrap2 = this.$local$a$2 | 0;
                  result = GetAwaiter(TagTask(TaskFromResult(this.x + 1 | 0), "System.Threading.Tasks.Task<System.Int32>"));
                  if (!IsAwaiterCompleted(result)) {
                    reference = CreateReference(() => this, $v => {
                      Clone($v, this);
                    });
                    value5 = 2;
                    reference.get().$state = value5 | 0;
                    this.$awaiter1 = result;
                    AwaitAsync(CreateReference(() => this.$builder, $v => {
                      this.$builder = $v;
                    }), CreateReference(() => result, $v => {
                      result = $v;
                    }), this, $sm => $sm.MoveNext());
                    return;
                  }
                  break;
                case 1:
                  result2 = this.$awaiter2;
                  this.$awaiter2 = null;
                  this.$state = -1 | 0;
                  GetAwaiterResult(result2);
                  this._3C_3E7__wrap2 = this.$local$a$2 | 0;
                  result = GetAwaiter(TagTask(TaskFromResult(this.x + 1 | 0), "System.Threading.Tasks.Task<System.Int32>"));
                  if (!IsAwaiterCompleted(result)) {
                    reference = CreateReference(() => this, $v => {
                      Clone($v, this);
                    });
                    value5 = 2;
                    reference.get().$state = value5 | 0;
                    this.$awaiter1 = result;
                    AwaitAsync(CreateReference(() => this.$builder, $v => {
                      this.$builder = $v;
                    }), CreateReference(() => result, $v => {
                      result = $v;
                    }), this, $sm => $sm.MoveNext());
                    return;
                  }
                  break;
                case 2:
                  result = this.$awaiter1;
                  this.$awaiter1 = null;
                  this.$state = -1 | 0;
                  break;
                default:
                  result = GetAwaiter(TagTask(TaskFromResult(this.x), "System.Threading.Tasks.Task<System.Int32>"));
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
                  total = GetAwaiterResult(result);
                  this.$local$a$2 = total | 0;
                  result3 = Yield();
                  result2 = GetAwaiter(result3);
                  if (!IsAwaiterCompleted(result2)) {
                    reference2 = CreateReference(() => this, $v => {
                      Clone($v, this);
                    });
                    value6 = 1;
                    reference2.get().$state = value6 | 0;
                    this.$awaiter2 = result2;
                    AwaitAsync(CreateReference(() => this.$builder, $v => {
                      this.$builder = $v;
                    }), CreateReference(() => result2, $v => {
                      result2 = $v;
                    }), this, $sm => $sm.MoveNext());
                    return;
                  }
                  GetAwaiterResult(result2);
                  this._3C_3E7__wrap2 = this.$local$a$2 | 0;
                  result = GetAwaiter(TagTask(TaskFromResult(this.x + 1 | 0), "System.Threading.Tasks.Task<System.Int32>"));
                  if (!IsAwaiterCompleted(result)) {
                    reference = CreateReference(() => this, $v => {
                      Clone($v, this);
                    });
                    value5 = 2;
                    reference.get().$state = value5 | 0;
                    this.$awaiter1 = result;
                    AwaitAsync(CreateReference(() => this.$builder, $v => {
                      this.$builder = $v;
                    }), CreateReference(() => result, $v => {
                      result = $v;
                    }), this, $sm => $sm.MoveNext());
                    return;
                  }
                  break;
              }
              const value4 = GetAwaiterResult(result);
              value2 = this._3C_3E7__wrap2 + value4 | 0;
            } catch ($caught) {
              const value3 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value3);
              return;
            }
            this.$state = -2 | 0;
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
        [-3, 0, 1, 4]);

    [Fact]
    public Task ConfigureAwait() => Check(
        """
        public static async Task<int> Run(int x) => await Task.FromResult(x).ConfigureAwait(false);
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, ConfigureAwait, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, TaskFromResult } from "./bcl/TaskModule.js";

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            let value3;
            const value = this.$state;
            try {
              if (value) {
                value3 = ConfigureAwait(TagTask(TaskFromResult(this.x), "System.Threading.Tasks.Task<System.Int32>"), 0);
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
              value2 = GetAwaiterResult(result);
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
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
        [-3, 0, 1, 4]);

    [Fact]
    public Task ValueTask() => Check(
        """
        public static async Task<int> Run(int x) => await new ValueTask<int>(x);
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, TaskFromResult } from "./bcl/TaskModule.js";

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            let task;
            const value = this.$state;
            try {
              if (value) {
                task = TaskFromResult(this.x);
                result = GetAwaiter(task);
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
              value2 = GetAwaiterResult(result);
            } catch ($caught) {
              const value3 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value3);
              return;
            }
            this.$state = -2 | 0;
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
        [-3, 0, 1, 4]);

    [Fact]
    public Task ConditionalAwait() => Check(
        """
        public static async Task<int> Run(int x) => x < 0 ? await Task.FromResult(-x) : x;
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, TaskFromResult } from "./bcl/TaskModule.js";

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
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
                  if ((this.x | 0) >= 0) {
                    result = this.x;
                    break $join0;
                  }
                  result2 = GetAwaiter(TagTask(TaskFromResult(-this.x | 0), "System.Threading.Tasks.Task<System.Int32>"));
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
              value2 = result;
            } catch ($caught) {
              const value3 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value3);
              return;
            }
            this.$state = -2 | 0;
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, TaskFromResult } from "./bcl/TaskModule.js";

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $local$i$2 = 0;
          $state = 0;
          _3C_3E7__wrap2 = 0;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$local$i$2 = $source.$local$i$2;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap2 = $source._3C_3E7__wrap2;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let total;
            let result;
            const value = this.$state;
            try {
              $exit1: {
                let $pc = 0;
                $dispatch0: while (true) {
                  switch ($pc) {
                    case 0:
                      {
                        if (value) {
                          total = 0;
                          this.$local$i$2 = 0;
                          $pc = 2;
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
                        const value3 = GetAwaiterResult(result);
                        total = this._3C_3E7__wrap2 + value3 | 0;
                        this.$local$i$2 = this.$local$i$2 + 1 | 0;
                        $pc = 2;
                        continue $dispatch0;
                      }
                      break $dispatch0;
                    case 2:
                      {
                        if ((this.$local$i$2 | 0) < (this.x | 0)) {
                          this._3C_3E7__wrap2 = total | 0;
                          result = GetAwaiter(TagTask(TaskFromResult(this.$local$i$2), "System.Threading.Tasks.Task<System.Int32>"));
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
                        value2 = total;
                        break $exit1;
                      }
                      break $dispatch0;
                  }
                }
              }
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, IsInstance } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, TaskFromException } from "./bcl/TaskModule.js";

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let result;
            let result2;
            const value = this.$state;
            try {
              try {
                if (value) {
                  result2 = GetAwaiter(TagTask(TaskFromException(CreateException(["System.InvalidOperationException", "System.SystemException", "System.Exception", "System.Object"], "Operation is not valid due to the current state of the object.", null, null)), "System.Threading.Tasks.Task<System.Int32>"));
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
              } catch ($caught) {
                if (IsInstance($caught, "System.InvalidOperationException") !== null) {
                  result = this.x + 3 | 0;
                } else
                  throw $caught;
              }
            } catch ($caught) {
              const value2 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value2);
              return;
            }
            this.$state = -2 | 0;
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, TaskFromResult } from "./bcl/TaskModule.js";

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let result;
            let result2;
            let value3;
            const value = this.$state;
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
                      if ((this.x | 0) < 0) {
                        throw CreateException(["System.Exception", "System.Object"], "Exception of type 'System.Exception' was thrown.", null, null);
                      }
                      result = this.x;
                    } catch ($caught) {
                      value3 = 1;
                      break $join0;
                    }
                    break $exit2;
                  }
                  if (value3 === 1) {
                    result2 = GetAwaiter(TagTask(TaskFromResult(5), "System.Threading.Tasks.Task<System.Int32>"));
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
                result = GetAwaiterResult(result2);
              }
            } catch ($caught) {
              const value2 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value2);
              return;
            }
            this.$state = -2 | 0;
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
        import { ExceptionCapture, ExceptionDispatchThrow } from "./bcl/ExceptionModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, TaskFromResult } from "./bcl/TaskModule.js";

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = null;
          _3C_3E7__wrap2 = 0;
          _3C_3E7__wrap3 = 0;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E7__wrap2 = $source._3C_3E7__wrap2;
            $c._3C_3E7__wrap3 = $source._3C_3E7__wrap3;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            let value7;
            const value = this.$state;
            try {
              if (value) {
                let total = this.x;
                this._3C_3E7__wrap1 = null;
                this._3C_3E7__wrap2 = 0;
                try {
                  total = total + 1 | 0;
                } catch ($caught) {
                  this._3C_3E7__wrap1 = $caught;
                }
                this._3C_3E7__wrap3 = total | 0;
                result = GetAwaiter(TagTask(TaskFromResult(3), "System.Threading.Tasks.Task<System.Int32>"));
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
              const value3 = GetAwaiterResult(result);
              const value5 = this._3C_3E7__wrap3 + value3 | 0;
              const value6 = this._3C_3E7__wrap1;
              if ((value6 ?? null) !== null) {
                ExceptionDispatchThrow(ExceptionCapture(IsInstance(value6, "System.Exception") ?? (value7 = EnsureNotNull(value6), (() => {
                  throw value7;
                })())));
              }
              this._3C_3E7__wrap1 = null;
              value2 = value5;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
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
          $lambda$Run$0(n) {
            let value = new _3C_3CRun_3Eb__0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.n = n | 0;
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
              value3 = this.n + EnsureNotNull(value2).x | 0;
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
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              if (value) {
                const value4 = Probe$Closure0_0.$new();
                const x = this.x;
                value4.x = x | 0;
                result = GetAwaiter(CreateDelegate(value4, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/System.Threading.Tasks.Task`1<int32><int32>|", "System.Func<System.Int32, System.Threading.Tasks.Task<System.Int32>>", 2, 1)(3));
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
              value2 = GetAwaiterResult(result);
            } catch ($caught) {
              const value3 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value3);
              return;
            }
            this.$state = -2 | 0;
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
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $local$Run$Get$0() {
            let value = new _3C_3CRun_3Eg__Get_7C0_3Ed;
            value.$builder = CreateAsyncBuilder();
            value.$receiver = this;
            value.$state = -1 | 0;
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
              x = EnsureNotNull(value2).x;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, x);
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              if (value) {
                const value4 = Probe$Closure0_0.$new();
                const x = this.x;
                value4.x = x | 0;
                result = GetAwaiter(value4.$local$Run$Get$0());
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
              value2 = GetAwaiterResult(result) + 1 | 0;
            } catch ($caught) {
              const value3 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value3);
              return;
            }
            this.$state = -2 | 0;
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
        import { ExceptionCapture, ExceptionDispatchThrow } from "./bcl/ExceptionModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, CreateCompletedTask, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask } from "./bcl/TaskModule.js";

        class Probe$Run$State2 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__2", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State2.prototype, Probe$Run$State2.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = null;
          _3C_3E7__wrap2 = 0;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State2;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E7__wrap2 = $source._3C_3E7__wrap2;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let n2;
            let result;
            let value2;
            let value5;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  __set_n(this.x);
                  const d = D.$new();
                  this._3C_3E7__wrap1 = null;
                  this._3C_3E7__wrap2 = 0;
                  try {
                    __set_n(Math.imul(n, 2));
                  } catch ($caught) {
                    this._3C_3E7__wrap1 = $caught;
                  }
                  if ((d ?? null) === null) {
                    break $join0;
                  }
                  value2 = d.DisposeAsync();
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
              }
              const value4 = this._3C_3E7__wrap1;
              if ((value4 ?? null) !== null) {
                ExceptionDispatchThrow(ExceptionCapture(IsInstance(value4, "System.Exception") ?? (value5 = EnsureNotNull(value4), (() => {
                  throw value5;
                })())));
              }
              this._3C_3E7__wrap1 = null;
              n2 = n;
            } catch ($caught) {
              const value3 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value3);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, n2);
          }
        }

        class D {
          constructor() {
            RegisterType(this, ["Probe/D", "System.IAsyncDisposable", "System.Object"], D.prototype, null);
          }
          DisposeAsync() {
            __set_n(n + 1 | 0);
            return CreateCompletedTask();
          }
          static $new() {
            const $o = new D;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        let n = 0;
        function __set_n($v) {
          n = $v | 0;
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
        [-3, 0, 1, 4]);
}
