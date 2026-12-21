# 计划 05 · 纵切片一：单模块

**状态**　未开始 · 里程碑 M1 · 前置：[01](01-metadata-and-il-reader.md)、[03](03-ir-and-control-flow.md)、[04](04-marshalling-and-dts.md)

**关键问题**　从一个 DLL 到一对 `.js` + `.d.ts` 的最短端到端路径能否跑通，并与 CoreCLR 对齐。

## 1. 依据与范围

GOAL [§12 里程碑 M1](../GOAL.md)、[附录 A](../GOAL.md)、§10.1、§10.6、§10.9。本计划不引入新机制，只把前序计划串成管线 [1]→[9]。

## 2. 要做的事

1. **输入。** 附录 A 的 `Greetings` 类编译成 DLL。
2. **两条降级形态都要覆盖。** 同一句 `$"Hello, {name}"`，Roslyn 可能发射 `String.Concat`，也可能发射 `DefaultInterpolatedStringHandler`（§6.7）。语料里两种各放一条，不得只挑简单的。
3. **发射。** ES2022 ESM，确定性排序；`runtime.mjs` 只放本切片用到的 shim（如 `String_Concat2`）。
4. **`.d.ts`。** 由[计划 04](04-marshalling-and-dts.md)的编组表渲染。
5. **三道检查。** Node 执行 ESM 后与 CoreCLR 差分；重跑逐字节一致；`.d.ts` 一致性断言。

## 3. 验收

M1 原文：Node 输出与 CoreCLR 差分绿；确定性重跑一致；`.d.ts` 一致性绿。

| 检查 | 通过条件 |
|---|---|
| 差分 | `Create("World")` 在 Node 与 CoreCLR 返回相同字符串 |
| 确定性 | 连续两次编译的 `.js`、`.d.ts`、`runtime.mjs` 逐字节相同 |
| `.d.ts` | `export function Create(name: string): string;` 与导出面一致 |

## 4. 第一步

在[计划 03](03-ir-and-control-flow.md)能转储 `Create` 的 IR 之后，手写一份目标 `greetings.js` 作为发射器的对照，再让发射器逼近它。

## 5. 风险与开放项

- 属性导出（O6 命名）不在本切片，MVP 方法优先（§4.2）。
- MSBuild task 的接线在[计划 12](12-sdk-integration.md)；本切片可先以命令行读 DLL。

## 6. 复现命令

待建立。
