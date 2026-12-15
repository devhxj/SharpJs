# 计划 11 · 暂停帧的恢复路径与循环空间上界

**结论**　先沿后续可能执行的路径找出仍会读取的位置，再用清理入口的堆判断这些位置指向谁。循环中若暂停帧还要读上一轮对象，单独保留最近一次分配会让所有更早的对象一起滞留。区分最近两次分配后，`Window` 的合成记录在 1000 轮中的峰值从 1001 个对象降至 4 个。静态根持有的增长链仍须完整保留。

## 1. 同一调用的两种恢复结果

[ResumeCases.Replace](checks/GraphCases/ResumeCases.cs) 先创建值为 21 的对象，再执行以下代码。被调方法 `Maybe` 的正常与异常路径都经过一次 `finally`。

```csharp
try
{
    item = Maybe(fail);
}
catch (InvalidOperationException error)
{
    Error = error;
}
return item;
```

| 被调方法进入清理的原因 | 清理入口的根 | 调用者恢复后的结果 |
|---|---|---|
| 正常返回 | 待返回的新对象 | 赋值完成，返回值为 42 的新对象，原对象已是候选 |
| 抛出异常 | 活动异常和暂停帧的旧 item | 赋值中断，保存异常，返回值为 21 的原对象 |

还需检查清理本身能否抛错。`CleanupCases.AlwaysThrows` 先暂存返回值再由清理抛出新异常，调用者的外层清理仍会读取旧 item。仅凭进入清理时的返回意图无法消去旧值。

[计划 10](10-implicit-exceptions.md) 的 `CalleeCleanups` 保留暂停帧中全部已登记引用，供逐项对照。`ResumeCleanups` 增加调用者的基本块和等待恢复的转移，遇到异常时还区分已选中的处理程序。相同键的堆和活跃位置先合并，再计算可达性。两份报告来自同一批正向状态。

## 2. 把反向活跃分析扩展到调用栈

[分析器](checks/GraphProbe/Liveness.cs)把含展开调用的基本块切成连续执行片段。调用前片段连接被调方法入口。正常出口连接调用后的表达式，异常出口连接实际展开路径。直到最外层的控制流建完才反向求解。设 p、q 为片段，s 为带调用上下文的位置。

```text
Live(p) = Use(p) ∪ ⋃(p→q) (Live(q) ∖ Def(p,q))
Keep(p) = Pinned(p) ∪ (Paused(p) ∩ Live(p))
R(p)    = 固定根 ∪ ⋃{Pₚ(s) | s ∈ Keep(p) ∪ (Current(p) ∩ Live(p))}
候选     = Vₚ ∖ Reach(Eₚ, R(p))
```

- `Use` 只记片段内覆盖前的读取。`Def` 只含到达该后继之前必定完成的写入，重合边取交。从 `Use` 开始用工作队列传播至不再增长，包含循环回边。
- `Current` 和 `Paused` 分别登记当前帧和暂停帧的位置。暂停帧的待返回值和传播中异常始终列入 `Pinned`。当前帧的返回值、异常、静态引用和运行时等外部根由[堆投影](checks/GraphProbe/Heap.cs)直接保留。捕获变量仍可经委托边到达。
- 抛出点另连到[过滤器](checks/GraphProbe/ExceptionSearch.cs)的求值入口。搜索可能读取只在过滤器里出现的引用。展开边暂不利用过滤器内部写入来消去旧值。过滤器中调用辅助方法时，`InFilter=true`，暂停帧全部保留。
- `Route` 用于核对恢复位置，`Context` 区分调用点。若后端无法在清理入口辨认实际路径，须合并可能的状态并重新检查删除条件。

[图断言](checks/GraphProbe/ResumeChecks.cs)核对每条路径的具体引用和候选，要求细分图的节点与边取并后能还原基线，根不得超出基线。还逐项比较展开、有序摘要和实参相等优化下的清理图。

| 样例 | 检查点 |
|---|---|
| `Consecutive` | 两次调用在同一基本块。第一次清理保留 item，第二次清理时 first 和 item 都已是候选 |
| `PendingStore`、`ReassignedStore` | 前者由 6 条根降到 3 条，holder 与保存的接收者指向同一对象，另有待返回值。后者原接收者只能经暂存位置到达 |
| `PendingArgument`、`Operand` | 后一实参或右操作数执行清理时，前一个值仍在暂存位置 |
| `PendingExit`、`PendingRethrow` | 返回和抛错拆成两张各有 2 条根的图。裸抛出仍须保留捕获时的原异常 |
| `FilterRoute`、`FilterOnly` | 同一抛出位置选中不同处理程序，各保留自己返回的对象。尚未抛出前的内层清理也要保留外层过滤器将读取的 token |
| `BackEdge` | 本轮最后一次读取已完成，下一轮仍可能读取 counter |

## 3. 从抽象候选到具体批次

三个循环在同一个工厂中每轮创建一个带自环的节点。`Temporary` 读完本轮值即结束。`Window` 先创建初始化对象，此后每轮创建新节点再读上一轮值。`Growth` 把新节点的自环改为指向旧链头，再将它存入静态字段。以工厂清理入口为观察点。

| 分配模式 | Temporary 的候选 | Window 的候选 | Growth 的候选 |
|---|---|---|---|
| `--site`，全部合并 | 无 | 无 | 无 |
| 默认，单独区分最近一次 | `#older` | 无，previous 可能指向旧组 | 无 |
| `--pair`，单独区分最近两次 | `#previous` 和 `#older` | `#older` | 无，静态链仍能到达旧组 |

`--pair` 在分配时将最近实例移到 `#previous`，将原来的 `#previous` 合入 `#older`。字段两端与所有引用同时重命名，详见[计划 03](03-points-to.md)。年龄按同一分配点已经发生的分配次数计算。只有每轮恰好分配一次时，年龄才等于相隔轮数。

[空间实验](checks/GraphProbe/SpaceChecks.cs)为每次分配生成唯一标识，独立重建样例中的根、读操作与字段。按年龄把当前未释放标识映射到报告中的抽象节点，取候选的完整原像，交给[检查器](checks/TraceVerifier.cs)核对。另用固定槽模拟寻址，逐批比较两个方法得到的标识集合。

1. `Temporary` 的默认和双实例模式只存最近一次分配标识，新标识到来时释放旧标识。
2. `Window` 的双实例模式另存初始化对象和最近两次分配标识。前两轮没有可淘汰的旧实例。从第三轮起，先取出两轮前的标识，再依次更新两个槽。初始化对象因首轮和回边合并而保留到出口。
3. 出口检查全部剩余标识。`Growth` 在调用返回后还要遍历链，测试程序完成观察并清空静态字段后才释放。此处没有固定槽方案。

## 4. 空间证据和证明范围

将三个样例分别运行 1、2、3、10、100、1000 轮。三种分配模式共产生 54 组合成记录，其中 18 组适用固定槽且每批一致。下表取 1000 轮，每个模拟对象按 16 字节计。峰值统计所有分配后尚未释放的对象。滞留只在清理入口执行候选删除后及方法退出时取样。

| 样例 | 模式 | 峰值对象数 | 峰值字节 | 检查点最大不可达字节 |
|---|---|---:|---:|---:|
| Temporary | 分配点合并 | 1000 | 16000 | 15984 |
| Temporary | 默认、双实例 | 2 | 32 | 0 |
| Window | 分配点合并、默认 | 1001 | 16016 | 15984 |
| Window | 双实例 | 4 | 64 | 16 |
| Growth | 三种模式 | 1000 | 16000 | 0 |

[Resume.lean](checks/Resume.lean) 的 12 条定理均无公理依赖。跨帧部分假设前端覆盖了实际读取、保留原值的转移、暂停位置与强边。在这些假设下，活跃解覆盖后续读取，按恢复路径得到的合格批次可传递到具体图。

空间部分假设只有独立自环、根只指向窗口内对象，另有 s 个独立保留的初始化对象。每轮新增一个大小为 b 的对象，清理时只保留最新 w 个循环实例。清理后的列表长度至多 w，下一轮分配后、删除前的峰值上界为 `b × (s + w + 1)`。对 `Window` 取 s=1、w=2。两轮后列表恰为最近两个标识，下一次旧组中仅有一个标识。对 `Growth`，沿静态头能到达每个历史节点，任意合格删除集都须排除这些节点。

固定槽只在这三个已知形状的实验中判定适用性。离线检查器保留完整标识集合做对照。尚未证明任意 Roslyn 循环满足上述假设，也未验证原生地址复用、分配器开销和无 GC 运行依赖。后续要检查跳过分配、异常中断、提前返回和首轮对象逃逸。

## 5. 故障注入与复现

在七份独立副本中各改一处并重新运行 `--check`，均以失败退出。下表列出清理快照或批次检查发现的变化。

| 人为改动 | 观察结果 |
|---|---|
| [Assign](checks/GraphProbe/Analysis.cs) 读保存接收者时绕过 `ReadLocal` | `ReassignedStore` 把旧接收者误列为候选 |
| [Filter](checks/GraphProbe/ExceptionSearch.cs) 去掉从抛出片段到过滤器的边 | `FilterOnly` 提前选中 token |
| [Advance](checks/GraphProbe/ControlFlow.cs) 去掉异常出口的 `flow.Link(exit, kills)` | `Replace` 连抛错分支也选中原 item |
| 只为目标块号不小于来源块号的后继连活跃边 | `BackEdge` 误选 counter |
| [Observe](checks/GraphProbe/Liveness.cs) 将选中处理程序写成同一标签 | `FilterRoute` 合为一张图，两个分支都失去候选 |
| [Allocate](checks/GraphProbe/Heap.cs) 只重命名字段接收者，遗漏引用目标 | `Window` 默认模式误选仍含上一轮对象的旧组 |
| [WindowSlots](checks/GraphProbe/SpaceChecks.cs) 在双槽模式也取最近一次标识作为淘汰对象 | `Window` 第 2 轮本应没有释放，批次对照立即报错 |

按[工具链说明](02-validation.md)从仓库根目录运行。统一入口包含 Release 行为对照、空间记录和 Lean 内核检查。其余命令用于重复 Debug 对照和查看各入口的 JSON。

```sh
dotnet run --file plan/checks/Verify.cs -c Release
dotnet run --file plan/checks/ModelCheck.cs -c Debug
dotnet run --project plan/checks/GraphProbe -c Release --no-build -- plan/checks/GraphCases/GraphCases.csproj ImplicitCases.PendingStore ImplicitCases.PendingExit ResumeCases.FilterRoute
dotnet run --project plan/checks/GraphProbe -c Release --no-build -- plan/checks/GraphCases/GraphCases.csproj ResumeCases.Window
dotnet run --project plan/checks/GraphProbe -c Release --no-build -- plan/checks/GraphCases/GraphCases.csproj --pair ResumeCases.Temporary ResumeCases.Window ResumeCases.Growth
```
