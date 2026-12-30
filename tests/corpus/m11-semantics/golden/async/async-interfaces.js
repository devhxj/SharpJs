import { GetNone } from "./bcl/CancellationTokenModule.js";
import { CreateException, ExceptionCapture, ExceptionDispatchThrow } from "./bcl/ExceptionModule.js";
import { RegisterType } from "./bcl/MetadataModule.js";
import { CreateReference, EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";
import { AwaitAsync, CompleteAsyncBuilder, CreateAsyncBuilder, CreateCompletedTask, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

class AsyncInterfaces$Enumerate$State3 {
  constructor() {
    RegisterType(this, ["AsyncInterfaces/<Enumerate>d__3", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], AsyncInterfaces$Enumerate$State3.prototype, AsyncInterfaces$Enumerate$State3.$copy);
  }
  $awaiter1 = null;
  $awaiter2 = null;
  $builder = null;
  $state = 0;
  _3C_3E7__wrap1 = null;
  _3C_3E7__wrap2 = null;
  _3C_3E7__wrap3 = 0;
  limit = 0;
  stop = 0;
  static $copy($source, $c) {
    $c ??= new AsyncInterfaces$Enumerate$State3;
    $c.$awaiter1 = $source.$awaiter1;
    $c.$awaiter2 = $source.$awaiter2;
    $c.$builder = $source.$builder;
    $c.$state = $source.$state;
    $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
    $c._3C_3E7__wrap2 = $source._3C_3E7__wrap2;
    $c._3C_3E7__wrap3 = $source._3C_3E7__wrap3;
    $c.limit = $source.limit;
    $c.stop = $source.stop;
    return $c;
  }
  MoveNext() {
    let trace2;
    let result;
    let value4;
    let result2;
    let value5;
    let merged;
    let value8;
    const value = this.$state;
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
            const source = Source.$new(this.limit);
            const value2 = GetNone();
            const value9 = source.$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIAsyncEnumerable_601__int32$GetAsyncEnumerator(value2);
            this._3C_3E7__wrap1 = value9;
            this._3C_3E7__wrap2 = null;
            this._3C_3E7__wrap3 = 0;
          }
          try {
            $exit6: {
              $start2: {
                if (value) {
                  merged = 0;
                  break $start2;
                }
                result = this.$awaiter1;
                this.$awaiter1 = null;
                this.$state = -1 | 0;
                merged = 1;
              }
              $await3: while (true) {
                if (merged) {
                  $advance5: {
                    if (GetAwaiterResult(result)) {
                      const value3 = EnsureNotNull(this._3C_3E7__wrap1).$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIAsyncEnumerator_601__int32$get_Current();
                      __set_trace(Math.imul(trace, 10) + value3 | 0);
                      if ((value3 | 0) !== (this.stop | 0)) {
                        break $advance5;
                      }
                    }
                    break $exit6;
                  }
                }
                merged = 1;
                value4 = EnsureNotNull(this._3C_3E7__wrap1).$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIAsyncEnumerator_601__int32$MoveNextAsync();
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
                continue $await3;
              }
            }
          } catch ($caught) {
            this._3C_3E7__wrap2 = $caught;
          }
          if ((this._3C_3E7__wrap1 ?? null) !== null) {
            value5 = EnsureNotNull(this._3C_3E7__wrap1).$i$System_2EPrivate_2ECoreLib_System_2EIAsyncDisposable$DisposeAsync();
            result2 = GetAwaiter(value5);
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
      const value7 = this._3C_3E7__wrap2;
      if ((value7 ?? null) !== null) {
        ExceptionDispatchThrow(ExceptionCapture(IsInstance(value7, "System.Exception") ?? (value8 = EnsureNotNull(value7), (() => {
          throw value8;
        })())));
      }
      this._3C_3E7__wrap2 = null;
      this._3C_3E7__wrap1 = null;
      trace2 = trace;
    } catch ($caught) {
      const value6 = $caught;
      this.$state = -2 | 0;
      SetAsyncException(this.$builder, value6);
      return;
    }
    this.$state = -2 | 0;
    SetAsyncResult(this.$builder, trace2);
  }
}

class AsyncInterfaces$Use$State4 {
  constructor() {
    RegisterType(this, ["AsyncInterfaces/<Use>d__4", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], AsyncInterfaces$Use$State4.prototype, AsyncInterfaces$Use$State4.$copy);
  }
  $awaiter1 = null;
  $awaiter2 = null;
  $builder = null;
  $local$item$2 = null;
  $local$resource$3 = null;
  $state = 0;
  _3C_3E7__wrap3 = null;
  _3C_3E7__wrap4 = 0;
  fail = false;
  static $copy($source, $c) {
    $c ??= new AsyncInterfaces$Use$State4;
    $c.$awaiter1 = $source.$awaiter1;
    $c.$awaiter2 = $source.$awaiter2;
    $c.$builder = $source.$builder;
    $c.$local$item$2 = $source.$local$item$2;
    $c.$local$resource$3 = $source.$local$resource$3;
    $c.$state = $source.$state;
    $c._3C_3E7__wrap3 = $source._3C_3E7__wrap3;
    $c._3C_3E7__wrap4 = $source._3C_3E7__wrap4;
    $c.fail = $source.fail;
    return $c;
  }
  MoveNext() {
    let trace2;
    let result;
    let result2;
    let result3;
    let value;
    let value4;
    let total = this.$state;
    try {
      $join0: {
        if (total) {
          if ((total - 1 | 0) >>> 0 <= 1) {
            break $join0;
          }
          __set_trace(1);
          this.$local$item$2 = Cursor.$new(0);
          result2 = EnsureNotNull(this.$local$item$2).DisposeAsync();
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
          const value5 = -1;
          total = value5;
          this.$state = value5 | 0;
        }
        GetAwaiterResult(result);
      }
      try {
        $join2: {
          $join1: {
            if ((total | 0) !== 1) {
              if ((total | 0) === 2) {
                result = this.$awaiter1;
                this.$awaiter1 = null;
                this.$state = -1 | 0;
                break $join1;
              }
              this.$local$resource$3 = this.$local$item$2;
              this._3C_3E7__wrap3 = null;
              this._3C_3E7__wrap4 = 0;
            }
            try {
              if ((total | 0) !== 1) {
                __set_trace(Math.imul(trace, 10) + 2 | 0);
                if (this.fail) {
                  throw CreateException(["System.InvalidOperationException", "System.SystemException", "System.Exception", "System.Object"], "Operation is not valid due to the current state of the object.", null, null);
                }
                value = Yield();
                result3 = GetAwaiter(value);
                if (!IsAwaiterCompleted(result3)) {
                  this.$state = 1;
                  this.$awaiter2 = result3;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result3, $v => {
                    result3 = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              } else {
                result3 = this.$awaiter2;
                this.$awaiter2 = null;
                this.$state = -1 | 0;
              }
              GetAwaiterResult(result3);
              __set_trace(Math.imul(trace, 10) + 3 | 0);
            } catch ($caught) {
              this._3C_3E7__wrap3 = $caught;
            }
            if ((this.$local$resource$3 ?? null) !== null) {
              result2 = EnsureNotNull(this.$local$resource$3).$i$System_2EPrivate_2ECoreLib_System_2EIAsyncDisposable$DisposeAsync();
              result = GetAwaiter(result2);
              if (!IsAwaiterCompleted(result)) {
                this.$state = 2;
                this.$awaiter1 = result;
                AwaitAsync(CreateReference(() => this.$builder, $v => {
                  this.$builder = $v;
                }), CreateReference(() => result, $v => {
                  result = $v;
                }), this, $sm => $sm.MoveNext());
                return;
              }
              break $join1;
            }
            break $join2;
          }
          GetAwaiterResult(result);
        }
        const value3 = this._3C_3E7__wrap3;
        if ((value3 ?? null) !== null) {
          ExceptionDispatchThrow(ExceptionCapture(IsInstance(value3, "System.Exception") ?? (value4 = EnsureNotNull(value3), (() => {
            throw value4;
          })())));
        }
        this._3C_3E7__wrap3 = null;
        this.$local$resource$3 = null;
      } catch ($caught) {
        if (IsInstance($caught, "System.InvalidOperationException") !== null) {
          __set_trace(Math.imul(trace, 10) + 4 | 0);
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

class Cursor {
  constructor() {
    RegisterType(this, ["AsyncInterfaces/Cursor", "System.Collections.Generic.IAsyncEnumerator<System.Int32>", "System.IAsyncDisposable", "System.Object"], Cursor.prototype, null);
  }
  _3Climit_3EP = 0;
  current = 0;
  static $new(limit) {
    const $o = new Cursor;
    $o.$ctor(limit);
    return $o;
  }
  $ctor(limit) {
    this._3Climit_3EP = limit | 0;
  }
  System_2ECollections_2EGeneric_2EIAsyncEnumerator_3CSystem_2EInt32_3E_2Eget_Current() {
    return this.current;
  }
  System_2ECollections_2EGeneric_2EIAsyncEnumerator_3CSystem_2EInt32_3E_2EMoveNextAsync() {
    let value = new AsyncInterfaces_2FCursor$System_2DCollections_2DGeneric_2DIAsyncEnumerator_3CSystem_2DInt32_3E_2DMoveNextAsync$State5;
    value.$builder = CreateAsyncBuilder();
    value.$receiver = this;
    value.$state = -1 | 0;
    StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
      value.$builder = $v;
    }), value, $sm => $sm.MoveNext());
    return GetAsyncTask(value.$builder);
  }
  System_2EIAsyncDisposable_2EDisposeAsync() {
    let value = new AsyncInterfaces_2FCursor$System_2DIAsyncDisposable_2DDisposeAsync$State6;
    value.$builder = CreateAsyncBuilder();
    value.$state = -1 | 0;
    StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
      value.$builder = $v;
    }), value, $sm => $sm.MoveNext());
    return GetAsyncTask(value.$builder);
  }
  DisposeAsync() {
    __set_trace(Math.imul(trace, 10) + 8 | 0);
    return CreateCompletedTask();
  }
  $i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIAsyncEnumerator_601__int32$MoveNextAsync() {
    return this.System_2ECollections_2EGeneric_2EIAsyncEnumerator_3CSystem_2EInt32_3E_2EMoveNextAsync();
  }
  $i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIAsyncEnumerator_601__int32$get_Current() {
    return this.System_2ECollections_2EGeneric_2EIAsyncEnumerator_3CSystem_2EInt32_3E_2Eget_Current();
  }
  $i$System_2EPrivate_2ECoreLib_System_2EIAsyncDisposable$DisposeAsync() {
    return this.System_2EIAsyncDisposable_2EDisposeAsync();
  }
}

class AsyncInterfaces_2FCursor$System_2DCollections_2DGeneric_2DIAsyncEnumerator_3CSystem_2DInt32_3E_2DMoveNextAsync$State5 {
  constructor() {
    RegisterType(this, ["AsyncInterfaces/Cursor/<System-Collections-Generic-IAsyncEnumerator<System-Int32>-MoveNextAsync>d__5", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], AsyncInterfaces_2FCursor$System_2DCollections_2DGeneric_2DIAsyncEnumerator_3CSystem_2DInt32_3E_2DMoveNextAsync$State5.prototype, AsyncInterfaces_2FCursor$System_2DCollections_2DGeneric_2DIAsyncEnumerator_3CSystem_2DInt32_3E_2DMoveNextAsync$State5.$copy);
  }
  $awaiter1 = null;
  $builder = null;
  $receiver = null;
  $state = 0;
  static $copy($source, $c) {
    $c ??= new AsyncInterfaces_2FCursor$System_2DCollections_2DGeneric_2DIAsyncEnumerator_3CSystem_2DInt32_3E_2DMoveNextAsync$State5;
    $c.$awaiter1 = $source.$awaiter1;
    $c.$builder = $source.$builder;
    $c.$receiver = $source.$receiver;
    $c.$state = $source.$state;
    return $c;
  }
  MoveNext() {
    let flag;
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
      const value5 = EnsureNotNull(value2).current + 1 | 0;
      EnsureNotNull(value2).current = value5 | 0;
      flag = value5 <= (EnsureNotNull(value2)._3Climit_3EP | 0) ? 1 : 0;
    } catch ($caught) {
      const value4 = $caught;
      this.$state = -2 | 0;
      SetAsyncException(this.$builder, value4);
      return;
    }
    this.$state = -2 | 0;
    SetAsyncResult(CreateReference(() => this.$builder, $v => {
      this.$builder = $v;
    }), Boolean(flag));
  }
}

class AsyncInterfaces_2FCursor$System_2DIAsyncDisposable_2DDisposeAsync$State6 {
  constructor() {
    RegisterType(this, ["AsyncInterfaces/Cursor/<System-IAsyncDisposable-DisposeAsync>d__6", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], AsyncInterfaces_2FCursor$System_2DIAsyncDisposable_2DDisposeAsync$State6.prototype, AsyncInterfaces_2FCursor$System_2DIAsyncDisposable_2DDisposeAsync$State6.$copy);
  }
  $awaiter1 = null;
  $builder = null;
  $state = 0;
  static $copy($source, $c) {
    $c ??= new AsyncInterfaces_2FCursor$System_2DIAsyncDisposable_2DDisposeAsync$State6;
    $c.$awaiter1 = $source.$awaiter1;
    $c.$builder = $source.$builder;
    $c.$state = $source.$state;
    return $c;
  }
  MoveNext() {
    let result;
    let value2;
    const value = this.$state;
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
      __set_trace(Math.imul(trace, 10) + 9 | 0);
    } catch ($caught) {
      const value3 = $caught;
      this.$state = -2 | 0;
      SetAsyncException(this.$builder, value3);
      return;
    }
    this.$state = -2 | 0;
    CompleteAsyncBuilder(CreateReference(() => this.$builder, $v => {
      this.$builder = $v;
    }));
  }
}

class Source {
  constructor() {
    RegisterType(this, ["AsyncInterfaces/Source", "System.Collections.Generic.IAsyncEnumerable<System.Int32>", "System.Object"], Source.prototype, null);
  }
  _3Climit_3EP = 0;
  static $new(limit) {
    const $o = new Source;
    $o.$ctor(limit);
    return $o;
  }
  $ctor(limit) {
    this._3Climit_3EP = limit | 0;
  }
  System_2ECollections_2EGeneric_2EIAsyncEnumerable_3CSystem_2EInt32_3E_2EGetAsyncEnumerator(cancellationToken) {
    __set_trace(1);
    return Cursor.$new(this._3Climit_3EP);
  }
  $i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIAsyncEnumerable_601__int32$GetAsyncEnumerator($a0) {
    return this.System_2ECollections_2EGeneric_2EIAsyncEnumerable_3CSystem_2EInt32_3E_2EGetAsyncEnumerator($a0);
  }
}

let trace = 0;
function __set_trace($v) {
  trace = $v | 0;
}

export function Enumerate(limit, stop) {
  limit = limit | 0;
  stop = stop | 0;
  let value = new AsyncInterfaces$Enumerate$State3;
  value.$builder = CreateAsyncBuilder();
  value.limit = limit | 0;
  value.stop = stop | 0;
  value.$state = -1 | 0;
  StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
    value.$builder = $v;
  }), value, $sm => $sm.MoveNext());
  return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
}
export function Use(fail) {
  let value = new AsyncInterfaces$Use$State4;
  value.$builder = CreateAsyncBuilder();
  value.fail = Boolean(Boolean(fail));
  value.$state = -1 | 0;
  StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
    value.$builder = $v;
  }), value, $sm => $sm.MoveNext());
  return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
}
