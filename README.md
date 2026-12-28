# SharpJs

**SharpJs 将 CIL 编译为 ES2022 模块。** 编译器读取 `dotnet build` 生成的实现程序集，以标有 `[ESModule]` 的静态类为入口。每个应用入口生成一个 JavaScript 模块和配套的 TypeScript 声明（`.js` 配 `.d.ts`，`.mjs` 配 `.d.mts`）。

应用、依赖库、BCL 和自举模块中的可编译方法体共用 CIL → ILAst → ESTree。模块契约和声明式适配参考 [Jazor](https://github.com/devhxj/Jazor)。必要适配与显式禁用独立于可选的白名单优化。

参阅[文档索引](docs/README.md)、[设计契约](GOAL.md)、[推进重点与复验命令](ROADMAP.md)和[实测结果与限制](HANDOFF.md)。

## 目标

正确执行更多真实程序，生成清晰、精简的 JavaScript。托管行为对照 CoreCLR，JS 边界值和类型声明按公开投影契约验证。同一工具链、输入和配置生成逐字节相同的产物。

## 非目标

当前范围不含动态加载程序集、`Reflection.Emit`、共享内存托管线程、阻塞式异步等待、超出可证明范围的指针访问和整个桌面 .NET 环境。可按需求评估的扩展见 [GOAL §2](GOAL.md#2-目标非目标与延期项)。

## 核心设计决策

- **D1–D5。** 用户模块按 C# 可见性导出，宿主交互采用 SharpJs 投影。在编译期诊断无法安全实现的操作，在 JS 边界保留托管值精度。
- **D6–D8。** 解析定义、闭合泛型和派发目标后，在带类型的 ILAst 上应用可选改写。开关优化保持行为、可编译范围和阻断诊断一致。见[核心指导](docs/CIL-FIRST.md)。
- **D9。** 依赖从最终引用推导。只为应用入口生成类型声明，MSBuild 支持增量发射。

## 里程碑

[路线图](ROADMAP.md#里程碑总览)记录 M0–M16 和内部自举工作的验收范围。[当前推进](ROADMAP.md#当前推进)关注运行失败、枚举投影与阻塞框架编译的共性问题。编译器代码覆盖率和成功发射数量都无法证明 BCL 行为覆盖率。

## 示例

```csharp
using SharpJs.Web;

[ESModule("features/greetings.js")]
public static class Greetings
{
    public static string Create(string name) => $"Hello, {name}";
}
```

入口 `features/greetings.js` 导入自举依赖 `clr/StringModule.js`。只有入口配套 `features/greetings.d.ts`。

```js
import { _ed4005d0c4e10889 } from "../clr/StringModule.js";

export function Create(name) {
  return _ed4005d0c4e10889("Hello, ", name);
}
```

```ts
export function Create(name: string): string;
```

更多见 [GOAL.md](GOAL.md) 附录 A、B。

## 公开特性

业务代码通过 `[ESModule]` 声明输出模块，通过 `[ESName]` 指定成员名称，通过 `[ESInline]` 给 `extern` 成员指定单个 JS 表达式。引用另一个托管模块时直接调用其 C# 方法，编译器负责导入、别名和依赖裁剪。

同名重载可以分别用 `[ESName]` 指定不同的导出名。属性上的 `[ESName("snapshot")]` 会生成 `get_snapshot` 和 `set_snapshot`，单独在 setter 上标注 `[ESName("restore")]` 只会将写入函数改名为 `restore`。与具体类型无关的公开泛型方法共享一个 JS 导出，声明文件保留泛型参数。

业务项目只需引用 `SharpJs.Web` 并直接调用 .NET API。MSBuild 通过 [`SharpJs.targets`](src/SharpJs.Compiler/build/SharpJs.targets) 运行工具。编译器、运行时和核心绑定 DLL 留在工具目录。BCL 适配由编译器内部的自举模块提供，业务项目没有绑定注册接口。

普通枚举默认输出 `number`。`[ESName]` 只指定名称。公开枚举标记 `[String]` 尚未接入，向宿主 API 传递 Web 枚举前请查看[投影缺口](docs/JAZOR-ECMASCRIPT-REUSE.md#枚举投影)。

受支持的 .NET 方法也可直接用作方法组。例如 `Func<Predicate<int>, int> find = items.Find;` 捕获当前的 `List<int>` 实例。每次调用 `find` 都读取这份列表的当前内容，未命中时返回 `0`。对静态接口的 `T.Apply` 取方法组时，编译器按实际类型选取实现，支持显式实现和接口默认方法。

扩展方法用作委托时可以捕获空首参。把它和普通静态委托组合后，每一项仍接收完整的调用参数。移除后若只剩一项，返回原来的委托对象。

## 优化与框架实现

白名单优化默认开启。给 `emit` 加 `--no-whitelist-optimizations`，或设置 MSBuild 属性 `SharpJsWhitelistOptimizations=false` 可关闭。`--verbose` 显示实际改写的重载。切换开关会使增量缓存失效。

每个应用使用独立的 `--out` 目录。普通和增量发射都用 `.sharpjs.hash` 记录产物，下一次成功编译会移除清单中已过期的文件。缺少清单的旧目录中，工具无法区分生成文件和手写文件。升级时建议首次发射到空目录。

用 `--framework` 或 `SharpJsUseSharedFramework=true` 加入共享框架实现程序集，也可用 `--ref` 指定匹配的实现目录。编译器按需检查方法体、闭合签名、布局和依赖。部分闭合泛型和简单引用类型已能进入验证。详见[当前检查范围](docs/CIL-FIRST.md#框架-il-的当前边界)。

例如，提供 .NET 11 实现时，整数 `Math.Abs` 和 `Math.Clamp` 保留框架 IL 的溢出与上下界检查。内部模块只在需要消息时提供[中性资源和数字格式](docs/CIL-FIRST.md#整数异常与框架资源)。当前不支持切换区域设置或加载卫星程序集。

## 翻译测试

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
├── SharpJs.slnx           # 解决方案
├── global.json              # .NET SDK 11.0.100 基线，允许 latestMinor
├── GOAL.md                  # 设计与验收依据
├── ROADMAP.md               # 推进重点、里程碑和复验命令
├── HANDOFF.md               # 实测结果与限制
├── AGENTS.md                # 仓库指南
├── docs/                    # 架构设计、M8–M16 里程碑验收报告、节点矩阵与 TSV 见证（索引见 docs/README.md）
├── scripts/csharp/          # C# 单文件验证、契约审计、覆盖率门槛、性能度量与 Jazor 同步脚本
├── src/
│   ├── Directory.Build.props # 编译器共用属性（net11.0 / C# 15 / TreatWarningsAsErrors）
│   ├── SharpJs.Analyzer/  # Roslyn 显式禁项与契约预检（SJS0001–SJS0003 / SJS0007–SJS0009 / SJS0014–SJS0015）
│   ├── SharpJs.NodeHost/  # 进程内 Microsoft LibNode 26 宿主库（零本机 node 依赖；Windows 宿主项目需设 CETCompat=false）
│   ├── SharpJs.Web/       # ES2022 宿主投影、WebIDL 绑定及三个公开特性
│   ├── SharpJs.Runtime/ # 以 C# 实现的辅助函数，按需编译到 runtime.mjs
│   ├── SharpJs.WebIDL.Generator/ # WebIDL inventory 采集与 [ESHost]/[ESInline]/[ESName] 生成器（sharpjs-webidl）
│   ├── SharpJs.Bindings.Core/ # BCL 模块声明与自举实现
│   ├── SharpJs.Bindings.Generator/ # 从程序集元数据生成白名单
│   ├── SharpJs.Compiler/       # 元数据、可达性、验证、分派、绑定、ILSpy ILAst 到 ESTree、模块与声明
│   └── SharpJs.Cli/   # 命令行工具 sharpjs（il / scan / emit / manifest）
├── tests/                   # 验证目录
│   ├── SharpJs.Analyzer.Tests/ # Roslyn 分析器单元测试（xUnit v3）
│   ├── SharpJs.Compiler.Tests/ # 回归、单元、完整模块 golden 与数值 fuzz 测试（xUnit v3）
│   ├── corpus/              # 差分项目、源码与预期输出
│   ├── differential/        # 二方差分运行器（CoreCLR vs Node）
│   ├── conformance/language/     # 独立 C# 语言样本
│   ├── conformance/large-app/    # ILSpy 算法移植与双端比较
│   ├── conformance/real-library/ # 直接编译第三方 NuGet 程序集的可达方法
│   └── conformance/il-reader/
│       ├── IlReaderConformance/  # ildasm 独立对照、IL 字节回写与 ILSpy 结构检查
│       └── corpus/               # IL reader 对照语料（三个 C# 项目）
└── LICENSE
```

## 状态

Compiler 在编译期使用 `ICSharpCode.Decompiler` 11.3.0.10298，CLI 通过 Compiler 使用该依赖。ILSpy 读取 CIL 并恢复求值栈和控制流。SharpJs 关联站点语义，再从方法树构造 ESTree。ILSpy 的警告保留在翻译记录中，不阻止编译。所有方法共享 ILAst 访问器。目标层保留异常搜索和异步协议，对满足条件的导出生成原生 await，并为托管调用保留异步生成器接口。生成的 JavaScript 无需加载 ILSpy。当前本地验收记录与已知边界见 [HANDOFF.md](HANDOFF.md)。早期规则审计见 [M16 规则清单](docs/M16-CONTRACTS.md)，逐节点见证见 [M13-NODE-WITNESSES.tsv](docs/M13-NODE-WITNESSES.tsv)。

## 环境

| 工具 | 用途 | 基线 |
|---|---|---|
| .NET SDK | 构建语料、编译器与验证工具 | `global.json` 以 `11.0.100` 为基线，按 `latestMinor` 选择 SDK，目标 TFM `net11.0` |
| LibNode | 差分验证与 WebIDL 在线采集 | 进程内 `Microsoft.JavaScript.LibNode` 26.3.28（Node.js 26.15.0，经 `SharpJs.NodeHost`，无需本机安装 Node） |
| ildasm | 独立核对 CIL 指令和异常区域 | 随验证项目按 RID 还原 `Microsoft.NETCore.ILDAsm` 11.0.1（亦可经 `--ildasm=` 或 `ILDASM` 指定） |

## 许可证

MIT，见 [LICENSE](LICENSE)。
