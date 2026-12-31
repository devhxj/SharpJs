import { CombineDelegates, CreateDelegate } from "./bcl/DelegateModule.js";
import { RegisterType } from "./bcl/MetadataModule.js";
import { DivideInt32, SubtractCheckedInt32 } from "./bcl/NumericModule.js";
import { CastClass, Clone, CreateReference, EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";

class Accumulator {
  constructor() {
    RegisterType(this, ["Accumulator", "System.Object"], Accumulator.prototype, null);
  }
  Initial = 0;
  Label = null;
  value = 0;
  static $new(initial) {
    const $o = new Accumulator;
    $o.$ctor(initial);
    return $o;
  }
  $ctor(initial) {
    EnsureNotNull(this).value = initial | 0;
    EnsureNotNull(this).Initial = initial | 0;
  }
  Add(amount) {
    const value = EnsureNotNull(this).value;
    EnsureNotNull(this).value = value + amount | 0;
    return EnsureNotNull(this).value;
  }
  Adjust(amount) {
    return this.Add(amount);
  }
}

class Counter {
  constructor() {
    RegisterType(this, ["Counter", "System.ValueType", "System.Object"], Counter.prototype, Counter.$copy);
  }
  Value = 0;
  static $copy($source, $c) {
    $c ??= new Counter;
    $c.Value = $source.Value;
    return $c;
  }
  Increase(amount) {
    this.Value = this.Value + amount | 0;
  }
}

class CounterPair {
  constructor() {
    RegisterType(this, ["CounterPair", "System.ValueType", "System.Object"], CounterPair.prototype, CounterPair.$copy);
  }
  First = new Counter;
  static $copy($source, $c) {
    $c ??= new CounterPair;
    $c.First = Clone($source.First, $c.First);
    return $c;
  }
}

class DoubleAccumulator extends Accumulator {
  constructor(initial) {
    super();
    RegisterType(this, ["DoubleAccumulator", "Accumulator", "System.Object"], DoubleAccumulator.prototype, null);
    Accumulator.prototype.$ctor.call(this, initial);
  }
  Adjust(amount) {
    return this.Add(amount * 2 | 0);
  }
}

class ReadableStructures$Delegates {
  static $cached$BoundRelay$3 = null;
  static $cached$Observe$1 = null;
  static $cached$Record$0 = null;
  static $cached$Replace$2 = null;
}

class ReadableStructures$Closure76_0 {
  constructor() {
    RegisterType(this, ["ReadableStructures/<>c__DisplayClass76_0", "System.Object"], ReadableStructures$Closure76_0.prototype, null);
  }
  item = 0;
  $lambda$IterationCaptures$0() {
    Record(this.item);
  }
}

class ReadableStructures$Closure77_0 {
  value = 0;
  $lambda$SharedCapture$0() {
    const value = this.value + 1 | 0;
    this.value = value;
    return value;
  }
  $lambda$SharedCapture$1() {
    return this.value;
  }
}

class Assignments {
  result = 0;
  set_First(value) {
    Record(2);
    this.result = value | 0;
  }
  set_Second(value) {
    Record(3);
    const value2 = this.result * 10 + value | 0;
    this.result = value2;
  }
  Read() {
    return this.result;
  }
}

let calls = 0;
let current = null;
let savedText = null;

function AddOrDefault(receiver) {
  return receiver?.Add(5) ?? -1;
}
function AdjustOrDefault(receiver) {
  return receiver?.Adjust(5) ?? -1;
}
export function Alias(value) {
  value |= 0;
  return value * 10 + Change(CreateReference(() => value, $v => {
    value = $v | 0;
  })) | 0;
}
export function Bits(value, count) {
  value |= 0;
  count |= 0;
  return (value ^ 5) << count >> (count & 7) & 255;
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
  value |= 0;
  calls = 0;
  const callback = ReadableStructures$Delegates.$cached$Record$0 ??= CreateDelegate(null, Record, "[Example]ReadableStructures::Record|0/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 1, 1);
  callback(value);
  const value2 = value + 1 | 0;
  callback(value2);
  return calls;
}
export function CachedSnapshot(value) {
  value |= 0;
  calls = 0;
  current = null;
  let merged = current;
  if ((merged ?? null) === null) {
    merged = ReadableStructures$Delegates.$cached$Replace$2;
    if ((merged ?? null) === null) {
      merged = CreateDelegate(null, Replace, "[Example]ReadableStructures::Replace|0/0/1/void<int32>|", "System.Action<System.Int32>", 1, 1);
      ReadableStructures$Delegates.$cached$Replace$2 = merged;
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
  value |= 0;
  function AddOffset(n) {
    return n + value | 0;
  }
  return AddOffset(3) + AddOffset(4) | 0;
}
export function Chain(left, right) {
  left |= 0;
  right |= 0;
  calls = 0;
  left = right = Record(left + right | 0);
  return left + right + calls | 0;
}
function Change(value) {
  const value2 = value.get() + 1 | 0;
  value.set(value2);
  return value2;
}
export function CheckType(kind) {
  kind |= 0;
  let merged;
  switch (kind) {
    case 1:
      merged = Accumulator.$new(2);
      break;
    case 0:
      merged = null;
      break;
    default:
      merged = new DoubleAccumulator(3);
      break;
  }
  return MatchType(merged);
}
export function CheckedSelector(value) {
  value |= 0;
  switch (SubtractCheckedInt32(value, 1)) {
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
  divisor |= 0;
  calls = 0;
  const result = present ? Accumulator.$new(1) : null;
  const value = DivideInt32(Record(2), divisor);
  return EnsureNotNull(result).Add(value);
}
export function Conditional(value) {
  value |= 0;
  return value < 0 ? -value | 0 : value * 2 | 0;
}
export function ConditionalProbe(first, value) {
  value |= 0;
  calls = 0;
  return !first ? Boolean(Probe(-value | 0) && Probe(value + 5 | 0)) : Boolean(Probe(value));
}
export function ConstructAndCall(initial, amount) {
  initial |= 0;
  amount |= 0;
  return Accumulator.$new(initial).Add(amount);
}
export function CopyAndMutate(initial, amount) {
  initial |= 0;
  amount |= 0;
  let counter = new Counter;
  counter.Value = initial;
  const value = Clone(counter);
  let copy = Clone(value);
  copy.Increase(amount);
  return value.Value * 100 + copy.Value | 0;
}
export function DefaultText(text) {
  return text ?? "default";
}
export function Direct(present) {
  return AddOrDefault(present ? new DoubleAccumulator(3) : null);
}
export function Dispatch(derived) {
  return AdjustOrDefault(derived ? new DoubleAccumulator(3) : Accumulator.$new(3));
}
export function DoWhileLoop(value) {
  value |= 0;
  let total = 0;
  do {
    value = value - 1 | 0;
    total = total + 1 | 0;
  } while (value > 0);
  return total;
}
export function DoWhileProbe(value) {
  value |= 0;
  let value2;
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
  value |= 0;
  calls = 0;
  return Boolean(Probe(value) || Probe(-value | 0));
}
export function EscapingCounter(limit) {
  limit |= 0;
  let i = 0;
  for (; i < limit; i++) {
    Record(i);
  }
  return i;
}
export function ForLoop(limit) {
  limit |= 0;
  let total = 0;
  for (let i = 0; i < limit; i++) {
    total = total + i | 0;
  }
  return total;
}
export function ForwardIdentity(value) {
  value |= 0;
  return (ReadableStructures$Delegates.$cached$BoundRelay$3 ??= CreateDelegate(null, BoundRelay, "[Example]ReadableStructures::BoundRelay|0/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 1, 1))(value) + BoundRelay(value) | 0;
}
export function ForwardValue(value) {
  value |= 0;
  calls = 0;
  return Increment(Record(value)) * 10 + calls | 0;
}
function GetScore(input) {
  return Record(input + 1 | 0);
}
export function Guard(value) {
  value |= 0;
  calls = 0;
  if (value && Probe(DivideInt32(12, value))) {
    calls = calls + 10 | 0;
  }
  return calls;
}
export function GuardedVoid(value) {
  value |= 0;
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
  if ((value ?? null) === null || (Record(value.length & 3) | 0) !== 3) {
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
  first |= 0;
  second |= 0;
  let total = 0;
  const array = Int32Array.of(first, second);
  for (let i = 0; i < array.length; i++) {
    total = total + Math.imul(array[i], i) | 0;
  }
  return total;
}
function InitialOrDefault(receiver) {
  return receiver?.Initial ?? Record(2);
}
export function InitializeObject(value) {
  value |= 0;
  calls = 0;
  const accumulator = Accumulator.$new(Record(1));
  accumulator.Initial = value;
  accumulator.Label = "abc";
  const initial = accumulator.Initial;
  const value2 = Record(2);
  return initial + accumulator.Add(value2) | 0;
}
export function IterationCaptures(count) {
  count |= 0;
  calls = 0;
  let result = null;
  for (let i = 0; i < count; i++) {
    const value = new ReadableStructures$Closure76_0;
    value.item = i + 1 | 0;
    result = CastClass(CombineDelegates(result, CreateDelegate(value, ($t, ...$a) => ReadableStructures$Closure76_0.prototype.$lambda$IterationCaptures$0.call($t, ...$a), "[Example]ReadableStructures/<>c__DisplayClass76_0::<IterationCaptures>b__0|32/0/0/void|", "System.Action", 1, 0)), "System.Action");
  }
  result?.();
  return calls;
}
export function Joined(value) {
  return "ab" + (value ?? "");
}
export function LocalScale(value) {
  value |= 0;
  function Scale(n) {
    return n * 3 | 0;
  }
  return Scale(value) + Scale(value + 1 | 0) | 0;
}
export function LoopExits(count) {
  count |= 0;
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
  divisor |= 0;
  return DivideInt32(120, divisor) + 1 | 0;
}
function MatchType(item) {
  return IsInstance(item, "DoubleAccumulator") === null ? -1 : item.Initial;
}
export function MutableOffset(value) {
  value |= 0;
  function Increase(amount) {
    return value = value + amount | 0;
  }
  return Increase(1) * 10 + Increase(2) | 0;
}
function MutateSharedCounter(first, second, left, right) {
  first.get().Increase(left);
  const value = first.get().Value;
  second.get().Increase(right);
  return value * 100 + first.get().Value | 0;
}
export function NegatedComparison(dividend, divisor) {
  dividend |= 0;
  divisor |= 0;
  return !(dividend / divisor > 0);
}
export function NestedCopy(value) {
  value |= 0;
  let counterPair = new CounterPair;
  let counter = new Counter;
  counter.Value = value;
  counterPair.First = Clone(counter, counterPair.First);
  const value2 = Clone(counterPair);
  let copy = Clone(value2);
  Change(CreateReference(() => copy.First.Value, $v => {
    copy.First.Value = $v | 0;
  }));
  return value2.First.Value * 10 + copy.First.Value | 0;
}
export function NestedReturn(value) {
  value |= 0;
  calls = 0;
  if (value < 0) {
    return Record(1);
  }
  return value ? Record(3) : Record(2);
}
export function NestedScope(limit) {
  limit |= 0;
  calls = 0;
  let total = 0;
  for (let i = 3; i > limit; i--) {
    if (i !== 2) {
      const value = Record(i);
      Record(4);
      total = total + (value + value) | 0;
    }
  }
  return total;
}
function Notify(callback, divisor) {
  callback?.(Record(DivideInt32(12, divisor)));
}
export function NullReceiver() {
  calls = 0;
  const value = null;
  try {
    const value2 = Record(3);
    return EnsureNotNull(value).Add(value2);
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
  amount |= 0;
  calls = 0;
  const result = present ? Accumulator.$new(4) : null;
  Pick(result)?.Adjust(3);
  return result?.Adjust(amount) ?? Record(2);
}
export function OptionalDelegate(present, divisor) {
  divisor |= 0;
  calls = 0;
  Notify(present ? CreateDelegate(null, Observe, "[Example]ReadableStructures::Observe|0/0/1/void<int32>|", "System.Action<System.Int32>", 1, 1) : null, divisor);
  return calls;
}
export function OptionalField(present, initial) {
  initial |= 0;
  calls = 0;
  return InitialOrDefault(Pick(present ? Accumulator.$new(initial) : null));
}
export function OptionalLabel(present, text) {
  let accumulator;
  calls = 0;
  if (present) {
    const accumulator2 = Accumulator.$new(0);
    accumulator2.Label = text;
    accumulator = accumulator2;
  } else {
    accumulator = null;
  }
  return ReadLabel(Pick(accumulator));
}
export function Order() {
  calls = 0;
  const value = Accumulator.$new(Record(1)).Add(Record(2));
  return calls * 10 + value | 0;
}
export function OrderedSetters(second) {
  second |= 0;
  calls = 0;
  const assignments = new Assignments;
  const value2 = Record(1);
  assignments.set_First(value2);
  const value = Record(DivideInt32(8, second));
  assignments.set_Second(value);
  return assignments.Read() * 10000 + calls | 0;
}
export function ParameterCopy(value, amount) {
  value |= 0;
  amount |= 0;
  let counter2 = new Counter;
  counter2.Value = value;
  const counter = Clone(counter2);
  return UpdateParameter(Clone(counter), amount) * 100 + counter.Value | 0;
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
  value |= 0;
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
  count |= 0;
  divisor |= 0;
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
  key |= 0;
  let result;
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
  key |= 0;
  let result;
  calls = 0;
  const value = Record(1);
  if (key >= 20) {
    result = key <= 1000000 ? Record(4) : Record(5);
  } else if (key >= -1000000) {
    result = key <= -20 ? Record(3) : Record(6);
  } else {
    result = Record(2);
  }
  return (value + result) * 100 + calls | 0;
}
function ReadLabel(receiver) {
  return (receiver ?? null) === null ? ReadText("missing", 2) : receiver.Label;
}
function ReadText(text, mark) {
  Record(mark);
  return text;
}
export function Reassign(input) {
  input |= 0;
  return input + 1 | 0;
}
function Record(value) {
  calls = calls * 10 + value | 0;
  return value;
}
function Replace(value) {
  Record(value);
  current = ReadableStructures$Delegates.$cached$Observe$1 ??= CreateDelegate(null, Observe, "[Example]ReadableStructures::Observe|0/0/1/void<int32>|", "System.Action<System.Int32>", 1, 1);
}
function ReplaceSharedAccumulator(first, second, added, replacement) {
  const value = EnsureNotNull(first.get()).Add(added);
  second.set(Accumulator.$new(replacement));
  return value * 1000 + EnsureNotNull(first.get()).Initial * 100 + EnsureNotNull(second.get()).Initial | 0;
}
export function ResetAliased(amount) {
  amount |= 0;
  let counter2 = new Counter;
  counter2.Value = 17;
  let counter = Clone(counter2);
  counter = Clone(new Counter, counter);
  counter.Increase(amount);
  return counter.Value;
}
export function Select(value) {
  value |= 0;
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
  value |= 0;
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
  value |= 0;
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
  value |= 0;
  const value2 = new ReadableStructures$Closure77_0;
  value2.value = value;
  return value2.$lambda$SharedCapture$0() * 100 + value2.$lambda$SharedCapture$1() * 10 + value2.$lambda$SharedCapture$0() | 0;
}
export function SharedCounterAliases(initial, left, right) {
  initial |= 0;
  left |= 0;
  right |= 0;
  let counter2 = new Counter;
  counter2.Value = initial;
  let counter = Clone(counter2);
  return MutateSharedCounter(CreateReference(() => counter, $v => {
    counter = Clone($v, counter);
  }), CreateReference(() => counter, $v => {
    counter = Clone($v, counter);
  }), left, right) * 100 + counter.Value | 0;
}
export function SharedReferenceAliases(initial, added, replacement) {
  initial |= 0;
  added |= 0;
  replacement |= 0;
  let accumulator = Accumulator.$new(initial);
  return ReplaceSharedAccumulator(CreateReference(() => accumulator, $v => {
    accumulator = $v;
  }), CreateReference(() => accumulator, $v => {
    accumulator = $v;
  }), added, replacement) * 100 + EnsureNotNull(accumulator).Initial | 0;
}
export function ShiftWide(value, count) {
  count |= 0;
  return Number(BigInt.asIntN(64, BigInt(value) << BigInt(count & 63)));
}
export function Shifted(value) {
  value |= 0;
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
  value |= 0;
  calls = 0;
  const result = (Probe(value) && Probe(value - 1 | 0)) | 0;
  return calls * 10 + ((result | 0) !== 0) | 0;
}
export function ShortCircuitReceiver(skip, present, divisor) {
  divisor |= 0;
  let value2;
  calls = 0;
  const value = present ? Accumulator.$new(1) : null;
  return skip || (value2 = DivideInt32(Record(2), divisor), (EnsureNotNull(value).Add(value2) | 0) > 0) ? calls * 10 + 1 | 0 : calls * 10 | 0;
}
export function SingleAdd(left, right) {
  left = Math.fround(left);
  right = Math.fround(right);
  return Math.fround(left + right);
}
export function Sparse(value) {
  value |= 0;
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
  limit |= 0;
  stop |= 0;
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
    total2 = total2 + (total2 & 1 ? Record(2) : Record(1)) | 0;
    continue;
  }
  return total * 100000 + calls | 0;
}
export function StopInsideLoop(value) {
  value |= 0;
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
  first |= 0;
  second |= 0;
  let total = 0;
  const array = Int32Array.of(first, second);
  for (const item of array) {
    total = total + item | 0;
  }
  return total;
}
export function SumEmpty() {
  let total = 0;
  const array = new Int32Array(0);
  for (const item of array) {
    total = total + item | 0;
  }
  return total;
}
export function SumSingles(left, right) {
  left = Math.fround(left);
  right = Math.fround(right);
  let total = 0;
  const array = Float32Array.of(left, right);
  for (const item of array) {
    total = Math.fround(total + item);
  }
  return Math.fround(total);
}
export function SumUnsigned(left, right) {
  left |= 0;
  right |= 0;
  let total = 0;
  const array = Uint32Array.of(left, right);
  for (const item of array) {
    total = total + item | 0;
  }
  return total;
}
export function SumWide(left, right) {
  left = left >= 9.223372036854776E+18 ? Math.min(-1, left - 1.8446744073709552E+19) : left;
  right = right >= 9.223372036854776E+18 ? Math.min(-1, right - 1.8446744073709552E+19) : right;
  let total = 0;
  const array = Float64Array.of(left, right);
  for (const item of array) {
    total += item;
  }
  return total;
}
export function SwapValues(left, right) {
  left |= 0;
  right |= 0;
  calls = 0;
  return (Record(right) * 10 + Record(left)) * 100 + calls | 0;
}
export function SwitchInLoop(count) {
  count |= 0;
  let result;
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
  limit |= 0;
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
  n |= 0;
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
  score |= 0;
  calls = 0;
  const score2 = GetScore(score);
  Record(2);
  return score2 + score2 | 0;
}
export function TwoRanges(limit) {
  limit |= 0;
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
  copy.Increase(amount);
  return copy.Value;
}
export function UseText(text) {
  calls = 0;
  return ReadText(text ?? ReadText("fallback", 2), 3);
}
export function VirtualDelegate(present, amount) {
  amount |= 0;
  calls = 0;
  const callback = CreateDelegate(EnsureNotNull(present ? new DoubleAccumulator(3) : null), ($t, ...$a) => EnsureNotNull($t).Adjust(...$a), "[Example]Accumulator::Adjust|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
  const value = Record(amount);
  return callback(value);
}
export function WhileLoop(value) {
  value |= 0;
  let total = 0;
  while (value > 0) {
    value = value - 1 | 0;
    total = total + 1 | 0;
  }
  return total;
}
export function WideSelection(key) {
  let result;
  calls = 0;
  const value = Record(1);
  switch (key) {
    case -9.223372036854776E+18:
      result = Record(2);
      break;
    case -9007199254740992:
      result = Record(3);
      break;
    case 0:
      result = Record(4);
      break;
    case 9007199254740992:
      result = Record(5);
      break;
    case 9.223372036854776E+18:
      result = Record(6);
      break;
    default:
      result = Record(7);
      break;
  }
  return (value + result) * 100 + calls | 0;
}
export function WrapCounter(limit) {
  limit |= 0;
  let i = 2147483647;
  for (; i === limit; i = i + 1 | 0) {
    Record(1);
  }
  return i;
}
