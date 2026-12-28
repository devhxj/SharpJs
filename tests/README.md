# 验证目录

遵循 YAGNI：按里程碑需要建立子目录与测试，不提前创建空目录。最新全量验收记录见 [HANDOFF.md](../HANDOFF.md) 与 [M16 规则清单](../docs/M16-CONTRACTS.md)。

[ProducerFixture](SharpJs.Compiler.Tests/Infrastructure/ProducerFixture.cs) 以测试友元身份单独编译内部自举模块，引用 Runtime 的真实契约并使用生成器的声明读取器。业务项目的 SharpJs 引用只有 `SharpJs.Web`。编译器与分析器的 Roslyn 测试、语言样本和源码预览共用[业务引用集合](Infrastructure/ApplicationReferences.cs)。[隔离反例](Infrastructure/LookalikeMetadata.cs)自行定义同名特性，验证这些声明对映射和诊断无效。差分运行器可以调用编译器，语料项目只调用正常的业务 API。

当前目录结构：

- [`SharpJs.Analyzer.Tests/`](SharpJs.Analyzer.Tests/)：Roslyn 测试，含[框架白名单与业务隔离](SharpJs.Analyzer.Tests/AnalyzerTests.WhiteList.cs)，覆盖开放泛型、相邻重载、第三方程序集身份与内联表达式；
- [`SharpJs.Compiler.Tests/`](SharpJs.Compiler.Tests/)：编译器测试，涵盖回归、源码参照 `Translation/`、逐场景差分、ILAst 节点矩阵、CI 硬规则、[绑定骨架生成与回编译](SharpJs.Compiler.Tests/BindingManifestTests.cs)、[CLI、MSBuild 增量及分析器加载](SharpJs.Compiler.Tests/M5BindingAndMsBuildTests.cs)；
- [`corpus/`](corpus/)：27 套完整源码差分语料（15 套主题/阶段语料 + 11 套 `scenario-*` 专项语料 + `bcl-interfaces` 接口专项语料，含 8 份 `golden/` 完整模块快照）；
- [`differential/`](differential/README.md)：二方差分运行器 `Differential`（CoreCLR vs 进程内 `LibNode 26.3.28` / Node.js `26.15.0`，对优化与 Source Map 开关的四种组合各验证 27 组语料、3219 步，同步断言模块图同构、`.d.ts` 一致性与逐字节确定性）；
- [`conformance/il-reader/`](conformance/il-reader/README.md)：`IlReaderConformance`（Microsoft `ildasm 11.0.1` + `ICSharpCode.Decompiler 11.3.0.10298` 双 oracle，CI 覆盖 36 个程序集）与 `corpus/`（三个 C# 语料项目）；
- [`conformance/language/`](conformance/language/README.md)：287 个独立 C# 语言样本清单（涵盖 M12 基线、M13 审查/组合、M15 边界与 M16 契约样本）；
- [`conformance/large-app/`](conformance/large-app/README.md)：源自 ILSpy 算法子系统的 `LargeApp` 与独立比较器 `Compare`；
- [`conformance/real-library/`](conformance/real-library/README.md)：直接编译未修改第三方 NuGet 程序集（`ICSharpCode.Decompiler` 与 `Fastenshtein`）的 `RealLibrary` 与比较器 `RealLibraryCompare`。

`bin/`、`obj/` 与差分输出 `out/` 已在 `.gitignore` 中忽略。
