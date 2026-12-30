# C# 语法与运行时专项回归

本组有 672 个独立的 C# 15 用例。[Check](../SyntaxTest.cs) 分别校验完整的 JS 输出和给定输入下的 CoreCLR、LibNode 结果。语法节点统计见[覆盖表](../COVERAGE.md)。

| 主题 | 用例数 | 测试类 |
| --- | ---: | --- |
| 整数边界、浮点位表示与十进制数 | 100 | [IntegerBoundary](IntegerBoundaryTests.cs)、[WideShift](WideShiftTests.cs)、[FloatingBoundary](FloatingBoundaryTests.cs)、[FloatingClassification](FloatingClassificationTests.cs)、[DecimalBoundary](DecimalBoundaryTests.cs) |
| 标准查询和延迟枚举 | 192 | [StandardQuery](StandardQueryTests.cs)、[DeferredQuery](DeferredQueryTests.cs) |
| 集合展开与切片写回 | 108 | [ListSpread](ListSpreadTests.cs)、[SliceMutation](SliceMutationTests.cs) |
| 泛型构造与分派 | 18 | [GenericConstruction](GenericConstructionTests.cs)、[GenericDispatch](GenericDispatchTests.cs) |
| 联合类型、属性与扩展 | 70 | [UnionValue](UnionValueTests.cs)、[FieldKeyword](FieldKeywordTests.cs)、[InstanceOperator](InstanceOperatorTests.cs)、[ExtensionMember](ExtensionMemberTests.cs) |
| 表达式树与动态绑定 | 55 | [ExpressionTree](ExpressionTreeTests.cs)、[DynamicBinding](DynamicBindingTests.cs) |
| 多层值复制与引用 | 36 | [NestedValue](NestedValueTests.cs) |
| 任务、取消与清理 | 26 | [Cancellation](CancellationTests.cs)、[TaskOrder](TaskOrderTests.cs)、[AsyncDisposal](AsyncDisposalTests.cs)、[ThreadingLock](ThreadingLockTests.cs) |
| 多播委托与调用顺序 | 7 | [DelegateSequence](DelegateSequenceTests.cs) |
| 丢弃、UTF-8、间接调用与语句 | 54 | [DiscardOrder](DiscardOrderTests.cs)、[Utf8Literal](Utf8LiteralTests.cs)、[IndirectInvocation](IndirectInvocationTests.cs)、[Suppression](SuppressionTests.cs)、[OverflowScope](OverflowScopeTests.cs)、[StatementForm](StatementFormTests.cs) |
| 单程序集内的跨模块调用 | 6 | [ModuleBoundary](ModuleBoundaryTests.cs) |
| 合计 | 672 | |

`Run(int x)` 中的 `x` 可以选择边界值。例如 [IntegerBoundary](IntegerBoundaryTests.cs) 在方法内构造有符号和无符号 64 位极值，[FloatingBoundary](FloatingBoundaryTests.cs) 通过位表示区分正负零。[ModuleBoundary](ModuleBoundaryTests.cs) 的附加参数各自对应一个单独的 C# 文件，与入口合并编译为同一程序集。

多模块用例还会检查每个附加文件的模块路径、JS 全文和导入关系。修改预期输出时保留 C# 源码和输入，以便发现语义回归。
