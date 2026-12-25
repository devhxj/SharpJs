export let Trace = 0;
export function __set_Trace($v) {
  Trace = $v | 0;
}

export function Cursor(seed) {
  seed = seed | 0;
  return async function*() {
    yield Math.imul(seed, 2);
    await 0;
    yield Math.imul(seed, 3);
  }();
}
export function Progression(count) {
  count = count | 0;
  return function*() {
    for (let i = 0; i < (count | 0); i++) {
      yield Math.imul(i, 3);
    }
  }();
}
export function Pulses(seed) {
  seed = seed | 0;
  return { [Symbol.asyncIterator]: () => async function*(seed) {
    try {
      Trace = 3;
      await 0;
      yield seed;
      Trace = 4;
      await 0;
      yield seed + 1 | 0;
    } finally {
      Trace = Math.imul(Trace, 10) + 5 | 0;
    }
  }(seed) };
}
export function Reusable(seed) {
  seed = seed | 0;
  return { [Symbol.iterator]: () => function*(seed) {
    yield seed;
    yield seed + 1 | 0;
  }(seed) };
}
export async function Sum(count) {
  count = count | 0;
  let total = 0;
  for (let step = 1; step <= count; step = step + 1 | 0) {
    await 0;
    total = total + step | 0;
  }
  return total;
}
export function Values(seed) {
  seed = seed | 0;
  return function*() {
    try {
      try {
        yield seed;
      } finally {
        Trace = 1;
      }
      yield seed + 1 | 0;
    } finally {
      Trace = Math.imul(Trace, 10) + 2 | 0;
    }
  }();
}
