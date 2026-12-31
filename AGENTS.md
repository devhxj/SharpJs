# Repository Guidelines

## Architecture and hardcoding

**翻译以 C# 语义为依据，以两端共同可表示的值为边界。** 当前版本在 C# 基础类型与对应 JS 表示的重合范围内，尽量保持语义和执行行为一致。判断时要考虑输入、影响结果的中间值和输出。优先生成简洁、可读的原生 JS。超出共同范围时，按实际 JS 表示验证，禁止仅为抹平固有的值域、精度或舍入差异引入辅助方法、包装或特殊分派。更严格的模拟留待未来评估。

新增任何 C# 特性（Attribute）前，先说明用途、使用方和现有元数据无法表达的原因，取得用户明确确认后再实现。公开、内部及由生成器引入的特性都适用。

**不保留兼容行为。** 契约或实现规则变更时，一次性迁移声明、生成器、消费方、测试和文档，删除旧入口、别名、隐式推断、双轨解析和兼容回退。发现无法满足新契约的用法时给出明确诊断，禁止静默切换语义。

JS 值对象由 `[Shape]` 或 `IShapeObject` 显式标识。两种写法共用同一套布局、诊断和发射规则，`[Wire]` 指定键名，`[Spread]` 指定展开。禁止按 `record` 语法、合成克隆方法或调用闭包推断或切换对象表示。普通 `record` 由托管管线处理。

名称冲突由所属作用域分配稳定的唯一名称，适用于导出、字段、参数、局部变量、局部函数及导入。声明、所有引用与 `.d.ts` 共用分配结果。唯一名称直接导出，禁止为了恢复原拼写额外生成 `export { finalName as originalName }`。导入方有局部冲突时才分配导入别名。稳定键来自声明身份和签名，不能依赖遍历顺序、元数据 token、绝对路径或 MVID。宿主类型的引用本身不会成为业务模块的导出。

无参 `[Chunk]` 按程序集、命名空间和 Portable PDB 源文档组织文件。同一文件的入口共用名称分配，重载族和初始化器按声明类型隔离。已绑定的 CIL 调用直达实现。外部入口按映射后的 JS 参数序列分组，存在多个组时才生成签名分派。

普通整数含 `long`、`ulong`、原生整数和 128 位整数，内部和对外均使用 `number`。显式 `BigInteger` 和 `SharpJs.Web.BigInt` 使用 `bigint`。`decimal` 在重载选择中归入 `Number`，实际参数、返回值和声明继续使用十进制载体。

**Solve problems through architecture. Avoid hardcoding wherever possible.** Apply this principle to new features, bug fixes, and refactoring across the repository.

**内联脚本优先于导入。** 能由原生表达式或已验证的 `[Snippet]`、`Op.Inline` 表达且保持求值顺序、次数、异常、身份和边界表示的操作，优先内联。只为仍需自举实现或共享运行时状态的操作保留 `import`。测试同时检查实际生成的表达式、导入集合和需要保留运行时语义的相邻反例。

- Follow [GOAL.md D6 and D8](GOAL.md) and the [ILAst optimization guide](docs/CIL-FIRST.md). Use one CIL → ILAst → ESTree pipeline for compilable managed code, including BCL bodies. Prefer a general transformation. Whitelist optimization is a required compiler stage. Run it on semantically resolved ILAst after general transformations and before ESTree lowering. Do not add any disable switch, including in tests. Extend coverage incrementally through declarations in the owning BCL modules outside the compiler. Never use the optimization index to prune reachability, reject a call, or emit JS through a separate path.
- Keep required host and runtime adaptations and explicit restrictions independent of optimizations. Use `Op.Reject` with a nonempty `Note` for explicit prohibitions. `Op.Discard` excludes a specific rewrite and retains the verified implementation. Consume only the built-in generated whitelist. No application-level registration or legacy contract decoding.
- Identify the semantic rule and the layer that owns it. Reuse existing metadata, contracts, and transformations first. If a contract cannot express the rule, extend it with the smallest reusable operation.
- Define each rule once. Declare necessary adapters and justified optimizations in their owning modules under [GOAL.md §8](GOAL.md). Share resolved identity, dispatch and representation facts across stages. Derive emission dependencies from the final IR.
- Use metadata identity, structured signatures, and typed IR to make decisions. Avoid guessing semantics from display strings, name fragments, or argument counts. Never special-case a test, sample, or expected output in production code.
- Keep unavoidable specification and protocol constants at the boundary that interprets them. Document why a special case is necessary and test both a matching case and a nearby case that must behave differently.
- During review, ask whether adding another overload or implementation would require editing several compiler stages. If so, fix the shared abstraction. Moving scattered checks into a constants file or a larger switch still leaves the underlying duplication.

## 代码组织与注释质量

以 Jazor 的编译器和绑定模块为质量参照。评审时，维护者应能从目录和命名找到规则的归属，从代码和附近的注释看懂设计依据、语义约束和修改风险。

- 按编译阶段和职责组织目录、类型与文件。入口负责串联流程，具体规则由对应组件维护。拆分 `partial` 时按语义主题命名，避免把无关逻辑堆进 `Helpers`、`Additional` 等文件。抽象应解决实际的重复或职责混杂。
- 为公共 API、核心内部类型和跨阶段协议写简洁的 XML 文档。用 `<summary>` 说明职责，用 `<remarks>` 解释必要的前置条件、输入输出约定、支持边界和失败行为。涉及多方协作时，写清谁产生数据、谁消费数据、双方必须遵守什么约定。
- 复杂转换、容易误用或回归的分支、异常处理和临时规避措施必须就近说明原因，指出改动可能破坏的可观察行为。重点关注求值顺序、副作用次数、别名与值复制、资源生命周期和异常传播。临时规避措施还应写明移除条件。
- 绑定和运行时模块应说明 .NET 与 JavaScript 在相关行为上的差异，以及所选映射如何处理这些差异。必要时给出最小示例，展示容易混淆的两个输入为何需要不同处理。
- 注释可自然混用中文和英文技术术语。保留准确的符号名，省略逐行复述和空泛的文件头。行为变更时同步修订或删除失效注释。生成代码的文档从声明或生成器维护。

## Project Structure

SharpJs compiles CIL to ES2022 modules. [GOAL.md](GOAL.md) defines the design, [ROADMAP.md](ROADMAP.md) tracks milestones and [HANDOFF.md](HANDOFF.md) records the current evidence and limits. See [docs/README.md](docs/README.md) for the full design and milestone index, [M14](docs/M14-REFACTOR.md) for the ownership of shared semantic rules, [M15](docs/M15-COMPILER.md) for overload contracts, compilation lifetimes and measurement inputs, and [M16](docs/M16-CONTRACTS.md) for the owning layer and checks for each rule. The [audit index](docs/AUDIT-REMEDIATION.md) maps findings to regression tests. Run `dotnet run --file scripts/csharp/audit-contracts.cs -c Release` to check direct signature fragments. Jazor provides contract and code quality examples.

- `SharpJsCompiler.Analyze` and `Compile` share one frontend in `src/SharpJs.Compiler`. Use `Analyze` for the CLI dependency report. Use `Compile` when producing files and read the same analysis from `CompilationResult.Reachability`. The session owns the module catalog (`Modules/`), binding table (`Bindings/`), reachability analysis (`Reachability/`) and method pipelines.
- `Metadata/` reads PE and signatures through System.Reflection.Metadata. `Ir/Decompiler` obtains ILSpy `ILFunction` trees. ILSpy owns stack merging and control flow recovery. Compile recovered trees even when ILSpy reports warnings. `Il/` records original instruction sites in ILSpy's reachable blocks for dependency discovery and binding. `Dispatching/` resolves method dispatch. `Ir/Verification` resolves site-specific type, address and target semantics. `Ir/Binding` projects verified operations by IL site. `Ir/ILAst` owns structured method IR and transformations. `Emit` lowers to ESTree and writes modules, declarations and source maps. `Artifacts` handles output and incremental builds.
- `SharpJs.Web` exposes `[Chunk]`, `[Wire]`, `[Snippet]`, `[String]`, `[Shape]`, `[Spread]`, `[Realm]` and `[Pack]`. The compiler interprets `[Realm]` and `[Pack]` only on host declarations in the verified `SharpJs.Web` assembly. Use `[Chunk(Import = "...")]` on static extern declarations for external ESM. The host resolves packages and the application deploys external files relative to the output root. Application projects reference only `SharpJs.Web`. Keep compiler, analyzer and bootstrap dependencies on the tooling side. Roslyn samples use [ApplicationReferences](tests/Infrastructure/ApplicationReferences.cs).
- Use `SharpJs.WebIDL.Generator` to regenerate from inventory. Declare BCL implementations and CIL operations in their owning modules under `SharpJs.BCL/module`. `SharpJs.BCL.Generator` produces the whitelist from metadata. Keep `BindingTable.Default` empty.
- Production builds use [SharpJs.Sdk](src/SharpJs.Sdk/) and [SharpJs.targets](src/SharpJs.Sdk/build/SharpJs.targets). The MSBuild task calls `ApplicationInput.Publish` in process. Keep CLI processes, switches, and test runtime discovery out of the SDK and compiler. Resolve implementation inputs from the project. Only tests and measurements may use [TestRuntime](tests/Infrastructure/TestRuntime.cs) to match their CoreCLR reference.
- `SharpJs.Analyzer` is a standalone netstandard2.0 Roslyn analyzer registered by the SDK. `SharpJs.NodeHost` embeds LibNode. Windows executables embedding it set `<CETCompat>false</CETCompat>`. Shared settings live in `src/Directory.Build.props`.
- `tests/` contains xUnit v3 compiler and analyzer suites, differential projects with complete source and golden files in `corpus/`, plus IL reader, language, large application and library comparisons in `conformance/`. See `scripts/csharp/` and the CI workflow for the corresponding checks.

The rest of the previous goal's material (object-graph analyzer, Lean proofs, release-trace checker, old plans) was discarded on 2026-12-21 and survives only in Git history (commit `e5f5845`). Do not restore it or cite its numbers as evidence for the current milestones.

## Local Development

`global.json` sets .NET SDK `11.0.101` as the baseline with `latestMinor` roll-forward. From the repository root:

- Build the full solution: `dotnet build SharpJs.slnx -c Release` (maintain `SharpJs.slnx` by hand; SDK 11's `dotnet sln add` auto-adds referenced projects and fails if they are also listed explicitly).
- Run the regression tests (native MTP v2 via `global.json`): `dotnet test --solution SharpJs.slnx -c Release --no-build`.
- Run the IL-reader corpus self-check: `dotnet run --project tests/conformance/il-reader/corpus/SyntaxCases -c Release --no-build`. The three corpus projects reference each other by relative path (`GraphCases` is referenced under the alias `samples`), so keep them side by side.
- Run IL-reader conformance (uses `Microsoft.NETCore.ILDAsm` restored by RID, or override via `--ildasm=<path>` / `ILDASM`): `dotnet run --project tests/conformance/il-reader/IlReaderConformance -c Release --no-build -- <dll>...`.
- Run the differential runner (CoreCLR and LibNode): `dotnet run --project tests/differential/Differential -c Release --no-build -- run --no-build`.
- To exercise the SDK from local packages, follow the [sample](README.md#快速开始). Verify build, publish, incremental rebuilds and clean with [SdkIntegrationTests](tests/SharpJs.Compiler.Tests/SdkIntegrationTests.cs).
- The test CLI lives in `tests/SharpJs.Cli`. Use `dotnet run --project tests/SharpJs.Cli -c Release --no-build -- il <dll>`, `scan <dll>`, or `emit <dll> --out <dir>`. Supply explicit implementation directories via repeated `--ref <dir>` and restored assets via `--assets <project.assets.json>` with `--tfm` and `--rid` as needed.
- Generate binding scaffolds separately with `dotnet run --project scripts/SharpJs.Manifest -c Release --no-build -- <typeName>... --out <dir> [--dll <path>] [--ref <dir>]... [--include-inherited]`.
- Use CLR metadata names for `SharpJs.Manifest`. By default it lists declared members including explicit interface implementations. Inherited rows retain the declaring base and substituted arguments. Maintain the selected scaffolds inside `SharpJs.BCL`. Compile the internal contracts in `SharpJs.BCL/Contracts` once, in `SharpJs.BCL`. The compiler, generator and internal tests share these types through friend access. Do not link contract source files or select a namespace by build symbol. Never distribute the contract to applications or use application attributes to identify a producer. See [binding workflow](docs/JAZOR-ECMASCRIPT-REUSE.md#生成绑定骨架) and [manifest tests](tests/SharpJs.Compiler.Tests/BindingManifestTests.cs).

- Do not create or use PowerShell (`.ps1`) scripts for repo tooling, bulk edits, or one-off automation; use file-based C# single-file apps (`dotnet <script>.cs` or `dotnet run --file <script>.cs` on .NET SDK 11, placed outside `.csproj` directories) instead, and remove temporary scripts when done.

Observed toolchain: .NET SDK 11.0.101, in-process `Microsoft.JavaScript.LibNode` 26.3.28 (Node.js 26.15.0) via `SharpJs.NodeHost` (only `pnpm` install of WebRef collector deps needs `pnpm`). Target baseline: `net11.0`. Use `grep -n '^##' GOAL.md` to locate sections. Preview Markdown changes to check tables and code blocks.

## Documentation and Coding Style

Keep `GOAL.md`, `ROADMAP.md`, `HANDOFF.md`, and `README.md` in Chinese; `README.en.md` mirrors `README.md`. Preserve the identifiers (D*, O*, M*, SJS*, section numbers) so reviewers can trace work to decisions and acceptance criteria. Mark anything unbuilt as such ("未开始", "待接入"), and never record a result that was not run.

For C# samples use fenced `csharp` blocks, four-space indentation, PascalCase for types and methods, and camelCase for locals, following GOAL Appendix A. Use `js` and `ts` fences for emitted output and declarations. No formatter or linter is configured.

## Testing and Verification

差分测试默认逐项对照 CoreCLR。由基础类型表示引起的固有差异，须记录具体输入、原因和两端的独立预期，并验证重合范围内的相邻用例。不得用全局容差或跳过断言来掩盖错译。

Verification is defined in GOAL §10 and tracked in [ROADMAP.md](ROADMAP.md): two-way differential (CoreCLR vs SharpJs under Node), independent ildasm comparison, IL byte round trips and ILSpy structure checks, module-graph isomorphism, `.d.ts` consistency, loud failure, TLA-in-cycle, per-API binding differentials, and targeted/fuzz tests added per milestone.

- Two rules must become CI assertions: a TLA module inside a dependency cycle is a compile-time diagnostic, never a deadlock artifact; every binding row earns its relaxation through per-API differential cases.
- For D6, capture the verified ILAst before rewriting. Check the intended overload, a nearby non-match, blocking diagnostics, evaluation order, and results against CoreCLR. Verify readable JS structure, total size including dependencies, or measured performance against the previous declaration set. Run the differential suite with and without Source Maps.
- Determinism: the same input must produce byte-identical output on re-runs.
- Each experiment records input versions, toolchain, commands, results, known limits, and anything not run.

## Commits and Pull Requests

Prefer short imperative subjects such as `Rename SharpJs.Cil to SharpJs.Compiler`. In pull requests, identify the affected milestone or decision, explain the trade-off, link related issues when available, and report verification results and remaining uncertainties.
