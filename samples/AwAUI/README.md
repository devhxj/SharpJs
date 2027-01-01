# 用 SharpJs 运行 AwAUI 应用

[ShadcnGallery](ShadcnGallery/) 适合查看组件、示例源码和图表。[WorkspaceApp](WorkspaceApp/) 可以体验项目筛选、日程和设置。两个示例都从 AwAUI 官方项目构建，浏览器直接加载 SharpJs 生成的 ES 模块。要从 SharpJs 项目首页打开它们，见[网站预览](../../website/README.md)。

## 本机运行

在仓库根目录使用 [global.json](../../global.json) 指定的 .NET 11 SDK 和 Git。首次运行需要从 NuGet 恢复包，并从 GitHub 下载锁定的 AwAUI 源码。

```sh
dotnet build src/SharpJs.Sdk -c Release
dotnet run --file samples/AwAUI/prepare.cs -c Release
dotnet build samples/AwAUI/ShadcnGallery -c Release
dotnet build samples/AwAUI/WorkspaceApp -c Release
dotnet run --file samples/AwAUI/serve.cs -c Release
```

打开[组件库](http://127.0.0.1:8128/shadcn/)或[工作区](http://127.0.0.1:8128/workspace/)。预览服务只监听本机。若只构建其中一个项目，服务也能单独提供该示例。追加 `-- --port 8129` 可换端口。默认使用 WebGL2，追加 `?renderer=software` 可切换到 Canvas 2D。

## 上游输入与宿主边界

[Directory.Build.props](Directory.Build.props) 固定 AwAUI 0.4.2 的提交 `63a8acadc4c6116a4bf9c58f5134675c9d0caf9a`。[prepare.cs](prepare.cs) 校验 ZIP 中的文件路径和内容，将源码缓存在 `artifacts/awaui/v0.4.2/`。应用工程通过 `ProjectReference` 直接使用这份源码，沿用上游组件和 Tailwind 生成器。两个应用的组件、业务逻辑、布局和绘制算法保持原样。

- 互操作副本位于 `samples/AwAUI/obj/interop/`。只在副本上应用[共用封送补丁](interop/marshal.patch)和[本版 NetWasm 宿主补丁](interop/netwasm.patch)。用 JS 数组传递命令、像素、回读数据和有效长度，修正 WebGL 选择渲染目标时引用未定义管线变量的问题。
- [BrowserBindings.cs](interop/BrowserBindings.cs) 将宿主的 79 个 JS 导入与 29 个回调接到 SharpJs，并从官方 NetWasm 启动文件提取应用入口。宿主保留 `AWAUI_NETWASM` 条件下的静态模块选择。浏览器不加载 .NET 运行时、DLL 或 Wasm。
- 重新执行 `dotnet run --file samples/AwAUI/prepare.cs -c Release -- --check` 可核对归档、上游输入和生成副本。发现差异即报错，检查模式不会覆盖这些文件。

## 构建与按需加载

[Browser.targets](Browser.targets) 导入本地 SDK 生成的 [SharpJs.targets](../../src/SharpJs.Sdk/build/SharpJs.targets) 和[站点分包目标](BrowserBundle.targets)。`SharpJsEmit` 将原始模块写入每个项目的 `bin/Release/modules/`。分包只读取本次 `SharpJsOutput` 清单中的模块，在临时目录处理导入，保留原始输出可供检查。

上游 `GalleryImages` 的 `CallerFilePath` 参数会在 C# 编译时写入程序集。[示例构建配置](Directory.Build.props)用 `PathMap` 将仓库目录统一映射到 `/_/`，让不同工作目录产生相同的 JS 路径字面量。宿主、应用和框架的直接引用与传递引用使用相同的映射，仓库共用的 `SharpJs.Web` 保留原构建配置。

1. [BrowserPages.cs](interop/BrowserPages.cs) 在构建机读取 Gallery 应用程序集中的 `GalleryCatalog.Pages`。Installation 随首屏加载，其他页面各有独立的动态导入。工作区启动时显示 Dashboard，Projects、Schedule 和 Settings 分开加载。
2. [GalleryResources.cs](interop/GalleryResources.cs) 保留资源清单的名称和顺序，按使用方加载内嵌源码和图片。共享图片只初始化一次。同步读取未载入的资源会抛错。
3. [bundle.cs](bundle.cs) 以 Acornima 1.9.7 读取 ESM 语法，保留原始模块的 URL 身份，再用 ESBuild.MSBuild 0.28.1 提供的 esbuild 切分共享块。[BrowserMembers.cs](interop/BrowserMembers.cs) 汇总所有入口中的类成员、宿主标识符、对象键和字符串，在同一次分包中缩短内部名称。原始模块和类型声明不受影响。
4. [BrowserGraph.cs](interop/BrowserGraph.cs) 从最终输出追踪首屏入口、宿主回调及其静态依赖。发现提前引入的延迟页面、组件或资源会中止构建。每页额外需要的共享块按文件去重，将索引写进 HTML。浏览器打开首屏时只请求 HTML、`main.mjs` 和 8 个 JS 文件。
5. [pages.js](interop/pages.js) 在宿主提交渲染帧前读取已选页。第一次选页才解析索引，同一帧用 `import()` 加载入口、用 `modulepreload` 并行请求该页的共享块。浏览器按 ESM 依赖顺序执行。切页不必等待上一个请求，重复访问复用在途或已加载的模块。过时的失败不会打断新页面。当前页加载失败时可用 Reload 重新启动，清除本次文档缓存的模块错误。

在示例工程的 `obj/Release/net11.0-browser/` 下，`browser.modules` 是输入清单，`browser.files.json` 是分包依赖图，`browser.files` 记录站点产物。预览服务从 `bin/Release/wwwroot/` 提供页面，支持 Brotli 内容协商。构建时以质量 9 预压缩 JS，只有支持该协商的服务才会发送 `.js.br`。GitHub Pages 的部署目录只带普通 ES 模块。独立发布示例时只需部署发布目录下的 `sharpjs/` 子目录。

```sh
dotnet publish samples/AwAUI/ShadcnGallery -c Release --no-build
dotnet publish samples/AwAUI/WorkspaceApp -c Release --no-build
```

## 浏览器验证

将 `CHROME` 设为 Chrome 或 Chromium 可执行文件的完整路径。默认检查和计时需要两个 Release 示例，目录检查只需构建组件库。[检查脚本](check-browser.cs) 自行启动临时服务器，结果写入 `artifacts/awaui/v0.4.2/browser/`。

```sh
dotnet run --file samples/AwAUI/check-browser.cs -c Release -- "$CHROME"
dotnet run --file samples/AwAUI/check-browser.cs -c Release -- "$CHROME" --catalog
dotnet run --file samples/AwAUI/check-browser.cs -c Release -- "$CHROME" --measure
dotnet run --file samples/AwAUI/check-browser.cs -c Release -- "$CHROME" --network
```

| 检查 | 覆盖范围 |
| --- | --- |
| 默认 | WebGL2 与 Canvas 2D 的首屏、项目筛选、日程、设置、图表源码、折叠组件、主题、头像和重复访问。另验证跨页成员名、入口被阻塞时继续导航、入口和共享块分别失败后的重试 |
| `--catalog` | 从官方程序集读取页面顺序，点击画布中的下一页和 Copy Page。逐页核对标题、延迟入口、共享块、浏览器错误和完整 Markdown，确认复制时没有新增请求 |
| `--measure` | 1366 × 768，在同一个 Chromium 进程中交替创建独立浏览器上下文，各测三轮 WebGL2 启动，报告首屏 JS 下载完成、首帧和加载层移除的中位数 |
| `--network` | 相同启动检查，另通过 Chromium 模拟 10 Mbit/s 下行、5 Mbit/s 上行和 140 ms 延迟。首次进入 Projects 或 Charts，检查所有共享块在入口响应结束之前发起请求 |
| `--compare` | 使用独立的官方 .NET WebAssembly 发布目录，在相同 Chromium 中对照桌面与触控视口的 Canvas 2D 截图。准备方法见下节 |

三项时间都从导航开始计算。脚本下载完成取首屏 `.js` 的最晚 `responseEnd`。首帧取第一个带标签的无障碍节点出现后第二次 `requestAnimationFrame` 回调。加载层移除由 `MutationObserver` 记录，工作区可能在首帧之前就移除提示，组件库还会等待淡出动画。

两种计时模式均要求三轮的首屏文件数和字节数一致。`DecodedBytes` 和 `BrotliBytes` 只统计 `.js` 响应体，`TotalBytes` 还包括 HTML 内的选页索引和 `main.mjs`，均不计响应头。每轮结果分别写入 `browser/timings.json` 和 `browser/network.json`。计时受 CPU 负载和软件渲染影响，适合在同机相同条件下比较。

`--network` 的 `Navigation.DownloadMs` 从该次选页的首个 JS 请求发起，到最后一份 JS 响应收完。`SpreadMs` 记录首末请求的发起间隔。`FrameMs` 从画布的 `pointerdown` 到目标无障碍节点出现后的第二次动画帧回调，包含下载、执行和渲染。所有浏览器检查都会按实际分包图核对 SharpJs 首屏及首次选页的请求，重访时不得再次获取已加载的块。

目录检查在独立的无头 Chromium 中授权读写剪贴板。预期内容取自原版 `GalleryPage.Markdown()` 在 CoreCLR 上的结果，包含页面实际引用的示例和变体源码。比较前只将剪贴板中的 CRLF 与程序集结果统一为 LF。

### 对照官方 .NET WebAssembly 版本

正常构建 SharpJs 示例后，如需对照截图，另行发布缓存中的两个 `.Browser` 工程。它们以 `net10.0-browser` 为目标。下列参数使用预编译的 Mono 运行时，关闭组件库的 AOT 和时区裁剪，不需要本机安装 Emscripten。所有参数只传给对照项目。

```sh
root=artifacts/awaui/v0.4.2
source="$root/AwAUI-63a8acadc4c6116a4bf9c58f5134675c9d0caf9a/samples"
dotnet publish "$source/WorkspaceApp/WorkspaceApp.Browser" -c Release -p:RunAOTCompilation=false -p:WasmStripILAfterAOT=false -o "$root/reference/WorkspaceApp"
dotnet publish "$source/ShadcnGallery/ShadcnGallery.Browser" -c Release -p:RunAOTCompilation=false -p:InvariantTimezone=false -o "$root/reference/ShadcnGallery"
dotnet run --file samples/AwAUI/check-browser.cs -c Release -- "$CHROME" --compare
```

对照页只读取上述发布目录，SharpJs 页仍只访问原来的本机服务。1366 × 768 视口使用鼠标和键盘，390 × 844 与 320 × 844 视口使用触控，操作工作区侧栏与组件库翻页。脚本分别确认两端的启动请求，执行相同的画布交互，等输入光标移出和滚动条动画结束，再逐字节比较完整 PNG。两端的截图、请求和操作记录保存在 `browser/compare/`。原版组件库的 WebGL 脚本在离屏绘制时访问未定义的 `kind`，因此完整应用的原版对照采用 Canvas 2D。默认检查独立验证 SharpJs 的 WebGL2。

[AwAUI 专题记录](../../docs/AwAUI.md)列出编译器缺口和已跑过的检查。另有[独立的 0.4.0 计数器对照](../../tests/conformance/awaui/README.md)，覆盖两种绘制路径、窗口缩放和刷新。
