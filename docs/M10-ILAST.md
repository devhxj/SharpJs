# M10 · 生产 ILAst 变换与验收

SharpJs 的生产依赖是 ICSharpCode.Decompiler 11.3.0.10298。对照源码为 ILSpy `fd0a28d0fd441f7b0cf4e586c81ec9579238ca4f`。入口 [ILAstPipeline](../src/SharpJs.Compiler/Ir/Decompiler/ILAstPipeline.cs) 从上游工厂创建变换，处理真实的 ILFunction。SharpJs 直接把语句、表达式和调用翻译成带词法作用域的目标计划，再生成 Acornima ESTree。没有解析 C# 文本的阶段。

## 生产选择

[节点与机制矩阵](M9-NODES.md) 以反射检查 100 种指令、145 个机制编号和变换工厂。表中 Nested 表示上游块组，NotInRawPipeline 表示工厂顶层和公开块组不能直接枚举该子变换。实际启用条件见下表。检查模式运行完整变换供诊断、状态机和局部函数分析使用。执行模式 `ilspy-estree-v3` 保留验证过的操作。在常规模式不能证明等价时，从 CIL 单独重读一次保守树，记录拒绝节点和位置。两次均失败会给出诊断并禁止发布产物。

| 工厂变换 | 执行条件与保护对象 |
|---|---|
| SplitVariables、ILInlining、基本控制流简化 | 单个无环且无嵌套控制流的块只需拆分和首轮内联。需要恢复赋值、虚委托或解构时额外运行候选语句组 |
| SwitchDetection、SwitchOnStringTransform | 常规树开启。精确字符串相等绑定、散列冲突处理、比较副作用和键集合均需通过验证，否则保守树保留比较 |
| HighLevelLoopTransform、ReduceNestingTransform、ExpandNestedConditionals | 常规树开启。跨层跳转保留目标身份，退出与清理不能安全归属时使用保守树 |
| PatternMatchingTransform | 常规树开启。类型标签与验证位置对应，模式失败不执行取值或子模式，成功路径才拆箱和绑定。无匹配证明时保留原测试 |
| ConditionDetection、UsingTransform | 条件检测在两种模式保留。常规树可消费同步 using，原 finally、Dispose 和接收者均须能对应。值类型、异步释放和特殊别名仍按显式协议执行 |
| ExpressionTransforms、TransformAssignment、UserDefinedLogicTransform | 仅对含候选操作的块调用。原始 load、算术或用户运算符、窄化、store 按节点身份关联，索引、接收者及旧值按顺序各取一次。短路调用保留真实 op_True 或 op_False，右操作数保持惰性 |
| DeconstructionTransform | 上游类为 internal。仅在含 Deconstruct 调用的块复用工厂的原始 StatementTransform 组。按方法、每个 out 变量和索引核验调用，初始化、调用、转换、写回分别执行。折叠导致防御性副本丢失时保守重读 |
| NullCoalescingTransform | 常规树开启，仅在左值缺失时求右值。其他可选访问要求受保护的接收者与成员边界一致 |
| YieldReturnDecompiler、AsyncAwaitDecompiler | 对导出候选使用完整上游恢复。验证签名、调用或指针逃逸、挂起协议、异常与清理。拒绝时保留原 MoveNext 和状态机 |
| DelegateConstruction、LocalFunctionDecompiler、TransformDisplayClassUsage | 局部函数按上游的函数、声明范围、捕获和委托使用事实，再核对调用图及存储别名。存在逃逸或改写时保留原闭包。普通委托保留缓存和对象身份 |
| DetectCatchWhenConditionBlocks | 保留原过滤器、异常搜索顺序和跨帧 unwind。仅当重写能一一映射过滤器和处理器时才可折叠 |
| DetectPinnedRegions、IntroduceRefReadOnlyModifierOnLocals、IntroduceScopedModifierOnLocals | 不从 C# 修饰符推断 JS 生命周期。托管引用继续由已验证地址与读写协议表示，固定地址和裸指针不作隐式转换 |
| DynamicCallSiteTransform、IntroduceDynamicTypeOnLocals | 不能把 DLR 绑定、调用点缓存或转换等同于 JS 属性查找。只执行已有精确绑定，缺失绑定报告诊断 |
| SwitchOnNullableTransform、NullableLiftingStatementTransform、NullPropagationStatementTransform | 保留真实 HasValue、Value、默认值、提升运算及比较次序。禁用嵌套提升和空传播，避免 false、0、null 合并。NullReference 与 InvalidOperation 异常分别处理 |
| ProxyCallReplacer、FixRemainingIncrements | 转发必须证明私有、无指针、无附加转换和分派。自增需有读写与返回新旧值证据。其余保留原调用或读改写 |
| LdLocaDupInitObjTransform、EarlyExpressionTransforms | 不提前折叠地址、初始化或复制。常规候选语句变换在记录了原位置后执行 |
| RemoveDeadVariableInit | 常规树仅在含 Deconstruct 的方法上运行上游明确赋值分析，关闭 RemoveDeadStores。证明 out 临时变量的初值不可见后，解构匹配器才能正确识别单次写入。异常处理器可以观察到的初值继续保留 |
| CopyPropagation | 初值可能被异常处理器、byref、捕获读取。仅由目标层在检查可达使用点、别名和副作用后消除 |
| AssignVariableNames、IntroduceNativeIntTypeOnLocals | 使用目标层按 PDB、生存范围、导入名、保留字命名。native int 宽度和符号转换取自已验证操作 |
| LockTransform、CachedDelegateInitialization、CachedReadOnlySpanInitialization | 常规块组保留同步原语和缓存存储。锁需要真实 Monitor 绑定，缓存必须维持引用相等和静态初始化时序 |
| 其余工厂内语句子变换 | 仅可能由解构候选上的原语句组触发。禁用数组、对象、集合初始化器及命名实参重排。动态事件、表达式树、索引范围、无约束泛型、插值等若改变了既有调用、转换或操作数证据，保守重读 |

## 验证入口

- [HighLevel.cs](../tests/corpus/high-level/HighLevel.cs) 与 [HighLevelAdoptionTests](../tests/SharpJs.Compiler.Tests/HighLevelAdoptionTests.cs) 同时核验完整源文件、完整 JS、节点访问证据与生产配置。差分用例覆盖空值与零、三值真值表、右臂抛错、虚委托、解构副作用及读改写。
- [真实库对照](../tests/conformance/real-library/README.md) 直接引用已发布程序集，和 [大应用对照](../tests/conformance/large-app/README.md) 分开报告。对照结果以 CoreCLR 实际执行和内嵌 LibNode 执行为准。

## 八项工作的执行证据

1. [反射矩阵](../tests/SharpJs.Compiler.Tests/ILAstNodeMatrixTests.cs) 核对节点全集、机制编号、变换工厂及代码锚点。ILSpy 的 C# AST 后处理提供设计参考，运行时只消费 IL 树。对直接写入现有地址的值类型构造器，保留 ILReader 的存储节点，避免合成一个没有真实分配位置的 newobj。
2. [高层访问器](../src/SharpJs.Compiler/Ir/Decompiler/ILAstHighLevel.cs) 消费 LdVirtDelegate、UserDefinedLogicOperator、MatchInstruction、DeconstructInstruction、DeconstructResultInstruction、NumericCompoundAssign 及 UserDefinedCompoundAssign。短路节点可能只保留条件位置，结合原始方法和左右操作数定位合并调用。多个候选冲突时拒绝重写。
3. [可空值验证](../tests/SharpJs.Compiler.Tests/NullableAdoptionTests.cs) 覆盖三态布尔的九种输入、默认实参与短路求值的差别、数组、装箱、值类型复制和用户运算符副作用。[读写样本](../tests/corpus/ilspy-adoption/M10Cases.cs) 覆盖字段、属性、索引器和 setter 抛错。嵌套间接写入先保存赋值结果，再写回，避免读取无返回值的 JS setter。
4. [原生导出](../tests/SharpJs.Compiler.Tests/StateMachineAdoptionTests.cs) 检查标准 Task.Yield、微任务次序、分支、循环、惰性迭代和提前关闭的嵌套 finally。仅对通过签名、绑定、调用及方法指针检查的独立导出尝试替换。需要同步任务状态的调用保留原协议。显式 MoveNext 的双入口循环区分初始化与恢复路径。M10AsyncFinally(3) 在等待清理后重抛 ArgumentException，下一次读取轨迹为 176。ExceptionDispatchInfo 的直接调用另测空实参和异常对象身份。
   [资源测试](../tests/SharpJs.Compiler.Tests/ResourceAdoptionTests.cs) 核验 UsingInstruction、显式接口实现优先于同名方法、提前返回与枚举器清理。普通数组在索引不可观察且语义等价时可用 for-of。自定义枚举器保留 MoveNext、Current 和 Dispose 的实际调用，ref struct 保留托管地址。
5. [局部函数证明](../src/SharpJs.Compiler/Ir/ILAst/Recovery/MethodUseSites.cs) 使用完整检查树的声明位置、捕获、调用与委托使用信息。验证层再检查每个隐藏帧读写和传递点，只在能证明安全时移除帧。[变量测试](../tests/SharpJs.Compiler.Tests/VariableAdoptionTests.cs) 断言递归、互递归、转发及委托身份。差分另覆盖可变共享捕获和循环内捕获。
6. [验证语义](../tests/SharpJs.Compiler.Tests/VerifiedSemanticsTests.cs) 检查位置、操作、异常区和转移的投影。验证器可用栈深和槽号检查输入，ILAst 访问器与目标表达式无需读取验证栈。ILSpy 自身的 StackSlot 临时变量由目标层根据使用点和单次求值要求消解。
7. [会话复用](../tests/SharpJs.Compiler.Tests/SessionReuseTests.cs) 核验相同映像的类型系统复用、跨程序集隔离、变换计划顺序以及取消和失败后的新树。按程序集缓存 TypeDef 和 TypeRef，TypeSpec 仍按泛型实参解码。目标层仅消除可以证明不改变地址、写入及求值顺序的临时副本。
8. 全解对语料中每个方法断言常规执行配置，逐场景对照 CoreCLR 与 JS。差分运行器的异步入口使用独占任务调度器，调用方在调度器外等待，保证 Task.Yield 不会在线程池另一线程上抢在当前同步部分之前执行。四个并发独立运行器复验每组 41 个异步与委托场景，OrderTrace 均为 12345。

## 2026-12-24 集中验证

环境为 .NET SDK 11.0.100、CoreCLR 11.0.0、Acornima 1.9.5、LibNode 26.3.28、ildasm 11.0.1。ILSpy 包与上游提交见本文首段。

| 检查 | 结果 |
|---|---|
| Release 与 MTP | 非增量重建 0 警告、0 错误。定向 246/246，全解 3459/3459，其中编译器 3445，分析器 14，零跳过 |
| 覆盖率 | 编译器 3445 项再次通过。行 98.00%，分支 95.66%，两项均超过 95% 门槛 |
| 完整源码 golden | [普通结构](../tests/corpus/readable-structures/golden/)、[异步](../tests/corpus/async-delegates-generics/golden/)、[高层语义](../tests/corpus/high-level/golden/) 各两份完整模块，核对业务模块与 types.mjs |
| 两种差分 | 每种 21 组 2893 个场景，返回值、异常、模块图、声明、重编译字节一致。另测本地压力大图 16 个场景，未计入常规语料 |
| 生成质量 | 77 个 ES2022 模块 749745 字节，75 份地图配对，移除映射尾注后 JS 字节一致。0 栈槽声明、0 分派，直接 Clone 194 处，EnsureNotNull 207 处 |
| 方法报告 | 1673 个方法体均为 ilspy-estree-v3，56 种节点，0 引擎警告、0 保守重读、0 结构回退。1051 个求值快照，26 个标签，最大深度 3。相同输入的两次 JSONL 完全一致。不同语料中重复编译的支持方法分别计数 |
| IL 双对照 | SyntaxCases 通过。21 个语料入口 DLL 加大应用、真实库包装 DLL 共 23 个程序集，1198 个方法、21035 条指令、170 个异常区域。零差异、零未核对 |
| 消费端 | 本地临时启用 IsPackable，分别打包 Web、Runtime、Bindings.Core、Compiler。新 NuGet 缓存中的独立消费项目对 HighLevel.dll 翻译 51 个方法，输出 4 个文件，与 Release CLI 的文件名和内容一致。没有发布包 |

### 同输入成本

同一台 Linux x64 主机关闭分层编译，每个进程预热两轮、计时 11 轮。采用当前线程分配中位数和进程峰值工作集。前两行使用本地留存的同一批 20 组 DLL，最后一行使用本轮 21 组输入。

| 编译器与负载 | 首轮 ms | 热中位 ms | 热范围 ms | 分配 B | 峰值工作集 B | JS 字节 |
|---|---:|---:|---:|---:|---:|---:|
| M9 固定输入 | 2870.320 | 609.406 | 593.040–676.355 | 482842112 | 132825088 | 690364 |
| M10 固定输入 | 2981.534 | 629.994 | 608.329–672.894 | 469394720 | 135495680 | 689684 |
| M10 当前语料 | 1896.593 | 681.359 | 651.253–712.313 | 496927216 | 136290304 | 749745 |

固定输入 JS 减少 680 字节，线程分配减少 13447392 字节（2.79%）。热中位耗时增加 20.588 ms（3.38%），范围重叠。峰值工作集增加 2670592 字节。当前语料在同一进程中先测 greetings，首轮耗时含已预热的组件。此轮未证实整体提速。

### 大应用、真实库与跨平台

[大应用](../tests/conformance/large-app/README.md) 为 ILSpy 算法移植，翻译 90 个方法体，六组结果全部匹配。输出 4 个 JS 模块共 82772 字节。[真实库](../tests/conformance/real-library/README.md) 从未改写的 ICSharpCode.Decompiler 包编译 Interval、LongInterval 与 NewLine，共 19 个第三方方法，含包装和支持函数共 32 个方法体。4 个 JS 模块共 24389 字节。CoreCLR 与两轮 LibNode 均返回 -5598256585733875174。

Linux x64 glibc、x64 musl 和 QEMU 用户态 arm64 glibc 使用相同输入。三者的 CoreCLR 输出、重新编译的文件名和内容逐字节一致。每个环境均解析 ES2022 并复编，按路径、内容交替以 NUL 分隔后计算 UTF-8 SHA-256。

| 负载 | 输入 DLL 摘要 | 输出摘要 |
|---|---|---|
| LargeApp | `091B4E0BEE06DBC14905BF118EAEBC9C3EAF7A8871724E6E971C8E96B8FE386C` | `B7E8B533F9B10A77A7BEC166C3EF7B5A60EF716A81E4A5651D555A09D107ECDF` |
| RealLibrary | `9833A2E0C5C97D4B9E131318875F674B738DBE692F2EC372C18E3C57EF9A07A9` | `475CA499DC89E2D9630E89B75EF963046EA345347037681355508B155372BFD2` |

LibNode 仅在本机 x64 glibc 上执行。未测其他系统、ARM 实机或远端 CI。真实库验证只涵盖选定 API 的可达闭包。矩阵登记的 100 种节点含拒绝、间接消费和仅导出路径。Monitor、DLR 动态调用等缺失绑定仍显式拒绝。

## 复现

在已还原的仓库根目录用 Bash 执行。历史编译器、固定输入、临时大图及跨平台运行时不随仓库分发。

```sh
D=$(mktemp -d)
dotnet build SharpJs.slnx -c Release --no-restore --no-incremental
dotnet test --project tests/SharpJs.Compiler.Tests/SharpJs.Compiler.Tests.csproj -c Release --no-build \
  --filter-class '*Structured*' --filter-class '*Adoption*' --filter-class '*NativeExceptionTests' \
  --filter-class '*SourceMapTests' --filter-class '*ILAst*' --filter-class '*SessionReuseTests' \
  --filter-class '*TargetTransformTests' --filter-class '*VerifiedSemanticsTests'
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
real="$PWD/tests/conformance/real-library/RealLibrary/bin/Release/net11.0/RealLibrary.dll"
dotnet run --project tests/conformance/il-reader/IlReaderConformance -c Release --no-build -- \
  --ildasm="$ILDASM" "${inputs[@]}" "$app" "$real"
dotnet run --project tests/conformance/large-app/Compare -c Release --no-build -- run --no-build --rounds 3 --out "$D/app"
dotnet run --project tests/conformance/real-library/RealLibraryCompare -c Release --no-build -- run --no-build --rounds 3 --out "$D/real"
dotnet publish scripts/csharp/measure-compiler.cs -c Release -p:PublishAot=false --no-self-contained \
  -p:UseAppHost=false -p:NuGetAudit=false -o "$D/perf"
DOTNET_TieredCompilation=0 dotnet "$D/perf/measure-compiler.dll" 11
```

在各目标运行环境上使用对应的 dotnet 宿主和同一批文件。以下命令复核两份 CoreCLR 输出和每组编译产物摘要。固定输入对比可在轮数后依次传入相同 DLL 路径。

```sh
export DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=1 DOTNET_TieredCompilation=0
export DOTNET_GCHeapHardLimit=40000000 DOTNET_EnableDiagnostics=0
dotnet "$app" > "$D/platform-app.txt"
dotnet "$real" > "$D/platform-real.txt"
cmp "$D/app/coreclr.txt" "$D/platform-app.txt"
cmp "$D/real/coreclr.txt" "$D/platform-real.txt"
dotnet "$D/perf/measure-compiler.dll" 3 "$app"
dotnet "$D/perf/measure-compiler.dll" 3 "$real"
```
