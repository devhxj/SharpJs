# 接下来要验证什么

## 当前推进

优先处理会产生错误结果或让程序崩溃的问题。以下四组回归已有[独立输入](../tests/conformance/language/audit/boundary/)。在仓库根目录运行 `dotnet run --file scripts/csharp/check-language.cs -c Release -- --prefix audit/boundary/ --out artifacts/boundary`，逐项对照 CoreCLR 和 LibNode，并比较两次编译的产物。

| 问题 | 已验证 | 后续边界 |
| --- | --- | --- |
| 带格式的整数和枚举 | 整数 `B/D/X/G/E/F`、枚举 `G/F/D/X` 的直接调用与插值，含负数、无符号值、同值枚举和格式异常 | 自定义数字格式和区域相关格式需要各自的差分输入。[宽整数用例](../tests/conformance/language/arithmetic/WideInteger.cs)按 `bigint` 逐值比较。原生整数仍受 [GOAL §4.3](GOAL.md) 的精度范围限制。 |
| Unicode 大小写和 JSON 转义 | 不变区域性下的简单映射、序数忽略大小写、字符串与属性名转义、代理项和非有限数 | 升级 .NET 或 JS 引擎时重新核对 Unicode 数据。区域相关的排序规则另行验证。 |
| `TrailingZeroCount` | 32 位直接运算、64 位软件实现、零值、高位、空 Span 与切片。JS 环境不暴露 x86 BMI1 指令集 | 新增硬件内置函数时同时核对可用性探测和直接调用。 |
| 自定义 `IValueTaskSource` | 泛型和非泛型源的令牌、注册时完成、显式回调、成功、失败、取消、重复消费以及 JS 导出 | JS 在事件循环中执行。源收到调度标志，尚未验证跨线程上下文传播。 |

## 异步与线程

- [任务完成性](../tests/Infrastructure/TaskResultCases.cs)由编译器与分析器共用正反例，覆盖别名、分支合流、异常路径、重赋值、续体和私有方法。未证明全部调用方安全时仍报告 `SJS0009`。
- [异步差分](../tests/corpus/runtime-async/)与[导出测试](../tests/SharpJs.Compiler.Tests/Translation/Methods/AsyncProtocolTests.cs)检查直接异步 CIL、传统状态机、原生 Promise、异常与清理顺序。[语言样本](../tests/conformance/language/audit/async/)另查 `WhenAll`、续体和上下文隔离。
- [线程工作流](../.github/workflows/threading.yml)独立验证 [WASM 与 Worker](../tests/conformance/threading/README.md) 的体积、ABI 2、SDK 产物和浏览器执行。回归覆盖共享对象图与静态字段、线程池复用和阻塞补偿、应用入口同步等待、主事件循环响应、卸载重装及空闲回收。[原子访问用例](../tests/conformance/threading/AtomicProbe.cs)核对 32 位无符号边界、超出 53 位的长整数计数、溢出回绕、切片偏移及浮点读写。Node 和三个浏览器引擎另查 64 个 Worker 争用同一把锁、全部唤醒、槽位复用，以及小堆上循环回收临时数值数组。后续需评估长期持有切片造成的碎片和更多框架对象布局。

## AwAUI Browser 专题

[AwAUI 专题计划](AwAUI.md)已完成官方 0.4.0 Browser 计数器对照。AwAUI 侧只替换 NetWasm 宿主和互操作。完整翻译从 1,936 条错误降至 0 错误、0 警告。Chrome 中 WebGL2 与 Canvas 2D 两条路径各通过 7 个检查点，14 对截图与 .NET WebAssembly 基线逐字节一致。SharpJs 页面请求中没有 .NET 加载器、程序集或 Wasm。结论限于这份模板和已执行的路径，命令与边界见[实验记录](../tests/conformance/awaui/README.md)。

## 复现与验证命令

从仓库根目录运行。改动编译器时，对比普通构建和带源码映射的构建。

```sh
dotnet build SharpJs.slnx -c Release
dotnet test --solution SharpJs.slnx -c Release --no-build
dotnet run --project tests/differential/Differential -c Release --no-build -- run --no-build --out artifacts/plain/coreclr
dotnet run --project tests/differential/Differential -c Release --no-build -- run --no-build --source-map --out artifacts/maps/coreclr
```

[CI 工作流](../.github/workflows/ci.yml)列出完整输入和执行顺序。专项检查见 [IL 读取](../tests/conformance/il-reader/README.md)、[语言样本](../tests/conformance/language/README.md)、[大应用](../tests/conformance/large-app/README.md)和[第三方库](../tests/conformance/real-library/README.md)。
