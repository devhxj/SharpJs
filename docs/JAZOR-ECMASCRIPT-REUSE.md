# Jazor ECMAScript 与 BCL 映射迁移记录

## 迁移结论

SharpJs 已开始复用 Jazor 的两类成果。第一类是 ECMAScript 宿主投影的 C# API、文档和原生成员声明。第二类是 BCL 映射的白名单生产/消费分层，以及从模块签名表渐进扩展 BCL 的工作方式。SharpJs 保持独立构建，不引用 Jazor 项目；上游源码以文件 SHA-256 固定，并通过同步脚本显式适配本地契约。

当前工作是首批迁移，不代表 Jazor 的全部 ECMAScript API 或 BCL 白名单已经进入 SharpJs。WebIDL inventory 和生成代码仍由 SharpJs 自己拥有，BCL 仅导入清单明确选择的记录。

## Jazor 白名单的关键设计

Jazor 把映射事实留在 `Jazor.CLR/module/*.cs` 的类型及成员声明上。`Jazor.CLR.Generator` 从 BCL 元数据生成签名骨架和参考文档，开发者逐条选择映射策略并补充行为实现与测试。随后 `Jazor.Compiler.Generator` 扫描声明，生成完整白名单。分析器、编译器和自举模块消费同一份生成目录。成员调用时按规范签名查询策略，并依据记录中的别名、内联模板或模块路径执行映射。

这套边界的重要性在于，生成表是声明的投影，不是另一份需要手工维护的业务规则。映射、拒绝原因、资源身份和行为证据都应与 API 声明关联。缺少声明的 BCL 成员不能仅因名称相似而自动得到支持。

## SharpJs 对应架构与差异

| 责任 | Jazor | SharpJs 当前实现 |
| --- | --- | --- |
| ECMAScript 投影 | `src/ECMAScript` 的类型、成员、文档与属性 | `SharpJs.Web` 接收同步并适配后的投影，WebIDL 继续使用 SharpJs inventory |
| BCL 事实来源 | `Jazor.CLR/module/*.cs` 中的 `[Jazor]` 声明及自举方法体 | `SharpJs.Bindings.Core/module/*.cs` 中的 `[ESBinding]`、`[ESBindingType]` 及自举方法体 |
| 模块骨架 | BCL 签名生成器产生 `module/*.cs` 和 `doc/*.md` | `sharpjs manifest` 通过 S.R.M 生成签名、哈希和 C# 骨架 |
| 生成消费表 | `Jazor.Compiler.Generator` 扫描源码并生成 `WhiteList.cs.Generate.cs` | `SharpJs.Bindings.Generator` 从程序集元数据生成白名单数据，编译器和分析器共享 |
| 成员查询 | Roslyn 符号规范化后查询映射表 | CIL 规范签名匹配，开放泛型通过 `SignatureTemplate` 匹配 |
| 复杂语义 | `Import` 模块与窄 `Compile` 入口 | 自举 C# `Import`、声明 `Inline/Alias/Discard`，以及显式 `RuntimeIntrinsic` |

两边的策略名字和消费模型并非完全等价。Jazor 的 `Allowed`、`Compile` 和模块资源信息不能简单改名成 SharpJs 的现有枚举后就宣称语义一致。SharpJs 当前完整扫描类型、宿主调用、默认值工厂和运行时操作；其绑定策略仍通过自身声明契约表达。

## 当前迁移范围

- `scripts/csharp/sync-ecmascript.cs` 固定并适配 34 份 Jazor ECMAScript 源文件。脚本先校验每个输入文件的 SHA-256，再使用 Roslyn 语法树变换命名空间、属性和扩展成员；未知属性或未覆盖的源形状会失败。
- `scripts/csharp/bcl-mappings.json` 选择当前同步的 BCL 类型、签名、差分案例和拒绝原因。`scripts/csharp/sync-bcl.cs` 验证 Jazor 模块文件摘要和完整签名，再生成 `BclMappings.g.cs`。目前包含 `Math`、`double`、`float` 的部分 API，以及明确拒绝的 `Math.Acosh`、`Math.Atanh`、`String.IsInterned`。这只是初始样本。
- `SharpJs.Bindings.Generator` 由构建过程读取 `SharpJs.Web`、`SharpJs.Bindings.Core` 与 `SharpJs.Runtime` 元数据，生成同一份编译器/分析器目录。新增绑定后应从生产声明及相应差分证据更新，不手改生成目录。
- 宿主目录以程序集和元数据 token 识别类型与成员。普通单键索引器可以投影为计算属性。`Map` 索引器通过适配清单指定的 `ESInline` 调用 `get` 和 `set`。自定义绑定表保留显式拒绝，并继续加载自举所需的 Web 和 Runtime 声明。
- 2026-12-23 的白名单快照包含 34 份同步投影及本地宿主声明，共生成 1104 条宿主调用、150 条核心成员声明和 161 条 Runtime `Compile` 声明。核心计数包含显式拒绝项。普通导入在本地重名时追加 `$1`、`$2`，长 BCL 签名继续使用哈希标识。

## 异步与切片的调用路径

1. 用 `manifest` 枚举实际 BCL 重载。嵌套类型的文件名包含外层类型与泛型元数，泛型与非泛型 awaiter 可以同时生成。每个支持的签名在自举方法上单独指定差分场景，多个签名可以共享同一个操作和实现。
2. 调用点按完整签名查表，开放泛型匹配保留数组维数、层数和引用修饰符。对于 `constrained.` 调用，声明类型未命中时继续查询接收者。可达性分析根据构建器绑定保留状态机的 `MoveNext`。普通同名业务方法不触发内联数组操作。
3. `RuntimeModule.Async.cs` 声明任务、构建器、awaiter 和 `ConfigureAwait(bool)`。布尔参数在进入自举方法前从 CIL 栈值转换。`ValueTask<T>` 的默认值工厂接收 `default(T)`。`WhenAll` 使用迁入的 `Promise.AllSettled` 宿主投影等待其余任务完成，空数组和全部成功完成的输入可同步返回。
4. `RuntimeModule.Spans.cs` 声明数组构造、索引的托管引用、切片、复制、字符视图转字符串和两个内联数组辅助方法。`Span<T>` 到 `ReadOnlySpan<T>` 的无复制转换通过核心模块的 `Inline` 声明实现。

目前只验证了标准任务和 awaiter 组合。`ConfigureAwait(ConfigureAwaitOptions)` 报 `SJS0009`。自定义 awaiter 的调度、取消和多个并发失败的异常选择顺序尚未完成对齐。

## 异常、委托和内联数组

- 2026-12-24 的 [RuntimeModule.CreateException](../src/SharpJs.Runtime/RuntimeModule.cs) 声明覆盖 16 种异常的 50 个构造签名，含参数名重载及 `NotSupportedException(string)`。这是源码声明数。构造参数与默认消息由 [ExceptionConstructors](../src/SharpJs.Bindings.Generator/ExceptionConstructors.cs) 核对。`Exception.GetBaseException()` 通过核心模块的 `Import` 实现。
- `Delegate.Combine` 和 `Delegate.Remove` 的双委托重载按完整签名查询。自举模块检查封闭类型，拒绝混合 `Action<int>` 和 `Action<string>`。编译器继续处理函数指针、委托构造、`Invoke` 的调用栈与返回值。
- 编译器和生成器共用 `Metadata/TypeShape.cs`，读取委托基类及 `InlineArrayAttribute` 的长度。未解析的框架引用使用构建时采集的 CoreLib 类型与长度表。该表只提供类型布局信息，不为类型上的其他方法授权。
- 异常构造签名由 Runtime 声明选择，生成器从同版本 CoreLib 元数据和构造函数读取继承链、消息参数、内部异常参数、参数名参数及不传消息时的默认文本。CIL lowering 按这些索引建立异常 IR。JavaScript Error 上的类型链、cause 和 ParamName 由自举 Runtime 统一维护。验证覆盖无参构造与显式 null 的不同消息、参数名与消息次序、空参数名、空内部异常和嵌套异常。
- 自定义内联数组通过编译器生成的 `<PrivateImplementationDetails>` 方法签名进入 Runtime 白名单。首元素、索引元素、只读引用、可写 Span 和只读 Span 都有独立声明与通用 Runtime 操作。元素数量来自属性元数据，默认元素值由类型元数据推导。结构元素的初始值和数组副本会逐元素克隆。差分覆盖长度 2、3 和 4 的缓冲区、整数、字符串、64 位整数和可变结构元素默认值、Span 共享、负索引和末端索引越界、只读引用及副本隔离。其余编译器生成的 InlineArray 形状仍需继续核对。

## 同步和更新步骤

在 SharpJs 仓库根目录执行：

```bash
dotnet scripts/csharp/sync-ecmascript.cs --check ../Jazor/src/ECMAScript/internal
dotnet scripts/csharp/sync-bcl.cs --check ../Jazor/src/Jazor.CLR/module
```

同步命令将对应参数改成 `--write`。写入前应先审查 Jazor 的 API 变化与 CIL 语义，再更新脚本内的源 SHA 固定值或映射 JSON。不要通过更新摘要绕过语义审查，也不要把 Jazor 工作树的未提交内容默认为稳定上游。

完整 Jazor 模块目录远大于当前清单。每次扩展 BCL 范围时，按类型生成候选签名清单，判断 CIL 形状、异常语义、泛型约束、接口路径及运行时能力，再逐项选择 `Alias`、`Inline`、`Import`、`Compile` 或拒绝。复杂行为放在自举 C# 模块或通用 IR 操作中，并为绑定附带可执行差分证据。不可将“Jazor 存在这条映射”直接等同于“SharpJs 可以复用该实现”。

## 已执行的验证

下表保留两次绑定专项验证的记录，场景可能重复。M8 的全语料结果另见 [迁移前实测](ILAST-INTEGRATION.md)。

| 日期 | 范围 | 记录 |
|---|---|---|
| 2026-12-23 | 白名单与宿主迁移 | 编译器定向测试 205 项、分析器测试 14 项及 8 组 1023 个差分场景通过 |
| 2026-12-24 | Runtime、异常及边界 | 两个同步检查通过。Release 构建零警告、零错误。定向测试 63 项通过。异常和扩展两组差分分别通过 64 与 96 个场景，模块图、声明文件和确定性检查通过 |

第二次验证基于 `b2c9105` 的工作树，Jazor 同步基线为 `10dc49ac`，使用 .NET SDK 11.0.100，目标为 `net11.0`。该次专项未运行全套测试、覆盖率和 IL 双对照。以下为两批工作保留的命令，八组差分对应第一批。

```bash
dotnet build SharpJs.slnx -c Release --no-restore
dotnet test tests/SharpJs.Compiler.Tests/SharpJs.Compiler.Tests.csproj -c Release --no-build --filter 'FullyQualifiedName~M5BindingAndMsBuildTests|FullyQualifiedName~M4CompilerTests|FullyQualifiedName~RuntimeModuleTests|FullyQualifiedName~SelfHostedBindingTests|FullyQualifiedName~RuntimeBoundaryTests|FullyQualifiedName~Translation.RuntimeTests|FullyQualifiedName~Translation.ContractTests|FullyQualifiedName~SourceMapTests|FullyQualifiedName~Translation.ModuleTests|FullyQualifiedName~ModuleGraphTests|FullyQualifiedName~M1CompilerTests|FullyQualifiedName~CoverageDeepTests|FullyQualifiedName~Exception'
dotnet test tests/SharpJs.Analyzer.Tests/SharpJs.Analyzer.Tests.csproj -c Release --no-build
dotnet run --project tests/differential/Differential -c Release --no-build -- run --no-build tests/corpus/async-delegates-generics tests/corpus/extensions tests/corpus/scenario-boolean tests/corpus/bcl-bindings tests/corpus/scenario-slices tests/corpus/two-modules tests/corpus/exceptions tests/corpus/numerics-and-objects
dotnet run --project src/SharpJs.Cli -c Release --no-build -- manifest System.Exception System.SystemException System.ApplicationException System.InvalidOperationException System.ArgumentException System.ArgumentNullException System.ArgumentOutOfRangeException System.ArithmeticException System.OverflowException System.DivideByZeroException System.InvalidCastException System.NullReferenceException System.IndexOutOfRangeException System.ArrayTypeMismatchException System.Collections.Generic.KeyNotFoundException System.Delegate --framework --out /tmp/sharpjs-exception-rows
```

## 未完成事项

1. 将 Jazor 模块骨架生成器中的可复用能力移植为 SharpJs 的完整签名/参考生成流程，并核对 generic、interface、property、field、`ref/out` 和显式拒绝等边界。
2. 扩大 BCL 清单前逐模块审查白名单声明、资源依赖及差分覆盖，不将迁移比例或映射数量当作行为证据。
3. 逐段审查 ECMAScript 适配器中的源形状判断。新增的内联与 receiver 规则应优先来自清单或输入声明，而不是在同步器中持续叠加类型名分支。
4. 将异步 Runtime 对 `MoveNext__` 的运行时名称约定改为编译器生成的状态机调用引用，并为其他编译器生成的内联数组形状增加差分证据。
