# SharpJs 评审修复与验证索引

[原报告](sharpjs_audit_report.md)保留提出问题时的文件路径和行号。以下按原编号关联现行实现和可重复运行的回归。设计约束以 [GOAL.md](../GOAL.md) 和 [AGENTS.md](../AGENTS.md) 为准。编译器用例在 [SharpJs.Compiler.Tests](../tests/SharpJs.Compiler.Tests)，分析器用例在 [SharpJs.Analyzer.Tests](../tests/SharpJs.Analyzer.Tests)，语言差分按 [language](../tests/conformance/language) 下的相对路径标注。

## 一、架构与契约

| 报告 | 采用的规则 | 回归入口 |
| --- | --- | --- |
| 1 导出和局部命名 | `JsNameScope` 与 `ModuleNamePlan` 为同一作用域分配稳定的唯一名。最终名直接导出，所有引用与声明共用结果。仅导入方的局部占名引发导入别名。宿主类型引用不产生业务导出。O6 访问器和 O7 具名导出保留 | `Translation/ModuleNamingTests`、`ExternalModuleTests` |
| 2 类型声明 | `DeclarationTypes` 从编组、可空性、形状布局和白名单载体描述推导结构、回调、文本枚举联合、宿主路径和泛型。普通托管对象没有稳定的公开结构时使用 `unknown` | `TranslationBoundaryTests`、`StructBoundaryTests`、`HostAdaptationTests` |
| 3 版本和外部模块 | `AssemblyContract` 检查名称、公钥标记和兼容版本，`LinkedProducer` 按声明身份重连方法。MVID 仍可标识特定二进制。外部模块用 `[Chunk(Import = "...")]` 声明，不开放应用白名单注册 | `ProducerLinkTests`、`MetadataIdentityTests`、`ExternalModuleTests` |
| 4 对象和值边界 | `[Shape]` 和 `IShapeObject` 共用布局和诊断。普通记录保留托管语义。普通结构体在 JS 入口按布局复制和重建，保留嵌套值、引用别名和必要的私有状态 | `ShapeContractTests`、`StructBoundaryTests`、`AnalyzerTests.Shapes` |
| 5 初始化 | 通过最终依赖图和初始化调用链检查读取。测试工具和 SDK 可传入含顶层等待的模块集合。环内 TLA 报 SJS0013，同步风险报 SJS0012。模块初始化在 ESM 求值时进行，内部类型按 CLR 触发点初始化，失败按类型初始化异常传播 | `ArtifactIntegrityTests`、`InitializerProofTests`、模块图和构建集成测试 |
| 6 D6 | `ImportContext` 描述适配所需上下文，`ScalarRewrite` 描述等价变换。生成器验证声明，`VerifiedBindingFacts` 从已绑定的操作数、控制流和结果证明等价性。白名单优化固定在通用变换之后执行。新增重载的声明不改变可达性或禁止项 | `WhitelistOptimizationTests`、`BindingManifestTests`、`VerifiedSemanticsTests`、`BootstrapModuleTests` |
| 7 数组转换 | Web 可变数组和托管向量之间按闭合元素布局复制。托管数值向量恢复 TypedArray，引用数组恢复协变信息。运行时通过独立的弱键表识别对象，不依赖业务字段拼写 | `HostAdaptationTests`、`ManagedIdentityTests`、`StructBoundaryTests` |

## 二、P0

| 编号 | 修复及验证重点 | 回归入口 |
| --- | --- | --- |
| A1 | 公开函数被托管调用时成对执行入站和出站转换，覆盖字符、无符号数以及跨模块调用 | `ScalarBoundaryTests.SharedFieldsMethodsAndDelegateTargetsCrossTheSameBoundary` |
| A2 | 无符号存储和有符号求值栈分开处理。向量、矩形数组、Span、指针和间接读取保留同一位模式 | `ScalarBoundaryTests.UnsignedStorageRestoresSignedStackValuesAtAllReadSites`、`MemoryProtocolTests` |
| A3 | 布尔键在字典、集合与去重时使用一致的值域 | `ScalarBoundaryTests.BooleanKeysNullableFallbackAndNestedHostArgumentsKeepTheirValueDomains` |
| A4 | 可空条件访问仅在空合并实际消费缺失值时允许临时 undefined，最终结果还原为 null。可空布尔值保留逻辑值 | `OptionalAccessTests`、`LiftedExpressionTests`、`ScalarBoundaryTests` |
| A5 | 按目标存储处理经化简的布尔表达式，验证整数局部、参数、装箱及格式化 | `ScalarBoundaryTests`、`SyntheticValueTests` |
| A6 | 宿主实参按声明和装箱类型投影。数组、形状、打包与展开保留求值次序和别名 | `HostAdaptationTests`、`ScalarBoundaryTests` |
| B7 | 隐藏和重写使用各自的声明槽。区分同参数不同返回值及隐藏的 Object 方法 | `DispatchIdentityTests.OverridesAndHidingKeepTheirDeclarationSlots` |
| B8 | 协变的 MethodImpl 与下一层普通 override 沿同一根槽派发，可达集合包含实际目标 | `DispatchIdentityTests` |
| B9 | 传递接口闭包选择最特化的默认实现。静态接口实现按元数据映射，普通同名静态方法不夺取接口槽 | `DispatchIdentityTests` |
| B10 | 约束调用追踪 Nullable 的底层接收者和结构体的接口装箱桥接 | `DispatchIdentityTests.ConstrainedCallsUseBoxedInterfaceBridgesAndTheMostSpecificDefault` |
| B11 | 框架结构体在已证明布局可用时按字段初始化，覆盖默认值、数组和受约束调用 | `FrameworkBodyTests`、`DispatchIdentityTests` |
| B12 | 按字段声明分配实例键并避开 JS 原型协议，保留不同层的私有存储 | `DispatchIdentityTests.InstanceFieldsLeaveJavaScriptPrototypeIntact` |
| B13 | 闭合方法、构造器、类型实参与静态存储保留开放定义和程序集范围。`LoadedAssembly` 按完整结构签名解析外部方法和字段，区分来自两个程序集的同名参数类型。框架类型投影和短别名保留元数 | `DispatchIdentityTests`、`MetadataIdentityTests`、`BootstrapModuleTests` |
| C14 | 枚举比较、转换、形状成员、Nullable 和间接调用按底层存储类型确定栈类型 | `RecoveredTypeTests.ExpressionFieldsAndIndirectEnumCallsReuseVerifiedLayouts` |
| C15 | 可选访问保留非虚调用目标、结构体复制、真实的 null 以及条件求值 | `OptionalAccessTests`、`DispatchIdentityTests` |
| C16 | 字符串约束相等调用在实参求值后检查接收者，空接收者按 CLR 抛出 | `DispatchIdentityTests` |
| C17 | 普通记录由托管管线执行静态初始化。Web 无参选项、字典和回调按显式形状保留键与缺省值 | `ShapeContractTests`、`HostAdaptationTests` |
| C18 | 状态机恢复保留原始站点的窄化、异常区域、过滤器和清理方法身份 | `RecoveredControlFlowTests`、`RecoveredRegionTests`、`SuspendedBoundaryTests` |
| C19 | 有符号和无符号范围在 i4 域分段求交，含跨符号位区间 | `SwitchGuardTests`、`TargetTransformTests`、`RecoveredControlFlowTests` |
| C20 | 委托入口和直接调用复用枚举编组。高位无符号枚举按实际栈位模式查表 | `ScalarBoundaryTests`、`TranslationBoundaryTests` |
| C21 | 泛型指针、动态调用、表达式树和类型化引用复用闭合签名与类型标签，Nullable 转换保留 null | `RecoveredTypeTests`、`MemoryProtocolTests`、`audit/highlevel/UnalignedWindows.cs` |
| D22 | 任务完成记录保存 CLR 结果，Promise 通知与内层任务分离，外层完成不采纳内层的挂起和拒绝 | `SuspendedBoundaryTests.NestedTaskCompletionAndReturnedArrayLayouts`、`ManagedIdentityTests` |
| D23 | 栈和队列有各自的闭合身份，分别按 LIFO 和 FIFO 枚举，底层缓冲区不参与数组类型判断 | `CollectionIdentityTests`、`collections/BufferOrder.cs` |
| D24 | 在 ECMAScript 适配表和 WebIDL 生成器修复 DataView 原生访问器、Promise 接口、迭代器、Intl 缺省值和打包、选项重载位置、TypedArray 与字典守卫、Proxy 回调 | `HostAdaptationTests`、`WebProjectionTests`、`check-web.cs`、`sync-ecmascript.cs --check` |

## 三、P1

| 范围 | 验证方式和边界 |
| --- | --- |
| 分析器 | `AnalyzerTests.Usage`、`AnalyzerTests.Imports`、`AnalyzerTests.Shapes` 及编译器配对案例覆盖可达辅助类、引用传参和返回、宿主继承、外部 ESM、静态成员和属性访问器。同步等待规则区分 Task 与可同步完成的 ValueTask。重名由作用域分配器消解 |
| 字符串与插值 | `strings/TypedInterpolation.cs` 和 `ScalarBoundaryTests` 验证字符、无符号整数、枚举、元组、对齐和数值格式 |
| 数组与装箱 | `ManagedIdentityTests`、`SuspendedBoundaryTests`、`type-tests/FrameworkConversions.cs` 覆盖 Split、WhenAll、框架协变、值类型及泛型接口测试 |
| Index、Range、时间、十进制 | `bcl/IndexRangeValues.cs`、`bcl/DecimalSigns.cs` 和 `ScalarBoundaryTests` 覆盖等值键、文本、负零和日期刻度 |
| 数值 | `audit/numeric/GenericWidths.cs` 和 `ScalarBoundaryTests` 检查无符号到单精度的单次舍入、浮点负零、窄宽度移位与泛型转换 |
| 内存、委托 | `audit/highlevel/UnalignedWindows.cs` 和 `ManagedIdentityTests` 覆盖非对齐访问、固定窗口生命周期及多播调用的逐目标值复制 |
| 动态与序列化 | `RecoveredTypeTests`、`Translation/DynamicUpdateTests`、`Translation/DynamicDispatchTests`、`audit/highlevel/DynamicSlots.cs` 和 `JsonProjectionTests` 覆盖动态构造、声明槽、隐式与显式方法实参、原型同名键、混合宽度运算和容器内 DTO 可达性 |
| 其他边界 | `ArtifactIntegrityTests`、`SuspendedBoundaryTests`、`ScalarBoundaryTests`、`StorageRewriteTests`、`RecoveredControlFlowTests` 与 `Translation/ModuleNamingTests` 覆盖静态初始化、字段和 yield 编组、嵌套区域遍历、字符串分支局部判定和导入占名 |
| 构建与发布 | `ArtifactIntegrityTests`、`SourceMapTests`、`SdkIntegrationTests` 和测试 CLI 检查目标框架和 RID、运行时资产、缓存输入、写入失败回滚、路径冲突、缺参、相对源码位置以及增量构建、发布、清理与失败保留。SDK 在 MSBuild 内直接调用编译器，本地包不含测试 CLI 和绑定骨架工具 |

**与报告预期不同的两项。** .NET 11 的 `byte.CreateTruncating(300.0)` 返回 `255`，浮点输入和整数输入的截断规则不同。HashSet 枚举期间的 Remove 和 Clear 不使已有游标失效，插入新元素会使其失效。以 CoreCLR 可观察行为为准，分别见 `GenericMathPreservesStorageWidthSignedZeroAndSingleRounding` 和 `SetCursorsObserveRemovalAndClearButRejectInsertion`。

## 四、契约治理

- 框架身份来自目标参考包的清单和公钥标记。解析器按引用标记选择映像，同名未签名引用不能借用已缓存的框架映像。不同元数的定义分开登记，默认值工厂、短别名和生成表共用定义名。
- `audit-contracts.cs` 检查编译器对显示文本和签名片段的使用，并覆盖比较、模式和 switch。审计只覆盖所列规则。必要的元数据常量仍由解码方解释，不能由零违规推断所有程序语义正确。
- `ILSpySignature`、`RecoveredStateMachine`、边界编组和白名单事实分别承担类型闭合、原始站点复用、值转换和等价性证明。框架异常参数和反编译器变换的绑定需要单独验证，不能让依赖变化静默关闭语义步骤。
- 元数据附加状态与用户可写键分离。监视器按引用身份使用弱键。类型和实例化的相等性按参数序列比较，并在散列中使用相同字段，见 `ManagedIdentityTests`、`MetadataIdentityTests` 和 `DispatchIdentityTests`。

[工程验收命令](../ROADMAP.md)与[本机实测记录](../HANDOFF.md)分别维护可重复的运行方法和本次运行结果。
