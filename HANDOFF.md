# SharpJs 交接 · 在 ILAst 上优化 JavaScript 翻译

## 语法与发射质量

2026-12-31，基于 `b4078a9`。本轮在 Linux x64 使用 .NET SDK 11.0.101、CoreCLR 11.0.1、ILSpy 11.3.0.10298、Acornima 与 Acornima.Extras 1.9.7、LibNode 26.3.28、独立 Node 26.15.1 和 Chromium 161.0.8219.4。复验步骤见[路线图](ROADMAP.md#复现与验证命令)和 [CI](.github/workflows/ci.yml)。

用 `dotnet run --file scripts/csharp/measure-syntax.cs -c Release -- --baseline b4078a9` 比较[完整语法用例](tests/SharpJs.Compiler.Tests/Translation/Syntax/)。共 110 类、5,947 份不同的 C# 输入，新增 2 份、调整 189 份。其余 5,756 份相同输入的入口 JS 全部缩小，合计从 6,925,972 降至 3,892,951 字节，减少 43.8%。变量声明项从 32,968 降至 18,795，简单别名从 4,781 降至 1,083，具名导入从 25,053 降至 13,876，直接调用 `Math.imul` 从 6,281 降至 217。此处只统计入口脚本，完整模块图另用差分语料测量。

[整数发射](src/SharpJs.Compiler/Emit/Expressions/JsEmitter.Numeric.cs)按原树计算未截断中间值的绝对值上界。对无需溢出检查的 i4 运算，在 binary64 可精确表示的整数范围内直接用乘法，尽量让同一表达式共享末尾的 `| 0`。可能丢失低位的乘积保留 `Math.imul`。例如 `int.MaxValue` 的平方在回绕后应为 1。副作用、无符号读取、零和检查溢出均有单独回归。局部变量复用、数组和 Span 访问、查询及异步操作在同一管线内优化，最终依赖由实际发射的代码决定。

| 检查 | 本轮结果 |
| --- | --- |
| 依赖单独验证 | 在独立副本中只应用 `9638953` 的依赖更新，Release 构建 0 警告、0 错误，11,527 项测试全部通过 |
| Release 构建与测试 | 0 警告，0 错误。编译器 11,555 项、分析器 77 项，合计 11,632 项通过，零跳过。干净副本独立还原、构建和运行 20 项 SDK 集成与标量测试通过 |
| 编译器覆盖率 | 行 98.34%（24,189/24,597），分支 95.34%（30,926/32,438）。两项均通过[覆盖率检查](scripts/csharp/check-coverage.cs)的 95% 门槛 |
| ILAst 与 ESTree | 连续两次测量 4,330 个方法体，结果逐字节一致。语料命中 90/98 种节点，合并本轮测试访问记录后为 98/98 |
| 契约和自举 | 审计 495 个文件，0 违规。生成 57 个模块、64 个类型、912 条成员声明、195 个导入操作、2 个内联操作和 27 个优化候选 |
| CoreCLR 与 LibNode | 普通、Source Map 各 27 组、3,354 步，含 29 项按 `number` 表示验收的场景。模块图、声明和确定性均通过 |
| 产物与调试 | 354 个 JS 模块计 1,454,208 字节，348 份映射。与干净副本的两组输出目录逐字节一致。Chromium 命中 `Greetings.cs(7,49)` 对应的 `features/greetings.js(2,3)`，参数为 `SharpJs` |
| 语法和语言 | C# 15 语法自检和独立语言样本 382/382 通过。大型应用、真实库在 LibNode 和独立 Node 上均与 CoreCLR 一致 |
| IL 对照 | 35 个 DLL、13,298 个方法、113,848 条指令、416 个异常区域，ildasm 与 ILSpy 零差异，零未验证 |
| Web 和同步 | WebIDL 350 份输入离线再生成与独立采集输出一致。验证 404 个枚举、575 个必填字段、1,822 个枚举导出和 472 个联合类型的 1,447 个转换。Jazor `c7fa5784` 的 ECMAScript、BCL 映射及框架资源同步检查通过 |

脚本和测试用 Roslyn 5.13.0。SDK 11.0.101 内置的 C# 编译器为 5.12，加载引用 5.13 的分析器会报 `CS9057` 并跳过分析。因此 [SharpJs.Analyzer](src/SharpJs.Analyzer/SharpJs.Analyzer.csproj) 的编译引用保持 5.12.0，[直接导入和本地包安装测试](tests/SharpJs.Compiler.Tests/SdkIntegrationTests.cs)均检查加载结果。Playwright 已升级至 1.66.1，WebRef xref 已升级至 1.2.32，冻结锁文件安装通过。浏览器复验使用[差分运行器的映射输出目录](tests/differential/README.md)。未在本机复验 Windows 或 macOS。超过 JS 安全整数范围的宽整数仍遵循 [GOAL](GOAL.md) 的 `number` 精度约定。

## SDK、测试和维护入口

2026-12-30，基于 `09ba8f1`。正式项目使用 [SharpJs.Sdk](docs/SDK.md)。[SharpJs.targets](src/SharpJs.Sdk/build/SharpJs.targets) 将工程选择的实现目录、NuGet 资产、目标框架、RID 和模块项交给 [CompileModules](src/SharpJs.Sdk/CompileModules.cs)，直接在 MSBuild 内运行。编译器不推测宿主运行时。对照测试使用 [TestRuntime](tests/Infrastructure/TestRuntime.cs) 指向实际运行参考代码的 CoreCLR。[测试 CLI](tests/SharpJs.Cli/) 保留 IL、可达闭包和发射复现。[SharpJs.Manifest](scripts/SharpJs.Manifest/) 独立生成签名和绑定骨架。两者均不进入 SDK 包。

在 Linux x64 上使用 SDK 11.0.101 和 CoreCLR 11.0.1 构建。已在隔离缓存中只从本地包源还原两个包，验证包含空格的目录、顶层等待、增量跳过、删除后重建、源码映射、分析器检查和 `dotnet clean`。普通发布和跳过构建的发布都保留模块目录，排除用户文件与缓存清单。循环依赖报 `SJS0013`，先前脚本与摘要未变。对应[集成测试](tests/SharpJs.Compiler.Tests/SdkIntegrationTests.cs)和[本地示例](samples/Greetings/Greetings.csproj)，没有向外部推送包。独立部署的 Release 编译器配合当前源码重建的 Debug Web 与 BCL，Node 26.15.1 执行发布模块，整数除法、无符号返回和字符入站分别得到 `-2`、`4294967295`、`66`。

## 白名单优化与评审修复

2026-12-30，基于 `09ba8f1`。白名单优化是通用 ILAst 变换之后的固定编译阶段。所有入口使用同一管线。优化范围由编译器外部的 [BCL 模块](src/SharpJs.BCL/module/)逐步增加声明，生成器构建索引，优化器核对目标身份、签名和实际行为。[新增重载的回归](tests/SharpJs.Compiler.Tests/WhitelistOptimizationTests.cs)验证既有规则保持生效、新重载单独命中、相邻重载保留实现，并核对脚本字节数、声明和最终依赖。

评审条目和对应回归见[修复记录](docs/AUDIT-REMEDIATION.md)。以下各节保留历史构建的试验条件和测量值。早期的优化配置对照只适用于当时版本，当前复验以[路线图命令](ROADMAP.md#复现与验证命令)为准。

## 统一自举模块

2026-12-29，基于 `aa6dfd6`。本轮在 Linux x64 使用 SDK 11.0.101、CoreCLR 11.0.1、ILSpy 11.3.0.10298、Roslyn 5.13.0、LibNode 26.3.28 和 Node 26.15.1。执行[路线图复验命令](ROADMAP.md#复现与验证命令)，本地输出在 `out/values/bcl-final/`。下方各节保留当时的验证范围和数据。

[SharpJs.BCL](src/SharpJs.BCL/module/) 按职责承载自举方法和 CIL 操作。内部契约位于 [Contracts](src/SharpJs.BCL/Contracts/)，只有编译器、生成器与内部测试获得友元访问。[生成器](src/SharpJs.BCL.Generator/BindingDeclarationReader.cs)记录 51 个模块、47 个类型、701 条成员声明、170 个操作、12 个优化候选及 2 个排除项。模块路径、导出名和实现方法令牌由声明方决定。业务入口的引用图保持不变。部署时应保留入口和 `bcl/` 下实际导入的相对目录。

[模块测试](tests/SharpJs.Compiler.Tests/BootstrapModuleTests.cs)验证同一私有方法可同时承载成员和指令操作，导入重名时共享状态，跨模块回调时保留辅助类型，带顶层 await 的环报错。[模块链接测试](tests/SharpJs.Compiler.Tests/M12ModuleLinkTests.cs)检查跨文件递归的保留与裁剪，以及仅为求值而保留的导入。[查询](tests/conformance/language/linq/QuerySingle.cs)和[迭代器](tests/conformance/language/async-iterators/IteratorCompletion.cs)另行验证游标、副作用和清理顺序。

| 检查 | 本轮结果 |
| --- | --- |
| Release 构建与测试 | 0 警告，0 错误。Compiler 4,862 项、Analyzer 25 项，合计 4,887 项全部通过 |
| CoreCLR 和 LibNode | 优化与 Source Map 独立开关共四种配置，每种 27 组、3,339 步。结果、模块图、声明和同版确定性通过 |
| 实际生成的 JS | 开启优化 299 个模块、1,533,208 字节，关闭优化 303 个模块、1,541,401 字节。两种配置的映射数均与模块数一致。8 份 JS 黄金文件复验无差异 |
| ILAst 与 ESTree | 连续两次测量 3,733 个方法体，JSONL 字节一致。语料命中 90 种节点，合并测试后 [98/98](docs/ILAST-NODE-WITNESSES.tsv) |
| 语言与集成 | 348/348 个语言样本通过。大型应用、真实库和独立 Node 均与 CoreCLR 一致 |
| IL 对照 | 语法自检通过。35 个 DLL、23,950 个方法、313,992 条指令、411 个异常区域，零差异、零未验证 |
| 同步与审计 | Jazor `10dc49ac` 的 BCL 和 ECMAScript 同步检查、框架资源检查、Web 映射与采集器测试通过。重新生成 350 份 WebIDL 输入，目录无差异。契约审计零违规 |
| 工具分发 | 对 Web、BCL、Compiler 设置 `-p:IsPackable=true` 仅作本地打包验证。空缓存安装后，Greetings 与 ReadableStructures 的 API 产物和发布版 CLI 一致，含 Source Map。Node 执行得到 `Hello, SharpJs` |

**尚未通过的门槛。** 使用仓库的 `coverage.settings.xml` 和 `check-coverage.cs` 复验，4,862 项编译器测试通过。Linux 行覆盖率 95.71%（16,277/17,006），分支覆盖率 89.76%（19,746/21,999），分支低于 95% 门槛。未调整阈值。以上为本机结果，本轮没有复验 Windows 或浏览器。

## 闭合比较与迭代器清理

2026-12-28，基于 `c599f1d`。Linux x64、SDK 11.0.101、CoreCLR 11.0.1、ILSpy 11.3.0.10298、Roslyn 5.13.0、LibNode 26.3.28、独立 Node 26.15.1、Firefox 162。执行[复验命令](ROADMAP.md#复现与验证命令)，本地结果在 `out/values/final/`，比较基线在 `out/boxed/final/`。JS 大小包含所有生成依赖，排除驱动、映射和声明。

| 同一输入 | 基线字节 | 本轮字节 | 实际生成结构 |
| --- | ---: | ---: | --- |
| 27 组差分，开启优化 | 1,468,552 | 1,451,815 | 132 个模块。直接 `EnsureNotNull` 调用从 504 处降到 451 处，`Clone` 从 180 处增至 195 处 |
| 27 组差分，关闭优化 | 1,470,482 | 1,453,745 | 同样减少 16,737 字节。两组均无状态分派循环和槽声明 |
| [RecordObject](tests/conformance/language/objects-members/RecordObject.cs) | 33,154 | 37,485 | 入口从 7,022 降至 6,983 字节。通用散列依赖包含 Guid、decimal、浮点和委托，运行时从 22,263 增至 26,699 字节 |
| 浏览器样本 | 30,003 | 32,227 | `host.mjs` 10,355 字节，自举依赖 21,872 字节。保留字面量和可变值复制边界 |

**比较和存储。** [生成结构回归](tests/SharpJs.Compiler.Tests/Translation/ValueDispatchTests.cs)覆盖了闭合类型、装箱与对象虚槽。集合用原键保留枚举身份，按声明类型比较冲突链。字典查找只写一次输出槽，不读取该槽的旧值。后续实参经 `ref` 改写泛型接收者时，引用类型先保存原引用，值类型取更新后的存储。新增直接复制位置都在运行时模块，涉及比较器的值参数、可空元组分量、键散列及装箱。调用点数不能代表实际执行次数。

**挂起和清理。** [同步迭代器](tests/conformance/language/async-iterators/IteratorCleanup.cs)在输入 −1、0、3 时两端均返回 42、43、46。嵌套清理的提前退出轨迹是 135，正常完成是 12345。下列片段来自生成的 `probe.js`。Node 的 `SourceMap.findEntry` 验证了两个清理块、同偏移的调用、异常和复合赋值。跨模块导入和显式禁项另见[状态机回归](tests/SharpJs.Compiler.Tests/StateMachineAdoptionTests.cs)。

```js
function Nested() {
  return { [Symbol.iterator]: () => function*() {
    try {
      try {
        yield Next(1);
        yield Next(2);
      } finally {
        Next(3);
      }
      yield Next(4);
    } finally {
      Next(5);
    }
  }() };
}
```

**接口与边界。** 内部 `JazorAttribute` 的 `Context`、`ComparisonType`、`Compare`、`Comparer` 和 `OutDefault` 由声明生成器验证。元组布局包含复制、可空和散列范围。编译器和自举模块需一起构建。未增加业务特性。同步迭代器的原生恢复仍限于可验证的静态非泛型入口和受支持的参数。清理调用无法关联到唯一原方法时仍有诊断。[任务回归](tests/SharpJs.Compiler.Tests/Translation/SuspensionTests.cs)覆盖普通任务包装、默认值和取消回调，尚未接入 `IValueTaskSource` 或阻塞式等待。

| 检查 | 结果 |
| --- | --- |
| Release 与回归 | 0 警告、0 错误。编译器 4,713 项、分析器 25 项，共 4,738 项通过，0 跳过 |
| 差分与生成质量 | 优化与 Source Map 四种组合各 27 组、3,339 步。模块图、声明、确定性、132 份映射配对和 JS 快照均通过。两份 ESTree 度量逐字节一致，3,583 个方法体，语料访问有效 ILSpy 节点 90/98，合并回归后 98/98 |
| 独立对照 | 语言样本 318/318。大应用与 Fastenshtein 各三轮、独立 Node 通过。自检和 36 个 DLL、23,913 个方法、311,602 条指令、407 个异常区域对照无差异、无未核对项 |
| Web 与契约 | 审计 386 个文件，0 违规。资源和 Jazor 同步检查通过。WebRef 采集器 2 项通过，350 个 WebIDL 文件再生无差异。404 个枚举、575 个必填字段，两种配置各执行 1,822 个导出及 472 个联合类型的 1,447 个隐式转换。复用浏览器输入 DLL 重新发射，Firefox 两种配置各 14 项通过，含 `document.all` 和假值 |
| Linux 动态覆盖率 | 4,713 项编译器测试通过。行 95.51%（15,722/16,461），分支 89.34%（18,790/21,032）。分支低于 95%，门禁未通过。未在其他操作系统上测量 |

## 装箱分派与值存储

2026-12-28，基于 `baab3c6`。Linux x64、SDK 11.0.101、CoreCLR 11.0.1、ILSpy 11.3.0.10298、Roslyn 5.13.0、LibNode 26.3.28、独立 Node 26.15.1、Firefox 162。使用[复验命令](ROADMAP.md#复现与验证命令)，本地输出 `out/boxed/final/`，比较基线 `out/receiver/final/`。以下字节数含入口及所有生成的 JS 依赖，排除测试驱动、映射和声明。

| 同一输入 | 基线字节 | 本轮字节 | 实际生成结构 |
| --- | ---: | ---: | --- |
| 27 组差分，开启优化 | 1,543,043 | 1,468,552 | 132 个模块。直接调用 `Clone` 从 384 处降到 180 处，`EnsureNotNull` 从 716 处降到 504 处 |
| 27 组差分，关闭优化 | 1,544,973 | 1,470,482 | 同样减少 74,491 字节。两组均无状态分派循环或槽声明 |
| [RecordObject](tests/conformance/language/objects-members/RecordObject.cs) | 35,719 | 33,154 | 入口从 8,745 降至 7,022 字节。仅来源未知的 `object.Equals` 参数保留虚槽探测，两个已知箱直接调用重写 |
| 浏览器样本 | 34,191 | 30,003 | `host.mjs` 10,418 字节，自举依赖 19,585 字节。`Options` 返回对象字面量，`Mutable` 仅在副本边界调用 `Clone` |

**取址时机。** [BoxedDispatch](tests/conformance/language/objects-members/BoxedDispatch.cs) 的嵌套结构体可直接使用数组内的存储。下标只计算一次，判空和越界检查先于第二次 `Mark`。当后续实参改变 Span 窗口时，仍需延迟读取。见[结构断言和执行回归](tests/SharpJs.Compiler.Tests/Translation/BoxedDispatchTests.cs)。

```js
function Update(array, index) {
  return GetArrayElement(array, Mark(1, index), false).Inner.Add__int32(Mark(2, 7));
}
```

**值语义。** [StructStorage](tests/conformance/language/objects-members/StructStorage.cs) 和 [InlineStorage](tests/conformance/language/objects-members/InlineStorage.cs) 检查整体写回后已取得的字段地址、元素地址及 Span。[TupleStorage](tests/conformance/language/records-tuples/TupleStorage.cs) 同时检查引用身份、可空载荷和第八项的嵌套元组。曾在写回后得到 `[-100,-100,-100]`，按闭合字段区分复制方式后与 CoreCLR 同为 `[19,20,23]`。[AggregateDefaults](tests/conformance/language/objects-members/AggregateDefaults.cs) 覆盖默认布局和间接静态初始化，[ClosedDispatch](tests/conformance/language/objects-members/ClosedDispatch.cs) 检查闭合泛型分派。

**接口变更。** 工具使用的 `IrNewArray` 用 `Dimensions` 和 `ElementDefault` 描述维度与元素默认值，移除 `IrRuntimeCall.StructFactory`。可取址操作共享 `IrStorageAddress`。运行时的元组构造协议接收字段复制掩码与实际元素数组。编译器和自举模块需一起重新构建。

| 检查 | 结果 |
| --- | --- |
| Release 与回归 | 0 警告、0 错误，编译器 4,585 项、分析器 25 项，共 4,610 项通过，0 跳过 |
| 差分与生成质量 | 优化与 Source Map 四种组合各 27 组、3,339 步通过。模块图、声明、确定性均通过。两份 ESTree 度量逐字节一致，3,436 个方法体，语料访问有效 ILSpy 节点 90/98，合并回归后 98/98 |
| 独立对照 | 语言样本 296/296。大应用与 Fastenshtein 各三轮、独立 Node 通过。自检和 36 个 DLL、23,836 个方法、310,190 条指令、406 个异常区域对照无差异、无未核对项 |
| Web 与契约 | 审计 382 个文件，0 违规。资源和 Jazor 同步检查通过。WebRef 采集器 2 项通过，350 个 WebIDL 文件再生无差异。404 个枚举、575 个必填字段，两种配置各执行 1,822 个导出及 472 个联合类型的 1,447 个隐式转换。复用上轮的浏览器输入 DLL，重新发射，Firefox 两种配置各 12 项通过 |
| Linux 动态覆盖率 | 4,585 项编译器测试通过。行 95.38%（15,142/15,876），分支 89.01%（17,956/20,172）。分支低于 95%，门禁未通过。本轮未在其他操作系统上测量 |

## 记录分派与数值文本

2026-12-28，基于 `b587bf9`。按 [GOAL §10](GOAL.md#10-验证体系) 同时检查最终 JS、模块依赖与执行结果。下列输出位于本地 `out/receiver/final/`。对照组保留在 `out/record-work/` 和 `out/receiver/`，均未纳入源码。

**实际输出。** [记录回归](tests/SharpJs.Compiler.Tests/WebProjectionTests.cs)按导出函数检查分派。已知接收者可以直接调用记录的重写，装箱整数不探测无关记录的虚槽，未知来源、混合来源和经 `ref` 改写的值仍可调用正确实现。[整数和枚举回归](tests/SharpJs.Compiler.Tests/ScalarTextEmissionTests.cs)在四种配置下解析模块，检查导入、共享表、64 位掩码和初始化顺序，并执行数组越界、空引用及别名写回用例。

以下函数依次取自 `receivers/equal/host.mjs`、`language/IntegerText/probe.js` 和 `language/BoxedEnumText/probe.js`。

```js
export function Literal() {
  return { X: 3 };
}
export function Test(n) {
  n = n | 0;
  const a2 = $Test_A.$new__int32(n);
  const a = $Test_A.$new__int32(n);
  return Boolean(a2.Equals__object(a));
}

function Constrained__G_uint32(value) {
  return String(value >>> 0);
}
function Constrained__G_uint64(value) {
  return String(BigInt.asUintN(64, value));
}

function ViaGeneric__G_System_2EDayOfWeek(value) {
  return EnumToString(value, $enum$System_2EDayOfWeek);
}
```

**成本。** 按字节计入各样本入口和所有生成的 JS 依赖，排除测试驱动、声明与映射。新样本在上轮不支持，比较起点为本轮首次可执行实现。

| 输入 | 对照输出 | 对照字节 | 本轮字节 | JS 检查 |
| --- | --- | ---: | ---: | --- |
| 差分语料，开启优化 | `record-work/plain` | 1,599,018 | 1,543,043 | 132 个模块。简单属性赋值去掉多余的箭头函数封装，保留有副作用实参的快照 |
| 差分语料，关闭优化 | `record-work/baseline` | 1,600,948 | 1,544,973 | 132 个模块。两种设置均减少 55,975 字节 |
| [RecordObject](tests/conformance/language/objects-members/RecordObject.cs) | `record-work/language` | 40,489 | 35,719 | 入口从 12,043 降至 8,745 字节。虚槽探测从 17 处降到 3 处，剩余为一个未知参数和两个装箱结构体调用 |
| [IntegerText](tests/conformance/language/bcl/IntegerText.cs) | `receiver/newcases` | 19,817 | 16,983 | 10 种整数的无参调用按位宽和符号输出。一次性的局部取址不生成读写闭包 |
| [BoxedEnumText](tests/conformance/language/enums/BoxedEnumText.cs) | `receiver/enums` | 22,735 | 18,620 | 三个具体枚举各有一份表。装箱不创建委托，格式化不再拆分字符串 |

独立 Node 还执行了 11 个小型探针。仅一次枚举格式化时，共享表使入口从 419 增至 683 字节，运行时从 10,206 降至 7,126 字节，含字符串模块共从 11,006 降至 8,190 字节。对照目录为 `out/receiver/round3/enum/`。同轮整数探针从 1,248 降至 587 字节，已无运行时模块。

**复验环境。** Linux x64、SDK 11.0.101、CoreCLR 11.0.1、ILSpy 11.3.0.10298、Roslyn 5.13.0、LibNode 26.3.28、独立 Node 26.15.1、Firefox 162。执行[路线图命令](ROADMAP.md#复现与验证命令)，Jazor 手写声明按下节命令核对 `10dc49ac`。浏览器用 CLI 重新编译上轮的 `browser-on/Probe.dll`，分别开启和关闭优化，由临时回环 HTTP 服务提供模块。

| 检查 | 结果 |
| --- | --- |
| Release 与回归 | 0 警告、0 错误。定向 54 项通过。全量编译器 4,548 项、分析器 25 项，共 4,573 项通过，0 跳过 |
| 差分与生成质量 | 优化与 Source Map 四种组合各 27 组、3,339 步通过。模块图、声明和确定性通过。两次 ESTree 度量的 3,422 个方法体逐字节一致。语料访问 90/98 种有效 ILSpy 节点，合并回归后 98/98 |
| 独立对照 | 语言样本 290/290。大应用与 Fastenshtein 各三轮及独立 Node 复验通过。IL 自检与 36 个 DLL、23,832 个方法、310,227 条指令、406 个异常区域对照通过，0 差异、0 未核对 |
| 声明与 Web | 契约审计 381 个文件、0 违规。框架资源与 34 个手写文件同步。采集器自测 2 项通过，350 个 WebIDL 输入离线再生无差异。核对 404 个枚举与 575 个必填字段。两种配置各执行 1,822 个枚举导出和 472 个联合类型的 1,447 个隐式转换。无头 Firefox 各通过 12 项，包括 Intl 选项、DOM 事件、值复制与空引用 |
| 串行动态插桩 | 编译器 4,548 项全部通过。行 14,766 / 15,522（95.13%），分支 17,275 / 19,464（88.75%）。**分支未达到 95%，覆盖率门禁失败**。本地报告为 `TestResults/receiver-final.cobertura.xml` |

**范围。** `int.ToString("X")` 仍报 `SJS0009`。无参格式化的结果不能推及所有插值、格式与区域参数，也未验证 64 位枚举的公开 JS 数值边界。本轮未重跑全量 BCL 探测，未在 Windows、macOS 或 ARM 上复验。

## 记录投影复验

2026-12-28，基于 `c06f5d3`。当前规则见[记录投影](docs/JAZOR-ECMASCRIPT-REUSE.md#记录投影)。[回归样例](tests/SharpJs.Compiler.Tests/WebProjectionTests.cs)在开启和关闭可选优化时检查 JS 自有键、异常顺序、引用身份和值复制。[语言对照](tests/conformance/language/objects-members/RecordObject.cs)覆盖经 `object` 调用的相等比较、散列和格式化，以及结构体直接调用与装箱后的重写。

**已复现并修正的行为**

| 输入 | 修正前 | 当前结果 |
| --- | --- | --- |
| 记录中未显式赋值的 `int` 自动属性 | 读取为 `undefined` | 读取为 `0`。另验证布尔、引用、嵌套值类型、文本枚举及可空枚举 |
| 在空引用上使用 `with` 或属性访问器 | 展开时未抛异常，读取时抛 JS `TypeError` | 可捕获 `NullReferenceException`，`with` 的初始化表达式尚未执行 |
| 读取展开前的原对象、把 `object` 属性拆箱、判断运行时类型 | 读取失败、拆箱失败或类型不匹配 | 对需要原始存储、分派和类型身份的业务记录保留托管布局 |
| 只设置 `Intl.NumberFormatOptions.LocaleMatcher` | 另有 16 个值为 `undefined` 的自有键，`Options()` 函数为 2,504 字节 | 只有 `localeMatcher`。两种配置的函数均为 70 字节，按函数声明至右花括号含换行计 |

**实现范围。** WebIDL 的 233 个分组工厂共用主构造器的记录投影，删除对应的内联模板。构造时省略可选空值，`with` 重置时删除副本的键。非空默认参数在编译为 CIL 时已补齐。该版本能排除受约束的元组散列对其他记录的影响，多来源虚调用的后续改进见[记录分派与数值文本](#记录分派与数值文本)。

**复验环境。** Linux x64、SDK 11.0.101、CoreCLR 11.0.1、ILSpy 11.3.0.10298、Roslyn 5.13.0、LibNode 26.3.28、独立 Node 26.15.1、Firefox 162。执行[路线图命令](ROADMAP.md#复现与验证命令)，输出根目录为本地 `out/record-work/`，手写声明用 `dotnet run --file scripts/csharp/sync-ecmascript.cs -c Release -- --check ../Jazor/src/ECMAScript/internal` 核对 Jazor `10dc49ac`。

| 检查 | 结果 |
| --- | --- |
| Release 与回归 | 0 警告、0 错误。编译器 4,527 项、分析器 25 项，合计 4,552 项通过，无跳过 |
| 声明与生成 | 契约审计 381 个文件、0 违规。框架资源和 34 个手写文件同步检查通过。采集器自测 2 项通过，从 350 个 WebIDL 文件的清单再生 22 个文件逐字节一致 |
| Web 专项 | 核对 404 个枚举和 575 个必填字段。开关优化各执行 1,822 个枚举导出和 472 个联合类型的 1,447 个隐式转换。临时回环 HTTP 服务在无头 Firefox 上各运行 12 项检查，包含 `Intl.NumberFormat` 和 DOM 事件的 `passive` 选项，24/24 通过。结果见本地 `browser-on/firefox.json` 和 `browser-off/firefox.json` |
| 差分与生成质量 | 优化与 Source Map 四种组合各 27 组、3,339 步通过。模块图、声明、确定性通过。两次 ESTree 度量的 3,423 个方法体结果一致，语料访问 90/98 种有效 ILSpy 节点，合并回归后 98/98 |
| 独立对照 | 语言样本 288/288。大应用和 Fastenshtein 各三轮通过，独立 Node 复验一致。IL 自检及 36 个 DLL、23,829 个方法、310,210 条指令、406 个异常区域对照通过，0 差异、0 未核对 |
| 串行动态插桩 | 4,527 项编译器测试通过。`RecordProjection` 行 98.21%、分支 96.63%。编译器整体行 14,631 / 15,377（95.15%），分支 17,087 / 19,258（88.73%）。**整体分支未达 95%**。报告在 `TestResults/record-final.cobertura.xml` |

**产物成本。** 开关优化各 132 个模块，JS 分别为 1,599,018 和 1,600,948 字节。相对上轮 `out/host-scope/` 各增加 2,689 字节。装箱身份处理分布在 25 个语料的 自举产物中，`m12-types` 删除两个多余的虚调用桥。现有差分语料不包含上述 `Options()` 探针。

**当时的缺口。** `System.Int32::ToString()` 在 `IL_0002` 报 `SJS0009`。无参重载已在[后续复验](#记录分派与数值文本)中通过。

## 宿主作用域

2026-12-28，基于 `a8a7cf9`，参照 Jazor `10dc49ac`。平台清单生成器和编译器共用 [HostDeclaration](src/SharpJs.Compiler/Metadata/HostDeclaration.cs)。最外层的 `[Realm]` 同时确定原生作用域和名称起点。`Global` 显式命名为 `globalThis`。`Intl` 和 `JSON` 分别移除 19 处和 2 处嵌套标记。[回归测试](tests/SharpJs.Compiler.Tests/WebProjectionTests.cs)区分具名构造器、仅由实例访问的结果对象、枚举、选项记录、委托和扩展辅助类型。

**调用方变更。** 删除公开的 `BoundaryAttribute`。使用过它的业务代码需移除标注并重新编译。`[Realm]` 和 `[Pack]` 现已公开。编译器仍只在已核实的 `SharpJs.Web` 映像中解释宿主声明，见[业务程序集对照](tests/SharpJs.Compiler.Tests/Translation/ContractTests.cs)。

**对照。** 用临时 C# 程序读取改动前后的 Release 程序集，按元数据全名对照旧版直接标记与新版作用域解析结果。新版有 1,742 个根。两版均识别 1,763 个宿主，63 条具名路径逐项相同。生成清单的 49 个全局名一致。公开类型、方法和字段的签名集合仅移除上述特性和它的构造函数。

**复验。** Linux x64、SDK 11.0.101、CoreCLR 11.0.1、ILSpy 11.3.0.10298、LibNode 26.3.28。执行[路线图命令](ROADMAP.md#复现与验证命令)，手写声明按下节命令核对。日志在本地 `out/host-scope/`。

| 检查 | 结果 |
| --- | --- |
| Release 与回归 | 构建 0 警告、0 错误。编译器 4,521 项、分析器 25 项，合计 4,546 项通过，无跳过 |
| 同步与 Web | 契约审计 382 个文件、0 违规。框架资源和 34 个手写同步文件核对通过。采集器自测 2 项通过，离线再生 22 个文件逐字节一致。两种优化配置各执行 1,822 个枚举导出和 472 个联合类型的 1,447 个隐式转换 |
| 产物与差分 | 四种配置各 27 组、3,339 步通过。开关优化各 132 个模块，JS 及声明与上轮输出逐字节一致。两次 ESTree 度量的 3,423 个方法体结果相同，合并回归访问 98/98 种有效 ILSpy 节点 |
| 独立对照 | 语言样本 287/287。大应用和 Fastenshtein 各三轮通过，独立 Node 结果一致。IL 自检及 36 个 DLL 对照通过，23,828 个方法、310,123 条指令、406 个异常区域，0 差异、0 未核对 |
| 串行动态插桩 | 编译器 4,521 项通过。`HostDeclaration` 行和分支均 100%。编译器整体行 14,495 / 15,239（95.12%），分支 16,801 / 18,974（88.55%）。**分支未达 95%**。报告为 `TestResults/host-scope.cobertura.xml` |

**范围。** 重新编译上轮 Firefox 的 32 组样例，两种配置共生成 154 个文件，与上轮对应文件逐字节一致。旧输出目录另有两份入口未引用的自举产物。当时未重跑浏览器。该版本的选项记录会保留部分值为 `undefined` 的自有属性，后续修复和浏览器检查见[记录投影复验](#记录投影复验)。

## Web 原生映射与结构化记录

2026-12-28，基于 `4fabefe`，参照 Jazor `10dc49ac`。业务程序集仍只引用 `SharpJs.Web`。见[声明归属](docs/JAZOR-ECMASCRIPT-REUSE.md#原生声明的归属)及[业务引用测试](tests/SharpJs.Analyzer.Tests/AnalyzerTests.cs)。

**成员解析。** [WebProjection](src/SharpJs.Compiler/Metadata/WebProjection.cs) 核实平台映像和内部宿主标记，按成员决定如何处理调用。`Global.TypeOf` 在调用处投影，`Global.GetAwaiter` 的实现进入 ILSpy。虚调用由接收者和虚槽共同解析。继承的静态方法从 `where TArray : TypedArray<T, TArray>` 取得具体构造器。传给 `BigInt64Array.Of` 的原生值在数组写入、切片和复制时保留原值，向 `BigInt[]` 写入日期仍抛出类型不匹配异常。

**边界表示。** 枚举在 CIL 中保留整数，`[String]` 控制 JS 文本表示，成员的 `[Wire]` 可指定空串。验证了可空值、数组参数或返回值、异步返回、跨模块标量字段和原生调用。`Intl.RelativeTimeFormat` 的构造及 `day` 参数已与 JS 直接调用对照。[纯数据记录](src/SharpJs.Compiler/Ir/Decompiler/RecordProjection.cs)支持对象字面量、按顺序展开和 `with` 浅复制。额外的构造逻辑或已使用的托管相等性需要保留托管布局。

**调用方变更。** 请重新编译依赖 Web 声明的程序集。`ArrayBufferOption` 从 record struct 改为 record class。`PromiseResult` 和泛型版本移除了 `IAsyncResult` 和同步等待占位成员，调用方直接使用 `await`。生成的联合类型使用 readonly struct，构造、转换和读取按实际 JS 值投影。字典的继承、必填性和形参顺序有调整，已有的位置参数调用应核对原义，优先采用命名参数。

**复验。** Linux x64，SDK 11.0.101、CoreCLR 11.0.1、ILSpy 11.3.0.10298、Roslyn 5.12.0、LibNode 26.3.28（Node 26.15.0）、独立 Node 26.15.1 和 Firefox 162。执行[路线图命令](ROADMAP.md#复现与验证命令)，本地输出根目录为 `out/web-work/`。采集使用 `--skip-spec-prose` 跳过在线规范正文，锁定 `@webref/idl@3.88.3`。手写声明另执行 `dotnet run --file scripts/csharp/sync-ecmascript.cs -c Release -- --check ../Jazor/src/ECMAScript/internal`。

| 检查 | 结果 |
| --- | --- |
| Release 与回归 | 构建 0 警告、0 错误。编译器 4,518 项、分析器 25 项，合计 4,543 项通过，无跳过 |
| 生成与审计 | ECMAScript 同步 34 个文件，框架资源检查通过。契约审计 382 个文件、0 违规。采集器自测 2 项通过。[清单](src/SharpJs.Web/webidl/webidl.inventory.md)含 350 个文件、3,730 条声明，离线再生成 22 个 C# 文件逐字节一致 |
| [Web 专项](scripts/csharp/check-web.cs) | 核对清单中的 404 个枚举和 575 个必填字段。开关优化各执行 1,822 个枚举导出及 472 个联合类型的 1,447 个隐式转换，同时核对枚举的类型声明。已接入 CI |
| [原生调用](tests/SharpJs.Compiler.Tests/WebProjectionTests.cs) | 遍历宿主上公开的无方法体成员，校验模板、原生投影和泛型基类的闭合实例。在 LibNode 验证 Promise、异步遍历提前退出、集合、虚调用、WebIDL 字典、枚举、事件及 WebAssembly 等样例 |
| 浏览器抽查 | 本地临时工具用回环 HTTP 服务向无头 Firefox 提供实际编译产物。31 个已有样例加 1 个流异步遍历样例，两种配置合计 64/64 通过。其中 6 组还与浏览器内直接 JS 调用对照。证据在 `firefox.json`，浏览器抽查未纳入 CI |
| 差分和生成质量 | CoreCLR 对 LibNode 的优化与 Source Map 四种组合各 27 组、3,339 步，模块图、声明和确定性均通过。两种优化配置各 132 个模块，含依赖的 JS 从 1,598,259 降至 1,596,329 字节。两次 ESTree 度量的 3,423 个方法体结果逐字节一致，语料访问 90/98 种有效 ILSpy 节点，合并回归后 98/98 |
| 独立对照 | 语言样本 287/287。大应用和 Fastenshtein 各三轮通过，独立 Node 复验一致。IL 语料自检通过，36 个 DLL、23,829 个方法、310,126 条指令、406 个异常区域，0 差异、0 未核对 |
| 串行动态插桩 | 4,518 项编译器测试通过。行 14,487 / 15,231（95.12%），分支 16,789 / 18,962（88.54%）。**分支未达 95%**，分母不变时还需覆盖 1,225 个分支。报告为 `TestResults/web-projections.cobertura.xml` |

**已知边界。** 声明检查不能证明每个重载均在浏览器中可执行。没有跨浏览器、跨 JS 全局环境或 Windows、macOS、ARM 的本地复验。JS 形状相同的联合分支无法无损区分。结构化记录数组缺少名义构造器，只按对象形态检查。公开可变枚举数组字段保留引用身份，不复制为文本数组。装箱枚举和 `System.Enum` 的格式化另见[后续复验](#记录分派与数值文本)。

## 工程输入与调用点映射

2026-12-28，基于 `99d1de1`，参照 Jazor `10dc49ac`。[工程目标](src/SharpJs.Sdk/build/SharpJs.targets)当时向 CLI 传入共享框架，后者从入口目录、显式引用和工程资产组织输入。直接使用编译器库时，调用方通过 [AssemblySet.Open](src/SharpJs.Compiler/Metadata/AssemblySet.cs) 提供依赖目录。[ILSpy 解析器](src/SharpJs.Compiler/Ir/Decompiler/ILSpyImageResolver.cs)借用同一批映像，按同一顺序核对程序集名和显式公钥标记。只为构建类型系统而打开的映像不会增加业务入口。没有 IL 的声明自身没有 ILAst。宿主和 VM 的映射解释调用方已有的操作。

**框架实现。** 在 .NET 11.0.1 上逐项检查原有的 22 个条件适配。全部有托管 IL，提供工程引用时没有一项使用备用实现。已删除这 22 项、备用算法、同步清单字段、生成与查找分支，以及为缺少框架引用准备的委托和内联数组表。复用同一份测试 DLL 执行两次 `emit --verbose`，对照当时的两种配置。两次的 22 个重载均进入 ILSpy。开启优化命中 10 个不同签名的 12 个调用点，关闭后为 0。四个整数极值和六个浮点判断只进入优化索引。详见[基础实现和优化的对照](tests/SharpJs.Compiler.Tests/WhitelistOptimizationTests.cs)。

**平台与白名单。** [Web 映射](docs/JAZOR-ECMASCRIPT-REUSE.md#js-原生映射)依据已核实的声明处理宿主访问。`Console.Log` 与 `Global.Clear` 使用 Web 扩展，`Console.WriteLine` 与 `Console.Clear` 使用 [ConsoleModule](src/SharpJs.BCL/module/ConsoleModule.cs)。单独编译 `Console.WriteLine($"{a}bbbb")` 的整数样例，输出 ``console.log(`${a}bbbb`);``，无导入。[输出差分](tests/differential/README.md#用例清单-casetxt-格式)另核对空行、整数边界、`null` 字符串、百分号、正文换行和插值。

**内部声明。** `Op.Compile` 从 225 个签名减到 64 个，涉及[异常构造、状态机启动与等待、对象字符串转换](docs/WHITELIST-DESIGN.md#需要编译器介入的成员)。运行时的 287 条 `Import` 由声明方提供实现，包括纯操作和默认值工厂。删除独立运行时操作特性。生成表含 336 个核心成员和 229 个运行时成员，另有 10 个优化候选和 2 个排除项。

**调用方变更。** 删除 `SharpJs.Web.Console`、`SharpJs.Web.Math`、`SharpJs.Web.Object` 和 `SharpJs.Web.String` 四个公开类型。显式引用这些类型的业务代码需要按成员语义改用 .NET 类型、通过 `using SharpJs.Web` 引入的 `Global` 扩展或相应的原生声明，然后重新编译。业务项目仍只需引用 `SharpJs.Web`。

编译器库删除了公开的 `BindingEntry.Fallback` 和已由常规声明接管的部分 `SharpJs.Compiler.Ir.RuntimeOp` 枚举项，保留其余编号。使用已删除成员的调用方需要修改后重新编译。当时的 MSBuild 目标由 CLI 加载共享框架。当前入口见[SDK 使用说明](docs/SDK.md)。

本地为 Linux x64、SDK 11.0.101、CoreCLR 11.0.1、ILSpy 11.3.0.10298、LibNode 26.3.28（Node 26.15.0）和独立 Node 26.15.1。按[路线图命令](ROADMAP.md#复现与验证命令)复验。运行记录在本地 `out/web-check/`，包括 `full17.log`、`emit17.log` 和四种差分配置的日志。

| 检查 | 本地结果 |
| --- | --- |
| Release 构建与回归 | 0 警告、0 错误。编译器 4,509 项、分析器 25 项，合计 4,534 项通过，无跳过 |
| CoreCLR 与 LibNode | 优化和 Source Map 四种组合各 27 组、3,339 步，模块图、类型声明和确定性均通过。语言样本 287/287。大应用和 Fastenshtein 各三轮，独立 Node 复验一致 |
| 输出与结构 | 关闭和开启优化均为 132 个模块。含依赖的 JS 从 1,571,744 降至 1,569,814 字节，减少 1,930 字节。两次 ESTree 度量的 3,350 个方法体逐字节一致。语料访问 90/98 种有效节点，合并回归后 98/98 |
| IL 对照 | 语料自检通过。36 个 DLL、26,687 个方法、319,483 条指令、405 个异常区域，0 差异、0 未核对 |
| 生成与契约 | 契约审计 375 个文件、0 违规。资源、BCL 和 ECMAScript 同步检查通过。离线再生成 332 份 WebIDL 输入，生成目录无差异 |
| 串行动态插桩 | 4,509 项编译器测试通过。行 14,173 / 14,910（95.06%），分支 16,273 / 18,439（88.25%）。**分支未达 95%**，按本次分母仍需覆盖 1,245 个分支。报告为 `TestResults/web17.cobertura.xml` |

**历史范围。** 当时清点的 13,575 个无方法体成员有 51 个未直接映射。此后部分成员有了托管实现，部分占位声明已删除，分母随之变化。当前验证见[Web 原生映射与结构化记录](#web-原生映射与结构化记录)。

## 前端依赖与框架内建方法

2026-12-28，基于 `85f6df1`。旧的框架检查又遍历了一次方法的引用站点，动态绑定和导入规划也分别遍历了恢复后的函数。现在[方法会话](src/SharpJs.Compiler/Ir/Decompiler/ILAstSession.cs)共享原始站点、成员、局部量和 `calli` 签名。[节点检查](src/SharpJs.Compiler/Ir/Decompiler/ILAstPipeline.cs)同时记录动态站点和合成操作的依赖。[翻译管线](src/SharpJs.Compiler/Ir/StructuredMethodPipeline.cs)只消费已登记的树和绑定，运行时字段随调用依赖一起收集。独立预览、完整检查视图、多个泛型实例的可变树和保守重试仍有各自的读取需求。

**跨映像数据。** ILSpy 在共享类型系统时用主映像的字段表展开数组初始化器。引用程序集中的同号字段可能越界，也可能读到另一组字节。现在跨映像访问保留原始站点，字段地址与令牌都按所属映像和托管布局读取 RVA。两个 DLL 的首个字段分别放 `"abc"u8` 和 `"xyz"u8`，[测试](tests/SharpJs.Compiler.Tests/ManagedFrameworkPipelineTests.cs)核对六个字节，确认主映像仍恢复 UTF-8 字面量，只有使用原始指针的函数需要内存清理。

**位运算。** [框架检查](src/SharpJs.Compiler/Reachability/FrameworkBodies.cs)按内建标记和已有的 ILSpy 函数识别完全自转发或仅抛平台异常的 VM 占位体。[X86Module](src/SharpJs.BCL/module/X86Module.cs)声明 ES2022 目标不具备相应指令集，直接调用要先求值实参再抛出平台异常。`BitOperations` 的软件算法仍取自 CoreLib。常量条件只输出选中的分支，最终引用决定能否移除无初始化副作用的自举导出。带静态初始化、其他模块依赖或顶层等待的模块保留求值。

本地为 Linux x64、SDK 11.0.101、CoreCLR 11.0.1、ILSpy 11.3.0.10298、ILDAsm 11.0.1、LibNode 26.3.28（Node 26.15.0）和独立 Node 26.15.1。运行[复验命令](ROADMAP.md#复现与验证命令)，本地记录在 `out/il-front/intrinsics/`。

| 检查 | 结果 |
| --- | --- |
| Release 构建与回归 | 0 警告、0 错误。编译器 4,493 项、分析器 25 项，共 4,518 项通过，无跳过 |
| 依赖与编译 | 27 个语料 DLL，2,055 个方法实例、31,189 条指令。CLI 详细方法表与 `Analyze` 一致，四种配置共 108 次 `Compile` 的闭包与 `Analyze` 一致。另与改动前逐字节比较 `m12-types`、LargeApp 的详细报告，均一致 |
| IL 对照 | CIL 自检通过。36 个 DLL、26,689 个方法、319,522 条指令、405 个异常区域，0 差异、0 未核对 |
| 运行与产物 | 优化和 Source Map 四种组合各 27 组、3,330 步通过，包含模块图、声明与确定性。语言样本 287/287。大应用和 Fastenshtein 各三轮，LibNode 与独立 Node 均与 CoreCLR 一致 |
| 结构与工具 | 两轮 ESTree 度量的 3,337 个方法体逐字节一致，语料访问 90/98 种有效 ILSpy 节点，合并测试为 98/98。契约审计 374 个文件、0 违规。资源同步通过。单轮编译度量完成 27 份输入的摘要检查，未作性能结论 |
| 串行动态插桩 | 4,493 项编译器测试通过。行 18,432 / 19,245（95.78%），分支 15,953 / 18,153（87.88%）。**分支未达 95%**，当前分母下仍需命中 1,293 个分支。未命中较多的文件是 `ILAstCalls.cs`（95）、`LocalFunctionVerification.cs`（94）和 `ILAstHighLevel.cs`（94） |

和 `out/il-front/followup/` 比较，未带映射时四组产物变化。新增的 `bcl-bindings` 方法使委托元数据令牌顺移，另三组 `m12-types`、`scenario-decimal`、`scenario-slices` 消除了多余的构造或默认值导入、导出。带映射时还包含源行位置变更。

补充复验使用 `dotnet run --file` 的临时 C# 程序。前端对照从各组 `case.txt` 定位 DLL，按 `scan --verbose` 核对方法表，再以同一输入对比模块、成员、绑定、外部引用、依赖边、诊断和指令计数。首次在默认禁用 JSON 反射的文件程序中生成 Source Map 时失败，改用与仓库度量脚本一致的 `#:property PublishAot=false` 后完成对照。尚未验证 Native AOT 下生成 Source Map。结果见 `frontends.log`、`stubs.log`、`proberun.log`。编译度量命令为 `DOTNET_TieredCompilation=0 dotnet run --file scripts/csharp/measure-compiler.cs -c Release -- 1`。

复用[旧排查](#bcl-与枚举缺口排查2026-12-28)保存的 DLL，用当时的两种配置执行 `emit`，在独立 Node 中调用 `Run(7, "123")`。028、B006、B007、B009 从栈溢出变为 `3、3、29、2`，与 CoreCLR 一致。028 的 `probe.mjs` 从 1,271 字节降为 678 字节，无其他导入。B010 和 B011 仍返回 `false`、`1`。另以 257 组输入逐项核对 32 位和 64 位的 `PopCount`、`LeadingZeroCount`、`Log2`。

**范围限制。** 逐项核对旧 `survey.tsv` 中 175 行记录涉及的 109 个不同递归目标。按 CoreLib 方法定义查询内置表和框架检查，6 个能力查询与 4 个指令入口有适配，其余 99 个可识别为递归占位体。只检查了目标方法，未重建 175 个合成入口，也未重跑整个 BCL 调查。B008 的 `TrailingZeroCount` 仍在 `Bmi1` 能力查询和 `MemoryMarshal.GetReference` 访问 Span 私有字段时报告 `SJS0009`。枚举、Unicode 和 JSON 缺口仍待处理。未在本地运行 Windows、macOS 或 ARM。

## 统一编译前端

2026-12-28，基于 `a09d622`。旧 CLI 在 `scan` 中自行加载声明、查找入口、启动可达性分析，动态调用还另开 ILSpy 会话。现在 [CLI](tests/SharpJs.Cli/InspectionCommands.cs) 只负责接收输入和打印报告。[编译会话](src/SharpJs.Compiler/Compiler.cs) 统一解析声明、发现模块并从导出和静态初始化器展开依赖。只查依赖用 `SharpJsCompiler.Analyze(set)`。需要文件就直接用 `SharpJsCompiler.Compile(set)`，结果的 `Reachability` 已含同一份分析。分析成功仍可能在绑定、翻译或发射时遇到错误。

[ILSpy 可达块](src/SharpJs.Compiler/Ir/Decompiler/ILAstSites.cs)决定要保留的指令范围。解码时记录块边界和引用站点，绑定直接取回对应指令，泛型擦除限制在绑定站点检查。[同一泛型定义的多个实例](tests/SharpJs.Compiler.Tests/ILAstExecutionTests.cs)复用原始站点，分别持有可变树和闭合类型信息。动态调用从本次分析已恢复的树读取。状态机与局部函数仍需 ILSpy 的完整检查视图，变换失败时仍可用保守配置重试。

**公开接口有破坏性变更。** 删除 `ModuleScanner.Scan`、`ReachabilityAnalyzer.Analyze`、`JsEmitter.Emit` 的公开入口和单独遍历方法体的 `IrBuilder.ValidateErasedGenericBody`。调用方改用上述编译器入口并重新编译。未提供旧入口的兼容层。

本地为 Linux x64，SDK 11.0.101、CoreCLR 11.0.1、ILSpy 11.3.0.10298、ILDAsm 11.0.1、LibNode 26.3.28（Node 26.15.0）和独立 Node 26.15.1。按[路线图命令](ROADMAP.md#复现与验证命令)复验，报告写入 `out/il-front/followup/`。

| 检查 | 本地结果 |
| --- | --- |
| Release 构建和回归 | 0 警告、0 错误。编译器 4,469 项、分析器 25 项，共 4,494 项通过，无跳过 |
| [CLI 与编译器](tests/SharpJs.Compiler.Tests/M5BindingAndMsBuildTests.cs) | 缺少模块时诊断一致。仅复制入口 DLL 时，两条命令都通过 `--assets` 定位 Fastenshtein。`m12-types` 的 166 个方法和 LargeApp 的 75 个方法的详细报告分别与改动前逐字节一致 |
| 执行和确定性 | 优化和 Source Map 四种组合各 27 组、3,315 步通过。各配置与 `out/il-front/` 对应目录逐字节相同，无映射各 254 个文件，有映射各 386 个。两轮 ESTree 度量的 3,307 个方法体一致，语料访问 90/98 种有效 ILSpy 节点，合并回归后 98/98 |
| 前端和应用 | CIL 自检通过。36 个 DLL、26,680 个方法、319,493 条指令、404 个异常区域，0 差异、0 未核对。语言样本 287/287。大应用和 Fastenshtein 各三轮，LibNode 和独立 Node 均与 CoreCLR 一致 |
| 工具 | 契约审计 373 个文件，0 违规。资源同步检查通过。`DOTNET_TieredCompilation=0 dotnet run --file scripts/csharp/measure-compiler.cs -c Release -- 1` 完成 Greetings 和全部 27 份输入的编译与摘要检查，单轮结果只验证工具可用性 |
| 串行动态插桩 | 编译器 4,469 项通过。行 18,361 / 19,180（95.73%），分支 15,852 / 18,053（87.81%）。**分支未达 95%**，按本次分母还需命中 1,299 个分支。采集方式见[跨进程复验](#覆盖率采集复验) |

提交 `85f6df1` 后，另对照 27 个差分程序集的 CLI 详细方法列表、`Analyze` 和四种配置的 `Compile(...).Reachability`。共 2,034 个方法实例、30,898 条指令，108 次编译的闭包均一致。记录见 `out/il-front/followup/compare-frontends.log`。

[GitHub Actions](https://github.com/devhxj/SharpJs/actions/runs/52233580979) 在 Ubuntu 和 Windows 均通过功能检查，仅分支覆盖率未达 95%。Ubuntu 与上表一致。Windows 行 18,366 / 19,185，分支 15,851 / 18,053（87.80%）。逐行对照差在 [OutputDirectory](src/SharpJs.Compiler/Artifacts/OutputDirectory.cs) 对目标路径链接的判断。

本轮未重跑 BCL 探针、macOS、ARM 或其他 JS 引擎。应用回归仅覆盖上述输入。

## IL 前端审查（2026-12-28）

输入为 [`56791a6`](https://github.com/devhxj/SharpJs/commit/56791a66603a138a0f73205bd9a35e5c64e383ac) 的前端代码。Linux x64，.NET SDK 11.0.101、CoreCLR 11.0.1、ILSpy 11.3.0.10298、ILDAsm 11.0.1、LibNode 26.3.28（Node 26.15.0）和独立 Node 26.15.1。按[复验命令](ROADMAP.md#复现与验证命令)执行，产物目录换为 `out/il-front/`。

- [读取与验证](docs/CIL-FIRST.md#il-读取与验证)复用 ILSpy 的操作码、索引与分支解码，直接使用 SRM 句柄、异常区域和特性解码。删除独立 IL reader、反射指令表、重复操作数模型和测试中的第二份解码器。扫描与验证共用原始站点，结构恢复用 ILSpy 的 `ILFunction`。ILSpy 能恢复的栈合并冲突随树进入翻译，警告保留在逐方法记录中。
- [成员解析](src/SharpJs.Compiler/Metadata/MemberContext.cs)统一扫描、框架方法检查、绑定与验证的实参替换。用 [`Box<int>` 的两个 `Set` 重载](tests/SharpJs.Compiler.Tests/MetadataBoundaryTests.cs)检验闭合签名相同时能否定位原定义。[内部声明测试](tests/SharpJs.Compiler.Tests/WhiteListLookupTests.cs)直接用元数据核对 `Start(object)` 与 `Start<T>(object)`，去掉手填的查表键。
- [结构化流程](src/SharpJs.Compiler/Ir/StructuredMethodPipeline.cs)复用 ILSpy 的状态机恢复和局部函数检查视图。删除独立恢复会话、变换转发层和手写整数区间划分。试删目标端循环、switch 守卫及空合并处理后，10 项测试失败，27 组产物中 7 个文件变化。保留影响目标表达式和结构的处理，改用 ILSpy 集合运算。最终与试删前的 173 个文件逐字节一致。试删记录见 `prune.log`，该对照基线取自本轮首次替换解码器之后。

**低层 API 有破坏性变更。** 删除 `IlReader`、`OpCodeTable`、`IlOpCode`、`IlOperand`、`OperandKind`、`IlExceptionRegion` 和 `IlFormatException`。用 `new IlMethodBody(assembly, method)` 读取方法，解码错误捕获 `BadImageFormatException`。`IlInstruction` 改用 `ILOpCode`、`Handle` 和原始常量位，局部签名与异常表使用 SRM 类型。`IrConvKind` 改用对应指令的数值。直接依赖旧模型或数值的调用方需更新并重新编译，未保留兼容层。

扫描和绑定共用 ILSpy 的可达块与方法树，删除了独立的块划分、后继推导和栈合并。栈深冲突和跨分支整数宽度调整另用 LibNode 验证，见[原始 IL 用例](tests/SharpJs.Compiler.Tests/M1CompilerTests.cs)。

| 本地复验 | 结果 |
| --- | --- |
| Release 构建与回归 | 0 警告、0 错误。编译器 4,461 项、分析器 25 项，共 4,486 项全部通过，无跳过 |
| CIL 语料自检、ildasm、字节回写与 ILSpy 结构 | 36 个 DLL、26,680 个方法、319,493 条指令、404 个异常区域，0 差异、0 未核对。`Exceptions.dll` 的 CLI 反汇编与改动前一致 |
| 优化和 Source Map 分别开关 | 四种配置各 27 组、3,315 步。执行、模块图、声明和确定性均通过。与 `out/d6/pointers/` 对应配置逐字节比较，无映射各 254 个文件，有映射各 386 个文件，均一致 |
| 语言、应用与第三方库 | 语言样本 287/287。大应用与 Fastenshtein 各运行三轮，LibNode 和独立 Node 对照均通过 |
| ESTree 与 ILSpy 节点 | 3,307 个方法体的两次度量逐字节一致。语料访问 90/98 种有效节点，合并测试后 98/98 |
| 编译器覆盖率 | 串行复跑 4,461 项通过。默认采集曾报告行 98.25%、分支 95.54%，存在跨进程误计，以[动态插桩复验](#覆盖率采集复验)为准 |
| 声明与资源 | 同一输入重新生成的白名单逐字节一致。契约审计 372 个文件，0 违规。资源同步检查通过 |

### GitHub Actions 跨平台复验

[首轮 CI](https://github.com/devhxj/SharpJs/actions/runs/52220480897) 在 Ubuntu 和 Windows 上都通过了 4,486 项回归测试、四种配置的差分、287 个语言样本和 98 种有效 ILSpy 节点的访问检查。两端串行采集覆盖率时，4,461 项编译器测试均通过。

| 环境 | 行覆盖率 | 分支覆盖率 | 验收结果 |
| --- | ---: | ---: | --- |
| [Ubuntu](https://github.com/devhxj/SharpJs/actions/runs/52220480897/job/161484976961) | 97.92% | 95.05% | 全部通过，36 个 DLL 的前端对照无差异 |
| [Windows](https://github.com/devhxj/SharpJs/actions/runs/52220480897/job/161484977368) | 95.69% | 87.73% | 分支覆盖率低于 95% 门槛，后续前端对照未运行 |

### 覆盖率采集复验

在 `8c0ba85` 的编译器和 4,461 项测试上，[默认与静态插桩对照](https://github.com/devhxj/SharpJs/actions/runs/52226200880)的四份报告均包含 625 个类、2,092 个方法和 18,113 个分支。仅静态插桩时，Ubuntu 命中 15,876 个分支，Windows 命中 15,866 个。该配置未完整计入 CLI 子进程。

Linux 本地用 [CLI 清单测试](tests/SharpJs.Compiler.Tests/M5BindingAndMsBuildTests.cs) 的 `ManifestCli_ExpandsBaseMembersOnlyOnRequestAndWritesStableFiles` 和 [进程内编译测试](tests/SharpJs.Compiler.Tests/CoverageDeepTests.cs) 的 `Compile_AllCorpora_ExercisesCompilerPathsInCoverageProcess` 复现误计。按[覆盖率命令](ROADMAP.md#复现与验证命令)在默认配置下用 `--filter-method '*方法名'` 单独执行各项，再同时传入两个过滤条件。两项单跑均未命中 [NoModules 错误](src/SharpJs.Compiler/Compiler.cs)，合跑却记为命中。只用动态插桩合跑后恢复为零，同时仍能记录 CLI 清单生成逻辑。

[动态插桩复验](https://github.com/devhxj/SharpJs/actions/runs/52227576403)使用 Microsoft.Testing.Extensions.CodeCoverage 18.12.0，测试进程和 CLI 子进程使用相同的插桩方式。两端编译器测试均通过，分支均未达标。按此版本的分母，至少需要命中 17,208 个分支。

| 环境 | 行 | 分支 | 距 95% 还差的分支数 |
| --- | ---: | ---: | ---: |
| Ubuntu 与本地 Linux x64 | 18,338 / 19,165（95.68%） | 15,891 / 18,113（87.73%） | 1,317 |
| Windows x64 | 18,343 / 19,170（95.69%） | 15,890 / 18,113（87.73%） | 1,318 |

两份 Linux 报告逐行一致。Windows 少命中的分支是 [OutputDirectory 的目标链接检查](src/SharpJs.Compiler/Artifacts/OutputDirectory.cs#L32)。CI 在覆盖率验收前完成 IL 对照，按平台保留 Cobertura 报告。历史覆盖率保留为当时采集结果，不能代替本次复验。未运行 macOS 或 ARM。下方 BCL 探针未重跑，前端回归结果不能推断 BCL 支持率。

## BCL 与枚举缺口排查（2026-12-28）

以 `482aea3` 加下述 D6 工作区改动为输入。在 Linux x64 上使用 SDK 11.0.101、Microsoft.NETCore.App.Ref 和 CoreCLR 11.0.1、独立 Node 26.15.1。结果保存在本地 `out/d6/bcl-audit/`，打开 `index.html` 可筛选签名、首条诊断、实际差分和 Web 枚举成员。输入、命令和限制见同目录 `README.md`。以下为原始调查快照，位运算修复见[前端依赖与框架内建方法](#前端依赖与框架内建方法)。当前缺口见[路线图](ROADMAP.md#当前推进)。

- **统计范围**。176 个参考程序集共 4,302 个公开可见类型和 52,070 个公开方法定义，含构造器和访问器。7,222 个公开字段未做调用测试。计入平台和硬件专用成员以及 §2 非目标。27 个差分项目与 287 个语言样本共直接引用其中 635 个方法定义。静态引用量和编译器自身的代码覆盖率都不能衡量 BCL 行为覆盖率。
- **编译探测**。每个方法分别尝试一种默认初始化的调用形态，泛型尝试用 `int` 闭合，关闭可选优化。46,009 个受阻，4,750 个生成 JS，1 个触发编译器异常，1,310 个未能构造探针。生成结果中 175 个包含直接自调用的可疑实现。合成入口未执行。首条错误集中在实例成员、构造、闭合签名与局部量表示，需沿实际依赖确认原因。
- **定向差分**。同一程序集分别开关优化。117 个场景中 60 个受阻，1 个编译器异常，1 个只编译，48 个在所测输入上一致，7 个结果有差异。两种配置下均复现四个位运算场景栈溢出、`ToUpperInvariant` 对 ß 的处理差异、JSON 转义差异以及装箱枚举的格式化差异。优先排查 VM 递归占位和静默错译。
- **枚举**。当时 `DayOfWeek.Tuesday` 直接导出 `2`，直接格式化得到 `"Tuesday"`。经 `object` 形参调用得到 `"2"`，经 `System.Enum` 形参调用触发编译器 `BadImageFormatException`。两种形参均已在[后续复验](#记录分派与数值文本)中通过。Web 投影未计入 BCL 分母，文本枚举和 `Intl.RelativeTimeFormat` 的结果见[Web 专项复验](#web-原生映射与结构化记录)。

## D6 与 D8 内部自举重构（2026-12-27 至 2026-12-28）

[GOAL §8](GOAL.md#8-绑定治理m5) 和[翻译管线](docs/CIL-FIRST.md)规定内部适配与白名单优化的职责。下文“既有基线”及历史验收保留各阶段当时的测量口径。

- **业务引用**。应用的 SharpJs 引用只有 `SharpJs.Web`。MSBuild 在工具侧加载分析器、调用 CLI。编译器和分析器的 Roslyn 样本共用[业务引用集合](tests/Infrastructure/ApplicationReferences.cs)。[MSBuild 回归](tests/SharpJs.Compiler.Tests/M5BindingAndMsBuildTests.cs)核对实际传给 Csc 的引用、构建产物以及 29 个样例的依赖图。
- **内部契约**。`SharpJs.BCL` 中的 `JazorAttribute` 和 `Op` 为内部类型。生成器、编译器和内部测试通过友元访问同一份定义。[生成器](src/SharpJs.BCL.Generator/BindingDeclarationReader.cs)解析构造器、特性及枚举的实际定义，核对映像和令牌。[内部测试](tests/SharpJs.Compiler.Tests/Infrastructure/ProducerFixture.cs)单独编译自举声明。[同名反例](tests/Infrastructure/LookalikeMetadata.cs)验证业务自行定义的类型无法增加规则、改写调用或解除禁用，内部生成器也会拒绝同名副本。
- **声明与发射**。以 [StringModule](src/SharpJs.BCL/module/StringModule.cs) 为例，`Op.Import` 的 CIL 方法、模块路径和导出名都由声明给出。构建时保存程序集契约和实现签名，编译时按实际映像解析方法令牌。普通方法、可编译的框架方法和自举方法共用 CIL → ILAst → ESTree。[类型归属](src/SharpJs.Compiler/Emit/Modules/EmissionSession.Ownership.cs)取决于实际使用者，跨模块共享静态状态。最终导入与再导出决定模块图。
- **生成与选择**。无论路径来自类还是成员，导出的 CIL 实现均须位于非泛型静态类中，无需补充泛型实参。开放目标签名和排除骨架仍可使用。生成器拒绝无法保留的限定。直接、继承及接收者查找共用[成员解析](src/SharpJs.Compiler/Bindings/WhiteListLookup.cs)，从最近的真实声明确定分派起点。
- **方法组与间接调用。** [方法指针](src/SharpJs.Compiler/Ir/Verification/IrBuilder.Delegates.cs)在独立形参栈上验证调用体，复用直接调用的协议、禁项、托管分派、适配和宿主投影。[绑定层](src/SharpJs.Compiler/Ir/Binding/BoundInvocation.cs)保留形参位置和求值顺序，创建委托只捕获目标。纯转发保留多播所需的全部实参。依赖收集器沿调用体记录导入和取址，不再为指针维护第二份 JS 目标。局部函数和异步恢复按程序集及 MethodDef 判断哪些模块方法被取址。
- **静态接口与类型身份。** `constrained. ldftn` 与直接调用共用[静态分派](src/SharpJs.Compiler/Dispatching/MethodDispatch.Static.cs)。可达性保留选中的实现，委托按该实现的闭合身份比较。适配的导出名不参与比较。[框架身份](src/SharpJs.Compiler/Metadata/FrameworkAssembly.Identity.cs)按定义映像或引用核实范围，按实际定义区分委托和同名业务类型。
- **原始操作数**。只有 `Object.ToString` 仍声明 `RawStack`。验证器先处理接收者协议，再按调用声明读取原始值或地址。同步事件从已验证的 `Monitor` 导入身份识别。
- **列表与泛型结果**。[列表模块](src/SharpJs.BCL/module/ListT1Module.cs)的构造器和 [ToList](src/SharpJs.BCL/module/EnumerableModule.cs) 请求闭合类型与元素信息，在创建成功后登记载体及版本。排序成功也递增版本。`Find` 的查找、谓词调用和未命中处理都在列表模块。声明请求闭合结果的默认值及复制标志，[构造计划](src/SharpJs.Compiler/Bindings/DefaultValuePlan.cs)供可达性与验证共用，保留实际构造的嵌套默认值工厂。
- **优化与禁用**。基础表保存适配和显式禁用。`Op.Reject` 需要非空 `Note`，缺失时生成器报告 `SJS0017`。[优化索引](src/SharpJs.Compiler/Bindings/OptimizationIndex.cs)单独接收 10 条有证据的显式候选和 2 条排除项。[优化器](src/SharpJs.Compiler/Ir/ILAst/Transforms/WhitelistOptimization.cs)读取验证阶段确定的声明范围和实际方法体证明。[白名单测试](tests/SharpJs.Compiler.Tests/WhitelistOptimizationTests.cs)验证增加声明、仅保留适配、同签名同方法体、错误实现身份和开放模板排除。[模块测试](tests/SharpJs.Compiler.Tests/DeclaredModuleTests.cs)覆盖多条声明共用同一导出。
- **框架浮点方法**。提供 .NET 11 实现时，`Single`、`Double` 的有限值和无穷判断、`Math` 的双精度绝对值、最小值、最大值及分段缩放都编译原始 IL。底层 [UnsafeModule](src/SharpJs.BCL/module/UnsafeModule.cs) 声明八个等宽位转换，使用四个 C# 方法和一个私有 `DataView`。另有六个正规数、次正规数与符号判断通过框架 IL 直接执行。[专项测试](tests/SharpJs.Compiler.Tests/ManagedFrameworkPipelineTests.cs)覆盖基础 ILAst、实际依赖、负零和不等宽反例。本次未增加优化候选。
- **整数异常**。提供 .NET 11 实现时，五种整数 `Math.Abs`、`ThrowNegateTwosCompOverflow` 和十种整数 `Math.Clamp` 保留框架 IL。[SRModule](src/SharpJs.BCL/module/SRModule.cs)提供取负溢出的中性消息。[MathModule](src/SharpJs.BCL/module/MathModule.cs)只为 CoreLib 的十种整数 `ThrowMinMaxException<T>` 声明三个共享实现，按位宽和符号格式化上下界。64 位整数使用 `BigInt`。没有接管通用 `SR.Format`。
- **资源与共享导出**。[同步工具](scripts/csharp/sync-resources.cs)按[清单](src/SharpJs.BCL/Resources/FrameworkResources.json)读取九项中性资源，生成七个常量和两个按需编译的 C# 方法。目标程序集名须和框架身份同时匹配。[导出注释](src/SharpJs.Compiler/Emit/Output/JsEmitter.Declarations.cs)按实际发射的调用、委托和默认值工厂列出重载及用例，解决共用方法时错误标注首个重载的问题。
- **IDE 预检**。删除无消费方的许可、工厂、游标与语言协议数据及其生成代码。编译器和分析器共用[签名匹配](src/SharpJs.Compiler/Bindings/SignatureIndex.cs)。分析器核对声明范围、显式禁用、等待器协议和原生投影，不判定托管方法体能否编译。
- **入口隔离**。[生产程序集清单](src/SharpJs.Compiler/Bindings/ContractNames.cs)供生成、加载和增量输入共用。入口扫描排除已核实的整份映像，删除根据模块中有无 Import 判断身份的标志。仅有内联、排除或禁项时，声明也不会成为业务入口。生成器拒绝把类型投影标在方法上、把成员操作标在类型上或把规则标在实例方法上。默认值工厂按成员签名核对禁项，程序集名忽略大小写，类型名区分大小写。
- **最终依赖**。[导入裁剪](src/SharpJs.Compiler/Emit/Imports/ModulePruning.cs)按本地别名核对同一来源的全部导入。普通属性名不会保留同名导入。计算属性、对象简写和再导出仍保留依赖。只有入口生成声明，按裁剪后的实际文件检查声明、映射和目录冲突。
- **接口变更**。CLI、`SharpJsCompiler.Compile` 和增量构建已移除外部绑定输入。删除旧契约解码和 JS 资源注入。工具通过 `BindingScanner.LoadBuiltIns` 加载内置表，空表使用 `BindingTable.Default`。成员枚举 `BindingKind` 移除 `Discard` 和 `Allowed` 并重新编号，内部契约分别保留 `Op.Discard` 排除优化和 `Op.Allowed` 声明类型投影。`manifest` 只生成内部维护用的清单和骨架，不分发契约源码。升级时重新构建工具及全部模块。
- **运行时接口变更**。`RuntimeOp` 的 1808 和 1810 退役，删除查找和补写列表标记的运行时入口。`RuntimeModule.RegisterListCarrier` 现在接收列表、闭合类型和元素标记三个参数。没有保留单参数重载。
- **首参绑定与多播。** 取址不再根据相邻指令修改参数。委托构造携带已解析的 `Invoke` 参数数目，[自举运行时](src/SharpJs.BCL/module/DelegateModule.cs) 对照原始方法签名捕获首参。空目标与未捕获的首参可以区分。`calli` 原样传入完整参数。多播列表保存原单播委托，移除后剩余一项时直接返回该项。纯转发且无需复制返回值的模块方法可以直接引用。接收者转换和其他适配仍保留独立调用体。
- **公开 IR 变更。** [IrLoadFunction](src/SharpJs.Compiler/Ir/Verification/StackIr.cs) 的位置参数改为 `Slot`、`IsInstance`、`MethodKey`、`VirtualReceiverSlot`、`Invocation`。`IsVirtual` 按接收者槽推导，`IrInvocation` 保存形参和非空操作序列。`IrNewDelegate` 增加第五个位置参数 `InvokeArity`。直接构造或解构旧记录的工具须更新源码并重新编译。运行时的 `CreateDelegate` 新增两个原始参数数目，`ResolveFunctionPointer` 只接收指针。应一并重新生成应用与运行时模块。

### 本轮验证

输入为 `482aea3` 加工作区修改，参考 Jazor `10dc49ac`。本轮在 Linux x64 上按[复现命令](ROADMAP.md#复现与验证命令)和 [CI](.github/workflows/ci.yml)运行。`global.json` 的 `latestMinor` 选中 SDK 11.0.101，使用 CoreCLR 11.0.1、ILSpy 11.3.0.10298、LibNode 26.3.28（Node 26.15.0）及独立 Node 26.15.1。当前报告在 `out/d6/pointers`，构建与全量回归见 `build.log` 和 `test.log`。此前的独立调用体、自举方法组、默认值依赖、成员表、发布清单、整数迁移与区域设置实验分别见 `out/d6/invocation`、`out/d6/delegates`、`out/d6/returns`、`out/d6/contracts`、`out/d6/ownership` 和 `out/d6/integer`。浮点迁移在 SDK 11.0.100、CoreCLR 11.0.0 上运行，记录在 `out/d6/managed`。更早的索引分离报告在 `out/d6/index`。

| 检查 | 结果 |
| --- | --- |
| Release 构建与全量回归 | 0 警告、0 错误。4,448 项通过，其中编译器 4,423、分析器 25，0 失败、0 跳过 |
| 空目录复验 | 用 `git ls-files --cached --others --exclude-standard -z` 列出当前文件，复制仍存在的 994 个文件，排除构建输出、测试记录和本地依赖。用 `dotnet build SharpJs.slnx -c Release --disable-build-servers -m:4` 独立还原与构建，0 警告、0 错误，4,448 项再度通过。AsyncDelegatesGenerics 的八个产物和发布清单与工作区逐字节一致。见 `empty-build.log` |
| 生成数据与分析器 | `du -b` 统计 Release 的 `WhiteList.g.cs` 为 498,675 字节，`SharpJs.Analyzer.dll` 为 89,600 字节。核心绑定 342 个成员，运行时 226 个成员，Web 无内部成员声明。见 `after-sizes.txt`、`generation.log`。独立生成和构建产物逐字节一致 |
| 编译器覆盖率 | 串行运行 4,423 项，行 98.13%、分支 95.33%，均通过 95% 门槛。报告为 `TestResults/d6-pointers.cobertura.xml` |
| 业务引用与产物 | 27 个差分项目、大应用、真实库样例的 SharpJs 编译引用、还原依赖和输出都只有 `SharpJs.Web`。MSBuild 集成项目核对 Csc 引用与输出。业务程序集与工具同名时仍检查导出名，映像不匹配时拒绝加载其声明 |
| 最小示例 | CLI 对 `Greetings.dll` 执行 `emit --verbose`，入口和自举方法都使用 ILSpy。三个产物为 `features/greetings.js`、`features/greetings.d.ts` 与 `bcl/StringModule.js`。另有隐藏的发布清单。独立 Node 调用 `Create("SharpJs")` 得到 `Hello, SharpJs` |
| [差分](tests/differential/README.md) | 优化与 Source Map 的四种组合各 27 个项目、3,315 步。新增两步混合多播，委托项目共 61 步。CoreCLR、LibNode、模块图、声明与确定性均通过。默认和映射目录也与对应报告逐字节一致 |
| 发射结构与体积 | 两种优化配置各 132 个模块、132 份映射，0 个栈槽声明、0 个分派循环。打开优化后，普通 JS 连同实际依赖从 1,584,501 减至 1,582,571 字节，减少 1,930 字节 |
| 结构报告与语言样本 | 两次 ESTree 报告逐字节一致。3,307 个方法体覆盖 90/98 种有效节点，加专项测试为 98/98。语言样本 287/287 通过。按 `preview-readable.cs` 逐份编译源码，审阅四份委托调用变更后更新预期，8 份 JS 逐字节一致 |
| 浏览器断点 | 用 [Playwright 脚本](scripts/csharp/check-source-map-browser.cs)加载本轮映射产物。在无头 Chrome 158.0.8127.88 中，`Greetings.cs(7,49)` 对应 `features/greetings.js(4,3)`。CDP 命中 `Create`，参数和恢复后的结果均正确。见 `browser.log` |
| IL reader | 语料自检通过。36 个 DLL、26,680 个方法、319,493 条指令和 404 个异常区域与 ildasm、ILSpy 对照，0 差异、0 未核对 |
| 大应用与真实库 | 各运行 3 轮，LibNode 与独立 Node 结果均与 CoreCLR 一致。大应用 100 个方法、89,614 字节，真实库样例 87 个方法（其中库方法 46 个）、61,336 字节 |
| 契约与同步 | `audit-contracts.cs` 扫描 374 个文件，0 违规。按 [Jazor 同步命令](docs/JAZOR-ECMASCRIPT-REUSE.md)检查 BCL 和 ECMAScript，生成文件一致。中性资源在本轮的 CoreCLR 11.0.1 下通过 `--check` |
| WebIDL 与内部清单 | 采集器 2 项自测通过。从 332 个 WebIDL 文件的库存离线再生成，和仓库的 `generate` 目录逐字节一致。对 `List<T>` 运行 `manifest --include-inherited`，只产生维护文档和声明骨架 |

**本地历史输出。** 清理前在 Git 忽略的五组旧验收目录发现 895 个汇总模块。将相关产物和两份历史源码快照按原相对路径打包到 `out/pre-d6-module-evidence.tar.gz`，用 `tar --compare` 核实全部 6,555 个文件后移除散文件。报告与结果记录保留在原目录。重新构建 Debug 核心绑定，清除停止打包后遗留的中间包描述文件。当前源码、测试、项目生成目录和本轮产物均无旧汇总模块。见 `out/d6/invocation/history.log`。

核对实际编译引用时，先构建解决方案，再对每个业务项目执行 `dotnet msbuild <项目> -property:Configuration=Release -property:BuildProjectReferences=false -target:ResolveReferences,FindReferenceAssembliesForReferences -getItem:ReferencePathWithRefAssemblies -nr:false`。同时检查 `project.assets.json`、`.deps.json` 和输出 DLL，29 项记录见 `out/d6/pointers/compiler-references.log`。单独执行 `dotnet src/SharpJs.BCL.Generator/bin/Release/net11.0/SharpJs.BCL.Generator.dll out/d6/pointers/WhiteList.g.cs`，与构建输出逐字节相同。

**跨基本块取址。** [手写 IL](tests/SharpJs.Compiler.Tests/M12ControlTests.cs) 在分支上取不同静态方法的地址，汇合后从同一局部变量构造闭合委托、开放委托并执行 `calli`。固定 `SharedPointer.dll`，前后两版 CLI 各执行 `emit`。对分支 0、1 分别传入空值、字符串，原版 Node 得到 `[24, 24, 468, 468]`，修复后与 CoreCLR 都得到 `[224, 124, 668, 568]`。见 `probe.log`。自动测试还分别开关框架引用和白名单优化。[元数据反例](tests/SharpJs.Compiler.Tests/M16ContractTests.cs) 覆盖同名业务基类、静态同名方法和多个实例 `Invoke`。

**多播引用身份。** 对固定的 `AsyncDelegatesGenerics.dll` 执行 `emit`，用独立 Node 调用 `MixedCapture(null)` 和 `MixedCapture("x")`。旧实现移除一项后重新包装委托，两个用例都因引用身份错误返回 `-1`。保留原委托后返回 `1224`、`1325`，与 CoreCLR 一致。见 `identity-before.log`、`identity-after.log`。首次回归中两条 ESTree 断言仍要求旧参数个数或转发闭包，见 `test-first.log`。现核对缓存中的函数引用、方法令牌和参数数目，另行检查直接调用只出现一次。

**本次迁移成本。** 固定本轮 27 个项目的 Release DLL，使用修改前的 CLI 和修改后的编译器，在开启优化、关闭映射时统计全部 JS 及依赖，排除 `__runner.mjs`。模块集合相同，总量由 1,580,419 增至 1,582,571 字节，增加 2,152 字节，运行时合计增加 2,048 字节。委托项目减少 128 字节。见 `comparison.log`。这与上表在同一版本上对照优化开关的测量口径不同。

**上轮独立调用体验证。** 对新增的[委托语料](tests/corpus/async-delegates-generics/AsyncDelegatesGenerics.cs)执行 `emit`，原实现对 `Math.Sqrt` 和 `Task.FromResult<bool>` 取址报 `SJS0009`。修复后该项目当时的 59 步通过。见 `out/d6/invocation` 内的 `before.log` 和 `plain.log`。[管线测试](tests/SharpJs.Compiler.Tests/ManagedFrameworkPipelineTests.cs)核对优化开关下的基础 ILAst、诊断、闭包及执行结果，另行验证需要外围表达式恢复的工厂不能取址。

**静态接口取址。** 原实现遗漏只通过指针引用的第二个实现，同时把两个委托标为同一接口方法。独立样例 `Run(3)` 在 CoreCLR 返回 `423`，Node 抛出 `TypeError`。修复后两者均为 `423`。见 `out/d6/invocation` 内的 `static-before.log`、`probe.il` 和 `static-after.log`。[分派测试](tests/SharpJs.Compiler.Tests/StaticInterfaceDispatchTests.cs)同时提供同名公开方法和显式实现，业务差分还检查两种约束共享默认实现时的相等性。

**上轮自举方法组。** 固定新增场景后的 [BclBindings](tests/corpus/bcl-bindings/BclBindings.cs) 和 [BclInterfaces](tests/corpus/bcl-interfaces/BclInterfaces.cs) 两份 DLL。迁移前用 CLI 执行 `emit`，对 `List<bool>.Add` 和 `ICollection<int>.Add` 取址均报 `SJS0009`，见 `out/d6/delegates/before.log`。迁移后两项目共 228 步通过，见 `out/d6/delegates/focused.log`。接口方法组依次传入原生列表、公开实现、显式实现和空对象，结果为 `2、20、7、-1`。[内部测试](tests/SharpJs.Compiler.Tests/DeclaredModuleTests.cs)核对共享导出、默认值工厂调用次数和同名异步方法。[管线对照](tests/SharpJs.Compiler.Tests/ManagedFrameworkPipelineTests.cs)覆盖优化开关、绑定扩展方法首参和托管 `calli`。

**验证顺序。** 本地一次并发执行覆盖率与普通回归，测试目录中的编译器 DLL 被插桩，普通回归进程退出码为 135，见 `out/d6/delegates/test-concurrent.log`。覆盖率结束后核对 DLL 已与编译器输出逐字节相同，单独复跑完整回归通过。CI 已分步执行这两条命令。

**原始操作数回归。** 合并成员表后的首次全量测试有 130 项失败，见 `out/d6/unified/test.log`。过早处理原始栈操作改变了枚举与元组的格式化，接收者重试还把装箱字符当成字符地址。调整处理顺序，保留调用声明的操作数约定。[查找测试](tests/SharpJs.Compiler.Tests/WhiteListLookupTests.cs)核对两种表示，[内部模块测试](tests/SharpJs.Compiler.Tests/DeclaredModuleTests.cs)验证覆盖同步操作后不再产生原协议事件。

**列表身份与查找。** 每次迁移分别固定同一份 [BclBindings.dll](tests/corpus/bcl-bindings/BclBindings.cs)，用前后两版 CLI 执行 `emit`，再用独立 Node 调用 `collections.js`。首次修复将 `SequenceIdentity(0..3)` 从 `[29, 22, 1, 1]` 修正为 `[29, 22, 22, 32]`。`MaterializedFirst(-42)` 从拆箱失败变为返回 `-42`。两个排序用例都观察到旧枚举器失效。见 `out/d6/sequence/before.log`、`final.log`。加入查找用例后重新固定输入，迁移前后均通过 9 个查找用例和上述 7 个序列用例。两次各自的体积对照见 `out/d6/returns/comparison.log`。

**默认值依赖。** 独立生产者为 `Index` 声明带私有调用的默认值工厂。首次验证发现 `List<(Index, int)>.Find` 未登记该私有方法，见 `out/d6/returns/nested-before.log`。共享构造计划后，元组、元组数组和无参 `GetValueOrDefault()` 保留该工厂。显式提供替代值或返回 `default(Index?)` 时不引入工厂，见 `out/d6/returns/nested-all2.log`。工厂被显式禁用时，嵌套构造也报错且无产物。

**输出目录复用。** 当时在独立目录依次发射两个入口。下方是现行测试命令，`runtime` 指向所对照的 CoreCLR 实现目录。修复前第二次发射报告 4 个产物，实际残留共 8 个文件。修复后目录内有当次的 4 个产物和 `.sharpjs.hash`，见 `out/d6/ownership/` 下的 `before.log` 与 `after.log`。全量发射写空摘要行，增量发射写输入及产物摘要。两种模式按同一清单回收过期文件，跳过非规范路径和符号链接。编译失败保留上一批结果。未登记的旧文件不按名称猜测归属。一个输出目录应只供一个应用发布，未验证多进程并发写入或写盘中断时的事务恢复。

```sh
dotnet tests/SharpJs.Cli/bin/Release/net11.0/sharpjs.dll emit tests/corpus/greetings/bin/Release/net11.0/Greetings.dll --ref "$runtime" --source-map --out out/d6/ownership/after
dotnet tests/SharpJs.Cli/bin/Release/net11.0/sharpjs.dll emit tests/corpus/scenario-boolean/bin/Release/net11.0/scenario-boolean.dll --ref "$runtime" --out out/d6/ownership/after
```

**工具映像与缓存。** 在独立的 CLI 副本上对 Greetings 连续执行两次 `emit --incremental`，第二次命中。仅移走工具目录的 `SharpJs.Web.dll`，保留业务目录副本。再次调用报告 `SJS0009`，上次清单逐字节不变。恢复工具映像后重新命中，见 `out/d6/ownership/producer-cache.log`。

**整数异常与区域设置。** 在 `LC_ALL=sv_SE.UTF-8` 下，CoreCLR 消息中的负号为 `−`，与中性格式的 `-` 产生 5 处差异。按 [GOAL §10](GOAL.md#10-验证体系) 将 CoreCLR 参考执行限定在中性文化后，原文比较通过 163 步，另有 3 项专项测试通过。见 `out/d6/integer` 下的 `sv-test.log`、`sv-final.log` 和 `sv-focus.log`。当前未实现本地化消息、卫星程序集和运行时资源键切换。临时资源清单还验证了新增程序集只需修改清单，未知程序集、缺键、缺少或多余参数均报错，见同目录下的 `resource-boundary.log`。

**整数抽样。** 在独立 Node 上分别运行 `plain` 和 `baseline`。两组各以 `new Random(20261227)` 生成 10,000 组 44 字节，用 `BitConverter` 依次读取三个 `int`、一个 `long` 和三个 `ulong`。首组将取绝对值的输入设为最小负数，每 13 组使 `int` 上下界相等。逐组核对两种 `Abs`、两种 `Clamp`、捕获的异常消息和实参顺序。返回值或抛出的异常类型与消息对照 CoreCLR，顺序须为 `123`。两组共 120,000 次比较，0 差异，见 `out/d6/returns/numbers.log`。抽样未加入 CI。

**上轮浮点验收。** 首轮差分发现 JS 的 `String(-0)` 丢失负号，两种运行时的指数记法也有差异。运行器现在显式传递负零，两端共用可往返的浮点格式，保持逐值精确比较。额外在独立 Node 上执行 `plain` 和 `baseline` 的 [MathOps](tests/corpus/bcl-bindings/BclBindings.cs)。用 `new Random(20261227)` 依次生成 10,000 组八字节，分别按前四字节及全部八字节解释成有符号整数，调用 `ClassifySingle` 和 `ClassifyDouble`。每组配置 20,000 次与 CoreCLR 比较，0 差异，见 `out/d6/managed/numbers.log`。该抽样未加入 CI。JS 引擎可归一化 NaN，跨引擎不保证载荷和信令状态。

**迁移成本。** 上表比较同一版本的优化开关。下表另取迁移前后输入未变的样例，开启优化，统计各自输出目录的全部 `.js` 和 `.mjs`，排除 `__runner.mjs`。整数对比包含导出注释和工具链补丁版本变化，两版 `System.Math` 与 `System.SR` 的 IL 转储逐字节一致。尚未证明性能收益。

| 样例 | 迁移前字节 | 迁移后字节 | 增量 |
| --- | ---: | ---: | ---: |
| `bcl-bindings` 列表身份 | 152,733 | 152,711 | −22 |
| `bcl-bindings` 查找迁入列表模块 | 160,973 | 161,259 | +286 |
| `scenario-int32` | 13,920 | 14,719 | +799 |
| `scenario-int64` | 13,152 | 13,437 | +285 |
| `scenario-float64`（上轮） | 10,299 | 12,245 | +1,946 |

框架方法实验覆盖整数和浮点算法、部分闭合值类型的构造与字段访问。实现还允许部分闭合泛型和简单引用类型进入验证，详见[当前检查范围](docs/CIL-FIRST.md#框架-il-的当前边界)。已验证的跨块指针来自托管方法，测试不涵盖非托管调用约定或任意手写 IL。现有基础适配仍需按实际表示和行为逐项复核。本轮未运行远端 CI 或其他平台。

## 既有基线

2026-12-25 完成 M16 本地验收。[M16 规则清单](docs/M16-CONTRACTS.md) 记录原判断、归属、扩展入口、反例和验证边界。[M15 报告](docs/M15-COMPILER.md) 保留编译效率对比，[M14 报告](docs/M14-REFACTOR.md) 记录阶段分层与原始验证范围。早期证据见 [M13](docs/M13-ILAST.md)、[96 个审查输入](docs/M13-AUDIT.tsv) 和 [当前逐节点见证](docs/ILAST-NODE-WITNESSES.tsv)。

## 生产路径

Compiler 直接引用 ICSharpCode.Decompiler 11.3.0.10298，CLI 经 Compiler 使用。ILSpy 生成并变换 ILFunction。SharpJs 按站点处理绑定、地址及值复制。普通与挂起方法共用 [ILAstTranslation](src/SharpJs.Compiler/Ir/Decompiler/ILAstTranslation.cs)，经结构化方法 IR 和 Acornima ESTree 输出 ES2022。生成模块无 ILSpy 运行时依赖。

| 关注点 | 实现与检查入口 |
|---|---|
| 验证与交接 | [Verification](src/SharpJs.Compiler/Ir/Verification/) 解析站点的目标语义。[Binding](src/SharpJs.Compiler/Ir/Binding/) 按 IL 位置交接操作，保持求值顺序和结果身份 |
| 声明 | [生成器](src/SharpJs.BCL.Generator/BindingDeclarationReader.cs)读取内部模块的声明，编译器使用基础声明和独立的优化索引，分析器只使用预检数据。[运行时模块](src/SharpJs.BCL/module/RuntimeModule.cs)通过内部白名单声明自举导入和编译器操作。[真实元数据回归](tests/SharpJs.Compiler.Tests/SharedSemanticsTests.cs)检查签名与拒绝优先级 |
| 分派 | [MethodDispatch](src/SharpJs.Compiler/Dispatching/MethodDispatch.cs) 统一非虚隐藏、虚槽、闭合接口、显式与默认实现。检查资源、委托和受约束调用的目标及空检查时机 |
| 上游恢复 | [生产管线](src/SharpJs.Compiler/Ir/Decompiler/ILAstPipeline.cs) 与 [高层变换](src/SharpJs.Compiler/Ir/Decompiler/HighLevelStatements.cs) 保留初始化器、命名实参、解构及复合写回的原始操作身份。矩阵见 [M9-NODES](docs/M9-NODES.md) |
| 语义 | [组合语料](tests/corpus/m11-semantics/) 对照可空值、模式、闭包、委托、异常、byref、装箱、泛型复制和异步接口。高层语料另测捕获环境和副作用顺序 |
| 挂起 | [恢复入口](src/SharpJs.Compiler/Ir/Decompiler/RecoveredBody.cs) 从 MoveNext 定位符号。合格的独立整数导出支持原生 async、同步与异步生成器。复杂 async 保留托管协议。无法保证迭代清理时诊断 |
| 目标层 | [ESTree 优化](src/SharpJs.Compiler/Emit/Output/EstreeOptimizer.cs) 保留接收者与来源位置。用 [完整源码预览](scripts/csharp/preview-readable.cs) 检查 golden，保留独立的双端行为验证 |
| 类型与运算 | [类型与内存场景](tests/corpus/m12-types/) 核对布尔、数组、泛型、元组、动态操作、表达式树转换、类型句柄和指针别名 |
| 集合与异步 | [集合实现](src/SharpJs.BCL/module/CollectionModule.Enumeration.cs) 保留更新和遍历语义。[异步场景](tests/corpus/async-m12/) 覆盖 WhenAll、取消、注册、异常及异步清理 |
| 链接 | [ModuleGraph.Links](src/SharpJs.Compiler/Emit/Modules/ModuleGraph.Links.cs) 核对具名导入、导出、别名与星号转发 |
| 初始化与组合 | [显式静态构造](src/SharpJs.Compiler/Emit/Types/JsEmitter.TypeInitialization.cs) 按闭合类型处理首次访问、重入和失败缓存。[组合语料](tests/corpus/m13-composition/) 另查 byref、协变、排序、表达式树和 WhenAny |
| 门禁 | [语言矩阵](tests/conformance/language/README.md) 逐程序集核对 287 个样本。[映射测试](tests/SharpJs.Compiler.Tests/M13LanguageTests.cs) 与独立驱动共用 [输入配置](tests/conformance/language/inputs.json)。[CI](.github/workflows/ci.yml) 合并测试访问记录与两轮结构报告 |

## M16 修改入口

- 新增运行时成员先核对 [规则清单](docs/M16-CONTRACTS.md#规则清单与扩展位置)。按需将重载差异和默认值请求放在自举实现旁，运行时操作号由对应的 VM 入口登记。用 [契约测试](tests/SharpJs.Compiler.Tests/M16ContractTests.cs) 检查相近签名。
- 数值转换从 [NumericConversion](src/SharpJs.Compiler/Ir/NumericConversion.cs) 进入。类型形状从 [TypeShapeInfo](src/SharpJs.Compiler/Metadata/TypeShapeInfo.cs) 进入。显式接口及挂起协议从 [MethodDispatch](src/SharpJs.Compiler/Dispatching/MethodDispatch.Protocols.cs) 进入。
- [源码检查](scripts/csharp/audit-contracts.cs) 已加入 CI。语法检查之外仍需审查别名传递、相等判断和调用语义。新增项目遵循 [工具契约](scripts/csharp/ToolingContract.cs)。

## 相关修改入口

- 白名单收敛的五阶段实现与边界见 [白名单设计与历史验证](docs/WHITELIST-DESIGN.md)。可达性、栈验证和 [manifest 成员清单](scripts/SharpJs.Manifest/Bindings/BindingManifestGenerator.Members.cs) 通过 [WhiteListLookup](src/SharpJs.Compiler/Bindings/WhiteListLookup.cs) 共享框架重写链和拒绝优先级。分析器从同源索引检查框架调用。内部绑定维护见[生成绑定骨架](docs/JAZOR-ECMASCRIPT-REUSE.md#生成绑定骨架)。
- 修改重载时，从[所属模块](src/SharpJs.BCL/module/)的完整签名和实现入手。缺省参数与显式值由该重载的实现区分，显式禁用优先。新增绑定在对应语料中补充[逐 API 差分](tests/corpus/)。
- 修改泛型分派时，用 [同一个泛型方法](tests/conformance/language/m15-dispatch/M15NumericInterface.cs) 对照原语和自定义实现。用户运算符必须进入闭包。修改实参或分支恢复时，核对 [副作用与整数结果](tests/conformance/language/m15-ast/)。
- 修改编译缓存时，先核对模块版本、读取器归属和释放时机。跨会话共享的核心库限于宿主映像。见 [解析测试](tests/SharpJs.Compiler.Tests/M15ResolutionTests.cs) 和 [并发确定性](tests/SharpJs.Compiler.Tests/SessionReuseTests.cs)。

## 历史本地验收

### 状态机回调与内联数组（2026-12-27，Linux x64，基于 `482aea3`）

- 异步构建器改用编译器按接口槽生成的回调，应用模块与所引用的自举模块需一起重新生成。泛型内联数组按实例字段解析元素，连续复制和嵌套复制保留结构元素隔离。ILSpy 内联默认值时按验证结果重建工厂调用。
- Release 构建零警告、零错误，4188 项测试通过，两种差分模式各 3208 步。Compiler 行覆盖率 98.16%、分支覆盖率 95.49%。[专项命令、差分反例与验收边界](docs/JAZOR-ECMASCRIPT-REUSE.md#状态机回调与内联数组验证)。

### 白名单收敛 Phase 5（2026-12-27，Linux x64，基于 `482aea3`）

- `manifest` 按元数据分组，列出实现接口和显式方法体，保留引用、可变参数、数组秩与 Web 宿主类型。可用 `--include-inherited` 展开基类。[专项测试](tests/SharpJs.Compiler.Tests/BindingManifestTests.cs) 将骨架与契约回编译，CLI 测试核对重复生成的文件字节。
- Release 构建零警告、零错误，4178 项测试通过。普通与 Source Map 差分各 3201 步，语言样本 287/287，IL reader 对照 36 个 DLL 无差异。大应用和真实库通过 LibNode 与独立 Node 对照。Compiler 行覆盖率 98.08%、分支覆盖率 95.39%。完整命令、证据和平台边界见 [白名单设计 §10.7](docs/WHITELIST-DESIGN.md)。

### 白名单收敛 Phase 4（2026-12-27，Linux x64，基于 `482aea3`）

- [分析器](src/SharpJs.Analyzer/FrameworkWhiteList.cs) 按框架程序集身份和完整重载查表。显式拒绝在模块外也报告原因。生成器校验编译器内部声明，IDE 只消费索引。
- Release 构建零警告、零错误，4174 项测试全过。另将分析器加载到全部 27 个语料项目，保留两条已有的泛型导出警告。普通与 Source Map 各 3201 步、语言样本 287/287 通过。Compiler 覆盖率行 98.07%、分支 95.32%。命令与未复测项目见 [白名单设计 §10.6](docs/WHITELIST-DESIGN.md)。

### 白名单收敛 Phase 3（2026-12-27，Linux x64，基于 `482aea3`）

- 框架成员按声明和虚槽回退。白名单负责载体实现，用户重写通过分派桥进入闭包。用 [合成 IL](tests/SharpJs.Compiler.Tests/WhiteListLookupTests.cs) 检查继承引用、就近拒绝、泛型替换和隐藏成员。
- [异常语料](tests/corpus/exceptions/) 77 步，含派生异常身份、基类构造和 `Message` 重写。[接口语料](tests/corpus/bcl-interfaces/) 35 步，含非泛型 `foreach` 正常退出、提前退出和异常清理。原生迭代器清理与异常传播另见 [Node 测试](tests/SharpJs.Compiler.Tests/NativeExceptionTests.cs)。
- Release 构建零警告、零错误，4166 项测试全部通过。普通与 Source Map 各 27 组、3201 步通过，语言样本 287/287，IL reader 对照 36 个 DLL 无差异。大应用与真实库在 LibNode 和独立 Node 均与 CoreCLR 一致。
- 本轮 Linux 覆盖率行 98.06%、分支 95.34%，通过双 95% 门禁。Windows 历史结果和 M16 基线复测见 [白名单设计 §10.3、§10.5](docs/WHITELIST-DESIGN.md)。本轮未复测 Windows 或远端 CI。

### M16 历史验收（2026-12-25，Linux x64，`6a64ff1`）

- 重建 Release 零警告、零错误。专项 76 项和全量 4113 项通过，零失败、零跳过。Compiler 行覆盖率 98.12%，分支覆盖率 95.53%，均超过 95% 门槛。与 M15 相比分别下降 0.20 和 0.63 个百分点。
- 扫描 337 个手写生产源码文件，直接片段匹配违规从 36 处降至 0 处。保留 4 处类型语法解析。9 个产物的公开及受保护声明、CLI 帮助与 M15 一致，332 份 WebIDL 离线再生成无差异。
- 287 个独立输入通过，其中 7 个为 [M16 契约样本](tests/conformance/language/m16-contracts/)。普通与 Source Map 各 26 组、3158 步通过，含模块图、声明和确定性。检查 94 个模块、92 份映射及 15 份 golden。
- 2601 个方法体均使用 ilspy-estree-v3。无栈槽声明和分派循环。两轮报告逐字节一致。语料覆盖 90 种有效节点，专项测试补齐 8 种。
- 35 个程序集、26274 个方法、314858 条指令及 380 个异常区域通过 ildasm 与 ILSpy 对照，零问题、零未核对。
- [大应用](tests/conformance/large-app/README.md) 和 [真实库](tests/conformance/real-library/README.md) 在 LibNode、外部 Node、JavaScriptCore 和 SpiderMonkey 均与 CoreCLR 一致。

## 验证边界

非泛型 WhenAll 的多个任务失败时，按输入顺序选出的异常可能与 CoreCLR 按完成顺序选出的异常不同。动态绑定、表达式树、内存布局与异步迭代仍受输入形状限制。JSON、字符串比较和第三方调用的范围见 [M13 报告](docs/M13-ILAST.md#适用边界)。Unix CoreCLR 无法执行托管变参调用，相关用例检查真实签名和 JS 结果。本轮未复测浏览器断点。本轮在 Linux x64 运行，未执行 NuGet 漏洞审计、Windows、macOS、ARM、musl 或远端 CI。
