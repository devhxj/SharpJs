# SharpJs 路线图

[GOAL](GOAL.md) 定义行为和架构边界。[交接记录](HANDOFF.md) 保存实际结果和未验证范围。这里根据证据选择下一步，并提供[复验命令](#复现与验证命令)。

## 当前推进

业务构建以 [SDK](docs/SDK.md) 为入口。[集成测试](tests/SharpJs.Compiler.Tests/SdkIntegrationTests.cs)覆盖直接导入、独立 NuGet 还原、增量构建、诊断、发布和清理。测试 CLI 检查发射结果，维护工具单独生成绑定骨架。

[2026-12-31 的发射复验](HANDOFF.md#语法与发射质量)覆盖 57 个模块、64 个类型、912 条成员声明、195 个导入操作、2 个内联操作和 27 个优化候选。成员签名与 CIL 操作共用声明方的导出，应用入口、直接调用的辅助模块和按需实现进入同一张最终模块图。下一步按具体 API 的行为和生成成本扩展覆盖。

**先处理会生成错误结果或导致崩溃的路径，再按真实调用的共同阻塞原因扩展覆盖。** [最初排查](HANDOFF.md#bcl-与枚举缺口排查2026-12-28)中的四个位运算栈溢出已通过[定向复验](HANDOFF.md#前端依赖与框架内建方法)。已检查[记录分派与数值文本](HANDOFF.md#记录分派与数值文本)以及[已知装箱接收者与值存储](HANDOFF.md#装箱分派与值存储)的 JS、依赖和执行结果。下表按复现结果和业务需求调整。

| 问题 | 优先验证的假设 | 如何判断取得进展 |
| --- | --- | --- |
| 带格式的整数与枚举插值 | `int.ToString("X")` 仍报 `SJS0009`。分别检查带格式的重载和插值处理器如何取得位宽、符号与枚举类型 | 对照负数、无符号边界、同值整数和命名枚举。检查无参调用的 JS 仍保持简单，不引入未使用的格式化依赖 |
| 框架值与任务 | [Guid](tests/conformance/language/bcl/GuidProbe.cs) 的装箱比较、不等运算和 [ValueTask 状态](tests/conformance/language/async-iterators/ValueTaskStates.cs) 已通过。扩展到自定义 `IValueTaskSource` 时要保留消费协议与令牌 | 对照完成、失败、取消、重复消费和回调顺序，检查未使用该协议的普通任务是否引入依赖 |
| Unicode 大写与 JSON 转义 | 分别定位托管算法和 JS 原语首次产生差异的位置 | 对照实际文本及邻近字符，保留大小写、转义和异常行为。不能通过修改比较器消除差异 |
| 位运算的剩余依赖 | `TrailingZeroCount` 仍受 `Bmi1` 和 `MemoryMarshal.GetReference` 阻断。分别核对指令集能力和 Span 地址、偏移、别名及生命周期 | 软件算法走通用管线。直接调用硬件指令、空 Span 和切片需分别验证。缺失的 VM 能力给出可定位诊断 |
| 编译器覆盖率 | [跨进程复验](HANDOFF.md#覆盖率采集复验)发现默认采集误计。按两端逐行报告优先检查调用、局部函数和高层语句恢复的边界 | 用可执行的正反例验证副作用、回退和诊断。CI 中每个平台的行、分支分别达到 95% |
| 更广的 BCL 覆盖 | 从业务语料和探针中挑选有代表性的调用，按首个真实失败位置归类。优先验证能否共享布局、闭合签名、分派或初始化规则 | 用多组相关 API 和反例验证同一个修复。记录新增可执行且行为一致的场景、剩余诊断和依赖成本 |
| 生成质量 | 用通用转换恢复语言结构，同时按重载选择更可读或更高效的白名单改写，包括已有托管实现的 API。按 [D6 验证](GOAL.md#d6-白名单优化验收) 取证 | 与 CoreCLR 一致，目标重载实际命中，且生成结构、总字节或实测性能有改善 |

**如何调整优先级。** 先尝试能区分两种解释的最小实验。例如改写前的 ILAst 已有偏差，应先检查共同的翻译阶段。若多个阻断源自同一层，优先改共享规则。发现现有限制没有反例支撑、错误被测试掩盖或有更低成本的通用办法时，及时说明证据、受影响范围和建议，把下一步改到真正的阻塞点。

**如何解读进度。** 单一调用形态的编译探针用来发现问题。成功发射、可执行、行为一致和未探测分开统计。直接自调用只是调查线索。不能从白名单行数、参考程序集方法总量或编译器覆盖率推算 BCL 支持率。

## 里程碑总览

下表保留各阶段完成时的工作和证据。数字随输入集、平台和版本变化。现行检查见 [GOAL §10](GOAL.md#10-验证体系)，阶段完成只覆盖当时的验收范围。

| 阶段 | 已验证的工作 | 历史证据 |
| --- | --- | --- |
| M0 | 元数据、IL reader、入口扫描和可达性 | 2026-12-21，5 个 DLL、596 个方法与 ildasm、ILSpy 对照无差异 |
| M1 | 单模块、跨模块字段写入和双端执行 | `Greetings` 与 `TwoModules` 共 12 步一致，核对模块图、声明与确定性 |
| M2 | 数值边界、值复制、别名、内部类和虚派发 | `numerics-and-objects` 45 步，另测边缘与随机输入 |
| M3 | 异常搜索、过滤、清理和重抛 | 异常语料、合成 `fault` 与 `Error.cause` 断言 |
| M4 | 异步、委托、闭合泛型和循环初始化 | 29 步专项差分，验证 `SJS0013` 与同步等待诊断 |
| M5 | BCL 适配、逐 API 差分和增量构建 | 2026-12-22 的 P0/P1 复验在 Windows x64 通过 106 项测试、7 组 249 步和 12 个 DLL 的双对照 |
| M6 | Acornima AST 和自举 ES 模块 | 15 个项目、821 个场景一致，行覆盖率 92.37%，分支 83.53% |
| M7 | 场景逐项纳入 xUnit 和覆盖率门禁 | 2026-12-23 复验通过 2,613 项，含 2,280 个场景，行 98.34%、分支 96.92%。另见[架构审查](docs/ARCHITECTURE-REVIEW.md) |
| M8 | 复用 ILSpy 恢复结构和可读 JS | [生产接入与同输入度量](docs/ILAST-INTEGRATION.md) |
| M9 | 统一 ILAst 转换，隔离验证栈槽 | [集中验证](docs/ILAST-INTEGRATION.md#8-m9-集中验证)、[节点](docs/M9-NODES.md)与[反例](docs/M9-CASES.md) |
| M10 | 高层节点、可空值、资源和局部函数 | [生产变换与语义验证](docs/M10-ILAST.md) |
| M11 | 方法分派和挂起翻译 | [完整源码与跨平台实测](docs/M11-ILAST.md) |
| M12 | 语言样本和有效节点 | [独立输入与节点见证](docs/M12-ILAST.md) |
| M13 | 组合语义和编译覆盖 | [独立输入与第三方程序集验收](docs/M13-ILAST.md) |
| M14 | 编译阶段与共享语义 | [分层及回归证据](docs/M14-REFACTOR.md) |
| M15 | 编译覆盖、生成质量与效率 | [固定输入性能对比](docs/M15-COMPILER.md) |
| M16 | 规则归属与硬编码审计 | [规则清单与审查边界](docs/M16-CONTRACTS.md) |
| 白名单五阶段 | 内部声明、混合派发、分析器与清单生成 | [编译器介入的成员](docs/WHITELIST-DESIGN.md#需要编译器介入的成员)、[各阶段验证](docs/WHITELIST-DESIGN.md#10-执行记录)及[状态机回调与内联数组](docs/JAZOR-ECMASCRIPT-REUSE.md#状态机回调与内联数组验证) |
| D6 与 D8 | 自举模块、基础声明和优化索引分离。调用与取址共用语义 | 2026-12-28 的[本地回归](HANDOFF.md#本轮验证)通过 4,448 项测试，优化与 Source Map 四种配置各 27 组、3,315 步。另有上文所述的独立排查缺口 |
| D8 前端审查 | ILSpy 恢复求值栈与控制流，带警告的树照常翻译。依赖发现和绑定共用可达块和成员解析 | 2026-12-28 的[前端复验与接口变更](HANDOFF.md#il-前端审查2026-12-28)记录 4,486 项测试、36 个 DLL 和四种配置的差分及产物对比 |
| D8 统一入口 | `scan` 查看编译前端的可达闭包，`emit` 在同一次编译中继续绑定和发射 | [入口、树的归属与验证](HANDOFF.md#统一编译前端) |
| D8 方法依赖 | 可达性和发射共享签名、动态站点、绑定与 ILSpy 恢复结果。硬件适配由内部自举模块声明 | [前端依赖与框架内建方法](HANDOFF.md#前端依赖与框架内建方法)记录 4,518 项回归、108 次闭包比较和四种配置各 3,330 步差分 |
| D6 与 D8 工程输入 | 工程提供实现程序集。ILSpy 与元数据解析共享输入，Web 原生投影、内部适配和白名单改写各自按声明生效 | [工程输入与调用点映射](HANDOFF.md#工程输入与调用点映射)记录 4,534 项回归、22 个框架重载和四种配置各 3,339 步差分 |
| D8 Web 原生映射 | 手写和 WebIDL 声明共用原生边界。`Realm` 在最外层确定作用域与名称根，按成员追踪实现 | [宿主作用域](HANDOFF.md#宿主作用域)记录声明与路径对照。[Web 原生映射与结构化记录](HANDOFF.md#web-原生映射与结构化记录)记录离线再生、枚举、联合转换与浏览器样例 |
| D8 接收者与表示 | ILSpy 的接收者来源由闭包和调用点共享。记录、数字与枚举按其实际表示生成表达式 | [记录分派与数值文本](HANDOFF.md#记录分派与数值文本)记录执行、产物结构、体积和限制 |
| D8 比较与挂起 | 闭合签名选择比较器和默认值，ILSpy 恢复的迭代器按原方法关联调用和源码位置 | [闭合比较与迭代器清理](HANDOFF.md#闭合比较与迭代器清理)包括装箱、冲突键、任务状态、取消令牌、生成结构和依赖成本 |

## 复现与验证命令

源码映射用法见 [README](README.md#源码调试)，普通输出和 Source Map 两种配置见 [差分运行器](tests/differential/README.md)。

从仓库根目录使用 Bash 运行。完整 CI 步骤见[工作流](.github/workflows/ci.yml)。本地可按改动选取相关检查，复验全部门禁时使用完整输入。`global.json` 以 .NET SDK `11.0.101` 为基线，按 `latestMinor` 选择 SDK，测试使用 `Microsoft.Testing.Platform`。先记录 `dotnet --info` 中实际选定的 SDK 和运行时。Microsoft `ildasm` 随验证项目按 RID 还原，可用 `--ildasm=<path>` 或 `ILDASM` 指定。常规差分使用进程内 `Microsoft.JavaScript.LibNode` 26.3.28（Node.js 26.15.0）。独立引擎复验另需本机 `node`，刷新 WebRef 依赖需 `pnpm`。

```bash
set -euo pipefail
dotnet --info
# 构建解决方案
dotnet build SharpJs.slnx -c Release

# 检查编译器源码契约边界（直接签名片段审计，CI 必跑）
dotnet run --file scripts/csharp/audit-contracts.cs -c Release

# 核对 WebIDL 枚举和必填字段，在 Node 中执行 Web 导出
dotnet run --file scripts/csharp/check-web.cs -c Release

# 对照当前共享框架的中性资源。更新清单后用 --write 重新生成并审阅变更
dotnet run --file scripts/csharp/sync-resources.cs -c Release -- --check

# 运行全量测试并记录访问的节点
mkdir -p artifacts
SHARPJS_VISITS="$PWD/artifacts/test-visits.json" dotnet test --solution SharpJs.slnx -c Release --no-build

# 统计语法用例和入口脚本。可追加 -- --baseline <提交> 对比同一份 C# 输入
dotnet run --file scripts/csharp/measure-syntax.cs -c Release

# 以同一份语料检查普通输出和 Source Map 输出
dotnet run --project tests/differential/Differential -c Release --no-build -- run --no-build --out artifacts/plain/coreclr
dotnet run --project tests/differential/Differential -c Release --no-build -- run --no-build --source-map --out artifacts/maps/coreclr

# 检查生成结构、ESTree 确定性及当前 ILSpy 的有效节点覆盖
dotnet run --file scripts/csharp/inspect-emission.cs -c Release -- artifacts/plain/sharpjs artifacts/maps/sharpjs
dotnet run --file scripts/csharp/measure-estree.cs -c Release > artifacts/first.jsonl
dotnet run --file scripts/csharp/measure-estree.cs -c Release > artifacts/second.jsonl
cmp artifacts/first.jsonl artifacts/second.jsonl
dotnet run --file scripts/csharp/check-ilast.cs -c Release -- artifacts/first.jsonl --tests artifacts/test-visits.json

# 运行清单中的独立 C# 语言样本对照 CoreCLR 与 LibNode
dotnet run --file scripts/csharp/check-language.cs -c Release -- --out artifacts/language

# 运行大应用与未修改第三方程序集双端对照（可选传 node=node 等参数给 check-engines.cs 做多引擎复验）
dotnet run --project tests/conformance/large-app/Compare -c Release --no-build -- run --no-build --rounds 3 --out artifacts/app
dotnet run --project tests/conformance/real-library/RealLibraryCompare -c Release --no-build -- run --no-build --rounds 3 --out artifacts/library

# 用独立 Node 对照
dotnet run --file scripts/csharp/check-engines.cs -c Release -- artifacts/app artifacts/library node=node

# 用动态插桩同时采集测试进程、构建进程和测试工具，分别检查行和分支的 95% 门槛
DOTNET_TieredCompilation=0 dotnet test --project tests/SharpJs.Compiler.Tests/SharpJs.Compiler.Tests.csproj \
  -c Release --no-build --parallel none \
  --coverage --coverage-settings tests/SharpJs.Compiler.Tests/coverage.settings.xml \
  --coverage-output-format cobertura --coverage-output coverage.cobertura.xml
dotnet run --file scripts/csharp/check-coverage.cs -- TestResults/coverage.cobertura.xml

# CIL 语料自检
dotnet run --project tests/conformance/il-reader/corpus/SyntaxCases -c Release --no-build

# ildasm 独立对照、原始字节回写和 ILSpy 结构检查。按 CI 从各 case.txt 读取程序集名
inputs=()
for manifest in tests/corpus/*/case.txt; do
  dir=$(dirname "$manifest")
  name=$(sed -n 's/^assembly: *//p' "$manifest" | tr -d '\r')
  inputs+=("$dir/bin/Release/net11.0/${name:-$(basename "$dir").dll}")
done
dotnet run --project tests/conformance/il-reader/IlReaderConformance -c Release --no-build -- \
  src/SharpJs.Web/bin/Release/net11.0/SharpJs.Web.dll \
  src/SharpJs.BCL/bin/Release/net11.0/SharpJs.BCL.dll \
  tests/conformance/il-reader/corpus/SyntaxCases/bin/Release/net11.0/SyntaxCases.dll \
  tests/conformance/il-reader/corpus/GraphCases/bin/Release/net11.0/GraphCases.dll \
  tests/conformance/il-reader/corpus/LegacyInterface/bin/Release/netstandard2.0/LegacyInterface.dll \
  tests/conformance/large-app/LargeApp/bin/Release/net11.0/LargeApp.dll \
  tests/conformance/real-library/RealLibrary/bin/Release/net11.0/RealLibrary.dll \
  tests/conformance/real-library/RealLibrary/bin/Release/net11.0/Fastenshtein.dll \
  "${inputs[@]}"
```

### 专项复查与工具示例

以下示例使用已构建的 Release 产物。WebIDL 采集器自测需要已安装的采集器依赖，离线再生成只使用仓库内的 inventory。

```bash
# 在独立目录预览完整 JS 样本
dotnet run --file scripts/csharp/preview-readable.cs -c Release -- artifacts/preview

# 运行 WebIDL 采集器自测
dotnet run --project src/SharpJs.WebIDL.Generator -c Release --no-build -- --test-collector

# 从已提交的 WebIDL inventory 离线再生成，比较独立目录
dotnet run --project src/SharpJs.WebIDL.Generator -c Release --no-build -- --from-inventory src/SharpJs.Web/webidl/webidl.inventory.json --out artifacts/webidl
diff -ru src/SharpJs.Web/webidl/generate artifacts/webidl/generate

# 编译器内部维护用的声明清单与骨架，省略 --include-inherited 时只列当前声明
dotnet run --project scripts/SharpJs.Manifest -c Release --no-build -- 'System.Collections.Generic.List`1' --include-inherited --out artifacts/manifest

# 本地 SDK 和示例。包只写入 artifacts/packages
dotnet pack src/SharpJs.Sdk -c Release -o artifacts/packages
dotnet pack src/SharpJs.Web -c Release -o artifacts/packages
dotnet build samples/Greetings -c Release
node samples/Greetings/demo.mjs
dotnet publish samples/Greetings -c Release --no-build

# 以下测试命令的 runtime 变量应指向对照程序所用的 CoreCLR 实现目录
# 复现 ES2022 模块、声明与实际引用的依赖
dotnet run --project tests/SharpJs.Cli -c Release --no-build -- emit tests/corpus/greetings/bin/Release/net11.0/Greetings.dll --ref "$runtime" --out out/greetings
dotnet run --project tests/SharpJs.Cli -c Release --no-build -- emit tests/corpus/two-modules/bin/Release/net11.0/TwoModules.dll --ref "$runtime" --out out/two-modules

# 查看编译前端的可达闭包。与 emit 使用同一组引用选项
dotnet run --project tests/SharpJs.Cli -c Release --no-build -- scan tests/corpus/m12-types/bin/Release/net11.0/m12-types.dll --ref "$runtime" --verbose --out artifacts/dynamic.txt
dotnet run --project tests/SharpJs.Cli -c Release --no-build -- scan tests/conformance/large-app/LargeApp/bin/Release/net11.0/LargeApp.dll --ref "$runtime" --verbose --out artifacts/app.txt
dotnet run --project tests/SharpJs.Cli -c Release --no-build -- scan tests/conformance/real-library/RealLibrary/bin/Release/net11.0/RealLibrary.dll --assets tests/conformance/real-library/RealLibrary/obj/project.assets.json --ref "$runtime" --verbose --out artifacts/library.txt
```
