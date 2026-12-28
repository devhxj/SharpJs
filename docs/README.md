# SharpJs 文档索引

## 推进当前工作

| 要解决的问题 | 入口 |
| --- | --- |
| 目标行为、公开契约、架构边界和验收依据是什么 | [GOAL](../GOAL.md) |
| 先排查什么，如何复验 | [ROADMAP](../ROADMAP.md#当前推进) 和[复验命令](../ROADMAP.md#复现与验证命令) |
| 已做过哪些实验，哪些问题仍能复现 | [HANDOFF](../HANDOFF.md)，含 BCL 与 Web 枚举排查、工具链和已知限制 |
| ILSpy 负责什么，哪些检查仍依赖原始指令 | [IL 读取与验证](CIL-FIRST.md#il-读取与验证)，含带警告的栈合并示例 |
| 通用翻译、必要适配和可选优化如何取舍 | [CIL 与 ILAst](CIL-FIRST.md)，含[框架方法的现有检查](CIL-FIRST.md#框架-il-的当前边界)和[验收矩阵](CIL-FIRST.md#验收矩阵) |
| 自举实现、导出名和模块路径由谁提供 | [内部声明与生成索引](WHITELIST-DESIGN.md#声明索引与消费) |
| 如何同步宿主投影，怎样生成内部骨架 | [Jazor 迁移对照](JAZOR-ECMASCRIPT-REUSE.md)，含[原生声明的归属](JAZOR-ECMASCRIPT-REUSE.md#原生声明的归属)和[枚举投影](JAZOR-ECMASCRIPT-REUSE.md#枚举投影) |
| 如何在仓库内工作 | [AGENTS.md](../AGENTS.md) |

## 里程碑报告与回归依据（M8–M16）

报告保留当时的场景、命令、平台和测量数据。复查旧结果需使用对应输入，当前开发以 GOAL 的行为约定和实际测试为依据。新增反例可以推动调整实现和优先级。

| 文档 | 主题 |
| --- | --- |
| [M16-CONTRACTS.md](M16-CONTRACTS.md) | M16 硬编码审计、16 组共享规则归属、扩展位置与 CI 检查边界 |
| [M15-COMPILER.md](M15-COMPILER.md) | M15 编译覆盖、生成质量、编译会话复用与固定输入性能对比 |
| [M14-REFACTOR.md](M14-REFACTOR.md) | M14 编译阶段分层、共享元数据/绑定契约与验收证据 |
| [M13-ILAST.md](M13-ILAST.md) | M13 组合语义、263 个独立输入、显式类型初始化与第三方库验收 |
| [M12-ILAST.md](M12-ILAST.md) | M12 111 个独立语言样本与 98 种有效 ILAst 节点实测 |
| [M11-ILAST.md](M11-ILAST.md) | M11 统一方法分派、挂起翻译、ESTree 优化与大应用跨平台实测 |
| [M10-ILAST.md](M10-ILAST.md) | M10 高层 ILAst 变换、可空值、资源释放与局部函数验收 |
| [ILAST-INTEGRATION.md](ILAST-INTEGRATION.md) | M8–M9 ILSpy ILAst 生产接入、集中验证与同输入度量 |
| [ILSPY-ALGORITHM-REVIEW.md](ILSPY-ALGORITHM-REVIEW.md) | M8–M9 ILSpy 算法审查与 145 项机制策略（被 `ILAstNodeMatrixTests` 解析） |
| [M9-NODES.md](M9-NODES.md) | 100 种 ILAst 节点处理矩阵（被 `ILAstNodeMatrixTests` 解析） |
| [M9-CASES.md](M9-CASES.md) | M9 15 类行为反例与验证矩阵 |

> 注意：[M9-NODES.md](M9-NODES.md) 与 [ILSPY-ALGORITHM-REVIEW.md](ILSPY-ALGORITHM-REVIEW.md) 中的节点表与机制编号会被 [`ILAstNodeMatrixTests.cs`](../tests/SharpJs.Compiler.Tests/ILAstNodeMatrixTests.cs) 直接解析校验，修改时需与测试保持一致。

## 早期架构审查与数据表

| 文件 | 说明 |
| --- | --- |
| [ARCHITECTURE-REVIEW.md](ARCHITECTURE-REVIEW.md) | M7 后早期架构审查、Jazor 比对、Chrome 断点验证与基准 |
| [M13-AUDIT.tsv](M13-AUDIT.tsv) | M13 96 个独立审查输入的逐项结果 |
| [M13-NODE-WITNESSES.tsv](M13-NODE-WITNESSES.tsv) | M13 98 种有效 ILAst 节点的逐节点见证 |
| [M12-NODE-WITNESSES.tsv](M12-NODE-WITNESSES.tsv) | M12 98 种有效 ILAst 节点的逐节点见证 |
| [Jazor-LICENSE.txt](Jazor-LICENSE.txt) | 参考项目 Jazor 的 MIT 许可文本 |
