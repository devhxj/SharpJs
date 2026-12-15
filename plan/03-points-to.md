# 计划 03 · 从 C# 推导对象图

**本轮结论**　优先保留会改变释放判断的三类信息，即写入的具体位置、返回边与分配实例。用 Roslyn 提供的控制流图传播可能的指向关系，按正常出口分别生成[计划 00](00-memory-model.md)所需的图。当前 [GraphProbe](checks/GraphProbe/Program.cs) 是实验工具，输出候选与阻止释放的引用路径，不生成释放代码。

## 1. 一个会改变结论的调用

[样例](checks/GraphCases/GraphCases.cs)中的两个方法调用相同的写入逻辑。

```csharp
public static void WriteInputs(Node first, Node second)
{
    first.Next = new();
    second.Next = null;
}

public static Node SameInput()
{
    Node item = new();
    WriteInputs(item, item);
    return item;
}
```

只分析 `WriteInputs` 时，两参数可以指向两个实例。清空 `second.Next` 后，调用者仍可能通过 `first.Next` 取到新对象。因此要保留这条边。在 `SameInput` 的调用点，两参数都指向本次新建的 `item`。第二次写入覆盖第一次写入，新建的子节点在正常返回时成为候选。

这给出了一个可操作的精度标准。若一个合并结果阻止删除，就检查是否把不同写入位置、返回分支或不同轮次的实例合在了一起。只有能区分这些情况、又不漏掉真实引用的细化才有价值。

## 2. 分析状态与覆盖条件

令 `σ(ℓ)` 为具体存储位置 `ℓ` 中的对象引用，`λ` 将具体位置映射到抽象位置，`α` 将具体对象映射到抽象节点。在控制流点 `p` 维护集合 `Pₚ`，要求对每种到达该点的具体状态成立

```text
σ(ℓ) = v ≠ null  ⇒  α(v) ∈ Pₚ(λ(ℓ))
```

- **位置**包括局部符号、参数、Roslyn 临时值、静态字段和 `(抽象接收者, 实例字段)`。对象标识包含调用点序列、分配位置以及是否属于较早实例。源码行列用于追溯。空引用没有出边，当前不据此裁剪条件分支。
- **外部对象**统一为始终有根的摘要节点 `external`。外部对象的原有引用可能指向其他外部对象。存入它们的新引用显式建边。入口仅接收 `int`、`bool` 和受支持的源码密封类参数。
- **控制流汇合**对可能指向的集合取并，对非空保证和所有路径都已写过的静态位置分别取交。读取尚未确定覆盖的静态引用时补入 `external`。控制流回边使输入变大时重新分析该块，直到没有变化。
- **调用**对同一 C# 项目中的受支持静态方法，优先重放[有序摘要](04-call-summaries.md)。无法构造摘要时按调用点展开，保留调用者的堆，合并被调用方法的正常出口。不同位置调用同一工厂时，分配点相同也能区分结果。递归和未知影响给出诊断。

### 2.1 哪次写入能删除旧边

对赋值 `x.Next = y`，先保存接收者，再求右侧。设 `T` 是可能写入的位置集合，`Y` 是右侧可能指向的节点。只讨论成功完成的写入。

| 条件 | 对每个目标位置 `t` 的更新 | 对应反例 |
|---|---|---|
| `T = {t}` 且当前每个具体状态中 `t` 至多代表一个位置 | 强更新，`P′(t) = Y` | 两个别名指向同一新对象，可覆盖 |
| 接收者有多种可能 | 弱更新，`P′(t) = P(t) ∪ Y` | `ClearChosen` 只改动所选对象 |
| 仅有一个抽象接收者，但它概括多个实例 | 弱更新 | `WriteInputs` 的两个参数可能都映射到 `external` |

写入 `null` 时 `Y = ∅`。此时强更新清空旧关系，弱更新保留旧关系。对一个抽象节点中有两个具体字段的情况，[Lean 反例](checks/PointsTo.lean)证明无条件强更新会违反覆盖关系。

### 2.2 循环中同一行的分配

[堆模型](checks/GraphProbe/Heap.cs)提供三种模式。`--site` 按分配点合并，发现可能重复分配后将该点标为摘要。默认模式把同一点分为最近实例 `r` 和较早实例集合 `o`。再次分配前执行重命名 `ρ(r) = o`，其他节点保持不变。

[计划 11](11-resume.md)的实验选项 `--pair` 单独保留前一次实例 `p`，同时执行 `ρ(r) = p` 和 `ρ(p) = o`。报告分别以无后缀、`#previous`、`#older` 标识三个节点。计数单位是同一调用上下文中该点实际发生的分配。只有前两个节点能提供单例证据。

同时替换字段接收者和引用目标，包括局部、静态、临时值中的引用。多个旧位置映射到同一位置时取并，再让 `r` 表示本次新实例。仅重命名左侧会让原先指向旧对象的变量突然指向新对象。

`DetachChain` 每轮把新头接到旧链上，最后清空 `head.Next`。按分配点合并时只能弱更新。区分最近实例后，返回值只指向新头，旧链成为一组候选。`KeepFirst` 则保留首轮实例，旧组仍有通向其子节点的路径。摘要中的其他死对象可能长期滞留。若要处理这类程序，需要继续区分首轮逃逸实例和后续批次。

### 2.3 先区分返回路径，再求可达性

`CrossedPaths` 始终返回没有连接 `payload` 的那个对象。下表中的两条边分别位于互斥路径。

| 路径 | 根 | 引用边 | 可整组删除的候选 |
|---|---|---|---|
| 真分支 | right | left → payload | left、payload |
| 假分支 | left | right → payload | right、payload |
| 先合并再求解 | left、right | left → payload、right → payload | 无 |

对同一节点空间，`⋃ᵢ Reach(Eᵢ,Rᵢ) ⊆ Reach(⋃ᵢ Eᵢ, ⋃ᵢ Rᵢ)`。右侧可以拼出从未执行过的路径。原型保留最外层各返回边的快照，已经在同一基本块汇合的分支仍会丢失相关性。即使某对象出现在每条路径的候选中，单独提取它也要重查入边。这里单删 `payload` 会留下悬空字段。

## 3. 从源码到报告

[方法分析](checks/GraphProbe/Analysis.cs)读取 `IOperation` 和 `ControlFlowGraph`。目标类型推断的 `new()` 经转换和临时值进入局部变量。初始化器可能在右侧执行前保存赋值位置。原型对定义唯一的局部变量位置和字段位置恢复写回目标。实例字段还要先保存原接收者，即使右侧改写变量也不能换成新对象。其他不明赋值目标拒绝。

对形如 `() => alias` 的无参委托，以 `AnalyzeDataFlow` 核对捕获的局部变量。委托边按该位置**当前**的值生成。这样 `ReplaceCapture` 重新赋值后能读到第二个对象。`EscapeCase.Save` 有两条独立保留路径。

```text
static EscapeCase.saved ────────────────────────→ Node ↺
return ──→ delegate ──→ captured variable alias ──→ 同一个 Node
```

`GraphCases.ReturnReader` 清空静态字段后只剩第二条。单独分析 `ChangeAndClear` 缺少调用者，委托可能执行任意代码，报告未知输入。

[复现命令](02-validation.md)生成每个方法一行 JSON。`Exits` 记录顶层出口前驱块号与快照，`Joined` 是对照用的合并快照。根包括返回值、已记录的静态引用和外部摘要。可从 `Roots` 沿 `Edges` 查看保留原因。`Candidates` 是这一快照中不可达节点的完整集合，`#older` 可代表多个实例，不能按节点数量估算字节。

## 4. 证据边界与下一步

- [计划 05](05-cleanup.md)扩展了显式异常与清理路径，报告另含 `Throws` 和 `Cleanups`。[计划 06](06-exception-search.md)增加了有限捕获与过滤器搜索。未知调用、递归、复杂捕获与重复创建同一闭包的路径会被拒绝。数组、结构体内引用、`ref`、虚调用、异步和并发尚无完整模型。
- 静态分析与 .NET 共用样例源码。106 个图用例和 7 个预期拒绝只检验列出的性质。[计划 09](09-rethrow.md)用重新抛出和过滤器说明，按动态类型分支时还需同步收窄被读取的局部位置。用工具自身的项目测试时，`GraphProbe.Checks.Run` 和 `GraphProbe.Analysis.Analyze` 缺少调用方提供的参数信息，`GraphProbe.Heap.Join` 的参数包含尚未建模的集合初始化。三个入口均被拒绝。尚未测量第三方库覆盖率。
- [计划 04](04-call-summaries.md)对比展开、摘要与实参相等条件。[计划 10](10-implicit-exceptions.md)补充空接收者、强制转换和暂停帧的根。[计划 11](11-resume.md)细分恢复路径，在每轮单次分配的样例中核对固定槽。一般循环中的实例定位和原生释放尚未验证。

## 5. 依据

- Microsoft《C# 语言规范》§12.22.6.2 与 §12.24 约束捕获变量和赋值。Roslyn 的 `ControlFlowGraph`、`DataFlowAnalysis.CapturedInside` 及 `ControlFlowBranch.FinallyRegions` 提供相应的前端信息。
- Balakrishnan 与 Reps，*Recency-Abstraction for Heap-Allocated Storage*，SAS 2006，DOI `10.1007/11823230_15`。借鉴最近实例与摘要的划分。
- Mauborgne 与 Rival，*Trace Partitioning in Abstract Interpretation Based Static Analyzers*，ESOP 2005，DOI `10.1007/978-3-540-31987-0_2`。本轮只做出口分开求解的对照，未实现一般路径划分。
