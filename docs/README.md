# SharpJs 文档索引

顶层核心文档：

- [GOAL.md](../GOAL.md)：方案规范（v0.14），定义契约、编译器架构、语义、诊断码与验收标准。
- [ROADMAP.md](../ROADMAP.md)：M0–M16 里程碑总览、历史验收快照与复现验证命令。
- [HANDOFF.md](../HANDOFF.md)：当前工作交接、生产路径入口、M16 本地验收摘要与已知边界。
- [AGENTS.md](../AGENTS.md)：仓库架构原则、注释约定、本地构建命令与脚本规范。

## 当前架构与契约参考

| 文档 | 主题 |
| --- | --- |
| [WHITELIST-DESIGN.md](WHITELIST-DESIGN.md) | **已拍板 · 执行中**：白名单与 `[Jazor]` 特性收敛、瘦身 `[RuntimeIntrinsic]`、BCL 接口模块与分析器门禁设计；§9.1 记录执行中已解决的问题，§10 为逐阶段执行记录、未完成项与覆盖率门禁的现状 |
| [M16-CONTRACTS.md](M16-CONTRACTS.md) | M16 硬编码审计、16 组共享规则归属、扩展位置与 CI 检查边界 |
| [M15-COMPILER.md](M15-COMPILER.md) | M15 编译覆盖、生成质量、编译会话复用与固定输入性能对比 |
| [M14-REFACTOR.md](M14-REFACTOR.md) | M14 编译阶段分层、共享元数据/绑定契约与完整验收命令 |
| [JAZOR-ECMASCRIPT-REUSE.md](JAZOR-ECMASCRIPT-REUSE.md) | Jazor ES2022 宿主投影、WebIDL 与 BCL 绑定同步与迁移记录 |

## ILAst 接入与里程碑验收记录（M8–M13）

| 文档 | 主题 |
| --- | --- |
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
