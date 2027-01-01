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

[Program.cs](Program.cs) 在 CoreCLR 下写入 `reference.txt`。Node.js 和浏览器读取它，对照 SDK 从 [Probe.cs](Probe.cs)、[SharedProbe.cs](SharedProbe.cs)、[StaticProbe.cs](StaticProbe.cs) 和 [AtomicProbe.cs](AtomicProbe.cs) 生成的模块。浏览器首次运行前安装 Playwright 对应版本及系统依赖，之后只需运行循环。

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
- `handle.cancel()` 可直接移除队首、队中或队尾的待执行工作项，保留其余工作项的顺序。运行中的工作采用协作取消，长计算循环需检查 `ThreadingRuntime.Current.IsCancellationRequested`。从 `Monitor.Wait` 取消时先恢复锁的递归深度，再抛出异常。
- 线程池回调抛错或结束时仍持有锁，宿主会终止该 Worker，释放遗留锁和线程槽后再拒绝 `handle.done`。正常完成的工作项复用当前 Worker。托管回调的未捕获异常通过 `drain()` 或 `runMain()` 传给宿主。
- `runtime.pool` 显示池内线程、活动和排队数量。默认使用 4 个工作线程的上限，按需创建。全部阻塞且仍有排队工作时，可在剩余槽位内临时增加线程。普通 `QueueUserWorkItem` 捕获执行上下文，`UnsafeQueueUserWorkItem` 跳过捕获。
- 空闲时可用 `await runtime.collect()` 结束池内空闲线程并回收不可达对象，返回回收的字节数。用 `runtime.heapBytesUsed` 观察占用。最后用 `await runtime.uninstall()` 关闭线程池、解除共享绑定并恢复模块原有的本地存储。

## 共享边界

ABI 2 提供 64 个可复用的 Worker 槽、1024 个显式共享 `Int32`、256 把显式锁和 4096 个对象锁槽。C# 通过 `SharpJs.Web.ThreadingRuntime.Current` 取得 `Words` 和 `Monitor(slot)`。多方更新同一位置时，使用 `Interlocked` 或同一把锁。共享堆默认 8 MiB，`heapBytes` 必须是 8 的倍数。

首次发布时校验整个对象图。托管对象、装箱值、可写数据字段、密集数组和由当前宿主分配的数值数组可共享，保留别名和循环引用。发布后的数组长度固定。任意函数、DOM 资源、任务、未登记的框架状态、只读数据字段和访问器不能作为共享数据传入。

对象和文本从共享堆低地址分配，数值数组从高地址分配。`collect()` 回收数值数组区靠近空闲区的连续部分，并在复用前清零。以下情况会限制回收。

- 存活的共享对象或静态字段可以指向宿主尚未读取的切片。回收时会追踪这些引用。
- 宿主创建或读到的共享数组可以派生任意数量的 `subarray`。为保护这些切片，运行时保留从最低已暴露地址到堆末端的存储，直到宿主卸载。
- 结构化克隆结果中若含共享缓冲区、共享视图或无法检查的宿主对象，宿主会保留当时的数值数组区。普通对象、循环引用和私有数组副本可以与 Worker 的临时数组独立回收。

应用静态存储按模块 URL 和闭合类型区分。类型初始化只执行一次，失败后不重试。`[ThreadStatic]` 字段和编译器委托缓存属于各自的线程。托管代码直接读写共享字段，JS 侧公开的 ESM 字段绑定在本地写入、模块加载、线程完成或 `drain` 等同步点刷新。

## 字段与原子访问

[单元素视图测试](check.mjs)把 `runtime.words[17]` 映射到一个 `Int32Array` 子类的第 0 项。传给 [AtomicProbe.Increment](AtomicProbe.cs) 后，`Interlocked.Increment(ref cells[0])` 将该槽从 `int.MaxValue` 加到 `int.MinValue`。另一个 Worker 再次递增时，视图读到新值，第一次调用返回的 `number` 保持原值。槽地址取决于宿主分配的缓冲区和字节偏移，单独创建子类实例不会自动接入共享区。

编译器为同一模块内存储转换相同的字段复用引用工厂。宿主的 `fieldReference` 按取址时的接收者和字段查找共享单元，保留先取址再发布的引用。结构体内部指针随整值写回更新。公开静态字段按声明和存储名登记，导入别名和读写转换函数不参与身份比较。[跨模块用例](StaticPeer.cs)检查 `uint.MaxValue` 在 JS 导出上是 `4294967295`，在托管比较交换时和 `-1` 的 32 位模式相同。

[AtomicProbe.cs](AtomicProbe.cs) 用两个 Worker 更新字段和偏移为 1 个元素的切片，同时检查未选中的首元素。`long` 和 `ulong` 的初值为 `(1L << 54) + 1`，覆盖超过 `number` 精确范围的低位、继承字段、并发累加和回绕。`Volatile` 覆盖 13 种基元的读写，另用 `-0.0f` 和 `3.1` 检查浮点符号和精度。

JS 端的模块登记协议为 `SharpJs.Threading.Modules.v3`，编译器登记 64 位整数字段及冻结值布局。共享字段和切片使用 `BigInt64Array` 的原子操作，独立的 64 位数据槽不参与引用扫描。[ABI 测试](abi.mjs)检查连续 10,000 次宽整数原子操作不会继续占用共享堆。WASM ABI 仍为 2。

独立 Worker 和线程池回传 `decimal` 时，布局描述和结果一起克隆，接收端把四个字恢复为本地冻结实例。嵌套数组、数据字段、`Map` 和 `Set` 中的重复引用会保留，普通四元素数组保持原样。布局检查跳过访问器，避免额外触发 getter。通过 getter 临时生成的值遵循宿主的结构化克隆规则。

## 实测

2026-12-31 在 Linux 上以 .NET SDK 11.0.101、Rust 1.103.0-nightly 和 Binaryen 120 运行[线程工作流](../../../.github/workflows/threading.yml)中的检查。Node.js 26.15.1、Chromium 161、Firefox 162、WebKit 27.2 均通过。4 个 Worker 的原子计数和锁保护计数各为 40,000。显式共享槽、托管对象图、线程池、静态字段、本地原子操作、跨线程原子操作与 CoreCLR 的结果依次为 12,000、3,043、357、1,002、18,014,398,509,481,986、18,014,398,509,483,984。另检查 FIFO 唤醒、阻塞补偿、主循环响应、取消、异常清理、70 次顺序复用、65 次启动失败后的恢复、2 KiB 共享堆回收及缓存模块重装。主环境及 Worker 中的 `OperatingSystem.IsBrowser()` 均返回 `true`。

[满载测试](check.mjs)让 64 个 Worker 递归获取同一把对象锁并等待。第 65 个启动请求被拒绝。`PulseAll` 唤醒全部 64 个等待者，随后每个 Worker 完成 1,000 轮竞争。原子计数和锁保护计数均为 64,000，退出后可再次启动线程。Node 和三种浏览器均通过。另在两个 CPU 核心上用 Node 连续运行 5 轮，结果一致。

[小堆测试](check.mjs)在 2 KiB 共享堆中连续 12 轮分配和回收 1,280 字节临时数组，核对新数组初值为零，宿主切片、跨线程共享切片和 `Map` 中返回的切片均保留原值。另连续运行三次 SDK 生成的 `Share`，每次结果均为 3,043，回收后占用一致。[ABI 测试](abi.mjs)还检查已回收的文本空间用于数值数组时的零初值，以及嵌套初始化时两个环境对同一静态字段的读写。

| 产物 | 未压缩字节 | Brotli 字节 |
| --- | ---: | ---: |
| `threading.wasm` | 4,270 | 2,285 |
| `host.mjs` | 22,320 | 5,679 |
| `worker.mjs` | 2,570 | 896 |
| `heap.mjs` | 38,195 | 9,403 |
| `managed.mjs` | 6,965 | 2,088 |
| `pool.mjs` | 7,545 | 1,962 |

10 KiB 上限只计入 `wasm-opt -Oz` 后再经 Brotli 压缩的 WASM。与 `7be9f08` 相比，WASM 压缩后增加 312 字节，五份 JS 合计从 15,510 字节增至 20,028 字节。锁表和 64 个私有栈仍适配 10 页共享 WASM 内存。

### 对比运行时开销

[measure.mjs](measure.mjs) 默认读取本次构建的发布目录，也可以传入另一份完整的 ABI 2 发布目录。对照时请让两个版本使用同一份探针和同一版本的 Node。测量单独运行，CI 只断言执行结果。

```sh
node tests/conformance/threading/measure.mjs
node tests/conformance/threading/measure.mjs "$BASELINE_RELEASE"
```

2026-12-31 在 Linux、Core i5-12400、Node.js 26.15.1 上用 `taskset -c 8,10` 固定到两个核心。基线来自 `7be9f08`，两版交错运行 5 轮，每轮交换先后顺序。每轮各项目预热 2 次，取后续 7 次的中位数。下表为 5 轮中位数的中位数。4,096 项引用数组连同其外层对象的共享堆占用从 88,104 字节减至 32,960 字节，减少 62.6%。此处只统计共享堆，未统计各 JS 环境的本地对象和索引。

| 项目 | 次数 | 基线毫秒 | 优化后毫秒 |
| --- | ---: | ---: | ---: |
| 复用一个 Worker，入队并等待全部结果 | 1,500 | 62.713 | 17.257 |
| 逐个等待同一 Worker 返回 256 KiB 私有数组 | 80 | 26.153 | 11.868 |
| 共享数值字段自增 | 200,000 | 39.944 | 21.442 |
| 读取相同 UTF-16 文本 | 100,000 | 46.000 | 4.803 |
| 读回并写入同一对象引用 | 100,000 | 23.901 | 17.345 |
| `Int32Array` 切片交换 | 50,000 | 4.196 | 2.464 |
| `Float32Array` 切片交换 | 50,000 | 59.013 | 2.356 |
| `Float64Array` 切片交换 | 50,000 | 53.847 | 2.671 |
| 无竞争锁进入并退出 | 200,000 | 18.514 | 8.376 |
| WASM 回调结束时核对持锁数 | 10,000 | 36.564 | 0.112 |
| 轮询 128 个类型的初始化状态 | 2,000 | 367.271 | 0.536 |
| 按方法签名及身份查找、捕获和调用委托 | 10,000 | 56.154 | 4.499 |

队列和数组返回计时含消息往返，不含 Worker 启动。线程调度受机器负载影响，五轮队列中位数在基线为 37.509 至 66.157 毫秒，优化后为 16.622 至 21.906 毫秒。私有数组返回仍由消息通道复制一次。

切片交换轮换访问 16 个下标。持锁数和初始化状态分别直接调用 WASM 与宿主接口，普通 C# 静态字段访问可能已由编译器省去重复检查。委托探针采用 64 个模拟模块、共 1,024 个方法，在同一环境调用，不含跨线程通信。以上为本机观测，不能据此推算整套应用或浏览器的加速比例。
