import { catalog } from "./managed.mjs";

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
const constantBits = constants.map((_, i) => special | BigInt(i));
const bits = new DataView(new ArrayBuffer(8));
const vectors = new Map([Int8Array, Uint8Array, Int16Array, Uint16Array, Int32Array,
    Uint32Array, BigInt64Array, BigUint64Array, Float32Array, Float64Array].map(type => [type.name, type]));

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

// Dense CLR arrays have an implicit field name for each element. A typed
// vector instead stores its bytes at the opposite end of the arena.
function fieldCount(info) {
    return info.array ? info.length : info.names.length;
}

// Only inspect the port's structured clone, before user code receives it.
// The clone has no application getters. An SAB wrapper can have a different
// JS identity in this realm, so any shared view may refer to this arena.
function mayShareStorage(result) {
    const pending = new Set([result]);
    function visit(value) {
        if (value !== null && typeof value === "object") pending.add(value);
    }
    for (const value of pending) {
        if (ArrayBuffer.isView(value)) {
            if (value.buffer instanceof SharedArrayBuffer) return true;
        } else if (value instanceof Map) {
            for (const [key, item] of value) { visit(key); visit(item); }
        } else if (value instanceof Set) {
            for (const item of value) visit(item);
        } else if (Array.isArray(value) || Object.getPrototypeOf(value) === Object.prototype) {
            for (const key of Object.keys(value)) visit(value[key]);
        } else if (!(value instanceof ArrayBuffer)) {
            // Includes raw SharedArrayBuffer and opaque host objects.
            return true;
        }
    }
    return false;
}

// Only metadata created by the BCL participates. Descriptors are immutable,
// contain no functions and never serialize user fields, accessors or toJSON.
function describe(value, registry, forClone = false) {
    const prototype = Object.getPrototypeOf(value);
    let owner = registry.prototypes.get(prototype);
    let layout;
    if (owner) layout = owner.api.Read(value);
    else {
        // Boxes, arrays and System.Object have no private application prototype.
        for (const provider of registry.readers.values()) {
            layout = provider.api.Read(value);
            if (layout.TypeName != null) {
                owner = provider;
                break;
            }
        }
    }
    const array = Array.isArray(value) || ArrayBuffer.isView(value);
    if (!owner) {
        if (!array && prototype !== Object.prototype && prototype !== null)
            throw new TypeError("A shared object must have a registered managed prototype or plain data fields");
        return { bare: prototype === null };
    }
    const { href, api, type } = owner;
    const boxed = api.Boxed(value);
    if (!type && !boxed && !array && layout.TypeName !== "System.Object")
        throw new TypeError("Cannot share runtime-owned state " + layout.TypeName);
    if (layout.HostConstructor || layout.Task || layout.TaskSource || layout.EnumMap ||
        (layout.ElementBox != null && typeof layout.ElementBox !== "string"))
        throw new TypeError("Unsupported shared layout " + layout.TypeName);
    const facts = {};
    for (const name of ["TypeName", "DisplayName", "Types", "ReferenceType", "PrimitiveSources",
        "CopyElements", "ElementBox", "NullableElement", "Dimensions", "MemoryFormat", "ByteStride",
        "InlineArray", "Tuple"])
        if (layout[name] != null && layout[name] !== false && layout[name] !== 0) facts[name] = layout[name];
    // Only built-in, registered IArrayValue carriers can share frozen storage.
    // Arena descriptors need independent plain words. In a port message the
    // descriptor must point at the SAME array as the cloned result graph.
    // Never invoke a getter or iterator on a purported carrier.
    if (owner.immutable) {
        if (!layout.TypeName || !Array.isArray(value) || !Object.isFrozen(value) ||
            Reflect.ownKeys(value).length !== value.length + 1)
            throw new TypeError("Invalid immutable value layout");
        const words = forClone ? value : [];
        for (let i = 0; i < value.length; ++i) {
            const word = Object.getOwnPropertyDescriptor(value, i)?.value;
            if (!Number.isInteger(word) || (word | 0) !== word) throw new TypeError("Invalid immutable value word");
            if (!forClone) words.push(word);
        }
        return { href, type, facts, words, names: [] };
    }
    return { href, type, boxed, facts };
}

// An interior address can outlive the call that requested it. Keep the index
// on the address, never in a mutable cursor shared by multiple refs.
class IntegerAddress {
    #view;
    #index;

    constructor(view, index) {
        this.#view = view;
        this.#index = index;
    }

    // Atomics returns a Number. The CIL stack sees the same low 32 bits for
    // signed and unsigned loads. Smaller integers are already extended.
    read() { return Atomics.load(this.#view, this.#index) | 0; }
    add(n) { return (Atomics.add(this.#view, this.#index, n) + n) | 0; }
    exchange(n) { return Atomics.exchange(this.#view, this.#index, n) | 0; }
    compareExchange(n, expected) { return Atomics.compareExchange(this.#view, this.#index, expected, n) | 0; }
}

// Reinterpret the arena through its existing 32/64-bit views. Only the bit
// conversion uses private scratch space. Unlike tagged fields, all bit
// patterns here represent floats, including -0 and noncanonical NaNs.
class FloatingAddress {
    #view;
    #index;

    constructor(view, index) {
        this.#view = view;
        this.#index = index;
    }

    #encode(value) {
        if (this.#view.BYTES_PER_ELEMENT === 4) {
            bits.setFloat32(0, value);
            return bits.getInt32(0);
        }
        bits.setFloat64(0, value);
        return bits.getBigUint64(0);
    }
    #decode(value) {
        if (this.#view.BYTES_PER_ELEMENT === 4) {
            bits.setInt32(0, value);
            return bits.getFloat32(0);
        }
        bits.setBigUint64(0, value);
        return bits.getFloat64(0);
    }
    read() { return this.#decode(Atomics.load(this.#view, this.#index)); }
    exchange(n) { return this.#decode(Atomics.exchange(this.#view, this.#index, this.#encode(n))); }
    compareExchange(n, expected) {
        return this.#decode(Atomics.compareExchange(this.#view, this.#index, this.#encode(expected), this.#encode(n)));
    }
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
            // Untyped data objects can also supply a byref. Its operation
            // selects the width, but the cell must keep its tagged layout.
            const sum = this.heap.decode(before) + n;
            const value = typeof n === "bigint" ? BigInt.asIntN(64, sum) : sum | 0;
            if (Atomics.compareExchange(cells, this.index, before, this.heap.encode(value)) === before) {
                this.sync?.(value);
                return value;
            }
        }
    }
}

// A fixed-width field and an interior pointer into either 64-bit integer
// vector expose the same signed CIL stack bits. Atomics works on a signed
// view even for ulong. No tag, string allocation or float conversion is valid.
class WideField extends Field {
    read() { return Atomics.load(this.heap.signed, this.index); }
    write(value) {
        Atomics.store(this.heap.signed, this.index, value);
        this.sync?.(BigInt.asIntN(64, value));
    }
    exchange(value) {
        const old = Atomics.exchange(this.heap.signed, this.index, value);
        this.sync?.(BigInt.asIntN(64, value));
        return old;
    }
    compareExchange(value, expected) {
        const old = Atomics.compareExchange(this.heap.signed, this.index, expected, value);
        if (old === BigInt.asIntN(64, expected)) this.sync?.(BigInt.asIntN(64, value));
        return old;
    }
    add(n) {
        const value = BigInt.asIntN(64, Atomics.add(this.heap.signed, this.index, n) + n);
        this.sync?.(value);
        return value;
    }
}

export function createHeap(region, words, locks) {
    const arena = region.buffer;
    const cells = new BigUint64Array(arena);
    const header = new Int32Array(arena);
    const objects = new WeakMap();
    const mirrors = new Map();
    // A host-side view can leave an untracked subarray behind. Only the
    // broker collects, after retiring every Worker. Keep its lowest exposed
    // cell as a permanent boundary, independent of weak object mirrors.
    let retainedVectors = cells.length;
    const addresses = new WeakMap();
    const statics = new WeakMap();
    const constructors = new WeakMap();
    const strings = new Map();
    const literals = new Map();
    const records = new Map();
    let indexedHead = 0;
    const dependencies = new Set();
    let urls = Object.freeze([]);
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
        for (;;) {
            // Computing a default can itself load another type and index a
            // competing publication. Recheck the cache after every failed CAS,
            // even if the nested call has already consumed the new head.
            const known = records.get(key);
            if (known !== undefined) return known;
            const head = Atomics.load(header, 2);
            // Directory entries are permanent GC roots. Index only records
            // other Workers published since the last lookup in this realm.
            if (head !== indexedHead) {
                for (let id = head; id !== indexedHead; id = header[id * 2])
                    records.set(readText(id + 1), id);
                indexedHead = head;
                continue;
            }
            if (!candidate) {
                const values = defaults ? defaults() : [];
                const length = textCells(key.length);
                candidate = reserve(1 + length + values.length);
                header[candidate * 2 + 1] = 0;
                writeText(candidate + 1, key);
                cells.set(values, candidate + 1 + length);
            }
            header[candidate * 2] = head;
            if (Atomics.compareExchange(header, 2, head, candidate) === head) {
                records.set(key, candidate);
                indexedHead = candidate;
                return candidate;
            }
        }
    }

    function bindStatics(key, owner, slots, defaults) {
        const descriptors = slots.map(([, storage]) => Object.getOwnPropertyDescriptor(owner, storage));
        // The shared cell is also the address used by Interlocked. Keep CIL
        // values there, even for live exports (e.g. 0xffffffff is -1 in i4).
        // Defaults are captured before the first initializer in boundary form.
        const first = directory(key, () => {
            const values = defaults();
            for (let i = 0; i < slots.length; ++i) {
                const inbound = slots[i][3];
                if (inbound) values[i] = inbound(values[i]);
            }
            return publish(values, slots);
        }) + 1 + textCells(key.length);
        const fields = new Map();
        statics.set(owner, fields);
        return slots.map(([name, storage, wide, inbound, outbound], index) => {
            const descriptor = descriptors[index];
            const local = descriptor.get?.();
            const sync = outbound ? value => descriptor.set(outbound(value)) : descriptor.set;
            const Slot = wide ? WideField : Field;
            const field = new Slot(heap, first + index, sync);
            fields.set(name, field);
            Object.defineProperty(owner, storage, {
                configurable: true, enumerable: true,
                get: outbound ? () => outbound(field.read()) : () => field.read(),
                set: inbound ? value => field.write(inbound(value)) : value => field.write(value)
            });
            return {
                refresh: sync ? () => sync(field.read()) : null,
                detach() {
                    Object.defineProperty(owner, storage, descriptor);
                    descriptor.set?.(local);
                    statics.delete(owner);
                }
            };
        });
    }

    function bind(value, id, info) {
        if (info.vector && info.length) retainedVectors = Math.min(retainedVectors, info.offset >>> 3);
        const fields = info.array ? new Array(info.length) : Object.create(null);
        let at = id + textCells(header[2 * id]);
        const count = fieldCount(info);
        let wide = 0;
        for (let i = 0; i < count; ++i) {
            const name = info.array ? i : info.names[i];
            const Slot = info.wide?.[wide] === i ? WideField : Field;
            if (Slot === WideField) ++wide;
            const field = new Slot(heap, at++, null, value);
            fields[name] = field;
            Object.defineProperty(value, name, {
                enumerable: true, configurable: false,
                get: () => field.read(), set: item => field.write(item)
            });
        }
        // A CLR array cannot grow new indexes in just one realm. Lock the
        // length after validation, on both the sender and the receiver.
        if (info.array) Object.defineProperty(value, "length", { writable: false });
        objects.set(value, { id, fields });
        mirrors.set(id, new WeakRef(value));
        collected.register(value, id);
        return value;
    }

    function restore(id) {
        const known = mirrors.get(id)?.deref();
        if (known) return known;
        const info = JSON.parse(readText(id));
        return bind(instantiate(info), id, info);
    }

    function instantiate(info) {
        const owner = info.href && catalog().owners.get(info.href);
        const api = owner?.api;
        const type = info.type && owner?.types.get(info.type);
        if ((info.href && !api) || (info.type && !type))
            throw new Error("Missing shared type declaration in " + info.href);
        if (info.words && !type?.[4]) throw new TypeError("Missing immutable value layout");
        // Constructors have already run in the publishing realm. Lazy field
        // reads and the identity table permit self references and cycles.
        const value = info.words ? Object.freeze(Object.setPrototypeOf(info.words, type[1])) :
            info.vector ? new (vectors.get(info.vector))(arena, info.offset, info.length) :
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
        return value;
    }

    function literal(id) {
        let value = literals.get(id);
        if (value === undefined) {
            value = readText(id);
            literals.set(id, value);
            strings.set(value, id);
        }
        return value;
    }

    function decode(raw) {
        // The common numeric path needs neither a tag nor an address. Use the
        // original bits for tags, since a JS engine may canonicalize the NaN.
        bits.setBigUint64(0, raw);
        const value = bits.getFloat64(0);
        if (!Number.isNaN(value)) return value;
        const id = Number(raw & 0xffffffffn);
        switch (raw & kind) {
            case special: return constants[id];
            case reference: return restore(id);
            case text: return literal(id);
            case integer: return BigInt(literal(id));
            case token: return id === 0 ? words : locks.monitor(id - 1);
            default: return value;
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

    // An encoded undefined is a tagged bigint. Only a missing address returns
    // JS undefined and needs graph planning. Scalar stores allocate no worklist.
    function encoded(value) {
        switch (typeof value) {
            case "number": return numberBits(value);
            case "string":
            case "bigint": {
                const id = strings.get(String(value));
                if (id !== undefined) return (typeof value === "string" ? text : integer) | BigInt(id);
                return;
            }
            case "object": return value === null ? constantBits[0] : shared(value);
            case "undefined": return constantBits[1];
            case "boolean": return constantBits[value ? 3 : 2];
            default: throw new TypeError("Functions and symbols cannot be shared as data");
        }
    }

    function publish(roots, slots) {
        const result = slots ? roots.map((value, i) => slots[i][2] ? BigInt.asIntN(64, value) : encoded(value)) :
            roots.map(encoded);
        return result.includes(undefined) ? publishGraph(roots, result) : result;
    }

    // Plan the whole graph before changing any object. Reserve it in a single
    // CAS. A rejected member, an oversize graph or a cycle must not leave a
    // caller with a partly rewritten object and partly private fields.
    function publishGraph(roots, result) {
        const pending = new Map();
        const newStrings = new Map();
        let size = 0;
        function plan(value) {
            if (typeof value === "string" || typeof value === "bigint") {
                const tag = typeof value === "string" ? text : integer;
                const key = String(value);
                if (!newStrings.has(key)) {
                    newStrings.set(key, size);
                    size += textCells(key.length);
                }
                return { tag, offset: newStrings.get(key) };
            }
            if (!pending.has(value)) pending.set(value, { tag: reference });
            return pending.get(value);
        }

        for (let i = 0; i < result.length; ++i) result[i] ??= plan(roots[i]);
        const registry = catalog();
        for (const [value, item] of pending) {
            const info = describe(value, registry);
            const inputs = [];
            if (ArrayBuffer.isView(value)) {
                if (value.buffer !== arena || !vectors.has(value.constructor.name))
                    throw new TypeError("Typed arrays must be allocated by this threading runtime");
                info.names = [];
                info.vector = value.constructor.name;
                info.offset = value.byteOffset;
                info.length = value.length;
            } else if (!info.words) {
                const wide = registry.prototypes.get(Object.getPrototypeOf(value))?.wide;
                if (Array.isArray(value)) {
                    info.array = true;
                    info.length = value.length;
                } else info.names = [];
                for (const key of Reflect.ownKeys(value)) {
                    if (info.array && key === "length") continue;
                    const field = Object.getOwnPropertyDescriptor(value, key);
                    if (typeof key !== "string" || !field.configurable || !field.writable || !field.enumerable)
                        throw new TypeError("Only writable data fields can be shared");
                    // ownKeys enumerates array indices in ascending order.
                    // Reject holes and extra properties before binding any field.
                    if (info.array) {
                        if (key !== String(inputs.length)) throw new TypeError("Shared arrays must have fixed, dense storage");
                    } else info.names.push(key);
                    if (wide?.has(key)) {
                        // Record offsets, not names, so marking needs neither
                        // an imported module nor a JavaScript prototype.
                        (info.wide ??= []).push(inputs.length);
                        inputs.push(BigInt.asIntN(64, field.value));
                    } else inputs.push(encoded(field.value) ?? plan(field.value));
                }
                if (info.array && inputs.length !== value.length)
                    throw new TypeError("Shared arrays must have fixed, dense storage");
            }
            item.description = JSON.stringify(info);
            item.offset = size;
            item.inputs = inputs;
            item.info = info;
            size += textCells(item.description.length) + inputs.length;
            // A caller can already own a lock on a nested object (including
            // a shape with no managed type tag) at its first publication.
            for (const readDepth of registry.depths) {
                const depth = readDepth(value, false);
                if (depth) {
                    item.lock = { depth, readDepth };
                    break;
                }
            }
        }
        const base = size ? reserve(size) : 0;
        const raw = part => typeof part === "bigint" ? part : part.tag | BigInt(base + part.offset);
        for (const [value, offset] of newStrings) {
            writeText(base + offset, value);
            strings.set(value, base + offset);
            literals.set(base + offset, value);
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
                const { slot, depth, readDepth } = item.lock;
                for (let i = 0; i < depth; i++) locks.acquire(slot);
                readDepth(value, true);
            }
            if (item.info.href) dependencies.add(item.info.href);
            bind(value, base + item.offset, item.info);
        }
        for (let i = 0; i < result.length; ++i) result[i] = raw(result[i]);
        return result;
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
            if (length) retainedVectors = Math.min(retainedVectors, at);
            return view;
        });
        return constructors.get(type);
    }

    function lookup(receiver, name) {
        const object = objects.get(receiver);
        // Dense array storage also has a length and Array.prototype. Neither
        // is a location, even when a caller uses its name as a property key.
        if (!object) return statics.get(receiver)?.get(name);
        const field = object.fields[name];
        if (field instanceof Field) return field;
    }

    // A published field is the stable identity, not its name on an arbitrary
    // receiver. Retain only the last factory's cell. Other modules can supply
    // different projections and previously returned references remain valid.
    function fieldReference(receiver, name, create, indirect) {
        const field = !indirect && lookup(receiver, name);
        if (field && field.factory === create) return field.cell;
        const cell = create(receiver, name);
        if (field) {
            field.factory = create;
            field.cell = cell;
            addresses.set(cell, field);
        } else {
            // Resolve late for a receiver published after ldflda, or an
            // interior pointer whose containing struct can be overwritten.
            addresses.set(cell, { receiver, name, indirect });
        }
        return cell;
    }

    function address(cell) {
        const owner = addresses.get(cell);
        if (owner instanceof Field) return owner;
        if (owner) {
            const receiver = owner.indirect ? owner.receiver.get() : owner.receiver;
            return lookup(receiver, owner.name);
        }
        const view = cell?.$arr;
        const i = cell?.$index;
        if (!Number.isInteger(i) || i < 0 || i >= view?.length) return;
        if (view?.buffer === arena) {
            if (view instanceof Float32Array) return new FloatingAddress(header, view.byteOffset / 4 + i);
            if (view instanceof Float64Array) return new FloatingAddress(cells, view.byteOffset / 8 + i);
            if (view instanceof BigInt64Array || view instanceof BigUint64Array)
                return new WideField(heap, view.byteOffset / 8 + i, null, view);
            return new IntegerAddress(view, i);
        }
        return objects.get(view)?.fields[i];
    }

    // A structured clone forgets Array subclasses but preserves identity
    // between the payload and the layout records sent in the same message.
    // Visit data fields only. The port must remain the sole reader of getters.
    function outgoing(value) {
        const address = shared(value);
        if (value === null || typeof value !== "object" || ArrayBuffer.isView(value))
            return address === undefined ? { value } : { address };
        const registry = catalog();
        if (address !== undefined) {
            const owner = registry.prototypes.get(Object.getPrototypeOf(value));
            return owner?.immutable ? { address, layouts: [{ href: owner.href }] } : { address };
        }
        if (!registry.hasImmutable) return { value };
        const layouts = [];
        const pending = new Set([value]);
        function visit(child) {
            if (child !== null && typeof child === "object" && !ArrayBuffer.isView(child)) pending.add(child);
        }
        for (const item of pending) {
            if (registry.prototypes.get(Object.getPrototypeOf(item))?.immutable) {
                layouts.push(describe(item, registry, true));
            } else if (item instanceof Map) {
                Map.prototype.forEach.call(item, (entry, key) => { visit(key); visit(entry); });
            } else if (item instanceof Set) {
                Set.prototype.forEach.call(item, visit);
            } else {
                for (const key of Object.keys(item)) visit(Object.getOwnPropertyDescriptor(item, key)?.value);
            }
        }
        return layouts.length ? { value, layouts } : { value };
    }

    // Published references use bind(). Only a cloned object returned after
    // a new Worker allocation could expose an untracked slice to the host.
    function receive({ address, value, layouts }) {
        if (value !== null && typeof value === "object") {
            const start = Number(Atomics.load(cells, 0) >> 32n);
            if (start < retainedVectors && mayShareStorage(value)) retainedVectors = start;
        }
        if (!layouts) return address === undefined ? value : decode(address);
        // runMain can be the broker's first use of a carrier. Import each
        // defining module once, then restore the cloned arrays in place.
        const missing = new Set();
        const { owners } = catalog();
        for (const { href } of layouts) if (!owners.has(href)) missing.add(href);
        function restoreLayouts() {
            if (address !== undefined) return decode(address);
            for (const layout of layouts) instantiate(layout);
            return value;
        }
        return missing.size ? Promise.all([...missing].map(href => import(href))).then(restoreLayouts) : restoreLayouts();
    }

    // Quiescent mark/sweep. No other realm, queue or in-flight message may
    // hold offsets during this pass. Keep all live JS mirrors, static roots
    // and their transitive field values. The weak mirror cache alone cannot
    // account for objects that have only ever been read by another Worker.
    function collect() {
        const before = heap.bytes;
        let vectorStart = retainedVectors;
        const live = new Map();
        const pending = [];
        function scan(first, count, wide, slots) {
            let next = 0;
            for (let i = first; i < first + count; ++i) {
                // Raw i8 may have any bit pattern, including a valid-looking
                // reference or string tag. It never points into this graph.
                if (slots?.[i - first][2]) continue;
                if (wide?.[next] === i - first) { ++next; continue; }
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
            const slots = JSON.parse(readText(id + 1))[2];
            const count = slots?.length ?? 0;
            live.set(id, length + count);
            scan(id + length, count, null, slots);
        }
        for (const [id, ref] of mirrors) {
            if (ref.deref()) pending.push(id);
            else mirrors.delete(id);
        }
        while (pending.length) {
            const id = pending.pop();
            if (live.has(id)) continue;
            const length = textCells(header[2 * id]);
            const info = JSON.parse(readText(id));
            // A live field may point to a Worker-created slice the broker has
            // never read. Protect the cell containing its first byte as well.
            if (info.vector && info.length) vectorStart = Math.min(vectorStart, info.offset >>> 3);
            const count = fieldCount(info);
            live.set(id, length + count);
            scan(id + length, count, info.wide);
        }
        locks.collect(live);
        // Preserve the addresses of live objects so existing getters, refs,
        // aliases and lock identities need no patching. Workers can publish
        // equal text at different addresses. Rebuild the reverse index from
        // the surviving copies before any abandoned offset can be reused.
        strings.clear();
        for (const [id, value] of literals) {
            if (live.has(id)) strings.set(value, id);
            else literals.delete(id);
        }
        const gaps = [];
        let cursor = 2;
        for (const id of [...live.keys()].sort((a, b) => a - b)) {
            if (id > cursor) gaps.push(cursor, id);
            cursor = id + live.get(id);
        }
        region.gaps = gaps.length ? new Int32Array(new SharedArrayBuffer(gaps.length * 4)) : null;
        region.gaps?.set(gaps);
        // Both ends can become storage for a new zero-initialized TypedArray.
        // Clear only newly released contiguous storage. Holes below cursor
        // stay available exclusively for fully initialized object records.
        const bounds = cells[0];
        header.fill(0, cursor * 2, Number(bounds & 0xffffffffn) * 2);
        header.fill(0, Number(bounds >> 32n) * 2, vectorStart * 2);
        cells[0] = (BigInt(vectorStart) << 32n) | BigInt(cursor);
        return before - heap.bytes;
    }

    const heap = {
        cells, signed: new BigInt64Array(arena), vector, address, decode, publish, outgoing, receive, bindStatics,
        // Queued requests keep an immutable snapshot even when later jobs
        // publish objects from another module before the first job starts.
        get dependencies() {
            if (urls.length !== dependencies.size) urls = Object.freeze([...dependencies]);
            return urls;
        },
        initializer: key => directory(key) * 2 + 1,
        header, collect,
        encode: value => encoded(value) ?? publishGraph([value], [undefined])[0],
        fieldReference,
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
