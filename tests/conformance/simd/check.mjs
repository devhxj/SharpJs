import { init } from "@thi.ng/simd";
import { Calibrate, Single } from "./bin/Release/js/numerics.mjs";
import * as tensors from "./bin/Release/js/tensors.mjs";

function assert(ok, message) {
    if (!ok) throw Error(message);
}

let checks = 0;
function compare(actual, expected, name) {
    assert(actual.length === expected.length, name + " length");
    for (let i = 0; i < actual.length; i++) {
        // Object.is 区分正负零。NaN 载荷可随宿主变化，只要求仍为 NaN。
        if (!Object.is(actual[i], expected[i]))
            throw Error(`${name}[${i}] expected ${expected[i]}, got ${actual[i]}`);
    }
    checks++;
}

async function reference(name, Type) {
    const url = new URL("./bin/Release/" + name + ".bin", import.meta.url);
    const data = url.protocol === "file:"
        ? await (await import("node:fs/promises")).readFile(url)
        : new Uint8Array(await (await fetch(url)).arrayBuffer());
    const values = new Type(data.buffer, data.byteOffset, data.byteLength / Type.BYTES_PER_ELEMENT);
    const count = (values.length - 1) / 9;
    assert(count === 8193, "Unexpected CoreCLR vector count");
    return [values[0], ...Array.from({ length: 9 }, (_, i) => values.subarray(1 + i * count, 1 + (i + 1) * count))];
}

const lengths = [0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 15, 16, 17, 31, 32, 33, 63, 257, 1023, 8192, 8193];
const samples = [];
for (const [name, Type] of [["float32", Float32Array], ["float64", Float64Array]])
    samples.push([name, Type, await reference(name, Type)]);

function throws(action, name, parameter) {
    let error;
    try { action(); } catch (e) { error = e; }
    assert(error?.name === name && error.$paramName === parameter, "Unexpected exception " + error);
}

// 临时记录实际编译和调用。对照使用真实实例，计时在另一页运行，不经过记录器。
function checkTensors() {
    const native = globalThis.WebAssembly;
    const decode = globalThis.atob;
    let decodes = 0;
    let instances = 0;
    const calls = [];
    try {
        const one = Float32Array.of(1);
        globalThis.WebAssembly = undefined;
        tensors.Scale32(new Float32Array(), 1, one);
        throws(() => tensors.Scale32(one, 1, one), "System.PlatformNotSupportedException");
        globalThis.WebAssembly = { validate: () => false };
        throws(() => tensors.Scale32(one, 1, one), "System.PlatformNotSupportedException");
        globalThis.WebAssembly = Object.create(native);
        globalThis.atob = undefined;
        tensors.Scale32(new Float32Array(), 1, one);
        throws(() => tensors.Scale32(one, 1, one), "System.PlatformNotSupportedException");
        globalThis.atob = text => {
            decodes++;
            return decode.call(globalThis, text);
        };
        WebAssembly.Instance = class {
            constructor(module) {
                instances++;
                assert(native.Module.imports(module).length === 0, "Unexpected Rust imports");
                const { exports } = new native.Instance(module);
                assert(!("mix_f32" in exports), "Benchmark feature leaked into the embedded module");
                this.exports = { ...exports };
                for (const [key, op] of Object.entries(exports))
                    if (typeof op === "function") this.exports[key] = (...args) => {
                        calls.push([key, args[3]]);
                        return op(...args);
                    };
            }
        };
        for (const [name, Type, [k, x, y, ...expected]] of samples) {
            const before = checks;
            const suffix = name.slice(-2);
            const labels = ["Add", "Subtract", "Multiply", "Divide", "Scale"];
            const kernels = ["add", "sub", "mul", "div", "scale"];
            for (const n of lengths) {
                const start = x.length - n;
                for (const [i, label] of labels.entries()) {
                    for (const alias of i === 4 ? [0, 1] : [0, 1, 2]) {
                        const a = new Type(n + 2).fill(17), b = new Type(n + 2).fill(17);
                        a.set(x.subarray(start), 1);
                        b.set(y.subarray(start), 1);
                        const dst = alias === 1 ? a : alias === 2 ? b : new Type(n + 2).fill(17);
                        const count = calls.length;
                        tensors[label + suffix](a.subarray(1, n + 1), i === 4 ? k : b.subarray(1, n + 1), dst.subarray(1));
                        assert(calls.length === count + Number(n !== 0), "Unexpected number of kernel calls");
                        if (n) assert(calls.at(-1).join() === kernels[i] + "_f" + suffix + "," + n, "Wrong kernel");
                        assert(dst[0] === 17 && dst.at(-1) === 17, "Tensor operation wrote outside its span");
                        compare(dst.subarray(1, n + 1), expected[i].subarray(start), name + "/" + label + "/" + alias);
                    }
                }
            }
            const unchanged = Type.of(1, 2, 3, 4, 5, 6, 7, 8, 9, 10);
            const first = unchanged.subarray(0, 3), last = unchanged.subarray(7);
            const call = tensors["Multiply" + suffix];
            const count = calls.length;
            for (const [right, dst, param] of [
                [last.subarray(1), first.subarray(2), undefined], [last, first.subarray(1), "destination"],
                [last, unchanged.subarray(1, 4), "destination"], [last, unchanged.subarray(4, 8), "destination"],
            ]) throws(() => call(first, right, dst), "System.ArgumentException", param);
            assert(count === calls.length, "Called Wasm for invalid input");
            compare(unchanged, [1,2,3,4,5,6,7,8,9,10], name + "/unchanged");
            console.log("PASS Rust TensorPrimitives", name, checks - before, "arrays");
        }
        // 先后扩大两种精度的工作区，再回到小输入。超过 1 MiB 的窗口应分块且保留原地语义。
        for (const [Type, op, n] of [[Float32Array, tensors.Add32, 50001], [Float64Array, tensors.Add64, 262147],
            [Float32Array, tensors.Add32, 524293], [Float64Array, tensors.Add64, 7]]) {
            const x = Type.from({ length: n }, (_, i) => i), y = new Type(n).fill(0.125);
            const before = calls.length;
            op(x, y, y);
            assert(y.every((v, i) => v === i + 0.125), "Stale view after memory growth");
            assert(calls.length - before === Math.ceil(y.byteLength / 1048576), "Wrong block count");
        }
        assert(decodes === 1 && instances === 1, "Expected a single lazy decode and instance");
        console.log("PASS Rust", decodes, "decode,", instances, "instance,", calls.length, "kernel calls, memory growth, aliases and diagnostics");
    } finally {
        globalThis.WebAssembly = native;
        globalThis.atob = decode;
    }
}
checkTensors();
checks = 0;
const [k, x, y, ...expected] = samples[0][2];
const simd = init(new WebAssembly.Memory({ initial: 2, maximum: 2 }));
const operations = [
    (out, a, b, n) => simd.add4_f32(out, a, b, n, 4, 4, 4),
    (out, a, b, n) => simd.sub4_f32(out, a, b, n, 4, 4, 4),
    (out, a, b, n) => simd.mul4_f32(out, a, b, n, 4, 4, 4),
    (out, a, b, n) => simd.div4_f32(out, a, b, n, 4, 4, 4),
    (out, a, b, n) => simd.muln4_f32(out, a, k, n, 4, 4),
    (out, a, b, n) => simd.maddn4_f32(out, a, k, b, n, 4, 4, 4),
    (out, a, b, n) => simd.mixn4_f32(out, a, b, k, n, 4, 4, 4),
];
let previous;
for (const n of lengths) {
    const start = x.length - n;
    const a = x.subarray(start), b = y.subarray(start);
    const results = Single(a, b, k);
    assert(results.length === 7 && results[0].buffer !== previous, "Missing results or reused instance");
    previous = results[0].buffer;
    // 每段后放一组哨兵，尾组用 NaN 污染，检查无效通道不会影响邻居。
    const count = Math.ceil(n / 4), width = count * 4, stride = width + 4;
    for (const [i, operation] of operations.entries()) {
        const label = n + "/" + i;
        const wanted = expected[i].subarray(start);
        assert(results[i] instanceof Float32Array && results[i].buffer === previous, "Lost resident buffer");
        compare(results[i], wanted, label + "/SharpJs");
        for (const out of [stride * 2, 0, stride]) {
            const values = simd.f32;
            values.fill(NaN, 0, stride * 3);
            values.set(a);
            values.set(b, stride);
            for (const end of [width, stride + width, stride * 2 + width]) values.fill(17, end, end + 4);
            operation(out * 4, 0, stride * 4, count);
            compare(values.subarray(out, out + n), wanted, label + "/resident/" + out);
            for (const end of [width, stride + width, stride * 2 + width])
                assert(values.subarray(end, end + 4).every(v => v === 17), "Clobbered adjacent block");
        }
    }
}
compare(Calibrate(Float32Array.of(3, 7, 2, 5, -2), Float32Array.of(1, 2, 0, 4, 1),
    0.5, Float32Array.of(0, -1, 2, 1, 0)), [1, 1.5, 3, 1.5, -1.5], "Calibrate");
for (const action of [() => Single(x, y.subarray(1), k), () => Calibrate(x, y, k, x.subarray(1))]) {
    let error;
    try { action(); } catch (e) { error = e; }
    assert(error, "Missing length check");
}
console.log("PASS @thi.ng/simd float32,", checks, "arrays, SharpJs, guard lanes, aliases and isolation");

// 对照另一个公开 npm API。通过库的计数器区分实际进入 Wasm 的调用和短输入的 JS 实现。
const np = await import("numpy-ts");
for (const [name, Type, [factor, left, right, ...rows]] of samples) {
    const before = checks;
    const calls = np.wasmConfig.wasmCallCount;
    for (const n of lengths) {
        const start = left.length - n;
        const a = np.frombuffer(left.subarray(start), name);
        const b = np.frombuffer(right.subarray(start), name);
        const scaled = np.multiply(a, factor);
        const delta = np.subtract(b, a);
        const weighted = np.multiply(delta, factor);
        const results = [np.add(a, b), np.subtract(a, b), np.multiply(a, b), np.divide(a, b),
            scaled, np.add(scaled, b), np.add(a, weighted)];
        for (const [i, result] of results.entries()) {
            assert(result.data instanceof Type, name + " dtype " + i);
            compare(result.data, rows[i].subarray(start), `numpy-ts/${name}/${n}/${i}`);
        }
        for (const array of [...results, weighted, delta, a, b]) array.dispose();
    }
    const wasmCalls = np.wasmConfig.wasmCallCount - calls;
    assert(wasmCalls > 0, name + " did not run Wasm");
    console.log("PASS numpy-ts", name, checks - before, "arrays,", wasmCalls, "Wasm calls");
}
