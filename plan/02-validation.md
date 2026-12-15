# 计划 02 · C# 行为、证明与内存验证

## 1. 已运行的检查

2026-12-15 初始基线在 Linux x64 上使用 .NET SDK `11.0.100`、运行时 `11.0.0`、C# 15 和 Lean `4.8.0`（`df668f00e6c0`）完成全部 54 条旧定理核验；随后在 Windows x64 + .NET SDK `11.0.100`、Roslyn `5.12.0` 上完成[计划 12](12-sparse-loops.md)与[计划 13](13-instances-and-values.md)扩展并实测通过全部 C#、Roslyn 与释放记录检查，新增 12 条 Lean 定理（总计 66 条）已写入 `.lean` 与 [Verify.cs](checks/Verify.cs)，待在具备 Lean `4.8.0` 的验证机复跑全量内核检查。行为对照和 Lean 证明无第三方包依赖。首次运行需要还原 Roslyn、MSBuild 和旧目标框架引用包。统一入口按顺序查找环境变量 `LEAN` 指定的可执行文件、用户数据目录下的 `disguiser/lean-4.8.0/bin/lean` 和命令搜索路径中的 `lean`。单步命令使用搜索路径中的 `lean`。

从仓库根目录执行[统一验证入口](checks/Verify.cs)。它依次运行构建、语法清单、行为对照、对象图、合成释放记录和全部证明检查。任何子命令失败或定理缺少无公理报告都会返回非零退出码。Lean 编译产物只在临时目录保留。

```sh
dotnet run --file plan/checks/Verify.cs -c Release
```

以下是行为对照与证明的单步命令。

```sh
dotnet --version
dotnet build plan/checks/ModelCheck.cs --configuration Release
dotnet run --file plan/checks/ModelCheck.cs --configuration Release --no-build
lean --version
proof_dir=$(mktemp -d)
lean --root=plan/checks -o "$proof_dir/HeapCut.olean" plan/checks/HeapCut.lean
lean --root=plan/checks -o "$proof_dir/PointsTo.olean" plan/checks/PointsTo.lean
LEAN_PATH="$proof_dir" lean plan/checks/CallSummary.lean
LEAN_PATH="$proof_dir" lean --root=plan/checks -o "$proof_dir/Cleanup.olean" plan/checks/Cleanup.lean
lean --root=plan/checks -o "$proof_dir/Filter.olean" plan/checks/Filter.lean
LEAN_PATH="$proof_dir" lean --root=plan/checks -o "$proof_dir/Rethrow.olean" plan/checks/Rethrow.lean
LEAN_PATH="$proof_dir" lean --root=plan/checks -o "$proof_dir/Implicit.olean" plan/checks/Implicit.lean
LEAN_PATH="$proof_dir" lean --root=plan/checks -o "$proof_dir/Resume.olean" plan/checks/Resume.lean
LEAN_PATH="$proof_dir" lean plan/checks/Instance.lean
```

### 1.1 C# 对照与有限图穷举

[ModelCheck.cs](checks/ModelCheck.cs) 完成构建并正常退出。出现行为差异、误删、可达集变化或最大集合不一致时会抛出异常。本次输出如下。

```text
C# PASS: Run=42 x 10000, static, closure, ref, finally
C# PASS: call context, captured variable, branches, loops, input aliases
C# PASS: ordered calls, named arguments, static exchange, loop calls
C# PASS: same and distinct arguments, intermediate read, receiver, captured slots
C# PASS: saved return, cleanup order, interrupted assignment, replacement exception
C# PASS: filters before cleanup, original exception, fallback, restart
C# PASS: bound exception, rebind, rethrow, nested catch, filter, cleanup, capture
C# PASS: null access order, cast identity, filter faults, summary effects, suspended frames
C# PASS: resume paths, filters, saved operand, back edge, temporary cycles, window, growth, sparse/early/fault
C# PASS: reference-free values, user constructors, ctor faults, properties, receiver order, instance aliases
Graphs=65536, triples=16777216, cuts=1540096
Conservative rejections=1024000, counting retentions=213921
```

- [目标文档 §2.2](../GOAL.md) 的 `Run()` 每次都通过身份检查并返回 `42`。静态字段与委托读到同一对象。清空字段后委托仍能读到更新。改写局部变量后 `ref` 仍指向旧字段，`finally` 中的修改对待返回实例可见。
- [调用样例](checks/GraphCases/SummaryCases.cs)验证具名实参的求值顺序、覆盖前后的读取、两个调用点的捕获位置及同一实参重复传入的行为。循环分别执行 1、2、3 和 1000 轮。`RepeatReader` 在 .NET 可运行，静态分析暂时拒绝。
- [清理样例](checks/GraphCases/CleanupCases.cs)验证返回值暂存、内外层清理顺序、异常中断赋值和清理抛出新异常。`FilterCase` 的过滤器读到清理前的哨兵，处理程序读到清理后值为 42 的对象。[过滤器实验](06-exception-search.md)已用静态分析对照这两个观察点。
- [重新抛出样例](checks/GraphCases/RethrowCases.cs)验证同类型不同对象、跨帧过滤器、嵌套捕获、清理期间的辅助调用和闭包逃逸。`Repeat` 分别运行 1、2、3 和 1000 轮。`FailedCast` 的 `as` 结果为空，抛出该值触发 `NullReferenceException`。`CheckedCast` 在转换处触发 `InvalidCastException`，静态分析分别报告 `#null` 与 `#cast` 路径。
- [隐式异常样例](checks/GraphCases/ImplicitCases.cs)在 Debug 和 Release 下验证了字段读写顺序、初始化器、强制转换、过滤器失败及调用者恢复后的对象身份。通过静态字段和返回值核对调用效果，跨帧根另由[图断言](checks/GraphProbe/ImplicitChecks.cs)检查。
- [恢复路径样例](checks/GraphCases/ResumeCases.cs)检查连续调用、过滤器选择、赋值中断和操作数暂存。循环运行 0、1、2、3、10、100、1000 轮，核对累加值、清理次数、链中各对象的身份、字段和链尾，并进一步验证跳过分配（`SparseWindow`）、提前返回（`EarlyWindow`）、分配后抛错（`FaultWindow`）与循环内捕获恢复（`RecoverWindow`）。
- [实例与值域样例](checks/GraphCases/InstanceCases.cs)在 Debug 和 Release 下核对无引用值与结构体标量计算、自定义构造器与自动/自定义属性、构造中途失败时的旧目标与静态写入保留、实参先于空接收者检查、暂停接收者保留以及接收者与实参同一变量别名覆盖。
- 枚举 4 个有标号节点上的所有有向图，允许自环。每张图配 16 个根集合及 16 个删除集合。16,777,216 个三元组中有 1,540,096 个满足删除条件，含空集。逐一从根重算可达集，未发现误删。每个图和根组合下，所有合格集合的并集恰为不可达集。
- 另有 1,024,000 个三元组只删不可达对象，却有来自保留对象的入边，因此整批删除规则拒绝了这些候选。允许更换候选。对 1,048,576 个图和根组合模拟反复删除零入度非根节点，213,921 个组合仍保留不可达对象。这些数字只描述穷举空间，不能估计实际项目通过率。

### 1.2 Lean 内核检查

[HeapCut.lean](checks/HeapCut.lean) 针对单次释放前后的图。假设节点表示已分配标识，根与强边在删除期间固定，删除保留原根并将边限制在剩余节点之间。抽象推论另要求覆盖所有具体根和强边。六条定理均通过检查，`#print axioms` 报告均无公理依赖。

| 定理 | 检查的性质 |
|---|---|
| `cutSafe` | 合格集合不含根可达对象 |
| `deadFixed` | 不可达集满足前驱条件的不动点方程 |
| `greatest` | 不可达集本身合格，且包含每个合格集合 |
| `retainedEdges` | 所有保留对象的出边保持不变 |
| `reachAfterDelete` | 整批删除前后的可达性逐点等价 |
| `concreteCut` | 抽象集合合格时，具体对象的完整原像也合格 |

[PointsTo.lean](checks/PointsTo.lean) 另有五条定理通过检查，均无公理依赖。假设单线程、写入成功、写入前的指向关系覆盖具体引用，且目标与右值没有漏报。

| 定理 | 检查的性质 |
|---|---|
| `weakCovers` | 保留旧边并加入可能的新边维持覆盖 |
| `strongCovers` | 确定位置且原像唯一时，替换旧边维持覆盖 |
| `summaryCounterexample` | 两个具体位置合并为一个后，强更新可以漏边 |
| `joinCovers` | 取并保留原有覆盖 |
| `renameCovers` | 对位置和目标同时取映像可保持覆盖 |

[CallSummary.lean](checks/CallSummary.lean) 导入上一步在临时目录中生成的 `PointsTo.olean`。新增六条定理均无公理依赖。顺序组合假设分类在该段内固定，每一步的具体位置都已正确绑定。相邻覆写还要求两次写入均完成，第二个值已确定，期间无可观察的读取。

| 定理 | 检查的性质 |
|---|---|
| `updateCovers` | 在强弱更新各自的前提下覆盖成功的写入 |
| `replayCovers` | 顺序执行任意有限串已绑定的位置复制仍覆盖具体关系 |
| `sameSource` | 在不变的环境中读取同一变量，取得同一个字段位置 |
| `overwriteCovers` | 两次写同一位置，只用末次写入更新原始抽象堆仍能覆盖最终状态 |
| `equalKeysInsufficient` | 仅凭相同抽象键忽略一次写入会漏掉实际引用 |
| `orderMatters` | 在同一位置先存后清与先清后存的结果不同 |

[Cleanup.lean](checks/Cleanup.lean) 导入 `HeapCut.olean`。假设控制转移包含所有可能的读取和保留旧值的路径，固定根与活跃位置中的引用均有抽象表示。清理轨迹只讨论正常完成和新异常，不含过滤器和捕获处理程序。

| 定理 | 检查的性质 |
|---|---|
| `liveLeast` | 沿有限路径可读的位置构成反向包含关系的最小解 |
| `missingFailure` | 漏掉异常边会使满足错误方程的结果丢失活跃位置 |
| `cleanupCut` | 固定根、活跃位置与堆边均被覆盖时，抽象删除条件可传递到具体图 |
| `lostReturn` | 忽略暂存返回值可能使错误的删除通过检查 |
| `normalCleanup` | 任意有限次正常清理保留原来的退出原因与暂存值 |
| `replacement` | 最后一个清理块抛出的异常取代此前的退出原因 |

[Filter.lean](checks/Filter.lean) 假设候选按顺序排列、类型匹配正确，过滤器转移覆盖具体堆与判定结果。四条定理分别检查首个接受者、过滤器异常后的效果保留、抽象搜索覆盖与提前展开的反例。详细推导见[计划 06](06-exception-search.md)。

[Rethrow.lean](checks/Rethrow.lean) 导入 `Cleanup.olean`、`Filter.olean`。假设捕获位置按帧与处理程序分开，指向集合、非空保证和类型标签有效。搜索的覆盖前提沿用 [Filter.lean](checks/Filter.lean)。[计划 09](09-rethrow.md)给出可复现的清理入口反例。

| 定理 | 检查的性质 |
|---|---|
| `originalSurvives` | 有限次写入其他位置保留原异常 |
| `localCanDiffer` | 把异常变量改为另一个对象后，它与原异常不同 |
| `liveOriginal` | 存在保留原值直至读取的路径，且活跃解闭合、活跃根被覆盖时，删除集合不能包含原异常 |
| `dispatchCovered` | 动态类型标签准确、候选有序且子句效果被覆盖时，逐对象搜索覆盖具体结果 |
| `narrowCovered` | 按刚读取的具体值收窄唯一来源位置，其他位置保持不变，仍覆盖该分支 |
| `asCovered` | 兼容性判定准确时，筛选对象并更新非空保证覆盖 `as` 结果 |
| `nullableCovered` | 保留可能的非空对象与空值触发的运行时异常，覆盖实际抛出对象 |
| `nonemptyInsufficient` | 有指向边的抽象状态仍可能覆盖空值，忽略该路径会漏报 |

[Implicit.lean](checks/Implicit.lean) 导入 `Rethrow.olean`。假设输入引用被覆盖，类型判定准确，接收者已求值并保存，右侧以正常或异常结果交出已完成写入的堆。跨帧证明还要求暂停帧登记的位置覆盖后续需要的引用。

| 定理 | 检查的性质 |
|---|---|
| `joinCovered` | 目标取并、非空保证取交，覆盖任一输入的引用 |
| `castCovered` | 强制转换保留兼容值和空值，失败分支覆盖不兼容的来源对象 |
| `receiverCovered` | 右侧正常完成后，空接收者异常与非空写回两条路径覆盖具体结果 |
| `rhsFailure` | 右侧抛错时保留其堆和异常，左侧写回不再发生 |
| `orderMatters` | 空接收者且右侧会改写堆时，普通赋值和复合赋值的异常状态不同 |
| `stackCut` | 当前根、各暂停帧所需位置和强边均被覆盖时，抽象删除条件传递到具体图 |
| `lostCaller` | 忽略暂停调用者可以让仍有根的自环通过删除条件 |

[Resume.lean](checks/Resume.lean) 导入 `Implicit.olean`。按恢复路径证明时，要求具体读取和保留旧值的边被覆盖。空间证明另假定每轮新建一个独立自环、各轮按实际分配事件更新固定宽度窗口，初始化对象单独计数。详细条件、七组故障注入及稀疏/提前/抛错循环证明见[计划 11](11-resume.md)和[计划 12](12-sparse-loops.md)。

| 定理 | 检查的性质 |
|---|---|
| `readsCovered`、`intersectWrites` | 闭合的抽象活跃解覆盖具体读取路径，合并边只用共同完成的写入消去旧值 |
| `resumeCut` | 已登记暂停位置、固定根、活跃引用及边均被覆盖时，抽象删除条件传递到具体图 |
| `missingBackEdge`、`missingReceiver` | 漏掉循环回边或待写回接收者会丢失必要引用 |
| `windowCut`、`prefixBound`、`peakBound` | 只有自环且根在窗口内时可删除窗口外实例，按轮截取前缀得到对象字节上界 |
| `pairWindow`、`pairBatch` | 两轮后保留最近两个标识，此后每次恰好淘汰两轮前的标识 |
| `chainReach`、`noChainCut` | 从静态头沿链可达所有历史节点，合法批次不能包含其中任何一个 |
| `skipPreserves`、`sparseEquiv` | 跳过分配不推进窗口，压缩后的动作序列与原序列产生一致窗口（待 Lean 主机检查） |
| `stepBound`、`scheduleBound` | 含 `skip`、`commit`、`abort` 的任意动作序列保持窗口长度有界（待 Lean 主机检查） |
| `bogusSkipEvicts`、`abortCut` | 跳过轮次推进槽违反 `Cut`，异常未提交实例与窗口外旧自环可合并删除（待 Lean 主机检查） |

[Instance.lean](checks/Instance.lean) 导入 `Implicit.olean` 与 `CallSummary.olean`，包含 6 条待 Lean `4.8.0` 主机复验的无公理规范定理（详见[计划 13](13-instances-and-values.md)）。

| 定理 | 检查的性质 |
|---|---|
| `scalarWritePreserves` | 无引用值写入维持既有指向覆盖不变量 |
| `carrierStructUnsafe` | 忽略含引用结构体中的对象引用会违反 `Cut` |
| `argFaultWins`、`nullReceiverKeepsArgEffects` | 实参异常先于空接收者检查，空接收者异常保留实参副作用 |
| `abortedInstanceCut`、`sameReceiverOverwrite` | 未逃逸的失败半成品实例可单独删，同一变量的 `this` 与实参支持相邻覆写 |

[Verify.cs](checks/Verify.cs) 共登记 **66** 条定理（其中 54 条已在 Lean `4.8.0` 通过且 `#print axioms` 无公理依赖，12 条新定理已完成源码及 `#print axioms` 编写并待 Lean 主机运行复核）。它们未证明 Roslyn 分析产生的前提总成立，也未证明 C# 根提取、完整循环变换、调用栈、分配器或程序等价。.NET 对照使用托管运行时，原生对象数、字节数和 G1 均未测。

### 1.3 Roslyn 对象图实验

[GraphProbe](checks/GraphProbe/GraphProbe.csproj) 使用 NuGet 的 Roslyn Workspaces `5.12.0` 与 Microsoft.Build.Locator `1.11.2`。首次构建需能还原这些包。输入为单目标、已还原的可信 C# 项目，使用 Release 配置。项目评估和源生成器可能执行代码。

```sh
dotnet build plan/checks/GraphCases --configuration Release
dotnet build plan/checks/GraphProbe --configuration Release
dotnet run --project plan/checks/GraphProbe --configuration Release --no-build -- plan/checks/GraphCases/GraphCases.csproj --check
```

[回归检查](checks/GraphProbe/Checks.cs)核对具体根、边和候选。以下摘录省略了[逐项空间统计](11-resume.md)。

```text
Cleanup PASS: pending return, exception prefix, nested finally, edge liveness
Filter PASS: accept, reject, throw, unknown, mismatch, replacement
Rethrow PASS: identity, writable local, filter, unwind, type split, null, as, capture, loop
Implicit PASS: access order, checked cast, filters, summary prefixes, suspended roots
Resume PASS: PendingStore roots=6->3, split exits and handlers, filter reads, loops
Instance PASS: reference-free structs, constructors, partial ctor faults, properties, receiver order and alias refinement
Pair PASS: older cycles eligible in Temporary, Window and sparse/early/fault variants, growing and in-loop recovery retained
Space PASS: 108 synthetic traces, 36 fixed-slot schedules matched every batch
CrossedPaths candidates: exits=2,2 joined=0
DetachChain candidates: site=0 recency=1
MixedAliases: built=1 applied=2 expanded=0
PASS: 116 graph cases, 8 expected diagnostics
Ordered vs inline: 348 identical graphs, 24 identical diagnostics
Alias refinement: 12 improved graphs, 336 unchanged
```

以下命令分别查看默认图、按分配点合并的基线和预期拒绝。前两条退出码为 0，第三条为 1。装载或 C# 编译错误使用退出码 2。

```sh
dotnet run --project plan/checks/GraphProbe -c Release --no-build -- plan/checks/GraphCases/GraphCases.csproj CycleCase.Run EscapeCase.Save GraphCases.ReturnReader GraphCases.DetachChain
dotnet run --project plan/checks/GraphProbe -c Release --no-build -- plan/checks/GraphCases/GraphCases.csproj --site GraphCases.DetachChain
dotnet run --project plan/checks/GraphProbe -c Release --no-build -- plan/checks/GraphCases/GraphCases.csproj EscapeCase.ChangeAndClear GraphCases.UnknownCall ImplicitCases.UnknownCast
```

原先拒绝的 `GraphCases.PendingReturn`、`FilterCases.Bound`、`FilterCases.Rethrow` 与 `RethrowCases.CheckedCast` 已能生成对象图。106 个图用例中包含只有异常出口的方法。[计划 05](05-cleanup.md)和[计划 09](09-rethrow.md)分别记录了漏掉异常边上的旧值和漏记原异常读取的反例。[计划 10](10-implicit-exceptions.md)另验证了过早检查接收者和遗漏暂停帧根的后果。

另用工具自身的项目测试，以下三个入口均报告拒绝，退出码为 1。第一项缺少调用者提供的委托参数信息，后两项涉及尚未建模的多维/集合成员初始化与存储。它们单独记录，不计入上述回归样例。

```sh
dotnet run --project plan/checks/GraphProbe -c Release --no-build -- plan/checks/GraphProbe/GraphProbe.csproj GraphProbe.Checks.Run GraphProbe.Analysis.Analyze GraphProbe.Heap.Join
```

实验中直接编译带 `#:` 指令的文件触发 CS9298，现由[样例项目](checks/GraphCases/GraphCases.csproj)与单文件程序共用源码。MSBL001 提示 MSBuild 运行程序集冲突，已将对应运行资产排除并由 SDK 加载。初版把左侧位置临时值当成普通值，无法分析 `ReplaceCapture` 与 `ReadBeforeClear`。现已对单一定义的局部或字段位置恢复写回目标。适用条件见[计划 03](03-points-to.md)，调用模式与精度对照见[计划 04](04-call-summaries.md)。

### 1.4 语言覆盖与释放记录

[语法验证](07-csharp15.md)逐项对照 576 个语法种类、189 个非预览特性和 7 组版本差异。另有 904 个子节点属性在正向项目出现，40 个探测片段报告预期的编译错误。主项目构建并运行通过，旧框架项目在其中被调用。对独立的语法样例调查了 88 个方法声明，其中 15 个可生成图（包括无引用值域与无外部参数边界方法），73 个有待补齐拒绝诊断。这一调查与 116 个图回归用例分开统计。

[释放记录检查器](08-native-traces.md)对合成输入模拟 10、100、1000 轮集合更新，并核实 11 个错误输入按预期被拒绝。[空间实验](checks/GraphProbe/SpaceChecks.cs)另外对六种分配循环工作负载、三种分配模式和六种轮数共 108 组记录逐批检查（36 组固定槽调度完全匹配，另有跳过/抛错误推进反例）。真实程序的分配器行为、原生依赖和 G1 仍未验收。

## 2. 待验证矩阵

| 场景 | 必查行为 | 原型失败条件 |
|---|---|---|
| 工厂返回两节点环、多个别名 | 修改经所有别名可见，最后一条路径消失后能整组回收 | 在工厂出口提前释放或长期滞留 |
| 静态字段覆盖、闭包改写、事件退订 | 每次只移除实际被覆盖的路径 | 未处理其他委托或错误保留旧捕获值 |
| 分支、循环、同一分配点产生多次实例 | 区分首轮逃逸和后续短命实例 | 将分配点当作单个实例 |
| 构造失败、异常过滤器、提前返回、`using` | 异常、`finally` 与 `Dispose` 的顺序和次数同 .NET | 清理遗漏、重复或新增用户可见调用 |
| 长期集合增删与清空 | 分别跟踪对象、容器容量和分配器缓存 | 有效数据规模不变，死对象持续累积 |
| 异步挂起、并发、弱引用、终结器、GC API | 单列未支持语义与诊断位置 | 未验证即生成代码或静默改义 |

## 3. 原生内存与兼容性门槛

1. 在原生程序记录分配标识、批次、字节数与释放位置。用离线检查器结合独立的根与边记录重算可达性。任何释放后访问、重复释放或丢失活对象均失败。
2. 对无逃逸自环，要求每次返回后该调用的未释放节点数为零。对静态字段变体，直到最后一条路径消失前均须保留实例。此后记录距离实际释放的步数。
3. 在固定容量的长寿命集合中，每轮插入并清空 `N` 个节点，固定 `N` 比较 `M = 10、100、1000` 轮，再扩大 `N`。分别记录不可达未释放字节、可复用空间、分配器保留量及进程峰值。要求给出与 `M` 无关的滞留上界。曲线只能用于发现反例。
4. 固定样本、许可证、版本、输入和依赖闭包。分别报告原样通过、需要契约、需要改写、明确拒绝与未验证。保留失败路径及修正记录。行为、内存安全和 G1 各自验收。

## 4. 性能阶段

单线程正确性通过后，分别测量项目装载、分析、证明检查、生成与链接。对同一输入区分冷启动、全量和增量构建。只对实测瓶颈评估并行与 GPU，逐项比对分析结果和产物行为。
