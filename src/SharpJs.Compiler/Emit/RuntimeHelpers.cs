namespace SharpJs.Compiler.Emit;

/// <summary>
/// Built-in runtime helpers emitted on demand into <c>runtime.mjs</c> (only helpers referenced by the compiled
/// modules are included, keeping minimal outputs like <c>Greetings</c> tiny and byte-stable).
/// </summary>
public static class RuntimeHelpers
{
    private static readonly Dictionary<string, string> Definitions = new(StringComparer.Ordinal)
    {
        ["__sjs_throw"] = """
            export function __sjs_throw(typeName, message, inner) {
              const err = __sjs_newEx(typeName, message, inner);
              throw err;
            }

            """,
        ["__sjs_newEx"] = """
            export function __sjs_newEx(typeName, message, inner) {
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
        ["__sjs_exMessage"] = """
            export function __sjs_exMessage(ex) {
              __sjs_nullCheck(ex);
              return ex.message ?? "";
            }

            """,
        ["__sjs_exInner"] = """
            export function __sjs_exInner(ex) {
              __sjs_nullCheck(ex);
              return ex.cause === undefined ? null : ex.cause;
            }

            """,
        ["__sjs_nullCheck"] = """
            export function __sjs_nullCheck(v) {
              if (v === null || v === undefined) __sjs_throw("System.NullReferenceException", "Object reference not set to an instance of an object.");
              return v;
            }

            """,
        ["__sjs_i32Div"] = """
            export function __sjs_i32Div(a, b) {
              a |= 0; b |= 0;
              if (b === 0) __sjs_throw("System.DivideByZeroException", "Attempted to divide by zero.");
              if (a === -2147483648 && b === -1) __sjs_throw("System.OverflowException", "Arithmetic operation resulted in an overflow.");
              return Math.trunc(a / b) | 0;
            }

            """,
        ["__sjs_i32Rem"] = """
            export function __sjs_i32Rem(a, b) {
              a |= 0; b |= 0;
              if (b === 0) __sjs_throw("System.DivideByZeroException", "Attempted to divide by zero.");
              if (a === -2147483648 && b === -1) __sjs_throw("System.OverflowException", "Arithmetic operation resulted in an overflow.");
              return (a % b) | 0;
            }

            """,
        ["__sjs_u32Div"] = """
            export function __sjs_u32Div(a, b) {
              const x = a >>> 0, y = b >>> 0;
              if (y === 0) __sjs_throw("System.DivideByZeroException", "Attempted to divide by zero.");
              return Math.trunc(x / y) | 0;
            }

            """,
        ["__sjs_u32Rem"] = """
            export function __sjs_u32Rem(a, b) {
              const x = a >>> 0, y = b >>> 0;
              if (y === 0) __sjs_throw("System.DivideByZeroException", "Attempted to divide by zero.");
              return (x % y) | 0;
            }

            """,
        ["__sjs_i64Div"] = """
            export function __sjs_i64Div(a, b) {
              a = BigInt.asIntN(64, a); b = BigInt.asIntN(64, b);
              if (b === 0n) __sjs_throw("System.DivideByZeroException", "Attempted to divide by zero.");
              if (a === -9223372036854775808n && b === -1n) __sjs_throw("System.OverflowException", "Arithmetic operation resulted in an overflow.");
              return BigInt.asIntN(64, a / b);
            }

            """,
        ["__sjs_i64Rem"] = """
            export function __sjs_i64Rem(a, b) {
              a = BigInt.asIntN(64, a); b = BigInt.asIntN(64, b);
              if (b === 0n) __sjs_throw("System.DivideByZeroException", "Attempted to divide by zero.");
              if (a === -9223372036854775808n && b === -1n) __sjs_throw("System.OverflowException", "Arithmetic operation resulted in an overflow.");
              return BigInt.asIntN(64, a % b);
            }

            """,
        ["__sjs_u64Div"] = """
            export function __sjs_u64Div(a, b) {
              const x = BigInt.asUintN(64, a), y = BigInt.asUintN(64, b);
              if (y === 0n) __sjs_throw("System.DivideByZeroException", "Attempted to divide by zero.");
              return BigInt.asIntN(64, x / y);
            }

            """,
        ["__sjs_u64Rem"] = """
            export function __sjs_u64Rem(a, b) {
              const x = BigInt.asUintN(64, a), y = BigInt.asUintN(64, b);
              if (y === 0n) __sjs_throw("System.DivideByZeroException", "Attempted to divide by zero.");
              return BigInt.asIntN(64, x % y);
            }

            """,
        ["__sjs_i32AddOvf"] = """
            export function __sjs_i32AddOvf(a, b) {
              const r = (a | 0) + (b | 0);
              if (r < -2147483648 || r > 2147483647) __sjs_throw("System.OverflowException", "Arithmetic operation resulted in an overflow.");
              return r | 0;
            }

            """,
        ["__sjs_u32AddOvf"] = """
            export function __sjs_u32AddOvf(a, b) {
              const r = (a >>> 0) + (b >>> 0);
              if (r > 4294967295) __sjs_throw("System.OverflowException", "Arithmetic operation resulted in an overflow.");
              return r | 0;
            }

            """,
        ["__sjs_i32SubOvf"] = """
            export function __sjs_i32SubOvf(a, b) {
              const r = (a | 0) - (b | 0);
              if (r < -2147483648 || r > 2147483647) __sjs_throw("System.OverflowException", "Arithmetic operation resulted in an overflow.");
              return r | 0;
            }

            """,
        ["__sjs_u32SubOvf"] = """
            export function __sjs_u32SubOvf(a, b) {
              const r = (a >>> 0) - (b >>> 0);
              if (r < 0) __sjs_throw("System.OverflowException", "Arithmetic operation resulted in an overflow.");
              return r | 0;
            }

            """,
        ["__sjs_i32MulOvf"] = """
            export function __sjs_i32MulOvf(a, b) {
              const r = (a | 0) * (b | 0);
              if (r < -2147483648 || r > 2147483647) __sjs_throw("System.OverflowException", "Arithmetic operation resulted in an overflow.");
              return r | 0;
            }

            """,
        ["__sjs_u32MulOvf"] = """
            export function __sjs_u32MulOvf(a, b) {
              const r = BigInt(a >>> 0) * BigInt(b >>> 0);
              if (r > 4294967295n) __sjs_throw("System.OverflowException", "Arithmetic operation resulted in an overflow.");
              return Number(r) | 0;
            }

            """,
        ["__sjs_i64AddOvf"] = """
            export function __sjs_i64AddOvf(a, b) {
              const r = BigInt.asIntN(64, a) + BigInt.asIntN(64, b);
              if (r < -9223372036854775808n || r > 9223372036854775807n) __sjs_throw("System.OverflowException", "Arithmetic operation resulted in an overflow.");
              return r;
            }

            """,
        ["__sjs_u64AddOvf"] = """
            export function __sjs_u64AddOvf(a, b) {
              const r = BigInt.asUintN(64, a) + BigInt.asUintN(64, b);
              if (r > 18446744073709551615n) __sjs_throw("System.OverflowException", "Arithmetic operation resulted in an overflow.");
              return BigInt.asIntN(64, r);
            }

            """,
        ["__sjs_i64SubOvf"] = """
            export function __sjs_i64SubOvf(a, b) {
              const r = BigInt.asIntN(64, a) - BigInt.asIntN(64, b);
              if (r < -9223372036854775808n || r > 9223372036854775807n) __sjs_throw("System.OverflowException", "Arithmetic operation resulted in an overflow.");
              return r;
            }

            """,
        ["__sjs_u64SubOvf"] = """
            export function __sjs_u64SubOvf(a, b) {
              const r = BigInt.asUintN(64, a) - BigInt.asUintN(64, b);
              if (r < 0n) __sjs_throw("System.OverflowException", "Arithmetic operation resulted in an overflow.");
              return BigInt.asIntN(64, r);
            }

            """,
        ["__sjs_i64MulOvf"] = """
            export function __sjs_i64MulOvf(a, b) {
              const r = BigInt.asIntN(64, a) * BigInt.asIntN(64, b);
              if (r < -9223372036854775808n || r > 9223372036854775807n) __sjs_throw("System.OverflowException", "Arithmetic operation resulted in an overflow.");
              return r;
            }

            """,
        ["__sjs_u64MulOvf"] = """
            export function __sjs_u64MulOvf(a, b) {
              const r = BigInt.asUintN(64, a) * BigInt.asUintN(64, b);
              if (r > 18446744073709551615n) __sjs_throw("System.OverflowException", "Arithmetic operation resulted in an overflow.");
              return BigInt.asIntN(64, r);
            }

            """,
        ["__sjs_floatToI64"] = """
            export function __sjs_floatToI64(x) {
              if (!Number.isFinite(x)) return -9223372036854775808n;
              const t = Math.trunc(x);
              if (t < -9223372036854775808 || t >= 9223372036854775808) return -9223372036854775808n;
              return BigInt.asIntN(64, BigInt(t));
            }

            """,
        ["__sjs_floatToU64"] = """
            export function __sjs_floatToU64(x) {
              if (!Number.isFinite(x) || x <= -1) return 0n;
              const t = Math.trunc(x);
              if (t < 0) return 0n;
              if (t >= 18446744073709551616) return 0n;
              return BigInt.asIntN(64, BigInt.asUintN(64, BigInt(t)));
            }

            """,
        ["__sjs_floatToI32"] = """
            export function __sjs_floatToI32(x) {
              if (!Number.isFinite(x)) return 0;
              return Math.trunc(x) | 0;
            }

            """,
        ["__sjs_convOvf"] = """
            export function __sjs_convOvf(val, min, max, isBigInt) {
              if (isBigInt) {
                if (typeof val === "number") {
                  if (!Number.isFinite(val)) __sjs_throw("System.OverflowException", "Arithmetic operation resulted in an overflow.");
                  const t = Math.trunc(val);
                  if (t === 0) return 0n;
                  const bi = BigInt(t);
                  if (bi < min || bi > max) __sjs_throw("System.OverflowException", "Arithmetic operation resulted in an overflow.");
                  return BigInt.asIntN(64, bi);
                }
                if (val < min || val > max) __sjs_throw("System.OverflowException", "Arithmetic operation resulted in an overflow.");
                return BigInt.asIntN(64, val);
              }
              if (typeof val === "bigint") {
                if (val < BigInt(min) || val > BigInt(max)) __sjs_throw("System.OverflowException", "Arithmetic operation resulted in an overflow.");
                return Number(val) | 0;
              }
              if (!Number.isFinite(val)) __sjs_throw("System.OverflowException", "Arithmetic operation resulted in an overflow.");
              const t = Math.trunc(val);
              if (t < min || t > max) __sjs_throw("System.OverflowException", "Arithmetic operation resulted in an overflow.");
              return t | 0;
            }

            """,
        ["__sjs_box"] = """
            export function __sjs_box(typeName, value, isValueType) {
              if (!isValueType) return value;
              if (value && typeof value === "object" && value.$clone) return { $type: typeName, value: value.$clone() };
              return { $type: typeName, value };
            }

            """,
        ["__sjs_unboxAny"] = """
            export function __sjs_unboxAny(obj, typeName, isValueType) {
              if (isValueType) {
                if (obj === null || obj === undefined) __sjs_throw("System.NullReferenceException", "Object reference not set to an instance of an object.");
                if (typeof obj !== "object" || obj.$type !== typeName) __sjs_throw("System.InvalidCastException", "Specified cast is not valid.");
                const v = obj.value;
                return v && typeof v === "object" && v.$clone ? v.$clone() : v;
              }
              if (obj === null || obj === undefined) return null;
              if (obj.$types && obj.$types.includes(typeName)) return obj;
              if (obj.$type === typeName) return obj;
              __sjs_throw("System.InvalidCastException", "Specified cast is not valid.");
            }

            """,
        ["__sjs_isInst"] = """
            export function __sjs_isInst(obj, typeName) {
              if (obj === null || obj === undefined) return null;
              if (typeof obj === "string") return (typeName === "System.String" || typeName === "System.Object") ? obj : null;
              if (typeof obj.$status === "string" && typeName.startsWith("System.Threading.Tasks.Task")) return obj;
              if (obj.$types && obj.$types.includes(typeName)) return obj;
              if (obj.$type === typeName) return obj;
              return null;
            }

            """,
        ["__sjs_castClass"] = """
            export function __sjs_castClass(obj, typeName) {
              if (obj === null || obj === undefined) return null;
              if (__sjs_isInst(obj, typeName) !== null) return obj;
              __sjs_throw("System.InvalidCastException", "Specified cast is not valid.");
            }

            """,
        ["__sjs_clone"] = """
            export function __sjs_clone(v) {
              return v && typeof v === "object" && v.$clone ? v.$clone() : v;
            }

            """,
        ["__sjs_ref"] = """
            export function __sjs_ref(get, set) {
              return { $isRef: true, get, set };
            }

            """,
        ["__sjs_delCreate"] = """
            export function __sjs_delCreate(target, fn, key, typeTag) {
              const entry = { target, fn, key };
              const inv = (...args) => fn(target, ...args);
              inv.$invList = [entry];
              inv.$type = typeTag;
              inv.$types = [typeTag, "System.MulticastDelegate", "System.Delegate", "System.Object"];
              return inv;
            }

            """,
        ["__sjs_delBuildList"] = """
            export function __sjs_delBuildList(list, typeTag) {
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
        ["__sjs_delCombine"] = """
            export function __sjs_delCombine(a, b) {
              if (a === null || a === undefined) return b ?? null;
              if (b === null || b === undefined) return a;
              const tag = a.$type || b.$type || "System.Delegate";
              return __sjs_delBuildList([...a.$invList, ...b.$invList], tag);
            }

            """,
        ["__sjs_delRemove"] = """
            export function __sjs_delRemove(source, value) {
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
                if (ok) return __sjs_delBuildList([...s.slice(0, i), ...s.slice(i + v.length)], tag);
              }
              return source;
            }

            """,
        ["__sjs_taskNew"] = """
            export function __sjs_taskNew() {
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
        ["__sjs_taskResolve"] = """
            export function __sjs_taskResolve(task, value) {
              if (task.$settled) return;
              task.$settled = true;
              task.$status = "fulfilled";
              task.$result = value;
              task.$resolve(value);
            }

            """,
        ["__sjs_taskReject"] = """
            export function __sjs_taskReject(task, error) {
              if (task.$settled) return;
              task.$settled = true;
              task.$status = "rejected";
              task.$error = error;
              task.$reject(error);
            }

            """,
        ["__sjs_taskCompleted"] = """
            export function __sjs_taskCompleted() {
              const t = __sjs_taskNew();
              __sjs_taskResolve(t, undefined);
              return t;
            }

            """,
        ["__sjs_taskFromResult"] = """
            export function __sjs_taskFromResult(value) {
              const t = __sjs_taskNew();
              __sjs_taskResolve(t, value);
              return t;
            }

            """,
        ["__sjs_taskDelay"] = """
            export function __sjs_taskDelay(ms) {
              const t = __sjs_taskNew();
              setTimeout(() => __sjs_taskResolve(t, undefined), Math.max(0, ms | 0));
              return t;
            }

            """,
        ["__sjs_yield"] = """
            export function __sjs_yield() {
              return { $isYield: true };
            }

            """,
        ["__sjs_asyncCreate"] = """
            export function __sjs_asyncCreate() {
              return { $task: __sjs_taskNew() };
            }

            """,
        ["__sjs_asyncStart"] = """
            export function __sjs_asyncStart(builder, sm) {
              const s = sm && sm.$isRef ? sm.get() : sm;
              s.MoveNext__();
            }

            """,
        ["__sjs_asyncGetTask"] = """
            export function __sjs_asyncGetTask(builder) {
              const b = builder && builder.$isRef ? builder.get() : builder;
              return b.$task;
            }

            """,
        ["__sjs_asyncSetResult"] = """
            export function __sjs_asyncSetResult(builder, value) {
              const b = builder && builder.$isRef ? builder.get() : builder;
              __sjs_taskResolve(b.$task, value);
            }

            """,
        ["__sjs_asyncSetException"] = """
            export function __sjs_asyncSetException(builder, error) {
              const b = builder && builder.$isRef ? builder.get() : builder;
              __sjs_taskReject(b.$task, error);
            }

            """,
        ["__sjs_asyncAwait"] = """
            export function __sjs_asyncAwait(builder, awaiter, sm) {
              const aw = awaiter && awaiter.$isRef ? awaiter.get() : awaiter;
              const s = sm && sm.$isRef ? sm.get() : sm;
              if (aw.$isYield) {
                queueMicrotask(() => s.MoveNext__());
                return;
              }
              const resume = () => s.MoveNext__();
              Promise.resolve(aw.$task).then(resume, resume);
            }

            """,
        ["__sjs_getAwaiter"] = """
            export function __sjs_getAwaiter(task) {
              const t = task && task.$isRef ? task.get() : task;
              if (t === null || t === undefined) __sjs_throw("System.NullReferenceException", "Object reference not set to an instance of an object.");
              if (t.$isYield) return t;
              if (typeof t.$status === "string") return { $task: t };
              const wrapper = __sjs_taskNew();
              Promise.resolve(t).then(
                v => __sjs_taskResolve(wrapper, v),
                e => __sjs_taskReject(wrapper, e)
              );
              return { $task: wrapper };
            }

            """,
        ["__sjs_awaiterIsCompleted"] = """
            export function __sjs_awaiterIsCompleted(awaiter) {
              const a = awaiter && awaiter.$isRef ? awaiter.get() : awaiter;
              if (a.$isYield) return false;
              return a.$task.$status !== "pending";
            }

            """,
        ["__sjs_awaiterGetResult"] = """
            export function __sjs_awaiterGetResult(awaiter) {
              const a = awaiter && awaiter.$isRef ? awaiter.get() : awaiter;
              if (a.$isYield) return undefined;
              const t = a.$task;
              if (t.$status === "rejected") throw t.$error;
              if (t.$status === "fulfilled") return t.$result;
              __sjs_throw("System.InvalidOperationException", "Task is not yet completed (blocking-over-async is not supported).");
            }

            """,
        ["__sjs_newArr"] = """
            export function __sjs_newArr(ctor, len, elemTag, structFactory) {
              const n = len | 0;
              if (n < 0) __sjs_throw("System.OverflowException", "Arithmetic operation resulted in an overflow.");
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
        ["__sjs_arrLen"] = """
            export function __sjs_arrLen(arr) {
              return BigInt(__sjs_nullCheck(arr).length >>> 0);
            }

            """,
        ["__sjs_arrCheckIdx"] = """
            export function __sjs_arrCheckIdx(arr, idx) {
              __sjs_nullCheck(arr);
              const i = Number(idx);
              if (!Number.isInteger(i) || i < 0 || i >= arr.length) __sjs_throw("System.IndexOutOfRangeException", "Index was outside the bounds of the array.");
              return i;
            }

            """,
        ["__sjs_arrGet"] = """
            export function __sjs_arrGet(arr, idx, cloneStruct) {
              const i = __sjs_arrCheckIdx(arr, idx);
              const v = arr[i];
              return cloneStruct ? __sjs_clone(v) : v;
            }

            """,
        ["__sjs_arrSet"] = """
            export function __sjs_arrSet(arr, idx, val, cloneStruct) {
              const i = __sjs_arrCheckIdx(arr, idx);
              if (arr.$isRefArray && val !== null && val !== undefined && arr.$elemType !== "System.Object") {
                if (__sjs_isInst(val, arr.$elemType) === null) __sjs_throw("System.ArrayTypeMismatchException", "Attempted to access an element as a type incompatible with the array.");
              }
              arr[i] = cloneStruct ? __sjs_clone(val) : val;
            }

            """,
        ["__sjs_arrElemRef"] = """
            export function __sjs_arrElemRef(arr, idx, cloneStruct) {
              const i = __sjs_arrCheckIdx(arr, idx);
              return __sjs_ref(
                () => arr[i],
                v => { __sjs_arrSet(arr, i, v, cloneStruct); }
              );
            }

            """,
        ["__sjs_taskWhenAll"] = """
            export function __sjs_taskWhenAll(tasks) {
              __sjs_nullCheck(tasks);
              const t = __sjs_taskNew();
              Promise.all(tasks).then(
                results => __sjs_taskResolve(t, results),
                err => __sjs_taskReject(t, err)
              );
              return t;
            }

            """,
        ["__sjs_decStr"] = """
            export function __sjs_decStr(d) {
              const x = d && d.$isRef ? d.get() : d;
              const neg = x.v < 0n;
              const digits = (neg ? -x.v : x.v).toString();
              if (x.s === 0) return (neg ? "-" : "") + digits;
              if (digits.length <= x.s) return (neg ? "-" : "") + "0." + "0".repeat(x.s - digits.length) + digits;
              const split = digits.length - x.s;
              return (neg ? "-" : "") + digits.slice(0, split) + "." + digits.slice(split);
            }

            """,
        ["__sjs_decMake"] = """
            const __SJS_DEC_MAX = 79228162514264337593543950335n;
            const __SJS_DEC_PROTO = { toString() { return __sjs_decStr(this); } };
            function __sjs_decRoundDrop(v, drop) {
              if (drop <= 0) return v;
              const neg = v < 0n;
              const abs = neg ? -v : v;
              const div = 10n ** BigInt(drop);
              let q = abs / div;
              const r = abs % div;
              const half = div / 2n;
              if (r > half || (r === half && (q & 1n) === 1n)) q += 1n;
              return neg ? -q : q;
            }
            export function __sjs_decMake(v, s) {
              let val = BigInt(v);
              let scale = s | 0;
              if (scale > 28) {
                val = __sjs_decRoundDrop(val, scale - 28);
                scale = 28;
              }
              while (scale > 0 && (val < -__SJS_DEC_MAX || val > __SJS_DEC_MAX)) {
                val = __sjs_decRoundDrop(val, 1);
                scale -= 1;
              }
              if (val < -__SJS_DEC_MAX || val > __SJS_DEC_MAX)
                __sjs_throw("System.OverflowException", "Value was either too large or too small for a Decimal.");
              if (val === 0n && scale < 0) scale = 0;
              const o = Object.create(__SJS_DEC_PROTO);
              o.$type = "System.Decimal";
              o.v = val;
              o.s = scale;
              return o;
            }

            """,
        ["__sjs_decFromParts"] = """
            export function __sjs_decFromParts(lo, mid, hi, isNeg, scale) {
              const mag = (BigInt(hi >>> 0) << 64n) | (BigInt(mid >>> 0) << 32n) | BigInt(lo >>> 0);
              return __sjs_decMake(isNeg ? -mag : mag, scale & 255);
            }

            """,
        ["__sjs_decFromInt"] = """
            export function __sjs_decFromInt(x) {
              return __sjs_decMake(BigInt(x), 0);
            }

            """,
        ["__sjs_decAdd"] = """
            export function __sjs_decAdd(a, b) {
              const s = a.s >= b.s ? a.s : b.s;
              const av = a.v * (10n ** BigInt(s - a.s));
              const bv = b.v * (10n ** BigInt(s - b.s));
              return __sjs_decMake(av + bv, s);
            }

            """,
        ["__sjs_decSub"] = """
            export function __sjs_decSub(a, b) {
              const s = a.s >= b.s ? a.s : b.s;
              const av = a.v * (10n ** BigInt(s - a.s));
              const bv = b.v * (10n ** BigInt(s - b.s));
              return __sjs_decMake(av - bv, s);
            }

            """,
        ["__sjs_decMul"] = """
            export function __sjs_decMul(a, b) {
              return __sjs_decMake(a.v * b.v, a.s + b.s);
            }

            """,
        ["__sjs_decDiv"] = """
            export function __sjs_decDiv(a, b) {
              if (b.v === 0n) __sjs_throw("System.DivideByZeroException", "Attempted to divide by zero.");
              if (a.v === 0n) return __sjs_decMake(0n, 0);
              const neg = (a.v < 0n) !== (b.v < 0n);
              const absA = a.v < 0n ? -a.v : a.v;
              const absB = b.v < 0n ? -b.v : b.v;
              let s = 28;
              const shift = s + b.s - a.s;
              let q, r;
              if (shift >= 0) {
                const num = absA * (10n ** BigInt(shift));
                q = num / absB;
                r = num % absB;
              } else {
                const den = absB * (10n ** BigInt(-shift));
                q = absA / den;
                r = absA % den;
              }
              const r2 = r * 2n;
              if (r2 > absB || (r2 === absB && (q & 1n) === 1n)) q += 1n;
              while (s > 0 && q > __SJS_DEC_MAX) {
                q = __sjs_decRoundDrop(neg ? -q : q, 1);
                if (q < 0n) q = -q;
                s -= 1;
              }
              if (q > __SJS_DEC_MAX)
                __sjs_throw("System.OverflowException", "Value was either too large or too small for a Decimal.");
              while (s > 0 && q % 10n === 0n) {
                q /= 10n;
                s -= 1;
              }
              return __sjs_decMake(neg ? -q : q, s);
            }

            """,
        ["__sjs_decNeg"] = """
            export function __sjs_decNeg(a) {
              return __sjs_decMake(-a.v, a.s);
            }

            """,
        ["__sjs_decCmp"] = """
            export function __sjs_decCmp(a, b) {
              const s = a.s >= b.s ? a.s : b.s;
              const av = a.v * (10n ** BigInt(s - a.s));
              const bv = b.v * (10n ** BigInt(s - b.s));
              return av < bv ? -1 : (av > bv ? 1 : 0);
            }

            """,
        ["__sjs_decEq"] = """
            export function __sjs_decEq(a, b) {
              return __sjs_decCmp(a, b) === 0;
            }

            """,
        ["__sjs_decNe"] = """
            export function __sjs_decNe(a, b) {
              return __sjs_decCmp(a, b) !== 0;
            }

            """,
        ["__sjs_decLt"] = """
            export function __sjs_decLt(a, b) {
              return __sjs_decCmp(a, b) < 0;
            }

            """,
        ["__sjs_decGt"] = """
            export function __sjs_decGt(a, b) {
              return __sjs_decCmp(a, b) > 0;
            }

            """,
        ["__sjs_decLe"] = """
            export function __sjs_decLe(a, b) {
              return __sjs_decCmp(a, b) <= 0;
            }

            """,
        ["__sjs_decGe"] = """
            export function __sjs_decGe(a, b) {
              return __sjs_decCmp(a, b) >= 0;
            }

            """,
        ["__sjs_decFromU32"] = """
            export function __sjs_decFromU32(x) {
              return __sjs_decMake(BigInt(x >>> 0), 0);
            }

            """,
        ["__sjs_decFromU64"] = """
            export function __sjs_decFromU64(x) {
              return __sjs_decMake(BigInt.asUintN(64, x), 0);
            }

            """,
        ["__sjs_valueTaskFromResult"] = """
            export function __sjs_valueTaskFromResult(value) {
              return __sjs_taskFromResult(value);
            }

            """,
        ["__sjs_configureAwait"] = """
            export function __sjs_configureAwait(task, _continueOnCapturedContext) {
              return task;
            }

            """,
        ["__sjs_valueTaskWrap"] = """
            export function __sjs_valueTaskWrap(value) {
              if (value && typeof value.$status === "string") return value;
              return __sjs_taskFromResult(value);
            }

            """,
        ["__sjs_inlineArrNew"] = """
            export function __sjs_inlineArrNew() {
              return [];
            }

            """,
        ["__sjs_inlineArrElemRef"] = """
            export function __sjs_inlineArrElemRef(buf, idx) {
              const arr = buf && buf.$isRef ? buf.get() : buf;
              const i = idx | 0;
              return __sjs_ref(() => arr[i], v => { arr[i] = v; });
            }

            """,
        ["__sjs_inlineArrAsReadOnlySpan"] = """
            export function __sjs_inlineArrAsReadOnlySpan(buf, len) {
              const arr = buf && buf.$isRef ? buf.get() : buf;
              return __sjs_spanFromSlice(arr, 0, len | 0);
            }

            """,
        ["__sjs_spanEmpty"] = """
            export function __sjs_spanEmpty() {
              return { $type: "System.ReadOnlySpan", $arr: [], $start: 0, $len: 0 };
            }

            """,
        ["__sjs_spanFromArray"] = """
            export function __sjs_spanFromArray(arr) {
              if (arr === null || arr === undefined) return __sjs_spanEmpty();
              return { $type: "System.ReadOnlySpan", $arr: arr, $start: 0, $len: arr.length | 0 };
            }

            """,
        ["__sjs_spanFromSlice"] = """
            export function __sjs_spanFromSlice(arr, start, length) {
              if (arr === null || arr === undefined) {
                if ((start | 0) !== 0 || (length | 0) !== 0) __sjs_throw("System.ArgumentOutOfRangeException", "start");
                return __sjs_spanEmpty();
              }
              const st = start | 0, len = length | 0;
              if (st < 0 || len < 0 || st + len > arr.length) __sjs_throw("System.ArgumentOutOfRangeException", "length");
              return { $type: "System.ReadOnlySpan", $arr: arr, $start: st, $len: len };
            }

            """,
        ["__sjs_spanLen"] = """
            export function __sjs_spanLen(span) {
              const s = span && span.$isRef ? span.get() : span;
              return s ? (s.$len | 0) : 0;
            }

            """,
        ["__sjs_spanIsEmpty"] = """
            export function __sjs_spanIsEmpty(span) {
              const s = span && span.$isRef ? span.get() : span;
              return !s || s.$len === 0;
            }

            """,
        ["__sjs_spanSlice1"] = """
            export function __sjs_spanSlice1(span, start) {
              const s = span && span.$isRef ? span.get() : span;
              const st = start | 0;
              if (!s || st < 0 || st > s.$len) __sjs_throw("System.ArgumentOutOfRangeException", "start");
              const r = { $type: "System.ReadOnlySpan", $arr: s.$arr, $start: s.$start + st, $len: s.$len - st };
              if (s.$str) r.$str = true;
              return r;
            }

            """,
        ["__sjs_spanSlice2"] = """
            export function __sjs_spanSlice2(span, start, length) {
              const s = span && span.$isRef ? span.get() : span;
              const st = start | 0, len = length | 0;
              if (!s || st < 0 || len < 0 || st + len > s.$len) __sjs_throw("System.ArgumentOutOfRangeException", "length");
              const r = { $type: "System.ReadOnlySpan", $arr: s.$arr, $start: s.$start + st, $len: len };
              if (s.$str) r.$str = true;
              return r;
            }

            """,
        ["__sjs_spanItemRef"] = """
            export function __sjs_spanItemRef(span, index) {
              const s = span && span.$isRef ? span.get() : span;
              const i = index | 0;
              if (!s || i < 0 || i >= s.$len) __sjs_throw("System.IndexOutOfRangeException", "Index was outside the bounds of the array.");
              const pos = s.$start + i;
              if (s.$str) return __sjs_ref(() => s.$arr.charCodeAt(pos), () => { __sjs_throw("System.NotSupportedException", "ReadOnlySpan<char> is read-only."); });
              return __sjs_ref(() => s.$arr[pos], v => { s.$arr[pos] = v; });
            }

            """,
        ["__sjs_spanToArray"] = """
            export function __sjs_spanToArray(span) {
              const s = span && span.$isRef ? span.get() : span;
              if (!s || s.$len === 0) return [];
              if (s.$str) {
                const a = new Uint16Array(s.$len);
                for (let i = 0; i < s.$len; i++) a[i] = s.$arr.charCodeAt(s.$start + i);
                a.$type = "System.Char[]";
                return a;
              }
              return s.$arr.$elemIsStruct ? s.$arr.slice(s.$start, s.$start + s.$len).map(__sjs_clone) : s.$arr.slice(s.$start, s.$start + s.$len);
            }

            """,
        ["__sjs_strAsSpan"] = """
            export function __sjs_strAsSpan(str) {
              if (str === null || str === undefined) return __sjs_spanEmpty();
              return { $type: "System.ReadOnlySpan", $arr: str, $start: 0, $len: str.length | 0, $str: true };
            }

            """,
        ["__sjs_strAsSpan1"] = """
            export function __sjs_strAsSpan1(str, start) {
              const st = start | 0;
              if (str === null || str === undefined) {
                if (st !== 0) __sjs_throw("System.ArgumentOutOfRangeException", "start");
                return __sjs_spanEmpty();
              }
              if (st < 0 || st > str.length) __sjs_throw("System.ArgumentOutOfRangeException", "start");
              return { $type: "System.ReadOnlySpan", $arr: str, $start: st, $len: (str.length - st) | 0, $str: true };
            }

            """,
        ["__sjs_strAsSpan2"] = """
            export function __sjs_strAsSpan2(str, start, length) {
              const st = start | 0, len = length | 0;
              if (str === null || str === undefined) {
                if (st !== 0 || len !== 0) __sjs_throw("System.ArgumentOutOfRangeException", "start");
                return __sjs_spanEmpty();
              }
              if (st < 0 || len < 0 || st + len > str.length) __sjs_throw("System.ArgumentOutOfRangeException", "length");
              return { $type: "System.ReadOnlySpan", $arr: str, $start: st, $len: len, $str: true };
            }

            """,
        ["__sjs_spanToString"] = """
            export function __sjs_spanToString(span) {
              const s = span && span.$isRef ? span.get() : span;
              if (!s || s.$len === 0) return "";
              if (s.$str) return s.$arr.slice(s.$start, s.$start + s.$len);
              let out = "";
              for (let i = 0; i < s.$len; i++) out += String.fromCharCode(s.$arr[s.$start + i] & 65535);
              return out;
            }

            """,
        ["__sjs_indexDefault"] = """
            export function __sjs_indexDefault() {
              return { $type: "System.Index", $val: 0, $fromEnd: false };
            }

            """,
        ["__sjs_indexEnd"] = """
            export function __sjs_indexEnd() {
              return { $type: "System.Index", $val: 0, $fromEnd: true };
            }

            """,
        ["__sjs_indexNew"] = """
            export function __sjs_indexNew(value, fromEnd) {
              const v = value | 0;
              if (v < 0) __sjs_throw("System.ArgumentOutOfRangeException", "value");
              return { $type: "System.Index", $val: v, $fromEnd: !!fromEnd };
            }

            """,
        ["__sjs_indexFromStart"] = """
            export function __sjs_indexFromStart(value) {
              const v = value | 0;
              if (v < 0) __sjs_throw("System.ArgumentOutOfRangeException", "value");
              return { $type: "System.Index", $val: v, $fromEnd: false };
            }

            """,
        ["__sjs_indexValue"] = """
            export function __sjs_indexValue(idx) {
              const x = idx && idx.$isRef ? idx.get() : idx;
              return x ? (x.$val | 0) : 0;
            }

            """,
        ["__sjs_indexIsFromEnd"] = """
            export function __sjs_indexIsFromEnd(idx) {
              const x = idx && idx.$isRef ? idx.get() : idx;
              return !!(x && x.$fromEnd);
            }

            """,
        ["__sjs_indexGetOffset"] = """
            export function __sjs_indexGetOffset(idx, length) {
              const x = idx && idx.$isRef ? idx.get() : idx;
              if (!x) return 0;
              const off = x.$fromEnd ? (length | 0) - x.$val : x.$val;
              return off | 0;
            }

            """,
        ["__sjs_rangeDefault"] = """
            export function __sjs_rangeDefault() {
              return { $type: "System.Range", $start: __sjs_indexDefault(), $end: __sjs_indexDefault() };
            }

            """,
        ["__sjs_rangeAll"] = """
            export function __sjs_rangeAll() {
              return { $type: "System.Range", $start: __sjs_indexDefault(), $end: __sjs_indexEnd() };
            }

            """,
        ["__sjs_rangeNew"] = """
            export function __sjs_rangeNew(start, end) {
              return { $type: "System.Range", $start: start, $end: end };
            }

            """,
        ["__sjs_rangeStart"] = """
            export function __sjs_rangeStart(range) {
              const r = range && range.$isRef ? range.get() : range;
              return r ? r.$start : __sjs_indexDefault();
            }

            """,
        ["__sjs_rangeEnd"] = """
            export function __sjs_rangeEnd(range) {
              const r = range && range.$isRef ? range.get() : range;
              return r ? r.$end : __sjs_indexDefault();
            }

            """,
        ["__sjs_getSubArray"] = """
            export function __sjs_getSubArray(arr, range) {
              if (arr === null || arr === undefined) __sjs_throw("System.ArgumentNullException", "array");
              const r = range && range.$isRef ? range.get() : range;
              const len = arr.length | 0;
              const s = __sjs_indexGetOffset(r.$start, len);
              const e = __sjs_indexGetOffset(r.$end, len);
              if (s < 0 || e < s || e > len) __sjs_throw("System.ArgumentOutOfRangeException", "length");
              const out = arr.$elemIsStruct ? arr.slice(s, e).map(__sjs_clone) : arr.slice(s, e);
              if (arr.$type) out.$type = arr.$type;
              if (arr.$isRefArray) { out.$isRefArray = true; out.$elemType = arr.$elemType; }
              if (arr.$elemIsStruct) out.$elemIsStruct = true;
              return out;
            }

            """,
        ["__sjs_decToI32"] = """
            export function __sjs_decToI32(d) {
              const t = d.v / (10n ** BigInt(d.s));
              if (t < -2147483648n || t > 2147483647n) __sjs_throw("System.OverflowException", "Value was either too large or too small for an Int32.");
              return Number(t) | 0;
            }

            """,
        ["__sjs_decToI64"] = """
            export function __sjs_decToI64(d) {
              const t = d.v / (10n ** BigInt(d.s));
              if (t < -9223372036854775808n || t > 9223372036854775807n) __sjs_throw("System.OverflowException", "Value was either too large or too small for an Int64.");
              return BigInt.asIntN(64, t);
            }

            """,
        ["__sjs_decToF64"] = """
            export function __sjs_decToF64(d) {
              return Number(__sjs_decStr(d));
            }

            """,
    };

    /// <summary>Transitive dependencies between built-in helpers.</summary>
    private static readonly Dictionary<string, string[]> Dependencies = new(StringComparer.Ordinal)
    {
        ["__sjs_throw"] = ["__sjs_newEx"],
        ["__sjs_exMessage"] = ["__sjs_nullCheck"],
        ["__sjs_exInner"] = ["__sjs_nullCheck"],
        ["__sjs_nullCheck"] = ["__sjs_throw"],
        ["__sjs_i32Div"] = ["__sjs_throw"],
        ["__sjs_i32Rem"] = ["__sjs_throw"],
        ["__sjs_u32Div"] = ["__sjs_throw"],
        ["__sjs_u32Rem"] = ["__sjs_throw"],
        ["__sjs_i64Div"] = ["__sjs_throw"],
        ["__sjs_i64Rem"] = ["__sjs_throw"],
        ["__sjs_u64Div"] = ["__sjs_throw"],
        ["__sjs_u64Rem"] = ["__sjs_throw"],
        ["__sjs_i32AddOvf"] = ["__sjs_throw"],
        ["__sjs_u32AddOvf"] = ["__sjs_throw"],
        ["__sjs_i32SubOvf"] = ["__sjs_throw"],
        ["__sjs_u32SubOvf"] = ["__sjs_throw"],
        ["__sjs_i32MulOvf"] = ["__sjs_throw"],
        ["__sjs_u32MulOvf"] = ["__sjs_throw"],
        ["__sjs_i64AddOvf"] = ["__sjs_throw"],
        ["__sjs_u64AddOvf"] = ["__sjs_throw"],
        ["__sjs_i64SubOvf"] = ["__sjs_throw"],
        ["__sjs_u64SubOvf"] = ["__sjs_throw"],
        ["__sjs_i64MulOvf"] = ["__sjs_throw"],
        ["__sjs_u64MulOvf"] = ["__sjs_throw"],
        ["__sjs_convOvf"] = ["__sjs_throw"],
        ["__sjs_unboxAny"] = ["__sjs_throw"],
        ["__sjs_castClass"] = ["__sjs_isInst", "__sjs_throw"],
        ["__sjs_delCombine"] = ["__sjs_delBuildList"],
        ["__sjs_delRemove"] = ["__sjs_delBuildList"],
        ["__sjs_taskCompleted"] = ["__sjs_taskNew", "__sjs_taskResolve"],
        ["__sjs_taskFromResult"] = ["__sjs_taskNew", "__sjs_taskResolve"],
        ["__sjs_taskDelay"] = ["__sjs_taskNew", "__sjs_taskResolve"],
        ["__sjs_asyncCreate"] = ["__sjs_taskNew"],
        ["__sjs_asyncSetResult"] = ["__sjs_taskResolve"],
        ["__sjs_asyncSetException"] = ["__sjs_taskReject"],
        ["__sjs_getAwaiter"] = ["__sjs_throw", "__sjs_taskNew", "__sjs_taskResolve", "__sjs_taskReject"],
        ["__sjs_awaiterGetResult"] = ["__sjs_throw"],
        ["__sjs_newArr"] = ["__sjs_throw"],
        ["__sjs_arrLen"] = ["__sjs_nullCheck"],
        ["__sjs_arrCheckIdx"] = ["__sjs_nullCheck", "__sjs_throw"],
        ["__sjs_arrGet"] = ["__sjs_arrCheckIdx", "__sjs_clone"],
        ["__sjs_arrSet"] = ["__sjs_arrCheckIdx", "__sjs_isInst", "__sjs_throw", "__sjs_clone"],
        ["__sjs_arrElemRef"] = ["__sjs_arrCheckIdx", "__sjs_ref", "__sjs_arrSet"],
        ["__sjs_taskWhenAll"] = ["__sjs_nullCheck", "__sjs_taskNew", "__sjs_taskResolve", "__sjs_taskReject"],
        ["__sjs_decMake"] = ["__sjs_decStr", "__sjs_throw"],
        ["__sjs_decFromParts"] = ["__sjs_decMake"],
        ["__sjs_decFromInt"] = ["__sjs_decMake"],
        ["__sjs_decAdd"] = ["__sjs_decMake"],
        ["__sjs_decSub"] = ["__sjs_decMake"],
        ["__sjs_decMul"] = ["__sjs_decMake"],
        ["__sjs_decDiv"] = ["__sjs_decMake", "__sjs_throw"],
        ["__sjs_decNeg"] = ["__sjs_decMake"],
        ["__sjs_decEq"] = ["__sjs_decCmp"],
        ["__sjs_decNe"] = ["__sjs_decCmp"],
        ["__sjs_decLt"] = ["__sjs_decCmp"],
        ["__sjs_decGt"] = ["__sjs_decCmp"],
        ["__sjs_decLe"] = ["__sjs_decCmp"],
        ["__sjs_decGe"] = ["__sjs_decCmp"],
        ["__sjs_decFromU32"] = ["__sjs_decMake"],
        ["__sjs_decFromU64"] = ["__sjs_decMake"],
        ["__sjs_valueTaskFromResult"] = ["__sjs_taskFromResult"],
        ["__sjs_valueTaskWrap"] = ["__sjs_taskFromResult"],
        ["__sjs_inlineArrElemRef"] = ["__sjs_ref"],
        ["__sjs_inlineArrAsReadOnlySpan"] = ["__sjs_spanFromSlice"],
        ["__sjs_spanFromArray"] = ["__sjs_spanEmpty"],
        ["__sjs_spanFromSlice"] = ["__sjs_spanEmpty", "__sjs_throw"],
        ["__sjs_spanSlice1"] = ["__sjs_throw"],
        ["__sjs_spanSlice2"] = ["__sjs_throw"],
        ["__sjs_spanItemRef"] = ["__sjs_ref", "__sjs_throw"],
        ["__sjs_spanToArray"] = ["__sjs_clone"],
        ["__sjs_strAsSpan"] = ["__sjs_spanEmpty"],
        ["__sjs_strAsSpan1"] = ["__sjs_spanEmpty", "__sjs_throw"],
        ["__sjs_strAsSpan2"] = ["__sjs_spanEmpty", "__sjs_throw"],
        ["__sjs_indexNew"] = ["__sjs_throw"],
        ["__sjs_indexFromStart"] = ["__sjs_throw"],
        ["__sjs_rangeDefault"] = ["__sjs_indexDefault"],
        ["__sjs_rangeAll"] = ["__sjs_indexDefault", "__sjs_indexEnd"],
        ["__sjs_rangeStart"] = ["__sjs_indexDefault"],
        ["__sjs_rangeEnd"] = ["__sjs_indexDefault"],
        ["__sjs_getSubArray"] = ["__sjs_throw", "__sjs_indexGetOffset", "__sjs_clone"],
        ["__sjs_decToI32"] = ["__sjs_throw"],
        ["__sjs_decToI64"] = ["__sjs_throw"],
        ["__sjs_decToF64"] = ["__sjs_decStr"],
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
