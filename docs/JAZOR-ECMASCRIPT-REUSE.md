# Jazor ECMAScript 与 BCL 映射迁移记录

## 迁移结论

SharpJs 复用 Jazor 的 ECMAScript 宿主投影、文档和原生成员声明，借鉴其声明式绑定与构建期索引生成。SharpJs 能读取依赖的实现 IL。按 [GOAL](../GOAL.md) D6、D8，先建立通用翻译，仅在已关联语义的 ILAst 上执行白名单优化。必要适配与显式禁用独立处理。迁移步骤和反例见[核心指导](CIL-FIRST.md)。

SharpJs 保持独立构建，不引用 Jazor 项目。上游源码以文件 SHA-256 固定，并通过同步脚本显式适配本地契约。

当前工作是首批迁移，不代表 Jazor 的全部 ECMAScript API 或 BCL 白名单已经进入 SharpJs。WebIDL inventory 和生成代码仍由 SharpJs 自己拥有，BCL 仅导入清单明确选择的记录。

## JS 原生映射

Jazor 的 `SemanticWalker.cs` 在 `GetWhiteListExpressionCore` 中识别原生运行时成员，普通宿主成员直接回到宿主访问规则。结构化记录代理和带内联模板的运算符有各自语义。`SemanticWalker.cs.Reference.cs` 还可以用 Roslyn 语义模型恢复调用处的静态接收者，例如使用别名访问派生类型的继承成员。

SharpJs 的输入是编译后的程序集。保留 CIL 能证明的声明和泛型上下文。遇到同一 CIL 无法区分的源码写法，投影需要在声明上表达差异，例如用独立扩展成员或显式模板。不能要求 ILSpy 恢复已经丢失的语法信息。

| C# 调用 | 元数据中的声明 | 决定 JS 形态的依据 |
| --- | --- | --- |
| `Console.Log(a)` | `SharpJs.Web.Global.Log` | `Wire("console.log")` 和末尾 `params`，每个实参按顺序求值一次 |
| `Global.Clear()` | `SharpJs.Web.Global.Clear` | 宿主声明直接指向 `console.clear` |
| `Console.Clear()`、`Console.WriteLine(a)` | `System.Console` 的实际重载 | BCL 内部声明或托管方法体，保持相应的 .NET 语义 |
| `new Intl.NumberFormat(...)` | 嵌套的 Web 类型及其构造器 | 外层和当前类型的名称组成原生构造路径 |
| `Uint16Array.Of(7, 470)` | `TypedArray<ushort, Uint16Array>.Of` | 基类的 `where TArray : TypedArray<T, TArray>` 指明自身类型，从闭合实参取得 `Uint16Array.of` |
| `map[key]` 等单键索引器 | 属性元数据关联的访问器 | 对接收者进行计算属性读写 |

编译器核实 Web 映像身份，按需读取宿主类型、方法、属性、参数和模板。宿主全局引用与用户声明分开跟踪，局部声明遮蔽实际使用的全局名时才限定相应引用。Web 类型与成员不生成白名单行。`[Realm]` 和 `[Pack]` 是公开特性，编译器只在已核实的 Web 映像中解释它们。业务 `extern` 可显式声明 `[Snippet]`。两类声明都在调用方解释模板。构造时 `__arg1` 是首个显式实参，实例访问时它是接收者。

### 重载使用的类型映射

[JazorTypeAliases](../scripts/csharp/JazorTypeAliases.cs) 从 Jazor.CLR 的声明解析开放类型、泛型元数和组件程序集身份，随 `sync-bcl.cs` 生成[参数映射](../src/SharpJs.BCL/Contracts/JsTypeFamilies.g.cs)。类型映射只参与分组，成员的可编译性仍由各自的方法体或绑定决定。

[JsCallSignature](../src/SharpJs.Compiler/Emit/JsCallSignature.cs) 结合 CIL 的闭合类型、枚举底层存储、委托和宿主路径比较有序参数。普通枚举按底层类型处理，`[String]` 枚举按字符串处理。数组共享一个参数组，具体声明和运行时仍区分 `Int32Array`、`Float64Array` 和引用数组。类似地，`decimal` 按 `Number` 分组，实际值继续保留十进制表示。未投影的托管类型按带程序集身份的签名区分。见[分组及反例](../tests/SharpJs.Compiler.Tests/Translation/JsTypeMappingTests.cs)。

SharpJs 把 64 位、原生和 128 位整数归入 `Number`，内部运算、导出和声明都用 `number`。有精度要求的程序可以显式使用 `BigInteger` 或 `SharpJs.Web.BigInt`。[BigIntegerModule](../src/SharpJs.BCL/module/BigIntegerModule.cs) 声明默认值、整数转换、算术、位运算、比较和文本投影。位移使用带符号的计数，除数为零时按托管异常处理。见[精确整数样本](../tests/conformance/language/arithmetic/ExactInteger.cs)。

## Jazor 白名单的关键设计

对照 Jazor `10dc49ac` 的 `ECMAScript.Contract` 和 `Jazor.CLR`，`[Jazor]` 由编译器内部模块使用，业务调用方不声明规则。Jazor 的 `StringModule.cs` 用 `ECMAScriptModule` 声明文件位置，`Op.Import` 关联方法实现，生成的 `WhiteList` 同时保留导出值与路径。SharpJs 的对应契约见 [GOAL §8.2](../GOAL.md#82-声明与证据)。移动实现或改导出名只改生产者，消费者从同一条记录获取实现、路径与导出名。

Jazor 把映射事实留在 `Jazor.CLR/module/*.cs` 的类型及成员声明上。`Jazor.CLR.Generator` 从 BCL 元数据生成签名骨架和参考文档，开发者逐条选择映射策略并补充行为实现与测试。随后 `Jazor.Compiler.Generator` 扫描声明，生成完整白名单。分析器、编译器和自举模块消费同一份生成目录。成员调用时按规范签名查询策略，并依据记录中的别名、内联模板或模块路径执行映射。

这套边界的重要性在于，生成表由声明产生。映射、拒绝原因、资源身份和行为证据都应与 API 声明关联。SharpJs 可直接编译具备安全托管实现的 BCL 成员。只有确需适配、显式禁用或有证据的优化才需要声明，不能按名称相似性套用规则。

## SharpJs 对应架构与差异

| 责任 | Jazor | SharpJs 的对应设计 |
| --- | --- | --- |
| ECMAScript 投影 | `src/ECMAScript` 的类型、成员、文档与属性 | `SharpJs.Web` 接收同步并适配后的投影，WebIDL 继续使用 SharpJs inventory |
| BCL 事实来源 | `Jazor.CLR/module/*.cs` 中的 `[Jazor]` 声明及自举方法体 | 框架实现 DLL 提供可编译的 CIL。必要适配、显式禁用与等价改写由 `SharpJs.BCL` 的各个自举模块声明 |
| 模块骨架 | BCL 签名生成器产生 `module/*.cs` 和 `doc/*.md` | `SharpJs.Manifest` 从元数据生成签名、哈希和内部 C# 骨架 |
| 生成消费表 | `Jazor.Compiler.Generator` 扫描源码并生成 `WhiteList.cs.Generate.cs` | `SharpJs.BCL.Generator` 从同源元数据分别生成基础声明、优化索引和 IDE 预检数据 |
| 成员查询 | Roslyn 符号规范化后查询映射表 | 编译器通过 `WhiteListLookup` 查找声明与框架重写链。分析器使用独立预检数据，双方共用签名匹配逻辑 |
| 复杂语义 | `Import` 模块与窄 `Compile` 入口 | 优先使用已有投影、`Alias`、`Inline` 和自举 C# `Import`。纯运行时操作使用 `Import`。`Compile` 要求完整成员签名和依赖调用点的编译逻辑 |

两边的策略名字和消费模型并非完全等价。Jazor 的 `Allowed`、`Compile` 和模块资源信息需按 SharpJs 的 CIL 语义逐项核对。自举模块调用 Web 成员时，使用与业务代码相同的 JS 原生映射。

## 原生声明的归属

[同步脚本](../scripts/csharp/sync-ecmascript.cs)将 Jazor `10dc49ac` 的全局容器映射为 `[Realm]` 和 `[Wire("globalThis")]`。SharpJs 在原生声明的最外层标记一次 `[Realm]`。平台清单与调用翻译共用[宿主声明解析](../src/SharpJs.Compiler/Metadata/HostDeclaration.cs)，沿元数据中的声明类型链确定作用域。

| 问题 | 依据 | 示例 |
| --- | --- | --- |
| JS 路径从哪里开始 | 从宿主根到当前类型逐级使用 `[Wire]`。缺少名称的类型没有可推导的全局路径 | `Intl.NumberFormat` 保留两级名称。`JSON.ParseContext` 通过回调参数读取 `source` |
| 末尾的 `params` 数组如何传入 | `[Pack]` 保留整个数组，未标注时展开实参 | `Promise.all(items)` 接收一个可迭代对象，`Array.of(...items)` 接收各项 |
| JS 对象由谁提供 | [WebProjection](../src/SharpJs.Compiler/Metadata/WebProjection.cs) 核实平台程序集名和模块版本标识。JS 提供根类型和声明了公开原生成员的嵌套类型的表示。委托由 CLR 提供的成员不算原生声明 | `Intl.FormatPart` 由 JS 返回。相邻的 `Intl.LocaleMatcher` 和 `Intl.NumberFormatOptions` 分别按枚举和记录处理 |
| 是否继续追踪方法体 | 可达性与调用绑定共享已解析的成员及其虚槽。宿主上没有方法体的声明在调用点投影，有实现的辅助方法进入 ILSpy | `Global.TypeOf` 直接使用 JS 表达式。[同一容器的 GetAwaiter](../src/SharpJs.Web/PromiseExtensions.cs) 有 CIL。修改日期也不会改变托管重写 `Date.GetHashCode` 分配的引用散列码 |

### 值对象投影

[ShapeProjection](../src/SharpJs.Compiler/Ir/Decompiler/ShapeProjection.cs) 从普通类上的 `[Shape]` 或 `IShapeObject` 读取显式对象布局。接口可以由基类或其他接口继承，两种入口共享同一套构造、访问、诊断及类型声明。普通 `record` 的类型身份、相等性、`with`、静态初始化及值复制遵循托管管线。

```csharp
[Shape]
public class Position(int x, int y)
{
    [Wire("x")] public int X { get; } = x;
    [Wire("y")] public int Y { get; } = y;
}

public class Options : IShapeObject
{
    [Wire("enabled")] public bool Enabled { get; set; }
}
```

这两个类分别生成带 `x`、`y` 键的字面量和带默认 `enabled: false` 的对象。JS 调用方可以传入符合相同布局的对象。未标记的普通类和记录保持托管表示，单独的 `[Wire]` 或 `[Spread]` 不会激活投影。

- 构造器的每个实参都按 CIL 中的顺序求值一次，再写入对应自动属性或传给同为值对象的基类。业务类未赋值的属性保留 CLR 默认值。投影不执行额外的构造逻辑或静态初始化，遇到这样的声明会报告 `SJS0014`。
- 文本枚举在属性边界按其声明投影。默认值需要声明零值对应的文字，可空值为 `null`。不能构造有效默认表示时明确诊断。
- `[Spread]` 将属性的自有可枚举键展开到外层，后写入的键覆盖先前值。展开后无法恢复原属性对象，托管代码读取展开属性时报告冲突。类型测试、`GetType`、托管相等性和格式化也不能静默改变值对象布局。
- 平台选项以可选参数的 `null` 表示缺省，构造时省去相应键。必填可空参数及显式 `false`、`0`、空字符串保留原值。业务值对象中的 `null` 保持显式空引用。
- WebIDL 分组工厂用参数上的 `[Wire]` 指向所属类的属性，只写入当前组的键。无参平台选项只包含实际初始化的键，后续将可选属性设为空值时移除该键。生成声明来自库存及同步脚本。

`.d.ts` 使用同一布局中的键、可选性及写入顺序。可引用的值对象、委托签名、文本枚举联合和宿主类型须与真实 JS 值一致，不能根据 CLR 类型名称猜测宿主表示。

### 宿主数组和组件契约

托管数组仍携带元素类型。宿主实例和原始 JS 值没有 CLR 类型标签，[数组写入和复制](../src/SharpJs.BCL/module/ArrayModule.Variance.cs)使用声明提供的 JS 构造器校验元素，检查基元时的临时包装不会写回数组。例如 `BigInt64Array.Of(BigInt.One)` 可以通过 `BigInt[]` 传入 `1n`，同一数组经 `object[]` 写入日期则抛出 `ArrayTypeMismatchException`。无公开构造器的结构化对象只能按对象形态检查。擦除的联合值沿用分支原值，不提供数组引用协变。

Jazor 的 `ECMAScript.Contract.PropsAttribute` 和 `EmitsAttribute` 是内部组件契约。前者从指定泛型实参推导公开属性名，后者从指定 setup 回调推导静态事件名。Jazor 的测试用配置类型演示这两个协议。SharpJs.Web 的 WebIDL 没有这样的组件声明，不向业务暴露它们，也不根据属性名猜测 Vue 语义。

## 枚举投影

Jazor `10dc49ac` 的 `src/ECMAScript/attribute/StringAttribute.cs` 公开一个只能标在枚举上的特性。`SemanticWalker.cs` 默认选择 `Number`，显式标注 `[String]` 才选择 `String`。`SemanticWalker.cs.Reference.cs` 优先使用成员的 `ECMAScriptName`，其次取 `Description("@#…")` 的文本，最后回退到成员名。显式空串是有效值。字符串枚举的 `default` 需要已声明的零值成员。这个投影只依赖类型和成员的元数据，业务代码无需引用内部的 `JazorAttribute` 或 `Op`。

[同步脚本](../scripts/csharp/sync-ecmascript.cs)和 [WebIDL 生成器](../src/SharpJs.WebIDL.Generator/PreviewBindingEmitter.Declarations.cs)产生同一种投影声明。SharpJs 在 CIL 内部保留数值，按解析后的签名在 JS 边界转换。仅标注 `[Wire]` 只改变名称。JS 导出、宿主调用和类型声明共用这一事实。

| 取值 | JS 导出值 | `.d.mts` 返回类型 |
| --- | --- | --- |
| `Intl.CollatorUsage.Search` | `"search"` | `string` |
| `Intl.LocaleMatcher.BestFit` | `"best fit"` | `string` |
| `CSS.BlockFragmentationType.Page` | `"page"` | `string` |
| `RequestDestination.Empty` | `""` | `string` |
| `Intl.FractionalSecondDigits.One`（无标记） | `1` | `number` |

[check-web.cs](../scripts/csharp/check-web.cs) 从锁定清单核对枚举文本和字典必填字段，再从发布的映像为每个公开枚举成员生成一个带类型的导出。脚本检查 `.d.mts`，在 Node 中执行枚举导出和联合类型的隐式转换。联合值保留所选分支的 JS 表示。两个分支在 JS 中具有同一形状时，不能仅凭运行时值恢复原始 C# 分支。

普通枚举的格式化单独验证。例如 `DayOfWeek.Tuesday` 导出 `2`，其 `ToString()` 应返回 `"Tuesday"`，经 `object` 或 `System.Enum` 参数调用时也应保留这个结果。详见 [GOAL §4.3](../GOAL.md#43-编组表边界默认值o3-已关闭)。

## 当前迁移范围

- `scripts/csharp/sync-ecmascript.cs` 固定并适配 34 份 Jazor ECMAScript 源文件。脚本先校验每个输入文件的 SHA-256，再使用 Roslyn 语法树变换命名空间、属性和扩展成员；未知属性或未覆盖的源形状会失败。
- `scripts/csharp/bcl-mappings.json` 选择当前同步的 BCL 类型、签名、差分案例、优化排除和拒绝原因。`scripts/csharp/sync-bcl.cs` 验证 Jazor 模块文件摘要和完整签名，再生成 `BclMappings.g.cs`。目前包含 `Math`、`double`、`float` 的部分 API。`Math.Acosh` 和 `Math.Atanh` 使用原生函数，[差分用例](../tests/conformance/language/bcl/Hyperbolic.cs)覆盖已知末位差异，`String.IsInterned` 明确禁用。
- `SharpJs.BCL.Generator` 从 `SharpJs.BCL` 生成模块索引、基础声明、ILAst 优化数据和 IDE 预检索引。同步清单的 `Optimizations` 选择已验证的上游表达式。例如 `double.IsNaN` 的模板只进入优化索引，基础翻译读取 CoreLib 的 IL。`Tests` 记录逐重载差分证据。
- `SharpJs.Web` 单独生成平台映像标识和全局保留名。[WebProjection](../src/SharpJs.Compiler/Metadata/WebProjection.cs)按需读取实际宿主声明。普通单键索引器可以投影为计算属性。`Map` 索引器通过适配清单指定的 `Snippet` 调用 `get` 和 `set`。
- 签名哈希可用作骨架方法名。实际导出名由声明方决定。需要编译器介入的少数调用见[成员清单](WHITELIST-DESIGN.md#需要编译器介入的成员)。

## 生成绑定骨架

这是编译器维护流程。Jazor 在 `ECMAScript.Contract` 中将 `JazorAttribute` 和 `Op` 声明为内部类型。SharpJs 在 `SharpJs.BCL/Contracts` 中定义内部契约，向白名单生成器、编译器和内部测试授予友元访问权。业务项目只引用 `SharpJs.Web`，直接调用 .NET API。SDK 和分析器不会为业务编译添加内部引用。

在 Release 构建后运行。泛型使用 CLR 元数据名，嵌套类型用 `/` 分隔。省略 `--dll` 时从当前运行时核心库开始查找。指定实现 DLL 时，用 `--ref` 补充依赖目录。这些路径仅供骨架生成器使用。

```sh
dotnet run --project scripts/SharpJs.Manifest -c Release --no-build -- 'System.Collections.Generic.List`1' --include-inherited --out artifacts/manifest
```

1. 查看 `doc/ListT1Module.md` 中的接口表与分组签名。默认只列当前声明，包括私有显式接口实现。加上 `--include-inherited` 后，从已解析的基类收录公开及受保护成员；重写替换旧槽，`new` 隐藏保留两个声明。继承行的键仍指向基类，同一声明只需在所属模块实现一次。
2. 在 `module/ListT1Module.cs` 中只选择确需适配或优化的行。已有实现和禁项保留为注释，类头的别名占位也默认注释。未映射的骨架以 `Op.Discard` 占位。将其纳入生产模块会实际排除该优化。已有通用翻译且无需排除时直接略过。显式禁用须手工声明 `Op.Reject` 并提供非空 `Note`。新增实现应提供差分用例。属性与索引器成对展示，读写分别绑定。字段只列读取。
3. 将选定的方法合并到 `SharpJs.BCL/module` 的所属模块，使用该项目已有的内部契约。生成的参数投影可用 `object` 表示未投影的具名类型，匹配仍使用原始 CIL 类型与 `&`。重新构建刷新索引，运行逐重载差分，再到独立目录生成清单复核。

详见[生成与回编译测试](../tests/SharpJs.Compiler.Tests/BindingManifestTests.cs)和[白名单设计 §10.7](WHITELIST-DESIGN.md)。

## 异步与切片的调用路径

1. 需要新增适配时，可用 `manifest` 枚举实际 BCL 重载。嵌套类型的文件名包含外层类型与泛型元数，泛型与非泛型 awaiter 可以同时生成。多个适配签名可以共享一个实现，各自声明差分场景。
2. 调用点按完整签名查表，开放泛型匹配保留数组维数、层数和引用修饰符。对于 `constrained.` 调用，声明类型未命中时继续查询接收者。普通同名业务方法不触发内联数组操作。
3. `TaskModule.cs` 声明任务、构建器、awaiter 和 `ConfigureAwait(bool)`。布尔参数在进入自举方法前从 CIL 栈值转换。`ValueTask<T>` 的默认值工厂接收 `default(T)`。`WhenAll` 使用迁入的 `Promise.AllSettled` 宿主投影等待其余任务完成，空数组和全部成功完成的输入可同步返回。
4. 构建器启动和注册等待时，[MethodDispatch](../src/SharpJs.Compiler/Dispatching/MethodDispatch.Protocols.cs) 从闭合的 `ref TStateMachine` 解析 `IAsyncStateMachine.MoveNext`。可达性与验证共用这个规则。结构体和密封类可直接选中方法体；基类或接口引用通过接口槽保留派生类的重新实现。发射器在原实参后追加回调，`TaskModule` 在注册时固定实例。显式实现不会覆盖用户自己的 `MoveNext()`。应用和所引用的自举模块一起生成。
5. `SpanModule.cs` 声明数组构造、索引的托管引用、切片、复制、字符视图转字符串和内联数组辅助方法。`Span<T>` 到 `ReadOnlySpan<T>` 的无复制转换通过核心模块的 `Inline` 声明实现。

目前只验证了标准任务和 awaiter 组合。`ConfigureAwait(ConfigureAwaitOptions)` 报 `SJS0009`。自定义 awaiter 的调度、取消和多个并发失败的异常选择顺序尚未完成对齐。

## 异常、委托和内联数组

- [ExceptionModule.CreateException](../src/SharpJs.BCL/module/ExceptionModule.Constructors.cs) 共用一份自举实现，构造参数与默认消息由 [ExceptionConstructors](../src/SharpJs.BCL.Generator/ExceptionConstructors.cs) 核对。`Exception.GetBaseException()` 通过核心模块的 `Import` 实现。
- `Delegate.Combine` 和 `Delegate.Remove` 的双委托重载按完整签名查询。自举模块检查封闭类型，拒绝混合 `Action<int>` 和 `Action<string>`。编译器继续处理函数指针、委托构造、`Invoke` 的调用栈与返回值。
- 编译器用 [TypeShape](../src/SharpJs.Compiler/Metadata/TypeShape.cs) 从实际定义读取委托基类、`Invoke` 签名、`InlineArrayAttribute` 长度和唯一实例字段的签名。例如 `TaggedBuffer<string, long>` 的元素由字段指定为第二个类型参数。无法恢复元素时，构造默认值报 `SJS0009`。布局信息不为其他方法授权。
- 异常构造签名由 Runtime 声明选择，生成器从同版本 CoreLib 元数据和构造函数读取继承链、消息参数、内部异常参数、参数名参数及不传消息时的默认文本。CIL lowering 按这些索引建立异常 IR。JavaScript Error 上的类型链、cause 和 ParamName 由自举 Runtime 统一维护。验证覆盖无参构造与显式 null 的不同消息、参数名与消息次序、空参数名、空内部异常和嵌套异常。
- 自定义内联数组通过编译器生成的 `<PrivateImplementationDetails>` 方法签名进入 Runtime 白名单。首元素、索引元素、只读引用、可写 Span 和只读 Span 都有独立声明。ILSpy 将 `initobj` 还原为内联的 `default` 时，[绑定层](../src/SharpJs.Compiler/Ir/Binding/BoundMethod.cs) 核对写回的地址和结果，翻译器复用整个工厂调用序列。复制会保留内联数组身份并递归复制结构元素；`Span.ToArray()` 返回普通数组。
- [缓冲区差分](../tests/corpus/extensions/InlineBuffers.cs) 覆盖长度 2–5、整数、字符串、64 位整数和可变结构元素默认值、Span 共享、负索引和末端越界、只读引用、多次与嵌套复制。集合表达式另经编译器生成的缓冲区构造 `Span<int>` 和 `ReadOnlySpan<string>`。

## 同步和更新步骤

在 SharpJs 仓库根目录执行：

```bash
dotnet scripts/csharp/sync-ecmascript.cs --check ../Jazor/src/ECMAScript/internal
dotnet scripts/csharp/sync-bcl.cs --check ../Jazor/src/Jazor.CLR/module
```

同步命令将对应参数改成 `--write`。写入前应先审查 Jazor 的 API 变化与 CIL 语义，再更新脚本内的源 SHA 固定值或映射 JSON。不要通过更新摘要绕过语义审查，也不要把 Jazor 工作树的未提交内容默认为稳定上游。

扩展 BCL 覆盖前，先检查可达 CIL、异常语义、泛型约束、派发和运行时表示。通用路径能处理的成员无需补表。确需宿主或运行时适配时，在所属模块声明。只有能证明等价且改善最终 JS 的替换才进入优化索引。同步 Jazor 映射时，按实际目标重载补充可执行差分和邻近反例。

## 已执行的验证

下表保留两次绑定专项验证的记录，场景可能重复。M8 的全语料结果另见 [迁移前实测](ILAST-INTEGRATION.md)。

| 日期 | 范围 | 记录 |
|---|---|---|
| 2026-12-23 | 白名单与宿主迁移 | 编译器定向测试 205 项、分析器测试 14 项及 8 组 1023 个差分场景通过 |
| 2026-12-24 | Runtime、异常及边界 | 两个同步检查通过。Release 构建零警告、零错误。定向测试 63 项通过。异常和扩展两组差分分别通过 64 与 96 个场景，模块图、声明文件和确定性检查通过 |

第二次验证基于 `b2c9105` 的工作树，Jazor 同步基线为 `10dc49ac`，使用 .NET SDK 11.0.100，目标为 `net11.0`。当次专项未执行全量回归、覆盖率和 IL 双对照。现行复验见[路线图](../ROADMAP.md#复现与验证命令)。

### 状态机回调与内联数组验证

2026-12-27，基于 `482aea3` 工作树，Linux x64、.NET SDK `11.0.100`、LibNode `26.3.28`。按 [CI](../.github/workflows/ci.yml) 执行，产物写入临时目录。专项检查使用：

```bash
dotnet test --project tests/SharpJs.Compiler.Tests/SharpJs.Compiler.Tests.csproj -c Release --no-build --filter-method '*BuilderUsesMethodImpl*'
dotnet run --project tests/differential/Differential -c Release --no-build -- run --no-build --out /tmp/sharpjs-callback/subset/coreclr tests/corpus/extensions
dotnet run --file scripts/csharp/preview-readable.cs -c Release -- /tmp/sharpjs-callback/preview
```

- 显式实现与公开方法共存时，原先的启动和恢复分别得到 22、2，修复后均与 CoreCLR 的 42 一致。另测派生类重新实现接口。[合成 IL](../tests/SharpJs.Compiler.Tests/RuntimeBoundaryTests.cs) 验证异名实现及缺少接口的诊断。8 份完整模块快照仅调整构建器调用参数。
- 泛型元素默认值、连续复制和嵌套复制原先分别得到 TypeError、499、220，修复后为 true、429、420。集合表达式生成可写与只读两种 Span，结果 274。扩展语料 111 步全部通过。
- Release 构建零警告、零错误，契约审计 365 个文件零违规。4188 项测试全部通过。普通和 Source Map 各 27 组、3208 步，模块图、声明及确定性通过；100 个模块、98 份映射。两轮结构报告逐字节一致，3063 个方法体全部使用标准路径；合并测试访问后覆盖 98/98 种节点。
- 语言样本 287/287，大应用和真实库各 3 轮，LibNode 与独立 Node `26.15.1` 均与 CoreCLR 一致。IL reader 双对照 36 个程序集、26553 个方法、317922 条指令、394 个异常区域，零差异、零未核对。Compiler 行覆盖率 98.16%、分支覆盖率 95.49%。未复测 Windows、macOS、ARM 或远端 CI。

## 同步时的检查

新增内联或接收者规则时先核对输入声明和同步清单，避免在同步器中按类型名逐项判断。只对实际引入的声明核实依赖和逐重载差分。覆盖缺口和优先级见[路线图](../ROADMAP.md#当前推进)。
