// ABI 1 uses a bounded shared data area and a private stack for each instance.
// Only module URLs, export names and transferable inputs cross the Worker boundary.
const identity = Symbol.for("SharpJs.Threading.v1");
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
                                        Worker = globalThis.Worker } = {}) {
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
    return attach(module, memory, main, main, Worker).runtime;
}

// Every Worker gets a fresh JS heap and module graph. Sharing a WebAssembly.Module
// reuses the compiled code without sharing its mutable globals or its stack.
export function attach(module, memory, handleId, id, Worker, broker) {
    const env = { memory, thread_id: () => handleId, now_ms: () => performance.now() };
    const abi = new WebAssembly.Instance(module, { env }).exports;
    if (abi.abi_version() !== 1) throw new Error("Unsupported SharpJs threading ABI");
    const count = abi.thread_capacity();
    if (handleId !== main) {
        const stack = abi.__heap_base.value + ((handleId % count) + 1) * 8192;
        if (stack > memory.buffer.byteLength) throw new RangeError("Insufficient Worker stack space");
        abi.__stack_pointer.value = stack;
    }

    const words = new Int32Array(memory.buffer, abi.words_offset(), abi.words_len());
    const monitors = new Map();
    const keys = new WeakMap();
    const entries = new WeakMap();
    const active = new Map();
    const workers = new Map();
    const word = i => index(i, words.length);

    function monitor(slot) {
        index(slot, abi.monitor_capacity());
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
    function wait(slot, ms = -1, createException) {
        const result = abi.monitor_wait(index(slot, abi.monitor_capacity()), timeout(ms));
        if (result !== cancellation) return !!checked(result);
        const error = createException ? createException() : new DOMException("Worker canceled", "AbortError");
        interruptions.add(error);
        throw error;
    }

    async function load(url) {
        const href = new URL(url).href;
        const exports = await import(href);
        for (const [name, fn] of Object.entries(exports))
            if (typeof fn === "function") entries.set(fn, { href, name });
        return exports;
    }

    // Allocating a managed Thread must not occupy one of the finite slots
    // until Start. The public ID is independent of the recyclable ABI slot.
    function prepare() {
        const next = checked(abi.thread_identity());
        let started = false;
        return Object.freeze({
            id: next,
            accepts: fn => globalThis[identity] === runtime && entries.has(fn),
            start(fn, argument) {
                if (started) throw new Error("Thread was already started");
                const handle = launch(next, fn, argument);
                started = true;
                return handle;
            }
        });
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
                if (failed) worker.stop(null, new Error("Parent Worker failed"));
            } else {
                if (abi.thread_state(child) < completed) checked(abi.thread_exit(child, faulted));
                checked(abi.thread_release(child));
            }
        }
    }

    function spawn(request, complete) {
        const child = request.handleId;
        const { port1, port2 } = new MessageChannel();
        let worker, stopping = false;
        const record = { stop, orphan: false };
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
            workers.delete(child);
            orphanChildren(child, status !== completed);
            if (record.orphan) checked(abi.thread_release(child));
            complete(error ? { handleId: child, error: String(error) } : response);
        }
        port1.onmessage = ({ data }) => {
            if (stopping) return;
            if (data.spawn) {
                const reply = data.reply;
                spawn(data.spawn, response => {
                    reply.postMessage(response);
                    reply.close();
                });
            } else stop(data);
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
            worker.postMessage({ module, memory, ...request, port: port2 }, [port2]);
        } catch (error) {
            port2.close();
            stop(null, error);
        }
    }

    function launch(next, fn, argument) {
        const entry = entries.get(fn);
        if (!entry) throw new TypeError("Thread entry must be a static export loaded by this runtime");
        if (argument != null && !["string", "number", "boolean", "bigint"].includes(typeof argument))
            throw new TypeError("Thread arguments must be primitive values. Use shared slots for mutable data");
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
                if (!checked(abi.thread_join(child, ms))) return false;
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
            }
            return status;
        }

        function finish(message) {
            observe();
            active.delete(child);
            if (message?.handleId !== child) reject(new Error("Invalid Worker response"));
            else if (result === completed && message.error) reject(new Error(message.error));
            else if (result === completed) resolve(message.value);
            else if (result === canceled) reject(new DOMException("Worker canceled", "AbortError"));
            else reject(new Error(message.error || "Worker exited while holding a monitor"));
        }

        const request = { handleId: child, id: next, entry, argument };
        active.set(child, handle);
        if (broker) {
            const { port1, port2 } = new MessageChannel();
            port1.onmessage = ({ data }) => { port1.close(); finish(data); };
            broker.postMessage({ spawn: request, reply: port2 }, [port2]);
        } else spawn(request, finish);
        return handle;
    }

    const runtime = Object.freeze({
        id, words, load, prepare, monitor,
        canBlock: handleId !== main,
        start: (fn, argument) => prepare().start(fn, argument),
        get pending() { return [...active.values()]; },
        get cancellationRequested() { return !!abi.cancellation_requested(); },
        monitorId: key => keys.get(key) ?? -1,
        wordIndex(view, offset) {
            if (!(view instanceof Int32Array) || view.buffer !== words.buffer) return -1;
            // A sliced Span can start at a nonzero byte offset. Never expose
            // an atomic operation on runtime state or a private stack.
            return word((view.byteOffset - words.byteOffset) / 4 + index(offset, view.length));
        },
        read: i => abi.atomic_load(word(i)),
        add: (i, n) => abi.atomic_add(word(i), n),
        exchange: (i, n) => abi.atomic_exchange(word(i), n),
        compareExchange: (i, n, expected) => abi.atomic_compare_exchange(word(i), n, expected),
        enter: (i, ms = -1) => !!checked(abi.monitor_enter(index(i, abi.monitor_capacity()), timeout(ms))),
        exit: i => checked(abi.monitor_exit(index(i, abi.monitor_capacity()))),
        owns: i => !!checked(abi.monitor_is_entered(index(i, abi.monitor_capacity()))),
        wait,
        pulse: (i, all = false) => checked(abi.monitor_pulse(index(i, abi.monitor_capacity()), all)),
        install() {
            if (globalThis[identity] && globalThis[identity] !== runtime)
                throw new Error("A different SharpJs threading runtime is already installed");
            Object.defineProperty(globalThis, identity, { value: runtime, configurable: true });
            return runtime;
        },
        uninstall() {
            if (active.size || workers.size) throw new Error("Cannot uninstall while Workers are running");
            if (globalThis[identity] === runtime) delete globalThis[identity];
        }
    });
    return {
        runtime,
        interrupted: error => interruptions.has(error),
        begin: () => {
            const result = abi.thread_start();
            return result === cancellation ? false : checked(result) === 1;
        }
    };
}
