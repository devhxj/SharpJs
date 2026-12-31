# SharpJs 版本日志

## 2026-12-31

### SharpJs 0.1.0

### 升级前请检查

- **构建环境**。使用 [.NET 11 SDK](global.json)。项目通过 `SharpJs.Sdk` 构建，应用代码引用 `SharpJs.Web`。两个包的版本均为 `0.1.0`，接入方式见 [SDK 指南](docs/SDK.md)。
- **对象传参**。要传给 JavaScript 普通对象，请标记 `[Shape]` 或实现 `IShapeObject`。普通 `record` 保留 C# 的相等性和复制规则。
- **大整数**。`long`、`ulong`、原生整数和 128 位整数统一使用 JS `number`。需要保留全部整数位时，请在 C# 端使用 `BigInteger` 或 `SharpJs.Web.BigInt`，在 JS 端使用 `bigint`。
- **导出名**。同名声明会得到稳定的唯一名称。请按新生成的 `.d.ts` 检查导入名和重载签名。原先用于报告重名的 `SJS0008` 已停用。

### 新增

- 无参 `[Chunk]` 可以按命名空间和源文件组织模块。需要固定路径时，仍可写 `[Chunk("features/greetings.js")]`。
- 可以用 `[Chunk(Import = "...")]` 调用外部 ES 模块，用 `[Wire("default")]` 选择默认导出。
- `dotnet publish` 会保留模块目录。打开 `SharpJsSourceMap` 后，可从生成的脚本定位到 C# 源码。

### 改进

- 字符串拼接可以直接生成 JS 表达式。插值中的 `null` 仍按空字符串处理。

### 修复

- 提前结束迭代或遇到异常时，迭代器会按原来的顺序释放资源。
