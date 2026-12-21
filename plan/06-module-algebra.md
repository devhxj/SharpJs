# 计划 06 · 模块代数与纵切片二

**状态**　未开始 · 里程碑 M2 · 前置：[计划 05](05-slice-one.md)

**关键问题**　C# 的跨模块引用图能否严格同构于生成的 ESM import 图，包括 ESM 只读绑定做不到的"跨模块写"。

## 1. 依据与范围

GOAL [§7 模块代数](../GOAL.md)七条、[§5.5 模块图与发射](../GOAL.md)、[附录 B](../GOAL.md)、§10.4、§10.7、O1、O6、O7。M1+M2 构成后端最小完备核。

## 2. 要做的事

1. **跨模块引用 = import。** A 调 `B.Foo()` 生成 `import { Foo } from "./b.js"`；路径由两模块的特性路径相对计算。
2. **live binding 读。** 跨模块 `ldsfld` 直接读 import 绑定，零成本。
3. **setter 降级写。** ESM import 绑定只读。跨模块 `stsfld` 降级为调用目标模块导出的 setter（附录 B 的 `__set_Counter`）；setter 不进 `.d.ts`。
4. **partial 静态类。** 多文件共同作者一个模块，TypeDef 天然合并。
5. **属性导出。** getter/setter 发射为导出函数，命名按 O6。
6. **导入声明。** extern static 方法加导入特性声明环境模块。语法**以 Jazor 现有约定为准（O1），本仓库不另发明**。
7. **default export。** 一模块一个，类上指定方法，约定见 O7。
8. **模块图同构断言**（§10.4）。生成的 import 图与 C# 跨模块引用图同构，作为独立断言进 `tests/conformance/module-graph/`。
9. **TLA×循环分析的挂点。** cctor 默认同步；同步 cctor 下的循环依赖由函数提升与 live binding 处理。带 TLA 的模块进入循环会死锁，§7.7 要求发射前诊断。本计划建立模块初始化顺序分析所需的图；诊断与测试在[计划 10](10-async-delegates-generics.md)随 TLA 一起验收。
10. **共享代码。** 共享可达代码进共享 chunk；运行时 shim 独立为 `runtime.mjs`。

## 3. 验收

M2 原文：import 图生成、live 读、stsfld setter 降级三件事差分绿；图同构断言绿。

| 检查 | 通过条件 |
|---|---|
| 附录 B | `A.Bump()` 后 `B.Counter` 在 Node 与 CoreCLR 均为 1 |
| 同构 | 若干模块组合下 import 图与引用图的节点、边一一对应 |
| `.d.ts` | `b.d.ts` 只含 `export let Counter: number;`，不含 `__set_Counter` |

## 4. 第一步

编译附录 B 的两个类，用[计划 02](02-roots-reachability.md)打印模块图，与手写的 `a.js`、`b.js` 比对。

## 5. 风险与开放项

- **O1** 未关闭前，导入声明用例暂缺；**O6**、**O7** 未关闭前，属性与 default export 只做内部约定、不进 `.d.ts`。
- 风险表"TLA×循环死锁"：硬规则，见[计划 10](10-async-delegates-generics.md)。

## 6. 复现命令

待建立。
