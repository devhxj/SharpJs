# Disguiser 路线图

配合 [GOAL.md](GOAL.md)（v0.5）使用：本文件汇总全部里程碑、验收标准、当前实测状态与复现命令，替代原先拆分的 14 份 `plan/` 文档。

## 里程碑总览

| 阶段 | 状态 | 目标 | 核心验收 |
| --- | --- | --- | --- |
| **M0** | **已完成** | S.R.M 元数据层 + 自写 IL reader + 根扫描 + 可达性闭包 | 双 oracle（`ildasm` + `ILSpy`）0 差异；`--framework` 闭包无泛型泄漏且确定性一致；CoreCLR 参考腿跑通 |
| **M1** | **下一步** | 类型化栈槽 IR + 显式 CFG → ES2022 `.js`/`.d.ts` 发射；一次打通单模块（`Greetings`）+ 跨模块写降级（`TwoModules`） | CoreCLR vs Node 二方差分绿（退出码 `0`）；模块图同构；`.d.ts` 一致；重跑逐字节一致 |
| **M2** | 未开始 | 数值全量（`i32`/`i64` `BigInt.asIntN(64)`/`nint` 64 位/`f32`/ovf/unsigned/`conv.*`）+ `struct` 全量 clone 与 `byref` 两级降级 + 装箱 `{ $type, value }` + 最小 RTA/`constrained.`/非模块 `.cctor` + 内部类（ES2022）+ 属性导出（`get_Prop`/`set_Prop`） | 数值与 struct 定向向量 + fuzz 二方差分绿 |
| **M3** | 未开始 | 异常区域结构化 + `filter` + `Error.cause` | 异常形状语料 + fuzz 二方差分绿；偏差登记完整 |
| **M4** | 未开始 | `async` 状态机（`Promise` builder）+ 委托 + 泛型单态化 + TLA×循环诊断 | Promise/委托/泛型二方差分绿；TLA×循环报编译期错误 |
| **M5** | 未开始 | 高频 BCL 绑定活表（`String`/常用集合/LINQ 子集）+ 响亮失败 + MSBuild 增量任务 | 逐 API 绑定差分绿；`dotnet build` 自动落盘且增量确定性 |

> **移出主干的内容**（详见 GOAL §2）：Lean 4 形式化验证、Jazor-Roslyn 差分腿、完整 SSA/phi、标量化/`import()` 分割/双 word 逃逸分析、`dynamic`/表达式树 `Compile()`/任意成员反射。

## 当前各阶段明细

### M0：元数据层、IL reader、根扫描与可达性（已完成）

- **已落地组件**：
  - `src/Disguiser.Cil/Metadata/`：`AssemblySet`、`LoadedAssembly`、`TypeInfo`、`TypeNameFormatter`、`AttributeDecoder`、`TokenResolver`、`Naming`
  - `src/Disguiser.Cil/Il/`：`IlReader`、`OpCodeTable`、`IlFormatter`
  - `src/Disguiser.Cil/Modules/ModuleScanner.cs`（诊断 `DSG0001`–`DSG0007`）
  - `src/Disguiser.Cil/Reachability/ReachabilityAnalyzer.cs`（已修复非泛型被调用者类型实参误传、`MethodSpec` 双上下文混用、以及嵌套泛型 `EnclosingTypeArgs` 重复累加三个边界 bug）
  - `src/Disguiser.Cil.Cli/`：`disguiser il` / `scan`（流式输出）
  - `tests/Disguiser.Cil.Tests/`：`xUnit v3` 回归测试套件（16 用例，覆盖 `ModuleScanner` `DSG0001`–`DSG0003`/`DSG0006`/`DSG0007`、`AttributeDecoder` 惰性过滤、`ReachabilityAnalyzer` 泛型双上下文/嵌套泛型/数组 `TypeSpec`/签名 `DSG0004`、`AssemblySet` 嵌套查找失败清空输出）
  - `tests/conformance/il-reader/IlReaderConformance/`：`ildasm` + `ICSharpCode.Decompiler` 11.2.0.10050 双 oracle
  - `tests/differential/Differential/`：二方差分运行器（当前已实现 CoreCLR 参考腿与逐行比对；Disguiser Node 腿待 M1 接入）
- **实测结果**（2026-12-21 P0/P1 修复与回归测试落地后复验，.NET SDK `11.0.100`，Release 10 项目 0 警告 0 错误）：
  - `dotnet test Disguiser.slnx -c Release --no-build`：16 通过 / 0 失败 / 0 跳过（342 ms）。
  - `IlReaderConformance`（5 个 DLL）：596 方法、8838 指令、112 异常区域，`ildasm` 与 `ILSpy` 均 0 差异 0 未核对（此前亦经短分支目标偏移 1 字节的变异测试验证两条腿均报出 195 处差异后还原）。
  - `Greetings.dll --framework --verbose`（含 flag 前置调用检查）：4054 方法（2466 泛型实例化、95175 指令、554 字符串）、706 字段、308 类型、437 外部引用（全为 `extern`，0 条 `open-generic`，0 处 `!n`/`!!n` 泄漏）、0 诊断；两次运行 SHA256 一致（`EEB531918B31695953E88C2A0B153EA90F443B05FEF6F54A574B00F9FCF8088A`）。
  - `TwoModules.dll --framework --verbose`（含 flag 前置调用检查）：1 条跨模块边、1 条 `DSG0007` 警告；两次运行 SHA256 一致（`292EC9C36C4FAA0546EC2CD8E331F7CC51740CC700C583EBFFA8CBD7E597A623`）。
  - `Differential run --no-build`：CoreCLR 腿通过（`greetings` 3 条、`two-modules` 9 条），报告 `coreclr=ok disguiser=MISSING status=INCOMPLETE`，退出码 `2`。

### M1：最小端到端闭环（下一步）

一次打通 `tests/corpus/greetings` 与 `tests/corpus/two-modules`：

1. **类型化栈槽 IR 与最小 CFG**：实现 `ldarg`/`ldstr`/`ldsfld`/`stsfld`/`ldc.i4`/`ldc.i8`/`add`/`mul`/`call`/`ret` 等指令到 `let s0, s1` 的转换，预留合并点栈深度/类型校验与 `while (true) { switch ($pc) { ... } }` 分发循环兜底（**不**构建完整 SSA/phi），并按 GOAL §5.3 先拦截 `String.Concat`（不爬进 CoreLib IL）。
2. **编组与 `.d.ts` 单一数据源**：按 GOAL §4.3 编码边界表（含 `null` 保持 JS `null`、`String.Concat` 将 `null` 视作 `""`），同时驱动 JS 边界 wrapper 与 `.d.ts` 渲染（含 `Greetings.Create` 的 `string`、`B.Big` 的 `long → bigint` 透传、以及 `B.Echo<T>` 的类型擦除泛型函数 + 泛型 `.d.ts`）；导出面同名重载报 `DSG0008`，JS 保留字按 §4.2 转义。
3. **模块发射与跨模块写降级**：生成相对路径 `import`、`export let`、跨模块写 `__set_<Field>`（不进 `.d.ts`）与最小 `runtime.mjs`（如 `String_Concat2`）。
4. **接通二方差分与基础断言**：在 `Differential` 中接入 Disguiser（Node 22+）腿，**由 CLR 元数据返回/字段类型决定规范化输出标签**（如 `int32:`、`int64:`、`char:`、`string:`、`void`，不靠 JS `typeof` 反推），使 `Differential run` 对 `greetings` 与 `two-modules` 返回退出码 `0`；同步校验模块图同构、`.d.ts` 导出面一致与重跑逐字节一致。

### M2–M5 关键检查点

- **M2**：数值定向向量（`INT_MIN / -1`、`i64` `& 63n`、`f32` `Math.fround`、溢出、无符号 `>>> 0`）；`struct` 全量 clone（按值传参修改不可见、引用字段共享可见）；ES2022 class fields / `#private` / `static {}`；公开静态属性 `get_<Prop>`/`set_<Prop>`。
- **M3**：`try`/`catch`/`finally`/`filter`/嵌套与重叠区域；`InnerException → Error.cause`。可复用 `tests/conformance/il-reader/corpus/GraphCases` 中的异常形状。
- **M4**：Roslyn async 状态机 + `Promise` 版 `AsyncTaskMethodBuilder`；静态/实例委托 + `callvirt` null 检查；泛型单态化复用验证；**CI 硬规则**：TLA 模块在依赖循环中必须报编译期错误。
- **M5**：绑定活表与**CI 硬规则**（逐 API 差分证据才进活表）；未映射 API 响亮失败（含 `[JSImport]` 可达测试）；`AfterTargets="Build"` MSBuild 任务、依赖闭包读取（`project.assets.json`）、输入哈希增量跳过。

## 复现与验证命令

前置条件：.NET SDK `11.0.100`（`global.json`）、Node `22+`（本机 `v26.13.1`）、可定位的 `ildasm.exe`（`--ildasm=<path>` 或 `ILDASM`）。从仓库根目录运行：

```sh
# 构建全部 10 个项目
dotnet build Disguiser.slnx -c Release

# 运行 M0 回归测试（xUnit v3）
dotnet test Disguiser.slnx -c Release --no-build

# IL reader 语料自检
dotnet run --project tests/conformance/il-reader/corpus/SyntaxCases -c Release --no-build

# 双 oracle 对照（ildasm + ILSpy）
dotnet run --project tests/conformance/il-reader/IlReaderConformance -c Release --no-build -- \
  tests/conformance/il-reader/corpus/SyntaxCases/bin/Release/net11.0/SyntaxCases.dll \
  tests/conformance/il-reader/corpus/SyntaxCases/bin/Release/net11.0/GraphCases.dll \
  tests/conformance/il-reader/corpus/SyntaxCases/bin/Release/net11.0/LegacyInterface.dll \
  tests/corpus/greetings/bin/Release/net11.0/Greetings.dll \
  tests/corpus/two-modules/bin/Release/net11.0/TwoModules.dll

# 二方差分（M1 接入 Node 腿前预期退出码 2：disguiser=MISSING）
dotnet run --project tests/differential/Differential -c Release --no-build -- run --no-build

# CLI 根扫描与可达性
dotnet run --project src/Disguiser.Cil.Cli -c Release --no-build -- scan tests/corpus/greetings/bin/Release/net11.0/Greetings.dll
dotnet run --project src/Disguiser.Cil.Cli -c Release --no-build -- scan tests/corpus/two-modules/bin/Release/net11.0/TwoModules.dll
dotnet run --project src/Disguiser.Cil.Cli -c Release --no-build -- scan tests/corpus/greetings/bin/Release/net11.0/Greetings.dll --framework --verbose --out scan-greetings.txt
```
