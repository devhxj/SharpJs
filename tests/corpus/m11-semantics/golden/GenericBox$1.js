import { RegisterType } from "./bcl/MetadataModule.js";

export class GenericBox {
  constructor(value) {
    RegisterType(this, ["GenericBox<System.String>", "System.Object"], GenericBox.prototype, null, "GenericBox<string>");
    this.Value = value;
  }
  Value = null;
  Get() {
    return this.Value;
  }
  Set(value) {
    this.Value = value;
  }
}
