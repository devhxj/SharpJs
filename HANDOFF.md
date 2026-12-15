# Disguiser 工作交接

**2026-12-15 · `master` · [GOAL v0.10](GOAL.md) · [计划 00–13](plan/README.md)**

当前交付物是面向 **C# 15 全集**的前期验证环境、扩展对象图分析原型、稀疏与异常循环空间检查以及局部数学证明。已完成跳过分配、提前返回、分配后抛错与循环内恢复实验（[计划 12](plan/12-sparse-loops.md)），并扩展了无引用值域、自定义构造器与实例成员语义（[计划 13](plan/13-instances-and-values.md)）。**下一步优先验证首轮逃逸与含引用结构体展开、数组/可变集合元素边以及 `ref` 内部指针与虚方法分派。** 原生后端尚未生成，G1 仍待验收。

## 1. 从干净工作区复现

历史基线环境为 Linux x64、.NET SDK `11.0.100`、Roslyn `5.12.0`、Lean `4.8.0`。本轮在 Windows x64 + .NET SDK `11.0.100` 上已实测通过全部 C#、Roslyn 与合成轨迹检查；Lean `4.8.0` 证明文件（共 66 条定理）已更新完毕并待在装有 Lean 的验证机运行。首次构建需要还原 NuGet 包。可将 `LEAN` 设为 Lean 可执行文件的路径，或把 `lean` 加入 `PATH`。在仓库根目录运行以下命令。

```sh
dotnet run --file plan/checks/Verify.cs -c Release
dotnet run --file plan/checks/ModelCheck.cs -c Debug
```

第一条命令包含 Release 行为对照、对象图回归、语法检查与全部 Lean 定理校验；成功时最后一行应为 `Preflight PASS: 66 axiom-free theorems. Native execution and GC audit pending.`。第二条用于核对 Debug 行为。未安装 Lean 时可先分别运行 `SyntaxCases`、`GraphProbe --syntax`、`GraphProbe --check`、`ModelCheck.cs` 与 `TraceCheck.cs`，具体单步命令见[验证记录](plan/02-validation.md)。

| 交接时的检查 | 基线及范围 |
|---|---|
| [C# 15 语法与绑定](plan/07-csharp15.md) | 576 个语法种类已分类，其中 552 个在编译成功的语法树中出现。944 个子节点属性含 904 个正向观察和 40 个负例，另核对 189 项非预览特性 |
| [对象图回归](plan/checks/GraphProbe/Checks.cs) | 116 个入口、8 个预期拒绝。三种分配模式下，348 组有序摘要与展开结果相同，12 组实现接收者/实参别名消解优化 |
| [独立语法样例调查](plan/checks/SyntaxCases/Coverage.tsv) | 88 个方法声明中 15 个能生成图，73 个有待补齐拒绝诊断（覆盖稀疏值域、自定义构造与实例属性后较基线增加 6 个）。该组与图回归分开统计 |
| [.NET 行为与图穷举](plan/checks/ModelCheck.cs) | 自环与别名样例重复 10000 次均返回 42，另检查静态逃逸、闭包、`ref`、`finally`、稀疏/提前退出/抛错循环及实例成员行为。四节点图穷举 16777216 个三元组 |
| [证明与空间实验](plan/12-sparse-loops.md) | 54 条既有定理无公理通过，[Resume.lean](plan/checks/Resume.lean) 新增 6 条、[Instance.lean](plan/checks/Instance.lean) 新增 6 条共 66 条定理待 Lean `4.8.0` 主机复验。108 组合成记录中 36 组适用固定槽，逐批核对一致 |

## 2. 关键设计与代码入口

只接受 C# 源程序，逐步逼近 C# 15 全集，复用 SDK、MSBuild、NuGet 和 Roslyn。允许多个可写别名，优先采用编译期静态整批释放，静态无法给出固定释放点的结构再转入确定性非 GC 运行时兜底。依据[根可达性模型](plan/00-memory-model.md)，只有候选批次没有根直接引用、也没有来自批次外的强入边时，才能整批删除。

| 要回答的问题 | 从哪里查 |
|---|---|
| 某条引用边为何存在 | [Analysis.cs](plan/checks/GraphProbe/Analysis.cs) 区分无引用值域并求值实例/构造器，[Heap.cs](plan/checks/GraphProbe/Heap.cs) 处理强弱更新和分配重命名，[CallSummary.cs](plan/checks/GraphProbe/CallSummary.cs) 重放调用与实参/`this` 相等效果 |
| 清理入口为何保留某个引用 | [ControlFlow.cs](plan/checks/GraphProbe/ControlFlow.cs) 和 [ExceptionSearch.cs](plan/checks/GraphProbe/ExceptionSearch.cs) 区分搜索与展开，[Liveness.cs](plan/checks/GraphProbe/Liveness.cs) 沿恢复路径反向传播读取 |
| 候选如何对应具体实例 | [SpaceChecks.cs](plan/checks/GraphProbe/SpaceChecks.cs) 对比按实际分配事件更新的固定槽与完整分配记录，[TraceVerifier.cs](plan/checks/TraceVerifier.cs) 检查批次、入边、后续读取和滞留 |
| 实例语义与反例核对 | [InstanceCases.cs](plan/checks/GraphCases/InstanceCases.cs) 与 [InstanceChecks.cs](plan/checks/GraphProbe/InstanceChecks.cs) 检验无引用结构体、构造中途失败、实例调用求值顺序与接收者别名 |

统一验证完成后，运行以下命令查看新实验的 JSON 输出。

```sh
dotnet run --project plan/checks/GraphProbe -c Release --no-build -- plan/checks/GraphCases/GraphCases.csproj --pair ResumeCases.SparseWindow ResumeCases.FaultWindow ResumeCases.RecoverWindow
dotnet run --project plan/checks/GraphProbe -c Release --no-build -- plan/checks/GraphCases/GraphCases.csproj InstanceCases.ConstructorFault InstanceCases.InstanceOrder InstanceCases.SuspendedReceiver InstanceCases.SameReceiverAndArgument
```

- `SparseWindow` 与 `EarlyWindow` 仅在分配提交时旋转双槽，1000 轮峰值控制在 4 个对象（64 字节）；`FaultWindow` 在抛错轮次改用 `Abort` 释放新分配的未提交对象及已过期槽，峰值 5 个对象（80 字节）；`RecoverWindow` 因循环内恢复路径保留旧实例而拒绝固定槽调度。
- `InstanceCases` 把 `IsReferenceFree` 无引用结构体、自定义构造器、属性读写、实例求值顺序（先实参后空接收者检查）及 `this` 与实参别名覆盖纳入静态图，将 `SyntaxCases` 可分析方法由 9/88 推进到 15/88。

## 3. 接手后的下一步实验

围绕 **C# 15 全集**推进下一阶段三个核心语义缺口：

1. **首轮逃逸与含引用结构体**：处理循环首轮逃逸的独立类（如 `KeepFirst`）以及展开 `Carrier` 等含引用结构体的局部、参数与字段边（不再作为整体 `unknown caller value` 拒绝），核对值传递赋值时结构体各引用字段的独立强/弱更新。
2. **数组与可变集合建模**：为数组创建、索引器读写与静态无法定界的集合建立位置投影与确定性非 GC 容量/元素清理契约，结合 `TraceVerifier` 验证重复增删清空时的空间上界。
3. **`ref` 内部指针与虚/接口多态分派**：把活跃 `ref` 字段指针的宿主保留约束以及封闭/多态虚调用（含 `override` 与接口显式实现）并集摘要接入 `GraphProbe`，并补充对应的 Lean 证明与 C# 对照样例。

**验收条件**为所有新增路径在 Release/Debug `ModelCheck`、扩展后的 `GraphProbe --check`、88 个 `SyntaxCases` 声明覆盖调查与无公理 Lean 内核检查中逐项对齐，并同步给出无法静态定界时的确定性运行时过渡边界。

## 4. 证据边界

当前 54 条旧定理已在 Lean `4.8.0` 主机通过无公理检查，[Resume.lean](plan/checks/Resume.lean) 与 [Instance.lean](plan/checks/Instance.lean) 新增的 12 条定理已完成构造性源码编写与 `#print axioms` 登记但尚未在本机调用 Lean 执行检查。前端对数组、可变集合、含引用结构体、`ref` 参数、多态虚分派、异步、迭代器与多块过滤器仍有缺口。合成空间实验按每对象 16 字节计，真实原生产物与 G1 依赖审计仍待按[原生验收计划](plan/08-native-traces.md)完成。
