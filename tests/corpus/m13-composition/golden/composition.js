import { CreateArray, GetArrayElementReference, InitializeArray, SetArrayElement, TagArray } from "./bcl/ArrayModule.js";
import { AppendFormattedAligned, AppendFormattedFormat, AppendLiteral, Create, ToStringAndClear } from "./bcl/DefaultInterpolatedStringHandlerModule.js";
import { CreateDelegate } from "./bcl/DelegateModule.js";
import { Create as Create$1, GetItem, SetItem } from "./bcl/DictionaryT2Module.js";
import { Aggregate, OrderBy, ThenBy } from "./bcl/EnumerableModule.js";
import { CreateException, CreateTypeInitializationError, GetInnerException } from "./bcl/ExceptionModule.js";
import { RegisterType } from "./bcl/MetadataModule.js";
import { AddCheckedUInt32, ConvertChecked } from "./bcl/NumericModule.js";
import { Box, Clone, CreateObject, CreateReference, EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";
import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, TaskFromException, TaskFromResult, WhenAny } from "./bcl/TaskModule.js";

class Composition$Lambdas {
  constructor() {
    RegisterType(this, ["Composition/<>c", "System.Object"], Composition$Lambdas.prototype, null);
  }
  static $callback11_0 = null;
  static $callback11_2 = null;
  static $singleton = null;
  static {
    Composition$Lambdas.$singleton = Composition$Lambdas.$new();
  }
  static $new() {
    const $o = new Composition$Lambdas;
    $o.$ctor();
    return $o;
  }
  $ctor() { }
  $lambda$OrderedFold$11_0(i) {
    return i & 1;
  }
  $lambda$OrderedFold$11_2(a, b) {
    return Math.imul(a, 10) + b | 0;
  }
}

class Composition$Closure11_0 {
  constructor() {
    RegisterType(this, ["Composition/<>c__DisplayClass11_0", "System.Object"], Composition$Closure11_0.prototype, null);
  }
  count = 0;
  static $new() {
    const $o = new Composition$Closure11_0;
    $o.$ctor();
    return $o;
  }
  $ctor() { }
  $lambda$OrderedFold$1(i) {
    const value = EnsureNotNull(this).count + 1 | 0;
    EnsureNotNull(this).count = value | 0;
    return i;
  }
}

class Composition$Closure12_0 {
  constructor() {
    RegisterType(this, ["Composition/<>c__DisplayClass12_0", "System.Object"], Composition$Closure12_0.prototype, null);
  }
  n = 0;
  static $new() {
    const $o = new Composition$Closure12_0;
    $o.$ctor();
    return $o;
  }
  $ctor() { }
}

class Composition$FirstCompleted$State14 {
  constructor() {
    RegisterType(this, ["Composition/<FirstCompleted>d__14", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Composition$FirstCompleted$State14.prototype, Composition$FirstCompleted$State14.$copy);
  }
  $awaiter1 = null;
  $awaiter2 = null;
  $builder = null;
  $state = 0;
  n = 0;
  static $copy($source, $c) {
    $c ??= new Composition$FirstCompleted$State14;
    $c.$awaiter1 = $source.$awaiter1;
    $c.$awaiter2 = $source.$awaiter2;
    $c.$builder = $source.$builder;
    $c.$state = $source.$state;
    $c.n = $source.n;
    return $c;
  }
  MoveNext() {
    let result;
    let value2 = null;
    let result2;
    let result3;
    let total = this.$state;
    try {
      $join0: {
        if (total) {
          if ((total | 0) === 1) {
            break $join0;
          }
          const value = (this.n | 0) >= 0 ? TagTask(TaskFromResult(this.n), "System.Threading.Tasks.Task<System.Int32>") : TagTask(TaskFromException(CreateException(["System.InvalidOperationException", "System.SystemException", "System.Exception", "System.Object"], "Operation is not valid due to the current state of the object.", null, null)), "System.Threading.Tasks.Task<System.Int32>");
          const array = TagArray(CreateArray(null, 2, "System.Threading.Tasks.Task<System.Int32>", null), ["System.Collections.Generic.IReadOnlyList<System.Object>"]);
          SetArrayElement(array, 0, value, false);
          SetArrayElement(array, 1, TagTask(TaskFromResult(99), "System.Threading.Tasks.Task<System.Int32>"), false);
          result2 = GetAwaiter(TagTask(WhenAny(array), "System.Threading.Tasks.Task<System.Threading.Tasks.Task<System.Int32>>"));
          if (!IsAwaiterCompleted(result2)) {
            this.$state = 0;
            this.$awaiter1 = result2;
            AwaitAsync(CreateReference(() => this.$builder, $v => {
              this.$builder = $v;
            }), CreateReference(() => result2, $v => {
              result2 = $v;
            }), this, $sm => $sm.MoveNext());
            return;
          }
        } else {
          result2 = this.$awaiter1;
          this.$awaiter1 = null;
          const value4 = -1;
          total = value4;
          this.$state = value4 | 0;
        }
        value2 = TagTask(GetAwaiterResult(result2), "System.Threading.Tasks.Task<System.Int32>");
      }
      try {
        if ((total | 0) !== 1) {
          result3 = GetAwaiter(value2);
          if (!IsAwaiterCompleted(result3)) {
            this.$state = 1;
            this.$awaiter2 = result3;
            AwaitAsync(CreateReference(() => this.$builder, $v => {
              this.$builder = $v;
            }), CreateReference(() => result3, $v => {
              result3 = $v;
            }), this, $sm => $sm.MoveNext());
            return;
          }
        } else {
          result3 = this.$awaiter2;
          this.$awaiter2 = null;
          this.$state = -1 | 0;
        }
        result = GetAwaiterResult(result3);
      } catch ($caught) {
        if (IsInstance($caught, "System.InvalidOperationException") !== null) {
          result = -2;
        } else
          throw $caught;
      }
    } catch ($caught) {
      const value3 = $caught;
      this.$state = -2 | 0;
      SetAsyncException(this.$builder, value3);
      return;
    }
    this.$state = -2 | 0;
    SetAsyncResult(this.$builder, result);
  }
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
  }
  Get() {
    return "derived";
  }
  static $new() {
    const $o = new Derived;
    $o.$ctor();
    return $o;
  }
  $ctor() {
    Base.prototype.$ctor.call(this);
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
      __set_attempts(attempts + 1 | 0);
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
function __set_attempts($v) {
  attempts = $v | 0;
}

function Add(left, right) {
  return (left + right | 0) & 255;
}
export function Arithmetic(n) {
  n = n | 0;
  const value = n & 255;
  const value2 = Add(value, 1);
  try {
    return value2 + Math.imul(1000, CheckedAdd(value, 1)) | 0;
  } catch ($caught) {
    if (IsInstance($caught, "System.OverflowException") !== null) {
      return value2 - 1 | 0;
    } else
      throw $caught;
  }
}
export function ArrayAddress(x) {
  x = x | 0;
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
  n = n | 0;
  const value3 = Composition$Closure12_0.$new();
  value3.n = n | 0;
  const value = CreateDelegate({}, i => i + value3.n | 0, "", "System.Func<System.Int32, System.Int32>", 1, 1);
  const value2 = value(2);
  const n2 = value3.n;
  value3.n = n2 + 4 | 0;
  return Math.imul(100, value2) + value(-1) | 0;
}
function CheckedAdd(left, right) {
  return ConvertChecked(AddCheckedUInt32(left, right) >>> 0, 0, 255, false, false);
}
export function Dispatch(derived) {
  const value = (derived ? Derived.$new() : Base.$new()).Get();
  const array = TagArray(CreateArray(null, 1, "System.String", null), ["System.Collections.Generic.IReadOnlyList<System.Object>"]);
  SetArrayElement(array, 0, "item", false);
  const value3 = IsInstance(value, "System.String") !== null ? 1 : 0;
  const value2 = value3 + (IsInstance(array, "System.Collections.Generic.IReadOnlyList<System.Object>") === null ? 0 : 2) | 0;
  return value2 + (IsInstance(array, "System.Collections.Generic.IEnumerable<System.Int32>") === null ? 0 : 4) | 0;
}
export function FirstCompleted(n) {
  n = n | 0;
  let value = new Composition$FirstCompleted$State14;
  value.$builder = CreateAsyncBuilder();
  value.n = n | 0;
  value.$state = -1 | 0;
  StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
    value.$builder = $v;
  }), value, $sm => $sm.MoveNext());
  return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
}
export function Formatted(n) {
  n = n | 0;
  let value = Create(3, 2);
  AppendLiteral(CreateReference(() => value, $v => {
    value = $v;
  }), "|");
  AppendFormattedAligned(CreateReference(() => value, $v => {
    value = $v;
  }), Box("System.Int32", n, true), 5);
  AppendLiteral(CreateReference(() => value, $v => {
    value = $v;
  }), "|");
  AppendFormattedFormat(CreateReference(() => value, $v => {
    value = $v;
  }), Box("System.Double", n + 0.125, true), "F2");
  AppendLiteral(CreateReference(() => value, $v => {
    value = $v;
  }), "|");
  return ToStringAndClear(CreateReference(() => value, $v => {
    value = $v;
  }));
}
export function Initializer(read) {
  try {
    return read ? Failed.Value : attempts;
  } catch ($caught) {
    if (IsInstance($caught, "System.TypeInitializationException") !== null) {
      const value = $caught;
      const value2 = Math.imul(attempts, 10);
      return value2 + (IsInstance(GetInnerException(value), "System.InvalidOperationException") === null ? 3 : 2) | 0;
    } else
      throw $caught;
  }
}
export function OrderedFold(n) {
  n = n | 0;
  const value = Composition$Closure11_0.$new();
  value.count = 0;
  const array = TagArray(CreateArray(Int32Array, 6, "System.Int32", null), ["System.Collections.Generic.IEnumerable<System.Int32>"]);
  InitializeArray(array, "\u0000\u0002\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0003\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0001\u0000\u0000\u0000");
  array[1] = n;
  array[4] = n;
  const value3 = ThenBy(OrderBy(array, Composition$Lambdas.$callback11_0 ??= CreateDelegate(Composition$Lambdas.$singleton, ($t, ...$a) => Composition$Lambdas.prototype.$lambda$OrderedFold$11_0.call($t, ...$a), "[Example]Composition/<>c::<OrderedFold>b__11_0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1)), CreateDelegate(value, ($t, ...$a) => Composition$Closure11_0.prototype.$lambda$OrderedFold$1.call($t, ...$a), "[Example]Composition/<>c__DisplayClass11_0::<OrderedFold>b__1|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1));
  const value2 = 0;
  return Math.imul(Aggregate(value3, value2, Composition$Lambdas.$callback11_2 ??= CreateDelegate(Composition$Lambdas.$singleton, ($t, ...$a) => Composition$Lambdas.prototype.$lambda$OrderedFold$11_2.call($t, ...$a), "[Example]Composition/<>c::<OrderedFold>b__11_2|32/0/2/int32<int32,int32>|", "System.Func<System.Int32, System.Int32, System.Int32>", 3, 2)), 10) + value.count | 0;
}
function Replace(whole, field, x) {
  let pair = new Pair;
  pair.Left = x + 1 | 0;
  pair.Right = 4;
  const value2 = Clone(pair);
  whole.set(value2);
  const value = field.get();
  field.set(value + 3 | 0);
}
export function StoreAndReplace(x) {
  x = x | 0;
  let pair3 = new Pair;
  pair3.Left = x | 0;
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
  return ((Math.imul(pair2.Left, 1000) + Math.imul(pair2.Right, 100) | 0) + Math.imul(pair.Left, 10) | 0) + pair.Right | 0;
}
