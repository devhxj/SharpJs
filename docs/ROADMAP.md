# 接下来要验证什么

## 当前推进

优先处理会产生错误结果或让程序崩溃的问题。以下几项仍需用具体输入核对。

| 问题 | 验证方法 |
| --- | --- |
| 带格式的整数和枚举 | 比较 `ToString("X")`、插值和无格式调用，覆盖负数、无符号边界和同值枚举。 |
| Unicode 大小写和 JSON 转义 | 找到两端第一个不同的字符，再检查相邻字符和异常。 |
| `TrailingZeroCount` | 分开检查硬件指令和软件算法。测试空 Span、切片与原数组是否读到同一位置。 |
| 自定义 `IValueTaskSource` | 核对完成、失败、取消和重复消费时的令牌与回调顺序。 |

## 复现与验证命令

从仓库根目录运行。改动编译器时，对比普通构建和带源码映射的构建。

```sh
dotnet build SharpJs.slnx -c Release
dotnet test --solution SharpJs.slnx -c Release --no-build
dotnet run --project tests/differential/Differential -c Release --no-build -- run --no-build --out artifacts/plain/coreclr
dotnet run --project tests/differential/Differential -c Release --no-build -- run --no-build --source-map --out artifacts/maps/coreclr
```

[CI 工作流](../.github/workflows/ci.yml)列出完整输入和执行顺序。专项检查见 [IL 读取](../tests/conformance/il-reader/README.md)、[语言样本](../tests/conformance/language/README.md)、[大应用](../tests/conformance/large-app/README.md)和[第三方库](../tests/conformance/real-library/README.md)。
