# SharpJs 白名单与 `[Jazor]` 特性收敛方案

| | |
| --- | --- |
| 状态 | **已拍板 · 执行中（Phase 1/2 完成；Phase 3 接口白名单与混合多态切片完成，查表器回退未做；Phase 4/5 未开始，见 §10）** |
| 日期 | 2026-12-27 |
| 适用基线 | `master` `6a64ff1`（M16 完成态）；Phase 1 落在 `15a49e3`。参考 Jazor `src/ECMAScript.Contract`、`src/Jazor.CLR`、`src/Jazor.Compiler.Generator`、`src/Jazor.Compiler/WhiteListLookup.cs` |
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
| `CilCall`（普通 BCL） | `DateTime`/`Guid`/`Int32`/`Interlocked`/`String`/`Index`/`Range`/`CancellationToken`/`List`/`Dictionary`/`Enumerable` | 迁回 `SharpJs.Bindings.Core/module/*Module.cs`，用标准 `[Jazor(Op.Import/Inline/Alias)]` |
| `CilCall`（`JsonSerializer.Serialize<T>`） | 按 `T` 的公开属性序列化对象 | **保留为极窄 `Op.Compile`**（`JsonSerialize`）：可达性必须按闭合类型 `T` 把属性 getter 纳入闭包（`DiscoverJson`），属于 §3.1 “依赖闭合类型”的钩子；实现本身与 `T` 无关 |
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

> 实现时按 §9.1-7 定稿：不依赖 RTA `AllocatedTypes` 做闭包级快路径，而是按接收者静态类型分类；接口声明一律发出同一条双路表达式。下面三条保留原提案内容，与最终实现的差异以 §9.1-7 为准。

1. **封闭世界静态快路径（未采用）**：可达性分析（RTA `AllocatedTypes`）已知整个闭包中**没有任何用户类实现该闭合接口**时，调用点直接走白名单 `Import`/`Alias`/`Inline`，零额外分支开销。
2. **混合多态双路桥接（已实现）**：同一接口声明调用的每个调用点都生成：
   - 若 `typeof instance["$i<ClosedIface>$<method>"] === "function"` → 调用用户类的接口槽；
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

### 9.1 执行中提出并已按 Jazor 解决的问题

5. **`default(T)` 的声明形式（Phase 2 提出，已解决）**：`default(Range)` 与 `default(CancellationTokenRegistration)` 原先各占一个运行时操作。对照 Jazor 后确认它**没有独立的默认值工厂概念**：[SemanticWalker 的 `TryBuildKnownDefaultConstructorExpression`](https://github.com/devhxj/Jazor/blob/main/src/Jazor.Compiler/core/SemanticWalker.cs.Ordinary.cs) 把 `default(T)` 降级为“查询 `T` 的无参构造映射”，[RangeModule](https://github.com/devhxj/Jazor/blob/main/src/Jazor.CLR/module/RangeModule.cs) 用一条普通的 `[Jazor(Op.Import, "System.Range.Range()")]` 提供它。

   SharpJs 是 CIL 管线，有一处差别：C# 的 `default(Range)` 与 `new Range()` 都编译为 `initobj`，值类型的隐式无参构造在元数据里**没有 MethodDef**。因此映射键用它的规范签名 `instance void System.Range::.ctor()`，这是一条普通成员映射，只是同时声明 `DefaultValueFor`；验证层已有的 `initobj` / 隐式构造路由据此找到它。`ValueTask<TResult>` 的 `.ctor(TResult)` 已是同一形状的先例，无需新增机制。

   | 类型 | 声明位置 | 差分证据 |
   | --- | --- | --- |
   | `System.Range` | [RangeModule](../src/SharpJs.Bindings.Core/module/RangeModule.cs) | `Ranges.RangeDefault`（CoreCLR 实测 `701`） |
   | `System.Threading.CancellationTokenRegistration` | [CancellationTokenModule](../src/SharpJs.Bindings.Core/module/CancellationTokenModule.cs) | `AsyncExt.RegistrationDefault`（CoreCLR 实测 `11`） |

   Jazor 把 `CancellationTokenRegistration` 的无参构造标为 `Discard`，理由是空注册会让 carrier 的 signal 可空、给撤销路径引入仅为占位值存在的分支。SharpJs 保留它：`Register` 在已取消或已释放的源上本来就返回同一空载体，`Dispose` 也已处理空值，该分支已存在且有差分覆盖。

   运行时仍保留 `Span<T>`、`ValueTask<T>` 的默认值工厂：它们需要类型实参，且属于内存与异步协议而非普通 BCL。

6. **`List<T>.Find` 与集合枚举协议的归属（Phase 2 提出，已判定保留为编译钩子）**：

   - Jazor 把 [`List<T>.Find` 映射为 `Op.Alias "find"`](https://github.com/devhxj/Jazor/blob/main/src/Jazor.CLR/module/ListT1Module.cs)，直接使用 JS `Array.prototype.find`，未命中时返回 `undefined`；`Enumerable.FirstOrDefault` 则保留 `Op.Compile`。SharpJs 的 `ListFind` 在验证层按闭合类型先压入 `default(T)`，并为值类型传入复制标志，需要的正是 §3.1 所说的“闭合类型”上下文，因此与 `FirstOrDefault` 同归编译钩子。
   - Jazor 对所有集合的 `GetEnumerator()` 声明 `Op.Discard`，`foreach` 由 `SemanticWalker.VisitForEachLoop` 在 Roslyn 操作层处理。CIL 里没有对应的语言节点：C# 编译器已把 `foreach` 降级为 `GetEnumerator` / `MoveNext` / `get_Current` / `Dispose()` 四个成员调用。SharpJs 的 `CollectionGetEnumerator/MoveNext/Current/Dispose` 是这一协议的 CIL 对应物，游标类型集合由运行时声明推导（`IrBuilder.CollectionCursors`），不属于 BCL 成员映射。

7. **接口声明调用的分派模型（Phase 3 提出，已按实现定稿）**：§5.2 的初稿用 RTA `AllocatedTypes` 做“闭包内无用户实现时走白名单快路径”。实际实现改为**按接收者的静态类型分类**，不依赖分配追踪：

   - 接收者静态类型是数组、基元或非接口框架类型时，它只能是原生载体：`IrBuilder.Calls.InterfaceSlot` 不设槽，直接沿用具体类型的查表结果（`List<T>` / `Dictionary<K,V>` 等既有绑定）。
   - 其余接口声明（`IComparer<T>`、`ICollection<T>`、`IEnumerable<T>` 参数等）一律记录 `MethodDispatch.SlotName` 的接口槽，发射为 `typeof recv.$i… === "function" ? recv.$i…(原始实参) : <白名单载体实现>(边界编整后的实参)`。用户类型由 `types.mjs` 的桥接提供槽；原生载体没有槽，回到白名单模块。
   - 白名单命中时**不能**直接把调用改写成载体实现：接收者运行时可能是实现该接口的用户类型。因此 `LowerBindingCall` 把弹栈前的原始操作数记录为 `SlotArgSlots`（布尔转换、值类型复制都不覆写原槽），`IrCall` / `IrRuntimeCall` 携带槽名与两组操作数，`BoundCall.SlotArity` 让 ILAst 层知道如何拆分。
   - RTA 对接口声明不再跳过：`RecordVirtualSlot` 接受框架接口声明，`RecordInterfaceCall` 在绑定命中导致解析提前返回时也登记槽，使用户实现的接口方法进入闭包并生成 `$i…` 桥接。
   - 未命中白名单的接口成员仍保留编译期失败：当槽没有用户实现（`LoweringScope.InterfaceBridges` 不包含该槽）且不是资源协议（`IDisposable`、异步枚举器等）时，`IrBuilder.Calls.LowerManagedCall` 报 `SJS0009`，避免把原来的编译期错误推迟为运行时 TypeError。该检查是闭包级近似：不追踪某个原生载体是否真的被分配；只要闭包内有用户实现，未绑定接口成员就能编译，传给缺少实现的载体时在运行时失败。

---

## 10. 执行记录

只记录实际运行过的检查。工具链：.NET SDK `11.0.100`，进程内 LibNode，Windows x64。

### 10.1 Phase 1 · 统一 `[Jazor]` 特性（已落地，`15a49e3`）

仓库内 `[ESBinding]`、`[ESBindingType]`、`BindingOp` 全部替换为 `[Jazor(Op, …)]`（`namespace SharpJs.Bindings`），契约文件改为 `JazorContract.cs`；`[RuntimeIntrinsic]` 只剩 `Operation` 一个属性。

落地后复验发现该提交的 4 项测试失败（当时未在提交前重跑全量测试）：

| 失败项 | 原因 | 处理 |
| --- | --- | --- |
| `GuidProbe.cs` 语言样本 | 自托管绑定 `GuidModule` 为 `ldsflda System.Guid::Empty` 提供地址，但 ILAst 翻译只接受运行时原语形式的静态字段地址，报 `SJS0010 unknown static field address` | 翻译层同时接受返回托管引用的无参绑定调用；新增直接回归测试并做变异验证（撤掉修复后重现同一诊断） |
| `MissingOrPrivateHelper("Deref")` | `Deref` 因被绑定模块调用而改为 `public`，测试数据过期 | 改用仍为私有的 `CheckDelegateTypes` |
| `m11-semantics`、`m13-composition` 两份 golden | 运行时具名导入按预期改为 `bindings.mjs` 的绑定导入 | 重新生成并逐行核对 |

### 10.2 Phase 2 · 瘦身 `[RuntimeIntrinsic]` 与迁回普通 BCL

**已完成**

- `System.Index` 与 `System.Range` 的 12 个成员（11 个可调用成员 + 隐式无参构造）从运行时操作迁为 `SharpJs.Bindings.Core` 的 `IndexModule` / `RangeModule`，使用标准 `[Jazor(Op.Import, …)]`；删除 12 个 `RuntimeOp` 与协议分析中的 `index.offset`、`range.create` 两个分支。运行时保留同名的载体实现（不再是导出操作）。
- `default(CancellationTokenRegistration)` 同法迁入 `CancellationTokenModule`，删除 `CancellationTokenRegistrationDefault`。两者的声明形式见 §9.1-5。
- `BclJsonSerialize` 改名 `JsonSerialize`。它依赖闭合类型，保留为 `Op.Compile`（见 §3.3）。
- 生成的白名单：`CilCalls` 与 `CilFields` 旁路均为 0，`RawCalls` 24 条；`SharpJs.Runtime` 的成员全部是 `Compile` 钩子，已无 Import 成员。`RuntimeOp` 中 `Bcl*` 项为 0，默认值工厂只剩需要类型实参的 `Span<T>` 与 `ValueTask<T>`。

**未完成**

- Jazor 已覆盖而 SharpJs 尚缺的成员未补：`Range.Equals` / `GetHashCode` / `ToString` / `StartAt` / `EndAt` / `GetOffsetAndLength`、`Index` 的 `FromEnd` / `Equals` / `GetHashCode` / `ToString`。编写差分方法时因 `Range.GetOffsetAndLength` 与 `Range.Equals` 未映射触发 `SJS0009`，改用已映射成员观测。
- 覆盖率门禁未通过，见 10.3。

**验证（2026-12-27，含 §9.1-5 的默认值构造迁移）**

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

### 10.4 Phase 3 切片一 · 接口白名单与混合多态（工作区，未提交）

**已完成**

- 接口声明分派机制（§9.1-7）：
  - `IrBuilder.Stack.cs`：`LowerContext.InterfaceSlot`，只在单条 `callvirt` 的降级期间有效。
  - `IrBuilder.Calls.cs`：`LowerInvocation` 在查表前先解析声明并计算 `InterfaceSlot`（接收者静态类型为数组、基元或非接口框架类型时返回 null）；`LowerManagedCall` 对接口声明允许走槽分派，未绑定成员在闭包内没有用户实现且不是资源协议时仍报 `SJS0009`。
  - `IrBuilder.Bindings.cs`：`LowerBindingCall` 在弹栈前记录原始操作数 `SlotArgSlots`；布尔转换和值类型复制改用 `ctx.TemporarySlot`，不覆写接口槽的原始值；内联模板与接口声明组合报 `SJS0014`（模板无法先分派到用户槽）。`EmitManagedCall` 与编译钩子都带上 `InterfaceSlot` / `SlotArgSlots`。
  - `StackIr.cs` / `BoundOperation.cs`：`IrCall`、`IrRuntimeCall`、`BoundCall`、`BoundRuntimeCall` 增加 `InterfaceSlot` 与 `SlotArgSlots` / `SlotArity`；`IrOperationInfo.Inputs` 对接口分派返回两组操作数；`ILInlining.RequiresSnapshot` 对接口分派一律快照操作数。
  - `StructuredExpressionLowerer.Calls.cs`：`InterfaceDispatch` 生成 `typeof recv.$i… === "function" ? 用户槽(原始实参) : 载体实现(编整实参)`，接收者共用一次 `NullCheck`；`ModuleScope.Operations.cs` 在发现接口分派时登记 `NullCheck` 导入。
  - `ReachabilityAnalyzer.Dispatch.cs` / `.Resolution.cs` / `.Scan.cs`：`RecordVirtualSlot` 不再跳过框架接口声明；`RecordInterfaceCall` 在绑定命中导致解析提前返回时也登记槽并配对已分配类型；`opcode` 透传给解析路径。`EmissionSession.cs` 汇总 `interfaceBridges` 传给所有 `LoweringScope`，作为闭世界检查的事实。
- 载体层：`src/SharpJs.Runtime/RuntimeModule.Carriers.cs` 统一定义 `IsListCarrier`（`WeakSet` 登记，只有 `List<T>` 构造器与 `ToList` 登记，`T[]` 不按外形推断）、`IsSequenceCarrier`、`IsDictionaryCarrier`、`IsSetCarrier`、只读视图（`$view` / `$items`）、`CarrierGetItem/SetItem/Add/Contains/IndexOf/Remove/RemoveAt/Insert/Clear/CopyTo/Count/IsReadOnly`、集合键规范化与文件末尾的接口载体入口。`JsRuntime.Collections.cs` 增加 `IsArrayView`、`IsSet`、`SetSize`、`NewWeakSet`、`WeakSetAdd`、`WeakSetHas`、`Push`、`SpliceRemove`、`SpliceInsert`、`Truncate`、`IndexOf`、`SetHas`、`SetAdd`、`SetDelete`、`SetClear`、`DefaultReferenceSlot` 等边界原语。`ListT1Module`、`HashSetT1Module` 与 `EnumerableModule.ToList` 改为转发到 `RuntimeModule` 载体方法（**绑定模块不能互相调用**：`Bindings.Core` 内的方法间调用会被当作尚未发射的内部类型 `$SharpJs_...`，这是迁移时踩到的架构约束）。
- 接口与只读载体模块：`ICollectionT1Module`、`IListT1Module`、`IReadOnlyCollectionT1Module`、`IDictionaryT2Module`、`IReadOnlyDictionaryT2Module`、`ISetT1Module`、`ReadOnlyCollectionT1Module`、`ReadOnlyDictionaryT2Module`（全部 `[Jazor(Op.Import, …)]`，语义转发到 `RuntimeModule`）；`RuntimeModule.Collections.cs` 新增非泛型 `IEnumerable::GetEnumerator` 映射与 `CollectionCurrentObject`（`RuntimeOp = 1104`），为非泛型 `IEnumerator.Current` 按元素标签装箱，供后续 `unbox.any` 校验。
- 新语料 `tests/corpus/bcl-interfaces/`：30 步（`IEnumerable` 5 种载体 + 显式枚举器 + 非泛型；`ICollection<T>` List/数组/只读包装/用户/显式实现；`IList<T>` 4 种；`IReadOnlyList<T>` 3 种 + `ReadOnlyCollection<T>` 自身；`IDictionary`、`IReadOnlyDictionary`、`ReadOnlyDictionary` 自身；`ISet<T>`；混合调用点 3 步）。已手工登记到 `SharpJs.slnx` 与 `ILAstPipelineTests`。

**未完成 / 已知限制**

- 非泛型 `foreach (object? x in source)` 会生成 `isinst IDisposable` + `callvirt Dispose` 的清理形状，`ILAstResources.VisitUsingInstruction` 的 `FindDisposeCall` 遇到 `BoundIsInst` 即拒绝并回退保守路径，而保守路径又无法在 `finally` 内翻译非空检查的接口调用（`SJS0009`）。语料改用显式枚举器驱动 `MoveNext`/`Current` 覆盖非泛型路径，该 `using` 形状修复登记为待办。
- `bcl-interfaces` 中的 `Interfaces.CollectionOverArray` 期望 `T[]` 的 `IsReadOnly == true`（已按 CoreCLR 修正 `CarrierIsReadOnly`）；`ICollection<T>.Add/Clear/Remove/Contains` 对 HashSet 载体按集合语义处理。
- 用户自定义异常类（继承 `Exception`）仍不能编译（`Exception::.ctor` 未映射）；`Exception.GetType()` 之类的基类重写链回退未实现；两者与 §8 的 Phase 4、Phase 5 一起仍在待办。

**验证（2026-12-27，.NET SDK `11.0.100`，Windows x64，工作区状态）**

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

### 10.3 覆盖率门禁

**门禁在四个状态上都未通过，且数字几乎相同，原因未查明。**

| 代码 | 测试 | 行 | 分支 |
| --- | --- | --- | --- |
| `6a64ff1`（M16） | 4099 / 0 失败 | 95.35% | 86.56% |
| `15a49e3`（Phase 1） | 4094 / 4 失败 | 95.26% | 86.51% |
| Phase 2 工作区 | — | 95.26% | 86.48% |
| Phase 3 切片工作区（§10.4） | 4132 / 0 失败 | 95.28% | 86.39% |

**可以确定的**

- 分支覆盖率的缺口不是 Phase 1 或 Phase 2 造成的：记录为 98.12% / 95.53% 的 M16 提交本身在本机就是 86.56%。
- 命令、`coverage.settings.xml` 与 [ROADMAP](../ROADMAP.md) 和 [CI](../.github/workflows/ci.yml) 中写的完全一致。
- 未覆盖行分散在 `LocalFunctionVerification`、`ILAstCalls`、`ILAstHighLevel`、`IrBuilder.ControlFlow` 等核心翻译代码中，不集中在某一处新增代码。按报告逐行独立求和，行覆盖为 17516/18370 = 95.35%，与报告的 `line-rate` 一致。
- 编译器里只有 2 处平台判断（路径比较），测试里也只有 2 处，不足以解释约 9 个百分点的差异。

**不能确定的**

- [HANDOFF](../HANDOFF.md) 记录的 M16 验收在 Linux x64 上得到 98.12% / 95.53%，CI 的覆盖率门禁同时跑在 Windows 与 Ubuntu 上。本机是 Windows x64。尚未在 Linux 上复测，也尚未核对远端 CI 的实际结果，因此无法判断差异来自平台、工具版本还是别的原因。
- 报告的 `branch-rate`（86.56%）无法由 `<condition>` 逐项计数复现：逐项计数为 6401/8320 = 76.94%，按“整行所有条件均 100%”计数为 2796/3840 = 72.81%。门禁脚本读取的是报告值，本记录沿用报告值，不解释其算法。
- 历史上的达标数字没有第二来源佐证：仓库只有 Gitee 远端，[ROADMAP](../ROADMAP.md) 多处记为“远端 CI 待运行 / 未执行”，[CI](../.github/workflows/ci.yml) 的覆盖率门禁（Windows 与 Ubuntu）没有已知运行记录。门禁阈值与算法自 `6a64ff1` 起未变。要确认是否为平台差异，需要在 Linux 上用同一命令复测 `6a64ff1`。
- 在原因查明之前，覆盖率门禁应视为**未通过**；本轮不以“历史数字曾经达标”作为依据。
