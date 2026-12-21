# Disguiser

The current goal of this repository is to add a **CIL→JavaScript backend** to [Jazor](https://github.com/devhxj/Jazor) (working name Jazor.Cil, to be decided). After `dotnet build` produces the implementation assembly, the compiler reads CIL metadata and IL method bodies directly, treats static classes marked with `[ECMAScriptModule]` as module units, performs closed-world compilation, and emits **ES2022 ES Modules (`.js`) with companion type declarations (`.d.ts`)**. The full design is in [GOAL.md](GOAL.md) (v0.3).

The repository's earlier research on C# object graphs and compile-time memory release has been discarded, except for a C# 15 syntax corpus now kept as the input for IL reader comparison.

## Goals

1. Compile implementation assemblies (DLLs) into semantically correct, differentially verifiable ES2022 modules.
2. The module unit is an `[ECMAScriptModule]` static class; the export surface follows C# visibility.
3. Closed world: only reachable code enters the output; generics are monomorphized.
4. Unchanged SDK experience: an MSBuild task hooks after build and writes output to the paths given by the attribute.
5. Deterministic output: the same input yields byte-identical output; incremental builds are supported.
6. Artifacts are `.js` plus a companion `.d.ts`: TypeScript consumers get full types, JavaScript consumers import directly with zero build step.

## Non-Goals

- Runtime assembly loading and `Reflection.Emit`.
- Arbitrary reflection beyond the reachable descriptor set.
- Shared-memory managed threads; blocking-over-async.
- Unverifiable IL and raw pointers outside the supported patterns.
- Full desktop .NET compatibility. APIs that are neither mapped nor IL-compilable fail loudly.

Member-level reflection, `dynamic`, and expression-tree compilation are **not excluded across the board**; they are partially supported through the binding mechanism. See GOAL §2 and §8.

## Core Design Decisions

| ID | Decision |
|---|---|
| D1 | Class as module: the entry is a static class with `[ECMAScriptModule(path)]` |
| D2 | Reject `[JSExport]`/`[JSImport]` as the contract |
| D3 | Attributes outside the vocabulary are inert; failures must be loud |
| D4 | Output standard is ES2022 ESM |
| D5 | Marshalling contract is owned here, correctness-first (for example `long` defaults to BigInt) |
| D6 | The binding mechanism is the boundary extension point |
| D7 | Closed world plus generic monomorphization |
| D8 | Metadata layer: S.R.M plus a lightweight type system is recommended (final choice is O2) |
| D9 | Artifacts are `.js` + `.d.ts`, not TS |

## Milestones

| Milestone | Scope |
|---|---|
| M0 | Metadata layer + IL reader + root scan |
| M1 | Vertical slice one: single class `Create(string)` from DLL to `.js` + `.d.ts` |
| M2 | Vertical slice two: two mutually referencing module classes |
| M3 | Full numeric coverage |
| M4 | struct copies + internal instance types/classes + property export |
| M5 | Exception regions + filters + `Error.cause` |
| M6 | async phase one + delegates + generic monomorphization |
| M7 | Binding extensions + `import()` splitting + optimization |
| M7+ | Reflection / expression / dynamic bindings |

Acceptance criteria are in GOAL §12; the plans behind each milestone are indexed in [plan/README.md](plan/README.md) (Chinese).

## Example

```csharp
using ECMAScript;
[ECMAScriptModule("features/greetings.js")]
public static class Greetings {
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

See GOAL Appendices A and B for more.

## Repository Layout

```
Disguiser/
├── GOAL.md                  # Design document v0.3 (the single design authority)
├── HANDOFF.md               # Handoff: current state and next steps
├── AGENTS.md                # Repository guidelines
├── plan/                    # Research and implementation plans, ordered by milestone
│   ├── README.md            # Plan index, open items, execution order
│   └── 00–13                # Verification harness, metadata layer, IR, numerics, modules, bindings, Lean…
├── tests/                   # Verification directory; layout per GOAL §10
│   └── conformance/il-reader/corpus/   # IL reader corpus (three C# projects)
└── LICENSE
```

## Status

Design phase. The design has converged on v0.3; open items O1–O10 are pending; there is no compiler source or verification code yet. Start with [HANDOFF.md](HANDOFF.md).

## Environment

| Tool | Purpose | Baseline |
|---|---|---|
| .NET SDK | Build corpora and the compiler | TFM baseline pending O8 (GOAL tentatively notes `net10.0`) |
| Node | Run the emitted ESM | LTS 22+ |
| Lean 4 | Formal proofs (optional) | Pin a version before starting L0 |

## License

MIT. See [LICENSE](LICENSE).
