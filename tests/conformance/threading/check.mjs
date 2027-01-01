import { createThreading } from "../../../src/SharpJs.Threading.Wasm/target/release/host.mjs";

function assert(ok, message) {
    if (!ok) throw new Error(message);
}

async function until(condition) {
    const start = performance.now();
    while (!condition()) {
        if (performance.now() - start > 10000) throw new Error("Worker did not reach the barrier");
        await new Promise(resolve => setTimeout(resolve, 1));
    }
}

async function rejects(action, match) {
    try { await action(); }
    catch (error) {
        assert(match.test(String(error)), String(error));
        return;
    }
    throw new Error("Expected rejection matching " + match);
}

export async function check(options, referenceText) {
    const [expected, reference, sum, staticReference, localReference, wideReference] =
        referenceText.split(",").map((value, i) => i < 4 ? Number(value) : BigInt(value));
    // Context flow and ordinary asynchronous work must run without a threading host.
    const dispatcher = await import("./bin/Release/js/probe.js");
    assert(await dispatcher.Run(7) === 1007, "browser dispatcher without Workers");
    const atomicUrl = new URL("./bin/Release/js/atomics.js", import.meta.url);
    const local = (await import(atomicUrl)).Local();
    assert(local === localReference && local === (1n << 54n) + 2n, "local atomics " + local);
    const peerUrl = new URL("./bin/Release/js/static-peer.js", import.meta.url);
    const peer = await import(peerUrl);
    assert(peer.Read() === 1 && peer.BumpValue() === 1, "local module did not initialize");
    assert(peer.Mask === 0xffffffff && peer.IncrementMask() === 0 && peer.ExchangeMask() === 0 &&
        peer.Mask === 0xffffffff, "local uint live export");
    const runtime = (await createThreading({ ...options, poolSize: 2 })).install();
    const entries = await runtime.load(new URL("./entries.mjs", import.meta.url));
    assert(!runtime.canBlock && runtime.id === 1 && !("abi" in runtime), "host identity");
    assert(runtime.words.length === 1024 && runtime.words.buffer instanceof SharedArrayBuffer, "shared words");
    await checkVectors(runtime, entries);
    const direct = runtime.address({ $arr: runtime.words, $index: 17 });
    const slice = runtime.address({ $arr: runtime.words.subarray(16, 20), $index: 1 });
    assert(direct === slice && slice.add(42) === 42 && direct.read() === 42, "sliced atomic address");
    // A subclass can expose a single word. Its element aliases the original
    // address, while the result of Interlocked.Increment is an independent number.
    class Counter extends Int32Array {}
    const cell = new Counter(runtime.words.buffer, runtime.words.byteOffset + 17 * Counter.BYTES_PER_ELEMENT, 1);
    assert(runtime.address({ $arr: cell, $index: 0 }) === direct, "subclass changed the atomic address");
    const atomic = await runtime.load(atomicUrl);
    direct.exchange(2147483647);
    const saved = atomic.Increment(cell);
    assert(saved === -2147483648 && direct.read() === saved, "signed atomic result on a one-word view");
    assert(await runtime.start(entries.ticket, 17).done === saved + 1 && cell[0] === saved + 1,
        "Worker update did not reach the original word");
    await rejects(() => runtime.address({ $arr: runtime.words.subarray(16, 20), $index: 4 }), /RangeError/);
    assert(runtime.exchange(0, 4) === 0 && runtime.compareExchange(0, 42, 4) === 4, "successful CAS");
    assert(runtime.compareExchange(0, 3, 4) === 42 && runtime.exchange(0, 0) === 42, "failed CAS");
    assert(runtime.add(0, 2147483647) === 2147483647 && runtime.add(0, 1) === -2147483648, "wrapping add");
    runtime.exchange(0, 0);
    await rejects(() => runtime.exit(0), /does not own/);
    await rejects(() => runtime.wait(0, 1), /does not own/);
    await rejects(() => runtime.pulse(1), /does not own/);
    await rejects(() => runtime.enter(-1, 0), /RangeError/);
    assert(runtime.monitor(2) === runtime.monitor(2) && runtime.monitorId({}) === -1, "monitor identity");
    await rejects(() => runtime.read(-1), /RangeError/);
    await rejects(() => runtime.start(() => {}), /static export/);
    await rejects(() => runtime.start(entries.increment, Promise.resolve(0)), /shared object/);
    const workers = Array.from({ length: 4 }, () => runtime.start(entries.increment, 10000));
    const ids = await Promise.all(workers.map(w => w.done));
    assert(new Set(ids).size === workers.length && workers.every((w, i) => w.id === ids[i]),
        `Worker identities expected ${workers.map(w => w.id)}, actual ${ids}`);
    assert(runtime.read(0) === 40000 && runtime.read(1) === 40000, "lost update");
    assert(workers.every(w => w.join(0) && w.state === 3 && !w.cancel()), "release");
    runtime.enter(2);
    await rejects(() => runtime.wait(2, 0), /event loop/);
    assert(runtime.owns(2), "main thread lost monitor");
    const attempt = runtime.start(entries.tryEnter);
    assert(!attempt.join(0), "early poll");
    await rejects(() => attempt.join(), /event loop/);
    assert(!await attempt.done, "timeout acquired monitor");
    assert(runtime.pulse(2) === 0, "pulse saved");
    runtime.exit(2);
    assert(await runtime.start(entries.expire).done, "wait timeout");
    const queue = [];
    for (let i = 1; i <= 3; ++i) {
        queue.push(runtime.start(entries.listen, i));
        await until(() => runtime.read(2) === i && runtime.enter(2, 0));
        runtime.exit(2);
    }
    runtime.enter(2);
    assert(runtime.pulse(2) === 1, "pulse must wake one");
    runtime.exit(2);
    assert(await queue[0].done === 1 && runtime.read(3) === 1, "FIFO pulse");
    runtime.enter(2);
    assert(runtime.pulse(2, true) === 2, "pulse all");
    runtime.exit(2);
    await Promise.all(queue.map(w => w.done));

    const waiting = runtime.start(entries.listen, 4);
    await until(() => runtime.read(2) === 4 && runtime.enter(2, 0));
    runtime.exit(2);
    assert(waiting.cancel() && !waiting.cancel(), "cancel once");
    await rejects(() => waiting.done, /AbortError/);
    assert(waiting.state === 5 && runtime.enter(2, 0), "cancel did not restore monitor");
    runtime.exit(2);
    const nested = runtime.start(entries.nested);
    assert(await nested.done !== nested.id && runtime.read(0) === 40002, "nested Worker join");
    const state = { result: 0 };
    assert(await runtime.runMain(new URL("./entries.mjs", import.meta.url), "launchChild", state) === 7 &&
        state.result === 42, "application left a foreground child behind");
    state.result = 0;
    const starter = runtime.start(entries.launchChild, state);
    await runtime.drain();
    assert(starter.join(0) && state.result === 42, "drain missed a descendant");
    await rejects(() => runtime.start(entries.fault).done, /worker fault/);
    await rejects(() => runtime.start(entries.unbalanced).done, /holding a monitor/);
    assert(runtime.enter(4, 0), "fault left a monitor abandoned");
    runtime.exit(4);
    const bad = runtime.start(entries.uncloneable);
    await rejects(() => bad.done, /clone|serializ/i);
    assert(bad.state === 4 && bad.join(0), "uncloneable result announced success");
    runtime.enter(6);
    await rejects(() => runtime.start(entries.parentFault).done, /parent fault/);
    await until(() => runtime.enter(5, 0));
    runtime.exit(5);
    runtime.exchange(20, 0);
    await rejects(() => runtime.runMain(new URL("./entries.mjs", import.meta.url), "parentFault"), /parent fault/);
    assert(runtime.enter(5, 0), "failed entry returned before its child released the lock");
    runtime.exit(5);
    runtime.exit(6);
    assert(await runtime.start(entries.sequential, 70).done, "synchronous joins did not recycle stacks");
    const probe = await runtime.load(new URL("./bin/Release/js/threads.js", import.meta.url));
    assert(probe.IsBrowser() === true, "browser target on the main thread");
    assert(await runtime.start(probe.IsBrowser).done === true, "browser target in a Worker");
    assert(probe.BrowserTarget() === true, "target OS and processor count on the main thread");
    assert(await runtime.start(probe.BrowserTarget).done === true, "target OS and processor count in a Worker");
    runtime.enter(9);
    assert(!await runtime.start(probe.TryContended).done, "ref lockTaken changed on timeout");
    runtime.exit(9);
    const canceled = runtime.start(probe.WaitForCancellation);
    await until(() => runtime.read(14) === 1 && runtime.enter(9, 0));
    assert(canceled.cancel(), "managed waiter was not canceled");
    runtime.exit(9);
    await rejects(() => canceled.done, /AbortError/);
    assert(runtime.read(14) === 3 && runtime.enter(9, 0), "managed cancellation lost lock recursion");
    runtime.exit(9);
    const uncaught = runtime.start(probe.PropagateCancellation);
    await until(() => runtime.read(14) === 4 && runtime.enter(9, 0));
    assert(uncaught.cancel(), "unhandled cancellation did not reach waiter");
    runtime.exit(9);
    await rejects(() => uncaught.done, /AbortError/);
    assert(uncaught.state === 5, "unhandled cancellation reported as a fault");
    const actual = await runtime.start(probe.Run).done;
    assert(actual === expected && expected === 12000, `CoreCLR ${expected}, SharpJs ${actual}`);
    const app = new URL("./bin/Release/js/shared.js", import.meta.url);
    const shared = await runtime.runMain(app, "Share");
    assert(shared === reference && shared === 3043, "managed graph " + shared);
    const wide = await runtime.runMain(atomicUrl, "Run");
    assert(wide === wideReference && wide === (1n << 54n) + 2000n, "shared atomics " + wide);
    const decimal = await runtime.runMain(atomicUrl, "Price", [1200, 0, 0, 4 << 16]);
    assert(Array.isArray(decimal) && Object.isFrozen(decimal) && decimal.toString() === "0.1201" &&
        decimal.equals([1201, 0, 0, 4 << 16]), "Worker returned a plain array instead of the decimal carrier");
    const next = await runtime.runMain(atomicUrl, "Price", decimal);
    assert(Object.getPrototypeOf(next) === Object.getPrototypeOf(decimal) && next.toString() === "0.1202" &&
        decimal.toString() === "0.1201", "immutable decimal round trip");
    const prices = await runtime.runMain(atomicUrl, "Prices", decimal);
    assert(prices[0] === prices[1] && prices[0][1] === null && Object.isFrozen(prices[0][0]) &&
        prices[0][0].equals(decimal) && Object.getPrototypeOf(prices[0][2]) === Object.getPrototypeOf(next) &&
        prices[0][2].equals(next) && Object.isFrozen(prices[0][2]), "nested decimal layout or array alias lost");
    const total = await runtime.runMain(app, "Pool");
    assert(total === sum && total === 357, "managed pool " + total);
    assert(runtime.pool.created === 2 && runtime.pool.completed === 101, "Worker pool did not reuse its threads");
    const pooledPrices = await runtime.queue(atomic.Prices, decimal).done;
    assert(pooledPrices[0] === pooledPrices[1] && pooledPrices[0][2].equals(next) &&
        Object.isFrozen(pooledPrices[0][2]), "pool clone lost immutable layout");
    const waitingMain = runtime.runMain(app, "MainWait");
    await until(() => runtime.read(30) === 1 && runtime.enter(9, 0));
    await new Promise(resolve => setTimeout(resolve, 10));
    assert(runtime.read(30) === 1, "application continued before the host signaled");
    runtime.exchange(30, 2);
    assert(runtime.pulse(9) === 1, "application was not blocked inside Monitor.Wait");
    runtime.exit(9);
    assert(await waitingMain === 42, "synchronous application Join did not complete");
    assert(await runtime.load(peerUrl) === peer, "preloaded module was replaced");
    const statics = await runtime.runMain(new URL("./bin/Release/js/statics.js", import.meta.url), "Run");
    assert(statics === 1002 && statics === staticReference && peer.Read() === statics && peer.Total === statics,
        `managed statics ${statics} method ${peer.Read()} field ${peer.Total}`);
    assert(await runtime.runMain(new URL("./bin/Release/js/statics.js", import.meta.url), "UpdateMask") &&
        peer.Mask === 0x80000000 && peer.ReadMask() === peer.Mask && peer.Wide === 0x7ff90000ffffffffn,
        "cross-module unsigned CAS or volatile export " + peer.Mask);
    assert(peer.ExchangeMask() === 0x80000000 && peer.Mask === 0xffffffff && peer.ReadMask() === peer.Mask,
        "shared uint exchange " + peer.Mask);
    assert(await runtime.runMain(peerUrl, "IncrementMask") === 0 && peer.Mask === 0, "shared uint wrap");
    assert(await runtime.collect() > 0 && runtime.pool.threads === 0, "did not collect retired realms");
    assert(await runtime.runMain(new URL("./bin/Release/js/static-peer.js", import.meta.url), "Read") === statics,
        "collection lost the static directory");
    assert(await runtime.runMain(peerUrl, "ReadWide") === 0x7ff90000ffffffffn,
        "collection mistook 64-bit integer storage for a managed reference");
    assert(probe.MainGuards() === 0, "managed main thread guards");
    await Promise.all(runtime.pending.map(handle => handle.done));
    assert(runtime.pending.length === 0, "live handles after join");
    await runtime.uninstall();
    assert(probe.JoinedAfterUninstall(), "completed thread depended on active runtime");
    assert(peer.Read() === 1 && peer.Total === 1 && peer.Mask === 0xffffffff && peer.Wide === 0xffffffffffffffffn,
        "local static storage not restored on uninstall");
    await checkReload(options, peer, peerUrl);
    await checkPool(options, app);
    await checkHeap(options);
    await checkVectorCollection(options, app, reference);
    await checkDense(options);
    const contention = await checkContention(options);
    return "browserTarget=true dispatcher=true threads=4 atomic=40000 protected=40000 FIFO=true cancellation=true nested=true reuse=70 managed=" +
        actual + " shared=" + shared + " pool=" + total + " statics=" + statics + " wide=" + wide +
        " responsive=true compensation=true recovery=true heap=true vectorGc=true pulseAll=" + contention.woken +
        " contended=" + contention.total;
}

async function checkVectorCollection(options, app, reference) {
    const runtime = (await createThreading({ ...options, heapBytes: 2048 })).install();
    try {
        const entries = await runtime.load(new URL("./entries.mjs", import.meta.url));
        const Ints = runtime.vector(Int32Array);
        const local = new Ints([1, 42, 3]).subarray(1, 2);
        const state = { view: null };
        assert(await runtime.start(entries.publishView, state).done === 320, "Worker scratch length");
        assert(await runtime.collect() === 1280, "Worker scratch storage not reclaimed");
        // No mirror of the published slice has been created on this host yet.
        assert(await runtime.queue(entries.readView, state).done === 411, "lost an unread Worker slice");
        const restored = state.view.subarray(1, 7);
        state.view = null;
        const cloned = (await runtime.queue(entries.clonedView).done).get("slice");
        await runtime.collect();
        const retained = runtime.heapBytesUsed;
        for (let i = 0; i < 12; i++) {
            const result = await runtime.queue(entries.scratchResult, 320).done;
            assert(result.length === 320 && result.self === result && result.copy[1] === 42,
                "Worker scratch result was not cloned");
            // A weak mirror of the dropped view can disappear between two
            // collections. Its descriptor may also be reclaimed in this pass.
            assert(await runtime.collect() >= 1280 && runtime.heapBytesUsed <= retained,
                "temporary Worker arrays accumulated after collection");
            assert(local[0] === 42 && restored[0] === 5 && restored[5] === 10 &&
                cloned[0] === 20 && cloned[1] === 30, "collection invalidated a retained slice");
        }
    } finally {
        await runtime.drain();
        await runtime.uninstall();
    }
    // Share allocates int[], float[] and double[] in instance initializers
    // in both the application and its children. Only static roots may survive.
    const managed = (await createThreading(options)).install();
    try {
        let retained;
        for (let i = 0; i < 3; ++i) {
            assert(await managed.runMain(app, "Share") === reference, "repeated managed graph changed");
            await managed.collect();
            retained ??= managed.heapBytesUsed;
            assert(managed.heapBytesUsed === retained, "managed Worker vectors accumulated");
        }
    } finally {
        await managed.uninstall();
    }
}

// Fill every ABI slot, including bit 63 of the monitor's contender bitmap.
async function checkContention(options) {
    const capacity = 64;
    const runtime = (await createThreading(options)).install();
    const state = { rounds: 1000, total: 0 };
    const jobs = [];
    try {
        const entries = await runtime.load(new URL("./entries.mjs", import.meta.url));
        for (let i = 0; i < capacity; ++i) jobs.push(runtime.start(entries.contend, state));
        await rejects(() => runtime.start(entries.contend, state), /capacity/);
        const gate = runtime.monitorId(state);
        const deadline = performance.now() + 30000;
        // The last participant increments before Wait. Only acquiring the
        // same gate proves it has completed the release-and-sleep handshake.
        while (runtime.read(0) !== capacity || !runtime.enter(gate, 0)) {
            assert(performance.now() < deadline && runtime.pending.length === capacity,
                "Workers at the condition barrier: " + runtime.read(0) + "/" + capacity);
            await new Promise(resolve => setTimeout(resolve, 2));
        }
        let woken;
        try { woken = runtime.pulse(gate, true); }
        finally { runtime.exit(gate); }
        assert(woken === capacity, "missed a waiter at capacity");
        const ids = await Promise.all(jobs.map(job => job.done));
        assert(new Set(ids).size === capacity, "duplicate thread identity at capacity");
        const total = state.total;
        assert(total === capacity * state.rounds && runtime.read(1) === total,
            "lost update under contention");
        assert(await runtime.start(entries.publishAgain, state).done === state &&
            state.total === total + 1, "thread slot not reusable after contention");
        return { woken, total };
    } finally {
        for (const job of jobs) job.cancel();
        await runtime.drain();
        await runtime.uninstall();
    }
}

async function checkVectors(runtime, entries) {
    const at = (view, index) => runtime.address({ $arr: view, $index: index });
    assert(!at(new Int32Array(1), 0), "private vector acquired a shared address");
    for (const type of [Int8Array, Uint8Array, Int16Array, Uint16Array, Int32Array, Uint32Array]) {
        const Vector = runtime.vector(type);
        const backing = new Vector([77, -1, 3, 99]);
        const view = backing.subarray(1, 3);
        const a = at(view, 0);
        const b = at(view, 1);
        const old = backing[1] | 0;
        assert(a.read() === old && a.compareExchange(1, 0) === old && a.exchange(42) === old,
            type.name + " previous bits");
        assert(b.compareExchange(7, 3) === 3 && a.read() === 42 && backing[2] === 7 &&
            backing[0] === 77 && backing[3] === 99, type.name + " slice or retained address");
        assert(!at(view, 2) && !at(view, -1) && !at(view, 0.5), "invalid vector index bound an address");
    }
    for (const type of [BigInt64Array, BigUint64Array]) {
        const Vector = runtime.vector(type);
        const backing = new Vector([77n, -1n, 0x7fffffffffffffffn, 99n]);
        const view = backing.subarray(1, 3);
        const a = at(view, 0);
        const b = at(view, 1);
        assert(a.read() === -1n && a.compareExchange(42n, 0n) === -1n && a.add(1n) === 0n,
            type.name + " signed comparison or unsigned wrap");
        assert(b.add(1n) === -0x8000000000000000n && b.exchange(-1n) === -0x8000000000000000n &&
            b.compareExchange(0x20000000000001n, -1n) === -1n && backing[2] === 0x20000000000001n &&
            backing[0] === 77n && backing[3] === 99n, type.name + " address offset or raw bits");
    }
    for (const type of [Float32Array, Float64Array]) {
        const Vector = runtime.vector(type);
        const backing = new Vector([77, -0, 1, 99]);
        const view = backing.subarray(1, 3);
        const a = at(view, 0);
        const b = at(view, 1);
        assert(Object.is(a.compareExchange(2, 0), -0) && Object.is(a.read(), -0), "CAS ignored the sign of zero");
        assert(Object.is(a.compareExchange(2, -0), -0) && backing[1] === 2, "CAS missed negative zero");
        assert(b.exchange(NaN) === 1 && Number.isNaN(b.exchange(Infinity)), "floating value lost");
        assert(b.compareExchange(1 / 3, Infinity) === Infinity &&
            b.read() === (type === Float32Array ? Math.fround(1 / 3) : 1 / 3), "incorrect float width");
        assert(await runtime.start(entries.exchangeSlice, view).done === 2 &&
            Object.is(a.read(), -0) && backing[0] === 77 && backing[3] === 99, type.name + " Worker slice");
    }
}

async function checkReload(options, peer, peerUrl) {
    const url = new URL("./bin/Release/js/statics.js", import.meta.url);
    for (let i = 0; i < 2; ++i) {
        const runtime = (await createThreading(options)).install();
        const root = await runtime.load(url);
        assert(peer.Read() === 1 && peer.Total === 1, "stale state in cached dependency");
        // The original module has already mutated its value-type field. Each
        // heap must start with a fresh zero value and keep the local copy intact.
        assert(peer.BumpValue() === 1 && await runtime.runMain(peerUrl, "BumpValue") === 2 &&
            peer.BumpValue() === 3, "mutable static default leaked across runtimes");
        assert(root.Touch() === 11 && root.Touch() === 12, "lazy initializer did not rebind");
        assert(await runtime.runMain(url, "Touch") === 13, "Worker used different lazy storage");
        assert(root.Touch() === 14, "main realm lost lazy storage");
        assert(await runtime.runMain(peerUrl, "Bump") === 2 && peer.Total === 2 && peer.Read() === 2,
            "cached ESM exports diverged from Worker storage");
        assert(await runtime.load(url) === root && peer.Total === 2, "second load repeated initialization");
        await runtime.uninstall();
        assert(peer.BumpValue() === i + 2, "uninstall changed the original local struct");
    }
}

async function checkPool(options, app) {
    const runtime = (await createThreading({ ...options, poolSize: 1 })).install();
    const entries = await runtime.load(new URL("./entries.mjs", import.meta.url));
    assert(await runtime.runMain(app, "RecursivePool") === 42 && runtime.pool.created === 2,
        "single-thread pool starved a queued child");
    await until(() => runtime.pool.threads === 1);
    const running = runtime.queue(entries.holdPool);
    await until(() => runtime.read(35) === 1);
    const head = runtime.queue(entries.ticket, 36);
    const jobs = Array.from({ length: 80 }, () => runtime.queue(entries.increment, 1));
    const tail = runtime.queue(entries.ticket, 36);
    assert(runtime.pool.pending === 82 && runtime.pool.active === 1 && runtime.pool.threads === 1,
        "queued jobs occupied a thread slot");
    await rejects(() => runtime.uninstall(), /running/);
    await rejects(() => runtime.collect(), /running/);
    for (const canceled of [head, jobs.splice(20, 1)[0], tail]) {
        assert(canceled.cancel() && !canceled.cancel(), "queued cancellation");
        await rejects(() => canceled.done, /AbortError/);
    }
    assert(runtime.pool.pending === 79, "wrong count after cancellation");
    const tickets = Array.from({ length: 40 }, () => runtime.queue(entries.ticket, 36).done);
    assert(running.cancel() && !running.cancel(), "running cancellation");
    await rejects(() => running.done, /AbortError/);
    const ids = await Promise.all(jobs.map(job => job.done));
    assert(new Set(ids).size === 1 && runtime.read(0) === 79 && !jobs[0].cancel(), "queue recovery");
    assert((await Promise.all(tickets)).every((number, i) => number === i + 1) &&
        runtime.pool.pending === 0, "canceled head or tail broke FIFO ordering");
    await rejects(() => runtime.queue(entries.fault).done, /worker fault/);
    assert(runtime.enter(4, 0), "job rejected before the broker released its abandoned lock");
    runtime.exit(4);
    await rejects(() => runtime.queue(entries.unbalanced).done, /holding a monitor/);
    assert(runtime.enter(4, 0), "pool abandoned monitor");
    runtime.exit(4);
    await rejects(() => runtime.queue(entries.uncloneable).done, /clone|serializ/i);
    await rejects(() => runtime.queue(entries.lockOnClone).done, /holding a monitor/);
    assert(runtime.enter(4, 0), "result serialization abandoned a monitor");
    runtime.exit(4);
    await rejects(() => runtime.queue(entries.faultWithStackGetter).done, /callback fault/);
    const bytes = await runtime.queue(entries.bytes, 65536).done;
    assert(bytes instanceof Uint8Array && bytes.length === 65536 && bytes[0] === 7 && bytes[65535] === 42,
        "typed result changed in transit");
    await rejects(() => runtime.runMain(app, "FaultPool"), /Unhandled ThreadPool/);
    // A failed application must finish draining, even when a queued callback
    // also fails. Neither failure may leak into the next application.
    const failure = await runtime.runMain(app, "FaultEntryAndPool").catch(error => error);
    assert(failure instanceof AggregateError && /application entry fault/.test(failure.cause) &&
        failure.errors[0] === failure.cause && /managed pool fault/.test(failure.errors[1]) &&
        runtime.pool.threads === 0, "lost entry or callback failure, or Worker still retiring: " + failure);
    await runtime.drain();
    assert(await runtime.queue(entries.increment, 1).done !== ids[0] && runtime.read(0) === 80,
        "faulted Worker reused");
    await runtime.drain();
    const canceledMain = new AbortController();
    const wait = runtime.runMain(app, "MainWait", null, { signal: canceledMain.signal });
    await until(() => runtime.read(30) === 1);
    canceledMain.abort();
    await rejects(() => wait, /AbortError/);
    await rejects(() => runtime.runMain(app, "MainWait", null, { signal: canceledMain.signal }), /AbortError/);
    await Promise.all([runtime.uninstall(), runtime.uninstall()]);
    assert(runtime.pool.threads === 0 && runtime.pool.pending === 0, "pool shutdown");
    await rejects(() => runtime.queue(entries.increment, 1), /uninstalled/);
    await rejects(() => runtime.install(), /uninstalled/);

    let remaining = 65;
    const Worker = options.Worker ?? globalThis.Worker;
    const retry = (await createThreading({ ...options, poolSize: 1, Worker: class extends Worker {
        constructor(...args) {
            if (remaining-- > 0) throw new Error("pool startup failed");
            super(...args);
        }
    } })).install();
    await retry.load(new URL("./entries.mjs", import.meta.url));
    for (let i = 0; i < 65; ++i) await rejects(() => retry.queue(entries.increment, 1).done, /pool startup failed/);
    assert(await retry.queue(entries.increment, 1).done > 1 && retry.read(0) === 1, "startup failure leaked slots");
    await retry.uninstall();
}

async function checkHeap(options) {
    await rejects(() => createThreading({ ...options, heapBytes: 1025 }), /eight-byte/);
    await rejects(() => createThreading({ ...options, poolSize: 0 }), /poolSize/);
    const runtime = (await createThreading({ ...options, heapBytes: 2048 })).install();
    const entries = await runtime.load(new URL("./entries.mjs", import.meta.url));
    const nested = { value: 4 };
    const before = runtime.heapBytesUsed;
    let reads = 0;
    for (const bad of [Symbol(), () => {}, Object.freeze({ n: 1 }), [,,], Object.assign([1], { "01": 2 }),
        { get field() { ++reads; } }])
        await rejects(() => runtime.queue(entries.updateGraph, { nested, bad }), /TypeError/);
    await rejects(() => runtime.start(entries.updateGraph, { nested, text: "x".repeat(2000) }), /exhausted/);
    assert(reads === 0 && Object.getOwnPropertyDescriptor(nested, "value").writable &&
        runtime.heapBytesUsed === before && runtime.pool.created === 0, "partial publication after validation failure");
    const counter = { total: 0 };
    assert(await runtime.start(entries.publishAgain, counter).done === counter &&
        await runtime.queue(entries.publishAgain, counter).done === counter && counter.total === 2,
        "returning a published reference detached the caller's object");
    const a = { text: "你好\ud800" };
    const root = { a, b: a, items: [a, null], large: 1n << 110n, nan: NaN, zero: -0, flag: true,
        missing: undefined, nothing: null };
    root.self = root;
    await runtime.start(entries.updateGraph, root).done;
    assert(a.text === "你好\ud800!" && root.items[1].owner === root && root.items[1].alias === a &&
        root.large === (1n << 110n) + 1n, "new Worker objects lost aliases");
    await rejects(() => root.items.push(null), /TypeError/);
    const slot = runtime.monitorId(a);
    for (let i = 0; i < 20; ++i) {
        const old = runtime.heapBytesUsed;
        a.text = "a".repeat(240);
        a.text = "b".repeat(240);
        a.text = "hello " + i;
        const released = await runtime.collect();
        assert(released >= 960 && runtime.heapBytesUsed <= old + 32, "shared arena leaked strings");
        assert(runtime.monitorId(root.b) === slot && a.text === "hello " + i &&
            root.items[1].owner === root && root.items[1].alias === a, "collection broke graph identity");
    }
    a.text = "你好\ud800";
    root.large = 1n << 110n;
    await runtime.queue(entries.updateGraph, root).done;
    assert(root.items[1].owner === root && root.items[1].alias === a, "recycled range not shared with new Workers");
    await runtime.uninstall();
}

async function checkDense(options) {
    // The payload fits in 4 KiB only when indices are implicit. Exercise both
    // publishers and readers again after a collection and a Worker restart.
    const runtime = (await createThreading({ ...options, heapBytes: 4096 })).install();
    const entries = await runtime.load(new URL("./entries.mjs", import.meta.url));
    const marker = { name: "42", value: 42n, ["__proto__"]: 1, constructor: 2 };
    const items = Array(384).fill(marker);
    const state = { items, marker, empty: [] };
    items[1] = items;
    for (let i = 0; i < 2; ++i) {
        items[383] = marker;
        assert(await runtime.queue(entries.updateDense, state).done === items &&
            items[383] === state.empty && items[0] === marker && items[1] === items, "dense array round trip");
        await runtime.collect();
    }
    const before = runtime.heapBytesUsed;
    const cell = runtime.address({ $arr: items, $index: 10 });
    assert(cell.compareExchange(items, marker) === marker && items[10] === items &&
        cell.exchange(marker) === items, "dense atomic reference");
    marker.name = "42";
    marker.value = 42n;
    const field = (target, name) => ({ get: () => target[name] });
    const proto = runtime.fieldReference(marker, "__proto__", field);
    const constructor = runtime.fieldReference(marker, "constructor", field);
    assert(runtime.address(proto).add(2) === 3 && runtime.address(constructor).add(2) === 4 &&
        marker.__proto__ === 3 && marker.constructor === 4 && Object.getPrototypeOf(marker) === Object.prototype,
        "field name confused with a prototype member");
    for (let i = 0; i < 100; ++i) {
        items[10] = undefined;
        items[10] = null;
        items[10] = i;
        items[10] = true;
        items[10] = marker;
    }
    assert(items[10] === marker && runtime.heapBytesUsed === before, "known values reallocated shared storage");
    await runtime.uninstall();
}
