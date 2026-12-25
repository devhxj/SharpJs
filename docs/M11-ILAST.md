# M11 统一 ILAst 翻译与分派

2026-12-24 完成 [GOAL §10.11](../GOAL.md#1011-m11-统一-ilast-翻译与分派) 本地验收。生产依赖为 `ICSharpCode.Decompiler 11.3.0.10298`，由 Compiler 引用，CLI 随 Compiler 使用。SharpJs 验证 CIL、类型化栈和 CFG，直接使用 ILSpy 恢复的 `ILFunction` 与变换结果。目标层用 Acornima 生成 ES2022 ESTree，无需解析 C# 文本。生成的模块运行时无需加载反编译器。

[节点与机制矩阵](M9-NODES.md) 核对 100 类节点和 145 项机制的处理策略。普通语料实际访问 59 类节点。矩阵也记录检查专用、条件采用及诊断策略，不能把矩阵行数当作已支持的 JavaScript 语法数量。[M10 记录](M10-ILAST.md) 保留上一轮的输入规模与结果。

## 十项实现与证据

### 1. 实例调用、虚槽与接口

[MethodDispatch](../src/SharpJs.Compiler/Dispatching/MethodDispatch.cs) 区分声明类型、闭合接口实参和虚槽，沿继承链解析 `MethodImpl`、显式重新实现、隐式实现、默认接口体及 `new virtual`。同名公开成员与显式接口实现可以并存。调用、委托、资源释放和可达性分析按相同的槽选择目标。非虚 `callvirt` 在实参求值后检查接收者，直接绑定声明方法。

[MethodDispatchTests](../tests/SharpJs.Compiler.Tests/MethodDispatchTests.cs) 包含 8 项对照，覆盖同签名闭合接口、基类虚槽、默认体内部再调用、受约束结构体原址修改和空接收者的副作用顺序。组合语料的 `ExplicitInterfaceAlias`、`NonVirtualCallvirt` 和 `InterfaceMatrix` 在两端实际执行。

### 2. ILSpy 变换与节点

[ILAstPipeline](../src/SharpJs.Compiler/Ir/Decompiler/ILAstPipeline.cs) 复用元数据、类型系统与变换计划。每次读取创建独立树。完整检查配置负责协议证明，常规执行配置为 `ilspy-estree-v3`。原始成员、IL 范围和节点身份用于关联经过合并的操作。候选块运行上游数组、对象与集合初始化器及命名实参变换。解构复用上游语句组。直线块同样处理候选操作。

`ILAstPipelineTests.EveryCorpusMethodCompletesBothRawReadingAndTheFullPipeline` 分别检查原始读取与完整上游管线。对带清单的语料还检查实际生产翻译的提供者、配置、结构化结果和访问节点。证据不足时仍允许生产编译器保守重读或诊断。当前普通语料中任何一次保守重读都会使测试失败。

### 3. 可空值、模式、解构与初始化器

[高层语句](../src/SharpJs.Compiler/Ir/Decompiler/HighLevelStatements.cs) 在变换前记录原始读、运算、转换、写回和解构调用。[高层访问器](../src/SharpJs.Compiler/Ir/Decompiler/ILAstHighLevel.cs) 将这些事实与匹配结果关联。数组初始化按右值身份恢复分配与写入位置，去除上游为填补空隙添加的合成写入。命名实参保留源求值次序。解构先求出源值再按顺序写回。

`NullableAdoptionTests.PrimitiveComparersRespectNaNNullFalseAndPrecision` 和 `ThreeValuedBooleanOperatorsMatchAllNineInputs` 检查可空比较与三值布尔逻辑。自定义比较器缺少绑定时诊断。`HighLevelAdoptionTests.InitializerBlocksUseOriginalWriteSites` 检查四类生产决策，`HighLevelSourceMatchesCompleteReadableModules` 比较完整输出。模式及解构另见组合语料 `PatternAndDeconstruction`。

### 4. ESTree 与可读性

[EstreeOptimizer](../src/SharpJs.Compiler/Emit/Output/EstreeOptimizer.cs) 自底向上简化空值选择、严格比较取反、标识符复合赋值和可证明冗余的整数强制转换。避免重复读取 getter、改变调用接收者、移除可能抛错的 BigInt 运算或跨越外部资产边界。保留来源信息和词法块。[RuntimeImports](../src/SharpJs.Compiler/Emit/Imports/RuntimeImports.cs) 清理多余导入和已无引用的状态机代码。

`EstreeOptimizerTests.PreservesObservableOperationsAndReusesUnchangedTrees`、`DoesNotAssumeThisIsNonNullOrChangeCallReceiver` 和 `DoesNotRewriteExternalAssetSubtree` 检查改写边界。完整输出另用 Acornima 解析并检查栈槽声明及分派。词法标签仍用于跨层退出，值复制仍可产生嵌套的 Clone 调用。

### 5. 异步、迭代器与资源

独立整数参数导出经状态机特性、调用关系、绑定和完整 ILSpy 恢复验证后，支持带标准 `Task.Yield()` 的 Task、ValueTask 及其整数结果形式，以及同步和异步的整数枚举器与可枚举对象。可枚举对象每次获取游标独立创建环境。生成器保留惰性、分支、循环和嵌套清理。复杂 async 保留托管协议。无法保证清理的迭代器报告 `SJS0010`。

[ILAstRegions](../src/SharpJs.Compiler/Ir/Decompiler/ILAstRegions.cs) 识别 `await foreach` 首轮进入与恢复入口，使用局部状态及带标签退出维持 `GetResult`、提前跳出和异步释放次序。[组合语料](../tests/corpus/m11-semantics/AsyncInterfaces.cs) 对照显式异步枚举接口及 `await using`。取消仅验证默认令牌。`StateMachineAdoptionTests.ConcurrentAsyncEnumeratorsHaveIndependentParametersAndFinally` 检查并发游标。`take N` 步骤对照零消费、提前退出及耗尽后的副作用。

### 6. 闭包、委托与局部函数

利用 ILSpy 的词法归属与捕获事实恢复可证明安全的局部函数。只读捕获可直接使用外层绑定，共享可变帧、逃逸委托与循环捕获保留各自存储。未证明安全的情形保留原始环境。覆盖整数以外的捕获、递归、互递归、同一所有者的多个函数、缓存的委托身份以及多播的组合和移除。

`VariableAdoptionTests.NestsMutableFunctionAndRetainsAliasedFrame`、`HighLevelAdoptionTests.LocalFunctionsKeepTheirLexicalOwner` 和 `AdoptionTests.MethodIdentitiesAndCaptureStorageRespectEscapes` 检查结构。差分步骤包括 `MutableClosureCombination`、`LocalFunctionCombination` 及 `DelegateIdentityAndCombine`。

### 7. 普通与挂起方法共用翻译

[RecoveredBody](../src/SharpJs.Compiler/Ir/Decompiler/RecoveredBody.cs) 将可证明的恢复变量、静态字段、整数操作和挂起点投影为目标操作。恢复后的偏移属于 `MoveNext`，通过该方法的元数据令牌读取符号。随后与普通方法共用 `ILAstTranslation` 的表达式、语句和控制流访问器、结构变换及方法写出。发射器负责 async 标志和迭代协议包装。验证栈槽仅在分析、绑定与证明层使用。

`VerifiedSemanticsTests.SemanticViewProjectsBoundOperationsAndTransfersWithoutSlots` 检查投影。`SourceMapTests.NodeReadsOriginalStatementPosition` 在 Node 中读取原始位置，包含 `Cursor` 的 yield 与 await。`M11SemanticsGoldenTests.AsyncInterfacesMatchCompleteModuleAndTypes` 还要求枚举恢复路径经过结构化翻译。

### 8. 异常、地址、复制与泛型组合

结构体装箱复制保留原型，`unbox` 返回托管地址，`unbox.any` 按值复制。受约束调用按闭合类型保留引用或原址。避免将两个结构体局部合并为丢失复制边界的内联赋值。仅在已验证的按值字段读取中接受上游合成的临时量地址。

[场景清单](../tests/corpus/m11-semantics/case.txt) 含 `ByRefReturnAndFinally`、`GenericStructCopies`、`UsingAndFilteredThrow`、`AsyncConstrained` 和 `CombinedSemantics`，分支涵盖正常返回、异常、过滤与清理。`M11SemanticsGoldenTests.CompleteModuleMatchesGolden` 对照完整模块和类型文件。

### 9. 编译成本

按映像复用元数据表、签名与受限的 CoreLib 索引。共享索引核对宿主路径与 MVID。稳定绑定的签名和名称缓存使用弱引用所有权。`BoundMethod` 按需分配数据，保留原地操作的读写关系。`SessionReuseTests.EveryReadReturnsAFreshTreeAndLeavesEarlierResultsUntouched` 和 `FailedReadsKeepDiagnosticsIsolatedAndDoNotPoisonTheCachedPipeline` 约束缓存隔离。成本实测见下表。

### 10. 完整源码、负载与 CI

[预览工具](../scripts/csharp/preview-readable.cs) 独立编译六份完整 C# 源码，向单独目录写入 11 个模块及类型文件。测试从源码重编并与仓库 golden 比对。涉及 `AsyncOrder`、`ReadableStructures`、`HighLevel`、`Suspension`、`Scenarios` 和 `AsyncInterfaces`。差分另外编译完整项目，逐步执行清单。

[CI](../.github/workflows/ci.yml) 配置 Ubuntu 与 Windows 的 Release、全测、两种差分、结构和确定性、应用与库、外部 Node、覆盖率及 IL 双对照。JavaScriptCore、SpiderMonkey 和其他 Linux 运行时由本地额外验证。未执行远端 CI。

## 集中验收

2026-12-24 在 Linux x64 上使用 .NET SDK 11.0.100、运行时 11.0.0、C# 15、ILSpy 11.3.0.10298、Microsoft ildasm 11.0.1、LibNode 26.3.28（Node.js 26.15.0）。构建使用已还原依赖。

| 检查 | 实测 |
|---|---|
| Release 非增量重建 | 0 警告，0 错误 |
| 定向 / 全解 | 216 / 3607 通过，均无失败或跳过。全解含编译器 3593 项与分析器 14 项 |
| 编译器覆盖率 | 3593 项通过，行 98.19%，分支 96.01%，两项阈值均为 95% |
| CoreCLR 与 LibNode | 普通与 Source Map 各 23 组、2998 场景，模块图同构、类型声明和重复输出均通过 |
| 输出检查 | 83 个模块共 837086 字节、81 份地图。除映射尾注外 JS 字节一致。0 个栈槽声明，0 个分派循环 |
| 方法级统计 | 两次 JSONL 字节一致。1875 个方法体全部走常规配置，0 保守重读，0 结构回退。原生 async 5、同步迭代器 3、异步迭代器 2 |
| 结构明细 | 40 个编译器标签，258 次 Clone，其中 15 次嵌套。模块共 210 次 EnsureNotNull |
| IL 对照 | C# 15 自检通过。31 个程序集、25783 个方法、299850 条指令和 321 个异常区域。ildasm 与 ILSpy 零问题，零未核对 |

集中验收发现并修复了三类问题。异步枚举恢复的双入口循环残留一次分派，两个泛型结构体方法曾触发保守重读，ildasm 比较器曾将带引号的参数名误判为实例标志并漏读特殊浮点字节。上表使用修复后重新构建和复跑的结果。

### 相同输入的编译成本

冻结改动前 M10 的 21 组 Release DLL、PDB 与依赖，输入清单按目录名排序。两版均用 [measure-compiler](../scripts/csharp/measure-compiler.cs)，分进程顺序运行，关闭分层编译。每版两轮预热，记录第一轮，随后重复 11 轮，校验每轮产物摘要。大应用、平台模拟和覆盖率采集已结束。计时不含摘要计算。

| 指标 | M10 | M11 | 变化 |
|---|---:|---:|---:|
| 首轮耗时 ms | 3264.967 | 3208.372 | −1.73% |
| 热编译中位数 ms | 701.811 | 664.908 | −5.26% |
| 热编译最小至最大 ms | 678.730–736.775 | 642.394–710.321 | |
| 编译线程分配中位数 B | 496903992 | 475293488 | −4.35% |
| 进程峰值工作集 B | 133758976 | 140517376 | +5.05% |
| JS 与 MJS 总字节 | 749745 | 727553 | −2.96% |

固定输入少发出 22192 字节 JS。线程分配下降，峰值工作集增加 6758400 字节。两组耗时范围有重叠，单机数据仅描述本次测量。当前 23 组全语料的体积包含新增输入，不能直接用来计算该变化。

### 应用、第三方库及平台

| 负载 | 可达方法 | JS 字节 | 结果 |
|---|---:|---:|---|
| [ILSpy 算法子系统源码移植](../tests/conformance/large-app/README.md) | 93 | 83326 | 8 组摘要一致，新增稀疏与密集位集 |
| [直接读取已发布程序集](../tests/conformance/real-library/README.md) | 58 | 36199 | 含 4 个第三方类型的 30 个真实方法，摘要 1120520616243597826 |

两个负载均在 x64 glibc 的 LibNode、外部 Node 26.13.1、JavaScriptCore 2.52.6 和 SpiderMonkey 140.8.0 上与 CoreCLR 一致。外部引擎只执行这两个负载。第三方库使用原始 Interval、LongInterval、NewLine 及 BitSet，未执行完整 ILSpy 桌面应用。

原生 Linux x64 glibc、原生 Linux x64 musl 以及 QEMU 用户态 10.2.1 的 Linux arm64 glibc 分别执行相同 DLL 和编译器。两份 CoreCLR 输出逐字节一致。按输出顺序交替连接相对路径与内容，使用 NUL 分隔并计算 UTF-8 SHA-256。每个平台的重复编译及跨平台摘要均一致。

| 负载 | 三个环境一致的产物摘要 |
|---|---|
| 大应用 | `F4A81D866BDACD7DADAC01ED4CE94CA3BEC1F8D13B45BE8A4E78689AF53EADEB` |
| 真实库 | `A29A4EDB41E2EE2B3755A54A16F659BF24FEE4BD15A606EDFA6AC2DB0675EAD2` |

x64 musl 最初通过 QEMU 运行编译器时进程收到 SIGSEGV。改用指向私有 musl 解释器和库目录的原生 x64 运行时后，两份负载均通过。QEMU x64 musl 的崩溃原因未定位。未在 Windows、macOS、ARM 实机或远端 CI 上复验。未映射的动态调用、Monitor、任意取消协议及完整 .NET 类库仍在已验证范围外。

## 复现

仓库根目录执行。首次构建先还原依赖。定向、覆盖率与 IL 输入分别见下方命令和 [CI](../.github/workflows/ci.yml) 的覆盖率与 IL 对照步骤。本地 IL 对照显式指定 Linux x64 的 ildasm 路径。

```sh
dotnet restore SharpJs.slnx
dotnet build SharpJs.slnx -c Release --no-restore --no-incremental
dotnet test --project tests/SharpJs.Compiler.Tests/SharpJs.Compiler.Tests.csproj -c Release --no-build \
  --filter-class '*ILAstPipelineTests' \
  --filter-class '*HighLevelAdoptionTests' \
  --filter-class '*NativeExceptionTests' \
  --filter-class '*ILSpyAdoptionCasesTests' \
  --filter-class '*MethodDispatchTests' \
  --filter-class '*AdoptionTests' \
  --filter-class '*ILAstNodeMatrixTests' \
  --filter-class '*EstreeOptimizerTests' \
  --filter-class '*SuspensionGoldenTests' \
  --filter-class '*StateMachineAdoptionTests' \
  --filter-class '*M11SemanticsGoldenTests' \
  --filter-class '*SourceMapTests' \
  --filter-class '*StructuredMethodTests' \
  --filter-class '*VerifiedSemanticsTests'
dotnet test --solution SharpJs.slnx -c Release --no-build
dotnet run --project tests/differential/Differential -c Release --no-build -- run --no-build --out artifacts/plain/coreclr
dotnet run --project tests/differential/Differential -c Release --no-build -- run --no-build --source-map --out artifacts/maps/coreclr
dotnet run --file scripts/csharp/inspect-emission.cs -c Release -- artifacts/plain/sharpjs artifacts/maps/sharpjs
dotnet run --file scripts/csharp/measure-estree.cs -c Release > artifacts/first.jsonl
dotnet run --file scripts/csharp/measure-estree.cs -c Release > artifacts/second.jsonl
cmp artifacts/first.jsonl artifacts/second.jsonl
dotnet run --file scripts/csharp/preview-readable.cs -c Release -- artifacts/preview
dotnet run --project tests/conformance/large-app/Compare -c Release --no-build -- run --no-build --rounds 3 --out artifacts/app
dotnet run --project tests/conformance/real-library/RealLibraryCompare -c Release --no-build -- run --no-build --rounds 3 --out artifacts/library
dotnet run --file scripts/csharp/check-engines.cs -c Release -- artifacts/app artifacts/library node=node jsc="$JSC" js="$JS140"
```

`JSC` 和 `JS140` 分别指向 JavaScriptCore 与 SpiderMonkey 的 shell。只验证 Node 时省略这两个参数。性能工具在每个待测版本分别发布。以下 Bash 片段的 `BASELINE` 指向保留 M10 语料及构建输出的目录，`M10_TOOL` 指向该版发布的 measure-compiler.dll。旧版工具与冻结输入仅用于本地对照。只测当前版本可使用当前仓库作为输入并省略旧版运行。

```sh
dotnet publish scripts/csharp/measure-compiler.cs -c Release -p:PublishAot=false --no-self-contained -p:UseAppHost=false -o artifacts/perf
inputs=()
for manifest in "$BASELINE"/tests/corpus/*/case.txt
do
  dir=$(dirname "$manifest")
  name=$(sed -n 's/^assembly: *//p' "$manifest" | tr -d '\r')
  inputs+=("$dir/bin/Release/net11.0/${name:-$(basename "$dir").dll}")
done
DOTNET_TieredCompilation=0 dotnet "$M10_TOOL" 11 "${inputs[@]}"
DOTNET_TieredCompilation=0 dotnet artifacts/perf/measure-compiler.dll 11 "${inputs[@]}"
```

各运行环境使用对应的 .NET 11.0.0 主机。在独立 shell 中为每个环境设置 `RID`，arm64 的 dotnet 由 QEMU 用户态和对应根目录启动。比较各次输出的 sha256 字段。

```sh
export DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=1 DOTNET_TieredCompilation=0
export DOTNET_GCHeapHardLimit=40000000 DOTNET_EnableDiagnostics=0
app=tests/conformance/large-app/LargeApp/bin/Release/net11.0/LargeApp.dll
library=tests/conformance/real-library/RealLibrary/bin/Release/net11.0/RealLibrary.dll
dotnet "$app" > "artifacts/$RID-app.txt"
dotnet "$library" > "artifacts/$RID-library.txt"
cmp artifacts/app/coreclr.txt "artifacts/$RID-app.txt"
cmp artifacts/library/coreclr.txt "artifacts/$RID-library.txt"
dotnet artifacts/perf/measure-compiler.dll 3 "$app"
dotnet artifacts/perf/measure-compiler.dll 3 "$library"
```
