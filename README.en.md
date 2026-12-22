# SharpJs

**SharpJs** is an independent **CIL→JavaScript compiler** (referencing [Jazor](https://github.com/devhxj/Jazor) for its class-as-module contract). After `dotnet build` produces the implementation assembly, SharpJs reads CIL metadata and IL method bodies directly, treats static classes marked with `[ESModule]` as module units, performs closed-world compilation, and emits **ES2022 ES Modules (`.js`) with companion type declarations (`.d.ts`)**. The design is in [GOAL.md](GOAL.md) (v0.5, Chinese); milestones and verification commands are in [ROADMAP.md](ROADMAP.md) (Chinese).

The repository's earlier research on C# object graphs and compile-time memory release has been discarded, except for a C# 15 syntax corpus kept as input for IL reader comparison.

## Goals

1. Compile implementation assemblies (DLLs) into semantically correct, ES2022 modules verified by CoreCLR-vs-Node two-way differential testing.
2. The module unit is an `[ESModule("path.js")]` static class; the export surface follows C# visibility.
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
| D1 | Class as module: the entry is a static class with `[ESModule("path.js")]` |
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
| M4 | Done | `async` state machine + delegates + generic monomorphization + TLA-in-cycle diagnostics (`SJS0013`) |
| M5 | Done | High-frequency BCL binding table (all 88 core bindings migrated to `SharpJs.Bindings.Core` over `SharpJs.Web` host projections; `BindingTable.Default` is empty) + per-API diff hard rule + loud failure + incremental MSBuild task |

See [ROADMAP.md](ROADMAP.md) for acceptance criteria and commands.

## Example

```csharp
using SharpJs.Web;

[ESModule("features/greetings.js")]
public static class Greetings
{
    public static string Create(string name) => $"Hello, {name}";
}
```

Output `features/greetings.js` with its companion `features/greetings.d.ts`:

```js
import { _ed4005d0c4e10889 } from "../__bindings.js";
export function Create(name) {
  return _ed4005d0c4e10889("Hello, ", name);
}
```

```ts
export function Create(name: string): string;
```

See [GOAL.md](GOAL.md) Appendices A and B for more.

## Repository Layout

```
SharpJs/
├── SharpJs.slnx           # Solution (Compiler / Verification / Corpus, 21 projects)
├── global.json              # Pins .NET SDK 11.0.100
├── GOAL.md                  # Design document v0.5 (O1–O8 closed, 7 boundary contracts pinned)
├── ROADMAP.md               # Streamlined roadmap (M0–M5, acceptance, commands)
├── HANDOFF.md               # Handoff: current state, progress, and next steps
├── AGENTS.md                # Repository guidelines
├── src/
│   ├── Directory.Build.props # Shared compiler props (net11.0 / C# 15 / TreatWarningsAsErrors)
│   ├── SharpJs.Analyzer/  # Standalone netstandard2.0 Roslyn IDE pre-diagnostic analyzer (SJS0001–SJS0003 / SJS0007–SJS0009 / SJS0014)
│   ├── SharpJs.NodeHost/  # In-process Microsoft LibNode 26 host library (no local node required; Windows host projects set CETCompat=false)
│   ├── SharpJs.Web/       # ES2022 host projections (14 internal/*.cs) + full WebIDL bindings (22 generated files) + 7 contract attributes ([ESModule] lives in SharpJs.Compiler)
│   ├── SharpJs.WebIDL.Generator/ # WebIDL inventory collector & [ESHost]/[ESInline]/[ESName] generator (sharpjs-webidl)
│   ├── SharpJs.Bindings.Core/ # Declarative/self-hosted bindings (10 module/*Module.cs files, all 88 core bindings)
│   ├── SharpJs.Compiler/       # Compiler library: metadata, IL reader, reachability, binding scanner, IR, JS/.d.ts emit
│   └── SharpJs.Cli/   # CLI tool sharpjs (il / scan / emit / manifest)
├── tests/                   # Verification directory (created on demand, YAGNI)
│   ├── SharpJs.Analyzer.Tests/ # Roslyn analyzer unit tests (xUnit v3, 8 cases)
│   ├── SharpJs.Compiler.Tests/ # Regression, unit & numeric fuzz tests (xUnit v3, 62 cases)
│   ├── corpus/              # Differential corpora (greetings, two-modules, numerics-and-objects, exceptions, async-delegates-generics, bcl-bindings, extensions)
│   ├── differential/        # Two-way differential runner (CoreCLR vs Node green)
│   └── conformance/il-reader/
│       ├── IlReaderConformance/  # Dual-oracle conformance runner (ildasm + ILSpy)
│       └── corpus/               # IL reader corpus (three C# projects)
└── LICENSE
```

## Status

**Core milestones M0–M5, array instructions, `decimal`/async extensions, `Span`/`ReadOnlySpan`/`InlineArray`/`StringComparer`/`Index`/`Range`, `HashSet<T>`/`StringBuilder`/`Stack<T>`/`Queue<T>`, unified `namespace SharpJs.Web;` ES2022 host projections and contract attributes, `SharpJs.WebIDL.Generator` (332 WebIDL specs, 22 generated files emitting `[ESHost]`/`[ESInline]`/`[ESName]`), full migration of all 88 core BCL bindings into 10 `SharpJs.Bindings.Core/module/*Module.cs` files (`BindingTable.Default` is now empty; `_<hash>` naming, `__bindings.js` JSDoc, and `sharpjs manifest` scaffold generator), and the CI workflow are all complete**. `SharpJs.Analyzer` (standalone `netstandard2.0` Roslyn IDE pre-diagnostics wired via `SharpJs.targets`, keeping `SharpJs.Compiler` Roslyn-free), `SharpJs.Web`, `SharpJs.WebIDL.Generator`, `SharpJs.Bindings.Core`, `SharpJs.Compiler` (incl. `build/SharpJs.targets`), the `sharpjs` CLI (`il` / `scan` / `emit --binding --assets --incremental` / `manifest`), `SharpJs.Analyzer.Tests` (8 passing cases), `SharpJs.Compiler.Tests` (62 passing cases incl. both CI hard rules, 88 active bindings, WebIDL `URL`/`Headers`/`WindowRef.Fetch` inline emit, `SharpJs.Web` inline constructors/properties/globals, `Alias`/`Inline`/`Discard`/external bindings, `[ESImport]`, `BindingManifestGenerator` determinism, general open-generic `SignatureTemplate` matching, and real `dotnet build` incremental verification), `.github/workflows/ci.yml`, `IlReaderConformance` (12-DLL dual oracles, 23458 methods, 263407 instructions, 173 exception regions), and `Differential` (7 corpora, 246 steps, CoreCLR vs Node green, exit code `0`) are all verified. Start with [HANDOFF.md](HANDOFF.md).

## Environment

| Tool | Purpose | Baseline |
|---|---|---|
| .NET SDK | Build corpora, compiler, and harnesses | `global.json` pins `11.0.100`; target TFM is `net11.0` |
| LibNode | Differential runner and online WebIDL collection | In-process `Microsoft.JavaScript.LibNode` 26.3.28 (Node.js 26.15.0, via `SharpJs.NodeHost`; no system Node required) |
| ildasm | IL reader oracle (alongside ILSpy) | Auto-detected or passed via `--ildasm=` / `ILDASM` |

## License

MIT. See [LICENSE](LICENSE).
