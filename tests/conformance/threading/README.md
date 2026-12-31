# Worker 与共享内存回归

普通 `Task`、`await` 和 `BrowserSynchronizationContext` 使用当前事件循环。需要跨 Worker 共享托管数据、启动 `Thread` 或提交 `ThreadPool` 工作项时，安装 [SharpJs.Threading.Wasm](../../../src/SharpJs.Threading.Wasm/)。[check.mjs](check.mjs) 在安装前先调用一次异步导出，检查两条路径可以分开使用。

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

[Program.cs](Program.cs) 在 CoreCLR 下写入 `reference.txt`。Node.js 和浏览器读取它，对照 SDK 从 [Probe.cs](Probe.cs)、[SharedProbe.cs](SharedProbe.cs) 和 [StaticProbe.cs](StaticProbe.cs) 生成的模块。浏览器首次运行前安装 Playwright 对应版本及系统依赖，之后只需运行循环。

```sh
dotnet run --file scripts/csharp/check-threading-browser.cs -c Release -- --install chromium firefox webkit
for engine in chromium firefox webkit; do
    dotnet run --file scripts/csharp/check-threading-browser.cs -c Release -- "$engine"
done
```

## 加载线程宿主

部署时把 `src/SharpJs.Threading.Wasm/target/release/` 下的 `host.mjs`、`worker.mjs`、`heap.mjs`、`managed.mjs`、`pool.mjs` 和 `threading.wasm` 放在同一目录。浏览器页面需要跨源隔离以使用共享内存。[测试服务器](../../../scripts/csharp/check-threading-browser.cs) 在本机同源提供模块，设置 `Cross-Origin-Opener-Policy: same-origin` 和 `Cross-Origin-Embedder-Policy: require-corp`，并验证未隔离页面在创建 Worker 前失败。

以下示例放在本测试目录。`runMain` 让应用 Worker 加载模块并执行 `SharedProbe.Share`。该方法会启动线程，同步执行 `Thread.Join` 和 `Monitor.Wait`。页面仍可处理定时器、绘制和唤醒请求。

```js
import { createThreading } from "../../../src/SharpJs.Threading.Wasm/target/release/host.mjs";

const runtime = (await createThreading({ poolSize: 4, heapBytes: 8 * 1024 * 1024 })).install();
try {
    const app = new URL("./bin/Release/js/shared.js", import.meta.url);
    console.log(await runtime.runMain(app, "Share")); // 3043
    console.log(await runtime.runMain(app, "Pool"));  // 357
    await runtime.collect();
} finally {
    await runtime.uninstall();
}
```

在 Node.js 中像 [node.mjs](node.mjs) 一样传入 Worker 构造函数和 WASM 字节，替换上面的创建步骤。

```js
import { Worker } from "node:worker_threads";
import { readFile } from "node:fs/promises";

const wasm = await readFile(new URL("../../../src/SharpJs.Threading.Wasm/target/release/threading.wasm", import.meta.url));
const runtime = (await createThreading({ Worker, wasm })).install();
```

## 入口和生命周期

- `await runtime.load(url)` 在当前环境登记模块导出，并为模块和依赖重新绑定共享静态字段。若模块已预加载或宿主卸载后重装，在当前环境调用这些导出前仍须调用新宿主的 `load`。同一宿主重复加载不会重复初始化。
- `runtime.start(fn, argument)` 启动独立 Worker，`runtime.queue(fn, argument)` 将工作交给可复用的线程池。JS 调用方从 `load` 的返回对象取得 `fn`，通过 `await handle.done` 取得结果。返回已发布的对象时保留引用身份，其他结果须能结构化克隆。托管代码可直接使用编译器登记的私有方法、实例方法和捕获闭包。
- `await runtime.drain()` 等待当前宿主的前台线程、后代线程和池内工作，并报告未捕获的托管工作项异常。`runMain(url, name, argument, { signal })` 自动等待这些工作结束，入口和回调同时失败时，`AggregateError.cause` 保留入口异常。页面及 Node 主循环可用 `Join(0)` 轮询，只有 Worker 可以同步阻塞。普通任务仍遵守 [Task 完成性规则](../../../docs/GOAL.md#66-asyncm4)。
- `handle.cancel()` 可移除尚未执行的工作项。运行中的工作采用协作取消，长计算循环需检查 `ThreadingRuntime.Current.IsCancellationRequested`。从 `Monitor.Wait` 取消时先恢复锁的递归深度，再抛出异常。
- `runtime.pool` 显示池内线程、活动和排队数量。默认使用 4 个工作线程的上限，按需创建。全部阻塞且仍有排队工作时，可在剩余槽位内临时增加线程。普通 `QueueUserWorkItem` 捕获执行上下文，`UnsafeQueueUserWorkItem` 跳过捕获。
- 空闲时可用 `await runtime.collect()` 结束池内空闲线程并回收不可达对象，返回回收的字节数。用 `runtime.heapBytesUsed` 观察占用。数值数组的底层存储保留到卸载，避免破坏切片。最后用 `await runtime.uninstall()` 关闭线程池、解除共享绑定并恢复模块原有的本地存储。

## 共享边界

ABI 2 提供 64 个可复用的 Worker 槽、1024 个显式共享 `Int32`、256 把显式锁和 4096 个对象锁槽。C# 通过 `SharpJs.Web.ThreadingRuntime.Current` 取得 `Words` 和 `Monitor(slot)`。多方更新同一位置时，使用 `Interlocked` 或同一把锁。共享堆默认 8 MiB，`heapBytes` 必须是 8 的倍数。

首次发布时校验整个对象图。托管对象、装箱值、可写数据字段、密集数组和由当前宿主分配的数值数组可共享，保留别名和循环引用。发布后的数组长度固定。任意函数、DOM 资源、任务、未登记的框架状态、只读数据字段和访问器不能作为共享数据传入。

应用静态存储按模块 URL 和闭合类型区分。类型初始化只执行一次，失败后不重试。`[ThreadStatic]` 字段和编译器委托缓存属于各自的线程。托管代码直接读写共享字段，JS 侧公开的 ESM 字段绑定在本地写入、模块加载、线程完成或 `drain` 等同步点刷新。

## 实测

2026-12-31 在 Linux 上以 .NET SDK 11.0.101、Rust 1.103.0-nightly 和 Binaryen 120 运行[线程工作流](../../../.github/workflows/threading.yml)中的检查。Node.js 26.15.1、Chromium 161、Firefox 162、WebKit 27.2 均通过。4 个 Worker 的原子计数和锁保护计数各为 40,000。显式共享槽、托管对象图、线程池和静态字段与 CoreCLR 的结果依次为 12,000、3,043、357、1,002。另检查 FIFO 唤醒、阻塞补偿、主循环响应、取消、异常清理、70 次顺序复用、65 次启动失败后的恢复、2 KiB 共享堆回收及缓存模块重装。主环境及 Worker 中的 `OperatingSystem.IsBrowser()` 均返回 `true`。

| 产物 | 未压缩字节 | Brotli 字节 |
| --- | ---: | ---: |
| `threading.wasm` | 3,722 | 1,973 |
| `host.mjs` | 21,505 | 5,495 |
| `worker.mjs` | 2,111 | 737 |
| `heap.mjs` | 23,577 | 6,049 |
| `managed.mjs` | 5,215 | 1,560 |
| `pool.mjs` | 6,218 | 1,669 |

10 KiB 上限只计入 `wasm-opt -Oz` 后再经 Brotli 压缩的 WASM。五份 JS 的体积单列。
