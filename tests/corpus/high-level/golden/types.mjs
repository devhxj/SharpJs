import { EnsureNotNull } from "./runtime.mjs";

export class $Example_Digits {
  $type = "Digits";
  $types = ["Digits", "System.Collections.IEnumerable", "System.Object"];
  Value = 0;
  Add__int32(digit) {
    const value2 = Math.imul(this.Value, 10) + digit | 0;
    this.Value = value2 | 0;
  }
  static $new__() {
    const $o = new $Example_Digits;
    $o.$ctor__();
    return $o;
  }
  $ctor__() { }
}

export class $Example_HighLevel$Closure10_0 {
  $type = "HighLevel/<>c__DisplayClass10_0";
  $types = ["HighLevel/<>c__DisplayClass10_0", "System.Object"];
  local = 0;
  static $new__() {
    const $o = new $Example_HighLevel$Closure10_0;
    $o.$ctor__();
    return $o;
  }
  $ctor__() { }
  $lambda$CapturePerIteration$0__() {
    const value2 = EnsureNotNull(this).local + 1 | 0;
    EnsureNotNull(this).local = value2 | 0;
    return value2;
  }
}

export class $Example_HighLevel$Closure7_0 {
  $type = "HighLevel/<>c__DisplayClass7_0";
  $types = ["HighLevel/<>c__DisplayClass7_0", "System.ValueType", "System.Object"];
  value = 0n;
  $clone() {
    const $c = new $Example_HighLevel$Closure7_0;
    $c.value = this.value;
    return $c;
  }
}

export class $Example_HighLevel$Closure8_0 {
  $type = "HighLevel/<>c__DisplayClass8_0";
  $types = ["HighLevel/<>c__DisplayClass8_0", "System.ValueType", "System.Object"];
  delta = 0;
  factor = 0;
  $clone() {
    const $c = new $Example_HighLevel$Closure8_0;
    $c.delta = this.delta;
    $c.factor = this.factor;
    return $c;
  }
}

export class $Example_HighLevel$Closure9_0 {
  $type = "HighLevel/<>c__DisplayClass9_0";
  $types = ["HighLevel/<>c__DisplayClass9_0", "System.ValueType", "System.Object"];
  seed = 0;
  $clone() {
    const $c = new $Example_HighLevel$Closure9_0;
    $c.seed = this.seed;
    return $c;
  }
}

export class $Example_Point {
  $type = "Point";
  $types = ["Point", "System.Object"];
  $backing$Y = 0;
  X = 0;
  static $new__int32_int32(x, y) {
    const $o = new $Example_Point;
    $o.$ctor__int32_int32(x, y);
    return $o;
  }
  $ctor__int32_int32(x, y) {
    this.X = x | 0;
    this.$backing$Y = y | 0;
  }
  get_Y__() {
    return EnsureNotNull(this).$backing$Y;
  }
  set_Y__int32(value) {
    this.$backing$Y = value | 0;
  }
  Sum__() {
    return this.X + $Example_Point.prototype.get_Y__.call(this) | 0;
  }
  Deconstruct__int32_26_int32_26(first, second) {
    const x3 = this.X;
    first.set(x3 | 0);
    const y2 = $Example_Point.prototype.get_Y__.call(this);
    second.set(y2 | 0);
    const x2 = this.X;
    this.X = x2 + 1 | 0;
  }
}

export class $Example_Score {
  $type = "Score";
  $types = ["Score", "System.Object"];
  Points = 0;
  static $new__int32(points) {
    const $o = new $Example_Score;
    $o.$ctor__int32(points);
    return $o;
  }
  $ctor__int32(points) {
    this.Points = points | 0;
  }
  static op_Addition__Score_int32(a, b) {
    return $Example_Score.$new__int32(EnsureNotNull(a).Points + b | 0);
  }
  static op_BitwiseAnd__Score_Score(a, b) {
    return $Example_Score.$new__int32(Math.imul(EnsureNotNull(a).Points, 10) + EnsureNotNull(b).Points | 0);
  }
  static op_BitwiseOr__Score_Score(a, b) {
    return $Example_Score.$new__int32(Math.imul(EnsureNotNull(a).Points, 100) + EnsureNotNull(b).Points | 0);
  }
  static op_True__Score(value) {
    return (EnsureNotNull(value).Points | 0) > 0 ? 1 : 0;
  }
  static op_False__Score(value) {
    return (EnsureNotNull(value).Points | 0) < 0 ? 1 : 0;
  }
}
