# 已知限制

| 遇到的情况 | 先检查什么 |
| --- | --- |
| 大整数算出的结果差了 1 | JS 的 `2 ** 53 + 1` 和 `2 ** 53` 相等。需要精确整数时，从 C# 开始使用 `BigInteger`。[两端的具体结果](../tests/conformance/language/number-results.json) |
| 用 `[Chunk]` 找不到源文件 | 保留匹配的 Portable PDB，或在 `[Chunk]` 中明确写出模块路径。打开源码映射无法补回缺失的调试信息。 |
| 某个 .NET 方法报 `SJS0009` | 查诊断中给出的完整签名。同名重载可能依赖不同的运行时功能，见[框架调用](GOAL.md#54-可达性截断与虚派发m1m2)。 |
| `Task<T>.Result` 报 `SJS0009` | 优先使用 `await`。若已在调用方等待，检查辅助方法的其他调用、委托取址、参数重赋值及分支合流。只有每条到达路径都能证明同一任务已结束才允许读取，见[正反例](../tests/Infrastructure/TaskResultCases.cs)。 |
| Node.js 中 `OperatingSystem.IsBrowser()` 返回 `true` | 该值表示 SharpJs 目标平台。访问 DOM 前请检查宿主实际提供的能力。 |
| `Thread` 无法启动或等待 | 检查是否已安装[线程宿主](../tests/conformance/threading/README.md)，入口是否为宿主已加载的静态导出。主事件循环可用 `Join(0)` 轮询，阻塞等待仅限 Worker。 |
| 模块初始化报 `SJS0013` | 含顶层 `await` 的模块进入了依赖环。把双方共用的部分移到独立模块，或在加载完成后显式调用异步初始化函数。 |
| 修改代码后仍看到上一次的脚本 | 先确认本次构建成功。失败时 SDK 会保留上次生成的文件。 |

运行时动态加载程序集、跨 Worker 共享任意托管对象和同步阻塞等待任务超出当前支持范围。其他问题可查[诊断码](GOAL.md#9-sdk-集成与诊断)和[待验证项](ROADMAP.md#当前推进)。
