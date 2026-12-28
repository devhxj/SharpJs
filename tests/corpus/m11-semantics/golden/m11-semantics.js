import { _108a0cebdc4430d6, _ed4005d0c4e10889 } from "./clr/StringModule.js";
import { AwaitAsync, BeforeUnwind, Box, CastClass, Clone, CombineDelegates, CreateArray, CreateAsyncBuilder, CreateDelegate, CreateException, CreateReference, DivideInt32, EnsureNotNull, EnterHandler, GetArrayElement, GetArrayElementReference, GetAsyncTask, GetAwaiter, GetAwaiterResult, GetExceptionMessage, IsAwaiterCompleted, IsInstance, LeaveHandler, MatchHandler, NullableDefault, ResumeUnwind, SetArrayElement, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, UnboxAny, UnboxReference, Yield } from "./runtime.mjs";

class $Example_Counter {
  $type = "Counter";
  $types = ["Counter", "IFirst", "System.ValueType", "System.Object"];
  Value = 0;
  $clone() {
    const $c = new $Example_Counter;
    $c.Value = this.Value;
    return $c;
  }
  static $new__int32(value) {
    const $o = new $Example_Counter;
    $o.$ctor__int32(value);
    return $o;
  }
  $ctor__int32(value) {
    this.Value = value | 0;
  }
  Add__int32(amount) {
    this.Value = this.Value + amount | 0;
  }
  Sum__() {
    return this.Value;
  }
  Read__int32(amount) {
    this.Value = this.Value + amount | 0;
    return this.Value;
  }
  $i$Example_IFirst$Read__int32($a0) {
    return this.Read__int32($a0);
  }
}

class $Example_Cursor {
  $type = "Cursor";
  $types = ["Cursor", "System.IDisposable", "System.Object"];
  _current = 0;
  _limit = 0;
  static $new__int32(limit) {
    const $o = new $Example_Cursor;
    $o.$ctor__int32(limit);
    return $o;
  }
  $ctor__int32(limit) {
    this._limit = limit | 0;
  }
  get_Current__() {
    return this._current;
  }
  MoveNext__() {
    const value2 = this._current + 1 | 0;
    this._current = value2 | 0;
    return value2 <= (this._limit | 0) ? 1 : 0;
  }
  Dispose__() {
    $Example_Trace.Record__int32(9);
  }
  $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose__() {
    return this.Dispose__();
  }
}

class $Example_DispatchBase {
  $type = "DispatchBase";
  $types = ["DispatchBase", "System.Object"];
  Value = 0;
  Compute__int32(x) {
    return x + EnsureNotNull(this).Value | 0;
  }
  Direct__int32(x) {
    return x + 1 | 0;
  }
  static $new__() {
    const $o = new $Example_DispatchBase;
    $o.$ctor__();
    return $o;
  }
  $ctor__() { }
}

class $Example_DispatchDerived extends $Example_DispatchBase {
  $type = "DispatchDerived";
  $types = ["DispatchDerived", "DispatchBase", "System.Object"];
  Compute__int32(x) {
    return Math.imul($Example_DispatchBase.prototype.Compute__int32.call(this, x), 2);
  }
  static $new__() {
    const $o = new $Example_DispatchDerived;
    $o.$ctor__();
    return $o;
  }
  $ctor__() {
    $Example_DispatchBase.prototype.$ctor__.call(this);
  }
}

class $Example_ExplicitResource {
  $type = "ExplicitResource";
  $types = ["ExplicitResource", "System.IDisposable", "System.Object"];
  Value = 0;
  Dispose__() {
    this.Value = 4;
  }
  System_2EIDisposable_2EDispose__() {
    this.Value = 2;
  }
  static $new__() {
    const $o = new $Example_ExplicitResource;
    $o.$ctor__();
    return $o;
  }
  $ctor__() { }
  $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose__() {
    return this.System_2EIDisposable_2EDispose__();
  }
}

class $Example_GenericBox_601__GenericFirst {
  $type = "GenericBox<GenericFirst>";
  $types = ["GenericBox<GenericFirst>", "System.Object"];
  Value = null;
  static $new__GenericFirst(value) {
    const $o = new $Example_GenericBox_601__GenericFirst;
    $o.$ctor__GenericFirst(value);
    return $o;
  }
  $ctor__GenericFirst(value) {
    this.Value = value;
  }
  Get__() {
    return this.Value;
  }
}

class $Example_GenericBox_601__int32 {
  $type = "GenericBox<int32>";
  $types = ["GenericBox<int32>", "System.Object"];
  Value = 0;
  static $new__int32(value) {
    const $o = new $Example_GenericBox_601__int32;
    $o.$ctor__int32(value);
    return $o;
  }
  $ctor__int32(value) {
    this.Value = value | 0;
  }
  Get__() {
    return this.Value;
  }
  Set__int32(value) {
    this.Value = value | 0;
  }
}

class $Example_GenericBox_601__string {
  $type = "GenericBox<string>";
  $types = ["GenericBox<string>", "System.Object"];
  Value = null;
  static $new__string(value) {
    const $o = new $Example_GenericBox_601__string;
    $o.$ctor__string(value);
    return $o;
  }
  $ctor__string(value) {
    this.Value = value;
  }
  Get__() {
    return this.Value;
  }
  Set__string(value) {
    this.Value = value;
  }
}

class $Example_GenericFirst {
  $type = "GenericFirst";
  $types = ["GenericFirst", "IFirst", "System.Object"];
  Value = 0;
  static $new__int32(value) {
    const $o = new $Example_GenericFirst;
    $o.$ctor__int32(value);
    return $o;
  }
  $ctor__int32(value) {
    this.Value = value | 0;
  }
  Read__int32(amount) {
    return this.Value + amount | 0;
  }
  $i$Example_IFirst$Read__int32($a0) {
    return this.Read__int32($a0);
  }
}

class $Example_GenericPair_602__Counter_int32 {
  $type = "GenericPair<Counter, int32>";
  $types = ["GenericPair<Counter, int32>", "System.ValueType", "System.Object"];
  First = new $Example_Counter;
  Second = 0;
  $clone() {
    const $c = new $Example_GenericPair_602__Counter_int32;
    $c.First = this.First.$clone();
    $c.Second = this.Second;
    return $c;
  }
  static $new__Counter_int32(first, second) {
    const $o = new $Example_GenericPair_602__Counter_int32;
    $o.$ctor__Counter_int32(first, second);
    return $o;
  }
  $ctor__Counter_int32(first, second) {
    this.First = Clone(first);
    this.Second = second | 0;
  }
}

class $Example_GenericPair_602__int32_string {
  $type = "GenericPair<int32, string>";
  $types = ["GenericPair<int32, string>", "System.ValueType", "System.Object"];
  First = 0;
  Second = null;
  $clone() {
    const $c = new $Example_GenericPair_602__int32_string;
    $c.First = this.First;
    $c.Second = this.Second;
    return $c;
  }
  static $new__int32_string(first, second) {
    const $o = new $Example_GenericPair_602__int32_string;
    $o.$ctor__int32_string(first, second);
    return $o;
  }
  $ctor__int32_string(first, second) {
    this.First = first | 0;
    this.Second = second;
  }
}

class $Example_IScore {
  $type = "IScore";
  $types = ["IScore", "System.Object"];
  $i$Example_IScore$Total__() {
    return this.$i$Example_IScore$Number__() + 10 | 0;
  }
}

class $Example_InterfaceOwner {
  $type = "InterfaceOwner";
  $types = ["InterfaceOwner", "IFirst", "ISecond", "System.Object"];
  Read__int32(value) {
    return value + 1 | 0;
  }
  IFirst_2ERead__int32(value) {
    return value + 2 | 0;
  }
  ISecond_2ERead__int32(value) {
    return value + 3 | 0;
  }
  static $new__() {
    const $o = new $Example_InterfaceOwner;
    $o.$ctor__();
    return $o;
  }
  $ctor__() { }
  $i$Example_IFirst$Read__int32($a0) {
    return this.IFirst_2ERead__int32($a0);
  }
  $i$Example_ISecond$Read__int32($a0) {
    return this.ISecond_2ERead__int32($a0);
  }
}

class $Example_InterfaceChild extends $Example_InterfaceOwner {
  $type = "InterfaceChild";
  $types = ["InterfaceChild", "IFirst", "InterfaceOwner", "ISecond", "System.Object"];
  IFirst_2ERead__int32$$Example_InterfaceChild(value) {
    return value + 5 | 0;
  }
  static $new__() {
    const $o = new $Example_InterfaceChild;
    $o.$ctor__();
    return $o;
  }
  $ctor__() {
    $Example_InterfaceOwner.prototype.$ctor__.call(this);
  }
  $i$Example_IFirst$Read__int32($a0) {
    return this.IFirst_2ERead__int32$$Example_InterfaceChild($a0);
  }
  $i$Example_ISecond$Read__int32($a0) {
    return this.ISecond_2ERead__int32($a0);
  }
}

class $Example_InterfaceReimplementation extends $Example_InterfaceOwner {
  $type = "InterfaceReimplementation";
  $types = ["InterfaceReimplementation", "IFirst", "InterfaceOwner", "ISecond", "System.Object"];
  IFirst_2ERead__int32$$Example_InterfaceReimplementation(value) {
    return value + 6 | 0;
  }
  static $new__() {
    const $o = new $Example_InterfaceReimplementation;
    $o.$ctor__();
    return $o;
  }
  $ctor__() {
    $Example_InterfaceOwner.prototype.$ctor__.call(this);
  }
  $i$Example_IFirst$Read__int32($a0) {
    return this.IFirst_2ERead__int32$$Example_InterfaceReimplementation($a0);
  }
  $i$Example_ISecond$Read__int32($a0) {
    return this.ISecond_2ERead__int32($a0);
  }
}

class $Example_Outer {
  $type = "Outer";
  $types = ["Outer", "System.ValueType", "System.Object"];
  Inner = new $Example_Counter;
  Scale = 0;
  $clone() {
    const $c = new $Example_Outer;
    $c.Inner = this.Inner.$clone();
    $c.Scale = this.Scale;
    return $c;
  }
}

class $Example_Resource {
  $type = "Resource";
  $types = ["Resource", "System.IDisposable", "System.Object"];
  _fail = false;
  _mark = 0;
  static $new__int32_bool(mark, fail) {
    const $o = new $Example_Resource;
    $o.$ctor__int32_bool(mark, fail);
    return $o;
  }
  $ctor__int32_bool(mark, fail) {
    this._mark = mark | 0;
    this._fail = Boolean(Boolean(fail));
  }
  Dispose__() {
    $Example_Trace.Record__int32(this._mark);
    if (this._fail) {
      throw CreateException(["System.InvalidOperationException", "System.SystemException", "System.Exception", "System.Object"], "dispose" ?? "Operation is not valid due to the current state of the object.", null, null);
    }
  }
  $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose__() {
    return this.Dispose__();
  }
}

class $Example_Score {
  $type = "Score";
  $types = ["Score", "IScore", "System.Object"];
  Value = 0;
  static $new__int32(value) {
    const $o = new $Example_Score;
    $o.$ctor__int32(value);
    return $o;
  }
  $ctor__int32(value) {
    this.Value = value | 0;
  }
  Number__() {
    return this.Value;
  }
  $i$Example_IScore$Number__() {
    return this.Number__();
  }
  $i$Example_IScore$Total__() {
    return $Example_IScore.prototype.$i$Example_IScore$Total__.call(this);
  }
}

class $Example_Semantics$Lambdas {
  $type = "Semantics/<>c";
  $types = ["Semantics/<>c", "System.Object"];
  static $s_$callback37_1 = null;
  static $s_$singleton = null;
  static {
    (() => {
      $Example_Semantics$Lambdas.$s_$singleton = $Example_Semantics$Lambdas.$new__();
    })();
  }
  static $new__() {
    const $o = new $Example_Semantics$Lambdas;
    $o.$ctor__();
    return $o;
  }
  $ctor__() { }
  $lambda$DelegateIdentityAndCombine$37_1__int32(value) {
    return Math.imul(value, 2);
  }
}

class $Example_Semantics$Closure35_0 {
  $type = "Semantics/<>c__DisplayClass35_0";
  $types = ["Semantics/<>c__DisplayClass35_0", "System.ValueType", "System.Object"];
  total = 0;
  $clone() {
    const $c = new $Example_Semantics$Closure35_0;
    $c.total = this.total;
    return $c;
  }
}

class $Example_Semantics$Closure36_0 {
  $type = "Semantics/<>c__DisplayClass36_0";
  $types = ["Semantics/<>c__DisplayClass36_0", "System.Object"];
  total = 0;
  static $new__() {
    const $o = new $Example_Semantics$Closure36_0;
    $o.$ctor__();
    return $o;
  }
  $ctor__() { }
  $lambda$MutableClosureCombination$0__int32(value) {
    const value3 = EnsureNotNull(this).total + value | 0;
    const value2 = value3;
    EnsureNotNull(this).total = value3 | 0;
    return value2;
  }
}

class $Example_Semantics$Closure37_0 {
  $type = "Semantics/<>c__DisplayClass37_0";
  $types = ["Semantics/<>c__DisplayClass37_0", "System.Object"];
  seed = 0;
  static $new__() {
    const $o = new $Example_Semantics$Closure37_0;
    $o.$ctor__();
    return $o;
  }
  $ctor__() { }
  $lambda$DelegateIdentityAndCombine$0__int32(value) {
    return value + EnsureNotNull(this).seed | 0;
  }
}

class $Example_Semantics$AsyncCombination$State38 {
  $type = "Semantics/<AsyncCombination>d__38";
  $types = ["Semantics/<AsyncCombination>d__38", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"];
  $awaiter1 = null;
  $builder = null;
  $state = 0;
  fail = false;
  value = 0;
  $clone() {
    const $c = new $Example_Semantics$AsyncCombination$State38;
    $c.$awaiter1 = this.$awaiter1;
    $c.$builder = this.$builder;
    $c.$state = this.$state;
    $c.fail = this.fail;
    $c.value = this.value;
    return $c;
  }
  MoveNext__() {
    let value2 = 0;
    let total2 = null;
    let result = null;
    let total = this.$state;
    {
      const $frame = EnterHandler($caught => {
        if (IsInstance($caught, "System.Exception") !== null) {
          return 2;
        }
        return -1;
      });
      try {
        try {
          if (!(total >>> 0 <= 1)) {
            $Example_Trace.Reset__();
          }
          {
            let $unwind = null;
            try {
              {
                const $frame = EnterHandler($caught => {
                  try {
                    if ((() => {
                      const result2 = IsInstance($caught, "System.InvalidOperationException") !== null && (((this.value | 0) > 0 ? 1 : 0) | 0) !== 0 ? 1 : 0;
                      return result2;
                    })()) {
                      return 0;
                    }
                  } catch { }
                  return -1;
                });
                try {
                  try {
                    $join0: {
                      if (total) {
                        if ((total | 0) === 1) {
                          total2 = this.$awaiter1;
                          ($r => CreateReference(() => $r.$awaiter1, $v => {
                            $r.$awaiter1 = $v;
                          }))(this).set(null);
                          const value7 = -1;
                          total = value7;
                          this.$state = value7 | 0;
                          break $join0;
                        }
                        result = Yield();
                        total2 = GetAwaiter(CreateReference(() => result, $v => {
                          result = $v;
                        }));
                        if (!IsAwaiterCompleted(CreateReference(() => total2, $v => {
                          total2 = $v;
                        }))) {
                          const value6 = 0;
                          total = value6;
                          this.$state = value6 | 0;
                          this.$awaiter1 = total2;
                          AwaitAsync(($r => CreateReference(() => $r.$builder, $v => {
                            $r.$builder = $v;
                          }))(this), CreateReference(() => total2, $v => {
                            total2 = $v;
                          }), this, $sm => $sm.MoveNext__());
                          return;
                        }
                      } else {
                        total2 = this.$awaiter1;
                        ($r => CreateReference(() => $r.$awaiter1, $v => {
                          $r.$awaiter1 = $v;
                        }))(this).set(null);
                        const value5 = -1;
                        total = value5;
                        this.$state = value5 | 0;
                      }
                      GetAwaiterResult(CreateReference(() => total2, $v => {
                        total2 = $v;
                      }));
                      Next(this.value);
                      if (this.fail) {
                        throw CreateException(["System.InvalidOperationException", "System.SystemException", "System.Exception", "System.Object"], "async" ?? "Operation is not valid due to the current state of the object.", null, null);
                      }
                      result = Yield();
                      total2 = GetAwaiter(CreateReference(() => result, $v => {
                        result = $v;
                      }));
                      if (!IsAwaiterCompleted(CreateReference(() => total2, $v => {
                        total2 = $v;
                      }))) {
                        const value4 = 1;
                        total = value4;
                        this.$state = value4 | 0;
                        this.$awaiter1 = total2;
                        AwaitAsync(($r => CreateReference(() => $r.$builder, $v => {
                          $r.$builder = $v;
                        }))(this), CreateReference(() => total2, $v => {
                          total2 = $v;
                        }), this, $sm => $sm.MoveNext__());
                        return;
                      }
                    }
                    GetAwaiterResult(CreateReference(() => total2, $v => {
                      total2 = $v;
                    }));
                    Next(this.value + 1 | 0);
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
                if (!((total | 0) >= 0)) {
                  Next(9);
                }
              }
              if ($unwind !== null) {
                ResumeUnwind($unwind);
              }
            }
          }
          value2 = $Example_Trace.get_Value__();
        } finally {
          LeaveHandler($frame);
        }
      } catch ($caught) {
        const $match = MatchHandler($frame, $caught);
        if ($match === 2) {
          const value3 = $caught;
          this.$state = -2 | 0;
          SetAsyncException(($r => CreateReference(() => $r.$builder, $v => {
            $r.$builder = $v;
          }))(this), value3);
          return;
        } else
          throw $caught;
      }
    }
    this.$state = -2 | 0;
    SetAsyncResult(($r => CreateReference(() => $r.$builder, $v => {
      $r.$builder = $v;
    }))(this), value2);
  }
}

class $Example_Semantics$AsyncConstrained$State27 {
  $type = "Semantics/<AsyncConstrained>d__27";
  $types = ["Semantics/<AsyncConstrained>d__27", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"];
  $awaiter1 = null;
  $builder = null;
  $local$total$2 = 0;
  $state = 0;
  count = 0;
  seed = 0;
  $clone() {
    const $c = new $Example_Semantics$AsyncConstrained$State27;
    $c.$awaiter1 = this.$awaiter1;
    $c.$builder = this.$builder;
    $c.$local$total$2 = this.$local$total$2;
    $c.$state = this.$state;
    $c.count = this.count;
    $c.seed = this.seed;
    return $c;
  }
  MoveNext__() {
    let total = 0;
    let total2 = null;
    let result = null;
    const value2 = this.$state;
    {
      const $frame = EnterHandler($caught => {
        if (IsInstance($caught, "System.Exception") !== null) {
          return 0;
        }
        return -1;
      });
      try {
        try {
          $join0: {
            if (value2) {
              if ((value2 | 0) === 1) {
                total2 = this.$awaiter1;
                ($r => CreateReference(() => $r.$awaiter1, $v => {
                  $r.$awaiter1 = $v;
                }))(this).set(null);
                this.$state = -1 | 0;
                break $join0;
              }
              result = Yield();
              total2 = GetAwaiter(CreateReference(() => result, $v => {
                result = $v;
              }));
              if (!IsAwaiterCompleted(CreateReference(() => total2, $v => {
                total2 = $v;
              }))) {
                this.$state = 0;
                this.$awaiter1 = total2;
                AwaitAsync(($r => CreateReference(() => $r.$builder, $v => {
                  $r.$builder = $v;
                }))(this), CreateReference(() => total2, $v => {
                  total2 = $v;
                }), this, $sm => $sm.MoveNext__());
                return;
              }
            } else {
              total2 = this.$awaiter1;
              ($r => CreateReference(() => $r.$awaiter1, $v => {
                $r.$awaiter1 = $v;
              }))(this).set(null);
              this.$state = -1 | 0;
            }
            GetAwaiterResult(CreateReference(() => total2, $v => {
              total2 = $v;
            }));
            this.$local$total$2 = CountMatches__G_GenericFirst($Example_GenericFirst.$new__int32(this.seed), this.count) | 0;
            result = Yield();
            total2 = GetAwaiter(CreateReference(() => result, $v => {
              result = $v;
            }));
            if (!IsAwaiterCompleted(CreateReference(() => total2, $v => {
              total2 = $v;
            }))) {
              this.$state = 1;
              this.$awaiter1 = total2;
              AwaitAsync(($r => CreateReference(() => $r.$builder, $v => {
                $r.$builder = $v;
              }))(this), CreateReference(() => total2, $v => {
                total2 = $v;
              }), this, $sm => $sm.MoveNext__());
              return;
            }
          }
          GetAwaiterResult(CreateReference(() => total2, $v => {
            total2 = $v;
          }));
          total = this.$local$total$2;
        } finally {
          LeaveHandler($frame);
        }
      } catch ($caught) {
        const $match = MatchHandler($frame, $caught);
        if ($match === 0) {
          const value3 = $caught;
          this.$state = -2 | 0;
          SetAsyncException(($r => CreateReference(() => $r.$builder, $v => {
            $r.$builder = $v;
          }))(this), value3);
          return;
        } else
          throw $caught;
      }
    }
    this.$state = -2 | 0;
    SetAsyncResult(($r => CreateReference(() => $r.$builder, $v => {
      $r.$builder = $v;
    }))(this), total);
  }
}

class $Example_Sequence {
  $type = "Sequence";
  $types = ["Sequence", "System.Object"];
  _limit = 0;
  static $new__int32(limit) {
    const $o = new $Example_Sequence;
    $o.$ctor__int32(limit);
    return $o;
  }
  $ctor__int32(limit) {
    this._limit = limit | 0;
  }
  GetEnumerator__() {
    return $Example_Cursor.$new__int32(EnsureNotNull(this)._limit);
  }
}

class $Example_SharedBox {
  $type = "SharedBox";
  $types = ["SharedBox", "System.Object"];
  Value = 0;
  static $new__int32(value) {
    const $o = new $Example_SharedBox;
    $o.$ctor__int32(value);
    return $o;
  }
  $ctor__int32(value) {
    this.Value = value | 0;
  }
}

class $Example_Trace {
  $type = "Trace";
  $types = ["Trace", "System.Object"];
  static $s__value = 0;
  static Reset__() {
    $Example_Trace.$s__value = 0;
  }
  static Record__int32(value) {
    $Example_Trace.$s__value = Math.imul($Example_Trace.$s__value, 10) + value | 0;
    return value;
  }
  static get_Value__() {
    return $Example_Trace.$s__value;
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
export function AsyncCombination(value, fail) {
  value = value | 0;
  let value2 = new $Example_Semantics$AsyncCombination$State38;
  const reference = CreateReference(() => value2, $v => {
    value2 = Clone($v);
  });
  const value3 = CreateAsyncBuilder();
  reference.get().$builder = value3;
  value2.value = value | 0;
  value2.fail = Boolean(Boolean(fail));
  value2.$state = -1 | 0;
  StartAsyncBuilder(CreateReference(() => value2.$builder, $v => {
    value2.$builder = $v;
  }), CreateReference(() => value2, $v => {
    value2 = Clone($v);
  }), $sm => $sm.MoveNext__());
  return TagTask(GetAsyncTask(CreateReference(() => value2.$builder, $v => {
    value2.$builder = $v;
  })), "System.Threading.Tasks.Task<int32>");
}
export function AsyncConstrained(seed, count) {
  seed = seed | 0;
  count = count | 0;
  let value2 = new $Example_Semantics$AsyncConstrained$State27;
  const reference = CreateReference(() => value2, $v => {
    value2 = Clone($v);
  });
  const value3 = CreateAsyncBuilder();
  reference.get().$builder = value3;
  value2.seed = seed | 0;
  value2.count = count | 0;
  value2.$state = -1 | 0;
  StartAsyncBuilder(CreateReference(() => value2.$builder, $v => {
    value2.$builder = $v;
  }), CreateReference(() => value2, $v => {
    value2 = Clone($v);
  }), $sm => $sm.MoveNext__());
  return TagTask(GetAsyncTask(CreateReference(() => value2.$builder, $v => {
    value2.$builder = $v;
  })), "System.Threading.Tasks.Task<int32>");
}
export function BoxedInterface(seed) {
  seed = seed | 0;
  const counter3 = $Example_Counter.$new__int32(seed);
  const value2 = Box("Counter", counter3, true);
  const iFirst = CastClass(value2, "IFirst");
  const value3 = iFirst;
  const value4 = EnsureNotNull(iFirst).$i$Example_IFirst$Read__int32(2);
  let counter2 = Clone(UnboxAny(value2, "Counter", true));
  EnsureNotNull(value3).$i$Example_IFirst$Read__int32(3);
  $Example_Counter.prototype.Add__int32.call(counter2, 1);
  return ((Math.imul(counter3.Value, 1000) + Math.imul(value4, 100) | 0) + Math.imul(Clone(counter2).Value, 10) | 0) + UnboxReference(value2, "Counter").get().Value | 0;
}
function BumpByValue(counter) {
  $Example_Counter.prototype.Add__int32.call(counter, 100);
}
function Bump__G_Counter(value) {
  return $Example_Counter.prototype.Read__int32.call(value.get(), 2);
}
export function ByRefAliases(initial, delta) {
  initial = initial | 0;
  delta = delta | 0;
  let value2 = initial;
  Mutate(CreateReference(() => value2, $v => {
    value2 = $v | 0;
  }), CreateReference(() => value2, $v => {
    value2 = $v | 0;
  }), delta);
  return value2;
}
export function ByRefReferenceAliases(initial, replacement) {
  initial = initial | 0;
  replacement = replacement | 0;
  let sharedBox = $Example_SharedBox.$new__int32(initial);
  Replace(CreateReference(() => sharedBox, $v => {
    sharedBox = $v;
  }), CreateReference(() => sharedBox, $v => {
    sharedBox = $v;
  }), replacement);
  return EnsureNotNull(sharedBox).Value;
}
export function ByRefReturnAndFinally() {
  let value2 = 3;
  const reference = AddressOut(CreateReference(() => value2, $v => {
    value2 = $v | 0;
  }));
  const value3 = reference.get();
  reference.set(6);
  return Math.imul(value3, 100) + value2 | 0;
}
export function CombinedSemantics(seed, divisor, useDerived) {
  seed = seed | 0;
  divisor = divisor | 0;
  let genericPair = new $Example_GenericPair_602__Counter_int32;
  $Example_Trace.Reset__();
  const reference = CreateReference(() => genericPair, $v => {
    genericPair = Clone($v);
  });
  const counter2 = $Example_Counter.$new__int32(seed);
  $Example_GenericPair_602__Counter_int32.prototype.$ctor__Counter_int32.call(reference.get(), counter2, divisor);
  let genericPair2 = Clone(genericPair);
  $Example_Counter.prototype.Add__int32.call(CreateReference(() => genericPair2.First, $v => {
    genericPair2.First = Clone($v);
  }).get(), 3);
  {
    const $frame = EnterHandler($caught => {
      if (IsInstance($caught, "System.DivideByZeroException") !== null) {
        return 0;
      }
      return -1;
    });
    try {
      try {
        const value2 = useDerived ? $Example_DispatchDerived.$new__() : $Example_DispatchBase.$new__();
        const callback = CreateDelegate(value2, ($t, ...$a) => EnsureNotNull($t).Compute__int32(...$a), "0:100663301:", "System.Func<int32, int32>", 2, 1);
        const value3 = DivideInt32(Next(2), divisor);
        return (((Math.imul(callback(value3), 10000) + Math.imul(Clone(genericPair.First).Value, 100) | 0) + Math.imul(Clone(genericPair2.First).Value, 10) | 0) + value2.Direct__int32(1) | 0) + $Example_Trace.get_Value__() | 0;
      } finally {
        LeaveHandler($frame);
      }
    } catch ($caught) {
      const $match = MatchHandler($frame, $caught);
      if ($match === 0) {
        return Math.imul($Example_Trace.get_Value__(), 100) + Clone(Clone(genericPair).First).Value | 0;
      } else
        throw $caught;
    }
  }
}
export function ConstrainedGenericInterface(seed) {
  seed = seed | 0;
  let counter2 = new $Example_Counter;
  $Example_Counter.prototype.$ctor__int32.call(counter2, seed);
  return Math.imul(Bump__G_Counter(CreateReference(() => counter2, $v => {
    counter2 = Clone($v);
  })), 100) + Clone(counter2).Value | 0;
}
function CountMatches__G_GenericFirst(value, count) {
  let total = 0;
  for (let i = 0; i < (count | 0); i++) {
    total = total + EnsureNotNull(CreateReference(() => value, $v => {
      value = $v;
    }).get()).$i$Example_IFirst$Read__int32(i) | 0;
  }
  return total;
}
export function DefaultInterfaceMethod() {
  return $Example_Score.$new__int32(4).$i$Example_IScore$Total__();
}
export function DelegateIdentityAndCombine(seed) {
  seed = seed | 0;
  const value2 = $Example_Semantics$Closure37_0.$new__();
  value2.seed = seed | 0;
  const callback = CreateDelegate(value2, ($t, ...$a) => $Example_Semantics$Closure37_0.prototype.$lambda$DelegateIdentityAndCombine$0__int32.call($t, ...$a), "0:100663390:", "System.Func<int32, int32>", 2, 1);
  const callback2 = $Example_Semantics$Lambdas.$s_$callback37_1 ??= CreateDelegate($Example_Semantics$Lambdas.$s_$singleton, ($t, ...$a) => $Example_Semantics$Lambdas.prototype.$lambda$DelegateIdentityAndCombine$37_1__int32.call($t, ...$a), "0:100663386:", "System.Func<int32, int32>", 2, 1);
  return Math.imul(EnsureNotNull(CastClass(CombineDelegates(CastClass(CombineDelegates(null, callback), "System.Func<int32, int32>"), callback2), "System.Func<int32, int32>"))(3), 10) + callback(3) | 0;
}
export function ExplicitInterfaceAlias() {
  const explicitResource = $Example_ExplicitResource.$new__();
  explicitResource.Dispose__();
  const value2 = explicitResource.Value;
  explicitResource.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose__();
  return Math.imul(value2, 10) + explicitResource.Value | 0;
}
function Filter(error, mode) {
  $Example_Trace.Record__int32(1);
  switch (mode | 0) {
    case 2:
      throw CreateException(["System.ArgumentException", "System.SystemException", "System.Exception", "System.Object"], "filter" ?? "Value does not fall within the expected range.", null, null);
    case 1:
      return (_108a0cebdc4430d6(GetExceptionMessage(error)) | 0) > 0 ? 1 : 0;
    default:
      return 0;
  }
}
export function FilteredException(mode) {
  mode = mode | 0;
  $Example_Trace.Reset__();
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
              const $frame = EnterHandler($caught => {
                try {
                  if ((() => {
                    const invalidOperationException = IsInstance($caught, "System.InvalidOperationException");
                    const result = invalidOperationException !== null && invalidOperationException !== undefined && (Filter(invalidOperationException, mode) | 0) !== 0 ? 1 : 0;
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
                    throw CreateException(["System.InvalidOperationException", "System.SystemException", "System.Exception", "System.Object"], "boom" ?? "Operation is not valid due to the current state of the object.", null, null);
                  }
                  Next(3);
                } finally {
                  LeaveHandler($frame);
                }
              } catch ($caught) {
                const $match = MatchHandler($frame, $caught);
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
  return $Example_Trace.get_Value__();
}
export function ForeachAndDispose(limit, fail) {
  limit = limit | 0;
  $Example_Trace.Reset__();
  {
    const $frame = EnterHandler($caught => {
      if (IsInstance($caught, "System.InvalidOperationException") !== null) {
        return 1;
      }
      return -1;
    });
    try {
      try {
        const enumerator = $Example_Sequence.$new__int32(limit).GetEnumerator__();
        {
          let $unwind = null;
          try {
            while (EnsureNotNull(enumerator).MoveNext__()) {
              const current = EnsureNotNull(enumerator).get_Current__();
              Next(current);
              if (fail && (current | 0) === 1) {
                throw CreateException(["System.InvalidOperationException", "System.SystemException", "System.Exception", "System.Object"], "loop" ?? "Operation is not valid due to the current state of the object.", null, null);
              }
            }
          } catch ($caught) {
            $unwind = BeforeUnwind($caught);
            throw $caught;
          } finally {
            {
              if (enumerator !== null && enumerator !== undefined) {
                EnsureNotNull(enumerator).$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose__();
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
  return $Example_Trace.get_Value__();
}
export function GenericDispatch(seed) {
  seed = seed | 0;
  return GenericDispatchCore__G_GenericFirst($Example_GenericFirst.$new__int32(seed), seed);
}
function GenericDispatchCore__G_GenericFirst(value, seed) {
  let value2 = $Example_GenericBox_601__GenericFirst.$new__GenericFirst(value).Get__();
  return EnsureNotNull(CreateReference(() => value2, $v => {
    value2 = $v;
  }).get()).$i$Example_IFirst$Read__int32(seed);
}
export function GenericReferenceAndValue(value, text) {
  value = value | 0;
  const int32 = $Example_GenericBox_601__int32.$new__int32(value);
  const string = $Example_GenericBox_601__string.$new__string(text);
  const value4 = int32;
  const value3 = value4.Get__() + 5 | 0;
  value4.Set__int32(value3);
  const value2 = _ed4005d0c4e10889(string.Get__(), "!");
  string.Set__string(value2);
  return Math.imul(int32.Get__(), 1000) + _108a0cebdc4430d6(string.Get__()) | 0;
}
export function GenericStructCopies(first, second) {
  first = first | 0;
  second = second | 0;
  const string = $Example_GenericPair_602__int32_string.$new__int32_string(first, "a");
  let copy = Clone(string);
  const reference = CreateReference(() => copy.First, $v => {
    copy.First = $v | 0;
  });
  const value2 = reference.get();
  reference.set(value2 + second | 0);
  return Math.imul(string.First, 100) + copy.First | 0;
}
export function InterfaceInheritedView() {
  const interfaceChild = $Example_InterfaceChild.$new__();
  return (Math.imul(interfaceChild.Read__int32(0), 100) + Math.imul(interfaceChild.$i$Example_IFirst$Read__int32(0), 10) | 0) + interfaceChild.$i$Example_ISecond$Read__int32(0) | 0;
}
export function InterfaceMatrix(form) {
  form = form | 0;
  let result = null;
  let result2 = null;
  switch (form) {
    case 0: {
      const interfaceOwner = $Example_InterfaceOwner.$new__();
      result = interfaceOwner;
      result2 = interfaceOwner;
      break;
    }
    case 1: {
      const interfaceChild = $Example_InterfaceChild.$new__();
      result = interfaceChild;
      result2 = interfaceChild;
      break;
    }
    default: {
      const interfaceReimplementation = $Example_InterfaceReimplementation.$new__();
      result = interfaceReimplementation;
      result2 = interfaceReimplementation;
      break;
    }
  }
  return Math.imul(EnsureNotNull(result).$i$Example_IFirst$Read__int32(0), 10) + EnsureNotNull(result2).$i$Example_ISecond$Read__int32(0) | 0;
}
export function LocalFunctionCombination(seed, delta) {
  seed = seed | 0;
  delta = delta | 0;
  function Step(value, arg1) {
    const total = arg1.get().total;
    arg1.get().total = total + value | 0;
    $Example_Trace.Record__int32(value);
    return arg1.get().total;
  }
  let value2 = new $Example_Semantics$Closure35_0;
  $Example_Trace.Reset__();
  value2.total = seed | 0;
  return (Math.imul(Step(delta, CreateReference(() => value2, $v => {
    value2 = Clone($v);
  })), 1000) + Math.imul(Step(delta + 1 | 0, CreateReference(() => value2, $v => {
    value2 = Clone($v);
  })), 10) | 0) + Clone(value2).total | 0;
}
function Maybe(value) {
  if ((value | 0) >= 0) {
    return value;
  }
  return null;
}
export function MutableClosureCombination(seed, delta) {
  seed = seed | 0;
  delta = delta | 0;
  const value2 = $Example_Semantics$Closure36_0.$new__();
  value2.total = seed | 0;
  const callback = CreateDelegate(value2, ($t, ...$a) => $Example_Semantics$Closure36_0.prototype.$lambda$MutableClosureCombination$0__int32.call($t, ...$a), "0:100663388:", "System.Func<int32, int32>", 2, 1);
  return (Math.imul(callback(delta), 100) + Math.imul(callback(delta), 10) | 0) + value2.total | 0;
}
function Mutate(first, second, delta) {
  const value3 = first.get();
  first.set(value3 + delta | 0);
  const value2 = second.get();
  second.set(Math.imul(value2, 2) | 0);
}
function Next(value) {
  return $Example_Trace.Record__int32(value);
}
export function NonVirtualCallvirt(derived) {
  return (derived ? $Example_DispatchDerived.$new__() : $Example_DispatchBase.$new__()).Direct__int32(10);
}
export function NullableCombination(value, divisor) {
  value = value | 0;
  divisor = divisor | 0;
  let value2 = Maybe(value);
  const result = divisor ? DivideInt32(12, divisor) : -1;
  return Math.imul(NullableDefault(CreateReference(() => value2, $v => {
    value2 = $v;
  }), result), 10) + ((value2 != null | 0) !== 0 ? 1 : 0) | 0;
}
export function OrderedCall(present, divisor) {
  divisor = divisor | 0;
  let dispatchBase;
  $Example_Trace.Reset__();
  if (present) {
    const dispatchBase2 = $Example_DispatchBase.$new__();
    dispatchBase2.Value = 1;
    dispatchBase = dispatchBase2;
  } else {
    dispatchBase = null;
  }
  const value2 = dispatchBase;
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
        const value3 = DivideInt32(Next(2), divisor);
        return Math.imul(EnsureNotNull(value2).Compute__int32(value3), 100) + $Example_Trace.get_Value__() | 0;
      } finally {
        LeaveHandler($frame);
      }
    } catch ($caught) {
      const $match = MatchHandler($frame, $caught);
      if ($match === 0) {
        return Math.imul($Example_Trace.get_Value__(), 100) + 1 | 0;
      } else if ($match === 1) {
        return Math.imul($Example_Trace.get_Value__(), 100) + 2 | 0;
      } else
        throw $caught;
    }
  }
}
export function PatternAndDeconstruction(kind, value) {
  kind = kind | 0;
  value = value | 0;
  let counter2 = new $Example_Counter;
  let int32 = 0;
  let merged;
  switch (kind) {
    case 1:
      merged = Box("Counter", $Example_Counter.$new__int32(value), true);
      break;
    case 0:
      merged = null;
      break;
    default:
      merged = Box("System.Int32", value, true);
      break;
  }
  const value2 = merged;
  const counter3 = IsInstance(value2, "Counter");
  if (counter3 !== null && counter3 !== undefined && (counter2 = UnboxAny(counter3, "Counter", true), 1)) {
    return Math.imul(Clone(counter2).Value, 100) + $Example_Counter.prototype.Sum__.call(counter2) | 0;
  }
  const int322 = IsInstance(value2, "System.Int32");
  return int322 !== null && int322 !== undefined && (int32 = UnboxAny(int322, "System.Int32", true), 1) ? int32 + 1 | 0 : -1;
}
function Replace(first, second, replacement) {
  const value3 = first.get();
  const value2 = EnsureNotNull(value3).Value;
  EnsureNotNull(value3).Value = value2 + 1 | 0;
  const sharedBox = $Example_SharedBox.$new__int32(replacement);
  second.set(sharedBox);
}
export function StructArrayIsolation(seed) {
  seed = seed | 0;
  const array = CreateArray(null, 2, "Counter", () => new $Example_Counter);
  SetArrayElement(array, 0, $Example_Counter.$new__int32(seed), true);
  SetArrayElement(array, 1, GetArrayElement(array, 0, true), true);
  $Example_Counter.prototype.Add__int32.call(GetArrayElementReference(array, 1, true).get(), 7);
  return Math.imul(GetArrayElementReference(array, 0, true).get().Value, 100) + GetArrayElementReference(array, 1, true).get().Value | 0;
}
export function StructCopies(seed, delta) {
  seed = seed | 0;
  delta = delta | 0;
  let counter2 = new $Example_Counter;
  $Example_Counter.prototype.$ctor__int32.call(counter2, seed);
  let counter3 = Clone(counter2);
  $Example_Counter.prototype.Add__int32.call(counter3, delta);
  BumpByValue(Clone(counter2));
  let outer3 = new $Example_Outer;
  const reference = CreateReference(() => outer3, $v => {
    outer3 = Clone($v);
  });
  const value2 = Clone(counter2);
  reference.get().Inner = Clone(value2);
  outer3.Scale = 2;
  const outer = Clone(outer3);
  let outer2 = Clone(outer);
  $Example_Counter.prototype.Add__int32.call(CreateReference(() => outer2.Inner, $v => {
    outer2.Inner = Clone($v);
  }).get(), 10);
  return ((Math.imul(Clone(counter2).Value, 10000) + Math.imul(Clone(counter3).Value, 100) | 0) + Math.imul(Clone(Clone(outer).Inner).Value, 10) | 0) + Clone(Clone(outer2).Inner).Value | 0;
}
export function SwitchAndLoop(limit) {
  limit = limit | 0;
  let result = 0;
  $Example_Trace.Reset__();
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
  return Math.imul(total, 100) + $Example_Trace.get_Value__() | 0;
}
export function TraceValue() {
  return $Example_Trace.get_Value__();
}
export function UsingAndFilteredThrow(fail, filterThrows) {
  let merged;
  $Example_Trace.Reset__();
  {
    const $frame = EnterHandler($caught => {
      try {
        if ((() => {
          const invalidOperationException = IsInstance($caught, "System.InvalidOperationException");
          if (invalidOperationException === null || invalidOperationException === undefined) {
            merged = 0;
          } else {
            merged = (Filter(invalidOperationException, filterThrows ? 2 : 1) | 0) !== 0 ? 1 : 0;
          }
          return merged;
        })()) {
          return 1;
        }
      } catch { }
      if (IsInstance($caught, "System.Exception") !== null) {
        return 2;
      }
      return -1;
    });
    try {
      try {
        const resource = $Example_Resource.$new__int32_bool(1, fail);
        {
          let $unwind = null;
          try {
            Next(2);
            if (fail) {
              throw CreateException(["System.InvalidOperationException", "System.SystemException", "System.Exception", "System.Object"], "body" ?? "Operation is not valid due to the current state of the object.", null, null);
            }
            Next(3);
          } catch ($caught) {
            $unwind = BeforeUnwind($caught);
            throw $caught;
          } finally {
            {
              resource.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose__();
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
  return $Example_Trace.get_Value__();
}
export function VirtualAndBaseDispatch(derived) {
  const value2 = derived ? $Example_DispatchDerived.$new__() : $Example_DispatchBase.$new__();
  return Math.imul(value2.Compute__int32(3), 100) + value2.Direct__int32(3) | 0;
}
