# 二方差分运行器

**断言什么**　同一份 C# 语料在 CoreCLR（ECMA-335 权威参考）与 SharpJs（进程内 `Microsoft.JavaScript.LibNode 26.3.28` / Node.js `26.15.0` 执行 ESM，无需本机 `node`）两条腿上的返回值与输出逐条一致（GOAL §10.1）。

**状态**　[M16](../../docs/M16-CONTRACTS.md)（与 [M15](../../docs/M15-COMPILER.md) 同口径）在普通和 Source Map 模式分别验证 26 组语料、3158 步。每步均有唯一 `# @scenario` 标识与行为意图。运行器检查两端结果、输出确定性、模块图同构与 `.d.ts` 一致性，全部通过时输出 `status=PASS` 并返回退出码 0。

异步入口在 CoreCLR 的独占任务调度器中执行，等待发生在调度器外。这样 `Task.Yield()` 恢复点和调用方当前的同步代码按顺序运行，对照 JS 的单线程执行模型。使用 `ConfigureAwait(false)` 的代码仍可脱离该调度器。此验证不覆盖多线程竞争。

布尔字段、同步及异步返回值在格式化前检查 `typeof value === "boolean"`。数字、字符串和 null 均会触发带步骤名称的运行器错误。只有被测调用及其等待过程抛出的异常进入异常差分。

模块图分两层核对。第一层检查 CIL 可达性中的业务模块边与实际业务模块导入。第二层从打印后的 ESM 重新解析静态导入和再导出，与编译器的 `ModuleDependencies` 比较，包含 `types.mjs`、`bindings.mjs` 和 `runtime.mjs`。还会检查保留文件是否缺失，以及两次编译返回的依赖顺序是否一致。

传入 `--source-map` 会在两次编译中都启用源码映射，确定性检查包含 `.map` 文件。可用单独目录保留两种构建的对照。

```sh
dotnet run --project tests/differential/Differential -c Release --no-build -- \
  run --no-build --source-map --out tests/differential/out/mapped/coreclr
```

## 用例清单 `case.txt` 格式

每条语料放在 `tests/corpus/<name>/` 下，包含一个 `.csproj` 与一份 `case.txt`（由 `Differential/CaseFile.cs` 解析）。解析器识别 `# @scenario` 标记，忽略其他注释与空行。

| 指令 | 说明 |
|---|---|
| `assembly: <Name.dll>` | 可选；指定要加载的程序集名，缺省为 `<目录名>.dll` |
| `module: <TypeName>` | 切换后续 `field` / `call` / `take` 步骤的目标模块类 |
| `field <FieldName>` | 读取当前模块的公开静态字段并记录其值 |
| `call <MethodName>(arg1, arg2)` | 调用当前模块的公开静态方法（无参可省略括号）并记录返回值 |
| `take N <MethodName>(args)` | 调用整数序列入口，最多消费 N 个元素并关闭同步或异步枚举器。后续步骤可以观察提前退出触发的清理 |
| `# @scenario <id> \| <intent>` | 全量运行必需的场景标记；紧随其后的 `call`、`take` 或 `field` 计入 M7 的 2000 场景门槛，`id` 在仓库内唯一 |

`tests/corpus/` 下所有语料都用 `# @scenario` 为每个行为场景标注稳定 id 与意图说明；运行器按原有 `case.txt` 语法逐条执行，因此场景数与差分覆盖直接绑定。专项语料覆盖整数、浮点、decimal、布尔与字符边界，既有语料覆盖模块图、对象/结构体、异常、异步/委托/泛型、BCL 绑定、span/range 与扩展 API。

清单使用 C# 元数据名称，例如 `field Account` 和 `call set_Snapshot(40)`。运行器按名称和参数个数筛选方法，优先选择所需转换次数最少的候选，同分时优先非泛型方法。仍有歧义则报告对应步骤。字面量后缀参与匹配，例如 `7`、`7L`、`7UL` 分别对应 `int`、`long`、`ulong`。泛型推断只处理直接作为形参类型的泛型参数，重复出现时必须推断出相同类型。清单只支持这组规则，未实现完整的 C# 重载决议。

两端共用选定的输入签名。[StepBinding](Differential/StepBinding.cs) 从反射元数据独立读取字段、方法和属性的 `ESName`，显式访问器名称优先。传入 Node 的 `__steps.json` 只包含调用计划，不含 CoreCLR 结果。固定的 `runner.mjs` 依次检查导出是否存在、目标是否可调用，再转换实参并执行。缺失导出与参数转换失败直接终止运行，避免被计为被测方法抛出的异常。两端的输出行数必须分别等于声明的步骤数。

`SharpJs.Compiler.Tests/ScenarioTests.cs` 还会将每个场景注册为独立的 xUnit 测试，显示 ID 和意图。为保留静态字段和副作用，筛选单个场景时也会按顺序执行所属项目的清单。全量运行要求场景 ID 唯一、意图非空，且总数至少为 2000。指定目录运行时可以只验证该项目。

## 构建与运行

从仓库根目录运行：

```sh
dotnet build SharpJs.slnx -c Release

# 运行 tests/corpus/ 下全部带 case.txt 的用例（输出写入 tests/differential/out/coreclr/）
dotnet run --project tests/differential/Differential -c Release --no-build -- run --no-build

# 逐行比对两条腿的输出文件
dotnet run --project tests/differential/Differential -c Release --no-build -- compare <output-a> <output-b>
```
