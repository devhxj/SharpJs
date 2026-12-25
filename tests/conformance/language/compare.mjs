import { inputs } from "./inputs.mjs";

let stage = "link";
try {
  const { Run } = await import("./probe.js");
  if (typeof Run !== "function") throw new Error("Missing Run export");
  stage = "runtime";
  const outputs = [];
  for (const x of inputs) {
    const value = await Run(x);
    if (Number.isInteger(value)) outputs.push(value);
    else if (typeof value !== "string" && typeof value?.[Symbol.iterator] === "function")
      outputs.push([...value]);
    else throw new TypeError("Unexpected result " + String(value));
  }
  process.stdout.write(JSON.stringify({ outputs }));
} catch (e) {
  process.stdout.write(JSON.stringify({ stage, error: String(e.stack ?? e) }));
}
