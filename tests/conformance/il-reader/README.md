# IL reader 对照

**断言什么**　编译器的 IL reader 对语料库全部方法体逐 opcode 还原 ILSpy/ildasm 给出的指令流、偏移与异常区域（GOAL §10.2）。

**由谁填充**　[计划 01](../../../plan/01-metadata-and-il-reader.md)。对照工具与期望输出尚未建立，现在只有输入语料。

## 语料 `corpus/`

三个 C# 项目，来自 2026-12-21 废弃的旧目标（GOAL v0.10）。保留它们是因为编译产物覆盖大量 C# 降级形态。名称沿用旧目标。

| 项目 | 目标框架 | 说明 |
|---|---|---|
| `SyntaxCases/` | `net11.0`，C# 15 | 主语料，按语法类别分文件：表达式、语句、模式、类型、变体、字符串、函数、异步流、引用位置、C# 15 新语法 |
| `GraphCases/` | `net11.0` | 被 `SyntaxCases` 以别名 `samples` 引用。含 `try/finally`、异常 filter、重新抛出、闭包、循环与 struct 的样例 |
| `LegacyInterface/` | `netstandard2.0` | 被 `SyntaxCases` 引用。含静态接口成员 |

三个项目须保持同级目录：`SyntaxCases.csproj` 用相对路径引用另外两个。

`SyntaxCases/Features.tsv` 是语言特性到样例行与源码的索引，用于按特性定位 IL 形态。它原先由已删除的 Roslyn 检查器核对，此后不再自动核对；改动语料源码后须手动更新行号。

## 构建与运行

需要 .NET SDK `11.0.100`（实测）与 NuGet 还原。从仓库根目录运行。

```sh
dotnet build tests/conformance/il-reader/corpus/SyntaxCases -c Release
dotnet run --project tests/conformance/il-reader/corpus/SyntaxCases -c Release --no-build
```

2026-12-21 实测：构建 0 警告 0 错误（项目启用 `TreatWarningsAsErrors`）；运行输出 `C# 15 PASS: expressions, statements, patterns, types, refs, strings, functions, streams, version 15, legacy interface`，退出码 0。产物在 `SyntaxCases/bin/Release/net11.0/`：`SyntaxCases.dll`、`GraphCases.dll`、`LegacyInterface.dll`。

## 用途与限制

- **用途**：IL reader 对照的输入（[计划 01](../../../plan/01-metadata-and-il-reader.md)）；栈类型校验的方法体来源（[计划 03](../../../plan/03-ir-and-control-flow.md)）；异常区域形状的枚举对象（[计划 09](../../../plan/09-exceptions.md)）。
- **不能当差分语料**：这些类没有 `[ECMAScriptModule]`，也调用了大量尚无绑定的 BCL API。三方差分语料另建，见[计划 00](../../../plan/00-verification-baseline.md)。
- **目标框架是历史取值**：`net11.0` 与 `netstandard2.0` 来自旧目标，与 O8 的 TFM 基线决策无关。O8 关闭后是否调整待定。
- **自检不是验收证据**：运行通过只说明语料在 CoreCLR 上可构建、行为自洽，不对应任何里程碑的验收项。
