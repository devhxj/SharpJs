import { RegisterType } from "./bcl/MetadataModule.js";

export class GenericBox {
  constructor(value) {
    RegisterType(this, ["GenericBox<System.Int32>", "System.Object"], GenericBox.prototype, null, "GenericBox<int32>");
    this.Value = value | 0;
  }
  Value = 0;
  Get() {
    return this.Value;
  }
  Set(value) {
    this.Value = value | 0;
  }
}
