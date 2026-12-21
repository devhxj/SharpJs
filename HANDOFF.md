# 工作交接

**2026-12-21 · `master` · [GOAL v0.5](GOAL.md) · [ROADMAP.md](ROADMAP.md)**

**Disguiser** 是一个独立的 **CIL→JavaScript 编译器**（模块契约参考 Jazor）。此前 GOAL v0.10（C# 对象图与编译期释放）与旧 `plan/00–13` 拆分计划已退役，历史保留在 Git 中。

## 1. 当前状态

| 项 | 状态 |
|---|---|
| 设计 | [GOAL.md](GOAL.md) v0.5（Disguiser 第一人称；**O1–O8 全部关闭**；已补齐 CoreLib 截断、`BigInt` 64 位截断/`nint`/`byref`/最小 RTA/CFG 兜底/重载 `DSG0008`/装箱/`null`/TDZ 七项契约） |
| 路线图 | [ROADMAP.md](ROADMAP.md)（6 阶段 M0–M5；**M0–M5 全部已完成**） |
| 编译器源码 | `src/Disguiser.Cil`（元数据层、IL reader、根扫描、可达性/RTA/绑定截断、栈槽 IR/CFG/两遍异常状态机、`async`/委托/泛型单态化、41 项 BCL 绑定活表、`Span`/`ReadOnlySpan`/`InlineArray`/`Index`/`Range`/`decimal` 运行时、`JsEmitter`/`__types.js`/`runtime.mjs`/`.d.ts`、`ProjectAssetsReader`/`IncrementalCache`/`build/Disguiser.targets`、诊断 `DSG0001`–`DSG0013`）与 `src/Disguiser.Cil.Cli`（`disguiser il` / `scan` / `emit [--assets] [--incremental]`） |
| 验证代码 | `Disguiser.slnx`（15 个项目，手工维护）；`Disguiser.Cil.Tests`（52 条 xUnit v3 用例，含数值 fuzz、`fault`、`Error.cause`、`DSG0013` TLA×循环硬规则、绑定差分证据硬规则、`[JSImport]` 响亮失败与真实 `dotnet build` 增量测试）；`IlReaderConformance`（10 DLL 双 oracle，868 方法，13442 指令，173 异常区域）；`Differential`（CoreCLR vs Node 7 语料 213 步全绿，退出码 `0`）；`.github/workflows/ci.yml`；`tests/corpus/`（`greetings`、`two-modules`、`numerics-and-objects`、`exceptions`、`async-delegates-generics`、`bcl-bindings`、`extensions`） |
| 工具链 | `global.json` 钉定 .NET SDK `11.0.100`，目标 TFM `net11.0`（C# 15 / `TreatWarningsAsErrors`）；本机 Node `v26.13.1`（基线 22+） |

## 2. 最近完成项

1. **`ReadOnlySpan<char>`、`System.Index`、`System.Range` 与 `GetSubArray<T>`（已完成，2026-12-21）**：落地 `string.AsSpan(0/1/2)`（`$str` 只读切片、`Slice` 保真、`ToArray` 返回 `Uint16Array`）、`new string(ReadOnlySpan<char>)`、`constrained. ReadOnlySpan<char>` `ToString()`、`String.get_Chars(int32)` 绑定（活表 40 → 41 项），以及 `System.Index`/`System.Range`/`RuntimeHelpers.GetSubArray<T>`（含 `byref` 构造、`Start`/`End`/`All`/`Value`/`IsFromEnd`/`GetOffset`、协变元数据透传与 `struct[]` 隔离克隆）；同时将 `Span.ToArray` 升级为 `struct[]` 元素隔离克隆。`extensions` 增至 43 步（新增 `Ranges` 16 步）。复验全绿：15 项目 0 警告 0 错误、52/52 单测全过（含 41 项绑定差分硬规则）、`IlReaderConformance` 10 DLL（868 方法、13442 指令、173 异常区域）0 差异、`Differential` 7 语料 213 步 0 差异（退出码 `0`，`status=PASS`）。
2. **`Span<T>` / `ReadOnlySpan<T>`、`InlineArray` 与 `StringComparer`（已完成，2026-12-21）**：零拷贝切片运行时、.NET 11 `params ReadOnlySpan<string>` 降级与 `StringComparer.Ordinal`/`OrdinalIgnoreCase`（`bcl-bindings` 59 步）。
3. **`decimal` 与异步扩展（commit `368d84f`）**：基于 `BigInt` 的精确 96 位尾数/scale(0..28) `System.Decimal` 运行时与 `ValueTask`/`ConfigureAwait`/`Task.WhenAll` 扩展。
4. **数组指令与 CI 工作流（commit `b7433c2`）**、**M5（commit `11184cb`）**、**M4–M1（commit `3f2f720`）** 与 **M0 基线（commit `f3bdf47`）**。

## 3. 后续可选方向

核心主干 M0–M5、数组指令、CI 工作流、`decimal`、异步扩展、`Span`/`ReadOnlySpan`/`InlineArray`/`StringComparer` 以及 `ReadOnlySpan<char>`/`Index`/`Range` 均已完成。后续可按真实需求推进：
1. 提交当前改动（含上一批 `Span`/`StringComparer` 与本批 `ReadOnlySpan<char>`/`Index`/`Range`），并按需 `git push` 触发 GitHub Actions 实跑。
2. 按需扩展 `StringBuilder`、`HashSet<T>`、其他自定义 `IEqualityComparer`、更多 BCL API 或打包为 NuGet 工具/SDK 包。

## 4. 复现命令与证据边界

命令见 [ROADMAP.md](ROADMAP.md)。

- `SyntaxCases` / `GraphCases` / `LegacyInterface` 仅作 IL reader 对照与异常形状参考，不是差分语料。
- 异常堆栈保留 JS 引擎格式（不模拟 CoreCLR `StackTrace`）；`Task.Wait` / `Task<T>.Result` 阻塞调用按 GOAL §6.8 拒绝（`DSG0009`）；`Dictionary` 除 `StringComparer.Ordinal`/`OrdinalIgnoreCase` 外的自定义 `IEqualityComparer` 尚未纳入；`.github/workflows/ci.yml` 尚未在远端 GitHub Actions 实跑。
