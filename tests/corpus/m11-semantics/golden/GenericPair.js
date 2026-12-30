import { RegisterType } from "./bcl/MetadataModule.js";

export class GenericPair {
  constructor() {
    RegisterType(this, ["GenericPair<System.Int32, System.String>", "System.ValueType", "System.Object"], GenericPair.prototype, GenericPair.$copy, "GenericPair<int32, string>");
  }
  First = 0;
  Second = null;
  static $copy($source, $c) {
    $c ??= new GenericPair;
    $c.First = $source.First;
    $c.Second = $source.Second;
    return $c;
  }
  static $new(first, second) {
    const $o = new GenericPair;
    $o.$ctor(first, second);
    return $o;
  }
  $ctor(first, second) {
    this.First = first | 0;
    this.Second = second;
  }
}
