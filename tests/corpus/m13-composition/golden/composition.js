import { AppendFormattedAligned, AppendFormattedFormat, AppendLiteral, Create, ToStringAndClear } from "./clr/DefaultInterpolatedStringHandlerModule.js";
import { _4782117440ef72b9, _9a7c46b53a340073, _e34658edc6032aec } from "./clr/DictionaryT2Module.js";
import { Aggregate, OrderBy, ThenBy } from "./clr/EnumerableModule.js";
import { AddCheckedUInt32, AwaitAsync, Clone, ConvertChecked, CreateArray, CreateAsyncBuilder, CreateDelegate, CreateException, CreateObject, CreateReference, EnsureNotNull, EqualityComparerDefault, EqualityComparerEquals, GetArrayElementReference, GetAsyncTask, GetAwaiter, GetAwaiterResult, GetInnerException, InitializeArray, IsAwaiterCompleted, IsInstance, SetArrayElement, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, TaskFromException, TaskFromResult, WhenAny } from "./runtime.mjs";

class $Example_Composition$Lambdas {
  $type = "Composition/<>c";
  $types = ["Composition/<>c", "System.Object"];
  static $s_$callback11_0 = null;
  static $s_$callback11_2 = null;
  static $s_$singleton = null;
  static {
    (() => {
      $Example_Composition$Lambdas.$s_$singleton = $Example_Composition$Lambdas.$new__();
    })();
  }
  static $new__() {
    const $o = new $Example_Composition$Lambdas;
    $o.$ctor__();
    return $o;
  }
  $ctor__() { }
  $lambda$OrderedFold$11_0__int32(i) {
    return i & 1;
  }
  $lambda$OrderedFold$11_2__int32_int32(a, b) {
    return Math.imul(a, 10) + b | 0;
  }
}

class $Example_Composition$Closure11_0 {
  $type = "Composition/<>c__DisplayClass11_0";
  $types = ["Composition/<>c__DisplayClass11_0", "System.Object"];
  count = 0;
  static $new__() {
    const $o = new $Example_Composition$Closure11_0;
    $o.$ctor__();
    return $o;
  }
  $ctor__() { }
  $lambda$OrderedFold$1__int32(i) {
    const value = EnsureNotNull(this).count + 1 | 0;
    EnsureNotNull(this).count = value | 0;
    return i;
  }
}

class $Example_Composition$Closure12_0 {
  $type = "Composition/<>c__DisplayClass12_0";
  $types = ["Composition/<>c__DisplayClass12_0", "System.Object"];
  n = 0;
  static $new__() {
    const $o = new $Example_Composition$Closure12_0;
    $o.$ctor__();
    return $o;
  }
  $ctor__() { }
}

class $Example_Composition$FirstCompleted$State14 {
  $type = "Composition/<FirstCompleted>d__14";
  $types = ["Composition/<FirstCompleted>d__14", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"];
  $awaiter1 = null;
  $awaiter2 = null;
  $builder = null;
  $state = 0;
  n = 0;
  $clone() {
    const $c = new $Example_Composition$FirstCompleted$State14;
    $c.$awaiter1 = this.$awaiter1;
    $c.$awaiter2 = this.$awaiter2;
    $c.$builder = this.$builder;
    $c.$state = this.$state;
    $c.n = this.n;
    return $c;
  }
  MoveNext__() {
    let result = 0;
    let value2 = null;
    let result2 = null;
    let result3 = null;
    let total = this.$state;
    try {
      $join0: {
        if (total) {
          if ((total | 0) === 1) {
            break $join0;
          }
          const value = (this.n | 0) >= 0 ? TagTask(TaskFromResult(this.n), "System.Threading.Tasks.Task<int32>") : TagTask(TaskFromException(CreateException(["System.InvalidOperationException", "System.SystemException", "System.Exception", "System.Object"], "Operation is not valid due to the current state of the object.", null, null)), "System.Threading.Tasks.Task<int32>");
          const array = CreateArray(null, 2, "System.Threading.Tasks.Task<int32>", null);
          SetArrayElement(array, 0, value, false);
          SetArrayElement(array, 1, TagTask(TaskFromResult(99), "System.Threading.Tasks.Task<int32>"), false);
          result2 = GetAwaiter(TagTask(WhenAny(array), "System.Threading.Tasks.Task<System.Threading.Tasks.Task<int32>>"));
          if (!IsAwaiterCompleted(CreateReference(() => result2, $v => {
            result2 = $v;
          }))) {
            this.$state = 0;
            this.$awaiter1 = result2;
            AwaitAsync(($r => CreateReference(() => $r.$builder, $v => {
              $r.$builder = $v;
            }))(this), CreateReference(() => result2, $v => {
              result2 = $v;
            }), this, $sm => $sm.MoveNext__());
            return;
          }
        } else {
          result2 = this.$awaiter1;
          ($r => CreateReference(() => $r.$awaiter1, $v => {
            $r.$awaiter1 = $v;
          }))(this).set(null);
          const value4 = -1;
          total = value4;
          this.$state = value4 | 0;
        }
        value2 = TagTask(GetAwaiterResult(CreateReference(() => result2, $v => {
          result2 = $v;
        })), "System.Threading.Tasks.Task<int32>");
      }
      try {
        if ((total | 0) !== 1) {
          result3 = GetAwaiter(value2);
          if (!IsAwaiterCompleted(CreateReference(() => result3, $v => {
            result3 = $v;
          }))) {
            this.$state = 1;
            this.$awaiter2 = result3;
            AwaitAsync(($r => CreateReference(() => $r.$builder, $v => {
              $r.$builder = $v;
            }))(this), CreateReference(() => result3, $v => {
              result3 = $v;
            }), this, $sm => $sm.MoveNext__());
            return;
          }
        } else {
          result3 = this.$awaiter2;
          ($r => CreateReference(() => $r.$awaiter2, $v => {
            $r.$awaiter2 = $v;
          }))(this).set(null);
          this.$state = -1 | 0;
        }
        result = GetAwaiterResult(CreateReference(() => result3, $v => {
          result3 = $v;
        }));
      } catch ($caught) {
        if (IsInstance($caught, "System.InvalidOperationException") !== null) {
          result = -2;
        } else
          throw $caught;
      }
    } catch ($caught) {
      if (IsInstance($caught, "System.Exception") !== null) {
        const value3 = $caught;
        this.$state = -2 | 0;
        SetAsyncException(($r => CreateReference(() => $r.$builder, $v => {
          $r.$builder = $v;
        }))(this), value3);
        return;
      } else
        throw $caught;
    }
    this.$state = -2 | 0;
    SetAsyncResult(($r => CreateReference(() => $r.$builder, $v => {
      $r.$builder = $v;
    }))(this), result);
  }
}

class $Example_Composition_2FBase {
  $type = "Composition/Base";
  $types = ["Composition/Base", "System.Object"];
  Get__() {
    return CreateObject();
  }
  static $new__() {
    const $o = new $Example_Composition_2FBase;
    $o.$ctor__();
    return $o;
  }
  $ctor__() { }
}

class $Example_Composition_2FDerived extends $Example_Composition_2FBase {
  $type = "Composition/Derived";
  $types = ["Composition/Derived", "Composition/Base", "System.Object"];
  Get__() {
    return "derived";
  }
  static $new__() {
    const $o = new $Example_Composition_2FDerived;
    $o.$ctor__();
    return $o;
  }
  $ctor__() {
    $Example_Composition_2FBase.prototype.$ctor__.call(this);
  }
}

class $Example_Composition_2FFailed {
  $type = "Composition/Failed";
  $types = ["Composition/Failed", "System.Object"];
  static $storage$s_Value = 0;
  static get $s_Value() {
    $Example_Composition_2FFailed.$ensureInitialized();
    return $Example_Composition_2FFailed.$storage$s_Value;
  }
  static set $s_Value($value) {
    $Example_Composition_2FFailed.$ensureInitialized();
    $Example_Composition_2FFailed.$storage$s_Value = $value;
  }
  static $initStarted = false;
  static $initError = null;
  static $ensureInitialized() {
    if ($Example_Composition_2FFailed.$initError !== null) {
      throw $Example_Composition_2FFailed.$initError;
    }
    if ($Example_Composition_2FFailed.$initStarted) {
      return;
    }
    $Example_Composition_2FFailed.$initStarted = true;
    try {
      __set_attempts(attempts + 1 | 0);
      $Example_Composition_2FFailed.$s_Value = 5;
      throw CreateException(["System.InvalidOperationException", "System.SystemException", "System.Exception", "System.Object"], "Operation is not valid due to the current state of the object.", null, null);
    } catch ($initCause) {
      $Example_Composition_2FFailed.$initError = CreateException(["System.TypeInitializationException", "System.SystemException", "System.Exception", "System.Object"], "The type initializer for 'Composition+Failed' threw an exception.", $initCause, null);
      throw $Example_Composition_2FFailed.$initError;
    }
  }
}

class $Example_Composition_2FKey {
  $type = "Composition/Key";
  $types = ["Composition/Key", "System.IEquatable<Composition/Key>", "System.ValueType", "System.Object"];
  $backing$A = 0;
  $backing$B = 0;
  $clone() {
    const $c = new $Example_Composition_2FKey;
    $c.$backing$A = this.$backing$A;
    $c.$backing$B = this.$backing$B;
    return $c;
  }
  static $new__int32_int32(A, B) {
    const $o = new $Example_Composition_2FKey;
    $o.$ctor__int32_int32(A, B);
    return $o;
  }
  $ctor__int32_int32(A, B) {
    this.$backing$A = A | 0;
    this.$backing$B = B | 0;
  }
  Equals__Composition_2FKey(other) {
    return EqualityComparerEquals(EqualityComparerDefault("System.Int32"), this.$backing$A, other.$backing$A, "System.Int32") ? EqualityComparerEquals(EqualityComparerDefault("System.Int32"), this.$backing$B, other.$backing$B, "System.Int32") : 0;
  }
  $equals($a0) {
    return this.Equals__Composition_2FKey($a0);
  }
}

class $Example_Composition_2FPair {
  $type = "Composition/Pair";
  $types = ["Composition/Pair", "System.ValueType", "System.Object"];
  Left = 0;
  Right = 0;
  $clone() {
    const $c = new $Example_Composition_2FPair;
    $c.Left = this.Left;
    $c.Right = this.Right;
    return $c;
  }
}

let attempts = 0;
function __set_attempts($v) {
  attempts = $v | 0;
}

function Add__G_uint8(left, right) {
  return (left + right | 0) & 255;
}
export function Arithmetic(n) {
  n = n | 0;
  const value = n & 255;
  const value2 = Add__G_uint8(value, 1);
  try {
    return value2 + Math.imul(1000, CheckedAdd__G_uint8(value, 1)) | 0;
  } catch ($caught) {
    if (IsInstance($caught, "System.OverflowException") !== null) {
      return value2 - 1 | 0;
    } else
      throw $caught;
  }
}
export function ArrayAddress(x) {
  x = x | 0;
  const array = x ? CreateArray(null, 1, "System.String", null) : CreateArray(null, 1, "System.Object", null);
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
  const value3 = $Example_Composition$Closure12_0.$new__();
  value3.n = n | 0;
  const value = EnsureNotNull(() => $parameter0 => $parameter0 + value3.n | 0)();
  const value2 = EnsureNotNull(value)(2);
  const n2 = value3.n;
  value3.n = n2 + 4 | 0;
  return Math.imul(100, value2) + EnsureNotNull(value)(-1) | 0;
}
function CheckedAdd__G_uint8(left, right) {
  return ConvertChecked(AddCheckedUInt32(left, right) >>> 0, 0, 255, false);
}
export function Dispatch(derived) {
  const value = (derived ? $Example_Composition_2FDerived.$new__() : $Example_Composition_2FBase.$new__()).Get__();
  const array = CreateArray(null, 1, "System.String", null);
  SetArrayElement(array, 0, "item", false);
  const value3 = IsInstance(value, "System.String") !== null ? 1 : 0;
  const value2 = value3 + (IsInstance(array, "System.Collections.Generic.IReadOnlyList<object>") === null ? 0 : 2) | 0;
  return value2 + (IsInstance(array, "System.Collections.Generic.IEnumerable<int32>") === null ? 0 : 4) | 0;
}
export function FirstCompleted(n) {
  n = n | 0;
  let value = new $Example_Composition$FirstCompleted$State14;
  const reference = CreateReference(() => value, $v => {
    value = Clone($v);
  });
  const value2 = CreateAsyncBuilder();
  reference.get().$builder = value2;
  value.n = n | 0;
  value.$state = -1 | 0;
  StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
    value.$builder = $v;
  }), CreateReference(() => value, $v => {
    value = Clone($v);
  }), $sm => $sm.MoveNext__());
  return TagTask(GetAsyncTask(CreateReference(() => value.$builder, $v => {
    value.$builder = $v;
  })), "System.Threading.Tasks.Task<int32>");
}
export function Formatted(n) {
  n = n | 0;
  let value = null;
  const reference = CreateReference(() => value, $v => {
    value = $v;
  });
  const value2 = Create(3, 2);
  reference.set(value2);
  AppendLiteral(CreateReference(() => value, $v => {
    value = $v;
  }), "|");
  AppendFormattedAligned(CreateReference(() => value, $v => {
    value = $v;
  }), n, 5);
  AppendLiteral(CreateReference(() => value, $v => {
    value = $v;
  }), "|");
  AppendFormattedFormat(CreateReference(() => value, $v => {
    value = $v;
  }), Number(n) + 0.125, "F2");
  AppendLiteral(CreateReference(() => value, $v => {
    value = $v;
  }), "|");
  return ToStringAndClear(CreateReference(() => value, $v => {
    value = $v;
  }));
}
export function Initializer(read) {
  try {
    return read ? $Example_Composition_2FFailed.$s_Value : attempts;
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
  const value = $Example_Composition$Closure11_0.$new__();
  value.count = 0;
  const array = CreateArray(Int32Array, 6, "System.Int32", null);
  InitializeArray(array, "\u0000\u0002\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0003\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0000\u0001\u0000\u0000\u0000");
  SetArrayElement(array, 1, n | 0, false);
  SetArrayElement(array, 4, n | 0, false);
  const value3 = ThenBy(OrderBy(array, $Example_Composition$Lambdas.$s_$callback11_0 ??= CreateDelegate($Example_Composition$Lambdas.$s_$singleton, ($t, ...$a) => $Example_Composition$Lambdas.prototype.$lambda$OrderedFold$11_0__int32.call($t, ...$a), "0:100663329:", "System.Func<int32, int32>", 2, 1)), CreateDelegate(value, ($t, ...$a) => $Example_Composition$Closure11_0.prototype.$lambda$OrderedFold$1__int32.call($t, ...$a), "0:100663332:", "System.Func<int32, int32>", 2, 1));
  const value2 = 0;
  return Math.imul(Aggregate(value3, value2, $Example_Composition$Lambdas.$s_$callback11_2 ??= CreateDelegate($Example_Composition$Lambdas.$s_$singleton, ($t, ...$a) => $Example_Composition$Lambdas.prototype.$lambda$OrderedFold$11_2__int32_int32.call($t, ...$a), "0:100663330:", "System.Func<int32, int32, int32>", 3, 2)), 10) + value.count | 0;
}
function Replace(whole, field, x) {
  let pair = new $Example_Composition_2FPair;
  const reference = CreateReference(() => pair, $v => {
    pair = Clone($v);
  });
  const value3 = x + 1 | 0;
  reference.get().Left = value3 | 0;
  pair.Right = 4;
  const value2 = Clone(pair);
  whole.set(Clone(value2));
  const value = field.get();
  field.set(value + 3 | 0);
}
export function StoreAndReplace(x) {
  x = x | 0;
  let pair3 = new $Example_Composition_2FPair;
  pair3.Left = x | 0;
  pair3.Right = 3;
  let pair = Clone(pair3);
  const value3 = _9a7c46b53a340073();
  const value2 = $Example_Composition_2FKey.$new__int32_int32(x, 1);
  const value = Clone(pair);
  _4782117440ef72b9(value3, Clone(value2), Clone(value));
  Replace(CreateReference(() => pair, $v => {
    pair = Clone($v);
  }), CreateReference(() => pair.Right, $v => {
    pair.Right = $v | 0;
  }), x);
  const pair2 = Clone(_e34658edc6032aec(value3, Clone($Example_Composition_2FKey.$new__int32_int32(x, 1))));
  return ((Math.imul(Clone(pair2).Left, 1000) + Math.imul(Clone(pair2).Right, 100) | 0) + Math.imul(Clone(pair).Left, 10) | 0) + Clone(pair).Right | 0;
}
