import { RegisterType } from "./bcl/MetadataModule.js";

export class Item {
  constructor() {
    RegisterType(this, ["Item<System.String>", "IFlag", "System.Object"], Item.prototype, null, "Item<string>");
  }
  static $new() {
    const $o = new Item;
    $o.$ctor();
    return $o;
  }
  $ctor() { }
}
