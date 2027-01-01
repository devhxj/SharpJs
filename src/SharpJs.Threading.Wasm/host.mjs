import { createArena, createHeap } from "./heap.mjs";
import { capture, createStatics, invoke } from "./managed.mjs";
import { createPool } from "./pool.mjs";

// ABI 2 isolates managed storage from the WASM lock table and private stacks.
const identity = Symbol.for("SharpJs.Threading.v2");
const main = 1;
const completed = 3;
const faulted = 4;
const canceled = 5;
const cancellation = -4;
const pages = 10;

function index(value, length) {
    if (!Number.isInteger(value) || value < 0 || value >= length)
        throw new RangeError("Shared slot is outside the ABI data area");
    return value;
}

function timeout(ms) {
    if (!Number.isInteger(ms) || ms < -1 || ms > 0x7fffffff)
        throw new RangeError("Timeout must be -1 or a nonnegative Int32");
    return ms;
}

function checked(code) {
    if (code >= 0) return code;
    const error = new Error({
        "-1": "Invalid thread handle or argument",
        "-2": "Blocking the main event loop is prohibited",
        "-3": "The caller does not own this monitor",
        "-4": "Worker cancellation requested",
        "-5": "Thread or recursion capacity exhausted"
    }[code] ?? "Threading ABI failure");
    error.code = code;
    throw error;
}

export async function createThreading({ wasm = new URL("./threading.wasm", import.meta.url),
                                        Worker = globalThis.Worker, poolSize = 4, heapBytes = 8 * 1024 * 1024 } = {}) {
    if (globalThis.crossOriginIsolated === false || typeof SharedArrayBuffer === "undefined")
        throw new Error("Shared WebAssembly memory requires a cross-origin isolated page (COOP and COEP)");
    if (typeof Worker !== "function") throw new Error("No Worker constructor was supplied");
    if (wasm instanceof URL) {
        const response = await fetch(wasm);
        if (!response.ok) throw new Error(`Cannot load threading.wasm (${response.status})`);
        wasm = await response.arrayBuffer();
    }
    const module = wasm instanceof WebAssembly.Module ? wasm : await WebAssembly.compile(wasm);
    const memory = new WebAssembly.Memory({ initial: pages, maximum: pages, shared: true });
    return attach({ module, memory, arena: createArena(heapBytes), handleId: main, id: main, Worker, poolSize }).runtime;
}

// Every Worker gets a fresh JS heap and module graph. Sharing a WebAssembly.Module
// reuses the compiled code without sharing its mutable globals or its stack.
export function attach({ module, memory, arena, handleId, id, Worker, port: broker, poolSize, pooled = false }) {
    const env = { memory, thread_id: () => handleId, now_ms: () => performance.now() };
    const abi = new WebAssembly.Instance(module, { env }).exports;
    if (abi.abi_version() !== 2) throw new Error("Unsupported SharpJs threading ABI");
    const count = abi.thread_capacity();
    if (!broker && (!Number.isInteger(poolSize) || poolSize < 1 || poolSize >= count))
        throw new RangeError("poolSize must leave at least one thread slot for the application");
    if (handleId !== main) {
        const stack = abi.__heap_base.value + ((handleId % count) + 1) * 8192;
        if (stack > memory.buffer.byteLength) throw new RangeError("Insufficient Worker stack space");
        abi.__stack_pointer.value = stack;
    }

    const words = new Int32Array(memory.buffer, abi.words_offset(), abi.words_len());
    const monitors = new Map();
    const keys = new WeakMap();
    const entries = new WeakMap();
    const loaded = new Map();
    const active = new Map();
    const workers = new Map();
    const reservations = new WeakMap();
    const word = i => index(i, words.length);
    const heap = createHeap(arena, words, {
        explicit: key => keys.get(key),
        monitor,
        forObject: key => checked(abi.monitor_for_object(key)),
        acquire: slot => checked(abi.monitor_enter(slot, 0)),
        collect(live) {
            for (let slot = abi.monitor_slots(); slot < abi.monitor_capacity(); ++slot) {
                const key = abi.monitor_key(slot);
                if (key > 0 && !live.has(key)) checked(abi.monitor_collect(slot));
            }
        }
    });
    const pool = broker ? null : createPool(poolSize, openPoolThread, resultOf);
    const statics = createStatics(heap, handleId, handleId !== main, blocking);
    let disposal, collecting = false;

    function monitor(slot) {
        index(slot, abi.monitor_slots());
        let key = monitors.get(slot);
        if (!key) {
            key = Object.freeze(Object.create(null));
            monitors.set(slot, key);
            keys.set(key, slot);
        }
        return key;
    }

    // Preserve the exact thrown object across managed catch/rethrow. An
    // unrelated exception with the same numeric code remains a fault.
    const interruptions = new WeakSet();
    function blocking(ms, action) {
        if (!pooled || ms === 0) return action();
        broker.postMessage({ blocked: true });
        try { return action(); }
        finally { broker.postMessage({ blocked: false }); }
    }
    function wait(slot, ms = -1, createException) {
        const result = blocking(ms, () => abi.monitor_wait(index(slot, abi.monitor_capacity()), timeout(ms)));
        if (result !== cancellation) return !!checked(result);
        const error = createException ? createException() : new DOMException("Worker canceled", "AbortError");
        interruptions.add(error);
        throw error;
    }

    async function importModule(href) {
        const exports = await import(href);
        ensureActive();
        if (globalThis[identity] === runtime) {
            statics.load(href);
            // Only cache registrations for this installation. A module may
            // already exist in the ESM cache with an earlier heap attached.
            loaded.set(href, exports);
        }
        for (const [name, fn] of Object.entries(exports))
            if (typeof fn === "function") entries.set(fn, { href, name });
        return exports;
    }

    async function load(url) {
        ensureActive();
        const href = new URL(url).href;
        const exports = loaded.get(href) ?? await importModule(href);
        statics.refresh();
        return exports;
    }

    // Allocating a managed Thread must not occupy one of the finite slots
    // until Start. The public ID is independent of the recyclable ABI slot.
    function prepare() {
        ensureActive();
        const next = checked(abi.thread_identity());
        const prepared = Object.freeze({
            id: next,
            start(fn, argument) {
                return start(prepared, exported(fn, argument));
            }
        });
        reservations.set(prepared, next);
        return prepared;
    }

    function ensureActive() {
        if (disposal) throw new Error("Threading runtime has been uninstalled");
        if (collecting) throw new Error("Threading runtime is collecting shared objects");
    }

    function idle() {
        return !broker && !active.size && !pool.busy && ![...workers.values()].some(worker => !worker.pooled);
    }

    function exported(fn, argument) {
        ensureActive();
        const entry = entries.get(fn);
        if (!entry) throw new TypeError("Thread entry must be a static export loaded by this runtime");
        return { entry, inputs: heap.publish([argument]), modules: heap.dependencies };
    }

    function start(prepared, request) {
        ensureActive();
        const next = reservations.get(prepared);
        if (!next) throw new Error("Thread already started or belongs to a different runtime");
        const handle = launch(next, request);
        reservations.delete(prepared);
        return handle;
    }

    function dispatch(prepared, binding, type, state, context, preferLocal) {
        try {
            ensureActive();
            const request = capture(heap, binding, type, state, context);
            if (prepared) return { handle: start(prepared, request) };
            if (broker) broker.postMessage({ enqueue: request, preferLocal });
            else pool.submit(request, null, true);
            return { handle: true };
        } catch (error) {
            return { error: String(error) };
        }
    }

    function resultOf(response) {
        statics.refresh();
        if (response.status === canceled) throw new DOMException("Worker canceled", "AbortError");
        if (response.status !== completed || response.error)
            throw new Error(response.error || "Worker exited while holding a monitor");
        return heap.receive(response);
    }

    function openPoolThread(reply, blocked, exit) {
        const id = checked(abi.thread_identity());
        const handleId = checked(abi.thread_create());
        return spawn({ handleId, id, pooled: true }, response => {
            checked(abi.thread_release(handleId));
            exit(response);
        }, { reply, blocked });
    }

    // Always construct Workers on the host's event loop. A Worker calling
    // Join immediately after Start can otherwise prevent its own child from
    // bootstrapping in engines that schedule that work on the parent loop.
    // A Worker can finish before a child, or disappear before its spawn
    // request is delivered. Only the broker knows when its stack is free.
    // Sweep the matching generation, including undelivered reservations.
    function orphanChildren(parent, failed) {
        if (parent === main) return;
        for (let i = 0; i < count; ++i) {
            const child = checked(abi.thread_child(parent, i));
            if (!child) continue;
            const worker = workers.get(child);
            if (worker) {
                worker.orphan = true;
                if (failed) worker.fail(new Error("Parent Worker failed"));
            } else {
                if (abi.thread_state(child) < completed) checked(abi.thread_exit(child, faulted));
                checked(abi.thread_release(child));
            }
        }
    }

    function spawn(request, complete, channel) {
        const child = request.handleId;
        const { port1, port2 } = new MessageChannel();
        let worker, closed, stopping = false;
        const record = {
            id: child, orphan: false, pooled: !!channel,
            closed: new Promise(resolve => { closed = resolve; }),
            stop: response => stop(response ?? { handleId: child, status: completed }),
            fail: error => stop(null, error),
            send: job => port1.postMessage(job),
            cancel: () => !stopping && !!checked(abi.thread_cancel(child))
        };
        workers.set(child, record);
        async function stop(response, error) {
            if (stopping) return;
            stopping = true;
            port1.close();
            if (worker) {
                try { await worker.terminate(); }
                catch (cause) { error ??= cause; }
            }
            // Publish only after termination. A synchronous Join in a blocked
            // parent may reuse the shared stack before processing our reply.
            if (response?.handleId !== child || ![completed, faulted, canceled].includes(response.status))
                error ??= new Error("Invalid Worker response");
            const status = checked(abi.thread_exit(child, error ? faulted : response.status));
            if (status !== completed) statics.abandon(child);
            workers.delete(child);
            orphanChildren(child, status !== completed);
            if (record.orphan) checked(abi.thread_release(child));
            complete({ ...response, handleId: child, status, error: error ? String(error) : response.error });
            closed();
        }
        port1.onmessage = ({ data }) => {
            if (stopping) return;
            if (data.spawn) {
                const reply = data.reply;
                spawn(data.spawn, response => {
                    reply.postMessage(response);
                    reply.close();
                });
            } else if (data.enqueue) pool.submit(data.enqueue, data.preferLocal ? child : null, true);
            else if (channel && typeof data.blocked === "boolean") channel.blocked(data.blocked);
            else if (channel && data.job && data.handleId === child) channel.reply(data);
            else stop(data);
        };
        port1.onmessageerror = () => stop(null, new Error("Worker response cannot be cloned"));
        try {
            worker = new Worker(new URL("./worker.mjs", import.meta.url), { type: "module" });
            if (typeof worker.addEventListener === "function") {
                worker.addEventListener("error", event => {
                    event.preventDefault();
                    stop(null, new Error(event.message));
                });
                worker.addEventListener("messageerror", () => stop(null, new Error("Worker startup failed")));
            } else {
                worker.once("error", error => stop(null, error));
                worker.once("exit", () => stop(null, new Error("Worker exited unexpectedly")));
            }
            worker.postMessage({ module, memory, arena, ...request, port: port2 }, [port2]);
        } catch (error) {
            port2.close();
            // Let the pool finish registering the slot before we signal failure.
            queueMicrotask(() => stop(null, error));
        }
        return record;
    }

    function launch(next, task) {
        const child = checked(abi.thread_create());
        let result;
        let resolve;
        let reject;
        const done = new Promise((success, failure) => { resolve = success; reject = failure; });
        // A managed caller can poll or join without subscribing to the JS promise.
        done.catch(() => {});
        const handle = Object.freeze({
            id: next, done,
            get state() { return observe(); },
            join(ms = -1) {
                timeout(ms);
                if (result !== undefined) return true;
                if (!checked(blocking(ms, () => abi.thread_join(child, ms)))) return false;
                observe();
                return true;
            },
            cancel() { return result === undefined && !!checked(abi.thread_cancel(child)); }
        });

        function observe() {
            if (result !== undefined) return result;
            const status = checked(abi.thread_state(child));
            if (status >= completed) {
                result = status;
                checked(abi.thread_release(child));
                statics.refresh();
            }
            return status;
        }

        function finish(message) {
            observe();
            active.delete(child);
            if (message?.handleId !== child) return reject(new Error("Invalid Worker response"));
            try { resolve(resultOf({ ...message, status: result })); }
            catch (error) { reject(error); }
        }

        const request = { handleId: child, id: next, ...task };
        active.set(child, handle);
        if (broker) {
            const { port1, port2 } = new MessageChannel();
            port1.onmessage = ({ data }) => { port1.close(); finish(data); };
            broker.postMessage({ spawn: request, reply: port2 }, [port2]);
        } else spawn(request, finish);
        return handle;
    }

    // A foreground thread can enqueue work and a queued item can start a
    // foreground thread. Observe both in the same turn before reporting idle.
    async function drain() {
        if (broker) throw new Error("Only the host can drain Workers");
        do {
            const foreground = [...workers.values()].filter(worker => !worker.pooled);
            await Promise.all(foreground.map(worker => worker.closed));
            await pool.waitForIdle();
        } while (!idle());
        statics.refresh();
        pool.reportFailures();
    }

    // Keep Window and Node's event loop available to process child requests,
    // timers and rendering. Even module initialization runs in this Worker.
    async function runMain(url, name, argument, { signal } = {}) {
        if (broker) throw new Error("Only the host can run the application entry");
        signal?.throwIfAborted();
        const entry = { href: new URL(url).href, name };
        const handle = start(prepare(), { entry, inputs: heap.publish([argument]), modules: heap.dependencies });
        const cancel = () => handle.cancel();
        signal?.addEventListener("abort", cancel, { once: true });
        try {
            // A failed entry may still have descendants or queued callbacks.
            // Observe both outcomes before the caller can reuse the runtime.
            const [app, work] = await Promise.allSettled([handle.done, drain()]);
            if (app.status === "rejected") {
                if (work.status === "rejected") {
                    const errors = work.reason instanceof AggregateError ? work.reason.errors : [work.reason];
                    throw new AggregateError([app.reason, ...errors], app.reason.message, { cause: app.reason });
                }
                throw app.reason;
            }
            if (work.status === "rejected") throw work.reason;
            return app.value;
        } finally {
            signal?.removeEventListener("abort", cancel);
        }
    }

    // Most Workers never take an address in the explicit word table.
    // Preserve address identity across slices, without prebuilding closures.
    const atoms = [];
    function atomicAddress(i) {
        return atoms[i] ??= {
            read: () => abi.atomic_load(i),
            add: n => abi.atomic_add(i, n),
            exchange: n => abi.atomic_exchange(i, n),
            compareExchange: (n, expected) => abi.atomic_compare_exchange(i, n, expected)
        };
    }

    const runtime = Object.freeze({
        id, words, load, prepare, monitor, pooled, dispatch, runMain,
        fieldReference: heap.fieldReference, vector: heap.vector,
        register: statics.register, initialize: statics.initialize,
        canBlock: handleId !== main,
        start: (fn, argument) => prepare().start(fn, argument),
        queue(fn, argument) {
            if (broker) throw new Error("Use ThreadPool.QueueUserWorkItem inside a Worker");
            return pool.submit(exported(fn, argument));
        },
        drain,
        // End the remaining idle realms before tracing. An idle Worker can
        // still retain managed references in its ThreadStatic fields.
        async collect() {
            ensureActive();
            if (!idle()) throw new Error("Cannot collect while Workers are running");
            collecting = true;
            try {
                await pool.trim();
                if (workers.size) throw new Error("Unexpected Worker during shared collection");
                return heap.collect();
            } finally { collecting = false; }
        },
        get pool() { return pool?.stats; },
        get heapBytesUsed() { return heap.bytes; },
        get pending() { return [...active.values()]; },
        get cancellationRequested() { return !!abi.cancellation_requested(); },
        monitorId: key => keys.get(key) ?? heap.monitorId(key),
        address(cell) {
            const view = cell?.$arr;
            if (!(view instanceof Int32Array) || view.buffer !== words.buffer) return heap.address(cell);
            // A sliced Span can start at a nonzero byte offset. Never expose
            // an atomic operation on runtime state or a private stack.
            return atomicAddress(word((view.byteOffset - words.byteOffset) / 4 + index(cell.$index, view.length)));
        },
        read: i => abi.atomic_load(word(i)),
        add: (i, n) => abi.atomic_add(word(i), n),
        exchange: (i, n) => abi.atomic_exchange(word(i), n),
        compareExchange: (i, n, expected) => abi.atomic_compare_exchange(word(i), n, expected),
        enter(i, ms = -1) {
            index(i, abi.monitor_capacity());
            timeout(ms);
            // Do not schedule compensation for uncontended or recursive entry.
            if (pooled && ms !== 0 && checked(abi.monitor_enter(i, 0))) return true;
            return !!checked(blocking(ms, () => abi.monitor_enter(i, ms)));
        },
        exit: i => checked(abi.monitor_exit(index(i, abi.monitor_capacity()))),
        owns: i => !!checked(abi.monitor_is_entered(index(i, abi.monitor_capacity()))),
        wait,
        pulse: (i, all = false) => checked(abi.monitor_pulse(index(i, abi.monitor_capacity()), all)),
        install() {
            ensureActive();
            if (globalThis[identity] && globalThis[identity] !== runtime)
                throw new Error("A different SharpJs threading runtime is already installed");
            Object.defineProperty(globalThis, identity, { value: runtime, configurable: true });
            return runtime;
        },
        async uninstall() {
            if (disposal) return disposal;
            if (collecting || !idle())
                throw new Error("Cannot uninstall while Workers are running");
            disposal = pool.shutdown().finally(() => {
                statics.detach();
                if (globalThis[identity] === runtime) delete globalThis[identity];
            });
            return disposal;
        }
    });
    return {
        runtime,
        outgoing: heap.outgoing,
        async execute(request) {
            const href = request.entry.href;
            const exports = loaded.get(href) ?? await importModule(href);
            for (const url of request.modules)
                if (!loaded.has(url)) await importModule(url);
            // A reused Worker must observe changes from the previous submitter
            // even when its entire module graph has already been registered.
            statics.refresh();
            if (!runtime.cancellationRequested) return invoke(heap, request, exports);
        },
        balanced() {
            if (abi.monitor_end_job() !== 1) throw new Error("ThreadPool callback exited while holding a monitor");
        },
        interrupted: error => interruptions.has(error),
        begin: () => {
            const result = abi.thread_start();
            return result === cancellation ? false : checked(result) === 1;
        }
    };
}
