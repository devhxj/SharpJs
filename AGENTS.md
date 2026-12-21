# Repository Guidelines

## Project Structure

The repository builds **Disguiser**, an independent CIL→JavaScript compiler described in the root [GOAL.md](GOAL.md) (v0.5; Jazor is only an external reference for module contracts). GOAL.md is the single design authority: §3 holds decisions D1–D9, §5 the compiler pipeline and typed stack-slot IR, §6 the semantic checklist, §10 verification, and §11 closed items O1–O8. [ROADMAP.md](ROADMAP.md) tracks milestones M0–M5, acceptance criteria, and commands (it replaces the former `plan/00–13` files). [HANDOFF.md](HANDOFF.md) records the current state and next steps.

`Disguiser.slnx` organizes the repository into three solution folders:
- `src/`: `Disguiser.Cil` (S.R.M metadata layer, custom IL reader, root scanner, reachability analyzer with binding truncation and minimal RTA, typed stack-slot IR/CFG, 36-row BCL binding live table, ES2022 JS/`__types.js`/`.d.ts`/`runtime.mjs` emitter, `ProjectAssetsReader`/`IncrementalCache`/`build/Disguiser.targets`, diagnostics `DSG0001`–`DSG0013`) and `Disguiser.Cil.Cli` (`disguiser`, commands `il`, `scan`, and `emit`). Shared compiler settings live in `src/Directory.Build.props` (`net11.0`, C# 15, `TreatWarningsAsErrors=true`).
- `tests/`: created on demand (YAGNI). Currently present: `tests/Disguiser.Cil.Tests` (xUnit v3 unit, regression, numeric fuzz, CI hard rules, and MSBuild incremental tests), `tests/conformance/il-reader/IlReaderConformance` (dual-oracle checker against `ildasm` and `ICSharpCode.Decompiler`), `tests/conformance/il-reader/corpus/` (three C# projects kept from the previous goal), `tests/differential/Differential` (two-way CoreCLR vs Node differential runner with isomorphism, `.d.ts`, and determinism checks), and `tests/corpus/` (`greetings`, `two-modules`, `numerics-and-objects`, `exceptions`, `async-delegates-generics`, `bcl-bindings`, `extensions`).

The rest of the previous goal's material (object-graph analyzer, Lean proofs, release-trace checker, old plans) was discarded on 2026-12-21 and survives only in Git history (commit `e5f5845`). Do not restore it or cite its numbers as evidence for the current milestones.

## Local Development

`global.json` pins .NET SDK `11.0.100`. From the repository root:

- Build the full solution: `dotnet build Disguiser.slnx -c Release` (maintain `Disguiser.slnx` by hand; SDK 11's `dotnet sln add` auto-adds referenced projects and fails if they are also listed explicitly).
- Run the M0 regression tests: `dotnet test Disguiser.slnx -c Release --no-build`.
- Run the IL-reader corpus self-check: `dotnet run --project tests/conformance/il-reader/corpus/SyntaxCases -c Release --no-build`. The three corpus projects reference each other by relative path (`GraphCases` is referenced under the alias `samples`), so keep them side by side.
- Run IL-reader conformance (requires `ildasm.exe` via auto-detection, `--ildasm=<path>`, or `ILDASM`): `dotnet run --project tests/conformance/il-reader/IlReaderConformance -c Release --no-build -- <dll>...`.
- Run the differential runner (CoreCLR leg): `dotnet run --project tests/differential/Differential -c Release --no-build -- run --no-build`.
- Inspect IL, scan reachability, or emit JS/`.d.ts` with the CLI: `dotnet run --project src/Disguiser.Cil.Cli -c Release --no-build -- il <dll>`, `... -- scan <dll> [--ref <dir>]... [--framework] [--verbose] [--out <file>]`, or `... -- emit <dll> --out <dir> [--ref <dir>]... [--assets <project.assets.json>] [--framework] [--incremental]`.

Observed toolchain: .NET SDK 11.0.100, Node v26.13.1. Target baselines: `net11.0` and Node 22+. Use `grep -n '^##' GOAL.md` to locate sections. Preview Markdown changes to check tables and code blocks.

## Documentation and Coding Style

Keep `GOAL.md`, `ROADMAP.md`, `HANDOFF.md`, and `README.md` in Chinese; `README.en.md` mirrors `README.md`. Preserve the identifiers (D*, O*, M*, DSG*, section numbers) so reviewers can trace work to decisions and acceptance criteria. Mark anything unbuilt as such ("未开始", "待接入"), and never record a result that was not run.

For C# samples use fenced `csharp` blocks, four-space indentation, PascalCase for types and methods, and camelCase for locals, following GOAL Appendix A. Use `js` and `ts` fences for emitted output and declarations. No formatter or linter is configured.

## Testing and Verification

Verification is defined in GOAL §10 and tracked in [ROADMAP.md](ROADMAP.md): two-way differential (CoreCLR vs Disguiser under Node), IL reader comparison against ILSpy/ildasm, module-graph isomorphism, `.d.ts` consistency, loud failure, TLA-in-cycle, per-API binding differentials, and targeted/fuzz tests added per milestone.

- Two rules must become CI assertions: a TLA module inside a dependency cycle is a compile-time diagnostic, never a deadlock artifact; every binding row earns its relaxation through per-API differential cases.
- Determinism: the same input must produce byte-identical output on re-runs.
- Each experiment records input versions, toolchain, commands, results, known limits, and anything not run.

## Commits and Pull Requests

Prefer short imperative subjects such as `Rename Jazor.Cil to Disguiser.Cil`. In pull requests, identify the affected milestone or decision, explain the trade-off, link related issues when available, and report verification results and remaining uncertainties.
