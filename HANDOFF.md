# 工作交接

**2026-12-21 · `master` · [GOAL v0.3](GOAL.md) · [计划 00–13](plan/README.md)**

本仓库的目标已更换。当前目标是 Jazor 的 **CIL→JavaScript 后端**：`dotnet build` 产出实现程序集后，编译器读取 CIL 元数据与 IL 方法体，以 `[ECMAScriptModule]` 静态类为模块单元做封闭世界编译，产出 ES2022 ES Module 与伴随 `.d.ts`。设计已收敛到 GOAL v0.3，**尚无任何编译器源码或验证代码**。此前 GOAL v0.10（C# 对象图与编译期释放）的文档与实验已废弃；其中可复用的 C# 15 语法语料保留在 [`tests/conformance/il-reader/corpus/`](tests/conformance/il-reader/README.md)，其余只在提交 `e5f5845` 的历史中保留。

## 1. 当前状态

| 项 | 状态 |
|---|---|
| 设计 | GOAL v0.3 整合稿；开放项 O1–O10 见 §13，关闭后升 0.4 |
| 计划 | 14 份，按 M0–M7+ 排序，全部未开始 |
| 源码与测试 | 无编译器源码。`tests/` 下只有 IL reader 对照语料（三个 C# 项目，已构建并运行通过）；其余验证目录待[计划 00](plan/00-verification-baseline.md)建立 |
| 工具链 | 本机实测 .NET SDK `11.0.100`、Node `v26.13.1`；`lean` 不在 `PATH`。GOAL 的测试基线为 Node 22+，TFM 基线待 O8 |

## 2. 接手后的下一步

1. **关闭 O2（元数据层终选）与 O8（TFM 基线）。** 两项决定 M0 的起点与验证骨架的钉版。O1 需要从 Jazor 源码读取导入侧特性语法。
2. **搭验证骨架**：[计划 00](plan/00-verification-baseline.md)。先只有 CoreCLR 腿，再逐里程碑补腿。
3. **M0**：[计划 01](plan/01-metadata-and-il-reader.md)的 IL reader 对照 ILSpy/ildasm，输入语料已就位；[计划 02](plan/02-roots-reachability.md)的根扫描命中全部模块类。
4. **M1**：[计划 03](plan/03-ir-and-control-flow.md) → [04](plan/04-marshalling-and-dts.md) → [05](plan/05-slice-one.md)，把附录 A 的 `Greetings.Create` 从 DLL 编到 `.js` + `.d.ts`。
5. **M2**：[计划 06](plan/06-module-algebra.md)模块代数。M1+M2 构成后端最小完备核。
6. [计划 13](plan/13-lean4.md)的 L0 可与 M0 并行启动，需先安装 Lean 并钉版。

执行顺序全貌见[计划索引](plan/README.md)。

## 3. 复现与验证

目前可运行的只有 IL reader 语料的构建与自检，命令见[语料说明](tests/conformance/il-reader/README.md)，2026-12-21 实测通过。它只说明语料在 CoreCLR 上可构建、行为自洽，不是任何里程碑的验收证据。其余验证命令待各计划的原型落地时登记。GOAL 结尾要求两条硬规则进 CI 断言：TLA×循环诊断、绑定逐 API 差分。

旧目标其余部分的验证入口与基线数字已随文件一起移除，可在提交 `e5f5845` 查看。它们与 v0.3 的验收无关。

## 4. 证据边界

- 本次整理只改动文档与目录，没有产出编译器或验证代码；运行的检查只有语料的构建与自检。
- 各计划中对里程碑的描述全部转述自 GOAL §12，不含实测结果；"通过条件"一栏是拟定的断言，不是已有结论。
- GOAL v0.3 以 Jazor 仓库的口吻写成：结尾建议存放于 Jazor 仓库 `docs/cil-backend.md`，并以第三人称提及 Disguiser。它在本仓库的定位（设计稿的存放地还是实现所在地）确认后，可能需要调整本文件、README 与[计划 12](plan/12-sdk-integration.md)的表述。
