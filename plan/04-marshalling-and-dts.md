# 计划 04 · 编组契约与 `.d.ts`

**状态**　未开始 · 里程碑 M1（边界默认值确认后随 M4 扩展）· 前置：O3 决策

**关键问题**　C# 类型在模块边界上怎样往返才不丢语义，`.d.ts` 怎样保证与 JS 实际导出面一致。

## 1. 依据与范围

GOAL [§4.3 编组表](../GOAL.md)、[§4.4 `.d.ts` 规则](../GOAL.md)、D4、D5、D9、O3、§10.6、L2。

## 2. 要做的事

1. **编组表作为唯一数据源。** 把 §4.3 的表编码成一份数据，同时驱动边界 wrapper 的代码生成与 `.d.ts` 渲染，不各写一份。
2. **分层原则。** 内部运算一律保 ECMA-335 语义（i64 全 BigInt）；编组转换只发生在边界 wrapper 内。默认值取语义正确的一侧：`long`/`ulong` 边界为 BigInt，不继承标准契约的 number 妥协（D5）。
3. **待 O3 确认的三行。** `char` 边界为 `string(1)`、`struct` 为 plain object、数组的边界形态，GOAL 标为提案。确认前在表里标 `proposed`，不写成已定。
4. **`.d.ts` 规则**（§4.4）。每个 `.js` 伴随同名 `.d.ts`；只渲染 `ECMAScriptModule` 类的 public static 方法、字段、属性；`__set_*` 等内部机制不进声明；public static 字段渲染为 `export let`。
5. **一致性断言**（§10.6）。声明中的名称与元数须与 JS 实际导出面一致。这是廉价断言，进 `tests/conformance/dts-consistency/`。
6. **运行时 shim 的最小面。** 附录 A 的 `String_Concat2` 来自 `runtime.mjs`。本计划只定义边界需要哪些 shim 入口，绑定本身在[计划 11](11-bindings.md)治理。

## 3. 验收

| 检查 | 通过条件 |
|---|---|
| 往返 | `long.MinValue`、`long.MaxValue`、`ulong.MaxValue` 经边界往返不变 |
| f32 | 边界上的 `float` 经 `Math.fround`，与 CoreCLR 的 `float` 值相同 |
| `.d.ts` 一致性 | 附录 A 的 `greetings.d.ts` 与导出面一致 |
| 单一数据源 | 修改编组表一行，wrapper 与声明同时变化 |

## 4. 第一步

把 §4.3 写成数据表并标注 O3 行；用固定向量（i64 极值、`float` 舍入）做单元测试。

## 5. 风险与开放项

- **O3** 关闭前，char/struct/数组三行只能按提案实现并标注。
- 其余类型（`DateTime` 等）由绑定决定，不在本计划范围。
- 可选的 `--emit-ts` 是 escape hatch，非默认、不进核心管线（D9）。

## 6. 复现命令

待建立。
