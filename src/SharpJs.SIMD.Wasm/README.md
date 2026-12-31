# SharpJs.SIMD.Wasm

这里维护 SharpJs 的 Rust WebAssembly SIMD 批量运算内核。应用仍使用标准 C# API，业务项目无需引用 Rust 项目或额外的 SharpJs 类型。入口签名由 [TensorPrimitivesModule](../SharpJs.BCL/module/TensorPrimitivesModule.cs) 绑定，实例、内存和分块由 [TensorKernels](../SharpJs.BCL/wasm/TensorKernels.cs) 管理。普通 SDK 构建只读取已生成的字节。

```csharp
using System.Numerics.Tensors;

public static class Samples
{
    public static void Scale(ReadOnlySpan<float> values, float gain, Span<float> output)
        => TensorPrimitives.Multiply(values, gain, output);
}
```

已核对 `System.Numerics.Tensors` 11.0.1 中的 `float` 非泛型签名和 `float`、`double` 泛型签名，共 15 个。每次进入 Wasm 处理一段连续输入，`v128` 只在线性内存和 Wasm 内部寄存器间流动。该实验证明的是批量运算路径。普通 `Vector128<T>` 表达式、`PackedSimd`、其他数值类型及整段循环自动融合需要各自的验证。

## ABI

| C# 操作 | Wasm 导出（各有 `_f32`、`_f64` 版本） | 参数顺序 |
| --- | --- | --- |
| Add、Subtract、Multiply、Divide | `add`、`sub`、`mul`、`div` | `dst, x, y, n` |
| Multiply 向量乘标量 | `scale` | `dst, x, factor, n` |

- 每个指针都是本实例线性内存中的字节偏移，按对应标量的大小对齐。`n` 是元素数。调用方提供所有有效区间并负责越界检查。内核无导入、无分配器，不保留指针。向量尾部按标量处理。
- 目标和任一输入允许同起点覆盖或完全分离。C# 绑定先检查输入长度、目标容量和部分重叠。每个向量先读完再写，目标多余的元素保持不变。
- 每个 ES 模块在首次非空计算时同步创建实例。工作区从 `__heap_base` 开始，每个输入每块至多 1 MiB，覆盖第一块输入后只写回有效元素。内存增长后重建视图。缺少 `atob`、WebAssembly 或 SIMD 支持时报告 `PlatformNotSupportedException`。
- 生产构建不包含计时内核。`measure` 功能额外导出 `mix_f32`，用于测量组合计算。复制成本和跨边界调用次数随工作负载变化，不能由单次内核时间推断端到端加速。

## 构建和核对

在仓库根目录运行。需要 .NET SDK 11、rustup、Node 和 WABT 的 `wasm-objdump`。Cargo 必须从本目录启动以读取 [目标参数](.cargo/config.toml) 和 [工具链](rust-toolchain.toml)。

```bash
(cd src/SharpJs.SIMD.Wasm && cargo fmt --check && cargo clippy --locked --release --all-features -- -D warnings)
dotnet run --file scripts/csharp/sync-tensor-kernels.cs -c Release -- --check
node tests/conformance/simd/abi.mjs
```

变更内核后用 `--write` 更新 [TensorKernelBytes.g.cs](../SharpJs.BCL/wasm/TensorKernelBytes.g.cs)，再执行 `--check`。脚本在独立目录构建两个版本，将二进制复制到 `artifacts/simd/sharpjs_simd_wasm.wasm` 和 `artifacts/simd/measure.wasm`。

验证标准 C# 到 JavaScript 的完整调用链时，先构建 Release SDK，再运行以下命令。npm 依赖只用于测试对照。浏览器脚本接受 Chrome 可执行文件路径、`firefox` 或 `webkit`，相应浏览器需已安装。

```bash
dotnet build src/SharpJs.Sdk -c Release
npm ci --prefix tests/conformance
dotnet run --project tests/conformance/simd -c Release
node tests/conformance/simd/check.mjs
dotnet run --file scripts/csharp/check-simd-browser.cs -c Release -- "$CHROME"
node tests/conformance/simd/measure.mjs
```

2026-12-31 使用 Rust 1.100.0、.NET SDK 11.0.101 和 Node 26.15.1 验证。默认构建 2,101 字节，10 个计算导出，ABI 和指令检查共 612 项通过。计时构建 2,349 字节。另见 [C# 差分语料](../../tests/corpus/tensors/) 和 [浏览器检查](../../tests/conformance/simd/check.mjs)。
