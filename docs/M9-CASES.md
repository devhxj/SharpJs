# SharpJs M9 · 上游反例移植与验证

[评估报告 §10](ILSPY-ALGORITHM-REVIEW.md#10-反例与验证矩阵) 列出 15 类上游样本和目标行为。以 ILSpy 提交 `fd0a28d0fd441f7b0cf4e586c81ec9579238ca4f` 为参照，把触发条件缩减为可导出的 SharpJs 模块和独立的失败用例。这里执行的是移植后的 C# 或 IL 形状，未运行整套 ILSpy 测试项目。模块与绑定一行由 SharpJs 自行定义。

[ILSpyAdoption.cs](../tests/corpus/ilspy-adoption/ILSpyAdoption.cs) 和 [case.txt](../tests/corpus/ilspy-adoption/case.txt) 在 M9 提供 123 个差分场景。M10 加入 [M10Cases.cs](../tests/corpus/ilspy-adoption/M10Cases.cs) 后共 155 个。下表中的方法名可在该模块或链接的补充语料中定位。[ILSpyAdoptionCasesTests](../tests/SharpJs.Compiler.Tests/ILSpyAdoptionCasesTests.cs) 检查实际导出、类型模块和变换记录。行为判据来自 CoreCLR、独立的源位置或预期诊断。

| 主题 | 移植与补充入口 | 判据 |
|---|---|---|
| 读入与失效 | [ILAstExecutionTests](../tests/SharpJs.Compiler.Tests/ILAstExecutionTests.cs)、[SessionReuseTests](../tests/SharpJs.Compiler.Tests/SessionReuseTests.cs)、[StructuredFlowTests](../tests/SharpJs.Compiler.Tests/StructuredFlowTests.cs) | 逐方法读入编译器自身的有体方法，检查同一映像的解码复用、新树隔离、取消与失败后读取。共享出口、回边和不可归约输入另测。读入测试不计为整库 JS 执行 |
| 循环内 switch | SwitchInLoop、NestedContinueSwitch、[可读性语料](../tests/corpus/readable-structures/case.txt) | 共享尾部只运行一次。检查 break 归属、continue 的步进、跨 case 转移和提前 return |
| 嵌套条件 | NestedConditional、ConditionalRightThrow、TestAndStep | 按臂计数，检查零除被跳过或抛出，验证短路右侧在正确分支内 |
| 字符串和整数键 | SparseIntegerSwitch、ShiftedIntegerSwitch、StringSwitch、HashBucket、NegativeIndex、[AdoptionTests](../tests/SharpJs.Compiler.Tests/Translation/AdoptionTests.cs) | 精确键、边界、空串、null、代理对、同桶未命中、负索引异常和覆写相等绑定。宽键、嵌套值块另见 ILAstExecutionTests |
| 地址与求值 | AddressOrder、CompetingFailure、Alias、ResetAliased、StoredResult | 分别触发取址、实参和方法体异常。整体重置保持别名。finally 后按值返回与按址返回分别读得 39 和 96 |
| 数值与赋值 | Bits、ShiftWide、WrapCounter、SwapValues、NestedCopy、OrderedSetters、SideEffectingIndex、UnorderedCompare、ReadOnly | 检查窄化、64 位精度、溢出、交换、嵌套复制、setter 次序、单次索引、NaN 及只读防御性复制 |
| 空值传播 | OptionalField、OptionalArgument、OptionalChain、ChainedRead、[TargetTransformTests](../tests/SharpJs.Compiler.Tests/TargetTransformTests.cs) | 单层保护、双层保护和括号截断各覆盖空根、空中段、空末端及全链。检查参数与默认值副作用，合流时验证接收者和缓存存储身份 |
| 可空值 | [NullableAdoptionTests](../tests/SharpJs.Compiler.Tests/NullableAdoptionTests.cs) 与 [高层语料](../tests/corpus/high-level/case.txt) | M10 直接验证三态布尔运算、数组、未守卫 Value、模式、值复制和用户运算符的求值次序 |
| 异常和清理 | ExceptionFilterTrace、ThrowInFinally、ContinueInCatchInForeach、SearchAndUnwind、[异常语料](../tests/corpus/exceptions/case.txt) | 七条搜索及展开路径各带一次轨迹读取。过滤器看到 ref 写入，拒绝或抛错后继续搜索，清理可以替换异常或返回。另测跨帧和重抛 |
| 捕获 | Captures、IterationCaptures、TwoFields、Recursive、Shadow、[VariableAdoptionTests](../tests/SharpJs.Compiler.Tests/VariableAdoptionTests.cs) | 共享可写单元与逐轮新绑定分开，验证双字段、相互递归、同名遮蔽、逃逸及局部函数归属 |
| 委托和调用 | DelegateCalls、VirtualDelegate、Multicast、[可读性源码](../tests/corpus/readable-structures/ReadableStructures.cs)、[异常构造](../tests/corpus/exceptions/ExceptionConstructors.cs) | 构造、基类及虚调用保持接收者，缓存身份可观察，删除多播委托后仍按序调用 |
| 枚举与资源 | ForeachArray、ReadCursor、DisposeEarly、ResourceTrace、ChangingResource、IterationCaptures、[CursorLifetime](../tests/corpus/exceptions/case.txt) | 检查数组迭代、continue、break、重复读取 Current、提前退出、不可释放游标和异常清理。资源重新赋值后仍释放原对象，Dispose 抛错可以覆盖读取失败 |
| 状态机 | AsyncStack、NativePause、RepeatAwait、[异步语料](../tests/corpus/async-delegates-generics/case.txt)、[StateMachineAdoptionTests](../tests/SharpJs.Compiler.Tests/StateMachineAdoptionTests.cs) | 对照同步完成、微任务顺序、复用 awaiter、恢复后清理失败和覆写绑定。验证迭代器惰性和实例隔离，不能安全导出的嵌套清理被拒绝 |
| 命名与来源 | SourceScopes、MappedLoop、VariableAdoptionTests、[SourceMapTests](../tests/SharpJs.Compiler.Tests/SourceMapTests.cs) | 词法区间区分复用槽，歧义时不用猜测名称。核对条件、步进、嵌套函数、内联和异步位置，以及无符号时的行为 |
| 模块与绑定 | [双模块语料](../tests/corpus/two-modules/case.txt)、TemplatesSnapshotDroppedThrowingAndReversedOperands、[ModuleGraphTests](../tests/SharpJs.Compiler.Tests/ModuleGraphTests.cs) | 重排、丢弃和重复占位符保留实参求值次序，跨模块读写保持绑定。全量验证另检查依赖图、声明、TLA 环拒绝和确定性 |

[节点矩阵](M9-NODES.md) 独立核对节点全集、变换和策略。矩阵中的拒绝、父节点消费和仅限导出的策略不能计为普通访问器已执行。实测数量、命令及平台边界见 [M10 集中验证](M10-ILAST.md)。
