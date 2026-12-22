# 验证目录

遵循 YAGNI：按里程碑需要建立子目录与测试，不提前创建空目录。

当前已有内容：
- [`SharpJs.Analyzer.Tests/`](SharpJs.Analyzer.Tests/)：`xUnit v3` 单元测试（8 条用例，覆盖 `ModuleContractAnalyzer` 与 `ContractAttributeAnalyzer`）；
- [`SharpJs.Compiler.Tests/`](SharpJs.Compiler.Tests/)：`xUnit v3` 回归、单元、数值 fuzz、CI 硬规则与 MSBuild 增量测试（62 条用例）；
- [`corpus/`](corpus/)：7 套差分语料（`greetings`、`two-modules`、`numerics-and-objects`、`exceptions`、`async-delegates-generics`、`bcl-bindings`、`extensions`）；
- [`differential/`](differential/README.md)：二方差分运行器 `Differential`（CoreCLR vs 进程内 `LibNode 26.3.28` / Node.js `26.15.0`，7 语料 246 步全绿）；
- [`conformance/il-reader/`](conformance/il-reader/README.md)：`IlReaderConformance`（`ildasm` + `ICSharpCode.Decompiler` 11.3.0.10298 双 oracle）与 `corpus/`（三个 C# 项目）。

`bin/`、`obj/` 与差分输出 `out/` 已在 `.gitignore` 中忽略。
