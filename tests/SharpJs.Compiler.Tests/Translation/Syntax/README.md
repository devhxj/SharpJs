# C# 与 JavaScript 对照测试

本目录的 5947 个独立 `[Fact]` 都有完整入口 JS 和运行结果对照，包括下表的 343 个基础用例、[4930 个组合用例](COVERAGE.md) 和 [674 个专项用例](SourceCases/README.md)。

[SyntaxTest](SyntaxTest.cs) 的 `Check` 把成员放进静态类 `Probe`，`CheckProgram` 接收完整编译单元和入口类型名。Roslyn 按 C# 15、Release 编译一次。SharpJs 和 CoreCLR 读取同一份程序集。成功发射后，两项断言独立报告。

- 逐字比较入口模块，包括导入、辅助声明、函数和结尾换行。只统一换行符。
- 在 CoreCLR 与 LibNode 依次调用 `Run(int)`，区分同步返回、同步抛错、Promise 完成和拒绝，核对结果和异常类型。每个用例独立加载，同一用例的各次调用共享静态状态。测试还检查 Release 入口的 IL，拒绝只剩 `ldarg.0; ret` 的占位用例。

预期 JS 取自 SharpJs Release 产物，以 UTF-8 字面量固定在测试源码中。新增用例保留 JS 字面量的 `u8` 后缀，避免超出程序集用户字符串堆容量。检查翻译变更时先核对 C# 的语义和生成代码，再决定是否修改预期。运行测试不会回写预期。[统计范围](COVERAGE.md#统计范围)列出入口模块的大小、变量、导入和整数乘法变化，统计结果不替代行为验证和人工审阅。

## 基础用例索引

| 语法 | 用例数 |
| --- | ---: |
| [声明与作用域](DeclarationTests.cs) | 8 |
| [数值运算与溢出](NumericOperatorTests.cs) | 23 |
| [布尔表达式与短路](BooleanExpressionTests.cs) | 15 |
| [赋值与自增自减](AssignmentTests.cs) | 14 |
| [数值转换、装箱与自定义转换](ConversionTests.cs) | 15 |
| [分支与跳转](BranchTests.cs) | 8 |
| [循环与控制转移](LoopTests.cs) | 18 |
| [switch 语句与表达式](SwitchTests.cs) | 11 |
| [模式匹配](PatternTests.cs) | 13 |
| [可空值与条件访问](NullableTests.cs) | 15 |
| [字符串、插值与 UTF-8](StringExpressionTests.cs) | 13 |
| [元组与解构](TupleTests.cs) | 10 |
| [数组、索引与范围](ArrayTests.cs) | 14 |
| [集合表达式与初始化器](CollectionExpressionTests.cs) | 8 |
| [Span、切片与栈分配](SpanTests.cs) | 8 |
| [实参求值与重载](ArgumentTests.cs) | 10 |
| [引用参数、局部变量与返回值](ReferenceTests.cs) | 11 |
| [局部函数与递归](LocalFunctionTests.cs) | 9 |
| [Lambda、闭包与委托](LambdaTests.cs) | 13 |
| [构造与初始化](ObjectCreationTests.cs) | 10 |
| [属性、索引器与事件](MemberAccessTests.cs) | 8 |
| [结构体、记录与枚举](ValueTypeTests.cs) | 12 |
| [继承与接口分派](DispatchTests.cs) | 8 |
| [泛型与约束](GenericTests.cs) | 7 |
| [动态绑定](DynamicTests.cs) | 8 |
| [异常与过滤器](ExceptionTests.cs) | 12 |
| [资源释放与锁](ResourceTests.cs) | 6 |
| [异步方法与异步释放](AsyncTests.cs) | 13 |
| [同步与异步迭代器](IteratorTests.cs) | 7 |
| [LINQ 查询表达式](QueryExpressionTests.cs) | 8 |
| [跨语法组合](CompositionTests.cs) | 8 |
| 合计 | 343 |

## 专项回归

以下用例覆盖早期触发 `SJS0009` 的调用。[自定义查询](Combinations/QueryPatternTests.cs) 和 [标准 LINQ](SourceCases/StandardQueryTests.cs) 分别覆盖两种调用目标。

| 写法 | 涉及的调用 |
| --- | --- |
| `List<int> b = [..a, 3, ..a]`，源为列表或可枚举序列 | `List<int>(int)` 或 `AddRange` |
| `Span<int> s = stackalloc int[] { 1, 2, 3 }` 后切片填充 | `RuntimeHelpers.GetSpanDataFrom` |
| `where T : new()` 中的 `new T()` | `Activator.CreateInstance<T>()` |
| 查询表达式连续两个 `from` | `Enumerable.SelectMany` |
| 查询表达式的 `join … on … equals …` | `Enumerable.Join` |
| 带索引的投影、跳过元素、连接序列 | `Select` 的索引重载、`Skip`、`Concat` |
| 切片清零 | `Span<T>.Clear()` |
| 十进制数值的部分运算与转换 | `Decimal.op_Modulus`、`Decimal.ToInt32` |
| 新锁类型的 `lock` 语句 | `System.Threading.Lock.EnterScope()` |
| 表达式树中的条件、初始化器和嵌套委托 | `Expression<T>.Compile()`、`Compile(bool)` |

## 仅运行本目录

在仓库根目录执行以下命令。

```sh
dotnet test --project tests/SharpJs.Compiler.Tests/SharpJs.Compiler.Tests.csproj -c Release --filter-class 'SharpJs.Compiler.Tests.Translation.Syntax.*'
```
