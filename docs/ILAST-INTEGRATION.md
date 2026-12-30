# SharpJs · ILSpy 生产接入与实测

本文记录 2026-12-24 前后的接入实验。§1–4 的输入来自自行恢复方法树的迁移前版本，§5 记录改编来源，§6–7 对照 M8 的生产迁移，[§8](#8-m9-集中验证) 保存 M9 验收。后续变换见 [M10](M10-ILAST.md)，当前管线和复验分别见[核心指导](CIL-FIRST.md)与[路线图](../ROADMAP.md#复现与验证命令)。

## 现行管线中的类型模式

ILSpy 恢复 `MatchInstruction` 后，原 `isinst` 和 `unbox.any` 可能已从表达式移除。用 ILSpy 的类型身份找回原始操作，再按原始 IL 位置取当前实例化的绑定。多个位置的同类型操作必须等价。泛型参数的值类型判定来自闭合绑定，引用类型保持原身份，值类型按原拆箱语义取副本。反射显示名称不能代替已验证的类型标记。

## 现行管线中的状态机

同步迭代器在执行计划的原位置启用 ILSpy 的 `YieldReturnDecompiler`，保留属性读写各自的调用站点。入口构造器已解析的声明类型提供闭合实参。导入、翻译和阶段记录只消费恢复后的正文，入口构造状态机的块数不能用于简化恢复后的控制流。即使没有 `yield return`，第一次推进也可能有副作用。被提升的局部按 ILSpy 的 `StateMachineField` 回到字段签名，普通局部使用所属方法的槽。结构体在挂起点保存副本，恢复后对原位置的写入不能改变已经返回的元素。

迭代器和候选原生异步方法先核对 ILSpy 返回的 `MoveNextMethod` 所属映像、状态机定义和协议。[RecoveredStateMachine](../src/SharpJs.Compiler/Ir/Decompiler/RecoveredStateMachine.cs) 将恢复树中的操作关联到各原方法已验证的站点。ILSpy 会把清理方法的块移入 `finally`，每个原方法有自己的偏移空间。从已解析的成员边取得候选，用完整块范围、指令位置和成员身份核对。指令范围可能从 `constrained.` 前缀开始，站点仍落在实际调用上。遇到多个相同位置的调用时，再用 ILSpy 比较参数表达式。即使调用只经释放路径到达，也须保留其依赖和显式禁项。

可达性、绑定和翻译复用上述投影。清理方法内的赋值按该方法的 PDB 定位。未跨越挂起点的 `finally` 可以直接位于 `MoveNext` 或外层清理方法中，继承所在方法的偏移空间。无法确定来源的符号不借用同偏移的 `MoveNext` 序列点。最终模块按实际引用和声明求值副作用保留内部类，恢复成功的状态机和动态缓存适用相同规则。见[同步迭代器样本](../tests/conformance/language/async-iterators/IteratorCleanup.cs)、[生成结构和源码位置](../tests/SharpJs.Compiler.Tests/Translation/SuspensionTests.cs)与[模块图回归](../tests/SharpJs.Compiler.Tests/ModuleGraphTests.cs)。

同一迭代器可以有多个内容完全相同的清理块。用挂起点之间实际存在的调用区分相邻分支，再用 ILSpy 恢复出的释放路径嵌套关系区分共享同一出口的多层清理。清理函数的生成名称和元数据排列顺序不提供归属证据。

## 1. 实测范围

Linux x64，.NET SDK 11.0.100，运行时 11.0.0，Release，net11.0。SharpJs.NodeHost 使用 Microsoft.JavaScript.LibNode.linux-x64 26.3.28。输入和编译器均来自 `b2c91057e1bf46cbfaa6343c30a5eb097248c465` 加当时未提交的 M8 工作区改动。单独签出该提交无法重现这批结果。两种模式使用同一批输入。

| 项目 | 实际结果 |
|---|---|
| Release 重建 | 0 警告，0 错误 |
| 原生 MTP 定向 | 通过 149，失败 0，跳过 0 |
| 原生 MTP 全解 | 通过 3115，失败 0，跳过 0。编译器 3101，分析器 14，含上述定向项 |
| 普通模式、source map 模式 | 各 19 组 2646 场景。CoreCLR 与 JS 零差异，模块图、声明、逐文件确定性均通过 |
| [Acornima 检查](../scripts/csharp/inspect-emission.cs) | 排除 19 个运行器入口后 69 个模块，657208 字节。零栈槽声明、零普通及异常分派。67 份地图均配对，除 sourceMappingURL 尾注外两种 JS 逐字节相同 |
| 调用点 | 145 处直接 Clone、108 处直接 EnsureNotNull。只统计同名字面标识符的调用，不能推断动态次数或冗余数量 |
| IL 语料自检 | SyntaxCases 的 C# 15 自检通过 |

### IL 读取双对照

| 输入程序集 | 方法 | 指令 | 异常范围 | ildasm 差异 / 未核对 / ILSpy 差异 |
|---|---:|---:|---:|---|
| ReadableStructures | 116 | 1859 | 6 | 0 / 0 / 0 |
| Exceptions | 72 | 1564 | 76 | 0 / 0 / 0 |
| AsyncDelegatesGenerics | 90 | 1842 | 19 | 0 / 0 / 0 |
| TwoModules | 32 | 198 | 3 | 0 / 0 / 0 |
| 合计 | 310 | 5463 | 104 | 0 / 0 / 0 |

双对照限于这四个程序集。该批 ReadableStructures.dll 的 SHA-256 为 `b98cb99e6d493d4221ad076a9c7dc813595abc2ee801ce81c9e0eaaacf3ae994`。

## 2. 性能与输出大小

对照的三个版本均早于直接复用 ILSpy 的生产迁移。旧 DLL 与中间版本源码只存于当时的临时目录，未随仓库发布。不能用当前构建替代这些输入。

[度量脚本](../scripts/csharp/measure-compiler.cs) 固定读取扩充前的 ReadableStructures.dll，SHA-256 为 `a8cfad25346db5f8c6543fa0ac96f68494eb7f11e9fcc1b765acf3a8c57a5668`。同机顺序执行，关闭分层编译，各预热 2 次、测 31 次。计时包括打开及释放程序集和生成内存文件集。摘要校验在计时之外。JS 按 UTF-8 计算，包括类型和运行时文件。表中时间及线程分配取中位数。

| 编译器 | JS 字节 | 耗时 | 线程分配字节 |
|---|---:|---:|---:|
| Git 基线 b2c9105 | 48868 | 5.735 ms | 6042304 |
| M8 中间快照 | 23526 | 7.132 ms | 7165664 |
| M8 迁移前最终快照 | 23378 | 7.791 ms | 7669736 |

相对中间快照，JS 缩小 0.63%，耗时增加 0.659 ms，线程分配增加 504072 字节。相对 Git 基线，JS 缩小 52.2%，耗时增加 2.056 ms。基线包含其他绑定及运行时差异。单机结果不构成跨平台性能预算。该批完整 19 组另测 11 轮，合计 657208 字节 JS，编译中位数 202.368 ms，线程分配中位数 205500160 字节。各组重复测量的文件摘要稳定，全语料摘要为 `3359264E920A881A69F70F0D9BE87F6E8D1ADA4EC3F868A49B18C73D754492F4`。

[结构度量](../scripts/csharp/measure-structure.cs) 另从已验证的同形图开始，计入结构描述生成。下表各测 31 轮，均恢复为 Sequence，零汇合变量、零快照。

| 块数 | 中位耗时 | 线程分配字节 |
|---:|---:|---:|
| 127 | 0.113 ms | 158000 |
| 128 | 0.113 ms | 160696 |
| 129 | 0.075 ms | 162424 |
| 512 | 0.256 ms | 632608 |

在扩充后的 ReadableStructures 上，116 个输入方法中私有转发 Relay 已消去，记录 115 个方法，零分派。单方法最大重访计数 1。5 个迭代绑定独立于 31 个快照，其中多次读取 9 个、操作数顺序 2 个、接收者或重复求值 13 个、语句边界 7 个。启用 Meter 单独测量时，按每轮累加各阶段时长后取中位数，最耗时的三项为 ReadBlocks 0.617 ms、ILInlining 0.317 ms、RecoverFlow 0.198 ms。阶段包含相邻的分析工作，不能据此计算单条规则命中次数。

## 3. 验证入口与局限

下表用于追溯当时的检查，按源码和具体行为定位。旧管线的形状断言在迁移时须重新核对适用性。

| 检查项 | 证据 |
|---|---|
| 全模块及引用边界 | [StructuredMethodTests.EmitsReadableStructuresAsACompleteModuleGolden](../tests/SharpJs.Compiler.Tests/Translation/StructuredMethodTests.cs) 比较用户模块、类型模块、所有目标方法选路。测试程序集名为 Example |
| 重访、读写及回滚 | [StructuredFlowTests](../tests/SharpJs.Compiler.Tests/StructuredFlowTests.cs) 的 `NormalizationConvergesAndRejectedRegionsKeepTheirOriginalOperands` 独立数读写与取址，比较预算、二次规范化、失败后的节点和原 IR。`EmittedControlFlowPreservesBothPaths` 同时跑 LibNode |
| 控制流规模 | `StructuredFlowTests.LargeGraphsPreserveLocalDefinitionsAndTheLoopHeader` 使用真实 CIL 生成 127、128、129、512 块。检查输入块数、同一循环、零快照、AST 深度 3–16、重编译相同及四个输入结果 |
| 布尔及数值 | [StructuredExpressionTests.ComparisonsAndShortCircuitResultsRespectTheConsumingType](../tests/SharpJs.Compiler.Tests/StructuredExpressionTests.cs) 检查非规范值 2。语料另含 NaN、负零、i4 极值、受检溢出、窄掩码和移位 31、32、63、64 |
| 同一程序集的参考结构 | [ILAstPipelineTests](../tests/SharpJs.Compiler.Tests/ILAstPipelineTests.cs) 的 `ReferenceAndSharpJsRecoverIntegerSwitchLabels`、`ReferenceAndSharpJsRecoverTheSameUtf16KeysAndLocalCalls`、`ArrayLoopPreservesTheReferenceIterationAndKeepsObservableIndexes`、`MethodGroupKeepsOneLazyCacheAndItsDelegateIdentity`、`ReferenceAndSharpJsGuardTheDelegateAndItsArgumentTogether`、`ReferenceAndSharpJsRecoverTheSameNullCoalescingOperands` |
| 绑定、选择器与拒绝路径 | [AdoptionTests](../tests/SharpJs.Compiler.Tests/Translation/AdoptionTests.cs) 的 `UsesTheActualBindingBodyForStringKeysAndConstantConcatenation`、`CustomEqualityIsNeverReplacedByOrdinalSwitch`、`HashPrefilterCannotReplaceAnExactKeyOrLoseItsEffect` 和 `UnboundNullableOperationsFailBeforeEmittingTruthiness`。未绑定可空操作只计诊断测试 |
| 身份、按址、数组和复制 | AdoptionTests 的 `FieldReadsAvoidCopiesWhileValueArgumentsRemainIsolated`、`MethodIdentitiesAndCaptureStorageRespectEscapes`、`SingleOwnerFunctionsNestAndChainedStoresEvaluateOnce`、`OnlyClosedReferenceBoxesAreIdentityOperations`、`FreshBuffersHaveOneIterationBindingAndNoIndexRead`。空字符串与装箱整数零均非 null |
| 空值及求值顺序 | AdoptionTests 的 `OnlyGuardedReadsAndTheCachedSnapshotLoseTheirNullChecks`、`TypeProofsApplyOnlyToTheTestedObjectAndTag`、`TemplatesSnapshotDroppedThrowingAndReversedOperands`，另有 `InlineTests.RepeatedOperandEvaluatesTheCallOnlyOnce`。CompetingFailure(false, 0) 先抛除零，(false, 1) 抛空引用 |
| 异常及资源 | `AdoptionTests.ProtectedLoopsDeclareCountersInTheirOwnTry`、[NativeExceptionTests](../tests/SharpJs.Compiler.Tests/NativeExceptionTests.cs) 的 `UsesNativeScopesOnlyWhenSearchAndUnwindOrderCanBePreserved`、`HandlerStackIsRestoredAfterNestedSearchAndUncaughtExceptions`、`LinqDisposesEachIteratorExactlyOnceAndPreservesThrownObjects`。[CursorLifetime](../tests/corpus/exceptions/case.txt) 的五条轨迹为 AO12DO12D、AO1DO1D、AODR、AO12DC、AODC |
| 恢复与清理 | `NativeExceptionTests.ProtocolSitesKeepSearchCleanupAndResumptionDistinct`、`AsyncLoopResumesWithoutDispatcherOrFilterRuntime` 核对搜索、清理、恢复目标及状态机。[异步场景](../tests/corpus/async-delegates-generics/case.txt) 覆盖同步完成、挂起、泛型、ValueTask、跨恢复清理和失败 |
| 模块和绑定覆盖 | `ModuleTests.AliasedFieldWriteCallsItsOwnersSetter`、`ModuleTests.OnlyAConflictingAliasGetsASuffix`、`ModuleGraphTests.TlaCycleThroughInternalTypeRejectsAllArtifacts`、`ModuleGraphTests.CctorFieldReadWithReturnPathThroughInternalTypesWarns`、`M5BindingAndMsBuildTests.BindingTable_EveryBoundEntry_HasDifferentialEvidence`。[跨模块场景](../tests/corpus/two-modules/case.txt) 检查缓存的首次写入和后续复用 |
| 来源 | [SourceMapTests](../tests/SharpJs.Compiler.Tests/SourceMapTests.cs) 的 `InlinedCallMapsToTheThrowingExpression`、`NodeReadsOriginalStatementPosition`、`UnusableSymbolsNeverIntroduceInventedLocations`。内联异常映射至第 660 行，异步恢复后的 Mark 调用映射至第 304 行第 13 列 |

- 不可归约 IL 的分派反例继续由手写测试独立验证。普通语料零分派不能外推到任意 IL。异常复杂跳转、fault 和含嵌套保护区的 filter 仍可使用两遍分派。跨回退方法、宿主 JS 或不同运行时实例的外层搜索次序限制见 GOAL §6.5。
- 迁移前这组 Nullable 输入只验证诊断。后续可空值语义见 [M10](M10-ILAST.md)。未知散列、可替换绑定、跨层可选链、复杂闭包和非标量副本保留原控制流、调用或存储。插值处理器和格式化没有通用模板字符串替换。
- 资源和游标调用名提供观察线索，不能单独授权消去调用。没有将任意 yield 状态机改成 JS generator，也没有执行原生 async 替换、多线程互斥或 runtime-async IL 实验。未独立运行跨平台性能、内存峰值或逐条规则变异测试。
- 每个映射点保留一个可见起点。缺失或损坏的符号不推测源码名或位置。未使用 C# 打印结果做 JS 黄金文件，也没有将全量 ILAst 对照误作任意目标语义的证明。

## 4. 当时执行的命令

在仓库根目录执行，使用已有还原结果及本机已配置的 ildasm。下方的 `runtime` 变量指向本次 CoreCLR 对照使用的实现目录。前九条为构建、测试、差分、对照、产物检查和测试工具输出，最后两条度量全语料和结构恢复。固定旧 DLL 的三版本对照需要另行保存的输入，参数见 §2。

```sh
dotnet build SharpJs.slnx -c Release --no-restore --no-incremental
dotnet test --project tests/SharpJs.Compiler.Tests/SharpJs.Compiler.Tests.csproj -c Release --no-build --filter-class '*Structured*' --filter-class '*AdoptionTests' --filter-class '*NativeExceptionTests' --filter-class '*SourceMapTests' --filter-class '*ILAstPipelineTests'
dotnet test --solution SharpJs.slnx -c Release --no-build
dotnet run --project tests/differential/Differential -c Release --no-build -- run --no-build --out /tmp/sharpjs-adoption/diff/coreclr
dotnet run --project tests/differential/Differential -c Release --no-build -- run --no-build --source-map --out /tmp/sharpjs-adoption/maps/coreclr
dotnet run --project tests/conformance/il-reader/corpus/SyntaxCases -c Release --no-build
dotnet run --project tests/conformance/il-reader/IlReaderConformance -c Release --no-build -- tests/corpus/readable-structures/bin/Release/net11.0/ReadableStructures.dll tests/corpus/exceptions/bin/Release/net11.0/Exceptions.dll tests/corpus/async-delegates-generics/bin/Release/net11.0/AsyncDelegatesGenerics.dll tests/corpus/two-modules/bin/Release/net11.0/TwoModules.dll
dotnet run --file scripts/csharp/inspect-emission.cs -c Release -- /tmp/sharpjs-adoption/diff/sharpjs /tmp/sharpjs-adoption/maps/sharpjs
dotnet run --project tests/SharpJs.Cli -c Release --no-build -- emit tests/corpus/readable-structures/bin/Release/net11.0/ReadableStructures.dll --out /tmp/sharpjs-adoption/js --ref "$runtime" --verbose
DOTNET_TieredCompilation=0 dotnet run --file scripts/csharp/measure-compiler.cs -c Release -- 11
DOTNET_TieredCompilation=0 dotnet run --file scripts/csharp/measure-structure.cs -c Release -- 31
```

## 5. 改编来源与许可

[MIT 许可](../src/SharpJs.Compiler/Ir/ILAst/LICENSE) 和改编文件的版权头保留。下表记录当时从上游借鉴的实现位置，便于维护尚在使用的代码。生产迁移的分工以 [GOAL §5.3](../GOAL.md#53-反编译质量目标m8) 为准。

### 表达式、语句和调用

早期改编记录注明 ILSpy 提交 `822183c2b55bc54a191725de212b3435653175ca`，涉及 `ExpressionBuilder`、`TranslatedExpression`、`StatementBuilder` 与 `CallBuilder`。本地浅克隆未包含该提交，此处按原记录保留出处。对应 [StructuredExpressionLowerer](../src/SharpJs.Compiler/Emit/Expressions/StructuredExpressionLowerer.cs) 和 [MethodWriter](../src/SharpJs.Compiler/Emit/Methods/JsEmitter.Method.cs)。

| ILSpy 参考入口 | SharpJs 实现 | 语义约束 |
|---|---|---|
| `ExpressionBuilder.Translate` 的后置条件与 `TranslatedExpression` | `StructuredExpressionLowerer.TranslatedExpression` | 转换结果携带自研树的指令及结果栈类型，区分普通值、条件使用与 JS boolean 表示，继承源位置 |
| `TranslateCondition`、`ConvertToBoolean` | `LowerCondition(Transfer, bool)`、`LowerBoolean`、`Statements.Return` | 条件直接使用逻辑表达式，boolean 导出转换为 JS boolean。ILSpy 简化分支后留在整数返回位置的布尔值按 i4 消费，比较结果用于 CIL 值时恢复整数 0/1 |
| 引用条件 | `NullishTest`、`JsRuntime.IsNullish` | 用 `(value ?? null) === null` 一次读取宿主值，恰好排除 null 和 undefined。保留 false、0、空串和浏览器的 document.all。宿主可选键也按此规则省略。外部内联模板中显式的宽松相等保留原义 |
| `VisitIfInstruction` | `TranslateConditional`、`TranslateShortCircuit` | 仅在对应上下文允许时使用短路运算，未执行的分支保持惰性，右臂可能包含非规范 i4 时保留原值 |
| `ConvertVariable`、`VisitLdLoc`、`VisitLdLoca` | `Variable`、`ResolveReference` 与显式 `IrMakeRef` | 实例接收者构造 `ThisExpression`，普通读取不增加复制，引用目标按局部身份解析 |
| `VisitComp`、`LogicNot` | `TryBooleanComparison`、`Negate` | 规范 0/1 生产者与 0/1 比较可简化，普通布尔签名变量不视作已规范化，浮点关系取反保留 NaN 无序行为 |
| `StatementBuilder` 调用表达式构建器 | `MethodWriter` 调用 `StructuredExpressionLowerer` | 方法语句、异常范围和变量声明与表达式转换分离，模块绑定和调用语义仍由 SharpJs 的运行时约定决定 |
| `CallBuilder.BuildArgumentList`、`ExpressionBuilder.TranslateTarget` | `TranslateCall`、`TranslateTarget` | 先区分接收者与形参。构造器、委托和实例调用各自处理目标，保留 byref 解引用、约束装箱、空值检查与非虚派发 |
| `VisitStLoc`、`VisitLdLoca` | `PlaceDeclarations`、`CopyValue`、`DirectStorage` | 同块内未逃逸的局部地址可以访问原存储。引用已共享或后续实参可能改写它时，保留引用单元或在原求值位置快照 |

### 结构变换和 JS 后处理

对照 [ILSpy `fd0a28d0fd441f7b0cf4e586c81ec9579238ca4f`](https://github.com/icsharpcode/ILSpy/tree/fd0a28d0fd441f7b0cf4e586c81ec9579238ca4f/ICSharpCode.Decompiler)。对应 [结构恢复目录](../src/SharpJs.Compiler/Ir/ILAst/) 和 [目标语句处理](../src/SharpJs.Compiler/Emit/Methods/JsEmitter.StatementTransforms.cs)。

| ILSpy 参考入口 | SharpJs 实现 | ES2022 约束 |
|---|---|---|
| `IL/Transforms/InlineReturnTransform.CanModifyInstructions` | `Ir/ILAst/Transforms/InlineReturnTransform.cs` | 先核对所有跳往返回块的写入，再整体变换，避免提前求值 |
| `CSharp/Transforms/DeclareVariables.FindInsertionPoints` 和 `FindCommonParent` | `Ir/ILAst/Analysis/DeclareVariables.cs` | 按变量身份和词法作用域选择声明位置。单定义且不取址时允许 const |
| `CSharp/Transforms/FlattenSwitchBlocks` | `MethodWriter.SwitchStatements` | case 共享作用域，仅在分支顶层含声明时保留块 |
| `CSharp/Transforms/PrettifyAssignments` | `MethodWriter.CounterStep` | 初值及写入均可证明为有符号 i4、计数器无别名和其他写入、严格有符号比较保证单步不溢出时可使用自增或自减 |
| `IL/Transforms/SplitVariables.GroupStores` | `SplitVariables.Run` | 通过并查集合并可到达同一读取的各次写入，包括入口默认值和循环回边。遇到异常范围、取址、byref、结构体和 decimal 时保留原存储 |
| `IL/Transforms/CopyPropagation.CanPerformCopyPropagation` 与 `DoPropagate` | `CopyPropagation.Run` | 仅传播未改写、未取址的普通参数。真实局部要求类型一致且全部读取均在同块后方。显式复制、引用创建和调用保持单次求值 |
| 结构体地址与别名 | `CopyPropagation.StoredAddress`、`CopyFacts` | 逐个检查同块内地址的全部使用点。在原取址点保留判空、下标检查和有副作用的接收者。存储位置稳定且地址不逃逸时可直接操作该位置。整体赋值仍须让已有别名可见 |
| 自举模块的按址实参 | `RuntimeReferenceReads`、`ILAstCalls` | 用会话中的原始 ILSpy 树确认被调方在入口只解引用一次。转发链必须有已验证的目标。若后续实参可能替换要读取的值，保留延迟读取与写回能力 |
| `IL/Transforms/TransformArrayInitializers.HandleSimpleArrayInitializer` | `CopyPropagation.CoalesceInitializers` | 仅复用单定义、未取址的目标。保留每次带检查的元素写入，排除异常处理和初始化期间读取目标的情况 |
| `DelegateConstruction` 和 `CachedDelegateInitialization` | `DelegateValue`、`TryCoalescingAssignment` | 虚方法接收者必须与函数指针的接收者相同。保留创建时的空值检查、方法键及缓存字段。只有当前模块内同一引用字段的读写可合并为 `??=` |
| `DetectExitPoints` 和 `PatternStatementTransform` | `ReduceLoopExits`、`MatchArrayIteration` | 先验证单入口链上每条回边与出口。跳过步进的 continue 阻止提取 for 步进 |
| `StatementTransform.RequestRerun` 和 `ExpandNestedConditionals` | `SimplifyStatements` | 不向已被结构化节点消费的旧分支内联。条件返回中的每个测试只执行一次 |
| `MatchExpectedShiftSize` 与 `PrettifyAssignments` | `TranslateInstruction`、`MethodWriter.Update` | JS Number 移位自带五位掩码。BigInt 保留六位掩码。无取址的 i4 局部和参数仅在结果直接符合 i4 时使用复合赋值 |
| `StatementBuilder.MakeTryCatch` | `RenderTry` | 只有外层 try 中唯一的语句是无 finally 的 try/catch 且不涉及两阶段搜索时，才合并 finally |
| `IL/Transforms/NullCoalescingTransform.TransformRefTypes` 与 `CSharp/ExpressionBuilder.VisitNullCoalescingInstruction` | `TryCoalesce`、`NullCoalescingValue` 和 ESTree 逻辑表达式 | 仅匹配对象空值分支。左侧只执行一次，右侧按需执行。空字符串保留原值。可空值类型和 throw 分支不套用此规则 |
| `IL/Transforms/NullPropagationTransform.TryNullPropagation`、`IsValidAccessChain`、`TryNullPropForVoidCall` | `TryNullPropagation`、`OptionalAccess` | 核对被检查的变量与实际接收者的身份。跨边的 dup 要求汇合变量只有一个定义和一个读取。保留丢弃调用结果时的副作用和提前返回 |
| `CSharp/ExpressionBuilder.VisitNullableUnwrap`、`VisitNullableRewrap` 和 `CallBuilder.Build` | `TranslateOptionalAccess`、`ChainExpression` | 实例调用的可选标记位于成员访问上，委托的可选标记位于调用上。委托字段先解除 JS 的隐式 this 绑定 |
| `IL/Transforms/AssignVariableNames.GenerateNameForVariable`、`GetNameFromInstruction` 和 `GetNameByType` | `AssignVariableNames.Run` | 优先识别循环计数器、取值方法、字段、数组和结构体，按确定顺序分配冲突后缀 |
| `IL/ControlFlow/SwitchAnalysis.AnalyzeBlock` 和 `SwitchDetection.UseCSharpSwitch` | 现行 [SwitchGuard](../src/SharpJs.Compiler/Ir/ILAst/Transforms/SwitchGuard.cs) 的 `MergeGuard` | ILSpy 负责 switch 识别。目标层使用 ILSpy 的 `LongSet` 和 `LongInterval`，只合入同一个未取址 i4 变量的少量互斥标签，按 i4 回绕还原键值 |
| `SwitchDetection.AdjustLabels` 和 `CSharp/StatementBuilder.TranslateSwitch` | `Unshift`、`ReduceSwitch`、`Selection` | 未检查溢出的常量加减可移到标签，按 i4 回绕。default 使用独立标记，允许负数和极值作为标签。受检运算留在原求值点 |
| `IL/Transforms/HighLevelLoopTransform.MatchWhileLoop` | `ExtractExit` | 将无限循环首部的退出检查恢复为前测条件，要求检查前没有其他语句。循环体内提前返回仍然退出方法 |
| `IL/Transforms/ReduceNestingTransform.ReduceNesting` 和 `IL/ControlFlow/RemoveRedundantReturn.ConvertReturnToFallthrough` | `ReduceNesting`、`RemoveRedundantReturn` | 提取守卫时要求短分支已返回。删除冗余返回时保留条件求值和提前退出 |
| `FlowAnalysis/Dominance.ComputeDominance` | M8 早期的 `Dominance.cs` 已移除 | M9 用 [ILSpy 容器图](../src/SharpJs.Compiler/Ir/Decompiler/ILAstRegions.cs) 解析出口 |

## 6. 生产接入与验证

2026-12-24，Linux x64，.NET SDK 11.0.100、运行时 11.0.0、LibNode 26.3.28、Acornima 1.9.5、ICSharpCode.Decompiler 11.3.0.10298。基于 `b2c91057e1bf46cbfaa6343c30a5eb097248c465` 及工作区 M8 改动。上游包对应 `fd0a28d0fd441f7b0cf4e586c81ec9579238ca4f`。执行配置为 `ilspy-estree-v1`。

[编译器](../src/SharpJs.Compiler/SharpJs.Compiler.csproj) 直接引用引擎。[生产会话](../src/SharpJs.Compiler/Ir/Decompiler/ILAstSession.cs) 对已经验证的实现映像调用 ILReader 并运行 [上游变换](../src/SharpJs.Compiler/Ir/Decompiler/ILAstPipeline.cs)。普通方法使用库的控制结构与表达式，原始节点区间、成员和逐指令验证结果提供调用目标、泛型、地址和复制语义。语句和表达式访问器先生成目标词法计划，完成 JS 专属的声明、顺序和作用域处理，再由 MethodWriter 和 StructuredExpressionLowerer 构造 Acornima ESTree。整个过程不打印或重解析 C#。

### 验证结果

| 检查 | 结果 |
|---|---|
| Release 全解重建 | 0 警告，0 错误 |
| 定向 MTP | Passed: 151, Failed: 0, Skipped: 0 |
| 全量 MTP | Passed: 3140, Failed: 0, Skipped: 0。编译器 3126，分析器 14。定向项已包含在内 |
| CoreCLR / JS 普通模式与 source map 模式 | 每种 19 组 2669 场景通过。返回、异常、输出、模块图同构、声明及独立重编译逐文件字节一致性均通过 |
| [产物检查](../scripts/csharp/inspect-emission.cs) | 70 个 ES2022 模块共 646544 字节，68 份地图配对。剔除映射尾注后与普通模式完全相同。0 栈槽声明，0 普通或异常分派。直接 Clone 调用 149 处，EnsureNotNull 114 处 |
| CIL 自检与双对照 | SyntaxCases 通过。ReadableStructures、Exceptions、AsyncDelegatesGenerics、TwoModules 四个 DLL 共 320 个方法、5756 条指令、106 个异常区域，ildasm 与 ILSpy 均 0 差异，0 未核对。ILSpy 与生产共享上游实现，独立输入证据来自 ildasm |
| CLI、包及 MSBuild | 从发布目录运行 CLI。临时本地包在独立 NuGet 缓存还原后只直接引用 SharpJs.Compiler，145 个方法体都由 ILSpy 处理，5 份文件与发布目录 CLI 逐字节一致。仓库默认禁止打包，本次仅对本地验证命令设 IsPackable=true。未发布包。全量测试含 MSBuild 生成与增量跳过 |

本批 ReadableStructures.dll 与 AsyncDelegatesGenerics.dll 的 SHA-256 分别为 `4551fef9fba23d598f9e30047078ad1c6b7ef1edbfae923aa15194fc7c7517d9` 和 `43159376853312f9f51884b64df7513e12cde133910f85cbdccc6b39f7a15def`。

### 逐方法与行为证据

[measure-estree.cs](../scripts/csharp/measure-estree.cs) 订阅编译器 `SharpJs.Compiler.ESTree` 的 `MethodBody` 事件，按方法元数据身份关联生成的 FunctionBody。每个局部函数独立计数。对每次编译验证事件顺序与 MethodTranslations 一一对应。1411 个方法体全部匹配，未出现引擎警告、保守重读或通用自研回退。跨语料重复编译的支持方法分别计数。元数据归属完整不等同于每个合成节点都有 PDB 位置。

| 路径 | 方法体 | 栈槽声明 | 分派 | 合成标签 | 最大标签深度 | 快照 | 直接 Clone（其中嵌套） |
|---|---:|---:|---:|---:|---:|---:|---:|
| ILSpy | 1348 | 0 | 0 | 0 | 0 | 1073 | 147（6） |
| Protocol | 63 | 0 | 0 | 190 | 7 | 115 | 2（1） |

1188 个快照分别用于模板实参 685、多次读取 278、接收者或重复操作数 79、ILSpy 求值顺序 76、操作数顺序 44、空值检查 25、语句边界 1。Clone 统计指语法调用点。可写别名、结构体存储边界和未知身份保留复制，不能从调用点数量推断每个副本都可删除。

| 检查对象 | 自动化证据 |
|---|---|
| 生产树与完整 JS | [EmitsReadableStructuresAsACompleteModuleGolden](../tests/SharpJs.Compiler.Tests/Translation/StructuredMethodTests.cs) 比较完整用户及类型模块，逐方法检查 ILFunction 与访问器阶段。[EveryCorpusMethodCompletesBothRawReadingAndTheFullPipeline](../tests/SharpJs.Compiler.Tests/ILAstPipelineTests.cs) 同时检查实际编译路径与原始、标准读树 |
| 控制流 | `ProductionVisitorPreservesSwitchAndLoopTransferTargets` 检查 while、for、switch 和继续目标。[SwitchInLoop](../tests/corpus/readable-structures/golden/readable-structures.js) 去除原五层标签，共享尾部只出现一次。SwitchWithStep 输入 3 和 9 的调用轨迹分别为 1 和 13 |
| 顺序、地址与副本 | [ShortCircuitReceiver](../tests/corpus/readable-structures/ReadableStructures.cs) 跳过右侧时轨迹为 0，执行时为 2。空接收者配 0 先抛除零，配 1 抛空引用。SharedCounterAliases 和 SharedReferenceAliases 验证同址写回。另见 `ScalarCopiesCoalesceButTheRefArgumentRemainsIsolated`、`TemplatesSnapshotDroppedThrowingAndReversedOperands` |
| 异步与异常 | `AsyncEntryAndResumptionMatchCompleteModuleGoldens` 比较 [入口和类型模块](../tests/corpus/async-delegates-generics/golden/)。[Compute](../tests/corpus/async-delegates-generics/AsyncOrder.cs) 正常轨迹 1234，除零轨迹 124。两者均执行一次 finally。`NodeReadsOriginalStatementPosition` 检查合并返回后的 catch 源位置 |
| 绑定与模块 | `BindingTable_EveryBoundEntry_HasDifferentialEvidence`、`Compile_TlaModuleInCycle_ReportsSJS0013AndEmitsNoArtifacts`、`MsBuildTargets_AfterBuildEmitsAndSkipsIncrementally` 与双模块差分 |
| 失败边界 | `EmittedControlFlowPreservesBothPaths` 验证不可归约手写 IL 的分派和实际结果。`InvalidCilDoesNotReturnATreeOrPoisonTheFollowingMethod`、`CancellationPropagatesAndTheSessionRemainsUsable` 分别检查无效输入和取消后的会话 |

一般 try/catch/finally 可直接访问。跨帧筛选、清理次序与异步恢复仍需协议路径。对于不可安全关联的形状，允许一次独立保守读取，之后明确记录回退原因。验证失败仍发出原诊断。普通语料零回退不代表任意 IL 均可结构化。未将 async 状态机替换为原生 JS async，未扩展 GOAL §2 之外的语言特性，也未进行跨平台基准或穷举变异测试。

### 复现命令

从仓库根目录使用已还原的 Release 环境。下列 D 代表临时输出目录。逐方法 JSONL 每行包含输入、方法、实例、提供者、访问节点、决策和结构计数。

```sh
D=$(mktemp -d)
dotnet build SharpJs.slnx -c Release --no-restore --no-incremental
dotnet test --project tests/SharpJs.Compiler.Tests/SharpJs.Compiler.Tests.csproj -c Release --no-build --filter-class '*Structured*' --filter-class '*AdoptionTests' --filter-class '*NativeExceptionTests' --filter-class '*SourceMapTests' --filter-class '*ILAstPipelineTests'
dotnet test --solution SharpJs.slnx -c Release --no-build
dotnet run --project tests/differential/Differential -c Release --no-build -- run --no-build --out "$D/diff/coreclr"
dotnet run --project tests/differential/Differential -c Release --no-build -- run --no-build --source-map --out "$D/maps/coreclr"
dotnet run --file scripts/csharp/inspect-emission.cs -c Release -p:NuGetAudit=false -- "$D/diff/sharpjs" "$D/maps/sharpjs"
dotnet run --file scripts/csharp/measure-estree.cs -c Release -p:NuGetAudit=false > "$D/estree.jsonl"
dotnet run --project tests/conformance/il-reader/corpus/SyntaxCases -c Release --no-build
dotnet run --project tests/conformance/il-reader/IlReaderConformance -c Release --no-build -- tests/corpus/readable-structures/bin/Release/net11.0/ReadableStructures.dll tests/corpus/exceptions/bin/Release/net11.0/Exceptions.dll tests/corpus/async-delegates-generics/bin/Release/net11.0/AsyncDelegatesGenerics.dll tests/corpus/two-modules/bin/Release/net11.0/TwoModules.dll
dotnet publish tests/SharpJs.Cli -c Release --no-restore --no-build -o "$D/publish"
dotnet "$D/publish/sharpjs.dll" emit tests/corpus/readable-structures/bin/Release/net11.0/ReadableStructures.dll --out "$D/published-js" --ref "$runtime" --verbose
for project in SharpJs.Web SharpJs.BCL SharpJs.Compiler; do
    dotnet pack "src/$project" -c Release --no-build -p:IsPackable=true -o "$D/packages"
done
```

## 7. 同输入度量

同机顺序执行，对照迁移前保存的工作区源码与本次生产实现。两个版本使用同一份 [measure-compiler.cs](../scripts/csharp/measure-compiler.cs)，关闭分层编译，各预热 2 次，取 11 次中位数。首轮从打开程序集到生成内存文件，排除 dotnet 工具启动、写盘和摘要计算。全语料首轮前已经运行 Greetings，不能当作冷启动。峰值取进程 PeakWorkingSet64，包含运行时开销。每轮核对所有输出内容摘要。

| 输入与路径 | 首轮 ms | 热中位 ms | 线程分配字节 | 峰值工作集字节 | JS 字节 |
|---|---:|---:|---:|---:|---:|
| 固定 ReadableStructures，迁移前 | 1270.606 | 10.688 | 10768376 | 90566656 | 42322 |
| 同输入，ILSpy | 1767.691 | 39.327 | 32300272 | 122023936 | 41395 |
| 19 组当前语料，迁移前 | 592.514 | 197.581 | 206635912 | 112435200 | 666456 |
| 同输入，ILSpy | 1219.293 | 539.328 | 505766632 | 130744320 | 646544 |
| 大图，迁移前 | 953.717 | 13.964 | 14962648 | 95215616 | 57352 |
| 同输入，ILSpy | 1329.036 | 107.201 | 54251696 | 115576832 | 57356 |

全语料 JS 减少 19912 字节，热中位耗时约为原来的 2.73 倍，线程分配约为原来的 2.45 倍。两版对本批同一组 DLL 均通过普通模式 2669 场景。切换引擎有明确成本。

固定输入使用 §1 的 ReadableStructures.dll，PDB SHA-256 为 `6082be08d937c88b80e57894e326d764730a2c43bb879b7fe62cfd8be54b79e0`。单独开启 [阶段度量](../scripts/csharp/measure-structure.cs) 后，各阶段对整个输入的耗时中位数如下。重复阶段按名称归并，阶段计时不包含扫描、验证层读入与最终打印，不能直接相加推算总耗时。

| 路径 | 阶段中位数（ms） |
|---|---|
| 迁移前 | ReadBlocks 0.591，ILInlining 0.307，RecoverFlow 0.200，SplitVariables 0.186，PlaceDeclarations 0.140，CopyPropagation 0.121 |
| 引擎 | DecompilerTypeSystem 6.755，ILReader 与来源登记 6.507，SplitVariables 2.255，条件与语句组 1.352，ControlFlowSimplification 0.976，LoopDetection 0.862，ExpandNestedConditionals 0.735，SwitchDetection 0.492，SwitchOnStringTransform 0.336 |
| JS 目标 | ILSpyStatements 1.292，StorageAndEvaluationOrder 0.432，TargetExpressions 0.206，PlaceDeclarations 0.192，AssignVariableNames 0.037 |

大图为临时 Release DLL，四个方法分别包含 256 个顺序条件、双重循环内 256 个条件、256 个共享出口的 case、try/finally 中的 256 个条件。验证后分别为 513、519、259、516 块。四个方法均走 ILSpy，无快照。两个版本各通过 16 个额外 CoreCLR/JS 场景、同构、声明和确定性。大图与历史工作区副本不随仓库发布，日常可用下列命令重新测量当前语料。显式输入参数可换成保留的同一份 DLL。

```sh
DOTNET_TieredCompilation=0 dotnet run --file scripts/csharp/measure-compiler.cs -c Release -p:NuGetAudit=false -- 11
DOTNET_TieredCompilation=0 dotnet run --file scripts/csharp/measure-compiler.cs -c Release -p:NuGetAudit=false -- 11 "$D/input/ReadableStructures.dll"
DOTNET_TieredCompilation=0 dotnet run --file scripts/csharp/measure-structure.cs -c Release -p:NuGetAudit=false -- 11 "$D/input/ReadableStructures.dll"
```

## 8. M9 集中验证

2026-12-24，基于 SharpJs `b2c91057e1bf46cbfaa6343c30a5eb097248c465` 加当前 M8、M9 工作区修改。仅签出该提交不能重现本节。引擎为 ICSharpCode.Decompiler 11.3.0.10298，对应 ILSpy `fd0a28d0fd441f7b0cf4e586c81ec9579238ca4f`。本机为 Intel Core i5-12400、Ubuntu 26.04.1 x64、SDK 11.0.100、.NET 11.0.0、Release net11.0、LibNode 26.3.28。以下为本地验证，未运行远端 CI。

### 8.1 结果与范围

| 验证 | 结果 |
|---|---|
| 全解非增量 Release 重建 | 0 警告，0 错误 |
| MTP | 定向 220 项通过。全解 3349 项通过，含编译器 3335 项和分析器 14 项，失败及跳过均为 0。定向项已计入全解 |
| 编译器覆盖率 | 独立采集 3335 项通过。行 13977/14222（98.28%），分支 12230/12689（96.38%），通过原有双 95% 门槛 |
| 两种发射模式 | 普通和 Source Map 各 20 组、2809 场景，包括 [123 个移植场景](../tests/corpus/ilspy-adoption/case.txt)。两端结果、模块图、声明、逐文件确定性全部通过 |
| ES2022 检查 | 排除运行器入口后 74 个模块、690364 JS 字节。72 份地图配对，开启映射只增加对应尾注。另两个模块是 two-modules 的缓存类与 `extensions/async-ext.js` 的状态机包装，后者的方法来源落在类型模块的 MoveNext |
| IL 读取 | SyntaxCases 自检通过。20 个语料程序集加 LargeApp 共 21 个 DLL，1109 个方法、18819 条指令、146 个异常区域。ildasm 11.0.1 与 ILSpy 对照均为零差异，零未核对。ILSpy 与生产共享上游实现，独立依据还包括 ildasm 与 CoreCLR |
| 大图 | §7 的四种固定压力输入额外通过 16 个双端场景、同构、声明与确定性，未计入 2809 |
| 大程序集 | [ILAstExecutionTests](../tests/SharpJs.Compiler.Tests/ILAstExecutionTests.cs) 对 SharpJs.Compiler.dll 中每个有体方法执行生产读取与变换，核对方法身份及阶段。未将编译器自身全部发射为 JS |
| 独立应用 | [LargeApp](../tests/conformance/large-app/README.md) 取 ILSpy 的七类算法，1263 行 C#。入口 DLL 含 81 个有体方法。编译报告含依赖共 90 个方法、4 个 JS 模块、5 个文件、82771 JS 字节。独立比较器的六项结果逐字节一致，重复编译一致 |
| 部署 | 发布 CLI 并分别打包 Web、运行时、BCL 适配和编译器。临时 net11.0 控制台只引用本地 SharpJs.Compiler 1.0.0，以新包缓存还原，编译当时的 ReadableStructures.dll。148 条方法记录，5 个文件与 CLI 完全一致。打包时有缺包 README 提示，未推送包 |

### 8.2 结构与行为

[逐方法报告](../scripts/csharp/measure-estree.cs) 记录了 1572 个方法体，全部由 ILSpy 的 `ilspy-estree-v2` 配置处理，保守重读、引擎警告和旧结构回退均为 0。语料实际访问 49 种节点。[节点矩阵](M9-NODES.md) 分别核对 100 种节点和 145 项机制的策略，含间接消费、仅限导出和明确拒绝。两项清单不代表所有节点都有可执行的正例。

- 74 个模块无栈槽声明和 `switch ($pc)`。14 个方法保留 18 个合成标签，最大嵌套深度 2，涉及 12 个 MoveNext、LeaveNestedLoopFinally 和 SharedGuard。SwitchInLoop 无标签。另有独立的不可归约 IL 负载使用局部分派。
- 976 个快照分为模板 426、多次读取 222、接收者或重复操作数 121、上游求值顺序 93、操作数次序 63、空值测试 27、内建操作实参 24。直接 Clone 180 处，其中 7 处嵌套，直接 EnsureNotNull 162 处。统计的是静态调用点。语料已扩展，不能用 §6 的调用点总数推断本轮消除了多少复制。
- [反例矩阵](M9-CASES.md) 逐项链接 15 类验证。SearchAndUnwind(2) 返回 14，下一次轨迹读取为 449。StoredResult 按值为 39，按址为 96。ChainedRead 覆盖三种保护方式和四种输入。完整模块 golden 见 [普通方法](../tests/corpus/readable-structures/golden/) 和 [异步](../tests/corpus/async-delegates-generics/golden/)。
- JS 词法计划保留声明、求值、复制、标签和来源。验证后的 CFG 仍供绑定证明、使用点和协议分析使用。对语义不明确的 string switch 保留原比较，不能证明等价的 async 保留状态机。受限的原生 await 和 generator 导出条件见 [协议边界](ILSPY-ALGORITHM-REVIEW.md#83-asyncyield-和模块初始化)。缺少绑定的 Nullable、Monitor 和 dynamic 样本验证报错且无文件。

### 8.3 同输入成本

使用同一 [测量器](../scripts/csharp/measure-compiler.cs)，顺序运行保留的 M8 发布二进制及其符号、M9 发布二进制。两版使用相同的 20 组当前 DLL，固定 ReadableStructures 的 DLL 和 PDB 沿用 §7，大图 DLL 的 SHA-256 为 `2ea2393712ef55e3e17cc5a463f8ba772e81dc08a353f64a23f9b959fe07739e`。每组独立进程，关闭分层编译，两轮预热后测 11 轮。首轮是第一次调用，全语料进程此前已测过 Greetings。线程分配取中位数，峰值为进程 PeakWorkingSet64。每轮比较路径与内容摘要，JS 字节仅含 .js 和 .mjs。

| 输入与版本 | 首轮 ms | 热中位 ms | 线程分配 B | 峰值工作集 B | JS B |
|---|---:|---:|---:|---:|---:|
| 固定 ReadableStructures M8 | 1943.947 | 44.522 | 32198496 | 121126912 | 41395 |
| 固定 ReadableStructures M9 | 1821.398 | 36.913 | 25989832 | 122064896 | 40714 |
| 当前 20 组 M8 | 1367.876 | 602.272 | 540604000 | 130007040 | 731469 |
| 当前 20 组 M9 | 1715.474 | 611.493 | 482849792 | 134365184 | 690364 |
| 大图 M8 | 1414.143 | 107.916 | 54124200 | 115679232 | 57356 |
| 大图 M9 | 1409.938 | 105.100 | 51835560 | 119877632 | 53495 |

全语料 JS 减少 41105 字节（5.62%），线程分配减少 57754208 字节（10.68%）。本轮热中位耗时增加 9.221 ms（1.53%），峰值工作集增加 4358144 字节。两版热耗时范围重叠（574.952–639.710 ms 与 593.133–651.957 ms），不能据此认定整体提速。固定可读样本和大图本轮热中位耗时下降。历史版本仅用作本节成本对照，双模式行为验收针对 M9。

[阶段计时](../scripts/csharp/measure-structure.cs) 另测固定可读样本的 115 个方法体。M9 会话复用类型系统、解析器、ILReader 和变换计划，SharpJs 按映像复用解码，直线单块跳过不适用的控制流变换。验证读取与上游读取各有职责。主要阶段中位数如下，不能相加推算端到端耗时。

| 阶段 | 中位 ms |
|---|---:|
| 类型系统 | 6.375 |
| ILReader 与来源 | 6.318 |
| SplitVariables | 2.168 |
| 条件与语句组 | 1.262 |
| ILSpyStatements | 1.261 |
| ControlFlowSimplification | 0.838 |
| LoopDetection | 0.787 |
| StorageAndEvaluationOrder | 0.320 |
| TargetExpressions | 0.212 |
| PlaceDeclarations | 0.203 |
| AssignVariableNames | 0.054 |

### 8.4 大应用与跨平台

三种 Linux 环境使用同一份 LargeApp.dll（SHA-256 `fac5de5262dc6a7b11da8c0052d1b5f0c9b858b53adeec146ac1c4f058ae7000`）、框架依赖的测量器和 .NET 11.0.0。各环境的 CoreCLR 输出与本机比较器结果逐字节一致。两轮预热、三轮计时，编译输出共 82771 JS 字节，包含文件名和全部文件内容的 SHA-256 均为 `E8ACC1A6EA40C55A605A42EFD0D8B44DA72C2EBD1D98CC0E7AA3DF9E749258B0`。

| 运行环境 | 首轮 ms | 热中位 ms | 线程分配 B | 峰值工作集 B |
|---|---:|---:|---:|---:|
| Linux x64 glibc 原生 | 1825.326 | 82.639 | 79980008 | 126988288 |
| Linux x64 musl 原生 | 1833.411 | 84.364 | 79978704 | 126935040 |
| Linux arm64 glibc，QEMU 用户态 10.2.1 | 14878.401 | 1264.534 | 63448200 | 292724736 |

x64 musl 使用私有运行时和库目录，临时副本的 ELF 解释器指向私有 musl。arm64 使用 QEMU 和独立根目录，计时及工作集含模拟成本。没有 ARM 实机或其他操作系统的测量。JS 在本机 x64 glibc 的 LibNode 上执行，另两环境验证 CoreCLR 运行、编译和输出摘要。应用来自 ILSpy 算法子系统，未加载桌面 UI。

### 8.5 复现

从已还原依赖的仓库根目录执行。下列临时目录存放验证输出。使用本机的 ildasm 路径或显式设置 ILDASM。固定历史 DLL、M8 二进制及跨架构运行时不随仓库分发。

```sh
D=$(mktemp -d)
dotnet build SharpJs.slnx -c Release --no-restore --no-incremental
dotnet test --project tests/SharpJs.Compiler.Tests/SharpJs.Compiler.Tests.csproj -c Release --no-build \
  --filter-class '*Structured*' --filter-class '*Adoption*' --filter-class '*NativeExceptionTests' \
  --filter-class '*SourceMapTests' --filter-class '*ILAst*' --filter-class '*SessionReuseTests' --filter-class '*TargetTransformTests'
dotnet test --solution SharpJs.slnx -c Release --no-build
DOTNET_TieredCompilation=0 dotnet test --project tests/SharpJs.Compiler.Tests/SharpJs.Compiler.Tests.csproj \
  -c Release --no-build --parallel none --coverage --coverage-settings tests/SharpJs.Compiler.Tests/coverage.settings.xml \
  --coverage-output-format cobertura --coverage-output "$D/coverage.cobertura.xml"
dotnet run --file scripts/csharp/check-coverage.cs -p:NuGetAudit=false -- "$D/coverage.cobertura.xml"
dotnet run --project tests/differential/Differential -c Release --no-build -- run --no-build --out "$D/diff/coreclr"
dotnet run --project tests/differential/Differential -c Release --no-build -- run --no-build --source-map --out "$D/maps/coreclr"
dotnet run --file scripts/csharp/inspect-emission.cs -c Release -p:NuGetAudit=false -- "$D/diff/sharpjs" "$D/maps/sharpjs"
dotnet run --file scripts/csharp/measure-estree.cs -c Release -p:NuGetAudit=false > "$D/estree.jsonl"
dotnet run --project tests/conformance/il-reader/corpus/SyntaxCases -c Release --no-build
ILDASM=${ILDASM:-$HOME/.nuget/packages/runtime.linux-x64.microsoft.netcore.ildasm/11.0.1/runtimes/linux-x64/native/ildasm}
inputs=()
for f in tests/corpus/*/case.txt; do
  dir=$(dirname "$f")
  name=$(grep -m1 '^assembly:' "$f" | cut -d' ' -f2)
  inputs+=("$dir/bin/Release/net11.0/${name:-$(basename "$dir").dll}")
done
app="$PWD/tests/conformance/large-app/LargeApp/bin/Release/net11.0/LargeApp.dll"
dotnet run --project tests/conformance/il-reader/IlReaderConformance -c Release --no-build -- \
  --ildasm="$ILDASM" "${inputs[@]}" "$app"
dotnet run --project tests/conformance/large-app/Compare -c Release --no-build -- run --no-build --rounds 3 --out "$D/app"
dotnet publish scripts/csharp/measure-compiler.cs -c Release -p:PublishAot=false --no-self-contained \
  -p:UseAppHost=false -p:NuGetAudit=false -o "$D/perf"
DOTNET_TieredCompilation=0 dotnet "$D/perf/measure-compiler.dll" 11
```

按各平台的运行时执行以下部分，将 dotnet 指向对应宿主。按 §7 的显式输入命令可对固定 DLL 另测 11 轮和阶段耗时。

```sh
export DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=1 DOTNET_TieredCompilation=0
export DOTNET_GCHeapHardLimit=40000000 DOTNET_EnableDiagnostics=0
dotnet "$app" > "$D/coreclr-platform.txt"
cmp "$D/app/coreclr.txt" "$D/coreclr-platform.txt"
dotnet "$D/perf/measure-compiler.dll" 3 "$app"
```
