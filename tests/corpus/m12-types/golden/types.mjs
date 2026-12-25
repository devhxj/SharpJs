export class $Example_Cell {
  $type = "Cell";
  $types = ["Cell", "System.ValueType", "System.Object"];
  Value = 0;
  $clone() {
    const $c = new $Example_Cell;
    $c.Value = this.Value;
    return $c;
  }
}

export class $Example_Item_601__int32 {
  $type = "Item<int32>";
  $types = ["Item<int32>", "IFlag", "System.Object"];
  Read__int32(value) {
    return Math.imul(value, 3);
  }
  ToString__() {
    return "item";
  }
  static $new__() {
    const $o = new $Example_Item_601__int32;
    $o.$ctor__();
    return $o;
  }
  $ctor__() { }
}

export class $Example_Item_601__string {
  $type = "Item<string>";
  $types = ["Item<string>", "IFlag", "System.Object"];
  ToString__() {
    return "item";
  }
  static $new__() {
    const $o = new $Example_Item_601__string;
    $o.$ctor__();
    return $o;
  }
  $ctor__() { }
}
