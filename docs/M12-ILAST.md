# M12 语言覆盖与 ILAst 节点验收

2026-12-25 在 Linux x64 完成 [GOAL §10.12](../GOAL.md#1012-m12-语言覆盖与-ilast-节点) 本地验收。基线为 .NET SDK 11.0.100、CoreCLR 11.0.0、C# 15、ICSharpCode.Decompiler 11.3.0.10298、Acornima 1.9.5、LibNode 26.3.28。输入来自当前工作区的 Release 程序集。上轮数据见 [M11](M11-ILAST.md)。

**111 个独立 C# 输入全部通过，合并语料和专项测试后，98 种有效节点都有实际生成的 ESTree 方法体。** [逐节点见证](M12-NODE-WITNESSES.tsv) 保存每种节点的一条方法记录，策略与生产入口见 [节点矩阵](M9-NODES.md)。这里统计的是节点种类。一个节点可能有多种操作数、绑定、泛型实例和控制流上下文，测试覆盖范围以具体输入为准。

## 生产路径

[Compiler](../src/SharpJs.Compiler/SharpJs.Compiler.csproj) 直接引用 ILSpy，CLI 通过 Compiler 使用。SharpJs 先用类型化栈槽和 CFG 验证 CIL，再把绑定、类型、地址和复制要求关联到原始 IL 位置。[ILAstPipeline](../src/SharpJs.Compiler/Ir/Decompiler/ILAstPipeline.cs) 复用 ILSpy 的 ILReader、ILFunction 与分阶段 IL 变换。[结构化方法管线](../src/SharpJs.Compiler/Ir/StructuredMethodPipeline.cs) 读取恢复后的树，按节点身份和求值顺序构造无栈槽的目标操作与控制流，再由 Acornima 构造并打印 ES2022 模块。生成的模块运行时无需 ILSpy。

[表达式树转换](../src/SharpJs.Compiler/Ir/Decompiler/ILAstExpressionTrees.cs) 复用上游语句组中的 `TransformExpressionTrees`。编译器识别仅被 `Compile()` 使用的 lambda，在调用时执行转换、装拆箱和检查。普通 CIL 与表达式树共用 `BoundConv.RequiredHelper` 选择溢出及浮点转换依赖。动态调用复用上游恢复的 [动态指令](../src/SharpJs.Compiler/Ir/Decompiler/ILAstDynamic.cs)，短路右侧和读改写目标分别保留条件求值和单次求值。

## 八项编译完整度

| 领域 | 实现及可复核行为 | 验证入口 |
|---|---|---|
| 比较、布尔、类型测试 | 区分空引用、空字符串、数值零和布尔值。验证三值逻辑与同步、异步 JS 消费者观察到的布尔类型 | `BooleanBoundaryTests.JavaScriptConsumersObserveBooleansAndArrayIdentity`、`EmptyString`、`Truth` |
| 类型身份、数组、装箱 | 闭合泛型和 Task 类型、运行时句柄、交错数组的协变写检查、矩形数组的维度与元素地址、结构体读写复制 | [TypeScenarios](../tests/corpus/m12-types/TypeScenarios.cs)、`TypeTokens`、`MetadataHandlesAndFiniteChecksAgreeWithCoreClr` |
| 调用分派与模块链接 | 解析静态抽象成员及默认实现。检查具名导入、别名、星号再导出和歧义，保留相同来源的共享导出 | [静态接口测试](../tests/SharpJs.Compiler.Tests/StaticInterfaceDispatchTests.cs)、[模块链接测试](../tests/SharpJs.Compiler.Tests/M12ModuleLinkTests.cs) |
| 集合与 LINQ | 对照字典遍历中新增、覆盖、移除、清空和再次插入。验证延迟查询、稳定排序、键选择器调用次数、分组和截取 | `DictionaryMutation`、`DictionaryKeys`、`OrderedQuery`、[LINQ 样本](../tests/conformance/language/linq/) |
| 语言值语义 | 元组字段地址、长元组 Rest 复制与格式化、record 的 with 和相等性、可空 decimal 精确比较、受约束泛型算术与模式 | [语言差分测试](../tests/SharpJs.Compiler.Tests/M12LanguageSemanticsTests.cs)、[语料](../tests/corpus/m12-types/LanguageScenarios.cs) |
| 字符串、基础库、事件 | 插值格式、Split 限额与裁剪、解析、Guid、日期、原子操作及动态事件增删 | `FormatNumbers`、`SplitLimited`、`ParseText`、`GuidIdentity`、`DateParts`、`Atomic`、`DynamicEvent` |
| 挂起、迭代、资源 | WhenAll 数组、Span 与枚举输入，预取消、延迟取消、注册释放、回调顺序及异常，正常和异常路径的异步清理。独立导出满足协议时生成原生 await 或 yield | [异步场景](../tests/corpus/async-m12/AsyncM12.cs)、[挂起 golden](../tests/SharpJs.Compiler.Tests/SuspensionGoldenTests.cs)、`StateMachineAdoptionTests` |
| 语言与节点门禁 | 每个样本独立编译并比较两次输出。按生成方法汇总访问记录，节点缺失、错误提供者、保守重读、栈槽或分派残留会导致语料检查失败 | [111 个样本与原分组](../tests/conformance/language/README.md)、[语言检查](../scripts/csharp/check-language.cs)、[节点检查](../scripts/csharp/check-ilast.cs)、[CI](../.github/workflows/ci.yml) |

## 节点证据如何计数

[结构采集](../scripts/csharp/measure-estree.cs) 订阅已生成的方法体，并核对编译返回的记录顺序。25 组语料覆盖 89 种，包含 13 种动态指令、表达式树转换、固定区、托管函数指针、TypedReference、UTF-8 常量、锁、三值布尔及挂起节点。[指令语料](../tests/corpus/m12-types/InstructionScenarios.cs) 同时验证了共享缓冲区不同宽度的读写、异常时机和副作用。[测试采集](../tests/SharpJs.Compiler.Tests/Infrastructure/TranslationEvidence.cs) 在设置 `SHARPJS_VISITS` 时记录专项测试实际发射的函数体。两组取并集，额外 9 种如下。

| 节点 | 方法与断言 |
|---|---|
| `Arglist` | `MemoryTranslationTests.ArglistCountsOnlyOptionalArguments` 编译真实变参签名并在 JS 检查可选参数数量。Unix CoreCLR 无法执行此托管变参调用 |
| `Cpblk`、`Initblk`、`SizeOf` | `MemoryTranslationTests.MemoryBlocksMatchCoreClrAndPreserveIndependentBuffers` 对照复制后独立修改。另测 Pack、显式布局、枚举、嵌套结构及内联数组 |
| `LdMemberToken`、`Ckfinite`、`DebugBreak` | `M12TypeSystemTests.MetadataHandlesAndFiniteChecksAgreeWithCoreClr` 比较方法与字段句柄、有限数和溢出异常。断点只核对输出的 `debugger` 语句 |
| `LdVirtFtn` | `M12ControlTests.HandWrittenLdVirtFtnThroughCalliMatchesCoreClr` 验证间接调用传递实例接收者 |
| `TryFault` | `M3ExceptionTests.Node_FaultRegion_RunsOnThrowAndSkippedOnLeave` 验证抛出时执行、正常离开时跳过 |

另外两种无效节点由 `ILAstPipelineTests.InvalidCilDoesNotReturnATreeOrPoisonTheFollowingMethod` 用越界分支和栈下溢触发。检查 `InvalidBranch`、`InvalidExpression`、阶段和偏移，失败时不交出残缺方法树，并继续读取正常方法。

## 实测结果

| 项目 | 本地结果 |
|---|---|
| Release 与测试 | 零警告、零错误。定向 262 项通过。全量 3765 项通过，编译器 3751 项、分析器 14 项，零跳过 |
| 编译器覆盖率 | 行 17154/17527（97.87%），分支 17056/17896（95.31%）。两项门槛均为 95% |
| 独立语言矩阵 | 15 个领域，111/111 编译、链接、运行及确定性通过。各传入 -1、0、3，合计 333 组输入 |
| CoreCLR 与 LibNode | 普通、Source Map 各 25 组、3129 步通过。包含 120 步 m12-types 与 11 步 async-m12。模块图、声明和两次编译的逐字节确定性均通过 |
| 输出与可读性 | 90 个 JS 模块、88 份地图。预览 7 个完整 C# 输入并核对 13 个 JS 与类型模块 golden。零栈槽声明、零分派循环 |
| 结构 | 两次 JSONL 逐字节相同。2353 个方法体全部使用 ilspy-estree-v3。零保守重读、零结构回退。保留 46 个标签和 395 个 Clone 调用，其中 22 个嵌套。原生 async 5、同步生成器 3、异步生成器 2 |
| IL 双对照 | C# 15 自检通过。33 个程序集、26142 个方法、310852 条指令、368 个异常区域，与 ildasm 和 ILSpy 对照均为零差异、零未核对 |
| 额外负载 | 大应用 93 个方法，真实库负载 58 个方法，其中第三方程序集 4 个类型的 30 个方法。两项在 LibNode、外部 Node 26.13.1、JavaScriptCore 2.52.6 与 SpiderMonkey 140.8.0 均与 CoreCLR 一致 |

## 复现

在仓库根目录运行，完整 IL 输入列表与覆盖率参数见 [工作流](../.github/workflows/ci.yml)。本地 ildasm 来自 `runtime.linux-x64.Microsoft.NETCore.ILDAsm` 11.0.1。本地命令使用 `-p:NuGetAudit=false`，本轮未作依赖漏洞审计。

```sh
set -eu
mkdir -p artifacts
dotnet build SharpJs.slnx -c Release -p:NuGetAudit=false
SHARPJS_VISITS="$PWD/artifacts/test-visits.json" dotnet test --solution SharpJs.slnx -c Release --no-build
dotnet run --file scripts/csharp/check-language.cs -c Release -- --out artifacts/language
dotnet run --project tests/differential/Differential -c Release --no-build -- run --no-build --out artifacts/plain/coreclr
dotnet run --project tests/differential/Differential -c Release --no-build -- run --no-build --source-map --out artifacts/maps/coreclr
dotnet run --file scripts/csharp/inspect-emission.cs -c Release -- artifacts/plain/sharpjs artifacts/maps/sharpjs
dotnet run --file scripts/csharp/measure-estree.cs -c Release > artifacts/first.jsonl
dotnet run --file scripts/csharp/measure-estree.cs -c Release > artifacts/second.jsonl
cmp artifacts/first.jsonl artifacts/second.jsonl
dotnet run --file scripts/csharp/check-ilast.cs -c Release -- artifacts/first.jsonl --tests artifacts/test-visits.json
dotnet run --file scripts/csharp/preview-readable.cs -c Release -- artifacts/golden-preview
```

## 适用边界

- 动态调用限闭合世界内已保留的成员、目标和支持的运算。表达式树覆盖直接编译或经单次存储使用的参数、常量与转换。完整 DLR 重载决议、任意表达式树解释与成员级反射不在验证范围。
- 内存模型面向 64 位布局、已识别的托管地址和标量视图。这里的锁和原子操作按单线程 JS 环境验证。未验证跨线程竞争、任意原生地址、外部 ABI 或调试器挂起行为。
- 保留值复制与错误检查所需的临时量。复杂 async 继续使用托管协议。未穷举异步迭代取消与所有 BCL 重载。
- 本轮未执行 Windows、macOS、ARM、musl 或远端 CI。外部 JS 引擎仅运行两项额外负载。性能未作为验收条件。
