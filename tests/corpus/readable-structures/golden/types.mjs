import { Record } from "./readable-structures.js";
import { EnsureNotNull } from "./runtime.mjs";

export class $Example_Accumulator {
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

export class $Example_Counter {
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

export class $Example_CounterPair {
  $type = "CounterPair";
  $types = ["CounterPair", "System.ValueType", "System.Object"];
  First = new $Example_Counter;
  $clone() {
    const $c = new $Example_CounterPair;
    $c.First = this.First.$clone();
    return $c;
  }
}

export class $Example_DoubleAccumulator extends $Example_Accumulator {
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

export class $Example_ReadableStructures$Delegates {
  $type = "ReadableStructures/<>O";
  $types = ["ReadableStructures/<>O", "System.Object"];
  static $s_$cached$BoundRelay$3 = null;
  static $s_$cached$Observe$1 = null;
  static $s_$cached$Record$0 = null;
  static $s_$cached$Replace$2 = null;
}

export class $Example_ReadableStructures$Closure72_0 {
  $type = "ReadableStructures/<>c__DisplayClass72_0";
  $types = ["ReadableStructures/<>c__DisplayClass72_0", "System.ValueType", "System.Object"];
  value = 0;
  $clone() {
    const $c = new $Example_ReadableStructures$Closure72_0;
    $c.value = this.value;
    return $c;
  }
}

export class $Example_ReadableStructures$Closure76_0 {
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

export class $Example_ReadableStructures$Closure77_0 {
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

export class $Example_ReadableStructures$Closure87_0 {
  $type = "ReadableStructures/<>c__DisplayClass87_0";
  $types = ["ReadableStructures/<>c__DisplayClass87_0", "System.ValueType", "System.Object"];
  value = 0;
  $clone() {
    const $c = new $Example_ReadableStructures$Closure87_0;
    $c.value = this.value;
    return $c;
  }
}

export class $Example_ReadableStructures_2FAssignments {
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
