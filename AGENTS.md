# Repository Guidelines

## Project Structure

The repository's goal is the Jazor CIL→JavaScript backend described in the root [GOAL.md](GOAL.md) (v0.3). GOAL.md is the single design authority: §3 holds decisions D1–D9, §5 the compiler pipeline, §6 the semantic checklist, §10 the verification system, §11 the Lean 4 stages L0–L3, §12 milestones M0–M7+, and §13 open items O1–O10. [plan/README.md](plan/README.md) indexes plans 00–13 by milestone, and [HANDOFF.md](HANDOFF.md) records the current state and next steps.

No compiler source exists yet. `tests/` follows the layout in GOAL §10; so far it holds only the IL-reader corpus under `tests/conformance/il-reader/corpus/` (three C# projects kept from the previous goal). The remaining verification directories are created by [plan 00](plan/00-verification-baseline.md).

The rest of the previous goal's material (object-graph analyzer, Lean proofs, release-trace checker, plans) was discarded on 2026-12-21 and survives only in Git history (commit `e5f5845`). Do not restore it or cite its numbers as evidence for the current milestones.

## Local Development

The only buildable code is the IL-reader corpus. From the repository root run `dotnet build tests/conformance/il-reader/corpus/SyntaxCases -c Release`, then `dotnet run --project tests/conformance/il-reader/corpus/SyntaxCases -c Release --no-build`. It needs .NET SDK 11.0.100 and a NuGet restore. The three projects reference each other by relative path (`GraphCases` is referenced under the alias `samples`), so keep them side by side.

Observed toolchain: .NET SDK 11.0.100, Node v26.13.1; Lean is not on `PATH`. GOAL sets a Node 22+ test baseline; the TFM baseline is open (O8). Use `grep -n '^##' GOAL.md` to locate sections. When a plan's prototype lands, record its prerequisites and exact build, run, and verification commands in that plan. Preview Markdown changes to check tables and code blocks.

## Documentation and Coding Style

Keep `GOAL.md`, `HANDOFF.md`, `README.md` and `plan/` in Chinese; `README.en.md` mirrors `README.md`. Preserve the identifiers (D*, O*, M*, L*, section numbers) so reviewers can trace plans to decisions and acceptance criteria. Mark anything unbuilt or undecided as such ("未开始", "待建立", "提案"), and never record a result that was not run.

For C# samples use fenced `csharp` blocks, four-space indentation, PascalCase for types and methods, and camelCase for locals, following GOAL Appendix A. Use `js` and `ts` fences for emitted output and declarations. No formatter or linter is configured.

## Testing and Verification

Verification is defined in GOAL §10 and built up by [plan 00](plan/00-verification-baseline.md): three-way differential (CoreCLR vs Jazor-Roslyn vs Jazor-CIL under Node), IL reader comparison against ILSpy/ildasm, fuzzing, module-graph isomorphism, loud failure, `.d.ts` consistency, TLA-in-cycle, and per-API binding differentials.

- Two rules must become CI assertions: a TLA module inside a dependency cycle is a compile-time diagnostic, never a deadlock artifact; every binding row earns its relaxation through per-API differential cases.
- Determinism: the same input must produce byte-identical output on re-runs.
- For Lean 4 proofs, record assumptions, covered compiler stages, and reproduction steps. Accepted proofs must pass kernel checks without `sorry` or axioms that assume the conclusion.
- Each experiment records input versions, toolchain, commands, results, known limits, and anything not run.

## Commits and Pull Requests

Prefer short imperative subjects such as `Add IL reader conformance corpus`. In pull requests, identify the affected milestone, decision, or open item, explain the trade-off, link related issues when available, and report verification results and remaining uncertainties.
