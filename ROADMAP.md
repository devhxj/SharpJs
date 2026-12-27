# SharpJs 路线图

设计依据为 [GOAL v0.14](GOAL.md)。M16 按 §10.16 核对硬编码审计、规则归属和验证证据。早期阶段的实现描述与数字保留验收时的口径，后续绑定范围见 [Jazor 迁移记录](docs/JAZOR-ECMASCRIPT-REUSE.md)。

## 里程碑总览

| 阶段 | 状态 | 目标 | 核心验收 |
| --- | --- | --- | --- |
| **M0** | **已完成** | S.R.M 元数据层 + 自写 IL reader + 根扫描 + 可达性闭包 | 双 oracle（`ildasm` + `ILSpy`）0 差异；`--framework` 闭包无泛型泄漏且确定性一致；CoreCLR 参考腿跑通 |
| **M1** | **已完成** | 类型化栈槽 IR + 显式 CFG → ES2022 `.js`/`.d.ts` 发射；打通单模块（`Greetings`）+ 跨模块写降级（`TwoModules`） | CoreCLR vs Node 二方差分绿（退出码 `0`）；模块图同构；`.d.ts` 一致；重跑逐字节一致 |
| **M2** | **已完成** | 数值全量（`i32`/`i64` `BigInt.asIntN(64)`/`nint` 64 位/`f32`/ovf/unsigned/`conv.*`）+ `struct` 全量 clone 与 `byref` 两级降级 + 装箱 `{ $type, value }` + 最小 RTA/`constrained.`/非模块 `.cctor` + 内部类（ES2022）+ 属性导出（`get_Prop`/`set_Prop`）+ 同步循环 TDZ 警告（`SJS0012`） | 数值与 struct 定向向量 + fuzz 二方差分绿 |
| **M3** | **已完成** | 原生异常区域与两遍分派回退，支持 `filter`、`fault`、`rethrow`、`leave` 和 `InnerException → Error.cause` | 异常语料 41 步、原生 AST、迭代器清理、`fault`、ES2022 `Error.cause` 及 `GraphCases` 降级回归通过 |
| **M4** | **已完成** | `async` 状态机（`Promise` builder）+ 委托（静态/实例/虚/捕获/多播/null 检查）+ 泛型单态化 + TLA×循环编译期诊断（`SJS0013`） | 29 步 `async`/委托/泛型差分 + `SJS0013` 硬规则/阻塞式调用 `SJS0009` 单测全绿 |
| **M5** | **已完成** | 高频 BCL 绑定活表（89 项位于 `SharpJs.Bindings.Core`，构建于 `SharpJs.Web` 之上，`BindingTable.Default` 清零）+ 逐 API 差分硬规则 + `[JSImport]`/未映射响亮失败 + `SharpJs.targets` MSBuild 增量任务 | 96 步 `bcl-bindings` 差分 + 43 步 `extensions` 差分 + 两条 CI 硬规则 + 真实 `dotnet build` 增量跳过全绿 |
| **M6** | **已完成** | Acornima AST 发射、C# 自举 ES 模块、至少 500 个新增差分场景、编译器行和分支覆盖率各 ≥70% | 15 个项目、821 个场景一致，行覆盖率 92.37%，分支覆盖率 83.53%。本地门禁通过，远端 CI 待运行 |
| **M7** | **已完成** | 编译器行、分支覆盖率各 ≥95%，差分场景 ≥2000 | 2026-12-23 复验通过 2613 项测试，含 2280 个场景。行 98.34%，分支 96.92%。CI 已设门禁，远端待运行 |
| **M8** | **已完成** | 复用 ILSpy ILAst，转换到 ES2022 | 生产访问器消费真实 `ILFunction`。完整模块 golden、逐结构差分和确定性通过。普通语料无栈槽、分派及自研结构回退 |
| **M9** | **已完成** | 统一 ILAst 转换，移除重复结构恢复，隔离验证栈槽 | 1572 个方法均走 ILSpy。3349 项测试通过，两种模式各 2809 场景一致，含确定性、同构与声明。大应用和三种 Linux 环境对照通过 |
| **M10** | **已完成** | 高层节点、可空值、资源、状态机及局部函数，独立验证语义 | 1673 个方法体均用常规配置，3459 项测试通过，两种模式各 2893 场景一致。真实库、大应用和三种 Linux 环境对照通过 |
| **M11** | **已完成** | 统一槽分派和挂起翻译，补齐高层变换、ESTree 优化及组合语义 | 3607 项测试通过，两种模式各 2998 场景一致。1875 个方法体无栈槽声明、分派循环或保守重读 |
| **M12** | **已完成** | 补齐语言样本与有效 ILAst 转换 | 111 个样本通过，98 种有效节点均有生成方法见证。[实际访问、差分与已知限制](docs/M12-ILAST.md) |
| **M13** | **已完成** | 组合语义与编译覆盖 | [263 个独立输入、组合语料与第三方程序集验收](docs/M13-ILAST.md) |
| **M14** | **已完成** | 编译阶段与共享语义 | [分层、契约与回归证据](docs/M14-REFACTOR.md) |
| **M15** | **已完成** | 编译覆盖、生成质量与效率 | [新增样本、语义修复、编译开销与验收证据](docs/M15-COMPILER.md) |
| **M16** | **已完成** | 消除分散的框架、类型、协议与工具判断 | [规则来源、扩展边界与回归记录](docs/M16-CONTRACTS.md) |

> **移出主干的内容**（详见 GOAL §2）包括 Lean 4 形式化验证、Jazor-Roslyn 差分腿、完整 SSA/phi、标量化、`import()` 分割、双 word 逃逸分析、完整 DLR、任意表达式树执行与任意成员反射。

## 当前各阶段明细

### M0：元数据层、IL reader、根扫描与可达性（已完成）

- **已落地组件**：
  - `src/SharpJs.Compiler/Metadata/`：`AssemblySet`、`LoadedAssembly`、`TypeInfo`、`TypeNameFormatter`、`AttributeDecoder`、`TokenResolver`、`Naming`
  - `src/SharpJs.Compiler/Il/`：`IlReader`、`OpCodeTable`、`IlFormatter`
  - `src/SharpJs.Compiler/Modules/ModuleScanner.cs`（诊断 `SJS0001`–`SJS0003`、`SJS0006`；`SJS0007` 由 `ReachabilityAnalyzer.cs` 发出）
  - `src/SharpJs.Compiler/Reachability/ReachabilityAnalyzer.cs`（已修复非泛型被调用者类型实参误传、`MethodSpec` 双上下文混用、以及嵌套泛型 `EnclosingTypeArgs` 重复累加三个边界 bug）
  - `src/SharpJs.Cli/`：`sharpjs il` / `scan`（流式输出）
  - `tests/SharpJs.Compiler.Tests/`：`xUnit v3` 回归测试套件（16 用例，覆盖 `ModuleScanner` `SJS0001`–`SJS0003`/`SJS0006`/`SJS0007`、`AttributeDecoder` 惰性过滤、`ReachabilityAnalyzer` 泛型双上下文/嵌套泛型/数组 `TypeSpec`/签名 `SJS0004`、`AssemblySet` 嵌套查找失败清空输出）
  - `tests/conformance/il-reader/IlReaderConformance/`：`ildasm` + `ICSharpCode.Decompiler` 11.3.0.10298 双 oracle
  - `tests/differential/Differential/`：二方差分运行器（当前已实现 CoreCLR 参考腿与逐行比对；SharpJs Node 腿待 M1 接入）
- **实测结果**（2026-12-21 P0/P1 修复与回归测试落地后复验，.NET SDK `11.0.100`，Release 10 项目 0 警告 0 错误）：
  - `dotnet test SharpJs.slnx -c Release --no-build`：16 通过 / 0 失败 / 0 跳过（342 ms）。
  - `IlReaderConformance`（5 个 DLL）：596 方法、8838 指令、112 异常区域，`ildasm` 与 `ILSpy` 均 0 差异 0 未核对（此前亦经短分支目标偏移 1 字节的变异测试验证两条腿均报出 195 处差异后还原）。
  - `Greetings.dll --framework --verbose`（含 flag 前置调用检查）：4054 方法（2466 泛型实例化、95175 指令、554 字符串）、706 字段、308 类型、437 外部引用（全为 `extern`，0 条 `open-generic`，0 处 `!n`/`!!n` 泄漏）、0 诊断；两次运行 SHA256 一致（`EEB531918B31695953E88C2A0B153EA90F443B05FEF6F54A574B00F9FCF8088A`）。
  - `TwoModules.dll --framework --verbose`（含 flag 前置调用检查）：1 条跨模块边、1 条 `SJS0007` 警告；两次运行 SHA256 一致（`292EC9C36C4FAA0546EC2CD8E331F7CC51740CC700C583EBFFA8CBD7E597A623`）。
  - `Differential run --no-build`：CoreCLR 腿通过（`greetings` 3 条、`two-modules` 9 条），报告 `coreclr=ok sharpjs=MISSING status=INCOMPLETE`，退出码 `2`。

### M1：最小端到端闭环（已完成）

- **已落地组件**：
  - `src/SharpJs.Compiler/Bindings/BindingTable.cs`：最小绑定表（`String.Concat(string, string)` → `runtime.mjs` `String_Concat2`，命中即停止追踪 CoreLib IL）。
  - `src/SharpJs.Compiler/Emit/`：`JsNaming.cs`（保留字/前缀/非法字符转义与相对路径计算）、`MarshallingTable.cs`（单一数据源边界表，含 `char`/`long`/`nint`/`nuint`/数组/泛型 `T0`）、`JsEmitter.cs`（ES2022 模块、`.d.ts`、`runtime.mjs` 发射；`SJS0008` 重载拦截、擦除泛型导出与 `SJS0011`）。
  - `src/SharpJs.Compiler/Ir/`：`StackIr.cs`、`IrBuilder.cs`（类型化栈槽 IR、合并点栈深度/类型校验、Tier 2 `while (true) { switch ($pc) { ... } }` 分发循环兜底）。
  - `src/SharpJs.Compiler/Compiler.cs` 与 `src/SharpJs.Cli/Program.cs`（新增 `sharpjs emit` 命令）。
  - `tests/differential/Differential/SharpJsLeg.cs`：Node 22+ 腿（由 CLR 元数据决定规范化标签），同步断言确定性、模块图同构与 `.d.ts` 一致性。
- **实测结果**（2026-12-21，.NET SDK `11.0.100`，Node `v26.13.1`，Release 10 项目 0 警告 0 错误）：
  - `dotnet test SharpJs.slnx -c Release --no-build`：36 通过 / 0 失败 / 0 跳过（776 ms；含 M0 16 条 + M1 20 条）。
  - `Differential.exe run --no-build`：`greetings`（3 行 0 差异）与 `two-modules`（9 行 0 差异）全绿：`cases=2 coreclr=ok sharpjs=ok isomorphism=ok dts=ok determinism=ok status=PASS`，退出码 `0`。
  - `sharpjs emit --framework`：`Greetings.dll` 输出 3 个文件（`runtime.mjs`、`features/greetings.js`、`features/greetings.d.ts`，0 CoreLib 方法入闭包）；`TwoModules.dll` 输出 4 个文件（`a.js`、`a.d.ts`、`b.js`、`b.d.ts`，1 `SJS0007` 警告，`__set_Counter` 未进 `b.d.ts`）。

### M2：数值全量、`struct`/RTA 与 ES2022 内部类（已完成）

- **已落地组件**：
  - `src/SharpJs.Runtime/RuntimeModule*.cs`：按需发射 `runtime.mjs` 辅助函数（`__sjs_throw`、`__sjs_nullCheck`、有符号/无符号 `div`/`rem` 与 `MIN/-1 → OverflowException`、checked `*.ovf`、`conv.ovf.*`、`__sjs_box`/`__sjs_unboxAny`/`__sjs_isInst`/`__sjs_castClass`、`__sjs_clone`、`__sjs_ref`）。
  - `src/SharpJs.Compiler/Emit/TypePlan.cs` & `JsEmitter.cs`：共享内部类/结构体模块 `__types.js`（ES2022 `class` fields、`static {}`、`$clone()`、`$types` 继承/接口标签、签名 mangling）；模块 `.cctor` 顶层 eager 初始化；同步循环 TDZ 警告 **`SJS0012`**。
  - `src/SharpJs.Compiler/Reachability/ReachabilityAnalyzer.cs`：最小 RTA（`AllocatedTypes`、虚/接口 override 入队）、非模块 `.cctor`、`constrained.` 前缀联合解析。
  - `src/SharpJs.Compiler/Ir/Verification/StackIr.cs` & `IrBuilder.cs`：全量数值/位运算/移位/比较/转换/溢出/分支/`switch`/`throw`；`struct` 按值 clone 与 `byref` 两级降级（`IrMakeFieldRef` 块级捕获防自引用）；`box`/`unbox.any`/`isinst`/`castclass`；`newobj`/`initobj`/`ldfld`/`stfld`/`ldflda`/`ldsflda`；`System.Object::.ctor()` 空操作。
  - `tests/corpus/numerics-and-objects/`：45 步 M2 综合差分语料（覆盖全部 M2 特性）；`CoreClrLeg.FormatException` 改为跨语言环境无关的 `ex:<FullName>`；`tests/SharpJs.Compiler.Tests/M2CompilerTests.cs` 新增 `SJS0012`、RTA 与数值边缘/随机 fuzz 测试。
- **实测结果**（2026-12-21，.NET SDK `11.0.100`，Node `v26.13.1`，Release 11 项目 0 警告 0 错误）：
  - `dotnet test SharpJs.slnx -c Release`：39 通过 / 0 失败 / 0 跳过（597 ms；含数值边缘与随机 fuzz 向量）。
  - `IlReaderConformance`（6 个 DLL）：651 方法、9192 指令、112 异常区域，`ildasm` 与 `ILSpy` 均 0 差异 0 未核对。
  - `Differential.exe run --no-build`：`greetings`（3/3）、`two-modules`（9/9）、`numerics-and-objects`（45/45）全绿：`cases=3 coreclr=ok sharpjs=ok isomorphism=ok dts=ok determinism=ok status=PASS`，退出码 `0`。

### M3：异常区域结构化、`filter` 与 `Error.cause`（已完成）

- **已落地组件**：
  - `src/SharpJs.Compiler/Bindings/BindingTable.cs` & `Reachability/ReachabilityAnalyzer.cs`：新增 `IsStandardExceptionType`（12 类标准异常），命中即停止向下追踪 CoreLib 异常 IL。
  - `src/SharpJs.Runtime/RuntimeModule*.cs`：`__sjs_newEx`（ES2022 `new Error(msg, { cause: inner })`、`$types` 继承链、`ArgumentNullException`/`ArgumentOutOfRangeException` 单参消息对齐 CoreCLR）、`__sjs_exMessage`、`__sjs_exInner`（`__sjs_throw` 复用 `__sjs_newEx`）。
  - `src/SharpJs.Compiler/Ir/Verification/StackIr.cs` & `IrBuilder.cs`：`IrExceptionRegion`（含 `FilterOffset`）、`IrLoadException`/`IrNewException`/`IrGetExceptionMessage`/`IrGetExceptionInner`/`IrRethrow`/`IrEndFinally`/`IrEndFilter`/`IrLeave`；`ComputeLeaders` 切分全部异常边界保证块内区域集合恒定；`TryLowerStandardExceptionCtor` 严格校验 `( )`/`(string)`/`(string, System.Exception)` 签名并补齐 `LowerNewObj`/`LowerCall` 未解析 `MemberReference` 的 `SJS0009` 响亮失败。
  - 异常区域词法范围、回边、异步恢复入口与前向跳转的规划位于 `Ir/ILAst/Analysis/ExceptionRegions.cs`；原 M3 的 `JsEmitter.Exceptions.cs` 与两遍分派器 `JsEmitter.Dispatcher.cs` 已在 M9 统一并入 `ILAst` 结构化发射（`Emit/Methods/JsEmitter.Structured.cs`），同步调用链上的 `filter` 搜索由 `Emit/Methods/JsEmitter.ExceptionSearch.cs` 与自举的 `RuntimeModule.ExceptionSearch.cs` 协作完成。
  - `tests/corpus/exceptions/` 含 41 步异常差分，覆盖 `throw null`、嵌套重抛、筛选与清理顺序。`M3ExceptionTests.cs` 检查 ES2022 `Error.cause`、类型链、合成 PE `fault` 及 `GraphCases.dll` 降级。`NativeExceptionTests.cs` 检查原生结构及迭代器清理。
- **实测结果**（2026-12-21，.NET SDK `11.0.100`，Node `v26.13.1`，Release 12 项目 0 警告 0 错误）：
  - `dotnet test SharpJs.slnx -c Release --no-build`：42 通过 / 0 失败 / 0 跳过（684 ms）。
  - `IlReaderConformance`（7 个 DLL）：676 方法、9691 指令、149 异常区域，`ildasm` 与 `ILSpy` 均 0 差异 0 未核对。
  - `Differential.exe run --no-build`：`greetings`（3/3）、`two-modules`（9/9）、`numerics-and-objects`（45/45）、`exceptions`（27/27），共 84 步全绿：`cases=4 coreclr=ok sharpjs=ok isomorphism=ok dts=ok determinism=ok status=PASS`，退出码 `0`。
  - 偏差登记：JS 堆栈帧为 JS 引擎栈轨迹（不模拟 CoreCLR 托管 `StackTrace` 字符串）；标准异常构造函数当前覆盖 `()`、`(string)`、`(string, System.Exception)`（其他重载响亮报 `SJS0009`）。

### M4：`async` 状态机、委托、泛型单态化与 TLA×循环诊断（已完成）

- **已落地组件**：
  - `src/SharpJs.Compiler/Diagnostics/Diagnostic.cs`、`Compiler.cs`、`Emit/JsEmitter.cs`：新增 **`SJS0013`**（Error，CI 硬规则），发射前检测含顶层 `await` 的模块是否位于依赖循环（含自环与多节点环），命中则立即报错并返回空产物集合；无环 TLA 模块正常发射 `await`；同时支持 `__types.js` 通过模块底部 `export { ... }` 访问模块私有成员与单态化泛型方法（不污染 `.d.ts`）。
  - `src/SharpJs.Compiler/Bindings/BindingTable.cs`、`Emit/TypePlan.cs`、`Reachability/ReachabilityAnalyzer.cs`：新增 `IsAsyncRuntimeType` / `IsDelegateRuntimeType` 截断 CoreLib 内部 IL；`ReachedType` 记录 `TypeArgs`；`AsyncTaskMethodBuilder::Start<SM>` 自动将状态机 `MoveNext`/`SetStateMachine` 入队；`ldvirtftn` 纳入 RTA 虚槽记录。
  - `src/SharpJs.Compiler/Emit/MarshallingTable.cs` & `src/SharpJs.Runtime/RuntimeModule.Async.cs`：`Task` / `Task<T>` 在 `.d.ts` 映射为 `Promise<void>` / `Promise<T>`；落地原生 `Promise` 驱动的 `AsyncTaskMethodBuilder` / `TaskAwaiter` / `YieldAwaitable` / `Task.FromResult` / `Task.CompletedTask` / `Task.Delay` / `Task.Yield` 与委托创建/多播合并移除运行时（携带 `$type`/`$types` 供 `castclass`）。
  - `src/SharpJs.Compiler/Ir/Verification/StackIr.cs` & `IrBuilder.cs`：支持 `MethodSpecification` 双上下文与 `TypeSpecification` 字段/方法解析实现泛型类/结构体/私有泛型方法单态化；新增 `IrLoadFunction`/`IrNewDelegate`/`IrInvokeDelegate`/`IrRuntimeCall` 覆盖 `ldftn`/`ldvirtftn`/委托构造/多播/`Invoke` null 检查与 `async` 运行时调用；阻塞式 `Task.Wait`/`Task<T>.Result` 响亮失败（`SJS0009`）。
  - `tests/differential/Differential/`（`CoreClrLeg.cs`、`SharpJsLeg.cs`）：支持 `Task`/`Task<T>` 异步步骤的 `await` 差分比对。
  - `tests/corpus/async-delegates-generics/`：29 步 M4 综合差分语料；`tests/SharpJs.Compiler.Tests/M4CompilerTests.cs` 新增 TLA×循环（`SJS0013` 无产物）、无环 TLA、单态化产物断言与阻塞式调用（`SJS0009`）单测。
- **实测结果**（2026-12-21，.NET SDK `11.0.100`，Node `v26.13.1`，Release 13 项目 0 警告 0 错误）：
  - `dotnet test SharpJs.slnx -c Release --no-build`：46 通过 / 0 失败 / 0 跳过（`1 s`）。
  - `IlReaderConformance`（8 个 DLL）：754 方法、11261 指令、164 异常区域，`ildasm` 与 `ILSpy` 均 0 差异 0 未核对。
  - `Differential.exe run --no-build`：`greetings`（3/3）、`two-modules`（9/9）、`numerics-and-objects`（45/45）、`exceptions`（27/27）、`async-delegates-generics`（27/27），共 111 步全绿：`cases=5 coreclr=ok sharpjs=ok isomorphism=ok dts=ok determinism=ok status=PASS`，退出码 `0`。
  - 偏差登记：`.cctor` 维持同步 eager 求值（O5），TLA 模块通过显式 `topLevelAwaitModules` 集合验证；`Task.Wait` / `Task<T>.Result` 阻塞式等待按 GOAL §6.8 拒绝（`SJS0009`）；`ValueTask` / `ConfiguredTaskAwaitable` / `Task.WhenAll` 留待按需补齐。

### M5：高频 BCL 绑定活表、响亮失败与 MSBuild 增量任务（已完成）

- **已落地组件**：
  - `src/SharpJs.Compiler/Bindings/BindingTable.cs`：扩展 `BindingEntry`（`DifferentialCase`、`BindingStatus`、`HelperDependencies`），纳入 36 项高频 BCL 绑定（`String` 16 项、`Math` 3 项、`List<T>` 5 项、`Dictionary<K, V>` 6 项、`Enumerable` 6 项；`Where`/`Select` 采用惰性生成器，匹配 CoreCLR 延迟求值；`Sum` 为 checked `OverflowException`；`TryGetValue` 经 M2 `byref` 槽回写；支持泛型集合/LINQ 归一化查找）；新增 `System.Collections.Generic.KeyNotFoundException` 至 `IsStandardExceptionType`。
  - `src/SharpJs.Compiler/Ir/IrBuilder.cs` & `Emit/JsEmitter.cs`：修复绑定命中分支对实例方法 `this` 槽与集合构造函数 `newobj` 的支持；自动展开 `BindingEntry.HelperDependencies` 到 `runtime.mjs`。
  - `src/SharpJs.Compiler/Artifacts/ProjectAssetsReader.cs`、`Artifacts/IncrementalCache.cs`、`src/SharpJs.Compiler/build/SharpJs.targets` 与 `src/SharpJs.Cli/Program.cs` 支持 `sharpjs emit --assets <project.assets.json> --incremental` 和 `AfterTargets="Build"` 集成。SHA-256 输入包括编译器、入口 DLL、按覆盖顺序指定的绑定、解析到的传递依赖、资产清单和其中的运行时 DLL。哈希匹配且清单所列产物均存在时跳过发射。增量发射在编译成功后先清理旧清单中的孤儿文件，写完新产物后原子替换 `.sharpjs.hash`。
  - `tests/corpus/bcl-bindings/`：34 步绑定差分语料；`tests/SharpJs.Compiler.Tests/M5BindingAndMsBuildTests.cs` 新增 **CI 硬规则断言** `BindingTable_EveryBoundEntry_HasDifferentialEvidence`、可达/不可达 `[JSImport]`、`System.Console::WriteLine` `SJS0009`、`ProjectAssetsReader` 与真实 `dotnet build` 增量集成测试。
- **实测结果**（2026-12-22，.NET SDK `11.0.100`，Node `v26.13.1`，Release 18 项目 0 警告 0 错误）：
  - `dotnet test SharpJs.slnx -c Release --no-build --blame-hang-timeout 30s`：61 通过 / 0 失败 / 0 跳过（`14 s`；含 `BindingTable.Default` 清零断言、`SharpJs.Bindings.Core` 88 项差分硬规则，以及 `SelfHostedBindingTests` 9 条：WebIDL `URL`/`Headers`/`WindowRef.Fetch` 内联发射、`SharpJs.Web` 内联构造/属性/全局且无 `__types.js`、`_<hash>`/JSDoc/`Alias`/`Inline`/内联原语、外部 `--binding`、`Discard` 响亮 `SJS0009`、`[ESImport]`、`BindingManifestGenerator` 确定性清单/骨架、通用开放泛型 `SignatureTemplate` 与外部 `SortedSet<T>` 端到端测试）。
  - `IlReaderConformance`（12 个 DLL，含完整 WebIDL `SharpJs.Web.dll` 与 `SharpJs.Bindings.Core.dll`）：23458 方法、263407 指令、173 异常区域（其中 `SharpJs.Web.dll` 22491 方法 / 248707 指令），`ildasm` 与 `ILSpy` 均 0 差异 0 未核对。
  - `Differential.exe run --no-build`：`greetings`（3/3）、`two-modules`（9/9）、`numerics-and-objects`（45/45）、`exceptions`（27/27）、`async-delegates-generics`（27/27）、`bcl-bindings`（92/92，含 `MathOps.DoubleOps(-2.25) => float64:8.5`、`HashSet<T>`、`StringBuilder`、`Stack<T>`、`Queue<T>`、`List`/`Dict` 扩展与 `module/MathModule.cs` / `module/StringModule.cs`）、`extensions`（43/43，含 20 步 `decimal`、7 步 `ValueTask`/`ConfigureAwait`/`Task.WhenAll` 与 16 步 `ReadOnlySpan<char>`/`Index`/`Range`），共 246 步全绿：`cases=7 coreclr=ok sharpjs=ok isomorphism=ok dts=ok determinism=ok status=PASS`，退出码 `0`。
  - **已补齐的后续项**：
    - 数组指令（`newarr`/`ldlen`/`ldelem*`/`stelem*`/`ldelema`，基元 `TypedArray`、引用 `Array`、边界检查 `IndexOutOfRangeException`、负长度 `OverflowException`、引用数组协变检查 `ArrayTypeMismatchException`、`struct[]` 按元素 `byref` 修改）与 GitHub Actions CI 工作流（`.github/workflows/ci.yml`）。
    - **`decimal` 精确 96 位尾数/scale(0..28) 运行时**（基于 `BigInt`，Banker's rounding 四舍六入五成双，保真小数尾零与 `OverflowException`/`DivideByZeroException`，覆盖 `0.1m + 0.2m`、字面量 `Decimal::.ctor` 调用形式、比较与转换）。
    - **异步扩展**：`ValueTask`/`ValueTask<T>`（含 `default(ValueTask)` `initobj`）、`ConfigureAwait(bool)` / `ConfiguredTaskAwaitable` / `ConfiguredValueTaskAwaitable` 与 `Task.WhenAll(Task[])`/`Task.WhenAll<T>(Task<T>[])`（含异常传播）。
    - **`Span<T>` / `ReadOnlySpan<T>`、`InlineArray` 与 `StringComparer`**：零拷贝切片运行时（`Slice`/`get_Length`/`get_IsEmpty`/`get_Item` `byref` 读写/`ToArray` 保真 `TypedArray` 并克隆 `struct[]` 元素/构造函数与 `Span→ReadOnlySpan`、`T[]→Span/ReadOnlySpan` 隐式转换，越界抛 `ArgumentOutOfRangeException`/`IndexOutOfRangeException`）、.NET 11 `params ReadOnlySpan<string>` 降级（5+ 参 `string.Concat` 经 `InlineArray*` 与 `<PrivateImplementationDetails>::InlineArrayElementRef`/`InlineArrayAsReadOnlySpan` 拦截，不爬进 `Unsafe`/`MemoryMarshal`），以及 `Dictionary<K, V>(IEqualityComparer<K>)` 支持 `StringComparer.Ordinal` / `StringComparer.OrdinalIgnoreCase`。
    - **`ReadOnlySpan<char>`、`System.Index`、`System.Range` 与 `RuntimeHelpers.GetSubArray<T>`**：支持 `string.AsSpan(0/1/2)`（`$str` 只读字符串切片，经 `Slice` 保真，`ToArray` 输出 `Uint16Array`）、`new string(ReadOnlySpan<char>)`、`constrained. ReadOnlySpan<char>` `ToString()`、`String.get_Chars(int32)` 绑定、`^i` / `a..b` 语法（含 `byref` 构造、`Index.Start`/`End`/`Value`/`IsFromEnd`/`GetOffset`、`Range.All`/`Start`/`End`、负值 `ArgumentOutOfRangeException`），以及 `arr[range]` 保真 `$type`/`$elemType` 协变元数据与 `struct[]` 元素隔离拷贝。
    - **声明式自举绑定架构（吸收 Jazor 绑定方式：`SharpJs.Bindings.Core/module/*Module.cs` + `BindingOp` + `[ESInline]` + `BindingScanner` + `BindingManifestGenerator` + `[ESImport]`）**：扩展 `AttributeDecoder` 支持 ECMA-335 II.23.3 命名参数与枚举 `int32` 定参解码；新增 `BindingOp`（`Import`/`Inline`/`Alias`/`Discard`）、`[ESInline]`（1-based `__arg1`, `__arg2`, ...）、`[ESBinding]`、`[ESBindingType]`、`[ESImport]`（O1）；新增 `BindingScanner` 按元数据发现并截断绑定程序集（CLI 支持 `--binding <dll>`，无需 Roslyn 源生成器）；新增 `BindingManifestGenerator` 与 `sharpjs manifest` 命令（纯 S.R.M 读取目标类型，生成 `doc/<Module>.md` 签名清单与默认 `BindingOp.Discard` 的 `module/<Module>.cs` 骨架，泛型 arity 编为 `<Name>T<N>Module`）；`SharpJs.Bindings.Core` C# 绑定入口名、`__bindings.js` 导出名与 `BindingTable.Default` 59 项 `runtime.mjs` BCL 绑定导出均对齐 Jazor `Format.HashName` 使用 `JsNaming.HashName(fullSignature)`（`_` + SHA-256 前 8 字节 16 位小写十六进制）并附 JSDoc（底层编译器辅助原语 `__sjs_*` 保留短语义名以便调试）。`src/SharpJs.Bindings.Core/module/` 按一类型一文件组织 **29 项**绑定：`MathModule.cs` **16 项**（7 `Alias`：`Sqrt`/`Pow`/`Floor`/`Ceiling`/`Truncate`/`Abs(double)`/`Sin`；1 `Inline`：`ScaleB`；8 `Import`：`Abs(int/long)`/`Max(int/long)`/`Min(int/long)`/`Clamp(int)`/`Sign(int)`）与 `StringModule.cs` **13 项**（全部 `Import` 守卫 + 10 个私有 `[ESInline]` JS 原语，`__bindings.js` 零 `runtime.mjs` 字符串包装导入）；`BindingTable.Default` 保留 **59 项** JS 原语（含 **`HashSet<T>`** 7 项、**`StringBuilder`** 8 项、**`Stack<T>`** 5 项、**`Queue<T>`** 5 项、`List<T>` 扩展 `Contains`/`RemoveAt`/`Clear` 与 `Dictionary<K, V>` 扩展 `Remove`/`Clear`），活跃绑定总计 **88 项**。期间由差分捕获并根治四处核心编译器 bug：`IrBranchIf` 对 `StackType.Object` 的 `brtrue`/`brfalse` 误用 JS 真假值、`callvirt Object::ToString()` 在绑定类型上的精确类型分发、`CollectInternalTypes`/`AllocateType` 误将 `System.Collections.dll` 中的 `Stack<T>`/`Queue<T>` 纳入内部类发射，以及 `IrBuilder.LowerNewObj` 未在 `IsFrameworkAssembly` 判断之前优先命中绑定表。`IncrementalCache` 同步纳入核心与外部绑定 DLL 哈希。
    - **`SharpJs.Web` 宿主投影库 + `SharpJs.WebIDL.Generator` + 全量 59 项 BCL 绑定迁入 `SharpJs.Bindings.Core`**：全部契约特性统一归入 `namespace SharpJs.Web;`（含 `[ESHost]` 扩展至 `Interface` 与新增 `[ESName]`）；`src/SharpJs.Web/internal/` 提供 14 个 ES2022 宿主投影（含 `Number` 值类型与 `WebIdlTypes.cs`：`BigInt`/`PromiseResult<T>`/`ArrayBuffer`/`SharedArrayBuffer`/`DataView`/TypedArrays/`WindowProxy`/`IBufferSource`）；新增 `src/SharpJs.WebIDL.Generator`（`sharpjs-webidl`，纯 .NET `--from-inventory` + Node 22+ CLI 采集 `node/collect.ts`，无需原生 LibNode/Roslyn），从 `src/SharpJs.Web/webidl/webidl.inventory.json` 实跑生成 22 个 `src/SharpJs.Web/webidl/generate/**/*.cs` 文件（332 规范、3639 声明），直接发射 `[ESHost]`/`[ESInline]`/`[ESName]`；`BindingTable.Default` 清零（**0 项**），10 个 `src/SharpJs.Bindings.Core/module/*Module.cs` 承载全部 **88 项**核心绑定（`MathModule` 16、`StringModule` 22、`StringComparerModule` 2、`ListT1Module` 8、`DictionaryT2Module` 9、`HashSetT1Module` 7、`StackT1Module` 5、`QueueT1Module` 5、`StringBuilderModule` 8、`EnumerableModule` 6）；同步修复 `EnumerableModule` 中 `WhereGen`/`SelectGen` 闭包捕获 `s0` 的 IIFE 封装与 `TrySumI32` 避免对裸 JS `number` 做 `__sjs_unboxAny`。
    - **M5 基线（2026-12-22，21 个项目，`global.json` 原生 MTP v2，进程内 `LibNode 26.3.28` / Node.js `26.15.0`，`ICSharpCode.Decompiler 11.3.0.10298`）**：完成 `SharpJs.Compiler` / `SharpJs.Cli` / `SharpJs.Compiler.Tests` 重命名、新增独立 Roslyn IDE 预诊断分析器 `SharpJs.Analyzer`（`SJS0001`–`SJS0003`、`SJS0007`–`SJS0009`、`SJS0014`）及 `SharpJs.Analyzer.Tests`（8 条用例），`dotnet test --solution SharpJs.slnx` 共 70 条用例全绿；WebIDL 采集器 npm 依赖已升至最新（`@webref/idl 3.88.3` 等），`--skip-spec-prose` 试跑生成 350 个规范（仓库快照仍保持 332 个规范）。
  - 偏差登记：核心主干 M0–M5 已全部完成；`Dictionary` 自定义 `IEqualityComparer`（除 `StringComparer.Ordinal`/`OrdinalIgnoreCase` 外）尚未映射；`decimal`/`Span`/`Index`/`Range`/`async` 仍使用 `IrBuilder` 内置运行时降级；`sharpjs-webidl` 离线 `--from-inventory`、`--test-collector`（`{"tests":2}`）与 `--skip-spec-prose` 在线采集路径均已实跑通过，抓取 W3C/WHATWG 源码 XML 正文的默认联网模式尚未实跑；NuGet 打包与 `.github/workflows/ci.yml` 远端实跑留待按需扩展。

### P0 与 P1 回归复验（2026-12-22）

在 Windows x64、.NET SDK `11.0.100`、内嵌 LibNode `26.3.28` 上，用下节的 Release 构建、全量测试、IL 语料自检、双 oracle 和二方差分命令验证 `fddedac` 上的工作区改动。

- 21 个项目构建通过，0 警告、0 错误。分析器 9/9，编译器 97/97，合计 106 通过、0 失败、0 跳过。
- `two-modules` 增至 12 步，新增两次跨模块 `ref` / `in` 调用与写回验证。7 组共 249 步，0 差异，模块图同构、声明一致性与输出确定性检查全部通过。
- `SyntaxCases` 自检通过。12 个 DLL 的 23461 个方法、263426 条指令和 173 个异常区域经 ildasm 与 ILSpy 对照，0 差异、0 未核对。
- 本次未在 Linux 或远端 CI 运行。增量命中检查文件是否存在，不校验产物内容是否经手工修改。

### M6 自举 ES 模块、AST 与验证门禁（2026-12-22）

参考 Jazor 的 `Jazor.CLR/module` 将可复用逻辑写成 C# 模块方法。SharpJs 保留 CIL 类型化栈和 CFG，统一经过 Acornima 1.9.5 构造与打印 ES2022 节点。模块按需编译，直接入口与私有依赖分离。已移除手写运行时函数表、依赖表、JS 常量回读和导出名文本替换。宿主原语只提供属性读写、运算、构造及调用等表达式。

在 Linux x64、.NET SDK 11.0.100、内嵌 LibNode 26.3.28 上实测下节的 Release 构建、测试、差分、覆盖率及 IL 命令。

| 验证 | 本地结果 |
| --- | --- |
| 构建和测试 | 30 项目，0 警告、0 错误。分析器 10/10，编译器 113/113，无跳过 |
| 自举模块 | 116 个公开入口全量编译，验证私有依赖不导出、缺失入口失败、引用读写和普通对象的 `get` 区分 |
| 二方差分 | 8 个专项项目 566 个场景，7 个其他项目 255 个场景。821 个 ID 唯一，逐项 0 差异，模块图、声明和确定性通过 |
| 原生 MTP Cobertura | `SharpJs.Compiler` 行 5159/5585（92.37%），分支 5222/6252（83.53%）。两项阈值均为 70%，单项低于阈值、NaN 和越界报告均被拒绝 |
| IL 校验 | `SyntaxCases` 自检通过。Microsoft ildasm 11.0.1 和 ILSpy 11.3.0.10298 对照 21 个 DLL，23824 个方法、268483 条指令、175 个异常区域，0 差异、0 未核对 |

覆盖率仅统计编译器程序集。全部入口可编译，行为验证范围以差分清单及专项测试为准。本轮未在 Windows 或远端 GitHub Actions 运行。

### M7 双 95% 覆盖率与 2000 个差分场景（2026-12-22）

在 Linux x64 使用 .NET SDK 11.0.100、xUnit v3 4.0.4、Microsoft.Testing.Extensions.CodeCoverage 18.12.0 和内嵌 LibNode 26.3.28 执行下节验证命令。

| 验证 | 本地实测 |
| --- | --- |
| Release 构建 | 33 个项目，0 警告、0 错误 |
| xUnit | 编译器 2386 项，分析器 10 项，共 2396 项通过，0 失败、0 跳过 |
| CoreCLR 与 SharpJs/Node | 18 个项目、2201 个唯一场景，0 差异。模块图、声明与确定性检查通过 |
| 编译器行覆盖率 | 5513/5603，98.39% |
| 编译器分支覆盖率 | 6073/6303，96.35% |
| IL 双 oracle | `SyntaxCases` 自检通过。Microsoft ildasm 11.0.1 和 ILSpy 11.3.0.10298 核对 24 个 DLL 的 23896 个方法、268980 条指令、175 个异常区域，0 差异、0 未核对 |

新增 1380 个差分场景，其中受检类型转换 582 个，数组和间接读写 220 个，字符串切片、索引和范围 566 个，decimal 12 个。所有 2201 个场景均包含在 xUnit 总数中。另有元数据、IL 降级、绑定及运行时边界测试。针对带类型令牌的 IL 指令，统一了 CLR 基元类型全名与签名简写的栈分类和编组规则。

采集时发现同一测试集的部分已执行方法在报告中偶尔显示为零命中。保留原有 `coverage.settings.xml`，仅在覆盖率步骤设置 `DOTNET_TieredCompilation=0` 和 `--parallel none`。最终两次采集的命中数与分母一致。门禁在两项均为 95% 时通过，任一项为 94.999% 或报告含 NaN 时失败。本轮未运行远端 GitHub Actions 及 Windows 环境。

### M7 后架构审查与复验（2026-12-23）

运行时改名和契约收敛后，新增 [40 项源码参照与契约测试](tests/SharpJs.Compiler.Tests/Translation)和 2 项分析器测试。随后为跨模块泛型和别名新增 12 个差分场景、3 项源码参照和 9 项运行器测试。下表反映本次复验。前文关于 `ESImport` 的记录为旧版本历史，迁移说明见 [公开特性与源码参照测试](README.md#公开特性与源码参照测试)。

详见 [架构审查、Jazor 比对及基准](docs/ARCHITECTURE-REVIEW.md)。保留上表的 M7 验收快照。首轮补充 36 个差分场景和 9 项定向测试，续审模块图再补充 20 项测试，源码调试和结构化控制流前两轮共新增 23 项测试。布尔边界与短路循环增加 12 个差分场景和 9 项定向测试。异常与迭代器清理增加 3 个差分场景和 11 项定向测试。跨方法过滤器、跨模块清理和异步循环再增加 15 个差分场景和 6 项定向测试。

| 验证 | Linux x64 本地实测 |
| --- | --- |
| Release 全量构建及测试 | 33 个项目，0 警告、0 错误。编译器 2600 项，分析器 13 项，0 失败、0 跳过 |
| 差分 | 18 个项目，默认与开启源码映射两种模式各 2280 个场景，0 差异。模块图、声明与确定性验证通过 |
| 源码调试 | 59 个模块生成 57 份 Source Map v3。扣除映射注释，两种模式的 JS 逐字节一致。嵌入式 Node 反查 C# 行列和 Chrome 158 调试协议断点通过 |
| 控制流 | 双模式差分后运行 `dotnet run -c Release --file scripts/csharp/inspect-emission.cs`。59 个模块共 698855 字节。仅 `TwoLoopsAndCatch` 的同一保护区含两个循环，使用异常分派器 |
| 编译器原生 MTP Cobertura | 行 6638/6750（98.34%），分支 7588/7829（96.92%），双门禁通过 |
| IL 双重对照 | SyntaxCases 自检通过，24 个 DLL、23961 个方法、269910 条指令、203 个异常区域，0 差异、0 未核对 |
| WebIDL | 采集器 2 项自测通过，离线生成的 22 个文件与工作区逐字节一致 |
| 相同输入的首轮性能对照 | 18 个项目编译中位数 385.816 → 243.616 ms，当前线程托管分配 620546248 → 265038776 B，产物摘要一致 |

### M8 反编译质量与可读 JS

[GOAL §5.3](GOAL.md#53-反编译质量目标m8) 定义验收条件。[ILAst 到 ESTree](docs/ILSPY-ALGORITHM-REVIEW.md) 记录访问器、变换选择和反例。以下结果来自 2026-12-24 的 [集中验证](docs/ILAST-INTEGRATION.md#6-生产接入与验证)。

| 项目 | 交付与验证 |
|---|---|
| 编译器 | [生产会话](src/SharpJs.Compiler/Ir/Decompiler/ILAstSession.cs) 复用 ILSpy 11.3.0.10298。CLI 发布目录与本地 NuGet 消费项目均可运行，MSBuild 增量测试通过 |
| 结构与语义 | 1348 个方法体走 ILSpy，63 个走异常或异步协议路径。19 组语料无保守重读、通用自研回退、栈槽声明和分派。ILSpy 路径无合成标签 |
| 产物 | [普通结构](tests/corpus/readable-structures/golden/) 与 [异步恢复](tests/corpus/async-delegates-generics/golden/) 共四份完整模块 golden。两种模式 70 个 JS 模块，68 份映射配对，除映射尾注外逐字节相同 |
| 验证 | Release 重建零警告、零错误。定向 151 项、全量 3140 项通过。双模式各 2669 个场景通过，含模块图、声明和确定性。四个 DLL 的 5756 条 IL 指令对照无差异 |
| 成本 | 同一批 19 组输入输出缩小 19912 字节，热编译中位数由 197.581 ms 增至 539.328 ms，线程分配上升。详见 [同输入度量](docs/ILAST-INTEGRATION.md#7-同输入度量) |

### M9 统一 ILAst 转换

2026-12-24 完成 [GOAL §10.9](GOAL.md#109-m9-结构与协议验证) 本地验收。详见 [集中验证](docs/ILAST-INTEGRATION.md#8-m9-集中验证)、[节点矩阵](docs/M9-NODES.md) 与 [移植反例](docs/M9-CASES.md)。

| 项目 | 交付与验证 |
|---|---|
| 架构 | 上游 ILFunction 统一提供结构。按 IL 位置绑定验证语义，使用 JS 词法计划生成 ESTree。移除旧结构器和异常分派器。复杂异常和异步状态机使用同一套访问器 |
| 结构与协议 | 100 种节点、145 项机制有明确策略。全语料访问 49 种节点，1572 个方法全部使用常规配置，零栈槽声明、零分派。受限原生 async 和迭代器导出另有行为与拒绝测试 |
| 质量 | Release 重建零警告、零错误。定向 220 项、全解 3349 项通过。行 98.28%，分支 96.38%。普通和映射模式各 20 组 2809 场景，另有 16 个压力场景。21 个程序集 IL 双参考零差异、零未核对 |
| 产物与成本 | 两模式 74 个 JS 模块、72 份映射。CLI 与本地包输出一致。相同输入下 JS 和线程分配分别减少 5.62% 和 10.68%，本轮热编译中位数上升 1.53%。大应用的 Linux x64 glibc、musl 和 QEMU arm64 输出摘要相同 |

### M10 高层 ILAst 与语义验证

2026-12-24 完成 [GOAL §10.10](GOAL.md#1010-m10-高层-ilast-与语义验证) 本地验收。八项工作、支持条件、实测成本和复现命令见 [M10 验收记录](docs/M10-ILAST.md)。

- 常规执行使用 `ilspy-estree-v3`。完整检查管线为局部函数与原生状态机提供证据，验证层保留地址和栈槽分析。
- 21 组语料覆盖 56 种节点和 77 个 JS 模块。普通与映射产物逐字节对照，零栈槽声明、零分派、零保守重读。
- Release 全解 3459 项通过，编译器行覆盖率 98.00%，分支覆盖率 95.66%。23 个程序集 IL 双对照零差异。真实 NuGet 库包含 19 个第三方方法和 3 个类型。

### M11 统一 ILAst 翻译与分派

2026-12-24 完成 [GOAL §10.11](GOAL.md#1011-m11-统一-ilast-翻译与分派) 本地验收。[M11 验收记录](docs/M11-ILAST.md) 逐项列出机制、适用条件、性能与复现方法。

- 原生挂起点与普通表达式共享翻译路径，方法槽解析统一覆盖显式实现、非虚隐藏、委托与约束调用。命名实参、对象、集合及数组恢复保留求值位置。
- 23 组语料实际访问 59 种节点，83 个 JS 模块和 81 份映射通过输出检查。编译器行覆盖率 98.19%，分支覆盖率 96.01%。31 个程序集完成 IL 双对照。
- 大应用与真实库在 LibNode 和三个外部 JS 引擎上均与 CoreCLR 一致。Linux 三种运行环境的编译产物摘要一致。远端 CI 未执行。

### M12 语言覆盖与 ILAst 节点

2026-12-25 完成 3765 项全量测试，两种差分模式各通过 25 组、3129 步。2353 个方法体无栈槽声明、分派循环或保守重读。按 [GOAL §10.12](GOAL.md#1012-m12-语言覆盖与-ilast-节点) 核查八项差距。以 [111 个独立样本](tests/conformance/language/README.md)、[节点矩阵](docs/M9-NODES.md)、完整源码 golden、双模式差分与实际方法访问记录为证据。[验收记录](docs/M12-ILAST.md) 区分 C#、手写 CIL 与运行时验证。

### M13 组合语义与编译覆盖

2026-12-25 完成 [GOAL §10.13](GOAL.md#1013-m13-组合语义与编译覆盖) 本地验收。[96 个审查输入](docs/M13-AUDIT.tsv) 全部通过，连同 M12 基线和 56 个新样本共 263 个独立程序集。全量 4055 项通过。普通与 Source Map 各 26 组、3152 步一致。2550 个方法体零结构回退，合并专项测试后覆盖 [98 种有效节点](docs/M13-NODE-WITNESSES.tsv)。[验收报告](docs/M13-ILAST.md) 记录八项实现、覆盖率、第三方验证及复现步骤。

### M14 编译阶段与共享语义

统一元数据与框架调用的判定依据，拆分验证、ILSpy 变换、结构化方法 IR 和 ESTree 发射。核对公开 API、开放泛型签名、显式拒绝优先级、深继承和槽位投影。复跑 M13 语言与组合语料、双模式差分、完整模块 golden、确定性、覆盖率及 IL 双对照。见 [M14 报告](docs/M14-REFACTOR.md)。

### M15 编译覆盖、生成质量与效率

2026-12-25 完成 [GOAL §10.15](GOAL.md#1015-m15-编译覆盖生成质量与效率) 本地验收。新增 17 个独立输入，复现并修复 6 个编译诊断、5 个静默错译和 1 个运行时错误。280 个输入通过，4099 项测试通过。普通与 Source Map 各 26 组、3158 步一致。2601 个方法体均走标准 ILSpy 路径。固定 M14 输入的两组交错测量、API 增量及边界见 [M15 编译器报告](docs/M15-COMPILER.md)。

### M16 硬编码审计与规则归属

2026-12-25 按 [GOAL §10.16](GOAL.md#1016-m16-硬编码审计与规则归属) 完成本地验收。新增 [源码检查](scripts/csharp/audit-contracts.cs) 与 [7 个契约样本](tests/conformance/language/m16-contracts/)。直接片段匹配违规由 36 降至 0。287 个输入和 4113 项测试通过，两种差分模式各通过 3158 步。9 个产物的可见声明与 M15 一致。范围、保留规则及复现方式见 [M16 清单](docs/M16-CONTRACTS.md)。

### 白名单与 `[Jazor]` 特性收敛（进行中，编号待定）

按 [白名单设计](docs/WHITELIST-DESIGN.md) 分五个阶段执行，状态与证据见该文档 §10。里程碑编号未定，不预先登记为 M17。当前：Phase 1（`15a49e3`）与 Phase 2 完成；Phase 3 的接口声明分派（混合多态）、载体层、8 个接口/只读模块与 30 步 `bcl-interfaces` 差分完成（§10.4）；查表器统一与基类重写链回退、Phase 4 分析器门禁、Phase 5 `manifest` 未开始。覆盖率双 95% 门禁仍未通过（§10.3）。

## 复现与验证命令

源码映射用法见 [README](README.md#源码调试)，双模式差分的第二条命令见 [差分运行器](tests/differential/README.md)。

前置条件：.NET SDK `11.0.100`（`global.json`，已启用 `Microsoft.Testing.Platform`）、随验证项目按 RID 还原的 Microsoft `ildasm`（`--ildasm=<path>` 或 `ILDASM`）；JS 执行统一使用进程内 `Microsoft.JavaScript.LibNode` 26.3.28（Node.js 26.15.0，无需本机 `node`；仅刷新 WebRef 依赖需 `pnpm`）。从仓库根目录运行：

```sh
# 构建解决方案（46 个项目，含白名单生成器、SharpJs.Analyzer 与进程内 LibNode 宿主 SharpJs.NodeHost）
dotnet build SharpJs.slnx -c Release

# 检查编译器源码契约边界（直接签名片段审计，CI 必跑）
dotnet run --file scripts/csharp/audit-contracts.cs -c Release

# 运行 WebIDL 采集器自测
dotnet run --project src/SharpJs.WebIDL.Generator -c Release --no-build -- --test-collector

# 从已提交的 WebIDL inventory 离线重新生成 SharpJs.Web/webidl/generate
dotnet run --project src/SharpJs.WebIDL.Generator -c Release --no-build -- --from-inventory src/SharpJs.Web/webidl/webidl.inventory.json --out src/SharpJs.Web/webidl

# 生成声明式绑定清单与骨架
dotnet run --project src/SharpJs.Cli -c Release --no-build -- manifest <TypeName> --out <dir> --framework

# 运行全量测试（xUnit v3 4.0.4 / 原生 MTP v2；可选设 SHARPJS_VISITS 输出节点访问记录）
dotnet test --solution SharpJs.slnx -c Release --no-build

# 双模式二方差分（普通与 Source Map 模式，各 26 组 3158 步；预期退出码 0：status=PASS）
dotnet run --project tests/differential/Differential -c Release --no-build -- run --no-build --out artifacts/plain/coreclr
dotnet run --project tests/differential/Differential -c Release --no-build -- run --no-build --source-map --out artifacts/maps/coreclr

# 检查双模式生成结构、ESTree 确定性及 98 种有效 ILAst 节点覆盖
dotnet run --file scripts/csharp/inspect-emission.cs -c Release -- artifacts/plain/sharpjs artifacts/maps/sharpjs
dotnet run --file scripts/csharp/measure-estree.cs -c Release > artifacts/first.jsonl
dotnet run --file scripts/csharp/measure-estree.cs -c Release > artifacts/second.jsonl
dotnet run --file scripts/csharp/check-ilast.cs -c Release -- artifacts/first.jsonl --tests artifacts/test-visits.json

# 运行 287 个独立 C# 语言样本对照 CoreCLR 与 LibNode
dotnet run --file scripts/csharp/check-language.cs -c Release -- --out artifacts/language

# 运行大应用与未修改第三方程序集双端对照（可选传 node=node 等参数给 check-engines.cs 做多引擎复验）
dotnet run --project tests/conformance/large-app/Compare -c Release --no-build -- run --no-build --rounds 3 --out artifacts/app
dotnet run --project tests/conformance/real-library/RealLibraryCompare -c Release --no-build -- run --no-build --rounds 3 --out artifacts/library

# 采集编译器覆盖率并执行两个 95% 门槛
DOTNET_TieredCompilation=0 dotnet test --project tests/SharpJs.Compiler.Tests/SharpJs.Compiler.Tests.csproj \
  -c Release --no-build --parallel none \
  --coverage --coverage-settings tests/SharpJs.Compiler.Tests/coverage.settings.xml \
  --coverage-output-format cobertura --coverage-output coverage.cobertura.xml
dotnet run --file scripts/csharp/check-coverage.cs -- TestResults/coverage.cobertura.xml

# IL reader 语料自检
dotnet run --project tests/conformance/il-reader/corpus/SyntaxCases -c Release --no-build

# 双 oracle 对照（Microsoft ildasm 11.0.1 + ILSpy 11.3.0.10298，共 35 个 DLL，与 .github/workflows/ci.yml 同步）
dotnet run --project tests/conformance/il-reader/IlReaderConformance -c Release --no-build -- \
  src/SharpJs.Web/bin/Release/net11.0/SharpJs.Web.dll \
  src/SharpJs.Bindings.Core/bin/Release/net11.0/SharpJs.Bindings.Core.dll \
  src/SharpJs.Runtime/bin/Release/net11.0/SharpJs.Runtime.dll \
  tests/conformance/il-reader/corpus/SyntaxCases/bin/Release/net11.0/SyntaxCases.dll \
  tests/conformance/il-reader/corpus/GraphCases/bin/Release/net11.0/GraphCases.dll \
  tests/conformance/il-reader/corpus/LegacyInterface/bin/Release/netstandard2.0/LegacyInterface.dll \
  tests/conformance/large-app/LargeApp/bin/Release/net11.0/LargeApp.dll \
  tests/conformance/real-library/RealLibrary/bin/Release/net11.0/RealLibrary.dll \
  tests/conformance/real-library/RealLibrary/bin/Release/net11.0/Fastenshtein.dll \
  tests/corpus/greetings/bin/Release/net11.0/Greetings.dll \
  tests/corpus/two-modules/bin/Release/net11.0/TwoModules.dll \
  tests/corpus/numerics-and-objects/bin/Release/net11.0/NumericsAndObjects.dll \
  tests/corpus/exceptions/bin/Release/net11.0/Exceptions.dll \
  tests/corpus/async-delegates-generics/bin/Release/net11.0/AsyncDelegatesGenerics.dll \
  tests/corpus/bcl-bindings/bin/Release/net11.0/BclBindings.dll \
  tests/corpus/extensions/bin/Release/net11.0/Extensions.dll \
  tests/corpus/readable-structures/bin/Release/net11.0/ReadableStructures.dll \
  tests/corpus/ilspy-adoption/bin/Release/net11.0/ILSpyAdoption.dll \
  tests/corpus/high-level/bin/Release/net11.0/HighLevel.dll \
  tests/corpus/suspension/bin/Release/net11.0/Suspension.dll \
  tests/corpus/m11-semantics/bin/Release/net11.0/m11-semantics.dll \
  tests/corpus/m12-types/bin/Release/net11.0/m12-types.dll \
  tests/corpus/async-m12/bin/Release/net11.0/async-m12.dll \
  tests/corpus/m13-composition/bin/Release/net11.0/m13-composition.dll \
  tests/corpus/scenario-*/bin/Release/net11.0/scenario-*.dll

# 编译发射 ES2022 .js + .d.ts + runtime.mjs
dotnet run --project src/SharpJs.Cli -c Release --no-build -- emit tests/corpus/greetings/bin/Release/net11.0/Greetings.dll --framework --out out/greetings
dotnet run --project src/SharpJs.Cli -c Release --no-build -- emit tests/corpus/two-modules/bin/Release/net11.0/TwoModules.dll --framework --out out/two-modules

# CLI 根扫描与可达性
dotnet run --project src/SharpJs.Cli -c Release --no-build -- scan tests/corpus/greetings/bin/Release/net11.0/Greetings.dll
dotnet run --project src/SharpJs.Cli -c Release --no-build -- scan tests/corpus/two-modules/bin/Release/net11.0/TwoModules.dll
dotnet run --project src/SharpJs.Cli -c Release --no-build -- scan tests/corpus/greetings/bin/Release/net11.0/Greetings.dll --framework --verbose --out scan-greetings.txt
```
