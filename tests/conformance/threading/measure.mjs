import assert from "node:assert/strict";
import { readFile } from "node:fs/promises";
import { resolve } from "node:path";
import { pathToFileURL } from "node:url";
import { Worker } from "node:worker_threads";

// Compare two complete release directories with the same probe. Timings are
// observations, never CI pass criteria. Keep Worker startup out of hot loops.
const release = process.argv[2] ? pathToFileURL(resolve(process.argv[2]) + "/") :
    new URL("../../../src/SharpJs.Threading.Wasm/target/release/", import.meta.url);
const { createThreading } = await import(new URL("host.mjs", release));
const wasm = await WebAssembly.compile(await readFile(new URL("threading.wasm", release)));
const runtime = (await createThreading({ wasm, Worker, poolSize: 1 })).install();
const entries = await runtime.load(new URL("./entries.mjs", import.meta.url));
const samples = 7;

async function measure(label, count, run) {
    const times = [];
    for (let i = -2; i < samples; ++i) {
        const start = performance.now();
        await run(count);
        if (i >= 0) times.push(performance.now() - start);
    }
    times.sort((a, b) => a - b);
    console.log(label, "count=" + count, "medianMs=" + times[samples >> 1].toFixed(3));
}

try {
    console.log(process.version, "samples=" + samples, "warmups=2");
    const state = { total: 0, label: "SharpJs \ud800 \u{1f30d}", link: null };
    state.link = state;
    await runtime.queue(entries.publishAgain, state).done;
    const start = runtime.heapBytesUsed;
    const array = { total: 0, items: Array(4096).fill(state) };
    assert.equal(await runtime.queue(entries.publishAgain, array).done, array);
    assert.equal(array.items[4095], state);
    console.log("denseArray count=4096 bytes=" + (runtime.heapBytesUsed - start));

    await measure("increment", 200000, count => {
        const before = state.total;
        for (let i = 0; i < count; ++i) state.total++;
        assert.equal(state.total, before + count);
    });
    await measure("text", 100000, count => {
        const expected = state.label;
        let matches = 0;
        for (let i = 0; i < count; ++i) if (state.label === expected) ++matches;
        assert.equal(matches, count);
    });
    await measure("alias", 100000, count => {
        for (let i = 0; i < count; ++i) state.link = state.link;
        assert.equal(state.link, state);
    });
    for (const type of [Int32Array, Float32Array, Float64Array]) {
        const Vector = runtime.vector(type);
        const backing = new Vector(18);
        const view = backing.subarray(1, 17);
        for (const width of [1, view.length]) {
            await measure(type.name + ".exchange[" + width + "]", 50000, count => {
                view.fill(0);
                let sum = 0;
                for (let i = 0; i < count; ++i)
                    sum += runtime.address({ $arr: view, $index: i % width }).exchange(i + 1);
                for (let i = 0; i < width; ++i) sum += view[i];
                assert.equal(sum, count * (count + 1) / 2);
                assert.equal(backing[0], 0);
                assert.equal(backing[17], 0);
            });
        }
    }
    let initialized = 0;
    const initialize = () => ++initialized;
    const types = Array.from({ length: 128 }, (_, i) => "Type" + i);
    await measure("staticLookup", 2000, count => {
        for (let i = 0; i < count; ++i) runtime.initialize(import.meta.url, types[i % types.length], initialize);
        assert.equal(initialized, types.length);
    });
    await measure("monitor", 200000, count => {
        for (let i = 0; i < count; ++i) {
            runtime.enter(0);
            runtime.exit(0);
        }
        assert.equal(runtime.owns(0), false);
    });
    // Isolate the per-callback ownership check from Worker message latency.
    const memory = new WebAssembly.Memory({ initial: 10, maximum: 10, shared: true });
    const instance = id => new WebAssembly.Instance(wasm,
        { env: { memory, thread_id: () => id, now_ms: () => performance.now() } }).exports;
    const host = instance(1);
    const id = host.thread_create();
    const worker = instance(id);
    assert.equal(worker.thread_start(), 1);
    await measure("endJob", 10000, count => {
        let balanced = 0;
        for (let i = 0; i < count; ++i) balanced += worker.monitor_end_job();
        assert.equal(balanced, count);
    });
    assert.equal(host.thread_exit(id, 3), 3);
    assert.equal(host.thread_release(id), 1);
    await measure("queue", 1500, async count => {
        const before = state.total;
        const jobs = Array.from({ length: count }, () => runtime.queue(entries.publishAgain, state).done);
        const results = await Promise.all(jobs);
        assert.equal(state.total, before + count);
        assert(results.every(result => result === state));
    });
    await measure("payload", 80, async count => {
        const size = 256 * 1024;
        let sum = 0;
        for (let i = 0; i < count; ++i) {
            const view = await runtime.queue(entries.bytes, size).done;
            assert(view instanceof Uint8Array && view.length === size);
            sum += view[0] + view[size - 1];
        }
        assert.equal(sum, count * (7 + 42));
    });
    assert.equal(runtime.pool.created, 1);
    // Time the managed lookup separately from structured cloning and message
    // delivery. Use a late entry in 64 synthetic modules with 16 methods each.
    const { capture, invoke } = await import(new URL("managed.mjs", release));
    const { createHeap, createArena } = await import(new URL("heap.mjs", release));
    const heap = createHeap(createArena(4096), runtime.words, {});
    const declarations = new Map();
    const tag = "System.Threading.WaitCallback";
    let binding;
    for (let i = 0; i < 64; ++i) {
        const Entries = Array.from({ length: 16 }, (_, j) => ["M" + i + "." + j, tag, value => value + i + j]);
        declarations.set(import.meta.url + "?m=" + i, { Types: [], Entries, Invoke: (_, fn, value) => fn(value) });
        const [Key, , Entry] = Entries[15];
        binding = { Key, Entry, Captured: false, Target: null };
    }
    const registration = Symbol.for("SharpJs.Threading.Modules.v3");
    const prior = Object.getOwnPropertyDescriptor(globalThis, registration);
    Object.defineProperty(globalThis, registration, { value: declarations, configurable: true });
    try {
        await measure("delegate", 10000, count => {
            let sum = 0;
            for (let i = 0; i < count; ++i) sum += invoke(heap, capture(heap, binding, tag, 1, null));
            assert.equal(sum, count * (63 + 15 + 1));
        });
    } finally {
        if (prior) Object.defineProperty(globalThis, registration, prior);
        else delete globalThis[registration];
    }
} finally {
    await runtime.drain();
    await runtime.uninstall();
}
