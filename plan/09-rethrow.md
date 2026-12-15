# 计划 09 · 捕获变量、异常身份与重新抛出

**结论**　按调用上下文和处理程序入口保存原异常。把 `throw;` 记为对该位置的一次读取，就能复用[计划 05](05-cleanup.md)的反向活跃分析，判断清理期间是否仍须保留它。变量的当前值、保存的原异常和正在传播的异常可以同时指向三个对象。

## 1. 用同类型对象区分两条路径

[Rebind](checks/GraphCases/RethrowCases.cs) 先抛出一个 `InvalidOperationException`，捕获后把变量改为同类型的新对象。

```csharp
catch (Exception error)
{
    First = error;
    error = new InvalidOperationException();
    Second = error;
    if (bare)
    {
        throw;
    }
    throw error;
}
```

[.NET 对照](checks/ModelCheck.cs)检查 `First`、`Second` 不同，再用 `ReferenceEquals` 核对调用者收到的对象。两条路径分别命中 `First` 和 `Second`。只比较异常类型会漏掉身份错误。Roslyn 在这里把 `Rethrow` 放在条件的一条边上，块的 `BranchValue` 是布尔条件。`Throws.Site` 对裸抛出记方法位置与 `#B块号/rethrow`，对象标识仍取原分配点。

## 2. 根从哪里来

记调用上下文为 f，处理程序入口为 h，`P(s)` 为位置 s 可能指向的对象集。每种位置独立参与[堆重命名](03-points-to.md)和汇合。

| 位置 | 写入时刻 | 何时保留 |
|---|---|---|
| `pending(f)` | 开始传播，或被调用者向本帧交出异常 | 等待展开时为固定根。进入选中的处理程序后清空 |
| `original(f,h)` | 沿进入处理程序的边复制 `pending(f)` | 后续有路径读取它时为活跃根。再次进入同一处理程序时覆盖旧值 |
| `local(f,error)` | Roslyn 的 `ICaughtExceptionOperation` 初始化，之后允许普通赋值 | 后续读取、静态保存或逃逸委托仍可观察其值时 |

有 `when` 时，变量在[搜索阶段](06-exception-search.md)绑定，过滤器改写后的变量随堆进入处理程序。无过滤器时，在处理程序入口从原异常初始化。内层捕获使用自己的 h。裸抛出读取最近的捕获区域，从当前受保护的 `try` 向外搜索，不会重新进入刚才的同组子句。清理调用的辅助方法使用独立的传播位置，只有逃出调用的异常才会替换原来的传播值。

### 2.1 最终出口正确仍可能提前释放

`ThroughFinally` 捕获 a，改写变量指向 b。在内层清理中清空保存 b 的静态字段，随后裸抛出。外层清理调用 `Bound()`，该方法自行捕获并返回 c。

| 快照 | 必需根 | 删除候选 |
|---|---|---|
| 内层清理入口 | `live caught B… → a`、`Second → b` | 空 |
| 外层清理入口 | `exception → a` | b |
| 异常出口 | `exception → a`、`First → c` | b |

在临时副本中把[裸抛出](checks/GraphProbe/ControlFlow.cs)的 `ReadLocal(original)` 换成只取值、不登记读取的 `heap.Value(original)`。内层清理入口少了 a 这条根，把 a 误列为候选。后两个快照不变。[回归检查](checks/GraphProbe/Checks.cs)在内层快照报错。此实验未实际释放对象。

## 3. 从合并状态恢复类型和空值路径

对 `throw x;`，每个 `a ∈ P(x)` 独立搜索。在该分支把刚读取的局部位置收窄为 `{a}` 并标记非空。其他位置即使具有相同的指向集合也保持原状。若不能保证 x 非空，另开一条 `#null` 路径，该路径的局部位置没有强边，传播 `NullReferenceException`。运行时提供的实例统一用有根的摘要表示，未假设分配新对象。

对已知动态类型的异常局部变量，`x as T` 只保留与目标类兼容的节点。用 N 表示所有到达路径上都非空，M 表示动态类型匹配。

```text
P(x as T) = { a ∈ P(x) | M(a,T) }
N(x as T) = N(x) ∧ ∀ a ∈ P(x), M(a,T)
```

| 判别样例 | 观察结果 |
|---|---|
| `Mixed`、`LocalFilter` | 派生类型正常返回，基类异常逃出。未收窄局部位置时，后者的过滤器给出 Both，每个出口各有两个可能目标。收窄后为 Accept，每个出口各有一个目标 |
| `FilterBinding` | 过滤器改写变量。清理入口同时保留原异常和新值，返回走新值，裸抛出走原异常 |
| `AcrossFrames`、`Fallback`、`Nested` | 检查跨帧接受、拒绝后改选和内层捕获结束后的外层身份 |
| `Capture`、`Repeat` | 委托保留异常变量。循环中最近一次捕获与上一轮的 `#older` 分离，.NET 运行 1、2、3、1000 轮 |
| `Uncertain`、`NullOnly` | 非空指向集合仍可对应空值路径。抛出空引用后可捕获并重新抛出运行时异常 |
| `SuccessfulCast`、`FailedCast`、`ThrowAfterCast` | 成功路径保留身份，失败路径抛出空引用，输入汇合时两条路径都保留 |

两个出口的候选可能包含只在另一分支分配的节点。生成释放代码前仍须证明具体实例存在，并能定位它。

## 4. 证明、复现与缺口

[Rethrow.lean](checks/Rethrow.lean) 导入 `Cleanup` 和 `Filter`。八条定理的前提与结论见[验证记录](02-validation.md)。前端仍须保证位置唯一、传播期间的写入顺序正确、动态类型分类准确、搜索子句有序且活跃分析没有漏边。尚未验证完整栈追踪、所有暂停栈帧的精确活跃性、多块过滤器及其他隐式异常。

在仓库根目录运行，以下命令均应成功。[计划 10](10-implicit-exceptions.md)已将 `CheckedCast` 纳入正向回归。它在转换处传播 `InvalidCastException`，后续的 `throw converted;` 不执行。

```sh
dotnet run --file plan/checks/Verify.cs -c Release
dotnet run --project plan/checks/GraphProbe -c Release --no-build -- plan/checks/GraphCases/GraphCases.csproj RethrowCases.Rebind RethrowCases.ThroughFinally RethrowCases.FilterBinding
dotnet run --project plan/checks/GraphProbe -c Release --no-build -- plan/checks/GraphCases/GraphCases.csproj RethrowCases.LocalFilter RethrowCases.ThrowAfterCast RethrowCases.NullOnly
dotnet run --project plan/checks/GraphProbe -c Release --no-build -- plan/checks/GraphCases/GraphCases.csproj RethrowCases.CheckedCast
```

语义依据为 Microsoft《C# 语言规范》的 `as` 运算符、§13.10.6 和 §13.11。控制流依据为 Roslyn 5.12.0 的 `ICaughtExceptionOperation`、`ControlFlowBranchSemantics.Rethrow` 及上述样例的实测控制流图。
