# 计划 12 · 稀疏分配、提前退出与循环异常批次

**结论**　循环轮次与实际分配次数不再一一对应时，必须按实际分配事件推进和收缩固定槽，而不能在跳过轮次或异常中止时推进窗口。合成轨迹与 1000 轮核对表明，`SparseWindow` 与 `EarlyWindow` 在 `--pair` 模式下峰值均为 4 个对象（64 字节），`FaultWindow` 分配后抛错峰值为 5 个对象（80 字节）；而循环内 `catch` 长期保留旧已提交对象时（`RecoverWindow`），分析器保守拒绝固定槽调度以避免误删。

## 1. 轮次与分配事件分离的四个变体

从 [ResumeCases.Window](checks/GraphCases/ResumeCases.cs) 派生四个变体，分别测试跳过分配、提前返回、分配后未赋值即抛出与循环内捕获后继续运行。

| 样例 | 控制流与异常特征 | 正常清理入口（`Return`） | 异常清理入口（`Throw`） | 固定槽调度 |
|---|---|---|---|---|
| `SparseWindow` | 偶数轮跳过调用，仅读取旧 `previous` | 保留 `seed` 与 `#previous`，`#older` 为候选 | 无 | 2 槽，仅分配时 `Advance` |
| `EarlyWindow` | 到达 `stop` 轮时从调用者直接提前返回 | 保留 `seed` 与 `#previous`，`#older` 为候选 | 无 | 2 槽，两处出口均清理剩余槽 |
| `FaultWindow` | `FaultCycle` 在构造自环后、返回前抛错 | 保留 `seed` 与 `#previous`，`#older` 为候选 | `latest` 与 `#older` 均进入候选，`previous` 仍存活 | 2 槽，抛错时 `Abort` 不覆盖 `latest` |
| `RecoverWindow` | 循环内 `catch` 捕获异常并将旧 `previous` 存入静态字段 | `seed`、`#previous`、`#older` 均保留 | `latest` 为候选（`Recent`/`Pair`），`#older` 仍保留 | 拒绝固定槽（`Width = null`） |

- `SparseWindow` 与 `EarlyWindow` 在 `ModelCheck.cs` 中按 `0, 1, 2, 3, 10, 100, 1000` 轮及不同 `stop` 参数核对累加和与 `Ticks` 清理次数。
- `FaultWindow` 核对捕获后的返回值公式以及清理次数。`RecoverWindow` 核对失败轮次之后被跳过替换的 `previous` 未被新错误对象覆盖，且后续轮次仍可继续推进并正确设置静态字段 `Seen` 与 `Error`。

## 2. 按事件更新固定槽与错误调度反例

[空间检查](checks/GraphProbe/SpaceChecks.cs) 的 `WindowSlots` 区分两次事件更新接口：

1. **`Advance(fresh)`**：仅当实际分配成功到达提交点时调用，在双槽模式下将 `previous` 淘汰，把 `latest` 右移为 `previous` 并将新标识记入 `latest`。跳过分配的轮次不调用 `Advance`。
2. **`Abort(fresh)`**：当循环体分配了 `fresh` 并在返回前抛错进入 `FaultCycle` 清理入口时，调用者尚未完成 `previous = next` 的赋值。此时 `latest` 仍由调用者 `previous` 引用，不能用 `fresh` 覆盖；调度器将已过期的 `previous` 与刚失败的 `fresh` 合并释放（`[expired, fresh]`），并把 `previous` 槽清空为 `-1`。方法退出时再把剩余槽与异常对象一并释放。
3. **跨入口一致性门槛 `Width`**：仅当正常清理入口 `Return` 选中 `#older` 而不选中 `#previous`、且若存在异常清理入口 `Throw` 时其必须同时选中 `#latest` 与 `#older` 而不选中 `#previous`，以及正常出口释放全部剩余节点，才允许启用固定宽度窗口调度。`RecoverWindow` 因循环内恢复路径导致 `#older` 不可删，`Width` 返回 `null`。

`CheckBogusSchedules` 构造了三组负例以验证错配即报错：

- **跳过轮次误推进**：在 `SparseWindow` 第 2 轮（跳过分配）强行调用 `slots.Advance(-1)`，触发第 3 轮清理批次不一致报错；另外在直接轨迹上使用 [TraceVerifier](checks/TraceVerifier.cs) 验证，提前淘汰正在读取的 `1` 号对象会触发 `root` 违规异常。
- **抛错轮次误旋转**：在 `FaultWindow` 抛错轮次改用 `slots.Advance(id)` 而非 `slots.Abort(id)`，立即在第 2 轮清理入口因保留了未提交的新对象、漏删旧对象而与静态候选集合失配报错。

## 3. 1000 轮合成轨迹对照

统一将每个合成节点按 16 字节计算。结合原有 `Temporary`、`Window`、`Growth` 共计 6 个工作负载 × 6 种轮数 × 3 种分配模式 = **108 组合成记录**，其中 **36 组**适用固定槽且逐批与抽象候选完全吻合。下表为 `rounds = 1000` 时的采样结果（`SparseWindow`、`EarlyWindow` 与 `FaultWindow` 实际分别分配了 500 个循环节点，`FaultWindow` 另含 1 个异常对象）：

| 样例 | 模式 | 峰值对象数 | 峰值字节 | 检查点最大不可达字节 |
|---|---|---:|---:|---:|
| `SparseWindow` | 分配点合并、最近一次 | 501 | 8016 | 7984 |
| `SparseWindow` | 双实例（`Pair`） | 4 | 64 | 16 |
| `EarlyWindow` | 分配点合并、最近一次 | 501 | 8016 | 7984 |
| `EarlyWindow` | 双实例（`Pair`） | 4 | 64 | 16 |
| `FaultWindow` | 分配点合并 | 502 | 8032 | 8000 |
| `FaultWindow` | 最近一次（`Recent`） | 502 | 8032 | 7984 |
| `FaultWindow` | 双实例（`Pair`） | 5 | 80 | 16 |

## 4. Lean 4 定理扩展与复现

在 [Resume.lean](checks/Resume.lean) 新增 6 条构造性、无公理依赖的定理（文件内总计 **18** 条定理）：

| 定理 | 检查的性质 |
|---|---|
| `skipPreserves` | 连续任意有限次跳过动作保持窗口状态不变 |
| `sparseEquiv` | 去除所有 `skip` 事件后的压缩序列产生与原序列完全相同的窗口 |
| `stepBound` | 单步 `skip`、`commit` 或 `abort` 均保持窗口长度不超过固定宽度 |
| `scheduleBound` | 从空窗口出发，任意有限动作序列后的窗口长度仍以宽度为上界 |
| `bogusSkipEvicts` | 跳过轮次推进窗口会在下一轮读取前误删仍在根上的 `1` 号对象，违反 `Cut` |
| `abortCut` | 未到达根的抛错新实例与窗口外所有旧自环可合并构成合法 `Cut` |

上述 C# 行为对照、对象图回归与合成空间检查已在 .NET SDK `11.0.100` 上实测通过；新增 6 条 Lean 定理已完成源码编写及 `#print axioms` 声明，待在具备 Lean `4.8.0` 的主机上运行 [Verify.cs](checks/Verify.cs) 复验内核输出。

```sh
dotnet build plan/checks/SyntaxCases -c Release -warnaserror --no-restore
dotnet build plan/checks/GraphProbe -c Release -warnaserror --no-restore
dotnet run --project plan/checks/GraphProbe -c Release --no-build -- plan/checks/GraphCases/GraphCases.csproj --check
dotnet run --file plan/checks/ModelCheck.cs -c Release
dotnet run --file plan/checks/ModelCheck.cs -c Debug
```
