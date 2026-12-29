import { DivideInt32 } from "./bcl/NumericModule.js";
import { CreateReference, IsInstance } from "./bcl/RuntimeModule.js";
import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, Yield } from "./bcl/TaskModule.js";

class $Example_AsyncOrder$Compute$State2 {
  $type = "AsyncOrder/<Compute>d__2";
  $types = ["AsyncOrder/<Compute>d__2", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"];
  $awaiter1 = null;
  $builder = null;
  $local$result$2 = 0;
  $state = 0;
  divisor = 0;
  $clone($c) {
    $c ??= new $Example_AsyncOrder$Compute$State2;
    $c.$awaiter1 = this.$awaiter1;
    $c.$builder = this.$builder;
    $c.$local$result$2 = this.$local$result$2;
    $c.$state = this.$state;
    $c.divisor = this.divisor;
    return $c;
  }
  MoveNext__() {
    let result;
    let result2;
    let result3;
    let total = this.$state;
    try {
      if (!(total >>> 0 <= 1)) {
        __set_trace(1);
      }
      try {
        $join0: {
          if (total) {
            if ((total | 0) === 1) {
              result2 = this.$awaiter1;
              this.$awaiter1 = null;
              const value5 = -1;
              total = value5;
              this.$state = value5 | 0;
              break $join0;
            }
            result3 = Yield();
            result2 = GetAwaiter(result3);
            if (!IsAwaiterCompleted(result2)) {
              const value4 = 0;
              total = value4;
              this.$state = value4 | 0;
              this.$awaiter1 = result2;
              AwaitAsync(CreateReference(() => this.$builder, $v => {
                this.$builder = $v;
              }), CreateReference(() => result2, $v => {
                result2 = $v;
              }), this, $sm => $sm.MoveNext__());
              return;
            }
          } else {
            result2 = this.$awaiter1;
            this.$awaiter1 = null;
            const value3 = -1;
            total = value3;
            this.$state = value3 | 0;
          }
          GetAwaiterResult(result2);
          __set_trace(Math.imul(trace, 10) + 2 | 0);
          this.$local$result$2 = DivideInt32(12, this.divisor) | 0;
          result3 = Yield();
          result2 = GetAwaiter(result3);
          if (!IsAwaiterCompleted(result2)) {
            const value2 = 1;
            total = value2;
            this.$state = value2 | 0;
            this.$awaiter1 = result2;
            AwaitAsync(CreateReference(() => this.$builder, $v => {
              this.$builder = $v;
            }), CreateReference(() => result2, $v => {
              result2 = $v;
            }), this, $sm => $sm.MoveNext__());
            return;
          }
        }
        GetAwaiterResult(result2);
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
        SetAsyncException(this.$builder, value);
        return;
      } else
        throw $caught;
    }
    this.$state = -2 | 0;
    SetAsyncResult(this.$builder, result);
  }
}

let trace = 0;
function __set_trace($v) {
  trace = $v | 0;
}

export function Compute(divisor) {
  divisor = divisor | 0;
  let value = new $Example_AsyncOrder$Compute$State2;
  value.$builder = CreateAsyncBuilder();
  value.divisor = divisor | 0;
  value.$state = -1 | 0;
  StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
    value.$builder = $v;
  }), value, $sm => $sm.MoveNext__());
  return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<int32>");
}
export function Trace() {
  return trace;
}
