# M16 硬编码审计与规则归属

2026-12-25，依据 [GOAL §10.16](../GOAL.md#1016-m16-硬编码审计与规则归属)。基线是本轮开始时的 M15 工作树快照，包含此前未提交的 M14、M15 修改。用同一份检查器扫描前后两版生产源码，直接片段匹配违规从 **36 处降至 0 处**。另外保留四处类型语法判断，集中在签名形状解析器内。

## 审计范围与计数

[源码检查器](../scripts/csharp/audit-contracts.cs) 在 [CI](../.github/workflows/ci.yml) 中独立运行。它用 Roslyn 语法树检查 `src/` 下手写 C#，跳过构建目录、依赖目录、生成的 WebIDL 及 `*.g.cs`。基线扫描 326 个文件，本轮扫描 337 个。两版均使用相同的语法选择条件。

| 直接匹配的对象 | M15 | M16 违规 | 本轮处理 |
|---|---:|---:|---|
| `Display` | 27 | 0 | 形状解码和原语身份统一，签名语法仅在边界解释 |
| `FullSignature` | 3 | 0 | 实例性、声明类型、形参及绑定身份分开核对 |
| `DefinitionName` | 1 | 0 | 闭合元组核对定义与元数 |
| 包含 `::` 的成员片段 | 3 | 0 | 使用 Monitor 操作号及 Dispose 声明 |
| `op_` 前缀 | 1 | 0 | 逐个核对已支持的数值接口和运算符 |
| `System.` 前缀 | 1 | 0 | 相等性发现复用元组身份 |

统计单位是 `StartsWith`、`EndsWith` 或 `Contains` 调用点。前面三行按直接接收属性分类，其余按首个字面量实参分类，每处只计一次。`TypeShapeInfo` 仅可直接解释 `[]`、`&`、`*`、`method ` 四种语法。路径比较、用户文本处理、完整绑定签名和规范常量不计入违规。检查器无法证明局部别名、字符串拼接、单独的相等比较或跨阶段语义都正确。下表还包括人工沿调用链审查、未计入这 36 处的项目。

## 规则清单与扩展位置

本节给出当前维护入口。审计前后的计数和文末实测均对应 M16 当时的版本。

| 原有判断及风险 | 规则归属和改造 | 扩展及核对方法 |
|---|---|---|
| BCL 重载按方法名、参数个数补参，容易串用形状相近的重载 | [StringModule](../src/SharpJs.Bindings.Core/module/StringModule.cs) 在各自声明的实现中处理可选参数 | `Split(char, options)` 在调用时传入默认次数，`Split(char, count, options)` 使用显式次数 |
| 日期构造、静态字段与普通调用的返回约定不同 | [DateTimeModule](../src/SharpJs.Bindings.Core/module/DateTimeModule.cs) 与 [GuidModule](../src/SharpJs.Bindings.Core/module/GuidModule.cs) 提供实现。[调用适配](../src/SharpJs.Compiler/Ir/Verification/IrBuilder.Bindings.cs) 区分 `newobj`、已有地址上的 `call .ctor` 和方法返回 | 构造器工厂交付独立值，已有地址仍写回。只读字段的读取不能接管写入 |
| Interlocked 重载的引用参数和返回值可能错配 | [InterlockedModule](../src/SharpJs.Bindings.Core/module/InterlockedModule.cs) 显式声明泛型与具体重载，按完整签名匹配 | 验证引用方向、实参及返回值类型。用相邻重载核对实际实现 |
| 集合游标或谓词依赖容器名称，容易重复求值 | [集合调用](../src/SharpJs.Compiler/Ir/Verification/IrBuilder.Collections.cs) 按工厂和接收者解析游标。[ListT1Module](../src/SharpJs.Bindings.Core/module/ListT1Module.cs) 在 `Find` 声明上请求 `PassResultDefault` | 验证用户 MoveNext、Dispose 不被接管，Find 命中提前停止，未命中返回闭合类型默认值 |
| 可达性与验证分别猜测动态工厂、表达式树和 JSON 回调 | [工厂生成](../src/SharpJs.Bindings.Generator/FactoryDeclarations.cs) 从框架读取开放签名，[WhiteListLookup](../src/SharpJs.Compiler/Bindings/WhiteListLookup.cs) 核对程序集和索引。JSON 根据已识别的操作发现 getter | 先支持实际操作再开放工厂。`Compile()` 和 `Compile(bool)` 分开。用户的 Expression、Binder 仍编译自己的方法 |
| 同名泛型接口、checked 前缀和原语被当成同一操作 | [PrimitiveMath](../src/SharpJs.Compiler/Dispatching/PrimitiveMath.cs) 核对约束、自类型、接口、实参和返回值。编译器和运行时共用 [操作标识](../src/SharpJs.Compiler/Ir/RuntimeOp.cs) | 同一泛型方法对照有符号、无符号和用户实现。新运算须核对受检与普通形式 |
| 指令、表达式树、依赖分析和发射各自维护数值范围 | [NumericConversion](../src/SharpJs.Compiler/Ir/NumericConversion.cs) 以 `ILOpCode` 作为 `IrConvKind` 的数值，同时维护操作和目标类型两个索引，用整数保存溢出界限 | 用 CLR 指令表逐一核对 33 个 `conv.*` 及 IR 种类，另测不存在的指令和无符号源 |
| 用类型显示文本推断原语、数组、指针、可空值和元组 | [TypeShapeInfo](../src/SharpJs.Compiler/Metadata/TypeShapeInfo.cs) 解释非命名类型，[FrameworkTypeInfo](../src/SharpJs.Compiler/Metadata/FrameworkTypeInfo.cs) 按程序集、转发定义和闭合参数比较 | 无元素的公开 TypeInfo 可用于粗分类。解引用必须取得元素。元组字段核对闭合类型，矩形数组保留秩 |
| 凭操作码后缀决定布尔或字节写入，Span 用参数数目识别 | [MemoryAccess](../src/SharpJs.Compiler/Ir/Verification/MemoryAccess.cs) 使用 CLR 操作码值，[MemoryCallMatcher](../src/SharpJs.Compiler/Ir/Verification/MemoryCallMatcher.cs) 检查声明和元素，[PrimitiveStorage](../src/SharpJs.Compiler/Ir/Verification/PrimitiveStorage.cs) 供布局、读写与声明共用 | `stelem.i1` 写 bool 才归一化。`void*`、byref、向量和矩形数组分别核对 |
| 仅凭方法后缀挑 Equals、MoveNext，可能遗漏显式实现 | [MethodDispatch.Protocols](../src/SharpJs.Compiler/Dispatching/MethodDispatch.Protocols.cs) 解析 InterfaceImpl 和 MethodImpl。异步构建器接收发射器按解析结果生成的回调，无框架映像时检查用户元数据中的声明及签名 | 显式 IEquatable 与公开 Equals 分开调用。[状态机测试](../tests/SharpJs.Compiler.Tests/RuntimeBoundaryTests.cs) 用 Advance 实现接口，与同名公开 MoveNext 区分 |
| 泛型内联数组默认取首个类型实参，复制后丢失结构元素标记 | [TypeShape](../src/SharpJs.Compiler/Metadata/TypeShape.cs) 解码唯一实例字段，生成器记录泛型参数位置；[Runtime](../src/SharpJs.Runtime/RuntimeModule.Objects.cs) 递归复制并保留内联数组身份 | [缓冲区语料](../tests/corpus/extensions/InlineBuffers.cs) 交换类型实参，验证嵌套和连续复制的写入隔离；Span.ToArray 仍返回普通数组 |
| 枚举器事件、清理、异步包装器和字符串 switch 依赖签名片段 | [CallTargetFacts](../src/SharpJs.Compiler/Ir/ILAst/Analysis/CallTargetFacts.cs) 读取实例方法及绑定。[SuspensionShape](../src/SharpJs.Compiler/Metadata/SuspensionShape.cs) 区分 Task、ValueTask 和迭代协议。[字符串选择器](../src/SharpJs.Compiler/Ir/Decompiler/ILAstSwitch.cs) 核对已验证的绑定 | `GetEnumerator(mode)` 记录获取事件，模式重写仍要求无参。自定义字符串比较不能被折叠。ValueTask 不接受 Task 引用适配 |
| 多处拆 Roslyn 合成名，容易把同名局部函数合并 | [CompilerGeneratedName](../src/SharpJs.Compiler/Metadata/CompilerGeneratedName.cs) 解析闭包、状态机、局部函数、缓存字段和临时名 | 语法仅筛候选。声明位置、特性、调用和捕获关系仍由验证器决定，PDB 名按作用域选取 |
| IDE 与编译器分别维护契约名、原语和拒绝成员 | [ContractMetadata](../src/SharpJs.Analyzer/ContractMetadata.cs) 复用特性全名，[框架索引](../src/SharpJs.Analyzer/FrameworkWhiteList.cs) 使用同源预检数据和开放模板排序，工厂可编译性由编译器核实 | [分析器测试](../tests/SharpJs.Analyzer.Tests/AnalyzerTests.WhiteList.cs) 对比相邻重载及同名第三方程序集。编译器无 Roslyn 依赖 |
| CLI 帮助、取值与选项消费规则分散 | [Option](../src/SharpJs.Cli/CommandOptions.cs) 和 [Command](../src/SharpJs.Cli/Program.cs) 描述占位符、重复性、必填输出及顺序 | 新选项由命令引用同一描述。验证无参退出码、帮助文本和重复引用目录 |
| WebIDL 的投影、缓冲区和联合名分别维护映射 | [WebIdlTypeCatalog](../src/SharpJs.WebIDL.Generator/WebIdlTypeCatalog.cs) 管理宿主归属及次序，[UnionShapeRegistry](../src/SharpJs.WebIDL.Generator/UnionShapeRegistry.cs) 按命名空间和结构筛选再核对名称 | 保持转换声明顺序。联合名仅在相同或请求名多出 Value 时复用。以库存离线再生成比对 |
| 多个脚本重复维护语料目录、程序集路径和门槛 | [ToolingContract](../scripts/csharp/ToolingContract.cs) 供差分驱动和脚本共用。文件入口使用 shebang，避免首次构建的 CA2266 写入 JSONL | 新语料以 `case.txt` 注册，语言输入按 [清单](../tests/conformance/language/cases.txt) 和 [参数组](../tests/conformance/language/inputs.json) 管理 |

## 调用从声明到发射

1. 生产模块给出完整目标及实现。生成器核实真实契约和映像身份，按[声明职责](WHITELIST-DESIGN.md#声明索引与消费)分流。声明数量只能说明登记范围。
2. 可达性与验证解析实际实现，保留接收者、求值顺序、地址、值复制及返回约定。附加实参依声明构造。方法组与直接调用复用已验证的语义。
3. ILSpy 恢复结构后，通用变换与可选优化在 ILAst 上完成。最终 IR 决定依赖，统一生成 ESTree。产物无需加载 ILSpy。

## 评审时核实的边界

- ECMA-335 指令编码、类型语法、接口槽、默认 Pack 与目标布局由相应解析器解释。Roslyn 合成名依赖编译器版本，更新工具链时复查真实元数据。
- 公开导出和宿主投影按 [GOAL §4](../GOAL.md#4-契约规范) 验证。内部操作号及工具接口可以演进，修改时同步生产者、消费者与测试。生成表和 WebIDL 从源声明维护。
- 升级 ILSpy 时比对反射得到的节点、登记矩阵与实际访问证据。当前门槛见 [GOAL §10](../GOAL.md#10-验证体系)。

## 验收证据

Linux x64，.NET SDK 11.0.100，CoreCLR 11.0.0，ILSpy 11.3.0.10298，嵌入式 Node 26.15.0，外部 Node 26.13.1。IL 双参考使用 Microsoft ildasm 11.0.1 和 ILSpy。

| 检查 | 结果 |
|---|---|
| Release 重建 | 零警告、零错误 |
| 专项与全量 | 专项 76 项通过。全量 4113 项通过，其中 Compiler 4099 项、Analyzer 14 项，零失败、零跳过。专项包含在全量内 |
| Compiler 覆盖率 | 行 98.12%，分支 95.53%，均通过 95% 门槛。M15 分别为 98.32% 和 96.16%，本轮下降 0.20 和 0.63 个百分点 |
| 独立源码 | 普通驱动 287/287，映射路径纳入全量。新增 [7 个样本](../tests/conformance/language/m16-contracts/) 覆盖实参顺序、构造、交换别名、显式相等接口、同名工厂、数值比较和谓词求值次数 |
| 双模式全语料 | 普通和 Source Map 各 26 组、3158 步，CoreCLR 与 JS 一致。模块图、声明和同版重复输出均通过 |
| 生成质量 | 94 个模块、1278583 字节、92 份映射，零栈槽声明、零分派循环。15 份完整 golden 与输出一致 |
| ILSpy | 2601 个方法体，两轮 JSONL 逐字节相同，语料访问 90/98 种有效节点，合并专项访问记录后 98/98 |
| CIL 双参考 | 35 个程序集、26274 个方法、314858 条指令、380 个异常区域，零问题、零未核对 |
| 兼容性 | 对照 M15 的 9 个 Release 产物，用 Roslyn 比较公开和受保护的可见符号声明，零差异。CLI 无参退出码 2，帮助文本逐字节一致。332 份 WebIDL 离线再生成无差异 |
| 端到端 | 大应用和未修改的真实库在 LibNode、Node、JavaScriptCore 和 SpiderMonkey 下均与 CoreCLR 一致 |
| 工具 | 编译与结构测量脚本各短跑一轮，异常测量 21 轮。只验证工具可执行，不据此推断性能提升 |

### 复查时发现的差异

- 首次回归发现带参数的枚举器工厂遗漏获取事件。修正后 [异常协议测试](../tests/SharpJs.Compiler.Tests/NativeExceptionTests.cs) 和全量通过。首次结构比较发现 SDK 的 CA2266 混入标准输出。修正脚本入口后直接比较两份原始文件，无需过滤。
- 结构体构造器工厂返回独立值，写回目标仍按值复制。去掉工厂返回处的重复复制，调整 [composition.js](../tests/corpus/m13-composition/golden/composition.js) 中的一行。其余 14 个 golden 未因 M16 变动。普通模式相对 M15 减少 35 字节。
- 两版运行时的属性访问器数量不同，14 份 runtime.mjs 中 110 个委托方法令牌增加 6。逐项替换该偏移后与 M15 相同。此项仅用于解释跨版本差异。同版确定性使用原始字节。
- [契约测试](../tests/SharpJs.Compiler.Tests/M16ContractTests.cs) 覆盖指令转换、显式重载、类型身份、形状和工厂反例。[共享语义测试](../tests/SharpJs.Compiler.Tests/SharedSemanticsTests.cs) 将生成的调用索引同框架元数据逐条核对。签名覆盖和逐种输入的运行结果分开记录。

## 复现及限制

M16 使用当时的 [M14 验证范围](M14-REFACTOR.md#复现)，输出目录为 `out/m16`。现行全量命令见[路线图](../ROADMAP.md#复现与验证命令)。当时专项另加 M15ResolutionTests、SessionReuseTests、StaticInterfaceDispatchTests、M16ContractTests 和 NativeExceptionTests。全量完成后再合并访问记录。以下命令可单独复查本轮新增检查。

```sh
dotnet run --file scripts/csharp/audit-contracts.cs -c Release
dotnet run --file scripts/csharp/check-language.cs -c Release -- --prefix m16- --out out/m16/m16probe
dotnet run --file scripts/csharp/measure-structure.cs -c Release -- 1
dotnet run --file scripts/csharp/measure-compiler.cs -c Release -- 1
dotnet run --file scripts/csharp/measure-exceptions.cs -c Release -- out/m16/plain/sharpjs/exceptions/exceptions.js
```

源码检查器可接收历史源码目录作为参数，发现违规时返回 1。本地对照使用 `out/m16/snapshot/src` 和 `out/m16/baseline`，普通检出不含这些快照。API 比较只检查声明层面。动态工厂、任意表达式树、内存布局、异步迭代及多任务异常顺序仍有 [已知边界](M15-COMPILER.md#复现与边界)。此次未运行远端 CI、浏览器断点、Windows、macOS、ARM、musl 或 NuGet 漏洞审计。
