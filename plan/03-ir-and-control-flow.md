# 计划 03 · 类型化栈 IR 与控制流降级

**状态**　未开始 · 里程碑 M1 · 前置：[计划 01](01-metadata-and-il-reader.md)

**关键问题**　怎样把扁平的 IL 指令流变成强类型、可发射的 SSA，使每个变换都能被差分测试兜底。

## 1. 依据与范围

GOAL [§5.3 IR 设计](../GOAL.md)、管线第 [4][5] 层。pass 划分参考 NetWasm 的 `CilSwitchLowerer`、`CilLeaveChainer`、`CilTryReentryLowerer`。异常区域的结构化算法在[计划 09](09-exceptions.md)，本计划只留出 pass 位置。

## 2. 要做的事

1. **类型化栈 IR。** 每条 IL 指令带栈类型，按 ECMA-335 III.1.5 取 int32、int64、native int、float64、`&`、`O` 六种。先做栈类型推导，再做合并点校验；校验失败即诊断，不猜类型。
2. **栈→SSA。** 虚拟栈在基本块内摊平为局部变量，合并点用 phi 或块参数。GOAL 明确此层是"AI 辅助生成样板 + 差分验证兜底的主要工作面"：生成后必须经[计划 00](00-verification-baseline.md)的差分，不能凭代码审查放行。
3. **显式 CFG。** `switch` 降级、`leave` 链接、异常区域入口与出口的边。
4. **降级 pass 顺序**（管线 [5]）：值类型拷贝（[计划 08](08-value-types-and-instances.md)）、cctor、异常区域（[计划 09](09-exceptions.md)）、跨模块 setter（[计划 06](06-module-algebra.md)）、async 状态机（[计划 10](10-async-delegates-generics.md)）。本计划定义 pass 接口与调度，各 pass 由对应计划实现。
5. **IR 文本转储。** 块号、临时变量编号按稳定规则生成，转储结果可进测试断言。

## 3. 验收

| 检查 | 通过条件 |
|---|---|
| 栈类型校验 | 语料库全部方法体通过（先跑[语料](../tests/conformance/il-reader/README.md)的三个 DLL），无类型冲突 |
| IR 转储 | 两次生成逐字节相同 |
| 可发射 | `Greetings.Create` 的 IR 经[计划 05](05-slice-one.md)发射后与 CoreCLR 差分一致 |

## 4. 第一步

定义 IR 数据模型与文本转储格式，解码附录 A 的 `Create(string)` 方法体。它只有 `ldstr`、`ldarg.0`、`call`、`ret` 四条指令。

## 5. 风险与开放项

- 不可验证 IL 在硬拒绝列表（§8.3）；栈类型校验是发现它的第一道关口。
- 内部 IR 保持强类型，类型只用于 codegen 正确性，不发射进产物（D9）。

## 6. 复现命令

待建立。
