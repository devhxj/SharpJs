# SharpJs 测试

[运行命令](../docs/ROADMAP.md#复现与验证命令) · [验证要求](../docs/GOAL.md#10-验证体系) · [CI](../.github/workflows/ci.yml)

## 从问题找到测试

| 要检查什么 | 测试入口 |
| --- | --- |
| 编辑器能否提前发现错误 | [Roslyn 分析器](SharpJs.Analyzer.Tests/) |
| 编译器如何处理某条规则 | [编译器测试](SharpJs.Compiler.Tests/)，按下表选目录 |
| 一段 C# 会生成什么 JavaScript | [翻译测试](SharpJs.Compiler.Tests/Translation/)中的表达式、方法、分派、模块和[语法用例](SharpJs.Compiler.Tests/Translation/Syntax/) |
| 同一程序在 CoreCLR 和 Node.js 上的结果是否一致 | [完整项目](corpus/) → [差分运行器](differential/README.md) → [按场景运行](SharpJs.Compiler.Tests/Differential/ScenarioTests.cs) |
| 能否处理独立样本和真实项目 | [IL 读取](conformance/il-reader/README.md) · [语言样本](conformance/language/README.md) · [大型应用](conformance/large-app/README.md) · [第三方库](conformance/real-library/README.md) |

## 编译器测试

| 关注点 | 目录 |
| --- | --- |
| 解析程序集和签名，追踪依赖与调用目标 | [Metadata](SharpJs.Compiler.Tests/Metadata/) · [Analysis](SharpJs.Compiler.Tests/Analysis/) |
| 还原方法结构，检查节点和变换 | [ILAst](SharpJs.Compiler.Tests/ILAst/) · [控制流](SharpJs.Compiler.Tests/ILAst/ControlFlow/) · [结构恢复](SharpJs.Compiler.Tests/ILAst/Recovery/) · [改写](SharpJs.Compiler.Tests/ILAst/Transforms/) |
| 基础类库绑定、白名单优化和宿主映射 | [Bindings](SharpJs.Compiler.Tests/Bindings/) · [Interop](SharpJs.Compiler.Tests/Interop/) |
| 类型、引用身份和内存访问 | [Semantics](SharpJs.Compiler.Tests/Semantics/) |
| 模块依赖、导出、产物和源码映射 | [Modules](SharpJs.Compiler.Tests/Modules/) · [Emit](SharpJs.Compiler.Tests/Emit/) |
| 项目构建、增量发布和 SDK | [Integration](SharpJs.Compiler.Tests/Integration/) |
| 对照运行结果与语言样本 | [Differential](SharpJs.Compiler.Tests/Differential/) |

跨项目复用的[测试工具](Infrastructure/)统一提供运行环境和业务引用。仅编译器测试使用的[辅助代码](SharpJs.Compiler.Tests/Infrastructure/)负责准备输入、运行工具和比对输出。业务样本只引用 `SharpJs.Web`，内部绑定由 [ProducerFixture](SharpJs.Compiler.Tests/Infrastructure/ProducerFixture.cs) 单独编译。
