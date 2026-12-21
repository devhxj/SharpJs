# 工作交接

**2026-12-21 · `master` · [GOAL v0.5](GOAL.md) · [ROADMAP.md](ROADMAP.md)**

**Disguiser** 是一个独立的 **CIL→JavaScript 编译器**（模块契约参考 Jazor）。此前 GOAL v0.10（C# 对象图与编译期释放）与旧 `plan/00–13` 拆分计划已退役，历史保留在 Git 中。

## 1. 当前状态

| 项 | 状态 |
|---|---|
| 设计 | [GOAL.md](GOAL.md) v0.5（Disguiser 第一人称；**O1–O8 全部关闭**；已补齐 CoreLib 截断、`BigInt` 64 位截断/`nint`/`byref`/最小 RTA/CFG 兜底/重载 `DSG0008`/装箱/`null`/TDZ 七项契约） |
| 路线图 | [ROADMAP.md](ROADMAP.md)（6 阶段 M0–M5；**M0–M5 全部已完成**） |
| 编译器源码 | `src/Disguiser.Cil`（元数据层、IL reader、根扫描、可达性/RTA/绑定截断、栈槽 IR/CFG/两遍异常状态机、`async`/委托/泛型单态化、36 项 BCL 绑定活表、`JsEmitter`/`__types.js`/`runtime.mjs`/`.d.ts`、`ProjectAssetsReader`/`IncrementalCache`/`build/Disguiser.targets`、诊断 `DSG0001`–`DSG0013`）与 `src/Disguiser.Cil.Cli`（`disguiser il` / `scan` / `emit [--assets] [--incremental]`） |
| 验证代码 | `Disguiser.slnx`（14 个项目，手工维护）；`Disguiser.Cil.Tests`（52 条 xUnit v3 用例，含数值 fuzz、`fault`、`Error.cause`、`DSG0013` TLA×循环硬规则、绑定差分证据硬规则、`[JSImport]` 响亮失败与真实 `dotnet build` 增量测试）；`IlReaderConformance`（9 DLL 双 oracle，164 异常区域）；`Differential`（CoreCLR vs Node 6 语料 156 步全绿，退出码 `0`）；`.github/workflows/ci.yml`；`tests/corpus/`（`greetings`、`two-modules`、`numerics-and-objects`、`exceptions`、`async-delegates-generics`、`bcl-bindings`） |
| 工具链 | `global.json` 钉定 .NET SDK `11.0.100`，目标 TFM `net11.0`（C# 15 / `TreatWarningsAsErrors`）；本机 Node `v26.13.1`（基线 22+） |

## 2. 最近完成项

1. **数组指令与 CI 工作流（已完成，2026-12-21）**：落地 `newarr` / `ldlen` / `ldelem*` / `stelem*` / `ldelema`（基元 `TypedArray`、引用 `Array`、边界检查 `IndexOutOfRangeException`、负长度 `OverflowException`、协变检查 `ArrayTypeMismatchException`、`struct[]` 按元素 `byref` 修改），扩展 `TypePlan.IsPrimitiveValueType`（识别 CoreLib `System.*` 基元 `TypeRef`）与 `__dsg_isInst`（识别 JS `string` 原语），新增 `.github/workflows/ci.yml`，并在 `bcl-bindings` 增补 11 步 `Arrays` 差分用例。复验全绿：14 项目 0 警告 0 错误、52/52 单测全过、`IlReaderConformance` 9 DLL（799 方法、11820 指令、164 异常区域）0 差异、`Differential` 6 语料 156 步 0 差异（退出码 `0`，`status=PASS`）。
2. **M5 高频 BCL 绑定活表、响亮失败与 MSBuild 增量任务（commit `11184cb`）**：含 36 项绑定与逐 API 差分证据硬规则、`ProjectAssetsReader`/`IncrementalCache`/`build/Disguiser.targets`、可达/不可达 `[JSImport]` 与真实 `dotnet build` 增量测试。
3. **M4–M1（commit `3f2f720`）** 与 **M0 基线（commit `f3bdf47`）**。

## 3. 后续可选方向

核心主干 M0–M5、数组指令与 CI 工作流已全部完成。后续可按真实需求推进：
1. 提交当前数组指令与 CI 工作流改动并按需推送远端。
2. 按 benchmark 或业务语料驱动扩展 `decimal`、`ValueTask`/`ConfiguredTaskAwaitable`、`Task.WhenAll`、`params ReadOnlySpan<string>` 绑定与更多 BCL API。
3. 打包为 NuGet 工具/SDK 包。

## 4. 复现命令与证据边界

命令见 [ROADMAP.md](ROADMAP.md)。

- `SyntaxCases` / `GraphCases` / `LegacyInterface` 仅作 IL reader 对照与异常形状参考，不是差分语料。
- 异常堆栈保留 JS 引擎格式（不模拟 CoreCLR `StackTrace`）；`Task.Wait` / `Task<T>.Result` 阻塞调用按 GOAL §6.8 拒绝（`DSG0009`）；`Dictionary` 自定义 `IEqualityComparer`、`decimal` 与 `ValueTask` 尚未纳入。
