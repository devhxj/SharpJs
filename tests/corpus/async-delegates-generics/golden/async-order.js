import { $Example_AsyncOrder$Compute$State2 } from "./types.mjs";
import { Clone, CreateAsyncBuilder, CreateReference, GetAsyncTask, StartAsyncBuilder, TagTask } from "./runtime.mjs";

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
  }));
  return TagTask(GetAsyncTask(CreateReference(() => value.$builder, $v => {
    value.$builder = $v;
  })), "System.Threading.Tasks.Task<int32>");
}
export function Trace() {
  return trace;
}

export { __set_trace, trace };
