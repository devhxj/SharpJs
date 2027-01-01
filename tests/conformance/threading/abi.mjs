import assert from "node:assert/strict";
import { readFile } from "node:fs/promises";
import { createThreading } from "../../../src/SharpJs.Threading.Wasm/target/release/host.mjs";
import { createArena, createHeap } from "../../../src/SharpJs.Threading.Wasm/target/release/heap.mjs";
import { capture, invoke } from "../../../src/SharpJs.Threading.Wasm/target/release/managed.mjs";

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
// The last stack must fit after all static tables in the shared memory.
assert(host.__heap_base.value + host.thread_capacity() * 8192 <= memory.buffer.byteLength);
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
// Check the fast path separately from forced exit. Wait releases and
// reacquires a single owner even when its recursion depth is greater than one.
assert.equal(worker.monitor_end_job(), 1);
assert.equal(worker.monitor_enter(first, 0), 1);
assert.equal(worker.monitor_enter(first, 0), 1);
assert.equal(worker.monitor_wait(first, 0), 0);
assert.equal(worker.monitor_exit(first), 1);
assert.equal(worker.monitor_is_entered(first), 1);
assert.equal(worker.monitor_exit(first), 1);
assert.equal(worker.monitor_end_job(), 1);
assert.equal(worker.monitor_enter(first, 0), 1);
assert.equal(worker.monitor_enter(first, 0), 1);
assert.equal(worker.monitor_enter(collision, 0), 1);
assert.equal(worker.monitor_exit(first), 1);
assert.equal(host.monitor_enter(first, 0), 0);
assert.equal(instance(owner + handles.length).monitor_end_job(), -1);
assert.equal(worker.monitor_end_job(), -3);
assert.equal(worker.monitor_end_job(), 1);
assert.equal(host.monitor_enter(collision, 0), 1);
assert.equal(host.monitor_exit(collision), 1);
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
assert.equal(worker.monitor_end_job(), -1);
const stopped = host.thread_create();
const terminated = instance(stopped);
assert.equal(terminated.thread_start(), 1);
assert.equal(terminated.monitor_enter(first, 0), 1);
assert.equal(terminated.monitor_enter(0, 0), 1);
assert.equal(host.thread_exit(stopped, 3), 4);
assert.equal(host.thread_release(stopped), 1);
for (const slot of [0, first]) {
    assert.equal(host.monitor_enter(slot, 0), 1);
    assert.equal(host.monitor_exit(slot), 1);
}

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
await runtime.uninstall();
checkDeclarations();
checkRecycledVectors();
checkStaticPublication();
checkFieldAddresses();
checkWideStorage();
checkClonedValues();
console.log("ABI 2 PASS capacity=64 reuse=64 startupFailures=65 objectMonitors=true declarations=true zeroInit=true statics=true fieldRefs=true wide=true");

function checkClonedValues() {
    const key = Symbol.for("SharpJs.Threading.Modules.v3");
    const heap = createHeap(createArena(2048), new Int32Array(), { explicit: () => null, collect() {} });
    class Words extends Array {}
    const metadata = new WeakMap();
    globalThis[key] = new Map([["words.js", {
        Types: [["Words", Words.prototype, null, [], true]], Entries: [],
        Read: value => metadata.get(value) ?? {}, Depth: () => 0, Boxed: () => false,
        Define(value) { const facts = {}; metadata.set(value, facts); return facts; }
    }]]);
    try {
        const words = Object.freeze(new Words(1, -2, 3, 0));
        metadata.set(words, { TypeName: "Words" });
        let reads = 0;
        const graph = {
            items: new Map([[words, new Set([words])]]), plain: [...words],
            get read() { return ++reads; }
        };
        graph.self = graph;
        const initial = heap.bytes;
        const message = heap.outgoing(graph);
        assert.equal(reads, 0, "layout discovery called a getter");
        const result = heap.receive(structuredClone(message));
        assert.equal(reads, 1);
        assert.equal(result.self, result);
        const [item] = result.items.keys();
        assert(result.items.get(item).has(item) && item instanceof Words && Object.isFrozen(item));
        assert.equal(metadata.get(item).TypeName, "Words");
        assert.equal(Object.getPrototypeOf(result.plain), Array.prototype);
        assert.equal(Object.isFrozen(result.plain), false);
        assert.equal(heap.bytes, initial, "immutable result allocated shared storage");
        assert.throws(() => heap.outgoing(Object.freeze(new Words(...words))), /immutable value layout/);
    } finally {
        delete globalThis[key];
    }
}

function checkWideStorage() {
    const key = Symbol.for("SharpJs.Threading.Modules.v3");
    const region = createArena(2048);
    const heap = () => createHeap(region, new Int32Array(), { explicit: () => null, collect() {} });
    const a = heap(), b = heap();
    class Counter {
        word = 0x7ff90000ffffffffn;
        other = (1n << 111n) + 3n;
        sign = -1n;
        name = "live";
    }
    globalThis[key] = new Map([["counter.js", {
        Types: [["Counter", Counter.prototype, null, ["word", "sign"], false]], Entries: [],
        Read: () => ({ TypeName: "Counter" }), Depth: () => 0, Boxed: () => false, Define: () => ({})
    }]]);
    try {
        const left = new Counter();
        const [address] = a.publish([left]);
        const right = b.decode(address);
        const make = (target, name) => ({ get: () => target[name] });
        const at = (h, target, name) => h.address(h.fieldReference(target, name, make));
        const sign = at(a, left, "sign"), peer = at(b, right, "sign");
        assert.equal(right.word, 0x7ff90000ffffffffn);
        assert.equal(peer.read(), -1n);
        const initial = a.bytes;
        for (let i = 0; i < 10000; ++i) (i % 2 ? sign : peer).add(1n);
        assert.equal(left.sign, 9999n);
        assert.equal(a.bytes, initial, "a raw integer update allocated a tagged literal");
        assert.equal(peer.exchange(0x7ffa0000ffffffffn), 9999n);
        assert.equal(a.collect(), 0);
        const restored = heap().decode(address);
        assert.equal(restored.word, left.word);
        assert.equal(restored.sign, 0x7ffa0000ffffffffn);
        assert.equal(restored.other, (1n << 111n) + 3n);
        assert.equal(restored.name, "live");
        assert.throws(() => a.publish([Object.freeze([1, 2, 3, 4])]), /writable data/);
    } finally {
        delete globalThis[key];
    }
}

function checkFieldAddresses() {
    const heap = createHeap(createArena(2048), new Int32Array(), { explicit: () => null, collect() {} });
    let created = 0;
    function field(receiver, name) {
        ++created;
        return { get: () => receiver[name], set: value => { receiver[name] = value; } };
    }
    const one = { x: 1, y: 2 }, two = { x: 3 };
    const before = heap.fieldReference(one, "x", field);
    assert.equal(heap.address(before), undefined);
    heap.publish([one, two]);
    const direct = heap.fieldReference(one, "x", field);
    for (let i = 0; i < 1000; ++i) assert.equal(heap.fieldReference(one, "x", field), direct);
    assert.equal(created, 2, "repeated address construction for one published field");
    assert.equal(heap.address(direct).add(1), 2);
    assert.equal(before.get(), 2, "a pre-publication reference lost its receiver");
    assert.equal(heap.address(before), heap.address(direct));
    assert.notEqual(heap.fieldReference(one, "y", field), direct);
    assert.notEqual(heap.fieldReference(two, "x", field), direct);
    // Other modules can have distinct getters and setters for the same slot.
    const alternate = heap.fieldReference(one, "x", (target, name) => ({ get: () => target[name] * 2 }));
    assert.equal(alternate.get(), 4);
    assert.equal(heap.address(alternate), heap.address(direct));
    let current = one;
    const pointer = { get: () => current };
    const inner = heap.fieldReference(pointer, "x", (p, name) => ({ get: () => p.get()[name] }), true);
    assert.equal(heap.address(inner), heap.address(direct));
    current = two;
    heap.collect();
    assert.equal(heap.address(inner).add(10), 13);
    assert.equal(inner.get(), 13);
    assert.equal(direct.get(), 2);
    const elements = [42];
    heap.publish([elements]);
    assert.equal(heap.address(heap.fieldReference(elements, "0", field)).read(), 42);
    for (const key of ["length", "constructor", "__proto__"])
        assert.equal(heap.address(heap.fieldReference(elements, key, field)), undefined);
}

function checkStaticPublication() {
    const region = createArena(2048);
    const heap = () => createHeap(region, new Int32Array(), { collect() {} });
    const a = heap(), b = heap();
    const slots = [["value", "value", false]];
    const key = JSON.stringify(["module.js", "T", slots]);
    const left = { value: 0 }, right = { value: 0 };
    a.bindStatics(key, left, slots, () => {
        // Simulate the competing publication precisely while preparing a
        // default. A nested initializer advances the first realm's index.
        b.bindStatics(key, right, slots, () => [42]);
        a.initializer(JSON.stringify(["module.js", "Nested"]));
        return [7];
    });
    assert.equal(left.value, 42, "reentrant initializer replaced the winning static storage");
    left.value++;
    assert.equal(right.value, 43);
    a.collect();
    const third = { value: 0 };
    heap().bindStatics(key, third, slots, () => assert.fail("lost static directory"));
    assert.equal(third.value, right.value);
}

function checkRecycledVectors() {
    const heap = createHeap(createArena(1024), new Int32Array(), { collect() {} });
    const empty = heap.bytes;
    // The object and vector allocators grow toward each other. A large
    // vector can cover text that was released at the other end of the heap.
    heap.encode("x".repeat(440));
    assert(heap.collect() > 800 && heap.bytes === empty);
    const Ints = heap.vector(Int32Array);
    const vector = new Ints(230);
    assert(vector.every(n => n === 0), "new vector contains recycled text");
    vector[16] = 42;
    const slice = vector.subarray(16, 17);
    assert.equal(heap.collect(), 0);
    assert.equal(slice[0], 42);
    assert.throws(() => new Ints(32), /exhausted/);
}

function checkDeclarations() {
    // Two independently loaded applications can use exactly the same CLR
    // types, method keys and delegate types. Only the ESM identities differ.
    const key = Symbol.for("SharpJs.Threading.Modules.v3");
    const declarations = globalThis[key] = new Map();
    const region = createArena(4096);
    const heap = () => createHeap(region, new Int32Array(), { explicit: () => null });
    const sender = heap();
    const receiver = heap();
    const read = () => ({ TypeName: "Counter" });
    const depth = () => 0;
    function register(href, type, fn) {
        declarations.set(href, {
            Types: [["Counter", type.prototype, null, [], false]],
            Entries: [["Counter.Add", "Callback", fn], ["Counter.Add", "Action", arg => arg + 100]],
            Read: read, Depth: depth, Boxed: () => false, Define: () => ({}),
            Invoke: (_, callback, state) => callback(state)
        });
    }
    const binding = (Entry, Target) => ({ Entry, Target, Captured: true, Key: "Counter.Add" });
    class One { value = 1; }
    class Two { value = 2; }
    const plus = (target, n) => target.value + n;
    const minus = (target, n) => target.value - n;
    try {
        register("one.js", One, plus);
        const first = capture(sender, binding(plus, new One()), "Callback", 10);
        register("two.js", Two, minus);
        const second = capture(sender, binding(minus, new Two()), "Callback", 10);
        assert.equal(first.entry.href, "one.js");
        assert.equal(second.entry.href, "two.js");
        assert(!first.modules.includes("two.js"), "new declaration mutated an older job");
        assert(receiver.decode(first.inputs[0]) instanceof One);
        assert(receiver.decode(second.inputs[0]) instanceof Two);
        assert.equal(invoke(receiver, first), 11);
        assert.equal(invoke(receiver, second), -8);
        assert.throws(() => capture(sender, binding(plus, new One()), "Action", 10), /No registered/);
        assert.throws(() => capture(sender, binding(() => 0, new Two()), "Callback", 10), /No registered/);
        assert.throws(() => invoke(receiver, { ...first, entry: { ...first.entry, href: "third.js" } }), /Missing/);
        assert.throws(() => invoke(receiver, { ...first, entry: { ...first.entry, type: "Unknown" } }), /Missing/);
    } finally {
        delete globalThis[key];
    }
}
