import { _108a0cebdc4430d6, _ed4005d0c4e10889 } from "./clr/StringModule.js";
import { CastClass, Clone, CombineDelegates, CreateArray, CreateDelegate, CreateReference, DivideInt32, EnsureNotNull, GetArrayElement, GetArrayLength, IsInstance, SetArrayElement, SubtractCheckedInt32 } from "./runtime.mjs";

class $Example_Accumulator {
  $type = "Accumulator";
  $types = ["Accumulator", "System.Object"];
  Initial = 0;
  Label = null;
  value = 0;
  static $new__int32(initial) {
    const $o = new $Example_Accumulator;
    $o.$ctor__int32(initial);
    return $o;
  }
  $ctor__int32(initial) {
    EnsureNotNull(this).value = initial | 0;
    EnsureNotNull(this).Initial = initial | 0;
  }
  Add__int32(amount) {
    const value2 = EnsureNotNull(this).value;
    EnsureNotNull(this).value = value2 + amount | 0;
    return EnsureNotNull(this).value;
  }
  Adjust__int32(amount) {
    return $Example_Accumulator.prototype.Add__int32.call(this, amount);
  }
}

class $Example_Counter {
  $type = "Counter";
  $types = ["Counter", "System.ValueType", "System.Object"];
  Value = 0;
  $clone() {
    const $c = new $Example_Counter;
    $c.Value = this.Value;
    return $c;
  }
  Increase__int32(amount) {
    this.Value = this.Value + amount | 0;
  }
}

class $Example_CounterPair {
  $type = "CounterPair";
  $types = ["CounterPair", "System.ValueType", "System.Object"];
  First = new $Example_Counter;
  $clone() {
    const $c = new $Example_CounterPair;
    $c.First = this.First.$clone();
    return $c;
  }
}

class $Example_DoubleAccumulator extends $Example_Accumulator {
  $type = "DoubleAccumulator";
  $types = ["DoubleAccumulator", "Accumulator", "System.Object"];
  static $new__int32(initial) {
    const $o = new $Example_DoubleAccumulator;
    $o.$ctor__int32(initial);
    return $o;
  }
  $ctor__int32(initial) {
    $Example_Accumulator.prototype.$ctor__int32.call(this, initial);
  }
  Adjust__int32(amount) {
    return $Example_Accumulator.prototype.Add__int32.call(this, Math.imul(amount, 2));
  }
}

class $Example_ReadableStructures$Delegates {
  $type = "ReadableStructures/<>O";
  $types = ["ReadableStructures/<>O", "System.Object"];
  static $s_$cached$BoundRelay$3 = null;
  static $s_$cached$Observe$1 = null;
  static $s_$cached$Record$0 = null;
  static $s_$cached$Replace$2 = null;
}

class $Example_ReadableStructures$Closure72_0 {
  $type = "ReadableStructures/<>c__DisplayClass72_0";
  $types = ["ReadableStructures/<>c__DisplayClass72_0", "System.ValueType", "System.Object"];
  value = 0;
  $clone() {
    const $c = new $Example_ReadableStructures$Closure72_0;
    $c.value = this.value;
    return $c;
  }
}

class $Example_ReadableStructures$Closure76_0 {
  $type = "ReadableStructures/<>c__DisplayClass76_0";
  $types = ["ReadableStructures/<>c__DisplayClass76_0", "System.Object"];
  item = 0;
  static $new__() {
    const $o = new $Example_ReadableStructures$Closure76_0;
    $o.$ctor__();
    return $o;
  }
  $ctor__() { }
  $lambda$IterationCaptures$0__() {
    Record(EnsureNotNull(this).item);
  }
}

class $Example_ReadableStructures$Closure77_0 {
  $type = "ReadableStructures/<>c__DisplayClass77_0";
  $types = ["ReadableStructures/<>c__DisplayClass77_0", "System.Object"];
  value = 0;
  static $new__() {
    const $o = new $Example_ReadableStructures$Closure77_0;
    $o.$ctor__();
    return $o;
  }
  $ctor__() { }
  $lambda$SharedCapture$0__() {
    const value2 = EnsureNotNull(this).value + 1 | 0;
    EnsureNotNull(this).value = value2 | 0;
    return value2;
  }
  $lambda$SharedCapture$1__() {
    return EnsureNotNull(this).value;
  }
}

class $Example_ReadableStructures$Closure87_0 {
  $type = "ReadableStructures/<>c__DisplayClass87_0";
  $types = ["ReadableStructures/<>c__DisplayClass87_0", "System.ValueType", "System.Object"];
  value = 0;
  $clone() {
    const $c = new $Example_ReadableStructures$Closure87_0;
    $c.value = this.value;
    return $c;
  }
}

class $Example_ReadableStructures_2FAssignments {
  $type = "ReadableStructures/Assignments";
  $types = ["ReadableStructures/Assignments", "System.Object"];
  result = 0;
  set_First__int32(value) {
    Record(2);
    this.result = value | 0;
  }
  set_Second__int32(value) {
    Record(3);
    const value2 = Math.imul(this.result, 10) + value | 0;
    this.result = value2 | 0;
  }
  Read__() {
    return this.result;
  }
  static $new__() {
    const $o = new $Example_ReadableStructures_2FAssignments;
    $o.$ctor__();
    return $o;
  }
  $ctor__() { }
}

let calls = 0;
let current = null;
let savedText = null;

function AddOrDefault(receiver) {
  return receiver?.Add__int32(5) ?? -1;
}
function AdjustOrDefault(receiver) {
  return receiver?.Adjust__int32(5) ?? -1;
}
export function Alias(value) {
  value = value | 0;
  return Math.imul(value, 10) + Change(CreateReference(() => value, $v => {
    value = $v | 0;
  })) | 0;
}
export function Bits(value, count) {
  value = value | 0;
  count = count | 0;
  value ^= 5;
  value <<= count;
  value >>= count & 7;
  return value & 255;
}
function BoundRelay(value) {
  return Increment(value);
}
export function CacheText(text, clear) {
  calls = 0;
  if (clear) {
    savedText = null;
  }
  return savedText ??= ReadText(text, 1);
}
export function CachedMethod(value) {
  value = value | 0;
  calls = 0;
  const callback2 = $Example_ReadableStructures$Delegates.$s_$cached$Record$0 ??= CreateDelegate(null, Record, "0:100663325:", "System.Func<int32, int32>", 1, 1);
  callback2(value);
  const value2 = value + 1 | 0;
  callback2(value2);
  return calls;
}
export function CachedSnapshot(value) {
  value = value | 0;
  calls = 0;
  current = null;
  let merged = current;
  if (merged === null || merged === undefined) {
    merged = $Example_ReadableStructures$Delegates.$s_$cached$Replace$2;
    if (merged === null || merged === undefined) {
      merged = CreateDelegate(null, Replace, "0:100663374:", "System.Action<int32>", 1, 1);
      $Example_ReadableStructures$Delegates.$s_$cached$Replace$2 = merged;
    }
    current = merged;
  }
  EnsureNotNull(merged)(value);
  const value3 = value + 1 | 0;
  EnsureNotNull(merged)(value3);
  const current2 = current;
  const value2 = value + 2 | 0;
  EnsureNotNull(current2)(value2);
  return calls;
}
export function CapturedOffset(value) {
  value = value | 0;
  function AddOffset(n) {
    return n + value | 0;
  }
  return AddOffset(3) + AddOffset(4) | 0;
}
export function Chain(left, right) {
  left = left | 0;
  right = right | 0;
  calls = 0;
  left = right = Record(left + right | 0);
  return (left + right | 0) + calls | 0;
}
function Change(value) {
  const value2 = value.get() + 1 | 0;
  value.set(value2 | 0);
  return value2;
}
export function CheckType(kind) {
  kind = kind | 0;
  let merged;
  switch (kind) {
    case 1:
      merged = $Example_Accumulator.$new__int32(2);
      break;
    case 0:
      merged = null;
      break;
    default:
      merged = $Example_DoubleAccumulator.$new__int32(3);
      break;
  }
  return MatchType(merged);
}
export function CheckedSelector(value) {
  value = value | 0;
  switch (SubtractCheckedInt32(value, 1) | 0) {
    case 0:
      return 101;
    case 1:
      return 102;
    case 2:
      return 103;
    case 3:
      return 104;
    default:
      return 105;
  }
}
export function ChooseText(text) {
  calls = 0;
  return ReadText(text, 1) ?? ReadText("fallback", 2);
}
export function CleanupCount() {
  return calls;
}
export function CompetingFailure(present, divisor) {
  divisor = divisor | 0;
  calls = 0;
  const result = present ? $Example_Accumulator.$new__int32(1) : null;
  const value2 = DivideInt32(Record(2), divisor);
  return EnsureNotNull(result).Add__int32(value2);
}
export function Conditional(value) {
  value = value | 0;
  return value < 0 ? -value | 0 : Math.imul(value, 2);
}
export function ConditionalProbe(first, value) {
  value = value | 0;
  calls = 0;
  return !first ? Boolean(Probe(-value | 0) && Probe(value + 5 | 0)) : Boolean(Probe(value));
}
export function ConstructAndCall(initial, amount) {
  initial = initial | 0;
  amount = amount | 0;
  return $Example_Accumulator.$new__int32(initial).Add__int32(amount);
}
export function CopyAndMutate(initial, amount) {
  initial = initial | 0;
  amount = amount | 0;
  let counter = new $Example_Counter;
  counter.Value = initial | 0;
  const value2 = Clone(counter);
  let copy2 = Clone(value2);
  $Example_Counter.prototype.Increase__int32.call(copy2, amount);
  return Math.imul(value2.Value, 100) + Clone(copy2).Value | 0;
}
export function DefaultText(text) {
  return text ?? "default";
}
export function Direct(present) {
  return AddOrDefault(present ? $Example_DoubleAccumulator.$new__int32(3) : null);
}
export function Dispatch(derived) {
  return AdjustOrDefault(derived ? $Example_DoubleAccumulator.$new__int32(3) : $Example_Accumulator.$new__int32(3));
}
export function DoWhileLoop(value) {
  value = value | 0;
  let total = 0;
  do {
    value = value - 1 | 0;
    total = total + 1 | 0;
  } while (value > 0);
  return total;
}
export function DoWhileProbe(value) {
  value = value | 0;
  let value2 = 0;
  calls = 0;
  do {
    const value3 = value;
    value = value3 - 1 | 0;
    value2 = Record(value3);
    Record(7);
  } while ((value2 | 0) > 1);
  return calls;
}
export function Either(value) {
  value = value | 0;
  calls = 0;
  return Boolean(Probe(value) || Probe(-value | 0));
}
export function EscapingCounter(limit) {
  limit = limit | 0;
  let i = 0;
  for (; i < limit; i++) {
    Record(i);
  }
  return i;
}
export function ForLoop(limit) {
  limit = limit | 0;
  let total = 0;
  for (let i = 0; i < limit; i++) {
    total = total + i | 0;
  }
  return total;
}
export function ForwardIdentity(value) {
  value = value | 0;
  return ($Example_ReadableStructures$Delegates.$s_$cached$BoundRelay$3 ??= CreateDelegate(null, BoundRelay, "0:100663390:", "System.Func<int32, int32>", 1, 1))(value) + BoundRelay(value) | 0;
}
export function ForwardValue(value) {
  value = value | 0;
  calls = 0;
  return Math.imul(Increment(Record(value)), 10) + calls | 0;
}
function GetScore(input) {
  return Record(input + 1 | 0);
}
export function Guard(value) {
  value = value | 0;
  calls = 0;
  if (value && Probe(DivideInt32(12, value))) {
    calls = calls + 10 | 0;
  }
  return calls;
}
export function GuardedVoid(value) {
  value = value | 0;
  calls = 0;
  if (value) {
    Record(1);
    if (value >= 0) {
      Record(2);
    }
  }
}
export function HashBucket(value) {
  calls = 0;
  if (value === null || value === undefined || (Record(_108a0cebdc4430d6(value) & 3) | 0) !== 3) {
    return -1;
  }
  switch (value) {
    case "one":
      return 1;
    case "two":
      return 2;
    case "six":
      return 6;
    default:
      return -2;
  }
}
function Increment(value) {
  return value + 1 | 0;
}
export function IndexedArray(first, second) {
  first = first | 0;
  second = second | 0;
  let total = 0;
  const array = CreateArray(Int32Array, 2, "System.Int32", null);
  SetArrayElement(array, 0, first | 0, false);
  SetArrayElement(array, 1, second | 0, false);
  for (let i = 0; i < (Number(BigInt.asIntN(32, GetArrayLength(array))) | 0); i++) {
    total = total + Math.imul(GetArrayElement(array, i, false) | 0, i) | 0;
  }
  return total;
}
function InitialOrDefault(receiver) {
  return receiver?.Initial ?? Record(2);
}
export function InitializeObject(value) {
  value = value | 0;
  calls = 0;
  const accumulator = $Example_Accumulator.$new__int32(Record(1));
  accumulator.Initial = value | 0;
  accumulator.Label = "abc";
  const initial2 = accumulator.Initial;
  const value2 = Record(2);
  return initial2 + accumulator.Add__int32(value2) | 0;
}
export function IterationCaptures(count) {
  count = count | 0;
  calls = 0;
  let total = null;
  for (let i = 0; i < count; i++) {
    const value2 = $Example_ReadableStructures$Closure76_0.$new__();
    const value3 = i + 1 | 0;
    value2.item = value3 | 0;
    total = CastClass(CombineDelegates(total, CreateDelegate(value2, ($t, ...$a) => $Example_ReadableStructures$Closure76_0.prototype.$lambda$IterationCaptures$0__.call($t, ...$a), "0:100663418:", "System.Action", 1, 0)), "System.Action");
  }
  total?.();
  return calls;
}
export function Joined(value) {
  return _ed4005d0c4e10889("ab", value);
}
export function LocalScale(value) {
  value = value | 0;
  function Scale(n) {
    return Math.imul(n, 3);
  }
  return Scale(value) + Scale(value + 1 | 0) | 0;
}
export function LoopExits(count) {
  count = count | 0;
  calls = 0;
  while (count > 0) {
    count = count - 1 | 0;
    if (count !== 3) {
      Record(count);
      if (count === 1) {
        break;
      }
      Record(9);
    }
  }
  return calls;
}
export function MappedFailure(divisor) {
  divisor = divisor | 0;
  return DivideInt32(120, divisor) + 1 | 0;
}
function MatchType(item) {
  return IsInstance(item, "DoubleAccumulator") === null ? -1 : item.Initial;
}
export function MutableOffset(value) {
  value = value | 0;
  function Increase(amount, arg1) {
    const value3 = arg1.get().value + amount | 0;
    const value2 = value3;
    arg1.get().value = value3 | 0;
    return value2;
  }
  let value2 = new $Example_ReadableStructures$Closure87_0;
  value2.value = value | 0;
  return Math.imul(Increase(1, CreateReference(() => value2, $v => {
    value2 = Clone($v);
  })), 10) + Increase(2, CreateReference(() => value2, $v => {
    value2 = Clone($v);
  })) | 0;
}
function MutateSharedCounter(first, second, left, right) {
  $Example_Counter.prototype.Increase__int32.call(first.get(), left);
  const value2 = first.get().Value;
  $Example_Counter.prototype.Increase__int32.call(second.get(), right);
  return Math.imul(value2, 100) + first.get().Value | 0;
}
export function NegatedComparison(dividend, divisor) {
  dividend = dividend | 0;
  divisor = divisor | 0;
  return !(Number(dividend) / Number(divisor) > 0);
}
export function NestedCopy(value) {
  value = value | 0;
  let counterPair = new $Example_CounterPair;
  const reference = CreateReference(() => counterPair, $v => {
    counterPair = Clone($v);
  });
  let counter = new $Example_Counter;
  counter.Value = value | 0;
  const value3 = Clone(counter);
  reference.get().First = Clone(value3);
  const value2 = Clone(counterPair);
  let copy2 = Clone(value2);
  Change(($r => CreateReference(() => $r.get().Value, $v => {
    $r.get().Value = $v | 0;
  }))(CreateReference(() => copy2.First, $v => {
    copy2.First = Clone($v);
  })));
  return Math.imul(Clone(value2.First).Value, 10) + Clone(Clone(copy2).First).Value | 0;
}
export function NestedReturn(value) {
  value = value | 0;
  calls = 0;
  if (value < 0) {
    return Record(1);
  }
  return value ? Record(3) : Record(2);
}
export function NestedScope(limit) {
  limit = limit | 0;
  calls = 0;
  let total = 0;
  for (let i = 3; i > limit; i--) {
    if (i !== 2) {
      const value2 = Record(i);
      Record(4);
      total = total + (value2 + value2 | 0) | 0;
    }
  }
  return total;
}
function Notify(callback, divisor) {
  callback?.(Record(DivideInt32(12, divisor)));
}
export function NullReceiver() {
  calls = 0;
  const value2 = null;
  try {
    const value3 = Record(3);
    return EnsureNotNull(value2).Add__int32(value3);
  } catch ($caught) {
    if (IsInstance($caught, "System.NullReferenceException") !== null) {
      return calls;
    } else
      throw $caught;
  }
}
function Observe(value) {
  Record(value + 1 | 0);
}
export function OptionalCall(present, amount) {
  amount = amount | 0;
  calls = 0;
  const result = present ? $Example_Accumulator.$new__int32(4) : null;
  Pick(result)?.Adjust__int32(3);
  return result?.Adjust__int32(amount) ?? Record(2);
}
export function OptionalDelegate(present, divisor) {
  divisor = divisor | 0;
  calls = 0;
  Notify(present ? CreateDelegate(null, Observe, "0:100663341:", "System.Action<int32>", 1, 1) : null, divisor);
  return calls;
}
export function OptionalField(present, initial) {
  initial = initial | 0;
  calls = 0;
  return InitialOrDefault(Pick(present ? $Example_Accumulator.$new__int32(initial) : null));
}
export function OptionalLabel(present, text) {
  let accumulator;
  calls = 0;
  if (present) {
    const accumulator2 = $Example_Accumulator.$new__int32(0);
    accumulator2.Label = text;
    accumulator = accumulator2;
  } else {
    accumulator = null;
  }
  return ReadLabel(Pick(accumulator));
}
export function Order() {
  calls = 0;
  const value2 = $Example_Accumulator.$new__int32(Record(1)).Add__int32(Record(2));
  return Math.imul(calls, 10) + value2 | 0;
}
export function OrderedSetters(second) {
  second = second | 0;
  calls = 0;
  const value4 = $Example_ReadableStructures_2FAssignments.$new__();
  const value3 = Record(1);
  value4.set_First__int32(value3);
  const value2 = Record(DivideInt32(8, second));
  value4.set_Second__int32(value2);
  return Math.imul(value4.Read__(), 10000) + calls | 0;
}
export function ParameterCopy(value, amount) {
  value = value | 0;
  amount = amount | 0;
  let counter2 = new $Example_Counter;
  counter2.Value = value | 0;
  const counter = Clone(counter2);
  return Math.imul(UpdateParameter(Clone(counter), amount), 100) + Clone(counter).Value | 0;
}
function Pick(receiver) {
  Record(1);
  return receiver;
}
function Probe(value) {
  calls = calls + 1 | 0;
  return (value | 0) > 0 ? 1 : 0;
}
export function Protected(value) {
  value = value | 0;
  calls = 0;
  try {
    return DivideInt32(42, value);
  } catch ($caught) {
    if (IsInstance($caught, "System.DivideByZeroException") !== null) {
      return -1;
    } else
      throw $caught;
  } finally {
    calls = calls + 1 | 0;
  }
}
export function ProtectedLoops(count, divisor) {
  count = count | 0;
  divisor = divisor | 0;
  calls = 0;
  try {
    for (let i = 0; i < count; i++) {
      Record(1);
    }
    for (let j = count; j > 0; j--) {
      Record(DivideInt32(6, divisor));
    }
  } catch ($caught) {
    if (IsInstance($caught, "System.DivideByZeroException") !== null) {
      Record(8);
    } else
      throw $caught;
  } finally {
    Record(9);
  }
  return calls;
}
export function ProtectedSwitch(key) {
  key = key | 0;
  let result = 0;
  calls = 0;
  try {
    switch (key) {
      case -3:
        result = 1;
        break;
      case -2:
        result = 2;
        break;
      case -1:
        result = 3;
        break;
      case 0:
        result = 4;
        break;
      case 1:
        result = 5;
        break;
      default:
        result = 6;
        break;
    }
    Record(result);
  } finally {
    Record(7);
  }
  return calls;
}
export function RangeSelection(key) {
  key = key | 0;
  let result = 0;
  calls = 0;
  const value2 = Record(1);
  if (key >= 20) {
    result = key > 1000000 ? Record(5) : Record(4);
  } else if (key >= -1000000) {
    result = key > -20 ? Record(6) : Record(3);
  } else {
    result = Record(2);
  }
  return Math.imul(value2 + result | 0, 100) + calls | 0;
}
function ReadLabel(receiver) {
  return receiver === null || receiver === undefined ? ReadText("missing", 2) : receiver.Label;
}
function ReadText(text, mark) {
  Record(mark);
  return text;
}
export function Reassign(input) {
  input = input | 0;
  return input + 1 | 0;
}
function Record(value) {
  calls = Math.imul(calls, 10) + value | 0;
  return value;
}
function Replace(value) {
  Record(value);
  current = $Example_ReadableStructures$Delegates.$s_$cached$Observe$1 ??= CreateDelegate(null, Observe, "0:100663341:", "System.Action<int32>", 1, 1);
}
function ReplaceSharedAccumulator(first, second, added, replacement) {
  const value2 = EnsureNotNull(first.get()).Add__int32(added);
  const accumulator = $Example_Accumulator.$new__int32(replacement);
  second.set(accumulator);
  return (Math.imul(value2, 1000) + Math.imul(EnsureNotNull(first.get()).Initial, 100) | 0) + EnsureNotNull(second.get()).Initial | 0;
}
export function ResetAliased(amount) {
  amount = amount | 0;
  let counter2 = new $Example_Counter;
  counter2.Value = 17;
  let counter = Clone(counter2);
  const reference = CreateReference(() => counter, $v => {
    counter = Clone($v);
  });
  counter = new $Example_Counter;
  $Example_Counter.prototype.Increase__int32.call(reference.get(), amount);
  return Clone(counter).Value;
}
export function Select(value) {
  value = value | 0;
  switch (value) {
    case 0:
      return 13;
    case 1:
      return 17;
    case 2:
      return 19;
    case 3:
      return 29;
    default:
      return 23;
  }
}
export function SelectEffect(value) {
  value = value | 0;
  calls = 0;
  switch (value) {
    case 0:
    case 2: {
      const value2 = Record(1);
      Record(2);
      return value2 + calls | 0;
    }
    case 1:
      return Record(3);
    case 3:
      return Record(4);
    case 4:
      return Record(5);
    default:
      return Record(6);
  }
}
export function SeparateTests(value) {
  value = value | 0;
  calls = 0;
  if (value === -5) {
    return 1;
  }
  Record(7);
  if (!value) {
    return 2;
  }
  Record(8);
  return value === 20 ? 3 : 4;
}
export function SharedCapture(value) {
  value = value | 0;
  const value2 = $Example_ReadableStructures$Closure77_0.$new__();
  value2.value = value | 0;
  const callback2 = CreateDelegate(value2, ($t, ...$a) => $Example_ReadableStructures$Closure77_0.prototype.$lambda$SharedCapture$0__.call($t, ...$a), "0:100663420:", "System.Func<int32>", 1, 0);
  const callback3 = CreateDelegate(value2, ($t, ...$a) => $Example_ReadableStructures$Closure77_0.prototype.$lambda$SharedCapture$1__.call($t, ...$a), "0:100663421:", "System.Func<int32>", 1, 0);
  return (Math.imul(callback2(), 100) + Math.imul(callback3(), 10) | 0) + callback2() | 0;
}
export function SharedCounterAliases(initial, left, right) {
  initial = initial | 0;
  left = left | 0;
  right = right | 0;
  let counter2 = new $Example_Counter;
  counter2.Value = initial | 0;
  let counter = Clone(counter2);
  return Math.imul(MutateSharedCounter(CreateReference(() => counter, $v => {
    counter = Clone($v);
  }), CreateReference(() => counter, $v => {
    counter = Clone($v);
  }), left, right), 100) + Clone(counter).Value | 0;
}
export function SharedReferenceAliases(initial, added, replacement) {
  initial = initial | 0;
  added = added | 0;
  replacement = replacement | 0;
  let accumulator = $Example_Accumulator.$new__int32(initial);
  return Math.imul(ReplaceSharedAccumulator(CreateReference(() => accumulator, $v => {
    accumulator = $v;
  }), CreateReference(() => accumulator, $v => {
    accumulator = $v;
  }), added, replacement), 100) + EnsureNotNull(accumulator).Initial | 0;
}
export function ShiftWide(value, count) {
  value = BigInt.asIntN(64, value);
  count = count | 0;
  return BigInt.asIntN(64, value << (BigInt(count) & 63n));
}
export function Shifted(value) {
  value = value | 0;
  switch (value) {
    case -12:
      return 7;
    case -11:
      return 11;
    case -9:
      return 13;
    case -8:
      return 17;
    default:
      return 19;
  }
}
export function ShortCircuit(value) {
  value = value | 0;
  calls = 0;
  const result = (Probe(value) && Probe(value - 1 | 0)) | 0;
  return Math.imul(calls, 10) + (result !== 0 ? 1 : 0) | 0;
}
export function ShortCircuitReceiver(skip, present, divisor) {
  divisor = divisor | 0;
  let value3;
  calls = 0;
  const value2 = present ? $Example_Accumulator.$new__int32(1) : null;
  return skip || (value3 = DivideInt32(Record(2), divisor), (EnsureNotNull(value2).Add__int32(value3) | 0) > 0) ? Math.imul(calls, 10) + 1 | 0 : Math.imul(calls, 10);
}
export function SingleAdd(left, right) {
  left = Math.fround(left);
  right = Math.fround(right);
  return Math.fround(left + right);
}
export function Sparse(value) {
  value = value | 0;
  calls = 0;
  switch (Record(value) | 0) {
    case -2147483648:
      return Record(1);
    case -100:
      return Record(2);
    case 0:
      return Record(3);
    case 9:
    case 50000:
      return Record(4);
    case 2147483647:
      return Record(5);
    default:
      return Record(6);
  }
}
export function StepAndExit(limit, stop) {
  limit = limit | 0;
  stop = stop | 0;
  calls = 0;
  let total = 0;
  let total2 = 0;
  while (total2 < limit) {
    try {
      if (total2 === stop) {
        break;
      }
      if (total2) {
        total = total + total2 | 0;
      }
    } finally {
      Record(3);
    }
    const value2 = total2;
    total2 = value2 + (total2 & 1 ? Record(2) : Record(1)) | 0;
    continue;
  }
  return Math.imul(total, 100000) + calls | 0;
}
export function StopInsideLoop(value) {
  value = value | 0;
  calls = 0;
  for (let i = 0; i < value; i++) {
    if (i === 2) {
      return;
    }
    Record(i + 1 | 0);
  }
  Record(9);
}
export function StringKey(value) {
  switch (value) {
    case "cat":
      return 1;
    case "dog":
      return 2;
    case "\uD83D\uDE00":
      return 3;
    case "bat":
      return 1;
    default:
      return -1;
  }
}
export function StringPartition(value) {
  switch (value ?? null) {
    case null:
      return 10;
    case "":
      return 11;
    case "x":
      return 12;
    case "ab":
      return 13;
    case "cd":
      return 14;
    case "\uD83D\uDE00":
      return 15;
    case "case":
    case "test":
      return 16;
    case "testing":
      return 17;
    case "switch":
      return 18;
    case "partition":
      return 19;
    default:
      return 20;
  }
}
export function SumArray(first, second) {
  first = first | 0;
  second = second | 0;
  let total = 0;
  const array = CreateArray(Int32Array, 2, "System.Int32", null);
  SetArrayElement(array, 0, first | 0, false);
  SetArrayElement(array, 1, second | 0, false);
  for (const item2 of array) {
    total = total + item2 | 0;
  }
  return total;
}
export function SumEmpty() {
  let total = 0;
  const array = CreateArray(Int32Array, 0, "System.Int32", null);
  for (const item2 of array) {
    total = total + item2 | 0;
  }
  return total;
}
export function SumSingles(left, right) {
  left = Math.fround(left);
  right = Math.fround(right);
  let total = Math.fround(0);
  const array = CreateArray(Float32Array, 2, "System.Single", null);
  SetArrayElement(array, 0, Math.fround(left), false);
  SetArrayElement(array, 1, Math.fround(right), false);
  for (const item2 of array) {
    total = Math.fround(total + item2);
  }
  return Math.fround(total);
}
export function SumUnsigned(left, right) {
  left = left | 0;
  right = right | 0;
  let total = 0;
  const array = CreateArray(Uint32Array, 2, "System.UInt32", null);
  SetArrayElement(array, 0, left | 0, false);
  SetArrayElement(array, 1, right | 0, false);
  for (const item2 of array) {
    total = total + (item2 | 0) | 0;
  }
  return total;
}
export function SumWide(left, right) {
  left = BigInt.asIntN(64, left);
  right = BigInt.asIntN(64, right);
  let total = 0n;
  const array = CreateArray(BigUint64Array, 2, "System.UInt64", null);
  SetArrayElement(array, 0, BigInt.asIntN(64, left), false);
  SetArrayElement(array, 1, BigInt.asIntN(64, right), false);
  for (const item2 of array) {
    total = BigInt.asIntN(64, total + BigInt.asIntN(64, item2));
  }
  return total;
}
export function SwapValues(left, right) {
  left = left | 0;
  right = right | 0;
  calls = 0;
  const value2 = Record(right);
  right = Record(left);
  left = value2;
  return Math.imul(Math.imul(left, 10) + right | 0, 100) + calls | 0;
}
export function SwitchInLoop(count) {
  count = count | 0;
  let result = 0;
  let total = 0;
  while (count > 0) {
    count = count - 1 | 0;
    switch (count) {
      case 0:
        return total + 10 | 0;
      case 2:
        result = total + 2 | 0;
        break;
      case 4:
        total = total + 4 | 0;
        continue;
      case 1:
        continue;
      case 3:
        return total;
      default:
        result = total + 5 | 0;
        break;
    }
    total = result + 7 | 0;
  }
  return total;
}
export function SwitchWithStep(limit) {
  limit = limit | 0;
  calls = 0;
  let total = 0;
  for (let i = 0; i < limit; i++) {
    switch (i) {
      case 1:
        total = total + 3 | 0;
        break;
      case 2:
        total = total + 5 | 0;
        continue;
      case 4:
        return total;
      case 3:
        break;
      case 0:
        continue;
      default:
        total = total + 1 | 0;
        break;
    }
    total = total + Record(i) | 0;
  }
  return total;
}
export function TestAndStep(n) {
  n = n | 0;
  let total = 0;
  while (n > 0) {
    n = n - 1 | 0;
    if (n !== 4) {
      if (n !== 2) {
        total = total + n | 0;
      }
      total = total + 1 | 0;
    }
  }
  return total;
}
export function Twice(score) {
  score = score | 0;
  calls = 0;
  const score2 = GetScore(score);
  Record(2);
  return score2 + score2 | 0;
}
export function TwoRanges(limit) {
  limit = limit | 0;
  calls = 0;
  for (let i = 0; i < limit; i++) {
    Record(i);
  }
  for (let j = limit; j > 0; j--) {
    Record(j);
  }
  return calls;
}
function UpdateParameter(copy, amount) {
  Change(CreateReference(() => copy.Value, $v => {
    copy.Value = $v | 0;
  }));
  $Example_Counter.prototype.Increase__int32.call(copy, amount);
  return Clone(copy).Value;
}
export function UseText(text) {
  calls = 0;
  return ReadText(text ?? ReadText("fallback", 2), 3);
}
export function VirtualDelegate(present, amount) {
  amount = amount | 0;
  calls = 0;
  const callback2 = CreateDelegate(EnsureNotNull(present ? $Example_DoubleAccumulator.$new__int32(3) : null), ($t, ...$a) => EnsureNotNull($t).Adjust__int32(...$a), "0:100663299:", "System.Func<int32, int32>", 2, 1);
  const value2 = Record(amount);
  return callback2(value2);
}
export function WhileLoop(value) {
  value = value | 0;
  let total = 0;
  while (value > 0) {
    value = value - 1 | 0;
    total = total + 1 | 0;
  }
  return total;
}
export function WideSelection(key) {
  key = BigInt.asIntN(64, key);
  let result = 0;
  calls = 0;
  const value2 = Record(1);
  switch (BigInt.asIntN(64, key)) {
    case -9223372036854775808n:
      result = Record(2);
      break;
    case -9007199254740993n:
      result = Record(3);
      break;
    case 0n:
      result = Record(4);
      break;
    case 9007199254740993n:
      result = Record(5);
      break;
    case 9223372036854775807n:
      result = Record(6);
      break;
    default:
      result = Record(7);
      break;
  }
  return Math.imul(value2 + result | 0, 100) + calls | 0;
}
export function WrapCounter(limit) {
  limit = limit | 0;
  let i = 2147483647;
  for (; i === limit; i = i + 1 | 0) {
    Record(1);
  }
  return i;
}
