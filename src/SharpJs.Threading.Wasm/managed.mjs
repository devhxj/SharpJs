const declarations = Symbol.for("SharpJs.Threading.Modules.v3");
const emptyModules = new Map();
const catalogs = new WeakMap();

function modules() {
    return globalThis[declarations] ?? emptyModules;
}

// WorkerModule.Register appends one immutable declaration per evaluated URL.
// Index only ESM identities here. Heap addresses, static initialization and
// captured receivers belong to a particular installation or invocation.
export function catalog() {
    const source = modules();
    let index = catalogs.get(source);
    if (!index) {
        index = { owners: new Map(), prototypes: new WeakMap(), methods: new Map(), readers: new Map(),
            depths: new Set(), hasImmutable: false };
        catalogs.set(source, index);
    }
    if (index.owners.size === source.size) return index;
    for (const [href, api] of source) {
        if (index.owners.has(href)) continue;
        const owner = { href, api, types: new Map() };
        index.owners.set(href, owner);
        // Modules from one compilation share the BCL metadata and lock tables.
        if (!index.readers.has(api.Read)) index.readers.set(api.Read, owner);
        index.depths.add(api.Depth);
        for (const row of api.Types) {
            owner.types.set(row[0], row);
            const [type, prototype, , fields, immutable] = row;
            index.prototypes.set(prototype, { href, api, type, wide: new Set(fields), immutable });
            if (immutable) index.hasImmutable = true;
        }
        for (const [key, type, fn] of api.Entries) {
            let methods = index.methods.get(key);
            if (!methods) index.methods.set(key, methods = []);
            methods.push({ href, api, type, fn });
        }
    }
    return index;
}

// No Worker can load another Worker's ESM bindings. A module registers
// explicit storage locations and runs each closed type initializer once in
// the arena. Thread-local fields and compiler caches stay in the module.
export function createStatics(heap, thread, canBlock, blocking) {
    const registered = new WeakMap();
    const bindings = [];
    const exported = [];
    const states = heap.header;
    const ready = -1;
    const failed = -2;

    // ESM caches belong to the realm. An application can be imported before
    // install(), or its dependencies may belong to a previous installation.
    // Replay only the reachable declarations, once per heap, in import order.
    function register(url, declarations) {
        if (!declarations) return;
        const prior = registered.get(declarations);
        if (prior) {
            if ("error" in prior) throw prior.error;
            return;
        }
        const state = {};
        registered.set(declarations, state);
        try {
            for (const [type, owner, fields, defaults] of declarations.Statics) {
                // The collector needs to distinguish untagged i8 from a
                // reference even if the declaring module only ran on a Worker.
                // Projection callbacks always stay local to this realm.
                const key = JSON.stringify([url, type, fields.map(([name, storage, wide]) => [name, storage, wide])]);
                for (const binding of heap.bindStatics(key, owner, fields, defaults)) {
                    bindings.push(binding);
                    if (binding.refresh) exported.push(binding.refresh);
                }
            }
            for (const path of declarations.Peers) {
                const href = new URL(path, url).href;
                register(href, modules().get(href));
            }
            declarations.Startup?.();
        } catch (error) {
            state.error = error;
            throw error;
        }
    }

    function initialize(url, type, body) {
        const state = heap.initializer(JSON.stringify([url, type]));
        for (;;) {
            const owner = Atomics.compareExchange(states, state, 0, thread);
            if (owner === ready || owner === thread) return;
            if (owner === failed) throw new Error("Static initializer failed in another Worker for " + type);
            if (owner === 0) break;
            if (!canBlock) throw new Error("Static initialization would block the main event loop");
            blocking(-1, () => Atomics.wait(states, state, owner));
        }
        let status = failed;
        try {
            body();
            status = ready;
        } finally {
            Atomics.store(states, state, status);
            Atomics.notify(states, state);
        }
    }

    function abandon(owner) {
        // A forced termination may bypass finally. Wake every waiter on the
        // abandoned initializer and never retry its partially executed body.
        for (let id = Atomics.load(states, 2); id; id = states[id * 2]) {
            const state = id * 2 + 1;
            if (Atomics.compareExchange(states, state, owner, failed) === owner)
                Atomics.notify(states, state);
        }
    }

    return {
        register, initialize, abandon,
        load(url) { register(url, modules().get(url)); },
        refresh() { for (const update of exported) update(); },
        detach() {
            for (const binding of bindings) binding.detach();
            bindings.length = exported.length = 0;
        }
    };
}

// Resolve the identity of the actual delegate implementation. Two independent
// applications may define the same CLR type in different module graphs.
export function capture(heap, binding, type, argument, context) {
    const method = catalog().methods.get(binding.Key)?.find(m => m.type === type && m.fn === binding.Entry);
    if (!method) throw new TypeError("No registered Worker entry for this delegate");
    const entry = { href: method.href, key: binding.Key, type, captured: binding.Captured };
    const values = [binding.Target, argument];
    // The key is a shared object. The map itself remains a per-job snapshot.
    if (context) for (const [key, value] of context) values.push(key, value);
    const inputs = heap.publish(values);
    return { entry, inputs, modules: heap.dependencies };
}

export function invoke(heap, request, exports) {
    const { entry, inputs } = request;
    if (entry.key === undefined) {
        const fn = exports[entry.name];
        if (typeof fn !== "function") throw new TypeError("Missing Worker export " + entry.name);
        return fn(heap.decode(inputs[0]));
    }
    const method = catalog().methods.get(entry.key)?.find(m => m.href === entry.href && m.type === entry.type);
    if (!method) throw new Error("Missing registered Worker method " + entry.key);
    const context = inputs.length > 2 ? new Map() : null;
    for (let i = 2; i < inputs.length; i += 2)
        context.set(heap.decode(inputs[i]), heap.decode(inputs[i + 1]));
    const fn = entry.captured ? method.fn.bind(null, heap.decode(inputs[0])) : method.fn;
    return method.api.Invoke(context, fn, heap.decode(inputs[1]));
}
