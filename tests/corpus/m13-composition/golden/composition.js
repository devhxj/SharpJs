import { $Example_Composition$Closure11_0, $Example_Composition$Closure12_0, $Example_Composition$FirstCompleted$State14, $Example_Composition$Lambdas, $Example_Composition_2FBase, $Example_Composition_2FDerived, $Example_Composition_2FFailed, $Example_Composition_2FKey, $Example_Composition_2FPair } from "./types.mjs";
import { _4782117440ef72b9, _9a7c46b53a340073, _e34658edc6032aec } from "./bindings.mjs";
import { AddCheckedUInt32, AggregateSequence, AppendAligned, AppendInterpolatedFormatted, AppendInterpolatedLiteral, Clone, ConvertChecked, CreateArray, CreateAsyncBuilder, CreateDelegate, CreateInterpolatedStringHandler, CreateOrderByQuery, CreateReference, EnsureNotNull, GetArrayElementReference, GetAsyncTask, GetInnerException, InitializeArray, IsInstance, SetArrayElement, StartAsyncBuilder, TagTask, ThenBy, ToStringAndClearInterpolated } from "./runtime.mjs";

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
  }));
  return TagTask(GetAsyncTask(CreateReference(() => value.$builder, $v => {
    value.$builder = $v;
  })), "System.Threading.Tasks.Task<int32>");
}
export function Formatted(n) {
  n = n | 0;
  let value = null;
  const reference = CreateReference(() => value, $v => {
    value = Clone($v);
  });
  const value2 = CreateInterpolatedStringHandler(3, 2);
  reference.set(value2);
  AppendInterpolatedLiteral(CreateReference(() => value, $v => {
    value = Clone($v);
  }), "|");
  AppendAligned(CreateReference(() => value, $v => {
    value = Clone($v);
  }), n, 5, null);
  AppendInterpolatedLiteral(CreateReference(() => value, $v => {
    value = Clone($v);
  }), "|");
  AppendInterpolatedFormatted(CreateReference(() => value, $v => {
    value = Clone($v);
  }), Number(n) + 0.125, "F2");
  AppendInterpolatedLiteral(CreateReference(() => value, $v => {
    value = Clone($v);
  }), "|");
  return ToStringAndClearInterpolated(CreateReference(() => value, $v => {
    value = Clone($v);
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
  const value3 = ThenBy(CreateOrderByQuery(array, $Example_Composition$Lambdas.$s_$callback11_0 ??= CreateDelegate($Example_Composition$Lambdas.$s_$singleton, ($t, ...$a) => $Example_Composition$Lambdas.prototype.$lambda$OrderedFold$11_0__int32.call($t, ...$a), "0:100663329:", "System.Func<int32, int32>"), null, false), CreateDelegate(value, ($t, ...$a) => $Example_Composition$Closure11_0.prototype.$lambda$OrderedFold$1__int32.call($t, ...$a), "0:100663332:", "System.Func<int32, int32>"), null, false);
  const value2 = 0;
  return Math.imul(AggregateSequence(value3, value2, $Example_Composition$Lambdas.$s_$callback11_2 ??= CreateDelegate($Example_Composition$Lambdas.$s_$singleton, ($t, ...$a) => $Example_Composition$Lambdas.prototype.$lambda$OrderedFold$11_2__int32_int32.call($t, ...$a), "0:100663330:", "System.Func<int32, int32, int32>")), 10) + value.count | 0;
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

export { __set_attempts, attempts };
