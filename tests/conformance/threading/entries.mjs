const runtime = globalThis[Symbol.for("SharpJs.Threading.v1")];

export function increment(n) {
    for (let i = 0; i < n; ++i) {
        runtime.add(0, 1);
        runtime.enter(0);
        try { ++runtime.words[1]; }
        finally { runtime.exit(0); }
    }
    return runtime.id;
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
