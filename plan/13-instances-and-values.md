# 计划 13 · 无引用值域、构造器与实例成员语义

**结论**　面向 C# 15 全集的首轮语言扩展把仅包含标量或闭环无引用字段的值类型、自定义类构造器（含构造中途失败）、实例方法与属性访问器纳入对象图分析，同时严格排除含引用结构体（`Carrier`）与 `ref struct`。`SyntaxCases` 独立语法调查中可生成对象图的方法声明由 9 个增至 15 个，`GraphCases` 回归用例扩展至 116 个入口与 8 个预期拒绝。

## 1. 无引用值域与含引用结构体边界

[Analysis.cs](checks/GraphProbe/Analysis.cs) 的 `IsReferenceFree` 递归判定值表示是否不携带托管对象引用或内部 `ref` 字段：

- **纳入范围**：`void`、全部整数与浮点基元类型、`char`、`decimal`、`enum`、`where T : unmanaged` 类型参数，以及字段全部递归无引用且无 `ref` 字段的普通闭环 `struct` 与值元组（如 `InstanceCases.ScalarDomain` 中的 `Metric`、`Stamp`、`(long, uint)`、一元/二元纯标量运算与 `sizeof`）。
- **静态证明依据**：无引用值写入不会在堆图关系中引入任何强引用边，已有抽象覆盖关系在写入后自然保持。
- **拒绝边界**：结构体 `Carrier` 包含 `Node? Item` 字段且无源码显式传参构造模型；`IsReferenceFree(Carrier)` 返回 `false`，因此 `InstanceCases.RejectCarrier` 按预期拒绝并报告 `unknown caller value carrier`，避免将值内隐藏引用漏出根集合。

## 2. 构造器、属性与实例调用求值顺序

在 [InstanceCases.cs](checks/GraphCases/InstanceCases.cs) 与 [InstanceChecks.cs](checks/GraphProbe/InstanceChecks.cs) 验证五类核心实例语义：

| 用例 | 覆盖语义 | 观察与断言结果 |
|---|---|---|
| `ConstructAndRead` | 自定义构造器、默认结构体赋值、自动属性与自定义属性读写 | 构造分配的 `Parcel` 返回 `Payload` 后失去引用，正常出口将 `Parcel` 列为候选 |
| `ConstructorFault` | `new Parcel(payload, fail)` 构造中途抛出异常 | 成功路径替换 `current` 并返回新对象；失败路径在 `finally` 仍读到旧 `current.Payload`，但已提交的静态写入 `LastAttempt` 保留且失败的半成品 `Parcel` 实例进入候选 |
| `InstanceOrder` | `target!.Attach(ArgumentEffect(argThrows))` 求值顺序 | 严格按“保存接收者 → 求值实参 → 检查接收者非空 → 进入方法体”建模。实参抛错不触发空引用；实参正常而接收者为空时，`NullReferenceException` 出口仍保留实参已完成的 `Parcel.Observed` 静态写入 |
| `SuspendedReceiver` | 实参包含改写接收者变量及跨调用清理 | 接收者先保存在独立槽，`CalleeCleanups` 保留 4 条根；按恢复路径裁剪后 `ResumeCleanups` 降至 3 条（`pending return`、已保存旧接收者、实参槽，不再保留已死亡的新 `holder`）；正常退出释放两个 `Parcel` |
| `SameReceiverAndArgument` | `chosen.Overwrite(chosen)` 实例接收者与实参别名消解 | 扩展 [CallSummary.cs](checks/GraphProbe/CallSummary.cs) 的 `StableArguments` 与 `ThisKey` 绑定，证明 `this.Payload` 与 `other.Payload` 落在同一具体槽上，触发 `CallMode.Refined` 消除临时 `Node` 边，在 3 种分配模式下得到一致改进 |

对于无参 `object()` 基类隐式构造调用（`base()`），`Analysis` 与 `SummaryBuilder` 均将其建模为无额外副作用的接收者透传；对于跨帧生成的隐式合成参数符号，`Variable(ISymbol)` 在符号自身无源码声明引用时回退至其所属方法的位置锚点。

## 3. 语法调查覆盖与 Lean 证明

本次扩展将 [SyntaxCases](checks/SyntaxCases/Coverage.tsv) 中 88 个方法声明的可分析数从 **9 个提高到 15 个**，新增 `Expressions.Numbers`、`Expressions.Arithmetic`、`Functions.Init`、`Functions.Add`、`Variants.Choose(long)` 与跨 `netstandard2.0` 的 `ILegacy.Answer()`（全部导出 1 正常出口、0 异常出口），并更新了其余待支持入口（如带闭包捕获的 `Functions.Run`、`MemoryStream` 外部类型、`Counter.Read`）的精确阻塞位置。

在新建的 [Instance.lean](checks/Instance.lean) 中编写 6 条构造性、无公理依赖的定理：

| 定理 | 检查的性质 |
|---|---|
| `scalarWritePreserves` | 无引用值写入不产生对象引用，维持原有堆覆盖不变量 |
| `carrierStructUnsafe` | 把含引用的结构体误当作无引用值会漏掉活根并导致不安全删除 |
| `argFaultWins` | 实例调用中实参求值抛出异常时直接传播实参异常与状态 |
| `nullReceiverKeepsArgEffects` | 空接收者异常保留实参阶段已完成的堆写入，不回退到调用前状态 |
| `abortedInstanceCut` | 构造中途抛出且未逃逸的未完成实例可单独作为合法 `Cut` 释放 |
| `sameReceiverOverwrite` | 调用者将同一变量同时作为 `this` 与参数传入时，相邻同字段写回等价于末次覆写 |

上述 C# 行为对照、对象图回归（116 个用例、8 个预期拒绝、348 组有序摘要一致性对照、12 组实参/接收者别名优化）及全语法清单均已在 .NET SDK `11.0.100` 上通过；[Instance.lean](checks/Instance.lean) 已按无公理规范编写并通过声明核对，待在 Lean `4.8.0` 主机上完成内核检查。

```sh
dotnet build plan/checks/SyntaxCases -c Release -warnaserror --no-restore
dotnet build plan/checks/GraphProbe -c Release -warnaserror --no-restore
dotnet run --project plan/checks/GraphProbe -c Release --no-build -- plan/checks/GraphCases/GraphCases.csproj --check
dotnet run --project plan/checks/GraphProbe -c Release --no-build -- plan/checks/SyntaxCases/SyntaxCases.csproj --syntax
dotnet run --project plan/checks/GraphProbe -c Release --no-build -- plan/checks/GraphCases/GraphCases.csproj InstanceCases.ConstructorFault InstanceCases.InstanceOrder InstanceCases.SuspendedReceiver InstanceCases.SameReceiverAndArgument
```
