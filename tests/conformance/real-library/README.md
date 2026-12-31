# M13 真实第三方程序集验证

本目录提供独立于 `large-app` 源码移植的真实库对照工程，直接消费本地 NuGet 包
`ICSharpCode.Decompiler 11.3.0.10298`（`netstandard2.0`，对应本地 `../ILSpy` 提交
`fd0a28d0fd441f7b0cf4e586c81ec9579238ca4f`）和 `Fastenshtein 1.1.1`。算法实现来自未改写的第三方程序集 IL。

## 受测程序

- `RealLibrary/` 是薄 `net11.0` 包装工程，`[Chunk("real-library.js")]`
  的 `RealLibraryModule.Run()` 直接构造并调用 `ICSharpCode.Decompiler.Util` 的公开 API：
  - `Interval`：构造、`Contains`、`IsEmpty`、`InclusiveEnd`、`Intersect`、`Equals` 与相等运算符；
  - `LongInterval`：构造、`Inclusive`、`Contains`、`IsEmpty`、`InclusiveEnd`、`Intersect`、`Equals` 与相等运算符；
  - `BitSet` 覆盖 64、128 和 193 位的位操作、集合关系、索引器及跨字边界写回。
  - `NewLine` 检查换行符类型、长度、字符串恢复以及两个 out 参数的写回。
- `Fastenshtein` 覆盖 `Levenshtein` 构造器、长度、实例与静态距离计算以及 `AutoCompleteLevenshtein.Distance`。
- 包装层以 `BigInteger` 精确汇总。为保证主负载的 64 位结果可对照，位集合使用两个分区，每个字的每个分区最多保留连续 32 位。第三方 DLL 仍使用原有的 `ulong[]` 和操作方法。
- `PackedBits(size)` 另行保留原始未分区的位集合，覆盖 31、53、54、64、193 位。比较器独立计算完整位字和按 binary64 舍入的预期，分别核对 CoreCLR 与 Node 的返回值。

## 比较器

`RealLibraryCompare/` 是独立可执行比较器：

- 通过反射在 CoreCLR 上执行 `RealLibrary.RealLibraryModule.Run()`；
- 用 `SharpJsCompiler` 编译同一程序集，按程序集、声明类型和方法名检查可达性，按元数据令牌确认生成的方法体，验证两个包的关键类型已写入对应的 JS 模块。
- 检查第三方方法体的结构化标记、ILSpy 配置和 `ILFunction` 访问记录。固定 CoreCLR 结果为 `-5584335993553533312`。
- 检查两次编译的全部输出文件路径与 UTF-8 字节完全一致；
- 用 Acornima 解析全部 ES2022 输出并确认 `real-library.js` 导出 `Run`；
- 在进程内 `Microsoft.JavaScript.LibNode` 中连续执行两次，确认输出可重复；
- 比较 CoreCLR 与 Node 输出，并记录编译、执行耗时与分配；
- 支持 `--no-build`、`--rounds <n>`、`--out <dir>`、`--project <dir>` 和 `compare` 子命令。

## 本地命令

```sh
# 构建、对照并验证逐字节确定性（默认 5 轮热编译度量）
dotnet run --project tests/conformance/real-library/RealLibraryCompare -c Release -- run

# 仅运行已构建产物
dotnet run --project tests/conformance/real-library/RealLibraryCompare -c Release --no-build -- run --no-build

# 运行受测包装程序本身（CoreCLR）
dotnet run --project tests/conformance/real-library/RealLibrary -c Release

# 比较已捕获的两份输出
dotnet run --project tests/conformance/real-library/RealLibraryCompare -c Release --no-build -- \
  compare tests/conformance/real-library/out/coreclr.txt tests/conformance/real-library/out/sharpjs.txt
```

## 已知限制

- 两个工程均已注册到 `SharpJs.slnx`。2026-12-25 本地对照通过，详见 [M13 验收记录](../../../docs/M13-ILAST.md)；最新 M16 多引擎复验见 [M16 规则清单](../../../docs/M16-CONTRACTS.md) 与 [HANDOFF.md](../../../HANDOFF.md)。
- `LongSet` 依赖 `ImmutableArray` 和 LINQ 迭代器，仍在此验证范围外。
- 当前入口可达 46 个第三方方法和 7 个类型。完整反编译器与桌面 UI 未作为 JS 应用运行。
