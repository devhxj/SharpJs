# AwAUI 专题计划｜用 SharpJs 运行官方 Browser 示例

**SharpJs 已能用原生 JavaScript 运行官方计数器、ShadcnGallery 和 WorkspaceApp。** AwAUI 侧只替换 NetWasm 宿主和互操作，保留组件、生成器和绘制逻辑。[项目网站](../website/README.md)以组件库为主要展示，另提供工作区和一个可以直接调用的编译示例。

[查看计数器、官网和两个示例的浏览器截图](assets/screenshots/README.md)

第一阶段用 [AwAUI 0.4.0 的 Browser 模板](../tests/conformance/awaui/official/)做逐帧对照。入口从 [main.js](../tests/conformance/awaui/native/main.js) 经 [Entry.Start](../tests/conformance/awaui/native/Entry.cs) 调用官方 [Program.Main](../tests/conformance/awaui/official/Program.cs)，由 `RunAsync<MainPage>` 挂载原有组件。两种绘制路径的 14 对 PNG 与同一次运行的 .NET WebAssembly 基线逐字节一致。版本、命令、原始诊断及证据路径见[实验记录](../tests/conformance/awaui/README.md)。第二阶段使用 [AwAUI 0.4.2 的两个完整示例](../samples/AwAUI/README.md)验证启动、按需加载和页面交互。

## 1. 第一阶段的实验范围

基线采用官方 `awaui-browser-app` 项目，使用 `Microsoft.NET.Sdk.WebAssembly`。宿主替换参考同版本的 [ShadcnGallery.NetWasm](https://github.com/AwAUI/AwAUI/blob/70a74661b4ff827a5be137ce0a0a56527e7c7e6b/samples/ShadcnGallery/ShadcnGallery.NetWasm/ShadcnGallery.NetWasm.csproj)，沿用上游 `AWAUI_NETWASM` 条件排除两处动态模块加载。测试对象始终是官方 Browser 计数器。

- 只调整启动脚本、浏览器 API、双向 JS 调用和线性内存封送。改动应用到[固定来源](../tests/conformance/awaui/interop/sources.sha256)的构建副本，可检查[共用封送补丁](../samples/AwAUI/interop/marshal.patch)、[版本补丁](../tests/conformance/awaui/interop/netwasm.patch)及[声明转换脚本](../tests/conformance/awaui/prepare-interop.cs)。
- [MainPage.awaui](../tests/conformance/awaui/official/MainPage.awaui)、生成器、状态管理、布局、事件、绘制算法、着色器和 SIMD 实现保持原样。只重编 `AwAUI.Browser.App`、`AwAUI.Browser`、`AwAUI.Rhi.WebGL` 三个宿主程序集。
- 本实验保留完整入口和所有回调。AwAUI 侧只改 NetWasm 宿主与互操作。对暴露的通用问题，在 SharpJs 编译器和 BCL 中修复并补独立差分用例。每次复测记录共享工作树中的编译器和 BCL 摘要。输入为托管程序集，未验证原生 NativeAOT 二进制。[独立 SIMD 项目](../src/SharpJs.SIMD.Wasm/README.md)的验证结果单独统计。

## 2. 已通过的里程碑

| 阶段 | 验证结果 |
| --- | --- |
| A1 | 从官方模板包独立生成的 7 个文件全部一致。基线页面的两种渲染路径各通过 7 个检查点，包含真实点击、窗口缩放和刷新 |
| A2 | 17 个程序集与官方输出逐字节一致，3 个与宿主工程输出一致，字体相同。Chrome 独立核对 78 个互操作函数名及 WebGL 回读 |
| A3 | `Start` 和 29 个回调均在模块目录中。首次完整翻译有 1,905 条 `SJS0009` 和 31 条 `SJS0010`。已生成 `browser.js` 和 `callbacks.js`，两类诊断均清零 |
| A4 | SharpJs 页面加载官方组件、绘制文字、处理画布点击并更新状态。两种渲染路径的截图、状态文字和计数均匹配，未请求 .NET 运行时或 Wasm |

### A3 已通过的检查

[上游 InputManager](https://github.com/AwAUI/AwAUI/blob/70a74661b4ff827a5be137ce0a0a56527e7c7e6b/src/AwAUI.UI/Events/InputManager.cs#L738-L764) 的拖放结束处理进入了静态可达范围。它是否在计数器点击时执行尚未观察。ILDasm 对原版 `AwAUI.UI.dll` 的检查确认了两条路径。

1. `ObserveDragEnd` 在 `IL_0024` 读取 `IsCompleted`，为真时在 `IL_0040` 调用 `CompletedEffect(task)`。
2. 否则在 `IL_005E` 注册 `ContinueWith`，任务结束后由回调调用 `CompletedEffect(t)`。

两条路径都把已结束的任务交给辅助方法。该方法观察失败异常、处理取消，之后在 `IL_001A` 读取 `Task<DragDropEffects>.Result`。初次分析在此处报告 `SJS0009`。复测时[可达性分析](../src/SharpJs.Compiler/Reachability/ReachabilityAnalyzer.Tasks.cs)和[完成性证明](../src/SharpJs.Compiler/Ir/Decompiler/TaskCompletionProof.cs)已接受这条路径。输入审计要求 `ObserveDragEnd` 和 `CompletedEffect` 同时可达，未移除拖放逻辑。

[平台绑定](../src/SharpJs.BCL/module/OperatingSystemModule.cs)将 `OperatingSystem.IsBrowser()` 解释为 SharpJs 编译目标。原版 CoreLib 在构建机上的常量实现未进入托管闭包。用[平台测试](../tests/SharpJs.Compiler.Tests/Bindings/ManagedFrameworkPipelineTests.cs)的相同输入单独发射，`Browser()` 的函数体为 `return true`。Node、Chrome 页面及其模块 Worker 中均为真，业务类型的同名方法均为假。此项不证明 Worker 具有 DOM。

### A3 首次完整翻译的缺口

两种 Source Map 设置的错误数量相同。去掉源码位置后，诊断内容逐项一致。以下是独立的失败位置，错误总数包含同一能力在不同调用点的重复报告。

| 路径 | 实测诊断 |
| --- | --- |
| 渲染器选择 | `SoftwareRequested` 的 `IL_0025` 缺少 `String.IndexOf(string, StringComparison)`，影响软件渲染参数识别 |
| 字体与资源 | `CreateFontCollection` 的 `IL_0010` 缺少 `Type.Assembly`，尚未走到嵌入字体的读取验证。备用下载还涉及 `HttpClient` |
| 辅助功能与异步操作 | `BrowserAriaCodec.Encode` 缺少 `StringBuilder(int)`。可达路径还涉及 `Task.Run` 和 `Task<bool>.WaitAsync(TimeSpan, CancellationToken)` 等签名 |
| 同步阻塞 | `UIDevTools.Dispose` 在 `IL_0179` 调用 `Task.Wait(TimeSpan)`。需结合编译目标判断阻塞分支是否可达 |
| 位图和向量 | `Vector128Kernels.FillPixels` 在 `IL_0016` 调用 `Vector128.Create(uint)` 时缺少值表示。`Vector128.IsHardwareAccelerated` 也有需要 VM 替换的占位体。标准张量批处理的绑定不覆盖这里的调用 |
| 内存布局 | 31 条 `SJS0010` 中，24 条涉及指针构造的 Span 元素，7 条涉及 `sizeof` 的布局 |

第 30 轮的完整构建已无 `SJS0010`。`OperatingSystem.IsBrowser()` 表示编译目标，恒为真。已证明不可达的同步阻塞分支不再参与翻译，可达的阻塞等待仍会被拒绝。错误条数按编译器报告统计，同一方法的下一处缺口可能在前一处修复后才出现。

### 从发射成功到画面一致

第 144 轮首次产出模块时，完整翻译诊断已清零。独立 ES2022 解析仍发现 8 个语法问题。解决语法后，模块初始化顺序、结构体复制和别名、委托调用列表、位掩码精度又分别影响了模块加载、首帧和样式。第 149 轮取得 SharpJs 首帧，第 152 轮首次通过全部截图对照，第 155 轮消除了继承初始化顺序警告。

- **模块求值。** `FormattableString` 的派生类与基类经其他模块形成依赖环。[模块规划](../src/SharpJs.Compiler/Emit/Modules/EmissionSession.SourceFiles.cs)按强连通分量识别同环继承链并保证基类先声明。[回归测试](../tests/SharpJs.Compiler.Tests/Translation/Modules/SourceModuleTests.cs)覆盖中间模块、不同入口和声明顺序。
- **内存和事件。** 保留闭合结构体布局、固定地址、Span 的别名与值复制关系。委托枚举保留原调用列表中的对象身份。独立场景见 [PointerStorage](../tests/corpus/bcl-bindings/PointerStorage.cs) 和 [EnumerateInvocations](../tests/corpus/async-delegates-generics/AsyncDelegatesGenerics.cs)。
- **样式和字体。** 样式筛选掩码 `4899934210107637761` 同时设置了高位和最低位。存为 JS `number` 会丢失最低位，导致根样式被过滤。当前 [64 位整数协议](GOAL.md#43-编组表边界默认值o3-已关闭)统一使用 `bigint`，`Buckets._allAttributeBits`、`GlyphDigest` 的字段和 `RangeMask` 的返回值均保留全部位。[位宽分析](../src/SharpJs.Compiler/Ir/ILAst/Analysis/IntegerWidth.cs)仅在高位不影响结果和异常时消去扩展。

字形检查独立于计数器的输入。[差分脚本](../tests/conformance/awaui/check-masks.cs)用官方 `AwAUI.Text.dll` 和生成的 `GlyphDigest.js` 各执行 255 组 `AddRange`。765 个掩码以十六进制逐位对照，避免 JSON 数值再次丢位。全部掩码和 2,040 次 `MayHave` 查询匹配。

## 3. A4 验收结果与边界

[浏览器对照](../tests/conformance/awaui/check-browser.cs)在同一个 Chrome 版本中分别启动官方和 SharpJs 页面。默认路径实际取得 WebGL2，`?renderer=software` 取得 Canvas 2D。每步检查画布尺寸、无障碍文字、渲染上下文和完整页面 PNG。脚本按无障碍节点的位置发送真实鼠标事件，并确认点击命中画布。

| 操作 | 画布 | 按钮计数 | 状态 |
| --- | --- | --- | --- |
| 首帧 | 800 × 600 | 0 | `Ready` |
| 连续两次点击，各截一帧 | 800 × 600 | 1 → 2 | `Total clicks: 1` → `Total clicks: 2` |
| 点击按钮外 | 800 × 600 | 2 | `Total clicks: 2` |
| 调整视口 | 960 × 720 | 2 | `Total clicks: 2` |
| 再点击一次 | 960 × 720 | 3 | `Total clicks: 3` |
| 刷新 | 960 × 720 | 0 | `Ready` |

这份模板实际覆盖了生成器产物、`RunAsync<MainPage>`、状态通知、委托事件、嵌入字体、布局和两套绘制路径。输入审计另确认拖放、上下文丢失回调和 `Vector128Kernels.FillPixels` 可达。静态可达性无法说明点击时执行过这些分支。SharpJs 普通向量路径报告 `IsHardwareAccelerated == false`，本页未加载 SIMD Wasm。

以上 14 对截图的结论限于 AwAUI 0.4.0 Browser 计数器及表中的操作。带 `SharpJs` 徽标的[展示副本](../tests/conformance/awaui/prepare-preview.cs)独立构建，正式对照保留官方 `WebAssembly` 徽标和原应用 DLL。

## 4. 第二阶段的官方应用与项目网站

[样例工程](../samples/AwAUI/README.md)固定 AwAUI 0.4.2 的提交 `63a8acadc4c6116a4bf9c58f5134675c9d0caf9a`。构建机校验上游文件，再引用原始的两个应用项目。三个浏览器宿主项目保留官方的静态模块选择。互操作层转换 79 个导入和 29 个回调，继续使用官方组件和 Tailwind 生成器。

### 新暴露的编译器缺口

首次完整编译中，WorkspaceApp 报告 242 条 `SJS0009`，ShadcnGallery 报告 363 条。继续翻译后还出现两条 `SJS0010`，涉及 Tailwind 的 `ResolveApplyDependencies` 和 `KeyframeNames` 迭代器。两个应用现在均能经 [SharpJs.targets](../src/SharpJs.Sdk/build/SharpJs.targets) 完成 Release 构建。错误数按当轮报告统计，不代表缺少同等数量的 API。

| 实际路径 | 处理及独立验证 |
| --- | --- |
| 集合、LINQ 和迭代器 | 保留外部程序集的枚举器清理和显式接口调用。覆盖[集合构造](../tests/corpus/bcl-bindings/CollectionFactories.cs)和[嵌套迭代器](../tests/corpus/async-m12/IteratorPatterns.cs) |
| 日期、文本和异步状态 | 验证[日期格式](../tests/corpus/bcl-bindings/CalendarDates.cs)、[正则匹配](../tests/corpus/bcl-bindings/PatternMatching.cs)、[等待与取消](../tests/corpus/bcl-bindings/TaskWaiting.cs)和[执行上下文](../tests/corpus/bcl-bindings/ExecutionFlow.cs) |
| 向量与矩阵 | 通过 [BCL 声明](../src/SharpJs.BCL/module/VectorModule.Components.cs)和通用 ILAst 变换处理，使用[浮点向量差分](../tests/corpus/bcl-bindings/FloatVectors.cs)检查结果。未给应用增加 Wasm 依赖 |
| Calendar | 由 [CollectionModule](../src/SharpJs.BCL/module/CollectionModule.Enumeration.cs) 依次读取 UTF-16 码元，让 LINQ 的 char 回调收到数值。[用例](../tests/corpus/bcl-bindings/TextEditing.cs)含代理对、空字符串、装箱与 Reset |
| Chart、Code Block、Field 和 AI Workflows | [数值格式](../tests/corpus/bcl-bindings/NumericText.cs)覆盖固定区域性的 N、C、整数补零、舍入进位和负号。整数与浮点共享分组逻辑 |

### 首屏和导航

[网站首页](../website/README.md)直接导入由 [Greetings.cs](../tests/corpus/greetings/Greetings.cs) 生成的 68 字节 JS 模块，进入示例后才请求对应的 AwAUI 应用。[分包脚本](../samples/AwAUI/bundle.cs)在临时目录中处理宿主导入，以官方应用的页面和资源为边界切分，保留原始 SharpJs 模块。组件库从 Installation 开始，另有 109 个延迟入口，覆盖 540 个组件导出。工作区从 Dashboard 开始，另有 Projects、Schedule、Settings 三个入口。首次导航加载对应页面和共享依赖，再由原有渲染管线绘制。

启动分析发现短命的托管结构体副本会反复登记到弱表。现在由 [MetadataModule](../src/SharpJs.BCL/module/MetadataModule.cs) 在编译器创建的实例上保存 ES2022 私有字段，派生类更新原布局。宿主对象和数组仍按身份使用 WeakMap。[身份测试](../tests/SharpJs.Compiler.Tests/Semantics/ManagedIdentityTests.cs)覆盖冻结对象、代理、同名用户接口与继承关系。

### 本机验证记录

2027 年 1 月 1 日使用 .NET SDK 11.0.101、Chromium 161.0.8219.4 和 Playwright 1.66.1。在 Linux x64、Core i5-12400、1366 × 768 的窗口中运行[检查脚本](../samples/AwAUI/check-browser.cs)。构建和复测命令见[样例说明](../samples/AwAUI/README.md)。请求数包含 HTML 和 `main.mjs`。JS 字节数只统计首屏实际请求的 `.js`，分别取浏览器资源计时记录的 `decodedBodySize` 和 `encodedBodySize`，两者都不含响应头。本机样例服务可以协商 Brotli，项目网站部署目录只带普通 ES 模块。

| 应用 | 原始 ESM 首屏请求 | 分包后首屏请求 | 首屏 JS 文件 / 总数 | 首屏 JS 字节 | Brotli 字节 |
| --- | ---: | ---: | ---: | ---: | ---: |
| ShadcnGallery | 2,692 | 10 | 8 / 260 | 15,368,840 | 2,572,251 |
| WorkspaceApp | 1,156 | 10 | 8 / 12 | 11,936,681 | 2,265,635 |

在同一 Chromium 进程中交替为每个示例创建全新的浏览器上下文，使用 WebGL2 和本机 Brotli 服务。`--measure` 从导航开始计时，取首屏 `.js` 的最后一个 `responseEnd`、首个无障碍标签出现后的第二次动画帧回调和加载层移除这三个时点。下面记录分段计时结果，单位为毫秒，后三列为三次测量各自的中位数。每个应用三次的 JS 模块数和响应体字节数均相同。

| 应用 | 三次首帧耗时 | 首屏 JS 下载完成 | 首帧 | 加载层移除 |
| --- | --- | ---: | ---: | ---: |
| ShadcnGallery | 4,272、4,125、4,183 | 105 | 4,183 | 4,183 |
| WorkspaceApp | 2,983、2,887、2,930 | 106 | 2,930 | 2,005 |

本机首屏 JS 在首帧前数秒就已收完，后续优化需要继续测量模块执行、布局和绘制。工作区在宿主启动回调中直接移除加载提示，早于首帧。组件库还有淡出动画。上一轮同一份产物在同机编译和测试负载下，组件库首帧为 5,872、6,508、4,906 毫秒，工作区为 3,527、3,880、3,259 毫秒。两轮负载不同，无法据此推算提速比例。原始 ESM 与分包产物也只比较请求数量。

- 以官方程序集为目录，通过下一页按钮顺序打开 110 页，标题和 109 个延迟入口逐一匹配，未记录请求或脚本错误。逐页点击 Copy Page，仅统一 CRLF 和 LF 后，110 份剪贴板内容均与原版 `GalleryPage.Markdown()` 在 CoreCLR 上生成的 Markdown 完全相同，复制时未新增网络请求。
- 两份应用的 WebGL2 首屏截图均与各自分包前的 SharpJs 截图逐字节一致。
- WebGL2 和 Canvas 2D 都验证了工作区项目筛选、日程与设置，组件库的图表源码、折叠面板、主题和头像。两条路径中重访已加载的页面都未新增请求。另验证中途切页、动态导入失败和重新加载后重试。
- 独立发布上游的两个 `.Browser` 项目，使用 .NET 10.0.16 的 Mono WebAssembly 运行时，关闭 AOT。按[对照步骤](../samples/AwAUI/README.md#对照官方-net-webassembly-版本)执行相同交互，Canvas 2D 下 24 对完整 PNG 逐字节相同。桌面 14 对覆盖 WorkspaceApp 的仪表盘、项目列表、筛选结果、日程和设置，以及 ShadcnGallery 的首屏、Blocks、Charts、源码、组件目录、展开后的 Accordion、深色主题、深色组件目录和 Avatar。
- 另外 10 对来自 320 × 844 和 390 × 844 两个触控视口。各对照工作区首屏、打开的侧栏和项目列表，以及组件库首屏和 Introduction 页。320 像素宽时工作区顶栏的主题图标在两端都被裁切，保留了上游布局。触控打开侧栏和切换页面均成功。
- 对照时两端都等待侧栏滚动与滚动条淡出完成，再比较相隔 1.5 秒的稳定帧。原版组件库的 WebGL 互操作脚本在离屏绘制中访问了未定义的 `kind`，因此没有用它作 WebGL2 画面对照。[宿主补丁](../samples/AwAUI/interop/netwasm.patch)只在互操作副本中移除放错位置的管线选择分支。
- 清理保留未登记文件，连续构建不重写分包清单。删除一个延迟块后重建，恢复文件的 SHA-256 与原文件相同。过期块会删除，两个样例的 `dotnet publish --no-build` 输出分别与各自 `wwwroot` 一致。
- [网站检查](../website/check.cs)逐字节核对 ZIP 中的 297 个文件，并依照项目发布清单核对 268 个组件库和 19 个工作区文件。首页的 7 个不同资源合计 123,185 字节，其中两张预览图占 98,256 字节。首次进入首页不读取应用模块，点击进入示例后再从项目子路径加载页面。
- Chromium 检查中英文首页在 320、390、1024 和 1366 像素宽度的布局、剪贴板和真实函数调用。首页加载后断网，另检查了 18 种窗口宽度下两种语言的布局、键盘切换和 Unicode 输入。禁止本地存储和剪贴板后仍能切换语言并选中源码。
- 桌面 Chromium 使用 WebGL2 导航到 Charts 和 Projects，移动端触控进入 Introduction 和 Projects。Firefox 162.0.1 和 WebKit 27.2 另通过了桌面版首页和两个示例的 Canvas 2D 导航。

上游 `GalleryImages.OpenAsset` 会通过 `CallerFilePath` 保留源文件的完整路径。[构建配置](../samples/AwAUI/Directory.Build.props)将仓库根目录映射为 `/_/`。在两个独立工作目录完整构建网站，随后用相同的首页样式在这两处和主工作树执行 [`website/build.cs --no-build`](../website/README.md)，主工作树另重复一次。四份 ZIP 逐字节相同，大小为 7,506,395 字节，SHA-256 为 `ce370f633e0cc62fe3521481b7d42a2cfcd86b8005e8017784e75bedba1144f5`。

### 编译器检查和输入

使用同一组编译器与 BCL，对照了[网站示例](../website/Example/Example.csproj)、两个宿主、两个上游应用及双方共用的 24 个 `AwAUI*.dll`。两份应用中的同名依赖逐字节一致。[IL 读取检查](../tests/conformance/il-reader/IlReaderConformance/)对照 Microsoft ILDasm 11.0.1 和 ILSpy 11.3.0.10298，共 29 个程序集、51,548 个方法、1,550,643 条指令和 2,599 个异常区域，未报告差异或未验证的操作数。

复测时先按[网站说明](../website/README.md#本机预览)完整构建一次网站，生成三个项目及其依赖的程序集，再在仓库根目录执行以下命令。

```sh
dotnet build SharpJs.slnx -c Release
gallery=samples/AwAUI/ShadcnGallery/bin/Release/net11.0-browser
workspace=samples/AwAUI/WorkspaceApp/bin/Release/net11.0-browser
dotnet run --project tests/conformance/il-reader/IlReaderConformance -c Release --no-build -- --verbose \
    website/Example/bin/Release/net11.0/Example.dll "$gallery"/ShadcnGallery*.dll \
    "$workspace"/WorkspaceApp*.dll "$gallery"/AwAUI*.dll
```

[差分套件](../tests/differential/Differential/)在关闭和开启 Source Map 时各通过 29 组、4,699 个场景，包含 1 个已有的 `@number` 独立预期。模块图、声明和重复发射的确定性检查通过。大型应用与真实库的三轮编译、LibNode 及独立 Node.js 26.15.1 对照也通过。

[CI](../.github/workflows/ci.yml) 中的 `dotnet test --solution SharpJs.slnx -c Release --no-build` 全量测试在本轮共享工作树上未通过。共 13,484 项，12,024 项通过，1,460 项生成文本不匹配，其中 1,456 项属于 `Translation.Syntax`，4 项是完整模块快照。四个模块对应的 `readable-structures`、`high-level`、`m11-semantics` 和 `m13-composition` 差分场景均未发现运行结果差异。

主工作树用于网站和浏览器检查的程序集 SHA-256 如下。

```text
30967604de2c160e155632b5b8f635846d6a8409126082972bae847ccbcf8b2d  ShadcnGallery.SharpJs.dll
0bcc576fa80a976b8fc5584af9a5215b8d12f736c7c9596d4a842d01f93a852b  WorkspaceApp.SharpJs.dll
7d124022e63afe8a0a7d0178d71db62c2a9dd89e7b0439057c065d5288655c3e  SharpJs.Compiler.dll
bdaeacd3d09cc8743392891dff6a6be54341f171b9bc8eb2c1fa8783546310b5  SharpJs.BCL.dll
```

完整反射面、原生 NativeAOT 二进制、硬件 GPU 性能及公网访问延迟仍需单独验证。目录巡检没有操作每个控件，截图对照只覆盖上述稳定画面。应用首屏仍需加载字体、布局、渲染和公共控件等共享代码，不能仅凭请求数量判断启动时间。
