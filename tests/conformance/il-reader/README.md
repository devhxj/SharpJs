# CIL 读取与验证

[GOAL §10.2](../../../GOAL.md#102-cil-读取与验证) 要求逐方法核对原始指令和异常区域。[IlReaderConformance](IlReaderConformance/ConformanceRun.cs) 对每个有方法体的定义执行以下检查。

- [Microsoft ildasm](IlReaderConformance/MethodComparer.cs) 独立核对方法头、操作码、偏移、操作数和异常表。无法核对的操作数计入 `unverified`。
- [字节回写](IlReaderConformance/IlSpyOracle.cs) 用 `InstructionEncoder` 和 `BlobBuilder` 将站点重新编码，逐字节与 PE 中的方法指令流比较。浮点常量保留原始位，分支和 `switch` 的绝对目标还原为相对偏移。
- ILSpy 的 `SkipOperand`、`DecodeUserString` 和 `ILStructure` 分别核对指令边界、字符串和异常范围。这些检查与生产读取共用 ILSpy，独立的语义对照来自 `ildasm`。

## 语料 `corpus/`

| 项目 | 目标框架 | 说明 |
|---|---|---|
| `SyntaxCases/` | `net11.0`，C# 15 | 主语料，按语法类别分文件：表达式、语句、模式、类型、变体、字符串、函数、异步流、引用位置、C# 15 新语法 |
| `GraphCases/` | `net11.0` | 被 `SyntaxCases` 以别名 `samples` 引用。含 `try/finally`、异常 filter、重新抛出、闭包、循环与 struct 的样例 |
| `LegacyInterface/` | `netstandard2.0` | 被 `SyntaxCases` 引用。含静态接口成员 |

三个项目须保持同级目录：`SyntaxCases.csproj` 用相对路径引用另外两个。

`SyntaxCases/Features.tsv` 是语言特性到样例行与源码的索引，用于按特性定位 IL 形态。改动语料源码后须手动更新行号。

## 构建与运行

在仓库根目录运行以下单程序集示例。项目按 RID 还原 `Microsoft.NETCore.ILDAsm`，也可传 `--ildasm=<path>` 或设置 `ILDASM`。与 CI 一致的完整输入和命令见[路线图](../../../ROADMAP.md#复现与验证命令)，实际结果见[交接记录](../../../HANDOFF.md)。

```sh
dotnet build SharpJs.slnx -c Release
dotnet run --project tests/conformance/il-reader/corpus/SyntaxCases -c Release --no-build
dotnet run --project tests/conformance/il-reader/IlReaderConformance -c Release --no-build -- \
  tests/conformance/il-reader/corpus/SyntaxCases/bin/Release/net11.0/SyntaxCases.dll
```

验收要求 `problems=0 unverified=0 ilspyProblems=0`。语料自检只验证 CoreCLR 上的行为。带 `[ESModule]` 的执行差分另见 [tests/corpus](../../corpus/)。畸形方法体与原始诊断位置由 [M1CompilerTests](../../SharpJs.Compiler.Tests/M1CompilerTests.cs) 覆盖。
