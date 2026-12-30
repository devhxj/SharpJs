# SharpJs 核心指导 · 在 ILAst 上优化 JavaScript 翻译

本文落实 [GOAL.md](../GOAL.md) 的 D6、D8 和 §5.4、§8–§10，供编译器、绑定、运行时与分析器共同使用。

**编译器先完成通用 ILAst 翻译，再在同一棵树上执行白名单优化，最后统一生成 ESTree。** 白名单优化是固定阶段。每次编译都核对实际调用，只有语义证明成立的候选才会替换原节点。

白名单内容在编译器外部的 [SharpJs.BCL 模块](../src/SharpJs.BCL/module/)中维护。[生成器](WHITELIST-DESIGN.md)将基础实现、显式限制和优化索引分开输出。维护者可以逐步补充新重载，优化已有托管体的调用，改善 JS 性能和可读性。目标未登记、被排除或不能证明等价时，原调用继续走统一发射路径。当前待验证的问题见[路线图](../ROADMAP.md#当前推进)。

## 一条翻译管线

```text
CIL 与元数据
  ↓ 解析身份、派发、可达性与必要适配，由 ILSpy 恢复求值栈与控制流
ILSpy ILFunction 与按 IL 位置关联的 BoundMethod
  ↓ ILAstTranslation
SharpJs ILAst（StructuredMethodIr，保留类型、求值顺序和来源）
  ↓ 通用结构化变换
  ↓ 白名单优化（匹配调用节点 → 安全时改写该节点）
  ↓ 按改写后的树收集发射依赖
Acornima ESTree → EstreeOptimizer → ES2022 模块
```

ILSpy 负责从 IL 恢复程序结构。SharpJs 借鉴其表达式、语句和调用构建方式，直接面向 ESTree，省去 C# AST 中转。Jazor 从 Roslyn 源码出发，借助声明描述外部 API。SharpJs 能直接读取依赖的实现 DLL，沿用 Jazor 的声明方式、签名索引和构建期生成机制，利用方法体判断通用翻译的可行性。

| 阶段 | 负责的事实 | 修改入口 |
| --- | --- | --- |
| 元数据、派发与可达性 | 定义身份、闭合实参、可能的接收者与实际实现，计算可达依赖 | [MethodDispatch](../src/SharpJs.Compiler/Dispatching/MethodDispatch.cs)、[Reachability](../src/SharpJs.Compiler/Reachability/) |
| CIL 验证与绑定 | 根据原始站点确定闭合类型、地址、值复制、实际目标和必要适配，按 IL 位置投影到 `BoundMethod` | [Verification](../src/SharpJs.Compiler/Ir/Verification/)、[BoundMethod](../src/SharpJs.Compiler/Ir/Binding/BoundMethod.cs) |
| 结构恢复与目标转换 | 对同一方法执行 ILSpy 变换，将 `ILFunction` 与已绑定操作关联，构造 `StructuredMethodIr` | [StructuredMethodPipeline](../src/SharpJs.Compiler/Ir/StructuredMethodPipeline.cs)、[ILAstTranslation](../src/SharpJs.Compiler/Ir/Decompiler/ILAstTranslation.cs) |
| ILAst 优化 | 通用变换后，在结构化节点上按需应用白名单规则，保留原调用的类型、语义和来源 | [WhitelistOptimization](../src/SharpJs.Compiler/Ir/ILAst/Transforms/WhitelistOptimization.cs) |
| 发射 | 统一消费最终 IR，构造 Acornima ESTree，清理冗余 JS 并输出模块 | [Emit](../src/SharpJs.Compiler/Emit/)、[EstreeOptimizer](../src/SharpJs.Compiler/Emit/Output/EstreeOptimizer.cs) |

构建时生成优化索引。编译时，**只有拿到已关联语义的 ILAst 节点才能查询和应用白名单优化**。禁止在可达性、验证或分析器中根据优化表提前改写调用、截断方法体或决定支持范围。禁止开辟绕过 ILAst 的白名单直出 JS 路径。发射器只消费最终节点，无需再次查表。

## IL 读取与验证

方法结构直接取自 [ILSpy 的 `ILFunction`](../src/SharpJs.Compiler/Ir/Decompiler/ILAstPipeline.cs)。D8 要求保留原始成员身份、指令位置和验证结果，读取次数和解码器选型可随实现调整。

[`scan` 和 `emit` 共用编译器前端](../src/SharpJs.Compiler/Compiler.cs)。从内置声明、默认值工厂校验和模块发现开始，沿导出根展开同一份可达闭包。分配类型和虚槽决定要保留的实现，动态调用从已恢复的树中提取目标。`scan` 在此返回依赖和分析诊断。`emit` 继续绑定、翻译和发射，后续阶段仍可能产生诊断。

嵌入式宿主只查依赖时调用 `SharpJsCompiler.Analyze(set)`。需要产物时直接调用 `SharpJsCompiler.Compile(set)`，通过结果的 `Reachability` 读取同一份闭包。两次公开调用各自创建会话。读取结果中的元数据时，宿主应保持 `AssemblySet` 打开。

[方法会话](../src/SharpJs.Compiler/Ir/Decompiler/ILAstSession.cs)调用 ILSpy 的 `ILReader.ReadIL` 构造 `ILFunction`。[ILAstSites](../src/SharpJs.Compiler/Ir/Decompiler/ILAstSites.cs) 在变换前记录可达块范围、跨块值的来源和类型，以及算术语义。同一个泛型定义的闭合实例复用这些记录和原始指令。首个实例接管可变树，其余实例各自取得新树，防止一个实例的改写影响另一个实例。

[依赖发现](../src/SharpJs.Compiler/Reachability/ReachabilityAnalyzer.References.cs)沿原始站点中的引用子集展开闭包。[站点绑定](../src/SharpJs.Compiler/Ir/Verification/IrBuilder.Verification.cs)直接按块取回原指令，并在处理泛型导出时检查类型擦除限制。两者按调用方映像、声明类型与泛型实参共享成员解析、局部签名和 `calli` 签名。指令上的 `constrained.` 约束只能修饰同一块中紧随的操作，不能因为中间指令没有元数据令牌就越过它。

结构恢复结束后，在检查 ILSpy 节点有效性时一并记录动态站点和合成操作需要的运行时入口。可达性分析只在识别到真实的动态绑定协议时使用这些站点。模块规划从登记的结果取得依赖，静态字段与调用在同一轮绑定操作遍历中收集。最终是否需要内存清理取决于实际发射的内存操作。

翻译接管已登记的方法树和绑定，消费后不能隐式重读。脱离编译会话的格式化预览单独创建树。引用程序集可以共享 ILSpy 类型系统，但字段令牌只在定义它的映像中有效。跨映像的字段地址和令牌保留原始访问，避免 ILSpy 用主映像展开引用程序集的 RVA 数据。读取长度统一取自托管布局，既支持原语也支持显式布局。主映像仍可恢复 UTF-8 字面量。

`System.Reflection.Metadata` 提供 PE、元数据、签名及异常表。折叠后的节点可能对应多条指令，依赖、禁项和诊断仍要能定位到原始站点。[IlMethodBody](../src/SharpJs.Compiler/Il/IlMethodBody.cs) 在 ILSpy 给出的块范围内用 `ILParser` 读取操作码、变量索引和跳转目标，保留常量原始位和元数据句柄。[测试工具的 `il` 命令](../tests/SharpJs.Cli/InspectionCommands.cs)和独立对照读取完整方法体。

自定义特性由 SRM 的 `CustomAttribute.DecodeValue` 解析。[AttributeTypes](../src/SharpJs.Compiler/Metadata/AttributeDecoder.cs) 保留类型所属映像，按枚举定义读取实际宽度。自举声明与[状态机声明](../src/SharpJs.Compiler/Metadata/StateMachineDeclaration.cs)共用这一解析方式。采用 ILSpy 恢复的状态机前，还要核对 `MoveNext` 所属映像和嵌套类型。

**带警告的树照常翻译。** [栈合并用例](../tests/SharpJs.Compiler.Tests/M1CompilerTests.cs)中，一个分支直接到达 `void` 返回点，另一分支多压入一个整数。ILSpy 在 `IL_0004` 合并时报告栈深冲突，仍能构造有效的 `ILFunction`。SharpJs 应按树中的控制流执行所选分支，保留副作用，并将警告写入 `MethodTranslations`。补上 `pop` 后警告消失。两种输入都应生成模块和声明。

反汇编接口允许在分支目标缺失时返回哨兵，也允许截短 `switch` 表。SharpJs 核对所读站点的可用长度，对残缺指令给出诊断。ILSpy 无法完成读取时，可从完整方法体定位损坏的操作数。无法解析的分支或表达式按具体节点诊断。[前端对照](../tests/conformance/il-reader/README.md)用 `ildasm` 独立比对指令语义，并将记录重新编码，逐字节比对 PE。ILSpy 的结构检查与生产读取共用上游实现。

## 遇到一个调用时

1. **定位实际目标。** [MemberContext](../src/SharpJs.Compiler/Metadata/MemberContext.cs) 在调用方解释 `TypeSpec` 和 `MethodSpec` 的实参，再按声明类型和目标方法闭合签名。数组伪方法的形参仍属于调用方。令牌只对所属映像有效，跨视图复用时校验 MVID。解析类型转发后，直接定义保留令牌，成员引用按原始形参区分重载。例如 `Box<int>` 上的 `Set(T)` 和 `Set(int)` 闭合后签名相同，仍可能指向两个定义。规范签名仅作索引，内置规则必须核实目标范围。
2. **解析派发。** 区分 `call`、`callvirt`、`constrained.`、显式接口实现、重写与隐藏。一个接口调用点可同时到达用户实现和 JS 原生载体。保留用户实现的虚槽，仅对适用的载体选择适配。已确认的独立禁用契约对其声明范围始终有效。
3. **确定基础实现。** 对用户、NuGet、BCL 的普通托管方法，按需检查可达 IL 和依赖，包含静态初始化、布局、值复制、别名及异常。对宿主调用、无托管体的外部实现、VM 原语或存在表示差异的操作，检查必要适配。禁止无条件展开 CoreLib 或在原生 JS 对象上读取 CLR 私有字段。
4. **在 ILAst 上评估替换。** 先检查通用变换能否解决同类问题。用仍存在的调用节点及其已解析的目标查表，核对实参、接收者、异常和副作用。适用性、等价性和收益均成立时产生等价的结构化节点。未命中或无法证明安全时原样保留节点，禁止为失败的尝试登记导入。
5. **收集最终发射依赖。** 基础可达性用于验证程序。改写后的引用决定哪些方法、辅助函数与模块需要输出。只有所有引用均已消失，且无初始化、回调、虚槽、委托或导出依赖时，才能省去原方法。新增依赖也须走相同的验证与发射流程。

接收者协议解析完成后，才按调用声明的 `RawStack` 约定取原始值或地址。装箱字符调用 `Object.ToString` 传入对象，直接调用 `Char.ToString` 传入字符地址。按接收者重试时可选取普通适配和禁项，不能把接收者的原始表示强加给调用方。`Monitor` 的协议事件从实际选中的声明读取，覆盖实现后不再凭原签名生成。

自举方法可在[声明](WHITELIST-DESIGN.md#契约与验证)中请求闭合返回类型的附加信息。验证器在弹出原实参前构造所需默认值，防止复用输入槽。默认值工厂与其他依赖一同进入可达闭包。附加信息不改变原调用的签名和用户虚槽收到的操作数。

对方法组，先用[同一套调用解析](../src/SharpJs.Compiler/Ir/Verification/IrBuilder.Calls.cs)确认原始闭合方法和声明范围。`ldvirtftn` 取址时检查接收者。绑定扩展方法首参时依据委托的 `Invoke` 元数据，首参为 `null` 也要保留。[验证器](../src/SharpJs.Compiler/Ir/Verification/IrBuilder.Delegates.cs)在独立的参数栈上走直接调用的验证流程。托管目标、宿主投影和内部声明都必须得到可独立执行的调用体。仅验证栈效果、依赖外围表达式恢复的工厂不能据此生成委托。

取址保留完整的 CIL 调用参数，实例接收者也是一个输入。纯转发可以在 JS 中用剩余参数，但要保留原始参数数目。委托构造只消费目标和指针，按该指针与 `Invoke` 的参数差决定捕获。一次取址可以先后用于绑定首参的委托、普通静态委托和 `calli`。把捕获选择写回取址操作会使后续使用者丢失实参，依赖同一基本块的相邻指令也会漏掉经局部变量传递的指针。

自举模块通过 `delegate* managed` 取静态方法的地址，`JsRuntime.Function` 只取指针记录中的 `fn`。例如查询游标直接保存或绑定推进函数。发射时可消去当场读出的对象字面量，前提是其他字段没有可观察的求值，且取值不会触发访问器或改变调用接收者。经过局部或分支的指针保留原来的记录。业务回调沿用托管委托协议。

静态接口的 `constrained. ldftn` 和 `constrained. call` 共用[静态分派](../src/SharpJs.Compiler/Dispatching/MethodDispatch.Static.cs)。可达性保留实际实现，验证器将同一次选择用于调用体和委托身份。仅凭接口令牌会混淆不同实现，仅凭约束类型会拆散共享的默认实现。测试应同时比较这两种情况和直接引用实现的结果。

[绑定层](../src/SharpJs.Compiler/Ir/Binding/BoundInvocation.cs)沿用直接调用的操作数投影，把复制、拆箱和默认值构造保留在委托体内。外层优化不能把这些操作提前到创建委托时执行。调用体决定导入、运行时辅助函数和实际模块方法身份。模块内联与状态机恢复通过程序集和方法定义识别取址，同名导入不影响其他方法。发射器不得按方法指针另选 JS 目标。

检查最后一次引用时，`obj.select` 的属性名不能保留局部导入 `select`，而 `obj[select]` 和 `{ select }` 都会读取它。对每个来源核对全部导入和本地别名，再沿静态链接从入口确定存活模块。只有入口附带声明文件。SDK 发布与增量跳过共用[产物清单](../GOAL.md#9-sdk-集成与诊断)。验收时在同一目录交替发射不同入口和映射配置，核对磁盘上的编译产物与新的编译结果一致，并验证用户文件和编译失败前的产物均保留。

例如，`Math.Max(NextA(), NextB())` 先形成带有两个实参的调用节点。若通用内联已经产生理想的比较表达式，无需再匹配。若调用仍在，替换为条件表达式前必须保证 `NextA()` 和 `NextB()` 按顺序各求值一次，必要时保留临时变量。直接复制实参到条件和结果分支会重复调用其中一个方法。实参无法安全复用时保留原调用。

## 优化和诊断的边界

同一份内部声明在构建期按职责分流。基础表保存实现和显式禁项，供可达性、验证和分派共用。生成器单独写出 `Optimize` 候选和 `Discard` 排除项。分析器不接收这些数据。编译时由结构化方法管线统一执行优化。维护工具可以读取排除说明，并同时展示仍然有效的基础实现。

只有白名单专用优化需要声明 `Optimize` 并提供逐重载的差分证据。通用 ILAst 变换不需要这类声明。仅有 `Inline` 表达式、`Alias` 名称或自举导出名都不会产生候选。匹配时按转发后的程序集和闭合签名检查排除项，精确排除和开放模板排除均优先于候选。自举调用还要核实实现映像、方法令牌及声明签名，避免覆盖实现或共用方法时串用候选。

| 情况 | 目标行为 | 阻断诊断 |
| --- | --- | --- |
| 未查到声明或候选不适用 | 继续通用 CIL 翻译或使用必要适配 | 无 |
| `Op.Discard` | 放弃该替换，保留基础实现。精确排除的替换不能经更宽的模板重新选中 | 无 |
| 白名单优化命中 | 验证适用范围，选取有证据的等价实现 | 无 |
| `Op.Reject` | 以明确的目标身份、适用范围和非空 `Note` 声明显式禁用，生成独立诊断规则 | 确认命中时报告 `SJS0009` 和原因 |
| 可达操作没有安全实现 | 定位实际失效的成员和 IL 位置，例如缺少适配的 `InternalCall` 或 P/Invoke | 编译器按根因诊断，保留 `SJS0004`、`SJS0009`、`SJS0010` 各自职责 |

`Reject` 只用于能单独说明理由的禁项。不得根据未命中、未完成的骨架、暂未验证的替换或方法名自动生成。已确认的禁项不得由白名单优化、开放泛型模板、基类查找或通用翻译绕过。分析器仅预检能从源码与契约确定的限制。需要实现 IL、接收者集合或可达性证明的判断留给编译器。

[现有映射](../src/SharpJs.BCL/module/BclMappings.g.cs)将 `Math.Acosh` 和 `Math.Atanh` 直接映射到原生函数。对 `Acosh(2)` 和 `Atanh(0.5)` 单独检查最后一位舍入差异，另验收负零、无穷和定义域。其余差分仍按各自契约比较。`String.IsInterned` 依赖 CLR 驻留池，已声明 `Reject`。

[内部声明](../src/SharpJs.BCL/Contracts/JazorContract.cs)中的 `Discard` 仅排除对应重载的改写。`Reject` 必须提供非空 `Note`，否则白名单生成失败并报告 `SJS0017`。清单工具对未映射成员生成 `Discard` 骨架。分析器只使用生成索引。业务项目仅引用 `SharpJs.Web`，内部声明和自举模块留在工具侧。测试分别核对[实际编译引用](../tests/SharpJs.Compiler.Tests/M5BindingAndMsBuildTests.cs)和[内部生成流程](../tests/SharpJs.Compiler.Tests/Infrastructure/ProducerFixture.cs)。

## 框架 IL 的当前边界

[引用解析](../src/SharpJs.Compiler/Metadata/AssemblySet.cs)在加载文件和复用已加载的同名程序集时都核对引用中显式给出的公钥标记。[框架身份](../src/SharpJs.Compiler/Metadata/FrameworkAssembly.Identity.cs)优先使用转发后的真实定义，和分析器共用构建时生成的框架程序集名与公钥标记。只读取声明签名时按引用范围判断，未携带公钥标记的引用仅沿用已知框架名称。框架绑定和编译器合成的语言辅助方法分别判断。内联数组协议在[运行时声明](../src/SharpJs.BCL/module/SpanModule.cs)标记 `CompilerGenerated = true`，匹配时验证合成类型的特性。内部绑定可用 `TargetAssembly` 约束转发后的声明程序集。业务项目中的同名特性不参与规则生成。

[构建目标](../src/SharpJs.Sdk/build/SharpJs.targets)按项目的框架引用选择实现目录。需要补充实现时，项目使用 `SharpJsReference` 项，测试 CLI 使用 `--ref`。库调用方通过 `AssemblySet.Open` 传入依赖目录。[ILSpy](../src/SharpJs.Compiler/Ir/Decompiler/ILSpyImageResolver.cs) 和元数据解析使用同一组输入和搜索顺序。ILSpy 构建类型系统时借用的映像不会自动成为编译入口。

[FrameworkBodies](../src/SharpJs.Compiler/Reachability/FrameworkBodies.cs) 按映像、方法句柄和闭合实参记录判定。下表解释现有检查为何会挡住某个调用，可针对具体反例改进。

| 遇到的检查 | 目前如何判定 | 扩展前先核实 |
| --- | --- | --- |
| 实现与分派 | 需要真实托管体和闭合的类型、方法实参。标有 `MethodImplAttributes.Synchronized` 的方法依赖 CLR 监视器。开放虚槽需要确认接收者实现 | 优先核对输入映像和实际接收者。闭合泛型可以进入通用管线 |
| 签名与局部量 | 接受直接表示的原语、具体枚举及可递归表示的一维数组和按引用类型。部分具名类型可用运行时投影或已登记布局 | 同一类型在参数、局部、返回、复制和取址时能否保持含义。不要因某一处无法表示而禁用整个类型 |
| 实例布局 | 仅在需要实例存储时登记。部分直接继承 `Object` 或 `ValueType` 的闭合具体类型可通过，包括引用类型。还检查字段表示、布局和既有投影 | 原生载体、显式布局和特殊类型有各自的表示要求。仅调用静态方法无需凭空构造实例 |
| 静态字段与初始化 | 单独检查字段表示和存储来源。线程静态字段及 RVA 数据不能直接充当普通 JS 静态字段 | 验证每个闭合类型的初始化顺序、重入和失败缓存，沿实际依赖寻找缺口 |
| VM 占位和传递依赖 | 在已有的 ILSpy 树上核对方法或声明类型的内建标记和整个方法体的行为。缺少实现时报告实际调用位置 | 普通递归、同名重载调用和有软件实现的内建方法继续走托管翻译 |

例如 `BitOperations.PopCount` 在 .NET 11 x64 的实现先查询硬件能力，再选择 CPU 指令或软件算法。ES2022 没有该 CPU 协议。内部声明负责报告能力不可用，并在直接调用相应硬件指令时抛出 `PlatformNotSupportedException`。软件算法提供可执行的基线。若某个重载能映射到等价的 JS 操作，可在调用点改写，按最终引用决定软件算法是否进入产物。对未适配的 VM 占位体，由框架实现检查给出诊断。只看是否调用自身会误伤正常递归，只检查方法特性则会漏掉标在类型上的内建指令。

框架检查还要识别 CoreLib 中仅抛出平台异常、需要 VM 替换的内建方法。能构造该异常并不代表能执行这些原语。所有分支照常参与验证。若降级后的条件已是布尔字面量，发射器只输出选中的分支，按最终引用裁剪没有初始化副作用的自举实现。存在静态构造、顶层等待或其他模块依赖时保留求值。

这些检查决定当前实现能否继续验证，不能证明最终行为正确。工程缺少实现引用时应修正输入。没有方法体的入口不会产生 ILAst。显式平台适配解释调用方已有的调用节点，优化索引不参与实现选择。

### 整数异常与框架资源

在 .NET 11 中，整数 `Math.Abs` 取负后再检查符号，最小负数走 `ThrowNegateTwosCompOverflow`。保留这两层 IL 和构造异常的指令，只在 `System.Private.CoreLib` 的特定 `System.SR` 资源访问器上提供中性消息。其他程序集可以有同名的 `System.SR`，声明必须限定目标程序集。

`Math.Clamp` 在比较待裁剪值前先验证区间。无效区间走 `ThrowMinMaxException<T>`，随后上下界被装箱并传给 `SR.Format(string, object, object)`。这里选择仍有闭合类型的抛错方法作为适配边界。仅声明有差分证据的整数签名，按其有符号性和位宽生成十进制文本。64 位上下界始终保持 `BigInt` 精度。浮点、十进制及其他格式不能借用这些声明。

[资源清单](../src/SharpJs.BCL/Resources/FrameworkResources.json)按程序集选择资源键和文本参数。[同步工具](../scripts/csharp/sync-resources.cs)只从当前共享框架目录解析清单中的程序集，读取中性资源并生成 C# 常量。带参消息的占位符经验证后转换为 C# 字符串拼接。程序集不在当前框架内、缺键或格式超出支持范围时停止生成。用 `dotnet run --file scripts/csharp/sync-resources.cs -c Release -- --write` 更新，CI 以 `--check` 核对。

常量随调用方编译，带参方法仅在被调用时发射。这里不支持切换 UI 文化、卫星程序集或以资源键替换消息的运行时开关。

### 浮点位模式的适配边界

在 .NET 11 实现中，`Single` 和 `Double` 的 `IsFinite`、`IsInfinity` 检查浮点位模式，`Math.Abs(double)` 清除符号位，`Math.Min/Max(double, double)` 在两个零相等时还要区分符号。`Math.ScaleB` 先分段调整指数，再由整数位模式构造最后一个缩放因子。它们通过 `BitConverter` 调用 `Unsafe.BitCast<TFrom, TTo>`。后者在 CLR 上依赖按地址重解释与非对齐读取。

[UnsafeModule](../src/SharpJs.BCL/module/UnsafeModule.cs) 限定 `float32` 与 `int32/uint32`、`float64` 与 `int64/uint64` 的双向转换。相同宽度和方向的两个闭合签名共用一个自举方法。模块私有的 `DataView` 使用同一字节序写入和读取，保留符号位、次正规数和无穷。[常量发射](../src/SharpJs.Compiler/Emit/Output/JsEmitter.Estree.cs)保留负零和负 NaN 的负号。JS 的 `Number` 允许引擎归一化 NaN，跨引擎不保证 NaN 的位模式。其他宽度、结构体和引用类型不能从这些声明取得适配。

从上层方法到 `BitConverter` 都须可在普通验证闭包中定位。[同步清单](../scripts/csharp/bcl-mappings.json)选中的浮点判断模板只进入优化索引。[管线测试](../tests/SharpJs.Compiler.Tests/ManagedFrameworkPipelineTests.cs)检查基础 ILAst、实际命中和最终导入。[差分语料](../tests/corpus/bcl-bindings/BclBindings.cs)另外覆盖纯托管的 `IsNormal`、`IsSubnormal` 和 `IsNegative`，它们无需各自登记适配。

## 已接入的 ILAst 优化

[MathModule](../src/SharpJs.BCL/module/MathModule.cs) 为 `sbyte`、`byte`、`short`、`ushort`、`int`、`long`、`nint` 的 `Math.Min` 和 `Math.Max` 共 14 个重载声明 `Inline` 优化。基础调用始终指向 CoreLib 方法。编译时分三步核对。

1. [VerifiedBindingFacts](../src/SharpJs.Compiler/Ir/Binding/VerifiedBindingFacts.cs) 从已验证的实现读取比较方向和两条实际返回边。[BindingFacts](../src/SharpJs.Compiler/Ir/ILAst/Analysis/BindingFacts.cs) 按本次编译的程序集、方法句柄和绑定行保存事实，覆盖声明不会继承旧证明。
2. [WhitelistOptimization](../src/SharpJs.Compiler/Ir/ILAst/Transforms/WhitelistOptimization.cs) 只访问最终选用的词法树。对无虚槽、无需复制的调用，核对声明的 `ScalarRewrite` 与实际方法体，整数选择只复用已规范化且未写入、未取址的整数形参和整数常量。方向或条件不符时保留原调用。缺少差分证据的声明在构建期被拒绝。
3. [ModulePruning](../src/SharpJs.Compiler/Emit/Imports/ModulePruning.cs) 扫描最终 ESTree 中的模块导入别名和自举函数间的引用，清理已替换且无人使用的叶函数。未被读取且无可观察初始化的自举模块可以省去。有副作用的初始化沿实际导入链保留。实参有副作用或委托仍指向原函数时保留所需导出。

[整数选择差分](../tests/conformance/language/audit/numeric/IntegerSelection.cs)覆盖内部辅助函数、窄整数、超出安全整数范围的本机整数和有副作用的实参。典型的 `Math.Max(short, short)` 可以直接得到 `return a >= b ? a : b;`。同样的表达式也适用于零扩展后的 `ushort`。对于 `uint`、`ulong` 和 `nuint`，CIL 以无符号顺序解释包含高位的值，普通有符号比较不满足证明条件，保留 CoreLib 实现。

整数选择及浮点 NaN、正负无穷判断须由实际方法体证明后才能替换。带静态初始化的自举声明保留调用及依赖，避免改变异常时机。

使用 `emit --verbose` 查看实际命中的重载。扩充白名单时，在所属模块用完整签名指定已支持的 `ScalarRewrite`，并用 `DifferentialCase` 关联可执行证据。生成器在下次构建时更新索引。比如登记一个新的整数极大值重载后，优化器仍会逐个调用点检查实参能否安全复用。只在引入全新运算语义时扩展通用证明与改写规则。

## 如何判断 JS 质量

- **先验证行为。** 核对接收者与实参的求值次序、单次副作用、空引用检查时机、溢出与舍入、异常类型和时机、值复制、别名写回及资源释放。无法证明安全就保留基础实现。
- **再看结构。** 优先改进安全内联、常量传播、重复判空和多余临时变量消除。对照完整模块的 AST 和可读输出，核对额外包装函数、分派、导入与源码映射。
- **最后看代价。** 同输入统计入口和全部新增传递依赖的 JS 字节，计入实际引用的自举模块和共享类型，共享模块只计算一次。分别看单次调用与重复复用。声称性能收益时需提供固定环境下的测量。表项数和命中率只用于观察。

## 验收矩阵

下表给出回归目标。样本用于验证通用规则，生产代码不得对样本作特殊处理。

| 检查 | 输入与邻近反例 | 应观察到的结果 |
| --- | --- | --- |
| 阶段顺序 | 在同一模块直接调用并用委托引用同一方法 | 改写前保留带类型的调用节点，直接调用命中声明，委托仍可调用原方法。未采用的候选不引入依赖 |
| 方法组与间接调用 | `Enumerable.ToList<int>` 的静态、绑定首参和 `calli` 用法，`List<T>.Find` 的嵌套默认值，`ICollection<int>.Add` 的原生与用户实现 | 保留闭合类型与原方法身份。接收者只求值一次，工厂每次调用才执行。显式接口实现优先，空接收者在相应的 CIL 指令处抛错 |
| 取址与捕获 | [手写 IL](../tests/SharpJs.Compiler.Tests/M12ControlTests.cs) 在两条分支上取址，汇合后复用局部变量。[混合多播](../tests/corpus/async-delegates-generics/AsyncDelegatesGenerics.cs) 覆盖空首参与非空首参 | 同一指针支持两种委托和 `calli`。多播移除任一项后，剩余项的引用身份、捕获目标和实参顺序与 CoreCLR 一致 |
| 独立调用体 | 别名、内联、宿主、原始栈操作、闭合任务和托管值类型方法组，以及无法独立恢复的协议 | 直接调用和取址选择同一实现。只在委托中使用的依赖仍可执行，非法目标在发射前失败。核对原方法的可达性和最终引用 |
| 静态接口取址 | [约束方法组](../tests/corpus/async-delegates-generics/AsyncDelegatesGenerics.cs)、同名公开方法与显式实现、共享默认方法 | 只通过委托使用的显式实现仍可达。相同实现的直接取址与约束取址相等，不同实现不相等，共用默认实现的两个约束类型相等 |
| 自举签名 | 允许形参类型擦除，对比缺少接收者的实例适配、无结果的构造器工厂、字段读写和取址 | 生成器核对实际参数位置和返回值，拒绝残缺声明。字段操作数与验证器使用同一约定 |
| 跨程序集同名 | 业务 DLL 自定义 `System.Math.Abs(int)` 返回 `value + 100`，与真正的框架方法都传入 `-7` | 业务返回 `93`，框架返回 `7`。框架 `Abs(int.MinValue)` 仍抛 `OverflowException` |
| 整数异常资源 | 最小负数、相等和颠倒的上下界、超过安全整数范围的 64 位值、带副作用的三个实参 | 对照 CoreCLR 的返回值、异常类型、完整消息及求值顺序。分析与编译入口的基础闭包一致。未请求的消息不进入产物 |
| 无优化行 | 对照 `Math.Max(uint, uint)` 和同等托管比较，输入 `0x80000000u`、`5u` | 两者都返回 `0x80000000u`，确认框架方法体进入通用管线。分析器和编译器均不因缺行报错 |
| 框架值类型布局 | `new TimeSpan(ticks).Ticks`、`TimeSpan.Zero.Ticks` 和 `TimeSpan.MaxValue.Ticks`，邻近的引用类型字段仍要求适配或明确布局 | `.ctor(long)`、`.cctor`、`get_Ticks` 共享普通验证、ILAst 和 ESTree 发射，`long` 仍按 `BigInt` 编组 |
| 浮点位模式 | 两种精度的正负零、次正规数、有限极值、无穷和 NaN，另试不等宽转换 | 核对有符号及无符号读写和浮点分类。核实近邻签名不命中且框架方法进入通用管线 |
| 浮点缩放 | `Math.ScaleB` 依次传入 `(1.5, 2)`、`(0, 1024)`、`(0.5, 1024)`、`(2, -1075)` | 依次为 `6`、`0`、2 的 1023 次幂和最小正次正规数。先算 2 的幂再乘会过早溢出或下溢 |
| 同点多态 | 同一 `ICollection<int>.Add` 调用点分别传入用户显式实现和原生载体 | 前者执行用户代码一次，后者走适用的载体实现，二者的副作用均可观察 |
| 原始操作数 | 装箱字符与字符地址、枚举和元组的 `ToString`，以及由普通自举方法覆盖的 `Monitor` | 使用调用声明的操作数约定，保留接收者协议，覆盖后无多余同步事件 |
| 创建序列 | 空数组、直接构造的列表与 `ToList` 的结果，分别用引用和值类型元素 | 区分列表与数组，只有引用元素允许协变。非泛型枚举按元素类型装箱，排序使已创建的列表枚举器失效 |
| 返回默认值 | 空列表、匹配与未匹配的谓词、可变结构体与引用对象 | 闭合返回类型决定默认值与复制行为。命中即停止，谓词修改列表元素时重新读取命中位置 |
| 优化与拒绝 | 同一可译方法分别缺行、标记 `Discard`、标记 `Reject`，另查相邻重载和不可达调用 | 前两项正常编译，只有命中显式禁项的可达调用由编译器报 `SJS0009` 并拒绝输出。相邻重载不受影响 |
| 索引隔离 | 给一组重载增加单条声明，另试同签名不同程序集、同一方法多条声明和开放排除 | 原有规则仍生效，只有新增的目标重载获得改写。单条排除只影响自身范围内的改写 |
| 必要适配 | 对照具备适配的宿主调用与缺少适配的外部无体调用 | 前者按平台契约工作，后者报告具体边界 |
| 生成代价 | 对照 `Math.Max(int, int)` 的通用实现、候选导入与等价条件表达式，另用有副作用的实参 | 核对单次求值、完整模块和依赖增量。无可说明的收益时保留通用实现 |

**验收方法**　固定工具链、实现 DLL、输入、必要适配和禁用契约，将新增声明前后的产物进行比较。[白名单测试](../tests/SharpJs.Compiler.Tests/WhitelistOptimizationTests.cs)核对原始调用、阶段顺序、实际命中、产物体积与依赖。[差分运行器](../tests/differential/README.md)将普通输出和 Source Map 输出分别与 CoreCLR 对照，检查重编译确定性、模块图和公开声明。

## 评审时先问

1. 删除该优化行后，哪个通用实现或必要适配仍能正确执行？如果无法回答，先补齐基础能力或明确真实限制。
2. 同样的 IL 出现在另一个程序集、重载或接收者上，规则是否仍然正确？哪个反例验证了边界？
3. 业务代码的可观察行为如何验证？最终 JS 的哪一处改进值得保留这条专用规则？
