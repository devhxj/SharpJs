import { GenericBox as GenericBox$1 } from "./GenericBox%241.js";
import { GenericBox as GenericBox$2 } from "./GenericBox.js";
import { GenericPair as GenericPair$1 } from "./GenericPair.js";
import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
import { CombineDelegates, CreateDelegate } from "./bcl/DelegateModule.js";
import { BeforeUnwind, CreateException, EnterHandler, GetExceptionMessage, LeaveHandler, MatchHandler, ResumeHandlers, ResumeUnwind } from "./bcl/ExceptionModule.js";
import { RegisterType } from "./bcl/MetadataModule.js";
import { NullableDefault } from "./bcl/NullableModule.js";
import { DivideInt32 } from "./bcl/NumericModule.js";
import { Box, CastClass, Clone, CreateReference, EnsureNotNull, IsInstance, UnboxAny, UnboxValue } from "./bcl/RuntimeModule.js";
import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

class Counter {
  constructor() {
    RegisterType(this, ["Counter", "IFirst", "System.ValueType", "System.Object"], Counter.prototype, Counter.$copy);
  }
  Value = 0;
  static $copy($source, $c) {
    $c ??= new Counter;
    $c.Value = $source.Value;
    return $c;
  }
  static $new(value) {
    const $o = new Counter;
    $o.$ctor(value);
    return $o;
  }
  $ctor(value) {
    this.Value = value | 0;
  }
  Add(amount) {
    this.Value = this.Value + amount | 0;
  }
  Sum() {
    return this.Value;
  }
  Read(amount) {
    this.Value = this.Value + amount | 0;
    return this.Value;
  }
  $i$Example_IFirst$Read($a0) {
    return this.Read($a0);
  }
}

class Cursor {
  constructor(limit) {
    RegisterType(this, ["Cursor", "System.IDisposable", "System.Object"], Cursor.prototype, null);
    this._limit = limit | 0;
  }
  _current = 0;
  _limit = 0;
  get_Current() {
    return this._current;
  }
  MoveNext() {
    const value = this._current + 1 | 0;
    this._current = value;
    return value <= (this._limit | 0) ? 1 : 0;
  }
  Dispose() {
    Trace.Record(9);
  }
  $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
    return this.Dispose();
  }
}

class DispatchBase {
  constructor() {
    RegisterType(this, ["DispatchBase", "System.Object"], DispatchBase.prototype, null);
  }
  Value = 0;
  Compute(x) {
    return x + this.Value | 0;
  }
  Direct(x) {
    return x + 1 | 0;
  }
  static $new() {
    const $o = new DispatchBase;
    $o.$ctor();
    return $o;
  }
  $ctor() { }
}

class DispatchDerived extends DispatchBase {
  constructor() {
    super();
    RegisterType(this, ["DispatchDerived", "DispatchBase", "System.Object"], DispatchDerived.prototype, null);
    DispatchBase.prototype.$ctor.call(this);
  }
  Compute(x) {
    return DispatchBase.prototype.Compute.call(this, x) * 2 | 0;
  }
}

class ExplicitResource {
  constructor() {
    RegisterType(this, ["ExplicitResource", "System.IDisposable", "System.Object"], ExplicitResource.prototype, null);
  }
  Value = 0;
  Dispose() {
    this.Value = 4;
  }
  System_2EIDisposable_2EDispose() {
    this.Value = 2;
  }
  $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
    return this.System_2EIDisposable_2EDispose();
  }
}

class GenericBox {
  constructor(value) {
    this.Value = value;
  }
  Value = null;
  Get() {
    return this.Value;
  }
}

class GenericFirst {
  constructor(value) {
    RegisterType(this, ["GenericFirst", "IFirst", "System.Object"], GenericFirst.prototype, null);
    this.Value = value | 0;
  }
  Value = 0;
  Read(amount) {
    return this.Value + amount | 0;
  }
  $i$Example_IFirst$Read($a0) {
    return this.Read($a0);
  }
}

class GenericPair {
  constructor() {
    RegisterType(this, ["GenericPair<Counter, System.Int32>", "System.ValueType", "System.Object"], GenericPair.prototype, GenericPair.$copy, "GenericPair<Counter, int32>");
  }
  First = new Counter;
  Second = 0;
  static $copy($source, $c) {
    $c ??= new GenericPair;
    $c.First = Clone($source.First, $c.First);
    $c.Second = $source.Second;
    return $c;
  }
  static $new(first, second) {
    const $o = new GenericPair;
    $o.$ctor(first, second);
    return $o;
  }
  $ctor(first, second) {
    this.First = Clone(first, this.First);
    this.Second = second | 0;
  }
}

class IScore {
  $i$Example_IScore$Total() {
    return this.$i$Example_IScore$Number() + 10 | 0;
  }
}

class InterfaceOwner {
  constructor() {
    RegisterType(this, ["InterfaceOwner", "IFirst", "ISecond", "System.Object"], InterfaceOwner.prototype, null);
  }
  Read(value) {
    return value + 1 | 0;
  }
  IFirst_2ERead(value) {
    return value + 2 | 0;
  }
  ISecond_2ERead(value) {
    return value + 3 | 0;
  }
  static $new() {
    const $o = new InterfaceOwner;
    $o.$ctor();
    return $o;
  }
  $ctor() { }
  $i$Example_IFirst$Read($a0) {
    return this.IFirst_2ERead($a0);
  }
  $i$Example_ISecond$Read($a0) {
    return this.ISecond_2ERead($a0);
  }
}

class InterfaceChild extends InterfaceOwner {
  constructor() {
    super();
    RegisterType(this, ["InterfaceChild", "IFirst", "InterfaceOwner", "ISecond", "System.Object"], InterfaceChild.prototype, null);
    InterfaceOwner.prototype.$ctor.call(this);
  }
  IFirst_2ERead$24031217(value) {
    return value + 5 | 0;
  }
  $i$Example_IFirst$Read($a0) {
    return this.IFirst_2ERead$24031217($a0);
  }
  $i$Example_ISecond$Read($a0) {
    return this.ISecond_2ERead($a0);
  }
}

class InterfaceReimplementation extends InterfaceOwner {
  constructor() {
    super();
    RegisterType(this, ["InterfaceReimplementation", "IFirst", "InterfaceOwner", "ISecond", "System.Object"], InterfaceReimplementation.prototype, null);
    InterfaceOwner.prototype.$ctor.call(this);
  }
  IFirst_2ERead$8f098771(value) {
    return value + 6 | 0;
  }
  $i$Example_IFirst$Read($a0) {
    return this.IFirst_2ERead$8f098771($a0);
  }
  $i$Example_ISecond$Read($a0) {
    return this.ISecond_2ERead($a0);
  }
}

class Outer {
  constructor() {
    RegisterType(this, ["Outer", "System.ValueType", "System.Object"], Outer.prototype, Outer.$copy);
  }
  Inner = new Counter;
  Scale = 0;
  static $copy($source, $c) {
    $c ??= new Outer;
    $c.Inner = Clone($source.Inner, $c.Inner);
    $c.Scale = $source.Scale;
    return $c;
  }
}

class Resource {
  constructor(mark, fail) {
    RegisterType(this, ["Resource", "System.IDisposable", "System.Object"], Resource.prototype, null);
    this._mark = mark | 0;
    this._fail = Boolean(fail);
  }
  _fail = false;
  _mark = 0;
  Dispose() {
    Trace.Record(this._mark);
    if (this._fail) {
      throw CreateException(["System.InvalidOperationException", "System.SystemException", "System.Exception", "System.Object"], "dispose", null, null);
    }
  }
  $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
    return this.Dispose();
  }
}

class Score {
  constructor(value) {
    RegisterType(this, ["Score", "IScore", "System.Object"], Score.prototype, null);
    this.Value = value | 0;
  }
  Value = 0;
  Number() {
    return this.Value;
  }
  $i$Example_IScore$Number() {
    return this.Number();
  }
  $i$Example_IScore$Total() {
    return IScore.prototype.$i$Example_IScore$Total.call(this);
  }
}

class Semantics$Lambdas {
  constructor() {
    RegisterType(this, ["Semantics/<>c", "System.Object"], Semantics$Lambdas.prototype, null);
  }
  static $callback37_1 = null;
  static $singleton = null;
  static {
    Semantics$Lambdas.$singleton = new Semantics$Lambdas;
  }
  $lambda$DelegateIdentityAndCombine$37_1(value) {
    return value * 2 | 0;
  }
}

class Semantics$Closure35_0 {
  constructor() {
    RegisterType(this, ["Semantics/<>c__DisplayClass35_0", "System.ValueType", "System.Object"], Semantics$Closure35_0.prototype, Semantics$Closure35_0.$copy);
  }
  total = 0;
  static $copy($source, $c) {
    $c ??= new Semantics$Closure35_0;
    $c.total = $source.total;
    return $c;
  }
}

class Semantics$Closure36_0 {
  total = 0;
  $lambda$MutableClosureCombination$0(value) {
    const value2 = this.total + value | 0;
    this.total = value2;
    return value2;
  }
}

class Semantics$Closure37_0 {
  constructor() {
    RegisterType(this, ["Semantics/<>c__DisplayClass37_0", "System.Object"], Semantics$Closure37_0.prototype, null);
  }
  seed = 0;
  $lambda$DelegateIdentityAndCombine$0(value) {
    return value + this.seed | 0;
  }
}

class Sequence {
  constructor(limit) {
    this._limit = limit | 0;
  }
  _limit = 0;
  GetEnumerator() {
    return new Cursor(this._limit);
  }
}

class SharedBox {
  constructor(value) {
    RegisterType(this, ["SharedBox", "System.Object"], SharedBox.prototype, null);
    this.Value = value | 0;
  }
  Value = 0;
}

class Trace {
  static _value = 0;
  static Reset() {
    Trace._value = 0;
  }
  static Record(value) {
    Trace._value = Trace._value * 10 + value | 0;
    return value;
  }
  static get_Value() {
    return Trace._value;
  }
}

function AddressOut(value) {
  {
    let $unwind = null;
    try {
      return value;
    } catch ($caught) {
      $unwind = BeforeUnwind($caught);
      throw $caught;
    } finally {
      {
        value.set(9);
      }
      if ($unwind !== null) {
        ResumeUnwind($unwind);
      }
    }
  }
}
export async function AsyncCombination(value, fail) {
  value |= 0;
  Trace.Reset();
  {
    let $unwind = null;
    try {
      {
        const $frame = EnterHandler($caught => {
          try {
            if ((() => {
              const result = IsInstance($caught, "System.InvalidOperationException") !== null && value > 0 ? 1 : 0;
              return result;
            })()) {
              return 0;
            }
          } catch { }
          return -1;
        });
        try {
          try {
            LeaveHandler($frame);
            await 0;
            ResumeHandlers($frame, $frame);
            Next(value);
            if (fail) {
              throw CreateException(["System.InvalidOperationException", "System.SystemException", "System.Exception", "System.Object"], "async", null, null);
            }
            LeaveHandler($frame);
            await 0;
            ResumeHandlers($frame, $frame);
            Next(value + 1 | 0);
          } finally {
            LeaveHandler($frame);
          }
        } catch ($caught) {
          const $match = MatchHandler($frame, $caught);
          if ($match === 0) {
            Next(8);
          } else
            throw $caught;
        }
      }
    } catch ($caught) {
      $unwind = BeforeUnwind($caught);
      throw $caught;
    } finally {
      {
        Next(9);
      }
      if ($unwind !== null) {
        ResumeUnwind($unwind);
      }
    }
  }
  return Trace.get_Value();
}
export async function AsyncConstrained(seed, count) {
  seed |= 0;
  count |= 0;
  await 0;
  const total = CountMatches(new GenericFirst(seed), count);
  await 0;
  return total;
}
export function BoxedInterface(seed) {
  seed |= 0;
  const counter2 = Counter.$new(seed);
  const value = Box("Counter", counter2, true);
  const iFirst = CastClass(value, "IFirst");
  const value2 = iFirst.$i$Example_IFirst$Read(2);
  let counter = UnboxAny(value, "Counter", true);
  iFirst.$i$Example_IFirst$Read(3);
  counter.Add(1);
  return counter2.Value * 1000 + value2 * 100 + counter.Value * 10 + UnboxValue(value, "Counter").Value | 0;
}
function Bump(value) {
  return value.get().Read(2);
}
function BumpByValue(counter) {
  counter.Add(100);
}
export function ByRefAliases(initial, delta) {
  initial |= 0;
  delta |= 0;
  let value = initial;
  Mutate(CreateReference(() => value, $v => {
    value = $v | 0;
  }), CreateReference(() => value, $v => {
    value = $v | 0;
  }), delta);
  return value;
}
export function ByRefReferenceAliases(initial, replacement) {
  initial |= 0;
  replacement |= 0;
  let sharedBox = new SharedBox(initial);
  Replace(CreateReference(() => sharedBox, $v => {
    sharedBox = $v;
  }), CreateReference(() => sharedBox, $v => {
    sharedBox = $v;
  }), replacement);
  return EnsureNotNull(sharedBox).Value;
}
export function ByRefReturnAndFinally() {
  let value = 3;
  const reference = AddressOut(CreateReference(() => value, $v => {
    value = $v | 0;
  }));
  const value2 = reference.get();
  reference.set(6);
  return value2 * 100 + value | 0;
}
export function CombinedSemantics(seed, divisor, useDerived) {
  seed |= 0;
  divisor |= 0;
  let genericPair = new GenericPair;
  Trace.Reset();
  genericPair.$ctor(Counter.$new(seed), divisor);
  let genericPair2 = Clone(genericPair);
  genericPair2.First.Add(3);
  {
    const $frame = EnterHandler($caught => {
      if (IsInstance($caught, "System.DivideByZeroException") !== null) {
        return 0;
      }
      return -1;
    });
    try {
      try {
        const value = useDerived ? new DispatchDerived : DispatchBase.$new();
        const callback = CreateDelegate(value, ($t, ...$a) => EnsureNotNull($t).Compute(...$a), "[Example]DispatchBase::Compute|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
        const value2 = DivideInt32(Next(2), divisor);
        return callback(value2) * 10000 + genericPair.First.Value * 100 + genericPair2.First.Value * 10 + value.Direct(1) + Trace.get_Value() | 0;
      } finally {
        LeaveHandler($frame);
      }
    } catch ($caught) {
      const $match = MatchHandler($frame, $caught);
      if ($match === 0) {
        return Trace.get_Value() * 100 + genericPair.First.Value | 0;
      } else
        throw $caught;
    }
  }
}
export function ConstrainedGenericInterface(seed) {
  seed |= 0;
  let counter = new Counter;
  counter.$ctor(seed);
  return Bump(CreateReference(() => counter, $v => {
    counter = Clone($v, counter);
  })) * 100 + counter.Value | 0;
}
function CountMatches(value, count) {
  let total = 0;
  for (let i = 0; i < (count | 0); i++) {
    total = total + EnsureNotNull(CreateReference(() => value, $v => {
      value = $v;
    }).get()).$i$Example_IFirst$Read(i) | 0;
  }
  return total;
}
export function DefaultInterfaceMethod() {
  return new Score(4).$i$Example_IScore$Total();
}
export function DelegateIdentityAndCombine(seed) {
  seed |= 0;
  const value = new Semantics$Closure37_0;
  value.seed = seed;
  const callback = CreateDelegate(value, ($t, ...$a) => Semantics$Closure37_0.prototype.$lambda$DelegateIdentityAndCombine$0.call($t, ...$a), "[Example]Semantics/<>c__DisplayClass37_0::<DelegateIdentityAndCombine>b__0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
  const callback2 = Semantics$Lambdas.$callback37_1 ??= CreateDelegate(Semantics$Lambdas.$singleton, ($t, ...$a) => Semantics$Lambdas.prototype.$lambda$DelegateIdentityAndCombine$37_1.call($t, ...$a), "[Example]Semantics/<>c::<DelegateIdentityAndCombine>b__37_1|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
  return EnsureNotNull(CastClass(CombineDelegates(CastClass(CombineDelegates(null, callback), "System.Func<System.Int32, System.Int32>"), callback2), "System.Func<System.Int32, System.Int32>"))(3) * 10 + callback(3) | 0;
}
export function ExplicitInterfaceAlias() {
  const explicitResource = new ExplicitResource;
  explicitResource.Dispose();
  const value = explicitResource.Value;
  explicitResource.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
  return value * 10 + explicitResource.Value | 0;
}
function Filter(error, mode) {
  Trace.Record(1);
  switch (mode | 0) {
    case 2:
      throw CreateException(["System.ArgumentException", "System.SystemException", "System.Exception", "System.Object"], "filter", null, null);
    case 1:
      return (_108a0cebdc4430d6(GetExceptionMessage(error)) | 0) > 0 ? 1 : 0;
    default:
      return 0;
  }
}
export function FilteredException(mode) {
  mode |= 0;
  Trace.Reset();
  {
    const $frame = EnterHandler($caught => {
      if (IsInstance($caught, "System.ArgumentException") !== null) {
        return 2;
      }
      if (IsInstance($caught, "System.InvalidOperationException") !== null) {
        return 3;
      }
      return -1;
    });
    try {
      try {
        {
          let $unwind = null;
          try {
            {
              const $frame1 = EnterHandler($caught => {
                try {
                  if ((() => {
                    const invalidOperationException = IsInstance($caught, "System.InvalidOperationException");
                    const result = invalidOperationException !== null && (Filter(invalidOperationException, mode) | 0) !== 0 ? 1 : 0;
                    return result;
                  })()) {
                    return 0;
                  }
                } catch { }
                return -1;
              });
              try {
                try {
                  Next(2);
                  if (mode) {
                    throw CreateException(["System.InvalidOperationException", "System.SystemException", "System.Exception", "System.Object"], "boom", null, null);
                  }
                  Next(3);
                } finally {
                  LeaveHandler($frame1);
                }
              } catch ($caught) {
                const $match = MatchHandler($frame1, $caught);
                if ($match === 0) {
                  Next(4);
                } else
                  throw $caught;
              }
            }
          } catch ($caught) {
            $unwind = BeforeUnwind($caught);
            throw $caught;
          } finally {
            {
              Next(5);
            }
            if ($unwind !== null) {
              ResumeUnwind($unwind);
            }
          }
        }
      } finally {
        LeaveHandler($frame);
      }
    } catch ($caught) {
      const $match = MatchHandler($frame, $caught);
      if ($match === 2) {
        Next(6);
      } else if ($match === 3) {
        Next(7);
      } else
        throw $caught;
    }
  }
  return Trace.get_Value();
}
export function ForeachAndDispose(limit, fail) {
  limit |= 0;
  Trace.Reset();
  {
    const $frame = EnterHandler($caught => {
      if (IsInstance($caught, "System.InvalidOperationException") !== null) {
        return 1;
      }
      return -1;
    });
    try {
      try {
        const enumerator = new Sequence(limit).GetEnumerator();
        {
          let $unwind = null;
          try {
            while (EnsureNotNull(enumerator).MoveNext()) {
              const current = EnsureNotNull(enumerator).get_Current();
              Next(current);
              if (fail && (current | 0) === 1) {
                throw CreateException(["System.InvalidOperationException", "System.SystemException", "System.Exception", "System.Object"], "loop", null, null);
              }
            }
          } catch ($caught) {
            $unwind = BeforeUnwind($caught);
            throw $caught;
          } finally {
            {
              if ((enumerator ?? null) !== null) {
                EnsureNotNull(enumerator).$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
              }
            }
            if ($unwind !== null) {
              ResumeUnwind($unwind);
            }
          }
        }
      } finally {
        LeaveHandler($frame);
      }
    } catch ($caught) {
      const $match = MatchHandler($frame, $caught);
      if ($match === 1) {
        Next(8);
      } else
        throw $caught;
    }
  }
  return Trace.get_Value();
}
export function GenericDispatch(seed) {
  seed |= 0;
  return GenericDispatchCore(new GenericFirst(seed), seed);
}
function GenericDispatchCore(value, seed) {
  let value2 = new GenericBox(value).Get();
  return EnsureNotNull(CreateReference(() => value2, $v => {
    value2 = $v;
  }).get()).$i$Example_IFirst$Read(seed);
}
export function GenericReferenceAndValue(value, text) {
  value |= 0;
  const genericBox2 = new GenericBox$2(value);
  const genericBox = new GenericBox$1(text);
  const value3 = genericBox2.Get() + 5 | 0;
  genericBox2.Set(value3);
  const value2 = (genericBox.Get() ?? "") + "!";
  genericBox.Set(value2);
  return genericBox2.Get() * 1000 + _108a0cebdc4430d6(genericBox.Get()) | 0;
}
export function GenericStructCopies(first, second) {
  first |= 0;
  second |= 0;
  const genericPair = GenericPair$1.$new(first, "a");
  let copy = Clone(genericPair);
  copy.First = copy.First + second | 0;
  return genericPair.First * 100 + copy.First | 0;
}
export function InterfaceInheritedView() {
  const interfaceChild = new InterfaceChild;
  return interfaceChild.Read(0) * 100 + interfaceChild.$i$Example_IFirst$Read(0) * 10 + interfaceChild.$i$Example_ISecond$Read(0) | 0;
}
export function InterfaceMatrix(form) {
  form |= 0;
  let result;
  let result2;
  switch (form) {
    case 0: {
      const interfaceOwner = InterfaceOwner.$new();
      result = interfaceOwner;
      result2 = interfaceOwner;
      break;
    }
    case 1: {
      const interfaceChild = new InterfaceChild;
      result = interfaceChild;
      result2 = interfaceChild;
      break;
    }
    default: {
      const interfaceReimplementation = new InterfaceReimplementation;
      result = interfaceReimplementation;
      result2 = interfaceReimplementation;
      break;
    }
  }
  return EnsureNotNull(result).$i$Example_IFirst$Read(0) * 10 + EnsureNotNull(result2).$i$Example_ISecond$Read(0) | 0;
}
export function LocalFunctionCombination(seed, delta) {
  seed |= 0;
  delta |= 0;
  function Step(value, arg1) {
    const total = arg1.get().total;
    arg1.get().total = total + value | 0;
    Trace.Record(value);
    return arg1.get().total;
  }
  let value = new Semantics$Closure35_0;
  Trace.Reset();
  value.total = seed;
  return Step(delta, CreateReference(() => value, $v => {
    value = Clone($v, value);
  })) * 1000 + Step(delta + 1 | 0, CreateReference(() => value, $v => {
    value = Clone($v, value);
  })) * 10 + value.total | 0;
}
function Maybe(value) {
  if ((value | 0) >= 0) {
    return value;
  }
  return null;
}
export function MutableClosureCombination(seed, delta) {
  seed |= 0;
  delta |= 0;
  const value = new Semantics$Closure36_0;
  value.total = seed;
  return value.$lambda$MutableClosureCombination$0(delta) * 100 + value.$lambda$MutableClosureCombination$0(delta) * 10 + value.total | 0;
}
function Mutate(first, second, delta) {
  first.set(first.get() + delta | 0);
  second.set(second.get() * 2 | 0);
}
function Next(value) {
  return Trace.Record(value);
}
export function NonVirtualCallvirt(derived) {
  return (derived ? new DispatchDerived : DispatchBase.$new()).Direct(10);
}
export function NullableCombination(value, divisor) {
  value |= 0;
  divisor |= 0;
  const value2 = Maybe(value);
  return NullableDefault(value2, divisor ? DivideInt32(12, divisor) : -1) * 10 + ((value2 ?? null) !== null) | 0;
}
export function OrderedCall(present, divisor) {
  divisor |= 0;
  let dispatchBase;
  Trace.Reset();
  if (present) {
    const dispatchBase2 = DispatchBase.$new();
    dispatchBase2.Value = 1;
    dispatchBase = dispatchBase2;
  } else {
    dispatchBase = null;
  }
  const value = dispatchBase;
  {
    const $frame = EnterHandler($caught => {
      if (IsInstance($caught, "System.DivideByZeroException") !== null) {
        return 0;
      }
      if (IsInstance($caught, "System.NullReferenceException") !== null) {
        return 1;
      }
      return -1;
    });
    try {
      try {
        const value2 = DivideInt32(Next(2), divisor);
        return EnsureNotNull(value).Compute(value2) * 100 + Trace.get_Value() | 0;
      } finally {
        LeaveHandler($frame);
      }
    } catch ($caught) {
      const $match = MatchHandler($frame, $caught);
      if ($match === 0) {
        return Trace.get_Value() * 100 + 1 | 0;
      } else if ($match === 1) {
        return Trace.get_Value() * 100 + 2 | 0;
      } else
        throw $caught;
    }
  }
}
export function PatternAndDeconstruction(kind, value) {
  kind |= 0;
  value |= 0;
  let copy = new Counter;
  let int32;
  let merged;
  switch (kind) {
    case 1:
      merged = Box("Counter", Counter.$new(value), true);
      break;
    case 0:
      merged = null;
      break;
    default:
      merged = Box("System.Int32", value, true);
      break;
  }
  const value2 = merged;
  const counter = IsInstance(value2, "Counter");
  if (counter !== null && (copy = Clone(UnboxValue(counter, "Counter"), copy), 1)) {
    return copy.Value * 100 + copy.Sum() | 0;
  }
  const int322 = IsInstance(value2, "System.Int32");
  return int322 === null || !(int32 = UnboxAny(int322, "System.Int32", true), 1) ? -1 : int32 + 1 | 0;
}
function Replace(first, second, replacement) {
  const value2 = first.get();
  const value = EnsureNotNull(value2).Value;
  EnsureNotNull(value2).Value = value + 1 | 0;
  second.set(new SharedBox(replacement));
}
export function StructArrayIsolation(seed) {
  seed |= 0;
  const array = CreateArray(null, 2, "Counter", () => new Counter);
  SetArrayElement(array, 0, Counter.$new(seed), true);
  SetArrayElement(array, 1, GetArrayElement(array, 0, false), true);
  GetArrayElement(array, 1, false).Add(7);
  return GetArrayElement(array, 0, false).Value * 100 + GetArrayElement(array, 1, false).Value | 0;
}
export function StructCopies(seed, delta) {
  seed |= 0;
  delta |= 0;
  let counter = new Counter;
  counter.$ctor(seed);
  let counter2 = Clone(counter);
  counter2.Add(delta);
  BumpByValue(Clone(counter));
  let outer3 = new Outer;
  outer3.Inner = Clone(counter, outer3.Inner);
  outer3.Scale = 2;
  const outer = Clone(outer3);
  let outer2 = Clone(outer);
  outer2.Inner.Add(10);
  return counter.Value * 10000 + counter2.Value * 100 + outer.Inner.Value * 10 + outer2.Inner.Value | 0;
}
export function SwitchAndLoop(limit) {
  limit |= 0;
  let result;
  Trace.Reset();
  let total = 0;
  for (let i = 0; i < limit; i++) {
    switch (i) {
      case 1:
        result = total + Next(1) | 0;
        break;
      case 2:
        total = total + Next(2) | 0;
        continue;
      case 0:
        continue;
      default:
        result = total + i | 0;
        break;
    }
    total = result + Next(7) | 0;
  }
  return total * 100 + Trace.get_Value() | 0;
}
export function TraceValue() {
  return Trace.get_Value();
}
export function UsingAndFilteredThrow(fail, filterThrows) {
  let merged;
  Trace.Reset();
  {
    const $frame = EnterHandler($caught => {
      try {
        if ((() => {
          const invalidOperationException = IsInstance($caught, "System.InvalidOperationException");
          if (invalidOperationException === null) {
            merged = 0;
          } else {
            merged = (Filter(invalidOperationException, filterThrows ? 2 : 1) | 0) !== 0 ? 1 : 0;
          }
          return merged;
        })()) {
          return 1;
        }
      } catch { }
      return 2;
      return -1;
    });
    try {
      try {
        const resource = new Resource(1, fail);
        {
          let $unwind = null;
          try {
            Next(2);
            if (fail) {
              throw CreateException(["System.InvalidOperationException", "System.SystemException", "System.Exception", "System.Object"], "body", null, null);
            }
            Next(3);
          } catch ($caught) {
            $unwind = BeforeUnwind($caught);
            throw $caught;
          } finally {
            {
              resource.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
            if ($unwind !== null) {
              ResumeUnwind($unwind);
            }
          }
        }
      } finally {
        LeaveHandler($frame);
      }
    } catch ($caught) {
      const $match = MatchHandler($frame, $caught);
      if ($match === 1) {
        Next(4);
      } else if ($match === 2) {
        Next(5);
      } else
        throw $caught;
    }
  }
  return Trace.get_Value();
}
export function VirtualAndBaseDispatch(derived) {
  const value = derived ? new DispatchDerived : DispatchBase.$new();
  return value.Compute(3) * 100 + value.Direct(3) | 0;
}
