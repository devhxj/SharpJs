<div align="center">

[![Today's Verse](https://v2.jinrishici.com/one.svg?font-size=20&spacing=2&color=Chocolate)](https://www.jinrishici.com/)

<h1>SharpJs</h1>

<p><strong>Compile .NET assemblies to ES2022 modules with TypeScript declarations.</strong></p>

<p>
  <a href="global.json"><img alt=".NET 11" src="https://img.shields.io/badge/.NET-11-512BD4" /></a>
  <a href="GOAL.md#55-es2022-特性与运行基线"><img alt="JavaScript ES2022" src="https://img.shields.io/badge/ES2022-323330?logo=javascript&amp;logoColor=F7DF1E" /></a>
  <a href="https://github.com/devhxj/SharpJs/actions/workflows/ci.yml"><img alt="Continuous integration" src="https://github.com/devhxj/SharpJs/actions/workflows/ci.yml/badge.svg?branch=main" /></a>
  <a href="LICENSE"><img alt="MITNC-1.1 license" src="https://img.shields.io/badge/license-MITNC--1.1-red" /></a>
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

Use the .NET 11 SDK specified in [global.json](global.json). From the repository root, pack the SDK and Web projects, then build the [Greetings sample](samples/Greetings/Greetings.csproj). It restores from a [local package source](samples/NuGet.Config) and uses the same [C# source](tests/corpus/greetings/Greetings.cs) as the differential suite.

```sh
dotnet pack src/SharpJs.Sdk -c Release -o artifacts/packages
dotnet pack src/SharpJs.Web -c Release -o artifacts/packages
dotnet build samples/Greetings -c Release
node samples/Greetings/demo.mjs
# Hello, Ada
```

`dotnet build` writes the modules and declarations to `artifacts/greetings/`. [demo.mjs](samples/Greetings/demo.mjs) shows how to load the entry module in Node.js.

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

Add the local `artifacts/packages` directory to your NuGet sources. Include [SharpJs.Sdk](src/SharpJs.Sdk/) and reference [SharpJs.Web](src/SharpJs.Web/SharpJs.Web.csproj) in your project, then run `dotnet build`.

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <Sdk Name="SharpJs.Sdk" Version="1.1.0" />
  <PropertyGroup>
    <TargetFramework>net11.0</TargetFramework>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="SharpJs.Web" Version="1.1.0" />
  </ItemGroup>
</Project>
```

[SharpJs.targets](src/SharpJs.Sdk/build/SharpJs.targets) compiles the implementation DLL within MSBuild. The default output directory is `$(TargetDir)sharpjs`. Running `dotnet publish` copies modules, declarations and source maps to `sharpjs/` under the publish directory, preserving relative paths. Give each application its own output directory.

Use `[Wire]` to customize an export name and `[Snippet]` to supply a JavaScript expression for an `extern` member. Call methods across modules in C# and SharpJs generates the corresponding `import` statements. [Cross-module example](tests/corpus/two-modules/A.cs)

Declare static `extern` methods or read-only properties with `Chunk.Import` to call an existing ES module. This Node.js example uses `[Wire]` to select a named export.

```csharp
using SharpJs.Web;

[Chunk(Import = "node:path")]
public static class Paths
{
    [Wire("basename")]
    public static extern string FileName(string path);
}

[Chunk("files.js")]
public static class Files
{
    public static string Name(string path) => Paths.FileName(path);
}
```

`files.js` imports only `basename`. The host resolves package names. Paths such as `./vendor/math.js` are relative to the output root. Deploy those files with your app. Use `[Wire("default")]` for a default import. [External module tests](tests/SharpJs.Compiler.Tests/ExternalModuleTests.cs)

### Build settings

| Task | MSBuild setting |
| --- | --- |
| Set the output directory | `SharpJsEmitOutDir` |
| Add an implementation directory | `<SharpJsReference Include="../implementations" />` |
| Generate source maps | `SharpJsSourceMap=true` |
| Declare a module with top-level await | `<SharpJsTopLevelAwait Include="files.js" />` |

The SDK selects implementations using the project's framework references, target framework and RID. It tracks the inputs and outputs for incremental builds. See the [SDK guide](docs/SDK.md) for details.

### Source debugging

Run `dotnet build -p:SharpJsSourceMap=true`. SharpJs reads the matching Portable PDB and generates `features/greetings.js.map`. Review the source paths for local directory names before publishing. [Browser breakpoint check](docs/ARCHITECTURE-REVIEW.md#源码调试和控制流)

## How compilation works

SharpJs reads the implementation assemblies produced by `dotnet build`. Compilable methods in your app, referenced libraries, the .NET base class library and internal bootstrap modules share the **CIL → ILSpy ILAst → ESTree** pipeline. ILSpy recovers the evaluation stack and control flow. SharpJs compiles recovered trees with warnings and records the warnings for each method.

Call supported .NET APIs directly. The compiler always runs whitelist optimization after general ILAst transformations. Maintainers can extend the declarations in `SharpJs.BCL` one overload at a time to improve the readability and performance of the generated JavaScript. Some framework methods are still unsupported. See [framework support](docs/CIL-FIRST.md#框架-il-的当前边界).

`SharpJs.Web` uses `[Realm]` to mark a host scope and `[Pack]` to pass the entire array to `Promise.all(items)`. Both attributes are public. The compiler interprets them only in the Web assembly after verifying its version and public contract. The current minimum contracts are `SharpJs.Web 1.1` and `SharpJs.BCL 1.0` on the tooling side. [Host declarations](docs/JAZOR-ECMASCRIPT-REUSE.md#原生声明的归属)

An ordinary class marked with `[Shape]` or implementing `IShapeObject` becomes a JS value object. Use `[Wire]` for its keys and `[Spread]` for property spreading. Ordinary `record class` types keep managed semantics. A `record struct` is copied by value. Enums use numeric values by default and `[String]` opts into text at the JS boundary. [Value object projection](docs/JAZOR-ECMASCRIPT-REUSE.md#值对象投影) · [Enum projection](docs/JAZOR-ECMASCRIPT-REUSE.md#枚举投影)

### Module names and overloads

When `[Chunk]` omits the path, SharpJs reads the source file name from the matching Portable PDB. For example, `A.cs` in the `Shop.Catalog` namespace produces `Shop/Catalog/A.js`. Entries in the same file and namespace share a module. Declarations keep their original names until a collision requires a stable unique name. An importer can use `import { A as A$1 }` to avoid a local name. Exports and `.d.ts` files share the final names.

SharpJs groups overloads by their mapped parameter types in order. With just `Find(int)` and `Find(double)`, both accept a JS number. One exports as `Find` and the other has a signature hash in its export name. Adding `Find(string)` gives `Find(hash, ...args)` a numeric branch and a string branch. JS callers can read the signature literals from the `.d.ts` file or call a specific implementation directly. C# calls always target the selected implementation.

`decimal` and `double` share the `Number` group. When both are present, the group uses the `double` entry. The decimal implementation preserves the significand and scale. Check the generated declarations for the exact arguments. Numeric operations aim to match C# behavior, with possible rounding differences in the last digit of native math results. See the [boundary rules](GOAL.md#43-编组表边界默认值o3-已关闭) and [overload tests](tests/SharpJs.Compiler.Tests/Translation/ExportOverloadTests.cs).

## Documentation

| Topic | Resources |
| --- | --- |
| Exports, type mappings and diagnostics | [Design contract](GOAL.md) |
| C# input alongside the generated JavaScript | [Translation examples](tests/SharpJs.Compiler.Tests/Translation/ModuleTests.cs) |
| ILSpy, whitelist optimizations and code generation | [Compiler pipeline](docs/CIL-FIRST.md) |
| Running tests and reproducing results | [Verification commands](ROADMAP.md#复现与验证命令) · [Results and known limitations](HANDOFF.md) |

## Contributing

The [test CLI](tests/SharpJs.Cli/) inspects IL, dependency reports and emitted files. [SharpJs.Manifest](scripts/SharpJs.Manifest/) generates binding scaffolds. Application builds run independently of both tools. The differential suite uses the bundled LibNode.

```sh
dotnet build SharpJs.slnx -c Release
dotnet test --solution SharpJs.slnx -c Release --no-build
dotnet run --project tests/differential/Differential -c Release --no-build -- run --no-build
```

[Jazor](https://github.com/devhxj/Jazor) inspired the module contracts and declarative adapters. SharpJs uses [ILSpy](https://github.com/icsharpcode/ILSpy) to recover method structure and [Acornima](https://github.com/adams85/acornima) to build and print JavaScript.

## License and feedback

SharpJs uses the [MIT + No Capture License 1.1 (MITNC-1.1)](LICENSE), identified by `LicenseRef-MITNC-1.1`. This source-available license is outside the OSI Open Source Definition. Section 2 excludes certain parties from the grant. Other users may use SharpJs commercially, modify it and redistribute it subject to the license terms. Keep the copyright notice, full license and identifier when redistributing.

[Third-party components](docs/README.md#第三方许可) retain their own licenses. Share bug reports and suggestions on [GitHub Issues](https://github.com/devhxj/SharpJs/issues).
