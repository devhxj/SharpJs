import { CountMatches__G_GenericFirst, Next } from "./m11-semantics.js";
import { AwaitAsync, BeforeUnwind, Clone, CreateException, CreateReference, EnsureNotNull, EnterHandler, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, IsInstance, LeaveHandler, MatchHandler, ResumeUnwind, SetAsyncException, SetAsyncResult, Yield } from "./runtime.mjs";

export class $Example_Counter {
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

export class $Example_Cursor {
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

export class $Example_DispatchBase {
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

export class $Example_DispatchDerived extends $Example_DispatchBase {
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

export class $Example_ExplicitResource {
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

export class $Example_GenericBox_601__GenericFirst {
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

export class $Example_GenericBox_601__int32 {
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

export class $Example_GenericBox_601__string {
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

export class $Example_GenericFirst {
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

export class $Example_GenericPair_602__Counter_int32 {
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

export class $Example_GenericPair_602__int32_string {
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

export class $Example_IScore {
  $type = "IScore";
  $types = ["IScore", "System.Object"];
  $i$Example_IScore$Total__() {
    return this.$i$Example_IScore$Number__() + 10 | 0;
  }
}

export class $Example_InterfaceOwner {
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

export class $Example_InterfaceChild extends $Example_InterfaceOwner {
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

export class $Example_InterfaceReimplementation extends $Example_InterfaceOwner {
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

export class $Example_Outer {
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

export class $Example_Resource {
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

export class $Example_Score {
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

export class $Example_Semantics$Lambdas {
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

export class $Example_Semantics$Closure35_0 {
  $type = "Semantics/<>c__DisplayClass35_0";
  $types = ["Semantics/<>c__DisplayClass35_0", "System.ValueType", "System.Object"];
  total = 0;
  $clone() {
    const $c = new $Example_Semantics$Closure35_0;
    $c.total = this.total;
    return $c;
  }
}

export class $Example_Semantics$Closure36_0 {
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

export class $Example_Semantics$Closure37_0 {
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

export class $Example_Semantics$AsyncCombination$State38 {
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
                          }), this);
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
                        }), this);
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

export class $Example_Semantics$AsyncConstrained$State27 {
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
                }), this);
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
              }), this);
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

export class $Example_Sequence {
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

export class $Example_SharedBox {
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

export class $Example_Trace {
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
