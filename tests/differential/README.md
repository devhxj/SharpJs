# 二方差分运行器

**断言什么**　同一份 C# 语料在 CoreCLR 和 SharpJs（进程内 `Microsoft.JavaScript.LibNode 26.3.28` 执行 ESM，无需本机 `node`）上运行，默认逐条比较返回值和输出（GOAL §10.1）。

[64 位和 128 位整数](../../docs/GOAL.md#43-编组表边界默认值o3-已关闭)按 `bigint` 传值，运行器使用十进制文本保留全部位。`decimal` 按 `decimal.GetBits` 的顺序比较四个字，并检查 JS 返回值已冻结。当前 29 个项目共 4,498 个场景，其中 4,497 个逐值比较。只有 [`Numerics.NIntWrap`](../corpus/numerics-and-objects/case.txt) 的一个输入在两端分别指定预期，任意一端偏离预期都会失败。

**验证范围**　普通输出与带 Source Map 的输出都经过白名单优化。每步均有唯一 `# @scenario` 标识与行为意图。运行器检查两端结果、输出确定性、模块图同构与 `.d.ts` 一致性，全部通过时输出 `status=PASS` 并返回退出码 0。

异步入口在 CoreCLR 的独占任务调度器中执行，等待发生在调度器外。这样 `Task.Yield()` 恢复点和调用方当前的同步代码按顺序运行，对照 JS 的单线程执行模型。使用 `ConfigureAwait(false)` 的代码仍可脱离该调度器。此验证不覆盖多线程竞争。

布尔字段、同步及异步返回值在格式化前检查 `typeof value === "boolean"`。数字、字符串和 null 均会触发带步骤名称的运行器错误。只有被测调用及其等待过程抛出的异常进入异常差分。

未捕获异常按类型比较。需要核对完整消息时，由[被测代码](../corpus/bcl-bindings/BclBindings.cs)捕获指定类型并返回 `Message`，运行器逐字比较。整数 `Abs` 和 `Clamp` 用例覆盖最小负数、颠倒的上下界和超出 JS 安全整数范围的 64 位值。`ClampMessage` 依次记录三个实参的求值，紧接着的 `ArgumentOrder` 在正常返回和抛出异常时都应读到 `123`。

当前框架资源只支持中性文本及固定数字格式。[CoreCLR 参考执行](Differential/CoreClrLeg.cs)在当前执行上下文内将数字和 UI 文化都设为 `InvariantCulture`，退出时恢复。这样在瑞典语环境运行时，负数的符号也遵循同一基线。运行器不替换消息中的任何字符。此验证不覆盖本地化消息。

浮点返回值必须是 JS `number`。运行器单独保留 `-0`，其余数值使用可往返的十进制文本传递。两端共用同一个格式化函数，避免指数大小写和科学计数法阈值影响结果。比较时不设容差，也不将 JS 结果重新舍入为 `float32`。NaN 按类别比较，需要核对位模式时由语料返回整数。

模块图分两层核对。第一层检查 CIL 可达性中的业务模块边与实际业务模块导入。第二层从打印后的 ESM 重新解析静态导入和再导出，与编译器的 `ModuleDependencies` 比较，覆盖所有实际产出的本地依赖。还会检查保留文件是否缺失，以及两次编译返回的依赖顺序是否一致。

白名单优化在每次编译时执行。传入 `--source-map` 会在两次编译中都启用源码映射，确定性检查包含 `.map` 文件。将普通输出和带映射的输出写入不同目录，便于逐项对照。

```sh
dotnet run --project tests/differential/Differential -c Release --no-build -- \
  run --no-build --out tests/differential/out/plain/coreclr
dotnet run --project tests/differential/Differential -c Release --no-build -- \
  run --no-build --source-map --out tests/differential/out/mapped/coreclr
```

本机有 Chromium 时，先运行上面的带映射命令，再执行下面的断点检查。脚本读取 `tests/differential/out/mapped/sharpjs/greetings`，验证生成位置、C# 源位置及参数值。

```sh
dotnet run --file scripts/csharp/check-source-map-browser.cs -c Release -- "$CHROMIUM_PATH"
```

## 用例清单 `case.txt` 格式

每条语料放在 `tests/corpus/<name>/` 下，包含一个 `.csproj` 与一份 `case.txt`（由 [CaseFile.cs](Differential/CaseFile.cs) 解析）。解析器识别 `# @scenario` 和 `# @number` 标记，忽略其他注释与空行。

| 指令 | 说明 |
|---|---|
| `assembly: <Name.dll>` | 可选；指定要加载的程序集名，缺省为 `<目录名>.dll` |
| `module: <TypeName>` | 切换后续步骤的目标模块类 |
| `field <FieldName>` | 读取当前模块的公开静态字段并记录其值 |
| `call <MethodName>(arg1, arg2)` | 调用当前模块的公开静态方法（无参可省略括号）并记录返回值 |
| `stdout <MethodName>(args)` | 同时比较调用结果和本次调用写到 `Console.Out` 与 `console.log` 的文本。行结束符统一为 LF，正文中的换行原样保留。步骤结束后恢复输出 |
| `take N <MethodName>(args)` | 调用整数序列入口，最多消费 N 个元素并关闭同步或异步枚举器。后续步骤可以观察提前退出触发的清理 |
| `# @scenario` | 全量运行必需的场景标记。紧随其后的 `call`、`stdout`、`take` 或 `field` 计入 M7 的 2000 场景门槛，`id` 在仓库内唯一 |
| `# @number` | 仅用于已知的数值精度差异。写在对应的 `@scenario` 和执行指令之间，列出两个不同的预期值和原因 |

每个场景用 `# @scenario <id> | <intent>` 标注稳定 ID 和意图。需要独立预期时，下一行写 `# @number <CoreCLR> | <JavaScript> | <reason>`。例如 `NIntWrap` 对原生整数最大值加一，CoreCLR 回绕，JS 的 `number` 保留正号。[64 位整数语料](../corpus/scenario-int64/case.txt)中的 `Factorial(21)` 和 `BitCount(-1L)` 均直接比较两端结果。

运行器按 `case.txt` 逐条执行，每个场景对应一个差分步骤。专项语料覆盖整数、浮点、decimal、布尔与字符边界，既有语料覆盖模块图、对象/结构体、异常、异步/委托/泛型、BCL 绑定、span/range 与扩展 API。

清单使用 C# 元数据名称，例如 `field Account` 和 `call set_Snapshot(40)`。运行器按名称和参数个数筛选方法，优先选择所需转换次数最少的候选，同分时优先非泛型方法。仍有歧义则报告对应步骤。字面量后缀参与匹配，例如 `7`、`7L`、`7UL` 分别对应 `int`、`long`、`ulong`。泛型推断只处理直接作为形参类型的泛型参数，重复出现时必须推断出相同类型。清单只支持这组规则，未实现完整的 C# 重载决议。

两端共用选定的输入签名。[StepBinding](Differential/StepBinding.cs) 从反射元数据独立读取字段、方法和属性的 `Wire`，显式访问器名称优先。传入 Node 的 `__steps.json` 只包含调用计划，不含 CoreCLR 结果。固定的 `runner.mjs` 依次检查导出是否存在、目标是否可调用，再转换实参并执行。缺失导出与参数转换失败直接终止运行，避免被计为被测方法抛出的异常。两端的输出行数必须分别等于声明的步骤数。

`SharpJs.Compiler.Tests/Differential/ScenarioTests.cs` 还会将每个场景注册为独立的 xUnit 测试，显示 ID 和意图。为保留静态字段和副作用，筛选单个场景时也会按顺序执行所属项目的清单。全量运行要求场景 ID 唯一、意图非空，且总数至少为 2000。指定目录运行时可以只验证该项目。

## 构建与运行

从仓库根目录运行：

```sh
dotnet build SharpJs.slnx -c Release

# 运行 tests/corpus/ 下全部带 case.txt 的用例（输出写入 tests/differential/out/coreclr/）
dotnet run --project tests/differential/Differential -c Release --no-build -- run --no-build

# 逐行比对两条腿的输出文件
dotnet run --project tests/differential/Differential -c Release --no-build -- compare <output-a> <output-b>
```
