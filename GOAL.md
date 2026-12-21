# Jazor CIL→JS 编译器方案文档

| | |
| --- | --- |
| 版本 | 0.3（整合稿） |
| 日期 | 2026-12-21 |
| 状态 | 设计收敛，开放项 O1–O10 见 §13 |
| 工作代号 | Jazor.Cil（待定，O4） |
| 上游项目 | [devhxj/Jazor](https://github.com/devhxj/Jazor)（Roslyn 管线，.NET SDK 形态） |

**版本沿革**

| 版本 | 变更 |
| --- | --- |
| 0.1 | 初始收敛设计：类即模块、拒绝标准互操作特性、外来特性惰性、ES2020、closed-world |
| 0.2 | 输出标准升 ES2022；支持边界 = IL 覆盖 ∪ 绑定覆盖，经绑定机制宽于 NetWasm |
| 0.3 | 产物形态定为 `.js` + 伴随 `.d.ts`（非 TS）；新增 `.d.ts` 生成 pass 与一致性验证 |

---

## 0. 摘要

在 Jazor 现有 SDK 与特性契约不变的前提下，新增一条 **CIL→JavaScript 后端**：`dotnet build` 产出实现程序集后，编译器直接读取 CIL 元数据与 IL 方法体，以 `[ECMAScriptModule]` 标记的静态类为模块单元，做封闭世界编译，产出 **ES2022 ES Module（`.js`）+ 伴随类型声明（`.d.ts`）**。前端用户体验（csproj、特性、输出路径）与现有 Jazor 完全一致；后端从"Roslyn 语法→JS"替换为"CIL→JS"。支持边界由 IL 可编译覆盖与 Jazor 绑定覆盖共同决定，经绑定机制可宽于 NetWasm。现有 Jazor 测试集成为三方差分语料。

## 1. 背景与动机

### 1.1 Roslyn 管线的局限

源码级转换必须自行重建 C# 编译器已完成的降级：async 状态机、迭代器、闭包捕获、插值字符串 handler、模式匹配降级等。每处重建都是语义偏差的潜在来源，且随 C# 版本演进持续追加成本——这是"不彻底"的根源。

### 1.2 下沉到 CIL 的收益

- **降级已完成**：CIL 是 Roslyn 实际发射的产物，编译器面对标准化、扁平化的指令流，无需猜测语法糖展开形态。
- **依赖即可达**：NuGet 依赖的 IL 就在 DLL 里，纯托管库代码可直接纳入可达性编译（Roslyn 层做不到）。
- **形式化友好**：ECMA-335 指令集有限、语义严格，是 Lean 4 建模的理想对象；与 Disguiser 共享同一 CIL 语义模型。
- **契约在元数据层更简单**：特性即 CustomAttribute 表记录，按全名匹配，特性程序集永不加载执行。

### 1.3 历史与同期项目定位

| 项目 | 路线 | 参考价值 |
| --- | --- | --- |
| JSIL | CIL→JS（停维护） | opcode 映射与栈模拟先例 |
| IL2JS（MSR） | CIL→JS（研究） | 可行性先例 |
| Netjs | IL→JS/TS | 类型映射先例；TS 主产物路线（场景与 Jazor 不同，见 D9） |
| NetWasm | CIL→Wasm，自研 S.R.M 风格元数据层，closed-world + 单态化 + 自定义 GC | **架构参考**：`CilDecoder`/控制流降级/后端分层；`nwc` 以 NativeAOT 发布 |
| Fable | 源码→JS，file-as-module，BCL→JS 映射表 | **生态策略同路线**；Jazor 为 class-as-module，粒度更显式 |

## 2. 目标与非目标

**目标**

1. 从实现程序集（DLL）编译出语义正确、可差分验证的 ES2022 模块。
2. 模块单元 = `[ECMAScriptModule]` 静态类；导出面由 C# 可见性决定。
3. 封闭世界：仅可达代码进产物；泛型单态化。
4. SDK 体验不变：MSBuild task 挂 build 之后，按特性路径落盘。
5. 确定性输出：同输入逐字节同输出，支持增量构建。
6. 产物 `.js` + 伴随 `.d.ts`，TS 消费者获得完整类型，JS 消费者零构建直接 import。

**非目标**

- 运行时加载程序集 / `Reflection.Emit`（运行时无 IL）。
- 超出可达描述符集的任意反射（私有成员全保真、运行时发现未知类型）。
- 共享内存语义的托管线程（Workers ≠ Threads）；blocking-over-async。
- 不可验证 IL / 超出支持模式的裸指针。
- 桌面 .NET 全量兼容；未映射且 IL 不可编译的 API 响亮失败（编译期诊断）。
- **入口限定是对导出面的限定，不是内部语言子集限定**：可达内部代码可自由使用实例、struct、泛型、异常、async。
- 成员级反射、`dynamic`、表达式树编译**不是一律排除**：经绑定机制部分支持，硬拒绝项见 §8.3。

### 2.1 支持边界定义

**支持边界 = IL 可编译覆盖 ∪ 绑定覆盖。** NetWasm 的边界主要由编译器 IL/运行时覆盖决定，其结构性拒绝项（成员反射、dynamic、表达式树编译）在 JS 目标下不成立——JS 本身是动态、反射、可运行时构造函数的语言。Jazor 的映射绑定机制把这些 API 表面绑定到 JS 实现，在不改动编译器内核的前提下放宽边界。详见 §8。

## 3. 核心设计决策（ADR）

**D1 类即模块。** 入口 = 静态类 + `[ECMAScriptModule(path)]`。理由：组合单元是"模块"而非"应用"；模块身份、路径、导出面、私有状态、初始化在一个类内**局部可判定**。C# 可见性与 ESM 封装语义同构，在元数据层免费获得。

**D2 拒绝 `[JSExport]`/`[JSImport]` 作为契约。** 标准特性是方法级散点互操作标记，表达不了模块身份/路径/私有状态/初始化/模块间组合五件事；采用它们等于放弃 D1。Jazor 特性是经过考量的模块声明，不是互操作标记的替代品。

**D3 外来特性惰性化（全称规则）。** 词汇表之外的特性是惰性元数据，无编译语义，**不做任何处理**。后果由两个既有机制兜底：`[JSExport]` 生成物从根不可达→永不进产物；`[JSImport]` 生成体引用未映射的浏览器运行时 API→统一 unmapped-API 诊断（极端情况下字面编译 desktop 的 PNSE 体，运行时行为与 CoreCLR 一致）。维护性质：**失败必须响亮**（§10.5）。此规则覆盖 NetWasm 扩展、NodeApi 同名特性等一切外来词汇，无需识别/否认清单。

**D4 输出标准 = ES2022 ESM。** BigInt（i64 语义）、top-level await（异步初始化绑定）、Error.cause（InnerException）、class fields/static blocks（内部类型）、`at()`（`^1` Index）、`Object.hasOwn`、RegExp `/d`（Group 索引）。特性用途详见 §5.5。

**D5 编组契约自主，correctness-first。** 不继承标准契约的历史妥协（如 `long` 默认 number 的精度损失）。默认值选语义正确，见 §4.3。

**D6 绑定机制是边界扩展点（Fable 路线强化）。** 纯托管库从 IL 编译；实现侧在 JS 的 API 由 Jazor 拥有的绑定覆盖，逐 API 二选一。绑定与 IL 编译同等受差分约束（§8.5）。

**D7 封闭世界 + 泛型单态化。** 根 = 各模块导出面；边 = 跨模块引用；按实例化单态化并缓存。引用类型共享泛型（`__Canon` 式）为后期优化。

**D8 元数据层：推荐 S.R.M + 自建轻量类型系统。** BCL 自带零依赖、近零分配、编译器自身 AOT/自举干净（NetWasm 路线）、语义完全自主利于 Lean 4。代价：IL 方法体需自写 reader（S.R.M 不解码 IL）、签名需实现 `ISignatureTypeProvider<T>`。备选：Cecil 起步（`Body.Instructions` 现成），metadata 层接口隔离后替换，翻译层不动。终选见 O2。

**D9 产物形态 = `.js` + 伴随 `.d.ts`，非 TS。** 理由：
- TS 不是运行时目标，是"JS + 可擦除类型 + 一道编译工序"；`.ts` 主产物强制每个消费者上 tsc/bundler，破坏 Jazor"直接 import、无运行时、无构建"卖点。
- CIL 类型 ≠ TS 类型（i32/f64 都→`number`，无值类型语义），内联类型是有损投影，tsc 查不出 CIL 语义；正确性靠差分 + Lean 4，不靠 tsc。
- 类型投影问题只在边界存在，而边界已有编组契约（§4.3）；`.d.ts` = 渲染编组表，近乎免费。
- 直接发射 JS 完全确定性；经 tsc 把 TS 工具链拉进关键路径，重跑一致要连 tsc 一起钉，扩大可信基。
- 形式化对象即 JS 语义，产物 = 证明对象；TS 多一层擦除依赖。
- 内部 IR 保持强类型，类型用于 codegen 正确性，不发射进产物，只在边界渲染为声明。可选 `--emit-ts` escape hatch 供内联进 TS 源码树的场景，非默认、不进核心管线。

## 4. 契约规范

### 4.1 特性表（Jazor 词汇表，全集）

| 特性 | 目标 | 语义 |
| --- | --- | --- |
| `[ECMAScriptModule("path.js")]` | 静态类 | 声明一个模块：输出路径、导出面、私有状态、初始化 |
| 导入声明特性（对齐 Jazor 现有约定，O1） | extern static 方法 | 声明对既有 JS 模块函数的导入 |

匹配规则：按**特性类型全名**字符串匹配（`ECMAScript.ECMAScriptModuleAttribute`）；ctor 参数从 blob 解码；特性程序集不加载、不执行。词汇表外特性一律惰性（D3）。

### 4.2 可见性 → ESM 映射

| CIL/元数据 | ESM 产物 |
| --- | --- |
| static class（abstract+sealed）+ 特性 | 一个 `.mjs`/`.js`，路径取自特性 |
| public static 方法 | `export function` |
| private/internal static 方法 | 模块私有函数（可达才编译） |
| public static 可写字段 | `export let` + 导出 setter（供跨模块写，§7.2） |
| public static readonly 字段 | `export let`（仅 cctor 内写） |
| private static 字段 | 模块级 `let` |
| const/literal 字段 | `export const`，调用点内联 |
| public static 属性 | 导出 getter/setter 函数（M4+；MVP 方法优先） |
| `.cctor` | 模块顶层初始化语句（ESM 单次求值） |
| 对另一模块类的调用 | `import { … } from "./that.js"` |
| partial static class 跨多文件 | 一个 TypeDef → 一个模块 |
| default export | 可选约定，O7 |

### 4.3 编组表（边界默认值，correctness-first）

| C# 类型 | 内部表示 | 边界形态 |
| --- | --- | --- |
| bool | boolean | boolean |
| byte/sbyte/short/ushort/int/uint | number（i32 语义） | number |
| **long/ulong** | **BigInt** | **BigInt**（默认，不继承标准 number 妥协） |
| float | number + `Math.fround` | number |
| double | number | number |
| char | number（UTF-16 code unit） | string(1)（提案，O3） |
| string | JS string（UTF-16、不可变，天然对齐） | string |
| Task/Task\<T\> | Promise | Promise |
| delegate | function/绑定闭包 | function |
| 基元数组 | TypedArray | TypedArray |
| 引用数组 | JS array + 协变/边界检查 | array |
| struct | 标量化或带 clone 的对象 | plain object（提案，O3） |
| void | — | undefined |
| 其余（DateTime 等） | 绑定决定 | 绑定决定 |

**分层原则**：内部运算一律保 ECMA-335 语义（i64 全 BigInt）；编组转换只发生在边界 wrapper 内。

### 4.4 `.d.ts` 生成规则

- 每个 `.js` 模块伴随同名 `.d.ts`。
- **只渲染 C# 公开面**（`ECMAScriptModule` 类的 public static 方法/字段/属性），按 §4.3 编组表投影。
- **不暴露降级产物**：`__set_*` 等模块间内部机制不进声明。
- public static 字段 → `export let`（live binding，外部只读；TS/ESM 语义天然对齐，跨模块写是编译器内部机制）。
- 按构造与 JS 导出面一致；§10.6 廉价断言防漂移。

```ts
// features/greetings.d.ts
export function Create(name: string): string;
export function Add(a: bigint, b: bigint): bigint;        // long → BigInt
export function LoadAsync(url: string): Promise<string>;  // Task → Promise
export let Counter: number;                               // live binding，外部只读
```

## 5. 编译器架构

### 5.1 管线

```
dotnet build（Roslyn，不变）
   │  实现程序集 + 依赖闭包（project.assets.json；读实现 DLL 而非 ref DLL）
   ▼
[1] 元数据层：表/签名/blob 解码、type forwarders
   ▼
[2] 根扫描：ECMAScriptModule 静态类 → 模块记录（路径、导出面）
   ▼
[3] 可达性闭包 + 泛型单态化；跨模块引用 → 模块图边
   ▼
[4] IL 解码 → 类型化栈 IR → SSA/局部变量（每方法）
   ▼
[5] 降级 pass：值类型拷贝 / cctor / 异常区域 / 跨模块 setter / async 状态机
   ▼
[6] 发射前分析：TLA×循环检测（§7.7）
   ▼
[7] JS AST → ES2022 ESM 发射（确定性排序）+ runtime.mjs + 共享 chunk
   ▼
[8] .d.ts 渲染（编组表 → 公开面声明）
   ▼
[9] 验证钩子：三方差分 / 图同构 / 响亮失败 / .d.ts 一致性
```

### 5.2 元数据层

S.R.M 路线组件清单（对照 NetWasm `Compiler.Metadata` 分层）：签名解码（`ISignatureTypeProvider`）、attribute blob 解码（`ICustomAttributeTypeProvider`）、type forwarder 解析、**自写 IL reader**（S.R.M 不解码方法体）。IL reader 是全编译器最易验证的组件：逐条对照 ILSpy/ildasm（§10.2）。

### 5.3 IR 设计

- **类型化栈 IR**：每条 IL 指令带栈类型（ECMA-335 III.1.5：int32/int64/native int/float64/&/O），先做栈类型推导与合并点校验。
- **栈→SSA**：虚拟栈在基本块内摊平为局部变量；合并点用 phi/块参数。此层是 AI 辅助生成样板 + 差分验证兜底的主要工作面。
- 控制流：显式 CFG；`switch` 降级、`leave` 链接、异常区域结构化（参考 NetWasm `CilSwitchLowerer`/`CilLeaveChainer`/`CilTryReentryLowerer` 的 pass 划分）。

### 5.4 可达性与单态化

根 = 各模块导出面。遍历 call/newobj/ldftn/泛型实例化；按 (method, type-args) 缓存单态化结果。未映射且 IL 不可编译的 API 在可达边上立即诊断（含程序集、类型、方法全名）。

### 5.5 模块图与发射

- 一个程序集可含多个模块；路径由特性显式给定，跨模块 import 路径由两路径相对计算。
- 共享可达代码 → 共享 chunk；运行时 shim 独立 `runtime.mjs`。
- 发射确定性：稳定排序、无时间戳、无随机名；CI 校验重跑逐字节一致。
- 内部实例类型可用 class fields / `#private` / static blocks（M4+）；内部类 cctor → `static {}`。

**ES2022 特性用途**

| 特性 | 用途 |
| --- | --- |
| Top-level await | 异步初始化绑定模块，模块求值自身可 await；无需 NetWasm 式 `open()` 显式入口。**约束见 §7.7** |
| Error cause | `Exception.InnerException` → `Error.cause`，标准链式追溯 |
| Class fields / `#private` / static blocks | 内部实例类型干净发射；硬私有可选 |
| `Array/String.at()` | C# `^1`（Index from end）→ `.at(-1)` |
| `Object.hasOwn` | runtime shim 自有属性判断 |
| RegExp `/d` | Regex 绑定中 `Group.Index/Length` 逐捕获组索引保真 |

**运行基线**：由实际发射的最晚特性决定；若发射 static blocks，下限 Chrome 94 / Firefox 93 / Safari 16.4。测试基线取维护期 LTS **Node 22+**（ES2022 本身 Node 16.11 即可运行）。2026 年这些下限远落后于主流环境，不构成实际约束。

## 6. 语义规范（必须做对的清单）

### 6.1 数值

| 项 | 规则 |
| --- | --- |
| i32 add/sub/mul | `|0` / `Math.imul`；`*.ovf` 显式溢出检查 |
| i32 div/rem | 向零截断；**INT_MIN/-1 特判**（CIL 抛 ArithmeticException，JS 会回绕）；rem 符号与 JS `%` 一致 |
| i32 shift | JS 天然 &31，与 CIL 一致 |
| i64 | 全 BigInt；div 向零截断（BigInt 天然一致）+ MIN/-1 特判；**shift 显式 &63n**（BigInt 不掩码） |
| f32 | 每个运算点与 `conv.r4` 后 `Math.fround` |
| conv.* | 截断/符号扩展/ovf 变体逐条对照 ECMA-335 |
| unsigned | `>>>0` 语义点显式处理 |

### 6.2 值类型拷贝

CIL 中 `ldloc`/`ldarg`/传参对 value type 是**副本**。规则：值类型加载点发射显式 clone；单字段 struct 标量化摊平；`ldloca`/`ldarga`（托管指针）MVP 限定场景，其余诊断。这是差分测试最易大面积红的一条，优先建 fuzz 用例。

### 6.3 静态字段与 cctor 时序

ESM 单次求值 ≈ `beforefieldinit` 宽松语义，MVP 采用 eager 顶层初始化。**精确 cctor 语义**（首次访问前才跑）需每访问点 lazy guard——登记为已知偏差（§6.8），是否补齐见 O5。cctor 默认同步发射；TLA 仅用于无环异步初始化绑定链（§7.7）。

### 6.4 调用与委托

`callvirt` 发射 null 检查（NullReferenceException 等价物）；静态/密封目标可免虚派发。`ldftn`+delegate ctor：静态目标→函数引用，实例目标→绑定闭包；多播委托后期。

### 6.5 异常

IL 异常区域→结构化 try/catch/finally；**filter 子句**无 JS 对应物：catch 内前置谓词，不匹配则 rethrow；嵌套/重叠区域需结构化恢复 pass。**InnerException → `Error.cause`**（ES2022 标准映射）；stack 保真注记保留。异常对象类型映射由绑定定义。

### 6.6 async（两阶段）

- **阶段一（正确性）**：字面编译 Roslyn 状态机 + 用 Promise 实现 `AsyncTaskMethodBuilder` 运行时；边界自然表现为原生 Promise。
- **阶段二（优化）**：模式识别状态机，还原原生 `async/await`。
- .NET 11 runtime-async IL（无状态机）为后期项（O8）。

### 6.7 字符串与数组

string 直接用 JS string（UTF-16 索引/长度天然对齐）。**注意 Roslyn 实际降级形态**：简单插值可能发射 `String.Concat`，也可能发射 `DefaultInterpolatedStringHandler`——两者均须覆盖，这正是 CIL 入口"彻底"的体现。数组：边界检查、引用数组协变检查（ArrayTypeMismatchException）；`^1` Index → `.at(-1)`。

### 6.8 偏差/约束登记表

| 项 | 状态 | 处置 |
| --- | --- | --- |
| 精确 cctor 时序 | MVP eager | 登记；O5 |
| filter 子句 rethrow 形态 | 语义等价、栈轨迹不同 | 登记 |
| blocking-over-async | JS 无法阻塞 | 诊断或登记 |
| **TLA × 循环模块初始化** | 禁止 | 发射前分析，循环含 TLA → 诊断（§7.7） |
| 反射非常量成员查找 | 按绑定契约 miss/诊断 | 登记于对应绑定行 |
| Regex 等绑定语义差异 | 逐 API 注记 | 登记于对应绑定行 |

## 7. 模块代数

1. **跨模块引用 = import**：A 调 `B.Foo()` → `import { Foo } from "./b.js"`。C# 引用图 ≅ ESM 依赖图（可验证性质，§10.4）。
2. **live binding 读 / setter 降级写**：ESM import 绑定 live 但只读。跨模块 `ldsfld` 免费（live 读）；跨模块 `stsfld` 降级为对目标模块导出 setter 的调用。setter 不进 `.d.ts`（§4.4）。
3. **属性**：getter/setter → 导出函数（命名约定 O6）；MVP 方法优先。
4. **partial 类**：多文件共同作者一个模块，TypeDef 天然合并。
5. **导入声明（环境模块）**：extern static + 导入特性；可选完成形态——只含 extern static 方法的静态类声明一个既有 JS 模块（`declare module` 式），使导入侧也闭合于"类即模块"。**具体语法对齐 Jazor 现有约定（O1），本文档不另发明。**
6. **default export**：一模块一个，类上指定方法（O7）。
7. **TLA × 循环初始化约束（硬规则）**：C# 允许跨模块循环类型引用（A↔B）。同步 cctor 下 ESM 靠函数提升/live binding 处理循环；**带 TLA 的模块参与循环依赖会死锁**。规则：cctor 默认同步；TLA 仅用于无环异步初始化链；发射前做模块初始化顺序分析，检测到"TLA 模块 ∈ 循环"→ 编译期诊断，不静默产出死锁产物。进 §10.7 验证。

## 8. 支持边界与绑定治理

### 8.1 原则

**支持边界 = IL 可编译覆盖 ∪ 绑定覆盖。** 绑定机制是边界扩展点：把 API 表面绑定到 JS 实现，无需编译器内核改动即可放宽边界。**更宽松 ≠ 更不严格**：每个绑定是一行契约 + 一组差分用例 + 显式保真注记。宽松是逐 API 用差分测试挣来的，不是断言出来的。绑定若"宽松但语义错"，比拒绝更糟。

### 8.2 可放宽项（相对 NetWasm 结构性拒绝）

| 项 | NetWasm | Jazor 经由绑定 | 保真线 |
| --- | --- | --- | --- |
| 成员级反射 | 拒绝 | `Type/MethodInfo/PropertyInfo` 绑定到**编译期生成的描述符表**（可达类型集） | 常量成员名可折叠；非常量查找按绑定契约 miss/诊断 |
| `Activator.CreateInstance` | 拒绝 | 可达类型工厂表 | 仅可达类型；未知类型诊断 |
| 表达式树 `Compile()` | 部分/路线图中 | 绑定到 JS 闭包构造函数 | 支持的表达式节点集显式登记 |
| `dynamic` | 拒绝 | 降级为 JS 属性动态派发 | 限 JS/生成对象；CallSite binder 全保真不在范围 |
| Regex / BigInteger / LINQ 等 | 编译托管实现 | 绑定到 RegExp(/d)/BigInt/生成器 | 逐 API 保真注记（如 Regex 回溯差异） |
| 依赖原生代码的包 | 链接原生归档 | 对其 API 表面提供 JS 绑定（如 Skia→Canvas） | 逐 API 工作，非自动 |

### 8.3 仍然硬拒绝

- 运行时加载程序集 / `Reflection.Emit`（运行时无 IL）。
- 超出可达描述符集的任意反射（私有成员全保真、运行时发现未知类型）。
- 共享内存语义的托管线程（Workers ≠ Threads）；blocking-over-async。
- 不可验证 IL / 超出支持模式的裸指针。

绑定放宽的是 **API 表面**，不是 IL 本身的语义边界。

### 8.4 映射表 schema（活表）

```
API 全名 | 策略(IL编译 / JS绑定) | 保真注记 | 差分用例集 | 状态(supported/bound/refused)
```

边界文档是一张活表（对照 NetWasm Supported-APIs 页，但经绑定更宽）。未列入表且 IL 不可编译 → 统一 unmapped-API 诊断。与 D3 一致：外来特性仍惰性，绑定以 **API 全名**为键，不认外来特性。

### 8.5 绑定保真治理

每个绑定行必须挂差分用例（§10.8）；反射描述符集、表达式节点集、dynamic 派发各建一致性用例。保真注记显式登记偏差（§6.8）。绑定与 IL 编译同等受 §10 差分约束。

## 9. SDK 集成

- MSBuild task 挂 `Build` 之后；输入 = 输出 DLL + 依赖闭包；输出按特性路径落盘（相对输出根），`.js` 与 `.d.ts` 同名伴随。
- csproj/特性/CLI 体验与现有 Jazor 一致；后端切换对使用者透明。
- 增量：输入哈希→跳过；确定性发射保证缓存安全。
- 诊断（均含全名的编译期错误）：未映射 API、不支持的 IL 构造、外来互操作可达（经统一机制）、TLA-in-cycle。

## 10. 验证体系

1. **三方差分**：同一 C# 语料 → CoreCLR 参考输出 vs Jazor-Roslyn vs Jazor-CIL（Node 执行 ESM），逐条比对返回值/stdout。两个后端互为 oracle；现有 Jazor 测试集为起点语料。
2. **IL reader 对照**：逐 opcode 对照 ILSpy/ildasm，覆盖语料库全部方法体。
3. **模糊测试**：静态入口子集内的生成器，重点覆盖 §6.1 数值边角、§6.2 struct 拷贝、异常区域。
4. **模块图同构**：生成模块 import 图 ≅ C# 跨模块引用图，独立断言。
5. **响亮失败**：输入含 `[JSImport]` 库方法的用例，断言产出为编译期诊断或忠实 PNSE，**不存在错误的成功**。
6. **`.d.ts` 一致性**：声明名称/元数与 JS 实际导出面一致（廉价断言，防漂移）。
7. **TLA×循环**：循环 + 异步初始化输入，断言产出编译期诊断而非死锁产物。
8. **绑定差分**：每个映射行挂差分用例；反射/表达式/dynamic 各建一致性用例。
9. **可复现**：钉住 SDK 版本；重跑逐字节一致进 CI。

```
tests/
  corpus/          # Jazor 现有测试集
  differential/    # 三方管线
  fuzz/            # 子集生成器
  conformance/
    il-reader/  module-graph/  loud-failure/  dts-consistency/  tla-cycle/
  bindings/        # 逐 API 差分
```

## 11. Lean 4 形式化路线（与 Disguiser 共享）

| 阶段 | 对象 |
| --- | --- |
| L0 | ECMA-335 子集栈机 small-step 语义（**Disguiser 共用**） |
| L1 | 每 opcode 翻译引理；数值语义先行（i32/i64/f32 与 JS 语义对齐定理） |
| L2 | 编组契约往返正确性（边界小、可完整形式化）；`.d.ts` 渲染为纯契约投影，按构造一致 |
| L3 | 模块代数：import 图同构、setter 降级保持观测等价 |

D3 全称规则在规范中即一句话，零额外证明义务。

## 12. 里程碑与验收

| 里程碑 | 内容 | 验收标准 |
| --- | --- | --- |
| M0 | 元数据层 + IL reader + 根扫描 | reader 对照 ILSpy 全语料绿；根扫描命中全部模块类 |
| M1 | 纵切片一：单类 `Create(string)` 从 DLL→.js+.d.ts | Node 输出与 CoreCLR 差分绿；确定性重跑一致；.d.ts 一致性绿 |
| M2 | 纵切片二：两个互相引用的模块类 | import 图生成、live 读、stsfld setter 降级三件事差分绿；图同构断言绿 |
| M3 | 数值全量（i64/f32/conv/div/shift/ovf） | 数值 fuzz 10⁶ 例三方差分绿 |
| M4 | struct 拷贝 + 内部实例/类 + 属性导出 | struct fuzz 绿；ES2022 class fields/static blocks 发射 |
| M5 | 异常区域 + filter + Error.cause | 异常 fuzz 绿；偏差登记完整 |
| M6 | async 阶段一 + 委托 + 泛型单态化 | Promise 边界差分绿；TLA×循环分析+诊断测试绿 |
| M7 | 绑定扩展（String/集合/LINQ 子集）+ `import()` 分割 + 优化 | 逐 API 绑定差分绿；分割产物按需加载验证 |
| M7+ | 反射/表达式/dynamic 绑定 | 逐 API 差分绿才进活表 |

M1+M2 构成后端最小完备核：纵向管线 + 模块代数。

## 13. 风险与开放问题

**风险**

| 风险 | 缓解 |
| --- | --- |
| 映射长尾成本 | 按可达频次排序覆盖；未映射响亮失败 |
| BigInt 热路径性能 | 阶段二优化：i64 逃逸分析降级双 word |
| struct 拷贝分配压力 | 标量化 + 后期逃逸分析 |
| CoreLib 版本漂移 | 钉住 TFM 基线；漂移进差分 |
| 精确 cctor 时序 | 偏差登记 + O5 决策 |
| TLA×循环死锁 | 发射前分析 + 诊断 |
| 绑定保真漂移 | 治理：宽松逐 API 用差分挣 |

**开放项**

- **O1** Jazor 导入侧现有特性语法（从 Jazor 源码补全 §7.5，不另发明）
- **O2** 元数据层终选（推荐 S.R.M；Cecil 为 MVP 备选，接口隔离）
- **O3** char/struct/数组边界默认值确认
- **O4** 项目代号/包名
- **O5** 精确 cctor 时序进 M3 还是长期登记
- **O6** 属性导出命名约定
- **O7** default export 约定
- **O8** 目标 TFM 基线（net10.0）与 runtime-async IL 支持时点
- **O9** 反射可达类型枚举策略（常量折叠 vs 注册提示）
- **O10** dynamic 支持范围界定

## 14. 参考

- ECMA-335（CLI 标准，语义唯一权威）
- [JSIL](https://github.com/sq/JSIL)、IL2JS、Netjs（历史 CIL→JS/TS）
- [NetWasm](https://github.com/zion-sati/netwasm)（架构分层参考；自研 S.R.M 风格元数据层，非 Cecil）
- Fable（绑定生态策略、file-as-module 对照）
- dotnet/runtime `System.Runtime.InteropServices.JavaScript` 源码（外来特性语义分析依据，D3）
- TypeScript declaration emit 约定（`.d.ts` 生成参考）

---

## 附录 A：端到端示例（纵切片一）

```csharp
using ECMAScript;
[ECMAScriptModule("features/greetings.js")]
public static class Greetings {
    public static string Create(string name) => $"Hello, {name}";
}
```

IL（示意；实际可能为 `String.Concat` 或插值 handler，两者均须覆盖）：

```il
ldstr "Hello, "
ldarg.0
call string System.String::Concat(string, string)
ret
```

产物 `features/greetings.js`：

```js
import { String_Concat2 } from "../runtime.mjs";
export function Create(name) {
  return String_Concat2("Hello, ", name);
}
```

伴随 `features/greetings.d.ts`：

```ts
export function Create(name: string): string;
```

## 附录 B：跨模块写降级（纵切片二）

```csharp
[ECMAScriptModule("a.js")] public static class A {
    public static void Bump() => B.Counter++;
}
[ECMAScriptModule("b.js")] public static class B {
    public static int Counter;
}
```

```js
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

---

*0.3 整合收敛。两条硬规则进 CI 断言：TLA×循环诊断、绑定逐 API 差分挣宽松。O1–O10 关闭后升 0.4。建议存放于 Jazor 仓库 `docs/cil-backend.md`。*