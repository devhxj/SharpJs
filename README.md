# Disguiser

本仓库当前的目标是为 [Jazor](https://github.com/devhxj/Jazor) 新增一条 **CIL→JavaScript 后端**（工作代号 Jazor.Cil，待定）。`dotnet build` 产出实现程序集后，编译器直接读取 CIL 元数据与 IL 方法体，以 `[ECMAScriptModule]` 标记的静态类为模块单元做封闭世界编译，产出 **ES2022 ES Module（`.js`）与伴随类型声明（`.d.ts`）**。完整方案见 [GOAL.md](GOAL.md)（v0.3）。

本仓库此前围绕 C# 对象图与编译期内存释放的研究已废弃，只保留了其中一套 C# 15 语法语料，现用作 IL reader 对照的输入。

## 目标

1. 从实现程序集（DLL）编译出语义正确、可差分验证的 ES2022 模块。
2. 模块单元是 `[ECMAScriptModule]` 静态类，导出面由 C# 可见性决定。
3. 封闭世界：只有可达代码进产物；泛型单态化。
4. SDK 体验不变：MSBuild task 挂在 build 之后，按特性路径落盘。
5. 确定性输出：同输入逐字节同输出，支持增量构建。
6. 产物 `.js` + 伴随 `.d.ts`：TS 消费者获得完整类型，JS 消费者零构建直接 import。

## 非目标

- 运行时加载程序集、`Reflection.Emit`。
- 超出可达描述符集的任意反射。
- 共享内存语义的托管线程；blocking-over-async。
- 不可验证 IL 与超出支持模式的裸指针。
- 桌面 .NET 全量兼容。未映射且 IL 不可编译的 API 响亮失败。

成员级反射、`dynamic`、表达式树编译**不是一律排除**，经绑定机制部分支持。详见 GOAL §2、§8。

## 核心设计决策

| 编号 | 决策 |
|---|---|
| D1 | 类即模块：入口是静态类加 `[ECMAScriptModule(path)]` |
| D2 | 拒绝 `[JSExport]`/`[JSImport]` 作为契约 |
| D3 | 词汇表外的特性一律惰性，失败必须响亮 |
| D4 | 输出标准 ES2022 ESM |
| D5 | 编组契约自主，correctness-first（如 `long` 默认 BigInt） |
| D6 | 绑定机制是边界扩展点 |
| D7 | 封闭世界加泛型单态化 |
| D8 | 元数据层推荐 S.R.M 加自建轻量类型系统（终选见 O2） |
| D9 | 产物是 `.js` + `.d.ts`，不是 TS |

## 里程碑

| 里程碑 | 内容 |
|---|---|
| M0 | 元数据层 + IL reader + 根扫描 |
| M1 | 纵切片一：单类 `Create(string)` 从 DLL 到 `.js` + `.d.ts` |
| M2 | 纵切片二：两个互相引用的模块类 |
| M3 | 数值全量 |
| M4 | struct 拷贝 + 内部实例/类 + 属性导出 |
| M5 | 异常区域 + filter + `Error.cause` |
| M6 | async 阶段一 + 委托 + 泛型单态化 |
| M7 | 绑定扩展 + `import()` 分割 + 优化 |
| M7+ | 反射/表达式/dynamic 绑定 |

验收标准见 GOAL §12；每项里程碑拆成的计划见 [plan/README.md](plan/README.md)。

## 示例

```csharp
using ECMAScript;
[ECMAScriptModule("features/greetings.js")]
public static class Greetings {
    public static string Create(string name) => $"Hello, {name}";
}
```

编译产物 `features/greetings.js` 与伴随 `features/greetings.d.ts`：

```js
import { String_Concat2 } from "../runtime.mjs";
export function Create(name) {
  return String_Concat2("Hello, ", name);
}
```

```ts
export function Create(name: string): string;
```

更多见 GOAL 附录 A、B。

## 仓库结构

```
Disguiser/
├── GOAL.md                  # 方案文档 v0.3（唯一设计依据）
├── HANDOFF.md               # 工作交接：当前状态与下一步
├── AGENTS.md                # 仓库指南
├── plan/                    # 研究与实现计划，按里程碑排序
│   ├── README.md            # 计划索引、开放项与执行顺序
│   └── 00–13                # 验证骨架、元数据层、IR、数值、模块、绑定、Lean……
├── tests/                   # 验证目录，布局见 GOAL §10
│   └── conformance/il-reader/corpus/   # IL reader 对照语料（三个 C# 项目）
└── LICENSE
```

## 状态

设计阶段。方案收敛到 v0.3，开放项 O1–O10 待关闭；尚无编译器源码与验证代码。接手请先读 [HANDOFF.md](HANDOFF.md)。

## 环境

| 工具 | 用途 | 基线 |
|---|---|---|
| .NET SDK | 构建语料与编译器 | 待 O8 确定 TFM 基线（GOAL 暂记 `net10.0`） |
| Node | 运行产出的 ESM | LTS 22+ |
| Lean 4 | 形式化证明（可选） | 启动 L0 前钉版 |

## 许可证

MIT，见 [LICENSE](LICENSE)。
