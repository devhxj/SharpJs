# 计划 00 · 验证基线与三方差分骨架

**状态**　未开始 · 贯穿全部里程碑 · 无前置计划

**关键问题**　编译器每个阶段的输出都要有一个可比对的 oracle。差分管线、确定性检查与一致性断言必须在第一行编译器代码之前就位，否则后续每个里程碑的"验收绿"都无法复核。

## 1. 依据与范围

GOAL [§10 验证体系](../GOAL.md)列出九项。本计划负责骨架：三方管线（§10.1）、可复现与确定性重跑（§10.9），以及承载其余检查的目录结构。各项检查本身由对应计划登记：IL reader 对照在[计划 01](01-metadata-and-il-reader.md)，`.d.ts` 一致性在[计划 04](04-marshalling-and-dts.md)，模块图同构在[计划 06](06-module-algebra.md)，TLA×循环在[计划 10](10-async-delegates-generics.md)，响亮失败与绑定差分在[计划 11](11-bindings.md)。

## 2. 要做的事

1. **钉住工具链。** 记录 .NET SDK 版本、目标框架基线（O8，GOAL 暂记 `net10.0`）、Node 版本（测试基线取 LTS Node 22+，§5.5）与 Lean 版本。CI 使用同一组版本。
2. **建立 `tests/` 目录**，按 §10 的布局：`corpus/`（Jazor 现有测试集为起点语料）、`differential/`、`fuzz/`、`conformance/{il-reader, module-graph, loud-failure, dts-consistency, tla-cycle}`、`bindings/`。`conformance/il-reader/corpus/` 已有[语料](../tests/conformance/il-reader/README.md)；其余子目录先各放一份说明，写明它断言什么、由哪个计划填充。
3. **三方差分运行器。** 同一 C# 语料分别经 CoreCLR、Jazor-Roslyn、Jazor-CIL（Node 执行 ESM）得到返回值与 stdout，逐条比对。两个后端互为 oracle。CIL 后端尚不存在的用例，运行器须显式报告"缺腿"，不得计为通过。
4. **用例清单格式。** 每条用例记录编号、C# 源、入口、期望输出来源（CoreCLR 实测或固定值）。清单是三方共同的输入，避免各腿各选样例。
5. **确定性检查。** 同一输入编译两次，逐字节比对全部产物，接入 CI。
6. **语料准入。** 新用例先在 CoreCLR 上跑出参考输出，再进入语料。语料中的每个模块类都须带 `[ECMAScriptModule]`，否则 CIL 后端无根可扫。

## 3. 验收

| 检查 | 通过条件 |
|---|---|
| 三方运行器 | 一条最小用例在 CoreCLR 腿上跑通并记录参考输出；其余腿按"缺腿"报告 |
| 确定性 | 同一输入两次编译的全部产物逐字节相同（CIL 后端产生产物后生效） |
| 目录 | `tests/` 下每个子目录有说明与归属计划 |
| 钉版 | 工具链版本写在清单里，CI 与本机一致 |

## 4. 第一步

先只搭 CoreCLR 腿：一个 `[ECMAScriptModule("features/greetings.js")]` 的 `Greetings.Create`（GOAL 附录 A），用 `dotnet` 运行并记录输出，再定义用例清单格式。

## 5. 风险与开放项

- **O8** 目标 TFM 基线未定前，语料项目的目标框架只能暂按本机 SDK（实测 `11.0.100`）建立，待 O8 关闭后统一。
- 风险表"CoreLib 版本漂移"：钉住 TFM 基线，漂移进入差分。
- Jazor 现有测试集需要从 Jazor 仓库取得，本仓库尚未包含。

## 6. 复现命令

待建立。骨架落地后在此登记前置条件与确切命令。
