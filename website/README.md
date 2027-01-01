# SharpJs 项目网站

首页可以直接调用 SharpJs 生成的 `Create`。输入名字即可查看返回值，切换标签可对照 JavaScript 与 TypeScript 声明。[ShadcnGallery](../samples/AwAUI/README.md) 是主展示，WorkspaceApp 展示一个带导航、筛选和日程的应用。进入示例时才加载对应应用。

[查看官网桌面版、移动版和 AwAUI 示例截图](../docs/assets/screenshots/README.md)

## 本机预览

在仓库根目录使用 [global.json](../global.json) 对应的 .NET 11 SDK 和 Git。首次构建需从 NuGet 恢复包并从 GitHub 下载锁定的 AwAUI 源码。

```sh
dotnet run --file website/build.cs -c Release
dotnet run --file website/serve.cs -c Release
```

访问 [首页](http://127.0.0.1:8126/SharpJs/)、[组件库](http://127.0.0.1:8126/SharpJs/shadcn/) 或 [工作区](http://127.0.0.1:8126/SharpJs/workspace/)。端口可通过 `-- --port 8129` 指定。预览服务只监听本机，使用项目子目录测试相对链接和模块路径。

仅改动首页模板、脚本、样式或图片时，可以运行 `dotnet run --file website/build.cs -c Release -- --no-build`，复用三个项目上次成功生成的文件。修改 C#、编译器、宿主或分包规则后需重新执行完整构建。

## 站点内容

- [Example](Example/Example.csproj) 链接 [Greetings.cs](../tests/corpus/greetings/Greetings.cs)，通过正式的 [SharpJs.targets](../src/SharpJs.Sdk/build/SharpJs.targets) 生成 `features/greetings.js` 和 `features/greetings.d.ts`。[构建脚本](build.cs) 将源文件和这两个产物嵌入只读代码区，省去内部 XML 注释。[首页脚本](site.js) 直接导入同一份 JS，输入只作为函数参数。浏览器里没有在线 C# 编译器。
- 快速开始命令取自[中文 README](../README.md#快速开始)。它使用本地 NuGet 包和 Node.js，版本号与 [Greetings 项目](../samples/Greetings/)一致。
- 两张 WebP 预览图来自 1366 × 768 的实际示例画面，分别展示 Charts 和 Dashboard。图片独立维护。示例的源码、渲染和按需加载检查见 [AwAUI 示例](../samples/AwAUI/README.md)。
- 静态目录位于 `artifacts/website/`，包含 `.nojekyll`、许可证和示例声明。应用输出只取各项目发布目录中的站点文件。GitHub Pages 入口直接引用标准 ES 模块，未附带本地服务器使用的 `.br` 副本。
- 同一次构建生成 `artifacts/SharpJs-website.zip`，输出 SHA-256。压缩包按路径排序并使用固定时间戳，根目录就是站点根目录。发布脚本在打包前检查模块中是否包含当前工作树的绝对路径。发布时使用解压后的全部文件，保留隐藏文件和目录结构。构建、检查与预览都不会上传文件。

## 浏览器检查

将 `CHROME` 设为本机 Chrome 或 Chromium 可执行文件的完整路径。脚本使用独立的临时端口，无需先运行预览服务。

```sh
dotnet run --file website/check.cs -c Release -- "$CHROME"
```

检查先比较 ZIP 和静态目录内每个文件的 SHA-256，再依据 MSBuild 的清单逐个核对页面、延迟模块和许可证。浏览器检查覆盖中文与英文、320 / 390 / 1024 / 1366 像素宽度、模块和声明的逐字对照、实际调用、剪贴板、刷新后语言偏好和首屏网络请求。

Chromium 从首页进入两个应用，按实际分包图逐个核对项目子目录下的首屏和首次切页请求。滚动到链接时触发的首页预览图单独计入首页。桌面使用鼠标打开 Charts 和 Projects。320 和 390 像素宽度使用触控翻到 Introduction、通过 Manage projects 打开项目列表。移动端另测最长名字输入、禁止持久存储时切换语言，以及剪贴板不可用时选中代码。

另在首页加载完成后断开网络，启用减少动态效果的偏好，只用键盘切换语言、查看两种输出并输入 Unicode 文本。检查 320 至 1600 像素之间的 18 个宽度，覆盖每个布局断点两侧，确保中英文标题、按钮和代码都不需要横向滚动。

本机已安装与 Microsoft.Playwright 1.66.1 配套的 Firefox 和 WebKit 时，可追加 `--engines`。两个额外引擎使用 1366 × 768 的桌面视口，检查首页的中英文、代码标签、实时输出和两个应用的 Canvas 2D 导航。剪贴板和 WebGL2 由 Chromium 验证。

```sh
dotnet run --file website/check.cs -c Release -- "$CHROME" --engines
```

截图保存在 `artifacts/website-check/`。脚本记录从导航到首次显示 `Hello, Ada` 后第二次动画帧回调的时间。首页字节数包含滚动后加载的两张预览图，按请求地址去重，取未压缩文件大小。本机测试未测量公网延迟，也未验证 GitHub Pages 的缓存策略。指向 GitHub 的源码链接使用 `main` 分支，发布网站前应确认分支已包含对应目录。
