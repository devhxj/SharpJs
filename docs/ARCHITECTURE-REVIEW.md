# SharpJs 与 Jazor 架构审查

**历史范围为 2026-12-23 的架构审查。** 下文的管线图、控制流限制和各轮测量均对应当时的实现。后续绑定工作见 [Jazor 迁移记录](JAZOR-ECMASCRIPT-REUSE.md)。M8 的 [ILAst 到 ESTree 设计](ILSPY-ALGORITHM-REVIEW.md) 和 [迁移前实测](ILAST-INTEGRATION.md) 单独记录。

2026-12-23 · SharpJs `master` 基于 `5a62079`，Jazor `main` 基于 `10dc49ac`。两边都包含本地未提交的实现。本文记录工作区快照，设计约束以 [GOAL](../GOAL.md) 为准。Jazor 路径从兄弟仓库 `../Jazor/src/` 起算。本轮读取 Jazor 源码并调用已有 Release 测试程序集中的两项清单断言，未修改或重新构建 Jazor。

## 结论

保留 SharpJs 直接消费实现 DLL 的架构。Jazor 通过自举模块声明支持范围，生成类型表与成员表，让诊断和转译共享同一份规则。SharpJs 还需要把分散在编译器中的 BCL 成员决策迁回声明端。CIL 可以直接表达装箱、取地址、异常表和虚调用，代价是需要自己维护栈、控制流和调试位置。

本次把几项经过验证的做法用到了 SharpJs，包括按作用域处理重名、复用已解析模板，以及校验增量构建产物。续审时已将模块声明和导入收拢到整棵 ESTree，依赖分析和打印读取同一棵树。已沿 IL 偏移保存 Portable PDB 序列点，降级诊断和 Source Map 共享位置。

## 白名单如何支撑 BCL

1. **生成候选项**。`Jazor.CLR.Generator/Program.cs` 枚举 BCL 原始定义，生成模块骨架、签名及 XML 文档。重载、泛型参数、访问器和非常量字段各有身份。此时只知道有哪些成员可供实现。
2. **逐项声明**。`Jazor.CLR/module/*.cs` 将模块路径、类型别名、成员策略和需要执行的 C# 方法体放在一起。按 `ECMAScript.Contract/Op.cs`，能直接使用默认语义的选 `Allowed`，只需改名的选 `Alias`，单表达式选 `Inline`，涉及多步逻辑、校验或异常的选 `Import`。依赖调用点类型或其他编译上下文时才选 `Compile`。未支持项保留 `Discard`。
3. **生成可用表**。`Jazor.Compiler.Generator/Program.cs` 扫描模块和宿主声明，生成 `WhiteList.cs.Generate.cs`、`WhiteList.cs.Compile.cs` 与 `core/SemanticWalker.cs.Generate.cs`。排除 `Discard`，保留导入路径和导出名，生成专用方法分发，并刷新同进程的白名单快照。随后 `ClrRuntimeSelection.cs` 和 `ClrRuntimeCatalogEmitter.cs` 选择实际需要编译的实现和辅助成员，生成运行时模块目录。
4. **使用点查表**。分析器与编译器共用 `WhiteListLookup.cs`。查询处理原始定义、扩展方法、重写链及泛型参数改名，保留匹配到的规范键。类型表控制类型表示，例如 `Dictionary<TKey, TValue>` 映射为 `Map`，`DateTime` 还携带运行时类型及其模块路径。成员表独立决定每个操作，类型命中不会授权全部成员。
5. **生成 AST**。`core/SemanticWalker.cs` 优先尝试已注册的专用编译逻辑，再处理直接内联和成员表。实例映射按约定前置接收者。`Import` 在当前模块登记具名导入并构造调用节点。`Compile` 可利用封闭类型计算 LINQ 的默认值，多个重载可以共用同一实现。

以 `StringModule.cs` 为例，`static readonly string.Empty` 内联为空字符串，`string.Intern` 绑定模块导出，`string.IsInterned` 保留为 `Discard`。查表键是规范签名。由长签名派生的短哈希可作为模块方法名和物理导出名。普通跨模块调用优先沿用合法且无冲突的导出名，导入局部名的分配独立于签名映射。

### 支持面与验证口径

用 Roslyn 解析本地声明及生成表，按精确签名核对。全部 3,079 条可用 CLR 模块成员声明都能在生成表中找到。另有 747 条 `Discard` 声明。生成表共有 116 个类型和 3,085 个成员，包含组件和宿主契约。额外 6 个成员来自 `ECMAScript.Global` 与 `ECMAScript.BigInt`。

| 范围 | Allowed | Alias | Inline | Import | Compile |
| --- | ---: | ---: | ---: | ---: | ---: |
| 类型表 | 14 | 102 | 0 | 0 | 0 |
| CLR 模块可用成员 | 138 | 192 | 952 | 1,774 | 23 |
| 完整成员表 | 138 | 192 | 957 | 1,774 | 24 |

`Jazor.CLR.Test/ClrRuntimeBehaviorTests.cs` 中的 `ScenarioCatalog_HasUniqueIdsAndResolvedImportContracts` 和 `ScenarioCatalog_CoversEveryRuntimeImportContract` 通过。已有 Release 清单的导入签名集合与当前源码生成表一致。2,731 个场景直接涉及 1,716 个导入成员，递归检查参数里的嵌套调用后覆盖 1,774 个。本轮没有执行 Jazor 的 JS 行为套件。该统计以已选模块为范围，无法推算整个 .NET BCL 的覆盖比例。

### SharpJs 的签名与绑定

[BindingManifestGenerator](../src/SharpJs.Compiler/Bindings/BindingManifestGenerator.cs) 从元数据生成候选方法和非常量字段读取签名。[StringModule](../src/SharpJs.Bindings.Core/module/StringModule.cs) 声明 `ldsfld string System.String::Empty` 的内联表达式。[FieldBindings](../src/SharpJs.Compiler/Bindings/FieldBindings.cs) 让可达性分析与 IR 构建按同一键查询，读、写、取地址分别匹配。[源码参照](../tests/SharpJs.Compiler.Tests/Translation/ModuleTests.cs) 和 `Strings.Empty` 差分覆盖该读取。

审查时重点关注编译器和分析器的规则一致性。后续两者已共享构建期生成的白名单。可按签名描述的库行为归入模块，依赖 CIL 上下文的语义由编译器处理。新增支持应同时核对生成清单、调用点输出与行为差分。

## 公开契约和可读转译测试

参考 Jazor 的 `ECMAScript.Contract/attribute/JazorAttribute.cs`，映射规则只在绑定项目内部声明。SharpJs 对外保留 `ESModule`、`ESName`、`ESInline`。Jazor 还通过 `ECMAScriptAttribute` 表达外部模块来源，SharpJs 本轮只处理托管模块的类型化引用，未增加任意第三方包导入特性。

运行时的 121 个公开方法和 1 个私有方法改用 C# 常规名称。例如 `CreateTask` 直接以方法名导出，隐式 CIL 操作通过运行时元数据定位。运行时导出资格由静态方法的可见性决定，最终只导出被请求的入口。LINQ、Span 拼接和字符串比较器直接调用运行时的 C# 实现。模块成员命名表供定义、调用、委托、字段读写与取址共用。

参考 `Jazor.CompilerTest/AstConverterTests.cs` 的完整文本断言，[TranslationTest](../tests/SharpJs.Compiler.Tests/Infrastructure/TranslationTest.cs) 在测试中用 Roslyn 编译真实源码，随后执行生产 DLL 转译流程。目前有 44 项参照与契约测试。完整模块比较暴露出小整数转换成 BigInt 时的冗余操作和反向条件。现直接生成 `1n`，两支都存在时优先打印正向条件。仅当末尾调用的实参是简单参数或常量时才直接代入，重复使用带副作用的表达式仍先求值一次。

### 泛型导出与差分输入

过去 `Identity<int>` 的调用方会请求 `identity__G_int32`，而模块只声明了 `identity`。导出列表随之引用了未声明的标识符。现在根扫描、声明与名称解析共用 `ModuleRecord.IsExport`，公开泛型方法的调用和方法指针都引用同一个导出。私有泛型继续按实参特化。[模块参照测试](../tests/SharpJs.Compiler.Tests/Translation/ModuleTests.cs)逐字检查导入、函数体与泛型声明。

差分运行器曾按反射枚举顺序选择第一个能接收字面量的重载，另一端按方法名和参数个数独立猜测，导致 `Read(7L)` 可能调用整数或字符串重载。现在两端共用选定的输入签名，JS 名称由测试端从反射元数据读取。两端各自执行并比较结果。新增的双模块语料覆盖字段取址、访问器重命名、委托、泛型及无符号 64 位边界。重载匹配范围见[差分运行器说明](../tests/differential/README.md)。

## 从输入到输出

```mermaid
flowchart TD
    A[C# 或其他托管语言] --> B[实现 DLL]
    B --> C[AssemblySet / MetadataReader]
    C --> D[绑定表与模块根]
    D --> E[可达方法、类型实例、模块边]
    E --> F[IL 解码与控制流图]
    F --> G[带类型栈槽的 IR]
    G --> H[模块计划与依赖收集]
    R[Runtime / Bindings.Core] -->|按需读取 CIL| F
    W[Web 宿主投影] -->|解析内联模板| G
    H --> I[Acornima ESTree]
    I --> M[静态依赖图与初始化诊断]
    M --> J[业务模块、内部类型、绑定、运行时]
    H --> K[类型声明]
    J --> L[CoreCLR 与 Node 差分]
    K --> L
```

- [构建入口](../src/SharpJs.Compiler/build/SharpJs.targets) 在 Build 后调用 [CLI](../src/SharpJs.Cli/Program.cs)。`il` 反汇编，`scan` 输出闭包，`emit` 生成文件，`manifest` 生成绑定骨架。IDE 分析器单独注册，不向编译核心引入 Roslyn。
- [SharpJsCompiler.Compile](../src/SharpJs.Compiler/Compiler.cs) 组织绑定、模块扫描、可达性和发射。出现错误时返回空文件集。调用方持有 `AssemblySet` 的生命周期，读取结果中的元数据时仍需保持它打开。
- [可达性](../src/SharpJs.Compiler/Reachability/ReachabilityAnalyzer.cs) 先把导出和静态构造器作为根，再读取方法体、登记字段与类型、截断绑定和扩展虚调用。闭包去重用程序集索引、方法令牌和实例化键。调用边保留调用方信息，多个调用方可以共享一个方法体。
- [IrBuilder](../src/SharpJs.Compiler/Ir/IrBuilder.cs) 读取 IL、划分基本块、验证分支目标和合流栈，生成 [StackIr](../src/SharpJs.Compiler/Ir/Verification/StackIr.cs)。一个栈槽可在不同指令间复用。闭包捕获、引用取址和异常入口都必须考虑值何时会被覆写。
- [JsEmitter](../src/SharpJs.Compiler/Emit/JsEmitter.cs) 收集模块、类型、绑定和运行时依赖，检查循环，按需输出用户 ESM、`types.mjs`、`bindings.mjs` 和 `runtime.mjs`。[ESTree](../src/SharpJs.Compiler/Emit/Output/JsEmitter.Estree.cs) 构建语句、表达式和声明，由 Acornima 打印。每个模块一次打印。JSDoc、空行由格式化器附加，TypeScript 声明与测试启动脚本各自生成。外部 JS 片段和内联模板要先经解析。
- [差分运行器](../tests/differential/Differential/SharpJsLeg.cs) 重编译检查确定性，解析 ESM 检查模块间导入和导出，再把 Node 观察值与 CoreCLR 比较。声明检查覆盖变量名、函数名和参数数量，尚未用 TypeScript 类型检查器验证完整签名。

## 逐层比对

| 关注点 | SharpJs 实现 | Jazor 实现 | 取舍与建议 |
| --- | --- | --- | --- |
| 入口和语义来源 | [AssemblySet](../src/SharpJs.Compiler/Metadata/AssemblySet.cs) 按需打开 PE，读取元数据和实现 IL | `Jazor.Compiler/ESGenerator.cs` 是增量生成器，按 `ECMAScriptModuleAttribute` 找候选，`AstConverter.cs` 负责模块，`core/SemanticWalker.cs` 访问 Roslyn 操作树 | SharpJs 保留二进制入口。Jazor 直接掌握源码表达式和符号位置，适合 IDE 和源级语法 |
| 依赖与普通 DLL | [ProjectAssetsReader](../src/SharpJs.Compiler/Artifacts/ProjectAssetsReader.cs) 提取运行时目录，按引用、类型转发和签名查找 | `OrdinaryLibraryImportPlan.cs` 对普通实现程序集调用 ILSpy 反编译类型，再建独立 CSharpCompilation。`LibraryAssemblyResolver.cs` 和 `LibrarySymbolIdentity.cs` 对接符号 | 保留程序集身份和目标 RID 检查。M8 直接从 ILAst 生成 ESTree，无需通过 C# 源码重新编译 |
| 模块所有权 | [ModuleScanner](../src/SharpJs.Compiler/Modules/ModuleScanner.cs) 处理已装载程序集上的静态类，排除自举运行时，校验路径、声明文件和父目录冲突 | `SourceTypeClosure.Collect` 与 `ValidateModuleOwnership` 计算并验证普通源码类型的归属 | SharpJs 共享内部类型文件可避免重复定义。初始化图已覆盖内部类型引入的间接循环 |
| 可达闭包 | 导出、静态构造、实例化、状态机入口、最小 RTA 和绑定截断共同决定闭包 | `AstConverter.cs` 和 `SourceTypeClosure.cs` 根据源符号、成员引用和模块策略扩展源码依赖 | 保留方法体与调用边两套身份。最小 RTA 对复杂接口映射仍需独立样例 |
| 控制流与优化 | ILSpy 变换恢复条件、循环及 switch，SharpJs 用已验证语义构建 ESTree | `SemanticWalker.cs.Loop.cs`、`Switch.cs`、`LabelDispatch.cs` 利用源码结构，`Optimizer.cs` 在逻辑表达式上检查副作用 | 借鉴 Jazor 对求值顺序的约束。CIL 可能丢失源码块边界，先证明整图可归并，保留任意跳转兜底 |
| 数值 | [MarshallingTable](../src/SharpJs.Compiler/Emit/MarshallingTable.cs) 决定边界类型。栈内以 32 位整形、BigInt、浮点运算配合 [Numeric](../src/SharpJs.Runtime/RuntimeModule.Numeric.cs) 实现窄化和溢出 | `SemanticWalker.cs.Integral.cs`、`Operator.cs` 根据 Roslyn 已绑定运算和转换选择发射形式 | 栈类型会抹掉部分有符号性，SharpJs 还要查看 opcode、源类型和目标位宽，特别是浮点无序比较 |
| 值类型、对象和接口 | [TypePlan](../src/SharpJs.Compiler/Emit/TypePlan.cs) 管理内部类型，IR 区分结构体复制、装箱、引用和 constrained 调用 | `ReadonlySourceStruct.cs`、`SourceInterfaceSlot.cs`、`SemanticWalker.cs.SupportBoundary.cs` 区分可直接降级的只读结构体、接口槽以及必须拒绝的装箱情形 | 保留 CIL 地址与身份模型。借鉴按具体操作给出拒绝原因，不能仅凭类型名判定可支持 |
| ref、out 和副作用 | 直接引用或带读写访问器的引用对象。跨模块字段写使用 setter，取址保留接收者 | `RefOutReturnProtocol.cs` 为普通方法返回包含返回值和回写值的数组，调用点按顺序写回 | 不把返回数组协议套到共享地址。测试重点是同一地址传入两次、异常前写入和接收者只求值一次 |
| 泛型 | 内部方法按实例化键生成，导出擦除前检查依赖具体类型的 IL，必要时报告 SJS0011 | `GenericRuntimeWitness.cs` 和 `SemanticWalker.cs.GenericRuntimeWitness.cs` 为部分泛型操作转发运行时信息，包括 default 和运算约束 | 继续以闭合实例为主。若引入额外信息参数，先限定公开 ABI 和可验证的操作集合 |
| 异常与异步 | [异常区域](../src/SharpJs.Compiler/Ir/Decompiler/ILAstStatements.cs) 恢复原生 try 语句。[异常搜索](../src/SharpJs.Runtime/RuntimeModule.ExceptionSearch.cs) 在清理前筛选。[容器处理](../src/SharpJs.Compiler/Ir/Decompiler/ILAstRegions.cs) 为不可归约区域生成局部分派。[Async](../src/SharpJs.Runtime/RuntimeModule.Async.cs) 承接状态机与 Promise | `SemanticWalker.cs.TryCatch.cs`、`Ordinary.cs` 的 VisitAwait、`Using.cs` 可以直接使用 try、await 和异步释放结构 | 借鉴把多个捕获子句合并进单个 catch 的方式。SharpJs 用 CIL 区域表和实际跳转验证边界，保留已降级的异步状态机 |
| BCL 与宿主 | [BindingScanner](../src/SharpJs.Compiler/Bindings/BindingScanner.cs) 读取元数据，精确签名优先，开放泛型再做结构匹配。核心绑定和运行时用 C# 自举 | `WhiteListLookup.cs` 查符号和泛型等价映射，`Jazor.CLR.Generator/Program.cs` 与 `Jazor.CLR/module/` 组织 Alias、Inline、Import、Discard | 借鉴映射生成与边界分层。不能按模块文件数判断 API 等价，新增行必须经过逐 API 差分 |
| 内联与导入 | [InlineTemplate](../src/SharpJs.Compiler/Bindings/InlineTemplate.cs) 用 AST 验证和替换，闭包捕获保留参数。模块导入基名是 `_<16位十六进制>`，冲突才加后缀 | `SemanticWalker.cs.InlineTemplate.cs` 缓存并重写模板，`ImportDeclarationFactory.cs` 规范化、去重并排序不同种类的导入 | 采用模块级缓存。保留对实参数量、别名模式和捕获时机的独立检查 |
| 命名 | [JsIdentifier](../src/SharpJs.Compiler/Emit/JsIdentifier.cs) 在编译器和分析器间共享，参数、内部栈槽和模块导入有不同作用域 | `UniqueNameSession.cs` 用版本、所有者、操作身份和作用域产生稳定名字，`LoweringNameOwner.cs` 保存身份 | SharpJs 可用方法身份、IL 偏移和用途标识合成位置。没有必要给每个栈槽都加长哈希 |
| 构建产物 | [IncrementalCache](../src/SharpJs.Compiler/Artifacts/IncrementalCache.cs) 管理输入摘要、输出清单和过期清理。CLI 直接物化 JS 和声明 | `ESGenerator.cs` 生成 ModuleCatalog，`Jazor.Emit/EmitPipeline.cs`、`ModuleCollector.cs`、`ModuleWriter.cs` 验证身份与哈希，`LibraryMaterializer.cs` 处理库资源 | 采用产物校验。当前整批重发射，后续可按文件跳过未变化的写入，并给并发写入增加目录级协调 |
| 诊断和调试 | [Analyzer](../src/SharpJs.Analyzer/ModuleContractAnalyzer.cs) 做 IDE 预检，编译器依赖元数据签名、IL 偏移与 SJS 诊断，JS 侧提供声明 | `Jazor.Analyzer/Analyzer.cs` 注册编译、符号和操作级检查，生成器与 `Jazor.Compiler/SourceMap/` 关联源码位置，Emit 验证 map | SharpJs 可选用 Portable PDB 序列点连接 IL 和 ESTree，缺少符号时保留 IL 定位 |
| 宿主和应用工具 | [NodeHostClient](../src/SharpJs.NodeHost/NodeHostClient.cs) 进程内运行模块，WebIDL 生成器支持清单离线重建与 WebRef 采集 | `Jazor.NodeHost/NodeEnvironment.cs` 同样内嵌 Node，另有 NodeViteServer、pnpm、Vite、SSR 和 Vue 等集成 | 共享宿主经验。将前端工程工具放在编译核心外，避免把包安装和开发服务器引入日常编译 |
| 验证 | [场景清单](../tests/differential/README.md) 按 ID 比较 CoreCLR、Node 和产物契约，[IL 对照](../tests/conformance/il-reader/IlReaderConformance) 使用两套独立读取器 | `Jazor.CompilerTest/AstConverterRefOutProtocolScenarioTests.cs` 组合源码语义、AST 和 Node 执行，另有 CLR、Emit 专项测试 | 吸收按语言特性组织的最小样例，保留 SharpJs 的 IL 级构造与双运行时验证。没有横向比较两个项目的测试总数 |

## 修复记录与回归证据

| 问题 | 实现调整 | 回归入口 |
| --- | --- | --- |
| NaN 参与比较时，两个有序分支都被判为真，测试位标志为 24，CoreCLR 为 0 | `BranchComparison` 分开构造浮点有序和无序的包含等号比较，整数仍按符号位解释 | [BranchOrder 与 BranchUnordered](../tests/corpus/scenario-float64/ScenarioFloat64.cs)，含 NaN 两侧、符号零和大小关系 |
| 非受检浮点转整数发生回绕，正无穷转 int 得到 0，NaN 转 long 得到最小值 | 自举数值模块按目标位宽饱和，NaN 归零。64 位先处理上界再生成 BigInt，避免双精度上界舍入 | [float64.unchecked](../tests/corpus/scenario-float64/case.txt)，覆盖 8、16、32、64 位有符号与无符号目标 |
| 公开常量使用类型默认值，负数、引号字符串、字符、布尔、NaN、无符号值均出现实测差异 | 从元数据 Constant 行读取值，构建对应字面量节点。缺行或非法值报告 SJS0004 | [B.cs](../tests/corpus/two-modules/B.cs) 和 [字段读取清单](../tests/corpus/two-modules/case.txt)，含 null 对照 |
| 合法参数 s0 与栈槽重复声明。参数还可能遮蔽同模块方法、内建函数或运行时导入 | 按作用域预留名字，冲突后继续登记新名字。用户模块中的栈槽形名字和已知内建名字加 `$`，参数按需改名。运行时自己的导出名保留 | [A.Shadow、WriteShadowed](../tests/corpus/two-modules/A.cs) 以及对应 B 模块的导出和跨模块 setter |
| 私有重载可能得到同名函数，字段和方法编码后也可能同名 | 私有重载按签名与实例化键生成短哈希，直接调用、委托和定义走同一规则。剩余声明冲突走 SJS0008 | `ViaOverloads`、[M1CompilerTests](../tests/SharpJs.Compiler.Tests/M1CompilerTests.cs)、[AnalyzerTests](../tests/SharpJs.Analyzer.Tests/AnalyzerTests.cs) 中 λ 和 _3BB 的碰撞 |
| 导出先入队导致其他调用来源丢失，两个调用方的成员边实测为空 | 先登记调用来源，再判断是否需要访问方法体 | [ReachabilityAnalyzerTests](../tests/SharpJs.Compiler.Tests/ReachabilityAnalyzerTests.cs) 断言 B、C 各有一条指向 A.Run 的边且方法体只有一个 |
| 类型转发超过八层即查找失败，Linux 上仅大小写不同的路径被合并，打开无效镜像后可能遗留文件占用 | 转发按已访问镜像判环，成功解析才缓存，路径比较与平台规则对齐，失败构造立即释放资源 | [AssemblySetTests](../tests/SharpJs.Compiler.Tests/AssemblySetTests.cs) 的十跳链、循环、后加载、同名路径和独占重开，以及资产路径测试 |
| 显式绑定程序集带模块时 scan 与 emit 根集合不同 | 两个入口均在绑定装载后扫描模块 | [M5BindingAndMsBuildTests](../tests/SharpJs.Compiler.Tests/M5BindingAndMsBuildTests.cs) 用 CLI 分别检查模块列表与落盘文件 |
| 修改已有输出后，输入摘要仍能命中 | `.sharpjs.hash` 首行包含输入与输出摘要，后续行保留清理清单。旧格式首次重建，等长、同时间戳的改写也会重发射 | 同上，检查重发射后与原文件字节一致、无改动跳过、过期清理和布局变化 |
| 离线重建生成强制 CRLF，与仓库的 LF 版本有差异 | [WebIDL 生成器](../src/SharpJs.WebIDL.Generator/PreviewBindingEmitter.cs) 和清单写入统一 LF | 临时目录重新生成，22 个生成文件逐字节相同 |

**兼容性**　手写 JS 若直接引用名为 `Math` 或 `s0` 的用户导出，须以新生成的类型声明为准，例如 `$Math`、`$s0`。普通模块导入优先沿用导出名。输出摘要校验增加了缓存命中时读取输出的成本。未度量大目录和网络文件系统上的增量耗时。

## 整模块发射和初始化图

本次续审将 JS 输出收拢到 [ModuleDocument](../src/SharpJs.Compiler/Emit/Modules/ModuleDocument.cs)。业务模块、内部类型、自举绑定和运行时分别构成完整的 Acornima Module。JSDoc 和空行按顶层语句位置记录。所有模块建立完成后，[ModuleGraph](../src/SharpJs.Compiler/Emit/Modules/ModuleGraph.cs) 读取静态 import、具名再导出和星号再导出。检查通过后每个文件只调用一次 WriteJavaScript。

- `CompilationResult.ModuleDependencies` 是按源路径、目标路径排序的本地静态边，去掉同一对模块间的重复边。它描述物理产物，原有 `Reachability.Edges` 仍描述 CIL 模块成员引用。差分运行器从打印后的 ESM 重新解析完整图，保留业务模块图的独立核对。
- 内部类型只有静态方法被调用时也要进入闭包，并扫描静态构造函数。自举绑定没有业务模块所有者，但可能需要从内部类型模块导入方法。两处遗漏都已通过 [Node 行为测试](../tests/SharpJs.Compiler.Tests/ModuleGraphTests.cs) 复验。缺失的编译器保留依赖报告 SJS0009。
- 初始化检查使用非递归的强连通分量算法。包含顶层 await 的节点进入循环或自环时报告 SJS0013，文件集为空。只从上游引用这个循环的模块仍可使用顶层 await。同步静态构造函数直接读取同一循环内另一模块的字段时报告 SJS0012，保留输出。
- 用户模块的异步初始化标记由编译 API 传入。外部运行时绑定的静态导入、再导出、顶层 await 和 for-await 由 AST 识别，跳过嵌套函数体，见 [RuntimeModuleTests](../tests/SharpJs.Compiler.Tests/RuntimeModuleTests.cs)。裸包名和动态 import() 不进入本地产物图。查询串和片段按同一产物合并，未对不同 URL 的独立求值进行建模。

## 源码调试和控制流

**位置传递。** [SourceSymbols](../src/SharpJs.Compiler/Metadata/SourceSymbols.cs) 在一次编译内按程序集、方法句柄缓存调试位置，通过 PEReader 匹配外置或嵌入式 Portable PDB。IL 偏移对应最近的前置序列点。隐藏序列点会中断前一段映射。方法降级把位置附在 IR 操作与终结器上，再传给相应的 Acornima 语句。开启映射时，指令降级错误可同时给出 C# 位置和 IL 偏移。

**打印与读取。** 参考 Jazor 的 SourceOrigin 和 SourceMapEmitter，由打印器记录输出位置。[SourceMapWriter](../src/SharpJs.Compiler/Emit/Output/SourceMapWriter.cs) 按语句起点生成 UTF-16 行列与 Base64 VLQ 增量，写入相邻的 Source Map v3 文件。未嵌入源代码，路径按 PDB 记录保留。没有可见位置的模块不生成映射。映射开关和外置符号参与增量指纹。该功能默认关闭，使用前请核对源码路径的披露范围。

**控制流恢复。** [Structured](../src/SharpJs.Compiler/Emit/Methods/JsEmitter.Structured.cs) 对无异常区域且不超过 128 个块的方法先统计入边，再合并顺序块、条件、循环和 switch。先归并循环体，最后才尝试单臂提前返回，以免把循环出口提前吸收。十个基本块的 `Gcd` 生成两个条件和一个循环。循环中段提前返回可形成带退出条件的 `while (true)`。十进制运算中的短路循环对每项条件分别生成测试，必要时跳过后续测试直接进入循环体。

借鉴 Jazor 的 `SemanticWalker.cs.LabelDispatch.cs` 对跳转目标的区分，以及 `Optimizer.cs` 对副作用的约束。CIL 没有原始语法树，SharpJs 对归并后的剩余图做拓扑排序，确认没有环路才生成标签块。前向共享目标只发射一次，标签从第一次引用所在区域开始。若两个标签覆盖范围交叉，后一个标签覆盖前一个完整块。二入口环仍回退到分派器，异常处理仍走独立路径。

**布尔边界。** 严格检查复现了旧 `And(true, true)` 返回数字 1 的问题。差分运行器此前按 JS 真假值格式化，导致错误通过。现在先验证类型，并把格式化错误与业务异常分开。导出返回值和字段使用布尔转换，异步方法在完成原 Promise 前转换结果。`bool[]` 采用填充 false 的普通数组，按元素类型区分布尔和字节写入。[BooleanBoundaryTests](../tests/SharpJs.Compiler.Tests/BooleanBoundaryTests.cs) 检查外部数组身份、布尔元素、字段、任务和三种错误类型。当前检查覆盖具体的布尔类型，泛型擦除或无法保留元素类型的路径仍需单独验证。

**返回表达式。** [Numeric](../src/SharpJs.Compiler/Emit/Expressions/JsEmitter.Numeric.cs) 先验证单块栈操作能否形成一棵表达式树，再复用普通路径的数值节点生成逻辑。保留参数和结果编组、checked 溢出检查、整数位宽及浮点舍入。受限于 64 个操作，遇到 `dup`、引用传递、字段读取、方法调用或存储时保留栈槽。例如 `Add` 在入口转换后直接生成 `return a + b | 0;`。合并后的返回语句只映射到一个源码位置，不逐操作提供断点。

**实测。** [SourceMapTests](../tests/SharpJs.Compiler.Tests/SourceMapTests.cs) 用内嵌 Node 的 SourceMap 独立反查到 Greetings.cs(7,49)、Exceptions.cs(32,28) 及捕获分支 (424,13)、ScenarioInt32.cs 的加法返回表达式 (7,44) 和最大公约数循环 (80,13)。另测符号缺失、错配、损坏、异步状态机、绑定与运行时来源、MSBuild 嵌入式符号及 CLI 增量切换。[StructuredFlowTests](../tests/SharpJs.Compiler.Tests/StructuredFlowTests.cs) 在 Node 验证嵌套分支、共享标签、二入口环、窄化运算和深表达式回退等行为。

两种模式各 2,280 个场景均通过。59 个 JS 模块剔除映射注释后内容一致，57 份映射均可解析。两个无映射文件分别是 extensions 的异步入口包装和 two-modules 的合成委托缓存。异步业务代码的映射位于状态机所在的 `types.mjs.map`。

**浏览器断点。** 可选脚本使用 Microsoft.Playwright 1.65.1，通过本地拦截加载语料，不需要启动网站。在无头 Chrome 158.0.8127.88 中，脚本从浏览器报告的映射 URL 读取文件，解码 Greetings.cs(7,49) 对应的 greetings.js(4,3)，通过 CDP 在该位置设断点。实际暂停在 `Create`，形参 `name` 为 `SharpJs`，恢复后返回 `Hello, SharpJs`。此检查没有操作 DevTools 图形界面。

先按[差分运行器](../tests/differential/README.md)运行默认和映射模式，再从仓库根目录复验。第二条命令需要提供本机 Chrome 或 Chromium 可执行文件路径。

```sh
dotnet run -c Release --file scripts/csharp/inspect-emission.cs
dotnet run --file scripts/csharp/check-source-map-browser.cs -- /path/to/chrome
```

## 异常处理和迭代器清理

**发射规则。** 保护区和处理器按 IL 偏移组成嵌套范围。编译器验证每个普通跳转都在同一范围内，`leave` 的目标在当前或外层范围中，且没有非法逃出 finally。每个范围可容纳一个单入口循环，前测循环保留首次测试。多个类型化捕获子句按元数据顺序匹配。内部 catch 结束后，外层 `throw;` 仍使用外层异常对象。未通过检查的方法在生成任何语句前回退。

**跨方法筛选。** Jazor 的 `SemanticWalker.cs.TryCatch.cs` 能从源码直接取得捕获条件。SharpJs 也将同一保护区的子句合入单个 catch，但如果等到 JS 进入调用方的 catch 才计算条件，被调用方的 finally 已经执行。`CrossFrame(0)` 原来记录 `TFW:innerMW:firstC`，CoreCLR 记录 `TW:innerW:firstFMC`。其中 T 为抛出前的记录，W 为谓词，F 和 M 为两层清理，C 为外层捕获。两端现在都先执行两个谓词。

[处理器发射](../src/SharpJs.Compiler/Emit/Methods/JsEmitter.ExceptionSearch.cs)用 Acornima 构造选择函数，独立分配计算栈槽，保留对方法参数和局部变量的访问。仅当存在可达过滤器时，[自举运行时](../src/SharpJs.Runtime/RuntimeModule.ExceptionSearch.cs)才维护模块私有的同步处理器栈。第一次展开前完成搜索，谓词抛错按拒绝处理。清理正常结束才传递结果，清理改抛或再次抛出原对象时重新搜索。异常对象可以被冻结。跨模块用例由 B 抛出并清理，A 接受和拒绝时两端分别得到 123 和 124。

**分派边界。** 原有四个过滤器方法均通过原生结构验证。新增 `TwoLoopsAndCatch` 在同一保护区内含两个循环，仍走两遍分派。首次混合测试中，本地已捕获的异常错误触发调用方的过滤器，轨迹多出一个 W。现在分派器在本地检查完毕前阻止搜索越过当前方法，退出时恢复调用方状态，轨迹与 CoreCLR 同为 `AABBTFITWFC`。穿过回退方法、未插桩的宿主或独立运行时实例时，尚不能保证外层筛选先于所有内层清理。`fault`、复杂过滤器和超过 128 块的异常方法也保留回退。

**异步恢复。** `LoopAwaitSum` 的前测循环额外有一个由状态判断控制的恢复入口。只允许该判断在初始化和恢复点之间选择，恢复标记声明在两者共享的作用域，首次恢复跳到等待后的代码并清除标记。后续回边执行正常前测。输入 0、1、5 分别得到 0、1、15，生成的 `types.mjs` 不再包含 `switch ($pc)`。

**缺陷复现。** 调整异常发射前新增三个差分场景。旧版在两个空异常场景中报告 `ex:Error`，CoreCLR 分别返回 `null-reference` 和 `WFC`。现在 CIL throw 在需要时先通过自举空引用检查，保留非空异常对象的身份。过滤器、finally、catch 依次记录 W、F、C。fault 测试同时验证清理结果和异常类型。

**释放语义。** 自举的 Count、First、Sum 和 ToList 用 finally 关闭取得的迭代器。延迟查询在读取、回调或关闭出错时先清除游标持有的引用，避免重复调用底层 return。[NativeExceptionTests](../tests/SharpJs.Compiler.Tests/NativeExceptionTests.cs) 用 Acornima 检查发射结构，并在 Node 中核对正常耗尽、提前退出、读取失败、回调失败和清理抛错时的关闭次数及异常身份。

## 性能实测

本地环境为 Ubuntu 26.04.1 x64、i5-12400、.NET SDK 11.0.100、运行时 11.0.0、Release、Acornima.Extras 1.9.5。使用 [measure-compiler.cs](../scripts/csharp/measure-compiler.cs)，每项预热 2 次再测 11 次。计时包括每个输入新建与释放 AssemblySet，编译项包含生成内存文件集。摘要计算在计时外。分配是当前线程的托管字节数，不能用来推断峰值内存、Node 执行速度或用户端构建总耗时。

```sh
dotnet build SharpJs.slnx -c Release
DOTNET_TieredCompilation=0 dotnet run -c Release --file scripts/csharp/measure-compiler.cs -- 11
```

第一轮只调整元数据和签名匹配，用同一批 DLL 比较。下表数值为中位数。

| 负载 | 修改前 ms | 修改后 ms | 耗时下降 | 修改前分配 B | 修改后分配 B | 分配下降 |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Greetings 绑定与模块扫描 | 5.050 | 2.680 | 46.9% | 10,063,248 | 1,829,776 | 81.8% |
| Greetings 编译 | 6.863 | 3.989 | 41.9% | 12,093,496 | 3,824,656 | 68.4% |
| 编译 18 个项目 | 385.816 | 243.616 | 36.9% | 620,546,248 | 265,038,776 | 57.3% |

18 项耗时范围从 373.714–411.103 ms 变为 236.489–263.308 ms。三组摘要分别与修改前相同。扫描项摘要覆盖绑定签名、额外运行时类型和模块路径，编译项覆盖相对路径与文件内容。18 项编译 SHA-256 为 `056FDFED3DE418F10B8D14B11FD9A2A3304504A5836197FA0AAD68AF7068570D`。

增加部分回归输入并修复数值语义后，单独比较模板复用，18 项分配由 265,539,640 B 降至 261,920,952 B，耗时 244.879 → 240.008 ms。随后加入类型解析缓存与方法去重调整，分配降至 259,185,512 B，耗时 240.838 ms。这三次同一批输入的摘要相同。小幅耗时变化落在样本波动范围，不能据此单独认定某个缓存加速。

最终扩充语料后，18 项编译中位数 239.991 ms，范围 231.902–255.057 ms，分配 259,397,376 B，摘要 `CD8CB3232B260797AC7007882FBCD68D7B2CA9904FF0B15CF606358C43DBD357`。回归样例和发射语义都已变化，计算优化比例只使用上表的同输入对照。基准脚本复测的是本地现有语料，未提交的历史工作区不能由 HEAD 单独重建。

### 续审的同输入复测

与前一段相同的 18 个项目、2,237 个场景，整模块打印及模块图检查后生成的文件摘要保持一致。增加按程序集与方法句柄的可达方法索引，减少每个方法反复遍历整个闭包。两次各 11 轮采样的编译中位数为 242.278 和 259.058 ms，另一次 31 轮采样为 248.124 ms（234.387–262.428 ms）。对照前一轮 239.991 ms，当前数据没有显示耗时改善。当前线程分配约 253.97 MB，比前一轮 259.40 MB 降低约 2.1%。完整 AST 会保留到依赖检查结束，峰值内存尚未测量。

结构化发射完成后，默认关闭源码映射的 31 轮复测中位数为 242.571 ms（231.715–264.274 ms），托管分配 253,517,952 B。此时控制流与返回语句发生了变化，产物摘要已更新，耗时波动与前一轮重叠。未测量源码映射的额外耗时。

**组合控制流与返回表达式复测。** 相同 18 个项目，默认模式下共 58 个 JS 模块，含运行时和绑定，排除 `__runner.mjs`、声明及映射。用 Acornima 遍历 AST，分别统计以 `$pc` 为判别式的 switch 和形如 `s0` 的变量声明。前一版为本轮修改前的工作区快照。

| 指标 | 前一版 | 当前 | 减少 |
| --- | ---: | ---: | ---: |
| 未压缩 JS 字节数 | 1,013,412 | 936,497 | 7.59% |
| 分派器 | 268 | 109 | 59.33% |
| 栈槽声明 | 2,516 | 2,160 | 14.15% |

将上面的基准轮数改为 31，18 项编译中位数 242.960 ms（231.825–262.038 ms），当前线程分配 252,261,000 B，下降约 0.50%。相较前一版 242.571 ms，编译耗时没有明显改善。31 轮输出摘要均为 `EEC82FE1940C0DE0A86E08790203FD5C3DA07718ABDE41356339FAF4AF5DA6FC`。产物体积缩小对运行时吞吐量的影响尚未测量。

### 共享目标和短路循环复测

在扩充布尔语料前，沿用相同 58 个模块，前向标签与循环中段提前返回优化使分派器从 109 个降至 47 个，JS 从 936,497 B 降至 896,542 B。31 轮编译中位数 229.505 ms（222.372–251.204 ms），线程分配 251,422,744 B。该轮也调整了布尔返回值，不能把全部变化归因于控制流。

增加 12 个场景后，异步状态机新增一个模块。在这批相同的 59 个模块中，组合短路循环使分派器从 48 个降至 43 个，JS 从 931,205 B 降至 925,107 B。脚本按 AST 统计，43 个 `switch ($pc)` 均直接位于异常处理的 try 块内。该结论仅适用于这批语料。上一轮的 58 个模块和当前的 59 个模块不能直接计算优化比例。

上述 2,249 个场景的 31 轮编译中位数 232.108 ms（226.377–249.351 ms），线程分配 253,872,728 B。摘要为 `7ED37CF26694F997085CA9FE2C7FDC5DE7852B7F8730F4CABBA4BBC4A7F25A4F`。

### 原生异常路径复测

加入三个空引用相关的观察步骤，并修复异常类型后，先保存仍用两遍分派的异常模块。改用原生异常语句后，使用相同的 30 个场景，`exceptions.js` 从 135,211 B 降至 44,986 B，减少 66.73%。两份产物的运行时模块、绑定模块和步骤文件逐字节一致。完整语料也改动了 LINQ 绑定和运行时，故体积对照只采用这个模块。

[measure-exceptions.cs](../scripts/csharp/measure-exceptions.cs) 使用嵌入式 Node 26.15.0，预热 5 轮，交替执行两个版本 21 轮，逐次核对结果。下表给出每轮的耗时中位数。正常路径的参数固定为 false，V8 可能内联并简化代码。结果只反映这三个微基准。

| 方法与输入 | 每轮调用 | 两遍分派 ms | 原生语句 ms |
| --- | ---: | ---: | ---: |
| CatchAll(false) | 100,000 | 6.332 | 0.370 |
| CatchTyped(2) 抛错并按类型捕获 | 5,000 | 8.815 | 8.318 |
| FinallyOnNormalAndReturn 交替走正常与提前返回路径 | 50,000 | 5.148 | 1.570 |

运行默认差分后可直接测当前版本。对照测试需另存历史模块和相邻依赖，按顺序传入两个 JS 路径。历史基线来自本地工作区快照。

```sh
dotnet run -c Release --file scripts/csharp/measure-exceptions.cs
dotnet run -c Release --file scripts/csharp/measure-exceptions.cs -- \
  /path/to/baseline/exceptions.js tests/differential/out/sharpjs/exceptions/exceptions.js
```

上一轮 18 个项目、2,252 个场景共生成 59 个模块，690,506 B，其中 5 个分派器均用于异常处理。31 轮全量编译中位数 242.340 ms（215.688–271.587 ms），线程分配 249,622,512 B，摘要为 `85A8589F43D6C6DB9C2C750281E566B82D6E612033B1D7FB11D469A76CC6A8BE`。语料发生变化，未据此认定编译速度提升。

### 过滤器注册开销

在同一批 36 个异常场景上对照两个支持跨方法筛选的版本。第一版给每个 catch 注册处理器。第二版在保护体只有已知局部操作、内置异常构造及抛出等指令且无过滤器时省去注册，也在清理后跳过空的搜索结果。沿用上述 5 轮预热、21 轮交替测量及结果断言。这次测量在增加最后 5 个异常场景前完成。

| 方法与输入 | 每轮调用 | 全部注册中位数 ms | 按需注册中位数 ms |
| --- | ---: | ---: | ---: |
| CatchAll(false) | 100,000 | 1.261 | 0.404 |
| CatchTyped(2) | 5,000 | 9.635 | 8.879 |
| FinallyOnNormalAndReturn | 50,000 | 1.507 | 1.585 |

普通返回路径下降约 68%。清理路径中位数增加 0.078 ms，两组范围分别为 1.451–1.590 ms 和 1.534–1.649 ms。样本重叠，仍需在更长的应用负载中观察。

调整运行时命名前，18 个项目、2,267 个场景生成 59 个模块，共 705,221 B。AST 检查发现 1 个异常分派器、0 个其他分派器、2,405 个栈槽声明。31 轮全量编译中位数 253.473 ms（234.918–290.998 ms），线程分配 250,868,432 B，摘要为 `C3404C25BB564BE38FED90CFFBD4486C79B4C48DE0A4306E2EC9B361A078AE29`。语料和输出均已变化，不据此推断全量编译速度变化。

### 运行时和契约调整后复测

相同 18 个项目和 2,267 个差分场景共生成 59 个模块、702,459 B，栈槽声明由 2,405 减少至 2,306。31 轮编译中位数为 226.862 ms（216.157–244.487 ms），线程分配 252,073,480 B，摘要为 `CA41104991006C7A59495B4C3097272ADAC7B07EA4672EA81374663094E21352`。本轮同时调整了绑定、命名与表达式发射。耗时中位数下降，线程分配略有增加，无法将差异单独归因于某一项优化。

### 跨模块回归用例扩充后复测

18 个项目、2,280 个场景生成 59 个模块，共 698,855 B、2,317 个栈槽声明。31 轮编译中位数为 230.375 ms（220.519–255.625 ms），线程分配 252,247,592 B，摘要为 `5ABA84EA64DA0636B5928FC0160557514B91AD43DD8C81316CDEEE92986CA7B7`。双模块项目新增了方法和字段，输入已变，本次结果仅作后续复测基线。

### 静态扫描和处理

初始扫描覆盖 `src/SharpJs.Compiler` 的 31 个 C# 文件、9,257 行。数字按匹配行统计，用于定位，未将所有命中视作缺陷。

- 字符串检查中，缺少比较参数的字符串 IndexOf、StartsWith、EndsWith、Contains 各 0，ToLower/Upper 无参调用 0。Substring 4，Replace 14，其中单行连续三次 2，params 9，All/Any 11，其中 char 判断 1。
- 集合检查中，显式新建 List 40、Dictionary 17，静态只读 Dictionary 与 FrozenDictionary 均 0。Select、Where、OrderBy、GroupBy 合计 70，CurrentCulture 比较器 0。保留需要确定顺序的排序和一次性查询。
- 异步与 I/O 检查中，粗匹配 Result 或 Wait 得到 32 行，排除 AST 语句构建器的 `w.Result(...)` 后没有 Task 同步等待。新建 HttpClient、JsonSerializerOptions、async void 和 Regex 各 0。该范围不包含 NodeHost 自身的同步入口。
- 类型与分配检查中，直接声明的 public/internal class 0，sealed class 17，显式 IEquatable 1，stackalloc 1。没有据此机械替换集合或引入不安全代码。

| 级别 | 数量 | 位置与处理 |
| --- | ---: | --- |
| 高 | 2 | `Metadata/LoadedAssembly.cs:48` 与 `Metadata/AttributeDecoder.cs:31` 按镜像缓存特性构造器类型名，过滤未命中不分配迭代器。`Metadata/LoadedAssembly.cs:115` 懒建转发索引，查找成员直接比较元数据字符串句柄 |
| 中 | 3 | `Bindings/BindingTable.cs:280` 先以方法名的 Span 排除无关开放泛型。`Ir/IrBuilder.cs:76` 按模板、参数数目、别名模式复用 AST。`Metadata/AssemblySet.cs:95` 按读取器和 TypeRef 缓存成功解析 |
| 待测 | 1 | IL 在闭包和降级各读取一次，可试验编译期短生命周期缓存。需同步比较峰值内存与输出字节 |

静态扫描由 AI 辅助，启发式检查可能漏报或误报。性能数据是本机样本，生产负载需要独立复测与人工审阅。

## 验证范围

[ROADMAP 的复现命令](../ROADMAP.md) 和 [CI 工作流](../.github/workflows/ci.yml) 给出了完整参数和对照程序集列表。此次在 Linux x64 本地执行，结果如下。

| 验证 | 结果 |
| --- | --- |
| Release 构建 | 33 个项目，0 警告、0 错误 |
| 原生 MTP 全套 | 2,613 项通过，编译器 2,600 项、分析器 13 项，0 失败、0 跳过 |
| CoreCLR 与嵌入式 Node 26.15.0 | 18 个项目、2,280 个唯一场景，0 差异。比 M7 新增 79 个场景，已包含在测试总数中。模块图、声明、确定性检查通过 |
| SharpJs.Compiler Cobertura | 行 6,638/6,750，98.34%。分支 7,588/7,829，96.92%。原有 95% 双门槛通过 |
| IL 读取 | SyntaxCases 自检通过。Microsoft ildasm 11.0.1 与 ILSpy 11.3.0.10298 核对 24 个 DLL、23,961 个方法、269,910 条指令和 203 个异常区域，0 差异、0 未核对 |
| WebIDL | 使用 pnpm 10.28.0 按锁文件安装采集器依赖并禁用安装脚本。两项采集器自测通过，离线生成 22 个文件与工作区逐字节一致 |

WebIDL 复测时将输出指向临时目录，生成器会重建所选目录下的 generate 子目录。

```sh
(cd src/SharpJs.WebIDL.Generator/node && pnpm install --ignore-scripts --frozen-lockfile)
dotnet run --project src/SharpJs.WebIDL.Generator -c Release --no-build -- --test-collector
out=$(mktemp -d)
dotnet run --project src/SharpJs.WebIDL.Generator -c Release --no-build -- \
  --from-inventory src/SharpJs.Web/webidl/webidl.inventory.json --out "$out"
diff -qr src/SharpJs.Web/webidl/generate "$out/generate"
```

### 审查时未覆盖的范围

1. **继续检查跨模块语义。** 后续可追踪经过方法调用的间接静态字段读写，补充共享引用和多层接口转发样例。当前覆盖率无法证明所有可达路径语义等价。
2. **加强声明和调试体验。** 加入 TypeScript 消费项目检查可空性、重载与只读字段。补充 DevTools 图形界面、远程源路径和跨主机路径映射验证。
3. **管理复杂度与性能。** 数值发射已独立拆分。后续可继续拆分调用解析和模块计划，沿用现有测试锁定行为。另测大型程序的闭包膨胀、增量命中 I/O、产物体积和 Node 吞吐量。
4. **限定本轮结论。** 未运行 Windows、远端 CI、在线全量 WebRef 刷新、浏览器应用或 Jazor 的测试套件。未逐条审计自动生成的 Web API，也未证明所有第三方 DLL 均可编译。两套框架的架构比较不提供跨项目速度排名。
