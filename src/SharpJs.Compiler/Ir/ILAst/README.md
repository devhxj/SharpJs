# JS 目标语义与结构计划

[ILSpy 访问器](../Decompiler/) 把真实的 `ILFunction` 翻译为 [StructuredMethodIr](Model/StructuredMethodIr.cs)。[BoundMethod](../Binding/BoundMethod.cs) 按 CIL 位置提供已验证、去除栈槽的操作。这里保存求值顺序、存储身份、异常区域和源码位置，供 [ESTree 转换](../../Emit/Expressions/StructuredExpressionLowerer.cs) 使用。生产路径的选择和拒绝原因见 [StructuredMethodPipeline](../StructuredMethodPipeline.cs)。

## 从哪里修改规则

| 目录 | 职责 | 主要入口 |
| --- | --- | --- |
| [Model](Model/) | 方法、变量、指令、表达式和词法控制流 | [ILInstruction](Model/ILInstruction.cs)、[Flow](Model/ControlFlow.cs) |
| [Analysis](Analysis/) | 绑定证明、调用目标、协议事件、异常计划、变量计数和声明位置 | [BindingFacts](Analysis/BindingFacts.cs)、[ProtocolAnalysis](Analysis/ProtocolAnalysis.cs)、[LexicalFlowVisitor](Analysis/LexicalFlowVisitor.cs) |
| [Recovery](Recovery/) | 局部函数归属与使用点、循环和资源释放模式、switch 整数区间 | [LocalFunctions](Recovery/LocalFunctions.cs)、[LoopRecovery](Recovery/HighLevelLoopTransform.cs)、[SwitchDetection](Recovery/SwitchDetection.cs) |
| [Transforms](Transforms/) | 块内存储、复制与内联、短路表达式、语句和返回路径 | [TargetPasses](Transforms/TargetPasses.cs)、[ILInlining](Transforms/ILInlining.cs)、[ExpressionTransform](Transforms/ExpressionTransform.cs) |

[FinishTranslation](../Decompiler/TargetTransforms.cs) 维护变换顺序和阶段记录。`MethodStructurer` 保留翻译器与发射器共享的嵌套流程类型及调用入口。目录按职责划分，现有类型的命名空间不随目录迁移。

## 变换边界

1. **先核对操作身份。** [BindingFacts](Analysis/BindingFacts.cs) 将实现证明绑定到实际使用的绑定行。[局部函数发现](Recovery/LocalFunctions.cs) 通过 `CompilerGeneratedName.TryLocalFunction` 提取候选名，再结合 [ILSpy 使用点](Recovery/MethodUseSites.cs) 和 [栈槽验证](../Binding/LocalFunctionVerification.cs) 决定是否允许嵌套。
2. **按执行位置计数。** `Blocks` 供块内改写使用。结构恢复后，分支和循环可能已接管原块出口，重复访问出口会放大读取次数。[变量分析](Analysis/VariableAnalysis.cs) 与 [声明放置](Analysis/DeclareVariables.cs) 都从 `Body` 出发。新增区域时同时检查词法遍历、[子区域重写](Transforms/RewriteChildren.cs) 和发射器。
3. **保持求值与存储语义。** [重排判断](Analysis/SemanticHelper.cs) 考虑异常、写入和取址别名。短路右侧只能在原分支执行。改变定义、读点或取址后，在依赖计数的下一阶段前重算。[副本合并](Transforms/CopyFacts.cs) 只能使用本次重算的字段接收者证据。
4. **保留异常和恢复顺序。** [异常计划](Analysis/ExceptionRegions.cs) 区分过滤器搜索和清理展开。`ProtocolSite` 使用验证图块编号和 IL 偏移。多个 await 可以复用同一字段，必须同时匹配挂起分支和唯一返回当前 GetResult 的恢复块。

改编自 ILSpy 的文件保留上游版权头和 [MIT 许可](LICENSE)。版本及接入记录见 [ILAST-INTEGRATION](../../../../docs/ILAST-INTEGRATION.md)。
