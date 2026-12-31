import assert from "node:assert/strict";
import { execFileSync } from "node:child_process";
import { readFile } from "node:fs/promises";
import { fileURLToPath } from "node:url";

// 直接加载 Cargo 默认构建。无需 SDK、BCL、npm 对照库或 .NET 运行时。
const file = fileURLToPath(new URL(
    "../../../src/SharpJs.SIMD.Wasm/target/wasm32-unknown-unknown/release/sharpjs_simd_wasm.wasm", import.meta.url));
const bytes = await readFile(file);
const module = await WebAssembly.compile(bytes);
assert.deepEqual(WebAssembly.Module.imports(module), []);
const kernel = new WebAssembly.Instance(module).exports;
const base = kernel.__heap_base.value;
assert.ok(base > 0 && base % 8 === 0 && base < kernel.memory.buffer.byteLength);
const operations = {
    add: (a, b) => a + b,
    sub: (a, b) => a - b,
    mul: (a, b) => a * b,
    div: (a, b) => a / b,
    scale: (a, k) => a * k,
};
const names = Object.keys(operations).flatMap(op => [op + "_f32", op + "_f64"]);
assert.deepEqual(Object.keys(kernel).sort(), [...names, "__heap_base", "memory"].sort());

// 按导出函数检查实际反汇编，避免将数据段或立即数中的字节误认成 SIMD 操作码。
const listing = execFileSync("wasm-objdump", ["-d", file], { encoding: "utf8" });
const bodies = listing.split(/^[\da-f]+ func\[\d+\] <(\w+)>:/m);
const instructions = new Map();
for (let i = 1; i < bodies.length; i += 2) instructions.set(bodies[i], bodies[i + 1]);

let checks = 0;
for (const Type of [Float32Array, Float64Array]) {
    const width = Type.BYTES_PER_ELEMENT;
    const lanes = 16 / width;
    const data = new Type(kernel.memory.buffer, base);
    const raw = new Uint8Array(data.buffer, base);
    const factor = Type.of(-0.73)[0];
    const samples = [0, -0, 1, -1, 0.125, 1.0000000001, 1.5, -17, Infinity, -Infinity, NaN];
    for (const [op, compute] of Object.entries(operations)) {
        const scale = op === "scale";
        const name = op + "_f" + width * 8;
        const body = instructions.get(name);
        const prefix = "f" + width * 8 + "x" + lanes + ".";
        assert.ok(body?.includes(prefix + (scale ? "mul" : op)), name + " SIMD arithmetic");
        assert.ok(body.includes("v128.load") && body.includes("v128.store"), name + " vector I/O");
        if (scale) assert.ok(body.includes(prefix + "splat"), name + " broadcast");
        assert.equal(kernel[name].length, 4, name + " arity");
        for (const n of [0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 15, 16, 17, 31, 32, 33, 257]) {
            // 让输出和轮流复用的输入紧贴内存末端。多读写一个尾元素就会触发越界。
            // 另两段仅按元素对齐，保留中间哨兵，检查所有非目标字节。
            const end = data.length - n;
            const left = 1, right = n + 3;
            const inputs = scale ? [[left], [end]] : [[left, right], [end, right], [left, end], [end, end]];
            for (const [x, y] of inputs) {
                raw.fill(0x5a);
                for (let i = 0; i < n; i++) {
                    data[x + i] = samples[i % samples.length];
                    if (!scale && y !== x) data[y + i] = samples[(i + 3) % samples.length];
                }
                const guard = raw.slice(0, end * width);
                const expected = Type.from({ length: n }, (_, i) =>
                    compute(data[x + i], scale ? factor : data[y + i]));
                const result = kernel[name](base + end * width, base + x * width,
                    scale ? factor : base + y * width, n);
                const label = [name, n, x, y].join("/");
                assert.equal(result, undefined, label);
                assert.deepEqual(raw.subarray(0, guard.length), guard, label + " guard");
                for (let i = 0; i < n; i++) assert.equal(data[end + i], expected[i], label + "/" + i);
                checks++;
            }
        }
    }
}
console.log("PASS SharpJs.SIMD.Wasm", bytes.length, "bytes,", names.length, "SIMD kernels,", checks, "ABI cases");
