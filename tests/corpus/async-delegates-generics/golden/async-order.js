import { AwaitAsync, Clone, CreateAsyncBuilder, CreateReference, DivideInt32, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, IsInstance, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./runtime.mjs";

class $Example_AsyncOrder$Compute$State2 {
  $type = "AsyncOrder/<Compute>d__2";
  $types = ["AsyncOrder/<Compute>d__2", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"];
  $awaiter1 = null;
  $builder = null;
  $local$result$2 = 0;
  $state = 0;
  divisor = 0;
  $clone() {
    const $c = new $Example_AsyncOrder$Compute$State2;
    $c.$awaiter1 = this.$awaiter1;
    $c.$builder = this.$builder;
    $c.$local$result$2 = this.$local$result$2;
    $c.$state = this.$state;
    $c.divisor = this.divisor;
    return $c;
  }
  MoveNext__() {
    let result = 0;
    let total2 = null;
    let result2 = null;
    let total = this.$state;
    try {
      if (!(total >>> 0 <= 1)) {
        __set_trace(1);
      }
      try {
        $join0: {
          if (total) {
            if ((total | 0) === 1) {
              total2 = this.$awaiter1;
              ($r => CreateReference(() => $r.$awaiter1, $v => {
                $r.$awaiter1 = $v;
              }))(this).set(null);
              const value5 = -1;
              total = value5;
              this.$state = value5 | 0;
              break $join0;
            }
            result2 = Yield();
            total2 = GetAwaiter(CreateReference(() => result2, $v => {
              result2 = $v;
            }));
            if (!IsAwaiterCompleted(CreateReference(() => total2, $v => {
              total2 = $v;
            }))) {
              const value4 = 0;
              total = value4;
              this.$state = value4 | 0;
              this.$awaiter1 = total2;
              AwaitAsync(($r => CreateReference(() => $r.$builder, $v => {
                $r.$builder = $v;
              }))(this), CreateReference(() => total2, $v => {
                total2 = $v;
              }), this, $sm => $sm.MoveNext__());
              return;
            }
          } else {
            total2 = this.$awaiter1;
            ($r => CreateReference(() => $r.$awaiter1, $v => {
              $r.$awaiter1 = $v;
            }))(this).set(null);
            const value3 = -1;
            total = value3;
            this.$state = value3 | 0;
          }
          GetAwaiterResult(CreateReference(() => total2, $v => {
            total2 = $v;
          }));
          __set_trace(Math.imul(trace, 10) + 2 | 0);
          this.$local$result$2 = DivideInt32(12, this.divisor) | 0;
          result2 = Yield();
          total2 = GetAwaiter(CreateReference(() => result2, $v => {
            result2 = $v;
          }));
          if (!IsAwaiterCompleted(CreateReference(() => total2, $v => {
            total2 = $v;
          }))) {
            const value2 = 1;
            total = value2;
            this.$state = value2 | 0;
            this.$awaiter1 = total2;
            AwaitAsync(($r => CreateReference(() => $r.$builder, $v => {
              $r.$builder = $v;
            }))(this), CreateReference(() => total2, $v => {
              total2 = $v;
            }), this, $sm => $sm.MoveNext__());
            return;
          }
        }
        GetAwaiterResult(CreateReference(() => total2, $v => {
          total2 = $v;
        }));
        __set_trace(Math.imul(trace, 10) + 3 | 0);
        result = this.$local$result$2;
      } finally {
        if (!((total | 0) >= 0)) {
          __set_trace(Math.imul(trace, 10) + 4 | 0);
        }
      }
    } catch ($caught) {
      if (IsInstance($caught, "System.Exception") !== null) {
        const value = $caught;
        this.$state = -2 | 0;
        SetAsyncException(($r => CreateReference(() => $r.$builder, $v => {
          $r.$builder = $v;
        }))(this), value);
        return;
      } else
        throw $caught;
    }
    this.$state = -2 | 0;
    SetAsyncResult(($r => CreateReference(() => $r.$builder, $v => {
      $r.$builder = $v;
    }))(this), result);
  }
}

let trace = 0;
function __set_trace($v) {
  trace = $v | 0;
}

export function Compute(divisor) {
  divisor = divisor | 0;
  let value = new $Example_AsyncOrder$Compute$State2;
  const reference = CreateReference(() => value, $v => {
    value = Clone($v);
  });
  const value2 = CreateAsyncBuilder();
  reference.get().$builder = value2;
  value.divisor = divisor | 0;
  value.$state = -1 | 0;
  StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
    value.$builder = $v;
  }), CreateReference(() => value, $v => {
    value = Clone($v);
  }), $sm => $sm.MoveNext__());
  return TagTask(GetAsyncTask(CreateReference(() => value.$builder, $v => {
    value.$builder = $v;
  })), "System.Threading.Tasks.Task<int32>");
}
export function Trace() {
  return trace;
}
