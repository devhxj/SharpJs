# AwAUI 专题计划｜用 SharpJs 运行官方 Browser 示例

**2026-12-31，完整翻译受阻。** 官方 .NET WebAssembly 页面在 Chrome 中通过了 WebGL2 和 Canvas 2D 两组交互检查。替换宿主和互操作后，C# 构建和 SharpJs 可达性分析通过。完整翻译从 1,936 条错误降至第 30 轮的 335 条，未生成 `browser.js`，尚未验证原生 JavaScript 页面。

目标是直接运行 [AwAUI 0.4.0 的 Browser 模板](../tests/conformance/awaui/official/)。唯一验收入口从 [main.js](../tests/conformance/awaui/native/main.js) 经 [Entry.Start](../tests/conformance/awaui/native/Entry.cs) 调用官方 [Program.Main](../tests/conformance/awaui/official/Program.cs)，由 `RunAsync<MainPage>` 挂载原有组件。版本、命令、原始诊断与证据路径见[实验记录](../tests/conformance/awaui/README.md)。

## 1. 实验范围

基线采用官方 `awaui-browser-app` 项目，使用 `Microsoft.NET.Sdk.WebAssembly`。宿主替换参考同版本的 [ShadcnGallery.NetWasm](https://github.com/AwAUI/AwAUI/blob/70a74661b4ff827a5be137ce0a0a56527e7c7e6b/samples/ShadcnGallery/ShadcnGallery.NetWasm/ShadcnGallery.NetWasm.csproj)，沿用上游 `AWAUI_NETWASM` 条件排除两处动态模块加载。测试对象始终是官方 Browser 计数器。

- 只调整启动脚本、浏览器 API、双向 JS 调用和线性内存封送。改动应用到[固定来源](../tests/conformance/awaui/interop/sources.sha256)的构建副本，可检查[封送补丁](../tests/conformance/awaui/interop/netwasm.patch)及[声明转换脚本](../tests/conformance/awaui/prepare-interop.cs)。
- [MainPage.awaui](../tests/conformance/awaui/official/MainPage.awaui)、生成器、状态管理、布局、事件、绘制算法、着色器和 SIMD 实现保持原样。只重编 `AwAUI.Browser.App`、`AwAUI.Browser`、`AwAUI.Rhi.WebGL` 三个宿主程序集。
- 本实验保留完整入口和所有回调。AwAUI 侧只改 NetWasm 宿主与互操作。对暴露的通用问题，在 SharpJs 编译器和 BCL 中修复并补独立差分用例。每次复测记录共享工作树中的编译器和 BCL 摘要。输入为托管程序集，未验证原生 NativeAOT 二进制。[独立 SIMD 项目](../src/SharpJs.SIMD.Wasm/README.md)的验证结果单独统计。

## 2. 里程碑

| 阶段 | 状态 | 本轮证据 |
| --- | --- | --- |
| A1 官方基线 | 通过 | 从模板包独立生成的 7 个文件全部一致。两种渲染路径各通过 7 个检查点，包含真实点击、窗口缩放和刷新 |
| A2 宿主与互操作 | 局部验证通过 | 17 个程序集与官方输出逐字节一致，3 个与宿主工程输出一致，字体相同。Chrome 直接调用模块验证数组传递及 WebGL 回读 |
| A3 完整入口编译 | 受阻 | 首次通过分析时有 25,018 个可达方法实例，其中 4,478 个带泛型实参。`Start` 和 29 个回调均在模块目录中。首次完整翻译有 1,905 条 `SJS0009` 和 31 条 `SJS0010`。第 30 轮关闭 Source Map 后只剩 335 条 `SJS0009` |
| A4 SharpJs 页面 | 未执行 | 无本轮 JS 产物。尚未验证启动、首帧、事件回调、状态更新、重绘及页面请求 |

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
| 同步阻塞 | `UIDevTools.Dispose` 在 `IL_0179` 调用明确拒绝的 `Task.Wait(TimeSpan)`。保留该诊断，未绕过调用 |
| 位图和向量 | `Vector128Kernels.FillPixels` 在 `IL_0016` 调用 `Vector128.Create(uint)` 时缺少值表示。`Vector128.IsHardwareAccelerated` 也有需要 VM 替换的占位体。标准张量批处理的绑定不覆盖这里的调用 |
| 内存布局 | 31 条 `SJS0010` 中，24 条涉及指针构造的 Span 元素，7 条涉及 `sizeof` 的布局 |

第 30 轮的完整构建已无 `SJS0010`。`OperatingSystem.IsBrowser()` 表示编译目标，恒为真。已证明不可达的同步阻塞分支不再参与翻译，可达的阻塞等待仍会被拒绝。错误条数按编译器报告统计，同一方法的下一处缺口可能在前一处修复后才出现。

### 完整发射后还要验证的行为

| 能力 | 已确认 | 待验证 |
| --- | --- | --- |
| 浏览器平台检测 | `BrowserPlatform.CreateAsync`、`GetLocationSearch` 和 `SoftwareRequested` 可达，独立平台探针通过 | 完整入口能否读取浏览器查询串并进入正确的渲染分支 |
| 生成器与泛型 | 使用官方生成的应用 DLL，`RunAsync<MainPage>`、`Build`、`set_Count` 和 `get_StatusText` 可达 | 组件实例化、状态通知和重绘是否保持一致 |
| 委托与事件 | `Increment` 通过 `ldftn` 可达，指针、帧、尺寸及上下文丢失回调进入分析 | JS 回调能否通过真实命中测试只触发一次事件 |
| 反射与资源 | 保留字体资源及 `CreateFontCollection`，两份内嵌字体 SHA-256 相同 | `Type.Assembly`、资源读取、窗口默认值和字体显示是否正确 |
| 内存与向量 | 保留原版 `AwAUI.Render.dll` 和 `Vector128Kernels.FillPixels` 路径 | 位图地址、Span、平台分支与 `Vector128<T>` 能否翻译并产生正确像素 |

## 3. A4 验收条件

后续用同一输入重新构建。若仍有编译错误，保存原始诊断与第一个失败阶段。完整发射成功后运行[浏览器对照](../tests/conformance/awaui/check-browser.cs)。

- [ ] 用官方 HTML 和本轮生成的模块启动。请求中排除 .NET 加载器、托管程序集和 WASM。
- [ ] 默认路径实际取得 WebGL2，`?renderer=software` 取得 Canvas 2D。分别与同一浏览器的官方基线对照。
- [ ] 初始显示 `Clicked 0 time(s)` 和 `Ready`。连续点击后计数依次为 1、2，状态同步更新。点击按钮外保持 2。
- [ ] 视口从 800 × 600 改为 960 × 720 后保持 2，再点击得到 3，刷新归零。逐步比较截图、无障碍文字及控制台错误。

只有完整页面通过后，才能判断该示例是否仅需宿主适配。任何结论均限于实际运行过的版本与路径。
