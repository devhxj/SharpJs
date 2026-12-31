const runtime = globalThis[Symbol.for("SharpJs.Threading.v2")];

export function increment(n) {
    for (let i = 0; i < n; ++i) {
        runtime.add(0, 1);
        runtime.enter(0);
        try { ++runtime.words[1]; }
        finally { runtime.exit(0); }
    }
    return runtime.id;
}

export function updateGraph(root) {
    if (root !== root.self || root.a !== root.b || root.items[0] !== root.a ||
        root.a.text !== "你好\ud800" || root.large !== 1n << 110n ||
        !Number.isNaN(root.nan) || !Object.is(root.zero, -0) || root.flag !== true ||
        root.missing !== undefined || root.nothing !== null)
        throw new Error("a shared field lost its value or identity");
    root.b.text += "!";
    root.items[1] = { owner: root, alias: root.items[0] };
    root.large++;
}

export async function holdPool() {
    runtime.exchange(35, 1);
    while (runtime.read(35) === 1 && !runtime.cancellationRequested)
        await new Promise(resolve => setTimeout(resolve, 1));
    return runtime.id;
}

export function launchChild(state) {
    runtime.start(writeLater, state);
    return 7;
}

export async function writeLater(state) {
    // The creator can return before its child starts. Only the broker can
    // wait for this child once the creating realm has been terminated.
    await new Promise(resolve => setTimeout(resolve, 20));
    state.result = 42;
}

export function publishAgain(state) {
    state.total++;
    return state;
}

export function listen(index) {
    runtime.enter(2);
    runtime.enter(2);
    try {
        runtime.add(2, 1);
        const signaled = runtime.wait(2, 10000);
        if (!signaled || !runtime.owns(2)) throw new Error("wait failed to reacquire");
        runtime.exchange(3, index);
        return index;
    } finally {
        runtime.exit(2);
        if (!runtime.owns(2)) throw new Error("recursion depth lost");
        runtime.exit(2);
    }
}

export function expire() {
    runtime.enter(2);
    try { return !runtime.wait(2, 20) && runtime.owns(2); }
    finally { runtime.exit(2); }
}

export function tryEnter() {
    if (!runtime.enter(2, 30)) return false;
    runtime.exit(2);
    return true;
}

export function nested() {
    const child = runtime.start(increment, 2);
    if (!child.join(10000) || child.state !== 3) throw new Error("nested join failed");
    return child.id;
}

export function fault() {
    runtime.enter(4);
    throw new Error("worker fault");
}

export function unbalanced() {
    runtime.enter(4);
}

export function uncloneable() {
    return () => 42;
}

export async function sequential(count) {
    const handles = [];
    for (let i = 0; i < count; ++i) {
        const child = runtime.start(increment, 0);
        if (!child.join(10000)) throw new Error("synchronous join timed out");
        handles.push(child);
    }
    // This is the first time a MessagePort callback can run. Each earlier
    // synchronous join must already have made its slot available for reuse.
    for (const child of handles)
        if (await child.done !== child.id || child.state !== 3 || !child.join(0) || child.cancel()) return false;
    return true;
}

export function holdWhileParentFails() {
    runtime.enter(5);
    runtime.exchange(20, 1);
    runtime.enter(6);
    runtime.exit(6);
    runtime.exit(5);
}

export async function parentFault() {
    runtime.start(holdWhileParentFails);
    while (!runtime.read(20)) await new Promise(resolve => setTimeout(resolve, 1));
    throw new Error("parent fault");
}
