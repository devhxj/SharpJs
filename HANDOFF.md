# 工作交接

**2026-12-21 · `master` · [GOAL v0.5](GOAL.md) · [ROADMAP.md](ROADMAP.md)**

**Disguiser** 是一个独立的 **CIL→JavaScript 编译器**（模块契约参考 Jazor）。此前 GOAL v0.10（C# 对象图与编译期释放）与旧 `plan/00–13` 拆分计划已退役，历史保留在 Git 中。

## 1. 当前状态

| 项 | 状态 |
|---|---|
| 设计 | [GOAL.md](GOAL.md) v0.5（Disguiser 第一人称；**O1–O8 全部关闭**；已补齐 CoreLib 截断、`BigInt` 64 位截断/`nint`/`byref`/最小 RTA/CFG 兜底/重载 `DSG0008`/装箱/`null`/TDZ 七项契约） |
| 路线图 | [ROADMAP.md](ROADMAP.md)（6 阶段 M0–M5；**M0–M5 全部已完成**） |
| 编译器源码 | `src/Disguiser.Cil`（元数据层、IL reader、根扫描、可达性/RTA/绑定截断、栈槽 IR/CFG/两遍异常状态机、`async`/委托/泛型单态化、36 项 BCL 绑定活表、`JsEmitter`/`__types.js`/`runtime.mjs`/`.d.ts`、`ProjectAssetsReader`/`IncrementalCache`/`build/Disguiser.targets`、诊断 `DSG0001`–`DSG0013`）与 `src/Disguiser.Cil.Cli`（`disguiser il` / `scan` / `emit [--assets] [--incremental]`） |
| 验证代码 | `Disguiser.slnx`（14 个项目，手工维护）；`Disguiser.Cil.Tests`（52 条 xUnit v3 用例，含数值 fuzz、`fault`、`Error.cause`、`DSG0013` TLA×循环硬规则、绑定差分证据硬规则、`[JSImport]` 响亮失败与真实 `dotnet build` 增量测试）；`IlReaderConformance`（9 DLL 双 oracle，164 异常区域）；`Differential`（CoreCLR vs Node 6 语料 145 步全绿，退出码 `0`）；`tests/corpus/`（`greetings`、`two-modules`、`numerics-and-objects`、`exceptions`、`async-delegates-generics`、`bcl-bindings`） |
| 工具链 | `global.json` 钉定 .NET SDK `11.0.100`，目标 TFM `net11.0`（C# 15 / `TreatWarningsAsErrors`）；本机 Node `v26.13.1`（基线 22+） |

## 2. 最近完成项

1. **M5 高频 BCL 绑定活表、响亮失败与 MSBuild 增量任务（已完成，2026-12-21）**：扩展 `BindingTable`（36 项：`String` 16、`Math` 3、`List<T>` 5、`Dictionary<K, V>` 6、`Enumerable` 6，惰性生成器 `Where`/`Select`、checked `Sum`、M2 `byref` 槽 `TryGetValue`、泛型归一化查找与 `HelperDependencies` 展开），修复绑定分支实例 `this` 与集合 `newobj` 支持；新增 `ProjectAssetsReader`、`IncrementalCache`、`disguiser emit --assets --incremental` 与 `build/Disguiser.targets`（修复 Windows 尾斜杠转义与 `TargetDir` 评估时机）；新增 `tests/corpus/bcl-bindings/`（34 步）与 `M5BindingAndMsBuildTests`（含逐 API 差分证据硬规则、可达/不可达 `[JSImport]`、`Console.WriteLine` `DSG0009` 与真实 `dotnet build` 增量跳过/删文件重发）。复验全绿：14 项目 0 警告 0 错误、52 条 xUnit v3 测试全过、`IlReaderConformance` 9 DLL（782 方法、11565 指令、164 异常区域）0 差异、`Differential.exe run --no-build` 6 语料 145 步 0 差异（退出码 `0`，`status=PASS`）。
2. **M4 `async` 状态机、委托、泛型单态化与 TLA×循环诊断（commit `3f2f720`）**：含 `DSG0013`、原生 `Promise` builder、委托/多播/捕获 lambda 与泛型类/结构体/私有泛型方法单态化。
3. **M3–M1（commit `3f2f720`）** 与 **M0 基线（commit `f3bdf47`）**。

## 3. 后续可选方向

核心主干 M0–M5 已全部完成。后续可按真实需求推进：
1. 提交当前 M5 改动并按需推送远端。
2. 按 benchmark 或业务语料驱动扩展数组指令（`newarr`/`ldelem`/`stelem`）、`decimal`、`ValueTask`/`ConfiguredTaskAwaitable`、`Task.WhenAll` 与更多 BCL 绑定。
3. 打包为 NuGet 工具/SDK 包并配置 CI 流水线（固化 `build` / `test` / `IlReaderConformance` / `Differential`）。

## 4. 复现命令与证据边界

命令见 [ROADMAP.md](ROADMAP.md)。

- `SyntaxCases` / `GraphCases` / `LegacyInterface` 仅作 IL reader 对照与异常形状参考，不是差分语料。
- 异常堆栈保留 JS 引擎格式（不模拟 CoreCLR `StackTrace`）；`Task.Wait` / `Task<T>.Result` 阻塞调用按 GOAL §6.8 拒绝（`DSG0009`）；`Dictionary` 自定义 `IEqualityComparer`、数组指令、`decimal` 与 `ValueTask` 尚未纳入。
