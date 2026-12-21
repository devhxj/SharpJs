# Disguiser

**Disguiser** is an independent **CIL→JavaScript compiler** (referencing [Jazor](https://github.com/devhxj/Jazor) for its `[ECMAScriptModule]` contract). After `dotnet build` produces the implementation assembly, Disguiser reads CIL metadata and IL method bodies directly, treats static classes marked with `[ECMAScriptModule]` as module units, performs closed-world compilation, and emits **ES2022 ES Modules (`.js`) with companion type declarations (`.d.ts`)**. The design is in [GOAL.md](GOAL.md) (v0.5, Chinese); milestones and verification commands are in [ROADMAP.md](ROADMAP.md) (Chinese).

The repository's earlier research on C# object graphs and compile-time memory release has been discarded, except for a C# 15 syntax corpus kept as input for IL reader comparison.

## Goals

1. Compile implementation assemblies (DLLs) into semantically correct, ES2022 modules verified by CoreCLR-vs-Node two-way differential testing.
2. The module unit is an `[ECMAScriptModule("path.js")]` static class; the export surface follows C# visibility.
3. Closed world: only reachable code enters the output; generics are monomorphized.
4. SDK experience: emit artifacts after `dotnet build` to the paths given by the attribute, with incremental builds.
5. Deterministic output: the same input yields byte-identical output.
6. Artifacts are `.js` plus a companion `.d.ts`: JS consumers import directly with zero build step, TS consumers get full types.

## Non-Goals

- Runtime assembly loading and `Reflection.Emit`.
- Shared-memory managed threads; blocking-over-async.
- Unverifiable IL and raw pointers outside the supported patterns.
- Full desktop .NET compatibility. APIs that are neither mapped nor IL-compilable fail loudly.

`dynamic`, expression-tree `Compile()`, member-level reflection, and Lean 4 formal proofs are outside the core M0–M5 path. See [GOAL.md](GOAL.md) §2.

## Core Design Decisions

| ID | Decision |
|---|---|
| D1 | Class as module: the entry is a static class with `[ECMAScriptModule("path.js")]` |
| D2 | Reject `[JSExport]`/`[JSImport]` as the contract |
| D3 | Attributes outside the vocabulary are inert; failures must be loud |
| D4 | Output standard is ES2022 ESM |
| D5 | Marshalling contract is owned here, correctness-first (for example `long` defaults to BigInt) |
| D6 | The binding mechanism is the boundary extension point |
| D7 | Closed world plus generic monomorphization |
| D8 | Metadata layer: `System.Reflection.Metadata` plus a custom IL reader |
| D9 | Artifacts are `.js` + `.d.ts`, not TS |

## Milestones

| Milestone | Status | Scope |
|---|---|---|
| M0 | Done | S.R.M metadata layer + IL reader + root scan + reachability closure |
| M1 | Done | Typed stack-slot IR → `.js`/`.d.ts`; `Greetings` and `TwoModules` end-to-end |
| M2 | Done | Full numeric coverage + `struct` cloning/`byref` + minimal RTA + internal classes + property export |
| M3 | Done | Exception regions (two-pass ECMA-335 state machine) + `filter`/`fault`/`rethrow`/`leave` + `Error.cause` |
| M4 | Done | `async` state machine + delegates + generic monomorphization + TLA-in-cycle diagnostics (`DSG0013`) |
| M5 | Done | High-frequency BCL binding table (41 rows) + per-API diff hard rule + loud failure + incremental MSBuild task |

See [ROADMAP.md](ROADMAP.md) for acceptance criteria and commands.

## Example

```csharp
using ECMAScript;

[ECMAScriptModule("features/greetings.js")]
public static class Greetings
{
    public static string Create(string name) => $"Hello, {name}";
}
```

Output `features/greetings.js` with its companion `features/greetings.d.ts`:

```js
import { String_Concat2 } from "../runtime.mjs";
export function Create(name) {
  return String_Concat2("Hello, ", name);
}
```

```ts
export function Create(name: string): string;
```

See [GOAL.md](GOAL.md) Appendices A and B for more.

## Repository Layout

```
Disguiser/
├── Disguiser.slnx           # Solution (Compiler / Verification / Corpus, 15 projects)
├── global.json              # Pins .NET SDK 11.0.100
├── GOAL.md                  # Design document v0.5 (O1–O8 closed, 7 boundary contracts pinned)
├── ROADMAP.md               # Streamlined roadmap (M0–M5, acceptance, commands)
├── HANDOFF.md               # Handoff: current state, progress, and next steps
├── AGENTS.md                # Repository guidelines
├── src/
│   ├── Directory.Build.props # Shared compiler props (net11.0 / C# 15 / TreatWarningsAsErrors)
│   ├── Disguiser.Cil/       # Compiler library: metadata, IL reader, reachability, IR, JS/.d.ts emit
│   └── Disguiser.Cil.Cli/   # CLI tool disguiser (il / scan / emit)
├── tests/                   # Verification directory (created on demand, YAGNI)
│   ├── Disguiser.Cil.Tests/ # Regression, unit & numeric fuzz tests (xUnit v3, 52 cases)
│   ├── corpus/              # Differential corpora (greetings, two-modules, numerics-and-objects, exceptions, async-delegates-generics, bcl-bindings, extensions)
│   ├── differential/        # Two-way differential runner (CoreCLR vs Node green)
│   └── conformance/il-reader/
│       ├── IlReaderConformance/  # Dual-oracle conformance runner (ildasm + ILSpy)
│       └── corpus/               # IL reader corpus (three C# projects)
└── LICENSE
```

## Status

**Core milestones M0–M5, array instructions, `decimal`/async extensions, `Span`/`ReadOnlySpan`/`InlineArray`/`StringComparer`/`Index`/`Range`, and the CI workflow are all complete**. `Disguiser.Cil` (incl. `build/Disguiser.targets`), the `disguiser` CLI (`il` / `scan` / `emit --assets --incremental`), `Disguiser.Cil.Tests` (52 passing cases incl. both CI hard rules and real `dotnet build` incremental verification), `.github/workflows/ci.yml`, `IlReaderConformance` (10-DLL dual oracles, 868 methods, 13442 instructions, 173 exception regions), and `Differential` (7 corpora, 213 steps, CoreCLR vs Node green, exit code `0`) are all verified. Start with [HANDOFF.md](HANDOFF.md).

## Environment

| Tool | Purpose | Baseline |
|---|---|---|
| .NET SDK | Build corpora, compiler, and harnesses | `global.json` pins `11.0.100`; target TFM is `net11.0` |
| Node | Run the emitted ESM | LTS 22+ |
| ildasm | IL reader oracle (alongside ILSpy) | Auto-detected or passed via `--ildasm=` / `ILDASM` |

## License

MIT. See [LICENSE](LICENSE).
