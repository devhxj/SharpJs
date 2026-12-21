# 计划 08 · 值类型拷贝、内部实例类型与属性导出

**状态**　未开始 · 里程碑 M4 · 前置：[计划 07](07-numeric-semantics.md)

**关键问题**　CIL 里值类型的每次加载都是副本，这条语义在 JS 上怎样保真；可达的内部引用类型怎样用 ES2022 干净发射。

## 1. 依据与范围

GOAL [§6.2 值类型拷贝](../GOAL.md)、[§5.5](../GOAL.md)内部实例类型与运行基线、§4.2 属性行、§6.8、O3、O6、§10.3。GOAL 明示这是"差分测试最易大面积红的一条"。

## 2. 要做的事

1. **显式 clone。** `ldloc`、`ldarg` 与传参对值类型是副本，加载点发射显式 clone。
2. **标量化。** 单字段 struct 摊平为标量，减少 clone 分配。
3. **托管指针限定。** `ldloca`、`ldarga` 只支持 MVP 限定的场景，其余诊断。
4. **struct fuzz 优先建。** 在实现之前先写 fuzz 用例集，覆盖嵌套 struct、含引用字段的 struct、按值传参后修改、循环变量捕获。
5. **内部实例类型。** 用 class fields、`#private`、static blocks 发射；内部类 cctor 发射为 `static {}`。发射 static blocks 时运行下限为 Chrome 94 / Firefox 93 / Safari 16.4，测试基线 Node 22+。
6. **属性导出。** getter/setter 为导出函数，命名按 O6；MVP 阶段方法优先。
7. **编组。** struct 的边界默认值（O3）在[计划 04](04-marshalling-and-dts.md)的表里确认后，这里实现边界 wrapper。

## 3. 验收

M4 原文：struct fuzz 绿；ES2022 class fields/static blocks 发射。

| 检查 | 通过条件 |
|---|---|
| 副本语义 | 按值传参后被调用方的修改对调用方不可见，与 CoreCLR 一致 |
| 引用字段 | struct 的引用字段副本仍指向同一对象，经副本修改对象对双方可见 |
| 发射 | 产物含 class fields 或 `static {}`，Node 22+ 可运行 |

## 4. 第一步

先写 fuzz 生成器与两条手写向量（按值传参、含引用字段的 struct），在 CoreCLR 上取参考输出。

## 5. 风险与开放项

- 风险表"struct 拷贝分配压力"：标量化，后期逃逸分析。
- **O3** struct 边界形态未定；**O6** 属性命名未定。

## 6. 复现命令

待建立。
