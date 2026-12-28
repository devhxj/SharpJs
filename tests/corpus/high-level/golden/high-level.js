import { Box as Box$1, Clone, CreateArray, CreateDelegate, CreateReference, DivideInt32, EnsureNotNull, GetArrayElement, IsInstance, NullableBox, NullableCompare, NullableEquals, NullableUnbox, NullableValue, SetArrayElement, UnboxAny } from "./runtime.mjs";

class $Example_Digits {
  $type = "Digits";
  $types = ["Digits", "System.Collections.IEnumerable", "System.Object"];
  Value = 0;
  Add__int32(digit) {
    const value2 = Math.imul(this.Value, 10) + digit | 0;
    this.Value = value2 | 0;
  }
  static $new__() {
    const $o = new $Example_Digits;
    $o.$ctor__();
    return $o;
  }
  $ctor__() { }
}

class $Example_HighLevel$Closure10_0 {
  $type = "HighLevel/<>c__DisplayClass10_0";
  $types = ["HighLevel/<>c__DisplayClass10_0", "System.Object"];
  local = 0;
  static $new__() {
    const $o = new $Example_HighLevel$Closure10_0;
    $o.$ctor__();
    return $o;
  }
  $ctor__() { }
  $lambda$CapturePerIteration$0__() {
    const value2 = EnsureNotNull(this).local + 1 | 0;
    EnsureNotNull(this).local = value2 | 0;
    return value2;
  }
}

class $Example_HighLevel$Closure7_0 {
  $type = "HighLevel/<>c__DisplayClass7_0";
  $types = ["HighLevel/<>c__DisplayClass7_0", "System.ValueType", "System.Object"];
  value = 0n;
  $clone() {
    const $c = new $Example_HighLevel$Closure7_0;
    $c.value = this.value;
    return $c;
  }
}

class $Example_HighLevel$Closure8_0 {
  $type = "HighLevel/<>c__DisplayClass8_0";
  $types = ["HighLevel/<>c__DisplayClass8_0", "System.ValueType", "System.Object"];
  delta = 0;
  factor = 0;
  $clone() {
    const $c = new $Example_HighLevel$Closure8_0;
    $c.delta = this.delta;
    $c.factor = this.factor;
    return $c;
  }
}

class $Example_HighLevel$Closure9_0 {
  $type = "HighLevel/<>c__DisplayClass9_0";
  $types = ["HighLevel/<>c__DisplayClass9_0", "System.ValueType", "System.Object"];
  seed = 0;
  $clone() {
    const $c = new $Example_HighLevel$Closure9_0;
    $c.seed = this.seed;
    return $c;
  }
}

class $Example_Point {
  $type = "Point";
  $types = ["Point", "System.Object"];
  $backing$Y = 0;
  X = 0;
  static $new__int32_int32(x, y) {
    const $o = new $Example_Point;
    $o.$ctor__int32_int32(x, y);
    return $o;
  }
  $ctor__int32_int32(x, y) {
    this.X = x | 0;
    this.$backing$Y = y | 0;
  }
  get_Y__() {
    return EnsureNotNull(this).$backing$Y;
  }
  set_Y__int32(value) {
    this.$backing$Y = value | 0;
  }
  Sum__() {
    return this.X + $Example_Point.prototype.get_Y__.call(this) | 0;
  }
  Deconstruct__int32_26_int32_26(first, second) {
    const x3 = this.X;
    first.set(x3 | 0);
    const y2 = $Example_Point.prototype.get_Y__.call(this);
    second.set(y2 | 0);
    const x2 = this.X;
    this.X = x2 + 1 | 0;
  }
}

class $Example_Score {
  $type = "Score";
  $types = ["Score", "System.Object"];
  Points = 0;
  static $new__int32(points) {
    const $o = new $Example_Score;
    $o.$ctor__int32(points);
    return $o;
  }
  $ctor__int32(points) {
    this.Points = points | 0;
  }
  static op_Addition__Score_int32(a, b) {
    return $Example_Score.$new__int32(EnsureNotNull(a).Points + b | 0);
  }
  static op_BitwiseAnd__Score_Score(a, b) {
    return $Example_Score.$new__int32(Math.imul(EnsureNotNull(a).Points, 10) + EnsureNotNull(b).Points | 0);
  }
  static op_BitwiseOr__Score_Score(a, b) {
    return $Example_Score.$new__int32(Math.imul(EnsureNotNull(a).Points, 100) + EnsureNotNull(b).Points | 0);
  }
  static op_True__Score(value) {
    return (EnsureNotNull(value).Points | 0) > 0 ? 1 : 0;
  }
  static op_False__Score(value) {
    return (EnsureNotNull(value).Points | 0) < 0 ? 1 : 0;
  }
}

let order = 0;
let total = null;
(() => {
  total = $Example_Score.$new__int32(0);
})();

function $local$SharedCapture$Read$9_1(arg0) {
  return arg0.get().seed;
}
export function Add(n, m) {
  n = n | 0;
  m = m | 0;
  let result = null;
  let merged;
  let value2 = Maybe(n);
  let value3 = Maybe(m);
  if (value2 != null & value3 != null) {
    merged = (value2 ?? 0) + (value3 ?? 0) | 0;
  } else {
    result = null;
    merged = result;
  }
  result = merged;
  return result ?? -1;
}
function Bind(p) {
  return CreateDelegate(EnsureNotNull(p), ($t, ...$a) => EnsureNotNull($t).Sum__(...$a), "0:100663300:", "System.Func<int32>", 1, 0);
}
function Both(left, divisor) {
  return $Example_Score.op_False__Score(left) ? left : $Example_Score.op_BitwiseAnd__Score_Score(left, Divide(divisor));
}
export function Box(n) {
  n = n | 0;
  let int32 = NullableUnbox(NullableBox("System.Int32", Maybe(n)), "System.Int32");
  return int32 ?? 17;
}
export function CaptureLong(value) {
  value = BigInt.asIntN(64, value);
  function Shift(amount) {
    return BigInt.asIntN(64, value + amount);
  }
  return BigInt.asIntN(64, Shift(3n) + Shift(9n));
}
export function CaptureMixed(factor, delta) {
  delta = delta | 0;
  function Scale(number) {
    return factor * Number(number + delta | 0);
  }
  return Scale(1) + Scale(3);
}
export function CapturePerIteration(seed) {
  seed = seed | 0;
  const array = CreateArray(null, 3, "System.Func<int32>", null);
  for (let i = 0; i < 3; i++) {
    const value2 = $Example_HighLevel$Closure10_0.$new__();
    const value3 = seed + i | 0;
    value2.local = value3 | 0;
    SetArrayElement(array, i, CreateDelegate(value2, ($t, ...$a) => $Example_HighLevel$Closure10_0.prototype.$lambda$CapturePerIteration$0__.call($t, ...$a), "0:100663354:", "System.Func<int32>", 1, 0), false);
  }
  return ((Math.imul(EnsureNotNull(GetArrayElement(array, 0, false))(), 1000) + Math.imul(EnsureNotNull(GetArrayElement(array, 1, false))(), 100) | 0) + Math.imul(EnsureNotNull(GetArrayElement(array, 0, false))(), 10) | 0) + EnsureNotNull(GetArrayElement(array, 2, false))() | 0;
}
export function Coalesce(n, divisor) {
  n = n | 0;
  divisor = divisor | 0;
  let value2 = Maybe(n);
  return value2 ?? DivideInt32(12, divisor);
}
export function Collection(divisor) {
  divisor = divisor | 0;
  order = 0;
  try {
    const digits = $Example_Digits.$new__();
    const value4 = Step(1);
    digits.Add__int32(value4);
    const value3 = DivideInt32(Step(2), divisor);
    digits.Add__int32(value3);
    const value2 = Step(3);
    digits.Add__int32(value2);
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
  const value2 = NullableCompare(Read(1, left), Read(2, right));
  const flag = NullableEquals(Read(3, left), Read(4, right));
  return (Math.imul(order, 100) + Math.imul(value2, 10) | 0) + ((flag | 0) !== 0 ? 1 : 0) | 0;
}
export function CompareWide(left, right) {
  left = BigInt.asIntN(64, left);
  right = BigInt.asIntN(64, right);
  return Math.imul(NullableCompare(left, right), 10) + ((NullableEquals(left, right) | 0) !== 0 ? 1 : 0) | 0;
}
export function Comparison(n, m) {
  n = n | 0;
  m = m | 0;
  let result = Maybe(n);
  let result2 = Maybe(m);
  if ((((result ?? 0) | 0) === ((result2 ?? 0) | 0) ? 1 : 0) & ((result != null | 0) === (result2 != null | 0) ? 1 : 0)) {
    return 1;
  }
  result2 = Maybe(n);
  result = Maybe(m);
  return (((result2 ?? 0) | 0) > ((result ?? 0) | 0) ? 1 : 0) & (result2 != null & result != null) ? 2 : 3;
}
function Divide(divisor) {
  return $Example_Score.$new__int32(DivideInt32(6, divisor));
}
function Either(left, divisor) {
  return $Example_Score.op_True__Score(left) ? left : $Example_Score.op_BitwiseOr__Score_Score(left, Divide(divisor));
}
function Encode(value) {
  if (!(value != null)) {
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
  const point = $Example_Point.$new__int32_int32(seed, 0);
  const value6 = Step(1);
  point.X = value6 | 0;
  const value5 = Step(2);
  point.set_Y__int32(value5);
  const value2 = point;
  const array = CreateArray(Int32Array, 3, "System.Int32", null);
  SetArrayElement(array, 0, Step(3) | 0, false);
  SetArrayElement(array, 1, Step(4) | 0, false);
  SetArrayElement(array, 2, Step(5) | 0, false);
  const value4 = Step(6);
  const value3 = Combine(Step(7), value4);
  return ((order + Math.imul(value2.Sum__(), 100) | 0) + Math.imul(GetArrayElement(array, 1, false) | 0, 10) | 0) + value3 | 0;
}
export function Invoke(x, y) {
  x = x | 0;
  y = y | 0;
  return EnsureNotNull(Bind($Example_Point.$new__int32_int32(x, y)))();
}
export function Logic(and, left, divisor) {
  left = left | 0;
  divisor = divisor | 0;
  const score = $Example_Score.$new__int32(left);
  return EnsureNotNull(and ? Both(score, divisor) : Either(score, divisor)).Points;
}
function Match(value) {
  let value2 = null;
  let int32 = 0;
  const point = IsInstance(value, "Point");
  if (point !== null && point !== undefined && (value2 = point, 1) && (EnsureNotNull(value2).X | 0) > 0) {
    return EnsureNotNull(value2).Sum__();
  }
  const int322 = IsInstance(value, "System.Int32");
  return int322 !== null && int322 !== undefined && (int32 = UnboxAny(int322, "System.Int32", true), 1) ? int32 + 1 | 0 : -1;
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
    const value2 = Math.imul(Step(3), 1000);
    const value3 = Step(1);
    return (value2 + Combine(DivideInt32(Step(2), divisor), value3) | 0) + Math.imul(order, 100) | 0;
  } catch ($caught) {
    if (IsInstance($caught, "System.DivideByZeroException") !== null) {
      return -order | 0;
    } else
      throw $caught;
  }
}
export function NullableSwitch(n) {
  n = n | 0;
  let value2 = Maybe(n);
  if (!(value2 != null)) {
    return 7;
  }
  switch ((value2 ?? 0) | 0) {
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
  total = $Example_Score.$new__int32(x);
  total = $Example_Score.op_Addition__Score_int32(total, y);
  return EnsureNotNull(total).Points;
}
export function Pattern(kind, value) {
  kind = kind | 0;
  value = value | 0;
  let merged;
  switch (kind) {
    case 1:
      merged = $Example_Point.$new__int32_int32(value, 2);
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
  let value2 = Maybe(n);
  return NullableValue(value2);
}
export function SharedCapture(seed) {
  seed = seed | 0;
  function Increase(value, arg1) {
    const value3 = arg1.get().seed + value | 0;
    const value2 = value3;
    arg1.get().seed = value3 | 0;
    return value2;
  }
  let value2 = new $Example_HighLevel$Closure9_0;
  value2.seed = seed | 0;
  return (Math.imul(Increase(2, CreateReference(() => value2, $v => {
    value2 = Clone($v);
  })), 100) + Math.imul($local$SharedCapture$Read$9_1(CreateReference(() => value2, $v => {
    value2 = Clone($v);
  })), 10) | 0) + Increase(1, CreateReference(() => value2, $v => {
    value2 = Clone($v);
  })) | 0;
}
export function Sparse(x) {
  x = x | 0;
  order = 0;
  const array = CreateArray(Int32Array, 5, "System.Int32", null);
  SetArrayElement(array, 1, Step(x) | 0, false);
  SetArrayElement(array, 3, Step(2) | 0, false);
  return (((((GetArrayElement(array, 0, false) | 0) + (GetArrayElement(array, 1, false) | 0) | 0) + (GetArrayElement(array, 2, false) | 0) | 0) + (GetArrayElement(array, 3, false) | 0) | 0) + (GetArrayElement(array, 4, false) | 0) | 0) + Math.imul(order, 100) | 0;
}
function Step(value) {
  order = Math.imul(order, 10) + value | 0;
  return value;
}
export function ThreeValues(a, b) {
  a = a | 0;
  b = b | 0;
  let total2 = Flag(a);
  let total3 = Flag(b);
  const value2 = Math.imul(Encode(!(total2 ?? false) && ((total3 ?? false) || total2 != null) ? total2 : total3), 10);
  total3 = Flag(a);
  total2 = Flag(b);
  return value2 + Encode(!(total3 ?? false) && ((total2 ?? false) || total3 != null) ? total2 : total3) | 0;
}
export function Unpack(x, y) {
  x = x | 0;
  y = y | 0;
  let value2 = 0;
  let value3 = 0;
  const point = $Example_Point.$new__int32_int32(x, y);
  const reference2 = CreateReference(() => value2, $v => {
    value2 = $v | 0;
  });
  const reference = CreateReference(() => value3, $v => {
    value3 = $v | 0;
  });
  point.Deconstruct__int32_26_int32_26(reference2, reference);
  return (Math.imul(value2, 100) + Math.imul(value3, 10) | 0) + point.X | 0;
}
export function UnpackInto(x, y) {
  x = x | 0;
  y = y | 0;
  let value2 = 0;
  let value3 = 0;
  const point = $Example_Point.$new__int32_int32(x, y);
  const point2 = $Example_Point.$new__int32_int32(0, 0);
  const reference2 = CreateReference(() => value2, $v => {
    value2 = $v | 0;
  });
  const reference = CreateReference(() => value3, $v => {
    value3 = $v | 0;
  });
  point.Deconstruct__int32_26_int32_26(reference2, reference);
  point2.X = value2 | 0;
  point2.set_Y__int32(value3);
  return (Math.imul(point2.X, 100) + Math.imul(point2.get_Y__(), 10) | 0) + point.X | 0;
}
export function Update(x, y) {
  x = x | 0;
  y = y | 0;
  const point = $Example_Point.$new__int32_int32(x, y);
  const x3 = point.X;
  point.X = x3 + y | 0;
  const y2 = point.get_Y__();
  point.set_Y__int32(Math.imul(y2, point.X));
  const x2 = point.X;
  point.X = x2 + 1 | 0;
  return x2 + point.Sum__() | 0;
}
