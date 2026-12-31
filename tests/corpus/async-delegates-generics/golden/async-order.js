import { DivideInt32 } from "./bcl/NumericModule.js";

let trace = 0;

export async function Compute(divisor) {
  divisor |= 0;
  trace = 1;
  try {
    await 0;
    trace = trace * 10 + 2 | 0;
    const result = DivideInt32(12, divisor);
    await 0;
    trace = trace * 10 + 3 | 0;
    return result;
  } finally {
    trace = trace * 10 + 4 | 0;
  }
}
export function Trace() {
  return trace;
}
