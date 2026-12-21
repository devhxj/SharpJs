# 计划 01 · 元数据层与 IL reader

**状态**　未开始 · 里程碑 M0 · 前置：O2 决策

**关键问题**　编译器能否只用 BCL 自带的 `System.Reflection.Metadata` 加自写的 IL reader，逐条还原 ILSpy/ildasm 给出的指令流，并按特性全名识别模块类。

## 1. 依据与范围

GOAL [§5.2 元数据层](../GOAL.md)、D8、O2、§10.2、§4.1 的匹配规则。对应管线第 [1] 层：表、签名、blob 解码与 type forwarder。IL 方法体在本计划解码，翻译为 IR 在[计划 03](03-ir-and-control-flow.md)。

## 2. 要做的事

1. **关闭 O2。** D8 推荐 S.R.M 路线：零依赖、近零分配、编译器自身 AOT 干净、语义完全自主。备选 Cecil（`Body.Instructions` 现成）。无论选哪个，元数据层接口先隔离，翻译层不依赖具体实现。决策记录写明两边各需实现什么、花了多少。
2. **读实现程序集，不读 ref DLL。** 依赖闭包来自 `project.assets.json`（§5.1）。
3. **组件清单**（对照 NetWasm `Compiler.Metadata` 分层）：
   - 签名解码：实现 `ISignatureTypeProvider<T>`。
   - 特性 blob 解码：实现 `ICustomAttributeTypeProvider<T>`；按**特性类型全名**字符串匹配 `ECMAScript.ECMAScriptModuleAttribute`，ctor 参数从 blob 解出；特性程序集永不加载、不执行（§4.1、§1.2）。
   - type forwarder 解析。
   - 自写 IL reader：S.R.M 不解码方法体。GOAL 称其为"全编译器最易验证的组件"。
4. **IL reader 对照**（§10.2）。对语料库全部方法体，逐条比对 opcode、操作数、指令偏移与异常区域表，对照源为 ILSpy 与 ildasm。差异逐条列出并归因。
5. **外来特性惰性**（D3）。词汇表之外的特性只解码、不解释。`[JSExport]`、`[JSImport]` 及 NetWasm 扩展等一律不识别，不建否认清单。

## 3. 验收

| 检查 | 通过条件 |
|---|---|
| IL reader 对照 | 全语料逐 opcode 与 ILSpy、ildasm 一致，含异常区域 |
| 特性匹配 | 模块类全部命中；特性程序集未被加载 |
| 接口隔离 | 更换 S.R.M/Cecil 实现时翻译层零改动 |

M0 的后半条验收"根扫描命中全部模块类"在[计划 02](02-roots-reachability.md)。

## 4. 第一步

O2 决策 spike：用 S.R.M 枚举[语料](../tests/conformance/il-reader/README.md)中 `SyntaxCases.dll` 的 TypeDef 与 MethodDef，解码一个签名，估算 `ISignatureTypeProvider` 的工作量；再用 Cecil 做同样的事，写决策记录。

## 5. 风险与开放项

- **O2** 未关闭前不写翻译层。
- 语料：[`tests/conformance/il-reader/corpus/`](../tests/conformance/il-reader/README.md) 已有一个 C# 15 语法语料（三个项目，构建后得到三个 DLL），是 reader 对照的起点。Jazor 测试集（[计划 00](00-verification-baseline.md)）到位后并入。进入该目录的语料须固定版本并记录来源。

## 6. 复现命令

待建立。
