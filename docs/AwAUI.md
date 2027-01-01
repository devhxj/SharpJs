# AwAUI 专题计划｜用 SharpJs 运行官方 Browser 示例

**官方 Browser 计数器已用 SharpJs 生成的原生 JavaScript 运行。** AwAUI 侧只替换 NetWasm 宿主和互操作，复用官方组件生成器产出的应用 DLL。完整构建 0 错误、0 警告。Chrome 中 WebGL2 和 Canvas 2D 各执行 7 个检查点，14 对 PNG 与同一次运行中的 .NET WebAssembly 基线逐字节一致。

目标是直接运行 [AwAUI 0.4.0 的 Browser 模板](../tests/conformance/awaui/official/)。唯一验收入口从 [main.js](../tests/conformance/awaui/native/main.js) 经 [Entry.Start](../tests/conformance/awaui/native/Entry.cs) 调用官方 [Program.Main](../tests/conformance/awaui/official/Program.cs)，由 `RunAsync<MainPage>` 挂载原有组件。版本、命令、原始诊断与证据路径见[实验记录](../tests/conformance/awaui/README.md)。

## 1. 实验范围

基线采用官方 `awaui-browser-app` 项目，使用 `Microsoft.NET.Sdk.WebAssembly`。宿主替换参考同版本的 [ShadcnGallery.NetWasm](https://github.com/AwAUI/AwAUI/blob/70a74661b4ff827a5be137ce0a0a56527e7c7e6b/samples/ShadcnGallery/ShadcnGallery.NetWasm/ShadcnGallery.NetWasm.csproj)，沿用上游 `AWAUI_NETWASM` 条件排除两处动态模块加载。测试对象始终是官方 Browser 计数器。

- 只调整启动脚本、浏览器 API、双向 JS 调用和线性内存封送。改动应用到[固定来源](../tests/conformance/awaui/interop/sources.sha256)的构建副本，可检查[封送补丁](../tests/conformance/awaui/interop/netwasm.patch)及[声明转换脚本](../tests/conformance/awaui/prepare-interop.cs)。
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

结论限于 AwAUI 0.4.0 Browser 计数器及以上操作。其他应用、完整反射面、原生 NativeAOT 二进制和硬件 GPU 性能仍需各自验证。带 `SharpJs` 徽标的[展示副本](../tests/conformance/awaui/prepare-preview.cs)独立构建，正式对照保留官方 `WebAssembly` 徽标和原应用 DLL。
