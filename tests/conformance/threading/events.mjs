import { Worker } from "node:worker_threads";
import { readFile } from "node:fs/promises";
import { createThreading } from "../../../src/SharpJs.Threading.Wasm/target/release/host.mjs";

const wasm = await readFile(new URL("../../../src/SharpJs.Threading.Wasm/target/release/threading.wasm", import.meta.url));
const runtime = (await createThreading({ wasm, Worker, poolSize: 2 })).install();
try {
    const url = new URL("./bin/Release/js/events.js", import.meta.url);
    for (let i = 0; i < 3; i++) {
        const result = await runtime.runMain(url, "Run");
        if (result !== 29) throw new Error("Thread, event or work item lost state: " + result);
    }
    console.log("EventProbe passed (3 runs)");
} finally {
    await runtime.uninstall();
}
