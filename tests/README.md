# 验证目录

遵循 YAGNI：按里程碑需要建立子目录与测试，不提前创建空目录。最新全量验收记录见 [HANDOFF.md](../HANDOFF.md) 与 [M16 规则清单](../docs/M16-CONTRACTS.md)。

当前目录结构：

- [`SharpJs.Analyzer.Tests/`](SharpJs.Analyzer.Tests/)：`xUnit v3` Roslyn 分析器单元测试（M16 验收 14 条用例，覆盖 `ModuleContractAnalyzer` 与 `ContractAttributeAnalyzer`）；
- [`SharpJs.Compiler.Tests/`](SharpJs.Compiler.Tests/)：`xUnit v3` 编译器测试套件（M16 验收 4099 条用例，当前 4132 条，涵盖回归、源码参照 `Translation/`、逐场景差分、ILAst 节点矩阵、CI 硬规则、契约边界与 MSBuild 增量测试）；
- [`corpus/`](corpus/)：27 套完整源码差分语料（15 套主题/阶段语料 + 11 套 `scenario-*` 专项语料 + `bcl-interfaces` 接口专项语料，含 15 份 `golden/` 完整模块快照）；
- [`differential/`](differential/README.md)：二方差分运行器 `Differential`（CoreCLR vs 进程内 `LibNode 26.3.28` / Node.js `26.15.0`，在普通与 Source Map 模式下各验证 27 组语料、3190 步，同步断言模块图同构、`.d.ts` 一致性与逐字节确定性）；
- [`conformance/il-reader/`](conformance/il-reader/README.md)：`IlReaderConformance`（Microsoft `ildasm 11.0.1` + `ICSharpCode.Decompiler 11.3.0.10298` 双 oracle，CI 覆盖 36 个程序集）与 `corpus/`（三个 C# 语料项目）；
- [`conformance/language/`](conformance/language/README.md)：287 个独立 C# 语言样本清单（涵盖 M12 基线、M13 审查/组合、M15 边界与 M16 契约样本）；
- [`conformance/large-app/`](conformance/large-app/README.md)：源自 ILSpy 算法子系统的 `LargeApp` 与独立比较器 `Compare`；
- [`conformance/real-library/`](conformance/real-library/README.md)：直接编译未修改第三方 NuGet 程序集（`ICSharpCode.Decompiler` 与 `Fastenshtein`）的 `RealLibrary` 与比较器 `RealLibraryCompare`。

`bin/`、`obj/` 与差分输出 `out/` 已在 `.gitignore` 中忽略。
