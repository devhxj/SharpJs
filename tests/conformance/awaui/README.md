# AwAUI Browser 迁移实验

**2026-12-31，完整入口编译失败。** 只替换 NetWasm 宿主和互操作。原版计数器在 .NET WebAssembly 下通过两组浏览器检查，SharpJs 已通过可达性分析，翻译阶段仍有 `SJS0009`，尚未产生可运行的 JS 页面。实验范围、缺口分析和验收条件见 [AwAUI 专题计划](../../../docs/AwAUI.md)。

## 输入

- [官方模板](official/)来自 `AwAUI.Templates@0.4.0`，选择 `awaui-browser-app --Framework net11.0 -n AwAUIBrowserApp`，其余选项使用默认值。独立生成的文件集合及内容与这里的 7 个文件相同。许可见 [LICENSE.AwAUI](LICENSE.AwAUI)。
- [上游提交 70a7466](https://github.com/AwAUI/AwAUI/tree/70a74661b4ff827a5be137ce0a0a56527e7c7e6b)对应三个宿主包和组件生成器。原版工程使用 `Microsoft.NET.Sdk.WebAssembly`。适配参考上游 `ShadcnGallery.NetWasm` 复用 Browser 与 WebGL 源码的方式，实验不需要构建图库工程。
- SharpJs 工作树基于 `9f5faf5027a128f53a2c91d2fcee8661e06f2a20`，有既存未提交改动。本轮未修改编译器、BCL 或运行时。使用 .NET SDK 11.0.101、CoreCLR 和 ILDasm 11.0.1、Roslyn 5.13.0、Playwright 1.66.1、Chrome 158.0.8127.88 无头模式，允许 SwiftShader。JS 语法检查使用 Node.js 26.15.1。

| 本机输入 | SHA-256 |
| --- | --- |
| 模板包 | `50c0a98e575c7be9c7d1c98eeab3474daa0092e32ccf3c2bf49f8a999d7f98a8` |
| 原版及 SharpJs 输入中的 `AwAUIBrowserApp.dll` | `75474d27b47dc634fa8eb0a85198d9443ea934f5741a6bea494fafd848229723` |
| 两份 Browser.App 中的 Noto Sans 字体 | `f3961a9cde016d41a4879aecda1474d3a36d6bf54fa0e4643de029cc2248b0e8` |
| 复测的 `SharpJs.Compiler.dll` | `d1104ed074853fb1c7f4664b0775bf7260aa8254989b7fdbc29f3c7de605a14d` |
| 复测的 `SharpJs.BCL.dll` | `2afb4cd1cbdf62c803f440526f5b991dee7ecea1127c33e363a8d709bbc5c13c` |

应用 DLL 可能随检出路径和工具链改变。审计按本轮官方构建和 SDK 实际输入逐个比较。共享工作区内的编译器与 BCL 曾发生变化，审计检测到版本不一致后重新构建了 SDK。以上摘要对应复测时的同一套工具。

## 复现

从仓库根目录运行。项目独立于解决方案。将 `CHROME` 设为本机 Chrome 或 Chromium 可执行文件的路径。Playwright 将测试域名下的请求直接映射到本机文件。

先构建工具和官方对照，保留生成器输出。

```sh
dotnet build src/SharpJs.Sdk -c Release --disable-build-servers -m:1
dotnet publish tests/conformance/awaui/official -c Release --disable-build-servers -m:1 -p:EmitCompilerGeneratedFiles=true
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

以下三条命令分别运行。前两条本轮因编译诊断返回非零，第三条独立互操作检查通过。C# 阶段已经生成 DLL，输入审计和互操作检查都能继续执行。

```sh
dotnet build tests/conformance/awaui/native -c Release --disable-build-servers -m:1
dotnet run --file tests/conformance/awaui/check-inputs.cs -c Release
dotnet run --file tests/conformance/awaui/check-interop.cs -c Release -- "$CHROME"
```

在构建命令末尾追加 `-p:SharpJsSourceMap=true` 可复测开启 Source Map 的路径。保留原始错误退出码，避免把只通过了输入核对的运行计为编译成功。

只有完整构建成功并生成 `native/bin/Release/wwwroot/browser.js` 和 `callbacks.js` 后，才可执行端到端对照。本轮未运行 SharpJs 页面。

```sh
dotnet run --file tests/conformance/awaui/check-browser.cs -c Release -- "$CHROME"
```

## 宿主改动

[准备脚本](prepare-interop.cs)按[清单](interop/sources.sha256)校验 48 个上游 C# 文件和 2 个 NuGet JS 资源，在 `obj/interop/` 生成构建副本。共 14 个输入文件发生互操作变更。官方应用、源码缓存和 NuGet 包都不打补丁。

| 位置 | 允许的变化 |
| --- | --- |
| [启动工程](native/Browser.csproj) | 保留官方 HTML。ESM 调用 `Start([])`，再从原版应用 DLL 调用 `Program.Main`。不单独编译或构造组件 |
| [Browser.App](interop/App/AwAUI.Browser.App.csproj) | 通过 SharpJs.Web 读取 `location.search` 和 `location.href`，从原包提取并按原名嵌入字体 |
| [Browser](interop/Browser/AwAUI.Browser.csproj) | 按行复制 Canvas RGBA 帧。剪贴板、文件与通知图片使用字节数组。尺寸、偏好等 `double[]` 返回值使用 `Float64Array` |
| [WebGL](interop/WebGL/AwAUI.Rhi.WebGL.csproj) | 传递命令和数据数组及各自的有效长度。回读目标沿用 32 位字段，JS 保存目标数组，`Dispose` 时释放句柄。保留原版编码、着色器和像素转换 |

[封送补丁](interop/netwasm.patch)与声明转换分开。脚本仅在指定互操作类型上把 76 个 `JSImport` 声明转为现有 `Chunk(Import)` 和 `Wire`。另有两个回读句柄操作。29 个 `JSExport` 回调由 `Callbacks.g.cs` 原样转交，JS 模块在 `init()` 中加载 `callbacks.js`。沿用上游 `AWAUI_NETWASM` 条件排除两处 `JSHost.ImportAsync`，保留 `OperatingSystem.IsBrowser()` 检查。

## 实测结果

| 检查 | 结果 |
| --- | --- |
| 官方 WebGL2 | 通过，84 次请求 |
| 官方 `?renderer=software` | 通过，Canvas 2D，82 次请求 |
| C# 构建与输入 | 通过。17 个程序集与官方输出逐字节一致，3 个宿主程序集与各自构建产物一致，20 个程序集身份均匹配 |
| [独立互操作检查](check-interop.cs) | 通过。CoreCLR 验证带行填充的位图。Chrome 核对 78 个 ESM 函数名，验证 Canvas 像素、剪贴板暂存、文件选择和下载切片、原版编码器生成的 WebGL2 纹理上传和回读、释放后拒绝写入 |
| [SharpJs 输入分析](check-inputs.cs) | 25,037 个可达方法实例，4,492 个带泛型实参。确认 `RunAsync<MainPage>`、组件状态与指针回调、原版 `Vector128Kernels.FillPixels` 可达。29 个回调的导出名与 JS 调用点一致。未发现可达的 `System.Runtime.InteropServices.JavaScript` 引用 |
| 完整 SharpJs 编译 | 初次分析报告 1 个错误。修复后首次完整翻译报告 1,936 个错误。第 30 轮关闭 Source Map 时为 0 个警告、335 个错误，全部为 `SJS0009` |

两组官方页面均从无障碍节点读取位置和文字，真实鼠标点击命中 canvas。七个检查点的计数依次为 `0 → 1 → 2 → 2 → 2 → 3 → 0`，覆盖点按钮外、调整视口和刷新。硬件 GPU、通知权限、系统剪贴板、SharpJs 真实回调执行与全仓回归未验证。独立检查中，C# 编码器在 CoreCLR 运行，Chrome 直接调用模块，没有伪造 `callbacks.js` 或应用事件。

空源码缓存复测生成的 52 个文件与本地副本逐字节相同。单独改动临时副本的 `Callbacks.g.cs` 后，`--check` 拒绝了该输入并保留改动。相同工具和输入下连续两次分析，六份审计文件逐字节相同。两次官方浏览器检查的 14 张截图也逐字节相同。原版 WebGL2 控制台有 `ReadPixels` 性能提示，未出现页面错误。

初次分析的诊断已解决。复测时仍要求两个方法都可达，保留原始记录便于对照。

```text
SJS0009: error AwAUI.UI.InputManager::AwAUI.Platform.DragDropEffects CompletedEffect(System.Threading.Tasks.Task<AwAUI.Platform.DragDropEffects>) IL_001A instance AwAUI.Platform.DragDropEffects System.Threading.Tasks.Task<AwAUI.Platform.DragDropEffects>::get_Result() — Task.Result requires a proven completed task (blocking-over-async is not supported in JS runtimes).
```

[专题计划](../../../docs/AwAUI.md)记录了调用方的完成性保证，以及 `IsBrowser()` 返回常量的独立风险。本地证据均在 `artifacts/awaui/` 下。

- `browser/official/` 与 `browser/official-software/` 保存逐步截图、DOM、控制台和请求列表。
- `interop/inputs.sha256`、`tools.sha256`、`methods.tsv`、`callbacks.txt`、`external.tsv` 和 `analysis.log` 由输入审计写入。
- 本轮另存了 `interop/compile-repeat.log`、`interop/compile-repeat-map.log`、`interop/boundary.log` 和 ILDasm 的 `ObserveDragEnd.il`、`CompletedEffect.il`、`IsBrowser.il`。
