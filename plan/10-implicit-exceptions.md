# 计划 10 · 隐式异常与暂停调用者的根

**结论**　一次字段写入有两个需要独立记录的时刻。先保存接收者，等右侧正常结束后再尝试写回。右侧可能改写接收者变量、调用带清理的函数，或先抛出另一个异常。清理期间，即使被调方法完全不使用调用者的旧值，调用者也可能在恢复后读取它。

## 1. 用同一行上的两次访问检验顺序

[样例](checks/GraphCases/ImplicitCases.cs)中，`NestedSites` 调用以下方法。

```csharp
private static void Chain(Node? target)
{
    target!.Next!.Next = Seen = new();
    Saved = target;
}
```

[.NET 对照](checks/ModelCheck.cs)每次调用前清空静态字段。`!` 不提供运行时非空证据。

| 输入 | 最先失败的操作 | 已完成的写入 |
|---|---|---|
| `null` | 读取第一个 `Next` | 无 |
| `new Node()` | 写入第二个 `Next` | `Seen` 指向新对象 |
| `new Node { Next = new() }` | 正常完成 | `Seen` 与内层字段指向同一对象，`Saved` 指向输入 |

两个访问表达式的起点相同。用起点标记异常时，分析器只给出一张异常图。[求值器](checks/GraphProbe/Analysis.cs)和[摘要](checks/GraphProbe/CallSummary.cs)改用成员名的位置，现有两个不同的 `#null` 出口。前者 2 个节点，后者 3 个节点，多出的节点由 `Seen` 保留。两者都没有完成字段写回。

设 r 为已保存的接收者，H 为求右侧前的堆，求值结束后的堆为 H′。表达式求值只执行一次。

| 操作 | 正常路径 | 失败路径 |
|---|---|---|
| 读取 `r.f` | 按接收者集合读取字段 | r 为空时从 H 抛出空引用异常 |
| 普通写入 `r.f = rhs` | 右侧返回 v 且 r 非空时写入 H′ | 右侧抛错则传播该异常。右侧正常但 r 为空时从 H′ 抛出空引用异常 |
| 标量复合写入 `r.f += rhs` | 读旧值，再求右侧并写回同一位置 | 读旧值时 r 为空，右侧没有执行 |

`Store` 和 `Compound` 分别检查静态写入发生与否。`Interrupted` 的右侧先抛出 `InvalidOperationException`。`CapturedReceiver` 通过 Roslyn 临时位置保留初始化器执行前的空接收者，`finally` 仍能看到改写后的变量。

## 2. 引用、空值和强制转换

[堆状态](checks/GraphProbe/Heap.cs)把引用表示为 `(P,N)`。P 是所有可能的非空目标，N 表示每条到达路径都非空。合并两个引用时取 `(P₁ ∪ P₂, N₁ ∧ N₂)`。局部、参数、临时值、字段、委托读取和方法返回值均传递这对信息。强更新复制 N，弱更新撤销目标字段的保证。同一分配点再次分配时，旧实例的字段保证不能给新实例使用。

- 当 `P ≠ ∅` 时保留正常解引用路径。当 `N = false` 时保留空引用异常路径。`WeakRead` 通过可能相同的别名清空字段，原边仍可能存在，同时必须报告异常。
- 对已知动态类型的异常局部变量，令 M 为 P 中与目标类兼容的节点。强制引用转换的正常路径条件为 `M ≠ ∅ ∨ ¬N`，结果为 `(M,N)`。当 `P ∖ M ≠ ∅` 时另开 `#cast` 路径，把来源局部收窄到 `(P ∖ M,true)`，传播 `InvalidCastException`。空引用转换成功。`NullableCast` 同时包含空值和不兼容实例。
- `Cast` 的失败路径保留赋值前的旧对象，成功路径让返回根和静态根指向同一个派生类实例。[计划 09](09-rethrow.md)中的 `as` 对不匹配值返回空引用。`UnknownCast` 的外部摘要没有所需的动态类型标签，原型明确拒绝。

两个运行时异常分别使用固定根指向的摘要节点。相同摘要无法证明两个异常为同一实例。过滤器内的隐式异常使当前过滤器失败，保留已完成的写入并沿原异常继续搜索。`FilterRead` 和 `FilterCast` 都要求搜索记录依次出现 `FilterThrew` 和 `Catch`。

## 3. 摘要必须保留失败前的状态

直线摘要在每个实例字段读取或写回处检查接收者，标量字段也要检查。`SummaryRead`、`SummaryFault`、`SummarySuccess`、`SummaryScalar` 和 `SummaryCapture` 均实际重放一次摘要。创建委托和改写捕获变量时即时更新捕获位置，否则在方法返回前抛错会丢失委托指向的对象。

[相邻覆写规则](04-call-summaries.md)仅用于第二次检查成功后的状态。第二次检查的异常边仍保留第一次写入。两次读取同一个实参时，原型仍可能多报一条第二次才为空的路径。带处理程序的方法回退到展开，`LocalCatch` 验证异常在被调方法内被捕获。

`SummaryFilter` 检查另一种情况。直线方法在写字段时抛错，调用者的过滤器调用带清理的辅助方法。原先直接重放会省去抛出帧的局部位置，辅助方法清理入口有 1 个候选，展开时为 0。当前若摘要含实例字段检查且沿调用栈可能搜索到过滤器，就保留完整帧并展开。该用例构造 1 份摘要，重放 0 次，展开 2 次。两种模式现有相同的中间根和候选。

## 4. 在清理入口合并各帧的根

`Cleanups` 保留入口方法原有的快照。`CalleeCleanups` 用调用位置序列、清理块、来源块、原因和异常位置区分被调方法的快照。相同键先合并堆和根位置，再求可达性。设 f 为当前帧，S 为暂停帧集合。

```text
R = 固定根 ∪ ⋃{P(s) | s ∈ Live(f)} ∪ ⋃{P(s) | g ∈ S, s ∈ Slots(g)}
候选 = V ∖ Reach(E,R)
```

当前帧沿用[计划 05](05-cleanup.md)的反向活跃分析。暂停帧保守保留本帧登记过且仍有值的位置，报告中带 `suspended ` 前缀。按清理入口的堆取值，允许过滤器改写变量和分配点重命名。过滤器调用辅助方法时，异常搜索止于过滤器边界，根集合仍包含等待展开的抛出帧。

| 入口 | 在被调方法的清理入口检查 |
|---|---|
| `Suspended` | 顶层 old 的自环和中间帧 middle 都保留。中间帧恢复后将 middle 存到 Saved，顶层捕获异常后返回 old |
| `ReassignedStore` | 右侧把 holder 改为另一个对象，旧对象仅由 `suspended receiver` 保留。完成写回后它才成为候选 |
| `PendingArgument` | 第二个实参执行清理时，第一个新对象仅由 `suspended argument` 保留 |
| `PendingExit`、`PendingRethrow` | 已暂存的返回值、传播中的异常和裸抛出要读取的原异常，分别独立于辅助方法的返回值 |
| `SuspendedFilter` | 保留过滤器左操作数、辅助方法待返回值、抛出帧的异常和局部对象。过滤器拒绝后前两个值成为候选 |

保守规则会保留已死临时值。例如 `PendingStore` 中 target 在调用者恢复后不再读取，清理入口仍保留它。`PendingExit` 的同一辅助调用合并了调用者的返回与异常两种原因。[计划 11](11-resume.md)保留这份基线，并在 `ResumeCleanups` 中按恢复边和已完成写入细分这两个场景。

## 5. 反例、证明与复现

在两份独立临时副本中分别做以下改动，重新构建后运行 `--check`，两次均触发[回归失败](checks/GraphProbe/ImplicitChecks.cs)。

1. 在 `Assign` 保存接收者后、求右侧前提前执行 `RequireReceiver`。`Store` 丢失 Seen 的写入，`Interrupted` 错报空引用异常。
2. 在 [Liveness.cs](checks/GraphProbe/Liveness.cs) 的 `Observe` 中将 `paused` 改为 `HashSet<Slot> paused = [];`。在保守报告中，`Suspended` 最内层清理的候选从 0 变成 2，中间层从 0 变成 1。`PendingRethrow` 把原异常误列为候选。这两个入口的正常与异常出口均未变化。

[Implicit.lean](checks/Implicit.lean) 检查七条局部定理。转换要求动态类型标签准确。顺序证明以已保存的接收者和右侧结果为输入。跨帧删除要求登记的位置覆盖后续需要的引用，并覆盖具体强边。尚未证明 Roslyn 到这些前提的映射、全部隐式异常、栈布局或原生释放代码。

从仓库根目录运行。工具版本和证明单步命令见[验证记录](02-validation.md)。最后一条命令预期退出码为 1。

```sh
dotnet run --file plan/checks/Verify.cs -c Release
dotnet run --file plan/checks/ModelCheck.cs -c Debug
dotnet run --project plan/checks/GraphProbe -c Release --no-build -- plan/checks/GraphCases/GraphCases.csproj ImplicitCases.NestedSites ImplicitCases.Cast RethrowCases.CheckedCast
dotnet run --project plan/checks/GraphProbe -c Release --no-build -- plan/checks/GraphCases/GraphCases.csproj ImplicitCases.Suspended ImplicitCases.ReassignedStore ImplicitCases.SuspendedFilter
dotnet run --project plan/checks/GraphProbe -c Release --no-build -- plan/checks/GraphCases/GraphCases.csproj ImplicitCases.UnknownCast
```
