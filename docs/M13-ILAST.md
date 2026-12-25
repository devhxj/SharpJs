# M13 组合语义与编译覆盖验收

2026-12-25 在 Linux x64 完成 [GOAL §10.13](../GOAL.md#1013-m13-组合语义与编译覆盖) 本地验收。输入为基于 `b2c9105` 的工作区 Release 产物，含未提交的实现和用例。使用 .NET SDK 11.0.100、CoreCLR 11.0.0、C# 15、ICSharpCode.Decompiler 11.3.0.10298、Acornima 1.9.5 和 LibNode 26.3.28。

**本轮复查的 96 个输入全部通过。** 其中 21 个原先生成了错误结果，28 个因编译诊断中止，1 个在模块导入时提前触发静态构造异常，另外 46 个维持通过。[逐项结果](M13-AUDIT.tsv) 对照原始 `out/compile-audit-96/verification/results.json` 与本轮语言矩阵结果。[逐节点见证](M13-NODE-WITNESSES.tsv) 列出实际生成方法。

## 输入与判定

- [清单](../tests/conformance/language/cases.txt) 保留 [M12](M12-ILAST.md) 的 111 个输入，增加 [11 组审查样本](../tests/conformance/language/audit/) 和 56 个组合样本。每个源码文件单独编译，清单遗漏、重名或多余文件都会使检查失败。
- [独立驱动](../scripts/csharp/check-language.cs) 在 CoreCLR 与 LibNode 依次传入 `-1, 0, 3`，展开枚举并等待任务完成，共 789 次输入。每个程序集编译两次，比较文件集合和内容，检查 ES2022 结构。结果按输入保存在 `language/results.json`。
- [M13LanguageTests.MappedEntryMatchesCoreClr](../tests/SharpJs.Compiler.Tests/M13LanguageTests.cs) 用便携 PDB 和 Source Map 重新编译清单并运行，96 个审查输入追加 `1, 2, 255, 256`，合计 1173 次输入。每个方法都要求结构化、使用 `ilspy-estree-v3` 且访问过 `ILFunction`。
- [组合场景](../tests/corpus/m13-composition/case.txt) 在一个模块内连续调用 23 步，涵盖首次访问、失败缓存、别名、委托、泛型溢出、排序和异步异常。[完整源码](../tests/corpus/m13-composition/Composition.cs) 对应 [composition.js](../tests/corpus/m13-composition/golden/composition.js) 与 [types.mjs](../tests/corpus/m13-composition/golden/types.mjs)，由 `M13LanguageTests.CompleteCompositionMatchesGolden` 核对。

## 生产路径与八项实现

[编译器](../src/SharpJs.Compiler/SharpJs.Compiler.csproj) 直接引用 ILSpy，CLI 经编译器使用。[ILAstPipeline](../src/SharpJs.Compiler/Ir/Decompiler/ILAstPipeline.cs) 使用 ILSpy 的 ILReader、ILFunction 和分阶段变换。类型化栈槽和 CFG 用于验证 CIL、确定绑定、地址与值复制语义。[结构化方法管线](../src/SharpJs.Compiler/Ir/StructuredMethodPipeline.cs) 消费恢复后的 ILAst，SharpJs 通过 Acornima ESTree 生成 ES2022。运行生成模块无需 ILSpy。

| 领域 | 关键行为与实现入口 | 可复查输入 |
|---|---|---|
| 地址与复制 | [地址处理](../src/SharpJs.Compiler/Ir/Verification/IrBuilder.Fields.cs) 保留父位置。替换外层结构体后，通过已有字段引用写入新值。区分只读与可写协变数组地址，按值存入字典时隔离副本 | `M13ByrefFieldReplacement`、`M13CovariantArrayAddress`、`M13DictionaryStructStorage` |
| 类型与调用 | [虚槽解析](../src/SharpJs.Compiler/Dispatching/MethodDispatch.cs) 识别协变返回的 MethodImpl。[变体分析](../src/SharpJs.Compiler/Reachability/ReachabilityAnalyzer.Variance.cs) 按闭合泛型与委托声明处理类型测试及强制转换。保留多播顺序和闭合类型名 | `CovariantReturn`、`M13NestedVariance`、`M13DelegateOrder`、`M13ClosedTypeName` |
| 相等性 | [隐式可达性](../src/SharpJs.Compiler/Reachability/ReachabilityAnalyzer.Implicit.cs) 保留 IEquatable、重写的 Equals 与默认字段比较。[语言值](../src/SharpJs.Runtime/RuntimeModule.Language.cs) 处理元组、枚举与嵌套记录的比较和文本 | `Equatable`、`RecordLookup`、`TupleDecimal`、`M13DefaultEquality` |
| 集合与数组 | [集合](../src/SharpJs.Runtime/RuntimeModule.Collections.cs) 检查 List 遍历版本、默认值与重复键。[数组复制](../src/SharpJs.Runtime/RuntimeModule.ArrayCopy.cs) 处理重叠区间。补齐 RVA 初始化与元组数组默认值 | `M13ListReplacement`、`M13DuplicateKey`、`M13ArrayOverlap`、`M13RvaArrays` |
| 数值与格式 | [泛型数学](../src/SharpJs.Compiler/Ir/Verification/IrBuilder.GenericMath.cs) 处理窄整数截断、符号、宽整数位运算和 checked 溢出。固定小数格式覆盖中点舍入、负零与对齐 | [17 个数值组合](../tests/conformance/language/m13-numeric/)、`M13Midpoint`、`FormatAlignment` |
| LINQ 与基础库 | [查询](../src/SharpJs.Runtime/RuntimeModule.QueryOperators.cs) 处理 Aggregate、SelectMany、FirstOrDefault、Last、ToDictionary 与稳定的 ThenBy，每层键每项计算一次。[日期与文本](../src/SharpJs.Runtime/RuntimeModule.DateAndString.cs) 覆盖日期运算和序号比较，JSON 序列化保留公开 getter | `M13OrderedKeys`、`M13JsonGetter`、`M13DateFraction`、`M13OrdinalComparison` |
| 异步与迭代器 | [异步协议](../src/SharpJs.Runtime/RuntimeModule.AsyncIteration.cs) 保留 WhenAny 获胜任务的身份与故障时机，避免 JS Promise 提前展开。支持已恢复生成器的托管枚举、重复遍历、取消令牌传递和提前退出清理 | `M13WinnerIdentity`、`M13WinnerPending`、`M13ConfiguredToken`、`AsyncIterBreak`、`M13AsyncIterationTwice` |
| 泛型与高级绑定 | [表达式树](../src/SharpJs.Compiler/Ir/Decompiler/ILAstExpressionTrees.cs) 复用 ILSpy 的 TransformExpressionTrees。捕获变量在调用时读取，数字转换与二元运算共用 BoundConv、BoundBinary 的运行时依赖选择，保留装拆箱、溢出和嵌套无符号运算 | `M13TreeClosure`、`M13TreeChecked`、`M13TreeUnsigned`、`M13TreeOperators` |

### 初始化与控制流

[内部类型初始化](../src/SharpJs.Compiler/Emit/Types/JsEmitter.TypeInitialization.cs) 将显式静态构造器推迟到需要该类型的访问点。静态字段读写与取址、构造器、静态方法及值类型实例入口执行检查。每个闭合类型独立记录状态，重入能看到已完成的赋值，失败后缓存带原始异常的 TypeInitializationException。ES 模块和 BeforeFieldInit 类型沿用原有初始化策略。`StaticCtorThrow` 现在能完成模块导入并在调用方捕获异常。`M13LanguageTests.DeferredStaticReadDoesNotReportAnEagerModuleCycle` 检查延迟访问形成的环。

[区域恢复](../src/SharpJs.Compiler/Ir/Decompiler/ILAstRegions.cs) 和 [语句恢复](../src/SharpJs.Compiler/Ir/Decompiler/ILAstStatements.cs) 处理短路分支恢复点与共享异常后续块。`M13LoopSwitch`、`M13FilterRethrow` 和 `M13InitializerRecursion` 分别核对循环与 switch 组合、过滤器与重抛、递归初始化。

## 本地实测

| 检查 | 结果 |
|---|---|
| Release 与测试 | 零警告、零错误。M13 专项 265 项通过。全量 4055 项通过，含 Compiler 4041 项和 Analyzer 14 项，零失败、零跳过 |
| Compiler 覆盖率 | 行 17631/17982（98.05%），分支 18051/18852（95.75%），均超过 95% 门槛 |
| 独立程序集 | 263/263 通过，包含全部 96 个审查输入。两次编译产物一致 |
| 全语料 | 普通与 Source Map 各 26 组、3152 步通过。CoreCLR 与 LibNode 一致，模块图同构、声明及重复编译的逐字节确定性通过 |
| 可读输出 | 94 个 JS 模块，92 份地图，零栈槽声明、零分派循环。8 个完整源码预览与 15 份 golden 一致 |
| 结构 | 2550 个方法体均为 ILSpy 的 ilspy-estree-v3，零保守重读、零结构回退。两轮 JSONL 字节相同，SHA-256 为 `3a6f898b6ebf5d7f3486426646207c5b88124991876b9125ea9737279518db2d` |
| IL 读入 | C# 15 自检通过。35 个程序集、26242 个方法、314409 条指令及 378 个异常区域完成 ildasm 11.0.1 和 ILSpy 对照，零问题、零未核对 |
| 额外负载 | [大应用](../tests/conformance/large-app/README.md) 翻译 96 个方法。[真实库](../tests/conformance/real-library/README.md) 翻译 83 个方法，含来自 ICSharpCode.Decompiler 和 Fastenshtein 1.1.1 的 7 个类型、46 个方法，结果为 `-5584335993553533312`。两项在 LibNode、外部 Node 26.13.1、JavaScriptCore、SpiderMonkey 140 均与 CoreCLR 一致 |

[结构采集](../scripts/csharp/measure-estree.cs) 在全语料中记录到 90 种有效节点，包含 `Composition.OrderedFold` 的 `LdMemberToken`。[专项记录](../tests/SharpJs.Compiler.Tests/Infrastructure/TranslationEvidence.cs) 另补 Arglist、Ckfinite、Cpblk、DebugBreak、Initblk、LdVirtFtn、SizeOf、TryFault。[检查程序](../scripts/csharp/check-ilast.cs) 以本版 ILSpy 的具体指令类型为分母，合并后覆盖 98/98。InvalidBranch、InvalidExpression 由 `ILAstPipelineTests.InvalidCilDoesNotReturnATreeOrPoisonTheFollowingMethod` 验证诊断。节点种类覆盖无法穷举每种操作数、绑定与控制流组合。

## 复现

在仓库根目录使用 Bash，输出目录可替换。本轮本地构建和文件脚本使用 `-p:NuGetAudit=false`，未做 NuGet 漏洞审计。[CI 工作流](../.github/workflows/ci.yml) 提供 IL 自检与 35 个输入的双对照命令。本地 ildasm 来自 `runtime.linux-x64.Microsoft.NETCore.ILDAsm` 11.0.1。

```sh
set -euo pipefail
W="$PWD/artifacts/m13"
mkdir -p "$W"
dotnet build SharpJs.slnx -c Release --no-incremental -p:NuGetAudit=false
dotnet test --project tests/SharpJs.Compiler.Tests/SharpJs.Compiler.Tests.csproj -c Release --no-build --filter-class SharpJs.Compiler.Tests.M13LanguageTests
SHARPJS_VISITS="$W"/test-visits.json dotnet test --solution SharpJs.slnx -c Release --no-build
DOTNET_TieredCompilation=0 dotnet test --project tests/SharpJs.Compiler.Tests/SharpJs.Compiler.Tests.csproj -c Release --no-build --parallel none --coverage --coverage-settings tests/SharpJs.Compiler.Tests/coverage.settings.xml --coverage-output-format cobertura --coverage-output "$W"/coverage.cobertura.xml
dotnet run --file scripts/csharp/check-coverage.cs -p:NuGetAudit=false -- "$W"/coverage.cobertura.xml
dotnet run --file scripts/csharp/check-language.cs -c Release -p:NuGetAudit=false -- --out "$W"/language
dotnet run --project tests/differential/Differential -c Release --no-build -- run --no-build --out "$W"/plain/coreclr
dotnet run --project tests/differential/Differential -c Release --no-build -- run --no-build --source-map --out "$W"/maps/coreclr
dotnet run --file scripts/csharp/inspect-emission.cs -c Release -p:NuGetAudit=false -- "$W"/plain/sharpjs "$W"/maps/sharpjs
dotnet run --file scripts/csharp/measure-estree.cs -c Release -p:NuGetAudit=false > "$W"/first.jsonl
dotnet run --file scripts/csharp/measure-estree.cs -c Release -p:NuGetAudit=false > "$W"/second.jsonl
cmp "$W"/first.jsonl "$W"/second.jsonl
dotnet run --file scripts/csharp/check-ilast.cs -c Release -p:NuGetAudit=false -- "$W"/first.jsonl --tests "$W"/test-visits.json
dotnet run --file scripts/csharp/preview-readable.cs -c Release -p:NuGetAudit=false -- "$W"/golden
dotnet run --project tests/conformance/large-app/Compare -c Release --no-build -- run --no-build --rounds 3 --out "$W"/app
dotnet run --project tests/conformance/real-library/RealLibraryCompare -c Release --no-build -- run --no-build --rounds 3 --out "$W"/library
```

外部引擎验证使用同一份输出。将 `E` 指向本地安装的引擎目录，Node 从 PATH 获取。

```sh
LD_LIBRARY_PATH=$E/lib/x86_64-linux-gnu dotnet run --file scripts/csharp/check-engines.cs -c Release -p:NuGetAudit=false -- "$W"/app "$W"/library node=node jsc=$E/bin/jsc js=$E/lib/x86_64-linux-gnu/mozjs-140/js140
```

## 适用边界

- 动态绑定限闭合世界内可解析的成员。表达式树限能够恢复并由 Compile 消费的形状。完整 DLR、任意反射和任意表达式树执行仍在范围外。
- JSON 样本覆盖默认选项下的公开 getter。字符串比较覆盖 Ordinal 和 OrdinalIgnoreCase，文化相关比较仍受限。真实库只核对上述入口可达的方法。
- 异步迭代器以 ILSpy 能恢复的形状为准，已验证手写枚举器接收 WithCancellation 令牌，未穷举组合令牌与取消竞态。Unix CoreCLR 无法执行托管变参调用，Arglist 检查签名与 JS 结果。DebugBreak 仅核对生成语句。
- 外部引擎仅运行两项额外负载。Windows、macOS、ARM、musl 和远端 CI 本轮未运行。性能优化不在本轮验收范围。
