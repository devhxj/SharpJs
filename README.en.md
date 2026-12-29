<div align="center">

[![Today's Verse](https://v2.jinrishici.com/one.svg?font-size=20&spacing=2&color=Chocolate)](https://www.jinrishici.com/)

<h1>SharpJs</h1>

<p><strong>Compile .NET assemblies to ES2022 modules with TypeScript declarations.</strong></p>

<p>
  <a href="global.json"><img alt=".NET 11" src="https://img.shields.io/badge/.NET-11-512BD4" /></a>
  <a href="GOAL.md#55-es2022-特性与运行基线"><img alt="JavaScript ES2022" src="https://img.shields.io/badge/ES2022-323330?logo=javascript&amp;logoColor=F7DF1E" /></a>
  <a href="https://github.com/devhxj/SharpJs/actions/workflows/ci.yml"><img alt="Continuous integration" src="https://github.com/devhxj/SharpJs/actions/workflows/ci.yml/badge.svg?branch=main" /></a>
  <a href="LICENSE"><img alt="MIT license" src="https://img.shields.io/badge/license-MIT-2ea44f" /></a>
</p>

<p>
  <a href="HANDOFF.md"><img alt="4,887 regression tests passing" src="https://img.shields.io/badge/tests-4%2C887-2ea44f" /></a>
  <a href="tests/conformance/language"><img alt="348 C# language cases passing" src="https://img.shields.io/badge/C%23%20cases-348-2ea44f" /></a>
  <a href="HANDOFF.md"><img alt="All 98 valid ILSpy node kinds visited in tests" src="https://img.shields.io/badge/ILSpy%20nodes-98%2F98-2ea44f" /></a>
</p>

<p><a href="#quick-start">Start</a> · <a href="tests/corpus">Examples</a> · <a href="docs/README.md">Docs</a> · <a href="ROADMAP.md">Roadmap</a> · <a href="HANDOFF.md">Tests</a></p>

<p><a href="README.md">简体中文</a> · <strong>English</strong></p>

</div>

## Call C# from JavaScript

Use `[Chunk]` to choose a module path. SharpJs exports public static methods as JavaScript functions. Browsers and Node.js can load the modules without a .NET runtime.

```csharp
using SharpJs.Web;

[Chunk("features/greetings.js")]
public static class Greetings
{
    public static string Create(string name) => $"Hello, {name}";
}
```

A JavaScript file in the output directory can import `Create` by name.

```js
import { Create } from "./features/greetings.js";

console.log(Create("Ada")); // Hello, Ada
```

## Quick start

The repository includes the [Greetings example](tests/corpus/greetings/Greetings.cs). Use the .NET 11 SDK specified in [global.json](global.json) and run these commands from the repository root.

```sh
dotnet build SharpJs.slnx -c Release
dotnet run --project src/SharpJs.Cli -c Release --no-build -- emit \
  tests/corpus/greetings/bin/Release/net11.0/Greetings.dll \
  --out artifacts/greetings --framework
```

Save the JavaScript above as `artifacts/greetings/demo.mjs`. Run the example with Node.js from the repository root.

```sh
node artifacts/greetings/demo.mjs
# Hello, Ada
```

<details>
<summary>View the generated module and TypeScript declarations</summary>

`features/greetings.js` imports a string concatenation function from `bcl/StringModule.js`. Preserve the relative paths in the output directory when deploying.

```js
import { _ed4005d0c4e10889 } from "../bcl/StringModule.js";

export function Create(name) {
  return _ed4005d0c4e10889("Hello, ", name);
}
```

`features/greetings.d.ts` describes the public API of the entry module.

```ts
export function Create(name: string): string;
```

An entry module with the `.mjs` extension gets a matching `.d.mts` file.

</details>

## Use SharpJs in your project

Reference [SharpJs.Web](src/SharpJs.Web/SharpJs.Web.csproj) from your project. Use `[Wire]` to customize an export name and `[Snippet]` to supply a JavaScript expression for an `extern` member. Call methods across modules in C# and SharpJs generates the corresponding `import` statements. [Cross-module example](tests/corpus/two-modules/A.cs)

Import [SharpJs.targets](src/SharpJs.Compiler/build/SharpJs.targets) to run incremental JavaScript compilation after `dotnet build` produces your assembly. Give each application its own output directory. Subsequent builds use `.sharpjs.hash` to remove obsolete outputs.

| Task | CLI option | MSBuild property |
| --- | --- | --- |
| Set the output directory | `--out` | `SharpJsEmitOutDir` |
| Use shared framework implementations | `--framework` | Supplied by the build target |
| Generate source maps | `--source-map` | `SharpJsSourceMap=true` |
| Disable whitelist optimizations | `--no-whitelist-optimizations` | `SharpJsWhitelistOptimizations=false` |

### Source debugging

Append `--source-map` to the `emit` command. SharpJs reads the matching Portable PDB and generates `features/greetings.js.map`. Review the source paths for local directory names before publishing. [Browser breakpoint check](docs/ARCHITECTURE-REVIEW.md#源码调试和控制流)

## How compilation works

SharpJs reads the implementation assemblies produced by `dotnet build`. Compilable methods in your app, referenced libraries, the .NET base class library and internal bootstrap modules share the **CIL → ILSpy ILAst → ESTree** pipeline. ILSpy recovers the evaluation stack and control flow. SharpJs compiles recovered trees with warnings and records the warnings for each method.

Call supported .NET APIs directly. Whitelist rewrites can improve readability and performance one overload at a time. The baseline ILAst translation and platform adapters stay active when optimizations are off. Some framework methods are still unsupported. See [framework support](docs/CIL-FIRST.md#框架-il-的当前边界).

`SharpJs.Web` uses `[Realm]` to mark a host scope and `[Pack]` to pass the entire array to `Promise.all(items)`. Both attributes are public. The compiler interprets them only in the built-in Web assembly. [Host declarations](docs/JAZOR-ECMASCRIPT-REUSE.md#原生声明的归属)

A data-only `record class` can become an object literal. Records that need type identity, virtual dispatch or custom behavior retain managed semantics. A `record struct` is copied by value. Enums default to `number`. Use `[String]` for text at the JS boundary and `[Wire]` to specify a member's spelling. [Record projection](docs/JAZOR-ECMASCRIPT-REUSE.md#记录投影) · [Enum projection](docs/JAZOR-ECMASCRIPT-REUSE.md#枚举投影)

## Documentation

| Topic | Resources |
| --- | --- |
| Exports, type mappings and diagnostics | [Design contract](GOAL.md) |
| C# input alongside the generated JavaScript | [Translation examples](tests/SharpJs.Compiler.Tests/Translation/ModuleTests.cs) |
| ILSpy, whitelist optimizations and code generation | [Compiler pipeline](docs/CIL-FIRST.md) |
| Running tests and reproducing results | [Verification commands](ROADMAP.md#复现与验证命令) · [Results and known limitations](HANDOFF.md) |

## Contributing

After the Release build, run the regression tests from the repository root and compare CoreCLR and Node.js results. The differential runner embeds LibNode.

```sh
dotnet test --solution SharpJs.slnx -c Release --no-build
dotnet run --project tests/differential/Differential -c Release --no-build -- run --no-build
```

[Jazor](https://github.com/devhxj/Jazor) inspired the module contracts and declarative adapters. SharpJs uses [ILSpy](https://github.com/icsharpcode/ILSpy) to recover method structure and [Acornima](https://github.com/adams85/acornima) to build and print JavaScript.

## License and feedback

SharpJs is available under the [MIT license](LICENSE). Share bug reports and suggestions on [GitHub Issues](https://github.com/devhxj/SharpJs/issues).
