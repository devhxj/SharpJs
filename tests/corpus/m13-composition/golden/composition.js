import { CreateArray, GetArrayElementReference, SetArrayElement, TagArray } from "./bcl/ArrayModule.js";
import { AppendFormattedAligned, AppendFormattedFormat, AppendLiteral, Create, ToStringAndClear } from "./bcl/DefaultInterpolatedStringHandlerModule.js";
import { CreateDelegate } from "./bcl/DelegateModule.js";
import { Create as Create$1, GetItem, SetItem } from "./bcl/DictionaryT2Module.js";
import { Aggregate, OrderBy, ThenBy } from "./bcl/EnumerableModule.js";
import { CreateException, CreateTypeInitializationError, GetInnerException } from "./bcl/ExceptionModule.js";
import { RegisterType } from "./bcl/MetadataModule.js";
import { AddCheckedUInt32, ConvertChecked } from "./bcl/NumericModule.js";
import { Box, Clone, CreateObject, CreateReference, EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";
import { GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, TagTask, TaskFromException, TaskFromResult, WhenAny } from "./bcl/TaskModule.js";

class Composition$Closure11_0 {
  constructor() {
    RegisterType(this, ["Composition/<>c__DisplayClass11_0", "System.Object"], Composition$Closure11_0.prototype, null);
  }
  count = 0;
  $lambda$OrderedFold$1(i) {
    const value = EnsureNotNull(this).count + 1 | 0;
    EnsureNotNull(this).count = value;
    return i;
  }
}

class Composition$Closure12_0 {
  n = 0;
}

class Base {
  constructor() {
    RegisterType(this, ["Composition/Base", "System.Object"], Base.prototype, null);
  }
  Get() {
    return CreateObject();
  }
  static $new() {
    const $o = new Base;
    $o.$ctor();
    return $o;
  }
  $ctor() { }
}

class Derived extends Base {
  constructor() {
    super();
    RegisterType(this, ["Composition/Derived", "Composition/Base", "System.Object"], Derived.prototype, null);
    Base.prototype.$ctor.call(this);
  }
  Get() {
    return "derived";
  }
}

class Failed {
  static $storageValue = 0;
  static get Value() {
    Failed.$ensureInitialized();
    return Failed.$storageValue;
  }
  static set Value($value) {
    Failed.$ensureInitialized();
    Failed.$storageValue = $value;
  }
  static $ensureInitialized() {
    Failed.$ensureInitialized = () => { };
    try {
      attempts = attempts + 1 | 0;
      Failed.Value = 5;
      throw CreateException(["System.InvalidOperationException", "System.SystemException", "System.Exception", "System.Object"], "Operation is not valid due to the current state of the object.", null, null);
    } catch ($initCause) {
      const $initError = CreateTypeInitializationError("Composition+Failed", $initCause);
      Failed.$ensureInitialized = () => {
        throw $initError;
      };
      throw $initError;
    }
  }
}

class Key {
  constructor() {
    RegisterType(this, ["Composition/Key", "System.IEquatable<Composition/Key>", "System.ValueType", "System.Object"], Key.prototype, Key.$copy);
  }
  $backing$A = 0;
  $backing$B = 0;
  static $copy($source, $c) {
    $c ??= new Key;
    $c.$backing$A = $source.$backing$A;
    $c.$backing$B = $source.$backing$B;
    return $c;
  }
  static $new(A, B) {
    const $o = new Key;
    $o.$ctor(A, B);
    return $o;
  }
  $ctor(A, B) {
    this.$backing$A = A | 0;
    this.$backing$B = B | 0;
  }
  GetHashCode() {
    return Math.imul(this.$backing$A | 0, -1521134295) + (this.$backing$B | 0) | 0;
  }
  Equals$133941e7(other) {
    return this.$backing$A === other.$backing$A ? this.$backing$B === other.$backing$B : 0;
  }
  $equals($a0) {
    return this.Equals$133941e7($a0);
  }
  $hashCode() {
    return this.GetHashCode();
  }
}

class Pair {
  constructor() {
    RegisterType(this, ["Composition/Pair", "System.ValueType", "System.Object"], Pair.prototype, Pair.$copy);
  }
  Left = 0;
  Right = 0;
  static $copy($source, $c) {
    $c ??= new Pair;
    $c.Left = $source.Left;
    $c.Right = $source.Right;
    return $c;
  }
}

let attempts = 0;

function Add(left, right) {
  return left + right & 255;
}
export function Arithmetic(n) {
  n |= 0;
  const value = n & 255;
  const value2 = Add(value, 1);
  try {
    return value2 + 1000 * CheckedAdd(value, 1) | 0;
  } catch ($caught) {
    if (IsInstance($caught, "System.OverflowException") !== null) {
      return value2 - 1 | 0;
    } else
      throw $caught;
  }
}
export function ArrayAddress(x) {
  x |= 0;
  const array = x ? TagArray(CreateArray(null, 1, "System.String", null), ["System.Collections.Generic.IReadOnlyList<System.Object>"]) : TagArray(CreateArray(null, 1, "System.Object", null), ["System.Collections.Generic.IReadOnlyList<System.Object>"]);
  let total = 0;
  try {
    const reference = GetArrayElementReference(array, 0, false, "System.Object");
    total = total + 1 | 0;
    reference.set("ok");
    return total;
  } catch ($caught) {
    if (IsInstance($caught, "System.ArrayTypeMismatchException") !== null) {
      return 10 + total | 0;
    } else
      throw $caught;
  }
}
export function CapturedExpression(n) {
  n |= 0;
  const value3 = new Composition$Closure12_0;
  value3.n = n;
  const value = CreateDelegate({}, i => i + value3.n | 0, "", "System.Func<System.Int32, System.Int32>", 1, 1);
  const value2 = value(2);
  const n2 = value3.n;
  value3.n = n2 + 4 | 0;
  return 100 * value2 + value(-1) | 0;
}
function CheckedAdd(left, right) {
  return ConvertChecked(AddCheckedUInt32(left, right) >>> 0, 0, 255, false, false);
}
export function Dispatch(derived) {
  const value = (derived ? new Derived : Base.$new()).Get();
  const array = TagArray(CreateArray(null, 1, "System.String", null), ["System.Collections.Generic.IReadOnlyList<System.Object>"]);
  SetArrayElement(array, 0, "item", false);
  return (IsInstance(value, "System.String") !== null) + (IsInstance(array, "System.Collections.Generic.IReadOnlyList<System.Object>") === null ? 0 : 2) + (IsInstance(array, "System.Collections.Generic.IEnumerable<System.Int32>") === null ? 0 : 4) | 0;
}
export async function FirstCompleted(n) {
  n |= 0;
  const value2 = n >= 0 ? TagTask(TaskFromResult(n), "System.Threading.Tasks.Task<System.Int32>") : TagTask(TaskFromException(CreateException(["System.InvalidOperationException", "System.SystemException", "System.Exception", "System.Object"], "Operation is not valid due to the current state of the object.", null, null)), "System.Threading.Tasks.Task<System.Int32>");
  const array = TagArray(CreateArray(null, 2, "System.Threading.Tasks.Task<System.Int32>", null), ["System.Collections.Generic.IReadOnlyList<System.Object>"]);
  SetArrayElement(array, 0, value2, false);
  SetArrayElement(array, 1, TagTask(TaskFromResult(99), "System.Threading.Tasks.Task<System.Int32>"), false);
  const awaiter2 = GetAwaiter(TagTask(WhenAny(array), "System.Threading.Tasks.Task<System.Threading.Tasks.Task<System.Int32>>"));
  if (!IsAwaiterCompleted(awaiter2)) {
    try {
      await awaiter2.$task;
    } catch { }
  }
  const value = TagTask(GetAwaiterResult(awaiter2), "System.Threading.Tasks.Task<System.Int32>");
  try {
    const awaiter = GetAwaiter(value);
    if (!IsAwaiterCompleted(awaiter)) {
      try {
        await awaiter.$task;
      } catch { }
    }
    return GetAwaiterResult(awaiter);
  } catch ($caught) {
    if (IsInstance($caught, "System.InvalidOperationException") !== null) {
      return -2;
    } else
      throw $caught;
  }
}
export function Formatted(n) {
  n |= 0;
  let value = Create(3, 2);
  AppendLiteral(value, "|");
  AppendFormattedAligned(CreateReference(() => value, $v => {
    value = $v;
  }), Box("System.Int32", n, true), 5);
  AppendLiteral(value, "|");
  const value2 = Box("System.Double", n + 0.125, true);
  AppendFormattedFormat(value, value2, "F2");
  AppendLiteral(value, "|");
  return ToStringAndClear(value);
}
export function Initializer(read) {
  try {
    return read ? Failed.Value : attempts;
  } catch ($caught) {
    if (IsInstance($caught, "System.TypeInitializationException") !== null) {
      return attempts * 10 + (IsInstance(GetInnerException($caught), "System.InvalidOperationException") === null ? 3 : 2) | 0;
    } else
      throw $caught;
  }
}
export function OrderedFold(n) {
  n |= 0;
  const value = new Composition$Closure11_0;
  value.count = 0;
  return Aggregate(ThenBy(OrderBy(TagArray(CreateArray(Int32Array, 6, "System.Int32", [2, n, 3, 0, n, 1]), ["System.Collections.Generic.IEnumerable<System.Int32>"]), i => i & 1), CreateDelegate(value, ($t, ...$a) => Composition$Closure11_0.prototype.$lambda$OrderedFold$1.call($t, ...$a), "[Example]Composition/<>c__DisplayClass11_0::<OrderedFold>b__1|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1)), 0, (a, b) => a * 10 + b | 0) * 10 + value.count | 0;
}
function Replace(whole, field, x) {
  let pair = new Pair;
  pair.Left = x + 1 | 0;
  pair.Right = 4;
  const value = Clone(pair);
  whole.set(value);
  field.set(field.get() + 3 | 0);
}
export function StoreAndReplace(x) {
  x |= 0;
  let pair3 = new Pair;
  pair3.Left = x;
  pair3.Right = 3;
  let pair = Clone(pair3);
  const value2 = Create$1("System.Collections.Generic.Dictionary<Composition/Key, Composition/Pair>", "System.Collections.Generic.KeyValuePair<Composition/Key, Composition/Pair>");
  const key = Key.$new(x, 1);
  const value = Clone(pair);
  SetItem(value2, Clone(key), Clone(value), "Composition/Key");
  Replace(CreateReference(() => pair, $v => {
    pair = Clone($v, pair);
  }), CreateReference(() => pair.Right, $v => {
    pair.Right = $v | 0;
  }), x);
  const pair2 = Clone(GetItem(value2, Key.$new(x, 1), "Composition/Key"));
  return pair2.Left * 1000 + pair2.Right * 100 + pair.Left * 10 + pair.Right | 0;
}
