import { RegisterType } from "./bcl/MetadataModule.js";

export class GenericBox {
  constructor() {
    RegisterType(this, ["GenericBox<System.Int32>", "System.Object"], GenericBox.prototype, null, "GenericBox<int32>");
  }
  Value = 0;
  static $new(value) {
    const $o = new GenericBox;
    $o.$ctor(value);
    return $o;
  }
  $ctor(value) {
    this.Value = value | 0;
  }
  Get() {
    return this.Value;
  }
  Set(value) {
    this.Value = value | 0;
  }
}
