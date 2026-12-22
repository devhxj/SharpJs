# SharpJs

**SharpJs** 是一个独立的 **CIL→JavaScript 编译器**（模块契约参考 [Jazor](https://github.com/devhxj/Jazor)）。`dotnet build` 产出实现程序集后，SharpJs 直接读取 CIL 元数据与 IL 方法体，以 `[ESModule]` 标记的静态类为模块单元做封闭世界编译，产出 **ES2022 ES Module（`.js`）与伴随类型声明（`.d.ts`）**。设计规范见 [GOAL.md](GOAL.md)（v0.5），里程碑与验收见 [ROADMAP.md](ROADMAP.md)。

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

`dynamic`、表达式树 `Compile()`、成员级反射与 Lean 4 形式化证明已移出核心主干；详见 [GOAL.md](GOAL.md) §2。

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
| D8 | 元数据层为 `System.Reflection.Metadata` + 自写 IL reader |
| D9 | 产物是 `.js` + `.d.ts`，不是 TS |

## 里程碑

| 里程碑 | 状态 | 内容 |
|---|---|---|
| M0 | 已完成 | S.R.M 元数据层 + IL reader + 根扫描 + 可达性闭包 |
| M1 | 已完成 | 类型化栈槽 IR → `.js`/`.d.ts`；打通 `Greetings` 与 `TwoModules` |
| M2 | 已完成 | 数值全量 + `struct` 全量 clone/`byref` + 最小 RTA + 内部类 + 属性导出 |
| M3 | 已完成 | 异常区域（两遍 ECMA-335 状态机）+ `filter`/`fault`/`rethrow`/`leave` + `Error.cause` |
| M4 | 已完成 | `async` 状态机 + 委托 + 泛型单态化 + TLA×循环诊断（`SJS0013`） |
| M5 | 已完成 | 高频 BCL 绑定活表（88 项全量迁入 `SharpJs.Bindings.Core`，构建于 `SharpJs.Web` 宿主投影之上；`BindingTable.Default` 清零）+ 逐 API 差分硬规则 + 响亮失败 + MSBuild 增量任务 |

详情与复现命令见 [ROADMAP.md](ROADMAP.md)。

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
import { _ed4005d0c4e10889 } from "../__bindings.js";
export function Create(name) {
  return _ed4005d0c4e10889("Hello, ", name);
}
```

```ts
export function Create(name: string): string;
```

更多见 [GOAL.md](GOAL.md) 附录 A、B。

## 仓库结构

```
SharpJs/
├── SharpJs.slnx           # 解决方案（Compiler / Verification / Corpus，21 个项目）
├── global.json              # 钉定 .NET SDK 11.0.100
├── GOAL.md                  # 方案文档 v0.5（O1–O8 全部关闭，七项边界契约已定）
├── ROADMAP.md               # 精简路线图（M0–M5、验收与复现命令）
├── HANDOFF.md               # 工作交接：当前状态、进展与下一步
├── AGENTS.md                # 仓库指南
├── src/
│   ├── Directory.Build.props # 编译器共用属性（net11.0 / C# 15 / TreatWarningsAsErrors）
│   ├── SharpJs.Analyzer/  # 独立 netstandard2.0 Roslyn IDE 预诊断分析器（SJS0001–SJS0003 / SJS0007–SJS0009 / SJS0014）
│   ├── SharpJs.NodeHost/  # 进程内 Microsoft LibNode 26 宿主库（零本机 node 依赖；Windows 宿主项目需设 CETCompat=false）
│   ├── SharpJs.Web/       # ES2022 宿主投影（14 个 internal/*.cs）+ WebIDL 全量绑定（22 个生成文件）+ 7 项契约特性（[ESModule] 位于 SharpJs.Compiler）
│   ├── SharpJs.WebIDL.Generator/ # WebIDL inventory 采集与 [ESHost]/[ESInline]/[ESName] 生成器（sharpjs-webidl）
│   ├── SharpJs.Bindings.Core/ # 声明式/自举绑定（10 个 module/*Module.cs，88 项全量核心绑定）
│   ├── SharpJs.Compiler/       # 编译器核心库：元数据、IL reader、可达性、绑定扫描、IR、JS/.d.ts 发射
│   └── SharpJs.Cli/   # 命令行工具 sharpjs（il / scan / emit / manifest）
├── tests/                   # 验证目录（按需建立，YAGNI）
│   ├── SharpJs.Analyzer.Tests/ # Roslyn 分析器单元测试（xUnit v3，9 用例）
│   ├── SharpJs.Compiler.Tests/ # 回归、单元与数值 fuzz 测试（xUnit v3，97 用例）
│   ├── corpus/              # 差分语料（greetings、two-modules、numerics-and-objects、exceptions、async-delegates-generics、bcl-bindings、extensions）
│   ├── differential/        # 二方差分运行器（CoreCLR vs Node 全绿）
│   └── conformance/il-reader/
│       ├── IlReaderConformance/  # ildasm + ILSpy 双 oracle 对照运行器
│       └── corpus/               # IL reader 对照语料（三个 C# 项目）
└── LICENSE
```

## 状态

**M0–M5 核心主干、数组指令、`decimal`/异步扩展、`Span`/`ReadOnlySpan`/`InlineArray`/`StringComparer`/`Index`/`Range`、`HashSet<T>`/`StringBuilder`/`Stack<T>`/`Queue<T>`、统一位于 `namespace SharpJs.Web;` 的 ES2022 宿主投影与契约特性、`SharpJs.WebIDL.Generator`（332 个 WebIDL 规范、22 个生成文件直接产出 `[ESHost]`/`[ESInline]`/`[ESName]`）、全量声明式自举绑定迁移（`BindingTable.Default` 清零，全部 88 项核心 BCL 绑定迁入 10 个 `SharpJs.Bindings.Core/module/*Module.cs`，采用 `_<hash>` 命名、`__bindings.js` JSDoc 与 `sharpjs manifest` 清单/骨架生成器）与 CI 工作流均已完成**。`SharpJs.Analyzer`（独立 `netstandard2.0` Roslyn IDE 预诊断，由 `SharpJs.targets` 注册且保持 `SharpJs.Compiler` 零 Roslyn）、`SharpJs.Web`、`SharpJs.WebIDL.Generator`、`SharpJs.Bindings.Core`、`SharpJs.Compiler`（含 `build/SharpJs.targets`）、`sharpjs` CLI（`il` / `scan` / `emit --binding --assets --incremental` / `manifest`）、`SharpJs.Analyzer.Tests`（9 条用例）、`SharpJs.Compiler.Tests`（97 条用例，含两条 CI 硬规则、88 项活跃绑定、WebIDL `URL`/`Headers`/`WindowRef.Fetch` 内联发射、`SharpJs.Web` 内联构造/属性/全局、`Alias`/`Inline`/`Discard`/外部绑定、`[ESImport]`、`BindingManifestGenerator` 确定性、通用开放泛型 `SignatureTemplate` 匹配与真实 `dotnet build` 增量验证）、`.github/workflows/ci.yml`、`IlReaderConformance`（12 DLL 双 oracle，23461 方法，263426 指令，173 异常区域）以及 `Differential`（7 语料 249 步 CoreCLR vs Node 全绿，退出码 `0`）均已验证通过。接手请先读 [HANDOFF.md](HANDOFF.md)。

## 环境

| 工具 | 用途 | 基线 |
|---|---|---|
| .NET SDK | 构建语料、编译器与验证工具 | `global.json` 钉定 `11.0.100`，目标 TFM `net11.0` |
| LibNode | 差分验证与 WebIDL 在线采集 | 进程内 `Microsoft.JavaScript.LibNode` 26.3.28（Node.js 26.15.0，经 `SharpJs.NodeHost`，无需本机安装 Node） |
| ildasm | IL reader 对照 oracle 之一 | 可经 `--ildasm=` 或 `ILDASM` 指定 |

## 许可证

MIT，见 [LICENSE](LICENSE)。
