import { __set_attempts, attempts } from "./composition.js";
import { AwaitAsync, CreateArray, CreateException, CreateObject, CreateReference, EnsureNotNull, EqualityComparerDefault, EqualityComparerEquals, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, IsInstance, SetArrayElement, SetAsyncException, SetAsyncResult, TagTask, TaskFromException, TaskFromResult, WhenAny } from "./runtime.mjs";

export class $Example_Composition$Lambdas {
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

export class $Example_Composition$Closure11_0 {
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
    const value2 = EnsureNotNull(this).count + 1 | 0;
    EnsureNotNull(this).count = value2 | 0;
    return i;
  }
}

export class $Example_Composition$Closure12_0 {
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

export class $Example_Composition$FirstCompleted$State14 {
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
    let value3 = null;
    let result2 = null;
    let result3 = null;
    let total = this.$state;
    try {
      $join0: {
        if (total) {
          if ((total | 0) === 1) {
            break $join0;
          }
          const value2 = (this.n | 0) >= 0 ? TagTask(TaskFromResult(this.n), "System.Threading.Tasks.Task<int32>") : TagTask(TaskFromException(CreateException(["System.InvalidOperationException", "System.SystemException", "System.Exception", "System.Object"], "Operation is not valid due to the current state of the object.", null, null)), "System.Threading.Tasks.Task<int32>");
          const array = CreateArray(null, 2, "System.Threading.Tasks.Task<int32>", null);
          SetArrayElement(array, 0, value2, false);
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
            }), this);
            return;
          }
        } else {
          result2 = this.$awaiter1;
          ($r => CreateReference(() => $r.$awaiter1, $v => {
            $r.$awaiter1 = $v;
          }))(this).set(null);
          const value5 = -1;
          total = value5;
          this.$state = value5 | 0;
        }
        value3 = TagTask(GetAwaiterResult(CreateReference(() => result2, $v => {
          result2 = $v;
        })), "System.Threading.Tasks.Task<int32>");
      }
      try {
        if ((total | 0) !== 1) {
          result3 = GetAwaiter(value3);
          if (!IsAwaiterCompleted(CreateReference(() => result3, $v => {
            result3 = $v;
          }))) {
            this.$state = 1;
            this.$awaiter2 = result3;
            AwaitAsync(($r => CreateReference(() => $r.$builder, $v => {
              $r.$builder = $v;
            }))(this), CreateReference(() => result3, $v => {
              result3 = $v;
            }), this);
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
        const value4 = $caught;
        this.$state = -2 | 0;
        SetAsyncException(($r => CreateReference(() => $r.$builder, $v => {
          $r.$builder = $v;
        }))(this), value4);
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

export class $Example_Composition_2FBase {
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

export class $Example_Composition_2FDerived extends $Example_Composition_2FBase {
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

export class $Example_Composition_2FFailed {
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

export class $Example_Composition_2FKey {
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

export class $Example_Composition_2FPair {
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
