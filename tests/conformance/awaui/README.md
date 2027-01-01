# AwAUI Browser 迁移实验

**官方计数器已通过 SharpJs 原生 JS 对照。** AwAUI 侧只替换 NetWasm 宿主和互操作。WebGL2 和 Canvas 2D 各 7 个检查点，14 对截图与 .NET WebAssembly 基线逐字节一致。正式对照使用原版徽标。要查看带 `SharpJs` 徽标的页面，请按下方[本机展示](#本机展示)独立构建。实验范围、已解决的编译器缺口和验证边界见 [AwAUI 专题计划](../../../docs/AwAUI.md)。

## 统一使用 bigint 后的复测

使用 .NET SDK 11.0.101 和 Chrome 158.0.8127.88 重跑下方的普通构建、输入审计、字形差分和正式浏览器对照。编译器 SHA-256 为 `7f4bddde371aa0dcfafc4ed4ce092b2c082e32e9fc501e94ed3ca02113c098b4`，BCL 为 `58a1f30254e6a80b791d77bd8a17bfba078c250a210630241e0d95db13c77507`。

原版应用 DLL 保持不变。20,536 个可达方法实例中有 2,734 个带泛型实参，构建为 0 错误、0 警告。765 个字形掩码、2,040 次查询和 14 对截图均一致。WebGL2 和 Canvas 2D 各记录 3,854 次请求，包含刷新。下方的输入摘要、实测结果和全量回归数字来自最初通过对照的版本，保留供复现和比较。

## 首轮对照输入

- [官方模板](official/)来自 `AwAUI.Templates@0.4.0`，选择 `awaui-browser-app --Framework net11.0 -n AwAUIBrowserApp`，其余选项使用默认值。独立生成的文件集合及内容与这里的 7 个文件相同。许可见 [LICENSE.AwAUI](LICENSE.AwAUI)。
- [上游提交 70a7466](https://github.com/AwAUI/AwAUI/tree/70a74661b4ff827a5be137ce0a0a56527e7c7e6b)对应三个宿主包和组件生成器。原版工程使用 `Microsoft.NET.Sdk.WebAssembly`。适配参考上游 `ShadcnGallery.NetWasm` 复用 Browser 与 WebGL 源码的方式，实验不需要构建图库工程。
- 复测使用基于 `d7e11b1a3e378098abcd5bd150150a28a9a90249` 的 SharpJs 工作树，含本轮编译器、BCL 和测试改动。工具链为 .NET SDK 11.0.101、CoreCLR 和 ILDasm 11.0.1、Roslyn 5.13.0、Playwright 1.66.1、Chrome 158.0.8127.88 无头模式，允许 SwiftShader。字形掩码对照使用 SharpJs.NodeHost 内嵌的 Node.js 26.15.0，独立模块导入使用 Node.js 26.15.1。

| 本机输入 | SHA-256 |
| --- | --- |
| 模板包 | `50c0a98e575c7be9c7d1c98eeab3474daa0092e32ccf3c2bf49f8a999d7f98a8` |
| 原版及 SharpJs 输入中的 `AwAUIBrowserApp.dll` | `93ba1446172efbdc4da81770adca865c16b2e1f0273e6a8378d81bb835055660` |
| 两份 Browser.App 中的 Noto Sans 字体 | `f3961a9cde016d41a4879aecda1474d3a36d6bf54fa0e4643de029cc2248b0e8` |
| 复测的 `SharpJs.Compiler.dll` | `ec53ee265f1b944762bef048ab4de1d5de88f44d85ddf60884f9974df9a2f34b` |
| 复测的 `SharpJs.BCL.dll` | `22c9448ffdca94f1fd22418e9cd4b0d7666568cd6cfef6642a3ca21ffc5c5e9f` |
| 官方和 SharpJs WebGL2 首帧 PNG | `67ae3a4214c63faa81c5c9dd91fa21791e4e40a9baba08ac8a49c385ec4735d7` |

应用 DLL 可能随检出路径和工具链改变。输入审计按本次官方构建和 SDK 实际输入逐个比较，还要求审计加载的编译器和 BCL 与 SDK 完全一致。截图以同次运行、同一浏览器和同一渲染器的官方帧为基准。

## 复现

从仓库根目录运行。项目独立于解决方案。将 `CHROME` 设为本机 Chrome 或 Chromium 可执行文件的路径。Playwright 将测试域名下的请求直接映射到本机文件。

先构建工具和官方对照，保留生成器输出。

```sh
dotnet build src/SharpJs.Sdk -c Release --disable-build-servers -m:1
dotnet publish tests/conformance/awaui/official -c Release --disable-build-servers -m:1 \
    -p:EmitCompilerGeneratedFiles=true
dotnet run --file tests/conformance/awaui/check-inputs.cs -c Release -- --template
dotnet run --file tests/conformance/awaui/check-browser.cs -c Release -- "$CHROME" --baseline
```

生成互操作副本，再从固定输入独立重建并校验。首次需要访问 GitHub 和 NuGet。若单个源码请求失败，脚本通过 GitHub Contents API 重试同一提交的同一文件，仍须通过 SHA-256 校验。已有缓存时 `--check` 无需下载源码，发现差异即报错，不覆盖构建副本。

```sh
dotnet run --file tests/conformance/awaui/prepare-interop.cs -c Release
dotnet run --file tests/conformance/awaui/prepare-interop.cs -c Release -- --check
node --check tests/conformance/awaui/native/main.js
node --check tests/conformance/awaui/obj/interop/js/awaui-browser.js
node --check tests/conformance/awaui/obj/interop/js/awaui-webgl.js
```

构建完整入口，核对程序集、可达性、字形掩码和独立互操作，再执行两套页面对照。最后一条命令会首先重跑官方页面，逐步比较 SharpJs 的截图。

```sh
dotnet build tests/conformance/awaui/native -c Release --disable-build-servers -m:1
dotnet run --file tests/conformance/awaui/check-inputs.cs -c Release
dotnet run --file tests/conformance/awaui/check-masks.cs -c Release
dotnet run --file tests/conformance/awaui/check-interop.cs -c Release -- "$CHROME"
dotnet run --file tests/conformance/awaui/check-browser.cs -c Release -- "$CHROME"
```

在构建命令末尾追加 `-p:SharpJsSourceMap=true` 可复测开启 Source Map 的路径。分别保存两次的 `native/bin/Release/wwwroot`，运行 `dotnet run --file scripts/csharp/inspect-emission.cs -c Release -- <普通目录> <带映射目录>` 即可检查 ES2022 语法、映射和 JS 内容。正式入口使用官方 HTML 启动，`browser.js` 和 `callbacks.js` 均由 SDK 生成。

## 本机展示

完成上面的 SDK 构建和互操作准备后执行。脚本只在 `artifacts/awaui/preview-build/` 复制的 `MainPage.awaui` 中替换唯一的平台徽标，然后重新运行官方组件生成器和 SharpJs。展示版通过 [Preview.targets](Preview.targets) 使用与多页示例相同的[分包目标](../../../samples/AwAUI/BrowserBundle.targets)。原始 ESM 保留在展示工程的 `bin/Release/modules/`，预览只读取 `bin/Release/site/`。单页应用没有延迟路由，HTML 只加启动模块的预加载提示。正式对照仍使用原始 ESM 和未经修改的官方 HTML。

```sh
dotnet run --file tests/conformance/awaui/prepare-preview.cs -c Release
dotnet build artifacts/awaui/preview-build/native -c Release --disable-build-servers -m:2
dotnet run --file tests/conformance/awaui/check-browser.cs -c Release -- "$CHROME" --preview
dotnet run --file tests/conformance/awaui/serve-preview.cs -c Release
```

在本机打开 [WebGL2](http://127.0.0.1:8127/) 或 [Canvas 2D](http://127.0.0.1:8127/?renderer=software)。服务只监听本机回环地址，按 Ctrl+C 停止。端口占用时可在启动命令末尾加 `-- --port 8129`。

展示检查独立验证徽标、两种渲染器和七步交互，截图与正式对照分开存放。首屏和刷新分别按分包图核对请求，点击与调整尺寸不应触发新下载。检查脚本逐文件拦截请求，计时包含 Playwright 的开销。[首屏对照](../../../docs/AwAUI.md#计数器展示版首屏)使用本机 HTTP 服务测量。

### 分包前后的冷启动对照

构建展示版后，可以独立运行[测量脚本](measure-preview.cs)。脚本根据 `browser.modules` 还原原始模块目录，在本机临时端口同时提供原始和分包页面。两边使用同一次生成的带 `SharpJs` 徽标的应用，不读取正式对照的运行时文件。

```sh
dotnet run --file tests/conformance/awaui/measure-preview.cs -c Release -- "$CHROME"
dotnet run --file tests/conformance/awaui/measure-preview.cs -c Release -- "$CHROME" --network
```

默认测 8 轮。加 `--network` 后测 4 轮，使用与[多页示例](../../../samples/AwAUI/README.md#浏览器验证)相同的 Chromium 限速和首帧时点。每轮交换启动顺序，每次使用全新的浏览器上下文和 800 × 600 视口。原始模块数较多，限速时完成 4 轮可能需要数分钟。传输量按磁盘文件核对，包含 HTML 和 `main.js`。各轮记录保存到 `artifacts/awaui/browser/preview/timings.json` 和 `network.json`。

## 宿主改动

[准备脚本](prepare-interop.cs)按[清单](interop/sources.sha256)校验 48 个上游 C# 文件和 2 个 NuGet JS 资源，在 `obj/interop/` 生成构建副本。共 14 个输入文件发生互操作变更。官方应用、源码缓存和 NuGet 包都不打补丁。

| 位置 | 允许的变化 |
| --- | --- |
| [启动工程](native/Browser.csproj) | 保留官方 HTML。ESM 调用 `Start([])`，再从原版应用 DLL 调用 `Program.Main`。不单独编译或构造组件 |
| [Browser.App](interop/App/AwAUI.Browser.App.csproj) | 通过 SharpJs.Web 读取 `location.search` 和 `location.href`，从原包提取并按原名嵌入字体 |
| [Browser](interop/Browser/AwAUI.Browser.csproj) | 按行复制 Canvas RGBA 帧。剪贴板、文件与通知图片使用字节数组。尺寸、偏好等 `double[]` 返回值使用 `Float64Array` |
| [WebGL](interop/WebGL/AwAUI.Rhi.WebGL.csproj) | 传递命令和数据数组及各自的有效长度。回读目标沿用 32 位字段，JS 保存目标数组，`Dispose` 时释放句柄。保留原版编码、着色器和像素转换 |

[共用封送补丁](../../../samples/AwAUI/interop/marshal.patch)和 [0.4.0 宿主补丁](interop/netwasm.patch)依次作用于副本。[声明转换](../../../samples/AwAUI/interop/BrowserBindings.cs)仅在指定互操作类型上把 76 个 `JSImport` 声明转为现有 `Chunk(Import)` 和 `Wire`。另有两个回读句柄操作。29 个 `JSExport` 回调由 `Callbacks.g.cs` 原样转交，JS 模块在 `init()` 中加载 `callbacks.js`。沿用上游 `AWAUI_NETWASM` 条件排除两处 `JSHost.ImportAsync`，保留 `OperatingSystem.IsBrowser()` 检查。

[0.4.2 应用示例](../../../samples/AwAUI/README.md)共用封送和声明转换，但采用独立版本的宿主、输入清单和浏览器检查。下方逐帧比较仅覆盖 0.4.0 的计数器。

## 实测结果

| 检查 | 结果 |
| --- | --- |
| 官方 WebGL2 | 通过，84 次请求 |
| 官方 `?renderer=software` | 通过，Canvas 2D，82 次请求 |
| C# 构建与输入 | 通过。17 个程序集与官方输出逐字节一致，3 个宿主程序集与各自构建产物一致，20 个程序集身份均匹配 |
| [独立互操作检查](check-interop.cs) | 通过。CoreCLR 验证带行填充的位图。Chrome 核对 78 个 ESM 函数名，验证 Canvas 像素、剪贴板暂存、文件选择和下载切片、原版编码器生成的 WebGL2 纹理上传和回读、释放后拒绝写入 |
| [SharpJs 输入分析](check-inputs.cs) | 20,523 个可达方法实例，2,735 个带泛型实参，0 条可达性诊断。确认 `RunAsync<MainPage>`、组件状态与指针回调、原版 `Vector128Kernels.FillPixels` 可达。29 个回调的导出名与 JS 调用点一致。未发现可达的 `System.Runtime.InteropServices.JavaScript` 引用 |
| 完整 SharpJs 编译 | 初次分析报告 1 个错误，首次完整翻译报告 1,936 个错误。复测开启和关闭 Source Map 时均为 0 警告、0 错误 |
| 模块与确定性 | 1,925 个 ES2022 模块，14,974 条静态相对导入均可解析。128 个 Source Map，0 个控制流分派器。同一组输入重复构建，普通和带映射的两个输出目录分别逐字节一致 |
| [字形掩码差分](check-masks.cs) | CoreCLR 加载官方 `AwAUI.Text.dll`，LibNode 加载 SharpJs 完整入口生成的模块。255 个区间的 765 个 64 位掩码和 2,040 次 `MayHave` 查询全部一致。涵盖空区间、单个字形、跨第 63 位和全位命中的区间 |
| [正式浏览器对照](check-browser.cs) | SharpJs WebGL2 与 Canvas 2D 各 3,852 次请求，均含一次刷新。每个检查点的 PNG 与相同后端的官方结果逐字节一致，未请求 Wasm、托管程序集或 .NET 加载器 |
| 展示副本 | WebGL2 与 Canvas 2D 均显示 `AwAUI 0.4.0 · SharpJs`，两种渲染路径分别通过七步交互 |

两套页面均从无障碍节点读取位置和文字，真实鼠标点击命中 canvas。七个检查点的计数依次为 `0 → 1 → 2 → 2 → 2 → 3 → 0`，覆盖点击按钮外、调整视口和刷新。每次导航单独记录加载和等待就绪的耗时。Playwright 逐文件拦截请求会引入额外开销，不能用该耗时推算线上性能。

另用 Playwright 访问本机展示地址，Chrome 158.0.8127.88、Firefox 162.0.1 和 WebKit 27.2 均在 WebGL2 和 Canvas 2D 下通过七步交互。各步核对了 `SharpJs` 徽标、计数、状态文字、画布尺寸和渲染上下文，网络记录中未出现 .NET 加载器、程序集或 Wasm 请求。与官方页面逐帧比较 PNG 的检查只在 Chrome 中执行。

独立检查中，C# 编码器在 CoreCLR 运行，Chrome 直接调用模块。完整页面使用 SharpJs 生成的回调处理点击和尺寸变化。通知权限、系统剪贴板、硬件 GPU、备用字体在线下载和原生 NativeAOT 二进制未验证。

空源码缓存复测生成的 52 个文件与本地副本逐字节相同。单独改动临时副本的 `Callbacks.g.cs` 后，`--check` 拒绝了该输入并保留改动。相同工具和输入下连续两次分析，六份审计文件逐字节相同。两次官方浏览器检查的 14 张截图也逐字节相同。原版 WebGL2 控制台有 `ReadPixels` 性能提示，未出现页面错误。

## 编译器回归

在本次实验使用的工作树上构建并运行解决方案回归。构建为 0 警告、0 错误，13,148 项测试全部通过，0 失败、0 跳过。其中编译器 12,984 项，分析器 164 项。测试前后核对了测试程序集、编译器和 BCL 的 SHA-256，结果一致。

```sh
dotnet build SharpJs.slnx -c Release
dotnet test --solution SharpJs.slnx -c Release --no-build
```

[位掩码测试](../../SharpJs.Compiler.Tests/Translation/Expressions/WideBitStorageTests.cs)检查局部变量、闭合字段、私有方法和跨模块读写，同时验证取址、字节视图、Worker 共享静态字段和公开接口的数值边界。[差分测试](../../differential/README.md#构建与运行)在开启和关闭 Source Map 时分别跑完 29 个项目、4,475 个场景，两轮均通过。每轮有 28 个场景按各端独立的数值预期核对。模块图、声明和重复发射检查也通过。

初次分析的诊断已解决。复测时仍要求 `ObserveDragEnd` 和 `CompletedEffect` 都可达，保留原始记录便于对照。

```text
SJS0009: error AwAUI.UI.InputManager::AwAUI.Platform.DragDropEffects CompletedEffect(System.Threading.Tasks.Task<AwAUI.Platform.DragDropEffects>) IL_001A instance AwAUI.Platform.DragDropEffects System.Threading.Tasks.Task<AwAUI.Platform.DragDropEffects>::get_Result() — Task.Result requires a proven completed task (blocking-over-async is not supported in JS runtimes).
```

[专题计划](../../../docs/AwAUI.md)记录了调用方的完成性保证，以及 `IsBrowser()` 返回常量的独立风险。本地证据均在 `artifacts/awaui/` 下。

- `browser/official/`、`browser/sharpjs/` 和 `browser/preview/` 保存 WebGL2 逐步截图、DOM、控制台和请求列表，对应的 `-software/` 目录保存 Canvas 2D 的结果。
- `interop/inputs.sha256`、`tools.sha256`、`methods.tsv`、`callbacks.txt`、`external.tsv` 和 `analysis.log` 由输入审计写入。
- `fixes/` 下的分轮记录保存编译日志、工具摘要、模块检查和浏览器结果。早期诊断及 ILDasm 的 `ObserveDragEnd.il`、`CompletedEffect.il`、`IsBrowser.il` 留在 `interop/`。
