# SharpJs 交接 · M13 组合语义与编译覆盖

2026-12-25 完成 [GOAL v0.11](GOAL.md) §10.13 本地验收。[M13 验收报告](docs/M13-ILAST.md) 记录八项实现、复现步骤和适用边界。[96 个审查输入](docs/M13-AUDIT.tsv) 全部通过，原 21 个错误结果、28 个编译诊断、1 个导入失败均已修正。[逐节点见证](docs/M13-NODE-WITNESSES.tsv) 可定位实际生成的方法体。历史数据见 [M12](docs/M12-ILAST.md) 和 [M11](docs/M11-ILAST.md)。

## 生产路径

Compiler 直接引用 ICSharpCode.Decompiler 11.3.0.10298，CLI 经 Compiler 使用。SharpJs 用类型化栈槽和 CFG 验证 CIL、绑定、地址及值复制。ILSpy 生成并变换 ILFunction。普通与挂起方法共用 [ILAstTranslation](src/SharpJs.Compiler/Ir/Decompiler/ILAstTranslation.cs)，经结构化方法 IR 和 Acornima ESTree 输出 ES2022。生成模块无 ILSpy 运行时依赖。

| 关注点 | 实现与检查入口 |
|---|---|
| 分派 | [MethodDispatch](src/SharpJs.Compiler/Emit/MethodDispatch.cs) 统一非虚隐藏、虚槽、闭合接口、显式与默认实现。检查资源、委托和受约束调用的目标及空检查时机 |
| 上游恢复 | [生产管线](src/SharpJs.Compiler/Ir/Decompiler/ILAstPipeline.cs) 与 [高层变换](src/SharpJs.Compiler/Ir/Decompiler/HighLevelStatements.cs) 保留初始化器、命名实参、解构及复合写回的原始操作身份。矩阵见 [M9-NODES](docs/M9-NODES.md) |
| 语义 | [组合语料](tests/corpus/m11-semantics/) 对照可空值、模式、闭包、委托、异常、byref、装箱、泛型复制和异步接口。高层语料另测捕获环境和副作用顺序 |
| 挂起 | [恢复入口](src/SharpJs.Compiler/Ir/Decompiler/RecoveredBody.cs) 从 MoveNext 定位符号。合格的独立整数导出支持原生 async、同步与异步生成器。复杂 async 保留托管协议。无法保证迭代清理时诊断 |
| 目标层 | [ESTree 优化](src/SharpJs.Compiler/Emit/EstreeOptimizer.cs) 保留接收者、来源和外部资产。用 [完整源码预览](scripts/csharp/preview-readable.cs) 检查 golden，保留独立的双端行为验证 |
| 类型与运算 | [类型与内存场景](tests/corpus/m12-types/) 核对布尔、数组、泛型、元组、动态操作、表达式树转换、类型句柄和指针别名 |
| 集合与异步 | [集合实现](src/SharpJs.Runtime/RuntimeModule.Collections.cs) 保留更新和遍历语义。[异步场景](tests/corpus/async-m12/) 覆盖 WhenAll、取消、注册、异常及异步清理 |
| 链接 | [ModuleGraph.Links](src/SharpJs.Compiler/Emit/ModuleGraph.Links.cs) 核对具名导入、导出、别名与星号转发 |
| 初始化与组合 | [显式静态构造](src/SharpJs.Compiler/Emit/JsEmitter.TypeInitialization.cs) 按闭合类型处理首次访问、重入和失败缓存。[组合语料](tests/corpus/m13-composition/) 另查 byref、协变、排序、表达式树和 WhenAny |
| 门禁 | [语言矩阵](tests/conformance/language/README.md) 逐程序集核对 263 个样本。[映射测试](tests/SharpJs.Compiler.Tests/M13LanguageTests.cs) 增加 Source Map 与边界输入。[CI](.github/workflows/ci.yml) 合并测试访问记录与两轮结构报告 |

## 本地验收

- Release 零警告、零错误。M13 专项 265 项、全量 4055 项通过，零失败、零跳过。Compiler 行覆盖率 98.05%，分支覆盖率 95.75%。
- 111 个原始样本、96 个审查输入、56 个新增组合通过。普通与 Source Map 各 26 组、3152 步通过，包含模块图、声明及确定性检查。核对 94 个 JS 模块、92 份地图与 15 个 golden 文件。
- 2550 个方法体全部使用 ilspy-estree-v3。无栈槽声明、分派循环、保守重读或结构回退。两次结构报告逐字节一致。语料覆盖 90 种有效节点，专项测试另补 8 种。两类无效节点均有诊断反例。
- 35 个程序集、26242 个方法、314409 条指令及 378 个异常区域通过 ildasm 与 ILSpy 对照，零问题、零未核对。
- [大应用](tests/conformance/large-app/README.md) 和 [真实库](tests/conformance/real-library/README.md) 在 LibNode、外部 Node、JavaScriptCore 和 SpiderMonkey 均与 CoreCLR 一致。后者包括两个第三方程序集内的 7 个类型和 46 个方法。

## 验证边界

98 种有效节点均有实际方法见证。动态绑定、表达式树、内存布局与异步迭代仍受输入形状限制。JSON、字符串比较和第三方调用的范围见 [M13 报告](docs/M13-ILAST.md#适用边界)。Unix CoreCLR 无法执行托管变参调用，相关用例检查真实签名和 JS 结果。断点仅核对生成语句。本轮在 Linux x64 运行，未执行 NuGet 漏洞审计、Windows、macOS、ARM、musl 或远端 CI。
