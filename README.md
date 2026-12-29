<div align="center">

[![今日诗词](https://v2.jinrishici.com/one.svg?font-size=20&spacing=2&color=Chocolate)](https://www.jinrishici.com/)

<h1>SharpJs</h1>

<p><strong>将 .NET 程序集编译为 ES2022 模块，并生成 TypeScript 声明。</strong></p>

<p>
  <a href="global.json"><img alt=".NET 11" src="https://img.shields.io/badge/.NET-11-512BD4" /></a>
  <a href="GOAL.md#55-es2022-特性与运行基线"><img alt="JavaScript ES2022" src="https://img.shields.io/badge/ES2022-323330?logo=javascript&amp;logoColor=F7DF1E" /></a>
  <a href="https://github.com/devhxj/SharpJs/actions/workflows/ci.yml"><img alt="持续集成" src="https://github.com/devhxj/SharpJs/actions/workflows/ci.yml/badge.svg?branch=main" /></a>
  <a href="LICENSE"><img alt="MIT 许可证" src="https://img.shields.io/badge/license-MIT-2ea44f" /></a>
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

使用 [global.json](global.json) 指定的 .NET 11 SDK，在仓库根目录编译 [Greetings 示例](tests/corpus/greetings/Greetings.cs)。

```sh
dotnet build SharpJs.slnx -c Release
dotnet run --project src/SharpJs.Cli -c Release --no-build -- emit \
  tests/corpus/greetings/bin/Release/net11.0/Greetings.dll \
  --out artifacts/greetings --framework
```

将上面的 JavaScript 保存为 `artifacts/greetings/demo.mjs`，然后在仓库根目录用 Node.js 运行示例。

```sh
node artifacts/greetings/demo.mjs
# Hello, Ada
```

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

业务项目引用 [SharpJs.Web](src/SharpJs.Web/SharpJs.Web.csproj)，用 `[Wire]` 自定义导出名，用 `[Snippet]` 为 `extern` 成员提供 JavaScript 表达式。跨模块调用直接写 C#，SharpJs 会生成对应的 `import`。[跨模块示例](tests/corpus/two-modules/A.cs)

导入 [SharpJs.targets](src/SharpJs.Compiler/build/SharpJs.targets) 后，`dotnet build` 会在生成程序集后增量编译 JavaScript。每个应用请使用独立的输出目录，后续构建会按 `.sharpjs.hash` 清理过期产物。

| 用途 | 命令行选项 | MSBuild 属性 |
| --- | --- | --- |
| 指定输出目录 | `--out` | `SharpJsEmitOutDir` |
| 读取共享框架实现 | `--framework` | 由构建目标自动传入 |
| 生成源码映射 | `--source-map` | `SharpJsSourceMap=true` |
| 关闭白名单优化 | `--no-whitelist-optimizations` | `SharpJsWhitelistOptimizations=false` |

### 源码调试

在 `emit` 命令末尾加上 `--source-map`，SharpJs 会读取匹配的 Portable PDB，生成 `features/greetings.js.map`。映射保留源文件路径，发布前请检查是否包含本机目录。[浏览器断点验证](docs/ARCHITECTURE-REVIEW.md#源码调试和控制流)

## 编译原理与支持范围

SharpJs 读取 `dotnet build` 生成的实现程序集。应用、引用库、.NET 基础类库和内部自举模块中的可编译方法共用 **CIL → ILSpy ILAst → ESTree** 管线。ILSpy 负责恢复求值栈和控制流。带警告的方法树继续编译，警告随方法记录保留。

可以直接调用受支持的 .NET API。白名单可逐个重载改善生成代码的可读性和性能。关闭优化后，基础 ILAst 翻译和平台适配仍然有效。部分框架方法尚未支持，详见[框架支持范围](docs/CIL-FIRST.md#框架-il-的当前边界)。

`SharpJs.Web` 用 `[Realm]` 标记宿主作用域，用 `[Pack]` 让 `Promise.all(items)` 接收整个数组。两个特性均已公开，编译器只在内置 Web 程序集中解释它们。[原生声明规则](docs/JAZOR-ECMASCRIPT-REUSE.md#原生声明的归属)

纯数据 `record class` 可以生成对象字面量。需要类型身份、虚分派或自定义行为的记录保留托管语义。`record struct` 按值复制。枚举默认输出 `number`，标注 `[String]` 后在 JS 边界输出文本，可用 `[Wire]` 指定成员拼写。[记录投影](docs/JAZOR-ECMASCRIPT-REUSE.md#记录投影) · [枚举投影](docs/JAZOR-ECMASCRIPT-REUSE.md#枚举投影)

## 相关文档

| 主题 | 入口 |
| --- | --- |
| 导出规则、类型映射与诊断 | [设计契约](GOAL.md) |
| 对照 C# 输入与 JavaScript 输出 | [翻译示例](tests/SharpJs.Compiler.Tests/Translation/ModuleTests.cs) |
| ILSpy、白名单优化与代码生成 | [编译管线](docs/CIL-FIRST.md) |
| 运行测试与复现结果 | [验证命令](ROADMAP.md#复现与验证命令) · [测试报告与已知限制](HANDOFF.md) |

## 参与开发

完成 Release 构建后，在仓库根目录运行回归测试，再对照 CoreCLR 和 Node.js 的执行结果。差分测试使用内置的 LibNode。

```sh
dotnet test --solution SharpJs.slnx -c Release --no-build
dotnet run --project tests/differential/Differential -c Release --no-build -- run --no-build
```

SharpJs 的模块契约与声明式适配参考了 [Jazor](https://github.com/devhxj/Jazor)。编译器使用 [ILSpy](https://github.com/icsharpcode/ILSpy) 恢复方法结构，使用 [Acornima](https://github.com/adams85/acornima) 构建和输出 JavaScript。

## 许可证与反馈

SharpJs 采用 [MIT 许可证](LICENSE)。欢迎在 [GitHub Issues](https://github.com/devhxj/SharpJs/issues) 提交问题和建议。
