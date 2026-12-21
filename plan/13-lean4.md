# 计划 13 · Lean 4 形式化路线

**状态**　未开始 · 贯穿；L0 可随 M0 启动 · 无前置计划

**关键问题**　哪些性质值得且能够被 Lean 内核检查证明，怎样与差分测试互补而不是重复。

## 1. 依据与范围

GOAL [§11 Lean 4 形式化路线](../GOAL.md)、[§1.2](../GOAL.md)（形式化友好）、D9（产物 = 证明对象）、D3。GOAL 标注 L0 的 CIL 语义模型**与 Disguiser 共用**。

## 2. 阶段

| 阶段 | 对象 | 配合的计划 |
|---|---|---|
| L0 | ECMA-335 子集栈机 small-step 语义 | [01](01-metadata-and-il-reader.md)、[03](03-ir-and-control-flow.md) |
| L1 | 每 opcode 翻译引理；数值语义先行（i32/i64/f32 与 JS 语义对齐定理） | [07](07-numeric-semantics.md) |
| L2 | 编组契约往返正确性；`.d.ts` 渲染为纯契约投影，按构造一致 | [04](04-marshalling-and-dts.md) |
| L3 | 模块代数：import 图同构、setter 降级保持观测等价 | [06](06-module-algebra.md) |

D3 全称规则在规范中即一句话，零额外证明义务。

## 3. 规则

- 每份证明记录假设、覆盖的编译器阶段和复现步骤。
- 被接受的证明须通过内核检查，不得含 `sorry`，不得以目标定理作公理；`#print axioms` 报告须无公理依赖。
- 证明只覆盖它声明的阶段。引理成立不等于编译器实现正确，后者由[计划 00](00-verification-baseline.md)的差分负责。
- 验证入口在缺无公理报告时失败；编译产物只放临时目录。

## 4. 验收

| 阶段 | 通过条件 |
|---|---|
| L0 | 纵切片一用到的指令子集（`ldstr`、`ldarg`、`call`、`ret`）有 small-step 语义，且能表达栈类型校验规则 |
| L1 | 至少 i32 的 `add`/`mul`/`div` 与 i64 的 shift 各有一条对齐定理，与[计划 07](07-numeric-semantics.md)的定向向量对应 |
| L2 | 编组表中已确认的每一行都有往返定理 |
| L3 | import 图同构的陈述与[计划 06](06-module-algebra.md)的断言一致 |

## 5. 第一步

L0：在 Lean 中定义栈机状态（类型化栈槽、局部变量、pc）与 small-step 关系，范围先限于 `Create(string)` 的四条指令。启动前安装 Lean 并钉版；本机 `lean` 当前不在 `PATH`。

## 6. 复现命令

待建立。
