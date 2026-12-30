import { RegisterType } from "./bcl/MetadataModule.js";

export class GenericBox {
  constructor() {
    RegisterType(this, ["GenericBox<System.String>", "System.Object"], GenericBox.prototype, null, "GenericBox<string>");
  }
  Value = null;
  static $new(value) {
    const $o = new GenericBox;
    $o.$ctor(value);
    return $o;
  }
  $ctor(value) {
    this.Value = value;
  }
  Get() {
    return this.Value;
  }
  Set(value) {
    this.Value = value;
  }
}
