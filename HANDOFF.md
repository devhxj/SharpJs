# 工作交接

**2026-12-21 · `master` · [GOAL v0.5](GOAL.md) · [ROADMAP.md](ROADMAP.md)**

**Disguiser** 是一个独立的 **CIL→JavaScript 编译器**（模块契约参考 Jazor）。此前 GOAL v0.10（C# 对象图与编译期释放）与旧 `plan/00–13` 拆分计划已退役，历史保留在 Git 中。

## 1. 当前状态

| 项 | 状态 |
|---|---|
| 设计 | [GOAL.md](GOAL.md) v0.5（Disguiser 第一人称；**O1–O8 全部关闭**；已补齐 CoreLib 截断、`BigInt` 64 位截断/`nint`/`byref`/最小 RTA/CFG 兜底/重载 `DSG0008`/装箱/`null`/TDZ 七项契约） |
| 路线图 | [ROADMAP.md](ROADMAP.md)（6 阶段 M0–M5；**M0 已完成**，下一步进入 **M1**） |
| 编译器源码 | `src/Disguiser.Cil`（S.R.M 元数据层、自写 IL reader、`ModuleScanner`、`ReachabilityAnalyzer`、诊断 `DSG0001`–`DSG0007`、占位 `ECMAScriptModuleAttribute`）与 `src/Disguiser.Cil.Cli`（`disguiser il` / `scan`，流式输出） |
| 验证代码 | `Disguiser.slnx`（10 个项目，手工维护）；`Disguiser.Cil.Tests`（16 条 xUnit v3 回归用例）；`IlReaderConformance`（`ildasm` + `ICSharpCode.Decompiler` 11.2.0.10050 双 oracle）；`Differential`（CoreCLR vs Disguiser 二方差分运行器，已实现 CoreCLR 腿）；`tests/corpus/`（`greetings`、`two-modules`） |
| 工具链 | `global.json` 钉定 .NET SDK `11.0.100`，目标 TFM `net11.0`（C# 15 / `TreatWarningsAsErrors`）；本机 Node `v26.13.1`（基线 22+） |

## 2. 最近完成项

1. **命名统一（O4 关闭）**：`src/Jazor.Cil` → `src/Disguiser.Cil`、`src/Jazor.Cil.Cli` → `src/Disguiser.Cil.Cli`、CLI `jazor-cil` → `disguiser`、诊断码 `JZC0001`–`JZC0007` → `DSG0001`–`DSG0007`。
2. **方案与文档精简（GOAL v0.4）**：关闭 O1–O8（O1 `[ECMAScriptImport("module", "name")]`、O2 S.R.M、O3 边界默认值、O4 命名、O5 不做 lazy guard、O6 `get_<Prop>`/`set_<Prop>`、O7 无 `default export`、O8 `net11.0`）；改为 CoreCLR vs Disguiser 二方差分与类型化栈槽 IR；删除 15 份 `plan/` 文件并合并为 [ROADMAP.md](ROADMAP.md)。
3. **M0 主体、P0/P1 修复与回归测试**：修复非泛型被调用者类型实参误传、`MethodSpec` 双上下文混用、`EnclosingTypeArgs` 嵌套泛型重复累加、`DSG0005` 文档级别对齐（`Error`）、`DSG0006` 接线与 `AttributeDecoder` 惰性过滤、CLI 布尔开关前置解析、签名解码 `DSG0004`、`AssemblySet` 嵌套失败清空 `out`、`LoadedAssembly` 改用 `File.OpenRead`、数组 `TypeSpec` 归属 `System.Runtime`、`CoreClrLeg` 卸载 `AssemblyLoadContext` 与 `net11.0` 优先定位。已于 2026-12-21 全量复验通过（10 项目 0 警告 0 错误、16 条 xUnit v3 回归测试全绿、`SyntaxCases` 自检通过、`IlReaderConformance` 双 oracle 0 差异、CLI flag 前置与双跑 SHA256 一致，详见 [ROADMAP.md](ROADMAP.md)）。

## 3. 下一步（进入 M1）

1. 在 `src/Disguiser.Cil` 新增类型化栈槽 IR 与最小 CFG（`let s0, s1` + 预留合并点栈深度与类型校验接口，不做完整 SSA/phi）。
2. 按 GOAL §4.3 编写单一数据源编组表，驱动边界 wrapper 与 `.d.ts` 渲染（含 `Greetings.Create`、`B.Big` 的 `BigInt` 透传、`B.Echo<T>` 的擦除泛型函数 + 泛型 `.d.ts`）。
3. 实现模块发射、相对路径 `import`、`export let`、跨模块写 `__set_<Field>`（不进 `.d.ts`）与最小 `runtime.mjs`。
4. 接入 `Differential` 的 Disguiser Node 腿，使 `greetings` 与 `two-modules` 二方差分返回退出码 `0`，同步断言模块图同构、`.d.ts` 一致性与重跑逐字节一致。

## 4. 复现命令与证据边界

命令见 [ROADMAP.md](ROADMAP.md)。

- `Differential run` 当前仅实现 CoreCLR 参考腿，显式报告 `disguiser=MISSING status=INCOMPLETE`（退出码 `2`），不得计为二方差分通过。
- `tests/corpus/greetings/case.txt` 中的字符串 `"Jazor"` 仅为普通测试输入值，保留未改。
- `SyntaxCases` / `GraphCases` / `LegacyInterface` 仅作 IL reader 对照与异常形状参考，不是差分语料。
