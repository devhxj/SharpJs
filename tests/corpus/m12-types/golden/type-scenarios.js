import { ArrayDimension, CreateArray, GetArrayElement, RectangularAddress, RectangularArray, RectangularGet, RectangularSet, SetArrayElement, TagArray } from "./bcl/ArrayModule.js";
import { DecimalConstant } from "./bcl/DecimalModule.js";
import { CreateException } from "./bcl/ExceptionModule.js";
import { MonitorAcquire, MonitorExit } from "./bcl/MonitorModule.js";
import { LiftedAnd, LiftedOr, NullableValue } from "./bcl/NullableModule.js";
import { Clone, CreateObject, CreateReference, IsInstance, ObjectString, ObjectType, TypeHandle } from "./bcl/RuntimeModule.js";
import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";
import { TagTask, TaskFromResult } from "./bcl/TaskModule.js";

class $Example_Cell {
  $type = "Cell";
  $types = ["Cell", "System.ValueType", "System.Object"];
  Value = 0;
  $clone($c) {
    $c ??= new $Example_Cell;
    $c.Value = this.Value;
    return $c;
  }
}

class $Example_Item_601__int32 {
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

class $Example_Item_601__string {
  $type = "Item<string>";
  $types = ["Item<string>", "IFlag", "System.Object"];
  static $new__() {
    const $o = new $Example_Item_601__string;
    $o.$ctor__();
    return $o;
  }
  $ctor__() { }
}

function Acquire(target, count) {
  const value2 = count.get();
  count.set(value2 + 1 | 0);
  return target;
}
function And(a, b) {
  return LiftedAnd(a, b);
}
export function CovariantWrite(invalid) {
  const array = CreateArray(null, 1, "System.String", null);
  try {
    const value3 = array;
    const value2 = 0;
    SetArrayElement(value3, value2, invalid ? CreateObject() : "value", false);
    return IsInstance(GetArrayElement(array, 0, false), "System.String") === null ? 4 : 3;
  } catch ($caught) {
    if (IsInstance($caught, "System.ArrayTypeMismatchException") !== null) {
      return 9;
    } else
      throw $caught;
  }
}
export function EmptyString(present) {
  const value2 = present ? "" : null;
  const value3 = IsInstance(value2, "System.String") !== null ? 1 : 0;
  return value3 + ((value2 ?? null) === null ? 10 : 0) | 0;
}
function Encode(value) {
  if ((value ?? null) === null) {
    return 0;
  }
  return NullableValue(value) ? 2 : 1;
}
export function ExactDecimal() {
  return DecimalConstant("-79228162514264337593543950335", 2);
}
function Flag(input) {
  if ((input | 0) >= 0) {
    return (input | 0) > 0;
  }
  return null;
}
export function Identity(kind) {
  kind = kind | 0;
  let merged;
  if (kind >= 0) {
    merged = kind ? $Example_Item_601__int32.$new__() : $Example_Item_601__string.$new__();
  } else {
    merged = null;
  }
  const value2 = merged;
  return (Math.imul(IsInstance(value2, "IFlag") !== null ? 1 : 0, 100) + Math.imul(IsInstance(value2, "Item<int32>") !== null ? 1 : 0, 10) | 0) + ((value2 ?? null) !== null ? 1 : 0) | 0;
}
export function Locked(fail) {
  const value2 = CreateObject();
  let total = 0;
  try {
    const value4 = Acquire(value2, CreateReference(() => total, $v => {
      total = $v | 0;
    }));
    MonitorAcquire(value4);
    try {
      const value3 = value2;
      MonitorAcquire(value3);
      try {
        total = total + 10 | 0;
        if (fail) {
          throw CreateException(["System.InvalidOperationException", "System.SystemException", "System.Exception", "System.Object"], "Operation is not valid due to the current state of the object.", null, null);
        }
      } finally {
        MonitorExit(value3);
      }
    } finally {
      MonitorExit(value4);
    }
  } catch ($caught) {
    if (IsInstance($caught, "System.InvalidOperationException") !== null) {
      total = total + 20 | 0;
    } else
      throw $caught;
  }
  try {
    MonitorExit(value2);
  } catch ($caught) {
    if (IsInstance($caught, "System.Threading.SynchronizationLockException") !== null) {
      total = total + 100 | 0;
    } else
      throw $caught;
  }
  return total;
}
export function Matrix(row, column) {
  row = row | 0;
  column = column | 0;
  const array = RectangularArray("System.Int32", [2, 3], Int32Array, null);
  try {
    RectangularSet(array, [row, column], 11);
    const reference = RectangularAddress(array, [row, column]);
    const value2 = reference.get();
    reference.set(value2 + 5 | 0);
    return (RectangularGet(array, [row, column]) + Math.imul(ArrayDimension(array, 0), 100) | 0) + Math.imul(ArrayDimension(array, 1), 10) | 0;
  } catch ($caught) {
    if (IsInstance($caught, "System.IndexOutOfRangeException") !== null) {
      return -1;
    } else
      throw $caught;
  }
}
export function NestedArray(value) {
  value = value | 0;
  const array4 = TagArray(CreateArray(null, 2, "System.Int32[]", null), ["System.Array[]"]);
  const array3 = CreateArray(Int32Array, 1, "System.Int32", null);
  SetArrayElement(array3, 0, value | 0, false);
  SetArrayElement(array4, 0, array3, false);
  const array2 = CreateArray(Int32Array, 2, "System.Int32", null);
  SetArrayElement(array2, 0, 2, false);
  SetArrayElement(array2, 1, 4, false);
  SetArrayElement(array4, 1, array2, false);
  const array = array4;
  const value2 = array;
  const result = IsInstance(value2, "System.Int32[][]") === null ? 0 : 10;
  return (result + (IsInstance(value2, "System.Object[]") === null ? 0 : 20) | 0) + (GetArrayElement(GetArrayElement(array, 0, false), 0, false) | 0) | 0;
}
function Next(count) {
  const value2 = count.get() + 1 | 0;
  count.set(value2 | 0);
  return value2;
}
export function OptionalArgument(present) {
  const result = present ? $Example_Item_601__int32.$new__() : null;
  let value2 = 0;
  return (((result ?? null) === null ? null : $Example_Item_601__int32.prototype.Read__int32.call(result, Next(CreateReference(() => value2, $v => {
    value2 = $v | 0;
  })))) ?? -1) + Math.imul(10, value2) | 0;
}
function Or(a, b) {
  return LiftedOr(a, b);
}
export function RuntimeType(text) {
  const value2 = text ? "x" : $Example_Item_601__int32.$new__();
  return ObjectType(value2) !== TypeHandle("Item<int32>") ? -1 : _108a0cebdc4430d6(ObjectString(value2));
}
export function StructMatrix(value) {
  value = value | 0;
  const array = RectangularArray("Cell", [2, 2], null, () => new $Example_Cell);
  let cell3 = new $Example_Cell;
  cell3.Value = value | 0;
  const value2 = Clone(cell3);
  RectangularSet(array, [1, 0], value2);
  let cell = value2;
  cell.Value = cell.Value + 1 | 0;
  let cell2 = Clone(RectangularGet(array, [1, 0]));
  cell2.Value = cell2.Value + 2 | 0;
  return (Math.imul(RectangularGet(array, [1, 0]).Value, 100) + Math.imul(cell2.Value, 10) | 0) + cell.Value | 0;
}
export function TaskIdentity(number) {
  const value2 = number ? TagTask(TaskFromResult(3), "System.Threading.Tasks.Task<int32>") : TagTask(TaskFromResult("3"), "System.Threading.Tasks.Task<string>");
  if (IsInstance(value2, "System.Threading.Tasks.Task<int32>") !== null) {
    return 1;
  }
  return IsInstance(value2, "System.Threading.Tasks.Task") === null ? 0 : 2;
}
export function Truth(a, b) {
  a = a | 0;
  b = b | 0;
  return Math.imul(Encode(And(Flag(a), Flag(b))), 10) + Encode(Or(Flag(a), Flag(b))) | 0;
}
