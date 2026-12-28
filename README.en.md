# SharpJs

**SharpJs compiles CIL to ES2022 modules.** It reads implementation assemblies produced by `dotnet build`. Static classes marked with `[ESModule]` define the entry points. Each application entry gets a JavaScript module and a matching TypeScript declaration (`.js` with `.d.ts` or `.mjs` with `.d.mts`).

Application, library, BCL and self-hosted method bodies use the same CIL → ILAst → ESTree pipeline. SharpJs draws on [Jazor](https://github.com/devhxj/Jazor) for its module contract and declarative adapters. Required adaptations and explicit restrictions apply independently of optional whitelist rewrites.

See the [documentation index](docs/README.md), [design](GOAL.md), [priorities and verification commands](ROADMAP.md) and [current results and limitations](HANDOFF.md) in Chinese.

## Goals

Translate more real programs correctly and emit readable, compact JavaScript. Check managed behavior against CoreCLR and verify JS values and declarations against the public projection contract. Keep output deterministic for a given toolchain, input and configuration.

## Non-Goals

Dynamic assembly loading, `Reflection.Emit`, shared-memory managed threads, blocking waits on async operations, unsafe pointer access beyond supported patterns and full desktop .NET compatibility are outside the current scope. See [GOAL §2](GOAL.md#2-目标非目标与延期项) for possible extensions.

## Core Design Decisions

- **D1–D5.** C# visibility determines the public exports of an entry module. SharpJs uses its own host projections, reports unsafe or missing implementations at compile time and preserves managed precision at JS boundaries.
- **D6–D8.** Resolve definitions, closed generic arguments and dispatch targets before applying optional rewrites to typed ILAst. Those rewrites must preserve behavior, compilation eligibility and blocking diagnostics. See the [architecture guide](docs/CIL-FIRST.md).
- **D9.** Derive dependencies from final references. Only application entries get type declarations. MSBuild supports incremental emission.

## Milestones

The [roadmap](ROADMAP.md#里程碑总览) records M0–M16 and the internal bootstrap work. The [current priorities](ROADMAP.md#当前推进) include runtime failures, enum projections and common barriers to compiling framework code. Compiler test coverage and successful emission alone cannot establish BCL behavior coverage.

## Example

```csharp
using SharpJs.Web;

[ESModule("features/greetings.js")]
public static class Greetings
{
    public static string Create(string name) => $"Hello, {name}";
}
```

The entry `features/greetings.js` imports the self-hosted dependency `clr/StringModule.js`. Only the entry gets a companion declaration, `features/greetings.d.ts`.

```js
import { _ed4005d0c4e10889 } from "../clr/StringModule.js";

export function Create(name) {
  return _ed4005d0c4e10889("Hello, ", name);
}
```

```ts
export function Create(name: string): string;
```

See [GOAL.md](GOAL.md) Appendices A and B for more.

## Public attributes

Use `[ESModule]` to declare an output module, `[ESName]` to name a member and `[ESInline]` to supply a single JS expression for an `extern` member. Call other managed modules through C# references. The compiler handles imports, aliases and dependency pruning.

Give each overload a distinct export name with `[ESName]`. A property marked `[ESName("snapshot")]` exports `get_snapshot` and `set_snapshot`. Adding `[ESName("restore")]` to the setter changes only the write function to `restore`. A public generic method with a type-independent body has one JS export and retains its type parameters in the declaration file.

Applications reference only `SharpJs.Web` from SharpJs and call .NET APIs directly. MSBuild runs the tools through [`SharpJs.targets`](src/SharpJs.Compiler/build/SharpJs.targets). The compiler, runtime and core binding DLLs stay in the tool directory. Internal, self-hosted modules supply BCL adapters. Applications have no binding registration API.

Ordinary enums default to `number`. `[ESName]` supplies a name only. Support for the public `[String]` enum marker is pending. See the [projection audit](docs/JAZOR-ECMASCRIPT-REUSE.md#枚举投影) before passing Web enums to host APIs.

You can also use supported .NET methods as method groups. For example, `Func<Predicate<int>, int> find = items.Find;` captures the current `List<int>` instance. Each call to `find` reads the current contents of that list and returns `0` if no element matches. For a static interface method group such as `T.Apply`, the compiler selects the implementation for the concrete type, including explicit implementations and default interface methods.

An extension method delegate can capture a null first argument. When combined with a regular static delegate, both entries receive all the invocation arguments. If removal leaves a single entry, the result is the original delegate object.

## Optimizations and framework implementations

Whitelist optimizations are enabled by default. Pass `--no-whitelist-optimizations` to `emit` or set the MSBuild property `SharpJsWhitelistOptimizations=false` to disable them. Use `--verbose` to see which overloads were rewritten. Changing this option invalidates the incremental cache.

Use a separate `--out` directory for each application. Full and incremental emissions both list their outputs in `.sharpjs.hash`. The next successful compilation removes obsolete files listed there. When upgrading, start with an empty directory if the previous build had no manifest. The tool cannot distinguish unlisted generated files from handwritten files.

Use `--framework` or `SharpJsUseSharedFramework=true` to include the shared framework implementation assemblies. Use `--ref` for a matching implementation directory. The compiler checks reachable bodies, closed signatures, layouts and dependencies on demand. Some closed generics and simple reference types already enter validation. See the [current checks](docs/CIL-FIRST.md#框架-il-的当前边界).

For example, with the .NET 11 implementation assemblies, integer overloads of `Math.Abs` and `Math.Clamp` retain the overflow and bounds checks in the framework IL. Internal modules supply [neutral resources and invariant number formatting](docs/CIL-FIRST.md#整数异常与框架资源) when an exception needs a message. Switching cultures and loading satellite assemblies are currently unsupported.

## Translation tests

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
├── SharpJs.slnx           # Solution
├── global.json              # .NET SDK 11.0.100 baseline with latestMinor roll-forward
├── GOAL.md                  # Design and acceptance criteria
├── ROADMAP.md               # Priorities, milestones and verification commands
├── HANDOFF.md               # Measurements and known limitations
├── AGENTS.md                # Repository guidelines
├── docs/                    # Architecture notes, M8–M16 reports, node matrices and TSV witnesses (index in docs/README.md)
├── scripts/csharp/          # Single-file C# scripts for verification, contract audit, coverage, benchmarks and Jazor sync
├── src/
│   ├── Directory.Build.props # Shared compiler props (net11.0 / C# 15 / TreatWarningsAsErrors)
│   ├── SharpJs.Analyzer/  # Roslyn explicit restrictions and contract checks (SJS0001–SJS0003 / SJS0007–SJS0009 / SJS0014–SJS0015)
│   ├── SharpJs.NodeHost/  # In-process Microsoft LibNode 26 host library (no local node required; Windows host projects set CETCompat=false)
│   ├── SharpJs.Web/       # ES2022 host projections, WebIDL bindings and three public attributes
│   ├── SharpJs.Runtime/ # C# helpers compiled on demand into runtime.mjs
│   ├── SharpJs.WebIDL.Generator/ # WebIDL inventory collector & [ESHost]/[ESInline]/[ESName] generator (sharpjs-webidl)
│   ├── SharpJs.Bindings.Core/ # BCL declarations and self-hosted implementations
│   ├── SharpJs.Bindings.Generator/ # Generate the whitelist from assembly metadata
│   ├── SharpJs.Compiler/       # Metadata, reachability, verification, dispatch, binding, ILSpy ILAst to ESTree, modules and declarations
│   └── SharpJs.Cli/   # CLI tool sharpjs (il / scan / emit / manifest)
├── tests/                   # Verification
│   ├── SharpJs.Analyzer.Tests/ # Roslyn analyzer unit tests (xUnit v3)
│   ├── SharpJs.Compiler.Tests/ # Regression, unit, full-module golden and numeric fuzz tests (xUnit v3)
│   ├── corpus/              # Differential cases with source and expected output
│   ├── differential/        # Two-way differential runner (CoreCLR vs Node)
│   ├── conformance/language/     # Independent C# language cases
│   ├── conformance/large-app/    # ILSpy algorithm port and differential comparison
│   ├── conformance/real-library/ # Reachable methods from a published NuGet assembly
│   └── conformance/il-reader/
│       ├── IlReaderConformance/  # Independent ildasm checks, IL byte round trips and ILSpy structure checks
│       └── corpus/               # IL reader corpus (three C# projects)
└── LICENSE
```

## Status

The compiler uses `ICSharpCode.Decompiler` 11.3.0.10298 at compile time. The CLI receives it through the compiler. ILSpy reads CIL and recovers the evaluation stack and control flow. SharpJs binds the original sites and builds ESTree from the method tree. ILSpy warnings remain in the translation record and do not block compilation. All methods share the ILAst visitors. The target layer preserves exception search and async protocols and emits native await for eligible exports and preserves managed interface calls to async generators. The generated JavaScript runs without ILSpy. See [HANDOFF.md](HANDOFF.md) for current verification results and known limitations. The [M16 contract audit](docs/M16-CONTRACTS.md) records earlier findings. [M13-NODE-WITNESSES.tsv](docs/M13-NODE-WITNESSES.tsv) lists per-node witnesses.

## Environment

| Tool | Purpose | Baseline |
|---|---|---|
| .NET SDK | Build corpora, compiler, and harnesses | `global.json` sets a `11.0.100` baseline with `latestMinor` roll-forward. The target TFM is `net11.0`. |
| LibNode | Differential runner and online WebIDL collection | In-process `Microsoft.JavaScript.LibNode` 26.3.28 (Node.js 26.15.0, via `SharpJs.NodeHost`; no system Node required) |
| ildasm | Independent check of CIL instructions and exception regions | Restored by RID via `Microsoft.NETCore.ILDAsm` 11.0.1 (or override via `--ildasm=` / `ILDASM`) |

## License

MIT. See [LICENSE](LICENSE).
