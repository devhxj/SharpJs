# 计划 04 · 从 C# 调用推导对象图

**结论**　跨方法分析要同时保留两个事实。指向集合回答“这次写入可能改了哪些位置”，实参之间的相等关系回答“两次写入是否必定改了同一位置”。即使第一个问题有多个答案，第二个问题仍可能有确定答案。用有序的方法摘要保存读写顺序，在每个调用点分别判断。

## 1. 同一个参数传两次

[样例](checks/GraphCases/SummaryCases.cs)调用[计划 03](03-points-to.md)中的 `WriteInputs`。该方法先执行 `first.Next = new()`，再执行 `second.Next = null`。

```csharp
public static Node SameChoice(bool flag)
{
    Node left = new();
    Node right = new();
    Node chosen = flag ? left : right;
    GraphCases.WriteInputs(chosen, chosen);
    return chosen;
}
```

设新分配的子节点为 `t`。两次读取的是同一局部变量，求值期间变量未被改写。

| 到达调用时的情况 | 两个形参的具体取值 | 正常返回后指向 t 的边 |
|---|---|---|
| 条件为真 | (left, left) | 无 |
| 条件为假 | (right, right) | 无 |
| 分别合并两个形参再做弱更新 | 还允许 (left, right) 和 (right, left) | left → t、right → t |

按参数分别取并会丢失相等关系。这里可把实参对限制在对角集合 `{(v,v) | v ∈ P(chosen)}`。无需把整个控制流图按条件复制两份。两条路径都把刚写入的引用清空，因而 `t` 在正常出口成为候选。返回的根仍有两个可能目标。

## 2. 摘要如何实例化

[摘要构造器](checks/GraphProbe/CallSummary.cs)在一次入口分析中按方法符号缓存直线代码的操作序列。局部复制只改变符号绑定。缓存中没有某个调用者的对象标识，也不预先确定强弱更新。

| 操作 | 在调用点上的解释 |
|---|---|
| `Fresh` | 按调用点序列与分配位置生成节点。重复分配时按所选模式合并或重命名 |
| `Load` | 读取当前实例字段或静态位置，把读到的值保存在独立临时位置 |
| `Store` | 先确定接收者，再计算右值。右侧正常完成后检查接收者，按目标集合与单例证据更新 |
| `Export` | 创建委托时写入捕获变量的当前值，后续赋值及时更新该位置，异常出口也能读到已完成的修改 |
| 返回值 | 取结果绑定，清空本次重放的临时位置，保留堆、静态字段及捕获位置 |

[调用分析](checks/GraphProbe/Analysis.cs)按 Roslyn 的 `IInvocationOperation.Arguments` 顺序求值，通过 `IArgumentOperation.Parameter` 绑定形参。`NamedArguments` 先算 `second: Store(right)` 再算 `first: Store(left)`，结果返回 right，静态字段保留 left。若按形参顺序求值，静态根就会出错。

`TakeNext` 的摘要先读 `item.Next` 到临时位置，再清空字段并返回临时值。把所有读取推迟到写入之后会丢失返回根。`LoopCalls` 把旧头传入 `Push`，分配新头时必须同时重命名实参、临时值与字段两端，才能让新头连到旧链。`PairReaders` 检查两次调用导出的变量没有串用。

## 3. 何时可以忽略中间写入

令 `W(H,x,u)` 表示把具体堆 H 的位置 x 覆写为 u。对两次成功完成的相邻写入，若 `x = y`，第二个值 v 已确定，且中间没有可观察的读取，则

```text
W(W(H,x,u),y,v) = W(H,y,v)
```

逐位置检查即可。对 y，最后的值是 v。对其余位置，两次写入都不改变原值。因此只要最后一次抽象写入能覆盖右边的堆，它也覆盖左边的堆。即使 y 对应多个抽象目标，最后一次仍可用弱更新。原先存在的其他边必须保留。

原型只在实参全部是直接读取的普通局部或按值参数、两个接收者对应同一调用者符号、两条实例字段写入在摘要中相邻且字段一致时使用该规则。只省略第一次写入对出口图的贡献。保留分配节点、右值求值和最后一次写入，不删除 C# 指令。

| 反例 | 必须保留的信息 |
|---|---|
| `SeparateInputs(first, second)` | 两个形参都映射到 external，具体实例可以不同，首个字段仍能到达 t |
| `PreserveOther(other, item)` | 即使后两次写同一位置，也不能清空整个 external.Next，other 的旧边仍可能存在 |
| `ReassignedArgument` | 第二个实参改写 current，第一次读取已得到旧值 |
| `ObserveBeforeClear` | 两次写之间的读取把 t 送到了返回值 |
| `ReboundReceiver` | 初始化器会改写接收者变量，写回目标是求右值之前保存的实例 |

## 4. 对照与复现

先按[验证记录](02-validation.md)构建项目。以下命令分别展开调用、重放有序摘要、再加入同一实参的判断。每种模式均可加 `--site` 对照分配点合并，或加 `--pair` 区分最近两次分配。

```sh
dotnet run --project plan/checks/GraphProbe -c Release --no-build -- plan/checks/GraphCases/GraphCases.csproj --inline SummaryCases.SameChoice
dotnet run --project plan/checks/GraphProbe -c Release --no-build -- plan/checks/GraphCases/GraphCases.csproj --ordered SummaryCases.SameChoice
dotnet run --project plan/checks/GraphProbe -c Release --no-build -- plan/checks/GraphCases/GraphCases.csproj SummaryCases.SameChoice SummaryCases.PreserveOther SummaryCases.SeparateInputs
```

`SameChoice` 三次均有 3 个节点、2 条返回根。指向 t 的边数依次为 2、2、0，候选数为 0、0、1。`PreserveOther` 只去掉通向 t 的边。`SeparateInputs` 仍保留该边。

[回归检查](checks/GraphProbe/Checks.cs)对正常出口、合并图、异常出口、顶层与被调方法的清理入口逐项核对节点、根、边与候选。被调方法另核对[恢复路径](11-resume.md)、过滤器标记和清理原因。106 个入口乘三种分配模式得到 318 组对照，有序摘要与展开全部一致。额外利用实参相等后，`SameChoice`、`SameExternal`、`PreserveOther` 在三种模式下各多识别一个候选，其他 309 组无变化。7 个拒绝用例在三种分配模式下的 21 组诊断也在三种调用模式间一致。

`Graph.Calls` 的 `Built`、`Applied`、`Expanded` 分别统计成功构造、重放与回退展开的次数。`MixedAliases` 为 1、2、0。同一摘要分别用于相同和不同的实参。循环求不动点会重复访问调用点，这些计数只描述分析过程。

## 5. 证明边界与下一步

[Lean 检查](checks/CallSummary.lean)复用[单次写入定理](checks/PointsTo.lean)，证明固定分类下按顺序执行一串位置复制保持覆盖，并单独检查实参相等和相邻覆写规则。要求每一步的抽象读写位置覆盖实际位置。分配改变分类、Roslyn 到摘要的翻译、闭包导出及异常路径仍需独立证明。

遇到条件分支、循环、嵌套调用、捕获处理程序或清理路径时，摘要构建回退到逐次展开。递归、重复创建同一闭包、未知副作用和复杂过滤器仍给出诊断。支持的捕获与过滤器见[计划 06](06-exception-search.md)。[计划 05](05-cleanup.md)对支持的显式抛出保留已完成的写入前缀，并在进入 `finally` 时保留待返回值或异常。[计划 10](10-implicit-exceptions.md)补充摘要中实例字段访问的异常位置。第二次检查成功前仍保留第一次写入的效果，不能提前套用相邻覆写结论。实例字段检查可能触发外层过滤器时，即使已有直线摘要也回退到展开，以保留抛出帧的局部位置。

## 6. 依据

- Microsoft《C# 语言规范》§12.6.2.2–3、§12.22.6.2 与 §12.24 约束实参绑定与求值、变量捕获和赋值。Roslyn 接口契约核对到 `Microsoft.CodeAnalysis.Common` 5.12.0 的 XML 文档。
- Wilson 与 Lam，*Efficient Context-Sensitive Pointer Analysis for C Programs*，PLDI 1995，页 1–12。借鉴其“摘要复用依赖哪些输入别名”的问题。这里复用同一有序操作序列，在 C# 调用点重新判定别名条件。
