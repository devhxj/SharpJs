# 计划 07 · C# 15 全语法验证基线

**验收范围**　以 .NET SDK 11.0.100、正式语言版本 `15.0` 和 Roslyn 5.12.0 为基准。逐项检查语法种类和语言特性，再单列能生成对象图的方法。覆盖单位是编译器可枚举的种类和特性。同一节点的所有可选成分、嵌套组合、输入值及标准文法的全部产生式仍有独立的验证空间。

## 1. 两份可核对的清单

[Coverage.tsv](checks/SyntaxCases/Coverage.tsv) 每个 `SyntaxKind` 一行，列出证据阶段和首个样例位置。检查器遍历完整语法树、词元和结构化注释，排除缺失节点和 SDK 自动生成文件。位置按物理文件行号记录，避免 `#line` 改写证据。

| 证据 | 项数 | 判据 |
|---|---:|---|
| 正式项目 | 552 | 在成功绑定与发射的 C# 源文件中直接观察到 |
| 绑定、词法 | 2 | `nameof` 绑定到 `INameOfOperation`，插值字符串再单独分词 |
| 脚本 | 4 | 按 Script 模式解析 `#r`、`#load` 及其关键字，不执行外部文件 |
| 单文件指令 | 2 | 检查 shebang 和 `#:` 在普通项目中的诊断。统一验证命令也实际运行单文件程序 |
| 诊断与恢复 | 9 | 检查错误、警告、非法词元、不完整成员、冲突标记等对应的诊断编号 |
| 预览 | 2 | `SafeKeyword` 和 `UnsafeExpression` 在 C# 15 触发 CS8652，在 Preview 单独验证 |
| 非独立词元和非源码 | 5 | `DollarToken`、`BackslashToken`、`None`、`List` 和 `RazorContentToken` 逐项说明原因 |
| **合计** | **576** | 每项都有来源或分类，未观察到的正式项会使验证失败 |

[Features.tsv](checks/SyntaxCases/Features.tsv) 补充同一语法节点承载多种语义的情况。每行记录版本、编译器特性名、样例位置和原文。用测试专用的反射读取固定程序集的 `MessageIDExtensions.RequiredVersion`，核对 189 个非预览特性及样例行。此接口为 Roslyn 内部实现，升级须复核。清单验证样例存在，不能单凭行号证明某个语义分支已被执行。

### 1.1 同一种节点的不同写法

[变体检查](checks/GraphProbe/SyntaxForms.cs)进一步枚举正向项目中出现的具体节点类型，检查其公开、未过时的子节点、词元和列表属性。例如扩展块可带类型参数、约束和结尾分号。仅看到 `ExtensionBlockDeclaration` 无法确定这些部分是否都出现过。

清单中的 944 个属性按“节点类型与属性名”计数。其中 904 项在正式源码中有非空实例，记录的是所属节点起始行。[Forms.cs](checks/SyntaxCases/Forms.cs) 和 [Scope.cs](checks/SyntaxCases/Scope.cs) 补充了泛型联合类型、显式接口运算符、带守卫的匹配分支、扩展块、命名空间内部的别名等写法。

其余 40 项分别编译一个探测片段，保存实际错误编号。例如接口主构造参数列表触发 CS9122，语句上的特性触发 CS7014。只采集该片段自身的编译错误，排除提升为错误的警告。负例说明该写法在给定上下文中不成立，无法推断该属性所有可能的写法都非法。片段若能通过编译，检查会失败并要求将它移入正向项目。

## 2. 正式语言版本与行为

[主项目](checks/SyntaxCases/SyntaxCases.csproj) 启用可空分析、文档输出和不安全代码，引用 [GraphCases](checks/GraphCases/GraphCases.csproj) 及 [LegacyInterface](checks/LegacyInterface/LegacyInterface.csproj)。后者以 `netstandard2.0` 为目标，调用方运行在 `net11.0`。不用 Preview 编译正向项目。

[版本检查](checks/GraphProbe/SyntaxCoverage.cs) 对六项 C# 15 功能执行七组独立对照，要求 C# 14 出现指定错误且 C# 15 无编译错误。另有 CS0029 语义错误和预览版本边界检查。

| 特性 | 样例与行为判据 |
|---|---|
| 集合表达式参数 | [Version15.Run](checks/SyntaxCases/Version15.cs) 检查容量、比较器与展开元素 |
| 联合类型 | `Outcome` 在整数、字符串两种情况下分别取值 |
| 封闭类型层次 | `State` 对无字段的 `Empty` 和带值的 `Full` 做穷尽匹配 |
| 扩展索引器 | 通过扩展块写入并读取 `Row`，结果为 42 |
| 带标签的循环跳转 | 分别验证 `break outer` 和 `continue outer`，嵌套循环总和为 42 |
| 旧目标框架上的静态接口成员 | [ILegacy.Answer](checks/LegacyInterface/Legacy.cs) 编译后由主程序调用，结果为 42 |

[运行入口](checks/SyntaxCases/Program.cs) 还检查类型与成员、运算符、模式、查询、表达式树、引用位置、指针、字符串、异步流和历代语法变体。文档注释与互操作声明等只验证编译。声明的外部函数不会被执行。

## 3. 对象图与缺口

对两项目手写源码中的 `MethodDeclarationSyntax` 逐一调用分析器。清单末尾记录 88 个声明，其中[计划 13](13-instances-and-values.md) 接入无引用值域与无参数静态/实例边界后已有 **15** 个产生出口图，73 个报告待补齐拒绝位置和原因。分部声明分别计数，构造器、访问器、局部函数及顶层入口不计入这个分母。图调查只检查本次分析状态及出口数量，另有[图回归](checks/GraphProbe/Checks.cs)检查具体边、根和候选。

重点缺口包括含引用结构体传参、数组与集合、引用参数（`ref`/`in`/`out`）、未知接口/虚调用、闭包捕获与异步迭代器。原型能装载有这些语法的工程。要把某个拒绝项改为支持，需补一对可观察的正反例，说明有哪些根与引用边，并更新证明前提。

## 4. 复现与维护

从仓库根目录运行。首次构建需要 NuGet 还原。以下命令只验证语法阶段和对象图调查，完整入口见[计划 02](02-validation.md)。

```sh
dotnet build plan/checks/SyntaxCases -c Release
dotnet run --project plan/checks/SyntaxCases -c Release --no-build
dotnet build plan/checks/GraphProbe -c Release
dotnet run --project plan/checks/GraphProbe -c Release --no-build -- plan/checks/SyntaxCases/SyntaxCases.csproj --syntax
```

如需检查差异，将最后一条命令的 `--syntax` 改成 `--inventory`，输出候选 TSV。先确认特性样例、诊断和图结果变化的原因，再更新清单。验证过程不会自动重写基准。
