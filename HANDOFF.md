# 工作交接

## 2026-12-23 白名单与宿主迁移

以 [GOAL §8](GOAL.md#8-绑定治理m5) 为准。已有项目构建时生成的白名单、34 份同步投影、四个 BCL 模块的同步入口和 15 条切片相关 Compile 映射。两组定向差分共 179 个场景通过。本轮按要求未跑整套测试。同步命令、限制与验证范围见 [迁移记录](docs/JAZOR-ECMASCRIPT-REUSE.md)。后续优先继续收敛异步、异常和 Span 的类型分支。

**2026-12-23 · `master` · [GOAL v0.5](GOAL.md) · [ROADMAP.md](ROADMAP.md)**

**SharpJs** 是一个独立的 **CIL→JavaScript 编译器**（模块契约参考 Jazor）。此前 GOAL v0.10（C# 对象图与编译期释放）与旧 `plan/00–13` 拆分计划已退役，历史保留在 Git 中。

## 1. 当前状态

运行时项目、程序集和命名空间改为 `SharpJs.Runtime`。C# 方法使用 PascalCase，默认以方法名导出。业务代码公开特性仅有 `ESModule`、`ESName`、`ESInline`。原有三个 `ESImport` 桥接改为直接调用。外部绑定通过 `manifest` 生成内部声明与脚手架，显式指定 `--binding`。旧版特性清单仅作历史记录。

本轮修复公开泛型导出的调用名和声明名不一致的问题。同模块、跨模块及委托调用共用一个导出，私有泛型仍按类型实参特化。差分运行器按 C# 签名选择重载，独立读取字段、属性和访问器的 `ESName`。新增 12 个差分场景、9 项运行器测试和 3 项源码参照测试。

[源码参照与契约测试](tests/SharpJs.Compiler.Tests/Translation)共 44 项。可先看 [ModuleTests](tests/SharpJs.Compiler.Tests/Translation/ModuleTests.cs) 中跨模块调用、重载和字段读写的 C# 与 JS 对照。验证结果见 [ROADMAP](ROADMAP.md#复现与验证命令)。

本轮新增 15 个差分场景和 6 项定向测试。修复同步跨方法、跨模块过滤器晚于清理执行的问题，并恢复 `LoopAwaitSum` 的原生循环。原有 5 处分派器已消除，新增的双循环用例 `TwoLoopsAndCatch` 仍走两遍分派。分派器先完成本地捕获，避免误触发外层过滤器。若异常跨越分派器、宿主 JS 或独立运行时，外层过滤器与内层清理的全局顺序仍有限制。详见[异常处理和迭代器清理](docs/ARCHITECTURE-REVIEW.md#异常处理和迭代器清理)。

上一轮恢复原生 `try/catch/finally`，修复 `throw null` 的捕获类型及 LINQ 迭代器清理，增加 3 个差分场景和 11 项定向测试。

前轮新增共享前向跳转、组合短路循环和循环中段提前返回。修复布尔返回值、字段、异步结果和数组与声明不一致的问题，运行器新增严格布尔类型检查。

可选 `--source-map` 或 `SharpJsSourceMap=true` 读取外置及嵌入式 Portable PDB。调试产物包含文档路径，默认关闭。两种模式均通过 2280 个差分场景，Chrome 调试协议断点实测通过。详见 [源码调试和控制流](docs/ARCHITECTURE-REVIEW.md#源码调试和控制流)。

2026-12-23 完成 [架构审查与 Jazor 比对](docs/ARCHITECTURE-REVIEW.md)。修复浮点分支及饱和转换、字面量字段、命名与重载、模块图、程序集解析及增量命中问题，新增 36 个差分场景和 9 项定向测试。相同的 18 组输入下，首轮元数据与绑定优化使编译耗时中位数下降 36.9%，线程托管分配下降 57.3%。基准见 [measure-compiler.cs](scripts/csharp/measure-compiler.cs)。留意用户模块导出名转义和增量戳格式的变化。

### 本轮吸收 Jazor 的实现

- 每个文件使用完整 `ModuleDocument`。先分析最终 ESTree 的本地静态依赖，再由 Acornima 一次打印。新增 `CompilationResult.ModuleDependencies` 供调用方查看包含内部类型、绑定和运行时的有序依赖边。差分运行器重新解析输出，独立检查这张图，并保留原有业务模块同构断言。
- 本次续审新增 20 项测试，补齐静态调用独占的内部类型、自举绑定引用内部类型、间接 TLA 循环、静态构造函数读字段、再导出与路径转义。详见 [模块图验证](docs/ARCHITECTURE-REVIEW.md#整模块发射和初始化图)。

- 引入 `Acornima.Extras` `1.9.5`，形成 `CIL → typed stack IR/CFG → ESTree/Acornima → JavaScript` 分层。控制流和异常语义保留在 IR，导入、调用、内联表达式、委托函数指针和运行时辅助调用使用 AST 节点构造。
- 导入优先使用原名，冲突时使用稳定的 `_<hash>` 本地别名，仍冲突时追加 `$1`、`$2`，解决跨模块同名方法与参数遮蔽。`.d.ts` 和导出名不变。
- `[ESInline]` 和 `BindingOp.Inline/Alias` 通过 Acornima 解析和 AST 替换占位符。字符串字面量中的 `__arg1` 不再误替换，无效模板产生 `SJS0015`。分析器与 CIL 编译器共用校验逻辑。
- `two-modules` 差分语料补充同名 `Peek` 方法和跨模块委托调用。
- 差分 runner 使用 Acornima AST 校验全部 `.js`/`.mjs` 产物、模块图和导出面，不再用正则解析 JavaScript。

| 项 | 状态 |
|---|---|
| 设计 | [GOAL.md](GOAL.md) v0.5（SharpJs 第一人称；**O1–O8 全部关闭**；已补齐 CoreLib 截断、`BigInt` 64 位截断/`nint`/`byref`/最小 RTA/CFG 兜底/重载 `SJS0008`/装箱/`null`/TDZ 七项契约） |
| 路线图 | [ROADMAP.md](ROADMAP.md)（M0–M7 已完成） |
| 编译器源码 | `SharpJs.Compiler` 从 CIL 构建类型化 IR、CFG 和 Acornima AST。`SharpJs.Web` 提供契约及宿主投影，`SharpJs.Runtime` 和 `SharpJs.Bindings.Core` 分别提供运行时模块与 89 项核心 BCL 绑定。分析器和编译器共享内联模板校验 |
| 验证代码 | 33 个项目，2613 项测试通过，含 18 组共 2280 个差分场景。24 个 DLL 通过 IL 对照，行覆盖率 98.34%，分支覆盖率 96.92%。复现命令见 [ROADMAP.md](ROADMAP.md) |
| 工具链 | `global.json` 钉定 .NET SDK `11.0.100` 并启用原生 `Microsoft.Testing.Platform`（`xunit.v3 4.0.4` / `xunit.runner.visualstudio 4.0.2`），目标 TFM `net11.0`（C# 15 / `TreatWarningsAsErrors`）；JS 执行统一使用进程内 `Microsoft.JavaScript.LibNode` 26.3.28（Node.js 26.15.0），无本机 `node` 依赖 |

## 2. 最近完成项

**2026-12-23 · P0 与 P1 回归修复**

- 编译器和分析器共享路径校验与冲突检测规则，覆盖声明文件和文件与目录重名。生成 ESM 导入时按路径段编码特殊字符。
- `byref` 使用 `$isRef` 标记。跨模块 `ldsflda` 记录字段导入、可写字段 setter 和模块依赖，覆盖同名字段、只读字段与 `SJS0013`。
- 增量缓存区分入口 DLL、绑定顺序以及 `--ref` 解析的传递依赖。编译成功后，写入前使旧哈希失效，增量模式清理不再产出的文件。复验命令、结果与限制见 [ROADMAP.md](ROADMAP.md)。

1. **新增独立 Roslyn IDE 预诊断分析器 `SharpJs.Analyzer` 与重命名 `SharpJs.Compiler` / `SharpJs.Cli` / `SharpJs.Compiler.Tests`（已完成，2026-12-22）**：
   - 将 `SharpJs.Cil` → `SharpJs.Compiler`、`SharpJs.Cil.Cli` → `SharpJs.Cli`（保持 `<AssemblyName>sharpjs</AssemblyName>`）、`SharpJs.Cil.Tests` → `SharpJs.Compiler.Tests`，更新 64 个文件并验证零 `SharpJs.Cil` 残留。
   - 新增 `src/SharpJs.Analyzer`（`netstandard2.0`、`EnforceExtendedAnalyzerRules=true`、`Microsoft.CodeAnalysis.CSharp/Analyzers 5.13.0`，不引用 `SharpJs.Compiler` 以保持 D8 零 Roslyn 边界）：`ModuleContractAnalyzer`（`SJS0001`–`SJS0003`、`SJS0007`–`SJS0009`，含 `[JSImport]` 与 `[ESModule]` 方法体内的阻塞式 `Task.Wait`/`WaitAll`/`WaitAny`/`Result`/`GetResult()` 检查，不误报 `await` 与非模块代码）与 `ContractAttributeAnalyzer`（`SJS0014`，检查 `[ESImport]`/`[ESInline]`/`[ESBinding]`/`[ESName]` 空/空白参数，允许枚举成员 `[ESName("")]`）。在 `build/SharpJs.targets` 中自动注册 `<Analyzer>`（支持 `<SharpJsAnalyzerEnabled>false</SharpJsAnalyzerEnabled>` 关闭）。
   - 新增 `tests/SharpJs.Analyzer.Tests`（8 条用例，含命名实参 `NameColon` 与属性访问器/保留字 `SJS0008` 检查），并在 `SharpJs.slnx` 中登记（21 个项目）。复验（含审计修复：`ModuleScanner` 空白路径 `IsNullOrWhiteSpace`、`ContractAttributeAnalyzer` `NameColon`、`ModuleContractAnalyzer` 标识符转义、`ci.yml` 移除 `setup-node@v4` 并补齐双 oracle 12 DLL 及全量文档同步）：21 项目 `0 个警告`、`0 个错误`（`00:00:09.46`）、MTP 全量测试 `70/70` 通过（`SharpJs.Analyzer.Tests` 8/8 + `SharpJs.Compiler.Tests` 62/62，`13s 502ms`）；此前重命名验证已完成 `Differential` 7 语料 246 步 0 差异与 12 DLL `IlReaderConformance` 0 差异。
2. **全量依赖升级至最新版本并切换原生 MTP v2（已完成，2026-12-22）**：
   - **NuGet**：`Microsoft.JavaScript.NodeApi` `0.9.39 → 0.9.47`、`Microsoft.JavaScript.LibNode.{win-x64,win-arm64,linux-x64,linux-arm64}` `[26.0.18] → [26.3.28]`（Node.js `26.15.0`）、`ICSharpCode.Decompiler` `11.2.0.10050 → 11.3.0.10298`、`xunit.v3` `3.2.2 → 4.0.4`、`xunit.runner.visualstudio` `3.1.5 → 4.0.2`（`Microsoft.NET.Test.Sdk` `18.13.0` 已是最新）。因 `xunit.v3 4.0.4` 默认切换至 `xunit.v3.mtp-v2`，在 `global.json` 增加 `"test": { "runner": "Microsoft.Testing.Platform" }`，并将 `.github/workflows/ci.yml`、`AGENTS.md`、`ROADMAP.md` 测试命令更新为 `dotnet test --solution SharpJs.slnx -c Release --no-build`。
   - **npm（`src/SharpJs.WebIDL.Generator/node`）**：`@webref/css` `8.7.4 → 8.8.4`、`@webref/events` `1.25.1 → 1.30.1`、`@webref/idl` `3.83.1 → 3.88.3`、`@webref/xref` `1.2.16 → 1.2.30`、`parse5` `8.0.1 → 8.1.1`、`typescript` `5.9.3 → 7.1.2`（`webidl2` `24.5.0` 已是最新），同步更新 `collect.ts` 内 4 处 WebRef 版本常量与 `pnpm-lock.yaml`（未覆盖仓库已提交的 `src/SharpJs.Web/webidl/` 332 规范快照）。
   - **复验**：19 项目 `dotnet build SharpJs.slnx -c Release` `0 个警告`、`0 个错误`（`00:01:23.40`）；`dotnet test --solution SharpJs.slnx -c Release --no-build` `61/61` 通过（`18s 649ms`）；`Differential` 7 语料 246 步 0 差异（退出码 `0`，`status=PASS`）；`IlReaderConformance` 12 DLL（23458 方法、263407 指令、173 异常区域，0 差异 0 未核对）；`sharpjs-webidl --test-collector` 返回 `{"tests":2}`；`--skip-spec-prose` 试跑输出至临时目录并成功生成 **350** 个 WebIDL 规范绑定（较旧快照 332 个新增 18 个）；`dotnet list SharpJs.slnx package --outdated` 与 `pnpm outdated` 均确认零待更新包。
3. **迁移至进程内 `Microsoft.JavaScript.LibNode`（`SharpJs.NodeHost`，已完成，2026-12-22）**：彻底消除全部 4 处本机 `node` CLI 调用（`NodeWebIdlCollector`、`Differential/SharpJsLeg`、`M2CompilerTests`、`M3ExceptionTests`），且直接在调用方**同一进程**内运行 JS（无子进程开销与管道 IPC，仅移除原隔离 `SharpJs.NodeHost.Worker`）。`src/SharpJs.NodeHost` 引用 `Microsoft.JavaScript.NodeApi 0.9.39` + `Microsoft.JavaScript.LibNode.{win-x64,win-arm64,linux-x64,linux-arm64} 26.0.18`，进程级共享 `Lazy<NodeEmbeddingPlatform>`，每次执行独立 JS 线程并按执行隔离 `StringBuilder` 捕获 `process.stdout`/`stderr` 与 `console.*`（不修改全局 `Console.Out`/`Error` 或进程 `cwd`），支持 `CancellationToken` 终止事件循环；经 `node:module._compile` 提供真实动态 ESM `import()`（绕过 embedder 仅解析 builtin 的限制）。仅在 3 个实际嵌入 `LibNode` 的 Windows 宿主项目（`SharpJs.WebIDL.Generator`、`Differential`、`SharpJs.Compiler.Tests`）设置 `<CETCompat>false</CETCompat>`（`SharpJs.Compiler`/`SharpJs.Cli`/`SharpJs.Web`/`SharpJs.Bindings.Core` 不受影响）。复验：19 项目 `0 个警告`、`0 个错误`（`24.49 s`）、61/61 单测全过（`15 s`）、`Differential` 7 语料 246 步 0 差异（退出码 `0`，`status=PASS`）、`sharpjs-webidl --test-collector` 返回 `{"tests":2}`。
4. **打通 `sharpjs-webidl` 在线采集路径（`node/collect.ts`，已完成，2026-12-22）**：在 `src/SharpJs.WebIDL.Generator/node` 执行 `pnpm install --frozen-lockfile`（安装 `@webref/css 8.7.4`、`@webref/events 1.25.1`、`@webref/idl 3.83.1`、`@webref/xref 1.2.16`、`parse5 8.0.1`、`typescript 5.9.3`、`webidl2 24.5.0` 共 11 包，`7m 39.8s`），并将 `node_modules/` 加入 `.gitignore`。为适配 Node 26 原生 strip-only TypeScript 运行（无需 `tsc`/LibNode）：将 `collect.test.ts` 导入改为 `./collect.ts`，将 `collect.ts` 中 `XrefCatalog` 与 `SpecificationSourceCatalog` 两处参数属性改写为显式字段赋值。实跑复验：`--test-collector` 返回 `{"tests":2}`；`--skip-spec-prose` 14s 完成 332 文件 / 3639 声明 / 152 事件目标采集与 22 个 `.cs` 文件生成，非 `///` 代码行与已保存快照 **22/22 全部逐行一致**（含 `Interfaces.cs` 54449 行、10 文件逐字节一致，另 12 文件仅因 `--skip-spec-prose` 省略 W3C/WHATWG 源码 XML 正文）。
5. **契约命名空间统一为 `SharpJs.Web` + 移植 WebIDL 生成器并接入 `SharpJs.Web`（已完成，2026-12-22）**：
   - 将 `BindingOp`、`[ESModule]`、`[ESImport]`、`[ESInline]`、`[ESBinding]`、`[ESBindingType]`、`[ESHost]`（扩展至 `Interface`）统一迁入 `namespace SharpJs.Web;`（并新增 `[ESName]`）；`BclBindings.cs` 与 `Extensions.cs` 通过 `using Math = System.Math;` / `using Range = System.Range;` 消歧。
   - 新增项目 `src/SharpJs.WebIDL.Generator`（`sharpjs-webidl`，18 号项目）：基于 Jazor `ECMAScript.WebIDL.Generator` 移植，去掉 `Microsoft.JavaScript.NodeApi`/`LibNode`/`@pnpm/napi`/`CETCompat=false` 与 Roslyn 依赖；`--from-inventory` 为纯 .NET，`collect` 经 Node 22+ CLI 调用 `node/collect.ts`；发射器直接产出 `namespace SharpJs.Web;`（及 `CSS`/`GPUBufferUsage`/`WebAssembly`/`TestUtils`）+ `[ESHost]` + `[ESInline]`（含可选默认参数 `(__argN ?? undefined)`、变参 `...__argN`、索引器、deleter 与联合尾重载）+ `[ESName]`（移除 `[Description("@#...")]` / `[Category]` / `[String]` / `[Jazor]`）。
   - 复制 Jazor WebIDL 快照 `src/SharpJs.Web/webidl/webidl.inventory.json` 与 `documentation/mdn.json`，补充 `Number` 值类型与 `internal/WebIdlTypes.cs`（`BigInt`/`PromiseResult<T>`/`ArrayBuffer`/`SharedArrayBuffer`/`DataView`/TypedArrays/`WindowProxy`/`IBufferSource`），实跑 `--from-inventory` 生成 **22 个** `src/SharpJs.Web/webidl/generate/**/*.cs` 文件（332 规范、3639 声明）并零警告编译进 `SharpJs.Web.dll`。
   - 新增 `SelfHostedBindingTests.Compile_WebIdlHostTypes_EmitInlineJsWithoutTypesJs` 验证 `URL`/`Headers`/`WindowRef.Fetch` 直接发射 `new URL(s0, (s1 ?? undefined))`、`.href`、`.append(`、`.fetch(`、`.get(` 且无 `__types.js`/`__bindings.js`。
   - 复验：18 项目 `0 个警告`、`0 个错误`（`2.63 s`；测试工程增量编译 `1.10 s`）、61/61 单测全过（`14 s`）、`IlReaderConformance` 12 DLL（**23458 方法、263407 指令、173 异常区域**，其中 `SharpJs.Web.dll` 22491/248707，0 差异 0 未核对）、`Differential` 7 语料 246 步 0 差异（退出码 `0`，`status=PASS`）。
6. **特性前缀重命名 `ECMAScript*` → `ES*`（已完成，2026-12-22）**：重命名特性前缀为 `[ESModule]`（`ESModuleAttribute.cs`）、`[ESImport]`、`[ESInline]`、`[ESBinding]`、`[ESBindingType]`、`[ESHost]`（命名空间现已按第 5 条统一为 `SharpJs.Web`）。
7. **新增 `SharpJs.Web` 宿主投影库 + 全量 59 项 BCL 绑定迁入 `SharpJs.Bindings.Core`（已完成，2026-12-22）**：一期新增 `src/SharpJs.Web`（契约特性位于 `namespace ECMAScript;`，新增 `[ESHost]` 并放宽 `[ESInline]` 至 `Method | Constructor`；`namespace SharpJs.Web;` 下提供 13 个框架无关 ES2022 宿主投影文件：`Array`/`Console`/`Date`/`Error`/`JSON`/`Map`/`Math`/`Number`/`Object`/`Promise`/`RegExp`/`Set`/`String`，避开与 `System.*` 的 `CS0104` 冲突），并在 `BindingScanner`、`BindingTable`、`IrBuilder.LowerNewObj` 与 `IncrementalCache` 中接入 `SharpJs.Web.dll` 扫描/截断/哈希与内联构造/实例/属性支持；二期将 `BindingTable.Default` 剩余全部 59 项 BCL 绑定迁移为基于 `SharpJs.Web` 的 C# 自举模块，`BindingTable.Default` 现已清零（`0` 项），10 个 `module/*Module.cs` 共承载 **88 项**核心绑定（`MathModule` 16、`StringModule` 22、`StringComparerModule` 2、`ListT1Module` 8、`DictionaryT2Module` 9、`HashSetT1Module` 7、`StackT1Module` 5、`QueueT1Module` 5、`StringBuilderModule` 8、`EnumerableModule` 6）。期间由差分捕获并修复 `EnumerableModule` 两处自举缺陷：`WhereGen`/`SelectGen` 缺少 IIFE 导致闭包捕获被覆盖的栈槽 `s0`（`RangeError`），以及 `CheckedSumI32` 返回裸 JS `number` 后 `(int)sum` 触发 `__sjs_unboxAny` `InvalidCastException`（改为 `TrySumI32` + `ResultOk` + `ResultInt`）。复验：17 项目 `0 个警告`、`0 个错误`（`3.78 s`）、60/60 单测全过（`13 s`）、`IlReaderConformance` 12 DLL（984 方法、14780 指令、173 异常区域，0 差异 0 未核对）、`Differential` 7 语料 246 步 0 差异（退出码 `0`，`status=PASS`）。
8. **全量重命名为 SharpJs + `runtime.mjs` BCL 绑定统一 `_<hash>` 与 JSDoc（已完成，2026-12-22）**：仓库溶液、工程、命名空间、MSBuild 目标（`SharpJs.targets`）、诊断码（`SJS0001`–`SJS0013`）、运行时辅助前缀（`__sjs_*`）、CI 与全部文档统一重命名为 `SharpJs`（工作区根目录待用户关闭编辑器后自行重命名）；`BindingTable.Default` 59 项 BCL 绑定导出在构造时幂等归一化为 `JsNaming.HashName(fullSignature)`（`_` + 16 位 SHA-256 hex）并在 `runtime.mjs` 附带 JSDoc（完整签名、`FidelityNote`、`Diff`），`__sjs_*` 保留短语义名。复验：16 项目 `0 个警告`、`0 个错误`（`2.84 s`）、59/59 单测全过（`13 s`）、`Differential` 7 语料 246 步 0 差异（退出码 `0`，`status=PASS`）。
9. **通用开放泛型模板匹配（零硬编码类型名单，已完成，2026-12-22）**：新增 `SignatureTemplate`（递归解析 `generic<N>`、`instance`、顶层空白分隔、嵌套泛型、数组/`&`/`*` 后缀及任意类型/方法形参名），删除硬编码 6 个集合类型的 `TryNormalizeGenericKey`；按精确命中 > 最多具体节点 > 最少绑定变量 > 字典序确定性匹配，修正同参数个数重载误配（如 `Dictionary<K, V>::.ctor(int32)` 不再误配 `IEqualityComparer<K>`）；为 `BindingTable.Default` 的 5 条泛型 `Enumerable` 绑定补齐 `generic<1>`/`generic<2>`；`BindingTable` 自动提取带绑定 `.ctor` 的声明类型基名至 `_boundCtorTypeBases` 接入 `IsRuntimeInterceptedType`（任意外部 `module/*T1Module.cs` 无需改编译器即可拦截 `System.Collections.dll` 等程序集内的类型）；新增 `Naming.TypeWithArgs` 修复 `IrBuilder` / `ReachabilityAnalyzer` 在解析到 `MethodDefinition` 时丢失闭泛型实参的隐患。复验：16 项目 `0 个警告`、`0 个错误`（`3.47 s`）、59/59 单测全过（`12 s`）、`Differential` 7 语料 246 步 0 差异（退出码 `0`，`status=PASS`）。
10. **对齐 Jazor 清单驱动脚手架与全链路 `_<hash>` 命名（已完成，2026-12-22）**：`MathModule.cs`（16 项）与 `StringModule.cs`（13 项）的 29 个 `[ESBinding]` C# 入口方法全部改用 `_` + SHA-256 前 8 字节（16 位小写十六进制）并附单行 XML `<summary>`；新增 `BindingManifestGenerator` 与 CLI 子命令 `sharpjs manifest`（`IlReaderConformance` 11 DLL 924 方法 0 差异）。
11. **吸收 Jazor 声明式绑定设计：`BindingOp` + `[ESInline]` + `module/*Module.cs` + `__bindings.js` 短哈希与 JSDoc（已完成，2026-12-22）**：新增 `BindingOp`（`Import`/`Inline`/`Alias`/`Discard`）、1-based `[ESInline]`、`JsNaming.HashName` 与 `__bindings.js` JSDoc（签名、注记、`Source`、`Diff`、`@param`/`@returns`）；活跃绑定总计 **88 项**（59 项原语 + 29 项核心绑定）。
12. **自举字符串全量校验 + `Stack<T>`/`Queue<T>`/`List`/`Dict` 扩展 + `newobj`/RTA 修复（已完成，2026-12-22）**：`BindingTable.Default` 新增 `Stack<T>`（5 项）、`Queue<T>`（5 项）、`List<T>` 扩展（`Contains`/`RemoveAt`/`Clear`）与 `Dictionary<K, V>` 扩展（`Remove`/`Clear`）；修复 `System.Collections.dll` 集合类型被 RTA/`CollectInternalTypes` 误当作内部类发射，以及 `IrBuilder.LowerNewObj` 未在 `IsFrameworkAssembly` 之前优先查找绑定表。
13. **自举绑定扩容 + `HashSet<T>` / `StringBuilder` + `brtrue`/`Object::ToString` 修复（已完成，2026-12-22）**：修复 `IrBranchIf`（`""` 非 `null`）与 `Object::ToString()` 精确类型分发。
14. **声明式自举绑定架构（已完成，2026-12-22）**：`AttributeDecoder` 命名参数、`BindingScanner`、`[ESBinding]`/`[ESBindingType]`/`[ESImport]`、`__bindings.js`、CLI `--binding <dll>` 与 `IncrementalCache` 绑定哈希。
15. **`ReadOnlySpan<char>`/`Index`/`Range`（commit `e236450`）**、**`decimal`/异步扩展（commit `368d84f`）**、**数组与 CI（commit `b7433c2`）**、**M5（commit `11184cb`）**、**M4–M1（commit `3f2f720`）**、**M0 基线（commit `f3bdf47`）**。
16. **M6 自举 ES 模块与 AST（2026-12-22）**。已移除 `RuntimeHelpers.cs`。116 个公开入口及私有依赖位于 `SharpJs.Runtime/RuntimeModule*.cs`。模块只引用 Web，从调用和函数指针递归发现依赖，仅导出使用方需要的入口。LINQ 惰性迭代、委托与 Promise 回调也由 C# 实现。增量输入包含运行时程序集。外部 JS 绑定与宿主表达式在边界解析，常规发射直接构造 AST。
    - M6 版本执行了 Release 构建、123 项测试、821 个带 ID 的差分场景、IL 自检和双 oracle，全部通过。MTP Cobertura 行覆盖率 92.37%，分支覆盖率 83.53%。此前包装 JS 的版本不计入验收。
    - 编译器不要求每个入口都出现在同一份产物。检查 `RuntimeModuleTests` 中的导出面与私有函数断言。检查差分时，`__runner.mjs` 是固定测试脚本，输入在 `__steps.json`。

17. **M7 场景与覆盖率（2026-12-22）**。新增 1380 个场景及 72 项定向测试。`ScenarioTests` 按 ID 分别报告全部 2201 个场景，按项目缓存结果来保留静态状态。失败时可用差分命令指定对应目录复现。
    - 编译器对元数据令牌和签名的基元类型分类现已统一。重点回归文件为 `MetadataBoundaryTests.cs`、`LoweringMatrixTests.cs` 和 `RuntimeBoundaryTests.cs`。
    - 本地 Linux x64 两次原生 MTP 采集均通过双 95% 门槛。采集专用设置与全量差分的 2000 场景下限已纳入 CI。统计范围和命令见 [ROADMAP.md](ROADMAP.md)。

## 3. 后续可选方向

核心主干 M0–M7、数组指令、CI 工作流、`decimal`、异步扩展、`Span`/`ReadOnlySpan`/`InlineArray`/`StringComparer`/`Index`/`Range`、`HashSet<T>`/`StringBuilder`/`Stack<T>`/`Queue<T>`、`SharpJs.Web` 框架无关宿主投影库与 89 项核心 BCL 绑定接入 `SharpJs.Bindings.Core`（`BindingTable.Default` 清零）均已完成。后续可按真实需求推进：
1. 提交当前重命名、`SharpJs.Analyzer` 与审计修复改动并推送（此前基线 `42d049e` 已推送到 `origin/master`）；按需将工作区根目录从 `Disguiser` 重命名为 `SharpJs`，并按需触发 GitHub Actions 实跑。
2. 持续按需扩充 `SharpJs.Web` 宿主方法或运行 `sharpjs-webidl` 刷新 WebRef inventory（依赖已在 `src/SharpJs.WebIDL.Generator/node` 安装；`--skip-spec-prose` 离线直跑 `@webref/*` 已验证通过，抓取 W3C/WHATWG 源码 XML 正文的默认模式尚未实跑），或在 `SharpJs.Bindings.Core/module/` 上继续扩充 BCL 切片（`EqualityComparer<T>`/`IEqualityComparer<T>`、日期时间等）与 NuGet 工具/SDK 打包。

## 4. 复现命令与证据边界

命令见 [ROADMAP.md](ROADMAP.md)。

- `SyntaxCases` / `GraphCases` / `LegacyInterface` 仅作 IL reader 对照与异常形状参考，不是差分语料。
- 异常堆栈保留 JS 引擎格式（不模拟 CoreCLR `StackTrace`）；`Task.Wait` / `Task<T>.Result` 阻塞调用按 GOAL §6.8 拒绝（`SJS0009`）；`Dictionary` 除 `StringComparer.Ordinal`/`OrdinalIgnoreCase` 外的自定义 `IEqualityComparer` 尚未纳入；`.github/workflows/ci.yml` 尚未在远端 GitHub Actions 实跑。
