# 已知限制

| 遇到的情况 | 先检查什么 |
| --- | --- |
| 大整数算出的结果差了 1 | 检查 JS 是否从 `bigint` 字面量或十进制文本开始传值。`long` 与 128 位整数使用 `bigint`，`BigInt(9007199254740993)` 会把已舍入的数传入。原生整数仍使用 `number`。见[实参和边界](SDK.md#模块布局和调用)。 |
| 用 `[Chunk]` 找不到源文件 | 保留匹配的 Portable PDB，或在 `[Chunk]` 中明确写出模块路径。打开源码映射无法补回缺失的调试信息。 |
| 某个 .NET 方法报 `SJS0009` | 查诊断中给出的完整签名。同名重载可能依赖不同的运行时功能，见[框架调用](GOAL.md#54-可达性截断与虚派发m1m2)。 |
| `Task<T>.Result` 报 `SJS0009` | 优先使用 `await`。若已在调用方等待，检查辅助方法的其他调用、委托取址、参数重赋值及分支合流。只有每条到达路径都能证明同一任务已结束才允许读取，见[正反例](../tests/Infrastructure/TaskResultCases.cs)。 |
| Node.js 中 `OperatingSystem.IsBrowser()` 返回 `true` | 该值表示 SharpJs 目标平台。访问 DOM 前请检查宿主实际提供的能力。 |
| `Thread` 无法启动或等待 | 检查跨源隔离、[线程宿主](../tests/conformance/threading/README.md)和入口。用 `runMain` 让应用在 Worker 内同步等待。页面或 Node 主循环可用 `Join(0)` 轮询或等待 `handle.done`。 |
| 线程池没有执行下一项 | 检查池内回调是否持锁等待其他工作项。用 `runtime.pool` 查看活动和排队数量，`await runtime.drain()` 等待线程和工作项并接收未捕获的托管回调异常。 |
| 共享堆耗尽 | 用 `runtime.heapBytesUsed` 观察占用，在线程空闲时调用 `await runtime.collect()`。临时数值数组尽量在 Worker 内创建和使用。宿主取得的共享切片和存活的数组会限制[连续空间回收](../tests/conformance/threading/README.md#共享边界)。创建时可调整 `heapBytes`。 |
| 模块初始化报 `SJS0013` | 含顶层 `await` 的模块进入了依赖环。把双方共用的部分移到独立模块，或在加载完成后显式调用异步初始化函数。 |
| 修改代码后仍看到上一次的脚本 | 先确认本次构建成功。失败时 SDK 会保留上次生成的文件。 |

共享堆支持有布局信息的托管对象和数据字段。宿主资源、任意函数和任务对象无法直接共享。运行时动态加载程序集和同步阻塞等待任务超出当前支持范围。其他问题可查[诊断码](GOAL.md#9-sdk-集成与诊断)和[待验证项](ROADMAP.md#当前推进)。
