# 计划索引

[GOAL.md](../GOAL.md)（v0.3，2026-12-21）规定在 Jazor 现有 SDK 与特性契约不变的前提下新增一条 **CIL→JavaScript 后端**：读取实现程序集的 CIL 元数据与 IL 方法体，以 `[ECMAScriptModule]` 静态类为模块单元做封闭世界编译，产出 ES2022 ES Module 与伴随 `.d.ts`。本目录把方案拆成 14 份计划，按里程碑 M0–M7+ 排序。**全部计划尚未开始，仓库中没有新目标的源码或测试。** 此前 GOAL v0.10（C# 对象图与编译期释放）的文档与实验已废弃，只保留在提交 `e5f5845` 的历史中；其中可复用的 C# 15 语法语料留在 [`tests/conformance/il-reader/corpus/`](../tests/conformance/il-reader/README.md)。

接手时先读[工作交接](../HANDOFF.md)。设计依据一律引用 GOAL 的章节与编号：决策 D1–D9、开放项 O1–O10、里程碑 M0–M7+、Lean 阶段 L0–L3。

## 计划与里程碑

| 计划 | 关键问题 | 里程碑 | 依据 |
|---|---|---|---|
| [00 验证基线与三方差分骨架](00-verification-baseline.md) | 怎样让每个阶段都有可比对的 oracle | 贯穿 | §10、§12 |
| [01 元数据层与 IL reader](01-metadata-and-il-reader.md) | 不依赖 Cecil 能否逐条还原 ILSpy/ildasm 的指令流 | M0 | §5.2、D8、O2 |
| [02 根扫描、可达性与单态化](02-roots-reachability.md) | 哪些代码进产物，未映射 API 在哪一步失败 | M0（单态化验收在 M6） | §5.4、D7 |
| [03 类型化栈 IR 与控制流降级](03-ir-and-control-flow.md) | 扁平 IL 怎样变成可发射的 SSA | M1 | §5.3 |
| [04 编组契约与 `.d.ts`](04-marshalling-and-dts.md) | 边界上每个类型怎样往返 | M1 | §4.3、§4.4、D5、D9、O3 |
| [05 纵切片一：单模块](05-slice-one.md) | DLL→`.js`+`.d.ts` 的最短路径能否跑通 | M1 | §12、附录 A |
| [06 模块代数与纵切片二](06-module-algebra.md) | C# 跨模块引用图能否同构于 import 图 | M2 | §7、§5.5、附录 B |
| [07 数值语义](07-numeric-semantics.md) | 每条数值指令是否逐条对齐 ECMA-335 | M3 | §6.1、L1 |
| [08 值类型、内部实例类型与属性](08-value-types-and-instances.md) | 副本语义与内部引用类型怎样保真 | M4 | §6.2、§5.5、O3、O6 |
| [09 异常区域与 filter](09-exceptions.md) | 区域式异常处理怎样结构化 | M5 | §6.5、§6.8 |
| [10 async、委托、泛型与 TLA×循环](10-async-delegates-generics.md) | 状态机能否用 Promise 保真，初始化怎样不死锁 | M6 | §6.6、§6.4、§7.7、O5、O8 |
| [11 绑定治理与活表](11-bindings.md) | 哪些 API 由绑定放宽，保真怎样被挣得 | M7、M7+ | §8、D6、O9、O10 |
| [12 SDK 集成与确定性发射](12-sdk-integration.md) | `dotnet build` 之后怎样透明落盘并可增量 | 贯穿，M1 起接线 | §9、§10.9 |
| [13 Lean 4 形式化路线](13-lean4.md) | 哪些性质值得且能被内核检查 | 贯穿 | §11、L0–L3 |

里程碑验收以 GOAL §12 为准：M1+M2 构成后端最小完备核。

## 开放项

以下各项由 GOAL §13 登记。关闭前，相关计划只能按"推荐"或"提案"推进，不得写成已定。

| 开放项 | 内容 | 影响 |
|---|---|---|
| O1 | Jazor 导入侧现有特性语法（从 Jazor 源码补全 §7.5，不另发明） | 06、11 |
| O2 | 元数据层终选（推荐 S.R.M；Cecil 为 MVP 备选） | 01，阻塞 M0 起点 |
| O3 | char/struct/数组边界默认值 | 04、08 |
| O4 | 项目代号/包名 | 12 |
| O5 | 精确 cctor 时序进 M3 还是长期登记 | 07、10 |
| O6 | 属性导出命名约定 | 06、08 |
| O7 | default export 约定 | 06 |
| O8 | 目标 TFM 基线（net10.0）与 runtime-async IL 支持时点 | 00、10 |
| O9 | 反射可达类型枚举策略 | 11 |
| O10 | dynamic 支持范围 | 11 |

## 两条硬规则

GOAL 结尾要求以下两条进 CI 断言。它们分别落在[计划 10](10-async-delegates-generics.md)（`tests/conformance/tla-cycle/`）与[计划 11](11-bindings.md)（`tests/bindings/`）。

1. 带 TLA 的模块出现在循环依赖中，必须得到编译期诊断，不得产出死锁产物。
2. 绑定的每一行放宽都必须有逐 API 差分用例；没有差分证据的 API 不进活表。

## 执行顺序

1. 关闭 **O2** 与 **O8**。元数据层选型和 TFM 基线决定 M0 的起点与验证骨架的钉版。
2. 搭[计划 00](00-verification-baseline.md)：`tests/` 目录、CoreCLR 参考腿、确定性重跑检查。
3. **M0**：[计划 01](01-metadata-and-il-reader.md)的 IL reader 对照 → [计划 02](02-roots-reachability.md)的根扫描。
4. **M1**：[计划 03](03-ir-and-control-flow.md) → [计划 04](04-marshalling-and-dts.md) → [计划 05](05-slice-one.md) 纵切片一；[计划 12](12-sdk-integration.md)接上最小 MSBuild task。
5. **M2**：[计划 06](06-module-algebra.md)纵切片二。
6. **M3–M6**：[07](07-numeric-semantics.md) → [08](08-value-types-and-instances.md) → [09](09-exceptions.md) → [10](10-async-delegates-generics.md)。
7. **M7 / M7+**：[计划 11](11-bindings.md)的绑定逐 API 差分；[计划 12](12-sdk-integration.md)补齐增量与四类诊断。
8. [计划 13](13-lean4.md)与里程碑并行：L0 随 M0–M1，L1 随 M3，L2 随 M1/M4，L3 随 M2。

## 记录规则

每次实验附输入版本、工具链、命令、结果、已知限制和未运行项。原型落地时，在同一份计划里登记前置条件与确切的构建、运行、验证命令。未执行的检查写"未运行"。
