import { GetNone } from "./clr/CancellationTokenModule.js";
import { AwaitAsync, CompleteAsyncBuilder, CreateAsyncBuilder, CreateCompletedTask, CreateException, CreateReference, EnsureNotNull, ExceptionCapture, ExceptionDispatchThrow, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, IsInstance, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./runtime.mjs";

class $Example_AsyncInterfaces$Enumerate$State3 {
  $type = "AsyncInterfaces/<Enumerate>d__3";
  $types = ["AsyncInterfaces/<Enumerate>d__3", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"];
  $awaiter1 = null;
  $awaiter2 = null;
  $builder = null;
  $state = 0;
  _3C_3E7__wrap1 = null;
  _3C_3E7__wrap2 = null;
  _3C_3E7__wrap3 = 0;
  limit = 0;
  stop = 0;
  $clone($c) {
    $c ??= new $Example_AsyncInterfaces$Enumerate$State3;
    $c.$awaiter1 = this.$awaiter1;
    $c.$awaiter2 = this.$awaiter2;
    $c.$builder = this.$builder;
    $c.$state = this.$state;
    $c._3C_3E7__wrap1 = this._3C_3E7__wrap1;
    $c._3C_3E7__wrap2 = this._3C_3E7__wrap2;
    $c._3C_3E7__wrap3 = this._3C_3E7__wrap3;
    $c.limit = this.limit;
    $c.stop = this.stop;
    return $c;
  }
  MoveNext__() {
    let trace2;
    let result;
    let value5;
    let result2;
    let value6;
    let merged;
    let value9;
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
            const value2 = $Example_AsyncInterfaces_2FSource.$new__int32(this.limit);
            const value3 = GetNone();
            const value11 = value2.$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIAsyncEnumerable_601__int32$GetAsyncEnumerator__System_2EThreading_2ECancellationToken(value3);
            this._3C_3E7__wrap1 = value11;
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
                      const value4 = EnsureNotNull(this._3C_3E7__wrap1).$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIAsyncEnumerator_601__int32$get_Current__();
                      __set_trace(Math.imul(trace, 10) + value4 | 0);
                      if ((value4 | 0) !== (this.stop | 0)) {
                        break $advance5;
                      }
                    }
                    break $exit6;
                  }
                }
                merged = 1;
                value5 = EnsureNotNull(this._3C_3E7__wrap1).$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIAsyncEnumerator_601__int32$MoveNextAsync__();
                result = GetAwaiter(value5);
                if (!IsAwaiterCompleted(result)) {
                  this.$state = 0;
                  this.$awaiter1 = result;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result, $v => {
                    result = $v;
                  }), this, $sm => $sm.MoveNext__());
                  return;
                }
                continue $await3;
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.Object") !== null) {
              this._3C_3E7__wrap2 = $caught;
            } else
              throw $caught;
          }
          const value10 = this._3C_3E7__wrap1;
          if (value10 !== null && value10 !== undefined) {
            value6 = EnsureNotNull(this._3C_3E7__wrap1).$i$System_2EPrivate_2ECoreLib_System_2EIAsyncDisposable$DisposeAsync__();
            result2 = GetAwaiter(value6);
            if (!IsAwaiterCompleted(result2)) {
              this.$state = 1;
              this.$awaiter2 = result2;
              AwaitAsync(CreateReference(() => this.$builder, $v => {
                this.$builder = $v;
              }), CreateReference(() => result2, $v => {
                result2 = $v;
              }), this, $sm => $sm.MoveNext__());
              return;
            }
            break $join0;
          }
          break $join1;
        }
        GetAwaiterResult(result2);
      }
      const value8 = this._3C_3E7__wrap2;
      if (value8 !== null && value8 !== undefined) {
        ExceptionDispatchThrow(ExceptionCapture(IsInstance(value8, "System.Exception") ?? (value9 = EnsureNotNull(value8), (() => {
          throw value9;
        })())));
      }
      this._3C_3E7__wrap2 = null;
      this._3C_3E7__wrap1 = null;
      trace2 = trace;
    } catch ($caught) {
      if (IsInstance($caught, "System.Exception") !== null) {
        const value7 = $caught;
        this.$state = -2 | 0;
        SetAsyncException(this.$builder, value7);
        return;
      } else
        throw $caught;
    }
    this.$state = -2 | 0;
    SetAsyncResult(this.$builder, trace2);
  }
}

class $Example_AsyncInterfaces$Use$State4 {
  $type = "AsyncInterfaces/<Use>d__4";
  $types = ["AsyncInterfaces/<Use>d__4", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"];
  $awaiter1 = null;
  $awaiter2 = null;
  $builder = null;
  $local$item$2 = null;
  $local$resource$3 = null;
  $state = 0;
  _3C_3E7__wrap3 = null;
  _3C_3E7__wrap4 = 0;
  fail = false;
  $clone($c) {
    $c ??= new $Example_AsyncInterfaces$Use$State4;
    $c.$awaiter1 = this.$awaiter1;
    $c.$awaiter2 = this.$awaiter2;
    $c.$builder = this.$builder;
    $c.$local$item$2 = this.$local$item$2;
    $c.$local$resource$3 = this.$local$resource$3;
    $c.$state = this.$state;
    $c._3C_3E7__wrap3 = this._3C_3E7__wrap3;
    $c._3C_3E7__wrap4 = this._3C_3E7__wrap4;
    $c.fail = this.fail;
    return $c;
  }
  MoveNext__() {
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
          this.$local$item$2 = $Example_AsyncInterfaces_2FCursor.$new__int32(0);
          result2 = EnsureNotNull(this.$local$item$2).DisposeAsync__();
          result = GetAwaiter(result2);
          if (!IsAwaiterCompleted(result)) {
            this.$state = 0;
            this.$awaiter1 = result;
            AwaitAsync(CreateReference(() => this.$builder, $v => {
              this.$builder = $v;
            }), CreateReference(() => result, $v => {
              result = $v;
            }), this, $sm => $sm.MoveNext__());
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
                  }), this, $sm => $sm.MoveNext__());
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
              if (IsInstance($caught, "System.Object") !== null) {
                this._3C_3E7__wrap3 = $caught;
              } else
                throw $caught;
            }
            const resource = this.$local$resource$3;
            if (resource !== null && resource !== undefined) {
              result2 = EnsureNotNull(this.$local$resource$3).$i$System_2EPrivate_2ECoreLib_System_2EIAsyncDisposable$DisposeAsync__();
              result = GetAwaiter(result2);
              if (!IsAwaiterCompleted(result)) {
                this.$state = 2;
                this.$awaiter1 = result;
                AwaitAsync(CreateReference(() => this.$builder, $v => {
                  this.$builder = $v;
                }), CreateReference(() => result, $v => {
                  result = $v;
                }), this, $sm => $sm.MoveNext__());
                return;
              }
              break $join1;
            }
            break $join2;
          }
          GetAwaiterResult(result);
        }
        const value3 = this._3C_3E7__wrap3;
        if (value3 !== null && value3 !== undefined) {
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
      if (IsInstance($caught, "System.Exception") !== null) {
        const value2 = $caught;
        this.$state = -2 | 0;
        SetAsyncException(this.$builder, value2);
        return;
      } else
        throw $caught;
    }
    this.$state = -2 | 0;
    SetAsyncResult(this.$builder, trace2);
  }
}

class $Example_AsyncInterfaces_2FCursor {
  $type = "AsyncInterfaces/Cursor";
  $types = ["AsyncInterfaces/Cursor", "System.Collections.Generic.IAsyncEnumerator<int32>", "System.IAsyncDisposable", "System.Object"];
  _3Climit_3EP = 0;
  current = 0;
  static $new__int32(limit) {
    const $o = new $Example_AsyncInterfaces_2FCursor;
    $o.$ctor__int32(limit);
    return $o;
  }
  $ctor__int32(limit) {
    this._3Climit_3EP = limit | 0;
  }
  System_2ECollections_2EGeneric_2EIAsyncEnumerator_3CSystem_2EInt32_3E_2Eget_Current__() {
    return this.current;
  }
  System_2ECollections_2EGeneric_2EIAsyncEnumerator_3CSystem_2EInt32_3E_2EMoveNextAsync__() {
    let value = new $Example_AsyncInterfaces_2FCursor$System_2DCollections_2DGeneric_2DIAsyncEnumerator_3CSystem_2DInt32_3E_2DMoveNextAsync$State5;
    value.$builder = CreateAsyncBuilder();
    value.$receiver = this;
    value.$state = -1 | 0;
    StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
      value.$builder = $v;
    }), value, $sm => $sm.MoveNext__());
    return GetAsyncTask(value.$builder);
  }
  System_2EIAsyncDisposable_2EDisposeAsync__() {
    let value = new $Example_AsyncInterfaces_2FCursor$System_2DIAsyncDisposable_2DDisposeAsync$State6;
    value.$builder = CreateAsyncBuilder();
    value.$state = -1 | 0;
    StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
      value.$builder = $v;
    }), value, $sm => $sm.MoveNext__());
    return GetAsyncTask(value.$builder);
  }
  DisposeAsync__() {
    __set_trace(Math.imul(trace, 10) + 8 | 0);
    return CreateCompletedTask();
  }
  $i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIAsyncEnumerator_601__int32$MoveNextAsync__() {
    return this.System_2ECollections_2EGeneric_2EIAsyncEnumerator_3CSystem_2EInt32_3E_2EMoveNextAsync__();
  }
  $i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIAsyncEnumerator_601__int32$get_Current__() {
    return this.System_2ECollections_2EGeneric_2EIAsyncEnumerator_3CSystem_2EInt32_3E_2Eget_Current__();
  }
  $i$System_2EPrivate_2ECoreLib_System_2EIAsyncDisposable$DisposeAsync__() {
    return this.System_2EIAsyncDisposable_2EDisposeAsync__();
  }
}

class $Example_AsyncInterfaces_2FCursor$System_2DCollections_2DGeneric_2DIAsyncEnumerator_3CSystem_2DInt32_3E_2DMoveNextAsync$State5 {
  $type = "AsyncInterfaces/Cursor/<System-Collections-Generic-IAsyncEnumerator<System-Int32>-MoveNextAsync>d__5";
  $types = ["AsyncInterfaces/Cursor/<System-Collections-Generic-IAsyncEnumerator<System-Int32>-MoveNextAsync>d__5", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"];
  $awaiter1 = null;
  $builder = null;
  $receiver = null;
  $state = 0;
  $clone($c) {
    $c ??= new $Example_AsyncInterfaces_2FCursor$System_2DCollections_2DGeneric_2DIAsyncEnumerator_3CSystem_2DInt32_3E_2DMoveNextAsync$State5;
    $c.$awaiter1 = this.$awaiter1;
    $c.$builder = this.$builder;
    $c.$receiver = this.$receiver;
    $c.$state = this.$state;
    return $c;
  }
  MoveNext__() {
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
          }), this, $sm => $sm.MoveNext__());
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
      if (IsInstance($caught, "System.Exception") !== null) {
        const value4 = $caught;
        this.$state = -2 | 0;
        SetAsyncException(this.$builder, value4);
        return;
      } else
        throw $caught;
    }
    this.$state = -2 | 0;
    SetAsyncResult(CreateReference(() => this.$builder, $v => {
      this.$builder = $v;
    }), Boolean(flag));
  }
}

class $Example_AsyncInterfaces_2FCursor$System_2DIAsyncDisposable_2DDisposeAsync$State6 {
  $type = "AsyncInterfaces/Cursor/<System-IAsyncDisposable-DisposeAsync>d__6";
  $types = ["AsyncInterfaces/Cursor/<System-IAsyncDisposable-DisposeAsync>d__6", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"];
  $awaiter1 = null;
  $builder = null;
  $state = 0;
  $clone($c) {
    $c ??= new $Example_AsyncInterfaces_2FCursor$System_2DIAsyncDisposable_2DDisposeAsync$State6;
    $c.$awaiter1 = this.$awaiter1;
    $c.$builder = this.$builder;
    $c.$state = this.$state;
    return $c;
  }
  MoveNext__() {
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
          }), this, $sm => $sm.MoveNext__());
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
      if (IsInstance($caught, "System.Exception") !== null) {
        const value3 = $caught;
        this.$state = -2 | 0;
        SetAsyncException(this.$builder, value3);
        return;
      } else
        throw $caught;
    }
    this.$state = -2 | 0;
    CompleteAsyncBuilder(CreateReference(() => this.$builder, $v => {
      this.$builder = $v;
    }));
  }
}

class $Example_AsyncInterfaces_2FSource {
  $type = "AsyncInterfaces/Source";
  $types = ["AsyncInterfaces/Source", "System.Collections.Generic.IAsyncEnumerable<int32>", "System.Object"];
  _3Climit_3EP = 0;
  static $new__int32(limit) {
    const $o = new $Example_AsyncInterfaces_2FSource;
    $o.$ctor__int32(limit);
    return $o;
  }
  $ctor__int32(limit) {
    this._3Climit_3EP = limit | 0;
  }
  System_2ECollections_2EGeneric_2EIAsyncEnumerable_3CSystem_2EInt32_3E_2EGetAsyncEnumerator__System_2EThreading_2ECancellationToken(cancellationToken) {
    __set_trace(1);
    return $Example_AsyncInterfaces_2FCursor.$new__int32(this._3Climit_3EP);
  }
  $i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIAsyncEnumerable_601__int32$GetAsyncEnumerator__System_2EThreading_2ECancellationToken($a0) {
    return this.System_2ECollections_2EGeneric_2EIAsyncEnumerable_3CSystem_2EInt32_3E_2EGetAsyncEnumerator__System_2EThreading_2ECancellationToken($a0);
  }
}

let trace = 0;
function __set_trace($v) {
  trace = $v | 0;
}

export function Enumerate(limit, stop) {
  limit = limit | 0;
  stop = stop | 0;
  let value = new $Example_AsyncInterfaces$Enumerate$State3;
  value.$builder = CreateAsyncBuilder();
  value.limit = limit | 0;
  value.stop = stop | 0;
  value.$state = -1 | 0;
  StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
    value.$builder = $v;
  }), value, $sm => $sm.MoveNext__());
  return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<int32>");
}
export function Use(fail) {
  let value = new $Example_AsyncInterfaces$Use$State4;
  value.$builder = CreateAsyncBuilder();
  value.fail = Boolean(Boolean(fail));
  value.$state = -1 | 0;
  StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
    value.$builder = $v;
  }), value, $sm => $sm.MoveNext__());
  return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<int32>");
}
