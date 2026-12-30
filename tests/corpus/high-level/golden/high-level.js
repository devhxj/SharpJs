import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
import { CreateDelegate } from "./bcl/DelegateModule.js";
import { CreateTypeInitializationError } from "./bcl/ExceptionModule.js";
import { RegisterType } from "./bcl/MetadataModule.js";
import { NullableBox, NullableCompare, NullableEquals, NullableUnbox, NullableValue } from "./bcl/NullableModule.js";
import { DivideInt32 } from "./bcl/NumericModule.js";
import { Box as Box$1, Clone, CreateReference, EnsureNotNull, IsInstance, UnboxAny } from "./bcl/RuntimeModule.js";

class Digits {
  constructor() {
    RegisterType(this, ["Digits", "System.Collections.IEnumerable", "System.Object"], Digits.prototype, null);
  }
  Value = 0;
  Add(digit) {
    const value = Math.imul(this.Value, 10) + digit | 0;
    this.Value = value | 0;
  }
  static $new() {
    const $o = new Digits;
    $o.$ctor();
    return $o;
  }
  $ctor() { }
}

class HighLevel$Closure10_0 {
  constructor() {
    RegisterType(this, ["HighLevel/<>c__DisplayClass10_0", "System.Object"], HighLevel$Closure10_0.prototype, null);
  }
  local = 0;
  static $new() {
    const $o = new HighLevel$Closure10_0;
    $o.$ctor();
    return $o;
  }
  $ctor() { }
  $lambda$CapturePerIteration$0() {
    const value = EnsureNotNull(this).local + 1 | 0;
    EnsureNotNull(this).local = value | 0;
    return value;
  }
}

class HighLevel$Closure9_0 {
  constructor() {
    RegisterType(this, ["HighLevel/<>c__DisplayClass9_0", "System.ValueType", "System.Object"], HighLevel$Closure9_0.prototype, HighLevel$Closure9_0.$copy);
  }
  seed = 0;
  static $copy($source, $c) {
    $c ??= new HighLevel$Closure9_0;
    $c.seed = $source.seed;
    return $c;
  }
}

class Point {
  constructor() {
    RegisterType(this, ["Point", "System.Object"], Point.prototype, null);
  }
  $backing$Y = 0;
  X = 0;
  static $new(x, y) {
    const $o = new Point;
    $o.$ctor(x, y);
    return $o;
  }
  $ctor(x, y) {
    this.X = x | 0;
    this.$backing$Y = y | 0;
  }
  get_Y() {
    return EnsureNotNull(this).$backing$Y;
  }
  set_Y(value) {
    this.$backing$Y = value | 0;
  }
  Sum() {
    return this.X + Point.prototype.get_Y.call(this) | 0;
  }
  Deconstruct(first, second) {
    const x2 = this.X;
    first.set(x2 | 0);
    const y = Point.prototype.get_Y.call(this);
    second.set(y | 0);
    const x = this.X;
    this.X = x + 1 | 0;
  }
}

class Score {
  constructor() {
    RegisterType(this, ["Score", "System.Object"], Score.prototype, null);
  }
  Points = 0;
  static $new(points) {
    const $o = new Score;
    $o.$ctor(points);
    return $o;
  }
  $ctor(points) {
    this.Points = points | 0;
  }
  static op_Addition(a, b) {
    return Score.$new(EnsureNotNull(a).Points + b | 0);
  }
  static op_BitwiseAnd(a, b) {
    return Score.$new(Math.imul(EnsureNotNull(a).Points, 10) + EnsureNotNull(b).Points | 0);
  }
  static op_BitwiseOr(a, b) {
    return Score.$new(Math.imul(EnsureNotNull(a).Points, 100) + EnsureNotNull(b).Points | 0);
  }
  static op_True(value) {
    return (EnsureNotNull(value).Points | 0) > 0 ? 1 : 0;
  }
  static op_False(value) {
    return (EnsureNotNull(value).Points | 0) < 0 ? 1 : 0;
  }
}

let order = 0;
let total = null;
(() => {
  try {
    total = Score.$new(0);
  } catch ($initCause) {
    throw CreateTypeInitializationError("HighLevel", $initCause);
  }
})();

export function Add(n, m) {
  n = n | 0;
  m = m | 0;
  let result = null;
  let merged;
  let value = Maybe(n);
  let value2 = Maybe(m);
  if ((value ?? null) !== null & (value2 ?? null) !== null) {
    merged = (value ?? 0) + (value2 ?? 0) | 0;
  } else {
    result = null;
    merged = result;
  }
  result = merged;
  return result ?? -1;
}
function Bind(p) {
  return CreateDelegate(EnsureNotNull(p), ($t, ...$a) => EnsureNotNull($t).Sum(...$a), "[Example]Point::Sum|32/0/0/int32|", "System.Func<System.Int32>", 1, 0);
}
function Both(left, divisor) {
  return Score.op_False(left) ? left : Score.op_BitwiseAnd(left, Divide(divisor));
}
export function Box(n) {
  n = n | 0;
  return NullableUnbox(NullableBox("System.Int32", Maybe(n)), "System.Int32") ?? 17;
}
export function CaptureLong(value) {
  function Shift(amount) {
    return value + amount;
  }
  return Shift(3) + Shift(9);
}
export function CaptureMixed(factor, delta) {
  delta = delta | 0;
  function Scale(number) {
    return factor * (number + delta | 0);
  }
  return Scale(1) + Scale(3);
}
export function CapturePerIteration(seed) {
  seed = seed | 0;
  const array = CreateArray(null, 3, "System.Func<System.Int32>", null);
  for (let i = 0; i < 3; i++) {
    const value = HighLevel$Closure10_0.$new();
    const value2 = seed + i | 0;
    value.local = value2 | 0;
    SetArrayElement(array, i, CreateDelegate(value, ($t, ...$a) => HighLevel$Closure10_0.prototype.$lambda$CapturePerIteration$0.call($t, ...$a), "[Example]HighLevel/<>c__DisplayClass10_0::<CapturePerIteration>b__0|32/0/0/int32|", "System.Func<System.Int32>", 1, 0), false);
  }
  return ((Math.imul(EnsureNotNull(GetArrayElement(array, 0, false))(), 1000) + Math.imul(EnsureNotNull(GetArrayElement(array, 1, false))(), 100) | 0) + Math.imul(EnsureNotNull(GetArrayElement(array, 0, false))(), 10) | 0) + EnsureNotNull(GetArrayElement(array, 2, false))() | 0;
}
export function Coalesce(n, divisor) {
  n = n | 0;
  divisor = divisor | 0;
  let value = Maybe(n);
  return value ?? DivideInt32(12, divisor);
}
export function Collection(divisor) {
  divisor = divisor | 0;
  order = 0;
  try {
    const digits = Digits.$new();
    const value3 = Step(1);
    digits.Add(value3);
    const value2 = DivideInt32(Step(2), divisor);
    digits.Add(value2);
    const value = Step(3);
    digits.Add(value);
    return Math.imul(digits.Value, 1000) + order | 0;
  } catch ($caught) {
    if (IsInstance($caught, "System.DivideByZeroException") !== null) {
      return -order | 0;
    } else
      throw $caught;
  }
}
function Combine(first, second) {
  return Math.imul(first, 10) + second | 0;
}
export function CompareFloating(left, right) {
  left = left | 0;
  right = right | 0;
  return Math.imul(10, NullableCompare(Floating(left), Floating(right))) + ((NullableEquals(Floating(left), Floating(right)) | 0) !== 0 ? 1 : 0) | 0;
}
export function CompareNullable(left, right) {
  left = left | 0;
  right = right | 0;
  order = 0;
  const value = NullableCompare(Read(1, left), Read(2, right));
  const flag = NullableEquals(Read(3, left), Read(4, right));
  return (Math.imul(order, 100) + Math.imul(value, 10) | 0) + ((flag | 0) !== 0 ? 1 : 0) | 0;
}
export function CompareWide(left, right) {
  return Math.imul(NullableCompare(left, right), 10) + ((NullableEquals(left, right) | 0) !== 0 ? 1 : 0) | 0;
}
export function Comparison(n, m) {
  n = n | 0;
  m = m | 0;
  let result = Maybe(n);
  let result2 = Maybe(m);
  if ((((result ?? 0) | 0) === ((result2 ?? 0) | 0) ? 1 : 0) & (((result ?? null) !== null | 0) === ((result2 ?? null) !== null | 0) ? 1 : 0)) {
    return 1;
  }
  result2 = Maybe(n);
  result = Maybe(m);
  return (((result2 ?? 0) | 0) > ((result ?? 0) | 0) ? 1 : 0) & ((result2 ?? null) !== null & (result ?? null) !== null) ? 2 : 3;
}
function Divide(divisor) {
  return Score.$new(DivideInt32(6, divisor));
}
function Either(left, divisor) {
  return Score.op_True(left) ? left : Score.op_BitwiseOr(left, Divide(divisor));
}
function Encode(value) {
  if ((value ?? null) === null) {
    return 0;
  }
  return NullableValue(value) ? 2 : 1;
}
function Flag(value) {
  if ((value | 0) >= 0) {
    return (value | 0) !== 0;
  }
  return null;
}
function Floating(kind) {
  switch (kind | 0) {
    case -1:
      return null;
    case 0:
      return -NaN;
    case 1:
      return -0;
    default:
      return -Infinity;
  }
}
export function Initializers(seed) {
  seed = seed | 0;
  order = 0;
  const point = Point.$new(seed, 0);
  const value5 = Step(1);
  point.X = value5 | 0;
  const value4 = Step(2);
  point.set_Y(value4);
  const value = point;
  const array = new Int32Array(3);
  array[0] = Step(3);
  array[1] = Step(4);
  array[2] = Step(5);
  const value3 = Step(6);
  const value2 = Combine(Step(7), value3);
  return ((order + Math.imul(value.Sum(), 100) | 0) + Math.imul(array[1], 10) | 0) + value2 | 0;
}
export function Invoke(x, y) {
  x = x | 0;
  y = y | 0;
  return EnsureNotNull(Bind(Point.$new(x, y)))();
}
export function Logic(and, left, divisor) {
  left = left | 0;
  divisor = divisor | 0;
  const score = Score.$new(left);
  return EnsureNotNull(and ? Both(score, divisor) : Either(score, divisor)).Points;
}
function Match(value) {
  let value2;
  let int32;
  const point = IsInstance(value, "Point");
  if ((point ?? null) !== null && (value2 = point, 1) && (EnsureNotNull(value2).X | 0) > 0) {
    return EnsureNotNull(value2).Sum();
  }
  const int322 = IsInstance(value, "System.Int32");
  return (int322 ?? null) !== null && (int32 = UnboxAny(int322, "System.Int32", true), 1) ? int32 + 1 | 0 : -1;
}
function Maybe(n) {
  if ((n | 0) >= 0) {
    return n;
  }
  return null;
}
export function Named(divisor) {
  divisor = divisor | 0;
  order = 0;
  try {
    const value = Math.imul(Step(3), 1000);
    const value2 = Step(1);
    return (value + Combine(DivideInt32(Step(2), divisor), value2) | 0) + Math.imul(order, 100) | 0;
  } catch ($caught) {
    if (IsInstance($caught, "System.DivideByZeroException") !== null) {
      return -order | 0;
    } else
      throw $caught;
  }
}
export function NullableSwitch(n) {
  n = n | 0;
  let value = Maybe(n);
  if ((value ?? null) === null) {
    return 7;
  }
  switch ((value ?? 0) | 0) {
    case 0:
      return 11;
    case 1:
      return 13;
    case 2:
      return 19;
    default:
      return 23;
  }
}
export function Operator(x, y) {
  x = x | 0;
  y = y | 0;
  total = Score.$new(x);
  total = Score.op_Addition(total, y);
  return EnsureNotNull(total).Points;
}
export function Pattern(kind, value) {
  kind = kind | 0;
  value = value | 0;
  let merged;
  switch (kind) {
    case 1:
      merged = Point.$new(value, 2);
      break;
    case 0:
      merged = null;
      break;
    default:
      merged = Box$1("System.Int32", value, true);
      break;
  }
  return Match(merged);
}
function Read(digit, n) {
  order = Math.imul(order, 10) + digit | 0;
  return Maybe(n);
}
export function Required(n) {
  n = n | 0;
  let value = Maybe(n);
  return NullableValue(value);
}
export function SharedCapture(seed) {
  seed = seed | 0;
  function Increase(value, arg1) {
    const value3 = arg1.get().seed + value | 0;
    const value2 = value3;
    arg1.get().seed = value3 | 0;
    return value2;
  }
  function Read$c5efb787(arg0) {
    return arg0.get().seed;
  }
  let value = new HighLevel$Closure9_0;
  value.seed = seed | 0;
  return (Math.imul(Increase(2, CreateReference(() => value, $v => {
    value = Clone($v, value);
  })), 100) + Math.imul(Read$c5efb787(CreateReference(() => value, $v => {
    value = Clone($v, value);
  })), 10) | 0) + Increase(1, CreateReference(() => value, $v => {
    value = Clone($v, value);
  })) | 0;
}
export function Sparse(x) {
  x = x | 0;
  order = 0;
  const array = new Int32Array(5);
  array[1] = Step(x);
  array[3] = Step(2);
  return ((((array[0] + array[1] | 0) + array[2] | 0) + array[3] | 0) + array[4] | 0) + Math.imul(order, 100) | 0;
}
function Step(value) {
  order = Math.imul(order, 10) + value | 0;
  return value;
}
export function ThreeValues(a, b) {
  a = a | 0;
  b = b | 0;
  let result = Flag(a);
  let result2 = Flag(b);
  const value = Math.imul(Encode(!(result ?? false) && ((result2 ?? false) || (result ?? null) !== null) ? result : result2), 10);
  result2 = Flag(a);
  result = Flag(b);
  return value + Encode(!(result2 ?? false) && ((result ?? false) || (result2 ?? null) !== null) ? result : result2) | 0;
}
export function Unpack(x, y) {
  x = x | 0;
  y = y | 0;
  let value;
  let value2;
  const point = Point.$new(x, y);
  const reference2 = CreateReference(() => value, $v => {
    value = $v | 0;
  });
  const reference = CreateReference(() => value2, $v => {
    value2 = $v | 0;
  });
  point.Deconstruct(reference2, reference);
  return (Math.imul(value, 100) + Math.imul(value2, 10) | 0) + point.X | 0;
}
export function UnpackInto(x, y) {
  x = x | 0;
  y = y | 0;
  let value;
  let value2;
  const point = Point.$new(x, y);
  const point2 = Point.$new(0, 0);
  const reference2 = CreateReference(() => value, $v => {
    value = $v | 0;
  });
  const reference = CreateReference(() => value2, $v => {
    value2 = $v | 0;
  });
  point.Deconstruct(reference2, reference);
  point2.X = value | 0;
  point2.set_Y(value2);
  return (Math.imul(point2.X, 100) + Math.imul(point2.get_Y(), 10) | 0) + point.X | 0;
}
export function Update(x, y) {
  x = x | 0;
  y = y | 0;
  const point = Point.$new(x, y);
  const x3 = point.X;
  point.X = x3 + y | 0;
  const y2 = point.get_Y();
  point.set_Y(Math.imul(y2, point.X));
  const x2 = point.X;
  point.X = x2 + 1 | 0;
  return x2 + point.Sum() | 0;
}
