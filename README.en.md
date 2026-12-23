# SharpJs

See the [SharpJs and Jazor architecture comparison, fixes, and benchmarks](docs/ARCHITECTURE-REVIEW.md) (in Chinese).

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

`dynamic`, expression-tree `Compile()`, member-level reflection, and Lean 4 formal proofs are outside the core M0–M7 path. See [GOAL.md](GOAL.md) §2.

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
| M3 | Done | Native `try/catch/finally`, `rethrow`, `leave` and `Error.cause`. Structured synchronous calls support cross-module filters. Two-pass dispatch handles `fault` and complex control flow |
| M4 | Done | `async` state machine + delegates + generic monomorphization + TLA-in-cycle diagnostics (`SJS0013`) |
| M5 | Done | Generate the whitelist from host, binding and runtime declarations, check differential evidence per API, reject unsupported calls and support incremental MSBuild. See [Jazor migration status](docs/JAZOR-ECMASCRIPT-REUSE.md) |
| M6 | Done | Acornima AST emission, self-hosted C# runtime module, 821 differential scenarios and 70% line and branch coverage gates |
| M7 | Done | 2280 differential scenarios, individual xUnit assertions and 95% gates for both line and branch coverage |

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
import { _ed4005d0c4e10889 } from "../bindings.mjs";

export function Create(name) {
  return _ed4005d0c4e10889("Hello, ", name);
}
```

```ts
export function Create(name: string): string;
```

See [GOAL.md](GOAL.md) Appendices A and B for more.

## Public attributes and translation tests

Use `[ESModule]` to declare an output module, `[ESName]` to name a member and `[ESInline]` to supply a single JS expression for an `extern` member. Call other managed modules through C# references. The compiler handles imports, aliases and dependency pruning.

Give each overload a distinct export name with `[ESName]`. A property marked `[ESName("snapshot")]` exports `get_snapshot` and `set_snapshot`. Adding `[ESName("restore")]` to the setter changes only the write function to `restore`. A public generic method with a type-independent body has one JS export and retains its type parameters in the declaration file.

The runtime project and namespace are now `SharpJs.Runtime`. Remove legacy `ESImport` declarations and call the C# implementation directly, for example `RuntimeModule.CreateQuery` in a binding project. There is currently no public attribute for importing arbitrary third-party ESM packages. To build a separate binding project, compile the generated `BindingContract.cs` alongside the selected `manifest` scaffolds and register the DLL with `--binding`.

The [translation tests](tests/SharpJs.Compiler.Tests/Translation/ModuleTests.cs) show C# input and expected JS together in each test. Run the suite separately with the following command.

```sh
dotnet test --project tests/SharpJs.Compiler.Tests -c Release --filter-namespace SharpJs.Compiler.Tests.Translation
```

## Source debugging

Run this command after a Release build, or set `<SharpJsSourceMap>true</SharpJsSourceMap>` in a project using `SharpJs.targets`. The compiler API accepts `SharpJsCompiler.Compile(set, sourceMap: true)`.

```sh
dotnet run --project src/SharpJs.Cli -c Release --no-build -- emit \
  tests/corpus/greetings/bin/Release/net11.0/Greetings.dll \
  --out artifacts/greetings --framework --source-map --incremental
```

Source maps are off by default. The compiler reads matching external or embedded Portable PDBs and emits a Source Map v3 file for each module with visible sequence points, such as `features/greetings.js.map`. Maps contain PDB document paths, which may expose local directories. Review paths before publishing. Maps omit C# source text.

The optional [Chrome breakpoint check](docs/ARCHITECTURE-REVIEW.md#源码调试和控制流) uses the DevTools Protocol to verify the C# location, paused frame, argument and return value. Regular builds and tests require no browser.

## Repository Layout

```
SharpJs/
├── SharpJs.slnx           # Solution (Compiler / Verification / Corpus)
├── global.json              # Pins .NET SDK 11.0.100
├── GOAL.md                  # Design document v0.5 (O1–O8 closed, 7 boundary contracts pinned)
├── ROADMAP.md               # Streamlined roadmap (M0–M7, acceptance, commands)
├── HANDOFF.md               # Handoff: current state, progress, and next steps
├── AGENTS.md                # Repository guidelines
├── src/
│   ├── Directory.Build.props # Shared compiler props (net11.0 / C# 15 / TreatWarningsAsErrors)
│   ├── SharpJs.Analyzer/  # Standalone netstandard2.0 Roslyn IDE pre-diagnostic analyzer (SJS0001–SJS0003 / SJS0007–SJS0009 / SJS0014–SJS0015)
│   ├── SharpJs.NodeHost/  # In-process Microsoft LibNode 26 host library (no local node required; Windows host projects set CETCompat=false)
│   ├── SharpJs.Web/       # ES2022 host projections, WebIDL bindings and three public attributes
│   ├── SharpJs.Runtime/ # C# helpers compiled on demand into runtime.mjs
│   ├── SharpJs.WebIDL.Generator/ # WebIDL inventory collector & [ESHost]/[ESInline]/[ESName] generator (sharpjs-webidl)
│   ├── SharpJs.Bindings.Core/ # BCL declarations and self-hosted implementations
│   ├── SharpJs.Bindings.Generator/ # Generate the whitelist from assembly metadata
│   ├── SharpJs.Compiler/       # Compiler library: metadata, IL reader, reachability, binding scanner, IR, JS/.d.ts emit
│   └── SharpJs.Cli/   # CLI tool sharpjs (il / scan / emit / manifest)
├── tests/                   # Verification directory (created on demand, YAGNI)
│   ├── SharpJs.Analyzer.Tests/ # Roslyn analyzer unit tests (xUnit v3, 13 cases)
│   ├── SharpJs.Compiler.Tests/ # Regression, unit & numeric fuzz tests (xUnit v3, 2600 cases)
│   ├── corpus/              # 18 differential corpora, including eleven scenario-* projects
│   ├── differential/        # Two-way differential runner (CoreCLR vs Node green)
│   └── conformance/il-reader/
│       ├── IlReaderConformance/  # Dual-oracle conformance runner (ildasm + ILSpy)
│       └── corpus/               # IL reader corpus (three C# projects)
└── LICENSE
```

## Status

M0–M7 passed local verification on Linux x64. All 2613 tests passed, including 2280 differential scenarios across 18 projects. Compiler line coverage reached 98.34% and branch coverage reached 96.92%. The two IL oracles checked 24 assemblies. See [ROADMAP.md](ROADMAP.md) for commands and [HANDOFF.md](HANDOFF.md) for limitations.

## Environment

| Tool | Purpose | Baseline |
|---|---|---|
| .NET SDK | Build corpora, compiler, and harnesses | `global.json` pins `11.0.100`; target TFM is `net11.0` |
| LibNode | Differential runner and online WebIDL collection | In-process `Microsoft.JavaScript.LibNode` 26.3.28 (Node.js 26.15.0, via `SharpJs.NodeHost`; no system Node required) |
| ildasm | IL reader oracle (alongside ILSpy) | Auto-detected or passed via `--ildasm=` / `ILDASM` |

## License

MIT. See [LICENSE](LICENSE).
