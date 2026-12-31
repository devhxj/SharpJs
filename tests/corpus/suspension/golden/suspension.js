export let Trace = 0;
export function __set_Trace($v) {
  Trace = $v | 0;
}

export function Cursor(seed) {
  seed |= 0;
  return async function*() {
    yield seed * 2 | 0;
    await 0;
    yield seed * 3 | 0;
  }();
}
export function Progression(count) {
  count |= 0;
  return function*() {
    for (let i = 0; i < (count | 0); i++) {
      yield i * 3 | 0;
    }
  }();
}
export function Pulses(seed) {
  seed |= 0;
  return { async *[Symbol.asyncIterator]() {
    try {
      Trace = 3;
      await 0;
      yield seed;
      Trace = 4;
      await 0;
      yield seed + 1 | 0;
    } finally {
      Trace = Trace * 10 + 5 | 0;
    }
  } };
}
export function Reusable(seed) {
  seed |= 0;
  return { *[Symbol.iterator]() {
    yield seed;
    yield seed + 1 | 0;
  } };
}
export async function Sum(count) {
  count |= 0;
  let total = 0;
  for (let step = 1; step <= count; step = step + 1 | 0) {
    await 0;
    total = total + step | 0;
  }
  return total;
}
export function Values(seed) {
  seed |= 0;
  return function*() {
    try {
      try {
        yield seed;
      } finally {
        Trace = 1;
      }
      yield seed + 1 | 0;
    } finally {
      Trace = Trace * 10 + 2 | 0;
    }
  }();
}
