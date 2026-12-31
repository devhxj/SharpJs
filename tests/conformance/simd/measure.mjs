import { init } from "@thi.ng/simd";
import { Scale32, Mix32 } from "./bin/Release/js/tensors.mjs";

const url = new URL("../../../artifacts/simd/measure.wasm", import.meta.url);
const binary = url.protocol === "file:" ? await (await import("node:fs/promises")).readFile(url)
    : await (await fetch(url)).arrayBuffer();
const rust = new WebAssembly.Instance(new WebAssembly.Module(binary)).exports;

// 输入、输出和实例只在计时外分配。标准 JS 和 npm 计算均使用相同的 float32 系数。
// 插值各步骤单独舍入，避免把双精度中间结果误作 SIMD 参照。
function scale(x, k, dst) {
    for (let i = 0; i < x.length; i++) dst[i] = x[i] * k;
}
function lerp(x, y, k, dst) {
    for (let i = 0; i < x.length; i++) dst[i] = x[i] + Math.fround(Math.fround(y[i] - x[i]) * k);
}
function run(fn, repetitions) {
    const start = performance.now();
    for (let i = 0; i < repetitions; i++) fn();
    return performance.now() - start;
}

function time(functions) {
    const cases = Object.entries(functions).map(([name, fn]) => {
        let count = 16;
        while (run(fn, count) < 5) count *= 2;
        return { name, fn, count, times: [] };
    });
    // 轮换执行次序，以减少热身和调度对某一实现的偏差。
    for (let i = 0; i < 9; i++) {
        for (let j = 0; j < cases.length; j++) {
            const { fn, count, times } = cases[(i + j) % cases.length];
            times.push(run(fn, count) * 1e6 / count);
        }
    }
    return Object.fromEntries(cases.map(({ name, times }) => {
        times.sort((a, b) => a - b);
        return [name, [times[2], times[4], times[6]].map(n => +n.toFixed(2))];
    }));
}

const results = [];
for (const n of [4, 64, 1024, 8193, 65536]) {
    // npm 函数接收完整向量数。预留尾组，复制时仅交付真实长度。
    const count = Math.ceil(n / 4), bytes = count * 16;
    const pages = Math.ceil(3 * bytes / 65536);
    const w = init(new WebAssembly.Memory({ initial: pages, maximum: pages }));
    const a = w.f32.subarray(0, n), b = w.f32.subarray(count * 4, count * 4 + n);
    const c = w.f32.subarray(count * 8, count * 8 + n);
    const x = Float32Array.from({ length: n }, (_, i) => (i % 257) / 23);
    const y = Float32Array.from({ length: n }, (_, i) => (i % 239) / 37);
    const dst = new Float32Array(n), copy = new Float32Array(n);
    const sharp = new Float32Array(n), delta = new Float32Array(n), moved = new Float32Array(n);
    const p = rust.__heap_base.value, q = p + bytes, r = q + bytes;
    const extra = r + bytes - rust.memory.buffer.byteLength;
    if (extra > 0) rust.memory.grow(Math.ceil(extra / 65536));
    const rx = new Float32Array(rust.memory.buffer, p, n), ry = new Float32Array(rust.memory.buffer, q, n);
    const rz = new Float32Array(rust.memory.buffer, r, n);
    const k = Math.fround(0.73);
    a.set(x);
    b.set(y);
    rx.set(x);
    ry.set(y);
    for (const [operation, js, resident, transfer] of [
        ["scale", () => scale(x, k, dst), () => w.muln4_f32(2 * bytes, 0, k, count, 4, 4), () => a.set(x)],
        ["lerp", () => lerp(x, y, k, dst), () => w.mixn4_f32(2 * bytes, 0, bytes, k, count, 4, 4, 4),
            () => { a.set(x); b.set(y); }],
    ]) {
        const external = () => { transfer(); resident(); copy.set(c); };
        const simple = operation === "scale";
        const batch = simple ? () => rust.scale_f32(r, p, k, n) : () => rust.mix_f32(r, p, q, k, n);
        const withCopy = () => { rx.set(x); if (!simple) ry.set(y); batch(); moved.set(rz); };
        const standard = simple ? () => Scale32(x, k, sharp) : () => Mix32(x, y, k, delta, sharp);
        // 逐向量组采用对它最有利的条件，数据常驻，并且只需传地址。每个四元组
        // 缩放调用 1 次，插值分别调用减、乘、加。每段的尾部只传实际有效长度。
        const vector = simple ? () => {
            for (let i = 0; i < n; i += 4) rust.scale_f32(r + i * 4, p + i * 4, k, Math.min(4, n - i));
        } : () => {
            for (let i = 0; i < n; i += 4) {
                const dst = r + i * 4, src = p + i * 4, len = Math.min(4, n - i);
                rust.sub_f32(dst, q + i * 4, src, len);
                rust.scale_f32(dst, dst, k, len);
                rust.add_f32(dst, src, dst, len);
            }
        };
        const cases = { js, resident, external, vector, batch, withCopy, standard };
        js();
        for (const [label, output] of Object.entries({ resident: c, external: copy, vector: rz, batch: rz, withCopy: moved, standard: sharp })) {
            output.fill(NaN);
            cases[label]();
            if (!dst.every((v, i) => Object.is(v, output[i])))
                throw Error(`${operation}/${label} measurement mismatch at ${n}`);
        }
        const times = time(cases);
        if (![c, copy, rz, moved, sharp].every(out => dst.every((v, i) => Object.is(v, out[i]))))
            throw Error(operation + " measurement result mismatch at length " + n);
        results.push({ operation, n, ...times });
    }
}
export const report = { library: "JS, @thi.ng/simd, Rust, SharpJs TensorPrimitives", type: "float32",
    unit: "ns/call (p25, median, p75)", results };
if (import.meta.url.startsWith("file:")) console.log(JSON.stringify(report, null, 2));
