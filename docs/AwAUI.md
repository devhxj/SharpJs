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

### 计数器展示版首屏

2027 年 1 月 1 日复测使用下节同一组编译器和 BCL。正式对照继续验证原始模块和官方模板，20,596 个可达方法实例中有 2,739 个带泛型实参，765 个字形掩码、2,040 次查询和 14 对截图均匹配。另保留一份带 `SharpJs` 徽标的原始 ESM，作为[本机展示版](../tests/conformance/awaui/README.md#本机展示)的分包基线。两种渲染器的七步操作在分包前后共 14 对 PNG 逐字节一致。

单页计数器没有路由。[展示目标](../tests/conformance/awaui/Preview.targets)共用分包器，按 UI 宿主、计算样式、运行时和元数据提取共享块，提前请求入口与回调的静态依赖。冷启动从 1,908 个请求降至 11 个，含 HTML、`main.js` 和 9 份分包脚本。首次点击、后续计数和窗口缩放均未新增请求。

两份展示版通过本机 HTTP 服务访问，使用相同的 Chromium、800 × 600 视口与 WebGL2。每轮交替先后顺序并新建浏览器上下文。原始目录发送普通模块，分包目录协商 Brotli。下表按原始展示版 → 分包展示版列出中位数，限速和帧计时口径与下节相同。请求数较多时，本机 HTTP 连接数限制会放大网络延迟的影响。[复测命令](../tests/conformance/awaui/README.md#分包前后的冷启动对照)从同一份构建输出还原两个目录。

| 首屏指标 | 结果 |
| --- | ---: |
| JS 解压后字节，含 `main.js` | 18,860,966 → 8,726,191 |
| 全部响应体字节，含 HTML | 18,861,467 → 1,712,675 |
| 不限速首帧，8 轮 | 2,466 → 1,473 毫秒 |
| 限速首帧，4 轮 | 51,649.5 → 2,926.5 毫秒 |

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

[BrowserGraph](../samples/AwAUI/interop/BrowserGraph.cs) 从最终分包结果求出入口、宿主回调和静态依赖。每页的静态依赖扣除首屏文件后，按哈希文件名去重，把索引放入 HTML。首次选页时，[宿主](../samples/AwAUI/interop/pages.js) 同时发起入口的 `import()` 和共享块的 `modulepreload`，避免等待入口返回才发现共享依赖。等待模块时每帧读取当前选页，允许切到已经可用的页面。加载结果只更新原页面的状态，过时的失败不会弹窗。重访会复用已完成和仍在途的请求。

首屏体积与 CPU 开销分别从以下路径检查。

- [BrowserMembers](../samples/AwAUI/interop/BrowserMembers.cs) 收集全部模块中的类声明、宿主使用的名称、对象键和字符串。只在示例分包时统一缩短经过检查的内部属性名。[浏览器用例](../samples/AwAUI/interop/BrowserMemberChecks.cs)检查只在延迟页出现的字符串键、中文键、对象字面量、跨页访问器和宿主回调。
- [反射发射](../src/SharpJs.Compiler/Emit/Modules/JsEmitter.Reflection.cs)复用程序集完整名称与重复出现的闭合泛型实参，保留动态查找需要的类型行。[反射测试](../tests/SharpJs.Compiler.Tests/Bindings/ReflectionMetadataTests.cs)逐项对照 CoreCLR 的嵌套泛型、数组后缀和开放类型名。
- [MetadataModule](../src/SharpJs.BCL/module/MetadataModule.cs) 在确定刚分配的实例、数组、元组和枚举器上使用 ES2022 私有字段。派生类更新原布局，外部输入和冻结对象仍可使用 WeakMap。[引用单元](../src/SharpJs.BCL/module/RuntimeModule.cs)只登记位置，普通引用共享只读标记。[身份测试](../tests/SharpJs.Compiler.Tests/Semantics/ManagedIdentityTests.cs)覆盖冻结对象、数组切片、代理与继承。
- [MemoryModule](../src/SharpJs.BCL/module/MemoryModule.cs) 按编译期静态字节串缓存 PE 数据解码结果。每个地址仍获得独立的 `Uint8Array`，按原来的帧寿命释放。[存储测试](../tests/SharpJs.Compiler.Tests/Bindings/ManagedFrameworkPipelineTests.cs)验证写入不会污染同时有效或随后取得的窗口。

### 本机验证记录

2027 年 1 月 1 日在独立工作目录用 `9d5580d` 构建基线，再用同一提交加本轮修改构建优化版本。两者使用 .NET SDK 11.0.101、Chromium 161.0.8219.4、Playwright 1.66.1、Linux x64、Core i5-12400 和 1366 × 768 的视口。构建和[检查脚本](../samples/AwAUI/check-browser.cs)的复测命令见[样例说明](../samples/AwAUI/README.md)。

两个版本的首屏均为 10 个请求，包含 HTML、`main.mjs` 和 8 个 JS 文件。下表按基线 → 优化版本列出响应体字节数。前两项大小只统计 `.js`，合计还包括启动脚本及带选页索引的 HTML，不含响应头。本机服务协商 Brotli，构建时的压缩质量从 4 提高到 9。GitHub Pages 部署目录只带普通 ES 模块，未测公网传输。

| 应用 | 首屏 JS 文件 / 总数 | 首屏 JS 原始字节 | 首屏 JS Brotli 字节 | 首屏全部响应体 | 合计减少 |
| --- | ---: | ---: | ---: | ---: | ---: |
| WorkspaceApp | 8 / 12 | 11,935,509 → 10,083,095 | 2,265,282 → 1,866,889 | 2,267,054 → 1,868,799 | 17.6% |
| ShadcnGallery | 8 / 260 | 15,367,314 → 13,130,223 | 2,572,216 → 2,109,155 | 2,574,871 → 2,119,469 | 17.7% |

在同一 Chromium 进程中用 WebGL2 和 SwiftShader 交替测试两个版本，每轮交换先后顺序，每次创建独立浏览器上下文。下表为本机 Brotli 服务各 8 轮的中位数，单位为毫秒。限速使用 Chromium 模拟 10 Mbit/s 下行、5 Mbit/s 上行和 140 ms 延迟。下载完成取首屏 `.js` 的最后一个 `responseEnd`，首帧取首个无障碍标签出现后的第二次动画帧回调，均从导航开始计时。

| 应用 | 不限速下载完成 | 不限速首帧 | 限速下载完成 | 限速首帧 | 限速首帧缩短 |
| --- | ---: | ---: | ---: | ---: | ---: |
| WorkspaceApp | 51 → 47.5 | 1,547.5 → 1,492.5 | 2,111 → 1,793 | 3,739 → 3,243 | 13.3% |
| ShadcnGallery | 55 → 55.5 | 2,344 → 2,125 | 2,356 → 1,987 | 4,593 → 3,995 | 13.0% |

首次导航仍下载所选页的同一组依赖。并行数统计入口响应结束前已发起的共享块请求。下载耗时从首个请求发起算到最后一份脚本收完，切页耗时从画布收到 `pointerdown` 算到目标无障碍节点出现后的第二次动画帧回调。下表沿用限速对照的 8 轮中位数，时间单位为毫秒。

| 目标页 | 新增 JS | 并行共享块 | 首末请求发起间隔 | 下载耗时 | 切页耗时 |
| --- | ---: | ---: | ---: | ---: | ---: |
| Projects | 2 | 0 → 1 | 172 → 0 | 316.5 → 166 | 1,213.5 → 956.5 |
| Charts | 14 | 0 → 13 | 152 → 1 | 580.5 → 441.5 | 1,893.5 → 1,667.5 |

另在本机的 `/SharpJs/` 子路径关闭压缩，用相同限速交替测试 4 轮。工作区首帧中位数从 11,444.5 降至 9,758.5 毫秒，组件库从 14,864 降至 12,897 毫秒。该组结果只反映未压缩静态文件服务。常规 `--measure` 和 `--network` 每次各跑 3 轮，记录当前版本的原始数据。机器负载、渲染后端和传输方式都会影响结果。不限速下脚本很早就收完，组件挂载、布局和绘制仍占用了大部分启动时间。工作区会在首帧前移除加载提示，组件库还有淡出动画。

- 以官方程序集为目录，通过下一页按钮顺序打开 110 页，标题和 109 个延迟入口逐一匹配，未记录请求或脚本错误。逐页点击 Copy Page，仅统一 CRLF 和 LF 后，110 份剪贴板内容均与原版 `GalleryPage.Markdown()` 在 CoreCLR 上生成的 Markdown 完全相同，复制时未新增网络请求。
- WebGL2 和 Canvas 2D 都验证了工作区项目筛选、日程与设置，组件库的图表源码、折叠面板、主题和头像。两条路径中重访已加载的页面都未新增请求。拦住 Projects 入口后，其共享块仍能独立收完，切到 Schedule 无需等待，切回也未重复下载。过时的失败未弹窗，当前入口和共享块分别加载失败后均可重新加载重试。
- 独立发布上游的两个 `.Browser` 项目，使用 .NET 10.0.16 的 Mono WebAssembly 运行时，关闭 AOT。按[对照步骤](../samples/AwAUI/README.md#对照官方-net-webassembly-版本)执行相同交互，Canvas 2D 下 24 对完整 PNG 逐字节相同。桌面 14 对覆盖 WorkspaceApp 的仪表盘、项目列表、筛选结果、日程和设置，以及 ShadcnGallery 的首屏、Blocks、Charts、源码、组件目录、展开后的 Accordion、深色主题、深色组件目录和 Avatar。
- 另外 10 对来自 320 × 844 和 390 × 844 两个触控视口。各对照工作区首屏、打开的侧栏和项目列表，以及组件库首屏和 Introduction 页。320 像素宽时工作区顶栏的主题图标在两端都被裁切，保留了上游布局。触控打开侧栏和切换页面均成功。
- 对照时两端都等待侧栏滚动与滚动条淡出完成，再比较相隔 1.5 秒的稳定帧。原版组件库的 WebGL 互操作脚本在离屏绘制中访问了未定义的 `kind`，因此没有用它作 WebGL2 画面对照。[宿主补丁](../samples/AwAUI/interop/netwasm.patch)只在互操作副本中移除放错位置的管线选择分支。
- 两个项目连续构建均保留清单和分包图时间戳。分别移走 Projects 和 Accordion 的延迟块后重建，全部文件、依赖图和预压缩结果与移走前逐字节一致。`dotnet publish --no-build` 输出的 `sharpjs/` 分别与各自 `wwwroot` 一致。
- [网站检查](../website/check.cs)逐字节核对 ZIP 中的 297 个文件，并依照项目发布清单核对 268 个组件库和 19 个工作区文件。首页的 7 个不同资源合计 123,185 字节，其中两张预览图占 98,256 字节。首次进入首页不读取应用模块，点击进入示例后再从项目子路径加载页面。
- Chromium 检查中英文首页在 320、390、1024 和 1366 像素宽度的布局、剪贴板和真实函数调用。首页加载后断网，另检查了 18 种窗口宽度下两种语言的布局、键盘切换和 Unicode 输入。禁止本地存储和剪贴板后仍能切换语言并选中源码。
- 桌面 Chromium 使用 WebGL2 导航到 Charts 和 Projects，移动端触控进入 Introduction 和 Projects。Firefox 162.0.1 和 WebKit 27.2 另通过了桌面版首页和两个示例的 Canvas 2D 导航。

上游 `GalleryImages.OpenAsset` 会通过 `CallerFilePath` 保留源文件的完整路径。[构建配置](../samples/AwAUI/Directory.Build.props)将仓库根目录映射为 `/_/`。在上述独立工作目录中，完整构建前后分别执行 [`website/build.cs --no-build`](../website/README.md)，三份 ZIP 逐字节相同，大小为 7,044,726 字节，SHA-256 为 `86661124896b63888b9043af1f5f1ac2b81c766a8d7459147860b6a0f433a2f6`。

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

[差分套件](../tests/differential/Differential/)在关闭和开启 Source Map 时各通过 29 组、4,699 个场景，包含 1 个已有的 `@number` 独立预期。模块图、声明和重复发射的确定性检查通过。另用 CoreCLR、Node.js 26.15.1 和三个浏览器检查 [Worker](../tests/conformance/threading/) 的类型与共享存储，线程测试使用 wasm-opt 129。示例不加载该 Wasm 模块。

同一独立工作目录中的 Release 构建、全量测试、契约审计和宿主输入检查均以退出码 0 结束。测试结果为 `Passed: 13491, Failed: 0, Skipped: 0`。契约审计检查了 625 个文件，未发现违规。宿主输入检查确认官方源码、79 个导入、29 个回调和两个应用的副本一致。

```sh
dotnet build SharpJs.slnx -c Release --disable-build-servers -m:3
DOTNET_PROCESSOR_COUNT=4 dotnet test --solution SharpJs.slnx -c Release --no-build --max-parallel-test-modules 1
dotnet run --file scripts/csharp/audit-contracts.cs -c Release
dotnet run --file samples/AwAUI/prepare.cs -c Release -- --check
```

独立工作目录中用于网站和浏览器检查的程序集 SHA-256 如下。

```text
4f8db173d3c384168902d894471c0f69519334303caeeb6fddd2304355091579  ShadcnGallery.SharpJs.dll
b246b6c970869798cf2afa6499ea4fc5853a7e71febec51a71806d748c2f5b8c  WorkspaceApp.SharpJs.dll
1499f0729d94547ea09ae19017beaaeb5d60763ee2599d4aeb393de1df0f25b2  SharpJs.Compiler.dll
78da9273eaea55949d11461042e58c35b7f1f57544eca0467585275ca1a64848  SharpJs.BCL.dll
```

完整反射面、原生 NativeAOT 二进制、硬件 GPU 性能及公网访问延迟仍需单独验证。目录巡检没有操作每个控件，截图对照只覆盖上述稳定画面。应用首屏仍需加载字体、布局、渲染和公共控件等共享代码，不能仅凭请求数量判断启动时间。
