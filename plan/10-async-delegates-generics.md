# 计划 10 · async 阶段一、委托、泛型单态化与 TLA×循环

**状态**　未开始 · 里程碑 M6 · 前置：[计划 09](09-exceptions.md)

**关键问题**　Roslyn 生成的 async 状态机怎样用 Promise 保真执行；模块初始化什么时候可以用 top-level await 而不死锁。

## 1. 依据与范围

GOAL [§6.6 async](../GOAL.md)、[§6.4 调用与委托](../GOAL.md)、[§6.3 静态字段与 cctor 时序](../GOAL.md)、[§7.7 TLA×循环](../GOAL.md)、[§5.5](../GOAL.md) TLA 行、§10.7、O5、O8、D7。

## 2. 要做的事

1. **async 阶段一（正确性）。** 字面编译 Roslyn 状态机，用 Promise 实现 `AsyncTaskMethodBuilder` 运行时；边界自然表现为原生 Promise。阶段二才做状态机模式识别，还原为原生 `async/await`。
2. **委托。** `callvirt` 发射 null 检查（`NullReferenceException` 等价物）；静态与密封目标免虚派发。`ldftn` 加 delegate ctor：静态目标为函数引用，实例目标为绑定闭包。多播委托后期。
3. **泛型单态化验收。** 机制在[计划 02](02-roots-reachability.md)已建，这里以差分用例验收。
4. **TLA×循环分析与诊断**（§7.7 硬规则）。发射前做模块初始化顺序分析：检测到"TLA 模块 ∈ 循环"即编译期诊断。输入用例与断言进 `tests/conformance/tla-cycle/`，要求产出诊断而非死锁产物。
5. **cctor 时序。** MVP 采用 eager 顶层初始化（≈ `beforefieldinit` 宽松语义）。精确时序需每访问点 lazy guard，登记为偏差；是否补齐由 O5 决定。cctor 默认同步，TLA 只用于无环异步初始化链。

## 3. 验收

M6 原文：Promise 边界差分绿；TLA×循环分析+诊断测试绿。

| 检查 | 通过条件 |
|---|---|
| Promise 边界 | `async Task<string>` 方法在 Node 返回的 Promise 结果与 CoreCLR `await` 结果相同 |
| 委托 | 静态与实例目标的委托调用结果一致；空接收者得到对应异常 |
| TLA×循环 | 两个互相引用、其中一方含异步初始化绑定（TLA）的模块，得到编译期诊断，不产出可执行产物 |

## 4. 第一步

编译最简单的 `async Task<string>` 方法，转储 Roslyn 发射的状态机类型（`MoveNext`、字段、builder），据此定运行时 shim 的面。

## 5. 风险与开放项

- **O5** 精确 cctor 时序的归属；**O8** .NET 11 runtime-async IL（无状态机）为后期项，支持时点随 TFM 基线确定。
- 风险表"TLA×循环死锁"：发射前分析加诊断，不得静默产出。

## 6. 复现命令

待建立。
