# M11 大规模真实应用验证

`LargeApp` 和 `Compare` 已加入 `SharpJs.slnx`，分别提供负载和独立的双端比较工具。

## 受测程序

`LargeApp/` 是可直接运行的 `net11.0` 控制台程序，核心负载来自本地 `../ILSpy` 的真实算法子系统，并以 MIT 许可保留来源与许可：

- `BitSet` 区间置位/清位、克隆、合并、交集、子集和位迭代，含 513 位步长 17 的稀疏输入和 1023 位步长 3 的密集输入。
- `Interval` / `LongInterval` 与 `LongSet` 的并、交、反、差、平移、溢出拆分和包含判断；
- `GraphTraversal` 的迭代 DFS / 逆后序；
- `ControlFlowGraph` / `Dominance` 的立即支配树、公共支配者、可达出口和支配前沿；
- `UnionFind` 路径压缩与按秩合并；
- 基于 ILSpy 集合回溯语义的 Repeat / Optional / Choice 序列匹配；
- 状态区间传播（switch 分支交集、剩余集合与反向分支）。

位集合的位字和区间端点需要保留低位。移植代码使用 `BigInteger`，在 64 位边界显式掩码并处理回绕。八组负载保留原有输入与预期，输出一条可逐字节比较的紧凑结果。普通 `long` 的精度边界另见[宽整数用例](../language/arithmetic/WideInteger.cs)。

## 比较工具

`Compare/` 是独立可执行比较器，不依赖 `tests/differential`：

- 通过反射在 CoreCLR 上执行 `LargeApp.App.Run()`；
- 用 `SharpJsCompiler` 编译同一份程序集，检查两次编译逐文件字节一致；
- 用 Acornima 解析全部 ES2022 输出并确认 `large-app.js` 导出 `Run`；
- 在进程内 `Microsoft.JavaScript.LibNode` 中执行生成模块；
- 比较两条腿的输出，并报告编译中位数/最小/最大耗时、编译线程分配、CoreCLR 与 Node 执行耗时和分配；
- 支持 `--rounds <n>`、`--out <dir>`、`--project <dir>` 和 `--no-build`。

`compare` 子命令可直接比较两份已捕获的输出文件。

## 本地命令

在仓库根目录选择下列命令运行。集中验证使用 `--rounds 3` 和独立输出目录。

```sh
# 编译并比较（默认 11 轮热编译度量，输出到 tests/conformance/large-app/out）
dotnet run --project tests/conformance/large-app/Compare -c Release -- run

# 仅构建后运行（不重复构建）
dotnet run --project tests/conformance/large-app/Compare -c Release --no-build -- run --no-build

# 运行受测程序本身（CoreCLR）
dotnet run --project tests/conformance/large-app/LargeApp -c Release

# 捕获两份输出并做独立比较
dotnet run --project tests/conformance/large-app/Compare -c Release --no-build -- \
  compare tests/conformance/large-app/out/coreclr.txt tests/conformance/large-app/out/sharpjs.txt
```

## 跨平台运行时

用各目标平台的 .NET 11 运行同一份 `LargeApp.dll`，对照比较器输出的 `coreclr.txt`。将 [measure-compiler.cs](../../../scripts/csharp/measure-compiler.cs) 发布为不含 apphost 的框架依赖程序，使用每个平台的运行时执行 `dotnet measure-compiler.dll 3 LargeApp.dll`。对照产物摘要、JS 字节数、线程分配和进程峰值。平台、选项和结果见 [M11 实测](../../../docs/M11-ILAST.md)；最新 M16 多引擎复验见 [M16 规则清单](../../../docs/M16-CONTRACTS.md) 与 [HANDOFF.md](../../../HANDOFF.md)。

## 已知限制

- 本工程是算法子系统级真实应用负载，不是完整 ILSpy 桌面应用；它不加载 WinForms、WPF 或 UI 程序集。
- 算法实现为适配 SharpJs 当前绑定集合，保留了 ILSpy 的算法步骤与边界语义，但不逐字复制其 AST 类型。
- 本目录未提交 `bin/`、`obj/` 或 `out/`；运行后由 `.gitignore` 忽略。
- 跨平台性能数据只能在同一运行时、同一输入、同一轮次下横向比较；QEMU 用户态耗时不能直接当作原生 arm64 性能。
