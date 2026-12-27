# SharpJs CIL→JS 编译器方案文档

| | |
| --- | --- |
| 版本 | 0.14（M16 硬编码审计与规则归属，O1–O8 保持关闭） |
| 日期 | 2026-12-25 |
| 状态 | M0–M16 已通过本地验收。M16 标准见 §10.16，实测见 [规则清单](docs/M16-CONTRACTS.md) |
| 品牌与命名 | `SharpJs` / `SharpJs.Compiler` / `SharpJs.Analyzer` / CLI `sharpjs` / 诊断码 `SJS*`（O4 已关闭） |
| 目标基线 | .NET 11（`net11.0`，SDK `11.0.100`，O8 已关闭） · ES2022 ESM · 进程内 `LibNode 26.3.28`（Node.js `26.15.0`） |
| 外部参考 | [devhxj/Jazor](https://github.com/devhxj/Jazor)（类即模块契约参考、绑定操作词汇、`module/*Module.cs` 与 WebIDL 生成器参考；SharpJs 自身契约统一位于 `namespace SharpJs.Web;`，特性前缀为 `[ESModule]` 等） |

**版本沿革**

| 版本 | 主要变更 |
| --- | --- |
| 0.1–0.3 | 初始收敛：类即模块、外来特性惰性、ES2022、closed-world、`.js` + 伴随 `.d.ts` |
| 0.3.1 | 确立 SharpJs 第一人称定位；关闭 O2（S.R.M + 自写 IL reader）与 O8（`net11.0`） |
| 0.4 | 关闭 O1/O3/O4/O5/O6/O7；统一命名为 `SharpJs.Compiler` / `sharpjs` / `SJS*`；改二方差分（CoreCLR vs Node）；IR 改为类型化栈槽 + 显式 CFG；将 Lean 4、过早优化、`dynamic`/反射/表达式树移出主干；里程碑收敛为 M0–M5，14 份 `plan/` 合并为 [`ROADMAP.md`](ROADMAP.md) |
| 0.5 | 补齐七项关键契约：CoreLib 绑定截断边界、`BigInt` 64 位截断与 `nint`/`nuint`/`decimal`、`byref` 两级降级、最小 RTA 与 `constrained.`、CFG 分发循环兜底、重载禁用（`SJS0008`）/保留字转义/装箱与 `null` 语义、同步循环 TDZ 诊断 |
| 0.6 | M8 保留自写 CIL/CFG 验证，直接复用 ILSpy 的 `ILFunction` 和 IL 变换，由 SharpJs 转换到 ESTree |
| 0.7 | M9 移除旧结构器，按 IL 位置关联已验证操作，统一异常与状态机方法翻译，限制原生协议替换 |
| 0.8 | M10 按方法保留 ILSpy 高层节点，验证层隔离栈槽，扩展可空值、资源、局部函数和原生挂起协议 |
| 0.9 | M11 统一方法槽解析及普通和挂起方法的 ILAst 翻译，新增初始化器恢复、ESTree 优化、组合语义和多引擎对照 |
| 0.10 | M12 增加 111 个独立语言样本、动态调用和内存操作，按实际生成方法统计全部有效 ILAst 节点 |
| 0.11 | M13 增加 96 个审查输入和组合用例，区分显式内部类型初始化与 ES 模块求值，按执行结果验证各种操作的组合 |
| 0.12 | M14 按职责重组编译阶段，统一声明签名、类型、调用和绑定语义，增加真实元数据与拒绝路径回归 |
| 0.13 | M15 以真实源码核对重载、求值顺序、精度、复制和任务状态。按元数据身份隔离缓存，固定输入比较编译开销 |
| 0.14 | M16 归并运行时重载、框架身份、内存、协议和工具规则，增加直接片段匹配检查 |

---

## 0. 摘要

**SharpJs** 是一个独立的 **CIL→JavaScript 编译器**：`dotnet build` 产出实现程序集后，SharpJs 直接读取 CIL 元数据与 IL 方法体，以 `[ESModule]` 标记的静态类为模块单元，做封闭世界编译，产出 **ES2022 ES Module（`.js`）+ 伴随类型声明（`.d.ts`）**。模块契约参考 Jazor 的类即模块设计，但管线完全从 CIL 出发而非 Roslyn 源码树。**CoreCLR 是 ECMA-335 语义的唯一权威 oracle**；支持边界由 IL 可编译覆盖与受差分约束的绑定活表共同决定。

## 1. 背景与定位

### 1.1 为什么从 CIL 出发

- **降级已完成**：async 状态机、迭代器、闭包捕获、插值字符串 handler、模式匹配等都已由 Roslyn 展开为标准、扁平的 IL 指令流，无需随 C# 版本重复实现源码级降级。
- **依赖即可达**：NuGet 依赖的 IL 就在 DLL 中，纯托管库代码可直接纳入封闭世界可达性分析。
- **契约更简单**：特性即 CustomAttribute 表记录，按全名匹配，特性程序集永不加载、不执行。

### 1.2 参考项目

| 项目 | 路线 | 参考价值 |
| --- | --- | --- |
| Jazor | Roslyn 源码→JS，class-as-module | 模块特性契约与 SDK 体验参考 |
| JSIL / IL2JS / Netjs | 历史 CIL→JS/TS | opcode 映射、栈模拟与类型映射先例 |
| NetWasm | CIL→Wasm，S.R.M 风格元数据层，closed-world + 单态化 | 架构分层参考（元数据、控制流降级） |
| Fable | 源码→JS，BCL→JS 映射表 | 绑定生态策略参考 |

## 2. 目标、非目标与延期项

**目标**

1. 从实现程序集（DLL）编译出语义正确、可经 CoreCLR vs Node 二方差分验证的 ES2022 模块。
2. 模块单元 = `[ESModule("path.js")]` 静态类；导出面由 C# 可见性决定。
3. 封闭世界：仅可达代码进产物；泛型单态化。
4. SDK 体验：`dotnet build` 后按特性路径自动落盘，支持增量构建。
5. 确定性输出：同输入逐字节同输出。
6. 产物 `.js` + 伴随 `.d.ts`：JS 消费者零构建直接 import，TS 消费者获得完整类型。

**硬性非目标**

- 运行时加载程序集 / `Reflection.Emit`（运行时无 IL）。
- 共享内存语义的托管线程（Workers ≠ Threads）；blocking-over-async。
- 不可验证 IL / 超出支持模式的裸指针。
- 桌面 .NET 全量兼容；未映射且 IL 不可编译的 API 响亮失败（编译期诊断）。
- 入口限定是对导出面的限定，不是内部语言子集限定：可达内部代码可自由使用实例、struct、泛型、异常、async。

**非核心扩展方向（原 O9/O10）**

- 成员级反射、`Activator.CreateInstance` 工厂表、任意表达式树 `Compile()`、完整 DLR 运行时绑定、原生依赖包 JS 绑定。未来如有明确需求再单独设计，不占用主干里程碑。

**后期优化（待正确性闭环后由 benchmark 驱动）**

- 单字段 struct 标量化、`import()` 代码分割（常规前端生态已由 bundler 处理）、`i64` 双 word 逃逸分析、引用类型共享泛型（`__Canon` 式）、通用 async 状态机还原为原生 `async/await`、.NET 11 runtime-async IL。

**研究性探索（不在主干里程碑内）**

- Lean 4 形式化证明：待编译器 IR 与发射器稳定后按需单开实验，不阻塞开发或验收；当前只要求 IR 保持语义清晰、结构简洁。

## 3. 核心设计决策（ADR）

| 编号 | 决策 | 依据 |
| --- | --- | --- |
| **D1** | 类即模块：入口 = 静态类 + `[ESModule("path.js")]` | 模块身份、路径、导出面、私有状态、初始化在单类内局部可判定 |
| **D2** | 拒绝 `[JSExport]`/`[JSImport]` 作为契约 | 方法级散点标记表达不了模块结构与组合语义 |
| **D3** | 外来特性惰性化（全称规则），失败必须响亮 | 词汇表外特性无编译语义，无需否认清单；不可达自动丢弃，可达且未映射统一报编译期诊断 |
| **D4** | 输出标准 = ES2022 ESM | 原生支持 BigInt、top-level await、`Error.cause`、class fields / static blocks、`at()`、`Object.hasOwn`、RegExp `/d` |
| **D5** | 编组契约自主，correctness-first | 不继承历史精度妥协（如 `long`/`ulong` 默认 BigInt） |
| **D6** | 绑定机制是边界扩展点 | 纯托管代码走 IL 编译；JS 侧实现走绑定活表，逐 API 受差分约束 |
| **D7** | 封闭世界 + 泛型单态化 | 根 = 模块导出面；按 `(assembly, token, type-args, method-args)` / `(assembly, token, type-args)` 缓存 |
| **D8** | 使用 S.R.M 和自写 IL reader 扫描与验证，直接复用 `ICSharpCode.Decompiler` 恢复结构（O2 已关闭） | Compiler 在编译期使用引擎，CLI 通过 Compiler 使用。SharpJs 从 ILAst 直接构造 ESTree，输出模块无 ILSpy 运行时依赖 |
| **D9** | 产物 = `.js` + 伴随 `.d.ts`，非 TS | 零构建直接 import、无 tsc 进可信基、完全确定性 |

## 4. 契约规范

### 4.1 特性表与使用范围（O1 已关闭）

业务代码只使用 `SharpJs.Web` 公开的三个特性。模块之间的引用由 CIL 调用和字段访问确定。

| 特性 | 目标 | 语义 |
| --- | --- | --- |
| `SharpJs.Web.ESModuleAttribute("path.js")`（定义于 `SharpJs.Web`） | 静态类 | 声明一个模块：必填输出路径、导出面、私有状态、初始化 |
| `SharpJs.Web.ESInlineAttribute("template")` | `extern` 方法、构造函数、访问器 | 声明单个 JS 表达式。参数占位符从 `__arg1` 开始，实例方法首个参数为接收者。不能替代已有 C# 实现 |
| `SharpJs.Web.ESNameAttribute("name")` | 方法、字段、属性、参数、枚举 | 指定模块中的名称或 WebIDL 线级名称。模块属性默认派生 `get_<name>` 和 `set_<name>`，访问器自己的名称优先。枚举项可保留空字符串 |

下列特性只由框架内部使用。`ESHost` 与 `ESPreserve` 由 Web 投影程序集声明；`RuntimeIntrinsic` 由 `SharpJs.Runtime` 声明；绑定特性和 `BindingOp` 在绑定项目内部定义，命名空间沿用 `SharpJs.Web` 以保持元数据兼容。`manifest` 向绑定开发者提供同一份内部声明 `BindingContract.cs`。编译器只扫描内置及通过 `--binding` 显式指定的绑定源。

| 内部特性 | 目标 | 语义 |
| --- | --- | --- |
| `SharpJs.Web.ESHostAttribute` | 宿主投影类型/接口 | 标记 `SharpJs.Web` 宿主投影类/结构体/接口（含 WebIDL 生成类型），在可达性与类型发射阶段自动截断、不产出 `types.mjs` |
| `SharpJs.Web.ESPreserveAttribute` | 宿主投影方法参数 | 标记传递给可迭代宿主 API 的数组参数，按整体数组保留而非展开为变长实参 |
| `SharpJs.Web.ESBindingAttribute("fullSignature")` / `(BindingOp op, "fullSignature", target = null)` | 绑定程序集中的 `static` 方法 | 声明绑定策略（可选命名属性 `FidelityNote`、`DifferentialCase`）：`Import` 编译自举 C# 方法体至 `bindings.mjs`，`Inline` 展开单表达式模板（1-based `__argN`），`Alias` 直连原生 JS 调用名（如 `Math.sqrt`），`Discard` 显式拒绝并报 `SJS0009` |
| `SharpJs.Web.ESBindingTypeAttribute("fullTypeName")` | 绑定程序集/类/结构 | 声明需在可达性阶段截断的运行时类型（无需加载绑定程序集） |
| `SharpJs.Runtime.RuntimeIntrinsicAttribute(RuntimeOp)` | `SharpJs.Runtime` 公开 `static` 方法 | 声明编译器运行时操作映射，并可附带 BCL 绑定（`Binds`）、框架 CIL 调用（`CilCall`）、只读静态字段工厂（`CilField`）、默认值工厂（`DefaultValueFor`）与实参适配元数据（详见 §8、§10.14） |

匹配与校验规则：
- 按**特性类型全名**字符串匹配；构造参数从 blob 解码；特性程序集永不加载、不执行。词汇表外特性一律惰性（D3）。
- `[ESModule]` 必须提供相对路径。缺参、空白、绝对路径、盘符、`..` 段、控制字符或占用编译器保留产物报 **`SJS0001`**。统一使用 `/` 分隔，跳过空段和 `.` 段。
- 仅限静态类。非 `abstract + sealed` 类报 **`SJS0002`**，特性 blob 无法解码报 **`SJS0006`**。
- 规范化后同时检查模块、配套声明文件（`.js` 对应 `.d.ts`，`.mjs` 对应 `.d.mts`）和父目录。文件重名或文件与目录冲突报 **`SJS0003`**。Windows 上比较路径时忽略大小写。

### 4.2 可见性 → ESM 映射（O6、O7 已关闭）

| CIL / 元数据 | ESM 产物 |
| --- | --- |
| `static class`（`abstract + sealed`）+ 特性 | 一个 `.js` / `.mjs`，路径取自特性 |
| `public static` 非泛型方法 | `export function` |
| `public static` 泛型方法 | 扫描期发 **`SJS0007`** 警告。若方法体与具体类型无关（如 `B.Echo<T>(T x) => x`），则发射一个擦除类型参数的 JS 函数及泛型 `.d.ts`。同模块、跨模块调用和委托引用均使用该导出名。依赖具体 `T` 语义（如 `typeof(T)`、值类型布局、约束虚派发）时在发射前报编译期错误 |
| `private` / `internal static` 方法 | 模块私有函数（可达才编译） |
| `public static` 可写字段 | `export let` + 导出 `__set_<Name>`（仅用于跨模块写，不进 `.d.ts`） |
| `public static readonly` 字段 | `export let`（仅 `.cctor` 内写） |
| `private static` 字段 | 模块级 `let` |
| `const` / literal 字段 | `export const`，调用点内联 |
| `public static` 属性（O6 已关闭） | 使用属性的 `ESName` 或原名导出 `get_<Prop>` / `set_<Prop>`。访问器上单独声明的 `ESName` 覆盖该访问器的完整导出名 |
| `.cctor` | 模块顶层 eager 初始化语句（ESM 单次求值；O5 已关闭） |
| 对另一模块类的引用 | `import { … } from "./that.js"` |
| `partial static class` | 一个 TypeDef → 一个模块 |
| `default export`（O7 已关闭） | **不支持**（统一使用具名导出） |

补充约束：
- **导出名唯一**。模块成员按 `ESName` 或默认规则取名。重载可显式指定不同名称，最终名称冲突报 **`SJS0008`**。内部/私有方法与单态化泛型实例按签名做确定性命名。
- **JS 保留字与非法标识符转义**：与 ECMAScript 关键字、严格模式保留字、`arguments`、`eval` 或编译器保留前缀（`__set_`、`$pc`、`$type`）冲突的标识符统一加前缀 `$`；非 JS 合法标识符字符（如 `<`、`>`、`` ` ``、`/`）做确定性编码；公开导出面在转义后仍须唯一。

用户模块的成员名还需避开栈槽和局部名（`s` 或 `l` 后接数字）和发射器使用的内建名字。命中时加 `$` 前缀，具体名单由编译器和分析器共享的 [JsIdentifier](src/SharpJs.Compiler/Emit/JsIdentifier.cs) 定义。参数也要避开所在模块成员，字段和方法转义后冲突报 `SJS0008`。自举运行时模块保留其内部导出契约。

### 4.3 编组表（边界默认值，O3 已关闭）

| C# 类型 | 内部表示 | 边界形态 |
| --- | --- | --- |
| `bool` | `boolean` | `boolean` |
| `byte`/`sbyte`/`short`/`ushort`/`int`/`uint` | `number`（i32 语义） | `number` |
| `long`/`ulong` | `BigInt`（64 位显式截断） | `BigInt` |
| `nint`/`nuint` | `BigInt`（64 位，对齐 64 位 CoreCLR） | `BigInt` |
| `float` | `number` + `Math.fround` | `number` |
| `double` | `number` | `number` |
| `char` | `number`（UTF-16 code unit） | `string`（长度 1，边界 wrapper 转换） |
| `string` | JS `string` | `string` |
| `Task` / `Task<T>` | `Promise` | `Promise` |
| `delegate` | function / 绑定闭包 | function |
| 基元数组 | `TypedArray`（`bool[]` 映射 `Array<boolean>`） | `TypedArray`（`bool[]` → `Array<boolean>`） |
| 引用数组 | JS `Array` + 协变/边界检查 | `Array` |
| `struct` | 全量 clone 的对象（M2） | plain object |
| `decimal` | `BigInt` 96 位尾数/scale 运行时（`SharpJs.Runtime`） | 运行时对象（`.d.ts`: `unknown`） |
| `null` / `void` | `null`（`void` 无值） | `null` / `undefined` |
| 其余（`DateTime` 等） | 绑定活表决定 | 绑定活表决定 |

内部运算一律保 ECMA-335 语义；**C# `null` 在内部与边界统一映射为 JS `null`（绝不用 `undefined`，只有 `void` 返回值为 `undefined`）**。同一份编组数据驱动边界转换与 `.d.ts` 渲染。比较结果在 CIL 求值栈上可为 i4。布尔返回值、字段和布尔数组元素写入时须保留 JS `boolean`。异步结果在完成原 Promise 时转换，以保留对象身份和等待器状态。

### 4.4 `.d.ts` 生成规则

- 每个 `.js` 模块伴随同名 `.d.ts`。
- 只渲染 `[ESModule]` 类的公开面（public static 方法、字段、属性），按 §4.3 投影。
- 不暴露 `__set_*` 等跨模块写降级产物。
- `public static` 字段渲染为 `export let`（live binding，外部只读）。
- 与实际 JS 导出面的一致性由廉价断言守卫（名称与元数一致）。

## 5. 编译器架构

### 5.1 管线

```
dotnet build（Roslyn，不变）
   │  实现程序集 + 依赖闭包（读实现 DLL，不读 ref DLL）
   ▼
[1] 元数据层（S.R.M）：表 / 签名 / blob 解码、type forwarder
   ▼
[2] 根扫描：[ESModule] 静态类 → 模块记录（路径、导出面）
   ▼
[3] 可达性闭包 + 泛型实例化收集；跨模块引用 → 模块图边
   ▼
[4] IL 解码 → 类型化栈槽 IR + 显式 CFG（合并点栈深度与栈类型校验）
   ▼
[5] ILSpy 读取同一方法体 → ILFunction → 运行上游 IL 变换，恢复变量、表达式和结构化控制流
   ▼
[6] SharpJs 访问 ILAst → Acornima ESTree，处理调用、作用域、模块绑定、值类型、异常与 async
   ▼
[7] 构建整模块 ESTree，按静态导入和再导出分析 TLA 循环与 TDZ（§7.4）
   ▼
[8] Acornima 逐模块打印（含 runtime.mjs，确定性排序）+ .d.ts 渲染
```

### 5.2 IL 结构恢复与类型化 IR

- **输入验证**。自写 reader 为基本块建边，在合并点检查栈深和 ECMA-335 校验栈类型。类型化栈槽 IR 仅负责 CIL/CFG 语义验证。不可验证的输入直接报编译期错误。
- **结构恢复**。验证成功后，`ICSharpCode.Decompiler.IL.ILReader` 从同一实现映像读取原方法体。使用 `ILFunction.RunTransforms` 执行上游变换，保留组内顺序和重访规则。以变换后的 `ILFunction` 作为独立于 JS 发射器的方法 IR。
- **语义关联**。按映像、方法、闭合实例、原始 IL 范围和操作种类关联验证结果与绑定。变量和控制流出口按上游对象身份解析，避免按栈槽号或显示名反推含义。
- **目标转换**。参考 ILSpy 的 `ExpressionBuilder`、`StatementBuilder` 和 `CallBuilder`，由 SharpJs 直接访问 ILAst。表达式携带类型、值或地址、必要的前缀语句和来源。按原路径求值，保留共享结果、别名写入及接收者检查前的实参求值。
- **回退和诊断**。无法证明某项高层改写安全时，可关闭该改写并从原方法体重读。异常搜索、不可归约控制流和 async 状态机按 §6 保留专用语义。记录实际阶段、方法、位置、节点和回退原因。无法安全转换时明确诊断。
- **Acornima 发射边界**。模块/导入/导出、类型与类、函数、局部声明、调用、内联模板、委托、运行时辅助调用、算术表达式、字段/对象/数组操作及控制流均构造 Acornima AST，再由统一打印器输出。所有内置辅助函数均由 `SharpJs.Runtime` 的 C# 方法按需编译成唯一 `runtime.mjs`，低层 JavaScript 仅作为 `SharpJs.Web` 宿主投影的原语模板。`.d.ts` 和 JSDoc 是独立声明/注释输出，不属于 JavaScript 语法树。
- **验证边界**：JavaScript 语法、导入图和导出面必须通过 Acornima AST 检查。正则表达式不得承担 JavaScript 语法或语义匹配。

### 5.3 反编译质量目标（M8）

[M8–M9 主报告](docs/ILSPY-ALGORITHM-REVIEW.md) 说明上游变换、访问器和反例。[生产管线](src/SharpJs.Compiler/Ir/StructuredMethodPipeline.cs) 对普通方法、异常处理器与异步状态机统一消费真实 ILAst。[BoundMethod](src/SharpJs.Compiler/Ir/Binding/BoundMethod.cs) 将验证结果按指令位置转换为无栈槽的语义操作。目标层只保存 JS 的求值顺序、变量、存储、词法范围和来源。验证、绑定证明与协议诊断仍能读取原始 CFG。详见 [M9 实测](docs/ILAST-INTEGRATION.md#8-m9-集中验证)。

验收要求如下。

1. 从正式 Compiler 入口验证普通方法的 ESTree 访问器实际消费库生成的 `ILFunction`。生产编译器直接引用引擎，CLI 发布与 MSBuild 工具能解析依赖。普通方法不再调用自研通用结构恢复。
2. 恢复求值栈表达式、真实局部变量和可读名称。保留求值顺序、副作用单次求值、别名、异常时机及跨模块绑定。
3. 恢复 `if`、条件表达式、短路逻辑、`while`、`do/while`、`for`、`foreach` 可识别形状、`switch`、构造器和实例调用。异常、byref、值类型复制、委托与 async 必须保留现有语义。无法安全简化时保留原操作。仍无法翻译时给出可定位诊断，拒绝全部输出。
4. 使用完整 C# 源码到 JS golden 测试覆盖以上结构，检查整个模块输出。每个语法类别另有 CoreCLR 与 JS 差分证据。常见普通方法不得输出 `s0`/`s1` 临时栈槽或 `$pc` 分派循环。
5. 功能与样例齐备后集中执行 Release 构建、定向及全量测试、全语料普通和 source map 双模式差分、IL 对照及逐文件确定性检查。核对模块图、声明和映射，记录同输入的 JS 字节数、编译耗时及分配量。

阶段顺序见 §5.1。完整模块快照与语义差分共享 C# 源码，差分运行器对两次独立编译逐文件校验确定性。

### 5.4 可达性截断与虚派发（M1/M2）

- **CoreLib / 共享框架截断边界**：可达性分析**先查绑定活表**（M1 含 `String.Concat` 等最小内置拦截项），**命中即立即停止向下追踪其 IL**。对共享框架程序集（`System.Private.CoreLib`、`System.Runtime` 等）未命中项，仅在显式允许的纯托管范围内跟进 IL，避免爬入 `InternalCall` / `P/Invoke` 撑爆闭包；未命中且含不可编译实现统一报编译期诊断。
- **最小 RTA 与非模块 `.cctor`（M2）**：维护 `AllocatedTypes`（经 `newobj`/`initobj`/`box`/`newarr` 等可达的具体类型集合）。凡被调用的虚方法/接口槽，自动将 `AllocatedTypes` 中匹配的 override/接口实现入队；凡可达的非模块类型，自动将其 `.cctor` 入队。
- **`constrained.` 前缀（M2）**：`constrained. T` 须与紧随的 `callvirt` 联合解析（值类型若重写目标方法则免装箱直调，泛型 `T` 在单态化后按实参解析）。

### 5.5 ES2022 特性与运行基线

- 特性用途：`BigInt`（i64）、top-level await（无环异步初始化绑定）、`Error.cause`（`InnerException`）、class fields / `#private` / static blocks（内部类型与内部 `.cctor`）、`at()`（`^1`）、`Object.hasOwn`、RegExp `/d`。
- 运行基线：目标 TFM `net11.0`（SDK `11.0.100`）；JS 测试基线为进程内 `Microsoft.JavaScript.LibNode` 26.3.28（Node.js `26.15.0`，无需本机 `node`）；输出确定性（稳定排序、无时间戳、无随机名、重跑逐字节一致）。

## 6. 语义规范（必须做对的清单）

### 6.1 数值（M2）

- `i32` / `u32`：add/sub/mul 用 `| 0` / `Math.imul`，`*.ovf` 显式溢出检查；`div`/`rem` 向零截断且 **`INT_MIN / -1` 抛 `System.OverflowException`**（`ArithmeticException` 子类）；shift 天然 `& 31`。无符号指令（`div.un`/`rem.un`/`shr.un`/`clt.un`/`cgt.un`）按 `>>> 0` 解释操作数，写回 `int32` 栈槽时仍按 `| 0` 截断。
- `i64` / `u64`：全 `BigInt`；**每次算术、位运算、一元取反后必须显式截断**（`i64` 用 `BigInt.asIntN(64, x)`，`u64` 用 `BigInt.asUintN(64, x)`，避免 JS `BigInt` 无限精度不回绕）；`div`/`rem` 向零截断 + `INT64_MIN / -1n` 特判；**shift 显式 `& 63n`**；无符号指令（`div.un`/`rem.un`/`shr.un`/`clt.un`/`cgt.un`）按 `BigInt.asUintN(64, x)` 解释操作数，写回 `int64` 栈槽时按 `BigInt.asIntN(64, res)` 归一化。
- `nint` / `nuint`（`IntPtr`/`UIntPtr`）：统一按 **64 位 `BigInt`** 语义编译（与 64 位 CoreCLR 的 `IntPtr.Size == 8` 和溢出边界一致；数组索引在边界检查后转 `Number(idx)`）。
- `decimal`：已通过 `SharpJs.Runtime` 的 C# 自举 `BigInt` 96 位尾数/scale(0..28) 运行时（`RuntimeModule.Decimal.cs` / `MarshallingTable`）实现，支持 Banker's rounding 与溢出/除零异常。
- `f32`：每个运算点与 `conv.r4` 后 `Math.fround`。
- `conv.*`：逐条对照 ECMA-335。

### 6.2 值类型拷贝与托管指针（`byref`，M1/M2）

- **按值副本**：CIL 中 `ldloc`/`ldarg`/传参对 value type 是**副本**。M2 在加载与传参点发射**全量显式 clone**，先保语义正确（标量化等优化延后）。
- **`byref` 两级规则**（覆盖 `ldloca`/`ldarga`/`ref`/`out`/`ldflda`/`ldelema`）：
  1. **局部 struct 现场调用**（`ldloca`/`ldarga` 仅作为紧随其后的实例字段读写或实例方法/构造函数调用的 `this` 接收者）：直接传该 struct 的 JS 对象引用，**不在 `ldloca` 时 clone**。
  2. **跨函数传递或逃逸的 `byref`**（`ref`/`out` 参数、`ldflda`、`ldelema`、非紧邻消费的 `ldloca`）：统一降级为轻量指针槽 `{ get(), set(v) }`（单一抽象通吃局部变量、字段与数组元素）。

### 6.3 静态字段与 `.cctor`（O5 已关闭）

导出模块保留 ESM 顶层单次求值，标记为 `beforefieldinit` 的内部类型允许提前初始化。对带显式 `.cctor` 且未标记 `beforefieldinit` 的内部类型，首次访问静态字段或取地址、调用静态方法或实例构造器、调用值类型实例方法时触发初始化。每个闭合类型独立保存状态，递归进入可见已经写入的字段。初始化失败包装为 `TypeInitializationException`，保留原始异常，后续访问重抛且不重试。静态构造同步执行。TLA 仅用于无环异步初始化绑定链（§7.4）。

### 6.4 调用、委托与装箱（M2/M4）

先求值接收者和实参，再按 `callvirt` 语义检查 null。非虚方法绑定到声明，虚方法按原虚槽和重写链选择实现。接口槽区分闭合类型，解析 `MethodImpl`、重新实现和适用的默认接口方法。委托保留方法身份、目标对象和多播调用顺序。装箱保留类型标记，结构体复制时保留原型。`unbox` 返回指向箱内值的托管地址，`unbox.any` 按值取副本，引用类型的 `box` 保留对象身份。

### 6.5 异常（M3）

对连续且严格嵌套的 IL 保护区域，先验证整个方法的控制流，再生成原生 `try`/`catch`/`finally`。同一保护区的多个捕获子句在单个 JS catch 中按元数据顺序匹配类型。未命中和 `rethrow` 均抛出原对象。`leave` 可转为顺序退出或带标签的 `break`，由 JS 执行沿途的 `finally`。循环、共享出口和恢复入口由 ILSpy 容器与分支目标决定。跨层跳出保留标签。恢复路径跳过首轮初始化和前测，从保存的 awaiter 读取结果。后续迭代执行前测并复用同一结果读取点。

存在可达 `filter` 时，自举运行时模块维护同步调用链上的处理器。原生路径在第一次异常清理前从内向外检查类型和过滤器，过滤器保留异常对象并共享原方法的局部变量，谓词抛错视为拒绝。清理正常结束才传递选择结果，清理再次抛出同一对象也要重新搜索。无过滤器且只执行已知局部操作的保护体可省略注册。运行时模块按需声明私有静态字段，只支持默认初值。

`fault` 限于异常退出，使用同一套搜索与清理逻辑。不可归约区域可局部使用分派。无法确定处理器或出口身份时报告错误，不生成部分产物。宿主 JS 或不同运行时实例之间不能保证跨帧搜索顺序。JS 与 CLR 栈轨迹仍有差异。`throw null` 在查找处理器前产生 `NullReferenceException`，`InnerException` 映射为 `Error.cause`。

### 6.6 async（M4）

默认保留 Roslyn 状态机，运行时以 Promise 实现任务协议。独立导出在没有托管调用方或取址、没有泛型和 byref、参数都是 int、上游完整变换与绑定核对均通过时，可将标准 `Task.Yield()` 和受支持的整数运算、分支、循环与清理恢复为原生 async/await。返回类型限 `Task`、`Task<int>`、`ValueTask` 和 `ValueTask<int>`。同步或异步的整数枚举器和可枚举对象可生成惰性生成器，后者每次枚举独立创建游标。保留提前关闭和嵌套 finally。不能保留释放契约时诊断。显式异步接口调用及 `await foreach` 可保留托管协议，当前仅验证默认取消令牌。通用 runtime-async IL 仍在范围外。

### 6.7 字符串与数组

`string` 直接映射 JS `string`；插值既要覆盖 `String.Concat` 也要覆盖 `DefaultInterpolatedStringHandler`。**`String.Concat` 等辅助函数须把 `null` 视作 `""`，禁止直接降级为 JS `+` 运算符**（避免 `null + "a"` 得到 `"nulla"`）。数组需边界检查与引用数组协变检查（`ArrayTypeMismatchException`）。

### 6.8 已知偏差登记

| 项 | 处置 |
| --- | --- |
| 模块 `.cctor` 时序 | 导出模块遵循 ESM 顶层求值。显式内部类型的初始化规则见 §6.3 |
| `filter` 子句 rethrow 形态 | 语义等价，栈轨迹存在差异 |
| blocking-over-async | JS 无法阻塞，诊断或拒绝 |
| **TLA × 循环模块初始化** | **禁止**，发射前分析并报编译期错误（§7.4） |
| **同步循环 × 顶层 `.cctor` TDZ** | 发射前检测并报编译期警告；仅保证函数调用与求值后的 live binding 读写安全（§7.4） |
| 绑定 API 语义差异 | 逐 API 登记于绑定活表 |

## 7. 模块代数

1. **跨模块引用 = `import`**。`A` 调 `B.Foo()` 生成具名导入，合法导出名优先保留，冲突时按本地作用域依次追加 `$1`、`$2`。模块路径只用于计算相对导入地址。BCL 签名哈希只用于绑定标识。生成 import 图必须与 C# 跨模块引用图同构。
2. **字段读写与取址**。跨模块 `ldsfld` 读取实时导入绑定，`stsfld` 调用目标模块导出的 `__set_<Field>`。`ldsflda` 通过运行时引用对象捕获读取函数和可写字段的 setter，取址产生的模块依赖也参与循环检查。导入按需分配本地别名，setter 不进声明文件。
3. **运行时导入**。绑定项目直接引用 `SharpJs.Runtime`，例如调用 `RuntimeModule.CreateQuery`。从方法引用推导依赖，和隐式 IL 操作需要的入口合并为一条导入。旧 `ESImport` 已移除。业务代码当前不能通过特性直接导入任意第三方 ESM 包。
4. **循环初始化规则（TLA 死锁与同步 TDZ）**：
   - **TLA × 循环（硬规则）**：带 TLA 的模块进入依赖循环会死锁。发射前做初始化图循环检测，命中即报编译期**错误**，绝不产出死锁产物。
   - 静态图覆盖用户模块、`types.mjs`、`bindings.mjs` 与 `runtime.mjs`。从最终 ESTree 读取静态导入、具名及星号再导出，按本地产物路径判定强连通分量。仅依赖循环而自身未入环的模块允许有 TLA。动态 `import()`、外部包的内部依赖不在这张图中。
   - **同步循环 × TDZ**：同步 `.cctor` 循环仅保证**函数调用与求值后的 live binding 读写**安全；若模块顶层 `.cctor` 在循环中直接读取对方尚未求值完毕的 `export let`，JS 会抛 `ReferenceError`（暂时性死区）。发射前分析检测到该模式时发编译期警告并登记为已知限制。

## 8. 绑定治理（M5）

- 绑定活表 schema：`API 全名 | 策略(IL编译 / JS绑定 / 自举 C# 绑定) | 保真注记 | 差分用例集 | 状态(supported/bound/refused)`。
- 键为 **API 全名**，与外来特性无关（符合 D3）。
- **框架设计原则**。优先让特例通过通用机制和声明表达。新增一个 BCL 重载、宿主投影、类型别名或默认值工厂，应只需修改对应的生产模块及其用例。遇到无法表达的语义，先辨明可复用的操作和实际依赖的 CIL 上下文，再扩展契约。禁止为单一 API 在可达性、IR 和发射器各维护一份名称判断。
- **声明式与自举**。宿主库提供 `ESModule`、`ESName`、`ESInline` 三个公开特性。WebIDL 生成和 Jazor 源码同步独立执行。构建时 `SharpJs.Bindings.Generator` 用 S.R.M 读取宿主、绑定和运行时程序集，生成类型、成员、宿主调用、默认值和全局名称表。编译器按规范 CIL 签名或经 MVID 校验的本地元数据令牌查表，分析器消费同源的拒绝记录。扩展程序集使用同一解码器。
- **策略**。类型声明提供宿主身份或原生别名。成员可由 `Inline`、`Alias`、`Import`、`Compile`、`Discard` 处理。`Compile` 通过自举入口的操作标识绑定 IR。`Import` 的长 BCL 签名用 SHA-256 前 8 字节生成稳定导出名，普通模块保留导出名。详见 [迁移记录](docs/JAZOR-ECMASCRIPT-REUSE.md)。
- **硬规则**：每一行放宽（含 JS 原语行与 `SharpJs.Bindings.Core` 绑定行，显式拒绝的 `Discard` 除外）都必须挂有逐 API 差分用例；没有差分证据的 API 不进活表。
- 未列入活表且 IL 不可编译（如 `extern`/P/Invoke、外来 `[JSImport]` 可达）统一报含全名的编译期错误。

## 9. SDK 集成与诊断

- MSBuild task（`build/SharpJs.targets`）挂在 `Build` 之后；输入 = 输出 DLL + 依赖闭包；按特性路径输出 `.js` 与 `.d.ts`；支持基于输入哈希的增量跳过；并自动注册独立 Roslyn IDE 预诊断分析器 `SharpJs.Analyzer`（可用 `<SharpJsAnalyzerEnabled>false</SharpJsAnalyzerEnabled>` 关闭）。
- 可选 `--source-map`、MSBuild 属性 `SharpJsSourceMap` 或编译 API 的 `sourceMap: true` 开启 Source Map v3。按 Portable PDB 序列点关联 IL 与 AST 语句，使用打印时的 UTF-16 偏移。仅为有可见映射的文件生成相邻 `.map`，不嵌入源文本。该选项和外部符号文件参与增量指纹。
- **已落地诊断码（M0–M16 + `SharpJs.Analyzer`）**：

| 诊断码 | 级别 | 触发条件 |
| --- | --- | --- |
| `SJS0001` | Error | `[ESModule]` 缺少有效相对路径或占用编译器保留产物 |
| `SJS0002` | Error | 标注 `[ESModule]` 的类型不是静态类（`abstract + sealed`） |
| `SJS0003` | Error | 规范化后的模块、声明文件或所需目录存在输出冲突 |
| `SJS0004` | Error | IL 方法体格式无效、签名解码失败或合并点栈校验失败 |
| `SJS0005` | Error | 输入程序集中未发现任何 `[ESModule]` 模块类 |
| `SJS0006` | Warning | 目标特性（如 `[ESModule]`）参数 blob 无法完整解码 |
| `SJS0007` | Warning | 公开泛型导出共享一个擦除类型参数的 JS 函数，方法体须与具体类型无关 |
| `SJS0008` | Error | 模块公开导出面出现同名方法重载或转义冲突 |
| `SJS0009` | Error | 可达且未命中绑定活表的外部/无体 API |
| `SJS0010` | Error | 方法使用了当前阶段尚未支持的 IL 指令或异常区域 |
| `SJS0011` | Error | 导出的泛型方法依赖具体 `T` 语义，无法按类型擦除导出 |
| `SJS0012` | Warning | 同步循环中模块顶层 `.cctor` 读取对方可变导出字段，存在 TDZ 风险 |
| `SJS0013` | Error | TLA 模块进入依赖循环，拒绝发射可能死锁的产物（§7.4、§10.4） |
| `SJS0014` | Error | 分析器检查契约参数为空或纯空白（枚举项 `[ESName("")]` 例外）。编译器拒绝无效或保留的模块别名 |
| `SJS0015` | Error | 内联表达式语法错误、占位符越界，或在同步表达式中使用顶层 `await` |
| `SJS0016` | Warning | 开启源码映射后读取调试符号时遇到格式或 I/O 错误。保留可用 IL 诊断，缺失或身份不匹配的 PDB 不提供源码位置 |

- 编译器覆盖 `SJS0001`–`SJS0016`。分析器预检 `SJS0001`–`SJS0003`、`SJS0007`–`SJS0009` 和 `SJS0014`–`SJS0015`。

## 10. 验证体系

1. **二方差分**：同一 C# 语料 → **CoreCLR（权威参考）vs SharpJs（进程内 `LibNode 26.3.28` / Node.js `26.15.0` 执行 ESM）**，逐条比对返回值/stdout，两者一致返回退出码 `0`。布尔观察值在格式化前必须通过 JS 类型检查。格式化错误独立报告，不能冒充被测方法的异常。
2. **IL reader 对照**。自写 reader 逐 opcode、偏移与异常范围对照 `ildasm` 和 `ICSharpCode.Decompiler` 11.3.0.10298。生产与测试共用同一上游引擎时，结构一致性检查不能替代 CoreCLR 与 JS 的独立行为差分。
3. **模块图同构 / `.d.ts` 一致性 / 响亮失败 / TLA×循环 / 绑定差分 / 定向与 fuzz**：按里程碑落地，遵循 YAGNI——**用到再建目录与测试**，优先并入现有测试入口而非为每项检查新建空目录或独立 `.csproj`。
4. **两条 CI 硬规则**：
   - TLA×循环必须报编译期诊断，不得产出死锁产物。
   - 每行绑定放宽必须有逐 API 差分证据。
5. **确定性**：钉住 SDK 版本；同输入两次编译输出逐字节一致。
6. **M6 完整 AST 与覆盖门槛**：所有编译器生成的 `.js`/`.mjs` 语法结构（模块、类型、函数、局部声明、IR 操作、CFG/异常 dispatcher、bindings/types/runtime 输出）由 Acornima AST 节点构造并统一打印；runtime helper 由 C# 自举实现并编译为 ES module。禁止以字符串拼接生成 JavaScript 语法或用正则表达式解释 JavaScript。仅允许字符串承载用户数据、JavaScript 字符串/数值字面量，以及真正来自外部绑定资产的 JS；外部资产并入输出前须经 Acornima ES2022 解析，解析/重打印不能替代编译器 runtime helper 的 C# 实现。新增不少于 **500 个有明确行为意图的 C# 场景**，通过 CoreCLR 与 SharpJs/Node 双方差分。对 `SharpJs.Compiler` 的可执行测试达到至少 **70% 行覆盖率与 70% 分支覆盖率**，报告由仓库配置的原生 MTP 测试命令生成，CI 对阈值失败即失败。场景数、覆盖率和 AST 化分别验收，不能互相替代。

### 10.6 M6 自举验证

`SharpJs.Runtime` 只引用 `SharpJs.Web`。`[ESModule("runtime.mjs")]` 声明模块身份。编译器从用户代码、类型和绑定实际请求的公开入口出发，通过 IR 调用、函数指针和指令隐式依赖求闭包。仅直接请求的入口对外导出。缺失实现、私有入口或运行时反向依赖用户模块、绑定和内部类型时，编译器报告 `SJS0009` 并放弃全部输出。

`RuntimeModuleTests` 检查真实 IL 方法体、按需导出与独立模块执行，禁止在运行时及相关宿主投影中藏入 JS 函数体。运行时字段必须私有，测试确认没有需要执行的类型初始化器。`NativeExceptionTests` 验证处理器状态在多次调用、异常逃逸和过滤器重入后恢复，且不改写冻结的异常对象。差分运行器使用固定测试模块读取 JSON 步骤，逐条核对两端输出数量、值和异常。实测数据和复现命令见 [ROADMAP.md](ROADMAP.md) 的 M6 小节。

### 10.7 M7 场景与覆盖率门禁

- 全量差分至少执行 **2000 个**带唯一 ID 和行为意图的场景。每个场景将同一输入交给 CoreCLR 与 SharpJs/Node，逐项比较结果或异常。保留模块图、声明、确定性及输出数量检查。
- 每条场景在 xUnit 中对应一个测试。每个项目按清单顺序运行一次，项目内共享两端的观测结果。独立差分命令复验相同清单，两次运行的场景数不相加。
- 在 M6 原有统计范围内，用原生 MTP Cobertura 验收 `SharpJs.Compiler`。行覆盖率和分支覆盖率分别至少 **95%**，按未舍入值判断，任一项不足即失败。CI 仅在采集步骤关闭分层编译并串行执行，完整测试继续使用默认执行设置。

### 10.8 源码参照测试

在测试项目中用 Roslyn 将内嵌 C# 源码编译为 Release 实现 DLL，再经生产编译器的 CIL、IR 与 Acornima AST 路径生成产物。[Translation](tests/SharpJs.Compiler.Tests/Translation) 中的预期代码由人工编写，`AssertScriptEqual` 仅统一换行符，逐字符比较整个目标模块。有多个模块时可分别断言文件、依赖和声明。诊断用例同时检查错误编号与无产物。此类测试与行为差分分别统计。

### 10.9 M9 结构与协议验证

[节点矩阵](docs/M9-NODES.md) 核对上游接口、变换工厂、翻译入口和拒绝策略。[反例矩阵](docs/M9-CASES.md) 对应报告中的 15 类行为，区分双端执行、AST 断言与诊断。普通和映射模式各自验证确定性，并核对除映射尾注外的 JS 字节。大应用另检验两端结果、编译分配与不同运行环境的产物摘要。

### 10.10 M10 高层 ILAst 与语义验证

[生产选择与验证](docs/M10-ILAST.md) 记录每组变换的启用条件。验证层把绑定、地址、值复制及控制转移投影为与栈深度无关的操作。检查树、执行树以及保守重读各自独立。目标层从 ILSpy 的 ILFunction 及这些操作构造 ESTree。

完整源码 golden 与差分同时覆盖普通结构、高层语义、挂起和恢复。高层访问器需要节点证据及可观察行为。常规语料检查每个方法的执行配置和生成代码中的栈槽、分派。两种映射模式独立核验确定性。已发布第三方程序集与源码移植的大应用分别执行，跨运行环境对照 CoreCLR 输出和编译产物。

### 10.11 M11 统一 ILAst 翻译与分派

直接消费 ILSpy 的 `ILFunction`。初始化器、命名实参和复合写回需能关联原始 IL 操作，保留实参求值顺序及值复制。方法分派按声明槽、闭合接口和 `MethodImpl` 解析，调用、委托与可达性采用相同规则。普通方法与可证明的原生挂起方法共用结构恢复及 ESTree 生成。优化必须保留副作用、调用接收者、来源位置和外部资产。

[十项实现与验收](docs/M11-ILAST.md) 覆盖完整源码 golden、含提前释放的同步及异步差分、两种映射模式、IL 双对照、结构统计、多个 JS 引擎和跨运行环境的产物摘要。真实性能以固定程序集、独立进程预热与重复编译为准，记录耗时、分配、工作集和 JS 大小。

### 10.12 M12 语言覆盖与 ILAst 节点

按比较与布尔、类型身份、分派与链接、集合与 LINQ、语言值语义、字符串与基础库、挂起与资源、验证矩阵八项核对。固定 111 个完整 C# 输入，逐项比较 CoreCLR 与 JS 结果。有效 ILAst 节点要求有真实转换及行为证据，两个无效节点必须诊断。合并测试与全语料的实际访问记录，保留不同输入集的独立统计。详见 [M12](docs/M12-ILAST.md)。

### 10.13 M13 组合语义与编译覆盖

保留 M12 全部样本并加入 [96 个审查输入](tests/conformance/language/audit/) 和边界组合。分别记录编译诊断、导入与运行错误、静默错译和通过。对照别名与复制、类型与分派、相等性、集合、数值与格式、LINQ 与基础库、异步资源、泛型与表达式树。输入清单、独立程序集、组合语料和真实第三方调用共同参与验证。

要求普通与 Source Map 全语料双端差分、模块图、声明一致、逐字节确定性、完整源码 golden、有效节点见证和零结构回退。对实际生成的 JS 比较结果和异常时机，单独统计编译器行与分支覆盖。性能不作为本阶段验收项。

### 10.14 M14 编译阶段与共享语义

元数据层提供类型与签名事实，分派层解析方法槽，验证层处理栈、地址和复制。按 IL 位置关联操作后，ILSpy 方法树与结构化方法 IR 之间的转换不依赖 JS 发射器。公开接口、诊断、可观察行为和完整模块 golden 应保持兼容。

运行时声明区分两种用途。`Binds` 进入绑定表并参与可达性截断，每个放宽项需要逐 API 差分。`CilCall` 为验证器索引已有框架调用，按原始 MemberRef 签名区分重载，闭合类型用于参数和返回值处理。显式绑定与拒绝优先。涉及地址、受约束调用、游标身份或额外默认值时，由能取得这些证据的阶段判定。见 [分层和验证](docs/M14-REFACTOR.md)。

### 10.15 M15 编译覆盖、生成质量与效率

用同一份完整源码清单和输入配置验证普通及 Source Map 路径。分别记录编译诊断、结构回退、运行失败和静默错译。对照实参写回、短路、默认接口分派、枚举与异常清理、窗口重叠、引用和值复制、数值舍入、字符串和异步任务状态。新增绑定提供逐 API 差分。重载使用原始签名与声明的实参适配规则，保留显式拒绝和覆盖优先级。

跨编译只复用身份可验证的只读信息。各会话独立持有可变状态和输入读取器，核对并发与串行输出。性能使用同一批 Release 实现程序集、预热次数和运行配置，记录多轮中位数、分配量及生成字节数。继续检查完整模块 golden、逐字节确定性、ILAst 节点、无栈槽及分派循环、IL 双对照与覆盖率。见 [M15 报告](docs/M15-COMPILER.md)。

### 10.16 M16 硬编码审计与规则归属

按规则归属消除重复判断。框架重载以元数据身份和完整签名为依据，默认实参和复制策略由实现声明。可达性、验证、ILAst 和发射复用同一解析结果。类型形状、IL 指令、编译器合成名和宿主投影各有独立解析边界。保留规范常量的原因、可扩展点与反例见 [M16 清单](docs/M16-CONTRACTS.md)。

在 CI 检查直接按显示名、签名和协议片段分派的写法。人工审查同名用户成员、显式接口、引用别名和副作用。保持公开 API、CLI 帮助和 WebIDL 输出，复验完整源码、双模式差分、逐字节确定性、IL 双对照、节点与覆盖率门槛。

## 11. 开放项状态

**O1–O8 全部关闭**；O9/O10 已移出核心开放项（见 §2 非核心扩展方向）。

| 编号 | 结论 |
| --- | --- |
| O1 | 已关闭。托管模块依赖来自类型化引用，旧的 `ESImport` 字符串桥接已移除，见 §4.1、§7 |
| O2 | 已关闭。S.R.M 与自写 reader 负责扫描和验证，ILSpy 提供 ILAst 与 IL 变换，SharpJs 实现 ILAst → ESTree，见 D8、§5 |
| O3 | 已关闭：`char → string(1)`、`struct → plain object`、基元数组 `TypedArray`（`bool[]` 映射 `Array<boolean>`）、引用数组 `Array` |
| O4 | 已关闭：品牌/项目/CLI/诊断码统一为 `SharpJs` / `SharpJs.Compiler` / `SharpJs.Analyzer` / `sharpjs` / `SJS*` |
| O5 | 已关闭。模块采用 ESM 顶层初始化，内部显式静态构造按 §6.3 在首次使用时执行 |
| O6 | 已关闭：公开静态属性导出 `get_<Prop>` / `set_<Prop>` |
| O7 | 已关闭：暂不支持 `default export` |
| O8 | 已关闭：目标基线 `net11.0`（SDK `11.0.100`）；runtime-async IL 归入后期优化 |

## 12. 参考

- ECMA-335（CLI 标准，语义唯一权威）
- [ILSpy 引擎版本与转换规则](docs/ILSPY-ALGORITHM-REVIEW.md)（M8–M9）
- [Jazor](https://github.com/devhxj/Jazor)（`[ECMAScriptModule]` 类即模块契约参考）
- [JSIL](https://github.com/sq/JSIL)、IL2JS、Netjs（历史 CIL→JS/TS）
- [NetWasm](https://github.com/zion-sati/netwasm)（架构分层参考）
- Fable（绑定生态策略参考）
- TypeScript declaration emit 约定（`.d.ts` 生成参考）

---

## 附录 A：端到端示例（单模块）

```csharp
using SharpJs.Web;

[ESModule("features/greetings.js")]
public static class Greetings
{
    public static string Create(string name) => $"Hello, {name}";
}
```

产物 `features/greetings.js` 与 `features/greetings.d.ts`：

```js
import { _ed4005d0c4e10889 } from "../bindings.mjs";

export function Create(name) {
  return _ed4005d0c4e10889("Hello, ", name);
}
```

```ts
export function Create(name: string): string;
```

## 附录 B：跨模块写降级

```csharp
[ESModule("a.js")]
public static class A
{
    public static void Bump() => B.Counter++;
}

[ESModule("b.js")]
public static class B
{
    public static int Counter;
}
```

```js
// 为便于阅读，省略导入别名。
// b.js
export let Counter = 0;
export function __set_Counter(v) { Counter = v | 0; }
// a.js
import { Counter, __set_Counter } from "./b.js";
export function Bump() { __set_Counter((Counter + 1) | 0); }
```

```ts
// b.d.ts —— __set_Counter 不进声明
export let Counter: number;
// a.d.ts
export function Bump(): void;
```
