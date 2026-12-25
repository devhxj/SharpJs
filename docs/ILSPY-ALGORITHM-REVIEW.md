# SharpJs M9 · ILSpy ILAst 到 ESTree

本报告保留 M9 的上游机制清单。现行变换选择、节点使用范围、性能和验证结果以 [M10 报告](M10-ILAST.md) 为准。

**目标架构**由 [GOAL §5.3](../GOAL.md#53-反编译质量目标m8) 定义。SharpJs.Compiler 直接使用 `ICSharpCode.Decompiler` 的 CIL 读取与 IL 变换，以库返回的 `ILFunction` 为结构化方法 IR。SharpJs 参考 ILSpy 从 ILAst 构造 C# AST 的分工，直接构造 Acornima ESTree。CLI 通过 Compiler 使用引擎，输出的 ES2022 模块无需 ILSpy。

**2026-12-24 已接入生产。** [生产管线](../src/SharpJs.Compiler/Ir/StructuredMethodPipeline.cs) 从真实 ILAst 生成 JS 词法计划，再构造 Acornima 节点。下文区分生产配置、上游参考机制与可扩展的反例，完整上游清单不等于生产启用列表。[生产实测与限制](ILAST-INTEGRATION.md#8-m9-集中验证) 记录覆盖、性能和验证证据。

| 阅读目的 | 对应章节 |
|---|---|
| 接入实际引擎，替换旧管线 | [生产接入](#1-生产接入) · [目标访问器](#2-目标访问器) · [变换与失败处理](#3-变换与失败处理) |
| 核对转换语义 | [局部与异常](#4-数据流真实局部与异常) · [控制流](#5-控制流与语句构造) · [表达式和调用](#6-表达式和调用) · [作用域与来源](#7-语句词法作用域和来源) · [高层结构](#8-高层结构跨方法分析和协议) |
| 查上游实现和验收条件 | [注册表](#9-上游变换注册表) · [反例矩阵](#10-反例与验证矩阵) · [迁移验收](#11-迁移与验收) |

## 1. 生产接入

### 1.1 输入与职责

两次读取使用同一实现程序集、方法和闭合实例。SharpJs 先完成扫描、可达性、泛型、绑定及 CIL/CFG 验证。验证成功后让 ILSpy 读取原方法体并恢复结构。后端结合两者的语义信息，直接访问库的树。

```text
程序集 + 方法句柄 + 闭合实例
    ├─ SharpJs 扫描、可达性、绑定、CIL/CFG 验证 → 已验证语义与来源
    └─ 验证成功 → ICSharpCode.Decompiler.IL.ILReader → ILFunction
                       ↓ 受控的上游 IL transforms
                 结构化 ILFunction + SharpJs 语义信息
                       ↓ 表达式访问器 / 语句访问器 / 调用构造器
                 Acornima ESTree → 模块、类型、运行时引用与映射
```

上游依据为 [ILSpy 固定提交](https://github.com/icsharpcode/ILSpy/tree/fd0a28d0fd441f7b0cf4e586c81ec9579238ca4f/ICSharpCode.Decompiler)。`ICSharpCode.Decompiler` 11.3.0.10298 的 nuspec 指向该提交，声明 MIT 许可。文中的上游路径以 `ICSharpCode.Decompiler/` 为根，测试样本以 `ICSharpCode.Decompiler.Tests/TestCases/` 为根。SharpJs 的代码位置对应 `b2c91057e1bf46cbfaa6343c30a5eb097248c465` 及 2026-12-24 的 M8、M9 工作区改动。

### 1.2 工程和会话

[Compiler](../src/SharpJs.Compiler/SharpJs.Compiler.csproj) 使用固定版本的直接包引用。[CLI](../src/SharpJs.Cli/SharpJs.Cli.csproj) 通过项目引用获得依赖。增量缓存键包含编译器和引擎文件摘要、执行配置以及输入依赖。生产读取与测试的完整变换模式共用下列实现。

| 实现 | 职责与边界 |
|---|---|
| [ILAstSession](../src/SharpJs.Compiler/Ir/Decompiler/ILAstSession.cs) | 每次发射管理一个会话，按实现映像复用类型系统。检查 MVID，隔离解析过程与扫描根。生产直接使用已验证方法，测试还可单独调用 `Recover` |
| [ILAstPipeline](../src/SharpJs.Compiler/Ir/Decompiler/ILAstPipeline.cs) | `ILReader.ReadIL` 后建立方法独立的 `ILTransformContext` 并运行 `ILFunction.RunTransforms`。完整对照模式由 C# 工厂建立命名空间作用域。取消向上传递，读取失败不暴露半成品 |
| [语义关联](../src/SharpJs.Compiler/Ir/Decompiler/ILAstTranslation.cs) | 记录原节点范围、单义成员及按 IL 偏移分组的验证操作。同一位置不同成员不取首项。经操作类型、成员与范围核对后，单条 CIL 的多步展开只在该指令内部解析操作数。执行配置不跨方法内联 |
| [生产入口断言](../tests/SharpJs.Compiler.Tests/Translation/StructuredMethodTests.cs) 和 [全语料检查](../tests/SharpJs.Compiler.Tests/ILAstPipelineTests.cs) | 检查提供者、节点、阶段和最终 AST。标准配置对照与实际发射分别执行，独立行为依据见 CoreCLR/JS 差分 |

### 1.3 上游节点与现有代码的去向

生产入口对所有方法使用上游结构恢复结果。通用 CFG 归约器和旧异常分派器均已移除。下表说明上游输入与目标处理的分工。

| 上游实际输入 | SharpJs 下游决定 | 对应现有实现的去向 |
|---|---|---|
| `ILFunction`、`ILVariable`、`LdLoc`、`StLoc`、`LdLoca` | 直接用变量对象作为绑定键。参数、局部、栈临时和捕获分开处理。保留必要的初始化和地址 | 已移除 `ReadBlocks` 和自研 `SplitVariables`。保留 JS 声明与名称分配 |
| `BlockContainer.Kind`、`Block`、`Branch.TargetBlock`、`Leave.TargetContainer` | 建立容器栈，区分返回、继续点、离开当前或外层容器。容器末尾的 leave 不一定是 return | 由上游恢复循环，目标层识别合法迭代、步进和清理。保留尚未归约边的 JS 标签计划 |
| `IfInstruction`、`SwitchInstruction.Value/Sections`、`SwitchSection.Labels` | 按值上下文和语句上下文分派，保持范围、缺省、共享体与短路。不能穷举补集标签 | 复用上游条件和 switch 恢复，保留 JS 的有符号归一、真实字符串绑定证明和 case 作用域 |
| `BinaryNumericInstruction`、`Comp`、`Conv`、`LdObj`、`StObj`、字段和数组地址 | 从节点与原指令语义共同恢复符号、检查、截断、复制及位置。区分值与可写存储 | 继续使用数值运行时、编组和引用单元。[BoundMethod](../src/SharpJs.Compiler/Ir/Binding/BoundMethod.cs) 在验证边界消化栈槽，目标表达式使用上游节点操作数 |
| `Call`、`CallVirt`、`NewObj`、`LdFtn`、`LdVirtFtn` | 从原方法身份、实例和调用种类解析 `TypePlan`、Binding、宿主和 ESM。保留约束前缀、检查点及工厂 | 保留目标调用构造和运行时适配。禁止依赖反编译后的显示名称重新选重载 |
| `TryCatch`、`TryFinally`、`TryFault`、`Throw`、`Rethrow` | 与验证层处理器、筛选器、leave 目标及清理链核对，保留原异常对象 | 上游结构可用于原生 try。SharpJs 的两阶段筛选、跨帧搜索及必要分派仍承担可执行语义 |
| 嵌套 `ILFunction`、局部函数与捕获 | 验证词法归属、原始方法键、实例及委托身份。已确定的捕获信息可减少重复形状分析 | `LocalFunctions` 和 `MethodUseSites` 在跨方法绑定阶段核对可见性、逃逸和委托身份 |
| 未实现的节点、丢失的绑定来源或不可证明的变换 | 先尝试禁用相应高层恢复后从原始方法重新读取，限制重试次数。仍不支持时明确记录方法、阶段、节点和偏移 | 保守重读一次仍失败时报告 SJS0010，不生成部分产物 |

## 2. 目标访问器

### 2.1 转换分工

上游 `CSharpDecompiler` 先运行 `GetILTransforms()` 返回的变换，再由 `StatementBuilder`、`ExpressionBuilder` 和 `CallBuilder` 生成 C# AST，最后执行 `GetAstTransforms()`。SharpJs 直接复用到 IL 变换结束为止。后两步分别对应 ESTree 构造和 JS 后处理。

上述 C# 构造器及 `TranslatedExpression` 在固定提交中均为程序集内部类型。目标访问器只依赖公开 ILAst 和变换入口，无需反射或 C# 文本中转。`ILInstruction.CheckInvariant` 和 `ILFunction.FindUnusedILRanges` 也属于内部实现，SharpJs 通过公开节点核验所需性质。

### 2.2 方法级语义信息

以库的 `ILFunction`、`ILInstruction`、`ILVariable` 和容器对象为键。下表列出访问器要读取的关系，只有上游节点无法表达的信息才需要另建附表。

| 信息 | 最低内容 | 生产者 → 消费者 |
|---|---|---|
| 定义和位置 | 方法实例、变量身份、定义序号、基本块、子操作数路径、原始 IL 范围 | 读入与重写 → 拆分、来源、诊断 |
| 控制边 | 源终结操作、分支臂或 case 序号、目标、所属区域、清理链、恢复类型 | CFG 与异常规划 → 条件、循环、switch、发射 |
| 读取事实 | 可达定义集合、可能未赋值、非空与精确类型、存储与别名、失效条件 | 数据流 → 传播、声明、调用、复制 |
| 求值位置 | 必经或可跳过、执行次数、前序操作、保护范围、可能抛错和读写对象 | 表达式与调用分析 → 内联、提取、短路、模板 |
| 语义表示 | 验证栈类型、真实存储类型、符号与宽度、布尔用途、值或地址、必要转换 | 类型与绑定 → 目标表达式、参数、返回和写回 |
| 改写结果 | 消费的边和定义、保留的来源、失效集合、拒绝原因、代价变化 | 变换 → 重新分析、调度、可读性报告 |

同一条边可有多个 case 标签，键要能区分每次分派。一个树节点可以归属于多个原始 IL 区间。反过来，复制一个来源标记不产生第二次求值。以上信息应与 Acornima 节点、模块导入写入和打印状态解耦。

### 2.3 直接实现 ILAst → ESTree 的入口

上游 `IL/Instructions.cs` 的 `ILVisitor<T>`、`ILVisitor<C, T>` 与 `ILInstruction.AcceptVisitor` 是生产入口。SharpJs 先保存可调整声明和求值顺序的目标计划，再构造 Acornima 节点。

| 目标端组件 | 入口与返回 | 具体责任 |
|---|---|---|
| 方法构造器 | 输入库的 `ILFunction` 与已验证方法的语义信息，返回 Acornima `FunctionBody` | 为每个方法建立符号、作用域、容器、异常和来源上下文。直接从 `function.Body` 启动访问。嵌套函数有独立的返回目标 |
| [语句访问器](../src/SharpJs.Compiler/Ir/Decompiler/ILAstStatements.cs) | `ILVisitor<Flow>` | 遍历真实容器、分支、循环、switch 和保护区。返回词法语句、转移和出口，由 `MethodWriter` 生成语句节点 |
| [表达式访问器](../src/SharpJs.Compiler/Ir/Decompiler/ILAstExpressions.cs) | `ILVisitor<List<StLoc>, ILInstruction>` | 第二个类型参数是目标表达式。前缀和来源随求值点保留，短路右侧用独立前缀。`StructuredExpressionLowerer` 依据值、条件或布尔上下文生成表达式节点 |
| [调用构造器](../src/SharpJs.Compiler/Ir/Decompiler/ILAstCalls.cs) | `CallInstruction`、实参和验证操作 | 保留接收者、构造、虚派发、委托、泛型、宿主和模块身份。提取必要快照后再执行检查和模板代入 |
| 目标树后处理 | 输入已构造的 ESTree 及语义附表 | 仅做 JS 特有的声明、命名、标签、作用域和必要语法整理。统一使用现有 Acornima 打印与映射路径 |

例子是 `return flag ? F() : G()`。若上游已经生成指向当前函数的 `Leave`，其值为 `IfInstruction`，语句访问器按返回类型请求值，表达式访问器将条件按布尔上下文访问，再分别访问两个分支。两臂只有表达式时构造 `ReturnStatement(ConditionalExpression(...))`。若一臂需要多条局部语句，则在对应的 `IfStatement` 分支内产生前缀和 return。两种情况都不能先把 F、G 两次调用求值完再选择。若上游已给出两个独立 leave，直接按语句访问也成立。

循环同理。`ContainerKind.While` 的继续点取入口，`DoWhile` 取尾部测试，`For` 取步进块。公开的 `BlockContainer.MatchConditionBlock` 与 `MatchIncrementBlock` 可核对形状。对 `Block` 还要处理非 Nop 的 `FinalInstruction`。`VisitBranch` 和 `VisitLeave` 按真实对象身份查区域栈，生成 `BreakStatement`、`ContinueStatement`、`ReturnStatement` 或必要标签。不要从生成的 JS 文本反推块关系。

### 2.4 上游全部访问器入口清单

固定提交的 `ILVisitor<C, T>` 有 **100 个 Visit 方法**。下表按去掉 Visit 前缀的名称分组，逐一说明目标端处理策略。这里是接口覆盖设计，未声称已有 100 种 JS 实现。一个节点可能在语句和值两种上下文出现。没有注册变换产生某种节点也应保留默认拒绝路径。

| 访问器后缀 | 转换入口和语义要求 |
|---|---|
| `InvalidBranch`、`InvalidExpression` | 输入或恢复失败，携带位置和阶段，不允许作为有效表达式继续打印 |
| `Nop`、`DebugBreak` | 空操作可保留来源。调试中断依已支持语义显式处理或诊断，不能一并吞掉 |
| `ILFunction`、`BlockContainer`、`Block` | 方法、词法范围、控制流和有结果的特殊块。根据 Kind 区分控制块、表达式块与初始化序列 |
| `Branch`、`Leave`、`IfInstruction`、`SwitchInstruction`、`SwitchSection` | 容器出口与值上下文分派，详见 §5 |
| `TryCatch`、`TryCatchHandler`、`TryFinally`、`TryFault`、`Throw`、`Rethrow` | 保护范围、两阶段搜索、原异常身份和清理优先级，详见 §4 |
| `LockInstruction`、`UsingInstruction`、`YieldReturn`、`Await` | 仅在能兑现协议时直接转换，否则限制相应上游语法恢复，保留已支持的底层调用和状态机 |
| `BinaryNumericInstruction`、`BitNot`、`Comp`、`Ckfinite`、`Conv`、`SizeOf` | 目标数值、比较、有限性、宽度及布局。未知布局或缺少必需检查时拒绝 |
| `NumericCompoundAssign`、`UserDefinedCompoundAssign`、`UserDefinedLogicOperator` | 先恢复目标地址、调用和写回语义。只在等价时选择 JS 运算符 |
| `NullCoalescingInstruction`、`ThreeValuedBoolAnd`、`ThreeValuedBoolOr`、`NullableUnwrap`、`NullableRewrap` | 区分惰性、三值语义与可选链边界。缺失值类型绑定时延续诊断 |
| `LdLoc`、`LdLoca`、`StLoc`、`AddressOf` | 变量读取、取址、写入结果、临时地址与一次求值 |
| `LdStr`、`LdStrUtf8`、`LdcI4`、`LdcI8`、`LdcF4`、`LdcF8`、`LdcDecimal`、`LdNull`、`DefaultValue` | 常量按真实表示构造。UTF-8 数据、decimal、特殊浮点和结构体默认值分别走支持路径 |
| `Call`、`CallVirt`、`NewObj`、`LdFtn`、`LdVirtFtn`、`LdVirtDelegate` | 调用构造器、虚派发、工厂、委托身份与创建时检查 |
| `LdFlda`、`LdsFlda`、`LdObj`、`LdObjIfRef`、`StObj` | 区分静态字段、按址接收者、条件解引用、复制和间接写回 |
| `CastClass`、`IsInst`、`Box`、`Unbox`、`UnboxAny` | 类型标签、地址与值的区别、失败是返回 null 还是抛错 |
| `NewArr`、`LdLen`、`LdElema`、`LdElemaInlineArray`、`StringToInt` | 数组创建、长度、元素地址、内联数组和字符串键映射。保留边界检查和缺省路径 |
| `MatchInstruction`、`DeconstructInstruction`、`DeconstructResultInstruction` | 绑定成功路径、模式变量和求值一次的解构结果。需要显式处理模式失败路径 |
| `LdTypeToken`、`LdMemberToken`、`ExpressionTreeCast` | 只接受当前契约能解析的令牌和操作。禁止隐式新增反射或表达式树运行时 |
| `PinnedRegion`、`Arglist`、`CallIndirect`、`LocAlloc`、`LocAllocSpan`、`Cpblk`、`Initblk`、`GetPinnableReference`、`MakeRefAny`、`RefAnyType`、`RefAnyValue` | 独立核实验证与支持范围。允许现有明确支持的安全模式，其他输入按原诊断处理 |
| `DynamicCompoundAssign`、`DynamicLogicOperatorInstruction`、`DynamicBinaryOperatorInstruction`、`DynamicUnaryOperatorInstruction`、`DynamicConvertInstruction`、`DynamicGetMemberInstruction`、`DynamicSetMemberInstruction`、`DynamicGetIndexInstruction`、`DynamicSetIndexInstruction`、`DynamicInvokeMemberInstruction`、`DynamicInvokeConstructorInstruction`、`DynamicInvokeInstruction`、`DynamicIsEventInstruction` | dynamic 属于 GOAL §2 非核心项。列出上游节点便于识别和拒绝，不能把动态绑定默认为普通 JS 属性访问 |

建议版本升级时重新比对两个泛型访问器的实际入口。`Default` 只用于显式移交给另一访问器或产生可定位的拒绝结果。禁止用 `ToString()`、空语句或 undefined 兜底。

## 3. 变换与失败处理

### 3.1 变换配置

执行配置 `ilspy-estree-v2` 保留控制流简化、变量拆分、内联、返回归约、出口检测、整数和字符串 switch、循环检测、条件恢复、受限的空合并及高层循环变换。语句组保留 `ConditionDetection` 与包含内联和空合并的 `StatementTransform`。禁用会抹去状态机、指针或委托缓存等执行操作的 C# 重写。JS 名称由目标层分配。保守配置另去掉 switch 识别、空合并、高层循环和嵌套改写，最多从原始方法重读一次。单块、单入口且不含嵌套容器、分支、条件、switch 和保护区时，只需变量拆分和首轮内联。独立导出的协议恢复另用完整配置。完整顺序以 [BuildTransformPlan](../src/SharpJs.Compiler/Ir/Decompiler/ILAstPipeline.cs) 为准。

- 以 `CSharpDecompiler.GetILTransforms()` 的原顺序为起点。先简化再拆分、循环检测先于条件识别、缓存委托先于空合并等依赖要保留。`BlockILTransform` 内还有子变换，过滤顶层列表无法控制全部行为。
- 保持 `UseRefLocalsForAccurateOrderOfEvaluation`。对 `AsyncAwait`、`YieldReturn`、`AnonymousMethods`、`LocalFunctions`、`UsingStatement`、`LockStatement`、`LiftNullables`、`SwitchStatementOnString`、`NullPropagation` 等逐类核对输入和输出。在对应访问器和语义证明就绪前关闭可能抹去协议的高层改写，仍复用其余管线。设置名称本身不能保证所有嵌套变换都已关闭。
- `ILTransformContext` 和 `BlockILTransform` 持有执行状态。一个会话串行复用 reader 和各配置的变换实例，每次读取新建树和上下文，分离警告及序列点。设置、符号模式和程序集解析路径必须可重现。取消向上传递，失败后使用新树重新开始。
- 语义关联至少使用程序集映像身份、方法 token、闭合实例、原始指令范围及操作种类。上游的 `IMethod` 可能指向泛型定义或经变换的合成目标。遇到歧义，回到可解释的原始操作。不得按一个 offset 选第一条绑定。
- 成本分开测量验证读取、引擎读取、变换、适配和打印。双读期间不要再无条件运行第三套自研恢复。缓存只复用可安全共享的内容，不把可变 `ILFunction` 跨实例重写。保持 CLI 与库的输出一致。

### 3.2 引擎提供的机制与后端检查

下表引用上游内部实现以解释结果。调度、树维护和语句重访由引擎执行。检查点放在公开的输入、变换输出及 ESTree 转换边界。

| 编号 | ILSpy 的具体机制 | SharpJs 的检查 |
|---|---|---|
| R01 | `IL/ILReader.MergeStackTypes`、`ResetForReimport`、`CheckOutgoingEdges`、`FlushExpressionStack` 将前驱类型变化、边调整和栈物化分开 | 已有验证层。保留每个入口的类型来源与前驱，合并错误报告冲突的两条边。上游遇到异常输入的容错转换不能放宽 SharpJs 的验证 |
| R02 | `IL/BlockBuilder.CreateContainerStructure`、`ConnectBranches` 与 `ILReader.PrepareBranchTargetsAndStacksForExceptionHandlers` 分开建立范围、入口和连接 | 现有 CFG 与异常规划可复用。明确普通分支、异常对象入口、leave、异步恢复入口，禁止把处理器首条读取误认作普通栈值 |
| R03 | `IL/Instructions/ILInstruction.SetChildInstruction`、`Connected`、`Disconnected`、`InvalidateFlags` 维护父子与效果。`ILVariable.AddInstruction/RemoveInstruction` 维护用途 | 把变换完成的 `ILFunction` 视作只读输入。变量以对象身份索引，新增的 JS 临时量单独记录。不要修改上游节点或跨实例共享可变子树 |
| R04 | `IL/Instructions/ILFunction.RunTransforms` 及 `ILInstruction.CheckInvariant` 在调试路径验证阶段、所有权、类型、标志和连接状态 | 使用公开 API 检查无效节点、未解析的目标和缺失的类型信息。记录最后完成的阶段。上游调试断言无法代替 Release 输入验证 |
| R05 | `IL/Transforms/BlockTransform` 与 `StatementTransform.RequestRerun` 按逆序语句位置重新启动整组规则，合并重访位置 | 由引擎管理组内重访。分别记录请求运行的变换、实际完成的阶段和访问器遇到的节点。注册次数不能代表命中次数 |
| R06 | `IL/Transforms/ILExtraction.Extract` 沿祖先寻找合法提取点，登记不能跨越的前序操作，检查循环、条件和 switch 位置 | 模板、接收者或多次使用的值需要暂存时，把前缀语句放在原执行路径的最近合法位置。不得越过短路、循环测试、保护范围或前序副作用 |
| R07 | `IL/Patterns/Match`、指令 `Match` 与 `IL/SlotInfo` 支持结构匹配与子槽限制，`IL/Transforms/ILInlining.FindLoadInNext` 检查路径 | 上游模式产生的候选还须核对类型、绑定、别名与求值次数。目标端只改写能证明等价的表达式 |
| R08 | `ILFunction.FindUnusedILRanges` 与 `ILInstruction.CombineILRange` 处理来源区间 | 单个节点可能遗漏不连续的原始区间。结合 [SourceSymbols](../src/SharpJs.Compiler/Metadata/SourceSymbols.cs) 维护来源和删除理由，详见 §7 |

### 3.3 失败与重试

| 时点 | 检查 | 失败处理 |
|---|---|---|
| 验证 | 可达块终结、栈合并、处理器入口、地址及类型 | 报告方法实例、IL 偏移、前驱和冲突类型。验证失败直接终止 |
| IL 读取与变换 | 节点有效性、成员来源、警告和已完成阶段 | 丢弃失败的函数。配置导致语义信息丢失时，限定重试次数并从原始方法体重读 |
| 转换 | 变量身份、求值位置、合法的容器出口、清理链、绑定身份 | 候选通过检查后才提交声明、导入、名称与来源。无法解释的节点须给出方法、阶段和位置 |
| 发射前 | 可见绑定、初始化、导入、来源及模块依赖 | 不输出部分模块。区分不支持的输入与有明确定义的异常或不可归约控制流分派 |

[SessionReuseTests](../tests/SharpJs.Compiler.Tests/SessionReuseTests.cs) 核对取消、失败以及下一次读取的树与诊断隔离。[StructuredFlowTests](../tests/SharpJs.Compiler.Tests/StructuredFlowTests.cs) 检查重复翻译后的操作数和输出。

## 4. 数据流、真实局部与异常

### 4.1 三种容易混淆的关系

**支配**回答所有到达某点的路径是否经过某块。**可达定义**回答某个读取能观察到哪些写入。**确定赋值**回答是否存在一条可达路径在读取前没有完成所需赋值。即使一条赋值语句所在的块支配读取，赋值右侧抛错也可能让处理器看到旧值。消费上游结果时必须区分这三类事实。

| 编号 | ILSpy 入口 | 上游结果与转换约束 |
|---|---|---|
| D01 | `FlowAnalysis/DataFlowVisitor.VisitBlockContainer` 第 371 行 | 引擎按逆后序处理输入变化的块，单调合并到稳定。目标端区分不可达路径与可达但缺少证明的路径 |
| D02 | `ReachingDefinitionsVisitor.FindAllStoresByVariable/CreateInitialState/HandleStore` | 按变量给写入分组。读取取得当前位置的可达集合，完成写入后移除同一存储的旧定义再加入新定义。正常合流取并集。初值单列，不能用空集合代替 |
| D03 | `DefiniteAssignmentVisitor.VisitLdLoc/VisitLdLoca/HandleCall/HandleLocalFunctionUse` | 可用“可能未赋值”集合，正常合流取并集。调用的 out 写入只在有相应保证的正常返回边生效。被捕获函数的读写纳入调用点，未知逃逸保守处理 |
| D04 | `IL/Transforms/SplitVariables.GroupStores`、`DetermineAddressUse`、`GetAddressLoadForRefLocalUse` | 使用上游拆分后的 `ILVariable`。取址、ref 逃逸或处理器可见的存储必须保留身份。不能仅按局部槽号合并或按读取次数复制 |
| D05 | `RemoveDeadVariableInit.ResetUsesInitialValueFlag`、`CopyPropagation.DoPropagate` | 检查初值是否可见。未读的存储仍可能有抛错的右侧。删除 JS 写入前核对地址、捕获和异常观察，保留右侧的可观察求值 |
| D06 | `DataFlowVisitor.HandleBinaryWithOptionalEvaluation/VisitNullableUnwrap/VisitIfInstruction` | 短路右侧和可选访问的写入只出现在执行该臂的路径。合流后非空、精确类型和取值范围只保留所有可达路径都认可的事实。重写或别名写使事实失效 |
| D07 | `DataFlowVisitor.HandleTryBlock/VisitTryCatch` 第 505–555 行 | 区分正常状态与异常观察状态。过滤器拒绝前发生的写入可能被后续过滤器看到。对于可能有副作用再抛错的调用，不能假设所有被引用存储维持调用前值 |
| D08 | `VisitTryFinally/ProcessBranchesLeavingTryFinally` 与各自的 `TriggerFinally` | 按离开目标暂存分支，清理成功才传播到原目标。可达定义与确定赋值采用不同规则。清理抛错取消原继续路径。`fault` 只作用于异常展开 |
| D09 | `IL/Transforms/DetectCatchWhenConditionBlocks`、`CSharp/StatementBuilder.MakeTryCatch/VisitTryFault` | 将上游处理器和筛选器与验证层的异常范围对齐。保留 [异常搜索](../src/SharpJs.Compiler/Emit/Methods/JsEmitter.ExceptionSearch.cs) 的执行次序，常规执行关闭会折叠类型检查的 I09 |

### 4.2 为什么 finally 不能照搬普通合流

上游 `ReachingDefinitionsVisitor.State.TriggerFinally` 第 136 行在原路径可达时用 finally 末态近似。该末态可能混有异常路径。`DefiniteAssignmentVisitor.State.TriggerFinally` 第 85 行对“可能未赋值”位集取交集，因为正常完成的 try 或 finally 任一保证写入就足够。普通分支合流却取并集。这两套规则的精度和用途不同。

下例在 [SearchAndUnwind 与 StoredResult](../tests/corpus/ilspy-adoption/ILSpyAdoption.cs) 中加入了跟踪写入和别名的变体。

```csharp
int value = 1;
try
{
    value = ReadOrThrow();
    return value;
}
catch (Exception ex) when (Observe(ex, value))
{
    return value + 10;
}
finally
{
    Record(value);
    value = 9;
}
```

- 正常返回先保存返回值，finally 的后续赋值不能改变已保存的标量。若 `ReadOrThrow` 抛错，过滤器看到 1。
- 过滤器拒绝或自身抛错，按 CLR 的搜索规则继续。清理晚于搜索。`Record` 若抛错，原返回或待传播的异常被替代。
- 经 ref 改写后抛错时，过滤器和清理均看到 4，轨迹为 449。按值与按址返回分别得到 39 和 96。

### 4.3 保护区与出口

将 `TryCatch`、`TryFinally`、`TryFault` 的容器嵌套与验证层异常表核对。每次离开保护范围时，记录普通或异常出口、恢复入口、外部可见的存储及清理链。多条 leave 只有在清理链和继续目标一致时才可共享出口，各自的返回值和副作用仍在原处求值。

跨范围引用继续使用外层存储。保护区共享同一套 ILAst 访问器，不能确定作用域和处理器身份时拒绝输出，限制见 [GOAL §6.5](../GOAL.md#65-异常m3)。

## 5. 控制流与语句构造

### 5.1 从容器和边选择 JS 出口

| 编号 | ILSpy 参考位置 | 目标端处理 |
|---|---|---|
| F01 | `IL/ControlFlow/ControlFlowSimplification.SimplifyBranchChains/CombineBlockWithNextBlock` | 消费简化后的边。即使两个分支目标相同，也应保留会抛错或写入的条件求值，不能越过保护范围 |
| F02 | `FlowAnalysis/Dominance.FindCommonDominator/MarkNodesWithReachableExits`、`IL/ControlFlow/LoopDetection.FindExitPoint/PrepareReverseCFG` | 引擎在循环候选范围内用反图和公共支配祖先选择出口。后端读取容器与目标身份，区分真实延续点、无普通出口的循环及直接返回 |
| F03 | `LoopDetection.ValidateExitPoint/ExtendLoopHeuristic/DetectSwitchBody` | 检查离开 switch 的边是否实际指向外层循环继续点。保留无法用顺序语句表达的前向边 |
| F04 | `IL/ControlFlow/ExitPoints.CompatibleExitInstruction/ChooseExit`、`ConditionDetection.MergeCommonBranches/PickBetterBlockExit` | 跨层退出关联目标容器和清理链。只有目标、返回值求值及清理都等价时才合并退出 |
| F05 | `ConditionDetection.InlineTrueBranch/IntroduceShortCircuit/OrderIfBlocks` 与 `ReduceNestingTransform.CanDuplicateExit/ComputeStats` | 按终止性选择提前返回和短分支。保留有操作的右臂，禁止复制可观察求值。浮点比较取反须保持无序结果 |
| F06 | `HighLevelLoopTransform.SplitConditions/MatchDoWhileLoop/GetIncrementBlock/StoresRefLocalUsedAfterLoop` | 从循环容器读取条件和步进。多回边中只要有一条绕过步进，就不能统一为 JS for 更新式。退出后仍可见的 ref 局部留在外层 |
| F07 | `SwitchAnalysis.AnalyzeCondition/MakeSetWhereComparisonIsTrue`、`SwitchDetection.AdjustLabels/UseCSharpSwitch/SwitchUsesGoto` | 读取标签区间及默认补集。宽区间保留比较，避免逐值展开。无符号边界及溢出偏移保持原位宽 |
| F08 | `SwitchOnStringTransform.MatchRoslynSwitchOnString/MatchRoslynSwitchOnStringUsingLengthAndChar/ValidateUsesOfSwitchValueVariable` | 核对原始相等绑定、选择器稳定性、UTF-16 单元、空值、越界和未命中路径。不能证明时关闭相应高层改写并重读 |
| F09 | `StatementBuilder.TranslateSwitch/ConvertSwitchSectionBody/VisitBranch/VisitLeave` | 建立目标到 case 的映射，核对每条入边，区分共享尾部、臂内 continue 和外部出口。JS 没有 goto case |
| F10 | `StatementBuilder.ConvertLoop/ConvertBlockContainer/IsFinalLeave` 与 `CSharp/Transforms/FlattenSwitchBlocks` | 分别解析最近可 break 目标与最近可 continue 目标。只为跨层跳转创建必要标签，保留 case 词法隔离 |

### 5.2 端到端样例一 · SwitchInLoop

[原始方法](../tests/corpus/readable-structures/ReadableStructures.cs) 同时包含循环出口、case 返回、两条继续边和一个只在部分路径执行的尾部。[ILAstRegions](../src/SharpJs.Compiler/Ir/Decompiler/ILAstRegions.cs) 将共享目标置于所属容器内，省略能自然落下的尾部跳转。

| 原始路径 | 应有语义 | 建议的结构 |
|---|---|---|
| 入口 `count <= 0` | 不递减，直接返回累计值 | while 的否定出口 |
| 0 | 返回 `sum + 10`，不执行公共尾部 | case 内 return |
| 1 | 回到条件，不执行尾部 | continue，目标是循环 |
| 2 和 default | 各自增加 2 或 5，随后执行一次加 7 | 两个 case 各自 break，目标是 switch |
| 3 | 跳至 Done，返回 sum | 验证出口只有读取和返回且无清理差异后，可直接 return |
| 4 | 增加 4，跳过加 7 | 更新后 continue |

**实际 ES2022 输出。** 访问器核对共享块身份、循环继续点和离开循环后的直接局部读取。存在保护区时禁用这一尾部提取，避免绕过清理。

```js
export function SwitchInLoop(count) {
  count = count | 0;
  let result = 0;
  let total = 0;
  while (count > 0) {
    count = count - 1 | 0;
    switch (count) {
      case 0:
        return total + 10 | 0;
      case 2:
        result = total + 2 | 0;
        break;
      case 4:
        total = total + 4 | 0;
        continue;
      case 1:
        continue;
      case 3:
        return total;
      default:
        result = total + 5 | 0;
        break;
    }
    total = result + 7 | 0;
  }
  return total;
}
```

[差分场景](../tests/corpus/readable-structures/case.txt) 的 `-1、0、1、2、3、4、5、6、7、8` 依次返回 `0、0、10、10、19、0、4、16、28、40`。另有 `SwitchWithStep` 检查共享尾部的副作用和 continue 后的步进。任意跨 case 跳转仍需核对目标，不可直接替换为 break。

### 5.3 决策树和字符串分派

- 按上游给出的标签集合核对同一选择器的互斥区间。键集、空值、默认路径和未覆盖区间必须完备。共享目标可以共用语句体。判别式有副作用时先单次求值。
- 字符串哈希只能用于预筛。必须验证每个键的精确相等、碰撞桶、不命中路径、索引合法性以及原预筛没有可观察动作。未知计算、替换过的相等绑定或旧式字典初始化继续执行原路径。`HashBucket` 是反例。
- `CSharp/ExpressionBuilder.VisitSwitchInstruction/TranslateSectionBody` 提供分支值统一的参考。ES2022 没有 switch 表达式。短小且每臂只求值一次时可用条件表达式，否则优先 switch 加 return 或一次合流赋值，避免长串三元表达式与人为引入的立即调用函数。

## 6. 表达式和调用

### 6.1 类型提示与结果表示

上游 `CSharp/TranslationContext.TypeHint` 向下传期望类型。`ExpressionBuilder.Translate/TranslateCondition` 选择上下文，`TranslatedExpression.ConvertTo/ConvertToBoolean` 处理转换，`UnwrapChild` 在移除外壳时迁移 IL 注解。SharpJs 已有 `TranslatedExpression(Syntax, Instruction, Representation)` 和 `ExpressionUse`。可在这条路径上传递更精确的已知事实，无须移入 C# 重载解析、隐式转换体系或 C# 语法树。

| 编号 | 上游子算法 | 目标端约束 |
|---|---|---|
| E01 | `ExpressionBuilder.VisitStLoc/AllStoresUseConsistentType`、`TranslatedExpression.ConvertTo` | 根据所有到达定义和消费位置决定表示。i4 条件、数值 0/1、JS 布尔和窄整数各自有转换边界。函数参数、字段、数组、间接写入和导出返回须分别核对 |
| E02 | `TranslateCeq/TranslateComp/HandleThreeValuedLogic` | [数值发射](../src/SharpJs.Compiler/Emit/Expressions/JsEmitter.Numeric.cs) 已区分无序比较和有无符号。跨分支逻辑化简要保留 NaN、负零、引用比较以及 null 与 undefined 的边界。不能把对象条件改为任意 JS 真值判断 |
| E03 | `HandleBinaryNumeric/PrepareArithmeticArgument/HandleShift/VisitConv/ValueMightBeOversized` | 将位宽、符号、溢出模式、浮点舍入点和常量范围作为消除转换的依据。继续保留 i4 回绕、`Math.imul`、i8 的 BigInt 宽度、f32 舍入和可能抛错的运行时运算 |
| E04 | `IL/Transforms/ILInlining.ClassifyExpression/IsReadonlyReference/MethodRequiresCopyForReadonlyLValue`、`ExpressionBuilder.VisitAddressOf/CanIgnoreCopy` | 区分存储、值快照、只读接收者的防御副本和临时地址。[CopyFacts](../src/SharpJs.Compiler/Ir/ILAst/Transforms/CopyFacts.cs) 只合并满足特定条件的相邻标量结构体副本。扩展须证明类型、复制实现、身份和中间无观察者 |
| E05 | `VisitLdObj/VisitStObj/VisitLdFlda/VisitLdElema` | 在 [存储访问](../src/SharpJs.Compiler/Emit/Expressions/StructuredExpressionLowerer.Semantics.cs) 前明确地址形成时的空值、边界和类型检查。直接结构体接收者可指向真实存储，逃逸指针继续用 get/set 单元，禁止把地址变成旧对象引用 |
| E06 | `VisitBox/VisitUnboxAny/VisitIsInst/VisitCastClass` 和 `PatternMatchingTransform` | 已有非空及被测试类型事实。证明需绑定同一对象定义与类型标签。跨写入或泛型实例失效。值类型装箱仍保留身份及标签，拆箱的复制与异常独立检查 |
| E07 | `VisitIfInstruction/VisitNullCoalescingInstruction`、`ExpandNestedConditionals` | 保留每臂的必要前缀，只有惰性执行和结果类型都一致时才构造 `ConditionalExpression` 或 `LogicalExpression` |
| E08 | `NullPropagationTransform.IsValidAccessChain` 第 255 行、`VisitNullableUnwrap/VisitNullableRewrap` | 按实际的守卫位置、链终点和缺失结果生成 `ChainExpression`，见 §6.3 |
| E09 | `TransformAssignment.MatchingGetterAndSetterCalls/IsDuplicatedAddressComputation/CheckImplicitTruncation` | [Update](../src/SharpJs.Compiler/Emit/Methods/JsEmitter.StatementTransforms.cs) 已支持部分 i4 运算。复合赋值、前后缀自增和链式赋值需要相同地址、一次索引求值、原读写顺序、相同窄化和正确的新旧结果 |
| E10 | `NullableLiftingTransform.AnalyzeCondition/LiftCSharpEqualityComparison/MatchThreeValuedLogicConditionPattern` | [可空值测试](../tests/SharpJs.Compiler.Tests/NullableAdoptionTests.cs) 验证构造、HasValue、Value、默认值、装箱、复制与三值布尔。高层语料另测算术、相等、比较及 switch |
| E11 | `UserDefinedLogicTransform` 与 `VisitUserDefinedLogicOperator` | 保留用户运算符调用及真假测试的先后和次数。只有已证明为内建布尔的情况才允许 JS 短路。C# 的可空布尔按位运算也不能直接替换成短路逻辑 |
| E12 | `DeconstructionTransform`、`VisitDeconstructInstruction/ConstructAssignmentTarget` | 在树上记录“计算右值、取得目标地址、依原顺序写回”的实际 IL 序列。`SwapValues` 可用来验证。JS 解构可能额外调用迭代协议或改变目标求值位置，默认保留显式动作 |

### 6.2 端到端样例二 · 参数、接收者与异常竞争

[当前 golden](../tests/corpus/readable-structures/golden/readable-structures.js) 的关键语句如下。

```js
const result = present ? $Example_Accumulator.$new__int32(1) : null;
const value2 = DivideInt32(Record(2), divisor);
return EnsureNotNull(result).Add__int32(value2);
```

把第二行移进第三行的参数列表会让 JS 先执行接收者检查。对于空接收者且除数为零的输入，预期先发生除零异常且 `Record(2)` 执行一次。下表是依据原操作顺序的预期，[已有场景](../tests/corpus/readable-structures/case.txt) 同时读取调用记录。

| present | divisor | 首个结果 | 必须保留的观察 |
|---|---|---|---|
| false | 0 | 除零异常 | 记录 2，未进入实例方法 |
| true | 0 | 除零异常 | 接收者已经构造，记录 2 |
| false | 1 | 空引用异常 | 先完成参数求值，记录 2 |
| true | 1 | 正常实例调用 | 构造、记录和调用各一次 |

ILAst 给出求值次序，后端构造调用节点。 [ILInlining.RequiresSnapshot](../src/SharpJs.Compiler/Ir/ILAst/Transforms/ILInlining.cs) 已对普通虚调用、模板、字段写和委托作保护。这些条件与 [TranslateTarget](../src/SharpJs.Compiler/Emit/Expressions/StructuredExpressionLowerer.Calls.cs) 的操作配对。

| 编号 | 调用种类与上游入口 | 调用规则与回退 |
|---|---|---|
| C01 | `CallBuilder.BuildArgumentList/ExtractArguments`、`NamedArgumentTransform` | 分清 IL 实参求值次序与目标语法中的出现次序。实参被省略、重复、调换或置于可跳过的子表达式时，先在原位置保存必要值。JS 不恢复 C# 命名实参 |
| C02 | `ExpressionBuilder.TranslateTarget/ShouldUseBaseReference`、`CallBuilder.Build` | 区分直接调用、虚调用、基类调用、受约束调用和宿主成员。保留直接原型调用、必要装箱、空值检查和真实的 this。参数可能改写按址接收者，取址和读取内容必须分开建模 |
| C03 | `VisitNewObj`、`CallBuilder.HandleConstructorCall`、`TransformFieldAndConstructorInitializers.Analyze/MoveFieldInitializersToDeclarations` | [实际工厂](../src/SharpJs.Compiler/Emit/JsEmitter.cs) 负责分配、调用选中的构造方法、返回对象。只在所有相关构造器的公共前缀、基类顺序、异常与 this 逃逸均有证明时考虑提取。重载、委托构造和值类型原地构造各走原路径 |
| C04 | `CallBuilder.HandleAccessorCall/BuildCollectionInitializerExpression/BuildDictionaryInitializerExpression` | setter、索引器、Add 可能执行任意代码。可消除中间变量，但必须保留对象身份、重复设置的次序、抛错和部分初始化的可见性。不能一概输出对象字面量 |
| C05 | `CallBuilder.HandleDelegateConstruction/BuildDelegateReference/HandleDelegateEqualityComparison` | 记录方法键、绑定目标、委托类型与创建时检查。委托字段按值调用时剥离 JS 隐式 this。缓存身份、多播顺序和移除行为仍由运行时保证 |
| C06 | `CallBuilder.BuildStringConcat/HandleStringInterpolation/TryGetStringInterpolationTokens` | [BindingFacts.Observe](../src/SharpJs.Compiler/Ir/ILAst/Analysis/BindingFacts.cs) 已验证部分自举绑定。扩展时区分 null、格式化、文化、处理器提前结束和参数副作用。未证明等价的格式化仍保留原调用 |
| C07 | `CallBuilder.GetRequiredTransformationsForCall` 的目标一致性思想 | 已解析的元数据目标、泛型实例、模块、绑定行与真实模板共同决定调用。C# 的重载消歧和扩展方法外观不必移植。基于 [InlineTemplate](../src/SharpJs.Compiler/Bindings/InlineTemplate.cs) 的 AST 检查占位符次数、条件性、位置和接收者绑定 |

### 6.3 多层空值传播的判定表

按上游的访问链回溯思路，从末端回查字段、调用、索引和被测试的实际定义。对每个守卫记录缺失时跳到哪里。优先以引用类型和明确数值结果为起点，保留 [TranslateOptionalAccess](../src/SharpJs.Compiler/Emit/Expressions/StructuredExpressionLowerer.Calls.cs) 已有的成员调用与委托调用差别。

| 源语义 | 必须观察到的差异 | 允许的表达方式 |
|---|---|---|
| `a?.B.C` | a 为空时跳过。a 有值且 B 为空时普通解引用抛托管异常 | 证明 B 非空才可省略内部检查，否则显式受保护分支加托管检查 |
| `a?.B?.C` | 两次独立空值守卫，B 只读取一次 | 映射结果可正确还原时使用两个 optional 标记 |
| `(a?.B).C` | 括号终止短路，即使 a 为空也必须继续普通访问 | 结束内层链，再进行托管空值检查 |
| `a?.M(Probe())` 与 `a.M(Probe())` | 前者的空路径跳过参数，后者仍先执行参数 | 前者在链内求值，后者按 §6.2 保留快照 |
| `callback?.Invoke(x)` | 守卫目标为委托值，字段宿主不能成为新的 this | 可选调用节点，必要时先转为独立函数值 |
| `a == null ? F() : a.B` | B 为 null 时不能执行 F | 保留条件式，除非能证明成员结果非空且缺失值表示一致 |

若链上某段涉及结构体副本、按址返回、替换过的宿主 getter 或自定义相等，先保留原操作。对外返回引用值还需证明 JS 的 undefined 能按契约还原为托管 null，不能仅凭打印出的问号判断正确性。

## 7. 语句、词法作用域和来源

| 编号 | 可参考位置 | 目标端约束 |
|---|---|---|
| S01 | `CSharp/TranslatedStatement`、`StatementBuilder.Convert/ConvertAsBlock/Default` | 让一次转换可产生前缀语句和主语句，附带来源与终止信息。只有路径保证一致时才可把前缀上移。多条语句进入条件臂时构造块，防止 else 归属变化 |
| S02 | `CSharp/Transforms/DeclareVariables.FindInsertionPoints/FindCommonParent/CombineDeclarationAndInitializer` | 以所有实际用途的最小公共范围为候选，再用确定赋值、可达定义和地址生命期判断能否在首次写入处声明。JS 暂时性死区、循环逐轮绑定与捕获会否决下沉 |
| S03 | `IL/Transforms/AssignVariableNames.VariableScope`、`AssignNameToLocalSignatureIndex`、`CSharp/Transforms/DeclareVariables.ResolveCollisions` | 把上游变量名作为候选。按稳定身份分配冲突后缀，统一检查嵌套函数、标签、导入和保留字。沿用 [MethodWriter](../src/SharpJs.Compiler/Emit/Methods/JsEmitter.Method.cs) 的 JS 命名约束 |
| S04 | `StatementBuilder.DeclareLocalFunctions`、`PatternStatementTransform.TransformFor`、`NormalizeBlockStatements` | 在结构树上确定函数声明范围和变量生命周期。JS 函数提升、块内定义、循环变量逃逸和 case 共享词法范围都可能限制去块。只消除不改变可见性和控制目标的块 |
| S05 | `CSharp/SequencePointBuilder.VisitForStatement/VisitSwitchSection/VisitCatchClause/AddToSequencePoint` | [ModuleDocument.Formatter](../src/SharpJs.Compiler/Emit/Modules/ModuleDocument.cs) 已记录表达式与语句起点，[SourceMapWriter](../src/SharpJs.Compiler/Emit/Output/SourceMapWriter.cs) 输出映射。条件、步进和嵌套函数的来源由 SourceMapTests 验证 |
| S06 | `CSharp/TranslatedExpression.UnwrapChild`、`ILFunction.FindUnusedILRanges` | 表达式去壳时保留子节点更精确的位置，同时记录被并入的父操作。被删除的 nop、不可达块、重复跳板和合成语句各有来源类别。来源不连续时不要用单个大区间覆盖中间无关指令 |

**符号优先级。** `MethodTranslation.SourceLocals` 列出 PDB 局部范围。`AssignVariableNames.NameAt` 按槽号和实际偏移选取最窄的有效范围，同宽冲突时回到类型和用途推断。复用同一槽的两个作用域不得共用错误名字。符号缺失、过期、歧义或名称非法时使用当前推断。启用 source map 不应单独改变 JS 变量名，保持两种模式的代码一致。

**输出边界。** 每个生成位置至多选一个主要映射，优先真正可能抛错的子表达式。其余来源可用于内部诊断。不要把未知位置伪装成第一行，不把捕获函数的方法偏移混入父方法。新增函数或改变 case 时同时审查完整模块、对应类型模块、导入别名、导出身份和映射。打印器仅序列化 AST，禁止依靠字符串替换修复优先级、作用域或调用。

## 8. 高层结构、跨方法分析和协议

### 8.1 局部函数、闭包与委托

| 编号 | 上游依据 | 分析和拒绝条件 |
|---|---|---|
| H01 | `IL/Transforms/LocalFunctionDecompiler.FindUseSites` 第 430 行、`DetermineCaptureAndDeclarationScopes` 第 125 行、`TransformUseSites` 第 197 行 | 先按元数据方法及实例汇总调用、委托创建、嵌套引用和外部需求，再求使用点的公共词法范围。跨模块、多个外部所有者、身份被观察时保留独立函数 |
| H02 | `TransformDisplayClassUsage.ValidateDisplayClassUses`、`GetOrDeclare` 和向祖先登记捕获的逻辑 | 对每个框架分配点建立字段到存储的映射，跟踪所有别名、读取、写入、传址和逃逸。先支持多个只读标量，再支持同一生命期内共享可变单元。不能证明框架身份不可见时继续显式分配 |
| H03 | `DelegateConstruction`、`CachedDelegateInitialization`、`ExpressionBuilder.TranslateFunction` | 归属和可读性可先恢复，委托包装、方法键和缓存身份可继续存在。函数体可嵌套并不意味着可以删除委托构造、将实例方法改为箭头函数或合并缓存 |
| H04 | `ProxyCallReplacer` 与 `LocalFunctionDecompiler` 的全用途验证 | 在上游局部函数组的基础上检查整个递归组的使用点。只有组内关系闭合、共同作用域成立、导出和身份均安全时允许成组移动 |

**捕获边界。** [VariableAdoptionTests](../tests/SharpJs.Compiler.Tests/VariableAdoptionTests.cs) 验证两个只读整数捕获分别投影。可变捕获、相互递归和跨所有者逃逸保留显式存储与调用，避免更改共享身份。

### 8.2 初始化、枚举与资源

| 编号 | 上游入口 | 转换约束 |
|---|---|---|
| H05 | `TransformArrayInitializers.HandleSimpleArrayInitializer/HandleJaggedArrayInitializer/DecodeArrayInitializer` | 已有目标合并。按实际写入次序检查连续索引、空洞、默认值、元素编组、嵌套数组和越界。只对完整、无逃逸、无中间观察的缓冲区考虑更短初始化。含异常及值类型时保留写入 |
| H06 | `TransformCollectionAndObjectInitializers.IsPartOfInitializer/IsValidObjectInitializerTarget` | 跟踪同一新对象及访问路径，防止多个 setter 之间重新读到不同对象。先消除多余接力变量，保留构造器和 setter 调用。涉及自引用、发布 this 或目标变化时停止 |
| H07 | `PatternStatementTransform.TransformForeachOnArray/TransformForeachOnInlineArray` | [MatchArrayIteration](../src/SharpJs.Compiler/Ir/ILAst/Recovery/PatternStatementTransform.cs) 支持新建的数值 TypedArray，包括动态长度和可证明的填充循环。验证索引无其他用途、固定长度、元素读次数、无逃逸和无符号归一。不能直接用 JS 字符串迭代替代 UTF-16 单元访问 |
| H08 | `StatementBuilder.MatchGetEnumeratorPattern/DetectGetCurrentTransformation/AddressUseAllowed/EnumeratorTypeCanNeverBeDisposable` | 对真实枚举器验证取得、MoveNext、Current、复制或取址、异常以及提前退出清理。可先恢复显式 while 加 try/finally。只有迭代与关闭契约等价才选择 for-of |
| H09 | `UsingTransform`、`LockTransform`、`StatementBuilder.VisitUsingInstruction` | [ProtocolAnalysis](../src/SharpJs.Compiler/Ir/ILAst/Analysis/ProtocolAnalysis.cs) 包含按调用名称或签名记录的线索。验证同一资源身份、成功获取标志、空检查、逆序清理与释放抛错。保持调用及清理。GOAL 排除共享内存线程，不引入虚假的 JS 互斥 |
| H10 | `IndexRangeTransform.MatchContainerLengthStore/CheckContainerLengthVariableUseCount`、`InlineArrayTransform`、`CachedReadOnlySpanInitialization` | 当前有切片、地址、只读、复制等操作和标注。保留区间端点求值、越界检查、Span 视图共享及数组切片复制。不能用 JS 自动截断负索引的行为替代托管检查 |

### 8.3 async、yield 和模块初始化

| 编号 | ILSpy 的方法 | 协议边界 |
|---|---|---|
| P01 | `IL/ControlFlow/AsyncAwaitDecompiler.MatchTaskCreationPattern/AnalyzeMoveNext/ValidateCatchBlock` | 先核对创建方法、状态机类型、builder 字段、完成和故障路径。不能只靠方法名识别。[原生导出](../src/SharpJs.Compiler/Ir/Decompiler/StateMachineAdoption.cs) 接纳通过协议检查的独立整数导出、条件、循环与标准 Task.Yield，其他情况保留状态机 |
| P02 | `AnalyzeAwaitBlock/DetectAwaitPattern/CheckResumeBlock/RestoreStack`、`StateRangeAnalysis.AssignStateRanges`、`SymbolicEvaluationContext.Eval` | [当前协议分析](../src/SharpJs.Compiler/Ir/ILAst/Analysis/ProtocolAnalysis.cs) 已按测试、挂起、字段及继续目标关联部分恢复点。以 RepeatAwait 检查同字段复用、恢复块与结果块。复杂场景由原状态机维护跨挂起状态 |
| P03 | `AwaitInCatchTransform.AnalyzeHandlers`、`AwaitInFinallyTransform.ValidateStateVariable` | 追踪原异常、待完成出口、清理状态和恢复点。比较同步完成与真正挂起的事件次序，检查清理异常替代原结果。跨清理的 async 保留状态机，runtime-async IL 按 GOAL §2 延期 |
| P04 | `YieldReturnDecompiler.AnalyzeCurrentProperty/ConstructExceptionTable/ConvertBranchAfterYieldReturn/ReconstructTryFinallyBlocks` | 分析创建、MoveNext、Current、挂起状态、提前 Dispose 和嵌套 finally。区分可枚举对象与一次性枚举器。通过验证的独立 `IEnumerator<int>` 导出可带循环和嵌套清理，生成惰性迭代器，不能保证 Dispose 的导出明确诊断 |
| P05 | `CSharp/Transforms/TransformFieldAndConstructorInitializers` 的跨构造路径检查 | 对 SharpJs 额外跟踪静态初始化读取、绑定依赖、类型模块和顶层 await。保持 GOAL §6.3 的 eager 策略及已知偏差。引入或移除调用后复核模块依赖图，含 TLA 的依赖环必须编译期报错 |

`RuntimeAsyncExceptionRewriteTransform`、`RuntimeAsyncManualAwaitTransform`、`TupleTransform` 等文件可在上游源码目录找到。存在文件、进入某一版本的默认管线、适合 SharpJs 三件事要分别核实。元组可参考元素位置与复制规则，不能擅自改 ABI。运行时异步专用改写继续按延期项登记。

### 8.4 没有独立注册位置的路径

| 实际入口 | 观察 | 目标端约束 |
|---|---|---|
| `CSharpDecompiler.DecompileBodyForAnalysis` 第 188–218 行 | 固定设置，截断最后一组块变换之后的阶段，再追加 `CombineExitsTransform` | 对自举绑定或编译器生成辅助方法提供只读、无命名和无导入副作用的分析视图。识别失败不污染正式管线 |
| `DelegateConstruction.GetTransforms` 第 359 行、`LocalFunctionDecompiler` 第 505 行 | 委托辅助变换使用 `CombineExitsTransform`，嵌套函数先运行到局部函数恢复前 | 子方法先形成可比较的稳定结构，再按整个函数组判断归属。避免父子互相触发无限重入 |
| `ExpressionTransforms` 第 116、317、559 行 | 表达式访问期间也可调用 Nullable lifting 和 inline array 处理 | 配置和测试要覆盖嵌套改写，仅查看顶层注册表无法判断实际出现的节点 |
| `CallBuilder` 第 225 行、`ExpressionBuilder` 第 3362 行 | 元组构造与字段访问在构造目标 AST 时调用 `TupleTransform` | 保留元素序号、嵌套布局和真实字段身份，避免靠显示名猜位置 |
| `AsyncAwaitDecompiler` 第 154–155 行 | 内部条件路径调用两个 runtime-async 辅助变换 | 标注为特定输入路径，不随普通 Roslyn 状态机一起开放 |
| `CSharpDecompiler.RunTransforms` 第 902 行和 `DebugStepRecordingTests` | 可以区分语言树刚构造完成与后处理之后的状态 | 建议能分别查看验证 CFG、结构树、初始 ESTree、最终模块以及某次候选拒绝原因。快照按需收集，不影响名称、导入及产物字节 |

## 9. 上游变换注册表

按固定提交的 [CSharpDecompiler.cs](https://github.com/icsharpcode/ILSpy/blob/fd0a28d0fd441f7b0cf4e586c81ec9579238ca4f/ICSharpCode.Decompiler/CSharp/CSharpDecompiler.cs) 工厂顺序编号，按语义分组列出。第二列对应本文 §3–§8 各表中的条目。重复注册保留不同编号。编号表示源码位置，不表示执行次数或已通过验收。

### 9.1 IL 变换

`GetILTransforms()` 展开后共 62 个位置，含两组 `BlockILTransform` 及嵌套的 `StatementTransform`。接入后由引擎执行 IL 变换，配置限制见 §3.1。辅助路径另见 §8.4。

| IL 注册位置与类名 | 本报告落点 | 目标端约束 |
|---|---|---|
| I01 `ControlFlowSimplification`、I05 `RemoveInfeasiblePathTransform`、I15 `ControlFlowSimplification` | F01、D01 | 跳转链、空块、常量已知的入边。单一路径的常量不能替代其他前驱的值 |
| I02 `SplitVariables`、I13 `SplitVariables`、I20 `SplitVariables`、I14 `RemoveDeadVariableInit`、I52 `CopyPropagation` | D02–D05 | 拆分、默认值、传播按变换后的活跃用途重算 |
| I03 `ILInlining`、I33 `ILInlining` | R06、R07、E04、C01 | 两个内联时点分别处理原始定义和后续暴露的消费位置 |
| I04 `InlineReturnTransform`、I51 `ExpandNestedConditionals`、I57 `ReduceNestingTransform`、I58 `RemoveRedundantReturn` | F04、F05、E07 | 返回、条件扩展、降嵌套和冗余返回共享终止性证明 |
| I06 `DetectPinnedRegions`、I21 `IntroduceRefReadOnlyModifierOnLocals`、I60 `IntroduceNativeIntTypeOnLocals`、I61 `IntroduceScopedModifierOnLocals` | E03–E05 | 吸收位宽、只读和生命期信息。保留支持范围内的语义，不移植 C# 修饰符或扩大裸指针支持 |
| I07 `YieldReturnDecompiler`、I08 `AsyncAwaitDecompiler` | P01–P04 | 常规执行保留状态机，合格导出使用完整恢复配置 |
| I09 `DetectCatchWhenConditionBlocks` | D07–D09 | 执行配置关闭此变换，保留 isinst 和原始搜索顺序 |
| I10 `DetectExitPoints`、I23 `LoopDetection`、I24 `DetectExitPoints`、I56 `HighLevelLoopTransform` | F02–F06 | 先恢复区域，再重新确认出口和循环步进 |
| I11 `LdLocaDupInitObjTransform`、I12 `EarlyExpressionTransforms`、I34 `ExpressionTransforms` | R05、E01–E05 | 直接存储、早期表达式与目标表示，保留检查时机 |
| I16 `DynamicCallSiteTransform`、I35 `DynamicIsEventAssignmentTransform`、I59 `IntroduceDynamicTypeOnLocals` | GOAL §2 | dynamic 调用站点、事件及类型外观不在 M8 范围内 |
| I17 `SwitchDetection`、I18 `SwitchOnStringTransform` | F07–F10 | 比较树、字符串分派和实际语句归属分开验证 |
| I19 `SwitchOnNullableTransform`、I38 `NullableLiftingStatementTransform` | E10 | 可空值绑定未满足时维持诊断 |
| I22 `BlockILTransform`、I26 `BlockILTransform`、I32 `StatementTransform` | R03–R07 | 块组、语句组和重访位置 |
| I25 `PatternMatchingTransform`、I46 `RemoveUnconstrainedGenericReferenceTypeCheck` | E06、D06 | 类型模式、闭合泛型的引用证明和装箱身份 |
| I27 `ConditionDetection` | F05、E07 | 条件区域和惰性右臂 |
| I28 `LockTransform`、I29 `UsingTransform` | H08、H09 | 获取、释放、锁和清理路径 |
| I30 `CachedDelegateInitialization`、I49 `ProxyCallReplacer`、I53 `DelegateConstruction`、I54 `LocalFunctionDecompiler`、I55 `TransformDisplayClassUsage` | H01–H04、C05 | 委托缓存、代理、局部函数、闭包的全部用途 |
| I31 `CachedReadOnlySpanInitialization`、I43 `IndexRangeTransform` | H10 | 缓冲区、切片、复制及视图 |
| I36 `TransformAssignment`、I44 `DeconstructionTransform`、I50 `FixRemainingIncrements` | E09、E12 | 地址一致、交换、前后缀值和截断 |
| I37 `NullCoalescingTransform`、I39 `NullPropagationStatementTransform` | E07、E08 | 合并值、可选访问的缺失路径 |
| I40 `TransformArrayInitializers`、I41 `TransformCollectionAndObjectInitializers` | H05、H06 | 先恢复初始化序列，保留真实写入 |
| I42 `TransformExpressionTrees` | GOAL §2 | 表达式树及其动态编译不在主干 |
| I45 `NamedArgumentTransform`、I47 `UserDefinedLogicTransform`、I48 `InterpolatedStringTransform` | C01、E11、C06 | 吸收参数次序、用户逻辑与插值处理器的语义约束 |
| I62 `AssignVariableNames` | S03 | 符号、类型和用途驱动的命名 |

### 9.2 C# AST 后处理

`GetAstTransforms()` 的 16 个位置只用于查阅 C# 后端的处理方式。ES2022 的声明、运算符、作用域和名称冲突由 SharpJs 在目标树上处理。

| C# AST 注册位置与类名 | 本报告落点 | 目标端约束 |
|---|---|---|
| A01 `PatternStatementTransform` | F06、H07–H09、S04 | 复用循环与资源识别，自动属性、析构等 C# 外观不直接移植 |
| A02 `RewriteVisualBasicWithEventsInInitializeComponent`、A14 `RenameVisualBasicAnonymousTypes` | 排除 | VB 事件和匿名类型专用外观 |
| A03 `ReplaceMethodCallsWithOperators`、A05 `AddCheckedBlocks`、A08 `PrettifyAssignments` | E02、E03、E09、E11 | 运算符、溢出和赋值由实际指令与目标表示决定 |
| A04 `IntroduceUnsafeModifier` | 排除 | 不产生 unsafe 修饰符，不放宽输入验证 |
| A06 `DeclareVariables`、A15 `FixNameCollisions` | S02、S03 | 声明位置、名称冲突、导入和嵌套作用域 |
| A07 `TransformFieldAndConstructorInitializers` | C03、H06、P05 | 构造器、字段及静态初始化顺序 |
| A09 `IntroduceUsingDeclarations`、A10 `IntroduceQueryExpressions`、A11 `CombineQueryExpressions` | 排除 | C# using 指令和查询语法。ESM 导入由绑定及可达性决定，资源 using 另见 §8.2 |
| A12 `NormalizeBlockStatements`、A13 `FlattenSwitchBlocks` | S01、S04、F10 | 块与 case 的词法安全 |
| A16 `AddXmlDocumentationTransform` | 排除 | XML 文档插入不属于方法体恢复，现有 JSDoc 与声明文件路径保持独立 |

## 10. 反例与验证矩阵

以下上游样本是阅读和构造等价小例子的入口。`Pretty` 用于辨认结构，`ILPretty` 保留特定 IL 形状，`Correctness` 用于选择可观察行为。[M9 反例验证](M9-CASES.md) 给出全部 15 类最小移植及测试入口。执行的是 SharpJs 模块变体，未对整套上游测试作原样执行。

| 主题 | ILSpy 样本位置 | SharpJs 锚点和验证判据 |
|---|---|---|
| 读入与失效 | `DataFlowTest.cs`、`DebugStepRecordingTests.cs` 位于测试项目根 | 大图、共享跳板、反向边、不可达块、取消后继续读另一个方法。原树与上游变换后的树分别记录，失败无半成品 |
| 循环内 switch | `Correctness/Switch.cs` 的 `SwitchInLoop`、`SwitchWithGoto`，`ILPretty/SortSwitchSections.il` | §5.2 的七条输入，覆盖共享尾部有副作用、跨 case 和嵌套 continue。用 AST 核对实际语句及标签目标 |
| 嵌套条件 | `ILPretty/ConditionalChain.il`、`SequenceOfNestedIfs.il`，`Correctness/ControlFlow.cs` 的 `BreakUnlessContinue` | `ShortCircuit`、`ConditionalProbe`、`TestAndStep`。左右臂分别计数，覆盖右臂抛错和跳过更新的路径 |
| 字符串和整数键 | `Pretty/Switch.cs` 的 `SparseIntegerSwitch`，`ILPretty/SwitchOnStringNegativeCharIndex.il` 与 `Issue2260SwitchString.il` | `Sparse`、`Shifted`、`StringPartition`、`HashBucket`。覆盖空串、null、代理项、相同预筛值、负索引与定制绑定 |
| 地址与求值 | `ILPretty/EvalOrder.il` 的字段取址先于结构体构造，`Pretty/RefLocalsAndReturns.cs` 的 `RefLocalUsedAfterForLoop` | §6.2、`ResetAliased`、`Alias`。分别触发取址时异常、参数时异常和调用时异常。检查别名在整体重置之后仍指向当前存储 |
| 数值与赋值 | `Correctness/CompoundAssignment.cs`、`ValueTypeCall.cs` | `Bits`、`ShiftWide`、`WrapCounter`、`SwapValues`、`NestedCopy`。覆盖有副作用的索引和 setter、溢出边界、无序比较及只读副本 |
| 空值传播 | `Pretty/NullPropagation.cs` 的 `Chain1`、`Chain2`、`GetTextLengthNRE` | §6.3 每种链配空根、空中段、末端空值和正常输入。记录 getter、参数和默认值调用次数，检查托管异常种类 |
| 可空值 | `Correctness/NullableTests.cs` 的 `AvoidLifting`、`UsingUntestedValue`、`ArrayAccessOrderOfEvaluation` | 覆盖 null、false、true 的九种组合、未受保护的 Value 访问及用户运算符副作用 |
| 异常和清理 | `Pretty/ExceptionHandling.cs` 的 `SideEffectingFilter`、`ThrowInFinally`、`ContinueInCatchInForeach` | [异常语料](../tests/corpus/exceptions/case.txt) 的拒绝过滤、嵌套重抛、跨帧过滤与 finally 覆盖。SearchAndUnwind 核对 §4.2 的逐次写入和读取轨迹 |
| 捕获 | `Correctness/Capturing.cs` 的 `InsideLoop`、`OutsideLoop`，`Pretty/LocalFunctions.cs` 的 `NameConflict` | `CapturedOffset`、`MutableOffset`、`SharedCapture`、`IterationCaptures`。覆盖相互递归、两个捕获字段、同名遮蔽和委托逃逸 |
| 委托和调用 | `Pretty/DelegateConstruction.cs` 的 `LambdaInForLoop`，`ConstructorInitializers.cs` | `ConstructAndCall`、`VirtualDelegate`、`ForwardIdentity`、`CachedMethod`。核对基类调用、缓存身份、异常构造、静态委托与多播删除 |
| 枚举与资源 | `Correctness/Loops.cs` 的 `ForeachWithRefUsage`，`Pretty/Using.cs` 的 `UsingStatementThatChangesTheVariable` | `SumUnsigned`、`SumSingles`、`IndexedArray`。覆盖每轮变量捕获、重复 Current、break、提前 return、释放抛错和不可释放枚举器 |
| 状态机 | `Correctness/Async.cs` 的 `AwaitWithStack`、`AwaitCatch`、`AwaitFinally`，`Correctness/YieldReturn.cs` 的 `YieldReturnWithNestedTryFinally` | [异步与委托语料](../tests/corpus/async-delegates-generics/AsyncDelegatesGenerics.cs) 的 `SyncCompleted`、`OrderTrace`、`ResumeCleanup`，覆盖连续复用 awaiter 和恢复后清理失败。迭代器另测惰性、隔离和不安全导出诊断 |
| 命名与来源 | `Pretty/VariableNaming.cs` 的 `NestedForLoopTest`，上游 `PdbGenerationTestRunner.cs` | [SourceMapTests](../tests/SharpJs.Compiler.Tests/SourceMapTests.cs) 已检查内联抛错、异步和缺失符号。另测同槽不同词法范围、条件或步进抛错、嵌套函数方法身份 |
| 模块与绑定 | 由 SharpJs 自行提供判据 | [双模块语料](../tests/corpus/two-modules/case.txt)、[模板与绑定反例](../tests/SharpJs.Compiler.Tests/Translation/AdoptionTests.cs)。检查重排、丢弃、重复占位符、依赖图、声明、跨模块读取和 TLA 环拒绝 |

### 10.1 生产可读性样本

[完整 C#](../tests/corpus/readable-structures/ReadableStructures.cs)、[用户模块](../tests/corpus/readable-structures/golden/readable-structures.js)、[类型模块](../tests/corpus/readable-structures/golden/types.mjs) 和 [差分场景](../tests/corpus/readable-structures/case.txt) 共用同一批输入。以下观察对应集中验证后的 golden。

| 证据 | 观察和判断 |
|---|---|
| [SwitchInLoop](../tests/corpus/readable-structures/golden/readable-structures.js) | 原有五层合成标签已消除。循环内保留一个 switch、一个共享尾部以及各自的 break、continue、return |
| [CompetingFailure](../tests/corpus/readable-structures/golden/readable-structures.js) | 先执行 `DivideInt32(Record(2), divisor)`，后执行 `EnsureNotNull(result)`。这是必要顺序，内联该参数到成员调用有风险 |
| [ReadLabel](../tests/corpus/readable-structures/golden/readable-structures.js) | 接收者为空才调用默认值函数。成员本身可返回 null，改成 `receiver?.Label ?? fallback()` 会多调用一次 |
| [ResetAliased](../tests/corpus/readable-structures/golden/readable-structures.js) | 标量复制已合并为 `Clone(counter2)`。保留引用单元使后续调用能观察局部整体重置 |
| [MutableOffset](../tests/corpus/readable-structures/golden/readable-structures.js) | 保留显式捕获框架和引用身份，避免把已保存值替换为字段重读 |
| [IterationCaptures](../tests/corpus/readable-structures/golden/readable-structures.js)、[SharedCapture](../tests/corpus/readable-structures/golden/readable-structures.js) | 同样是捕获，有的需每轮新建，有的需共享同一存储。合并为一套外层变量会破坏其中一种 |

### 10.2 区分接入、输入与行为证据

生产与测试共享引擎后，重复运行同一组上游变换只能核对阶段一致性。验收分别保留下列证据。

1. **接入证据。** 在正式编译入口采集提供者、包版本、方法实例、上游节点种类、实际使用的配置、目标访问器和回退原因。证明普通方法的生产访问器消费库返回的节点。只检查包引用、类名、调用次数或单独构树都不够。
2. **独立输入证据。** 保留验证层、非法 IL 诊断和 ildasm 对照。记录库读取与验证层差异，不能由上游警告替代 SharpJs 的拒绝规则。
3. **独立行为证据。** CoreCLR 和 JS 对照返回、输出、异常种类、引用身份、写回、调用顺序及清理。跨边界的对象身份用方法内部的布尔或事件序列观察。
4. **产物证据。** 比较完整用户模块及类型模块，使用 Acornima 检查循环、调用、短路、标签与导入导出。再检查源码映射和逐字节确定性。不能只更新快照使其与新输出一致。

## 11. 迁移与验收

### 11.1 已交付的范围

1. Compiler 和 CLI 直接使用 ILSpy 读取与分阶段变换。每个已验证方法实例有独立的目标计划。引擎不会写入 JS 产物。
2. 统一使用上游树。保守重读后仍不能证明安全时报告错误，只有不可归约容器使用局部分派。
3. 复杂异常搜索与 async 恢复以同一组访问器生成词法计划。例外处理、原生导出条件和拒绝范围见[节点登记](M9-NODES.md)。
4. 以 [完整模块测试](../tests/SharpJs.Compiler.Tests/Translation/StructuredMethodTests.cs)、[逐方法报告](../scripts/csharp/measure-estree.cs) 和双模式差分共同约束质量。§9 的参考注册表和 §10 的扩展反例不代表对任意 C# 特性的支持承诺。

### 11.2 集中验证清单

- Release 构建全解并验证 CLI 发布目录、编译器包和 MSBuild 使用场景的引擎依赖可解析。编译后的 JS 在既有宿主内执行，产物不加载 .NET 引擎。
- 定向检查实际 ILAst 接入、结构、表达式、绑定、异常、源映射、取消和缓存，再运行全量测试。
- 执行全语料普通和 source map 两种 CoreCLR/JS 差分。核对模块图同构、声明、每项绑定、TLA 环诊断、同输入独立编译的逐文件字节一致性。检查两种模式中除映射附注外的代码差异。
- 执行 IL reader 对照。新引擎与测试读取共享上游库的部分应明确标出，独立的行为依据仍来自 CoreCLR 和 JS。
- 逐方法列出上游结构树使用数、保守配置重读数、自研回退数、分派数、栈槽声明、合成标签数及最大嵌套、快照原因、必要复制和未解释的来源缺口。普通样例要求无栈槽声明、无分派、无自研结构回退。§5.2 另要求无合成标签。负例保留必要的标签和快照。
- 固定同一 DLL 与 PDB、SDK、包版本、机器、预热和重复次数，对照当前生产基线与直接复用方案。分别记录冷启动、热编译中位数、线程分配、峰值内存、反编译各阶段耗时、JS 字节数和差分结果。大图测长链、嵌套环、共享出口及异常范围。只对同一输入比较增减。

**本轮验证通过。** [实测、版本、命令与限制](ILAST-INTEGRATION.md#8-m9-集中验证) 记录结构、行为、同输入性能和跨平台结果。
