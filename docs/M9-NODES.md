# SharpJs M9 至 M12 · ILAst 节点与机制独立覆盖矩阵

本文与 [ILAstNodeMatrixTests](../tests/SharpJs.Compiler.Tests/ILAstNodeMatrixTests.cs) 配套，作为 `ICSharpCode.Decompiler` 11.3.0.10298 的 ILAst 节点、机制注册表与生产策略的独立覆盖清单。上游固定提交为 `fd0a28d0fd441f7b0cf4e586c81ec9579238ca4f`。测试不依赖 ILSpy 的 C# 输出，直接反射 `ILVisitor<C,T>`、`ILVisitor<T>`、`ILInstruction` 派生类型和 `CSharpDecompiler` 变换工厂，并核对生产源码中的策略锚点。

历史边界：本矩阵最初随 M9 反射检查建立，记录 100 个节点、145 项机制和上游变换工厂映射。M10 将执行配置推进到 `ilspy-estree-v3`，并补充候选块 `HighLevelStatements`、执行模式 `UsingTransform`、受限 `NullCoalescingTransform`、非保守 `Deconstruct` 方法的 `RemoveDeadVariableInit` 以及 `ILAstHighLevel`/`ILAstResources` 高层访问器。M9 的实测结论仅对应其历史快照，M11 将恢复出的挂起点接入通用访问器，并启用初始化器和命名实参候选块。下文按 M12 生产代码标注启用条件。

## 1. 反射与变更检测规则

| 检查 | 规则 | 实现变更时的失败方式 |
|---|---|---|
| 节点全集 | `ILVisitor<,>` 与 `ILVisitor<>` 的 `Visit*` 参数类型必须一致，且等于 `ICSharpCode.Decompiler.IL` 命名空间下全部非抽象 `ILInstruction` 派生类型；当前为 100 个 | 上游新增或删除节点时，节点矩阵必须同步修改，否则测试失败 |
| 策略覆盖 | `Translate`、`Call`、`Statement`、`Contextual` 必须有对应的 `Visit<Node>` 生产重写；`Indirect` 必须由另一个已重写节点的子路径处理 | 生产访问器增加/删除重写时，矩阵或文档必须同步修改 |
| 显式拒绝 | `PipelineReject` 不得出现生产 `Visit<Node>` 重写；`PipelineReject` 还必须在 `ILAstPipeline.Read` 的无效节点检查中出现 | 将拒绝节点误接为静默兜底或漏掉无效节点检查时测试失败 |
| 锚点存在 | 每个节点与机制都登记生产文件及源码 token；测试逐项检查文件和 token | 生产策略迁移或删除锚点时测试失败 |
| 机制注册表 | 本文与 `docs/ILSPY-ALGORITHM-REVIEW.md` 中全部 `R/D/F/E/C/S/H/P/I/A` 编号必须一一对应，当前共 145 项 | 机制新增、删除或编号漂移时测试失败 |
| 变换工厂 | 反射 `CSharpDecompiler.GetILTransforms()` 的顶层与嵌套变换、`GetAstTransforms()` 的 C# 后处理，并核对 `ILAstPipeline.PlanStages` 的正常与保守结果及 `BuildTransformPlan` 源码锚点 | 上游变换增删、执行配置或保守配置漂移时测试失败 |

策略含义如下。

- `Translate`：表达式访问器直接构造目标表达式。
- `Call`：调用、存储或数组访问访问器按已验证绑定构造操作。
- `Statement`：语句访问器产生词法 `Flow`、循环、保护区或分支。
- `Contextual`：同一节点在表达式与语句上下文各有一个访问入口。
- `Indirect`：节点由父节点的操作数、switch 选择器或存储路径显式读取，不单独构造目标节点。
- `Export`：经完整上游变换恢复，限已证明可替换的 JS 导出。
- 98 个有效节点均需通过直接翻译或上下文消费进入生产路径，只有两种无效节点由管线诊断。反射登记不代表实际执行覆盖率。
- `PipelineReject`：IL 读取或变换后的完整性检查直接失败，不进入翻译器。

## 2. 全部 ILSpy ILInstruction 节点

共 100 个节点，与 `ICSharpCode.Decompiler.IL` 的非抽象 `ILInstruction` 派生类型完全一致。

| 节点 | 策略 | 生产锚点 | 行为与变更守卫 |
|---|---|---|---|
| `AddressOf` | Translate | `ILAstExpressions.VisitAddressOf` | 读取被取址值并保留目标访问语义 |
| `Arglist` | Translate | `ILAstMemory.VisitArglist` | 变参实参列表 |
| `Await` | Export | `ILAstTranslation.Recover` | 独立导出经完整检查配置恢复，仅对标准 Yield 协议验证通过的方法使用原生 await，常规执行保留状态机 |
| `BinaryNumericInstruction` | Translate | `ILAstExpressions.VisitBinaryNumericInstruction` | 从已验证 `BoundBinary`/`BoundUnary` 恢复数值操作 |
| `BitNot` | Translate | `ILAstExpressions.VisitBitNot` | 经 `Unary` 绑定到已验证一元操作 |
| `Block` | Contextual | `ILAstStatements.VisitBlock`、`ILAstSwitch.VisitBlock` | 语句块按顺序展开；表达式块要求最终值 |
| `BlockContainer` | Contextual | `ILAstStatements.VisitBlockContainer`、`ILAstSwitch.VisitBlockContainer` | 按 `ContainerKind` 恢复循环、switch 与共享出口 |
| `Box` | Translate | `ILAstExpressions.VisitBox` | 保留装箱类型标签与引用身份 |
| `Branch` | Statement | `ILAstStatements.VisitBranch` | 解析容器内跳转、循环继续与共享目标 |
| `Call` | Call | `ILAstCalls.VisitCall` | 按验证目标、接收者与参数顺序构造调用 |
| `CallIndirect` | Translate | `ILAstMemory.VisitCallIndirect` | 间接调用并验证调用签名 |
| `CallVirt` | Call | `ILAstCalls.VisitCallVirt` | 保留虚派发、约束与空值检查 |
| `CastClass` | Translate | `ILAstExpressions.VisitCastClass` | 经 `Unary` 绑定类型转换与失败抛错 |
| `Ckfinite` | Translate | `ILAstExpressions.VisitCkfinite` | 保持浮点值，非有限值按 CoreCLR 实测抛出 OverflowException |
| `Comp` | Translate | `ILAstExpressions.VisitComp` | 保留比较符号、无符号语义与 NaN 边界 |
| `Conv` | Translate | `ILAstExpressions.VisitConv` | 保留溢出模式、目标位宽与截断 |
| `Cpblk` | Translate | `ILAstMemory.VisitCpblk` | 按字节复制内存区域 |
| `DebugBreak` | Statement | `ILAstStatements.VisitDebugBreak` | 生成 ESTree DebuggerStatement |
| `DeconstructInstruction` | Translate | `ILAstHighLevel.VisitDeconstructInstruction` | 非保守执行且含 Deconstruct 时先运行 `RemoveDeadVariableInit`，再按原始 out 地址、转换与写回分阶段执行 |
| `DeconstructResultInstruction` | Indirect | `ILAstHighLevel.VisitDeconstructInstruction` | 父节点按索引和 out 变量身份配对 |
| `DefaultValue` | Translate | `ILAstExpressions.VisitDefaultValue` | 零值、空引用、可空值和已绑定的结构体初始化 |
| `DynamicBinaryOperatorInstruction` | Translate | `ILAstDynamic.VisitDynamicBinaryOperatorInstruction` | 运行时二元运算 |
| `DynamicCompoundAssign` | Translate | `ILAstDynamic.VisitDynamicCompoundAssign` | 求值一次后读改写 |
| `DynamicConvertInstruction` | Translate | `ILAstDynamic.VisitDynamicConvertInstruction` | 按目标类型进行动态转换 |
| `DynamicGetIndexInstruction` | Translate | `ILAstDynamic.VisitDynamicGetIndexInstruction` | 按实参访问索引 |
| `DynamicGetMemberInstruction` | Translate | `ILAstDynamic.VisitDynamicGetMemberInstruction` | 按成员名读取 |
| `DynamicInvokeConstructorInstruction` | Translate | `ILAstDynamic.VisitDynamicInvokeConstructorInstruction` | 动态构造 |
| `DynamicInvokeInstruction` | Translate | `ILAstDynamic.VisitDynamicInvokeInstruction` | 调用可调用值 |
| `DynamicInvokeMemberInstruction` | Translate | `ILAstDynamic.VisitDynamicInvokeMemberInstruction` | 动态方法调用 |
| `DynamicIsEventInstruction` | Translate | `ILAstDynamic.VisitDynamicIsEventInstruction` | 区分事件与普通成员 |
| `DynamicLogicOperatorInstruction` | Translate | `ILAstDynamic.VisitDynamicLogicOperatorInstruction` | 动态短路逻辑 |
| `DynamicSetIndexInstruction` | Translate | `ILAstDynamic.VisitDynamicSetIndexInstruction` | 带值的索引写入 |
| `DynamicSetMemberInstruction` | Translate | `ILAstDynamic.VisitDynamicSetMemberInstruction` | 带值的成员写入 |
| `DynamicUnaryOperatorInstruction` | Translate | `ILAstDynamic.VisitDynamicUnaryOperatorInstruction` | 运行时一元运算 |
| `ExpressionTreeCast` | Translate | `ILAstExpressionTrees.VisitExpressionTreeCast` | 复用 ILSpy 恢复 lambda，按调用参数执行数值转换、装拆箱与引用检查 |
| `GetPinnableReference` | Translate | `ILAstMemory.VisitGetPinnableReference` | 获取受控存储引用 |
| `IfInstruction` | Contextual | `ILAstExpressions.VisitIfInstruction`、`ILAstStatements.VisitIfInstruction` | 表达式上下文构造条件值；语句上下文构造选择 |
| `ILFunction` | Statement | `ILAstStatements.VisitILFunction` | 进入函数体；方法级信息由翻译上下文提供 |
| `Initblk` | Translate | `ILAstMemory.VisitInitblk` | 按字节填充区域 |
| `InvalidBranch` | PipelineReject | `ILAstPipeline.Read` | 无效分支在翻译前直接失败 |
| `InvalidExpression` | PipelineReject | `ILAstPipeline.Read` | 无效表达式在翻译前直接失败 |
| `IsInst` | Translate | `ILAstExpressions.VisitIsInst` | 保留类型测试与 null 语义 |
| `LdcDecimal` | Translate | `ILAstExpressions.VisitLdcDecimal` | 用 96 位系数和小数位数构造 decimal |
| `LdcF4` | Translate | `ILAstExpressions.VisitLdcF4` | 浮点常量按 f32 语义表示 |
| `LdcF8` | Translate | `ILAstExpressions.VisitLdcF8` | 浮点常量按 f64 语义表示 |
| `LdcI4` | Translate | `ILAstExpressions.VisitLdcI4` | i4 常量保留精确整数值 |
| `LdcI8` | Translate | `ILAstExpressions.VisitLdcI8` | i8 常量保留 64 位表示 |
| `LdElema` | Call | `ILAstCalls.VisitLdElema` | 元素地址保留数组、索引与边界检查 |
| `LdElemaInlineArray` | Call | `ILAstCalls.VisitLdElemaInlineArray` | 内联数组访问走已验证运行时调用 |
| `LdFlda` | Call | `ILAstCalls.VisitLdFlda` | 字段地址保留接收者与存储单元 |
| `LdFtn` | Call | `ILAstCalls.VisitLdFtn` | 函数指针绑定已验证方法身份 |
| `LdLen` | Call | `ILAstCalls.VisitLdLen` | 数组长度展开为运行时读取并保留转换 |
| `LdLoc` | Translate | `ILAstExpressions.VisitLdLoc` | 按变量身份读取，保留异常捕获与复制边界 |
| `LdLoca` | Translate | `ILAstExpressions.VisitLdLoca` | 变量地址保留已验证存储引用 |
| `LdMemberToken` | Translate | `ILAstExpressions.VisitLdMemberToken` | 按程序集、元数据令牌和闭合上下文区分成员 |
| `LdNull` | Translate | `ILAstExpressions.VisitLdNull` | null 常量保留托管 null 语义 |
| `LdObj` | Call | `ILAstCalls.VisitLdObj` | 间接读取保留地址形成与复制规则 |
| `LdObjIfRef` | Translate | `ILAstExpressions.VisitLdObjIfRef` | 约束调用按闭合类型读取接收者 |
| `LdsFlda` | Call | `ILAstCalls.VisitLdsFlda` | 静态字段地址按绑定解析 |
| `LdStr` | Translate | `ILAstExpressions.VisitLdStr` | 字符串常量保留 UTF-16 内容 |
| `LdStrUtf8` | Translate | `ILAstMemory.VisitLdStrUtf8` | 按原始有效载荷构造 UTF-8 字节视图 |
| `LdTypeToken` | Translate | `ILAstExpressions.VisitLdTypeToken` | 以闭合类型标识构造运行时类型句柄 |
| `LdVirtDelegate` | Translate | `ILAstHighLevel.VisitLdVirtDelegate` | 虚方法和委托构造均按 IL 位置核验，候选块由 `HighLevelStatements` 触发 |
| `LdVirtFtn` | Call | `ILAstCalls.VisitLdVirtFtn` | 虚函数指针保留接收者与虚派发 |
| `Leave` | Statement | `ILAstStatements.VisitLeave` | 按目标容器、返回值和清理链解析退出 |
| `LocAlloc` | Translate | `ILAstMemory.VisitLocAlloc` | 方法内存区域 |
| `LocAllocSpan` | Translate | `ILAstMemory.VisitLocAllocSpan` | 以元素宽度构造 Span 视图 |
| `LockInstruction` | Statement | `ILAstResources.VisitLockInstruction` | 单线程 JS 内的可重入 Monitor 和 finally 释放 |
| `MakeRefAny` | Translate | `ILAstMemory.VisitMakeRefAny` | 携带类型的存储引用 |
| `MatchInstruction` | Translate | `ILAstHighLevel.VisitMatchInstruction` | 常规执行由 `PatternMatchingTransform` 恢复，类型测试成功后绑定，子模式惰性求值，保守重读保留原比较 |
| `NewArr` | Call | `ILAstCalls.VisitNewArr` | 数组构造保留长度、元素类型与工厂 |
| `NewObj` | Call | `ILAstCalls.VisitNewObj` | 构造器调用保留类型、参数与异常时机 |
| `Nop` | Statement | `ILAstStatements.VisitNop` | 空语句产生空操作组 |
| `NullableRewrap` | Translate | `ILAstNullable.VisitNullableRewrap` | 建立局部空传播边界，仅截获本边界的退出标记 |
| `NullableUnwrap` | Translate | `ILAstNullable.VisitNullableUnwrap` | 区分按值读、引用输入和引用输出 |
| `NullCoalescingInstruction` | Translate | `ILAstExpressions.VisitNullCoalescingInstruction` | 保留左侧求值一次与右侧惰性 |
| `NumericCompoundAssign` | Translate | `ILAstHighLevel.VisitNumericCompoundAssign` | 候选块运行 `TransformAssignment` 后保留接收者、索引、读取、运算、窄化和存储顺序 |
| `PinnedRegion` | Statement | `ILAstMemory.VisitPinnedRegion` | 保留固定期间的存储和别名 |
| `RefAnyType` | Translate | `ILAstMemory.VisitRefAnyType` | 读取类型句柄 |
| `RefAnyValue` | Translate | `ILAstMemory.VisitRefAnyValue` | 检查类型后返回原地址 |
| `Rethrow` | Statement | `ILAstStatements.VisitRethrow` | 生成重新抛出操作并保留原异常 |
| `SizeOf` | Translate | `ILAstMemory.VisitSizeOf` | 按目标布局取得字节宽度 |
| `StLoc` | Contextual | `ILAstStatements.Effect`、`ILAstSwitch.VisitStLoc` | 写入局部并保留复制与求值顺序 |
| `StObj` | Call | `ILAstCalls.VisitStObj` | 间接写入保留地址、值、复制与绑定 |
| `StringToInt` | Indirect | `ILAstSwitch.Selector`、`ILAstStatements.VisitSwitchInstruction` | 字符串分派仅作为 switch 选择器读取并核对精确键 |
| `SwitchInstruction` | Contextual | `ILAstStatements.VisitSwitchInstruction`、`ILAstSwitch.VisitSwitchInstruction` | 语句上下文恢复 switch；表达式上下文恢复块值 |
| `SwitchSection` | Indirect | `ILAstStatements.VisitSwitchInstruction`、`ILAstSwitch.VisitSwitchInstruction` | 由 switch 父节点读取标签、默认与共享体 |
| `ThreeValuedBoolAnd` | Translate | `ILAstNullable.VisitThreeValuedBoolAnd` | 双操作数求值后执行三值与 |
| `ThreeValuedBoolOr` | Translate | `ILAstNullable.VisitThreeValuedBoolOr` | 双操作数求值后执行三值或 |
| `Throw` | Call | `ILAstCalls.VisitThrow` | 按已验证抛出操作展开并保留异常值 |
| `TryCatch` | Statement | `ILAstStatements.VisitTryCatch` | 核对处理器、筛选器与异常表身份 |
| `TryCatchHandler` | Indirect | `ILAstStatements.VisitTryCatch` | 由 `TryCatch` 读取处理器变量、过滤器和主体 |
| `TryFault` | Statement | `ILAstStatements.VisitTryFault` | 保留 fault 清理与异常搜索顺序 |
| `TryFinally` | Statement | `ILAstStatements.VisitTryFinally` | 合并合法嵌套清理并保留搜索差异 |
| `Unbox` | Translate | `ILAstExpressions.VisitUnbox` | 非可空值类型拆箱地址保留原盒身份 |
| `UnboxAny` | Translate | `ILAstExpressions.VisitUnboxAny` | 经 `Unary` 保留类型标签与值复制 |
| `UserDefinedCompoundAssign` | Translate | `ILAstHighLevel.VisitUserDefinedCompoundAssign` | 候选块运行 `TransformAssignment` 后复用验证过的运算符调用与写回操作 |
| `UserDefinedLogicOperator` | Translate | `ILAstHighLevel.VisitUserDefinedLogicOperator` | 候选块运行 `UserDefinedLogicTransform`，真实 op_True 或 op_False 决定右臂求值 |
| `UsingInstruction` | Statement | `ILAstResources.VisitUsingInstruction` | 仅非保守执行保留上游 `UsingTransform`，使用原始 Dispose 绑定与 finally 清理路径 |
| `YieldReturn` | Export | `ILAstTranslation.Recover` | 独立导出经完整检查配置恢复，仅对受限的独立枚举器使用生成器，常规执行保留状态机 |

## 3. 机制注册表独立覆盖矩阵

本节覆盖 [ILSPY-ALGORITHM-REVIEW.md](ILSPY-ALGORITHM-REVIEW.md) 的 145 个机制编号：`R01–R08`、`D01–D09`、`F01–F10`、`E01–E12`、`C01–C07`、`S01–S06`、`H01–H10`、`P01–P05`、`I01–I62`、`A01–A16`。`Export` 表示仅在独立导出满足协议条件时恢复，`Boundary` 表示当前以边界检查、拒绝或专用路径约束，`Guard` 表示结构/语义守卫，`Translate` 表示已进入目标翻译，`ReferenceOnly` 表示仅参考 C# AST 后处理而不执行。

| 编号 | 族 | 策略 | 生产锚点 | 变更守卫 |
|---|---|---|---|---|
| R01 | R | Guard | `ILAstPipeline.Read` | 验证层与 `ILReader` 警告分离 |
| R02 | R | Guard | `ILAstRegions.Region` | 容器、异常入口与 CFG 分开建立 |
| R03 | R | Guard | `ILAstTranslation.Variable` | 上游树只读，变量按对象身份映射 |
| R04 | R | Guard | `ILAstPipeline.Read` | 变换后检查 `InvalidBranch`/`InvalidExpression` |
| R05 | R | Guard | `ILAstPipeline.Track` | 记录实际完成阶段，不以注册次数代替命中 |
| R06 | R | Guard | `ILAstTranslation.Snapshot` | 前缀属于单一求值位置，不越过短路 |
| R07 | R | Guard | `ILAstTranslation.Site` | 按成员、范围和操作类型核对绑定 |
| R08 | R | Guard | `ILAstPipeline.OriginalRanges` | 原始区间与成员来源独立保存 |
| D01 | D | Delegated | `ILAstPipeline.RunTransforms` | 数据流由 ILSpy 变换执行，后端不重复归约 |
| D02 | D | Delegated | `ILAstTranslation.Variable` | 拆分后的变量身份进入目标变量 |
| D03 | D | Delegated | `ILAstTranslation.Addressed` | 地址与捕获变量保持稳定身份 |
| D04 | D | Identity | `ILAstTranslation.Variable` | 槽号只在元数据局部前缀复用，拆分范围另建变量 |
| D05 | D | Delegated | `ILAstPipeline.RemoveDeadVariableInit` | 仅非保守执行且含 Deconstruct 时运行上游明确赋值分析，`RemoveDeadStores=false`，异常处理器可见的初值保留 |
| D06 | D | Guard | `ILAstExpressions.Test` | 短路右侧与非空事实仅在执行路径成立 |
| D07 | D | Preserved | `ILAstStatements.VisitTryCatch` | 过滤器与异常对象存储独立处理 |
| D08 | D | Preserved | `ILAstStatements.VisitTryFinally` | finally 清理与正常合流分开 |
| D09 | D | Preserved | `ILAstStatements.Clauses` | 处理器身份与异常表逐项核对 |
| F01 | F | Translate | `ILAstStatements.VisitBranch` | 消费简化后的边并保留条件求值 |
| F02 | F | Translate | `ILAstRegions.Region` | 按控制流图识别真实出口与不可归约区域 |
| F03 | F | Translate | `ILAstStatements.VisitSwitchInstruction` | switch 共享出口与循环继续点分开 |
| F04 | F | Translate | `ILAstRegions.targets` | 共享目标只有在清理与返回值等价时复用 |
| F05 | F | Translate | `ILAstStatements.VisitIfInstruction` | 条件臂保留必要前缀与惰性 |
| F06 | F | Translate | `ILAstStatements.ContainerBody` | for 步进与 continue 在非线性形状下退回 while |
| F07 | F | Translate | `ILAstSwitch.Selector` | 宽区间和大范围标签保持比较式 |
| F08 | F | Translate | `ILAstSwitch.StringToInt` | 字符串键只在精确映射可证明时使用 |
| F09 | F | Translate | `ILAstStatements.VisitSwitchInstruction` | 区分共享尾部、臂内 continue 与外部出口 |
| F10 | F | Translate | `ILAstStatements.BeforeStep` | 只为跨层跳转创建必要标签 |
| E01 | E | Translate | `StructuredExpressionLowerer.ConvertTo` | 值、条件、布尔三种表示分别转换 |
| E02 | E | Translate | `StructuredExpressionLowerer.CompareInt32` | 保留无符号、NaN 与引用比较 |
| E03 | E | Translate | `StructuredExpressionLowerer.Semantics.RenderBinary` | 保留 i4 回绕、i8 BigInt 与 f32 舍入 |
| E04 | E | Translate | `StructuredExpressionLowerer.DirectStructStorage` | 复制只在存储边界与地址可证明时保留 |
| E05 | E | Translate | `StructuredExpressionLowerer.Semantics.BoundLoadElem` | 地址形成先于值读取与写回 |
| E06 | E | Translate | `StructuredExpressionLowerer.KnownNonNull` | 类型事实绑定具体定义，失效后重新检查 |
| E07 | E | Translate | `StructuredExpressionLowerer.LowerCondition` | 条件表达式只在两臂惰性与类型一致时构造 |
| E08 | E | Translate | `StructuredExpressionLowerer.Calls.TranslateOptionalAccess` | 可选链与普通成员调用分别建模 |
| E09 | E | Translate | `JsEmitter.StatementTransforms.Update` | 复合赋值保留地址一次求值与窄化 |
| E10 | E | Boundary | `StructuredExpressionLowerer.Calls.NullableUnwrap` | 可空绑定未证明时拒绝或保留原调用 |
| E11 | E | Boundary | `ILAstExpressions.LazyTest` | 用户逻辑运算符不降级为 JS 短路 |
| E12 | E | Boundary | `ILAstStatements.Effect` | 解构写回保留显式动作顺序 |
| C01 | C | Translate | `StructuredExpressionLowerer.Calls.Arguments` | 实参按 IL 求值顺序，必要时先快照 |
| C02 | C | Translate | `StructuredExpressionLowerer.Calls.TranslateTarget` | 直接、虚、基类与宿主调用分别构造 |
| C03 | C | Translate | `StructuredExpressionLowerer.Calls.BoundNewObj` | 构造器工厂保留类型、参数与异常时机 |
| C04 | C | Translate | `StructuredExpressionLowerer.Calls.TranslateCall` | setter、索引器与 Add 保留真实调用 |
| C05 | C | Translate | `StructuredExpressionLowerer.Calls.TranslateDelegate` | 委托身份、目标与类型标签显式传递 |
| C06 | C | Boundary | `BindingFacts.Observe` | 只对已验证绑定使用字符串/插值简化 |
| C07 | C | Boundary | `InlineTemplate.Analyze` | 模板占位符、条件和接收者必须通过 AST 检查 |
| S01 | S | Translate | `Ir/ILAst/Model/ControlFlow.cs` | 语句转换返回带前缀与终止信息的 `Flow` |
| S02 | S | Translate | [TargetTransforms.cs](../src/SharpJs.Compiler/Ir/Decompiler/TargetTransforms.cs) 中 `FinishTranslation` 调用 `DeclareVariables.Run` | `PlaceDeclarations` 阶段根据确定赋值、地址生命期与作用域决定声明位置 |
| S03 | S | Translate | `AssignVariableNames.Run` | 名称按稳定身份分配并检查保留字与冲突 |
| S04 | S | Translate | `ILAstStatements.scopes` | 块与 case 的词法范围由容器栈维护 |
| S05 | S | Translate | `SourceSymbols` | 来源映射记录表达式、条件和处理器入口 |
| S06 | S | Translate | `ILAstTranslation.Origin` | 子节点保留更精确来源，不伪造连续区间 |
| H01 | H | Translate | `LocalFunctions.AnalyzeCaptures` | 在共同词法作用域内恢复非逃逸局部函数 |
| H02 | H | Translate | `MethodUseSites.ChildUses` | 投影已证明只读的多字段捕获 |
| H03 | H | Translate | `ILAstCalls.DelegateValue` | 保留缓存与可观察委托身份 |
| H04 | H | Translate | `MethodUseSites.AnalyzeForwarders` | 验证透明转发，不折叠身份可见的代理 |
| H05 | H | Translate | `CopyPropagation.CoalesceInitializers` | 合并初始化时的临时接力，保留写入顺序 |
| H06 | H | Translate | `CopyPropagation.BoundStoreField` | 消除无别名接力，保留构造与 setter |
| H07 | H | Translate | `PatternStatementTransform.MatchArrayIteration` | 只对已验证定长数组生成 for-of |
| H08 | H | Boundary | `ProtocolAnalysis.ProtocolSite` | 枚举器协议保留取得、MoveNext 与 Current 顺序 |
| H09 | H | Boundary | `HighLevelLoopTransform.TryUsing` | 目标层仅对已验证 `newobj` 非空资源去掉空检查，常规执行的上游 `UsingTransform` 由 `ILAstResources.VisitUsingInstruction` 核对原 Dispose 与 finally，异步、值类型和特殊别名回退显式协议 |
| H10 | H | Boundary | `StructuredExpressionLowerer.Semantics.BoundArrayElemRef` | 切片、Span 与数组视图保持边界检查 |
| P01 | P | Export | `ILAstTranslation.Recover` | 独立 Task 与 ValueTask 导出的受限原生挂起 |
| P02 | P | Boundary | `ProtocolAnalysis.ProtocolAnalysis` | 恢复点按状态、字段与继续目标关联 |
| P03 | P | Boundary | `ProtocolAnalysis.ProtocolSite` | catch/finally 恢复与清理异常顺序保留 |
| P04 | P | Export | `ILAstTranslation.Recover` | 独立同步与异步 yield 导出、循环、嵌套清理与生成器关闭 |
| P05 | P | Boundary | `JsEmitter.BuildModule` 调用 `InvokeInitializer` | 静态初始化、类型模块与 TLA 依赖图复核 |
| I01 | I | Enabled | `ILAstPipeline.GetILTransforms` | `ControlFlowSimplification` 保留 |
| I02 | I | Mixed | `ILAstPipeline.GetILTransforms` | `SplitVariables` 保留，`RemoveDeadVariableInit` 仅非保守 Deconstruct 条件启用，`CopyPropagation` 关闭 |
| I03 | I | Enabled | `ILAstPipeline.GetILTransforms` | `ILInlining` 保留 |
| I04 | I | Mixed | `ILAstPipeline.GetILTransforms` | 返回归约保留，嵌套条件/降嵌套按配置切换 |
| I05 | I | Enabled | `ILAstPipeline.GetILTransforms` | 第二组控制流简化保留 |
| I06 | I | Mixed | `ILAstPipeline.GetILTransforms` | 启用 DetectPinnedRegions，保留原始 ref readonly、native int 和 scoped 信息 |
| I07 | I | Excluded | `ILAstPipeline.GetILTransforms` | 常规执行关闭 `YieldReturnDecompiler`，P04 另用完整配置 |
| I08 | I | Excluded | `ILAstPipeline.GetILTransforms` | 常规执行关闭 `AsyncAwaitDecompiler`，P01 另用完整配置 |
| I09 | I | Excluded | `ILAstPipeline.DetectCatchWhenConditionBlocks` | 保留类型判定与过滤器顺序 |
| I10 | I | Mixed | `ILAstPipeline.GetILTransforms` | 出口检测保留，高层循环按配置切换 |
| I11 | I | Excluded | `ILAstPipeline.GetILTransforms` | `LdLocaDupInitObjTransform` 关闭 |
| I12 | I | Conditional | `ILAstPipeline.EarlyValues` | `EarlyExpressionTransforms` 在常规模式保留上游空比较及 decimal 常量规则 |
| I13 | I | Enabled | `ILAstPipeline.GetILTransforms` | 第二组 `SplitVariables` 保留 |
| I14 | I | Conditional | `ILAstPipeline.GetILTransforms` | `RemoveDeadVariableInit` 仅非保守执行且含 Deconstruct 时运行，`RemoveDeadStores=false` |
| I15 | I | Enabled | `ILAstPipeline.GetILTransforms` | 第三组控制流简化保留 |
| I16 | I | Enabled | `ILAstPipeline.GetILTransforms` | 恢复 dynamic 调用站点，变量类型由验证阶段提供 |
| I17 | I | Conditional | `ILAstPipeline.GetILTransforms` | 常规执行保留 `SwitchDetection`，保守重读关闭并保留比较 |
| I18 | I | Conditional | `ILAstPipeline.GetILTransforms` | 常规执行保留 `SwitchOnStringTransform`，保守重读关闭 |
| I19 | I | Excluded | `ILAstPipeline.GetILTransforms` | `SwitchOnNullableTransform` 关闭 |
| I20 | I | Enabled | `ILAstPipeline.GetILTransforms` | 第四组 `SplitVariables` 保留 |
| I21 | I | Excluded | `ILAstPipeline.GetILTransforms` | ref readonly 局部改写关闭 |
| I22 | I | Enabled | `ILAstPipeline.GetILTransforms` | `BlockILTransform` 保留，嵌套规则受语句组替换约束 |
| I23 | I | Nested | `ILAstPipeline.GetILTransforms` | `LoopDetection` 保留在块组后处理 |
| I24 | I | Enabled | `ILAstPipeline.GetILTransforms` | 第二组 `DetectExitPoints` 保留 |
| I25 | I | Conditional | `ILAstPipeline.GetILTransforms` | 常规执行启用 `PatternMatchingTransform`，保守重读关闭并保留原比较 |
| I26 | I | Enabled | `ILAstPipeline.GetILTransforms` | 第二组 `BlockILTransform` 保留 |
| I27 | I | Nested | `ILAstPipeline.ConditionDetection` | 条件检测在正常与保守语句组均保留 |
| I28 | I | Nested | `ILAstPipeline.GetILTransforms` | 上游 `LockTransform` 位于嵌套组，执行时保留实际操作 |
| I29 | I | Nested | `ILAstPipeline.GetILTransforms` | 上游 `UsingTransform` 位于嵌套组，仅非保守执行组重建时保留，并由 H09 与 `ILAstResources` 核对资源 |
| I30 | I | Nested | `ILAstPipeline.GetILTransforms` | 上游组内缓存委托变换，执行组重建后保留实际缓存操作 |
| I31 | I | Nested | `ILAstPipeline.GetILTransforms` | 上游组内只读 Span 变换，目标执行组保留原操作 |
| I32 | I | Nested | `ILAstPipeline.StatementTransform` | 语句组重建为正常模式 `ILInlining`、`NullCoalescingTransform`、`NullableLiftingStatementTransform` 与 `NullPropagationStatementTransform`，保守模式仅保留 `ILInlining` |
| I33 | I | Enabled | `ILAstPipeline.GetILTransforms` | 第二组 `ILInlining` 保留 |
| I34 | I | NotInRawPipeline | `ILAstPipeline.GetILTransforms` | `HighLevelStatements` 仅对候选块运行 `ExpressionTransforms` |
| I35 | I | NotInRawPipeline | `ILAstPipeline.GetILTransforms` | dynamic 事件赋值变换不在顶层工厂 |
| I36 | I | NotInRawPipeline | `ILAstPipeline.GetILTransforms` | `HighLevelStatements` 对候选块启用 `TransformAssignment` 并记录原始读改写操作 |
| I37 | I | Mixed | `ILAstPipeline.GetILTransforms` | `NullCoalescingTransform` 仅在非保守执行的语句组开启 |
| I38 | I | NotInRawPipeline | `ILAstPipeline.GetILTransforms` | 可空提升语句变换不在顶层工厂 |
| I39 | I | NotInRawPipeline | `ILAstPipeline.GetILTransforms` | 空传播语句变换不在顶层工厂 |
| I40 | I | NotInRawPipeline | `ILAstPipeline.GetILTransforms` | 数组初始化变换不在顶层工厂 |
| I41 | I | NotInRawPipeline | `ILAstPipeline.GetILTransforms` | 集合/对象初始化变换不在顶层工厂 |
| I42 | I | NotInRawPipeline | `ILAstPipeline.GetILTransforms` | `TransformExpressionTrees` 位于语句组内，执行配置在初始化器候选块复用该变换 |
| I43 | I | NotInRawPipeline | `ILAstPipeline.GetILTransforms` | 索引范围变换不在顶层工厂 |
| I44 | I | NotInRawPipeline | `ILAstPipeline.GetILTransforms` | 含 Deconstruct 调用的候选块复用原上游 `StatementTransform`，非保守执行先运行 `RemoveDeadVariableInit` |
| I45 | I | NotInRawPipeline | `ILAstPipeline.GetILTransforms` | 命名实参变换不在顶层工厂 |
| I46 | I | NotInRawPipeline | `ILAstPipeline.GetILTransforms` | 无约束泛型引用检查移除不在顶层工厂 |
| I47 | I | NotInRawPipeline | `ILAstPipeline.GetILTransforms` | `HighLevelStatements` 仅对候选块运行 `UserDefinedLogicTransform` |
| I48 | I | NotInRawPipeline | `ILAstPipeline.GetILTransforms` | 插值字符串变换不在顶层工厂 |
| I49 | I | Excluded | `ILAstPipeline.GetILTransforms` | `ProxyCallReplacer` 关闭 |
| I50 | I | Excluded | `ILAstPipeline.GetILTransforms` | `FixRemainingIncrements` 关闭 |
| I51 | I | Conditional | `ILAstPipeline.GetILTransforms` | 常规执行保留 `ExpandNestedConditionals`，保守重读关闭 |
| I52 | I | Excluded | `ILAstPipeline.GetILTransforms` | `CopyPropagation` 关闭 |
| I53 | I | Excluded | `ILAstPipeline.GetILTransforms` | `DelegateConstruction` 关闭 |
| I54 | I | Excluded | `ILAstPipeline.GetILTransforms` | `LocalFunctionDecompiler` 关闭 |
| I55 | I | Excluded | `ILAstPipeline.GetILTransforms` | `TransformDisplayClassUsage` 关闭 |
| I56 | I | Conditional | `ILAstPipeline.GetILTransforms` | 常规执行保留 `HighLevelLoopTransform`，保守重读关闭 |
| I57 | I | Conditional | `ILAstPipeline.GetILTransforms` | 常规执行保留 `ReduceNestingTransform`，保守重读关闭 |
| I58 | I | Enabled | `ILAstPipeline.GetILTransforms` | `RemoveRedundantReturn` 保留 |
| I59 | I | Excluded | `ILAstPipeline.GetILTransforms` | dynamic 类型引入关闭 |
| I60 | I | Excluded | `ILAstPipeline.GetILTransforms` | native int 类型引入关闭 |
| I61 | I | Excluded | `ILAstPipeline.GetILTransforms` | scoped 修饰符引入关闭 |
| I62 | I | Excluded | `ILAstPipeline.GetILTransforms` | `AssignVariableNames` 关闭，名称由目标层分配 |
| A01 | A | ReferenceOnly | `ILAstPipeline.GetILTransforms` | 仅参考 `PatternStatementTransform`，不执行 C# AST 后处理 |
| A02 | A | ReferenceOnly | `ILAstPipeline.GetILTransforms` | VB 事件外观排除 |
| A03 | A | ReferenceOnly | `ILAstPipeline.GetILTransforms` | 运算符/溢出/赋值外观由目标表达层决定 |
| A04 | A | ReferenceOnly | `ILAstPipeline.GetILTransforms` | 不生成 unsafe 修饰符 |
| A05 | A | ReferenceOnly | `ILAstPipeline.GetILTransforms` | checked 块不直接移植 |
| A06 | A | ReferenceOnly | `ILAstPipeline.GetILTransforms` | 声明位置与冲突由目标层处理 |
| A07 | A | ReferenceOnly | `ILAstPipeline.GetILTransforms` | 字段/构造器初始化顺序由目标层复核 |
| A08 | A | ReferenceOnly | `ILAstPipeline.GetILTransforms` | 赋值美化不直接移植 |
| A09 | A | ReferenceOnly | `ILAstPipeline.GetILTransforms` | C# using 声明不移植，ESM 导入由绑定决定 |
| A10 | A | ReferenceOnly | `ILAstPipeline.GetILTransforms` | 查询表达式不移植 |
| A11 | A | ReferenceOnly | `ILAstPipeline.GetILTransforms` | 查询合并不移植 |
| A12 | A | ReferenceOnly | `ILAstPipeline.GetILTransforms` | 块规范化由目标层保证词法安全 |
| A13 | A | ReferenceOnly | `ILAstPipeline.GetILTransforms` | case 块展平由目标层保证 |
| A14 | A | ReferenceOnly | `ILAstPipeline.GetILTransforms` | VB 匿名类型重命名排除 |
| A15 | A | ReferenceOnly | `ILAstPipeline.GetILTransforms` | 名称冲突由目标层处理 |
| A16 | A | ReferenceOnly | `ILAstPipeline.GetILTransforms` | XML 文档插入不进入方法体恢复 |

## 4. 上游变换工厂与执行配置

`CSharpDecompiler.GetILTransforms()` 当前展开为 62 个注册位置（含两组 `BlockILTransform` 与嵌套 `StatementTransform`），另有 16 个 C# AST 后处理位置。反射测试核对顶层与嵌套变换名、`GetAstTransforms()` 以及 `ILAstPipeline.PlanStages` 的正常与保守集合。变换名映射以 [ILSPY-ALGORITHM-REVIEW.md §9](ILSPY-ALGORITHM-REVIEW.md#9-上游变换注册表) 为准。节点与机制行由 `M9NodesDocumentMirrorsEveryNodeAndMechanismRow` 逐项核对。

- 执行配置为 `ilspy-estree-v3`。执行排除列表包含 `DetectCatchWhenConditionBlocks`、`YieldReturnDecompiler`、`AsyncAwaitDecompiler`、`SwitchOnNullableTransform`、`ProxyCallReplacer`、`FixRemainingIncrements`、`DelegateConstruction`、`LocalFunctionDecompiler`、`TransformDisplayClassUsage`、`LdLocaDupInitObjTransform`、`CopyPropagation`、`AssignVariableNames`、`IntroduceDynamicTypeOnLocals`、`IntroduceNativeIntTypeOnLocals`、`IntroduceScopedModifierOnLocals` 与 `IntroduceRefReadOnlyModifierOnLocals`。这些变换在正常与保守执行模式均不运行。
- 保守配置额外排除 `DetectPinnedRegions`、`EarlyValues`、`RemoveDeadVariableInit`、`PatternMatchingTransform`、`SwitchOnStringTransform`、`SwitchDetection`、`HighLevelLoopTransform`、`ReduceNestingTransform` 与 `ExpandNestedConditionals`。
- 执行模式的 `DecompilerSettings` 固定 `UseRefLocalsForAccurateOrderOfEvaluation=true`、`RemoveDeadStores=false`，启用 `NullPropagation`。仅对返回 `bool?` 的常规方法启用 `LiftNullables`。关闭 `IntroduceRefModifiersOnStructs` 与 `AsyncUsingAndForEachStatement`。启用 `ObjectOrCollectionInitializers`、`ArrayInitializers` 和 `NamedArguments`，由常规候选块执行。
- 含 `StatementTransform` 的 `BlockILTransform` 后处理组会被重建。正常执行保留 `ConditionDetection`、`LockTransform`、`UsingTransform`、`StatementTransform(ILInlining, NullCoalescingTransform, NullableLiftingStatementTransform, NullPropagationStatementTransform)` 与 `HighLevelStatements`。保守执行保留 `ConditionDetection` 与 `StatementTransform(ILInlining)`。
- `HighLevelStatements` 仅在常规执行扫描到候选操作时运行。先在可能构造对象、数组或包含多次调用的方法中应用 `TransformArrayInitializers`、`TransformCollectionAndObjectInitializers`、`TransformExpressionTrees` 与 `NamedArgumentTransform`。存在 Deconstruct 调用时复用工厂原始 `StatementTransform`，其他候选块运行 `ExpressionTransforms`、受 `PreserveStructCopies` 约束的 `TransformAssignment` 与 `UserDefinedLogicTransform`。`RemoveDeadVariableInit` 仅非保守执行且含 Deconstruct 调用时运行，用于证明 out 临时变量的初值不可见，同时保持 `RemoveDeadStores=false`。
- 直线单块且没有条件、分支、嵌套容器与保护区的方法先执行 `SplitVariables` 、首轮 `ILInlining`、`DetectPinnedRegions` 和 `EarlyValues`，有候选证据时补跑 `HighLevelStatements`。若该方法含 Deconstruct，则继续运行非保守 `RemoveDeadVariableInit`。完整检查配置保留上游变换，用于诊断、状态机和局部函数分析。
- `GetAstTransforms()` 的 16 个 C# 后处理只用于参考，不进入 SharpJs 生产路径。测试断言 `ILAstPipeline.cs`、`ILSpyTransformPlan.cs` 和 `ILSpyValueTransforms.cs` 均不调用 `GetAstTransforms()`。

M14 将同一 `ILAstPipeline` 的变换注册和筛选拆到 [ILSpyTransformPlan](../src/SharpJs.Compiler/Ir/Decompiler/ILSpyTransformPlan.cs)。[ILSpyValueTransforms](../src/SharpJs.Compiler/Ir/Decompiler/ILSpyValueTransforms.cs) 处理执行模式下的值变换。表中成员仍按所属类型定位。

## 5. 集中验证要求

矩阵检查节点与机制的编号、策略和代码锚点。实际执行范围见[行为验证](M9-CASES.md)。单独复查可运行以下命令。

2026-12-24 的 [M11 集中验证](M11-ILAST.md) 已执行矩阵测试。M11 当时的语料访问 59 种节点。M12 通过 `SHARPJS_VISITS` 汇总测试发射的实际方法，再用 `check-ilast.cs --tests` 合并语料记录，见 [M12 验证](M12-ILAST.md)。

```sh
dotnet test --project tests/SharpJs.Compiler.Tests/SharpJs.Compiler.Tests.csproj -c Release --filter-class '*ILAstNodeMatrixTests'
```

若上游 `ICSharpCode.Decompiler` 版本升级，先运行上述测试，按失败信息更新本文、`ILAstNodeMatrixTests.cs` 与 [ILSPY-ALGORITHM-REVIEW.md](ILSPY-ALGORITHM-REVIEW.md) 的注册表，再执行全量测试与差分。
