# SharpJs

参阅 [文档索引](docs/README.md)，或直达 [M16 硬编码审计与规则归属](docs/M16-CONTRACTS.md)、[M15 编译覆盖、生成质量与效率](docs/M15-COMPILER.md)、[M14 编译阶段与共享语义](docs/M14-REFACTOR.md)、[M9 结构恢复设计](docs/ILSPY-ALGORITHM-REVIEW.md)、[Jazor 绑定迁移](docs/JAZOR-ECMASCRIPT-REUSE.md) 与 [工作交接](HANDOFF.md)。

**SharpJs** 是一个独立的 **CIL→JavaScript 编译器**（模块契约参考 [Jazor](https://github.com/devhxj/Jazor)）。`dotnet build` 产出实现程序集后，SharpJs 直接读取 CIL 元数据与 IL 方法体，以 `[ESModule]` 标记的静态类为模块单元做封闭世界编译，产出 **ES2022 ES Module（`.js`）与伴随类型声明（`.d.ts`）**。设计规范见 [GOAL.md](GOAL.md)（v0.14），里程碑与验收见 [ROADMAP.md](ROADMAP.md)。

本仓库此前围绕 C# 对象图与编译期内存释放的研究已废弃，只保留了其中一套 C# 15 语法语料，现用作 IL reader 对照的输入。

## 目标

1. 从实现程序集（DLL）编译出语义正确、可经 CoreCLR vs Node 二方差分验证的 ES2022 模块。
2. 模块单元是 `[ESModule("path.js")]` 静态类，导出面由 C# 可见性决定。
3. 封闭世界：只有可达代码进产物；泛型单态化。
4. SDK 体验：`dotnet build` 后按特性路径落盘，支持增量构建。
5. 确定性输出：同输入逐字节同输出。
6. 产物 `.js` + 伴随 `.d.ts`：JS 消费者零构建直接 import，TS 消费者获得完整类型。

## 非目标

- 运行时加载程序集、`Reflection.Emit`。
- 共享内存语义的托管线程；blocking-over-async。
- 不可验证 IL 与超出支持模式的裸指针。
- 桌面 .NET 全量兼容。未映射且 IL 不可编译的 API 响亮失败。

支持已验证的动态调用和可恢复的表达式树转换、算术与闭包。完整 DLR、任意表达式树执行、成员级反射与 Lean 4 形式化证明在当前范围外。详见 [GOAL.md](GOAL.md) §2。

## 核心设计决策

| 编号 | 决策 |
|---|---|
| D1 | 类即模块：入口是静态类加 `[ESModule("path.js")]` |
| D2 | 拒绝 `[JSExport]`/`[JSImport]` 作为契约 |
| D3 | 词汇表外的特性一律惰性，失败必须响亮 |
| D4 | 输出标准 ES2022 ESM |
| D5 | 编组契约自主，correctness-first（如 `long` 默认 BigInt） |
| D6 | 绑定机制是边界扩展点 |
| D7 | 封闭世界加泛型单态化 |
| D8 | 使用 `System.Reflection.Metadata` 与自写 reader 验证输入，复用 ILSpy 恢复结构，由 SharpJs 直接将 ILAst 转换到 ESTree |
| D9 | 产物是 `.js` + `.d.ts`，不是 TS |

## 里程碑

| 里程碑 | 状态 | 内容 |
|---|---|---|
| M0 | 已完成 | S.R.M 元数据层 + IL reader + 根扫描 + 可达性闭包 |
| M1 | 已完成 | 类型化栈槽 IR → `.js`/`.d.ts`；打通 `Greetings` 与 `TwoModules` |
| M2 | 已完成 | 数值全量 + `struct` 全量 clone/`byref` + 最小 RTA + 内部类 + 属性导出 |
| M3 | 已完成 | 原生 `try/catch/finally`、`rethrow`、`leave` 和 `Error.cause`。可恢复的同步调用链支持跨模块过滤。`fault` 仅在异常退出时执行 |
| M4 | 已完成 | `async` 状态机 + 委托 + 泛型单态化 + TLA×循环诊断（`SJS0013`） |
| M5 | 已完成 | 从宿主、绑定和运行时声明生成白名单，逐 API 核验差分证据，拒绝未支持的调用，支持 MSBuild 增量任务。参见 [Jazor 迁移进度](docs/JAZOR-ECMASCRIPT-REUSE.md) |
| M6 | 已完成 | Acornima AST 发射、C# 自举运行时模块、821 个差分场景、行和分支覆盖率各 70% 的门禁 |
| M7 | 已完成 | 2280 个差分场景逐项纳入 xUnit，行和分支覆盖率门槛均提高到 95% |
| M8 | 已完成 | 从 ILSpy 的 `ILFunction` 生成 ES2022 表达式、局部变量和控制流 |
| M9 | 已完成 | 统一异常与状态机翻译，移除旧结构器，验证 [节点策略](docs/M9-NODES.md) 和 [反例](docs/M9-CASES.md) |
| M10 | 已完成 | 扩展高层运算、可空值、资源释放、局部函数与原生挂起协议。两种模式各 2893 个场景通过 |
| M11 | 已完成 | 统一方法分派和挂起翻译，恢复初始化器，优化 ESTree。3607 项测试通过，两种差分模式各 2998 个场景一致 |
| M12 | 已完成 | 111 个独立语言样本通过。全语料与专项测试合计实际转换 98 种有效 ILAst 节点，另两种无效节点报告诊断 |
| M13 | 已完成 | 263 个独立输入通过，含 96 个审查样本。普通和 Source Map 两轮各 26 组、3152 步一致 |
| M14 | 已完成 | 按阶段拆分验证、ILSpy 变换与 ESTree 发射，统一类型、分派与框架调用声明 |
| M15 | 已完成 | 280 个独立输入通过。两种差分模式各通过 3158 步。固定 M14 输入对比编译耗时和分配量 |
| M16 | 已完成 | 共享重载、类型和协议规则。287 个独立输入通过。CI 检查直接使用签名片段的判断 |

各阶段的验收条件、实测范围与复现命令见 [路线图](ROADMAP.md)。

## 示例

```csharp
using SharpJs.Web;

[ESModule("features/greetings.js")]
public static class Greetings
{
    public static string Create(string name) => $"Hello, {name}";
}
```

编译产物 `features/greetings.js` 与伴随 `features/greetings.d.ts`：

```js
import { _ed4005d0c4e10889 } from "../bindings.mjs";

export function Create(name) {
  return _ed4005d0c4e10889("Hello, ", name);
}
```

```ts
export function Create(name: string): string;
```

更多见 [GOAL.md](GOAL.md) 附录 A、B。

## 公开特性与源码参照测试

业务代码通过 `[ESModule]` 声明输出模块，通过 `[ESName]` 指定成员名称，通过 `[ESInline]` 给 `extern` 成员指定单个 JS 表达式。引用另一个托管模块时直接调用其 C# 方法，编译器负责导入、别名和依赖裁剪。

同名重载可以分别用 `[ESName]` 指定不同的导出名。属性上的 `[ESName("snapshot")]` 会生成 `get_snapshot` 和 `set_snapshot`，单独在 setter 上标注 `[ESName("restore")]` 只会将写入函数改名为 `restore`。与具体类型无关的公开泛型方法共享一个 JS 导出，声明文件保留泛型参数。

原运行时项目及命名空间已改为 `SharpJs.Runtime`。旧的 `ESImport` 声明需要移除，例如绑定项目直接调用 `RuntimeModule.CreateQuery`。当前没有公开的任意第三方 ESM 包导入特性。开发独立绑定项目时，将 `manifest` 输出的 `BindingContract.cs` 与所选脚手架一起编译，通过 `--binding` 注册 DLL。

[源码参照测试](tests/SharpJs.Compiler.Tests/Translation/ModuleTests.cs)在同一个用例中并排展示 C# 输入和预期 JS。可单独运行整个参照测试目录。

```sh
dotnet test --project tests/SharpJs.Compiler.Tests -c Release --filter-namespace SharpJs.Compiler.Tests.Translation
```

## 源码调试

在 Release 构建后运行以下命令，或在使用 `SharpJs.targets` 的项目中设置 `<SharpJsSourceMap>true</SharpJsSourceMap>`。编译 API 提供 `SharpJsCompiler.Compile(set, sourceMap: true)`。

```sh
dotnet run --project src/SharpJs.Cli -c Release --no-build -- emit \
  tests/corpus/greetings/bin/Release/net11.0/Greetings.dll \
  --out artifacts/greetings --framework --source-map --incremental
```

默认关闭。编译器读取匹配的外置或嵌入式 Portable PDB，为有可见序列点的模块生成 Source Map v3 文件，例如 `features/greetings.js.map`。映射包含 PDB 记录的路径，可能暴露本机目录。发布前请检查路径。映射不嵌入 C# 正文。

可选的 [Chrome 断点验证](docs/ARCHITECTURE-REVIEW.md#源码调试和控制流) 通过调试协议核对 C# 位置、暂停位置、参数和返回值。常规构建与测试无需安装浏览器。

## 仓库结构

```
SharpJs/
├── SharpJs.slnx           # 解决方案（46 个项目：Compiler / Verification / Corpus）
├── global.json              # 钉定 .NET SDK 11.0.100
├── GOAL.md                  # 方案文档 v0.14（O1–O8 全部关闭，七项边界契约已定）
├── ROADMAP.md               # 精简路线图（M0–M16、验收与复现命令）
├── HANDOFF.md               # 工作交接：当前状态、进展与下一步
├── AGENTS.md                # 仓库指南
├── docs/                    # 架构设计、M8–M16 里程碑验收报告、节点矩阵与 TSV 见证（索引见 docs/README.md）
├── scripts/csharp/          # C# 单文件验证、契约审计、覆盖率门槛、性能度量与 Jazor 同步脚本
├── src/
│   ├── Directory.Build.props # 编译器共用属性（net11.0 / C# 15 / TreatWarningsAsErrors）
│   ├── SharpJs.Analyzer/  # 独立 netstandard2.0 Roslyn IDE 预诊断分析器（SJS0001–SJS0003 / SJS0007–SJS0009 / SJS0014–SJS0015）
│   ├── SharpJs.NodeHost/  # 进程内 Microsoft LibNode 26 宿主库（零本机 node 依赖；Windows 宿主项目需设 CETCompat=false）
│   ├── SharpJs.Web/       # ES2022 宿主投影、WebIDL 绑定及三个公开特性
│   ├── SharpJs.Runtime/ # 以 C# 实现的辅助函数，按需编译到 runtime.mjs
│   ├── SharpJs.WebIDL.Generator/ # WebIDL inventory 采集与 [ESHost]/[ESInline]/[ESName] 生成器（sharpjs-webidl）
│   ├── SharpJs.Bindings.Core/ # BCL 模块声明与自举实现
│   ├── SharpJs.Bindings.Generator/ # 从程序集元数据生成白名单
│   ├── SharpJs.Compiler/       # 编译器核心库：元数据、IL reader、可达性、分派、绑定扫描、IR/ILAst、JS/.d.ts 发射
│   └── SharpJs.Cli/   # 命令行工具 sharpjs（il / scan / emit / manifest）
├── tests/                   # 验证目录（按需建立，YAGNI）
│   ├── SharpJs.Analyzer.Tests/ # Roslyn 分析器单元测试（xUnit v3）
│   ├── SharpJs.Compiler.Tests/ # 回归、单元、完整模块 golden 与数值 fuzz 测试（xUnit v3）
│   ├── corpus/              # 26 个差分项目，含 11 个 scenario-* 专项项目
│   ├── differential/        # 二方差分运行器（CoreCLR vs Node）
│   ├── conformance/language/     # 287 个独立 C# 语言样本
│   ├── conformance/large-app/    # ILSpy 算法移植与双端比较
│   ├── conformance/real-library/ # 直接编译第三方 NuGet 程序集的可达方法
│   └── conformance/il-reader/
│       ├── IlReaderConformance/  # ildasm + ILSpy 双 oracle 对照运行器
│       └── corpus/               # IL reader 对照语料（三个 C# 项目）
└── LICENSE
```

## 状态

Compiler 在编译期使用 `ICSharpCode.Decompiler` 11.3.0.10298，CLI 通过 Compiler 使用该依赖。SharpJs 验证 CIL 和控制流，从 ILSpy 的方法树构造 ESTree。所有方法共享 ILAst 访问器。目标层保留异常搜索和异步协议，对满足条件的导出生成原生 await，并为托管调用保留异步生成器接口。生成的 JavaScript 无需加载 ILSpy。当前本地验收记录与已知边界见 [HANDOFF.md](HANDOFF.md) 与 [M16 规则清单](docs/M16-CONTRACTS.md)（2026-12-25），逐节点见证见 [M13-NODE-WITNESSES.tsv](docs/M13-NODE-WITNESSES.tsv)。

## 环境

| 工具 | 用途 | 基线 |
|---|---|---|
| .NET SDK | 构建语料、编译器与验证工具 | `global.json` 钉定 `11.0.100`，目标 TFM `net11.0` |
| LibNode | 差分验证与 WebIDL 在线采集 | 进程内 `Microsoft.JavaScript.LibNode` 26.3.28（Node.js 26.15.0，经 `SharpJs.NodeHost`，无需本机安装 Node） |
| ildasm | IL reader 对照 oracle 之一 | 随验证项目按 RID 还原 `Microsoft.NETCore.ILDAsm` 11.0.1（亦可经 `--ildasm=` 或 `ILDASM` 指定） |

## 许可证

MIT，见 [LICENSE](LICENSE)。
