import { readFile } from "node:fs/promises";
import { format } from "node:util";

// Only data crosses the test boundary. No strings from the manifest are executed as JS.
const plan = JSON.parse(await readFile(new URL("./__steps.json", import.meta.url), "utf8"));
const modules = new Map();
for (const [name, url] of Object.entries(plan.modules)) modules.set(name, await import(url));

function argument({ tag, value }) {
  if (value === null) return null;
  switch (tag) {
    case "float32": return Math.fround(Number(value));
    case "int64": case "uint64": case "int128": case "uint128": return BigInt(value);
    case "decimal": return value;
    case "string": case "char": case "bool": return value;
    default: return Number(value);
  }
}

function fmt({ tag, prefix }, value) {
  if (tag === "void") return "void";
  if (tag === "bool") {
    if (typeof value !== "boolean") throw new TypeError(prefix + "expected boolean, got " + typeof value);
    return "bool:" + value;
  }
  if (tag === "float32" || tag === "float64") {
    if (typeof value !== "number") throw new TypeError(prefix + "expected number, got " + typeof value);
    // String(-0) loses the sign before the two legs can compare it.
    return tag + ":" + (Object.is(value, -0) ? "-0" : String(value));
  }
  if (value === null) return "null";
  if (tag === "int64" || tag === "uint64" || tag === "int128" || tag === "uint128") {
    if (typeof value !== "bigint") throw new TypeError(prefix + "expected bigint, got " + typeof value);
    return tag + ":" + value;
  }
  if (tag === "nint" || tag === "nuint") {
    if (typeof value !== "number" || !Number.isInteger(value))
      throw new TypeError(prefix + "expected integer number, got " + typeof value);
    return tag + ":" + String(value);
  }
  if (tag === "char") return "char:" + JSON.stringify(value);
  if (tag === "decimal") {
    if (!Array.isArray(value) || !Object.isFrozen(value) || value.length !== 4 ||
        typeof value.equals !== "function" || !value.every(x => (x | 0) === x))
      throw new TypeError(prefix + "expected an immutable Decimal containing four int32 words");
    // Compare the public layout directly, including the scale and the sign of zero.
    return "decimal:" + value.join(",");
  }
  if (tag === "string") return "string:" + JSON.stringify(value);
  return tag + ":" + String(value);
}

async function callStep(step, fn) {
  let val;
  try {
    val = step.isAsync ? await fn() : fn();
    if (step.take != null) {
      const asyncIterator = val[Symbol.asyncIterator]?.();
      const iterator = asyncIterator ?? val[Symbol.iterator]?.() ?? val;
      const values = [];
      try {
        while (values.length < step.take) {
          const item = asyncIterator ? await iterator.next() : iterator.next();
          if (item.done) break;
          if (!Number.isInteger(item.value) || (item.value | 0) !== item.value)
            throw new TypeError("take requires an integer sequence");
          values.push("int32:" + item.value);
        }
      } finally {
        if (asyncIterator) await iterator.return();
        else iterator.return();
      }
      return "[" + values.join(",") + "]";
    }
  } catch (err) {
    return "ex:" + (err?.name ?? "Error");
  }
  return fmt(step, val);
}

const out = [];
for (const step of plan.steps) {
  const module = modules.get(step.module);
  if (!module || !Object.hasOwn(module, step.member)) throw new Error(step.prefix + "missing export " + step.member);
  const member = module[step.member];
  if (step.args !== null && typeof member !== "function") throw new TypeError(step.prefix + "not callable: " + step.member);
  const args = step.args?.map(argument);
  if (step.hash != null) args.unshift(step.hash);
  let output = "";
  const original = console.log;
  try {
    if (step.observeOutput) console.log = (...values) => { output += format(...values) + "\n"; };
    const result = step.args === null
      ? fmt(step, member)
      : await callStep(step, () => member(...args));
    out.push(step.prefix + result + (step.observeOutput ? "\tstdout:" + JSON.stringify(output) : ""));
  } finally {
    if (step.observeOutput) console.log = original;
  }
}
process.stdout.write(out.join("\n") + "\n");
