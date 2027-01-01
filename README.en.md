# <img src="docs/assets/sharpjs.svg" width="44" height="44" align="absmiddle" alt=""> SharpJs

[![Today's Verse](https://v2.jinrishici.com/one.svg?font-size=20&spacing=2&color=Chocolate)](https://www.jinrishici.com/)

[![.NET 11](https://img.shields.io/badge/.NET-11-512BD4)](global.json)
[![JavaScript ES2022](https://img.shields.io/badge/ES2022-323330?logo=javascript&logoColor=F7DF1E)](docs/GOAL.md#55-es2022-特性与运行基线)
[![Continuous integration](https://img.shields.io/github/actions/workflow/status/devhxj/SharpJs/ci.yml?branch=main&label=CI)](https://github.com/devhxj/SharpJs/actions/workflows/ci.yml)
[![MITNC-1.1 license](https://img.shields.io/badge/license-MITNC--1.1-red)](LICENSE)

**SharpJs compiles .NET assemblies to ES2022 modules and generates TypeScript declarations.** Build your project with `dotnet build`, then import your C# methods in a browser or Node.js. The generated modules run without a .NET runtime.

[简体中文](README.md) · **English**　|　**[Quick start](#quick-start)** · [Examples](tests/corpus/) · [SDK guide](docs/SDK.md) · [Design](docs/GOAL.md) · [Changelog](CHANGELOG.md)

[Preview the SharpJs website locally](website/README.md) and change the name to call the compiled JS. The [AwAUI samples](samples/AwAUI/README.md) let you inspect component source in ShadcnGallery and filter projects in WorkspaceApp. Both load code as you navigate.

## Call C# from JavaScript

In the [Greetings sample](tests/corpus/greetings/Greetings.cs), `[Chunk]` sets the module path. The public static method `Create` becomes a named export.

```csharp
using SharpJs.Web;

[Chunk("features/greetings.js")]
public static class Greetings
{
    public static string Create(string name) => $"Hello, {name}";
}
```

Create `demo.mjs` in the output directory and import `Create` by name.

```js
import { Create } from "./features/greetings.js";

console.log(Create("Ada")); // Hello, Ada
```

<details>
<summary>View the generated JavaScript and TypeScript declarations</summary>

```js
// features/greetings.js
export function Create(name) {
  return "Hello, " + (name ?? "");
}
```

```ts
// features/greetings.d.ts
export function Create(name: string): string;
```

C# string interpolation treats `null` as an empty string. The generated expression `name ?? ""` preserves that behavior.

</details>

## Features

- 📦 **Modules** — Set the path with `[Chunk]` or group exports by source file. SharpJs generates imports for [cross-module calls](tests/corpus/two-modules/A.cs).
- 🧩 **JavaScript interop** — Use `[Wire]` to [name imports and exports](#call-javascript-from-c) and `[Snippet]` to supply a JavaScript expression for an `extern` member.
- 📝 **TypeScript declarations** — SharpJs pairs `.js` with `.d.ts` and `.mjs` with `.d.mts` so editors can show parameter and return types.
- 🔍 **Source maps** — [Set breakpoints in C#](docs/SDK.md#源码调试) from your browser's developer tools.
- ⚙️ **Build integration** — [SharpJs.Sdk](docs/SDK.md#构建约定) includes a Roslyn analyzer and an MSBuild task for incremental builds, publishing and cleanup.
- **Async and threading** — Ordinary async calls use Promises. With the [threading host](tests/conformance/threading/README.md) installed, `Thread` and `ThreadPool` can share managed data across Workers. Use `runMain` for synchronous waits in the application entry point while keeping the page responsive.

## Quick start

[Application setup diagram (Chinese)](docs/assets/application.svg)

Use the .NET 11 SDK specified in [`global.json`](global.json) to build the project and Node.js to run the sample. From the repository root, create both local NuGet packages, then build and run [Greetings](samples/Greetings/).

```sh
dotnet pack src/SharpJs.Sdk -c Release -p:MinVerVersionOverride=0.1.0 -o artifacts/packages
dotnet pack src/SharpJs.Web -c Release -p:MinVerVersionOverride=0.1.0 -o artifacts/packages
dotnet build samples/Greetings -c Release
node samples/Greetings/demo.mjs
```

You should see `Hello, Ada`. The [sample project](samples/Greetings/Greetings.csproj) restores dependencies from a [local package source](samples/NuGet.Config) and writes modules and declarations to `artifacts/greetings/`. The [demo script](samples/Greetings/demo.mjs) loads the module from that directory.

### Use SharpJs in your project

Add the `artifacts/packages` directory from the previous step to your project's NuGet sources. In your `.csproj`, include `SharpJs.Sdk` for the build tools and reference `SharpJs.Web` for the APIs used in your application.

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <Sdk Name="SharpJs.Sdk" Version="0.1.0" />
  <PropertyGroup>
    <TargetFramework>net11.0</TargetFramework>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="SharpJs.Web" Version="0.1.0" />
  </ItemGroup>
</Project>
```

Save the `Greetings` class above as `Greetings.cs` and run `dotnet build -c Release` in the project directory. The default output directory is `bin/Release/net11.0/sharpjs/`. Running `dotnet publish` places the entry module and its dependencies in `sharpjs/` under the publish directory. Preserve their relative paths when deploying.

### Source debugging

From the repository root, run `dotnet build samples/Greetings -c Release -p:SharpJsSourceMap=true`. SharpJs reads the matching Portable PDB and writes `greetings.js.map` next to `greetings.js`. Review the map for local paths before publishing.

## Call JavaScript from C#

Declare an external module with `[Chunk(Import = "...")]` and select an export with `[Wire]`. This example calls the `basename` function from the Node.js module `node:path`.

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

The generated `files.js` imports only the function it uses. Calling `Name("docs/guide.md")` returns `"guide.md"`.

```js
import { basename } from "node:path";

export function Name(path) {
  return basename(path);
}
```

Use `[Wire("default")]` for a default import. The host resolves package names. Paths such as `./vendor/math.js` are relative to the output root. Deploy those [external files](tests/SharpJs.Compiler.Tests/Modules/ExternalModuleTests.cs) with your application.

## Support and limitations

**SharpJs aims to preserve C# semantics and runtime behavior where both the C# type and its JavaScript representation can express the same values.** This includes intermediate results. The current version favors concise, readable JavaScript and does not generate extra helpers to emulate C# precision or range beyond that overlap. See [type mappings and an example](docs/GOAL.md#43-编组表边界默认值o3-已关闭).

SharpJs starts at the entry points and compiles reachable methods in your application, its dependencies and the .NET base class library. Some .NET APIs are still unsupported. See [framework support](docs/GOAL.md#54-可达性截断与虚派发m1m2) and [known limitations](docs/HANDOFF.md) for details.

| Topic | Behavior |
| --- | --- |
| [Paths](docs/SDK.md#模块布局和调用) | Using `[Chunk]` without a path requires a matching Portable PDB. A file named `A.cs` in the `Shop.Catalog` namespace produces `Shop/Catalog/A.js`. |
| [Overloads](tests/SharpJs.Compiler.Tests/Translation/Modules/ExportOverloadTests.cs) | Use the export names in the declaration file. If overloads map to distinct JS parameter type sequences, pass the declared signature string as the first argument to the shared entry point. C# calls target the selected implementation directly. |
| [Objects](docs/SDK.md#值对象) | Mark JS value objects with `[Shape]` or implement `IShapeObject`. Use `[Wire]` for keys and `[Spread]` to spread properties. Ordinary records keep managed semantics. |
| [Enums](docs/SDK.md#枚举) | Enums backed by `long` or `ulong` use `bigint`. Other enums use `number`. Use `[String]` for text at the JS boundary. |
| [Integers](tests/conformance/language/arithmetic/WideInteger.cs) | Integers up to 32 bits use `number`. `long`, `ulong`, `Int128`, `UInt128` and `BigInteger` use `bigint`. `nint` and `nuint` remain limited to the safe integer range of `number`. |
| [`decimal`](docs/GOAL.md#43-编组表边界默认值o3-已关闭) | Pass four 32-bit words in `decimal.GetBits` order. The result is a frozen `Array` subclass that preserves scale and negative zero. Overload resolution groups `decimal` and `double` together as `Number`. |

## Contributing

Start with the [contributor guide](AGENTS.md) and [roadmap](docs/ROADMAP.md). The following commands build the solution, run regression tests and compare results from CoreCLR and the bundled LibNode runtime.

```sh
dotnet build SharpJs.slnx -c Release
dotnet test --solution SharpJs.slnx -c Release --no-build
dotnet run --project tests/differential/Differential -c Release --no-build -- run --no-build
```

The [compiler guide](docs/GOAL.md#51-管线) covers translation and optimization from CIL through ILAst to ESTree. Report bugs on [GitHub Issues](https://github.com/devhxj/SharpJs/issues) with a minimal example.

## Related projects

- [Jazor](https://github.com/devhxj/Jazor) inspired the module contracts and declarative adapters in SharpJs.
- [ILSpy](https://github.com/icsharpcode/ILSpy) recovers the evaluation stack and control flow from CIL.
- [Acornima](https://github.com/adams85/acornima) provides tools to build JavaScript syntax trees and print code.

## License

SharpJs uses the [MIT + No Capture License 1.1](LICENSE) (`LicenseRef-MITNC-1.1`). This source-available license has no OSI approval. Section 2 lists the parties excluded from the grant. Retain the copyright notice, full license and identifier when redistributing. [Third-party components](docs/GOAL.md#第三方许可) retain their own licenses.
