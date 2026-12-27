# IL reader 对照

**断言什么**　SharpJs 的 IL reader 对语料库全部方法体逐 opcode 还原 ILSpy/ildasm 给出的指令流、偏移与异常区域（GOAL §10.2）。

**状态**　M0 起落地并随各里程碑持续扩展至 M16。对照工具 `IlReaderConformance/` 直接引用 `Microsoft.NETCore.ILDAsm` 11.0.1（按 RID 自动还原）与 `ICSharpCode.Decompiler` 11.3.0.10298 双 oracle，CI 与本地验收共核对 35 个程序集。

## 语料 `corpus/`

三个 C# 项目，来自 2026-12-21 废弃的旧目标（GOAL v0.10）。保留它们是因为编译产物覆盖大量 C# 降级形态，名称沿用旧目标。

| 项目 | 目标框架 | 说明 |
|---|---|---|
| `SyntaxCases/` | `net11.0`，C# 15 | 主语料，按语法类别分文件：表达式、语句、模式、类型、变体、字符串、函数、异步流、引用位置、C# 15 新语法 |
| `GraphCases/` | `net11.0` | 被 `SyntaxCases` 以别名 `samples` 引用。含 `try/finally`、异常 filter、重新抛出、闭包、循环与 struct 的样例 |
| `LegacyInterface/` | `netstandard2.0` | 被 `SyntaxCases` 引用。含静态接口成员 |

三个项目须保持同级目录：`SyntaxCases.csproj` 用相对路径引用另外两个。

`SyntaxCases/Features.tsv` 是语言特性到样例行与源码的索引，用于按特性定位 IL 形态。改动语料源码后须手动更新行号。

## 构建与运行

需要 .NET SDK `11.0.100`（`global.json` 钉定）与 NuGet 还原；`IlReaderConformance` 会按 RID 自动还原 `Microsoft.NETCore.ILDAsm` 11.0.1（也可传 `--ildasm=<path>` 或设置 `ILDASM` 环境变量覆盖）。从仓库根目录运行：

```sh
dotnet build SharpJs.slnx -c Release

# 语料自检
dotnet run --project tests/conformance/il-reader/corpus/SyntaxCases -c Release --no-build

# 双 oracle 对照（Microsoft ildasm 11.0.1 + ILSpy 11.3.0.10298，35 个 DLL，与 .github/workflows/ci.yml 同步）
dotnet run --project tests/conformance/il-reader/IlReaderConformance -c Release --no-build -- \
  src/SharpJs.Web/bin/Release/net11.0/SharpJs.Web.dll \
  src/SharpJs.Bindings.Core/bin/Release/net11.0/SharpJs.Bindings.Core.dll \
  src/SharpJs.Runtime/bin/Release/net11.0/SharpJs.Runtime.dll \
  tests/conformance/il-reader/corpus/SyntaxCases/bin/Release/net11.0/SyntaxCases.dll \
  tests/conformance/il-reader/corpus/GraphCases/bin/Release/net11.0/GraphCases.dll \
  tests/conformance/il-reader/corpus/LegacyInterface/bin/Release/netstandard2.0/LegacyInterface.dll \
  tests/conformance/large-app/LargeApp/bin/Release/net11.0/LargeApp.dll \
  tests/conformance/real-library/RealLibrary/bin/Release/net11.0/RealLibrary.dll \
  tests/conformance/real-library/RealLibrary/bin/Release/net11.0/Fastenshtein.dll \
  tests/corpus/greetings/bin/Release/net11.0/Greetings.dll \
  tests/corpus/two-modules/bin/Release/net11.0/TwoModules.dll \
  tests/corpus/numerics-and-objects/bin/Release/net11.0/NumericsAndObjects.dll \
  tests/corpus/exceptions/bin/Release/net11.0/Exceptions.dll \
  tests/corpus/async-delegates-generics/bin/Release/net11.0/AsyncDelegatesGenerics.dll \
  tests/corpus/bcl-bindings/bin/Release/net11.0/BclBindings.dll \
  tests/corpus/extensions/bin/Release/net11.0/Extensions.dll \
  tests/corpus/readable-structures/bin/Release/net11.0/ReadableStructures.dll \
  tests/corpus/ilspy-adoption/bin/Release/net11.0/ILSpyAdoption.dll \
  tests/corpus/high-level/bin/Release/net11.0/HighLevel.dll \
  tests/corpus/suspension/bin/Release/net11.0/Suspension.dll \
  tests/corpus/m11-semantics/bin/Release/net11.0/m11-semantics.dll \
  tests/corpus/m12-types/bin/Release/net11.0/m12-types.dll \
  tests/corpus/async-m12/bin/Release/net11.0/async-m12.dll \
  tests/corpus/m13-composition/bin/Release/net11.0/m13-composition.dll \
  tests/corpus/scenario-*/bin/Release/net11.0/scenario-*.dll
```

2026-12-25 M16 实测记录（35 个 DLL，`Microsoft.NETCore.ILDAsm` 11.0.1 + `ICSharpCode.Decompiler` 11.3.0.10298，见 [M16 规则清单](../../../docs/M16-CONTRACTS.md)）：26274 个方法、314858 条指令、380 个异常区域，`ildasm` 与 `ILSpy` 两条腿均 0 问题 0 未核对。

## 用途与限制

- **用途**：IL reader 对照的输入（M0）；异常区域形状参考（M3）。
- **不能当差分语料**：这些类没有 `[ESModule]`，也调用了大量尚无绑定的 BCL API。差分语料放在 `tests/corpus/`。
- **目标框架**：`SyntaxCases` / `GraphCases` 为 `net11.0`（与 O8 基线一致），`LegacyInterface` 保持 `netstandard2.0` 以覆盖跨框架接口元数据形态。
- **自检不是验收证据**：运行通过只说明语料在 CoreCLR 上可构建、行为自洽。
