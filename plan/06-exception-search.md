# 计划 06 · 异常过滤器与栈展开

**决策**　显式抛出先搜索处理程序，再执行沿途的 `finally`。保留搜索期间产生的堆修改，按选中的目标决定在哪一帧停止展开。被调方法若只交出清理后的异常出口，调用者就无法恢复过滤器原本读到的引用。

## 1. 区分两个观察点

[Accepted](checks/GraphCases/FilterCases.cs) 先让静态字段指向哨兵 a，再调用 [Interrupted(true)](checks/GraphCases/CleanupCases.cs)。被调方法建立 `item.Next → b` 并抛出异常 e，b 的值为 42。外层过滤器把 `Saved` 写入 `Observed`，再与哨兵做引用相等比较。

| 时刻 | Saved | Observed | Handled | 尚需保留的对象 |
|---|---|---|---|---|
| 刚抛出 e | a | 未写 | 未写 | 原异常、哨兵、清理将读取的 item 和 b |
| 过滤器接受 | a | a | 未写 | 同上，Observed 也能到达 a |
| 被调方法执行完清理 | b | a | 未写 | 原异常、两个静态引用 |
| 处理程序返回 | b | a | b | 返回 b，Observed 继续保留 a |

若先把 `Saved` 改为 b 再搜索，同一过滤器会拒绝。只比较最终 `Saved` 的值不足以识别错误。回归还要检查 `Observed`、`Handled`、返回对象和异常出口。

## 2. 有序搜索的数学模型

固定当前异常 e。按从内到外、同一组按源码顺序列出类型匹配的子句。第 i 个过滤器可以读取并修改堆，还可以失败。无过滤器的匹配子句总是接受。定义 `Fᵢ(H,e) = (H′,r)`，其中 r 为接受、拒绝或过滤器抛出异常。

```text
Search([], H, e)             = (H, 未找到)
Search(i :: tail, H, e)      = (H′, i)               若 r 为接受
                              Search(tail, H′, e)    若 r 为拒绝或过滤器抛出
```

后两种情况都要传递 H′ 和原异常 e。若无法判定结果，就同时保留接受与继续搜索两条路径。以 `H ≼ A` 表示抽象堆 A 覆盖具体堆 H。对每个子句，若每个具体结果都有同判定的抽象结果覆盖它的输出堆，则对候选列表归纳，整个抽象搜索也覆盖最终堆和所选的子句。

[Filter.lean](checks/Filter.lean) 检查首个接受者、过滤器异常后的状态传递、顺序搜索的覆盖定理和提前清理改变选择的反例。前提包括列表已正确排序、类型匹配已完成、每个过滤器的效果已被覆盖。尚未证明从 Roslyn 恢复的区域、调用栈和过滤器语义满足这些条件。

## 3. 原型如何使用两阶段结果

[搜索器](checks/GraphProbe/ExceptionSearch.cs) 沿当前 `Try` 区域及暂停的调用者逐层搜索。它以调用者的局部位置和抛出时的堆求值过滤器。比较引用时，需要已知非空和单例证据才可从相同目标推断相等。未知布尔值保留两条路径。

[控制流分析](checks/GraphProbe/ControlFlow.cs) 把目标帧、目标保护区域和处理程序入口随异常带回。只展开到目标之前的清理块。清理抛出新异常会重新搜索，原先选中的处理程序可能永远不会执行。报告中的 `Search` 记录分析时的选择，循环重新分析可能重复记录。对照 `Exits`、`Throws` 和 `Cleanups` 才能判断最终出口。

| 入口 | 预期搜索 | 必查结果 |
|---|---|---|
| `Accepted`、`SameFrame` | Accept | 分别在跨帧和同帧看到 a、b 两个对象 |
| `Rejected` | Reject，Catch | 已写入的 Observed 仍指向 a |
| `FilterThrew` | FilterThrew，Catch | 继续匹配原来的异常，保留过滤器已完成的写入 |
| `NoMatch` | 无匹配 | 跳过错误类型的过滤器，异常离开方法 |
| `Unknown` | Both | 有一个正常出口和一个异常出口 |
| `Replaced` | 两次 Catch | 清理中的新异常改选处理程序，只有第二个入口返回 |

## 4. 复现与边界

先按[验证记录](02-validation.md)构建。以下三条命令均应成功。

```sh
dotnet run --project plan/checks/GraphProbe -c Release --no-build -- plan/checks/GraphCases/GraphCases.csproj CleanupCases.FilterCase FilterCases.Accepted FilterCases.Rejected FilterCases.FilterThrew
dotnet run --project plan/checks/GraphProbe -c Release --no-build -- plan/checks/GraphCases/GraphCases.csproj FilterCases.Unknown FilterCases.Replaced FilterCases.NoMatch
dotnet run --project plan/checks/GraphProbe -c Release --no-build -- plan/checks/GraphCases/GraphCases.csproj FilterCases.Bound FilterCases.Rethrow RethrowCases.AcrossFrames RethrowCases.Fallback
```

[计划 09](09-rethrow.md)补充了变量绑定与裸 `throw;`。有过滤器时，Roslyn 把绑定操作放在条件之前。过滤器改写的变量随选中的路径进入处理程序，原异常另存。`Fallback` 验证了拒绝后仍保留静态写入，下一子句重新绑定原对象。

当前仅处理单块过滤器及有限的抛出路径。直接嵌在 `finally` 内的捕获仍会拒绝。[计划 10](10-implicit-exceptions.md)验证过滤器内字段访问、强制转换失败与过滤器调用带清理的辅助方法。[计划 11](11-resume.md)保留搜索阶段的读取，并按已选处理程序细分展开路径。过滤器内辅助调用的精确活跃性、其他隐式异常、异步恢复和清理代码的完整运行时行为仍需建模。[计划 05](05-cleanup.md) 的删除条件只适用于根与边均已覆盖的快照。
