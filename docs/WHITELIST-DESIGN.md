# SharpJs 白名单与 `[Jazor]` 特性收敛方案

| | |
| --- | --- |
| 状态 | **已拍板 · 执行中（Phase 1）** |
| 日期 | 2026-12-27 |
| 适用基线 | `master` `6a64ff1`（M16 完成态），参考 Jazor `src/ECMAScript.Contract`、`src/Jazor.CLR`、`src/Jazor.Compiler.Generator`、`src/Jazor.Compiler/WhiteListLookup.cs` |
| 相关文档 | [GOAL.md](../GOAL.md) §4.1 / §8 / §9、[JAZOR-ECMASCRIPT-REUSE.md](JAZOR-ECMASCRIPT-REUSE.md)、[M16-CONTRACTS.md](M16-CONTRACTS.md) |

## 1. 背景与问题诊断

当前 SharpJs 已经跑通了 `SharpJs.Bindings.Generator` 构建期生成 `WhiteList.g.cs` 的管道，并清空了 `BindingTable.Default`，但在**特性心智模型、白名单边界、BCL 接口覆盖与分析器消费**四方面仍处于“双轨半收口”状态：

1. **自定义特性碎片化且职责重叠**
   - 仓库内现存 8 个自定义特性（见 [ContractNames.cs](../src/SharpJs.Compiler/Bindings/ContractNames.cs)）：公开 3 个（`ESModule`、`ESName`、`ESInline`）、宿主内部 2 个（`ESHost`、`ESPreserve`）、绑定与运行时内部 3 个（`ESBinding`、`ESBindingType`、`RuntimeIntrinsic`）。
   - BCL 绑定被劈成两套入口：普通映射写在 `SharpJs.Bindings.Core/module/*.cs` 用 `[ESBinding]` + `[ESBindingType]`（产出 `bindings.mjs`）；与验证器耦合的映射写在 `SharpJs.Runtime/RuntimeModule*.cs` 用 `[RuntimeIntrinsic]`（产出 `runtime.mjs`）。
   - `[ESBinding]` 与 `[RuntimeIntrinsic]` 存在同名重叠属性（`DefaultValueFor`、`DifferentialCase`）；且 `[ESBinding]` / `[ESBindingType]` 声明在 `namespace SharpJs.Web` 下，源文件却位于 `src/SharpJs.Runtime/BindingContract.cs`。

2. **`[RuntimeIntrinsic]` 膨胀成编译期 DSL，架空了主白名单**
   - [RuntimeIntrinsicAttribute.cs](../src/SharpJs.Runtime/RuntimeIntrinsicAttribute.cs) 挂载了 10 个命名属性：`Binds`、`CilCall`、`RawStack`、`IncludeSpecializations`、`Defaults`、`InsertAt`、`PassResultPolicy`、`CilField`、`DefaultValueFor`、`DefaultArgumentIndex`（外加 `DifferentialCase`）。
   - [RuntimeOp.cs](../src/SharpJs.Compiler/Ir/RuntimeOp.cs) 枚举膨胀至 250+ 项，`WhiteList.Runtime.CilCalls` 旁路达到 **171 条**（对比 Jazor 3,085 条可用白名单成员里只有 **24 条** `Op.Compile`）。
   - 大量普通 BCL（`DateTime`、`Guid`、`Int32.TryParse`、`Interlocked`、`JsonSerializer`、`CancellationToken*`、`Index`/`Range`、`String.Split`/`Contains`、部分 `Dictionary`/`List`/`Enumerable`）塞进了 `SharpJs.Runtime`，导致 `String`、`List<T>`、`Dictionary<K,V>`、`Enumerable` 等同一类型被拆成两半维护。

3. **白名单缺少 BCL 接口模块，查表器缺少重写链回退**
   - `SharpJs.Bindings.Core/module/` 目前只有具体集合类（`ListT1Module`、`DictionaryT2Module` 等），**没有配置** `IList<T>`、`ICollection<T>`、`IDictionary<K,V>`、`IReadOnlyList<T>`、`IReadOnlyCollection<T>`、`ISet<T>`、`IEnumerable<T>` 等接口白名单模块（对比 Jazor 的 `IListT1Module`、`ICollectionT1Module`、`IDictionaryT2Module`）。
   - [BindingTable.TryGetCall](../src/SharpJs.Compiler/Bindings/BindingTable.cs#L101-L107) 只做“声明签名”和“单步 receiver 替换”两次查询，没有像 Jazor 的 `WhiteListLookup` 那样沿基类 `override` 链回退。

4. **分析器未接入真正白名单，`manifest` 骨架生成器不完整**
   - [WhiteListWriter.cs](../src/SharpJs.Bindings.Generator/WhiteListWriter.cs#L112-L129) 的 `netstandard2.0` 分支只向 `SharpJs.Analyzer` 输出了 `DiscardedMembers` 黑名单，IDE 阶段无法基于完整白名单对共享框架未映射 API 做前置检查。
   - [BindingManifestGenerator.cs](../src/SharpJs.Compiler/Bindings/BindingManifestGenerator.cs#L97-L135) 只扫描当前类型自身 `Public/Family/FamORAssem` 成员，跳过 CIL 中可见性为 `private` 的显式接口实现（`MethodImpl`）、不列 `InterfaceImpl` 契约，也丢失了 `ref`/`out`/`in` 参数修饰。

---

## 2. 设计目标与原则

1. **白名单特性全面对齐 Jazor**：统一使用 **`[Jazor]`**（`JazorAttribute` + `Op` 枚举），彻底取代 `[ESBinding]`、`[ESBindingType]`、`BindingOp` 以及 `[RuntimeIntrinsic]` 上全部 BCL 映射属性。
2. **职责边界清晰三分**：
   - **用户公开契约**（`SharpJs.Web`）：保持 `[ESModule]`、`[ESName]`、`[ESInline]` 三个不变，零破坏用户代码。
   - **白名单 BCL 契约**（`SharpJs.Bindings.Core` 及第三方 `--binding` 程序集）：全部用 `[Jazor(Op.*)]` 表达，类型、接口、字段、成员统一入一张 `WhiteList`。
   - **VM 运行时原语**（`SharpJs.Runtime`）：只承担 CIL 指令与虚拟机底层协议（数值溢出、装箱、数组、异常搜索、异步/挂起、动态绑定、内存/栈分配），`[RuntimeIntrinsic(RuntimeOp.*)]` 瘦身为**仅含操作号的单参数内部标记**。
3. **保留 SharpJs 的 CIL 优势，不机械照搬 Jazor 限制**：
   - 用户代码里的接口、显式实现、菱形默认方法与继承继续走 [MethodDispatch](../src/SharpJs.Compiler/Dispatching/MethodDispatch.cs) + `types.mjs`，不做源码级擦除；
   - 第三方纯托管 NuGet 程序集（如 `Fastenshtein`、`ICSharpCode.Decompiler.Util`）继续由 CIL 可达性直接编译，Analyzer 门禁只拦截共享框架未映射 API 与显式 `Discard`，不误杀用户/第三方纯托管代码；
   - 继续坚持 GOAL §8 硬规则：每条放宽的白名单成员必须挂有逐 API 差分证据（`DifferentialCase`）。

---

## 3. 目标特性体系

收敛后全仓库特性从“8 个混杂特性（含 10 参数 DSL）”收敛为“3 个公开 + 2 个宿主内部 + 1 个白名单 `[Jazor]` + 1 个单参 VM 原语标记”：

| 层级 | 特性 | 所在位置 | 变更说明 |
| --- | --- | --- | --- |
| 公开契约（3） | `[ESModule]`、`[ESName]`、`[ESInline]` | `SharpJs.Web`（`public`） | **保持不变**，对外零破坏 |
| 宿主内部（2） | `[ESHost]`、`[ESPreserve]` | `SharpJs.Web`（`internal`） | **保持不变**，仅用于 `SharpJs.Web` 宿主/WebIDL 投影 |
| 白名单契约（1） | **`[Jazor]` + `Op`** | 共享内部契约 `JazorContract.cs`（`internal`，嵌入资源供 `manifest` 分发） | **新增并统一替代** `[ESBinding]`、`[ESBindingType]`、`BindingOp` 以及 `[RuntimeIntrinsic]` 的所有 BCL 声明属性 |
| VM 原语（1） | **`[RuntimeIntrinsic(RuntimeOp)]`** | `SharpJs.Runtime`（`internal`） | **大幅瘦身**：删除 `Binds`/`CilCall`/`CilField`/`Defaults`/`InsertAt`/`RawStack`/`IncludeSpecializations`/`PassResultPolicy`/`DefaultValueFor`/`DefaultArgumentIndex`/`DifferentialCase` 全部 11 个属性，仅保留 `Operation` |

### 3.1 `Op` 枚举与 `[Jazor]` 契约定义（对齐 Jazor）

```csharp
#nullable enable
using System;

namespace SharpJs.Bindings; // 命名空间待拍板，见 §9 决策项 1

/// <summary>
/// 白名单声明端成员/类型处理策略，语义对齐 Jazor ECMAScript.Contract.Op。
/// </summary>
internal enum Op
{
    /// <summary>明确不支持。保留在源码事实表与分析器拒绝表，不进入可用白名单；可达调用报 SJS0009。</summary>
    Discard = 0,

    /// <summary>允许直接放行或由目标宿主原生承接，无需改名、模板或辅助导入。</summary>
    Allowed = 1,

    /// <summary>类型级声明原生 JS 别名（如 "Array"/"Map"/"Math"）；成员级改名直连（如 "length"/"abs"）。</summary>
    Alias = 2,

    /// <summary>编译自举 C# 方法体至模块产物（默认 bindings.mjs）并按需导入调用。</summary>
    Import = 3,

    /// <summary>单表达式模板内联（1-based __arg1, __arg2, ...；实例成员 __arg1 为接收者）。</summary>
    Inline = 4,

    /// <summary>最窄的编译器内部钩子：仅限必须依赖 CIL 上下文、闭合类型、原始栈槽或控制流的操作。</summary>
    Compile = 5,
}

[AttributeUsage(
    AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct |
    AttributeTargets.Method | AttributeTargets.Property,
    AllowMultiple = true,
    Inherited = false)]
internal sealed class JazorAttribute : Attribute
{
    /// <summary>无参形式：等价于 Op.Compile，仅限编译器内建钩子。</summary>
    public JazorAttribute()
    {
        Op = Op.Compile;
        Member = string.Empty;
    }

    /// <summary>单字符串形式：等价于 Op.Inline 模板。</summary>
    public JazorAttribute(string value)
    {
        Op = Op.Inline;
        Member = string.Empty;
        Value = value;
    }

    /// <summary>标准完整形式（对齐 JazorAttribute）：声明类型或成员的映射策略。</summary>
    public JazorAttribute(Op op, string member, string? value = null, string? modulePath = null)
    {
        Op = op;
        Member = member;
        Value = value;
        ModulePath = modulePath;
    }

    public Op Op { get; }
    public string Member { get; }
    public string? Value { get; }
    public string? ModulePath { get; }

    /// <summary>可选：保真注记或 Op.Discard 的明确拒绝原因。</summary>
    public string? Note { get; set; }

    /// <summary>可选（放宽项必填）：GOAL §8 硬规则对应的逐 API 差分用例 ID。</summary>
    public string? DifferentialCase { get; set; }

    /// <summary>可选：声明某类型的 initobj 无参默认值工厂（类型全名，泛型保留元数）。</summary>
    public string? DefaultValueFor { get; set; }
}
```

### 3.2 声明示例（类型、接口、字段、方法统一一种写法）

```csharp
// 1. 类型与接口声明（替代原 [ESBindingType]）
[Jazor(Op.Alias, "System.Collections.Generic.List<T>", "Array")]
internal static class ListT1Module { ... }

[Jazor(Op.Alias, "System.Collections.Generic.ICollection<T>", "Array")]
internal static class ICollectionT1Module { ... }

// 2. 别名 / 内联 / 字段读取 / 拒绝 / 自举导入（替代原 [ESBinding]）
[Jazor(Op.Alias, "float64 System.Math::Abs(float64)", "abs", DifferentialCase = "MathOps.DoubleOps")]
public static extern double _a567d0717dd24844(double x);

[Jazor(Op.Inline, "ldsfld string System.String::Empty", "\"\"", DifferentialCase = "Strings.Empty")]
public static extern string _f406b4f41f1e3f08();

[Jazor(Op.Discard, "float64 System.Math::Acosh(float64)", Note = "Acosh(2.0) differs by one ULP between CoreCLR and V8.")]
public static extern double _6235779f9d746646(double x);

[Jazor(Op.Import, "instance void System.DateTime::.ctor(int32, int32, int32)", DifferentialCase = "DateTime.Ctor")]
public static object _1234567890abcdef(int y, int m, int d) => CreateDate(y, m, d, 0, 0, 0, 0);

// 3. 极窄编译器钩子（替代原 [RuntimeIntrinsic(CilCall=..., PassResultPolicy=true / RawStack=true)]）
[Jazor(Op.Compile, "generic<1> !!0 System.Linq.Enumerable::FirstOrDefault(System.Collections.Generic.IEnumerable<!!0>)", "Enumerable.FirstOrDefault", DifferentialCase = "Linq.FirstOrDefault")]
public static extern object? _abcdef1234567890(object source);
```

### 3.3 消除原 `[RuntimeIntrinsic]` 10 个 DSL 属性的归宿

| 原 `[RuntimeIntrinsic]` 属性 | 现行用途 | 收敛后的架构归宿 |
| --- | --- | --- |
| `Binds` | 进绑定表并截断可达性 | 直接改为 `[Jazor(Op.Import, ...)]` 或 `[Jazor(Op.Compile, ...)]` |
| `CilCall`（普通 BCL） | `DateTime`/`Guid`/`Int32`/`Interlocked`/`Json`/`String`/`CancellationToken`/`List`/`Dictionary`/`Enumerable` | 迁回 `SharpJs.Bindings.Core/module/*Module.cs`，用标准 `[Jazor(Op.Import/Inline/Alias)]` |
| `CilCall` + `RawStack` | 需要读取句柄/栈槽/地址/构造协议的 24 条核心框架调用 | 转为 `[Jazor(Op.Compile, "<sig>", "<handlerKey>")]`，由生成器产出强类型分发表 |
| `Defaults` + `InsertAt` | 重载自动补默认常量（如 `DateTime` 3 参/6 参补 `0`、`String.Split` 补 `int.MaxValue`） | **删除 DSL**：在 `SharpJs.Bindings.Core` 中写一行 C# 重载转发方法，由 C# 编译器做静态类型检查 |
| `CilField` | 只读静态字段工厂（如 `Guid.Empty`、`CancellationToken.None`） | 复用现有 `FieldBindings` 的 `ldsfld` 签名，写成 `[Jazor(Op.Import/Inline, "ldsfld ...")]` |
| `IncludeSpecializations` | 为 `Interlocked.CompareExchange`/`Exchange` 展开 26 个非泛型重载 | 用 `sharpjs manifest System.Threading.Interlocked` 显式列出，或在生成器保留受控展开清单而不污染特性 |
| `PassResultPolicy` | `List<T>.Find` / `FirstOrDefault` 需要闭合类型 `default(T)` 与 struct 复制标志 | 归入极窄 `Op.Compile`（与 Jazor `FirstOrDefault` 使用 `Op.Compile` 完全一致） |
| `DefaultValueFor` + `DefaultArgumentIndex` | `initobj` 构造默认结构体（如 `ValueTask<T>`、`Index`、`Range`、`DateTime`、`Guid`） | 简单无参默认值走 `[Jazor(..., DefaultValueFor = "...")]`；需带泛型实参默认值的 `ValueTask<T>`/`Nullable<T>` 保留在极窄 `Op.Compile` |
| `DifferentialCase` | 逐 API 差分证据 | 保留在 `[Jazor]` 上作为治理元数据 |

---

## 4. 统一白名单架构与数据流

```mermaid
flowchart TD
    subgraph Producers["声明端 · 单一事实来源"]
        W["SharpJs.Web: ESHost / ESName / ESInline / ESPreserve"]
        B["SharpJs.Bindings.Core: module/*.cs 统一 Jazor 特性（含具体类与 BCL 接口）"]
        R["SharpJs.Runtime: RuntimeModule*.cs 纯 VM 原语（单参 RuntimeIntrinsic）"]
        E["第三方 --binding DLL: manifest 生成 JazorContract.cs 与骨架"]
    end

    subgraph Gen["构建期生成器 · SharpJs.Bindings.Generator"]
        G["扫描 Web + Bindings.Core + Runtime + CoreLib 元数据"]
        WL["WhiteList.g.cs: Types / Members / DiscardedMembers / Hosts / CompileDispatch / FrameworkShapes"]
    end

    subgraph Consumers["消费端 · 共享同一白名单"]
        A["SharpJs.Analyzer (netstandard2.0): IDE 契约检查 + 框架白名单门禁"]
        C["SharpJs.Compiler: Reachability + WhiteListLookup + IrBuilder + Emit"]
    end

    W --> G
    B --> G
    R --> G
    G --> WL
    WL --> A
    WL --> C
    E -->|动态读取同一 Jazor 解码器| C
```

### 4.1 统一的白名单数据结构（`WhiteList.g.cs`）

1. **`Types`（类型白名单）**：键为类型规范名（含泛型元数或开放参数），值包含 `Op`（`Allowed`/`Alias`）、`Alias`（如 `"Array"`/`"Map"`/`"Math"`）、`DefaultValueFactory`、`IsHost`。
   - **单一职责**：决定可达性是否截断该框架类型、是否拥有原生 JS 载体别名、`initobj` 如何构造默认值，以及分析器是否允许该框架类型。
2. **`Members`（可用成员白名单）**：键为规范 CIL 签名（含 `ldsfld` 等字段操作键），仅包含非 `Discard` 的有效条目（`Allowed`、`Alias`、`Inline`、`Import`、`Compile`）。
3. **`DiscardedMembers`（显式拒绝表）**：键为规范 CIL 签名，值为拒绝理由（`Note`）。显式拒绝优先级高于开放泛型模板匹配与一切默认规则。
4. **`CompileDispatch`（强类型编译器钩子表）**：收集所有 `Op.Compile` 条目，生成枚举或常量分发映射（类似 Jazor 的 `IWhiteList`），编译器侧漏实现对应 handler 时编译即报错。
5. **`Hosts`（宿主成员表）**：保持现有 `SharpJs.Web` 按 `(assembly, token)` 索引的零开销宿主投影表。
6. **`FrameworkShapes`（纯元数据事实表）**：保留 `Exceptions`（构造器形参索引与默认消息）、`FrameworkDelegates`、`FrameworkInlineArrays`、`ExpressionFactories`/`DynamicBinders`——只提供布局/形状元数据，**不再授权任何成员调用**。

### 4.2 统一查表器（`WhiteListLookup`）

将分散在 `BindingTable.TryGet` / `TryGetCall` / `IrBuilder.DeclaredIntrinsic` / `FrameworkCall` 的查询收拢为一个统一的 `WhiteListLookup`：

1. **显式拒绝优先**：先查精确闭合签名在 `DiscardedMembers` 是否存在，再查精确闭合签名在 `Members` 是否存在。
2. **开放泛型模板匹配**：精确未命中时，查 `SignatureTemplate`（按具体匹配数降序、绑定变量数升序、签名字典序确定性选择；同时检查开放模板级别的 `Discard`）。
3. **基类重写链回退（新增，对齐 Jazor `WhiteListLookup`）**：若目标方法是框架类型上的 `override` 或继承成员且未命中，沿基类层次向上查被重写的声明签名（例如子类异常继承 `Exception.get_Message()`、派生的集合/比较器继承基类方法）。
4. **虚调用 / `constrained.` 接收者精化**：仅当 `callvirt` 声明处未命中、且验证器栈上已知接收者具体类型（或 `constrained. T`）时，用具体接收者类型补查一次。

---

## 5. BCL 接口白名单与 CIL 混合多态方案

### 5.1 补齐 BCL 接口白名单模块

对照 Jazor 在 `SharpJs.Bindings.Core/module/` 补齐接口模块，全部使用 `[Jazor]` 声明：

| 模块文件 | 目标 BCL 接口 | 载体别名 | 关键语义边界 |
| --- | --- | --- | --- |
| `IEnumerableModule.cs` / `IEnumerableT1Module.cs` | `IEnumerable` / `IEnumerable<T>` | `Array` | 统一游标获取、版本快照与 `foreach` 清理 |
| `ICollectionModule.cs` / `ICollectionT1Module.cs` | `ICollection` / `ICollection<T>` | `Array` | `Count`/`Contains`/`CopyTo`；`IsReadOnly`/`Add`/`Clear`/`Remove` 校验可变 carrier |
| `IListModule.cs` / `IListT1Module.cs` | `IList` / `IList<T>` | `Array` | 索引读写边界检查；`IndexOf`；`Insert`/`RemoveAt` 校验可变 carrier |
| `IReadOnlyCollectionT1Module.cs` / `IReadOnlyListT1Module.cs` | `IReadOnlyCollection<T>` / `IReadOnlyList<T>` | `Array` | 只读 `Count` 与边界检查索引读 |
| `IDictionaryT2Module.cs` / `IReadOnlyDictionaryT2Module.cs` | `IDictionary<K, V>` / `IReadOnlyDictionary<K, V>` | `Map` | `this[key]`/`Keys`/`Values`/`ContainsKey`/`TryGetValue`；写操作校验只读 carrier |
| `ISetT1Module.cs` | `ISet<T>` | `Set` | 集合增删与集合运算，校验只读 carrier |

**Carrier 运行时守卫**：
- 为共享 `Array` 载体的 `List<T>`、`T[]`、`ReadOnlyCollection<T>` 以及共享 `Map` 载体的 `Dictionary<K,V>`、`ReadOnlyDictionary<K,V>` 维护统一的轻量 carrier 标记（`WeakSet` 或受控符号字段，不修改 `Array.prototype`/`Map.prototype`），确保通过接口调用 `Add`/`Insert`/`Remove`/`Clear` 时，固定数组和只读视图与 CoreCLR 一致地抛出 `NotSupportedException`。

### 5.2 CIL 混合多态（用户类实现 BCL 接口 + 白名单载体共存）

与 Jazor 不同，SharpJs 完整支持用户类实现任意 BCL 接口（在 `types.mjs` 中生成 `$i<ClosedIface>$<method>` 槽位）。因此同一处 `ICollection<int>::Add(int32)` 调用点，运行时可能同时收到：
- 白名单载体：`new List<int>()`（原生 JS `Array`）或 `int[]`（`Int32Array`）
- 用户实现类：`class CustomBag : ICollection<int>`（ES2022 `class`，带 `$i...$Add` 槽）

**分派策略（零原型污染、零编译器特判）**：
1. **封闭世界静态快路径**：可达性分析（RTA `AllocatedTypes`）已知整个闭包中**没有任何用户类实现该闭合接口**时，调用点直接走白名单 `Import`/`Alias`/`Inline`，零额外分支开销。
2. **混合多态双路桥接**：若 `AllocatedTypes` 中存在用户类实现了该闭合接口，发射期对该接口调用生成统一的双路调用（或由接口白名单 helper 接收槽名参数）：
   - 若 `instance != null && typeof instance["$i<ClosedIface>$<method>"] === "function"` → 调用用户类的接口槽；
   - 否则 → 走白名单接口模块的 `Import` 实现（处理 `List<T>`、`T[]`、`ReadOnlyCollection<T>` 等 BCL 载体）。
3. **用户类继承原生载体 BCL 基类的边界**：
   - 标准异常子类（继承 `Exception` 家族）继续走现有异常链协议；
   - 用户类继承声明为 `Op.Alias` 原生 JS 载体的 BCL 类（如 `class MyList : List<int>`）时，由于原生载体无可供 `extends` 的 CIL 基类原型，编译器与分析器均显式报告 `SJS0009`，不静默生成语义失真的代码。

---

## 6. `SharpJs.Analyzer` 升级为完整白名单门禁

当前 [ModuleContractAnalyzer.BlockedApis.cs](../src/SharpJs.Analyzer/ModuleContractAnalyzer.BlockedApis.cs) 仅检查 `[JSImport]`、`WhiteList.DiscardedMembers` 和 `Task.Wait`/`.Result`。升级目标：

1. **共享同一套白名单索引**：`WhiteListWriter` 的 `netstandard2.0` 分支额外生成：
   - `AllowedTypes`、`AllowedMembers`（精确签名 + 开放泛型模板）
   - `DiscardedMembers`（含拒绝原因）
   - `HostTypes`（`SharpJs.Web` 宿主类型）
   - `FrameworkFactories`（表达式树/动态绑定器工厂签名）
2. **区分“共享框架程序集”与“用户/第三方纯托管程序集”**（关键，贴合 SharpJs CIL 定位）：
   - **命中 `DiscardedMembers`**：无论何处调用，立即报 Error（`SJS0009` + 具体 `Note`）。
   - **调用共享框架程序集成员**（`System.Private.CoreLib`、`System.Runtime`、`System.Collections*`、`System.Linq*`、`System.Text.*`、`System.Threading*` 等）：
     - 先用统一的 Roslyn→CIL 签名器格式化（支持原始定义、泛型位置参数 `!0`/`!!0`、属性访问器、静态字段、扩展方法还原、基类 `override` 回退）；
     - 命中 `AllowedMembers` / `HostTypes` / `FrameworkFactories` 或内建语言协议（如 `object..ctor`、委托 `Invoke`、`Nullable<T>`、`ValueTuple`）→ 放行；
     - 未命中 → 报 `SJS0009`（具体严重级别见 §9 决策项 3）。
   - **调用用户源码类或第三方纯托管 NuGet 程序集**（如 `Fastenshtein`、`ICSharpCode.Decompiler.Util`）：**直接放行**，交由 CIL 编译器做封闭世界可达性编译。
   - **白名单生产程序集自身**（含 `[Jazor]` 声明的绑定项目或 `SharpJs.Runtime`）：跳过业务门禁，只运行 `ContractAttributeAnalyzer` 校验 `[Jazor]`/`[ESInline]`/`[ESName]` 语法与非空参数。
3. **同步更新 `ContractAttributeAnalyzer`**：校验 `[Jazor]` 的 `member` 非空、`Op.Alias`/`Op.Inline` 的 `value` 非空、`Op.Inline` 模板经 Acornima 语法与占位符检查、`Op.Discard` 建议填写 `Note`。

---

## 7. `sharpjs manifest` 骨架生成器升级

对齐 `Jazor.CLR.Generator` 的核心能力，补齐 [BindingManifestGenerator.cs](../src/SharpJs.Compiler/Bindings/BindingManifestGenerator.cs) 的 6 项短板：

1. **契约与输出对齐 `[Jazor]`**：随骨架输出的资源文件由 `BindingContract.cs` 改为 `JazorContract.cs`；类头生成 `[Jazor(Op.Alias, "<TypeName>", "<TodoJsAlias>")]` 注释占位；未映射成员默认生成 `[Jazor(Op.Discard, "<CIL 签名>")]`。
2. **枚举显式接口实现与实现接口表**：读取 `typeDef.GetMethodImplementations()`（`MethodImpl`）以包含 `private` 显式接口实现；读取 `GetInterfaceImplementations()` 并在 `doc/<Module>.md` 中单列“已实现接口”章节，方便同步审阅对应接口模块。
3. **按成员种类分组**：`doc/<Module>.md` 与 `module/<Module>.cs` 按构造器、静态/实例字段、属性（get/set 配对）、索引器、运算符、普通方法、显式接口实现分组排序。
4. **保留参数修饰与常见类型签名**：保留 `ref` / `out` / `in` / `params` 修饰；对已知 `SharpJs.Web` 宿主映射类型或基元数组保留准确 C# 参数类型，仅对未映射具名类型降为 `object`。
5. **可选展开继承成员**：增加 `--include-inherited` 标志，按需列出从基类继承且当前类型未重写的公开/受保护成员（标记来源基类）。
6. **同步更新 `scripts/csharp/sync-bcl.cs`**：直接生成 `[Jazor(Op.*, ...)]` 声明，使 Jazor 同步过来的 `BclMappings.g.cs` 与手写模块格式 100% 统一。

---

## 8. 分阶段落地路线（建议作为 M17 或拆分为可独立合入的 5 批 PR）

每个阶段独立通过全套构建、测试、双模式差分、287 语言样本、覆盖率双 95% 门禁与 `audit-contracts.cs`：

| 阶段 | 范围 | 关键交付与退出判据 |
| --- | --- | --- |
| **Phase 1：统一 `[Jazor]` 特性** | 新增 `JazorContract.cs`；替换 `[ESBinding]`/`[ESBindingType]`/`BindingOp`；更新 `SharpJs.Bindings.Core`、`BindingDeclarations`、`BindingScanner`、`WhiteListWriter`、`ContractAttributeAnalyzer`、`sync-bcl.cs` | 仓库内零 `[ESBinding]`/`[ESBindingType]`/`BindingOp` 残留；全量测试（4113+）与双模式 3158 步差分全绿；生成 JS 产物与基线逐字节一致 |
| **Phase 2：瘦身 `[RuntimeIntrinsic]` 与迁回普通 BCL** | 将 `DateTime`/`Guid`/`Int32.TryParse`/`Interlocked`/`Json`/`String.Split`/`Contains`/`CancellationToken*`/`Index`/`Range`/`Array.Copy` 及分散在 `RuntimeModule` 的集合/LINQ 重载迁入 `SharpJs.Bindings.Core`；`Defaults`/`InsertAt` 改为 C# 转发重载；24 条真上下文入口转为 `[Jazor(Op.Compile, ...)]` + 强类型分发表 | `RuntimeIntrinsicAttribute` 仅剩 `Operation` 单属性；`WhiteList.Runtime.CilCalls` 旁路清零；`RuntimeOp` 删除全部 `Bcl*` 与普通集合枚举项；15 份 `golden/` 同步校验；覆盖率维持 ≥95% / ≥95% |
| **Phase 3：查表器升级 + BCL 接口白名单与混合多态** | 实现统一 `WhiteListLookup`（含基类重写链回退）；新增 `IEnumerable*`/`ICollection*`/`IList*`/`IReadOnly*`/`IDictionary*`/`ISet*` 模块与 carrier 标记；实现封闭世界快路径 + 混合多态双路桥接 | 新增接口专项差分语料（覆盖 `List<T>`/`T[]`/`ReadOnlyCollection<T>`/`Dictionary<K,V>`/`ReadOnlyDictionary<K,V>` 与用户自定义 `ICollection<T>`/`IList<T>` 共存场景），全绿且零原型污染 |
| **Phase 4：`SharpJs.Analyzer` 白名单门禁** | `WhiteListWriter` 输出完整 `netstandard2.0` 白名单索引；升级 `ModuleContractAnalyzer` 校验共享框架调用，放行用户与第三方纯托管库 | `SharpJs.Analyzer.Tests` 覆盖：已支持框架 API 通过、显式 `Discard` 报错、未映射框架 API 诊断、开放泛型与扩展方法命中、第三方纯托管库（如 `Fastenshtein` 风格）不误报 |
| **Phase 5：`manifest` 升级与文档收口** | 升级 `BindingManifestGenerator`（显式接口、属性分组、`ref/out`、`--include-inherited`）；更新 `GOAL.md`、`ROADMAP.md`、`HANDOFF.md`、`AGENTS.md`、`docs/JAZOR-ECMASCRIPT-REUSE.md` | `sharpjs manifest` 单测覆盖泛型、接口、显式实现、属性、字段与 `ref/out`；全仓库 CI 命令全绿 |

---

## 9. 已拍板决策项（2026-12-27 确认）

以下 4 个设计边界均按推荐方案拍板执行：

1. **`[Jazor]` 与 `Op` 的命名空间**：采用 `namespace SharpJs.Bindings;`（`internal`，嵌入资源 `JazorContract.cs` 供 `manifest` 分发）。
2. **白名单 `Member` 键的签名格式**：继续使用 **CIL 规范签名**（与 S.R.M 元数据 1:1 对齐，由 `sync-bcl.cs` 负责同步转换）。
3. **`SharpJs.Analyzer` 对“共享框架未命中白名单成员”的默认严重级别**：直接报 `Error`（复用 `SJS0009`），同时放行用户源码与第三方纯托管程序集。
4. **普通 BCL 迁回 `SharpJs.Bindings.Core` 后的产物归属**：按单一归属原则从 `runtime.mjs` 归回 `bindings.mjs`（VM 原语留 `runtime.mjs`，BCL 实现归 `bindings.mjs`），同步刷新受影响的 `golden/`。
