# 工作交接

**2026-12-21 · `master` · [GOAL v0.5](GOAL.md) · [ROADMAP.md](ROADMAP.md)**

**Disguiser** 是一个独立的 **CIL→JavaScript 编译器**（模块契约参考 Jazor）。此前 GOAL v0.10（C# 对象图与编译期释放）与旧 `plan/00–13` 拆分计划已退役，历史保留在 Git 中。

## 1. 当前状态

| 项 | 状态 |
|---|---|
| 设计 | [GOAL.md](GOAL.md) v0.5（Disguiser 第一人称；**O1–O8 全部关闭**；已补齐 CoreLib 截断、`BigInt` 64 位截断/`nint`/`byref`/最小 RTA/CFG 兜底/重载 `DSG0008`/装箱/`null`/TDZ 七项契约） |
| 路线图 | [ROADMAP.md](ROADMAP.md)（6 阶段 M0–M5；**M0–M4 已完成**，下一步进入 **M5**） |
| 编译器源码 | `src/Disguiser.Cil`（元数据层、IL reader、根扫描、可达性/RTA/绑定截断、栈槽 IR/CFG/两遍异常状态机、`async`/委托/泛型单态化、`JsEmitter`/`__types.js`/`runtime.mjs`/`.d.ts`、`DisguiserCompiler`、诊断 `DSG0001`–`DSG0013`）与 `src/Disguiser.Cil.Cli`（`disguiser il` / `scan` / `emit`） |
| 验证代码 | `Disguiser.slnx`（13 个项目，手工维护）；`Disguiser.Cil.Tests`（46 条 xUnit v3 用例，含数值 fuzz、`fault`、`Error.cause`、`GraphCases` 异常降级、`DSG0013` TLA×循环硬规则、单态化与 `DSG0009` 阻塞调用）；`IlReaderConformance`（8 DLL 双 oracle，164 异常区域）；`Differential`（CoreCLR vs Node 5 语料 111 步全绿，退出码 `0`）；`tests/corpus/`（`greetings`、`two-modules`、`numerics-and-objects`、`exceptions`、`async-delegates-generics`） |
| 工具链 | `global.json` 钉定 .NET SDK `11.0.100`，目标 TFM `net11.0`（C# 15 / `TreatWarningsAsErrors`）；本机 Node `v26.13.1`（基线 22+） |

## 2. 最近完成项

1. **M4 `async` 状态机、委托、泛型单态化与 TLA×循环诊断（已完成，2026-12-21）**：落地 `DSG0013`（TLA×循环硬规则，拒绝发射死锁产物）、原生 `Promise` 驱动的 `AsyncTaskMethodBuilder`/`TaskAwaiter`/`YieldAwaitable`/`Task.Delay`/`FromResult`/`CompletedTask`/`Yield`、`ldftn`/`ldvirtftn`/委托构造/捕获 lambda/多播合并移除/`Invoke` null 检查、泛型类/结构体/私有泛型方法单态化（`MethodSpecification` + `TypeSpecification` + `__types.js` 内部导出通道 `export { ... }`），以及 `Differential` 异步 `await` 腿支持。修复了单态化方法误触 `DSG0011`、`__types.js` 访问模块私有成员缺导出、`LowerInitObj` 槽位覆盖与委托对象缺 `$type`/`$types` 四个真实 bug。复验全绿：13 项目 0 警告 0 错误、46 条 xUnit v3 测试全过、`IlReaderConformance` 8 DLL（754 方法、11261 指令、164 异常区域）0 差异、`Differential.exe run --no-build` 5 语料 111 步 0 差异（退出码 `0`，`status=PASS`）。
2. **M3 异常区域结构化、`filter` 与 `Error.cause`（已完成，2026-12-21）**：落地标准异常截断（`BindingTable.IsStandardExceptionType`）、`__dsg_newEx`/`__dsg_exMessage`/`__dsg_exInner`、`IrExceptionRegion`（含 `FilterOffset`）与两遍 ECMA-335 异常状态机。
3. **M2 数值全量、`struct`/RTA 与 ES2022 内部类（已完成，2026-12-21）**：落地 `RuntimeHelpers`、`TypePlan`（`__types.js`）、最小 RTA/`constrained.`/非模块 `.cctor`、全量数值/溢出/无符号/转换/`switch`/分支/`throw`、`struct` clone + `byref` 两级降级、`box`/`unbox.any`/`isinst`/`castclass`、模块 `.cctor`、属性 `get_Prop`/`set_Prop` 与同步循环 TDZ 警告 `DSG0012`。
4. **M1 端到端闭环（已完成，2026-12-21）**：`BindingTable`、`JsNaming`、`MarshallingTable`、`StackIr`/`IrBuilder`、`JsEmitter`/`DisguiserCompiler`（`DSG0008`–`DSG0011`）、`disguiser emit` CLI 与 `Differential` Node 腿。
5. **M0 基线（commit `f3bdf47`）**：O1–O8 关闭、GOAL v0.5 七项契约定稿、`Disguiser.Cil`/`disguiser`/`DSG*` 重命名与 M0 回归测试。

## 3. 下一步（进入 M5）

1. **高频 BCL 绑定活表**：补齐 `String` / 常用集合 / LINQ 子集绑定条目，并落实**CI 硬规则**（每行放宽挂逐 API 差分证据）。
2. **响亮失败审计**：验证未映射 API 与外来 `[JSImport]` 可达路径统一报 `DSG0009`。
3. **MSBuild 增量任务**：`AfterTargets="Build"`、依赖闭包读取（`project.assets.json`）与输入哈希增量跳过。

## 4. 复现命令与证据边界

命令见 [ROADMAP.md](ROADMAP.md)。

- `SyntaxCases` / `GraphCases` / `LegacyInterface` 仅作 IL reader 对照与异常形状参考，不是差分语料。
- 高频 BCL 绑定活表、`[JSImport]` 可达测试与 MSBuild 增量任务待 M5 实现；异常堆栈保留 JS 引擎格式（不模拟 CoreCLR `StackTrace`）；`Task.Wait` / `Task<T>.Result` 阻塞调用按 GOAL §6.8 拒绝（`DSG0009`）。
