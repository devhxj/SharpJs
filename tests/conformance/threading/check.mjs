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

export async function check(options, expected) {
    // Context flow and ordinary asynchronous work must run without a threading host.
    const dispatcher = await import("./bin/Release/js/probe.js");
    assert(await dispatcher.Run(7) === 1007, "browser dispatcher without Workers");
    const runtime = (await createThreading(options)).install();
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
    await rejects(() => runtime.start(entries.increment, {}), /primitive/);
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
    assert(probe.MainGuards() === 0, "managed main thread guards");
    await Promise.all(runtime.pending.map(handle => handle.done));
    assert(runtime.pending.length === 0, "live handles after join");
    runtime.uninstall();
    assert(probe.JoinedAfterUninstall(), "completed thread depended on active runtime");
    return "browserTarget=true dispatcher=true threads=4 atomic=40000 protected=40000 FIFO=true cancellation=true nested=true reuse=70 managed=" + actual;
}
