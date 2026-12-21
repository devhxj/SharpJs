namespace Disguiser.Cil.Emit;

/// <summary>
/// Built-in runtime helpers emitted on demand into <c>runtime.mjs</c> (only helpers referenced by the compiled
/// modules are included, keeping minimal outputs like <c>Greetings</c> tiny and byte-stable).
/// </summary>
public static class RuntimeHelpers
{
    private static readonly Dictionary<string, string> Definitions = new(StringComparer.Ordinal)
    {
        ["__dsg_throw"] = """
            export function __dsg_throw(typeName, message, inner) {
              const err = __dsg_newEx(typeName, message, inner);
              throw err;
            }

            """,
        ["__dsg_newEx"] = """
            export function __dsg_newEx(typeName, message, inner) {
              const hasInner = inner !== undefined && inner !== null;
              let msg = message;
              if (!hasInner && typeName === "System.ArgumentNullException") {
                msg = (message !== undefined && message !== null) ? `Value cannot be null. (Parameter '${message}')` : "Value cannot be null.";
              } else if (!hasInner && typeName === "System.ArgumentOutOfRangeException") {
                msg = (message !== undefined && message !== null) ? `Specified argument was out of the range of valid values. (Parameter '${message}')` : "Specified argument was out of the range of valid values.";
              }
              const err = hasInner ? new Error(msg ?? typeName, { cause: inner }) : new Error(msg ?? typeName);
              err.$type = typeName;
              const chain = [typeName];
              if (typeName === "System.OverflowException" || typeName === "System.DivideByZeroException") chain.push("System.ArithmeticException");
              if (typeName === "System.ArgumentNullException" || typeName === "System.ArgumentOutOfRangeException") chain.push("System.ArgumentException");
              if (typeName !== "System.Exception") {
                if (typeName !== "System.ApplicationException" && typeName !== "System.SystemException") chain.push("System.SystemException");
                chain.push("System.Exception");
              }
              chain.push("System.Object");
              err.$types = chain;
              return err;
            }

            """,
        ["__dsg_exMessage"] = """
            export function __dsg_exMessage(ex) {
              __dsg_nullCheck(ex);
              return ex.message ?? "";
            }

            """,
        ["__dsg_exInner"] = """
            export function __dsg_exInner(ex) {
              __dsg_nullCheck(ex);
              return ex.cause === undefined ? null : ex.cause;
            }

            """,
        ["__dsg_nullCheck"] = """
            export function __dsg_nullCheck(v) {
              if (v === null || v === undefined) __dsg_throw("System.NullReferenceException", "Object reference not set to an instance of an object.");
              return v;
            }

            """,
        ["__dsg_i32Div"] = """
            export function __dsg_i32Div(a, b) {
              a |= 0; b |= 0;
              if (b === 0) __dsg_throw("System.DivideByZeroException", "Attempted to divide by zero.");
              if (a === -2147483648 && b === -1) __dsg_throw("System.OverflowException", "Arithmetic operation resulted in an overflow.");
              return Math.trunc(a / b) | 0;
            }

            """,
        ["__dsg_i32Rem"] = """
            export function __dsg_i32Rem(a, b) {
              a |= 0; b |= 0;
              if (b === 0) __dsg_throw("System.DivideByZeroException", "Attempted to divide by zero.");
              if (a === -2147483648 && b === -1) __dsg_throw("System.OverflowException", "Arithmetic operation resulted in an overflow.");
              return (a % b) | 0;
            }

            """,
        ["__dsg_u32Div"] = """
            export function __dsg_u32Div(a, b) {
              const x = a >>> 0, y = b >>> 0;
              if (y === 0) __dsg_throw("System.DivideByZeroException", "Attempted to divide by zero.");
              return Math.trunc(x / y) | 0;
            }

            """,
        ["__dsg_u32Rem"] = """
            export function __dsg_u32Rem(a, b) {
              const x = a >>> 0, y = b >>> 0;
              if (y === 0) __dsg_throw("System.DivideByZeroException", "Attempted to divide by zero.");
              return (x % y) | 0;
            }

            """,
        ["__dsg_i64Div"] = """
            export function __dsg_i64Div(a, b) {
              a = BigInt.asIntN(64, a); b = BigInt.asIntN(64, b);
              if (b === 0n) __dsg_throw("System.DivideByZeroException", "Attempted to divide by zero.");
              if (a === -9223372036854775808n && b === -1n) __dsg_throw("System.OverflowException", "Arithmetic operation resulted in an overflow.");
              return BigInt.asIntN(64, a / b);
            }

            """,
        ["__dsg_i64Rem"] = """
            export function __dsg_i64Rem(a, b) {
              a = BigInt.asIntN(64, a); b = BigInt.asIntN(64, b);
              if (b === 0n) __dsg_throw("System.DivideByZeroException", "Attempted to divide by zero.");
              if (a === -9223372036854775808n && b === -1n) __dsg_throw("System.OverflowException", "Arithmetic operation resulted in an overflow.");
              return BigInt.asIntN(64, a % b);
            }

            """,
        ["__dsg_u64Div"] = """
            export function __dsg_u64Div(a, b) {
              const x = BigInt.asUintN(64, a), y = BigInt.asUintN(64, b);
              if (y === 0n) __dsg_throw("System.DivideByZeroException", "Attempted to divide by zero.");
              return BigInt.asIntN(64, x / y);
            }

            """,
        ["__dsg_u64Rem"] = """
            export function __dsg_u64Rem(a, b) {
              const x = BigInt.asUintN(64, a), y = BigInt.asUintN(64, b);
              if (y === 0n) __dsg_throw("System.DivideByZeroException", "Attempted to divide by zero.");
              return BigInt.asIntN(64, x % y);
            }

            """,
        ["__dsg_i32AddOvf"] = """
            export function __dsg_i32AddOvf(a, b) {
              const r = (a | 0) + (b | 0);
              if (r < -2147483648 || r > 2147483647) __dsg_throw("System.OverflowException", "Arithmetic operation resulted in an overflow.");
              return r | 0;
            }

            """,
        ["__dsg_u32AddOvf"] = """
            export function __dsg_u32AddOvf(a, b) {
              const r = (a >>> 0) + (b >>> 0);
              if (r > 4294967295) __dsg_throw("System.OverflowException", "Arithmetic operation resulted in an overflow.");
              return r | 0;
            }

            """,
        ["__dsg_i32SubOvf"] = """
            export function __dsg_i32SubOvf(a, b) {
              const r = (a | 0) - (b | 0);
              if (r < -2147483648 || r > 2147483647) __dsg_throw("System.OverflowException", "Arithmetic operation resulted in an overflow.");
              return r | 0;
            }

            """,
        ["__dsg_u32SubOvf"] = """
            export function __dsg_u32SubOvf(a, b) {
              const r = (a >>> 0) - (b >>> 0);
              if (r < 0) __dsg_throw("System.OverflowException", "Arithmetic operation resulted in an overflow.");
              return r | 0;
            }

            """,
        ["__dsg_i32MulOvf"] = """
            export function __dsg_i32MulOvf(a, b) {
              const r = (a | 0) * (b | 0);
              if (r < -2147483648 || r > 2147483647) __dsg_throw("System.OverflowException", "Arithmetic operation resulted in an overflow.");
              return r | 0;
            }

            """,
        ["__dsg_u32MulOvf"] = """
            export function __dsg_u32MulOvf(a, b) {
              const r = BigInt(a >>> 0) * BigInt(b >>> 0);
              if (r > 4294967295n) __dsg_throw("System.OverflowException", "Arithmetic operation resulted in an overflow.");
              return Number(r) | 0;
            }

            """,
        ["__dsg_i64AddOvf"] = """
            export function __dsg_i64AddOvf(a, b) {
              const r = BigInt.asIntN(64, a) + BigInt.asIntN(64, b);
              if (r < -9223372036854775808n || r > 9223372036854775807n) __dsg_throw("System.OverflowException", "Arithmetic operation resulted in an overflow.");
              return r;
            }

            """,
        ["__dsg_u64AddOvf"] = """
            export function __dsg_u64AddOvf(a, b) {
              const r = BigInt.asUintN(64, a) + BigInt.asUintN(64, b);
              if (r > 18446744073709551615n) __dsg_throw("System.OverflowException", "Arithmetic operation resulted in an overflow.");
              return BigInt.asIntN(64, r);
            }

            """,
        ["__dsg_i64SubOvf"] = """
            export function __dsg_i64SubOvf(a, b) {
              const r = BigInt.asIntN(64, a) - BigInt.asIntN(64, b);
              if (r < -9223372036854775808n || r > 9223372036854775807n) __dsg_throw("System.OverflowException", "Arithmetic operation resulted in an overflow.");
              return r;
            }

            """,
        ["__dsg_u64SubOvf"] = """
            export function __dsg_u64SubOvf(a, b) {
              const r = BigInt.asUintN(64, a) - BigInt.asUintN(64, b);
              if (r < 0n) __dsg_throw("System.OverflowException", "Arithmetic operation resulted in an overflow.");
              return BigInt.asIntN(64, r);
            }

            """,
        ["__dsg_i64MulOvf"] = """
            export function __dsg_i64MulOvf(a, b) {
              const r = BigInt.asIntN(64, a) * BigInt.asIntN(64, b);
              if (r < -9223372036854775808n || r > 9223372036854775807n) __dsg_throw("System.OverflowException", "Arithmetic operation resulted in an overflow.");
              return r;
            }

            """,
        ["__dsg_u64MulOvf"] = """
            export function __dsg_u64MulOvf(a, b) {
              const r = BigInt.asUintN(64, a) * BigInt.asUintN(64, b);
              if (r > 18446744073709551615n) __dsg_throw("System.OverflowException", "Arithmetic operation resulted in an overflow.");
              return BigInt.asIntN(64, r);
            }

            """,
        ["__dsg_floatToI64"] = """
            export function __dsg_floatToI64(x) {
              if (!Number.isFinite(x)) return -9223372036854775808n;
              const t = Math.trunc(x);
              if (t < -9223372036854775808 || t >= 9223372036854775808) return -9223372036854775808n;
              return BigInt.asIntN(64, BigInt(t));
            }

            """,
        ["__dsg_floatToU64"] = """
            export function __dsg_floatToU64(x) {
              if (!Number.isFinite(x) || x <= -1) return 0n;
              const t = Math.trunc(x);
              if (t < 0) return 0n;
              if (t >= 18446744073709551616) return 0n;
              return BigInt.asIntN(64, BigInt.asUintN(64, BigInt(t)));
            }

            """,
        ["__dsg_floatToI32"] = """
            export function __dsg_floatToI32(x) {
              if (!Number.isFinite(x)) return 0;
              return Math.trunc(x) | 0;
            }

            """,
        ["__dsg_convOvf"] = """
            export function __dsg_convOvf(val, min, max, isBigInt) {
              if (isBigInt) {
                if (typeof val === "number") {
                  if (!Number.isFinite(val)) __dsg_throw("System.OverflowException", "Arithmetic operation resulted in an overflow.");
                  const t = Math.trunc(val);
                  if (t === 0) return 0n;
                  const bi = BigInt(t);
                  if (bi < min || bi > max) __dsg_throw("System.OverflowException", "Arithmetic operation resulted in an overflow.");
                  return BigInt.asIntN(64, bi);
                }
                if (val < min || val > max) __dsg_throw("System.OverflowException", "Arithmetic operation resulted in an overflow.");
                return BigInt.asIntN(64, val);
              }
              if (typeof val === "bigint") {
                if (val < BigInt(min) || val > BigInt(max)) __dsg_throw("System.OverflowException", "Arithmetic operation resulted in an overflow.");
                return Number(val) | 0;
              }
              if (!Number.isFinite(val)) __dsg_throw("System.OverflowException", "Arithmetic operation resulted in an overflow.");
              const t = Math.trunc(val);
              if (t < min || t > max) __dsg_throw("System.OverflowException", "Arithmetic operation resulted in an overflow.");
              return t | 0;
            }

            """,
        ["__dsg_box"] = """
            export function __dsg_box(typeName, value, isValueType) {
              if (!isValueType) return value;
              if (value && typeof value === "object" && value.$clone) return { $type: typeName, value: value.$clone() };
              return { $type: typeName, value };
            }

            """,
        ["__dsg_unboxAny"] = """
            export function __dsg_unboxAny(obj, typeName, isValueType) {
              if (isValueType) {
                if (obj === null || obj === undefined) __dsg_throw("System.NullReferenceException", "Object reference not set to an instance of an object.");
                if (typeof obj !== "object" || obj.$type !== typeName) __dsg_throw("System.InvalidCastException", "Specified cast is not valid.");
                const v = obj.value;
                return v && typeof v === "object" && v.$clone ? v.$clone() : v;
              }
              if (obj === null || obj === undefined) return null;
              if (obj.$types && obj.$types.includes(typeName)) return obj;
              if (obj.$type === typeName) return obj;
              __dsg_throw("System.InvalidCastException", "Specified cast is not valid.");
            }

            """,
        ["__dsg_isInst"] = """
            export function __dsg_isInst(obj, typeName) {
              if (obj === null || obj === undefined) return null;
              if (typeof obj === "string") return (typeName === "System.String" || typeName === "System.Object") ? obj : null;
              if (obj.$types && obj.$types.includes(typeName)) return obj;
              if (obj.$type === typeName) return obj;
              return null;
            }

            """,
        ["__dsg_castClass"] = """
            export function __dsg_castClass(obj, typeName) {
              if (obj === null || obj === undefined) return null;
              if (__dsg_isInst(obj, typeName) !== null) return obj;
              __dsg_throw("System.InvalidCastException", "Specified cast is not valid.");
            }

            """,
        ["__dsg_clone"] = """
            export function __dsg_clone(v) {
              return v && typeof v === "object" && v.$clone ? v.$clone() : v;
            }

            """,
        ["__dsg_ref"] = """
            export function __dsg_ref(get, set) {
              return { get, set };
            }

            """,
        ["__dsg_delCreate"] = """
            export function __dsg_delCreate(target, fn, key, typeTag) {
              const entry = { target, fn, key };
              const inv = (...args) => fn(target, ...args);
              inv.$invList = [entry];
              inv.$type = typeTag;
              inv.$types = [typeTag, "System.MulticastDelegate", "System.Delegate", "System.Object"];
              return inv;
            }

            """,
        ["__dsg_delBuildList"] = """
            export function __dsg_delBuildList(list, typeTag) {
              if (list.length === 0) return null;
              let inv;
              if (list.length === 1) {
                const e = list[0];
                inv = (...args) => e.fn(e.target, ...args);
              } else {
                inv = (...args) => {
                  let res;
                  for (let i = 0; i < list.length; i++) res = list[i].fn(list[i].target, ...args);
                  return res;
                };
              }
              inv.$invList = list;
              inv.$type = typeTag;
              inv.$types = [typeTag, "System.MulticastDelegate", "System.Delegate", "System.Object"];
              return inv;
            }

            """,
        ["__dsg_delCombine"] = """
            export function __dsg_delCombine(a, b) {
              if (a === null || a === undefined) return b ?? null;
              if (b === null || b === undefined) return a;
              const tag = a.$type || b.$type || "System.Delegate";
              return __dsg_delBuildList([...a.$invList, ...b.$invList], tag);
            }

            """,
        ["__dsg_delRemove"] = """
            export function __dsg_delRemove(source, value) {
              if (source === null || source === undefined) return null;
              if (value === null || value === undefined) return source;
              const s = source.$invList;
              const v = value.$invList;
              const tag = source.$type || "System.Delegate";
              if (v.length === 0 || v.length > s.length) return source;
              for (let i = s.length - v.length; i >= 0; i--) {
                let ok = true;
                for (let j = 0; j < v.length; j++) {
                  if (s[i + j].target !== v[j].target || s[i + j].key !== v[j].key) { ok = false; break; }
                }
                if (ok) return __dsg_delBuildList([...s.slice(0, i), ...s.slice(i + v.length)], tag);
              }
              return source;
            }

            """,
        ["__dsg_taskNew"] = """
            export function __dsg_taskNew() {
              let resolve, reject;
              const p = new Promise((res, rej) => { resolve = res; reject = rej; });
              p.$status = "pending";
              p.$result = undefined;
              p.$error = undefined;
              p.$settled = false;
              p.$resolve = resolve;
              p.$reject = reject;
              return p;
            }

            """,
        ["__dsg_taskResolve"] = """
            export function __dsg_taskResolve(task, value) {
              if (task.$settled) return;
              task.$settled = true;
              task.$status = "fulfilled";
              task.$result = value;
              task.$resolve(value);
            }

            """,
        ["__dsg_taskReject"] = """
            export function __dsg_taskReject(task, error) {
              if (task.$settled) return;
              task.$settled = true;
              task.$status = "rejected";
              task.$error = error;
              task.$reject(error);
            }

            """,
        ["__dsg_taskCompleted"] = """
            export function __dsg_taskCompleted() {
              const t = __dsg_taskNew();
              __dsg_taskResolve(t, undefined);
              return t;
            }

            """,
        ["__dsg_taskFromResult"] = """
            export function __dsg_taskFromResult(value) {
              const t = __dsg_taskNew();
              __dsg_taskResolve(t, value);
              return t;
            }

            """,
        ["__dsg_taskDelay"] = """
            export function __dsg_taskDelay(ms) {
              const t = __dsg_taskNew();
              setTimeout(() => __dsg_taskResolve(t, undefined), Math.max(0, ms | 0));
              return t;
            }

            """,
        ["__dsg_yield"] = """
            export function __dsg_yield() {
              return { $isYield: true };
            }

            """,
        ["__dsg_asyncCreate"] = """
            export function __dsg_asyncCreate() {
              return { $task: __dsg_taskNew() };
            }

            """,
        ["__dsg_asyncStart"] = """
            export function __dsg_asyncStart(builder, sm) {
              const s = sm && sm.get ? sm.get() : sm;
              s.MoveNext__();
            }

            """,
        ["__dsg_asyncGetTask"] = """
            export function __dsg_asyncGetTask(builder) {
              const b = builder && builder.get ? builder.get() : builder;
              return b.$task;
            }

            """,
        ["__dsg_asyncSetResult"] = """
            export function __dsg_asyncSetResult(builder, value) {
              const b = builder && builder.get ? builder.get() : builder;
              __dsg_taskResolve(b.$task, value);
            }

            """,
        ["__dsg_asyncSetException"] = """
            export function __dsg_asyncSetException(builder, error) {
              const b = builder && builder.get ? builder.get() : builder;
              __dsg_taskReject(b.$task, error);
            }

            """,
        ["__dsg_asyncAwait"] = """
            export function __dsg_asyncAwait(builder, awaiter, sm) {
              const aw = awaiter && awaiter.get ? awaiter.get() : awaiter;
              const s = sm && sm.get ? sm.get() : sm;
              if (aw.$isYield) {
                queueMicrotask(() => s.MoveNext__());
                return;
              }
              const resume = () => s.MoveNext__();
              Promise.resolve(aw.$task).then(resume, resume);
            }

            """,
        ["__dsg_getAwaiter"] = """
            export function __dsg_getAwaiter(task) {
              if (task === null || task === undefined) __dsg_throw("System.NullReferenceException", "Object reference not set to an instance of an object.");
              if (task.$isYield) return task;
              if (typeof task.$status === "string") return { $task: task };
              const wrapper = __dsg_taskNew();
              Promise.resolve(task).then(
                v => __dsg_taskResolve(wrapper, v),
                e => __dsg_taskReject(wrapper, e)
              );
              return { $task: wrapper };
            }

            """,
        ["__dsg_awaiterIsCompleted"] = """
            export function __dsg_awaiterIsCompleted(awaiter) {
              const a = awaiter && awaiter.get ? awaiter.get() : awaiter;
              if (a.$isYield) return false;
              return a.$task.$status !== "pending";
            }

            """,
        ["__dsg_awaiterGetResult"] = """
            export function __dsg_awaiterGetResult(awaiter) {
              const a = awaiter && awaiter.get ? awaiter.get() : awaiter;
              if (a.$isYield) return undefined;
              const t = a.$task;
              if (t.$status === "rejected") throw t.$error;
              if (t.$status === "fulfilled") return t.$result;
              __dsg_throw("System.InvalidOperationException", "Task is not yet completed (blocking-over-async is not supported).");
            }

            """,
        ["__dsg_newArr"] = """
            export function __dsg_newArr(ctor, len, elemTag, structFactory) {
              const n = len | 0;
              if (n < 0) __dsg_throw("System.OverflowException", "Arithmetic operation resulted in an overflow.");
              if (ctor) {
                const a = new ctor(n);
                a.$type = elemTag + "[]";
                return a;
              }
              if (structFactory) {
                const a = Array.from({ length: n }, () => structFactory());
                a.$type = elemTag + "[]";
                a.$elemIsStruct = true;
                return a;
              }
              const a = new Array(n).fill(null);
              a.$type = elemTag + "[]";
              a.$elemType = elemTag;
              a.$isRefArray = true;
              return a;
            }

            """,
        ["__dsg_arrLen"] = """
            export function __dsg_arrLen(arr) {
              return BigInt(__dsg_nullCheck(arr).length >>> 0);
            }

            """,
        ["__dsg_arrCheckIdx"] = """
            export function __dsg_arrCheckIdx(arr, idx) {
              __dsg_nullCheck(arr);
              const i = Number(idx);
              if (!Number.isInteger(i) || i < 0 || i >= arr.length) __dsg_throw("System.IndexOutOfRangeException", "Index was outside the bounds of the array.");
              return i;
            }

            """,
        ["__dsg_arrGet"] = """
            export function __dsg_arrGet(arr, idx, cloneStruct) {
              const i = __dsg_arrCheckIdx(arr, idx);
              const v = arr[i];
              return cloneStruct ? __dsg_clone(v) : v;
            }

            """,
        ["__dsg_arrSet"] = """
            export function __dsg_arrSet(arr, idx, val, cloneStruct) {
              const i = __dsg_arrCheckIdx(arr, idx);
              if (arr.$isRefArray && val !== null && val !== undefined && arr.$elemType !== "System.Object") {
                if (__dsg_isInst(val, arr.$elemType) === null) __dsg_throw("System.ArrayTypeMismatchException", "Attempted to access an element as a type incompatible with the array.");
              }
              arr[i] = cloneStruct ? __dsg_clone(val) : val;
            }

            """,
        ["__dsg_arrElemRef"] = """
            export function __dsg_arrElemRef(arr, idx, cloneStruct) {
              const i = __dsg_arrCheckIdx(arr, idx);
              return __dsg_ref(
                () => arr[i],
                v => { __dsg_arrSet(arr, i, v, cloneStruct); }
              );
            }

            """,
    };

    /// <summary>Transitive dependencies between built-in helpers.</summary>
    private static readonly Dictionary<string, string[]> Dependencies = new(StringComparer.Ordinal)
    {
        ["__dsg_throw"] = ["__dsg_newEx"],
        ["__dsg_exMessage"] = ["__dsg_nullCheck"],
        ["__dsg_exInner"] = ["__dsg_nullCheck"],
        ["__dsg_nullCheck"] = ["__dsg_throw"],
        ["__dsg_i32Div"] = ["__dsg_throw"],
        ["__dsg_i32Rem"] = ["__dsg_throw"],
        ["__dsg_u32Div"] = ["__dsg_throw"],
        ["__dsg_u32Rem"] = ["__dsg_throw"],
        ["__dsg_i64Div"] = ["__dsg_throw"],
        ["__dsg_i64Rem"] = ["__dsg_throw"],
        ["__dsg_u64Div"] = ["__dsg_throw"],
        ["__dsg_u64Rem"] = ["__dsg_throw"],
        ["__dsg_i32AddOvf"] = ["__dsg_throw"],
        ["__dsg_u32AddOvf"] = ["__dsg_throw"],
        ["__dsg_i32SubOvf"] = ["__dsg_throw"],
        ["__dsg_u32SubOvf"] = ["__dsg_throw"],
        ["__dsg_i32MulOvf"] = ["__dsg_throw"],
        ["__dsg_u32MulOvf"] = ["__dsg_throw"],
        ["__dsg_i64AddOvf"] = ["__dsg_throw"],
        ["__dsg_u64AddOvf"] = ["__dsg_throw"],
        ["__dsg_i64SubOvf"] = ["__dsg_throw"],
        ["__dsg_u64SubOvf"] = ["__dsg_throw"],
        ["__dsg_i64MulOvf"] = ["__dsg_throw"],
        ["__dsg_u64MulOvf"] = ["__dsg_throw"],
        ["__dsg_convOvf"] = ["__dsg_throw"],
        ["__dsg_unboxAny"] = ["__dsg_throw"],
        ["__dsg_castClass"] = ["__dsg_isInst", "__dsg_throw"],
        ["__dsg_delCombine"] = ["__dsg_delBuildList"],
        ["__dsg_delRemove"] = ["__dsg_delBuildList"],
        ["__dsg_taskCompleted"] = ["__dsg_taskNew", "__dsg_taskResolve"],
        ["__dsg_taskFromResult"] = ["__dsg_taskNew", "__dsg_taskResolve"],
        ["__dsg_taskDelay"] = ["__dsg_taskNew", "__dsg_taskResolve"],
        ["__dsg_asyncCreate"] = ["__dsg_taskNew"],
        ["__dsg_asyncSetResult"] = ["__dsg_taskResolve"],
        ["__dsg_asyncSetException"] = ["__dsg_taskReject"],
        ["__dsg_getAwaiter"] = ["__dsg_throw", "__dsg_taskNew", "__dsg_taskResolve", "__dsg_taskReject"],
        ["__dsg_awaiterGetResult"] = ["__dsg_throw"],
        ["__dsg_newArr"] = ["__dsg_throw"],
        ["__dsg_arrLen"] = ["__dsg_nullCheck"],
        ["__dsg_arrCheckIdx"] = ["__dsg_nullCheck", "__dsg_throw"],
        ["__dsg_arrGet"] = ["__dsg_arrCheckIdx", "__dsg_clone"],
        ["__dsg_arrSet"] = ["__dsg_arrCheckIdx", "__dsg_isInst", "__dsg_throw", "__dsg_clone"],
        ["__dsg_arrElemRef"] = ["__dsg_arrCheckIdx", "__dsg_ref", "__dsg_arrSet"],
    };

    public static bool IsHelper(string name) => Definitions.ContainsKey(name);

    public static IEnumerable<string> ExpandWithDependencies(IEnumerable<string> requested)
    {
        var all = new SortedSet<string>(StringComparer.Ordinal);
        var queue = new Queue<string>(requested);
        while (queue.Count > 0)
        {
            var name = queue.Dequeue();
            if (!all.Add(name)) continue;
            if (!Dependencies.TryGetValue(name, out var deps)) continue;
            foreach (var dep in deps) queue.Enqueue(dep);
        }
        return all;
    }

    public static string CodeOf(string name) => Definitions[name];
}
