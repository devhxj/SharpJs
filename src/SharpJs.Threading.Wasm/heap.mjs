// Each runtime owns one bounded arena. Addresses are eight-byte cell offsets,
// never JS property names, process pointers or offsets in the WASM stacks.
// A number occupies its IEEE-754 bits. Canonicalizing NaN leaves the other
// quiet NaN payloads available for tags, so a single atomic load always reads
// both the kind and the value, even when another Worker changes a reference.
const kind = 0xffffffff00000000n;
const reference = 0x7ff9000000000000n;
const text = 0x7ffa000000000000n;
const integer = 0x7ffb000000000000n;
const token = 0x7ffc000000000000n;
const special = 0x7ffd000000000000n;
const constants = [null, undefined, false, true];
const bits = new DataView(new ArrayBuffer(8));
const vectors = new Map([Int8Array, Uint8Array, Int16Array, Uint16Array, Int32Array,
    Uint32Array, Float32Array, Float64Array].map(type => [type.name, type]));
const declarations = Symbol.for("SharpJs.Threading.Modules.v2");
const emptyModules = new Map();

export function modules() {
    return globalThis[declarations] ?? emptyModules;
}

export function createArena(bytes) {
    if (!Number.isSafeInteger(bytes) || bytes < 1024 || bytes > 0x7ffffff8 || bytes % 8)
        throw new RangeError("heapBytes must be an eight-byte multiple between 1024 and 2147483640");
    const buffer = new SharedArrayBuffer(bytes);
    // Objects grow from the front. Raw TypedArray bytes grow from the back.
    // A subarray can outlive its original JS view, so do not relocate it.
    new BigUint64Array(buffer)[0] = (BigInt(bytes / 8) << 32n) | 2n;
    return { buffer, gaps: null };
}

function numberBits(value) {
    if (Number.isNaN(value)) return 0x7ff8000000000000n;
    bits.setFloat64(0, value);
    return bits.getBigUint64(0);
}

function textCells(length) {
    return Math.ceil((length + 2) / 4);
}

// Only metadata created by the BCL participates. Descriptors are immutable,
// contain no functions and never serialize user fields, accessors or toJSON.
function describe(value) {
    const prototype = Object.getPrototypeOf(value);
    let unsupported;
    for (const [href, api] of modules()) {
        const layout = api.Read(value);
        const type = api.Types.find(row => row[1] === prototype);
        if (type || layout.TypeName != null) {
            const boxed = api.Boxed(value);
            const array = Array.isArray(value) || ArrayBuffer.isView(value);
            if (!type && !boxed && !array && layout.TypeName !== "System.Object") {
                // Modules in the same graph read the same BCL metadata. Only
                // the declaring module owns the prototype and copy operation.
                unsupported = layout.TypeName;
                continue;
            }
            if (layout.HostConstructor || layout.Task || layout.TaskSource || layout.EnumMap ||
                (layout.ElementBox != null && typeof layout.ElementBox !== "string"))
                throw new TypeError("Unsupported shared layout " + layout.TypeName);
            const facts = {};
            for (const name of ["TypeName", "DisplayName", "Types", "ReferenceType", "PrimitiveSources",
                "CopyElements", "ElementBox", "NullableElement", "Dimensions", "MemoryFormat", "ByteStride",
                "InlineArray", "Tuple"])
                if (layout[name] != null && layout[name] !== false && layout[name] !== 0) facts[name] = layout[name];
            return { href, type: type?.[0], boxed, facts };
        }
    }
    if (unsupported) throw new TypeError("Cannot share runtime-owned state " + unsupported);
    if (!Array.isArray(value) && !ArrayBuffer.isView(value) && prototype !== Object.prototype && prototype !== null)
        throw new TypeError("A shared object must have a registered managed prototype or plain data fields");
    return { bare: prototype === null };
}

function integerAddress(view, index) {
    const signed = value => view instanceof Uint32Array ? value | 0 : value;
    return {
        read: () => signed(Atomics.load(view, index)),
        add: n => (Atomics.add(view, index, n) + n) | 0,
        exchange: n => signed(Atomics.exchange(view, index, n)),
        compareExchange: (n, expected) => signed(Atomics.compareExchange(view, index, expected, n))
    };
}

// Atomics accepts integer views. Use a view over exactly one element so a
// nonzero byteOffset and the sign of zero survive both exchange operations.
function floatingAddress(view, index) {
    const single = view instanceof Float32Array;
    const type = single ? Uint32Array : BigUint64Array;
    const at = new type(view.buffer, view.byteOffset + index * type.BYTES_PER_ELEMENT, 1);
    const number = new view.constructor(1);
    const raw = new type(number.buffer);
    function encode(value) { number[0] = value; return raw[0]; }
    function decode(value) { raw[0] = value; return number[0]; }
    return {
        read: () => decode(Atomics.load(at, 0)),
        exchange: n => decode(Atomics.exchange(at, 0, encode(n))),
        compareExchange: (n, expected) => decode(Atomics.compareExchange(at, 0, encode(expected), encode(n)))
    };
}

class Field {
    constructor(heap, index, sync, receiver) {
        this.heap = heap;
        this.index = index;
        this.sync = sync;
        // A saved interior address or descriptor keeps the receiver alive.
        this.receiver = receiver;
    }

    read() { return this.heap.decode(Atomics.load(this.heap.cells, this.index)); }
    write(value) {
        Atomics.store(this.heap.cells, this.index, this.heap.encode(value));
        this.sync?.(value);
    }
    exchange(value) {
        const old = this.heap.decode(Atomics.exchange(this.heap.cells, this.index, this.heap.encode(value)));
        this.sync?.(value);
        return old;
    }
    compareExchange(value, expected) {
        const cells = this.heap.cells;
        let replacement;
        for (;;) {
            const before = Atomics.load(cells, this.index);
            const old = this.heap.decode(before);
            if (!Object.is(old, expected)) return old;
            // An unmatched comparand must not publish the proposed object.
            replacement ??= this.heap.encode(value);
            if (Atomics.compareExchange(cells, this.index, before, replacement) === before) {
                this.sync?.(value);
                return old;
            }
        }
    }
    add(n) {
        const cells = this.heap.cells;
        for (;;) {
            const before = Atomics.load(cells, this.index);
            const value = (this.heap.decode(before) + n) | 0;
            if (Atomics.compareExchange(cells, this.index, before, numberBits(value)) === before) {
                this.sync?.(value);
                return value;
            }
        }
    }
}

export function createHeap(region, words, locks) {
    const arena = region.buffer;
    const cells = new BigUint64Array(arena);
    const header = new Int32Array(arena);
    const objects = new WeakMap();
    const mirrors = new Map();
    const addresses = new WeakMap();
    const statics = new WeakMap();
    const constructors = new WeakMap();
    const strings = new Map();
    const dependencies = new Set();
    const collected = new FinalizationRegistry(id => {
        if (!mirrors.get(id)?.deref()) mirrors.delete(id);
    });

    // Only an idle broker may rebuild the free list. During normal operation
    // all Workers advance a gap cursor with CAS, without an allocator lock.
    function reserve(count, vector = false) {
        const gaps = region.gaps;
        if (gaps && !vector) {
            for (let i = 0; i < gaps.length; i += 2) {
                let first;
                while ((first = Atomics.load(gaps, i)) + count <= gaps[i + 1])
                    if (Atomics.compareExchange(gaps, i, first, first + count) === first) return first;
            }
        }
        for (;;) {
            const bounds = Atomics.load(cells, 0);
            const first = Number(bounds & 0xffffffffn);
            const end = Number(bounds >> 32n);
            if (count > end - first) throw new RangeError("SharpJs shared heap exhausted");
            const next = vector ? bounds - (BigInt(count) << 32n) : bounds + BigInt(count);
            if (Atomics.compareExchange(cells, 0, bounds, next) === bounds) return vector ? end - count : first;
        }
    }

    // Preserve UTF-16 code units, including unpaired surrogates. Contents are
    // initialized before the address is published and never mutated afterwards.
    function writeText(id, value) {
        header[2 * id] = value.length;
        const data = new Uint16Array(arena, id * 8 + 4, value.length);
        for (let i = 0; i < value.length; ++i) data[i] = value.charCodeAt(i);
    }

    function readText(id) {
        const data = new Uint16Array(arena, id * 8 + 4, header[2 * id]);
        let result = "";
        for (let i = 0; i < data.length; i += 4096)
            result += String.fromCharCode(...data.subarray(i, i + 4096));
        return result;
    }

    // The second header cell heads an append-only directory. Publish a
    // complete record with one CAS. A competing first load must adopt the
    // winning record, never replace fields after another Worker has used them.
    // Each record stores a link, an initialization state, its key and values.
    function directory(key, defaults) {
        let candidate;
        const length = textCells(key.length);
        for (;;) {
            const head = Atomics.load(header, 2);
            for (let id = head; id; id = header[id * 2])
                if (readText(id + 1) === key) return id;
            if (!candidate) {
                const values = defaults ? publish(defaults()) : [];
                candidate = reserve(1 + length + values.length);
                header[candidate * 2 + 1] = 0;
                writeText(candidate + 1, key);
                cells.set(values, candidate + 1 + length);
            }
            header[candidate * 2] = head;
            if (Atomics.compareExchange(header, 2, head, candidate) === head) return candidate;
        }
    }

    function bindStatics(key, owner, slots, defaults) {
        const descriptors = slots.map(([, storage]) => Object.getOwnPropertyDescriptor(owner, storage));
        const first = directory(key, defaults) + 1 + textCells(key.length);
        const fields = new Map();
        statics.set(owner, fields);
        return slots.map(([name, storage], index) => {
            const descriptor = descriptors[index];
            const local = descriptor.get?.();
            const field = new Field(heap, first + index, descriptor.set);
            fields.set(name, field);
            Object.defineProperty(owner, storage, {
                configurable: true, enumerable: true,
                get: () => field.read(), set: value => field.write(value)
            });
            return {
                refresh: descriptor.set ? () => descriptor.set(field.read()) : null,
                detach() {
                    Object.defineProperty(owner, storage, descriptor);
                    descriptor.set?.(local);
                    statics.delete(owner);
                }
            };
        });
    }

    function bind(value, id, names) {
        const fields = new Map();
        let at = id + textCells(header[2 * id]);
        for (const name of names) {
            const field = new Field(heap, at++, null, value);
            fields.set(name, field);
            Object.defineProperty(value, name, {
                enumerable: true, configurable: false,
                get: () => field.read(), set: item => field.write(item)
            });
        }
        // A CLR array cannot grow new indexes in just one realm. Lock the
        // length after validation, on both the sender and the receiver.
        if (Array.isArray(value)) Object.defineProperty(value, "length", { writable: false });
        objects.set(value, { id, fields });
        mirrors.set(id, new WeakRef(value));
        collected.register(value, id);
        return value;
    }

    function restore(id) {
        const known = mirrors.get(id)?.deref();
        if (known) return known;
        const info = JSON.parse(readText(id));
        const api = info.href && modules().get(info.href);
        const type = info.type && api?.Types.find(row => row[0] === info.type);
        if ((info.href && !api) || (info.type && !type))
            throw new Error("Missing shared type declaration in " + info.href);
        // Constructors have already run in the publishing realm. Lazy field
        // reads and the identity table permit self references and cycles.
        const value = info.vector ? new (vectors.get(info.vector))(arena, info.offset, info.length) :
            info.array ? new Array(info.length) : Object.create(type?.[1] ?? (info.bare ? null : Object.prototype));
        if (api) {
            dependencies.add(info.href);
            const layout = Object.assign(api.Define(value), info.facts);
            if (type) {
                layout.Prototype = type[1];
                layout.Copy = type[2];
            }
            if (info.boxed) api.MarkBox(value);
        }
        return bind(value, id, info.names);
    }

    function decode(raw) {
        const id = Number(raw & 0xffffffffn);
        switch (raw & kind) {
            case special: return constants[id];
            case reference: return restore(id);
            case text: return readText(id);
            case integer: return BigInt(readText(id));
            case token: return id === 0 ? words : locks.monitor(id - 1);
            default:
                bits.setBigUint64(0, raw);
                return bits.getFloat64(0);
        }
    }

    // Already published objects cross both directions by address. In
    // particular a returned argument must be identical to the caller's input.
    function shared(value) {
        if (value === words) return token;
        const slot = locks.explicit(value);
        if (slot != null) return token | BigInt(slot + 1);
        const node = objects.get(value);
        if (node) return reference | BigInt(node.id);
    }

    // Plan the whole graph before changing any object. Reserve it in a single
    // CAS. A rejected member, an oversize graph or a cycle must not leave a
    // caller with a partly rewritten object and partly private fields.
    function publish(roots) {
        const pending = new Map();
        const literals = new Map();
        let size = 0;
        function plan(value) {
            if (typeof value === "number") return numberBits(value);
            if (typeof value === "string" || typeof value === "bigint") {
                const tag = typeof value === "string" ? text : integer;
                const key = String(value);
                if (strings.has(key)) return tag | BigInt(strings.get(key));
                if (!literals.has(key)) {
                    literals.set(key, size);
                    size += textCells(key.length);
                }
                return { tag, offset: literals.get(key) };
            }
            if (value === null || typeof value === "undefined" || typeof value === "boolean")
                return special | BigInt(constants.indexOf(value));
            if (typeof value !== "object") throw new TypeError("Functions and symbols cannot be shared as data");
            const existing = shared(value);
            if (existing !== undefined) return existing;
            if (!pending.has(value)) pending.set(value, { tag: reference });
            return pending.get(value);
        }

        const result = roots.map(plan);
        for (const [value, item] of pending) {
            const info = describe(value);
            const inputs = [];
            info.names = [];
            if (ArrayBuffer.isView(value)) {
                if (value.buffer !== arena || !vectors.has(value.constructor.name))
                    throw new TypeError("Typed arrays must be allocated by this threading runtime");
                info.vector = value.constructor.name;
                info.offset = value.byteOffset;
                info.length = value.length;
            } else {
                if (Array.isArray(value)) {
                    info.array = true;
                    info.length = value.length;
                }
                for (const key of Reflect.ownKeys(value)) {
                    if (info.array && key === "length") continue;
                    const field = Object.getOwnPropertyDescriptor(value, key);
                    if (typeof key !== "string" || !field.configurable || !field.writable || !field.enumerable)
                        throw new TypeError("Only writable data fields can be shared");
                    info.names.push(key);
                    inputs.push(plan(field.value));
                }
                if (info.array && (info.names.length !== value.length ||
                    info.names.some((name, index) => name !== String(index))))
                    throw new TypeError("Shared arrays must have fixed, dense storage");
            }
            item.description = JSON.stringify(info);
            item.offset = size;
            item.inputs = inputs;
            item.info = info;
            size += textCells(item.description.length) + inputs.length;
            // A caller can already own a lock on a nested object (including
            // a shape with no managed type tag) at its first publication.
            for (const [, api] of modules()) {
                const depth = api.Depth(value, false);
                if (depth) {
                    item.lock = { depth, api };
                    break;
                }
            }
        }
        const base = size ? reserve(size) : 0;
        const raw = part => typeof part === "bigint" ? part : part.tag | BigInt(base + part.offset);
        for (const [literal, offset] of literals) {
            writeText(base + offset, literal);
            strings.set(literal, base + offset);
        }
        for (const item of pending.values()) {
            const id = base + item.offset;
            writeText(id, item.description);
            let at = id + textCells(item.description.length);
            for (const input of item.inputs) cells[at++] = raw(input);
            if (item.lock) item.lock.slot = locks.forObject(id);
        }
        for (const [value, item] of pending) {
            if (item.lock) {
                const { slot, depth, api } = item.lock;
                for (let i = 0; i < depth; i++) locks.acquire(slot);
                api.Depth(value, true);
            }
            if (item.info.href) dependencies.add(item.info.href);
            bind(value, base + item.offset, item.info.names);
        }
        return result.map(raw);
    }

    function vector(type) {
        if (!vectors.has(type.name) || vectors.get(type.name) !== type)
            throw new TypeError("Unsupported shared vector constructor");
        if (!constructors.has(type)) constructors.set(type, function (input) {
            const length = typeof input === "number" ? input : input.length;
            if (!Number.isSafeInteger(length) || length < 0) throw new RangeError("Invalid vector length");
            const at = reserve(Math.ceil(length * type.BYTES_PER_ELEMENT / 8), true);
            const view = new type(arena, at * 8, length);
            if (typeof input !== "number") view.set(input);
            return view;
        });
        return constructors.get(type);
    }

    function address(cell) {
        const owner = addresses.get(cell);
        if (owner) {
            const receiver = owner.indirect ? owner.receiver.get() : owner.receiver;
            return objects.get(receiver)?.fields.get(owner.name) ?? statics.get(receiver)?.get(owner.name);
        }
        const view = cell?.$arr;
        const i = cell?.$index;
        if (!Number.isInteger(i) || i < 0 || i >= view?.length) return;
        if (view?.buffer === arena) {
            if (view instanceof Float32Array || view instanceof Float64Array)
                return floatingAddress(view, i);
            return integerAddress(view, i);
        }
        return objects.get(view)?.fields.get(String(i));
    }

    // Quiescent mark/sweep. No other realm, queue or in-flight message may
    // hold offsets during this pass. Keep all live JS mirrors, static roots
    // and their transitive field values. The weak mirror cache alone cannot
    // account for objects that have only ever been read by another Worker.
    function collect() {
        const before = heap.bytes;
        const live = new Map();
        const pending = [];
        function scan(first, count) {
            for (let i = first; i < first + count; ++i) {
                const value = cells[i];
                const tag = value & kind;
                const id = Number(value & 0xffffffffn);
                if (tag === reference) pending.push(id);
                else if (tag === text || tag === integer) live.set(id, textCells(header[2 * id]));
            }
        }
        for (let id = header[2]; id; id = header[id * 2]) {
            const length = 1 + textCells(header[2 * id + 2]);
            // Initializer states occupy no payload. Directory keys include
            // the field list for storage and only the type for initializers.
            const count = JSON.parse(readText(id + 1))[2]?.length ?? 0;
            live.set(id, length + count);
            scan(id + length, count);
        }
        for (const [id, ref] of mirrors) {
            if (ref.deref()) pending.push(id);
            else mirrors.delete(id);
        }
        while (pending.length) {
            const id = pending.pop();
            if (live.has(id)) continue;
            const length = textCells(header[2 * id]);
            const count = JSON.parse(readText(id)).names.length;
            live.set(id, length + count);
            scan(id + length, count);
        }
        locks.collect(live);
        // Preserve the addresses of live objects so existing getters, refs,
        // aliases and lock identities need no patching. A dead string can
        // always be interned again after the offset has been reused.
        strings.clear();
        const gaps = [];
        let cursor = 2;
        for (const id of [...live.keys()].sort((a, b) => a - b)) {
            if (id > cursor) gaps.push(cursor, id);
            cursor = id + live.get(id);
        }
        region.gaps = gaps.length ? new Int32Array(new SharedArrayBuffer(gaps.length * 4)) : null;
        region.gaps?.set(gaps);
        cells[0] = (cells[0] & kind) | BigInt(cursor);
        return before - heap.bytes;
    }

    const heap = {
        cells, dependencies, vector, address, decode, publish, shared, bindStatics,
        initializer: key => directory(key) * 2 + 1,
        header, collect,
        encode: value => publish([value])[0],
        bindField: (cell, receiver, name, indirect) => { addresses.set(cell, { receiver, name, indirect }); },
        monitorId(value) {
            const record = objects.get(value);
            return record ? record.slot ??= locks.forObject(record.id) : -1;
        },
        get bytes() {
            const bounds = Atomics.load(cells, 0);
            let used = Number(bounds & 0xffffffffn) + cells.length - Number(bounds >> 32n);
            const gaps = region.gaps;
            if (gaps)
                for (let i = 0; i < gaps.length; i += 2) used -= gaps[i + 1] - Atomics.load(gaps, i);
            return used * 8;
        }
    };
    return heap;
}
