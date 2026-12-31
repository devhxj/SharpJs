# 语法组合与节点清单

[基础用例](README.md) 343 个，下表中的组合用例 4930 个，[专项用例](SourceCases/README.md) 674 个。三组都有完整入口 JS 基线，并参与下方语法节点统计。

| 语法 | 用例数 | 测试类 |
| --- | ---: | --- |
| 数值类型、运算与转换 | 592 | [BinaryArithmetic](Combinations/BinaryArithmeticTests.cs)、[CheckedArithmetic](Combinations/CheckedArithmeticTests.cs)、[CheckedConversion](Combinations/CheckedConversionTests.cs)、[CompoundStorage](Combinations/CompoundStorageTests.cs)、[NumericComparison](Combinations/NumericComparisonTests.cs)、[ScalarConversion](Combinations/ScalarConversionTests.cs)、[UpdateExpression](Combinations/UpdateExpressionTests.cs) |
| 循环与异常清理 | 768 | [LoopTransfer](Combinations/LoopTransferTests.cs)、[LoopCatch](Combinations/LoopCatchTests.cs)、[LoopFinally](Combinations/LoopFinallyTests.cs)、[LoopResource](Combinations/LoopResourceTests.cs) |
| 赋值与别名 | 413 | [Mutation](Combinations/MutationTests.cs)、[BitwiseWrite](Combinations/BitwiseWriteTests.cs)、[Aliasing](Combinations/AliasingTests.cs) |
| 可空值和模式 | 480 | [LiftedCapture](Combinations/LiftedCaptureTests.cs)、[LiftedStorage](Combinations/LiftedStorageTests.cs)、[PatternBranch](Combinations/PatternBranchTests.cs)、[PatternScope](Combinations/PatternScopeTests.cs) |
| 闭包与异步 | 532 | [AsyncClosure](Combinations/AsyncClosureTests.cs)、[ClosureAwait](Combinations/ClosureAwaitTests.cs)、[ClosureCall](Combinations/ClosureCallTests.cs)、[ClosureLoop](Combinations/ClosureLoopTests.cs) |
| 接收者与分派 | 470 | [ReceiverDispatch](Combinations/ReceiverDispatchTests.cs)、[ReceiverStorage](Combinations/ReceiverStorageTests.cs)、[SuspendedReceiver](Combinations/SuspendedReceiverTests.cs) |
| 查询与枚举 | 283 | [QueryEnumeration](Combinations/QueryEnumerationTests.cs)、[QueryMaterialization](Combinations/QueryMaterializationTests.cs)、[QueryPattern](Combinations/QueryPatternTests.cs)、[QueryReuse](Combinations/QueryReuseTests.cs)、[QueryShortCircuit](Combinations/QueryShortCircuitTests.cs) |
| 内存、切片与指针 | 539 | [SpanArray](Combinations/SpanArrayTests.cs)、[SpanOffset](Combinations/SpanOffsetTests.cs)、[SpanStack](Combinations/SpanStackTests.cs)、[FixedPointer](Combinations/FixedPointerTests.cs)、[StackPointer](Combinations/StackPointerTests.cs) |
| 声明与编译单元 | 36 | [CompilationUnit](Combinations/CompilationUnitTests.cs)、[DeclarationForms](Combinations/DeclarationFormsTests.cs) |
| 文本、条件访问与集合展开 | 254 | [TextConsumer](Combinations/TextConsumerTests.cs)、[ConditionalElement](Combinations/ConditionalElementTests.cs)、[Spread](Combinations/SpreadTests.cs) |
| 迭代器生命周期 | 240 | [AsyncEnumeration](Combinations/AsyncEnumerationTests.cs)、[IteratorDisposal](Combinations/IteratorDisposalTests.cs) |
| 重载运算符和事件 | 228 | [OperatorClass](Combinations/OperatorClassTests.cs)、[OperatorRecord](Combinations/OperatorRecordTests.cs)、[OperatorStruct](Combinations/OperatorStructTests.cs)、[EventAccess](Combinations/EventAccessTests.cs) |
| 泛型、型变和锁 | 95 | [TypeConstraint](Combinations/TypeConstraintTests.cs)、[Variance](Combinations/VarianceTests.cs)、[LockTransfer](Combinations/LockTransferTests.cs) |

## 统计范围

2026-12-31 使用 .NET SDK 11.0.101、Microsoft.CodeAnalysis.CSharp 5.13.0、C# 15 和 Acornima 1.9.7。对本目录 110 个测试类中的 `Check` 和 `CheckProgram` 读取前两个字面量。成员片段只套入 `class Probe`，完整编译单元直接解析。跨模块用例只统计入口源码和入口 JS。按 Roslyn 词法单元的文本序列去重，忽略空白和注释。5947 段源码各不相同，固定的入口模块文本统一换行后有 5208 种。部分不同写法在 Release 编译或 ILAst 优化后会生成相同的 JS。

用 `dotnet run --file scripts/csharp/measure-syntax.cs -c Release -- --baseline 9f5faf5` 对照本轮变更。5947 项输入完全相同，638 项缩小，5309 项大小不变。入口 JS 合计从 4,044,958 字节降至 4,010,183 字节，变量声明减少 150 项，具名导入减少 265 项。

在仓库根目录运行 `dotnet run --file scripts/csharp/measure-syntax.cs -c Release -- --baseline b4078a9` 可复验。与该提交同名且入口 C# 文本相同的 5756 项全部变短。新增 2 项，另有 189 项更改了入口源码，均不计入前后对照。统计只读取测试字面量，实际发射与两端执行由测试另行验证。

| 入口 JS 指标 | b4078a9 | 本次复验 |
| --- | ---: | ---: |
| UTF-8 字节 | 6,925,972 | 3,856,919 |
| 变量声明项 | 32,968 | 18,645 |
| 以标识符初始化的声明项 | 4,781 | 975 |
| 具名导入项 | 25,053 | 13,611 |
| 直接调用 `Math.imul` | 6,281 | 217 |

对照范围为本机 Jazor 工作树（HEAD `c7fa5784`）中 `src/Jazor.CompilerTest` 第一层的 C# 文件。提取含左右花括号的普通、逐字及原始字符串字面量，取值后按文本去重。只纳入可单独解析、无语法诊断且含类型声明的编译单元，共 3411 段。插值拼接、外部样本和仅有方法体的片段不在提取范围内。未做绑定和执行验证。

统计每段源码出现的不同 `SyntaxKind`，只计入以下 Roslyn 节点及其派生类型。同一段里的同类节点只算一次。

- `StatementSyntax`、`ExpressionSyntax`、`PatternSyntax`、`MemberDeclarationSyntax`
- `QueryClauseSyntax`、`SelectOrGroupClauseSyntax`、`TypeParameterConstraintSyntax`、`VariableDesignationSyntax`
- `CollectionElementSyntax`、`SwitchLabelSyntax`、`InterpolatedStringContentSyntax`

SharpJs 样本出现 195 种，其中包含 Jazor 提取样本里出现的 193 种。节点计数不区分操作数类型、重载、嵌套深度和是否进入最终 IL。例如 `new()` 约束和实际调用 `new T()` 需要分别核对。每行示例链接定位到文件，按显示的方法名可找到对应源码。

## 节点明细

| SyntaxKind | SharpJs 用例数 | Jazor 片段数 | SharpJs 示例方法 |
| --- | ---: | ---: | --- |
| `AddAssignmentExpression` | 1762 | 181 | [RectangularArray](ArrayTests.cs) |
| `AddExpression` | 5060 | 446 | [NamedReordering](ArgumentTests.cs) |
| `AddressOfExpression` | 30 | 1 | [IndirectCall](Combinations/DeclarationFormsTests.cs) |
| `AliasQualifiedName` | 1 | 73 | [QualifiedAlias](Combinations/DeclarationFormsTests.cs) |
| `AndAssignmentExpression` | 32 | 4 | [BitwiseAssignments](AssignmentTests.cs) |
| `AndPattern` | 112 | 25 | [LocalPattern](Combinations/AsyncClosureTests.cs) |
| `AnonymousMethodExpression` | 43 | 2 | [AnonymousRead](Combinations/ClosureAwaitTests.cs) |
| `AnonymousObjectCreationExpression` | 30 | 47 | [ArrayProjection](Combinations/QueryEnumerationTests.cs) |
| `ArrayCreationExpression` | 4 | 86 | [SizedWithDefaultValues](ArrayTests.cs) |
| `ArrayInitializerExpression` | 904 | 115 | [ImplicitInitializer](ArrayTests.cs) |
| `ArrayType` | 1325 | 383 | [ExpandedParams](ArgumentTests.cs) |
| `AsExpression` | 6 | 15 | [ClassAs](Combinations/TypeConstraintTests.cs) |
| `AwaitExpression` | 679 | 49 | [CompletedTask](AsyncTests.cs) |
| `BaseExpression` | 66 | 16 | [ClassCall](Combinations/TypeConstraintTests.cs) |
| `BitwiseAndExpression` | 666 | 8 | [NonShortCircuitAnd](BooleanExpressionTests.cs) |
| `BitwiseNotExpression` | 11 | 6 | [LocalComplement](Combinations/LiftedCaptureTests.cs) |
| `BitwiseOrExpression` | 49 | 33 | [NonShortCircuitOr](BooleanExpressionTests.cs) |
| `Block` | 5823 | 2841 | [ExplicitParamsArray](ArgumentTests.cs) |
| `BreakStatement` | 606 | 89 | [LoopFirst](Combinations/AsyncEnumerationTests.cs) |
| `CasePatternSwitchLabel` | 68 | 42 | [AscendingGuardedCase](Combinations/LoopCatchTests.cs) |
| `CaseSwitchLabel` | 168 | 52 | [SwitchAll](Combinations/AsyncEnumerationTests.cs) |
| `CastExpression` | 1852 | 123 | [OverloadResolution](ArgumentTests.cs) |
| `CharacterLiteralExpression` | 12 | 48 | [StringListConditional](Combinations/PatternBranchTests.cs) |
| `CheckedExpression` | 174 | 22 | [SBytePrefixIncrement](Combinations/CheckedArithmeticTests.cs) |
| `CheckedStatement` | 41 | 4 | [CheckedCompound](AssignmentTests.cs) |
| `ClassConstraint` | 14 | 5 | [ClassConstraint](Combinations/DeclarationFormsTests.cs) |
| `ClassDeclaration` | 5947 | 3373 | [NamedReordering](ArgumentTests.cs) |
| `CoalesceAssignmentExpression` | 21 | 9 | [ArrayNullable](Combinations/ConditionalElementTests.cs) |
| `CoalesceExpression` | 420 | 32 | [LocalCoalesce](Combinations/AsyncClosureTests.cs) |
| `CollectionExpression` | 997 | 140 | [ExplicitParamsArray](ArgumentTests.cs) |
| `CollectionInitializerExpression` | 315 | 69 | [AddInitializer](CollectionExpressionTests.cs) |
| `ComplexElementInitializerExpression` | 29 | 29 | [DictionaryInitializer](CollectionExpressionTests.cs) |
| `ConditionalAccessExpression` | 123 | 77 | [ArrayRead](Combinations/ConditionalElementTests.cs) |
| `ConditionalExpression` | 1413 | 93 | [GenericInference](ArgumentTests.cs) |
| `ConstantPattern` | 335 | 189 | [LocalSwitch](Combinations/AsyncClosureTests.cs) |
| `ConstructorConstraint` | 37 | 7 | [NewConstraintFactory](Combinations/DeclarationFormsTests.cs) |
| `ConstructorDeclaration` | 18 | 238 | [PartialConstructor](Combinations/DeclarationFormsTests.cs) |
| `ContinueStatement` | 346 | 19 | [LoopSkip](Combinations/AsyncEnumerationTests.cs) |
| `ConversionOperatorDeclaration` | 194 | 18 | [AddBinary](Combinations/OperatorClassTests.cs) |
| `DeclarationExpression` | 76 | 129 | [DeconstructSkipOdd](Combinations/LoopCatchTests.cs) |
| `DeclarationPattern` | 40 | 58 | [ArrayPattern](Combinations/ConditionalElementTests.cs) |
| `DefaultExpression` | 8 | 33 | [ClassDefault](Combinations/TypeConstraintTests.cs) |
| `DefaultLiteralExpression` | 127 | 54 | [AwaitUsing](AsyncTests.cs) |
| `DefaultSwitchLabel` | 91 | 61 | [SwitchAll](Combinations/AsyncEnumerationTests.cs) |
| `DelegateDeclaration` | 3 | 13 | [Delegate](Combinations/DeclarationFormsTests.cs) |
| `DestructorDeclaration` | 1 | 1 | [FinalizerDeclaration](Combinations/DeclarationFormsTests.cs) |
| `DiscardDesignation` | 6 | 20 | [DeconstructWithDiscard](TupleTests.cs) |
| `DiscardPattern` | 201 | 117 | [LocalSwitch](Combinations/AsyncClosureTests.cs) |
| `DivideAssignmentExpression` | 36 | 4 | [DivisionAndRemainder](AssignmentTests.cs) |
| `DivideExpression` | 390 | 12 | [AndAlso](BooleanExpressionTests.cs) |
| `DoStatement` | 66 | 11 | [PostTestSkipOdd](Combinations/LoopCatchTests.cs) |
| `ElementAccessExpression` | 1217 | 193 | [ExpandedParams](ArgumentTests.cs) |
| `ElementBindingExpression` | 49 | 14 | [ArrayRead](Combinations/ConditionalElementTests.cs) |
| `EmptyStatement` | 3 | 4 | [EmptyBody](Combinations/DeclarationFormsTests.cs) |
| `EnumDeclaration` | 15 | 45 | [EnumConditional](Combinations/PatternBranchTests.cs) |
| `EnumMemberDeclaration` | 15 | 44 | [EnumConditional](Combinations/PatternBranchTests.cs) |
| `EqualsExpression` | 1130 | 147 | [IndexVariable](ArrayTests.cs) |
| `EventDeclaration` | 25 | 15 | [CustomEmpty](Combinations/EventAccessTests.cs) |
| `EventFieldDeclaration` | 13 | 69 | [FieldEmpty](Combinations/EventAccessTests.cs) |
| `ExclusiveOrAssignmentExpression` | 132 | 4 | [BitwiseAssignments](AssignmentTests.cs) |
| `ExclusiveOrExpression` | 128 | 8 | [ExclusiveOr](BooleanExpressionTests.cs) |
| `ExpressionElement` | 996 | 119 | [ExplicitParamsArray](ArgumentTests.cs) |
| `ExpressionStatement` | 3735 | 963 | [ExplicitParamsArray](ArgumentTests.cs) |
| `ExtensionBlockDeclaration` | 8 | 9 | [ExtensionBlock](Combinations/CompilationUnitTests.cs) |
| `FalseLiteralExpression` | 17 | 171 | [ConfigureAwait](AsyncTests.cs) |
| `FieldDeclaration` | 1094 | 506 | [AwaitUsing](AsyncTests.cs) |
| `FieldExpression` | 26 | 5 | [FieldKeyword](Combinations/DeclarationFormsTests.cs) |
| `FileScopedNamespaceDeclaration` | 6 | 66 | [FileScoped](Combinations/CompilationUnitTests.cs) |
| `FixedStatement` | 88 | 1 | [SbyteOffset](Combinations/FixedPointerTests.cs) |
| `ForEachStatement` | 1384 | 42 | [LoopAll](Combinations/AsyncEnumerationTests.cs) |
| `ForEachVariableStatement` | 66 | 38 | [DeconstructSkipOdd](Combinations/LoopCatchTests.cs) |
| `ForStatement` | 591 | 74 | [LoopWithAwait](AsyncTests.cs) |
| `FromClause` | 307 | 12 | [ArrayWhere](Combinations/QueryEnumerationTests.cs) |
| `FunctionPointerType` | 9 | 1 | [IndirectCall](Combinations/DeclarationFormsTests.cs) |
| `GenericName` | 2225 | 578 | [CompletedTask](AsyncTests.cs) |
| `GotoCaseStatement` | 49 | 0 | [AscendingSwitchGoto](Combinations/LoopCatchTests.cs) |
| `GotoDefaultStatement` | 20 | 1 | [SwitchAll](Combinations/AsyncEnumerationTests.cs) |
| `GotoStatement` | 54 | 3 | [GotoForward](BranchTests.cs) |
| `GreaterThanExpression` | 732 | 88 | [GenericInference](ArgumentTests.cs) |
| `GreaterThanOrEqualExpression` | 145 | 20 | [DescendingSkipOdd](Combinations/LoopCatchTests.cs) |
| `GroupClause` | 41 | 1 | [ArrayGroup](Combinations/QueryEnumerationTests.cs) |
| `IdentifierName` | 5947 | 3205 | [NamedReordering](ArgumentTests.cs) |
| `IfStatement` | 849 | 184 | [AwaitInCatch](AsyncTests.cs) |
| `ImplicitArrayCreationExpression` | 574 | 64 | [ImplicitInitializer](ArrayTests.cs) |
| `ImplicitElementAccess` | 20 | 54 | [IndexInitializer](CollectionExpressionTests.cs) |
| `ImplicitObjectCreationExpression` | 83 | 74 | [NestedInitializer](CollectionExpressionTests.cs) |
| `IndexExpression` | 198 | 59 | [IndexFromEnd](ArrayTests.cs) |
| `IndexerDeclaration` | 495 | 91 | [IndexerAnd](Combinations/BitwiseWriteTests.cs) |
| `InterfaceDeclaration` | 545 | 90 | [ClassCopy](Combinations/ReceiverDispatchTests.cs) |
| `InterpolatedStringExpression` | 90 | 116 | [InterpolationLength](Combinations/TextConsumerTests.cs) |
| `InterpolatedStringText` | 50 | 109 | [InterpolationLength](Combinations/TextConsumerTests.cs) |
| `Interpolation` | 90 | 107 | [InterpolationLength](Combinations/TextConsumerTests.cs) |
| `InvocationExpression` | 2781 | 1383 | [NamedReordering](ArgumentTests.cs) |
| `IsExpression` | 10 | 122 | [ClassTest](Combinations/TypeConstraintTests.cs) |
| `IsPatternExpression` | 328 | 225 | [LocalPattern](Combinations/AsyncClosureTests.cs) |
| `JoinClause` | 38 | 2 | [Join](Combinations/QueryPatternTests.cs) |
| `LabeledStatement` | 54 | 13 | [GotoForward](BranchTests.cs) |
| `LeftShiftAssignmentExpression` | 30 | 5 | [ShiftAssignments](AssignmentTests.cs) |
| `LeftShiftExpression` | 66 | 9 | [LocalMask](Combinations/AsyncClosureTests.cs) |
| `LessThanExpression` | 1384 | 106 | [CovariantStore](ArrayTests.cs) |
| `LessThanOrEqualExpression` | 49 | 12 | [NaNLessOrEqual](BooleanExpressionTests.cs) |
| `LetClause` | 41 | 2 | [ArrayLet](Combinations/QueryEnumerationTests.cs) |
| `ListPattern` | 63 | 65 | [ExactConditional](Combinations/PatternBranchTests.cs) |
| `LocalDeclarationStatement` | 5720 | 1948 | [ExplicitParamsArray](ArgumentTests.cs) |
| `LocalFunctionStatement` | 643 | 57 | [AsyncLocalFunction](AsyncTests.cs) |
| `LockStatement` | 44 | 5 | [FieldLocked](Combinations/EventAccessTests.cs) |
| `LogicalAndExpression` | 123 | 99 | [AndAlso](BooleanExpressionTests.cs) |
| `LogicalNotExpression` | 6 | 22 | [LogicalNegation](BooleanExpressionTests.cs) |
| `LogicalOrExpression` | 28 | 29 | [OrElse](BooleanExpressionTests.cs) |
| `MemberBindingExpression` | 74 | 67 | [FieldEmpty](Combinations/EventAccessTests.cs) |
| `MethodDeclaration` | 5947 | 3164 | [NamedReordering](ArgumentTests.cs) |
| `ModuloAssignmentExpression` | 36 | 4 | [DivisionAndRemainder](AssignmentTests.cs) |
| `ModuloExpression` | 107 | 19 | [MixedPrecedence](BooleanExpressionTests.cs) |
| `MultiplyAssignmentExpression` | 190 | 6 | [CompoundArrayIndex](AssignmentTests.cs) |
| `MultiplyExpression` | 4434 | 165 | [NamedReordering](ArgumentTests.cs) |
| `NamespaceDeclaration` | 2 | 234 | [Block](Combinations/CompilationUnitTests.cs) |
| `NotEqualsExpression` | 143 | 41 | [AndAlso](BooleanExpressionTests.cs) |
| `NotPattern` | 26 | 27 | [NotConditional](Combinations/PatternBranchTests.cs) |
| `NullLiteralExpression` | 605 | 219 | [LocalCoalesce](Combinations/AsyncClosureTests.cs) |
| `NullableType` | 435 | 326 | [LocalCoalesce](Combinations/AsyncClosureTests.cs) |
| `NumericLiteralExpression` | 5787 | 1933 | [NamedReordering](ArgumentTests.cs) |
| `ObjectCreationExpression` | 1750 | 755 | [ReceiverBeforeArgument](ArgumentTests.cs) |
| `ObjectInitializerExpression` | 856 | 217 | [IndexInitializer](CollectionExpressionTests.cs) |
| `OmittedArraySizeExpression` | 1322 | 372 | [ExpandedParams](ArgumentTests.cs) |
| `OperatorDeclaration` | 223 | 44 | [AddBinary](Combinations/OperatorClassTests.cs) |
| `OrAssignmentExpression` | 32 | 6 | [BitwiseAssignments](AssignmentTests.cs) |
| `OrPattern` | 62 | 10 | [UnionConditional](Combinations/PatternBranchTests.cs) |
| `OrderByClause` | 70 | 2 | [ArrayOrder](Combinations/QueryEnumerationTests.cs) |
| `ParenthesizedExpression` | 2364 | 115 | [LogicalNegation](BooleanExpressionTests.cs) |
| `ParenthesizedLambdaExpression` | 139 | 88 | [ArrayLambda](Combinations/ConditionalElementTests.cs) |
| `ParenthesizedPattern` | 13 | 2 | [NotConditional](Combinations/PatternBranchTests.cs) |
| `ParenthesizedVariableDesignation` | 74 | 76 | [DeconstructSkipOdd](Combinations/LoopCatchTests.cs) |
| `PointerIndirectionExpression` | 110 | 1 | [SbyteOffset](Combinations/FixedPointerTests.cs) |
| `PointerType` | 176 | 7 | [SbyteOffset](Combinations/FixedPointerTests.cs) |
| `PostDecrementExpression` | 332 | 18 | [PostfixDecrement](AssignmentTests.cs) |
| `PostIncrementExpression` | 2082 | 184 | [NamedReordering](ArgumentTests.cs) |
| `PreDecrementExpression` | 223 | 8 | [PrefixDecrement](AssignmentTests.cs) |
| `PreIncrementExpression` | 555 | 28 | [ArgumentOrder](ArgumentTests.cs) |
| `PredefinedType` | 5947 | 3258 | [NamedReordering](ArgumentTests.cs) |
| `PropertyDeclaration` | 611 | 471 | [NestedInitializer](CollectionExpressionTests.cs) |
| `QualifiedName` | 78 | 909 | [FileScoped](Combinations/CompilationUnitTests.cs) |
| `QueryExpression` | 307 | 12 | [ArrayWhere](Combinations/QueryEnumerationTests.cs) |
| `RangeExpression` | 245 | 35 | [ClosedStartRange](ArrayTests.cs) |
| `RecordDeclaration` | 77 | 180 | [PositionalConditional](Combinations/PatternBranchTests.cs) |
| `RecordStructDeclaration` | 141 | 6 | [AddBinary](Combinations/OperatorRecordTests.cs) |
| `RecursivePattern` | 105 | 93 | [TextConditional](Combinations/PatternBranchTests.cs) |
| `RefExpression` | 186 | 16 | [RefConditional](BranchTests.cs) |
| `RefType` | 220 | 17 | [RefConditional](BranchTests.cs) |
| `RelationalPattern` | 224 | 100 | [LocalPattern](Combinations/AsyncClosureTests.cs) |
| `ReturnStatement` | 5817 | 756 | [ExplicitParamsArray](ArgumentTests.cs) |
| `RightShiftAssignmentExpression` | 25 | 5 | [LocalSigned](Combinations/BitwiseWriteTests.cs) |
| `RightShiftExpression` | 72 | 6 | [SByteRight](Combinations/BinaryArithmeticTests.cs) |
| `SelectClause` | 307 | 12 | [ArrayWhere](Combinations/QueryEnumerationTests.cs) |
| `SimpleAssignmentExpression` | 3198 | 688 | [CovariantStore](ArrayTests.cs) |
| `SimpleLambdaExpression` | 300 | 66 | [AsyncLambda](AsyncTests.cs) |
| `SimpleMemberAccessExpression` | 2657 | 1528 | [ExpandedParams](ArgumentTests.cs) |
| `SingleVariableDesignation` | 166 | 239 | [ArrayPattern](Combinations/ConditionalElementTests.cs) |
| `SizeOfExpression` | 24 | 2 | [FunctionPointerSize](Combinations/DeclarationFormsTests.cs) |
| `SlicePattern` | 50 | 50 | [SliceConditional](Combinations/PatternBranchTests.cs) |
| `SpreadElement` | 56 | 4 | [ArraySpread](CollectionExpressionTests.cs) |
| `StackAllocArrayCreationExpression` | 301 | 0 | [SpanWrite](Combinations/AliasingTests.cs) |
| `StringLiteralExpression` | 333 | 1050 | [CovariantStore](ArrayTests.cs) |
| `StructConstraint` | 16 | 6 | [StructCall](Combinations/TypeConstraintTests.cs) |
| `StructDeclaration` | 316 | 88 | [StructArrayWrite](Combinations/AliasingTests.cs) |
| `SubtractAssignmentExpression` | 537 | 43 | [LoopAll](Combinations/AsyncEnumerationTests.cs) |
| `SubtractExpression` | 1073 | 40 | [PostfixDecrement](AssignmentTests.cs) |
| `SuppressNullableWarningExpression` | 6 | 34 | [NullForgiving](Combinations/DeclarationFormsTests.cs) |
| `SwitchExpression` | 192 | 116 | [LocalSwitch](Combinations/AsyncClosureTests.cs) |
| `SwitchStatement` | 188 | 88 | [SwitchAll](Combinations/AsyncEnumerationTests.cs) |
| `ThisExpression` | 47 | 56 | [AccessorCopy](Combinations/ReceiverDispatchTests.cs) |
| `ThrowExpression` | 9 | 13 | [ArrayThrow](Combinations/ConditionalElementTests.cs) |
| `ThrowStatement` | 91 | 59 | [AwaitInCatch](AsyncTests.cs) |
| `TrueLiteralExpression` | 16 | 136 | [LiftedBooleanAnd](NullableTests.cs) |
| `TryStatement` | 1073 | 94 | [BoundsCheck](ArrayTests.cs) |
| `TupleExpression` | 278 | 205 | [TupleSwap](AssignmentTests.cs) |
| `TupleType` | 49 | 116 | [TupleSum](Combinations/LiftedCaptureTests.cs) |
| `TypeConstraint` | 126 | 65 | [UnmanagedConstraint](Combinations/DeclarationFormsTests.cs) |
| `TypeOfExpression` | 9 | 19 | [TypeOf](Combinations/DeclarationFormsTests.cs) |
| `TypePattern` | 24 | 7 | [BoxConditional](Combinations/PatternBranchTests.cs) |
| `UnaryMinusExpression` | 670 | 81 | [BoundsCheck](ArrayTests.cs) |
| `UnaryPlusExpression` | 5 | 5 | [UnaryPlus](Combinations/DeclarationFormsTests.cs) |
| `UncheckedExpression` | 595 | 9 | [SByteAdd](Combinations/BinaryArithmeticTests.cs) |
| `UncheckedStatement` | 13 | 1 | [UncheckedBlock](Combinations/DeclarationFormsTests.cs) |
| `UnionDeclaration` | 13 | 7 | [Union](Combinations/DeclarationFormsTests.cs) |
| `UnsignedRightShiftAssignmentExpression` | 26 | 3 | [ShiftAssignments](AssignmentTests.cs) |
| `UnsignedRightShiftExpression` | 24 | 4 | [SByteLogical](Combinations/BinaryArithmeticTests.cs) |
| `UsingStatement` | 212 | 42 | [AwaitUsing](AsyncTests.cs) |
| `Utf8StringLiteralExpression` | 16 | 1 | [Utf8Literal](StringExpressionTests.cs) |
| `VarPattern` | 54 | 55 | [AscendingGuardedCase](Combinations/LoopCatchTests.cs) |
| `WhereClause` | 111 | 8 | [ArrayWhere](Combinations/QueryEnumerationTests.cs) |
| `WhileStatement` | 69 | 24 | [EmptyBody](Combinations/DeclarationFormsTests.cs) |
| `WithExpression` | 4 | 15 | [AnonymousWith](ObjectCreationTests.cs) |
| `WithInitializerExpression` | 4 | 15 | [AnonymousWith](ObjectCreationTests.cs) |
| `YieldBreakStatement` | 49 | 3 | [BreakAll](Combinations/AsyncEnumerationTests.cs) |
| `YieldReturnStatement` | 323 | 6 | [LoopAll](Combinations/AsyncEnumerationTests.cs) |
