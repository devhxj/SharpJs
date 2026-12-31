# SharpJs SDK

[查看 Greetings 接入流程图](https://github.com/devhxj/SharpJs/blob/main/docs/assets/application.svg)

使用 .NET 11 构建。项目的包源需要同时提供 `SharpJs.Sdk` 和 `SharpJs.Web`。前者提供 MSBuild 编译任务和 Roslyn 分析器，后者是业务代码引用的契约与宿主声明。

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

```csharp
using SharpJs.Web;

[Chunk("features/greetings.js")]
public static class Greetings
{
    public static string Create(string name) => $"Hello, {name}";
}
```

运行 `dotnet build -c Release`。从 `bin/Release/net11.0/sharpjs/` 加载模块，保留入口和依赖之间的相对路径。

```js
import { Create } from "./features/greetings.js";

console.log(Create("Ada")); // Hello, Ada
```

## 模块布局和调用

使用 `[Chunk]` 时保留匹配的 Portable PDB 或嵌入式 PDB。命名空间 `Shop.Catalog` 的 `A.cs` 对应 `Shop/Catalog/A.js` 和 `Shop/Catalog/A.d.ts`。同名分部文件优先，缺少源文件位置时报 `SJS0001`。需要固定发布路径时，使用 `[Chunk("features/greetings.js")]`。源码映射开关只控制调试映射的生成。

跨模块调用可直接写 C#。JS 调用方按生成的声明选择导出。仅参数名或返回值不同不会产生新的 JS 参数组。多个组共用一个名字时，首个参数是声明文件中的签名字符串，其余参数按顺序传入。无效签名或错误实参数量会抛出 `TypeError`。每个实现也有独立的具名导出。使用这些导出时，以各自声明的参数类型为准。例如十进制实现接收带尾数和小数位数的对象，即使它和 `double` 属于同一重载组。

同一命名空间、同一源文档中的多个无参入口共享文件。不同类的同名方法各自保留自己的重载组。显式指定相同输出路径，或不同文档映射到同一输出路径，会触发 `SJS0003`。

普通宽整数使用 `number`，超过安全整数范围时可能丢失低位。例如 `2 ** 53 + 1` 与 `2 ** 53` 相等。需要精确计数时，在 C# 中使用 `System.Numerics.BigInteger`，在 JavaScript 中传入 `bigint`。

## 值对象

把坐标传给 JavaScript 时，可以直接指定属性名。

```csharp
using SharpJs.Web;

[Shape]
public class Position(int x, int y)
{
    [Wire("x")] public int X { get; } = x;
    [Wire("y")] public int Y { get; } = y;
}

public class Options : IShapeObject
{
    [Wire("enabled")] public bool Enabled { get; set; }
}
```

`Position` 对应 `{ x, y }`，新建的 `Options` 默认带有 `enabled: false`。两种声明共用同一套布局规则，类型声明也使用相同的键。

- 构造参数按原顺序各计算一次。`[Spread]` 展开自有且可枚举的属性，后写入的值覆盖同名键。
- 仅使用 `[Wire]` 或 `[Spread]` 不会把普通类变成值对象。普通 `record` 保留托管语义。
- 展开后无法还原原属性对象。读取该属性或依赖额外的构造逻辑时，编译器会报告 `SJS0014`。

## 枚举

枚举默认传数值。标记 `[String]` 后传文本，默认使用成员名。`[Wire("")]` 明确指定空字符串。作为值对象的默认值时，文本枚举需要能表示零值。

## 源码调试

在项目目录运行 `dotnet build -c Release -p:SharpJsSourceMap=true`。打开浏览器开发者工具，加载生成的模块，在源文件列表中找到 `Greetings.cs`。在 `Create` 里设好断点，再调用一次这个函数。

如果看不到源码，先检查脚本旁是否有 `.map` 文件，再确认浏览器能访问映射指向的 C# 文件。映射只记录位置，不含源码。发布前检查其中的本地路径。

## 构建约定

| 项目设置 | 用途 |
| --- | --- |
| `SharpJsEmitOutDir` | 指定独立的输出目录，默认 `$(TargetDir)sharpjs`。多目标项目自定义目录时要区分目标框架和 RID |
| `SharpJsSourceMap` | 设为 `true` 后读取匹配的 Portable PDB，给有源码位置的脚本生成相邻映射 |
| `SharpJsReference` | 可重复的目录项，例如 `<SharpJsReference Include="../implementations" />`，提供附加的实现 DLL |
| `SharpJsTopLevelAwait` | 可重复的模块路径项，例如 `<SharpJsTopLevelAwait Include="features/greetings.js" />`。依赖环中的顶层等待会触发 `SJS0013` |
| `SharpJsAnalyzerEnabled` | 默认启用分析器。设为 `false` 只关闭 Roslyn 预检，编译器照常检查 |
| `SharpJsEnabled` | 默认启用发射与发布。设为 `false` 可单独运行 C# 构建和分析器 |

`SharpJs.targets` 在 .NET SDK 复制实现程序集后调用编译器。它按项目的框架引用和运行时版本提供实现目录，按目标框架及 RID 读取还原资产。交叉构建缺少匹配实现时，应通过 `SharpJsReference` 指向目标的实现目录。引用程序集只包含签名，不能用于编译方法体。白名单优化在每次编译时执行。

成功编译后，`@(SharpJsOutput)` 列出脚本、声明和映射。后续 MSBuild 目标可用 `AfterTargets="SharpJsEmit"` 消费这些文件。`dotnet publish` 在发布目录的 `sharpjs/` 下保留模块布局。`dotnet publish --no-build` 使用上一次成功构建的清单，请使用相同的配置和输出目录。`dotnet clean` 按归属清单清理构建产物。

保留构建目录中的 `.sharpjs.hash` 供下一次增量校验。不要手动修改生成文件。编译错误会保留上一次成功发布的产物，调用方应以本轮构建结果决定是否部署。

## 许可

SharpJs.Sdk 与 SharpJs.Web 采用 MIT + No Capture License 1.1（`LicenseRef-MITNC-1.1`）。完整授权、排除范围和再分发条件见包内的 `LICENSE`。第三方许可与声明位于 `licenses/`。
