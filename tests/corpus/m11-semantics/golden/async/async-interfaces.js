import { $Example_AsyncInterfaces$Enumerate$State3, $Example_AsyncInterfaces$Use$State4 } from "./types.mjs";
import { Clone, CreateAsyncBuilder, CreateReference, GetAsyncTask, StartAsyncBuilder, TagTask } from "./runtime.mjs";

let trace = 0;
function __set_trace($v) {
  trace = $v | 0;
}

export function Enumerate(limit, stop) {
  limit = limit | 0;
  stop = stop | 0;
  let value = new $Example_AsyncInterfaces$Enumerate$State3;
  const reference = CreateReference(() => value, $v => {
    value = Clone($v);
  });
  const value2 = CreateAsyncBuilder();
  reference.get().$builder = value2;
  value.limit = limit | 0;
  value.stop = stop | 0;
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
export function Use(fail) {
  let value = new $Example_AsyncInterfaces$Use$State4;
  const reference = CreateReference(() => value, $v => {
    value = Clone($v);
  });
  const value2 = CreateAsyncBuilder();
  reference.get().$builder = value2;
  value.fail = Boolean(Boolean(fail));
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

export { __set_trace, trace };
