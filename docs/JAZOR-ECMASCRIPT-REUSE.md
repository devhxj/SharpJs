# Jazor ECMAScript 与 BCL 映射迁移记录

## 迁移结论

SharpJs 已开始复用 Jazor 的两类成果。第一类是 ECMAScript 宿主投影的 C# API、文档和原生成员声明。第二类是 BCL 映射的白名单生产/消费分层，以及从模块签名表渐进扩展 BCL 的工作方式。SharpJs 保持独立构建，不引用 Jazor 项目；上游源码以文件 SHA-256 固定，并通过同步脚本显式适配本地契约。

当前工作是首批迁移，不代表 Jazor 的全部 ECMAScript API 或 BCL 白名单已经进入 SharpJs。WebIDL inventory 和生成代码仍由 SharpJs 自己拥有，BCL 仅导入清单明确选择的记录。

## Jazor 白名单的关键设计

Jazor 把映射事实留在 `Jazor.CLR/module/*.cs` 的类型及成员声明上。`Jazor.CLR.Generator` 从 BCL 元数据生成签名骨架和参考文档，开发者逐条选择映射策略并补充行为实现与测试。随后 `Jazor.Compiler.Generator` 扫描声明，生成完整白名单。分析器、编译器和自举模块消费同一份生成目录。成员调用时按规范签名查询策略，并依据记录中的别名、内联模板或模块路径执行映射。

这套边界的重要性在于，生成表是声明的投影，不是另一份需要手工维护的业务规则。映射、拒绝原因、资源身份和行为证据都应与 API 声明关联。缺少声明的 BCL 成员不能仅因名称相似而自动得到支持。

## SharpJs 对应架构与差异

| 责任 | Jazor | SharpJs 当前实现 |
| --- | --- | --- |
| ECMAScript 投影 | `src/ECMAScript` 的类型、成员、文档与属性 | `SharpJs.Web` 接收同步并适配后的投影，WebIDL 继续使用 SharpJs inventory |
| BCL 事实来源 | `Jazor.CLR/module/*.cs` 中的 `[Jazor]` 声明及自举方法体 | `SharpJs.Bindings.Core/module/*.cs` 中的 `[ESBinding]`、`[ESBindingType]` 及自举方法体 |
| 模块骨架 | BCL 签名生成器产生 `module/*.cs` 和 `doc/*.md` | `sharpjs manifest` 通过 S.R.M 生成签名、哈希和 C# 骨架 |
| 生成消费表 | `Jazor.Compiler.Generator` 扫描源码并生成 `WhiteList.cs.Generate.cs` | `SharpJs.Bindings.Generator` 从程序集元数据生成白名单数据，编译器和分析器共享 |
| 成员查询 | Roslyn 符号规范化后查询映射表 | CIL 规范签名匹配，开放泛型通过 `SignatureTemplate` 匹配 |
| 复杂语义 | `Import` 模块与窄 `Compile` 入口 | 自举 C# `Import`、声明 `Inline/Alias/Discard`，以及显式 `RuntimeIntrinsic` |

两边的策略名字和消费模型并非完全等价。Jazor 的 `Allowed`、`Compile` 和模块资源信息不能简单改名成 SharpJs 的现有枚举后就宣称语义一致。SharpJs 当前完整扫描类型、宿主调用、默认值工厂和运行时操作；其绑定策略仍通过自身声明契约表达。

## 当前迁移范围

- `scripts/csharp/sync-ecmascript.cs` 固定并适配 34 份 Jazor ECMAScript 源文件。脚本先校验每个输入文件的 SHA-256，再使用 Roslyn 语法树变换命名空间、属性和扩展成员；未知属性或未覆盖的源形状会失败。
- `scripts/csharp/bcl-mappings.json` 选择当前同步的 BCL 类型、签名、差分案例和拒绝原因。`scripts/csharp/sync-bcl.cs` 验证 Jazor 模块文件摘要和完整签名，再生成 `BclMappings.g.cs`。目前包含 `Math`、`double`、`float` 的部分 API，以及明确拒绝的 `Math.Acosh`、`Math.Atanh`、`String.IsInterned`。这只是初始样本。
- `SharpJs.Bindings.Generator` 由构建过程读取 `SharpJs.Web`、`SharpJs.Bindings.Core` 与 `SharpJs.Runtime` 元数据，生成同一份编译器/分析器目录。新增绑定后应从生产声明及相应差分证据更新，不手改生成目录。
- Map 单键索引器由宿主元数据注册为计算属性；Index、Range 和 Span 部分操作已用通用绑定表表达。其余仍依赖 CIL 上下文的异步状态机、异常区域、部分 Span/InlineArray 路径目前保留专门 lowering。它们还没有全部变成白名单行。

## 同步和更新步骤

在 SharpJs 仓库根目录执行：

```bash
dotnet scripts/csharp/sync-ecmascript.cs --check ../Jazor/src/ECMAScript/internal
dotnet scripts/csharp/sync-bcl.cs --check ../Jazor/src/Jazor.CLR/module
```

同步命令将对应参数改成 `--write`。写入前应先审查 Jazor 的 API 变化与 CIL 语义，再更新脚本内的源 SHA 固定值或映射 JSON。不要通过更新摘要绕过语义审查，也不要把 Jazor 工作树的未提交内容默认为稳定上游。

完整 Jazor 模块目录远大于当前清单。每次扩展 BCL 范围时，按类型生成候选签名清单，判断 CIL 形状、异常语义、泛型约束、接口路径及运行时能力，再逐项选择 `Alias`、`Inline`、`Import`、`Compile` 或拒绝。复杂行为放在自举 C# 模块或通用 IR 操作中，并为绑定附带可执行差分证据。不可将“Jazor 存在这条映射”直接等同于“SharpJs 可以复用该实现”。

## 已执行的验证

本轮此前已运行以下同步检查并通过：

- `dotnet scripts/csharp/sync-ecmascript.cs --check ../Jazor/src/ECMAScript/internal`
- `dotnet scripts/csharp/sync-bcl.cs --check ../Jazor/src/Jazor.CLR/module`

此前记录的定向验证为编译器、绑定、运行时、分析器和模块测试 70 项通过，`bcl-bindings` 与 `extensions` 差分 179 个场景通过，模块图、`.d.ts` 和确定性检查通过。上述是先前运行结果，本次编辑后的最终验证以本记录回复中的实际命令与输出为准。没有运行整套测试。

## 未完成事项

1. 将 Jazor 模块骨架生成器中的可复用能力移植为 SharpJs 的完整签名/参考生成流程，并核对 generic、interface、property、field、`ref/out` 和显式拒绝等边界。
2. 扩大 BCL 清单前逐模块审查白名单声明、资源依赖及差分覆盖，不将迁移比例或映射数量当作行为证据。
3. 逐段审查 ECMAScript 适配器中的源形状判断。新增的内联与 receiver 规则应优先来自清单或输入声明，而不是在同步器中持续叠加类型名分支。
4. 判断异步、异常及 Span/InlineArray 特例哪些需要真实 CIL 控制流/栈上下文，哪些能够变成带明确操作标识的统一声明。
5. 对所有后续变更运行相关 Release 构建、定向测试、差分、两个同步 `--check` 和 `git diff --check`。本阶段暂不运行整套测试。
