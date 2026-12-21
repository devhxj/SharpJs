# Disguiser 路线图

配合 [GOAL.md](GOAL.md)（v0.5）使用：本文件汇总全部里程碑、验收标准、当前实测状态与复现命令，替代原先拆分的 14 份 `plan/` 文档。

## 里程碑总览

| 阶段 | 状态 | 目标 | 核心验收 |
| --- | --- | --- | --- |
| **M0** | **已完成** | S.R.M 元数据层 + 自写 IL reader + 根扫描 + 可达性闭包 | 双 oracle（`ildasm` + `ILSpy`）0 差异；`--framework` 闭包无泛型泄漏且确定性一致；CoreCLR 参考腿跑通 |
| **M1** | **已完成** | 类型化栈槽 IR + 显式 CFG → ES2022 `.js`/`.d.ts` 发射；打通单模块（`Greetings`）+ 跨模块写降级（`TwoModules`） | CoreCLR vs Node 二方差分绿（退出码 `0`）；模块图同构；`.d.ts` 一致；重跑逐字节一致 |
| **M2** | **已完成** | 数值全量（`i32`/`i64` `BigInt.asIntN(64)`/`nint` 64 位/`f32`/ovf/unsigned/`conv.*`）+ `struct` 全量 clone 与 `byref` 两级降级 + 装箱 `{ $type, value }` + 最小 RTA/`constrained.`/非模块 `.cctor` + 内部类（ES2022）+ 属性导出（`get_Prop`/`set_Prop`）+ 同步循环 TDZ 警告（`DSG0012`） | 数值与 struct 定向向量 + fuzz 二方差分绿 |
| **M3** | **已完成** | 异常区域结构化（两遍 ECMA-335 状态机）+ `filter` + `fault` + `rethrow` + `leave` + `InnerException → Error.cause` | 异常语料 27 步 + `fault`/ES2022 `Error.cause` 单测 + `GraphCases` 异常方法降级全绿 |
| **M4** | **已完成** | `async` 状态机（`Promise` builder）+ 委托（静态/实例/虚/捕获/多播/null 检查）+ 泛型单态化 + TLA×循环编译期诊断（`DSG0013`） | 27 步 `async`/委托/泛型差分 + `DSG0013` 硬规则/阻塞式调用 `DSG0009` 单测全绿 |
| **M5** | **已完成** | 高频 BCL 绑定活表（41 项：`String`/`Math`/`List<T>`/`Dictionary<K,V>`/`StringComparer`/`Enumerable`）+ 逐 API 差分硬规则 + `[JSImport]`/未映射响亮失败 + `Disguiser.targets` MSBuild 增量任务 | 59 步 `bcl-bindings` 差分 + 43 步 `extensions` 差分 + 两条 CI 硬规则 + 真实 `dotnet build` 增量跳过全绿 |

> **移出主干的内容**（详见 GOAL §2）：Lean 4 形式化验证、Jazor-Roslyn 差分腿、完整 SSA/phi、标量化/`import()` 分割/双 word 逃逸分析、`dynamic`/表达式树 `Compile()`/任意成员反射。

## 当前各阶段明细

### M0：元数据层、IL reader、根扫描与可达性（已完成）

- **已落地组件**：
  - `src/Disguiser.Cil/Metadata/`：`AssemblySet`、`LoadedAssembly`、`TypeInfo`、`TypeNameFormatter`、`AttributeDecoder`、`TokenResolver`、`Naming`
  - `src/Disguiser.Cil/Il/`：`IlReader`、`OpCodeTable`、`IlFormatter`
  - `src/Disguiser.Cil/Modules/ModuleScanner.cs`（诊断 `DSG0001`–`DSG0007`）
  - `src/Disguiser.Cil/Reachability/ReachabilityAnalyzer.cs`（已修复非泛型被调用者类型实参误传、`MethodSpec` 双上下文混用、以及嵌套泛型 `EnclosingTypeArgs` 重复累加三个边界 bug）
  - `src/Disguiser.Cil.Cli/`：`disguiser il` / `scan`（流式输出）
  - `tests/Disguiser.Cil.Tests/`：`xUnit v3` 回归测试套件（16 用例，覆盖 `ModuleScanner` `DSG0001`–`DSG0003`/`DSG0006`/`DSG0007`、`AttributeDecoder` 惰性过滤、`ReachabilityAnalyzer` 泛型双上下文/嵌套泛型/数组 `TypeSpec`/签名 `DSG0004`、`AssemblySet` 嵌套查找失败清空输出）
  - `tests/conformance/il-reader/IlReaderConformance/`：`ildasm` + `ICSharpCode.Decompiler` 11.2.0.10050 双 oracle
  - `tests/differential/Differential/`：二方差分运行器（当前已实现 CoreCLR 参考腿与逐行比对；Disguiser Node 腿待 M1 接入）
- **实测结果**（2026-12-21 P0/P1 修复与回归测试落地后复验，.NET SDK `11.0.100`，Release 10 项目 0 警告 0 错误）：
  - `dotnet test Disguiser.slnx -c Release --no-build`：16 通过 / 0 失败 / 0 跳过（342 ms）。
  - `IlReaderConformance`（5 个 DLL）：596 方法、8838 指令、112 异常区域，`ildasm` 与 `ILSpy` 均 0 差异 0 未核对（此前亦经短分支目标偏移 1 字节的变异测试验证两条腿均报出 195 处差异后还原）。
  - `Greetings.dll --framework --verbose`（含 flag 前置调用检查）：4054 方法（2466 泛型实例化、95175 指令、554 字符串）、706 字段、308 类型、437 外部引用（全为 `extern`，0 条 `open-generic`，0 处 `!n`/`!!n` 泄漏）、0 诊断；两次运行 SHA256 一致（`EEB531918B31695953E88C2A0B153EA90F443B05FEF6F54A574B00F9FCF8088A`）。
  - `TwoModules.dll --framework --verbose`（含 flag 前置调用检查）：1 条跨模块边、1 条 `DSG0007` 警告；两次运行 SHA256 一致（`292EC9C36C4FAA0546EC2CD8E331F7CC51740CC700C583EBFFA8CBD7E597A623`）。
  - `Differential run --no-build`：CoreCLR 腿通过（`greetings` 3 条、`two-modules` 9 条），报告 `coreclr=ok disguiser=MISSING status=INCOMPLETE`，退出码 `2`。

### M1：最小端到端闭环（已完成）

- **已落地组件**：
  - `src/Disguiser.Cil/Bindings/BindingTable.cs`：最小绑定表（`String.Concat(string, string)` → `runtime.mjs` `String_Concat2`，命中即停止追踪 CoreLib IL）。
  - `src/Disguiser.Cil/Emit/`：`JsNaming.cs`（保留字/前缀/非法字符转义与相对路径计算）、`MarshallingTable.cs`（单一数据源边界表，含 `char`/`long`/`nint`/`nuint`/数组/泛型 `T0`）、`JsEmitter.cs`（ES2022 模块、`.d.ts`、`runtime.mjs` 发射；`DSG0008` 重载拦截、擦除泛型导出与 `DSG0011`）。
  - `src/Disguiser.Cil/Ir/`：`StackIr.cs`、`IrBuilder.cs`（类型化栈槽 IR、合并点栈深度/类型校验、Tier 2 `while (true) { switch ($pc) { ... } }` 分发循环兜底）。
  - `src/Disguiser.Cil/Compiler.cs` 与 `src/Disguiser.Cil.Cli/Program.cs`（新增 `disguiser emit` 命令）。
  - `tests/differential/Differential/DisguiserLeg.cs`：Node 22+ 腿（由 CLR 元数据决定规范化标签），同步断言确定性、模块图同构与 `.d.ts` 一致性。
- **实测结果**（2026-12-21，.NET SDK `11.0.100`，Node `v26.13.1`，Release 10 项目 0 警告 0 错误）：
  - `dotnet test Disguiser.slnx -c Release --no-build`：36 通过 / 0 失败 / 0 跳过（776 ms；含 M0 16 条 + M1 20 条）。
  - `Differential.exe run --no-build`：`greetings`（3 行 0 差异）与 `two-modules`（9 行 0 差异）全绿：`cases=2 coreclr=ok disguiser=ok isomorphism=ok dts=ok determinism=ok status=PASS`，退出码 `0`。
  - `disguiser emit --framework`：`Greetings.dll` 输出 3 个文件（`runtime.mjs`、`features/greetings.js`、`features/greetings.d.ts`，0 CoreLib 方法入闭包）；`TwoModules.dll` 输出 4 个文件（`a.js`、`a.d.ts`、`b.js`、`b.d.ts`，1 `DSG0007` 警告，`__set_Counter` 未进 `b.d.ts`）。

### M2：数值全量、`struct`/RTA 与 ES2022 内部类（已完成）

- **已落地组件**：
  - `src/Disguiser.Cil/Emit/RuntimeHelpers.cs`：按需发射 `runtime.mjs` 辅助函数（`__dsg_throw`、`__dsg_nullCheck`、有符号/无符号 `div`/`rem` 与 `MIN/-1 → OverflowException`、checked `*.ovf`、`conv.ovf.*`、`__dsg_box`/`__dsg_unboxAny`/`__dsg_isInst`/`__dsg_castClass`、`__dsg_clone`、`__dsg_ref`）。
  - `src/Disguiser.Cil/Emit/TypePlan.cs` & `JsEmitter.cs`：共享内部类/结构体模块 `__types.js`（ES2022 `class` fields、`static {}`、`$clone()`、`$types` 继承/接口标签、签名 mangling）；模块 `.cctor` 顶层 eager 初始化；同步循环 TDZ 警告 **`DSG0012`**。
  - `src/Disguiser.Cil/Reachability/ReachabilityAnalyzer.cs`：最小 RTA（`AllocatedTypes`、虚/接口 override 入队）、非模块 `.cctor`、`constrained.` 前缀联合解析。
  - `src/Disguiser.Cil/Ir/StackIr.cs` & `IrBuilder.cs`：全量数值/位运算/移位/比较/转换/溢出/分支/`switch`/`throw`；`struct` 按值 clone 与 `byref` 两级降级（`IrMakeFieldRef` 块级捕获防自引用）；`box`/`unbox.any`/`isinst`/`castclass`；`newobj`/`initobj`/`ldfld`/`stfld`/`ldflda`/`ldsflda`；`System.Object::.ctor()` 空操作。
  - `tests/corpus/numerics-and-objects/`：45 步 M2 综合差分语料（覆盖全部 M2 特性）；`CoreClrLeg.FormatException` 改为跨语言环境无关的 `ex:<FullName>`；`tests/Disguiser.Cil.Tests/M2CompilerTests.cs` 新增 `DSG0012`、RTA 与数值边缘/随机 fuzz 测试。
- **实测结果**（2026-12-21，.NET SDK `11.0.100`，Node `v26.13.1`，Release 11 项目 0 警告 0 错误）：
  - `dotnet test Disguiser.slnx -c Release`：39 通过 / 0 失败 / 0 跳过（597 ms；含数值边缘与随机 fuzz 向量）。
  - `IlReaderConformance`（6 个 DLL）：651 方法、9192 指令、112 异常区域，`ildasm` 与 `ILSpy` 均 0 差异 0 未核对。
  - `Differential.exe run --no-build`：`greetings`（3/3）、`two-modules`（9/9）、`numerics-and-objects`（45/45）全绿：`cases=3 coreclr=ok disguiser=ok isomorphism=ok dts=ok determinism=ok status=PASS`，退出码 `0`。

### M3：异常区域结构化、`filter` 与 `Error.cause`（已完成）

- **已落地组件**：
  - `src/Disguiser.Cil/Bindings/BindingTable.cs` & `Reachability/ReachabilityAnalyzer.cs`：新增 `IsStandardExceptionType`（12 类标准异常），命中即停止向下追踪 CoreLib 异常 IL。
  - `src/Disguiser.Cil/Emit/RuntimeHelpers.cs`：`__dsg_newEx`（ES2022 `new Error(msg, { cause: inner })`、`$types` 继承链、`ArgumentNullException`/`ArgumentOutOfRangeException` 单参消息对齐 CoreCLR）、`__dsg_exMessage`、`__dsg_exInner`（`__dsg_throw` 复用 `__dsg_newEx`）。
  - `src/Disguiser.Cil/Ir/StackIr.cs` & `IrBuilder.cs`：`IrExceptionRegion`（含 `FilterOffset`）、`IrLoadException`/`IrNewException`/`IrGetExceptionMessage`/`IrGetExceptionInner`/`IrRethrow`/`IrEndFinally`/`IrEndFilter`/`IrLeave`；`ComputeLeaders` 切分全部异常边界保证块内区域集合恒定；`TryLowerStandardExceptionCtor` 严格校验 `( )`/`(string)`/`(string, System.Exception)` 签名并补齐 `LowerNewObj`/`LowerCall` 未解析 `MemberReference` 的 `DSG0009` 响亮失败。
  - `src/Disguiser.Cil/Emit/JsEmitter.cs`：零异常区域方法保持与 M1/M2 逐字节一致；含异常区域方法发射两遍 ECMA-335 分发状态机（`$regions`/`$pending`/`$handlerEx`/`$filterStack`/`$activeFinally`），正确处理 `filter` 先于内层 `finally`、`filter` 内异常视作 `false`、`finally` 抛出新异常替换旧异常、`finally` 内捕获异常保留外层展开、`fault` 仅异常展开执行而 `leave` 跳过、`rethrow` 保持异常对象与 `cause`。
  - `tests/corpus/exceptions/`：27 步 M3 异常差分语料；`tests/Disguiser.Cil.Tests/M3ExceptionTests.cs` 新增 ES2022 `Error.cause` 与类型链断言、合成 PE `fault` 区域校验及 `GraphCases.dll` 异常区域降级回归测试。
- **实测结果**（2026-12-21，.NET SDK `11.0.100`，Node `v26.13.1`，Release 12 项目 0 警告 0 错误）：
  - `dotnet test Disguiser.slnx -c Release --no-build`：42 通过 / 0 失败 / 0 跳过（684 ms）。
  - `IlReaderConformance`（7 个 DLL）：676 方法、9691 指令、149 异常区域，`ildasm` 与 `ILSpy` 均 0 差异 0 未核对。
  - `Differential.exe run --no-build`：`greetings`（3/3）、`two-modules`（9/9）、`numerics-and-objects`（45/45）、`exceptions`（27/27），共 84 步全绿：`cases=4 coreclr=ok disguiser=ok isomorphism=ok dts=ok determinism=ok status=PASS`，退出码 `0`。
  - 偏差登记：JS 堆栈帧为 JS 引擎栈轨迹（不模拟 CoreCLR 托管 `StackTrace` 字符串）；标准异常构造函数当前覆盖 `()`、`(string)`、`(string, System.Exception)`（其他重载响亮报 `DSG0009`）。

### M4：`async` 状态机、委托、泛型单态化与 TLA×循环诊断（已完成）

- **已落地组件**：
  - `src/Disguiser.Cil/Diagnostics/Diagnostic.cs`、`Compiler.cs`、`Emit/JsEmitter.cs`：新增 **`DSG0013`**（Error，CI 硬规则），发射前检测含顶层 `await` 的模块是否位于依赖循环（含自环与多节点环），命中则立即报错并返回空产物集合；无环 TLA 模块正常发射 `await`；同时支持 `__types.js` 通过模块底部 `export { ... }` 访问模块私有成员与单态化泛型方法（不污染 `.d.ts`）。
  - `src/Disguiser.Cil/Bindings/BindingTable.cs`、`Emit/TypePlan.cs`、`Reachability/ReachabilityAnalyzer.cs`：新增 `IsAsyncRuntimeType` / `IsDelegateRuntimeType` 截断 CoreLib 内部 IL；`ReachedType` 记录 `TypeArgs`；`AsyncTaskMethodBuilder::Start<SM>` 自动将状态机 `MoveNext`/`SetStateMachine` 入队；`ldvirtftn` 纳入 RTA 虚槽记录。
  - `src/Disguiser.Cil/Emit/MarshallingTable.cs` & `RuntimeHelpers.cs`：`Task` / `Task<T>` 在 `.d.ts` 映射为 `Promise<void>` / `Promise<T>`；落地原生 `Promise` 驱动的 `AsyncTaskMethodBuilder` / `TaskAwaiter` / `YieldAwaitable` / `Task.FromResult` / `Task.CompletedTask` / `Task.Delay` / `Task.Yield` 与委托创建/多播合并移除运行时（携带 `$type`/`$types` 供 `castclass`）。
  - `src/Disguiser.Cil/Ir/StackIr.cs` & `IrBuilder.cs`：支持 `MethodSpecification` 双上下文与 `TypeSpecification` 字段/方法解析实现泛型类/结构体/私有泛型方法单态化；新增 `IrLoadFunction`/`IrNewDelegate`/`IrInvokeDelegate`/`IrRuntimeCall` 覆盖 `ldftn`/`ldvirtftn`/委托构造/多播/`Invoke` null 检查与 `async` 运行时调用；阻塞式 `Task.Wait`/`Task<T>.Result` 响亮失败（`DSG0009`）。
  - `tests/differential/Differential/`（`CoreClrLeg.cs`、`DisguiserLeg.cs`）：支持 `Task`/`Task<T>` 异步步骤的 `await` 差分比对。
  - `tests/corpus/async-delegates-generics/`：27 步 M4 综合差分语料；`tests/Disguiser.Cil.Tests/M4CompilerTests.cs` 新增 TLA×循环（`DSG0013` 无产物）、无环 TLA、单态化产物断言与阻塞式调用（`DSG0009`）单测。
- **实测结果**（2026-12-21，.NET SDK `11.0.100`，Node `v26.13.1`，Release 13 项目 0 警告 0 错误）：
  - `dotnet test Disguiser.slnx -c Release --no-build`：46 通过 / 0 失败 / 0 跳过（`1 s`）。
  - `IlReaderConformance`（8 个 DLL）：754 方法、11261 指令、164 异常区域，`ildasm` 与 `ILSpy` 均 0 差异 0 未核对。
  - `Differential.exe run --no-build`：`greetings`（3/3）、`two-modules`（9/9）、`numerics-and-objects`（45/45）、`exceptions`（27/27）、`async-delegates-generics`（27/27），共 111 步全绿：`cases=5 coreclr=ok disguiser=ok isomorphism=ok dts=ok determinism=ok status=PASS`，退出码 `0`。
  - 偏差登记：`.cctor` 维持同步 eager 求值（O5），TLA 模块通过显式 `topLevelAwaitModules` 集合验证；`Task.Wait` / `Task<T>.Result` 阻塞式等待按 GOAL §6.8 拒绝（`DSG0009`）；`ValueTask` / `ConfiguredTaskAwaitable` / `Task.WhenAll` 留待按需补齐。

### M5：高频 BCL 绑定活表、响亮失败与 MSBuild 增量任务（已完成）

- **已落地组件**：
  - `src/Disguiser.Cil/Bindings/BindingTable.cs`：扩展 `BindingEntry`（`DifferentialCase`、`BindingStatus`、`HelperDependencies`），纳入 36 项高频 BCL 绑定（`String` 16 项、`Math` 3 项、`List<T>` 5 项、`Dictionary<K, V>` 6 项、`Enumerable` 6 项；`Where`/`Select` 采用惰性生成器，匹配 CoreCLR 延迟求值；`Sum` 为 checked `OverflowException`；`TryGetValue` 经 M2 `byref` 槽回写；支持泛型集合/LINQ 归一化查找）；新增 `System.Collections.Generic.KeyNotFoundException` 至 `IsStandardExceptionType`。
  - `src/Disguiser.Cil/Ir/IrBuilder.cs` & `Emit/JsEmitter.cs`：修复绑定命中分支对实例方法 `this` 槽与集合构造函数 `newobj` 的支持；自动展开 `BindingEntry.HelperDependencies` 到 `runtime.mjs`。
  - `src/Disguiser.Cil/Metadata/ProjectAssetsReader.cs`、`Metadata/IncrementalCache.cs`、`src/Disguiser.Cil/build/Disguiser.targets` 与 `src/Disguiser.Cil.Cli/Program.cs`：新增 `disguiser emit --assets <project.assets.json> --incremental`（基于编译器自身、输出目录非框架 DLL、`project.assets.json` 计算 SHA-256，命中且产物完好即跳过重写），以及 `AfterTargets="Build"` MSBuild 集成（修复 Windows 尾斜杠转义与评估时机，改在 `<Target>` 内按 `$(TargetDir)` 计算）。
  - `tests/corpus/bcl-bindings/`：34 步绑定差分语料；`tests/Disguiser.Cil.Tests/M5BindingAndMsBuildTests.cs` 新增 **CI 硬规则断言** `BindingTable_EveryBoundEntry_HasDifferentialEvidence`、可达/不可达 `[JSImport]`、`System.Console::WriteLine` `DSG0009`、`ProjectAssetsReader` 与真实 `dotnet build` 增量集成测试。
- **实测结果**（2026-12-21，.NET SDK `11.0.100`，Node `v26.13.1`，Release 15 项目 0 警告 0 错误）：
  - `dotnet test Disguiser.slnx -c Release --no-build`：52 通过 / 0 失败 / 0 跳过（`9 s`）。
  - `IlReaderConformance`（10 个 DLL）：868 方法、13442 指令、173 异常区域，`ildasm` 与 `ILSpy` 均 0 差异 0 未核对。
  - `Differential.exe run --no-build`：`greetings`（3/3）、`two-modules`（9/9）、`numerics-and-objects`（45/45）、`exceptions`（27/27）、`async-delegates-generics`（27/27）、`bcl-bindings`（59/59，含 11 步数组与协变用例、8 步 `Span`/`ReadOnlySpan` 用例、`Concat5` 与 `StringComparer.Ordinal*`）、`extensions`（43/43，含 20 步 `decimal`、7 步 `ValueTask`/`ConfigureAwait`/`Task.WhenAll` 与 16 步 `ReadOnlySpan<char>`/`Index`/`Range`），共 213 步全绿：`cases=7 coreclr=ok disguiser=ok isomorphism=ok dts=ok determinism=ok status=PASS`，退出码 `0`。
  - **已补齐的后续项**：
    - 数组指令（`newarr`/`ldlen`/`ldelem*`/`stelem*`/`ldelema`，基元 `TypedArray`、引用 `Array`、边界检查 `IndexOutOfRangeException`、负长度 `OverflowException`、引用数组协变检查 `ArrayTypeMismatchException`、`struct[]` 按元素 `byref` 修改）与 GitHub Actions CI 工作流（`.github/workflows/ci.yml`）。
    - **`decimal` 精确 96 位尾数/scale(0..28) 运行时**（基于 `BigInt`，Banker's rounding 四舍六入五成双，保真小数尾零与 `OverflowException`/`DivideByZeroException`，覆盖 `0.1m + 0.2m`、字面量 `Decimal::.ctor` 调用形式、比较与转换）。
    - **异步扩展**：`ValueTask`/`ValueTask<T>`（含 `default(ValueTask)` `initobj`）、`ConfigureAwait(bool)` / `ConfiguredTaskAwaitable` / `ConfiguredValueTaskAwaitable` 与 `Task.WhenAll(Task[])`/`Task.WhenAll<T>(Task<T>[])`（含异常传播）。
    - **`Span<T>` / `ReadOnlySpan<T>`、`InlineArray` 与 `StringComparer`**：零拷贝切片运行时（`Slice`/`get_Length`/`get_IsEmpty`/`get_Item` `byref` 读写/`ToArray` 保真 `TypedArray` 并克隆 `struct[]` 元素/构造函数与 `Span→ReadOnlySpan`、`T[]→Span/ReadOnlySpan` 隐式转换，越界抛 `ArgumentOutOfRangeException`/`IndexOutOfRangeException`）、.NET 11 `params ReadOnlySpan<string>` 降级（5+ 参 `string.Concat` 经 `InlineArray*` 与 `<PrivateImplementationDetails>::InlineArrayElementRef`/`InlineArrayAsReadOnlySpan` 拦截，不爬进 `Unsafe`/`MemoryMarshal`），以及 `Dictionary<K, V>(IEqualityComparer<K>)` 支持 `StringComparer.Ordinal` / `StringComparer.OrdinalIgnoreCase`。
    - **`ReadOnlySpan<char>`、`System.Index`、`System.Range` 与 `RuntimeHelpers.GetSubArray<T>`**：支持 `string.AsSpan(0/1/2)`（`$str` 只读字符串切片，经 `Slice` 保真，`ToArray` 输出 `Uint16Array`）、`new string(ReadOnlySpan<char>)`、`constrained. ReadOnlySpan<char>` `ToString()`、`String.get_Chars(int32)` 绑定（绑定活表现共 41 项）、`^i` / `a..b` 语法（含 `byref` 构造、`Index.Start`/`End`/`Value`/`IsFromEnd`/`GetOffset`、`Range.All`/`Start`/`End`、负值 `ArgumentOutOfRangeException`），以及 `arr[range]` 保真 `$type`/`$elemType` 协变元数据与 `struct[]` 元素隔离拷贝。
  - 偏差登记：核心主干 M0–M5 已全部完成；`Dictionary` 自定义 `IEqualityComparer`（除 `StringComparer.Ordinal`/`OrdinalIgnoreCase` 外）尚未映射；`String` 的 `StartsWith`/`EndsWith`/`ToUpperInvariant`/`ToLowerInvariant` 按序/Unicode 语义实现，已逐项记入 `BindingEntry.FidelityNote`；NuGet 打包与 `.github/workflows/ci.yml` 远端实跑留待按需扩展。

## 复现与验证命令

前置条件：.NET SDK `11.0.100`（`global.json`）、Node `22+`（本机 `v26.13.1`）、可定位的 `ildasm.exe`（`--ildasm=<path>` 或 `ILDASM`）。从仓库根目录运行：

```sh
# 构建全部 15 个项目
dotnet build Disguiser.slnx -c Release

# 运行回归、单元与 fuzz 测试（xUnit v3）
dotnet test Disguiser.slnx -c Release --no-build

# IL reader 语料自检
dotnet run --project tests/conformance/il-reader/corpus/SyntaxCases -c Release --no-build

# 双 oracle 对照（ildasm + ILSpy）
dotnet run --project tests/conformance/il-reader/IlReaderConformance -c Release --no-build -- \
  tests/conformance/il-reader/corpus/SyntaxCases/bin/Release/net11.0/SyntaxCases.dll \
  tests/conformance/il-reader/corpus/SyntaxCases/bin/Release/net11.0/GraphCases.dll \
  tests/conformance/il-reader/corpus/SyntaxCases/bin/Release/net11.0/LegacyInterface.dll \
  tests/corpus/greetings/bin/Release/net11.0/Greetings.dll \
  tests/corpus/two-modules/bin/Release/net11.0/TwoModules.dll \
  tests/corpus/numerics-and-objects/bin/Release/net11.0/NumericsAndObjects.dll \
  tests/corpus/exceptions/bin/Release/net11.0/Exceptions.dll \
  tests/corpus/async-delegates-generics/bin/Release/net11.0/AsyncDelegatesGenerics.dll \
  tests/corpus/bcl-bindings/bin/Release/net11.0/BclBindings.dll \
  tests/corpus/extensions/bin/Release/net11.0/Extensions.dll

# 二方差分（CoreCLR vs Disguiser/Node；预期退出码 0：status=PASS）
dotnet run --project tests/differential/Differential -c Release --no-build -- run --no-build

# 编译发射 ES2022 .js + .d.ts + runtime.mjs
dotnet run --project src/Disguiser.Cil.Cli -c Release --no-build -- emit tests/corpus/greetings/bin/Release/net11.0/Greetings.dll --framework --out out/greetings
dotnet run --project src/Disguiser.Cil.Cli -c Release --no-build -- emit tests/corpus/two-modules/bin/Release/net11.0/TwoModules.dll --framework --out out/two-modules

# CLI 根扫描与可达性
dotnet run --project src/Disguiser.Cil.Cli -c Release --no-build -- scan tests/corpus/greetings/bin/Release/net11.0/Greetings.dll
dotnet run --project src/Disguiser.Cil.Cli -c Release --no-build -- scan tests/corpus/two-modules/bin/Release/net11.0/TwoModules.dll
dotnet run --project src/Disguiser.Cil.Cli -c Release --no-build -- scan tests/corpus/greetings/bin/Release/net11.0/Greetings.dll --framework --verbose --out scan-greetings.txt
```
