import { Item as Item$1 } from "./Item.js";
import { ArrayDimension, CreateArray, GetArrayElement, RectangularAddress, RectangularArray, RectangularGet, RectangularSet, SetArrayElement } from "./bcl/ArrayModule.js";
import { DecimalConstant } from "./bcl/DecimalModule.js";
import { CreateException } from "./bcl/ExceptionModule.js";
import { RegisterType } from "./bcl/MetadataModule.js";
import { MonitorAcquire, MonitorExit } from "./bcl/MonitorModule.js";
import { LiftedAnd, LiftedOr, NullableValue } from "./bcl/NullableModule.js";
import { Clone, CreateObject, CreateReference, IsInstance, ObjectString, ObjectType, TypeHandle } from "./bcl/RuntimeModule.js";
import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";
import { TagTask, TaskFromResult } from "./bcl/TaskModule.js";

class Cell {
  constructor() {
    RegisterType(this, ["Cell", "System.ValueType", "System.Object"], Cell.prototype, Cell.$copy);
  }
  Value = 0;
  static $copy($source, $c) {
    $c ??= new Cell;
    $c.Value = $source.Value;
    return $c;
  }
}

class Item {
  constructor() {
    RegisterType(this, ["Item<System.Int32>", "IFlag", "System.Object"], Item.prototype, null, "Item<int32>");
  }
  Read(value) {
    return value * 3 | 0;
  }
  ToString() {
    return "item";
  }
  $objectString() {
    return this.ToString();
  }
}

function Acquire(target, count) {
  count.set(count.get() + 1 | 0);
  return target;
}
function And(a, b) {
  return LiftedAnd(a, b);
}
export function CovariantWrite(invalid) {
  const array = CreateArray(null, 1, "System.String", null);
  try {
    SetArrayElement(array, 0, invalid ? CreateObject() : "value", false);
    return IsInstance(GetArrayElement(array, 0, false), "System.String") === null ? 4 : 3;
  } catch ($caught) {
    if (IsInstance($caught, "System.ArrayTypeMismatchException") !== null) {
      return 9;
    } else
      throw $caught;
  }
}
export function EmptyString(present) {
  const value = present ? "" : null;
  return (IsInstance(value, "System.String") !== null) + (value === null ? 10 : 0) | 0;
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
  kind |= 0;
  let merged;
  if (kind >= 0) {
    merged = kind ? new Item : new Item$1;
  } else {
    merged = null;
  }
  const value = merged;
  return (IsInstance(value, "IFlag") !== null) * 100 + (IsInstance(value, "Item<System.Int32>") !== null) * 10 + ((value ?? null) !== null) | 0;
}
export function Locked(fail) {
  const value = CreateObject();
  let total = 0;
  try {
    const value2 = Acquire(value, CreateReference(() => total, $v => {
      total = $v | 0;
    }));
    MonitorAcquire(value2);
    try {
      MonitorAcquire(value);
      try {
        total = total + 10 | 0;
        if (fail) {
          throw CreateException(["System.InvalidOperationException", "System.SystemException", "System.Exception", "System.Object"], "Operation is not valid due to the current state of the object.", null, null);
        }
      } finally {
        MonitorExit(value);
      }
    } finally {
      MonitorExit(value2);
    }
  } catch ($caught) {
    if (IsInstance($caught, "System.InvalidOperationException") !== null) {
      total = total + 20 | 0;
    } else
      throw $caught;
  }
  try {
    MonitorExit(value);
  } catch ($caught) {
    if (IsInstance($caught, "System.Threading.SynchronizationLockException") !== null) {
      total = total + 100 | 0;
    } else
      throw $caught;
  }
  return total;
}
export function Matrix(row, column) {
  row |= 0;
  column |= 0;
  const array = RectangularArray("System.Int32", [2, 3], Int32Array, null);
  try {
    RectangularSet(array, [row, column], 11);
    const reference = RectangularAddress(array, [row, column]);
    const value = reference.get();
    reference.set(value + 5 | 0);
    return RectangularGet(array, [row, column]) + ArrayDimension(array, 0) * 100 + ArrayDimension(array, 1) * 10 | 0;
  } catch ($caught) {
    if (IsInstance($caught, "System.IndexOutOfRangeException") !== null) {
      return -1;
    } else
      throw $caught;
  }
}
export function NestedArray(value) {
  value |= 0;
  const array = CreateArray(null, 2, "System.Int32[]", null);
  SetArrayElement(array, 0, CreateArray(Int32Array, 1, "System.Int32", [value]), false);
  SetArrayElement(array, 1, CreateArray(Int32Array, 2, "System.Int32", [2, 4]), false);
  return (IsInstance(array, "System.Int32[][]") === null ? 0 : 10) + (IsInstance(array, "System.Object[]") === null ? 0 : 20) + (GetArrayElement(GetArrayElement(array, 0, false), 0, false) | 0) | 0;
}
function Next(count) {
  const value = count.get() + 1 | 0;
  count.set(value);
  return value;
}
export function OptionalArgument(present) {
  const result = present ? new Item : null;
  let value = 0;
  return ((result === null ? null : result.Read(Next(CreateReference(() => value, $v => {
    value = $v | 0;
  })))) ?? -1) + 10 * value | 0;
}
function Or(a, b) {
  return LiftedOr(a, b);
}
export function RuntimeType(text) {
  const value = text ? "x" : new Item;
  return ObjectType(value) !== TypeHandle("Item<System.Int32>") ? -1 : _108a0cebdc4430d6(ObjectString(value));
}
export function StructMatrix(value) {
  value |= 0;
  const array = RectangularArray("Cell", [2, 2], null, () => new Cell);
  let cell3 = new Cell;
  cell3.Value = value;
  const value2 = Clone(cell3);
  RectangularSet(array, [1, 0], value2);
  let cell = value2;
  cell.Value = cell.Value + 1 | 0;
  let cell2 = Clone(RectangularGet(array, [1, 0]));
  cell2.Value = cell2.Value + 2 | 0;
  return RectangularGet(array, [1, 0]).Value * 100 + cell2.Value * 10 + cell.Value | 0;
}
export function TaskIdentity(number) {
  const value = number ? TagTask(TaskFromResult(3), "System.Threading.Tasks.Task<System.Int32>") : TagTask(TaskFromResult("3"), "System.Threading.Tasks.Task<System.String>");
  if (IsInstance(value, "System.Threading.Tasks.Task<System.Int32>") !== null) {
    return 1;
  }
  return IsInstance(value, "System.Threading.Tasks.Task") === null ? 0 : 2;
}
export function Truth(a, b) {
  a |= 0;
  b |= 0;
  return Encode(And(Flag(a), Flag(b))) * 10 + Encode(Or(Flag(a), Flag(b))) | 0;
}
