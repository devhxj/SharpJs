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

export async function check(options, [expected, reference, sum, staticReference]) {
    // Context flow and ordinary asynchronous work must run without a threading host.
    const dispatcher = await import("./bin/Release/js/probe.js");
    assert(await dispatcher.Run(7) === 1007, "browser dispatcher without Workers");
    const peerUrl = new URL("./bin/Release/js/static-peer.js", import.meta.url);
    const peer = await import(peerUrl);
    assert(peer.Read() === 1 && peer.BumpValue() === 1, "local module did not initialize");
    const runtime = (await createThreading({ ...options, poolSize: 2 })).install();
    const entries = await runtime.load(new URL("./entries.mjs", import.meta.url));
    assert(!runtime.canBlock && runtime.id === 1 && !("abi" in runtime), "host identity");
    assert(runtime.words.length === 1024 && runtime.words.buffer instanceof SharedArrayBuffer, "shared words");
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
    const total = await runtime.runMain(app, "Pool");
    assert(total === sum && total === 357, "managed pool " + total);
    assert(runtime.pool.created === 2 && runtime.pool.completed === 101, "Worker pool did not reuse its threads");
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
    assert(await runtime.collect() > 0 && runtime.pool.threads === 0, "did not collect retired realms");
    assert(await runtime.runMain(new URL("./bin/Release/js/static-peer.js", import.meta.url), "Read") === statics,
        "collection lost the static directory");
    assert(probe.MainGuards() === 0, "managed main thread guards");
    await Promise.all(runtime.pending.map(handle => handle.done));
    assert(runtime.pending.length === 0, "live handles after join");
    await runtime.uninstall();
    assert(probe.JoinedAfterUninstall(), "completed thread depended on active runtime");
    assert(peer.Read() === 1 && peer.Total === 1, "local static storage not restored on uninstall");
    await checkReload(options, peer, peerUrl);
    await checkPool(options, app);
    await checkHeap(options);
    return "browserTarget=true dispatcher=true threads=4 atomic=40000 protected=40000 FIFO=true cancellation=true nested=true reuse=70 managed=" +
        actual + " shared=" + shared + " pool=" + total + " statics=" + statics +
        " responsive=true compensation=true recovery=true heap=true";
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
    const jobs = Array.from({ length: 80 }, () => runtime.queue(entries.increment, 1));
    assert(runtime.pool.pending === 80 && runtime.pool.active === 1 && runtime.pool.threads === 1,
        "queued jobs occupied a thread slot");
    await rejects(() => runtime.uninstall(), /running/);
    await rejects(() => runtime.collect(), /running/);
    const canceled = jobs.splice(20, 1)[0];
    assert(canceled.cancel() && !canceled.cancel(), "queued cancellation");
    await rejects(() => canceled.done, /AbortError/);
    assert(running.cancel() && !running.cancel(), "running cancellation");
    await rejects(() => running.done, /AbortError/);
    const ids = await Promise.all(jobs.map(job => job.done));
    assert(new Set(ids).size === 1 && runtime.read(0) === 79 && !jobs[0].cancel(), "queue recovery");
    await rejects(() => runtime.queue(entries.fault).done, /worker fault/);
    await rejects(() => runtime.queue(entries.unbalanced).done, /holding a monitor/);
    assert(runtime.enter(4, 0), "pool abandoned monitor");
    runtime.exit(4);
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
    for (const bad of [Symbol(), () => {}, Object.freeze({ n: 1 }), [,,], { get field() { ++reads; } }])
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
