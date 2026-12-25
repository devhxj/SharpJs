# SharpJs 交接 · M16 硬编码审计与规则归属

2026-12-25 完成 [GOAL v0.14](GOAL.md) §10.16 本地验收。[M16 规则清单](docs/M16-CONTRACTS.md) 记录原判断、归属、扩展入口、反例和验证边界。[M15 报告](docs/M15-COMPILER.md) 保留编译效率对比，[M14 报告](docs/M14-REFACTOR.md) 提供基础验收命令。早期证据见 [M13](docs/M13-ILAST.md)、[96 个审查输入](docs/M13-AUDIT.tsv) 和 [逐节点见证](docs/M13-NODE-WITNESSES.tsv)。

## 生产路径

Compiler 直接引用 ICSharpCode.Decompiler 11.3.0.10298，CLI 经 Compiler 使用。SharpJs 用类型化栈槽和 CFG 验证 CIL、绑定、地址及值复制。ILSpy 生成并变换 ILFunction。普通与挂起方法共用 [ILAstTranslation](src/SharpJs.Compiler/Ir/Decompiler/ILAstTranslation.cs)，经结构化方法 IR 和 Acornima ESTree 输出 ES2022。生成模块无 ILSpy 运行时依赖。

| 关注点 | 实现与检查入口 |
|---|---|
| 验证与交接 | [Verification](src/SharpJs.Compiler/Ir/Verification/) 验证 CIL 和汇合栈。[Binding](src/SharpJs.Compiler/Ir/Binding/) 按 IL 位置交接操作，保持求值顺序和结果身份 |
| 声明 | [RuntimeIntrinsic](src/SharpJs.Runtime/RuntimeIntrinsicAttribute.cs) 区分可达性绑定、框架调用和默认值工厂。[真实元数据回归](tests/SharpJs.Compiler.Tests/SharedSemanticsTests.cs) 检查签名与拒绝优先级 |
| 分派 | [MethodDispatch](src/SharpJs.Compiler/Dispatching/MethodDispatch.cs) 统一非虚隐藏、虚槽、闭合接口、显式与默认实现。检查资源、委托和受约束调用的目标及空检查时机 |
| 上游恢复 | [生产管线](src/SharpJs.Compiler/Ir/Decompiler/ILAstPipeline.cs) 与 [高层变换](src/SharpJs.Compiler/Ir/Decompiler/HighLevelStatements.cs) 保留初始化器、命名实参、解构及复合写回的原始操作身份。矩阵见 [M9-NODES](docs/M9-NODES.md) |
| 语义 | [组合语料](tests/corpus/m11-semantics/) 对照可空值、模式、闭包、委托、异常、byref、装箱、泛型复制和异步接口。高层语料另测捕获环境和副作用顺序 |
| 挂起 | [恢复入口](src/SharpJs.Compiler/Ir/Decompiler/RecoveredBody.cs) 从 MoveNext 定位符号。合格的独立整数导出支持原生 async、同步与异步生成器。复杂 async 保留托管协议。无法保证迭代清理时诊断 |
| 目标层 | [ESTree 优化](src/SharpJs.Compiler/Emit/Output/EstreeOptimizer.cs) 保留接收者、来源和外部资产。用 [完整源码预览](scripts/csharp/preview-readable.cs) 检查 golden，保留独立的双端行为验证 |
| 类型与运算 | [类型与内存场景](tests/corpus/m12-types/) 核对布尔、数组、泛型、元组、动态操作、表达式树转换、类型句柄和指针别名 |
| 集合与异步 | [集合实现](src/SharpJs.Runtime/RuntimeModule.Collections.cs) 保留更新和遍历语义。[异步场景](tests/corpus/async-m12/) 覆盖 WhenAll、取消、注册、异常及异步清理 |
| 链接 | [ModuleGraph.Links](src/SharpJs.Compiler/Emit/Modules/ModuleGraph.Links.cs) 核对具名导入、导出、别名与星号转发 |
| 初始化与组合 | [显式静态构造](src/SharpJs.Compiler/Emit/Types/JsEmitter.TypeInitialization.cs) 按闭合类型处理首次访问、重入和失败缓存。[组合语料](tests/corpus/m13-composition/) 另查 byref、协变、排序、表达式树和 WhenAny |
| 门禁 | [语言矩阵](tests/conformance/language/README.md) 逐程序集核对 287 个样本。[映射测试](tests/SharpJs.Compiler.Tests/M13LanguageTests.cs) 与独立驱动共用 [输入配置](tests/conformance/language/inputs.json)。[CI](.github/workflows/ci.yml) 合并测试访问记录与两轮结构报告 |

## M16 修改入口

- 新增运行时成员先核对 [规则清单](docs/M16-CONTRACTS.md#规则清单与扩展位置)。补参、模板特化、只读字段和查找结果策略在运行时实现旁声明。用 [契约测试](tests/SharpJs.Compiler.Tests/M16ContractTests.cs) 检查相近签名。
- 数值转换从 [NumericConversion](src/SharpJs.Compiler/Ir/NumericConversion.cs) 进入。类型形状从 [TypeShapeInfo](src/SharpJs.Compiler/Metadata/TypeShapeInfo.cs) 进入。显式接口及挂起协议从 [MethodDispatch](src/SharpJs.Compiler/Dispatching/MethodDispatch.Protocols.cs) 进入。
- [源码检查](scripts/csharp/audit-contracts.cs) 已加入 CI。语法检查之外仍需审查别名传递、相等判断和调用语义。新增项目遵循 [工具契约](scripts/csharp/ToolingContract.cs)。

## 相关修改入口

- 修改重载时，从 [声明与索引](src/SharpJs.Compiler/Bindings/BindingDeclarations.cs) 和运行时方法旁的完整签名入手。空引用与布尔实参由调用契约补齐，显式拒绝优先。新增绑定同时更新 [逐 API 场景](tests/corpus/extensions/case.txt)。
- 修改泛型分派时，用 [同一个泛型方法](tests/conformance/language/m15-dispatch/M15NumericInterface.cs) 对照原语和自定义实现。用户运算符必须进入闭包。修改实参或分支恢复时，核对 [副作用与整数结果](tests/conformance/language/m15-ast/)。
- 修改编译缓存时，先核对模块版本、读取器归属和释放时机。跨会话共享的核心库限于宿主映像。见 [解析测试](tests/SharpJs.Compiler.Tests/M15ResolutionTests.cs) 和 [并发确定性](tests/SharpJs.Compiler.Tests/SessionReuseTests.cs)。

## 本地验收

- 重建 Release 零警告、零错误。专项 76 项和全量 4113 项通过，零失败、零跳过。Compiler 行覆盖率 98.12%，分支覆盖率 95.53%，均超过 95% 门槛。与 M15 相比分别下降 0.20 和 0.63 个百分点。
- 扫描 337 个手写生产源码文件，直接片段匹配违规从 36 处降至 0 处。保留 4 处类型语法解析。9 个产物的公开及受保护声明、CLI 帮助与 M15 一致，332 份 WebIDL 离线再生成无差异。
- 287 个独立输入通过，其中 7 个为 [M16 契约样本](tests/conformance/language/m16-contracts/)。普通与 Source Map 各 26 组、3158 步通过，含模块图、声明和确定性。检查 94 个模块、92 份映射及 15 份 golden。
- 2601 个方法体均使用 ilspy-estree-v3。无栈槽声明和分派循环。两轮报告逐字节一致。语料覆盖 90 种有效节点，专项测试补齐 8 种。
- 35 个程序集、26274 个方法、314858 条指令及 380 个异常区域通过 ildasm 与 ILSpy 对照，零问题、零未核对。
- [大应用](tests/conformance/large-app/README.md) 和 [真实库](tests/conformance/real-library/README.md) 在 LibNode、外部 Node、JavaScriptCore 和 SpiderMonkey 均与 CoreCLR 一致。

## 验证边界

非泛型 WhenAll 的多个任务失败时，按输入顺序选出的异常可能与 CoreCLR 按完成顺序选出的异常不同。动态绑定、表达式树、内存布局与异步迭代仍受输入形状限制。JSON、字符串比较和第三方调用的范围见 [M13 报告](docs/M13-ILAST.md#适用边界)。Unix CoreCLR 无法执行托管变参调用，相关用例检查真实签名和 JS 结果。本轮未复测浏览器断点。本轮在 Linux x64 运行，未执行 NuGet 漏洞审计、Windows、macOS、ARM、musl 或远端 CI。
