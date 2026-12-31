import { Worker } from "node:worker_threads";
import { readFile } from "node:fs/promises";
import { check } from "./check.mjs";

const wasm = await readFile(new URL("../../../src/SharpJs.Threading.Wasm/target/release/threading.wasm", import.meta.url));
const expected = await readFile(new URL("./bin/Release/net11.0/reference.txt", import.meta.url), "utf8");
console.log(await check({ wasm, Worker }, expected.split(",").map(Number)));
