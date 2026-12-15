# 计划 05 · 从退出原因推导清理期间的对象图

**结论**　同一个 `finally` 可以由不同的返回语句、普通跳转和异常进入。必须同时记录从哪里进入、清理后去哪里、哪些写入已经完成。正向求出各位置的引用，反向求出还会读取哪些位置，再把待返回值和活动异常作为独立根加入图中。

## 1. 只在失败时才有用的旧值

[LiveOnFailure](checks/GraphCases/CleanupCases.cs) 中的 `Create(fail)` 成功时返回新对象，失败时抛出 `InvalidOperationException`。它没有接收旧的 `item`。

```csharp
public static Node LiveOnFailure(bool fail)
{
    Node item = new() { Value = 42 };
    try
    {
        try
        {
            Saved = null;
        }
        finally
        {
            item = Create(fail);
        }
        return item;
    }
    finally
    {
        Saved = item;
    }
}
```

设原对象为 a，新对象为 b。在进入内层清理块时，必须保留 a。原因在外层清理块。

| 路径 | 赋值是否完成 | 外层清理入口的根 | 方法出口 |
|---|---|---|---|
| 成功 | 是 | 局部 item → b、待返回值 → b | 返回值和 Saved 指向 b，a 成为候选 |
| 失败 | 否 | 局部 item → a、活动异常 | Saved 指向 a，异常继续传播 |

在临时副本中把[控制流分析](checks/GraphProbe/ControlFlow.cs)里异常边的 `failure.Defined` 换成块末的 `defined`。实测内层清理入口从 1 个根、0 个候选变成 0 个根、1 个候选。此时两个最终出口的图仍然正确。只检查出口会漏掉提前释放的风险，回归必须检查中间快照。

## 2. 在 Roslyn 控制流上恢复执行顺序

用 `(基本块, 待继续的控制转移)` 作为传播状态。控制转移包含来源块、目标、退出原因、可能的抛出位置、尚待执行的清理块以及外层等待恢复的转移。只合并同一状态的堆。

1. 普通跳转或返回取 `ControlFlowBranch.FinallyRegions` 的顺序。返回时先求值，把引用写入独立位置。局部被改写时，暂存引用仍指向原对象。原对象的字段更新仍对调用者可见。
2. 显式抛出的分支没有目标块。在本轮无捕获处理程序的子集中，沿所在区域向外查找受保护的 `Try`，收集对应的 `Finally`，跳过当前正在执行的清理块。清理中新抛出的异常取代原返回或异常。
3. 清理块通过 `StructuredExceptionHandling` 正常结束时，进入下一个清理块。全部完成后才恢复跳转、返回或传播异常。
4. 调用带清理区域的方法时回退到展开。对每个被调方法的异常出口，调用者接收抛出前的堆和当前位置已完成的赋值集合。若没有正常出口，停止计算剩余表达式。`AlwaysThrows` 用这条规则排除不会执行的字段写入。

单独沿普通后继走会跳过清理。`Nested` 中内层先填入子节点，外层再保存子节点并断开字段。反序执行会错误地丢失静态根。`SplitReturn` 的两个返回经过同一清理块，分开时每条路径有 2 个候选，先合并则为 0。

## 3. 从可能写入到将来还会读取的位置

令 p、q 为上一节的状态。`Use(p)` 包含块内覆盖前可能读取的局部、按值参数和临时位置。`Def(p,q)` 只包含沿该边到达 q 前**必定完成**的局部写入。多条执行路径产生同一条边时，取已完成写入集合的交集。

```text
Live₀(p)   = Use(p)
Liveᵢ₊₁(p) = Use(p) ∪ ⋃(p→q) (Liveᵢ(q) ∖ Def(p,q))
R(p)       = 固定根(p) ∪ ⋃(s ∈ Live(p)) Pₚ(s)
L(p)       = Reach(Eₚ, R(p))
```

从读取点反向传播到不再增长。有限状态与位置集合上，每一对位置和状态至多新加入一次。固定根包括静态引用、外部摘要以及当前待返回值或异常。字段由[指向分析](03-points-to.md)维护，只有满足强更新条件才能消去旧边。

[Lean 证明](checks/Cleanup.lean)把位置仍有用定义成存在一条有限路径，原值沿途可能保留，终点读取它。对路径长度归纳可知，满足上述反向包含关系的解覆盖所有此类读取。再假设固定根、活跃位置和堆边都被抽象图覆盖，就能应用[整批删除定理](00-memory-model.md)。证明仍要求前端找全控制转移，并正确判断各边的写入。

## 4. 复现与判读

按[验证记录](02-validation.md)构建后，从仓库根目录运行。最后一条命令预期退出码为 1。

```sh
dotnet run --project plan/checks/GraphProbe -c Release --no-build -- plan/checks/GraphCases/GraphCases.csproj CleanupCases.LiveOnFailure CleanupCases.CallInAssignment
dotnet run --project plan/checks/GraphProbe -c Release --no-build -- plan/checks/GraphCases/GraphCases.csproj CleanupCases.SplitReturn CleanupCases.ReplaceExit CleanupCases.AlwaysThrows
dotnet run --project plan/checks/GraphProbe -c Release --no-build -- plan/checks/GraphCases/GraphCases.csproj RethrowCases.ThroughFinally RethrowCases.FilterBinding
dotnet run --project plan/checks/GraphProbe -c Release --no-build -- plan/checks/GraphCases/GraphCases.csproj ImplicitCases.UnknownCast CleanupCases.OtherException
```

| JSON 字段 | 要检查的事实 |
|---|---|
| `Cleanups` | 顶层方法清理入口的快照。按来源块、原因、抛出位置区分。`live caught B…` 表示仍需读取的原异常，`exception` 表示传播中的异常，`pending return` 表示待返回值 |
| `CalleeCleanups` | 被调方法的清理入口。按调用位置序列区分，`suspended …` 标出暂停帧登记的引用，作为保守对照 |
| `ResumeCleanups` | [计划 11](11-resume.md)按恢复路径和选中的处理程序划分的清理入口，`Route` 记录路径，`InFilter` 标记过滤器内调用 |
| `Exits`、`Joined` | 正常出口及其并集。没有正常出口时分别为 `[]` 和 `null` |
| `Throws` | 按来源块和实际抛出位置记录的异常出口。与正常出口分开求候选 |

`CallInAssignment` 中被调方法先修改旧对象的字段再抛出。异常快照必须保留这次字段写入，同时保留调用者尚未被替换的局部值。`ReplaceExit` 两条路径都以新异常结束，原异常或待返回对象均未进入最终根集合。

## 5. 覆盖边界与下一步

- 本轮假定单线程、无外部过滤器介入、清理会执行。支持直接构造 `System.Exception` 和 `System.InvalidOperationException`，允许无参或单个字符串字面量。[计划 09](09-rethrow.md)补充异常变量、重新抛出和抛出空引用的路径。[计划 10](10-implicit-exceptions.md)补充空接收者字段访问与部分强制转换失败。分配失败、构造失败、异常载荷和 `Dispose` 副作用尚未覆盖。
- 条件尚未按空值和引用相等细分。`GraphCases.ReturnReader` 仍会报告一条在对照运行中没有发生的异常路径。按恢复路径分析时，过滤器内部执行的辅助调用仍保留全部已登记的暂停位置。
- [FilterCase](checks/GraphCases/CleanupCases.cs) 是[计划 06](06-exception-search.md)的判别用例。.NET 对照中外层过滤器在内层清理前读到原来的 Saved，处理程序在清理后读到值为 42 的新对象。现已验证单块过滤器的读写、拒绝及过滤器抛出异常的路径。

依据为 Microsoft《C# 语言规范》§13.10.5、§13.10.6、§13.11 和 §22 的返回、抛出与异常传播规则，以及 Roslyn `Microsoft.CodeAnalysis.Common` 5.12.0 的分支接口文档和实测控制流图。
