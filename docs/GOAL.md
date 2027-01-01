# SharpJs 设计契约

[SDK](SDK.md) · [已知限制](HANDOFF.md) · [路线图](ROADMAP.md) · [导出](#42-模块导出) · [类型](#43-编组表边界默认值o3-已关闭) · [诊断](#9-sdk-集成与诊断) · [验证](#10-验证体系)

## 0. 摘要

[构建任务](../src/SharpJs.Sdk/CompileModules.cs)把 .NET 11 程序集交给 [SharpJs](../src/SharpJs.Compiler/Compiler.cs)。编译器从 `[Chunk]` 入口出发，沿着[调用关系](../src/SharpJs.Compiler/Reachability/)找到需要的方法，生成 ES2022 模块和类型声明。

![SharpJs 编译流程与规则，从 ILSpy 还原方法、绑定与优化到模块生成和循环依赖检查](assets/architecture.svg)

[ILSpy 结构恢复](../src/SharpJs.Compiler/Ir/Decompiler/ILAstPipeline.cs) · [虚调用](../src/SharpJs.Compiler/Dispatching/MethodDispatch.cs) · [Native 映射](../src/SharpJs.Compiler/Metadata/HostDeclaration.cs) · [白名单优化](../src/SharpJs.Compiler/Ir/ILAst/Transforms/WhitelistOptimization.cs) · [重载分派](../src/SharpJs.Compiler/Emit/Modules/JsEmitter.Overloads.cs)

SharpJs 优先生成简洁、可读的原生 JavaScript。在 C# 和 JS 共同可表示的范围内，当前版本尽量保持 C# 的语义和执行行为。类型映射和精度边界见 §4.3。

## 1. 背景与定位

### 1.1 为什么从 CIL 出发

C# 编译器已把闭包、迭代器和异步方法编进 DLL。SharpJs 可以用同一套规则处理项目源码和只有程序集的依赖。

### 1.2 参考项目

ILSpy 负责还原方法结构，Acornima 用于构造和输出 JavaScript。模块和绑定设计参考了 Jazor。见[第三方许可](#第三方许可)。

## 2. 目标、非目标与延期项

编译从公开入口和初始化开始。相同输入、工具链和选项应生成逐字节一致的文件。需要同步等待的程序可以在[应用 Worker](#661-独立-worker-和共享内存) 中运行。当前不支持动态加载程序集、`Reflection.Emit`、阻塞页面主事件循环或无法验证的裸指针访问。完整反射、动态绑定、任意表达式树执行和原生依赖适配仍待评估（O9、O10）。

## 3. 核心设计决策（ADR）

| 编号 | 决策 | 依据 |
| --- | --- | --- |
| **D1** | 类即模块，路径与实现由声明方决定 | 用户入口与自举模块共用规划和发射。普通内部类型按使用关系确定归属，每个闭合类型的状态只有一份 |
| **D2** | `[JSExport]` 和 `[JSImport]` 不建立 SharpJs 导出或导入 | 用 §4 的模块和宿主契约。分析器对模块中使用 `[JSImport]` 的调用做预检，见 §9 |
| **D3** | 其他特性不自动产生 SharpJs 语义 | 编译器按可达操作检查禁项和实现。入口契约校验及分析器源码预检各有独立范围 |
| **D4** | 输出 ES2022 ESM | 原生模块、BigInt、顶层等待和 `Error.cause` 等能力可直接使用 |
| **D5** | 在两端共同可表示的范围内尽量保持语义和执行行为一致 | 按 §4.3 判断每步运算的表示范围。对固有差异按 §10 分别验证两端结果 |
| **D6** | 基础实现、必要适配和显式禁用独立于白名单优化 | 仅在通用变换后改写已验证的 ILAst 节点。白名单优化是固定编译阶段，按模块逐步扩充声明。逐重载验证等价与收益 |
| **D7** | 封闭世界，内部泛型按闭合实参解析 | 以定义映像、令牌和闭合上下文区分身份及状态。与具体类型无关的公开泛型导出见 §4.2 |
| **D8** | 直接使用 ILSpy 的 `ILFunction` 和 IL 变换恢复方法结构，由 SharpJs 关联验证结果并生成 ESTree（O2 已关闭） | 可达性、绑定和翻译共享成员身份及 IL 位置。输出模块无 ILSpy 运行时依赖 |
| **D9** | 应用入口输出 ES 模块和配套类型声明，依赖按需生成 | 直接 import，无需运行 tsc，保持确定性 |

## 4. 契约规范

### 4.1 特性表与使用范围（O1 已关闭）

业务项目的 SharpJs 编译引用只有 `SharpJs.Web`。分析器和 MSBuild 集成在工具侧运行。编译器和 `SharpJs.BCL` 不进入业务项目的编译引用或部署目录。模块之间的引用由 CIL 调用和字段访问确定。

| 公开特性 | 目标 | 语义 |
| --- | --- | --- |
| `[Chunk]` | 静态类 | 用命名空间和源文件名确定模块路径。需要匹配的 Portable PDB，可嵌入程序集 |
| `[Chunk("path.js")]` | 静态类 | 声明模块并指定输出路径。类决定导出面、私有状态和初始化 |
| `[Chunk(Import = "package")]` | 静态类 | 声明外部 ESM 的静态 extern 方法与只读属性。文件相对输出根，包由宿主解析，详见 §7.3 |
| `[Snippet("template")]` | `extern` 方法、构造函数、访问器 | 声明单个 JS 表达式。参数占位符从 `__arg1` 开始，实例方法首个参数为接收者。不能替代已有 C# 实现 |
| `[Wire("name")]` | 类、结构体、接口、枚举、方法、字段、属性、参数 | 指定模块成员的首选拼写、对象键或宿主名称。模块属性的访问器命名见 §4.2。枚举项可保留空字符串 |
| `[String]` | 枚举 | 按声明将枚举值投影为文本。`[Wire]` 只指定拼写 |
| `[Shape]` | 普通类 | 显式声明 JS 值对象，与实现 `IShapeObject` 效果相同 |
| `[Spread]` | 值对象的属性 | 将属性值的可枚举自有属性展开到外层对象，按构造写入顺序处理同名键 |
| `[Realm]` | 宿主类、结构体或接口 | 确定原生作用域和 JS 名称路径的起点 |
| `[Pack]` | 宿主方法的末尾 `params` 数组参数 | 将数组作为一个实参传入，例如 `Promise.all(items)` |

`[Realm]` 和 `[Pack]` 只在核实过身份和版本的 `SharpJs.Web` 中生效。普通类也可实现 `IShapeObject`。两种值对象声明共用[相同的布局和诊断](../src/SharpJs.Compiler/Ir/Decompiler/ShapeProjection.cs)。普通记录按托管类型处理。内部绑定仅由工具使用，见 §8。

### 4.2 模块导出

下表只适用于用户入口。已核实的内部生产程序集整体排除在入口扫描之外。`Op.Import` 实现按需编译，其公开方法不产生面向用户的类型声明，见 §8.2。

| CIL / 元数据 | ESM 产物 |
| --- | --- |
| `static class`（`abstract + sealed`）+ 特性 | 根据源文件归属或显式路径加入一个 `.js` / `.mjs` |
| `public static` 非泛型方法 | `export function` |
| `public static` 泛型方法 | 登记导出时发 **`SJS0007`** 警告。若方法体与具体类型无关（如 `B.Echo<T>(T x) => x`），则发射一个擦除类型参数的 JS 函数及泛型 `.d.ts`。同模块、跨模块调用和委托引用均使用该导出名。依赖具体 `T` 语义（如 `typeof(T)`、值类型布局、约束虚派发）时在绑定对应站点时报告错误 |
| `private` / `internal static` 方法 | 模块私有函数（可达才编译） |
| `public static` 可写字段 | `export let` + 导出 `__set_<Name>`（仅用于跨模块写，不进 `.d.ts`） |
| `public static readonly` 字段 | `export let`（仅 `.cctor` 内写） |
| `private static` 字段 | 模块级 `let` |
| `public const` / 公开 literal 字段 | `export const`，C# 调用方可内联常量。非公开常量不产生公开导出 |
| `public static` 属性（O6 已关闭） | 使用属性的 `Wire` 或原名导出 `get_<Prop>` / `set_<Prop>`。访问器上单独声明的 `Wire` 覆盖该访问器的完整导出名 |
| `.cctor` | 模块顶层初始化语句（ESM 单次求值，O5 已关闭） |
| 对另一模块类的引用 | `import { … } from "./that.js"` |
| `partial static class` | 一个 TypeDef → 一个模块 |
| `default export`（O7 已关闭） | **不支持**（统一使用具名导出） |

同一程序集、命名空间和源文件里的无参入口共享模块。重载和初始化按声明类型区分。每个作用域独立分配名字，冲突时按声明身份和签名确定唯一名。禁止依赖遍历顺序、绝对路径、元数据令牌或 MVID。定义、引用、导出和类型声明使用同一个名字。仅导入方有局部冲突时才分配别名。

C# 调用直达已选定的实现。JS 入口按映射后的参数类型序列分组。只有多组共用入口时才需要签名字符串。每个实现仍有独立导出。`decimal` 和 `double` 同属 `Number` 组，共存时优先选 `double`。详见[重载测试](../tests/SharpJs.Compiler.Tests/Translation/Modules/ExportOverloadTests.cs)。

### 4.3 编组表（边界默认值，O3 已关闭）

判断两端的值域是否重合，要看输入、影响结果的中间值和输出。当前版本不为抹平基础类型固有的值域、精度或舍入差异增加辅助方法、包装或特殊分派。更严格的模拟留待未来评估。求值顺序、副作用次数和异常传播仍按 §6 验证。

`int` 标量使用 `number`，在需要截断的运算和存储点恢复 32 位语义。`int[]` 使用 `Int32Array`，元素赋值由视图截断。单元素视图是有身份的可变对象，赋值会共享同一个槽，无法提供标量的值语义。

`long`、`ulong`、`Int128` 和 `UInt128` 在运算、存储、委托和 JS 边界使用 `bigint`。CIL 的 i8 栈槽保留有符号位模式，无符号比较、除余、逻辑右移和 `ulong` 导出按无符号解释。受检运算在截断前判断值域。`nint`、`nuint` 使用 `number`，原始内存按 64 位整数布局读写。原生整数的精确范围限于 `-(2^53 - 1)` 至 `2^53 - 1`。

[位宽分析](../src/SharpJs.Compiler/Ir/ILAst/Analysis/IntegerWidth.cs)在高位不影响结果和异常时消去不必要的扩展。例如 `(int)((long)x + (1L << 53))` 只需要低 32 位。[局部变量投影](../src/SharpJs.Compiler/Ir/ILAst/Transforms/IntegerLocals.cs)要求所有读点均可还原，保持初值只在原位置求值一次。取址、可观察高位或受检转换保留原宽度。见[算术用例](../tests/SharpJs.Compiler.Tests/Translation/Expressions/ArithmeticTests.cs)和[掩码用例](../tests/SharpJs.Compiler.Tests/Translation/Expressions/WideBitStorageTests.cs)。

| C# 类型 | 内部表示 | 边界形态 |
| --- | --- | --- |
| `bool` | `boolean` | `boolean` |
| `byte`/`sbyte`/`short`/`ushort`/`int`/`uint` | `number`（i32 语义） | `number` |
| `long`/`ulong` | `bigint`，按 i8 位模式存储 | `bigint`，`ulong` 零扩展 |
| `Int128`/`UInt128` | `bigint`，按各自的 128 位值域计算 | `bigint` |
| `nint`/`nuint` | `number` | `number` |
| `System.Numerics.BigInteger` / `SharpJs.Web.BigInt` | `bigint` | `bigint` |
| `float` | `number` + `Math.fround` | `number` |
| `double` | `number` | `number` |
| `char` | `number`（UTF-16 code unit） | `string`（长度 1，边界 wrapper 转换） |
| `string` | JS `string` | `string` |
| 普通枚举 | CIL 按底层整数类型运算 | 64 位底层类型用 `bigint`，其他用 `number` |
| 带 `[String]` 的枚举 | 从已解析的枚举类型及成员常量恢复文本 | `string`，按成员的 `Wire` 取值，缺省用成员名，保留显式空串 |
| `Task` / `Task<T>` | `Promise` 传递完成通知，托管状态与结果保存在私有记录中 | `Promise`。嵌套任务的托管身份见 §6.6 |
| `ValueTask` / `ValueTask<T>` | 同步结果和任务使用任务表示。自定义 `IValueTaskSource` 保留源、令牌和闭合接口槽，等待时才注册回调 | `Promise`。JS 入口将一次性结果保存一次，托管直调与委托保留源的消费规则 |
| `delegate` | function / 绑定闭包 | function |
| 基元数组 | `long[]` 和 `ulong[]` 分别用 `BigInt64Array` 和 `BigUint64Array`，原生整数用 `Float64Array`，`bool[]` 用 `Array<boolean>`，其余使用对应的 `TypedArray` | 与内部存储一致 |
| 引用数组 | JS `Array` + 协变/边界检查 | `Array` |
| `struct` | 按 §6.2 保持值复制语义 | 普通结构体为 plain object，专用投影按各自契约处理 |
| `decimal` | [冻结的 Array 子类](../src/SharpJs.BCL/module/DecimalModule.Representation.cs)，运算时用 `bigint` 还原系数 | 入站为只读四元组，返回值提供 `toString()` 与 `equals()` |
| `Guid`、`DateTime` | 分别用字符串和 `bigint` 刻度存储，`DateTime.Ticks` 保留全部位 | `string`、`bigint` |
| `List<T>` | 数组缓冲区 | `ReadonlyArray<T>`，元素按实际存储表示 |
| `Stack<T>`、`Queue<T>`、`HashSet<T>` | 带独立身份的集合 | `Iterable<T>`，元素按实际存储表示 |
| `Dictionary<K,V>` | 带键比较规则的集合 | 键值对的可迭代序列 |
| `null` / `void` | `null`（`void` 无值） | `null` / `undefined` |

以 `x = 1` 计算 `(x + offset) - offset`，返回类型与 `offset` 相同。[导出测试](../tests/SharpJs.Compiler.Tests/Translation/Modules/JsTypeMappingTests.cs)还覆盖显式转换回 `int` 的情况，这时 JS 返回 `number`，编译器可消去不影响低 32 位的扩展。

| C# 中的 `offset` | CoreCLR 结果 | JS 结果 | 按原位宽计算的中间值 |
| --- | --- | --- | --- |
| `1L << 53` | `1` | `1n` | `9007199254740993n` |
| `BigInteger.One << 53` | `1` | `1n` | `9007199254740993n` |

[128 位整数转换](../src/SharpJs.BCL/module/Int128Module.Conversions.cs)直接读取 `bigint`。未检查的窄化先截取低位，再转换为目标类型。受检窄化先验证完整整数是否可表示。与 `decimal` 互转时直接使用十进制系数，转为整数时向零截断。见[转换用例](../tests/conformance/language/arithmetic/WideConversions.cs)。

原生整数另有边界。例如在 64 位平台上，`unchecked(nint.MaxValue + 1)` 在 CLR 上回绕为最小值，JS 的 `number` 加法仍得到正数。该差异仅在[对应输入](../tests/corpus/numerics-and-objects/case.txt)单独验收。

`decimal` 的四个元素依次是 `decimal.GetBits` 的 `lo`、`mid`、`hi`、`flags`，均为有符号 32 位整数。前三个字按无符号方式拼出 96 位系数。`flags` 的最高位表示符号，第 16 至 23 位为 0 至 28 的标度，其他位必须为零。`[120, 0, 0, 131072]` 表示 `1.20`。普通输入数组经校验和复制后成为冻结实例，`decimal.GetBits` 返回独立的 `Int32Array`。托管相等按数值比较，标度与负零可通过四个字观察。见[边界用例](../tests/SharpJs.Compiler.Tests/Interop/DecimalBoundaryTests.cs)。

### 4.4 `.d.ts` 生成规则

`.js` 对应 `.d.ts`，`.mjs` 对应 `.d.mts`。声明只描述公开接口。值对象的键、枚举文本、回调和可空性按实际 JS 表示生成。内部辅助函数不进入声明。详见[声明生成器](../src/SharpJs.Compiler/Emit/Output/JsEmitter.Declarations.cs)。

## 5. 编译器架构

### 5.1 管线

以 [Greetings.Create](../tests/corpus/greetings/Greetings.cs) 为例。C# 把字符串拼接编成 `String.Concat(string, string)` 调用。SharpJs 确认重载后，按 [StringModule](../src/SharpJs.BCL/module/StringModule.cs) 的规则把调用改写成加法表达式。

```js
return "Hello, " + (name ?? "");
```

这里保留了 `?? ""`，因为 C# 拼接时把 `null` 当作空字符串。直接用 JavaScript 的 `+` 会得到 `"Hello, null"`。

### 5.2 IL 结构恢复与类型化 IR

ILSpy 还原求值栈与控制流。SharpJs 从可达块读取依赖，按原始 IL 位置关联类型、地址、调用目标和源码位置。保留 ILSpy 警告并继续处理已恢复的方法树。无效节点或缺失实现应明确诊断。

### 5.3 反编译质量目标（M8）

还原条件、循环、异常和资源清理的原有含义。生成的表达式要保持顺序、次数和异常时机。用[结构检查](../scripts/csharp/inspect-emission.cs)和双端执行分别验证。

### 5.4 可达性截断与虚派发（M1/M2）

- **基础闭包。** 按真实定义、闭合实参、可能的接收者和必要适配建立验证范围。仅由适配接管的操作在该边界停止追踪原实现，继续验证适配依赖。不可按优化候选或排除项截断、拒绝或放行。
- **框架方法。** 检查可达的方法体、签名、局部量、字段、初始化和传递依赖。框架检查复用当前方法的 ILSpy 树和闭合签名。内建标记本身不决定能否编译，保留可执行的托管实现，仅对实际依赖 VM 的操作选择必要适配。只有实际使用对象布局时才要求证明布局安全。禁止在 JS 原生载体上直接解读 CLR 私有字段。
- **虚派发与初始化。** 根据已分配类型与可达虚槽共同确定实现，混合接收者逐个解析。内置载体与用户实现共用接口时，只为可能命中用户实现的调用生成槽探测。省去探测仍须保留 `callvirt` 的判空时机。保留必要的类型初始化，执行时机见 §6.3。`constrained.` 与紧随的操作一起解析，包括实例 `callvirt` 和静态接口的 `call`、`ldftn`。调用与取址共用选择结果。
- **发射依赖。** 由改写后的 IR 及初始化、回调、虚槽、委托和导出等存活引用决定。一个调用点被替换不能删除其他引用仍需要的方法。最终模块检查见 §7。

### 5.5 ES2022 特性与运行基线

目标是支持 ES2022 模块的浏览器和 Node.js。外部模块由宿主提供。执行生成的模块无需 .NET 或 ILSpy。`OperatingSystem.IsBrowser()` 查询 SharpJs 的编译目标，直接内联为 `true`。页面、Node.js 和 Worker 使用同一份产物，DOM 等宿主能力须单独检查。

## 6. 语义规范

### 6.1 数值（M2）

按指令区分有符号和无符号、检查溢出和允许回绕的运算。整数除法保留除零与溢出异常。只有能证明中间结果可精确表示时，才可用普通乘法替代 `Math.imul`。宽整数、浮点和十进制的表示见 §4.3。

### 6.2 值类型拷贝与托管指针（`byref`，M1/M2）

传值时复制结构体，传地址时让双方看到同一处存储。整体写入后，先前取得的字段地址和 Span 仍须有效。装箱保留类型身份，拆箱按指令区分取值与取址。数组读写保留范围和协变检查。见[存储样本](../tests/conformance/language/objects-members/StructStorage.cs)。

### 6.3 静态字段与 `.cctor`（O5 已关闭）

导出模块保留 ESM 顶层单次求值。同一文件含多个入口初始化器时，先建立字段默认值和每个类型的一次性入口，再按类型全名序数顺序触发。初始化期间访问另一入口的字段、取得地址或调用方法时先执行目标初始化器。递归进入保留已经写入的值，失败缓存包装异常。内部类型的 `.cctor` 在首次读写静态字段或取地址时触发。未标记 `beforefieldinit` 的类型还在调用静态方法、实例构造器或值类型实例方法时触发。对允许提前初始化且没有静态存储的内部类型，模块求值时执行其初始化代码。每个闭合类型独立保存状态，递归进入可见已经写入的字段。延迟初始化失败包装为 `TypeInitializationException`，保留原始异常，后续访问重抛且不重试。静态构造同步执行。TLA 的循环判定见 §7.4。

同一模块的类声明次序不能决定值字段能否构造。先建立类声明和静态存储的默认值，再执行模块初始化代码。允许提前初始化且仅向自身字段写入独立初值的类型，可在声明时完成赋值。独立初值包括标量常量及不依赖其他布局、构造器无副作用的自身实例。延迟初始化的字段在该类型首次触发时建立默认值。经调用、委托或闭合泛型间接读取的字段与直接读取共用触发规则。

### 6.4 调用、委托与装箱（M2/M4）

- `callvirt` 先计算接收者和显式参数，再按指令判空。接口优先匹配精确的闭合实现。受约束调用与方法取址共用目标解析结果。
- 创建委托时只计算一次接收者。委托相等性取决于类型、调用列表、具体方法与捕获目标。多播调用按顺序传递同一组参数。
- 集合按闭合键类型或显式比较器判断相等并计算散列。[默认排序](../tests/conformance/language/collections/DefaultOrdering.cs)先处理空值，再按底层存储解释枚举和无符号整数，按十进制数值比较 `decimal`。窄整数和字符的 `CompareTo` 保留差值。显式比较器仍调用用户实现。延迟查询在需要时才读上游，提前结束时也要清理。见[语言样本](../tests/conformance/language/)。

### 6.5 异常（M3）

先搜索处理器并执行筛选条件，再从内到外清理。筛选条件抛错按不匹配处理。`rethrow` 保留原异常，`finally` 在正常退出、提前返回和异常退出时都要执行。无法确定保护范围时应报告诊断。

### 6.6 async（M4）

传统状态机和直接异步 CIL（`runtime-async`）共用 ILAst 中的等待操作。异步方法在首次挂起前按原顺序运行。恢复后保留局部值、异常范围和清理顺序。异步迭代提前结束时须等待清理完成。

- 独立导出在可以保留语义时生成原生 `async`。立即等待成功工厂的结果时，可以消去无人观察的任务和等待器。`ConfigureAwait` 的选项仍在结果表达式之后求值，异常仍进入原来的处理器。`Task.Yield()` 必须让出执行权。
- 托管调用者可以立即观察任务状态。运行时用私有完成记录保存结果、失败和取消，Promise 传递完成通知。等待 `Task<Task<T>>` 的外层时直接取得内层任务，保留其身份及未完成状态。`WhenAll` 等待所有输入，失败优先于取消，泛型结果按输入顺序存储。`ContinueWith` 向回调传递已结束的前置任务。
- `Task<T>.Result` 需要证明接收者在所有到达路径上都已完成。分析器和编译器共享[完成性规则](../src/SharpJs.Compiler/Bindings/TaskFacts.cs)，跟踪任务工厂、别名、状态守卫、成功返回的 `await` 和专属续体的首个参数。私有非虚辅助方法的形参取所有可达直接调用的交集。重新赋值、地址逃逸、未知调用方或异常边可能使证明失效。无法证明时报告 `SJS0009`。`Task.Wait` 等阻塞操作始终拒绝。失败或取消任务的 `Result` 抛出 `AggregateException`，`await` 传播原异常。
- `SynchronizationContext` 控制恢复调度。`SharpJs.BrowserSynchronizationContext.Post` 在本事件循环异步投递回调。`ConfigureAwait(false)` 跳过调度上下文捕获，`ExecutionContext` 仍独立传递 `AsyncLocal<T>`。普通任务、续体和上下文不需要 Worker 或 WASM。

#### 6.6.1 独立 Worker 和共享内存

安装 [SharpJs.Threading.Wasm](../src/SharpJs.Threading.Wasm/) 后，`runtime.runMain(url, name, argument)` 在独立 Worker 内加载并执行应用入口。应用可以同步执行 `Thread.Join`、竞争锁和 `Monitor.Wait`。浏览器页面或 Node 主循环异步接收结果，期间继续处理绘制、定时器、线程启动和唤醒。主循环可以无竞争地获取锁、重入或调用 `Join(0)` 轮询。可能阻塞的等待会明确失败。上述安排不改变 `Task.Wait` 限制和 `Task<T>.Result` 的完成性证明。

- **共享存储**由宿主管理。首次发布时检查对象图，为支持的托管字段、数组元素和引用分配共享地址，保留别名和循环引用。各环境使用本地原型和方法访问同一存储。编译器登记闭合类型和回调，私有方法、实例方法和捕获闭包无须额外导出。应用静态字段按模块和闭合类型共享，初始化只执行一次，失败会保留。`[ThreadStatic]`、编译器生成的委托缓存和框架内部状态留在本地。
- **同步原语**由 Rust `no_std` 模块和共享内存提供。ABI 2 管理线程句柄、递归锁、等待队列、原子整数槽和取消唤醒。JS 宿主负责创建、回收 Worker 以及共享字段的原子操作。`ThreadingRuntime.Current` 提供显式数据区和锁令牌。
- **原子访问**使用字段、数组元素或切片的实际存储位置。`uint` 保持 32 位槽的位模式，公开 JS 边界读出无符号数。`long` 和 `ulong` 的共享字段使用独立的 64 位整数槽，数组切片按实际偏移访问同一缓冲区。`Volatile` 直接读写原位置，保留浮点位模式。
- **线程池**在宿主队列中复用 Worker。普通 `QueueUserWorkItem` 捕获执行上下文，`UnsafeQueueUserWorkItem` 跳过捕获。所有工作线程都阻塞且仍有排队工作时，宿主可在容量内增加临时 Worker。普通 `Task` 和续体仍由 Promise 调度。

共享堆有容量限制。工作结束后，宿主可调用 `await runtime.collect()` 回收不可达对象和 Worker 临时数值数组占用的连续空闲区。存活的共享对象可以持有数值数组。宿主拿到的视图还可以派生切片，运行时保留这部分存储直到卸载。再次分配的数值数组从零值开始。任意 JS 函数、宿主资源和未登记的运行时对象无法直接作为共享数据发布。部署方法、使用边界和跨引擎实测见[线程回归](../tests/conformance/threading/README.md)。

只有程序能观察地址相等性或相对偏移时，才为托管字段引用登记位置。跨模块静态字段沿用声明模块和字段名，实例字段沿用取址时的接收者。结构体内部指针在整体写回后继续跟随原位置。`Unsafe.ByteOffset` 只接受可以归属到同一存储的地址，独立 JS 对象之间没有可相减的线性地址。

### 6.7 字符串与数组

字符串按 UTF-16 代码单元索引。`String.Concat` 将空引用当成空串。数组根据元素类型选择存储，复制、装箱与写入检查以实际数组类型为准。

### 6.8 已知偏差登记

见[已知限制](HANDOFF.md)。尚未解决的问题不能作为放宽验证的理由。

## 7. 模块和依赖

模块集合由声明和最终引用决定。用户入口、自举实现及其依赖共用模块规划、名字分配、ESTree 构造和打印。禁止按代码类别预留或生成固定的汇总文件。可定位源文件的内部类按命名空间和源文件组织。多入口共享的闭合类型须有唯一归属，跨模块引用同一声明，保持类型身份和静态初始化次数。不能为共享一个类型而强制执行无关入口。

模块中的局部引用以实际使用的标识符为准。普通属性名与同名导入互不影响，计算属性、对象简写、形参默认值及本地再导出仍可引用该导入。只有应用入口产生类型声明。路径冲突检查须区分入口与内部依赖，不能因假设内部模块也有声明文件而拒绝无冲突的入口。

### 7.1 跨模块引用

从最终 IR 的实际依赖生成具名导入。用声明的路径计算相对地址，优先保留合法的导出名，在使用方按作用域消解重名。可达性负责验证，输出只保留实际需要的链接。优化后仍须保留有可观察副作用的初始化。

内部类的保留依据是最终程序中的实际引用和声明求值行为。没有外部使用者的递归引用不能单独保活一组类。删除声明前须确认其求值不会调用用户代码或抛错。类的静态块、计算属性名、基类和可能抛错的初始值均需保守处理。该规则同样适用于 ILSpy 恢复后不再使用的状态机和动态调用缓存。

### 7.2 字段读写与取址

跨模块 `ldsfld` 读取实时绑定，`stsfld` 调用目标模块导出的 `__set_<Field>`。`ldsflda` 捕获读函数和可写字段的 setter。取址依赖也参与循环检查，setter 不进入类型声明。

### 7.3 运行时导入

显式方法引用和 IL 操作隐含的运行时依赖按实际目标合并。自举模块从声明获取实现及导出，见 §8.2。外部 ESM 由静态类上的 `[Chunk(Import = "...")]` 声明，不能同时指定输出路径。声明可以在独立引用的 DLL 中。模块中只允许静态 `extern` 方法和只读属性，不能有托管方法体、字段、类型初始化器、引用参数、引用返回值或 `[Snippet]`。成员沿用声明名或 `[Wire]` 给出的 JS 名称，默认导入写作 `[Wire("default")]`。这些声明不进入 BCL 白名单，也不会产生本地模块文件。

包说明符原样交给宿主。以 `./` 开头的文件路径相对输出根解析，按消费方文件所在目录转换为 ESM 路径并编码文件名。拒绝绝对路径、路径穿越和与生成文件的冲突。只发射实际使用的导入，遇到本地名称冲突时仅修改本地绑定。包及文件由应用部署。

### 7.4 循环初始化

从最终 ESTree 读取本地产物之间的静态导入、具名及星号再导出。动态 `import()` 与外部包的内部依赖不在这张图中。

- **顶层等待（TLA）。** 为避免异步初始化死锁，SharpJs 保守拒绝含 TLA 的循环强连通分量，包括自环。报告 `SJS0013`，不产生本次编译产物。模块仅依赖某个环且自身未入环时允许 TLA。编程 API 的 `topLevelAwaitModules` 和 MSBuild 的 `SharpJsTopLevelAwait` 项传入相同的待检查模块集合。标记的模块在顶层发射 `await Promise.resolve()`，以异步方式完成模块求值。未知的业务模块路径触发 `SJS0001`。
- **同步初始化。** 同步环本身允许存在。顶层初始化若提前读取环内尚未初始化的 `export let`，会触发暂时性死区（TDZ）。沿初始值表达式与静态构造器的已知调用边追踪间接读取，检测到此类风险时报告 `SJS0012`。外部模块和无法静态确定目标的回调仍需运行验证。

## 8. 绑定规则（M5）

### 8.1 选择实现（D6）

优先用通用规则编译可用的方法体。宿主调用、运行时操作和显式限制由所属模块声明。白名单优化在通用变换之后、生成 ESTree 之前运行。只有验证过的操作才能改写，缺少候选时保留原实现。

### 8.2 声明与证据

在[所属模块](../src/SharpJs.BCL/module/)用完整签名指定重载。应用不能注册规则。每条放宽限制的绑定都要有逐 API 差分用例。

[生成器](../src/SharpJs.BCL.Generator/BindingDeclarationReader.cs)分别生成基础声明、优化索引和分析器预检数据。依赖分析和验证使用基础声明。只有 [ILAst 优化阶段](../src/SharpJs.Compiler/Ir/ILAst/Transforms/WhitelistOptimization.cs)读取优化索引。最终保留哪些导入，取决于生成的代码和初始化顺序。

| 需要做什么 | 使用哪条规则 |
| --- | --- |
| 调用原生函数，或用一个表达式完成操作 | `Op.Alias` 或 `Op.Inline`。保留参数的求值次数、顺序和异常。 |
| 共享状态或调用已有实现 | `Op.Import`。由声明提供模块、导出名和实现。 |
| 需要调用处的实际类型或地址 | 先查[已有参数约定](../src/SharpJs.BCL/Contracts/)。确需编译器处理时使用 `Op.Compile`，写明原因。 |
| 排除某个改写 | `Op.Discard`。原有实现仍然可用。 |
| 明确禁止一个操作 | `Op.Reject`。必须指定目标并填写非空的 `Note`，否则生成器报 `SJS0017`。 |

### 生成绑定骨架

先构建 Release 版本，再从仓库根目录运行。泛型类型使用 CLR 元数据名。

```sh
dotnet run --project scripts/SharpJs.Manifest -c Release --no-build -- 'System.Collections.Generic.List`1' --include-inherited --out artifacts/manifest
```

在输出目录的 `doc/` 查看签名，在 `module/` 选择确实需要的声明。省略 `--include-inherited` 时只列当前类型的成员。继承来的成员由声明它的基类负责。`Op.Discard` 占位行一旦加入生产模块就会排除对应优化。

### 同步 Jazor

在仓库根目录检查两个工作区的差异。确认上游版本、签名和行为后，才把 `--check` 改为 `--write`。

```bash
dotnet scripts/csharp/sync-ecmascript.cs --check ../Jazor/src/ECMAScript/internal
dotnet scripts/csharp/sync-bcl.cs --check ../Jazor/src/Jazor.CLR/module
```

## 9. SDK 集成与诊断

[SDK 指南](SDK.md)给出构建设置。编译失败会保留上次成功的输出，请以本次构建结果决定是否部署。

| 诊断码 | 级别 | 触发条件 |
| --- | --- | --- |
| `SJS0001` | Error | 无法确定 `[Chunk]` 源文件、相对路径无效或占用编译器保留产物 |
| `SJS0002` | Error | 标注 `[Chunk]` 的类型不是静态类（`abstract + sealed`） |
| `SJS0003` | Error | 规范化后的模块、声明文件或所需目录存在输出冲突 |
| `SJS0004` | Error | IL 方法体或签名无法解码，或存在无法解析的控制流目标或表达式 |
| `SJS0005` | Error | 输入程序集中未发现任何 `[Chunk]` 模块类 |
| `SJS0006` | Warning | 目标特性（如 `[Chunk]`）参数 blob 无法完整解码 |
| `SJS0007` | Warning | 公开泛型导出共享一个擦除类型参数的 JS 函数，方法体须与具体类型无关 |
| `SJS0008` | 已退役 | 名称冲突通过稳定唯一名解决，保留编号供历史记录追溯 |
| `SJS0009` | Error | 编译器检查可达的 `Reject`、缺少实现的外部调用和缺少必要适配的操作。分析器预检显式禁项、继承原生载体、同步等待与 `[JSImport]` 等可确认的限制。两端都拒绝无法证明已完成的 `Task<T>.Result`，见 §6.6 |
| `SJS0010` | Error | 不支持的 IL 指令、异常区域或无法安全恢复与转换的方法结构 |
| `SJS0011` | Error | 导出的泛型方法依赖具体 `T` 语义，无法按类型擦除导出 |
| `SJS0012` | Warning | 同步循环中模块顶层 `.cctor` 读取对方可变导出字段，存在 TDZ 风险 |
| `SJS0013` | Error | TLA 模块进入依赖循环，拒绝发射可能死锁的产物（§7.4、§10.4） |
| `SJS0014` | Error | 无效契约参数、非法模块标识符或值对象布局与托管操作冲突。枚举项 `[Wire("")]` 保留空串语义 |
| `SJS0015` | Error | 内联表达式语法错误、占位符越界，或在同步表达式中使用顶层 `await` |
| `SJS0016` | Warning | 开启源码映射后读取调试符号时遇到格式或 I/O 错误。保留可用 IL 诊断，缺失或身份不匹配的 PDB 不提供源码位置 |
| `SJS0017` | Error | 内部白名单生成器拒绝目标缺失或 `Note` 为空的 `Op.Reject` 声明 |

- 编译器覆盖 `SJS0001`–`SJS0016` 中的有效诊断。`SJS0008` 已退役。分析器预检 `SJS0001`–`SJS0003`、`SJS0007`、`SJS0009`、`SJS0014`–`SJS0015`。
- **D6 诊断边界**。优化缺行和 `Discard` 均不触发 `SJS0009`。分析器只预检能独立确认的 `Reject` 和契约或语义违规，将依赖实现 IL 和可达闭包的判断留给编译器。编译器须定位实际失败的成员和调用点，说明具体限制或缺失的必要适配，保留 IL 验证和不支持指令的原诊断。

## 10. 验证体系

先用一份最小输入复现，再加一个结果应当不同的相邻用例。完整命令见[复验说明](ROADMAP.md#复现与验证命令)。

### 10.1 行为差分

**二方差分**。在 CoreCLR 和 SharpJs（进程内 `LibNode 26.3.28` / Node.js `26.15.0` 执行 ESM）上运行同一 C# 语料，逐条比对返回值和输出。默认要求两端完全一致。对 §4.3 已知的原生整数值域差异，场景须注明具体输入、两端独立预期和原因，分别严格核对，禁止全局容差。见[差分步骤](../tests/differential/README.md)和[语言用例清单](../tests/conformance/language/cases.txt)。当前以中性资源和固定数字格式为基线。CoreCLR 参考执行期间将 `CurrentCulture` 和 `CurrentUICulture` 设为 `InvariantCulture`，结束后恢复。[差分运行器](../tests/differential/README.md)按类型比较未捕获异常。需要核对消息时，由场景捕获指定异常并返回 `Message`，再逐字比较。布尔观察值在格式化前必须通过 JS 类型检查。格式化错误独立报告，不能冒充被测方法的异常。

宿主投影按公开契约验证实际 JS 参数、返回值与声明。例如带 `[String]` 的枚举应检查宿主收到的文本、大小写和空串。只比较 CoreCLR 默认序列化得到的数字会漏掉错误。分别统计编译受阻、编译器异常、运行失败、行为差异和已验证通过。仅生成文件不足以证明可执行。

### 10.2 CIL 读取与验证

M0 的读取检查从[独立对照程序](../tests/conformance/il-reader/README.md)开始。

用 `ildasm` 独立核对原始指令、操作数、偏移和异常区域。将站点重新编码后与原始字节比对。用 ILSpy 的 `SkipOperand` 和 `ILStructure` 检查边界与异常结构，记录共用解码实现的范围。对 ILSpy 带警告恢复的树，核对警告、产物和各条路径的执行结果。用不可解码输入检查诊断位置及无产物。对 CoreCLR 可执行的程序做双向差分。

### 10.3 模块与公开接口

[差分运行器](../tests/differential/Differential/SharpJsLeg.cs)从打印后的全部本地模块重建静态导入和再导出边，与 `ModuleDependencies` 核对。随后排除 `GeneratedModules`，仅比较业务模块之间的静态导入与 `Reachability.Edges`，并按 §4.4 核对入口的配套声明。

### 10.4 失败与 CI 断言

编译错误须能定位根因，失败的编译结果不携带部分产物。构建宿主保留上次成功发布，见 §9。CI 对含 TLA 的循环执行 §7.4，对每条放宽支持范围的绑定执行 §8.2 的逐 API 差分检查。

### 10.5 确定性与发射

固定输入、工具链和选项，独立编译两次，逐文件比较路径及字节。所有生成的 JS 语法经 Acornima ESTree 统一打印。内联声明按表达式解析和校验。`Op.Import` 的实现和 VM 模块的托管方法体经统一管线编译，依赖由实际引用推导。禁止用字符串拼接生成 JS 语法、用正则解释 JS，或从绑定表注入整段模块。

### D6 白名单优化验收

白名单优化是编译器的固定阶段，所有入口共用。通过在 `SharpJs.BCL/module` 中逐步增加有差分证据的声明，改善生成代码的性能和可读性。已有运算覆盖新重载时，只需在所属模块登记签名和运算，补充测试并重新生成白名单。检查 `CompilationResult.MethodTranslations` 中每个方法的 `Decisions`，以 `ILAst whitelist:` 开头的记录给出实际命中的完整签名。

固定实现程序集、必要适配和语义限制，核对改写前的 ILAst 与分析入口的可达闭包。验证目标重载实际命中、相邻重载保持原有语义、显式禁项和无可用实现的调用仍能准确诊断。将结果与 CoreCLR 对照，检查重编译确定性、模块依赖、类型声明和源码映射。对新增声明比较变更前后的 JS 结构、含传递依赖的产物体积或实测性能。

### 10.6 至 10.16 专项检查

| 章节 | 检查内容 | 实现与测试 |
| --- | --- | --- |
| 10.6 · M6 | 自带模块按需生成 | [模块测试](../tests/SharpJs.Compiler.Tests/Modules/BootstrapModuleTests.cs) |
| 10.7 · M7 | 编译器行、分支覆盖率分别达到 95% | [覆盖率检查](../scripts/csharp/check-coverage.cs) |
| 10.8 · M8 | C# 输入与 JS 结构 | [翻译测试](../tests/SharpJs.Compiler.Tests/Translation/) |
| 10.9 · M9 | ILSpy 节点和变换 | [节点与变换测试](../tests/SharpJs.Compiler.Tests/ILAst/ILAstNodeMatrixTests.cs) |
| 10.10 · M10 | 条件、循环和资源释放 | [结构测试](../tests/SharpJs.Compiler.Tests/ILAst/ControlFlow/StructuredFlowTests.cs) |
| 10.11 · M11 | 方法分派、挂起和清理 | [状态机测试](../tests/SharpJs.Compiler.Tests/ILAst/Recovery/StateMachineAdoptionTests.cs) |
| 10.12 · M12 | 独立语言样本和实际访问的节点 | [语言测试](../tests/conformance/language/) · [节点检查](../scripts/csharp/check-ilast.cs) |
| 10.13 · M13 | 多种语言特性组合、第三方库 | [组合样本](../tests/conformance/language/audit/) · [第三方库](../tests/conformance/real-library/) |
| 10.14 · M14 | 共享类型、调用目标和方法信息 | [编译阶段](../src/SharpJs.Compiler/Ir/ILAst/README.md) |
| 10.15 · M15 | 固定输入、预热和轮次，比较耗时、分配和输出大小 | [编译测量](../scripts/csharp/measure-compiler.cs) |
| 10.16 · M16 | 重载按身份和完整签名解析，禁止按显示文本猜测 | [契约检查](../scripts/csharp/audit-contracts.cs) |

## 11. 开放项状态

O1–O8 的设计选择已确定，具体支持范围和缺口见[已知限制](HANDOFF.md)。O9、O10 见 §2。

| 编号 | 结论 |
| --- | --- |
| O1 | 已关闭。托管模块依赖来自类型化引用，见 §4.1、§7 |
| O2 | 已关闭。ILSpy 提供 ILAst 与 IL 变换，SharpJs 负责语义验证、绑定和 ESTree 生成，见 D8、§5 |
| O3 | 已关闭：`char → string(1)`、`struct → plain object`、基元数组 `TypedArray`（`bool[]` 映射 `Array<boolean>`）、引用数组 `Array` |
| O4 | 已关闭。品牌、项目、测试工具和诊断码统一为 `SharpJs` / `SharpJs.Compiler` / `SharpJs.Analyzer` / `SharpJs.Sdk` / `sharpjs` / `SJS*` |
| O5 | 已关闭。模块采用 ESM 顶层初始化，内部显式静态构造按 §6.3 在首次使用时执行 |
| O6 | 已关闭：公开静态属性导出 `get_<Prop>` / `set_<Prop>` |
| O7 | 已关闭：暂不支持 `default export` |
| O8 | 已关闭。目标基线为 `net11.0`，直接异步 CIL 和传统状态机的验证范围见 §6.6 与[异步语料](../tests/corpus/runtime-async/) |

## 12. 参考

CIL 语义以 ECMA-335 为准。

### 第三方许可

SharpJs 采用 [MITNC-1.1](../LICENSE)。以下组件保留各自的许可。

- Jazor 提供部分声明和实现，见 [MIT 许可](Jazor-LICENSE.txt)。
- ILSpy 和 ICSharpCode.Decompiler 用于读取和还原方法，见 [MIT 许可](../src/SharpJs.Compiler/Ir/ILAst/LICENSE)和[测试样本许可](../tests/conformance/large-app/LICENSE-ILSpy.txt)。
- Acornima 和 Acornima.Extras 用于生成 JavaScript，见 [BSD-3-Clause](Acornima-LICENSE.txt) 和 [NOTICE](Acornima-NOTICE.txt)。

表达式与语句的改编来源记录为 `822183c2b55bc54a191725de212b3435653175ca`。结构变换和节点清单对应 [ILSpy fd0a28d](https://github.com/icsharpcode/ILSpy/tree/fd0a28d0fd441f7b0cf4e586c81ec9579238ca4f/ICSharpCode.Decompiler)。

## 附录 A：端到端示例（单个用户入口）

[Greetings 源码](../tests/corpus/greetings/Greetings.cs) · [运行命令和实际输出](../README.md#在-javascript-中调用-c) · [调用方](../samples/Greetings/demo.mjs)

## 附录 B：跨模块写降级

[A.Bump](../tests/corpus/two-modules/A.cs) 修改 [B.Counter](../tests/corpus/two-modules/B.cs)。ES 模块的导入绑定只读，因此写操作交给字段所属模块执行，内部写入函数不进入公开类型声明。
