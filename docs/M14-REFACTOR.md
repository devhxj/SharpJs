# M14 编译阶段与共享语义

2026-12-25 在 Linux x64 上完成 [GOAL §10.14](../GOAL.md#1014-m14-编译阶段与共享语义) 本地验收。对照基线为 `17a3f1e`，使用 .NET SDK 11.0.100、ICSharpCode.Decompiler 11.3.0.10298、LibNode 26.3.28 和 ildasm 11.0.1。M13 的组合输入和已知边界见 [M13](M13-ILAST.md)。

## 修改规则时从哪里开始

| 修改内容 | 负责组件 | 需要保持的约定 |
|---|---|---|
| 类型身份和表示 | [TypeFacts](../src/SharpJs.Compiler/Metadata/TypeFacts.cs)、[PrimitiveSignature](../src/SharpJs.Compiler/Metadata/TypeNameFormatter.cs)、[PrimitiveStorage](../src/SharpJs.Compiler/Ir/Verification/PrimitiveStorage.cs) | 先区分定义与闭合实例。数组存储、宽度、读写转换和声明使用同一原语分类。结构体的字段复制还取决于宿主与运行时投影 |
| 分派与可达性 | [MethodDispatch](../src/SharpJs.Compiler/Dispatching/MethodDispatch.cs)、[Reachability](../src/SharpJs.Compiler/Reachability/) | 普通调用、接口槽、委托与可达性分析共用目标解析。基类遍历按程序集和定义识别环，沿途替换泛型实参 |
| 调用与控制流验证 | [IrBuilder](../src/SharpJs.Compiler/Ir/IrBuilder.cs)、[Verification](../src/SharpJs.Compiler/Ir/Verification/) | 按指令验证栈、地址、类型与汇合。识别协议前保留接收者，验证失败后禁止以已弹出的栈重试 |
| 验证结果交接 | [BoundMethod](../src/SharpJs.Compiler/Ir/Binding/BoundMethod.cs) | 以原始 IL 位置关联操作。同一位置展开的操作按实例和求值顺序区分。重写后的表达式引用已求得的结果 |
| ILSpy 结构恢复 | [变换计划](../src/SharpJs.Compiler/Ir/Decompiler/ILSpyTransformPlan.cs)、[方法管线](../src/SharpJs.Compiler/Ir/StructuredMethodPipeline.cs) | 直接复用 ILSpy 的 ILReader、ILFunction 和上游 IL 变换。依赖发现与翻译共用方法树。保守重试需要新树，两次均失败则报告诊断 |
| 方法语义和目标 AST | [ILAst](../src/SharpJs.Compiler/Ir/ILAst/)、[EmissionSession](../src/SharpJs.Compiler/Emit/EmissionSession.cs) | Model、Analysis、Recovery、Transforms 分开维护结构化方法。Emit 分模块、导入、类型、方法、表达式和输出处理 ESTree、声明与映射 |
| 模块与工具 | [Artifacts](../src/SharpJs.Compiler/Artifacts/)、[CLI](../src/SharpJs.Cli/)、[NodeHost](../src/SharpJs.NodeHost/) | 文件发布、增量清理和缓存共用输出路径规则。命令解析与执行分开，宿主负责进程内 JS 环境和资源释放 |
| 外部协议 | [ContractNames](../src/SharpJs.Compiler/Bindings/ContractNames.cs)、[WebIDL 生成器](../src/SharpJs.WebIDL.Generator/)、[Web](../src/SharpJs.Web/) | 分析器与编译器共享契约名和诊断标识。生成文件从 inventory 重建，投影和绑定注释在源声明维护 |

`IrBuilder.cs` 从 2185 行缩至 93 行，`JsEmitter.cs` 从 1436 行缩至 69 行。这两个数字只描述入口文件。实现分布在各自负责的组件中。注释重点说明生命周期、求值次数、地址写回、异常传播、捕获和挂起协议。代码评审准则见 [AGENTS.md](../AGENTS.md)。

## 框架调用如何选取实现

[RuntimeIntrinsicAttribute](../src/SharpJs.Runtime/RuntimeIntrinsicAttribute.cs) 在实现附近声明调用签名。[BindingDeclarations](../src/SharpJs.Compiler/Bindings/BindingDeclarations.cs) 读取元数据，[WhiteListWriter](../src/SharpJs.Bindings.Generator/WhiteListWriter.cs) 生成索引。新增直接映射时检查以下三种情况。

1. 需要在可达性分析时截断的公开绑定使用 `Binds`，按既有规则提供逐 API 差分证据。`BindingTable.Default` 仍为空。
2. 已有框架 CIL 调用的直接操作使用 `CilCall`。共 115 条，其中 24 条 `RawStack` 操作在分派后处理句柄、地址等原始栈表示。其余调用通过绑定调用路径处理实参、值复制与返回值。闭合签名上的显式绑定和拒绝优先。该索引不新增可达性截断项。
3. 涉及上下文的操作在 [调用验证](../src/SharpJs.Compiler/Ir/Verification/IrBuilder.Calls.cs) 及相应协议文件中处理。例如 `call .ctor` 写回地址，基类构造器不能替换对象引用。`IDisposable.Dispose` 只有在接收者提供证据时才补查框架操作。游标、受约束调用和排序默认参数仍需额外判断。

开放签名保留声明类型元数、类型参数 `!0` 和方法参数 `!!0`。例如字典的键和值即使都闭合为 int，也能按原始签名区分。声明与 CLR 元数据逐条比对可发现拼写和重载错误。该检查只证明成员身份，运行结果另由差分验证。

## 验收结果

| 要求 | 实测证据 |
|---|---|
| 构建与公开接口 | 全新 Release 零警告、零错误。对比 9 个产物的 Roslyn 可见声明快照，差异 0。离线重建 332 份 WebIDL，生成目录逐文件一致 |
| 测试与覆盖率 | 专项 33 项通过。全量 4070 项通过，失败 0，跳过 0，含 Compiler 4056 和 Analyzer 14。Compiler 行 98.30%，分支 96.17% |
| 共享规则 | [SharedSemanticsTests](../tests/SharpJs.Compiler.Tests/SharedSemanticsTests.cs) 中的 `IntrinsicDeclarationsMatchFrameworkMetadataBeforeSubstitution`、`ExplicitRefusalWinsOverRuntimeIntrinsic`、`ArrayLayoutAndDeclarationAgree` 分别核对真实签名、两条拒绝路径和表示一致性 |
| 分派和栈槽隔离 | [DeepInheritancePreservesHiddenSlotsAndClosedInterfaceImplementation](../tests/SharpJs.Compiler.Tests/MethodDispatchTests.cs) 执行 70 层继承输入。[BindingProofsRemainSlotSensitiveAtTheVerificationBoundary](../tests/SharpJs.Compiler.Tests/VerifiedSemanticsTests.cs) 检查错误槽位反例 |
| 输入与输出 | 263 个独立语言输入通过。普通与 Source Map 各 26 组、3152 步，CoreCLR 与 JS、模块图、类型声明、逐字节确定性均通过。完整源码预览与仓库的 15 个 golden 逐字节一致 |
| 结构恢复 | 2553 个方法体均为 `ilspy-estree-v3`，无保守重读和结构回退。两次结构报告字节一致。语料访问 90/98 种有效节点，合并测试后为 98/98。[节点矩阵](M9-NODES.md) 检查 100 种节点和 145 项机制。检查 94 个模块与 92 份映射，栈槽声明与分派循环均为 0 |
| IL 双对照 | SyntaxCases 自检通过。35 个程序集、26246 个方法、314275 条指令、378 个异常区域，ildasm 与 ILSpy 均为零问题，未核对 0 |
| 跨引擎 | 大应用和真实库在 LibNode、Node、JavaScriptCore 和 SpiderMonkey 均与 CoreCLR 一致。真实库输入包含 7 个第三方类型、46 个第三方方法 |

## 复现

在仓库根目录运行。覆盖率单独执行，避免两个进程同时使用同一测试项目。IL 双对照使用 [CI 工作流](../.github/workflows/ci.yml) 中从 SyntaxCases 自检到 IlReaderConformance 的整段输入清单，`ILDASM` 指向本机的可执行文件。

```sh
set -euo pipefail
W="$PWD/out/refactor"
mkdir -p "$W"
dotnet build SharpJs.slnx -c Release --no-incremental -p:NuGetAudit=false
dotnet test --project tests/SharpJs.Compiler.Tests/SharpJs.Compiler.Tests.csproj -c Release --no-build --filter-class SharpJs.Compiler.Tests.SharedSemanticsTests --filter-class SharpJs.Compiler.Tests.VerifiedSemanticsTests --filter-class SharpJs.Compiler.Tests.MethodDispatchTests --filter-class SharpJs.Compiler.Tests.ILAstNodeMatrixTests
SHARPJS_VISITS="$W"/test-visits.json dotnet test --solution SharpJs.slnx -c Release --no-build
DOTNET_TieredCompilation=0 dotnet test --project tests/SharpJs.Compiler.Tests/SharpJs.Compiler.Tests.csproj -c Release --no-build --parallel none --coverage --coverage-settings tests/SharpJs.Compiler.Tests/coverage.settings.xml --coverage-output-format cobertura --coverage-output "$W"/coverage.cobertura.xml
dotnet run --file scripts/csharp/check-coverage.cs -p:NuGetAudit=false -- "$W"/coverage.cobertura.xml
dotnet run --file scripts/csharp/check-language.cs -c Release -p:NuGetAudit=false -- --out "$W"/language
dotnet run --project tests/differential/Differential -c Release --no-build -- run --no-build --out "$W"/plain/coreclr
dotnet run --project tests/differential/Differential -c Release --no-build -- run --no-build --source-map --out "$W"/maps/coreclr
dotnet run --file scripts/csharp/inspect-emission.cs -c Release -p:NuGetAudit=false -- "$W"/plain/sharpjs "$W"/maps/sharpjs
dotnet run --file scripts/csharp/measure-estree.cs -c Release -p:NuGetAudit=false  > "$W"/first.jsonl
dotnet run --file scripts/csharp/measure-estree.cs -c Release -p:NuGetAudit=false  > "$W"/second.jsonl
cmp "$W"/first.jsonl "$W"/second.jsonl
dotnet run --file scripts/csharp/check-ilast.cs -c Release -p:NuGetAudit=false -- "$W"/first.jsonl --tests "$W"/test-visits.json
dotnet run --file scripts/csharp/preview-readable.cs -c Release -p:NuGetAudit=false -- "$W"/golden
dotnet run --project src/SharpJs.WebIDL.Generator -c Release --no-build -- --from-inventory src/SharpJs.Web/webidl/webidl.inventory.json --out "$W"/webidl
diff -qr src/SharpJs.Web/webidl/generate "$W"/webidl/generate
dotnet run --project tests/conformance/large-app/Compare -c Release --no-build -- run --no-build --rounds 3 --out "$W"/app
dotnet run --project tests/conformance/real-library/RealLibraryCompare -c Release --no-build -- run --no-build --rounds 3 --out "$W"/library
```

外部引擎复用上述两个项目的输出。设置 `E` 为本机引擎所在的 usr 目录，Node 从 PATH 获取。

```sh
LD_LIBRARY_PATH="$E/lib/x86_64-linux-gnu" dotnet run --file scripts/csharp/check-engines.cs -c Release -p:NuGetAudit=false -- "$W"/app "$W"/library node=node jsc=$E/bin/jsc js=$E/lib/x86_64-linux-gnu/mozjs-140/js140
```

## 边界与差异

- 同版重跑验证字节确定性。另与本机 M13 留存的普通语料目录比对，差异仅涉及 `runtime.mjs`。自举运行时复用了辅助函数，94 个模块总计从 1262624 字节变为 1256044 字节。用户模块和声明未变。
- API 快照和额外 golden 目录比对为一次性本地检查。API 对比用 Roslyn 遍历基线及当前 Release 程序集的公开、受保护和受保护内部声明，比较成员类型、签名、参数和可空性等显示信息。预览按项目、源文件和文件名对齐 golden。持续回归由仓库测试和 CI 负责。
- 保留 CLR、ECMA-335、JS 与 WebIDL 必要的协议常量，以及确实依赖上下文的特例。动态调用、布局、异步迭代和第三方库仍受 [M13 适用边界](M13-ILAST.md#适用边界) 限制。未运行 NuGet 漏洞审计、远端 CI 或 Windows、macOS、ARM、musl 验证。
