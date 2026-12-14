# Repository Guidelines

## Project Structure

Disguiser is in the design phase. The root [GOAL.md](GOAL.md) describes a proposed compiler for producing native programs from C# 15 without requiring a garbage collector. Section 1 ranks goals G0–G5, sections 2–4 define evaluation criteria, and section 5 outlines the first experiments. There are no source, test, or asset directories yet.

## Local Development

No build, run, or test commands are configured. From the repository root, use `grep -n '^##' GOAL.md` to locate relevant sections. Preview Markdown changes to check tables, equations, and code blocks. When adding a prototype, document its prerequisites and exact build, run, and verification commands alongside it.

## Documentation and Coding Style

Keep edits to `GOAL.md` in Chinese. Preserve numbered headings and goal identifiers so reviewers can trace proposals to their acceptance criteria. Label experimental features clearly.

Follow the C# example in section 2.2. Use fenced `csharp` blocks, four-space indentation, braces on separate lines, PascalCase for types and methods, and camelCase for locals. No formatter or linter is configured.

## Testing and Verification

No test framework or coverage threshold is configured. Use the cyclic graph in section 2.2 as a starting point for memory model experiments.

- If the compiler accepts the example, verify that `Run()` returns `42`, `alias` and `root` refer to the same object, and live allocations stay bounded across repeated calls.
- Add a case that stores `alias` in a static field. Explain how the lifetime changes or where the compiler diagnoses the conflict.
- For Lean 4 proofs, record assumptions, covered compiler stages, and reproduction steps. Accepted proofs must pass kernel checks without `sorry` or axioms that assume the conclusion.

## Commits and Pull Requests

This workspace has no Git history to establish a commit convention. Prefer short imperative subjects such as `Clarify G1 cleanup on exceptional exits`. In pull requests, identify the affected goal, explain the trade-off, link related issues when available, and report verification results and remaining uncertainties.
