# C# 语言覆盖语料

[清单](cases.txt)收录 M12 基线、M13 审查与组合、M15 边界、M16 契约及后续回归样本。[输入配置](inputs.json)记录分组数量及每组实际运行的参数。

清单共 412 个独立样本。每个输入直接对照 CoreCLR 与 JS 的结果，并核对重复编译的产物。`long`、`ulong`、`Int128`、`UInt128` 使用 `bigint`，见 [GOAL §4.3](../../../docs/GOAL.md#43-编组表边界默认值o3-已关闭)。

后续回归样本按以下行为组织。

| 样本 | 对照内容 |
| --- | --- |
| [宽整数](arithmetic/WideInteger.cs)、[位宽转换](arithmetic/WideConversions.cs)、[精确整数](arithmetic/ExactInteger.cs) | 定宽整数的转换、回绕和检查溢出，128 位整数与四字 `decimal` 的双向转换，以及显式 `BigInteger` 的默认值、140 位移位、负移位计数、比较、除余、异常与文本 |
| [默认排序](collections/DefaultOrdering.cs)、[整数格式](audit/boundary/IntegerFormats.cs) | 不同整数宽度、可空十进制值的默认比较与自定义比较器，128 位整数的直接格式化与插值 |
| [记录](objects-members/RecordObject.cs)、[装箱分派](objects-members/BoxedDispatch.cs)、[闭合泛型](objects-members/ClosedDispatch.cs) | 重写、委托身份、接收者判空、拆箱和写回时机 |
| [结构体](objects-members/StructStorage.cs)、[内联数组](objects-members/InlineStorage.cs)、[复合默认值](objects-members/AggregateDefaults.cs) | 整值覆盖后已有的地址和 Span、矩形数组、工厂依赖与间接静态初始化 |
| [元组](records-tuples/TupleStorage.cs) | 同一记录结构体按值、装箱或可空存储时的复制差异，以及第八项的嵌套存储 |
| [整数无参格式化](bcl/IntegerText.cs)、[装箱枚举](enums/BoxedEnumText.cs) | 同一数值在不同声明类型下的格式化结果 |
| [整数格式](audit/boundary/IntegerFormats.cs)、[精度](audit/boundary/IntegerPrecision.cs)、[枚举格式](audit/boundary/EnumFormats.cs) | 固定格式与动态格式、接收者读取时机、位宽、舍入、别名、标志组合和非法格式异常 |
| [尾随零](audit/boundary/TrailingBits.cs)、[大小写](audit/boundary/InvariantText.cs)、[JSON 转义](audit/boundary/JsonEscapes.cs) | 零输入、最高位和 Span 切片，单个 Unicode 标量、上下文大小写、代理项、属性名与非有限数 |
| [泛型任务源](audit/boundary/ValueTaskSource.cs)、[无返回值任务源](audit/boundary/VoidValueTaskSource.cs)、[跨模块导出](audit/boundary/ValueTaskExports.cs) | 构造与等待、令牌、调度标志、显式回调、结果消费次数、取消与失败。另由 [SuspensionTests](../../SharpJs.Compiler.Tests/Translation/Methods/SuspensionTests.cs) 直接从 JS 检查 Promise、声明和清理顺序 |
| [值对象投影](records-tuples/ShapeProjection.cs)、[元组回调](records-tuples/TupleCallbacks.cs)、[可空值](nullable/NullableCopies.cs) | `[Shape]` 保留字面量，比较和散列按实际分量调用，写回可空结构体时隔离副本 |
| [默认比较器](objects-members/DefaultComparers.cs)、[字段](objects-members/FieldComparisons.cs)、[闭合类型](generics/ClosedComparers.cs)、[泛型接收者](objects-members/GenericReceivers.cs) | 对象虚槽与强类型相等的区别，字段比较顺序，实参改写接收者时的求值时机 |
| [冲突](collections/CollisionKeys.cs)、[委托键](collections/DelegateKeys.cs)、[分组](collections/GroupedKeys.cs)、[集合](collections/CollectionEquality.cs) | 冲突链、删除和重用、委托身份、键类型与元素类型不同时的比较 |
| [字典](collections/DictionaryDefaults.cs)、[接口](collections/InterfaceCalls.cs) | 未命中的闭合默认值、输出地址与用户接口实现的实参 |
| [值与箱](objects-members/ScalarBoxes.cs)、[Guid](bcl/GuidFormats.cs)、[散列](bcl/ValueHashes.cs) | 箱的真实类型、不同格式的 Guid、数值零和 NaN |
| [任务状态](async-iterators/ValueTaskStates.cs)、[参数](async-iterators/TaskArguments.cs)、[令牌](async-iterators/TokenIdentity.cs)、[回调](async-iterators/TokenCallbacks.cs) | 包装任务的身份、异常参数、取消状态、注销和回调顺序 |
| [完成性](audit/async/CompletedResult.cs)、[续体](audit/async/Continuations.cs)、[重载](audit/async/ContinuationOverloads.cs)、[组合失败](audit/async/WhenAllFailures.cs) | 跨辅助方法的完成事实、前置任务身份、状态筛选、同步完成、失败聚合和取消优先级 |
| [调度](audit/async/DispatchContext.cs)、[逻辑上下文](audit/async/ExecutionFlow.cs)、[回调注册](audit/async/AwaiterFlow.cs)、[一次性源](audit/async/SourceDispatch.cs)、[浏览器投递](audit/async/BrowserDispatcher.cs) | 捕获与恢复、调度选项、回调隔离和结束时的清理。另见[两种异步 CIL 的同源执行](../../SharpJs.Compiler.Tests/Translation/Methods/TaskResultTests.cs)与[独立差分语料](../../corpus/runtime-async/) |
| [延迟执行](async-iterators/IteratorCalls.cs)、[清理](async-iterators/IteratorCleanup.cs) | 枚举时才求值，嵌套作用域中的正常完成、提前退出和异常展开 |
| [表达式树分支](delegates/TreeCondition.cs)、[委托执行](delegates/TreeExecution.cs)、[泛型迭代器](delegates/TreeIterator.cs) | 可空转换、递归临时量、解释偏好求值、捕获读写和跨挂起点的闭合泛型调用 |

以 [cases.txt](cases.txt) 为完整输入清单。每个文件独立编译为一个程序集，驱动检查文件缺失、额外输入和重名。新增用例时按路径序号排序并同步更新清单。

[audit](audit/) 保留 M13 的 96 个审查输入，并按领域增加后续回归。`m13-*` 各目录保存额外的组合和边界用例。[M13LanguageTests](../../SharpJs.Compiler.Tests/Differential/M13LanguageTests.cs) 使用便携 PDB 和 Source Map 运行清单。两种模式共用 [输入配置](inputs.json) 和 [JS 比较入口](compare.mjs)，对照同一顺序下的返回值、任务结果和枚举序列。

## M16 契约样本

[m16-contracts](m16-contracts/) 用与 M15 相同的七个输入检查分隔符和次数、构造器补参、交换别名、泛型数值比较、同名工厂、显式接口与公开 Equals 的分派、委托查找的副作用。普通模式和映射模式均逐项对照 CoreCLR。

## M15 边界样本

用 `dotnet run --file scripts/csharp/check-language.cs -c Release -- --prefix m15- --out artifacts/m15` 复查本组。[共享读取器](../../SharpJs.Compiler.Tests/Infrastructure/LanguageCorpus.cs) 在筛选前检查全量清单与各组数量，按最长前缀分配输入，空前缀接收剩余样本。增删用例时同步修改对应组的 `Count`。默认依次传入 -1、0、3。`audit/`、`m15-` 和 `m16-` 追加 1、2、255、256。

| 目录 | 数量 | 对照内容 |
| --- | ---: | --- |
| [m15-ast](m15-ast/) | 2 | 实参写回、短路调用顺序与整数结果 |
| [m15-async](m15-async/) | 2 | 输入数组被覆盖、取消和故障优先级、以取消异常构造失败任务 |
| [m15-collections](m15-collections/) | 6 | 比较器与选择器重载、分组投影与异常清理、窗口重叠与元素复制 |
| [m15-dispatch](m15-dispatch/) | 2 | 菱形继承的默认接口实现、原语和用户结构体共用泛型数学接口 |
| [m15-numeric](m15-numeric/) | 1 | 有符号 64 位整数转单精度的舍入中点 |
| [m15-text](m15-text/) | 4 | 格式化重载、字面替换、越界参数名与空白集合 |

## M12 基线

原有 111 个独立 C# 样本来自 M11 语言审查的 `data`、`more`、`check` 三组输入。
每个 `.cs` 文件都是可单独编译的完整样本，保留 `[Chunk("probe.js")]`、`Entry`、`Run(int x)` 以及样本内的全部辅助类型，不按片段拆分。
目录名表示语义领域；`scripts/csharp/check-language.cs` 按领域汇总编译通过率、运行或链接失败、静默错译和诊断分类。

执行 `dotnet run --file scripts/csharp/check-language.cs -c Release -- --out artifacts/language` 运行完整清单。脚本逐个编译程序集，按输入配置对照 CoreCLR 与 LibNode 返回值，展开序列并等待任务完成。每个输入独立编译两次并比较全部文件。`results.json` 逐项记录失败阶段和差异。

| 领域 | 样本数 | 原审计分组 |
| --- | ---: | --- |
| `arrays` | 21 | check、data、more |
| `type-tests` | 16 | check |
| `patterns` | 2 | data |
| `records-tuples` | 4 | data |
| `nullable` | 5 | data、more |
| `generics` | 7 | data、more |
| `collections` | 8 | data、more |
| `linq` | 12 | data、more |
| `strings` | 6 | data、more |
| `async-iterators` | 9 | data |
| `exceptions` | 3 | data、more |
| `enums` | 3 | data、more |
| `objects-members` | 9 | data、more |
| `bcl` | 4 | data |
| `arithmetic` | 2 | data、more |

## arrays（21）

| 样本 | 源文件 | 原审计分组 |
| --- | --- | --- |
| `ArrayAs` | [`arrays/ArrayAs.cs`](arrays/ArrayAs.cs) | `check` |
| `ArrayAsIEnumerable` | [`arrays/ArrayAsIEnumerable.cs`](arrays/ArrayAsIEnumerable.cs) | `more` |
| `ArrayCovariance` | [`arrays/ArrayCovariance.cs`](arrays/ArrayCovariance.cs) | `data` |
| `ArraySizes` | [`arrays/ArraySizes.cs`](arrays/ArraySizes.cs) | `more` |
| `ArraySpan` | [`arrays/ArraySpan.cs`](arrays/ArraySpan.cs) | `data` |
| `ArrayTyped` | [`arrays/ArrayTyped.cs`](arrays/ArrayTyped.cs) | `check` |
| `ArraysSort` | [`arrays/ArraysSort.cs`](arrays/ArraysSort.cs) | `more` |
| `Coord` | [`arrays/Coord.cs`](arrays/Coord.cs) | `more` |
| `Covariance` | [`arrays/Covariance.cs`](arrays/Covariance.cs) | `more` |
| `CovariantOK` | [`arrays/CovariantOK.cs`](arrays/CovariantOK.cs) | `more` |
| `IntArrBox` | [`arrays/IntArrBox.cs`](arrays/IntArrBox.cs) | `more` |
| `IsArray` | [`arrays/IsArray.cs`](arrays/IsArray.cs) | `check` |
| `IsObjectArray` | [`arrays/IsObjectArray.cs`](arrays/IsObjectArray.cs) | `check` |
| `IsStringArray` | [`arrays/IsStringArray.cs`](arrays/IsStringArray.cs) | `check` |
| `Jagged` | [`arrays/Jagged.cs`](arrays/Jagged.cs) | `data` |
| `JaggedObject` | [`arrays/JaggedObject.cs`](arrays/JaggedObject.cs) | `more` |
| `NewJagged` | [`arrays/NewJagged.cs`](arrays/NewJagged.cs) | `more` |
| `Rectangular` | [`arrays/Rectangular.cs`](arrays/Rectangular.cs) | `data` |
| `StackallocSpan` | [`arrays/StackallocSpan.cs`](arrays/StackallocSpan.cs) | `data` |
| `StringJagged` | [`arrays/StringJagged.cs`](arrays/StringJagged.cs) | `more` |
| `Utf8` | [`arrays/Utf8.cs`](arrays/Utf8.cs) | `data` |

## type-tests（16）

| 样本 | 源文件 | 原审计分组 |
| --- | --- | --- |
| `IsBasic` | [`type-tests/IsBasic.cs`](type-tests/IsBasic.cs) | `check` |
| `IsBasicInverse` | [`type-tests/IsBasicInverse.cs`](type-tests/IsBasicInverse.cs) | `check` |
| `IsGeneric` | [`type-tests/IsGeneric.cs`](type-tests/IsGeneric.cs) | `check` |
| `IsInterface` | [`type-tests/IsInterface.cs`](type-tests/IsInterface.cs) | `check` |
| `IsNumber` | [`type-tests/IsNumber.cs`](type-tests/IsNumber.cs) | `check` |
| `IsObject` | [`type-tests/IsObject.cs`](type-tests/IsObject.cs) | `check` |
| `IsString` | [`type-tests/IsString.cs`](type-tests/IsString.cs) | `check` |
| `IsStringObject` | [`type-tests/IsStringObject.cs`](type-tests/IsStringObject.cs) | `check` |
| `IsTask` | [`type-tests/IsTask.cs`](type-tests/IsTask.cs) | `check` |
| `IsType` | [`type-tests/IsType.cs`](type-tests/IsType.cs) | `check` |
| `IsTypeBool` | [`type-tests/IsTypeBool.cs`](type-tests/IsTypeBool.cs) | `check` |
| `IsTypeIf` | [`type-tests/IsTypeIf.cs`](type-tests/IsTypeIf.cs) | `check` |
| `IsTypeNot` | [`type-tests/IsTypeNot.cs`](type-tests/IsTypeNot.cs) | `check` |
| `IsTypePattern` | [`type-tests/IsTypePattern.cs`](type-tests/IsTypePattern.cs) | `check` |
| `IsTypeTernary` | [`type-tests/IsTypeTernary.cs`](type-tests/IsTypeTernary.cs) | `check` |
| `NullBool` | [`type-tests/NullBool.cs`](type-tests/NullBool.cs) | `check` |

## patterns（2）

| 样本 | 源文件 | 原审计分组 |
| --- | --- | --- |
| `ListPattern` | [`patterns/ListPattern.cs`](patterns/ListPattern.cs) | `data` |
| `SlicePattern` | [`patterns/SlicePattern.cs`](patterns/SlicePattern.cs) | `data` |

## records-tuples（4）

| 样本 | 源文件 | 原审计分组 |
| --- | --- | --- |
| `RecordClass` | [`records-tuples/RecordClass.cs`](records-tuples/RecordClass.cs) | `data` |
| `RecordStruct` | [`records-tuples/RecordStruct.cs`](records-tuples/RecordStruct.cs) | `data` |
| `RecordWith` | [`records-tuples/RecordWith.cs`](records-tuples/RecordWith.cs) | `data` |
| `Tuple` | [`records-tuples/Tuple.cs`](records-tuples/Tuple.cs) | `data` |

## nullable（5）

| 样本 | 源文件 | 原审计分组 |
| --- | --- | --- |
| `NullBox` | [`nullable/NullBox.cs`](nullable/NullBox.cs) | `data` |
| `NullCompare` | [`nullable/NullCompare.cs`](nullable/NullCompare.cs) | `data` |
| `NullDecimal` | [`nullable/NullDecimal.cs`](nullable/NullDecimal.cs) | `data` |
| `NullLifting` | [`nullable/NullLifting.cs`](nullable/NullLifting.cs) | `data` |
| `NullableStruct` | [`nullable/NullableStruct.cs`](nullable/NullableStruct.cs) | `more` |

## generics（7）

| 样本 | 源文件 | 原审计分组 |
| --- | --- | --- |
| `BoxedInterface` | [`generics/BoxedInterface.cs`](generics/BoxedInterface.cs) | `data` |
| `EqComparer` | [`generics/EqComparer.cs`](generics/EqComparer.cs) | `more` |
| `GenericArray` | [`generics/GenericArray.cs`](generics/GenericArray.cs) | `more` |
| `GenericMath` | [`generics/GenericMath.cs`](generics/GenericMath.cs) | `data` |
| `GenericValue` | [`generics/GenericValue.cs`](generics/GenericValue.cs) | `more` |
| `StaticAbstract` | [`generics/StaticAbstract.cs`](generics/StaticAbstract.cs) | `data` |
| `StaticVirtual` | [`generics/StaticVirtual.cs`](generics/StaticVirtual.cs) | `more` |

## collections（8）

| 样本 | 源文件 | 原审计分组 |
| --- | --- | --- |
| `DictEnum` | [`collections/DictEnum.cs`](collections/DictEnum.cs) | `more` |
| `DictGet` | [`collections/DictGet.cs`](collections/DictGet.cs) | `more` |
| `DictSet` | [`collections/DictSet.cs`](collections/DictSet.cs) | `more` |
| `DictionaryForeach` | [`collections/DictionaryForeach.cs`](collections/DictionaryForeach.cs) | `data` |
| `DictionaryTryGet` | [`collections/DictionaryTryGet.cs`](collections/DictionaryTryGet.cs) | `data` |
| `ListForeach` | [`collections/ListForeach.cs`](collections/ListForeach.cs) | `data` |
| `ListSimple` | [`collections/ListSimple.cs`](collections/ListSimple.cs) | `more` |
| `ListSort` | [`collections/ListSort.cs`](collections/ListSort.cs) | `data` |

## linq（12）

| 样本 | 源文件 | 原审计分组 |
| --- | --- | --- |
| `LINQAnyZero` | [`linq/LINQAnyZero.cs`](linq/LINQAnyZero.cs) | `more` |
| `LINQContains` | [`linq/LINQContains.cs`](linq/LINQContains.cs) | `more` |
| `LINQDistinct` | [`linq/LINQDistinct.cs`](linq/LINQDistinct.cs) | `more` |
| `LINQFirst` | [`linq/LINQFirst.cs`](linq/LINQFirst.cs) | `more` |
| `LINQReverse` | [`linq/LINQReverse.cs`](linq/LINQReverse.cs) | `more` |
| `LINQTake` | [`linq/LINQTake.cs`](linq/LINQTake.cs) | `more` |
| `LINQToList` | [`linq/LINQToList.cs`](linq/LINQToList.cs) | `more` |
| `LinqAny` | [`linq/LinqAny.cs`](linq/LinqAny.cs) | `data` |
| `LinqGroupBy` | [`linq/LinqGroupBy.cs`](linq/LinqGroupBy.cs) | `data` |
| `LinqOrderBy` | [`linq/LinqOrderBy.cs`](linq/LinqOrderBy.cs) | `data` |
| `LinqSelect` | [`linq/LinqSelect.cs`](linq/LinqSelect.cs) | `data` |
| `LinqSum` | [`linq/LinqSum.cs`](linq/LinqSum.cs) | `data` |

## strings（6）

| 样本 | 源文件 | 原审计分组 |
| --- | --- | --- |
| `StringInterpolation` | [`strings/StringInterpolation.cs`](strings/StringInterpolation.cs) | `data` |
| `StringJoin` | [`strings/StringJoin.cs`](strings/StringJoin.cs) | `data` |
| `StringNull` | [`strings/StringNull.cs`](strings/StringNull.cs) | `more` |
| `StringReplace` | [`strings/StringReplace.cs`](strings/StringReplace.cs) | `more` |
| `StringSimple` | [`strings/StringSimple.cs`](strings/StringSimple.cs) | `more` |
| `StringSplit` | [`strings/StringSplit.cs`](strings/StringSplit.cs) | `data` |

## async-iterators（9）

| 样本 | 源文件 | 原审计分组 |
| --- | --- | --- |
| `Cancellation` | [`async-iterators/Cancellation.cs`](async-iterators/Cancellation.cs) | `data` |
| `ConfigureAwait` | [`async-iterators/ConfigureAwait.cs`](async-iterators/ConfigureAwait.cs) | `data` |
| `IteratorExport` | [`async-iterators/IteratorExport.cs`](async-iterators/IteratorExport.cs) | `data` |
| `IteratorPrivate` | [`async-iterators/IteratorPrivate.cs`](async-iterators/IteratorPrivate.cs) | `data` |
| `IteratorText` | [`async-iterators/IteratorText.cs`](async-iterators/IteratorText.cs) | `data` |
| `TaskDelay` | [`async-iterators/TaskDelay.cs`](async-iterators/TaskDelay.cs) | `data` |
| `TaskWhenAll` | [`async-iterators/TaskWhenAll.cs`](async-iterators/TaskWhenAll.cs) | `data` |
| `TaskYield` | [`async-iterators/TaskYield.cs`](async-iterators/TaskYield.cs) | `data` |
| `ValueTask` | [`async-iterators/ValueTask.cs`](async-iterators/ValueTask.cs) | `data` |

## exceptions（3）

| 样本 | 源文件 | 原审计分组 |
| --- | --- | --- |
| `Div` | [`exceptions/Div.cs`](exceptions/Div.cs) | `more` |
| `ExceptionFilter` | [`exceptions/ExceptionFilter.cs`](exceptions/ExceptionFilter.cs) | `data` |
| `Rem` | [`exceptions/Rem.cs`](exceptions/Rem.cs) | `more` |

## enums（3）

| 样本 | 源文件 | 原审计分组 |
| --- | --- | --- |
| `EnumFlags` | [`enums/EnumFlags.cs`](enums/EnumFlags.cs) | `data` |
| `EnumString` | [`enums/EnumString.cs`](enums/EnumString.cs) | `data` |
| `SwitchEnum` | [`enums/SwitchEnum.cs`](enums/SwitchEnum.cs) | `more` |

## objects-members（9）

| 样本 | 源文件 | 原审计分组 |
| --- | --- | --- |
| `Event` | [`objects-members/Event.cs`](objects-members/Event.cs) | `data` |
| `LockClass` | [`objects-members/LockClass.cs`](objects-members/LockClass.cs) | `more` |
| `MonitorProbe` | [`objects-members/MonitorProbe.cs`](objects-members/MonitorProbe.cs) | `data` |
| `ObjectGetType` | [`objects-members/ObjectGetType.cs`](objects-members/ObjectGetType.cs) | `more` |
| `ObjectToString` | [`objects-members/ObjectToString.cs`](objects-members/ObjectToString.cs) | `more` |
| `PlainObject` | [`objects-members/PlainObject.cs`](objects-members/PlainObject.cs) | `more` |
| `StaticInit` | [`objects-members/StaticInit.cs`](objects-members/StaticInit.cs) | `more` |
| `StructPropertyCopy` | [`objects-members/StructPropertyCopy.cs`](objects-members/StructPropertyCopy.cs) | `more` |
| `StructToString` | [`objects-members/StructToString.cs`](objects-members/StructToString.cs) | `more` |

## bcl（4）

| 样本 | 源文件 | 原审计分组 |
| --- | --- | --- |
| `DateTimeProbe` | [`bcl/DateTimeProbe.cs`](bcl/DateTimeProbe.cs) | `data` |
| `GuidProbe` | [`bcl/GuidProbe.cs`](bcl/GuidProbe.cs) | `data` |
| `IntParse` | [`bcl/IntParse.cs`](bcl/IntParse.cs) | `data` |
| `Json` | [`bcl/Json.cs`](bcl/Json.cs) | `data` |

## arithmetic（2）

| 样本 | 源文件 | 原审计分组 |
| --- | --- | --- |
| `Control` | [`arithmetic/Control.cs`](arithmetic/Control.cs) | `data` |
| `UInt` | [`arithmetic/UInt.cs`](arithmetic/UInt.cs) | `more` |
