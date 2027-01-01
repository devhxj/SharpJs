# JS 目标语义与结构计划

[ILSpy 访问器](../Decompiler/) 把真实的 `ILFunction` 翻译为 [StructuredMethodIr](Model/StructuredMethodIr.cs)。[BoundMethod](../Binding/BoundMethod.cs) 按 CIL 位置提供已验证、去除栈槽的操作。这里保存求值顺序、存储身份、异常区域和源码位置，供 [ESTree 转换](../../Emit/Expressions/StructuredExpressionLowerer.cs) 使用。生产路径的选择和拒绝原因见 [StructuredMethodPipeline](../StructuredMethodPipeline.cs)。

## 从哪里修改规则

| 目录 | 职责 | 主要入口 |
| --- | --- | --- |
| [Model](Model/) | 方法、变量、指令、表达式和词法控制流 | [ILInstruction](Model/ILInstruction.cs)、[Flow](Model/ControlFlow.cs) |
| [Analysis](Analysis/) | 绑定证明、调用目标、协议事件、异常计划、变量计数和声明位置 | [BindingFacts](Analysis/BindingFacts.cs)、[ProtocolAnalysis](Analysis/ProtocolAnalysis.cs)、[LexicalFlowVisitor](Analysis/LexicalFlowVisitor.cs) |
| [Recovery](Recovery/) | 局部函数归属与使用点、循环和资源释放模式 | [LocalFunctions](Recovery/LocalFunctions.cs)、[LoopRecovery](Recovery/HighLevelLoopTransform.cs) |
| [Transforms](Transforms/) | 块内存储、复制与内联、短路表达式、语句、返回路径和 switch 守卫 | [SwitchGuard](Transforms/SwitchGuard.cs)、[ILInlining](Transforms/ILInlining.cs)、[ExpressionTransform](Transforms/ExpressionTransform.cs) |

[FinishTranslation](../Decompiler/TargetTransforms.cs) 维护变换顺序和阶段记录。`MethodStructurer` 保留翻译器与发射器共享的嵌套流程类型及调用入口。目录按职责划分，现有类型的命名空间不随目录迁移。

## 变换边界

1. **先核对操作身份。** [BindingFacts](Analysis/BindingFacts.cs) 将实现证明绑定到实际使用的绑定行。[局部函数发现](Recovery/LocalFunctions.cs) 通过 `CompilerGeneratedName.TryDecodeMethod` 提取候选名，再结合 [ILSpy 声明和捕获](Recovery/MethodUseSites.cs) 与 [模块调用和取址](../Binding/LocalFunctionVerification.cs) 决定能否嵌套。移除闭包帧还需证明入口初始化支配读取，且没有捕获值写回或地址逃逸。
2. **按执行位置计数。** `Blocks` 供块内改写使用。结构恢复后，分支和循环可能已接管原块出口，重复访问出口会放大读取次数。[变量分析](Analysis/VariableAnalysis.cs) 与 [声明放置](Analysis/DeclareVariables.cs) 都从 `Body` 出发。新增区域时同时检查词法遍历、[子区域重写](Transforms/RewriteChildren.cs) 和发射器。
3. **保持求值与存储语义。** [重排判断](Analysis/SemanticHelper.cs) 考虑异常、写入和取址别名。短路右侧只能在原分支执行。改变定义、读点或取址后，在依赖计数的下一阶段前重算。[副本合并](Transforms/CopyFacts.cs) 只能使用本次重算的字段接收者证据。
4. **保留异常和恢复顺序。** [异常计划](Analysis/ExceptionRegions.cs) 区分过滤器搜索和清理展开。`ProtocolSite` 使用验证图块编号和 IL 偏移。多个 await 可以复用同一字段，必须同时匹配挂起分支和唯一返回当前 GetResult 的恢复块。

## 哪些检查可以消去

| 需要证明的事实 | 证明来源 | 必须保留的行为 |
| --- | --- | --- |
| 向量下标有效 | [LengthFacts](Analysis/LengthFacts.cs)、[受保护的访问](Transforms/LocalArrayAccess.Guards.cs)、[同一位置的重复检查](Transforms/LocalArrayAccess.Checks.cs) | 取址在右值之前检查，普通写入在右值之后检查。宿主可能转移缓冲区，跨调用重新验证。每次读取仍要观察最新元素。 |
| 视图已提供所需的整数表示 | 分配点、入站验证或[所有直接调用的实参](Transforms/DirectArguments.cs) | 知道下标有效还不能确定视图符号。`Uint32Array` 和 `BigUint64Array` 的高位读回仍须还原 CIL 栈表示。 |
| 字符操作能使用原生表达式 | [验证过的字符串操作](../Binding/VerifiedBindingFacts.Strings.cs)、[字符访问](Transforms/WhitelistOptimization.Strings.cs)、[切片](Transforms/WhitelistOptimization.Slices.cs) | 对同一字符串证明 UTF-16 码元范围后才能改用 `charCodeAt`。未知范围保留原异常，空字符串和缺失引用分开处理。 |
| 私有参数或直接调用结果已经规范化 | [DirectCallFacts](Analysis/DirectCallFacts.cs) 汇总实参和正常返回值，[Int32Representation](Analysis/Int32Representation.cs) 检查所有到达写入 | 调用位置不动。递归环本身不能提供证据。可空值的每个来源都已证明为 i4 或显式 `null` 时，才可直接与 `null` 比较。 |
| 循环步进可写成 `++` 或 `--` | [循环恢复](Recovery/HighLevelLoopTransform.cs)、[后置测试](Recovery/LoopRecovery.PostTest.cs) | 检查首步、比较方向和退出时的最后一步。保留有符号回绕以及 `continue` 穿过 `finally` 的顺序。 |
| 委托已有非空接收者 | [ILAstSites](../Decompiler/ILAstSites.cs) 追踪支配构造，[BoundInvocation](../Binding/BoundInvocation.cs) 保留实例参数身份 | `ldvirtftn` 取址时判空，非虚封闭实例委托在构造时拒绝空目标。静态扩展方法的首参可以是 `null`。 |
| 本地委托或静态函数指针只用于直接调用 | [LocalDelegateCalls](Transforms/LocalDelegateCalls.cs) 核对全部读取、接收者和 `calli` 签名 | 在构造点求值接收者，在原调用点求值实参。比较、捕获或多播仍须保留委托身份。 |
| 宿主调用可以省去临时参数数组 | [ILAstHostArguments](../Decompiler/ILAstHostArguments.cs) 核对新数组的唯一用途、写入顺序和[实际元素类型](Analysis/ReferenceFacts.cs) | 逐项投影装箱值。共享数组继续展开，保留 TypedArray 写入时的收窄与舍入。 |
| 值对象的写入可以并入字面量 | [ShapeInitializer](Transforms/ShapeInitializer.cs) 核对显式 Shape 布局和各写入点的转换 | 保留已有键的位置和赋值顺序。展开可能调用 getter，读取目标自身也需要先完成分配。 |
| 写入后可以直接返回赋值表达式 | [ILInlining](Transforms/ILInlining.cs) 核对写入值与返回值的来源和存储表示 | 不重读目标。需要复制、转换或跨模块 setter 时保留独立写入与返回。 |

[链接前的依赖裁剪](../../Emit/Imports/ModulePruning.cs) 依据最终的使用点。对于仅含副作用导入的中间模块，只有在封闭同步图中、模块不在环上且调用方已经更早加载全部依赖时，才可删除重复的导入。测试覆盖[异常和求值顺序](../../../../tests/SharpJs.Compiler.Tests/Translation/Expressions/)及[模块求值](../../../../tests/SharpJs.Compiler.Tests/Modules/ModuleGraphTests.cs)。

## 测量生成的 JavaScript

在仓库根执行 `dotnet run --file scripts/csharp/measure-syntax.cs -c Release -- --baseline HEAD` 比较工作树和基线中同一 C# 输入的入口脚本。提交后把 `HEAD` 换成要比较的提交。这个数字只涵盖语法测试断言的脚本，实际执行还要通过完整测试和差分测试。

[measure-generated-js.cs](../../../../scripts/csharp/measure-generated-js.cs) 在两个工作树中用同一份 Release C# 输入生成模块。若基线缺少该脚本，先把脚本复制到基线的 `scripts/csharp/` 下。在两个工作树中分别执行前两条命令，再从待测工作树执行第三条。两个输出目录须独立，示例使用同一组绝对路径。

```bash
dotnet run --file scripts/csharp/measure-generated-js.cs -c Release -- --emit /tmp/sharpjs-before
dotnet run --file scripts/csharp/measure-generated-js.cs -c Release -- --emit /tmp/sharpjs-after
dotnet run --file scripts/csharp/measure-generated-js.cs -c Release -- --compare /tmp/sharpjs-before /tmp/sharpjs-after
```

输出体积包含这组用例所有可达的 JS 依赖。执行时间来自同一 LibNode 进程内交替测量的中位数，预热 5 轮，记录 17 轮。编译、加载、校验和比对及数组内容比对均在计时区外。结果只说明该输入、引擎和机器负载下的表现，不能用于推断完整应用的加速比。

改编自 ILSpy 的文件保留上游版权头和 [MIT 许可](LICENSE)。上游版本见[第三方许可](../../../../docs/GOAL.md#第三方许可)。
