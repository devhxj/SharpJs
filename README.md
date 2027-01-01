# <img src="docs/assets/sharpjs.svg" width="44" height="44" align="absmiddle" alt=""> SharpJs

[![今日诗词](https://v2.jinrishici.com/one.svg?font-size=20&spacing=2&color=Chocolate)](https://www.jinrishici.com/)

[![.NET 11](https://img.shields.io/badge/.NET-11-512BD4)](global.json)
[![JavaScript ES2022](https://img.shields.io/badge/ES2022-323330?logo=javascript&logoColor=F7DF1E)](docs/GOAL.md#55-es2022-特性与运行基线)
[![持续集成](https://img.shields.io/github/actions/workflow/status/devhxj/SharpJs/ci.yml?branch=main&label=CI)](https://github.com/devhxj/SharpJs/actions/workflows/ci.yml)
[![MITNC-1.1 许可证](https://img.shields.io/badge/license-MITNC--1.1-red)](LICENSE)

**SharpJs 将 .NET 程序集编译为 ES2022 模块，并生成 TypeScript 声明。** 用 `dotnet build` 构建项目后，就能在浏览器或 Node.js 中直接导入 C# 方法，无需在运行环境中安装 .NET。

**简体中文** · [English](README.en.md)　|　**[快速开始](#快速开始)** · [示例](tests/corpus/) · [SDK 指南](docs/SDK.md) · [设计](docs/GOAL.md) · [版本日志](CHANGELOG.md)

[本地预览 SharpJs 官网](website/README.md)，修改名字直接调用编译出的 JS，也可以打开 [AwAUI 示例](samples/AwAUI/README.md)，在 ShadcnGallery 中查看组件源码，在 WorkspaceApp 中筛选项目。两个示例都按页面加载代码。

## 在 JavaScript 中调用 C#

在 [Greetings 示例](tests/corpus/greetings/Greetings.cs)中，`[Chunk]` 指定模块路径，公开的静态方法 `Create` 成为具名导出。

```csharp
using SharpJs.Web;

[Chunk("features/greetings.js")]
public static class Greetings
{
    public static string Create(string name) => $"Hello, {name}";
}
```

在输出目录下新建 `demo.mjs`，按名称导入 `Create`。

```js
import { Create } from "./features/greetings.js";

console.log(Create("Ada")); // Hello, Ada
```

<details>
<summary>查看生成的 JavaScript 和 TypeScript 声明</summary>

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

C# 字符串插值将 `null` 视为空字符串。生成的 `name ?? ""` 保留了这个行为。

</details>

## 主要功能

- 📦 **模块导出** — 用 `[Chunk]` 指定路径或按源文件组织模块。[跨模块调用](tests/corpus/two-modules/A.cs)自动生成 `import`。
- 🧩 **JavaScript 互操作** — 用 `[Wire]` 指定[导入或导出名](#在-c-中调用-javascript)，用 `[Snippet]` 为 `extern` 成员提供 JS 表达式。
- 📝 **TypeScript 声明** — 为 `.js` 生成 `.d.ts`，为 `.mjs` 生成 `.d.mts`，方便编辑器提示参数和返回类型。
- 🔍 **源码调试** — 生成 Source Map 后，可以在浏览器开发者工具中[为 C# 源码设置断点](docs/SDK.md#源码调试)。
- ⚙️ **构建集成** — [SharpJs.Sdk](docs/SDK.md#构建约定) 提供 Roslyn 分析器和 MSBuild 任务，支持增量构建、发布和清理。
- **异步与线程** — 普通异步调用使用 Promise。安装[线程宿主](tests/conformance/threading/README.md)后，`Thread` 和 `ThreadPool` 可跨 Worker 共享托管数据。用 `runMain` 在应用入口同步等待，页面仍可响应。

## 快速开始

![从配置 SharpJs.Sdk 和 SharpJs.Web 到构建、调用和部署 Greetings 模块](docs/assets/application.svg)

使用 [`global.json`](global.json) 指定的 .NET 11 SDK 构建项目，使用 Node.js 运行示例。在仓库根目录执行以下命令，先生成两个本地 NuGet 包，再构建并运行 [Greetings](samples/Greetings/)。

```sh
dotnet pack src/SharpJs.Sdk -c Release -p:MinVerVersionOverride=0.1.0 -o artifacts/packages
dotnet pack src/SharpJs.Web -c Release -p:MinVerVersionOverride=0.1.0 -o artifacts/packages
dotnet build samples/Greetings -c Release
node samples/Greetings/demo.mjs
```

终端会输出 `Hello, Ada`。[示例项目](samples/Greetings/Greetings.csproj) 从[本地包源](samples/NuGet.Config)还原依赖，将模块和声明写入 `artifacts/greetings/`。[demo.mjs](samples/Greetings/demo.mjs) 从这里加载模块。

### 接入自己的项目

将上一步生成的 `artifacts/packages` 目录加入项目的 NuGet 包源。在 `.csproj` 中引入构建工具 `SharpJs.Sdk` 和应用代码使用的 `SharpJs.Web`。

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

把上面的 `Greetings` 类保存为 `Greetings.cs`，在项目目录运行 `dotnet build -c Release`。默认输出目录为 `bin/Release/net11.0/sharpjs/`。运行 `dotnet publish` 后，发布目录下的 `sharpjs/` 包含入口模块及其依赖。部署时请保留相对路径。

### 源码调试

在仓库根目录运行 `dotnet build samples/Greetings -c Release -p:SharpJsSourceMap=true`。SharpJs 读取匹配的 Portable PDB，在 `greetings.js` 旁生成 `greetings.js.map`。发布前请检查映射中包含的本地路径。

## 在 C# 中调用 JavaScript

用 `[Chunk(Import = "...")]` 声明外部模块，用 `[Wire]` 选择导出。下面的例子在 Node.js 中调用 `node:path` 的 `basename` 函数。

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

生成的 `files.js` 只导入用到的函数。调用 `Name("docs/guide.md")` 返回 `"guide.md"`。

```js
import { basename } from "node:path";

export function Name(path) {
  return basename(path);
}
```

默认导入使用 `[Wire("default")]`。包名由宿主解析。像 `./vendor/math.js` 这样的相对路径以输出根目录为基准，请将对应的[外部文件](tests/SharpJs.Compiler.Tests/Modules/ExternalModuleTests.cs)随应用一起部署。

## 支持范围与限制

**当前版本在 C# 基础类型和对应 JavaScript 类型共同可表示的范围内，尽量保持语义和执行行为一致。** 这也包括计算中的中间值。SharpJs 优先生成简洁、可读的原生 JS，超出这个范围时不额外生成辅助方法来模拟 C# 的精度或取值范围。详见[类型映射与示例](docs/GOAL.md#43-编组表边界默认值o3-已关闭)。

SharpJs 从入口方法出发，编译可达的应用代码、引用库和 .NET 基础类库方法。部分 .NET API 尚未支持，具体范围见[框架支持说明](docs/GOAL.md#54-可达性截断与虚派发m1m2)和[已知限制](docs/HANDOFF.md)。

| 主题 | 使用约定 |
| --- | --- |
| [路径](docs/SDK.md#模块布局和调用) | 无参 `[Chunk]` 需要匹配的 Portable PDB。命名空间 `Shop.Catalog` 下的 `A.cs` 生成 `Shop/Catalog/A.js`。 |
| [重载](tests/SharpJs.Compiler.Tests/Translation/Modules/ExportOverloadTests.cs) | 导出名以声明文件为准。若重载映射到多组 JS 参数类型，调用公共入口时需将声明中的签名字符串作为首个参数。C# 调用直达已选定的实现。 |
| [对象](docs/SDK.md#值对象) | 用 `[Shape]` 或 `IShapeObject` 显式声明 JS 值对象。`[Wire]` 指定键名，`[Spread]` 展开属性。普通 `record` 保留托管语义。 |
| [枚举](docs/SDK.md#枚举) | 底层为 `long` 或 `ulong` 的枚举使用 `bigint`，其余使用 `number`。`[String]` 让枚举在 JS 边界使用文本。 |
| [整数](tests/conformance/language/arithmetic/WideInteger.cs) | `int` 等 32 位及更窄的整数使用 `number`，`long`、`ulong`、`Int128`、`UInt128` 和 `BigInteger` 使用 `bigint`。`nint`、`nuint` 仍受 `number` 的安全整数范围限制。 |
| [`decimal`](docs/GOAL.md#43-编组表边界默认值o3-已关闭) | 传入 `decimal.GetBits` 顺序的四个 32 位字。返回值是冻结的 `Array` 子类，保留标度和负零。重载选择时与 `double` 同属 `Number` 组。 |

## 参与开发

请先阅读[开发指南](AGENTS.md)和[路线图](docs/ROADMAP.md)。以下命令依次构建解决方案、运行回归测试，并对比 CoreCLR 和内置 LibNode 的执行结果。

```sh
dotnet build SharpJs.slnx -c Release
dotnet test --solution SharpJs.slnx -c Release --no-build
dotnet run --project tests/differential/Differential -c Release --no-build -- run --no-build
```

[编译管线](docs/GOAL.md#51-管线)介绍了从 CIL 到 ILAst 再到 ESTree 的转换与优化。欢迎在 [GitHub Issues](https://github.com/devhxj/SharpJs/issues) 提交问题和最小复现示例。

## 相关项目

- [Jazor](https://github.com/devhxj/Jazor) 为 SharpJs 的模块契约和声明式适配提供了设计参考。
- [ILSpy](https://github.com/icsharpcode/ILSpy) 从 CIL 恢复求值栈和控制流。
- [Acornima](https://github.com/adams85/acornima) 用于构建 JavaScript 语法树并输出代码。

## 许可证

SharpJs 采用 [MIT + No Capture License 1.1](LICENSE)（`LicenseRef-MITNC-1.1`）。这是源码可用许可，未获 OSI 开源认证。第 2 条列明了授权排除范围，再分发时须保留版权声明、许可全文和标识符。[第三方组件](docs/GOAL.md#第三方许可)沿用各自的许可。
