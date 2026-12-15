# Disguiser 工作交接

**2026-12-15 · `master` · [GOAL v0.9](GOAL.md) · [计划 00–11](plan/README.md)**

当前交付物是可复现的 C# 15 前期验证环境、对象图分析原型和局部数学证明。**下一步优先验证循环中跳过分配或发生异常时，如何找到恰好应释放的实例。** 原生后端尚未生成，G1 仍待验收。

## 1. 从干净工作区复现

已验证环境为 Linux x64、.NET SDK `11.0.100`、Roslyn `5.12.0`、Lean `4.8.0`。首次构建需要还原 NuGet 包。可将 `LEAN` 设为 Lean 可执行文件的路径，或把 `lean` 加入 `PATH`。在仓库根目录运行以下命令。

```sh
dotnet run --file plan/checks/Verify.cs -c Release
dotnet run --file plan/checks/ModelCheck.cs -c Debug
```

第一条命令包含 Release 行为对照。成功时最后一行应为 `Preflight PASS: 54 axiom-free theorems. Native execution and GC audit pending.`。第二条用于核对 Debug 行为。失败时按[验证记录](plan/02-validation.md)单独复跑对应阶段。

| 交接时的检查 | 基线及范围 |
|---|---|
| [C# 15 语法与绑定](plan/07-csharp15.md) | 576 个语法种类已分类，其中 552 个在编译成功的语法树中出现。944 个子节点属性含 904 个正向观察和 40 个负例，另核对 189 项非预览特性 |
| [对象图回归](plan/checks/GraphProbe/Checks.cs) | 106 个入口、7 个预期拒绝。三种分配模式下，318 组有序摘要与展开结果相同 |
| [独立语法样例调查](plan/checks/SyntaxCases/Coverage.tsv) | 88 个方法声明中 9 个能生成图，79 个有拒绝诊断。该组与图回归分开统计 |
| [.NET 行为与图穷举](plan/checks/ModelCheck.cs) | 自环与别名样例重复 10000 次均返回 42，另检查静态逃逸、闭包和异常。四节点图穷举 16777216 个三元组 |
| [证明与空间实验](plan/11-resume.md) | 54 条 Lean 定理无公理依赖。54 组合成记录中 18 组适用固定槽，逐批核对一致 |

## 2. 关键设计与代码入口

只接受 C# 源程序，复用 SDK、MSBuild、NuGet 和 Roslyn。允许多个可写别名。依据[根可达性模型](plan/00-memory-model.md)，只有候选批次没有根直接引用、也没有来自批次外的强入边时，才能整批删除。还须证明能找到该批次对应的全部动态实例。

| 要回答的问题 | 从哪里查 |
|---|---|
| 某条引用边为何存在 | [Analysis.cs](plan/checks/GraphProbe/Analysis.cs) 求值，[Heap.cs](plan/checks/GraphProbe/Heap.cs) 处理强弱更新和分配重命名，[CallSummary.cs](plan/checks/GraphProbe/CallSummary.cs) 重放调用效果 |
| 清理入口为何保留某个引用 | [ControlFlow.cs](plan/checks/GraphProbe/ControlFlow.cs) 和 [ExceptionSearch.cs](plan/checks/GraphProbe/ExceptionSearch.cs) 区分搜索与展开，[Liveness.cs](plan/checks/GraphProbe/Liveness.cs) 沿恢复路径反向传播读取 |
| 候选如何对应具体实例 | [SpaceChecks.cs](plan/checks/GraphProbe/SpaceChecks.cs) 对比固定槽与完整分配记录，[TraceVerifier.cs](plan/checks/TraceVerifier.cs) 检查批次、入边、后续读取和滞留 |

统一验证完成后，运行以下命令查看每个方法的一行 JSON。

```sh
dotnet run --project plan/checks/GraphProbe -c Release --no-build -- plan/checks/GraphCases/GraphCases.csproj ImplicitCases.PendingStore ResumeCases.Window
dotnet run --project plan/checks/GraphProbe -c Release --no-build -- plan/checks/GraphCases/GraphCases.csproj --pair ResumeCases.Window ResumeCases.Growth
```

- `PendingStore` 的 `CalleeCleanups` 有 6 条根引用，`ResumeCleanups` 有 3 条。检查后者仍保留接收者、holder 和待返回值。过滤器内部的辅助调用仍保守保留暂停帧。
- `Window` 在默认模式合并旧实例。实验选项 `--pair` 单列 `#previous` 后，`#older` 成为候选。1000 轮合成记录的峰值从 1001 个对象降到 4 个。`Growth` 的静态链仍保留全部 1000 个对象。

## 3. 接手后的第一个实验

从 [ResumeCases.Window](plan/checks/GraphCases/ResumeCases.cs) 派生跳过分配、提前返回、分配后抛错三个变体。现有证明假定每轮分配一次且每次都完成清理。跳过分配时，轮次与分配次数会立即分离。

1. 在 [ModelCheck.cs](plan/checks/ModelCheck.cs) 记录 .NET 对照，核对上一次成功分配的对象身份、返回值、异常和清理次数。
2. 在 [ResumeChecks.cs](plan/checks/GraphProbe/ResumeChecks.cs) 检查正常与异常清理入口的根、边和候选。加入反例，令未分配的轮次也推进槽，确认检查能发现错误淘汰。
3. 在空间实验中按实际分配事件更新槽，逐批对照完整标识集合。在 [Resume.lean](plan/checks/Resume.lean) 明确新增前提，更新 [Verify.cs](plan/checks/Verify.cs) 的定理登记和验证记录。

**验收条件**为所有可达路径均保留后续要读取的对象，固定槽与完整记录逐批一致，无法证明时给出阻止释放的位置和原因。随后处理首轮逃逸、容器增删及多块过滤器。

## 4. 证据边界

Lean 证明依赖前端完整覆盖具体读取、根、强边和控制流。数组、集合、引用参数、异步和迭代器仍有缺口。合成实验按每对象 16 字节计，仅反映模型。G1 还需按[原生验收计划](plan/08-native-traces.md)验证实际地址复用、释放次数、长期滞留、行为等价及运行依赖中的 GC。
