# SharpJs 声明驱动的自举模块与 ILAst 白名单

设计依据为 [GOAL §8](../GOAL.md#8-绑定治理m5) 和 [CIL 优先的翻译管线](CIL-FIRST.md)。本文说明声明方怎样表达这些契约。§10 仅保留阶段实测。

## 声明、索引与消费

无初始化副作用的自举模块以最终导入为根保留函数及常量。只有内部引用的实现留在模块内，互相递归的私有函数不能使已经失去入口的实现存活。运行时依赖由保留的代码决定。含初始化器的模块仍需保留求值顺序。

[JS 原生映射](JAZOR-ECMASCRIPT-REUSE.md#js-原生映射)负责解释 Web 声明。白名单由 `SharpJs.BCL` 的内部声明生成。宿主构造、属性读写、方法调用和参数展开均独立于白名单命中及其优化开关。

[Jazor 的做法](JAZOR-ECMASCRIPT-REUSE.md)将目标成员、实现及导入位置放在生产者一侧。SharpJs 的 [StringModule](../src/SharpJs.BCL/module/StringModule.cs) 给出完整实例。实现使用 C# 编写，宿主原语由 Web 投影表达。

按 CIL 实际引用的成员区分平台入口。例如 `Console.Time` 由 `SharpJs.Web.Global` 的扩展声明提供，`Console.WriteLine` 是 `System.Console` 自身的重载，需由 BCL 声明处理输出语义。参数中的插值由通用 ILAst 转换处理。基础实现可用后仍可逐重载优化，选择依据是语义等价和生成效果。

| 阶段 | 输入与职责 |
| --- | --- |
| 生产模块 | 静态类用 `ESModule` 声明路径，成员可用 `modulePath` 指定。两种路径都要求实现能以空泛型上下文编译。方法用 `Jazor(Op.Import, …)` 声明目标签名，方法名或显式 `value` 给出导出名。多行可共用同一方法。 |
| 构建与加载 | [BindingDeclarationReader](../src/SharpJs.BCL.Generator/BindingDeclarationReader.cs) 核实内部契约的定义，分别生成基础声明和可选优化。对 `Import` 保存实现方法令牌、路径和导出名。按程序集和 MVID 核对内置映像与生成表，身份不一致时报错。 |
| 基础语义 | 按实际定义、闭合签名和派发目标解析。可编译的托管方法、框架方法和被请求的自举方法通过同一验证与结构恢复。宿主表示和 VM 操作由各自声明提供。用户实现的接口槽和原生载体可同时存在。 |
| 可选优化 | 仅在通用变换后的 ILAst 上查询独立索引。按真实调用目标检查排除项和带证据的显式候选，未命中或关闭优化时保留基础实现。可达性和验证使用基础声明，分析器使用单独生成的预检数据。 |
| 输出 | 用所选实现的模块身份、导出名和实际引用生成本地调用或具名导入。共享状态只初始化一次。共享导出的 JSDoc 按降级后的实际声明列出重载和差分用例。根据最终 ESTree 检查导入、再导出和循环。 |

## 契约与验证

选择声明时先检查已有投影，再依次考虑 `Alias` 改名、`Inline` 单表达式、`Import` 自举实现。只有前几种形式无法表达调用点语义时才用 `Compile`。SharpJs 的 `Allowed` 只描述类型投影。声明顺序与编译器查找、分派的顺序相互独立。

`[Jazor(Op.Import, RuntimeOp.DivI4)]` 为 CIL 整数除法指定自举实现。纯操作不参与成员查找。`[Jazor(Op.Import, RuntimeOp.TaskWhenAll, member)]` 还关联完整的 BCL 签名。普通方法只写 `[Jazor(Op.Import, member)]`。模块、导出和方法体来自声明方。生成器允许多个重载共用同一实现，拒绝同一操作绑定到不同方法。关闭可选优化时仍须保留除零、溢出等行为。

- [生成器](../src/SharpJs.BCL.Generator/BindingDeclarationReader.cs)同时记录模块及其显式名称、成员签名和指令操作。`[ESModule]` 决定路径，成员也可单独提供路径。`[ESName]` 与显式导出必须一致。同一类型共用一份静态状态。同一方法的调用、取址与指令操作共用一份导出。
- [连接声明](../src/SharpJs.Compiler/Bindings/BindingScanner.cs)时按生成表核对映像和 MVID。仅有直接 CIL 调用的辅助模块同样进入索引，应用编译只解析本次加载的令牌。降低时发现的新操作使用同一可达性队列。最终由 [ESTree 引用及初始化](../src/SharpJs.Compiler/Emit/Imports/ModulePruning.cs)决定哪些导出与导入必须保留。
- [JazorContract](../src/SharpJs.BCL/Contracts/JazorContract.cs) 仅供编译器内部模块使用。[内部测试](../tests/SharpJs.Compiler.Tests/Infrastructure/ProducerFixture.cs)通过友元访问真实契约。[业务编译](../tests/Infrastructure/ApplicationReferences.cs)的 SharpJs 引用只有 `SharpJs.Web`。自行定义同名特性不能登记或禁用规则。
- 自举方法允许用 `object` 等类型表示目标形参。生成器检查实例接收者、显式参数、附加参数和返回值。构造器的实现直接返回新值。[字段指令](../src/SharpJs.Compiler/Bindings/FieldBindings.Syntax.cs)分别说明接收者、写入值和取址约定。残缺的目标签名在生成时失败。
- `PassSequenceType` 用于创建有唯一闭合 `IEnumerable<T>` 元素的序列。目标构造器取闭合声明类型，工厂取闭合返回类型。验证器追加结果的类型列表和元素装箱信息。引用元素不装箱，值元素使用闭合标记，枚举沿用普通装箱的格式化表。类型列表首项为实际类型，其他项由可达类型测试和数组写入需要的可赋值类型决定。实际存储和版本初始化由创建载体的 C# 实现负责。
- 对返回一维向量 `T[]` 的 `PassSequenceType` 声明，序列的表示已由 `newarr` 定义。末尾的 `string` 是闭合数组标记，供空结果按类型复用。末尾的 `object` 是按长度分配数组的函数。编译器与直接分配共用元素布局、默认值和依赖收集。绑定负责取长度与按值填充，禁止从第一个元素推测类型。空序列、可空元素和协变窗口也遵守同一返回签名。
- `PassArrayElementType` 为可写数组窗口传入首个数组形参的闭合引用元素类型。值数组无需协变检查，传 null。与可写 `ldelema` 共用同一检查。只读窗口可以接受派生类数组。
- `PassResultDefault` 用于需要返回类型默认值的普通 `Import` 方法。实现以 `object` 接收闭合返回类型的默认值，以 `int` 接收该类型是否需要值复制的标志。以 `List<T>.Find` 为例，谓词对结构体的修改不应写入原列表，对引用对象的修改则可见。
- 需要默认比较器的自举实现用 `PassEqualityType` 指定签名中的类型变量。仅计算散列时使用 `PassHashType`，同时需要相等与散列时使用 `PassKeyType`。生成器解析模板中对应的参数或嵌套类型实参位置。可达性据此保留回调，验证器从同一位置取得闭合类型，向实现末尾追加一个类型标记。以 `GroupBy` 为例，只有键选择器返回的 `TKey` 参与分组。普通投影和计数不会要求元素提供相等或散列回调。
- `PassResultType` 用 `typeof` 声明工厂为返回值创建的实际框架类型。用返回签名的实参闭合定义，再核对它到声明返回类型的赋值关系。工厂接收可赋值类型集合，单参数泛型还接收载荷标记。集合的 `Comparer` 属性返回接口，未提供显式实例时与 `EqualityComparer<T>.Default` 共用同一个闭合实例。可空类型与其底层类型只在比较非空值时共用载荷规则。实例方法沿用一般的虚槽与接口分派。
- 保存比较器的自举实现以 `PassComparerSlots` 指定 `IEqualityComparer<T>` 的类型变量。生成器校验唯一的接口形参。可达性和调用验证从同一闭合接口解析 `Equals` 与 `GetHashCode`，实现末尾分别接收这两个槽名。与 `PassEqualityType` 组合时只传相等槽，未生成用户桥的位置传 null。创建序列或当场比较时，可叠加序列信息及同一类型变量的相等或键标记，顺序为序列、比较标记、槽名。虚槽接收者、按值复制和逆变规则与直接接口调用一致。仅保存比较器不会触发键自身的相等或散列回调。
- LINQ 以重载区分省略参数和显式 `null`。`Contains` 的比较器重载用 `PassEqualityType` 与 `PassComparerSlots`，只调相等槽。无比较器参数时可转给源集合，保留该集合的查找规则。`Distinct`、`GroupBy`、`ToDictionary`、`ToHashSet` 的键索引用 `PassKeyType`，有比较器参数的重载再声明槽。延迟查询把推进操作作为方法引用保留，避免一个查询把其他算子的整棵依赖带入最终模块。
- 同时比较比较器本身的实现，例如从已有集合构造 `HashSet<T>`，在 `PassKeyType` 和 `PassComparerSlots` 上叠加 `PassComparerDefault`。末尾再接收默认比较器工厂的闭合类型列表。可达性为比较器实例登记对象相等槽。只有源集合未显式保存比较器且确实要调用对象重写时，才向重写传入默认单例。普通键查找只需要元素的比较槽。
- `PassOutDefault` 指定需要默认值的输出类型变量。生成器核实唯一的按引用形参和实现方对应的 `out`，记录显式形参下标。调用点用同一套默认值计划构造该类型的值。在 `TryGetValue(K, V&)` 中，原实参之后依次传入 `default(V)` 和键类型标记。命中时交付实际值，未命中时写入默认值，均不读取输出槽的旧值。
- 这些附加实参只用于内部 `Import` 方法。序列与返回值约定独立使用，输出默认值可与比较类型组合。生成器校验数量、类型和位置。允许转发到引用数组的查找另标 `ReferenceArrayEquality`，保留数组经 `Array.IndexOf` 调用的 `Equals(object)` 重写。该标志不增加实参。
- `DefaultValueFor` 工厂不能再请求附加实参。普通导入的无参工厂按具体类型提供默认值。开放泛型值类型在按声明顺序逐项接收类型参数的构造器上标记工厂，编译器递归提供每项的闭合默认值。以 `KeyValuePair<K, V>` 为例，字段、局部、数组及未命中的输出值都调用同一个声明，传入 `default(K)` 和 `default(V)`。引用参数保持 null，不能执行引用类型的构造器。运行时操作按自身声明提供默认值，例如空 Span 不需要创建元素。
- `ldftn` 和 `ldvirtftn` 保存闭合方法身份及验证后的调用。静态接口保留约束分派选中的实现，适配保留被适配的原方法。托管方法、内部适配和宿主投影均使用直接调用的选择规则。捕获目标和实际调用分属两个求值时机。即使没有直接调用，委托体所引用的自举实现、默认值工厂、运行时操作与用户虚槽也要进入依赖分析。用 `Enumerable.ToList<int>`、绑定源序列的扩展方法和 `list.Find` 分别核对静态、绑定首参和实例调用，另行验证空目标、重复调用和共享导出的相等性。
- `TargetAssembly` 限定成员规则，`CompilerGenerated` 限定编译器合成的目标。不能把这些条件写到无法按范围检索的类型投影或运行时默认值表上。
- `RawStack` 为需要延迟到接收者解析之后的 `Compile` 调用保留栈表示，例如受约束的 `Object.ToString`。普通自举方法可以接收托管地址。例如 `Monitor.Enter(object, ref bool)` 通过导入实现写回地址。协议分析按实际选中的声明识别锁操作，同名替代方法不能继承该协议。
- `Inline` 的位置参数提供基础表达式。写成 `[Jazor(Op.Inline, member, Optimize = expression, DifferentialCase = test)]` 时只登记可选改写，保留托管调用。`Import` 也可以为自举方法附加 `Optimize`。`Discard` 仅排除优化。`Reject` 独立生效并要求非空 `Note`。生产程序集身份独立于有效行数。空模块或只包含排除项的模块不会成为业务入口。默认值工厂按类型与目标程序集登记，显式拒绝优先于同一成员的工厂实现。
- 实例调用的 `__arg1` 是接收者。省去它需要单独证明，例如闭合的默认比较器只用于紧随其后的相等或散列，且工厂和调用均来自已核实的内置声明。不得把改写套在可能为 null 的参数、用户实现、方法指针或变体接口上。模板中的显式实参须按原序各读取一次，浮点的 NaN 和可空值等不同表示单独验证。
- [浮点位模式](CIL-FIRST.md#浮点位模式的适配边界)展示多条精确声明如何共用自举实现。上层分类、极值和缩放方法保留实际框架 IL。[模块测试](../tests/SharpJs.Compiler.Tests/DeclaredModuleTests.cs)另行验证两个自举类直接调用时的导出名、导入别名和静态状态。
- [整数异常与框架资源](CIL-FIRST.md#整数异常与框架资源)说明如何限定资源访问器的程序集身份，保留原有的溢出和上下界检查。多个重载共用一个实现时，导出注释只记录实际用到的声明。
- [生成绑定骨架](JAZOR-ECMASCRIPT-REUSE.md#生成绑定骨架)提供重载清单和稳定的 C# 标识符。新适配需要差分证据及邻近反例。不能通过添加编译器签名分支来选模块或实现。
- 验证应覆盖更换生产者路径、显式导出名、同名导入、跨模块状态、未请求方法、委托与默认值工厂。关闭优化和开启优化分别对照 CoreCLR，按实际传递依赖统计体积，单独测试 Source Map。

## 需要编译器介入的成员

2026-12-29，`SharpJs.BCL` 有 65 个 `Op.Compile` 签名，归为 4 个操作。完整签名可在下表链接的声明中查看。

| 操作 | 签名数 | 调用点需要补充的语义 |
| --- | ---: | --- |
| [NewException](../src/SharpJs.BCL/module/ExceptionModule.Constructors.cs) | 52 | 根据框架构造器提取继承链、默认消息、消息参数、内部异常和参数名。`newobj` 创建实例，基类构造调用初始化已有实例 |
| [AsyncBuilderStart](../src/SharpJs.BCL/module/TaskModule.cs) | 4 | 从闭合的 `ref TStateMachine` 解析 `IAsyncStateMachine.MoveNext` 并传给启动方法 |
| [AsyncBuilderAwait](../src/SharpJs.BCL/module/TaskModule.cs) | 8 | 为 `AwaitOnCompleted` 与 `AwaitUnsafeOnCompleted` 传入正确的恢复回调，保留显式接口实现和虚分派 |
| [ObjectString](../src/SharpJs.BCL/module/RuntimeModule.TypeSystem.cs) | 1 | 区分非虚基类调用、装箱接收者和 `constrained.` 值类型调用，保留真实重写 |

两组异步调用分别覆盖 `AsyncTaskMethodBuilder`、`AsyncTaskMethodBuilder<TResult>`、`AsyncValueTaskMethodBuilder` 和 `AsyncValueTaskMethodBuilder<TResult>`。

异常构造器覆盖 17 种类型。以下 15 种均有无参、`(string)`、`(string, Exception)` 三种重载。

- `Exception`、`ApplicationException`、`SystemException`、`InvalidOperationException`、`KeyNotFoundException`
- `ArithmeticException`、`DivideByZeroException`、`OverflowException`、`ArrayTypeMismatchException`、`IndexOutOfRangeException`
- `InvalidCastException`、`NullReferenceException`、`ArgumentException`、`ArgumentNullException`、`ArgumentOutOfRangeException`

三种参数异常还各有 `(string, string)`，其中 `ArgumentException` 另有 `(string, string, Exception)`。余下两种是 `NotSupportedException(string)` 和 `PlatformNotSupportedException()`。相同形参类型对应的参数角色可能不同，由[生成器](../src/SharpJs.BCL.Generator/ExceptionConstructors.cs)根据真实声明核对。

运行时的 `Import` 可以提供纯操作、默认值工厂或成员适配。成员还能同时提供协议标识。例如 `JsonSerializer.Serialize<T>` 的可达性分析需发现闭合类型的公开 getter，调用仍按原签名导入。类型与句柄比较用 `Inline` 直接生成严格相等或不相等表达式。

框架辅助方法可以传递已投影为 JS Error 的异常。保留托管的参数检查、异常构造和抛出，`ThrowHelperModule` 只接管依赖 CoreLib 中性资源的读取。`scripts/csharp/sync-resources.cs` 按目标框架的 `System.ExceptionResource` 声明和资源键生成表，核对每项消息。仅实际引用该入口的模块包含消息表。

基元实例的 `Inline` 模板读取接收者的值。直接调用和 `constrained.` 调用按同一核心类型身份匹配，装箱虚调用保留对象分派。以整数无参格式化为例，局部变量应生成 `String(n)`，真实的引用仍要在调用时读取。验证时同时检查表达式、导入和运行结果，避免为一次只读访问生成读写闭包。枚举的底层位宽、标志位和名称表从具体类型提取，在使用它的 JS 模块内共享。

[实现检查](../tests/SharpJs.Compiler.Tests/BootstrapModuleTests.cs)核对需要介入的调用形态、模块归属和方法令牌。[证据检查](../tests/SharpJs.Compiler.Tests/M5BindingAndMsBuildTests.cs)从实际程序集逐条对照操作、签名与差分用例。新增重载时先检查已有规则能否处理，再考虑新增编译逻辑。

## 10. 执行记录

以下为五阶段的本地验收。§10.1–§10.4 在 Windows x64 上执行，§10.5–§10.7 在 Linux x64 上执行，均使用 .NET SDK `11.0.100` 和进程内 LibNode。以下双模式指当时的普通输出与 Source Map。加入独立优化开关后的四组复验见[交接记录](../HANDOFF.md#本轮验证)。

### 10.1 Phase 1 · 统一内部声明（`15a49e3`）

复验暴露四项失败。`Guid.Empty` 取址需要让翻译层接受返回托管引用的自举调用，撤去修复可再次触发 `SJS0010`。其余三项涉及私有入口测试数据和两份完整模块快照。修正后的全量结果见 §10.2。

### 10.2 Phase 2 · 收窄运行时操作

2026-12-27 将 `Index`、`Range` 与 `CancellationTokenRegistration` 的部分成员及默认值构造迁入自举方法。该批仅验证实际调用的重载，不能外推到所有方法。

| 检查 | 结果 |
| --- | --- |
| `dotnet build SharpJs.slnx -c Release` | 0 警告 0 错误 |
| `dotnet test --solution SharpJs.slnx -c Release --no-build` | 4116 通过 / 0 失败 / 0 跳过 |
| `audit-contracts.cs` | `files=348 violations=0` |
| 双模式差分（普通、Source Map） | 各 26 组 3160 步，`status=PASS`（含同构、`.d.ts`、确定性） |
| `inspect-emission.cs` | `modules=96 dispatchers=0 slotDecls=0 maps=94` |
| `check-language.cs` | 287 / 287 |
| IL reader 双 oracle（默认值构造迁移前的构建） | 35 个 DLL、26335 方法、315168 指令、380 异常区域，`problems=0 unverified=0 ilspyProblems=0` |
| 覆盖率双 95% 门禁 | **未通过**：行 95.26%，分支 86.48%（见 10.3） |

未运行：大应用与真实库的多引擎对照、`measure-estree` / `check-ilast` 两轮结构报告、远端 CI、Linux / macOS / ARM。

### 10.3 覆盖率门禁（Windows x64 历史记录）

**Windows x64 的四次检查均未通过。** 同一基线的 Linux 复测和后续阶段数据见 §10.5。

| 代码 | 测试 | 行 | 分支 |
| --- | --- | --- | --- |
| `6a64ff1`（M16） | 4099 / 0 失败 | 95.35% | 86.56% |
| `15a49e3`（Phase 1） | 4094 / 4 失败 | 95.26% | 86.51% |
| Phase 2 工作区 | — | 95.26% | 86.48% |
| Phase 3 切片工作区（§10.4） | 4132 / 0 失败 | 95.28% | 86.39% |

同一基线在 Windows 和 Linux 的结果有差异，原因未确定。平台、提交及覆盖率采集进程分别记录，不能用后续 Linux 结果替代 Windows 复验。

### 10.4 Phase 3 切片一 · 接口调用与混合多态（`482aea3`）

2026-12-27 在同一接口调用点验证用户实现和原生载体。接口路径保留闭合身份与可达虚槽，非泛型游标读取按元素类型装箱。非泛型 `foreach` 的清理和用户异常继承的补充验证见 §10.5。

| 检查 | 结果 |
| --- | --- |
| `dotnet build SharpJs.slnx -c Release` | 0 警告 0 错误 |
| `dotnet test --solution SharpJs.slnx -c Release --no-build`（含 `SHARPJS_VISITS`） | 4147 通过 / 0 失败 / 0 跳过 |
| `audit-contracts.cs` | `files=357 shapeSyntax=4 violations=0` |
| `bcl-interfaces` 差分 | 30 步全部 `status=PASS`（含同构、`.d.ts`、确定性） |
| 双模式差分（普通、Source Map） | 各 27 组 3190 步，`status=PASS` |
| `inspect-emission.cs` | `modules=100 bytes=1475463 dispatchers=0 slotDecls=0 maps=98` |
| `check-language.cs` | 287 / 287 |
| `measure-estree` 两轮 / `check-ilast` | 逐字节一致；`2959 translated bodies, 90/98 node kinds observed`，合入测试访问后 `98/98 valid ILSpy node kinds` |
| IL reader 双 oracle（含新语料 DLL） | 36 个 DLL、26507 方法、317369 指令、389 异常区域，`problems=0 unverified=0 ilspyProblems=0` |
| 覆盖率双 95% 门禁 | **未通过**：行 95.28%，分支 86.39%（4132 项测试） |

未运行：大应用与真实库的多引擎对照、远端 CI、Linux / macOS / ARM。

### 10.5 Phase 3 切片二 · 统一查表、用户异常与枚举清理（基于 `482aea3`）

- [查表器](../src/SharpJs.Compiler/Bindings/WhiteListLookup.cs) 按实际声明解析继承成员。以 `InvalidOperationException` 引用继承的 `Message` 时，绑定来自 `Exception`，用户重写仍可通过虚槽执行。[合成 IL 测试](../tests/SharpJs.Compiler.Tests/WhiteListLookupTests.cs) 同时检查可达性、生成代码和拒绝诊断。当前 CoreLib 的 `Exception.GetType` 隐藏并转发到 `Object.GetType`，因此在 [类型运行时](../src/SharpJs.BCL/module/RuntimeModule.TypeSystem.cs) 单独声明同一操作。
- 用户异常的首层类继承 JS `Error`。只有已登记的直接核心库异常基类可以由构造器 `call` 就地初始化，参数角色取自已有的 `ExceptionConstructor`。保留派生类型、字段、消息、参数名与 `cause`。普通 `newobj` 仍分配新对象。接口与框架虚方法共用 `DispatchSlot`、`DispatchBridge` 和 `DispatchWithFallback`。
- [资源恢复](../src/SharpJs.Compiler/Ir/Decompiler/ILAstResources.cs) 支持非泛型 `foreach` 的单次 `isinst IDisposable`。获取时保存接收者，退出时只对通过测试的对象调用清理。用户实现走接口槽，原生游标转发至迭代器的 `return()`。多重测试、强转和不安全的按值清理仍不做这一变换。[Node 测试](../tests/SharpJs.Compiler.Tests/NativeExceptionTests.cs) 核对提前返回只清理一次，且清理抛出的异常保持身份。

**验证（2026-12-27，Linux x64，.NET SDK `11.0.100`、LibNode `26.3.28`）**

按 [CI](../.github/workflows/ci.yml) 的 Release 命令执行，差分、访问记录和结构报告输出到临时目录。

| 检查 | 结果 |
| --- | --- |
| 构建、`audit-contracts.cs` | 0 警告、0 错误；`files=356 shapeSyntax=4 violations=0` |
| `dotnet test --solution SharpJs.slnx -c Release --no-build` | 4166 通过，0 失败，0 跳过（Compiler 4151，Analyzer 15） |
| 普通与 Source Map 差分 | 各 27 组 3201 步，含接口 35 步、异常 77 步。CoreCLR、LibNode、模块图、声明与确定性全部通过 |
| `inspect-emission.cs` | `modules=100 bytes=1509485 dispatchers=0 slotDecls=0 maps=98` |
| `measure-estree.cs` 两轮、`cmp`、`check-ilast.cs` | 逐字节一致，3040 个方法体，语料 90/98 种节点，合入测试访问后 98/98 |
| `check-language.cs` | 287/287 |
| 大应用、真实库、`check-engines.cs` | 各 3 轮，LibNode 和独立 Node `26.15.1` 均与 CoreCLR 一致 |
| 语法自检、IL reader 双对照 | 36 个 DLL，26534 个方法，317664 条指令，394 个异常区域，`problems=0 unverified=0 ilspyProblems=0` |
| Compiler 覆盖率 | 4151 项通过，行 18133/18492（98.06%），分支 16436/17239（95.34%），`check-coverage.cs` 通过 |

**基线复测**：同机在独立工作树构建 `6a64ff1`，使用与本轮相同的 [CI 覆盖率命令](../.github/workflows/ci.yml)（`DOTNET_TieredCompilation=0`、`--parallel none`、`Microsoft.Testing.Extensions.CodeCoverage 18.12.0`）。第一次与工作区采集并行，第二次单独运行。两次均为 4099 项通过，行 17730/18365（96.54%），分支 16027/17108（93.68%），未通过分支门禁。没有复现 M16 的历史达标数字，也没有复现 Windows 的 86.56%。差异原因尚未确定，本轮 Linux 结果不能代替 Windows 验收。

本轮未运行 Windows、macOS、ARM、JavaScriptCore、SpiderMonkey 或远端 CI。

### 10.6 Phase 4 · 共享框架白名单与生产端契约（基于 `482aea3`）

[分析器签名器](../src/SharpJs.Analyzer/CilSignature.cs) 区分开放声明和闭合调用。此阶段验证了 Roslyn 预检和 SDK 加载，后续 D6 将实现能力判断留给编译器。现行 IDE 数据只服务于预检。[隔离测试](../tests/SharpJs.Analyzer.Tests/AnalyzerTests.WhiteList.cs)核实同名业务特性不能增删诊断。

**验证（2026-12-27，Linux x64，.NET SDK `11.0.100`、LibNode `26.3.28`）**

| 检查 | 结果 |
| --- | --- |
| `dotnet build SharpJs.slnx -c Release`、`dotnet test --solution SharpJs.slnx -c Release --no-build` | 0 警告、0 错误；4174 项全过（Compiler 4151、Analyzer 23），0 跳过 |
| 对 `tests/corpus/*/*.csproj` 通过 `CustomAfterMicrosoftCommonTargets` 导入 `SharpJs.targets`，设置 `SharpJsEnabled=false`、`WarningsNotAsErrors=SJS0007` | 27 个项目通过，`two-modules` 的两个泛型导出保留 `SJS0007` 警告 |
| [CI](../.github/workflows/ci.yml) 普通和 Source Map 差分、`inspect-emission.cs`、`check-language.cs` | 各 27 组、3201 步，模块图、声明与确定性通过；100 个模块、98 份映射；语言样本 287/287 |
| `dotnet run --file scripts/csharp/audit-contracts.cs -c Release` | 363 个文件，4 处形状语法，0 违规 |
| CI Compiler 覆盖率及 `check-coverage.cs` | 4151 项通过，行 18140/18497（98.07%），分支 16442/17249（95.32%） |

**边界**：分析器只使用随构建生成的索引。IDE 不推断整个 CIL 闭包，也不证明每个开放调用的实际接收者、约束和指令序列符合降级要求。Phase 4 未重跑 IL reader、大应用、真实库；复测见 §10.7。

### 10.7 Phase 5 · 绑定清单与骨架（基于 `482aea3`）

- [成员清单](../src/SharpJs.Compiler/Bindings/BindingManifestGenerator.Members.cs) 按 `InterfaceImpl` 列出接口，用 `MethodImpl` 区分显式接口实现与协变重写。按属性元数据配对访问器，按完整签名去重。普通绑定、框架重写、原始栈操作与显式拒绝复用 `WhiteListLookup`，宿主和内联声明按元数据识别。
- [CLI](../src/SharpJs.Cli/ManifestCommand.cs) 默认只列当前声明。`--include-inherited` 沿 `MethodDispatch.Owner.Hierarchy` 逐层替换基类实参，排除构造器和已重写的槽，保留独立隐藏的声明。[生成与回编译测试](../tests/SharpJs.Compiler.Tests/BindingManifestTests.cs) 另查闭合接口、字段、数组、宿主泛型、参数修饰以及拒绝优先级。
- [C# 投影](../src/SharpJs.Compiler/Bindings/BindingManifestGenerator.ScaffoldTypes.cs) 与规范键分开。保留原语、数组秩、Span、已登记 Web 宿主、引用方向和常见泛型约束；未知具名类型通常降为 `object`，未知 `params` 集合用 `object[]` 占位。用法见[生成绑定骨架](JAZOR-ECMASCRIPT-REUSE.md#生成绑定骨架)。

**验证（2026-12-27，Linux x64，.NET SDK `11.0.100`，LibNode `26.3.28`）**

按 [CI](../.github/workflows/ci.yml) 执行 Release 命令，差分、访问记录和结构报告写入临时目录。

| 检查 | 结果 |
| --- | --- |
| 构建、`audit-contracts.cs`、`sync-bcl.cs --check ../Jazor/src/Jazor.CLR/module` | 0 警告、0 错误；`files=365 shapeSyntax=4 violations=0`；BCL 同步结果一致 |
| Compiler 专项 `--filter-method '*Manifest*'` | 9/9，通过 CLI 重复生成逐文件字节比较 |
| `dotnet test --solution SharpJs.slnx -c Release --no-build` | 4178/4178，Compiler 4155、Analyzer 23，0 跳过 |
| 普通与 Source Map 差分、`inspect-emission.cs` | 各 27 组、3201 步，模块图、声明和确定性通过；100 个模块、98 份映射 |
| `measure-estree.cs` 两轮、`cmp`、`check-ilast.cs` | 逐字节一致，3040 个方法体，语料 90/98 种节点，合入测试访问后 98/98 |
| `check-language.cs`、大应用、真实库、`check-engines.cs` | 287/287；两个比较器各 3 轮，LibNode 和独立 Node `26.15.1` 均与 CoreCLR 一致 |
| 语法自检、IL reader 双对照 | 36 个 DLL、26534 个方法、317664 条指令、394 个异常区域，`problems=0 unverified=0 ilspyProblems=0` |
| Compiler 覆盖率与 `check-coverage.cs` | 4155 项通过，行 18239/18596（98.08%），分支 16597/17399（95.39%） |

**边界**：继承展开止于可解析的基类。字段只列非字面量的读取操作，指针、函数指针和 `TypedReference` 不生成骨架。没有自动复刻任意第三方约束或集合类型。未运行 Windows、macOS、ARM 或远端 CI。
