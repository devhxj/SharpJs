# SharpJs CIL→JS 编译器方案文档

| | |
| --- | --- |
| 版本 | 0.5（补齐 M1–M4 七项关键语义与边界契约，O1–O8 全部关闭） |
| 日期 | 2026-12-22 |
| 状态 | M0–M7 与 `SharpJs.Analyzer` 已落地 |
| 品牌与命名 | `SharpJs` / `SharpJs.Compiler` / `SharpJs.Analyzer` / CLI `sharpjs` / 诊断码 `SJS*`（O4 已关闭） |
| 目标基线 | .NET 11（`net11.0`，SDK `11.0.100`，O8 已关闭） · ES2022 ESM · 进程内 `LibNode 26.3.28`（Node.js `26.15.0`） |
| 外部参考 | [devhxj/Jazor](https://github.com/devhxj/Jazor)（类即模块契约参考、绑定操作词汇、`module/*Module.cs` 与 WebIDL 生成器参考；SharpJs 自身契约统一位于 `namespace SharpJs.Web;`，特性前缀为 `[ESModule]` 等） |

**版本沿革**

| 版本 | 变更 |
| --- | --- |
| 0.1–0.3 | 初始收敛：类即模块、外来特性惰性、ES2022、closed-world、`.js` + 伴随 `.d.ts` |
| 0.3.1 | 确立 SharpJs 第一人称定位；关闭 O2（S.R.M + 自写 IL reader）与 O8（`net11.0`） |
| 0.4 | 关闭 O1/O3/O4/O5/O6/O7；统一命名为 `SharpJs.Compiler` / `sharpjs` / `SJS*`；改二方差分（CoreCLR vs Node）；IR 改为类型化栈槽 + 显式 CFG；将 Lean 4、过早优化、`dynamic`/反射/表达式树移出主干；里程碑收敛为 M0–M5，14 份 `plan/` 合并为 [`ROADMAP.md`](ROADMAP.md) |
| 0.5 | 补齐七项关键契约：CoreLib 绑定截断边界、`BigInt` 64 位截断与 `nint`/`nuint`/`decimal`、`byref` 两级降级、最小 RTA 与 `constrained.`、CFG 分发循环兜底、重载禁用（`SJS0008`）/保留字转义/装箱与 `null` 语义、同步循环 TDZ 诊断 |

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

**非核心扩展方向（不在 M0–M7 主干内，原 O9/O10）**

- 成员级反射、`Activator.CreateInstance` 工厂表、表达式树 `Compile()`、`dynamic`、原生依赖包 JS 绑定。未来如有明确需求再单独设计，不占用主干里程碑。

**后期优化（待正确性闭环后由 benchmark 驱动）**

- 单字段 struct 标量化、`import()` 代码分割（常规前端生态已由 bundler 处理）、`i64` 双 word 逃逸分析、引用类型共享泛型（`__Canon` 式）、async 状态机还原为原生 `async/await`、.NET 11 runtime-async IL。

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
| **D8** | 元数据层 = `System.Reflection.Metadata` + 自写 IL reader（O2 已关闭） | 零依赖、AOT 友好、语义自主，已通过 `ildasm` + `ICSharpCode.Decompiler` 11.3.0.10298 双 oracle 校验 |
| **D9** | 产物 = `.js` + 伴随 `.d.ts`，非 TS | 零构建直接 import、无 tsc 进可信基、完全确定性 |

## 4. 契约规范

### 4.1 特性表与使用范围（O1 已关闭）

业务代码只使用 `SharpJs.Web` 公开的三个特性。模块之间的引用由 CIL 调用和字段访问确定。

| 特性 | 目标 | 语义 |
| --- | --- | --- |
| `SharpJs.Web.ESModuleAttribute("path.js")`（定义于 `SharpJs.Web`） | 静态类 | 声明一个模块：必填输出路径、导出面、私有状态、初始化 |
| `SharpJs.Web.ESInlineAttribute("template")` | `extern` 方法、构造函数、访问器 | 声明单个 JS 表达式。参数占位符从 `__arg1` 开始，实例方法首个参数为接收者。不能替代已有 C# 实现 |
| `SharpJs.Web.ESNameAttribute("name")` | 方法、字段、属性、参数、枚举 | 指定模块中的名称或 WebIDL 线级名称。模块属性默认派生 `get_<name>` 和 `set_<name>`，访问器自己的名称优先。枚举项可保留空字符串 |

下列特性只由框架内部使用。`ESHost` 由 Web 投影程序集声明。绑定特性和 `BindingOp` 在绑定项目内部定义，命名空间沿用 `SharpJs.Web` 以保持元数据兼容。`manifest` 向绑定开发者提供同一份内部声明 `BindingContract.cs`。编译器只扫描内置及通过 `--binding` 显式指定的绑定源。

| 内部特性 | 目标 | 语义 |
| --- | --- | --- |
| `SharpJs.Web.ESHostAttribute` | 宿主投影类型/接口 | 标记 `SharpJs.Web` 宿主投影类/结构体/接口（含 WebIDL 生成类型），在可达性与类型发射阶段自动截断、不产出 `__types.js` |
| `SharpJs.Web.ESBindingAttribute("fullSignature")` / `(BindingOp op, "fullSignature", target = null)` | 绑定程序集中的 `static` 方法 | 声明绑定策略（可选命名属性 `FidelityNote`、`DifferentialCase`）：`Import` 编译自举 C# 方法体至 `__bindings.js`，`Inline` 展开单表达式模板（1-based `__argN`），`Alias` 直连原生 JS 调用名（如 `Math.sqrt`），`Discard` 显式拒绝并报 `SJS0009` |
| `SharpJs.Web.ESBindingTypeAttribute("fullTypeName")` | 绑定程序集/类/结构 | 声明需在可达性阶段截断的运行时类型（无需加载绑定程序集） |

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
| `public static` 泛型方法 | 扫描期发 **`SJS0007`** 警告（无调用点，无法静态单态化）；若方法体类型无关（如 `B.Echo<T>(T x) => x`）则按类型擦除 JS 函数 + 泛型 `.d.ts` 发射；若依赖具体 `T` 语义（如 `typeof(T)`、值类型布局、约束虚派发）则在发射前报编译期错误 |
| `private` / `internal static` 方法 | 模块私有函数（可达才编译） |
| `public static` 可写字段 | `export let` + 导出 `__set_<Name>`（仅用于跨模块写，不进 `.d.ts`） |
| `public static readonly` 字段 | `export let`（仅 `.cctor` 内写） |
| `private static` 字段 | 模块级 `let` |
| `const` / literal 字段 | `export const`，调用点内联 |
| `public static` 属性（O6 已关闭） | 直接按元数据方法名导出 `get_<Prop>` / `set_<Prop>` 函数 |
| `.cctor` | 模块顶层 eager 初始化语句（ESM 单次求值；O5 已关闭） |
| 对另一模块类的引用 | `import { … } from "./that.js"` |
| `partial static class` | 一个 TypeDef → 一个模块 |
| `default export`（O7 已关闭） | **不支持**（统一使用具名导出） |

补充约束：
- **导出名唯一**。模块成员按 `ESName` 或默认规则取名。重载可显式指定不同名称，最终名称冲突报 **`SJS0008`**。内部/私有方法与单态化泛型实例按签名做确定性命名。
- **JS 保留字与非法标识符转义**：与 ECMAScript 关键字、严格模式保留字、`arguments`、`eval` 或编译器保留前缀（`__set_`、`$pc`、`$type`）冲突的标识符统一加前缀 `$`；非 JS 合法标识符字符（如 `<`、`>`、`` ` ``、`/`）做确定性编码；公开导出面在转义后仍须唯一。

用户模块的成员名还需避开栈槽和局部名（`s` 或 `l` 后接数字）、`__sjs_` 前缀和发射器使用的内建名字。命中时加 `$` 前缀，具体名单由编译器和分析器共享的 [JsIdentifier](src/SharpJs.Compiler/Emit/JsIdentifier.cs) 定义。参数也要避开所在模块成员，字段和方法转义后冲突报 `SJS0008`。自举运行时模块保留其内部导出契约。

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
[5] 降级 pass：跨模块 setter / 值类型 clone / 异常区域 / async 状态机
   ▼
[6] 构建整模块 ESTree，按静态导入和再导出分析 TLA 循环与 TDZ（§7.4）
   ▼
[7] Acornima 逐模块打印（含 runtime.mjs，确定性排序）+ .d.ts 渲染
```

### 5.2 IR 设计与控制流兜底（类型化栈槽 IR）

- **不构建完整 SSA / phi 块参数**：目标语言是带可变局部变量的 JS，直接映射更简洁。
- **类型化栈槽**。每个虚拟栈槽带 ECMA-335 校验栈类型（`int32`、`int64`、`native int`、`float64`、`&`、`O` 等），通常发射为 `let s0, s1, ...`。无局部变量的单块方法最多检查 64 个 IR 操作，可直接返回数值表达式、无需复制的单个模块字段，或仅以常量和简单参数为实参的模块、绑定及内联调用。遇到重复栈顶、取址、存储或有副作用的实参时保留栈槽，避免重复求值。
- **显式 CFG 与合并点校验**：构建基本块与跳转边；存在分支/循环/异常时，在块入口合并点校验栈深度与槽位类型兼容，发现不可验证 IL 立即报编译期错误。
- **两层控制流发射**：
  1. 无异常区域的多块方法先按入边归并单入口区域。顺序、单臂条件、提前返回、菱形、前测和后测循环可组合。短路循环按原顺序执行各项条件，多个 switch 标签可共享同一目标。若剩余区域能完整拓扑排序，则以带标签的块和 `break` 表达前向跳转，保留每个目标的一份实现。发射前必须完成整图验证。
  2. 超过 128 块、仍有未处理环路的 CFG 或复杂 `leave` 保留 **`while (true) { switch ($pc) { ... } }` 分发循环**。异常区域在收集导入时按 §6.5 检查词法嵌套和跳转目标，导入和发射共享同一份计划。无法恢复时使用两遍分派器。尚未实现任意可约 CFG 的结构恢复。
- **稳定转储**：IR 支持确定性文本转储用于调试与断言。
- **ESTree 发射边界（M6）**：栈槽、CFG、异常区域和 async 状态机仍由 IR 负责。模块/导入/导出、类型与类、函数、局部声明、调用、内联模板、委托、运行时辅助调用、算术表达式、字段/对象/数组操作及控制流终结器均构造 Acornima AST，再由统一打印器输出。IR 保留 CLR 常量值，发射阶段直接构造字面量、一元负号和单精度舍入节点。所有内置辅助函数均由 `SharpJs.Runtime` 的 C# 方法按需编译成唯一 `runtime.mjs`，低层 JavaScript 仅作为 `SharpJs.Web` 宿主投影的原语模板，不再保留 `RuntimeHelpers.cs` 手写 helper 定义或独立 helper 资产。仅真正来自外部绑定资产的 JS 可按 ES2022 模块解析并经统一打印器规范化。`.d.ts` 和 JSDoc 是独立声明/注释输出，不属于 JavaScript 语法树。
- **验证边界**：JavaScript 语法、导入图和导出面必须通过 Acornima AST 检查。正则表达式不得承担 JavaScript 语法或语义匹配。

### 5.3 可达性截断与虚派发（M1/M2）

- **CoreLib / 共享框架截断边界**：可达性分析**先查绑定活表**（M1 含 `String.Concat` 等最小内置拦截项），**命中即立即停止向下追踪其 IL**。对共享框架程序集（`System.Private.CoreLib`、`System.Runtime` 等）未命中项，仅在显式允许的纯托管范围内跟进 IL，避免爬入 `InternalCall` / `P/Invoke` 撑爆闭包；未命中且含不可编译实现统一报编译期诊断。
- **最小 RTA 与非模块 `.cctor`（M2）**：维护 `AllocatedTypes`（经 `newobj`/`initobj`/`box`/`newarr` 等可达的具体类型集合）。凡被调用的虚方法/接口槽，自动将 `AllocatedTypes` 中匹配的 override/接口实现入队；凡可达的非模块类型，自动将其 `.cctor` 入队。
- **`constrained.` 前缀（M2）**：`constrained. T` 须与紧随的 `callvirt` 联合解析（值类型若重写目标方法则免装箱直调，泛型 `T` 在单态化后按实参解析）。

### 5.4 ES2022 特性与运行基线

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

ESM 顶层 eager 求值（类似 `beforefieldinit` 宽松语义），**不做 lazy guard**。与 ECMA-335 精确 `.cctor` 时序的差异永久登记为已知偏差。`.cctor` 默认同步；TLA 仅用于无环异步初始化绑定链（§7.4）。

### 6.4 调用、委托与装箱（M2/M4）

`callvirt` 发射 null 检查（`NullReferenceException` 等价物）；静态/密封目标免虚派发。`ldftn` + 委托构造：静态目标 → 函数引用，实例目标 → 绑定闭包；多播委托视需要补齐。**装箱（`box`/`unbox.any`）**：值类型装箱产出带类型标记的包装对象 `{ $type, value }`，以区分 `(int)1`、`(short)1`、`(float)1` 并保真 `is`/`as`/`unbox.any`/`GetType()`；引用类型 `box` 为恒等操作。

### 6.5 异常（M3）

对连续且严格嵌套的 IL 保护区域，先验证整个方法的控制流，再生成原生 `try`/`catch`/`finally`。同一保护区的多个捕获子句在单个 JS catch 中按元数据顺序匹配类型。未命中和 `rethrow` 均抛出原对象。`leave` 可转为顺序退出或带标签的 `break`，由 JS 执行沿途的 `finally`。每个词法范围最多恢复一条回边。前测循环允许额外一个受条件控制的异步恢复入口，首次恢复跳过初始化和本轮前测，回边重新执行前测。

存在可达 `filter` 时，自举运行时模块维护同步调用链上的处理器。原生路径在第一次异常清理前从内向外检查类型和过滤器，过滤器使用独立栈槽并共享原方法的局部变量，谓词抛错视为拒绝。清理正常结束才传递选择结果，清理再次抛出同一对象也要重新搜索。无过滤器且只执行已知局部操作的保护体可省略注册。运行时模块按需声明私有静态字段，只支持默认初值。

`fault`、含嵌套保护区的过滤器、复杂跳转等仍整方法回退到两遍分派。分派器优先完成本地搜索，防止越过本地捕获触发调用方的过滤器。穿过回退方法、宿主 JS 或不同运行时实例时，不能保证外层过滤器早于所有内层清理。JS 与 CLR 栈轨迹仍有差异。`throw null` 在查找处理器前产生 `NullReferenceException`，`InnerException` 映射为 `Error.cause`。

### 6.6 async（M4）

字面编译 Roslyn 状态机 + 用 `Promise` 实现 `AsyncTaskMethodBuilder` 运行时，边界表现为原生 `Promise`。（还原原生 `async/await` 与 .NET 11 runtime-async IL 归入后期优化。）

### 6.7 字符串与数组

`string` 直接映射 JS `string`；插值既要覆盖 `String.Concat` 也要覆盖 `DefaultInterpolatedStringHandler`。**`String.Concat` 等辅助函数须把 `null` 视作 `""`，禁止直接降级为 JS `+` 运算符**（避免 `null + "a"` 得到 `"nulla"`）。数组需边界检查与引用数组协变检查（`ArrayTypeMismatchException`）。

### 6.8 已知偏差登记

| 项 | 处置 |
| --- | --- |
| 精确 `.cctor` 时序 | 永久不做 lazy guard（O5 已关闭），采用 ESM eager 顶层初始化 |
| `filter` 子句 rethrow 形态 | 语义等价，栈轨迹存在差异 |
| blocking-over-async | JS 无法阻塞，诊断或拒绝 |
| **TLA × 循环模块初始化** | **禁止**，发射前分析并报编译期错误（§7.4） |
| **同步循环 × 顶层 `.cctor` TDZ** | 发射前检测并报编译期警告；仅保证函数调用与求值后的 live binding 读写安全（§7.4） |
| 绑定 API 语义差异 | 逐 API 登记于绑定活表 |

## 7. 模块代数

1. **跨模块引用 = `import`**：`A` 调 `B.Foo()` 生成带 `_<hash>` 本地别名的具名导入，发生冲突时追加 `$1`、`$2`，相对路径由两模块特性路径计算。生成 import 图必须与 C# 跨模块引用图同构。
2. **字段读写与取址**。跨模块 `ldsfld` 读取实时导入绑定，`stsfld` 调用目标模块导出的 `__set_<Field>`。`ldsflda` 通过 `__sjs_ref` 捕获读取函数和可写字段的 setter，取址产生的模块依赖也参与循环检查。导入在本地使用别名，setter 不进声明文件。
3. **运行时导入**。绑定项目直接引用 `SharpJs.Runtime`，例如调用 `RuntimeModule.CreateQuery`。从方法引用推导依赖，和隐式 IL 操作需要的入口合并为一条导入。旧 `ESImport` 已移除。业务代码当前不能通过特性直接导入任意第三方 ESM 包。
4. **循环初始化规则（TLA 死锁与同步 TDZ）**：
   - **TLA × 循环（硬规则）**：带 TLA 的模块进入依赖循环会死锁。发射前做初始化图循环检测，命中即报编译期**错误**，绝不产出死锁产物。
   - 静态图覆盖用户模块、`__types.js`、`__bindings.js` 与 `runtime.mjs`。从最终 ESTree 读取静态导入、具名及星号再导出，按本地产物路径判定强连通分量。仅依赖循环而自身未入环的模块允许有 TLA。动态 `import()`、外部包的内部依赖不在这张图中。
   - **同步循环 × TDZ**：同步 `.cctor` 循环仅保证**函数调用与求值后的 live binding 读写**安全；若模块顶层 `.cctor` 在循环中直接读取对方尚未求值完毕的 `export let`，JS 会抛 `ReferenceError`（暂时性死区）。发射前分析检测到该模式时发编译期警告并登记为已知限制。

## 8. 绑定治理（M5）

- 绑定活表 schema：`API 全名 | 策略(IL编译 / JS绑定 / 自举 C# 绑定) | 保真注记 | 差分用例集 | 状态(supported/bound/refused)`。
- 键为 **API 全名**，与外来特性无关（符合 D3）。
- **声明式与自举（吸收 Jazor 绑定策略）**：`SharpJs.Web` 提供框架无关的 ES2022 宿主投影（18 个 `internal/*.cs`）、全部 332 个 WebIDL 规范绑定（`webidl/generate/**/*.cs`，22 个文件，由 `SharpJs.WebIDL.Generator` 生成 `[ESHost]`/`[ESInline]`/`[ESName]`）以及三个公开特性；`BindingTable.Default` 已清零（0 条手写 JS BCL 串，运行时入口由独立的 C# 模块提供）；`SharpJs.Bindings.Core` 按一类型一文件的 10 个 `module/*Module.cs` 布局，通过 `BindingOp`（`Import`/`Inline`/`Alias`/`Discard`）、`[ESBinding]`、`[ESInline]`（1-based `__argN`）基于 `SharpJs.Web` 承载全部 **88 项**核心 BCL 绑定（`Import` 项由 SharpJs 编译产出至 `__bindings.js`，导出名与 C# 入口名均对齐 Jazor `Format.HashName` 的 `_` + SHA-256 前 8 字节 16 位小写十六进制并附 JSDoc，无需 Roslyn 源生成器；严格保持 `runtime.mjs ← __bindings.js ← __types.js ← 用户模块` 无环依赖）；外部项目可通过 `--binding <dll>` 扩展或覆盖绑定而不改编译器源码。
- **硬规则**：每一行放宽（含 JS 原语行与 `SharpJs.Bindings.Core` 绑定行，显式拒绝的 `Discard` 除外）都必须挂有逐 API 差分用例；没有差分证据的 API 不进活表。
- 未列入活表且 IL 不可编译（如 `extern`/P/Invoke、外来 `[JSImport]` 可达）统一报含全名的编译期错误。

## 9. SDK 集成与诊断

- MSBuild task（`build/SharpJs.targets`）挂在 `Build` 之后；输入 = 输出 DLL + 依赖闭包；按特性路径输出 `.js` 与 `.d.ts`；支持基于输入哈希的增量跳过；并自动注册独立 Roslyn IDE 预诊断分析器 `SharpJs.Analyzer`（可用 `<SharpJsAnalyzerEnabled>false</SharpJsAnalyzerEnabled>` 关闭）。
- 可选 `--source-map`、MSBuild 属性 `SharpJsSourceMap` 或编译 API 的 `sourceMap: true` 开启 Source Map v3。按 Portable PDB 序列点关联 IL 与 AST 语句，使用打印时的 UTF-16 偏移。仅为有可见映射的文件生成相邻 `.map`，不嵌入源文本。该选项和外部符号文件参与增量指纹。
- **已落地诊断码（M0–M7 + `SharpJs.Analyzer`）**：

| 诊断码 | 级别 | 触发条件 |
| --- | --- | --- |
| `SJS0001` | Error | `[ESModule]` 缺少有效相对路径或占用编译器保留产物 |
| `SJS0002` | Error | 标注 `[ESModule]` 的类型不是静态类（`abstract + sealed`） |
| `SJS0003` | Error | 规范化后的模块、声明文件或所需目录存在输出冲突 |
| `SJS0004` | Error | IL 方法体格式无效、签名解码失败或合并点栈校验失败 |
| `SJS0005` | Error | 输入程序集中未发现任何 `[ESModule]` 模块类 |
| `SJS0006` | Warning | 目标特性（如 `[ESModule]`）参数 blob 无法完整解码 |
| `SJS0007` | Warning | 模块类导出了泛型方法（无调用点，无法静态单态化） |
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
2. **IL reader 对照**：逐 opcode、偏移与异常区域对照 `ildasm` + `ICSharpCode.Decompiler` 11.3.0.10298 双 oracle。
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

## 11. 开放项状态

**O1–O8 全部关闭**；O9/O10 已移出核心开放项（见 §2 非核心扩展方向）。

| 编号 | 结论 |
| --- | --- |
| O1 | 已关闭。托管模块依赖来自类型化引用，旧的 `ESImport` 字符串桥接已移除，见 §4.1、§7 |
| O2 | 已关闭：`System.Reflection.Metadata` + 自写 IL reader（D8） |
| O3 | 已关闭：`char → string(1)`、`struct → plain object`、基元数组 `TypedArray`、引用数组 `Array` |
| O4 | 已关闭：品牌/项目/CLI/诊断码统一为 `SharpJs` / `SharpJs.Compiler` / `SharpJs.Analyzer` / `sharpjs` / `SJS*` |
| O5 | 已关闭：不做 lazy guard，采用 ESM eager 顶层初始化（登记为已知偏差） |
| O6 | 已关闭：公开静态属性导出 `get_<Prop>` / `set_<Prop>` |
| O7 | 已关闭：暂不支持 `default export` |
| O8 | 已关闭：目标基线 `net11.0`（SDK `11.0.100`）；runtime-async IL 归入后期优化 |

## 12. 参考

- ECMA-335（CLI 标准，语义唯一权威）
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
import { _ed4005d0c4e10889 as _ab191f65561df436 } from "../__bindings.js";

export function Create(name) {
  return _ab191f65561df436("Hello, ", name);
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
// 为便于阅读，省略导入别名和临时栈槽。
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
