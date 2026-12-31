# Worker 与共享内存回归

普通 `Task`、`await` 和 `BrowserSynchronizationContext` 可独立运行。需要跨 Worker 使用 `Thread`、`Interlocked` 和 `Monitor` 时，再安装 [SharpJs.Threading.Wasm](../../../src/SharpJs.Threading.Wasm/)。[check.mjs](check.mjs) 在安装前先调用一次异步导出，检查这两条路径可以分开使用。

## 构建和验证

从仓库根目录运行。需要 .NET SDK 11、Node.js、rustup 和提供 `wasm-opt` 的 Binaryen。Rust 工具链由 [rust-toolchain.toml](../../../src/SharpJs.Threading.Wasm/rust-toolchain.toml) 固定。构建脚本只为线程模块编译 `core`。

```sh
dotnet run --file scripts/csharp/build-threading.cs -c Release
node tests/conformance/threading/abi.mjs
dotnet build src/SharpJs.Sdk -c Release
dotnet build tests/conformance/threading --disable-build-servers -c Release
dotnet run --project tests/conformance/threading -c Release --no-build
node tests/conformance/threading/node.mjs
```

[Program.cs](Program.cs) 在 CoreCLR 下写入 `reference.txt`。Node.js 和浏览器读取它，对照 SDK 从同一份 [Probe.cs](Probe.cs) 生成的模块。浏览器首次运行前安装 Playwright 对应版本及系统依赖，之后只需运行循环。

```sh
dotnet run --file scripts/csharp/check-threading-browser.cs -c Release -- --install chromium firefox webkit
for engine in chromium firefox webkit; do
    dotnet run --file scripts/csharp/check-threading-browser.cs -c Release -- "$engine"
done
```

## 加载线程宿主

部署时把 `src/SharpJs.Threading.Wasm/target/release/` 下的 `host.mjs`、`worker.mjs` 和 `threading.wasm` 放在同一目录。浏览器页面需要跨源隔离以使用共享内存。[测试服务器](../../../scripts/csharp/check-threading-browser.cs) 在本机同源提供模块，设置 `Cross-Origin-Opener-Policy: same-origin` 和 `Cross-Origin-Embedder-Policy: require-corp`，并验证未隔离页面在创建 Worker 前失败。

以下示例放在本测试目录，从页面启动一个 Worker 执行 `Probe.Run`。该方法内部还会创建线程并等待结束。

```js
import { createThreading } from "../../../src/SharpJs.Threading.Wasm/target/release/host.mjs";

const runtime = (await createThreading()).install();
try {
    const probe = await runtime.load(new URL("./bin/Release/js/threads.js", import.meta.url));
    console.log(await runtime.start(probe.Run).done);
} finally {
    runtime.uninstall();
}
```

在 Node.js 中像 [node.mjs](node.mjs) 一样传入 Worker 构造函数和 WASM 字节，替换上面的创建步骤。

```js
import { Worker } from "node:worker_threads";
import { readFile } from "node:fs/promises";

const wasm = await readFile(new URL("../../../src/SharpJs.Threading.Wasm/target/release/threading.wasm", import.meta.url));
const runtime = (await createThreading({ Worker, wasm })).install();
```

## 使用边界

- `runtime.load(url)` 登记模块的静态导出。每个 Worker 独立装载入口模块，闭包、普通对象和静态字段保留在各自的 JS 堆中。入口可接收一个标量或空值。返回值必须可结构化克隆。
- ABI 1 提供 64 个可复用的 Worker 槽、1024 个共享 `Int32` 和 256 把锁。C# 通过 `SharpJs.Web.ThreadingRuntime.Current` 取得 `Words` 和 `Monitor(slot)`。多方访问同一槽时，使用 `Interlocked`、`Volatile` 或约定同一把锁。
- 主事件循环可以 `await handle.done` 或用 `Join(0)` 轮询。只有 Worker 可以同步阻塞。取消采用协作方式，计算循环需检查 `IsCancellationRequested`。从 `Monitor.Wait` 取消时先恢复锁的递归深度，再抛出异常。所有 Worker 结束后才能卸载宿主。

## 实测

2026-12-31 在 Linux 上以 .NET SDK 11.0.101、Rust 1.103.0-nightly 和 Binaryen 120 运行[线程工作流](../../../.github/workflows/threading.yml)中的检查。Node.js 26.15.1、Chromium 161、Firefox 162、WebKit 27.2 均通过。4 个 Worker 的原子计数和锁保护计数各为 40,000，托管样本与 CoreCLR 同为 12,000。另检查 FIFO 唤醒、超时、取消、嵌套启动、异常清理和 70 次顺序复用。主环境及 Worker 中的 `OperatingSystem.IsBrowser()` 均返回 `true`。

| 产物 | 未压缩字节 | Brotli 字节 |
| --- | ---: | ---: |
| `threading.wasm` | 3,234 | 1,717 |
| `host.mjs` | 13,189 | 3,571 |
| `worker.mjs` | 1,876 | 669 |

10 KiB 上限只计入 `wasm-opt -Oz` 后再经 Brotli 压缩的 WASM。两份 JS 的体积单列。
