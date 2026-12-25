# M15 编译覆盖、生成质量与效率

2026-12-25 在 Linux x64 验证 [GOAL §10.15](../GOAL.md#1015-m15-编译覆盖生成质量与效率)。使用 .NET SDK 11.0.100、CoreCLR 11.0.0、ICSharpCode.Decompiler 11.3.0.10298、LibNode 26.3.28 和 ildasm 11.0.1。比较基线是本地保存的 [M14](M14-REFACTOR.md) Release 产物。Git 提交 `17a3f1e` 对应更早的 M13。

## 哪些输入改变了结果

[语言清单](../tests/conformance/language/cases.txt) 由 263 个输入增至 280 个。把同一驱动和 17 个新增样本分别交给两个版本，每个样本依次运行 -1、0、3、1、2、255、256。单独统计编译后的行为，避免把产出文件等同于运行正确。

| 版本 | 编译成功 | 编译诊断 | 运行失败 | 返回值不同 | 结构及结果均通过 |
| --- | ---: | ---: | ---: | ---: | ---: |
| M14 | 11 | 6 | 1 | 5 | 5 |
| M15 | 17 | 0 | 0 | 0 | 17 |

| 旧版现象 | 对应样本 | 修复依据 |
| --- | --- | --- |
| 6 个输入报告 SJS0009 | [异步任务](../tests/conformance/language/m15-async/)、[分组与窗口](../tests/conformance/language/m15-collections/) | 补齐任务状态、带元素选择器的 GroupBy 和窗口填充、复制。每项重载按开放签名识别 |
| 自定义加法调用时找不到函数 | [M15NumericInterface](../tests/conformance/language/m15-dispatch/M15NumericInterface.cs) | 同一处泛型调用对整数发射加法，对结构体保留用户运算符、复制及副作用。可达性分析和验证共用 [UsesPrimitiveMath](../src/SharpJs.Compiler/Dispatching/MethodDispatch.Static.cs) |
| 选择器抛错时，旧版已读取后续元素 | [M15GroupException](../tests/conformance/language/m15-collections/M15GroupException.cs) | 逐元素读取、求键和投影。首项抛错时轨迹为 124，表示取值、求键、清理，禁止多取下一项 |
| 正负整数在舍入中点附近丢失低位 | [M15SingleRounding](../tests/conformance/language/m15-numeric/M15SingleRounding.cs) | [Int64ToSingle](../src/SharpJs.Runtime/RuntimeModule.Numeric.cs) 让中间值保留位于中点哪一侧的信息，避免经过 binary64 后再舍入产生偏差 |
| 美元序列、越界参数名和空白集合不一致 | [文本样本](../tests/conformance/language/m15-text/) | [StringModule](../src/SharpJs.Bindings.Core/module/StringModule.cs) 按字面值替换、保留异常参数名，与运行时共用 .NET 空白判定 |

另 5 个样本在两个版本上均通过，约束实参写回、短路求值、默认接口菱形继承、集合和格式化重载。配置及源码入口见 [语言语料说明](../tests/conformance/language/README.md)。[LanguageCorpus](../tests/SharpJs.Compiler.Tests/Infrastructure/LanguageCorpus.cs) 在筛选前校验文件、名称和数量，两个驱动使用同一组输入。

## 规则归属

- **调用和绑定**。[声明](../src/SharpJs.Runtime/RuntimeIntrinsicAttribute.cs) 记录开放签名、尾部空引用和可选布尔实参。[生成器](../src/SharpJs.Bindings.Generator/WhiteListWriter.cs) 把规则交给验证器，缺省与显式 false 分开。132 条 CilCall 中有 24 条消费原始栈。Core 150 条、Runtime 182 条成员绑定，共 332 条。新增 5 条窗口与 4 条任务绑定的差分入口见 [extensions](../tests/corpus/extensions/case.txt)。[BindingTable](../src/SharpJs.Compiler/Bindings/BindingTable.cs) 按签名覆盖后再建索引，防止旧构造器、导出或泛型模板绕过拒绝项。
- **求值和结构**。继续直接使用 ILSpy 的方法树与变换。[ILAstPipeline](../src/SharpJs.Compiler/Ir/Decompiler/ILAstPipeline.cs) 在内联前记录 initobj 与默认值的关联。即使 ILSpy 消去写入，表达式仍能复用已验证的无参工厂。[实参翻译](../src/SharpJs.Compiler/Ir/Decompiler/ILAstCalls.cs) 保留可能被后续实参改写的读点。[BooleanFacts](../src/SharpJs.Compiler/Ir/ILAst/Analysis/BooleanFacts.cs) 区分可用作分支条件和结果已规范为 0 或 1，防止普通整数被改写成布尔值。挂起点依据验证后的 builder 操作定位。
- **分派**。静态和实例调用共用默认接口实现的选择规则。闭合接口身份和继承关系决定唯一最具体实现。框架数值接口的用户实现仍需进入编译闭包。验证器用同一受约束类型判定是否可以直接发射原语运算。
- **值和异步**。[窗口复制](../src/SharpJs.Runtime/RuntimeModule.SpanMutation.cs) 先检查容量，重叠区域按 memmove 语义处理，结构体按元素复制，引用保留身份，字符串按 UTF-16 码元读取。[任务实现](../src/SharpJs.Runtime/RuntimeModule.Async.cs) 区分取消和以取消异常构造的失败任务。WhenAll 在输入都已完成时同步结算，否则保留调用时的任务快照，故障优先于取消。
- **编译生命周期**。[ILSpyImageResolver](../src/SharpJs.Compiler/Ir/Decompiler/ILSpyImageResolver.cs) 遵循显式搜索路径，只有宿主核心库的路径和 MVID 都相符才跨会话共享其只读映像。其他映像归会话释放。生成声明与运行时索引复用令牌和名称，导出名与读取器绑定到当前编译。重载索引归所属程序集。按模块声明跳过确定没有导出的支持程序集。见 [解析回归](../tests/SharpJs.Compiler.Tests/M15ResolutionTests.cs) 和 [并发会话回归](../tests/SharpJs.Compiler.Tests/SessionReuseTests.cs)。

## 本地验收

| 项目 | 结果 |
| --- | --- |
| 全新 Release 和回归 | 0 警告、0 错误。专项 52 项，全量 4099 项通过，含 Compiler 4085 项和 Analyzer 14 项。0 跳过 |
| Compiler 覆盖率 | 单独执行 4085 项，行 98.32%，分支 96.16%，均通过 95% 门槛 |
| 独立语言输入 | 280 个完整程序集通过普通双编译和便携 PDB 映射测试，逐项对照 CoreCLR 和 LibNode |
| 全语料 | 普通与 Source Map 各 26 组、3158 步，结果、模块图、声明、同版确定性全部通过 |
| 输出检查 | 94 个模块、1278618 字节、92 份映射。15 份 golden 与预览逐字节一致。[组合 golden](../tests/corpus/m13-composition/golden/composition.js) 仅一行变化，两个排序方向实参从数字 0 变为布尔 false |
| ILAst | 两次报告逐字节一致。2601 个方法体均为 ilspy-estree-v3，零结构回退、栈槽声明、分派循环与保守重读。语料观测 90 种有效节点，合并测试访问后 98/98 |
| IL 双对照 | SyntaxCases 自检通过。35 个程序集、26268 个方法、314837 条指令、380 个异常区域，ildasm 和 ILSpy 均为零问题，未核对 0 |
| 引擎和生成器 | 大应用及真实库在 LibNode、外部 Node、JavaScriptCore、SpiderMonkey 均与 CoreCLR 一致。332 份 WebIDL 重新生成的目录一致 |
| API 快照 | 本机 Roslyn 核对与 M14 可见声明相同的 9 份历史基线产物。无删除。Compiler 和 Generator 共享的 RuntimeOp 增加 8 个枚举值，RuntimeModule 增加 9 个公开方法 |

## 编译开销

使用 [measure-compiler](../scripts/csharp/measure-compiler.cs) 在同一台机器串行运行。固定 M14 的 26 份 Release 输入和原有依赖目录，分别加载两版编译器及各自配套的支持程序集。禁用分层编译，每个进程每项预热 2 轮，再测 11 轮，顺序为 M14、M15、M15、M14。每轮新建并释放 AssemblySet。时间包含读取、绑定、编译和收集输出，哈希核对在计时外。分配量来自当前线程，不代表进程峰值内存。

| 测量项 | M14 两批中位数（毫秒） | M15 两批中位数（毫秒） | 耗时降幅 | M14 → M15 当前线程分配（字节） |
| --- | ---: | ---: | ---: | ---: |
| Greetings 扫描 | 1.839、2.009 | 0.376、0.364 | 80.8% | 1067744 → 332776 |
| Greetings 编译 | 11.234、10.995 | 8.414、8.835 | 22.4% | 11660652 → 10348472 |
| 26 份输入全部编译 | 1111.422、1116.220 | 1023.001、1071.059 | 6.0% | 693965880 → 644610560 |

表中降幅和分配量按每版两批中位数的算术平均值计算。全量编译从 1113.821 毫秒降至 1047.030 毫秒，当前线程分配量下降 7.1%。M14 单轮为 1090.198 至 1162.434 毫秒，M15 为 994.289 至 1823.182 毫秒，后者最大值出现在第二批。保留全部轮次，结果仅描述这台机器的预热后表现。

全量编译结束时，两次进程峰值工作集的平均值从 144709632 增至 147134464 字节，约增 1.7%。固定输入的 JS 总量从 1258359 增至 1264709 字节，增加 6350 字节，约 0.5%。两版各自重跑的输出摘要一致。上方验收表的 1278618 字节来自含新增场景的当前语料。

## 复现与边界

全量命令沿用 [M14 复现步骤](M14-REFACTOR.md#复现)，将输出目录设为 `out/m15`。专项筛选另加 M15ResolutionTests、SessionReuseTests、StaticInterfaceDispatchTests 三个类。以下命令用于单独运行本轮输入和测量当前版本。

```sh
dotnet run --file scripts/csharp/check-language.cs -c Release -p:NuGetAudit=false -- --prefix m15- --out out/m15/m15probe
DOTNET_TieredCompilation=0 dotnet run --file scripts/csharp/measure-compiler.cs -c Release -p:NuGetAudit=false -- 11
```

第二条命令默认读取当前工作树的语料。要复测历史对比，需要保留扩展前的输入快照及两套驱动和编译器。测量使用下列本地目录，普通检出不含这些二进制文件。

```sh
W="$PWD/out/m15"
cd "$W/fixed"
export DOTNET_TieredCompilation=0
for version in 14 15 15 14
do
    dotnet "$W/bench$version/measure-compiler.dll" 11
done
```

节点见证、分支覆盖和语言样本通过率分别衡量不同范围。完整 DLR、任意表达式树、内存布局和异步迭代仍受 [M13 边界](M13-ILAST.md#适用边界) 限制。非泛型 WhenAll 多个任务同时失败时，当前按输入顺序选择异常，未保证与 CoreCLR 的故障完成顺序相同。未运行 NuGet 漏洞审计、远端 CI 或 Windows、macOS、ARM、musl 验证。
