# AwAUIBrowserApp 与 SharpJs 官网截图

## AwAUIBrowserApp

计数器来自 AwAUI 0.4.0 的 [SharpJs 展示副本](../../../tests/conformance/awaui/README.md#本机展示)。两张图均为 800 × 600，点击画布上的按钮后，计数和状态文字一起更新。

| 初始状态 | 点击三次后 |
| --- | --- |
| [![计数为 0，状态为 Ready](awaui-browser-app.png)](awaui-browser-app.png) | [![计数为 3，状态为 Total clicks: 3](awaui-browser-app-clicked.png)](awaui-browser-app-clicked.png) |

## SharpJs 官网

首页同时展示 C# 源码、生成的 JavaScript 和调用结果。点击首屏图查看包含示例入口和快速开始命令的[整页截图](website-full.png)（1366 × 1700）。

[![SharpJs 中文首页首屏，调用 Create 返回 Hello, Ada](website-home.png)](website-full.png)

## 手机宽度下的两个页面

两张图都使用 Chromium 的 390 × 900 触控视口。官网切换到了 `greetings.d.ts`，输入 `AwAUI` 后可以看到实时返回值。

| AwAUIBrowserApp · 轻触三次后 | SharpJs 官网 · TypeScript 声明 |
| --- | --- |
| [![计数器在窄屏下换行显示标题，计数为 3](awaui-browser-app-mobile.png)](awaui-browser-app-mobile.png) | [![首页展示 Create 的类型声明和返回值 Hello, AwAUI](website-mobile.png)](website-mobile.png) |

## 官网中的 AwAUI 示例

### ShadcnGallery · 交互图表

在 Charts 页面将鼠标移到四月的数据点，可以同时查看桌面端和移动端的数值。

![Charts Showcase 的堆叠面积图，四月的 Desktop 为 273，Mobile 为 190](shadcn-charts.png)

### WorkspaceApp · 工作区

![Dashboard 的项目概览、每周吞吐量柱状图和项目进度列表](workspace-dashboard.png)

截图使用 Chromium 161.0.8219.4 和 Playwright 1.66.1。官网整页和工作区取自 GitHub Pages，其余画面取自本机的计数器和[官网预览](../../../website/README.md#本机预览)。AwAUI 页面使用 WebGL2。
