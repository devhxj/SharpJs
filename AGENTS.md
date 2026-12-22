# Repository Guidelines

## Project Structure

The repository builds **SharpJs**, an independent CIL→JavaScript compiler described in the root [GOAL.md](GOAL.md) (v0.5; Jazor is only an external reference for module contracts). GOAL.md is the single design authority: §3 holds decisions D1–D9, §5 the compiler pipeline and typed stack-slot IR, §6 the semantic checklist, §10 verification, and §11 closed items O1–O8. [ROADMAP.md](ROADMAP.md) tracks milestones M0–M5, acceptance criteria, and commands (it replaces the former `plan/00–13` files). [HANDOFF.md](HANDOFF.md) records the current state and next steps.

`SharpJs.slnx` organizes the repository into three solution folders:
- `src/`: `SharpJs.Analyzer` (standalone `netstandard2.0` Roslyn IDE pre-diagnostic analyzer covering `SJS0001`–`SJS0003`, `SJS0007`–`SJS0009`, and `SJS0014`; keeps `SharpJs.Compiler` Roslyn-free; registered by `build/SharpJs.targets`), `SharpJs.NodeHost` (in-process `Microsoft.JavaScript.NodeApi` 0.9.47 + `Microsoft.JavaScript.LibNode.*` 26.3.28 host library; zero local `node` CLI dependency; Windows host executables/tests embedding it set `<CETCompat>false</CETCompat>`), `SharpJs.Web` (ES2022 JS host projections + full WebIDL bindings in `namespace SharpJs.Web;` including sub-namespaces `CSS`/`GPUBufferUsage`/`WebAssembly`/`TestUtils`, 14 `internal/*.cs` files + `webidl/webidl.inventory.json` + 22 generated `webidl/generate/**/*.cs` files from 332 WebIDL specs, plus `SharpJs.Web` contract types `BindingOp`/`[ESImport]`/`[ESInline]` (on `Method | Constructor`)/`[ESBinding]`/`[ESBindingType]`/`[ESHost]`/`[ESName]`; `[ESModule]` uses the same `SharpJs.Web` namespace and is defined in `SharpJs.Compiler`), `SharpJs.WebIDL.Generator` (`sharpjs-webidl`, pure-.NET `--from-inventory` emitter + embedded LibNode 26 WebRef collector), `SharpJs.Bindings.Core` (10 Jazor-aligned `module/*Module.cs` files hosting all **88** core BCL bindings over `SharpJs.Web` with `_<16-hex-sha256>` method names), `SharpJs.Compiler` (S.R.M metadata layer, custom IL reader, root scanner, `BindingScanner`, `BindingManifestGenerator`, `SignatureTemplate`, reachability analyzer with binding truncation and minimal RTA, typed stack-slot IR/CFG, empty `BindingTable.Default` (0 hand-written JS BCL strings), ES2022 JS/`__bindings.js`/`__types.js`/`.d.ts`/`runtime.mjs` emitter, `ProjectAssetsReader`/`IncrementalCache`/`build/SharpJs.targets`, diagnostics `SJS0001`–`SJS0013`), and `SharpJs.Cli` (`sharpjs`, commands `il`, `scan`, `emit`, and `manifest`). Shared compiler settings live in `src/Directory.Build.props` (`net11.0`, C# 15, `TreatWarningsAsErrors=true`).
- `tests/`: created on demand (YAGNI). Currently present: `tests/SharpJs.Analyzer.Tests` (xUnit v3 Roslyn analyzer tests), `tests/SharpJs.Compiler.Tests` (xUnit v3 unit, regression, numeric fuzz, CI hard rules, and MSBuild incremental tests), `tests/conformance/il-reader/IlReaderConformance` (dual-oracle checker against `ildasm` and `ICSharpCode.Decompiler`), `tests/conformance/il-reader/corpus/` (three C# projects kept from the previous goal), `tests/differential/Differential` (two-way CoreCLR vs Node differential runner with isomorphism, `.d.ts`, and determinism checks), and `tests/corpus/` (`greetings`, `two-modules`, `numerics-and-objects`, `exceptions`, `async-delegates-generics`, `bcl-bindings`, `extensions`).

The rest of the previous goal's material (object-graph analyzer, Lean proofs, release-trace checker, old plans) was discarded on 2026-12-21 and survives only in Git history (commit `e5f5845`). Do not restore it or cite its numbers as evidence for the current milestones.

## Local Development

`global.json` pins .NET SDK `11.0.100`. From the repository root:

- Build the full solution: `dotnet build SharpJs.slnx -c Release` (maintain `SharpJs.slnx` by hand; SDK 11's `dotnet sln add` auto-adds referenced projects and fails if they are also listed explicitly).
- Run the regression tests (native MTP v2 via `global.json`): `dotnet test --solution SharpJs.slnx -c Release --no-build`.
- Run the IL-reader corpus self-check: `dotnet run --project tests/conformance/il-reader/corpus/SyntaxCases -c Release --no-build`. The three corpus projects reference each other by relative path (`GraphCases` is referenced under the alias `samples`), so keep them side by side.
- Run IL-reader conformance (requires `ildasm.exe` via auto-detection, `--ildasm=<path>`, or `ILDASM`): `dotnet run --project tests/conformance/il-reader/IlReaderConformance -c Release --no-build -- <dll>...`.
- Run the differential runner (CoreCLR leg): `dotnet run --project tests/differential/Differential -c Release --no-build -- run --no-build`.
- Inspect IL, scan reachability, emit JS/`.d.ts`, or generate binding manifests with the CLI: `dotnet run --project src/SharpJs.Cli -c Release --no-build -- il <dll>`, `... -- scan <dll> [--ref <dir>]... [--binding <dll>]... [--framework] [--verbose] [--out <file>]`, `... -- emit <dll> --out <dir> [--ref <dir>]... [--binding <dll>]... [--assets <project.assets.json>] [--framework] [--incremental]`, or `... -- manifest <typeName>... --out <dir> [--dll <path>] [--ref <dir>]... [--binding <dll>]... [--framework]`.

- Do not create or use PowerShell (`.ps1`) scripts for repo tooling, bulk edits, or one-off automation; use file-based C# single-file apps (`dotnet <script>.cs` or `dotnet run --file <script>.cs` on .NET SDK 11, placed outside `.csproj` directories) instead, and remove temporary scripts when done.

Observed toolchain: .NET SDK 11.0.100, in-process `Microsoft.JavaScript.LibNode` 26.3.28 (Node.js 26.15.0) via `SharpJs.NodeHost` (only `pnpm` install of WebRef collector deps needs `pnpm`). Target baseline: `net11.0`. Use `grep -n '^##' GOAL.md` to locate sections. Preview Markdown changes to check tables and code blocks.

## Documentation and Coding Style

Keep `GOAL.md`, `ROADMAP.md`, `HANDOFF.md`, and `README.md` in Chinese; `README.en.md` mirrors `README.md`. Preserve the identifiers (D*, O*, M*, SJS*, section numbers) so reviewers can trace work to decisions and acceptance criteria. Mark anything unbuilt as such ("未开始", "待接入"), and never record a result that was not run.

For C# samples use fenced `csharp` blocks, four-space indentation, PascalCase for types and methods, and camelCase for locals, following GOAL Appendix A. Use `js` and `ts` fences for emitted output and declarations. No formatter or linter is configured.

## Testing and Verification

Verification is defined in GOAL §10 and tracked in [ROADMAP.md](ROADMAP.md): two-way differential (CoreCLR vs SharpJs under Node), IL reader comparison against ILSpy/ildasm, module-graph isomorphism, `.d.ts` consistency, loud failure, TLA-in-cycle, per-API binding differentials, and targeted/fuzz tests added per milestone.

- Two rules must become CI assertions: a TLA module inside a dependency cycle is a compile-time diagnostic, never a deadlock artifact; every binding row earns its relaxation through per-API differential cases.
- Determinism: the same input must produce byte-identical output on re-runs.
- Each experiment records input versions, toolchain, commands, results, known limits, and anything not run.

## Commits and Pull Requests

Prefer short imperative subjects such as `Rename SharpJs.Cil to SharpJs.Compiler`. In pull requests, identify the affected milestone or decision, explain the trade-off, link related issues when available, and report verification results and remaining uncertainties.
