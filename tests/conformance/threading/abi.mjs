import assert from "node:assert/strict";
import { readFile } from "node:fs/promises";
import { createThreading } from "../../../src/SharpJs.Threading.Wasm/target/release/host.mjs";

// Exercise the binary separately from the adapter. No JS-side guard should
// conceal acceptance of a stale handle, an invalid caller or a reused slot.
const wasm = await readFile(new URL("../../../src/SharpJs.Threading.Wasm/target/release/threading.wasm", import.meta.url));
const module = await WebAssembly.compile(wasm);
assert.deepEqual(WebAssembly.Module.imports(module).map(i => i.module + "." + i.name).sort(),
    ["env.memory", "env.now_ms", "env.thread_id"]);
const memory = new WebAssembly.Memory({ initial: 10, maximum: 10, shared: true });
function instance(id) {
    const env = { memory, thread_id: () => id, now_ms: () => performance.now() };
    return new WebAssembly.Instance(module, { env }).exports;
}

const host = instance(1);
assert.equal(host.abi_version(), 2);
assert.equal(host.thread_capacity(), 64);
assert.equal(host.monitor_slots(), 256);
assert.equal(host.monitor_capacity(), 4352);
assert.equal(host.monitor_for_object(0), -1);
assert.equal(host.monitor_for_object(-1), -1);
const first = host.monitor_for_object(1);
assert(first >= host.monitor_slots());
const collision = host.monitor_for_object(4097);
assert.notEqual(collision, first);
assert.equal(host.monitor_for_object(1), first);
assert.equal(host.monitor_key(first), 1);
assert.equal(host.monitor_collect(0), -1);
assert.equal(host.monitor_collect(first), 1);
assert.equal(host.monitor_key(first), 0);
assert.equal(host.monitor_for_object(4097), collision);
assert.equal(host.monitor_for_object(8193), first);
assert.equal(host.monitor_end_job(), -1);
assert.equal(host.words_len(), 1024);
assert.equal(host.thread_start(), -1);
assert.throws(() => host.atomic_load(host.words_len()), WebAssembly.RuntimeError);
assert.throws(() => host.atomic_add(-1, 1), WebAssembly.RuntimeError);
for (const id of [-1, 0, 1, 2, 0x7fffffff]) {
    assert.equal(host.thread_state(id), -1);
    assert.equal(host.thread_join(id, 0), -1);
    assert.equal(host.thread_cancel(id), -1);
    assert.equal(host.thread_release(id), -1);
}
assert.equal(host.monitor_enter(-1, 0), -1);
assert.equal(host.monitor_enter(0, -2), -1);
assert.equal(host.monitor_wait(host.monitor_capacity(), 0), -1);
assert.equal(host.monitor_exit(0), -3);
assert.equal(host.monitor_pulse(0, 1), -3);
assert.equal(host.monitor_enter(0, 0), 1);
assert.equal(host.monitor_wait(0, 0), -2);
assert.equal(host.monitor_exit(0), 1);

for (let i = 0; i < 1000; ++i) assert.equal(host.thread_identity(), 2 + i);
const handles = Array.from({ length: host.thread_capacity() }, () => host.thread_create());
assert.equal(host.monitor_collect(first), -1);
assert.equal(new Set(handles).size, handles.length);
assert.equal(host.thread_create(), -5);
const replacements = [];
for (const id of handles) {
    assert.equal(host.thread_state(id), 1);
    assert.equal(host.thread_join(id, 0), 0);
    assert.equal(host.thread_join(id, 1), -2);
    assert.equal(host.thread_join(id, -2), -1);
    assert.equal(host.thread_release(id), -1);
    assert.equal(host.thread_exit(id, 3), -1);
    const worker = instance(id);
    if (id % 2 === 0) {
        assert.equal(host.thread_cancel(id), 1);
        assert.equal(worker.thread_start(), -4);
        assert.equal(host.thread_exit(id, 5), 5);
    } else {
        assert.equal(worker.thread_start(), 1);
        assert.equal(worker.thread_join(id, 0), -1);
        assert.equal(worker.thread_start(), -1);
        assert.equal(worker.thread_exit(id, 3), -1);
        assert.equal(host.thread_cancel(id), 1);
        assert.equal(worker.cancellation_requested(), 1);
        assert.equal(host.thread_exit(id, 3), 5);
    }
    assert.equal(host.thread_join(id, -1), 1);
    assert.equal(host.thread_cancel(id), 0);
    assert.equal(host.thread_release(id), 1);
    assert.equal(host.thread_state(id), -1);
    assert.equal(host.thread_join(id, 0), -1);
    assert.equal(host.thread_cancel(id), -1);
    const next = host.thread_create();
    assert.notEqual(next, id);
    assert.equal(next % handles.length, id % handles.length);
    assert.equal(host.thread_exit(id, 4), -1);
    assert.equal(host.thread_cancel(id), -1);
    assert.equal(host.thread_release(id), -1);
    assert.equal(host.thread_state(next), 1);
    replacements.push(next);
}
assert.equal(host.thread_create(), -5);
for (const next of replacements) {
    assert.equal(host.thread_exit(next, 4), 4);
    assert.equal(host.thread_release(next), 1);
}
const owner = host.thread_create();
const worker = instance(owner);
assert.equal(worker.thread_start(), 1);
assert.equal(worker.monitor_for_object(8193), first);
assert.equal(worker.monitor_collect(first), -1);
assert.equal(worker.monitor_enter(first, 0), 1);
assert.equal(host.monitor_enter(first, 0), 0);
assert.equal(worker.monitor_end_job(), -3);
assert.equal(worker.monitor_end_job(), 1);
assert.equal(host.monitor_enter(first, 0), 1);
assert.equal(host.monitor_exit(first), 1);
const child = worker.thread_create();
assert.equal(host.thread_child(owner, child % handles.length), child);
assert.equal(host.thread_child(owner + 1, child % handles.length), 0);
assert.equal(worker.thread_child(owner, child % handles.length), -1);
const unrelated = instance(owner + 1);
assert.equal(unrelated.thread_state(child), -1);
assert.equal(unrelated.thread_cancel(child), -1);
assert.equal(unrelated.thread_join(child, 0), -1);
assert.equal(worker.thread_state(child), 1);
assert.equal(worker.thread_join(child, 0), 0);
assert.equal(host.thread_exit(child, 4), 4);
assert.equal(unrelated.thread_release(child), -1);
assert.equal(worker.thread_release(child), 1);
assert.equal(host.thread_child(owner, child % handles.length), 0);
assert.equal(host.thread_exit(owner, 3), 3);
assert.equal(host.thread_release(owner), 1);

class UnavailableWorker {
    constructor() { throw new Error("Worker startup denied"); }
}
const runtime = await createThreading({ wasm: module, Worker: UnavailableWorker });
const entries = await runtime.load(new URL("./entries.mjs", import.meta.url));
for (let i = 0; i <= handles.length; ++i) {
    const handle = runtime.start(entries.increment, 1);
    await assert.rejects(handle.done, /startup denied/);
    assert.equal(handle.state, 4);
    assert.equal(handle.join(0), true);
    assert.equal(runtime.pending.length, 0);
}
console.log("ABI 2 PASS capacity=64 reuse=64 startupFailures=65 objectMonitors=true");
