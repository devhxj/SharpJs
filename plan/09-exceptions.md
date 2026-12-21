# 计划 09 · 异常区域、filter 与 `Error.cause`

**状态**　未开始 · 里程碑 M5 · 前置：[计划 08](08-value-types-and-instances.md)

**关键问题**　IL 的异常处理是带偏移的区域表，JS 是词法嵌套的 try/catch/finally。怎样把前者无歧义地结构化为后者，并保住内层异常链。

## 1. 依据与范围

GOAL [§6.5 异常](../GOAL.md)、[§6.8 偏差登记表](../GOAL.md)、D4（`Error.cause`）、§10.3、§5.3 提到的 `CilTryReentryLowerer` 一类 pass。

## 2. 要做的事

1. **区域→结构。** IL 异常区域转成结构化 try/catch/finally。
2. **结构化恢复 pass。** 嵌套与重叠区域不能直接映射，需要一个恢复 pass。先在语料上枚举区域形状，列出哪些形状现有算法处理不了。
3. **filter 子句。** JS 无对应物：catch 内前置谓词，不匹配则 rethrow。语义等价但栈轨迹不同，登记为偏差（§6.8）。
4. **`InnerException` → `Error.cause`。** ES2022 标准映射；stack 保真注记保留。
5. **异常对象类型映射。** 由绑定定义，与[计划 11](11-bindings.md)对齐。
6. **异常 fuzz。** 覆盖异常区域形状，进 `tests/fuzz/`。
7. **偏差登记。** §6.8 中与异常相关的行（filter rethrow 形态、blocking-over-async）在本里程碑结束前登记完整。

## 3. 验收

M5 原文：异常 fuzz 绿；偏差登记完整。

| 检查 | 通过条件 |
|---|---|
| 形状覆盖 | 语料中出现的每种区域形状都有差分用例 |
| cause 链 | 内层异常经 `catch` 包装后抛出，`cause` 指向内层异常，与 `InnerException` 对应 |
| filter | 接受、拒绝、filter 内抛出三种路径与 CoreCLR 一致 |

## 4. 第一步

在[语料](../tests/conformance/il-reader/README.md)的 `GraphCases.dll` 上枚举异常区域形状（单 catch、catch+finally、finally 内嵌 try、filter、`leave` 出嵌套），得到形状清单后再选结构化算法。

## 5. 风险与开放项

- blocking-over-async：JS 无法阻塞，诊断或登记（§6.8）。
- 栈轨迹与 CoreCLR 不同是已知偏差，只登记不追平。

## 6. 复现命令

待建立。
