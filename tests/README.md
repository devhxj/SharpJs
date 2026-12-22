# 验证目录

遵循 YAGNI：按里程碑需要建立子目录与测试，不提前创建空目录。

当前已有内容：
- [`SharpJs.Cil.Tests/`](SharpJs.Cil.Tests/)：`xUnit v3` 回归测试（覆盖 `ModuleScanner`、`AttributeDecoder`、`ReachabilityAnalyzer` 与 `AssemblySet`）；
- [`corpus/`](corpus/)：`greetings` 与 `two-modules` 两条最小差分语料（M1 验收对象）；
- [`differential/`](differential/README.md)：二方差分运行器 `Differential`（CoreCLR vs SharpJs/Node；当前已实现 CoreCLR 参考腿与逐行比对，SharpJs 腿待 M1 接入）；
- [`conformance/il-reader/`](conformance/il-reader/README.md)：`IlReaderConformance`（`ildasm` + `ICSharpCode.Decompiler` 11.3.0.10298 双 oracle）与 `corpus/`（三个 C# 项目）。

`bin/`、`obj/` 与差分输出 `out/` 已在 `.gitignore` 中忽略。
