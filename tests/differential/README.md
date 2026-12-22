# 二方差分运行器

**断言什么**　同一份 C# 语料在 CoreCLR（ECMA-335 权威参考）与 SharpJs（进程内 `Microsoft.JavaScript.LibNode 26.3.28` / Node.js `26.15.0` 执行 ESM，无需本机 `node`）两条腿上的返回值与输出逐条一致（GOAL §10.1）。

**状态**　7 套差分语料共 246 步全绿，并同步断言输出确定性、模块图同构与 `.d.ts` 一致性。两腿一致且断言全过时打印 `status=PASS` 并以退出码 `0` 结束，存在差异或错误时返回 `1`。

## 用例清单 `case.txt` 格式

每条语料放在 `tests/corpus/<name>/` 下，包含一个 `.csproj` 与一份 `case.txt`（由 `Differential/CaseFile.cs` 解析）。以 `#` 开头的行和空行忽略：

| 指令 | 说明 |
|---|---|
| `assembly: <Name.dll>` | 可选；指定要加载的程序集名，缺省为 `<目录名>.dll` |
| `module: <TypeName>` | 切换后续 `field` / `call` 步骤的目标模块类 |
| `field <FieldName>` | 读取当前模块的公开静态字段并记录其值 |
| `call <MethodName>(arg1, arg2)` | 调用当前模块的公开静态方法（无参可省略括号）并记录返回值 |

## 构建与运行

从仓库根目录运行：

```sh
dotnet build SharpJs.slnx -c Release

# 运行 tests/corpus/ 下全部带 case.txt 的用例（输出写入 tests/differential/out/coreclr/）
dotnet run --project tests/differential/Differential -c Release --no-build -- run --no-build

# 逐行比对两条腿的输出文件
dotnet run --project tests/differential/Differential -c Release --no-build -- compare <output-a> <output-b>
```
