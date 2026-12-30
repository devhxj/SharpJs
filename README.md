<div align="center">

[![今日诗词](https://v2.jinrishici.com/one.svg?font-size=20&spacing=2&color=Chocolate)](https://www.jinrishici.com/)

<h1>SharpJs</h1>

<p><strong>将 .NET 程序集编译为 ES2022 模块，并生成 TypeScript 声明。</strong></p>

<p>
  <a href="global.json"><img alt=".NET 11" src="https://img.shields.io/badge/.NET-11-512BD4" /></a>
  <a href="GOAL.md#55-es2022-特性与运行基线"><img alt="JavaScript ES2022" src="https://img.shields.io/badge/ES2022-323330?logo=javascript&amp;logoColor=F7DF1E" /></a>
  <a href="https://github.com/devhxj/SharpJs/actions/workflows/ci.yml"><img alt="持续集成" src="https://github.com/devhxj/SharpJs/actions/workflows/ci.yml/badge.svg?branch=main" /></a>
  <a href="LICENSE"><img alt="MITNC-1.1 许可证" src="https://img.shields.io/badge/license-MITNC--1.1-red" /></a>
</p>

<p>
  <a href="HANDOFF.md"><img alt="4,887 项回归测试通过" src="https://img.shields.io/badge/tests-4%2C887-2ea44f" /></a>
  <a href="tests/conformance/language"><img alt="348 个 C# 语言样本通过" src="https://img.shields.io/badge/C%23%20cases-348-2ea44f" /></a>
  <a href="HANDOFF.md"><img alt="测试访问了全部 98 种有效 ILSpy 节点" src="https://img.shields.io/badge/ILSpy%20nodes-98%2F98-2ea44f" /></a>
</p>

<p><a href="#快速开始">快速开始</a> · <a href="tests/corpus">示例</a> · <a href="docs/README.md">文档</a> · <a href="ROADMAP.md">路线图</a> · <a href="HANDOFF.md">测试报告</a></p>

<p><strong>简体中文</strong> · <a href="README.en.md">English</a></p>

</div>

## 在 JavaScript 中调用 C#

用 `[Chunk]` 指定模块路径，SharpJs 会把公开的静态方法导出为 JavaScript 函数。浏览器和 Node.js 都能直接加载生成的模块，无需安装 .NET 运行时。

```csharp
using SharpJs.Web;

[Chunk("features/greetings.js")]
public static class Greetings
{
    public static string Create(string name) => $"Hello, {name}";
}
```

在输出目录下的 JavaScript 文件中，按名称导入 `Create` 即可调用。

```js
import { Create } from "./features/greetings.js";

console.log(Create("Ada")); // Hello, Ada
```

## 快速开始

使用 [global.json](global.json) 指定的 .NET 11 SDK，在仓库根目录打包并构建 [Greetings 示例](samples/Greetings/Greetings.csproj)。示例从 [本地包源](samples/NuGet.Config) 还原，使用和[差分测试](tests/corpus/greetings/Greetings.cs)相同的 C# 源码。

```sh
dotnet pack src/SharpJs.Sdk -c Release -o artifacts/packages
dotnet pack src/SharpJs.Web -c Release -o artifacts/packages
dotnet build samples/Greetings -c Release
node samples/Greetings/demo.mjs
# Hello, Ada
```

`dotnet build` 自动生成 `artifacts/greetings/` 下的脚本和声明。[demo.mjs](samples/Greetings/demo.mjs) 演示 Node.js 如何加载入口。

<details>
<summary>查看生成的模块和 TypeScript 声明</summary>

`features/greetings.js` 从 `bcl/StringModule.js` 导入字符串拼接函数。部署时请保留输出目录中的相对路径。

```js
import { _ed4005d0c4e10889 } from "../bcl/StringModule.js";

export function Create(name) {
  return _ed4005d0c4e10889("Hello, ", name);
}
```

`features/greetings.d.ts` 描述入口的公开接口。

```ts
export function Create(name: string): string;
```

入口也可以使用 `.mjs` 扩展名，对应的声明文件为 `.d.mts`。

</details>

## 接入自己的项目

将两个本地包所在的 `artifacts/packages` 加入项目的 NuGet 源。在项目中引入 [SharpJs.Sdk](src/SharpJs.Sdk/) 并引用 [SharpJs.Web](src/SharpJs.Web/SharpJs.Web.csproj)，然后运行 `dotnet build`。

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

[SharpJs.targets](src/SharpJs.Sdk/build/SharpJs.targets) 直接在 MSBuild 中编译实现 DLL。默认输出目录是 `$(TargetDir)sharpjs`。`dotnet publish` 将脚本、声明和映射复制到发布目录的 `sharpjs/`，保留模块的相对路径。每个应用应使用独立的输出目录。

用 `[Wire]` 自定义导出名，用 `[Snippet]` 为 `extern` 成员提供 JavaScript 表达式。跨模块调用直接写 C#，SharpJs 会生成对应的 `import`。[跨模块示例](tests/corpus/two-modules/A.cs)

调用已有 ESM 时，用 `Chunk.Import` 声明静态 `extern` 方法或只读属性。以下 Node.js 示例通过 `[Wire]` 选择具名导出。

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

`files.js` 只导入用到的 `basename`。包由宿主解析，`./vendor/math.js` 一类路径相对输出根，外部文件由应用部署。默认导入使用 `[Wire("default")]`。[外部模块测试](tests/SharpJs.Compiler.Tests/ExternalModuleTests.cs)

### 构建设置

| 用途 | MSBuild 设置 |
| --- | --- |
| 指定输出目录 | `SharpJsEmitOutDir` |
| 增加依赖的实现目录 | `<SharpJsReference Include="../implementations" />` |
| 生成源码映射 | `SharpJsSourceMap=true` |
| 声明顶层等待模块 | `<SharpJsTopLevelAwait Include="files.js" />` |

SDK 按项目的框架引用、目标框架和 RID 选择实现程序集，自动跟踪构建输入和产物。详细设置见 [SDK 使用说明](docs/SDK.md)。

### 源码调试

运行 `dotnet build -p:SharpJsSourceMap=true`。SharpJs 读取匹配的 Portable PDB，生成 `features/greetings.js.map`。发布前请检查源码映射中的路径。[浏览器断点验证](docs/ARCHITECTURE-REVIEW.md#源码调试和控制流)

## 编译原理与支持范围

SharpJs 读取 `dotnet build` 生成的实现程序集。应用、引用库、.NET 基础类库和内部自举模块中的可编译方法共用 **CIL → ILSpy ILAst → ESTree** 管线。ILSpy 负责恢复求值栈和控制流。带警告的方法树继续编译，警告随方法记录保留。

可以直接调用受支持的 .NET API。编译器在通用 ILAst 变换后统一执行白名单优化。维护者可以在 `SharpJs.BCL` 中按重载扩充声明，逐步提升生成代码的可读性和性能。部分框架方法尚未支持，详见[框架支持范围](docs/CIL-FIRST.md#框架-il-的当前边界)。

`SharpJs.Web` 用 `[Realm]` 标记宿主作用域，用 `[Pack]` 让 `Promise.all(items)` 接收整个数组。两个特性均已公开，编译器只在核实版本和公开契约的 Web 程序集中解释它们。当前最低契约是 `SharpJs.Web 1.1` 和工具侧的 `SharpJs.BCL 1.0`。[原生声明规则](docs/JAZOR-ECMASCRIPT-REUSE.md#原生声明的归属)

普通类使用 `[Shape]` 或实现 `IShapeObject` 后生成 JS 值对象，`[Wire]` 指定键，`[Spread]` 指定展开。普通 `record class` 保留托管语义，`record struct` 按值复制。枚举默认输出数值，标注 `[String]` 后在 JS 边界输出文本。[值对象投影](docs/JAZOR-ECMASCRIPT-REUSE.md#值对象投影) · [枚举投影](docs/JAZOR-ECMASCRIPT-REUSE.md#枚举投影)

### 模块名和重载

省略 `[Chunk]` 的路径时，SharpJs 从匹配的 Portable PDB 读取源文件名。例如命名空间 `Shop.Catalog` 中的 `A.cs` 生成 `Shop/Catalog/A.js`。同文件、同命名空间内的入口共享模块。声明优先保留原名，发生冲突时才分配稳定的唯一名。导入方可用 `import { A as A$1 }` 避让局部名称。所有导出与 `.d.ts` 共用最终名称。

重载按映射后的参数类型序列分组。只有 `Find(int)` 和 `Find(double)` 时，两者都接受 JS 数字，一个直接导出为 `Find`，另一个以带签名摘要的名称导出。加入 `Find(string)` 后，`Find(hash, ...args)` 分别选择数字和字符串入口。JS 调用方从 `.d.ts` 取得签名字面量，也可以直接调用具体实现。C# 调用始终直达已选定的实现。

`decimal` 与 `double` 同属 `Number` 组，共存时优先使用 `double` 入口。十进制实现保留尾数和小数位数，实际参数以生成的声明为准。数值运算尽量与 C# 一致，原生数学函数的末位舍入可能有差异。详见[边界规则](GOAL.md#43-编组表边界默认值o3-已关闭)和[重载测试](tests/SharpJs.Compiler.Tests/Translation/ExportOverloadTests.cs)。

## 相关文档

| 主题 | 入口 |
| --- | --- |
| 导出规则、类型映射与诊断 | [设计契约](GOAL.md) |
| 对照 C# 输入与 JavaScript 输出 | [翻译示例](tests/SharpJs.Compiler.Tests/Translation/ModuleTests.cs) |
| ILSpy、白名单优化与代码生成 | [编译管线](docs/CIL-FIRST.md) |
| 运行测试与复现结果 | [验证命令](ROADMAP.md#复现与验证命令) · [测试报告与已知限制](HANDOFF.md) |

## 参与开发

[测试 CLI](tests/SharpJs.Cli/) 用于检查 IL、可达闭包和发射结果。[SharpJs.Manifest](scripts/SharpJs.Manifest/) 单独生成绑定骨架。业务构建无需这两个工具。差分测试使用内置的 LibNode。

```sh
dotnet build SharpJs.slnx -c Release
dotnet test --solution SharpJs.slnx -c Release --no-build
dotnet run --project tests/differential/Differential -c Release --no-build -- run --no-build
```

SharpJs 的模块契约与声明式适配参考了 [Jazor](https://github.com/devhxj/Jazor)。编译器使用 [ILSpy](https://github.com/icsharpcode/ILSpy) 恢复方法结构，使用 [Acornima](https://github.com/adams85/acornima) 构建和输出 JavaScript。

## 许可证与反馈

SharpJs 采用 [MIT + No Capture License 1.1（MITNC-1.1）](LICENSE)，标识符为 `LicenseRef-MITNC-1.1`。这是源码可用许可，未获 OSI 开源认证。第 2 条所列的排除主体不享有本许可授予的权利。其他使用者可在遵守条款的前提下商用、修改和再分发。再分发时请保留版权声明、许可全文和标识符。

[第三方组件](docs/README.md#第三方许可)沿用各自的许可。欢迎在 [GitHub Issues](https://github.com/devhxj/SharpJs/issues) 提交问题和建议。
