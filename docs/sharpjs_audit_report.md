# SharpJs 全量架构、实现与 GOAL 规范评审报告

> **评审范围**：`GOAL.md`、`src/SharpJs.Compiler`（Metadata / Dispatching / Reachability / Bindings / Ir / Emit / Modules / Artifacts）、`src/SharpJs.BCL`、`src/SharpJs.BCL.Generator`、`src/SharpJs.Web`、`src/SharpJs.WebIDL.Generator`、`src/SharpJs.Analyzer`、`src/SharpJs.Cli`、`build/SharpJs.targets`。\
> **方法说明**：基于当前工作树静态源码深审并跨阶段追踪（Verification → Binding → Decompiler → ILAst → Emit → BCL Runtime），所有问题均附具体文件、行号与可复现 C# 场景。

---

## 一、`GOAL.md` 规范与顶层架构的不优雅之处

SharpJs 最大的优点是“单一 CIL → ILAst → ESTree 管线”和极高的测试纪律；但从规范（[GOAL.md](file:///d:/repository/own/SharpJs/GOAL.md)）到架构实现，存在 **7 处结构性不优雅或前后矛盾的设计**：

### 1. 导出面过度束缚 + 50+ 常用 JS 全局名“导出黑名单”
- **位置**：[GOAL.md §4.1–§4.2](file:///d:/repository/own/SharpJs/GOAL.md#L84-L176)、[JsIdentifier.cs](file:///d:/repository/own/SharpJs/src/SharpJs.Compiler/Emit/JsIdentifier.cs#L31-L48)
- **问题**：
  1. SharpJs 不使用 `export { $Map as Map }` 别名导出，而是要求模块顶层声明名直接等于导出名；同时 `JsIdentifier.IsEmitterName` 把 `WebPlatform.Globals`（49 个）、`WhiteList.Globals`（5 个）、`NaN`/`Infinity`/`undefined`/`Boolean` 以及 `s\d+`/`l\d+` 全部列入保留名。
  2. 结果导致：**任何 `[Chunk]` 都无法导出名为 `Map`、`Set`、`Date`、`Error`、`Number`、`String`、`Object`、`Promise`、`Math`、`Symbol`、`Array`、`JSON`、`Intl`、`Proxy`、`Reflect`、`Boolean`、`s0`、`l1` 的 JS 符号**（写 `[Wire("Map")]` 直接报 `SJS0014`，不标则静默改成 `$Map`）。
  3. 叠加只允许静态类导出、属性强制拆成 `get_Prop`/`set_Prop`（O6）、禁止 `default export`（O7），使 SharpJs 产出的模块很难贴合主流 JS/TS 库接口规范。

### 2. `.d.ts` 保真度崩塌，与 `GOAL §2 #6` 和 `§4.3` 承诺不符
- **位置**：[GOAL.md §2 #6](file:///d:/repository/own/SharpJs/GOAL.md#L33)、[GOAL.md §4.3–§4.4](file:///d:/repository/own/SharpJs/GOAL.md#L180-L220)、[MarshallingTable.cs](file:///d:/repository/own/SharpJs/src/SharpJs.Compiler/Emit/MarshallingTable.cs#L81-L125)、[JsEmitter.Declarations.cs](file:///d:/repository/own/SharpJs/src/SharpJs.Compiler/Emit/Output/JsEmitter.Declarations.cs#L11-L48)
- **问题**：`MarshallingTable.For` 把**所有结构体、类、纯数据 `[Wire]` 记录、委托（直接违背 §4.3 的 `delegate → function`）、`[String]` 枚举（只发 `string` 而非字面量联合 `"a" | "b"`）、`List<T>`、`Dictionary<,>`、`decimal`、`DateTime`、`Guid` 以及全部 `SharpJs.Web` 宿主类型（`Promise`、`Date`、`HTMLElement`、`Array<T>`）**统一退化成 `unknown`。且泛型导出方法丢失原参数名与约束，只输出 `T0, T1`。对真实 TS 消费者来说，`.d.ts` 几乎不可用。

### 3. `SharpJs.Web` 与 `SharpJs.BCL` 的 MVID 硬锁死
- **位置**：[GOAL.md §4.1](file:///d:/repository/own/SharpJs/GOAL.md#L110-L115)、[WebProjection.cs](file:///d:/repository/own/SharpJs/src/SharpJs.Compiler/Metadata/WebProjection.cs#L20-L23)、[BindingScanner.Assemblies.cs](file:///d:/repository/own/SharpJs/src/SharpJs.Compiler/Bindings/BindingScanner.Assemblies.cs#L36-L50)
- **问题**：编译器将构建期 `SharpJs.Web.dll` 和 `SharpJs.BCL.dll` 的精确 MVID 写进编译产物。只要 `SharpJs.Web` 单独重编一次（甚至 Debug 应用配 Release 编译器），MVID 立即失效报 `SJS0009`。且 `AssemblySet` 按简单名去重，应用目录和工具目录各有一份 `SharpJs.Web.dll` 时极易互相遮蔽。更重要的是，这把所有外部框架宿主投影锁死在单一内置 DLL 中。

### 4. `record class` 远距离静默变身 + `struct` 跨 JS 边界不可用
- **位置**：[GOAL.md §4.1 / §4.3](file:///d:/repository/own/SharpJs/GOAL.md#L118-L120)、[RecordProjection.cs](file:///d:/repository/own/SharpJs/src/SharpJs.Compiler/Ir/Decompiler/RecordProjection.cs#L27-L33)
- **问题**：
  1. 纯数据 `record class` 导出给 JS 时原本是 `{ x: 1 }`；但只要整个编译闭包中**任意遥远角落**出现了一次对该记录（或其基类）调用 `Equals`/`ToString`/`GetType` 或读取了 `[Spread]` 属性，`Observe()` 会直接置 `shape.Root.Managed = true`，**零警告把整条继承链静默翻转成带混淆字段的 `$Asm_Record` 托管类**，导致外部 JS 调用方无声崩溃。
  2. `GOAL §4.3` 写着“普通结构体为 plain object”，但运行时对 `struct` 强依赖 `$clone` 和原型方法；外部 JS 传入 `{ X: 1 }` 给接收 `struct` 的 `[Chunk]` 函数，首次复制或方法调用即抛 `TypeError`。

### 5. 模块代数与初始化存在语义分裂、浅层检查与不可达特性
- **位置**：[GOAL.md §6.3, §7.3–§7.4](file:///d:/repository/own/SharpJs/GOAL.md#L302-L392)、[ModuleGraph.cs](file:///d:/repository/own/SharpJs/src/SharpJs.Compiler/Emit/Modules/ModuleGraph.cs#L131-L137)、[InlineTemplate.cs](file:///d:/repository/own/SharpJs/src/SharpJs.Compiler/Bindings/InlineTemplate.cs#L54)
- **问题**：
  1. **浅层 TDZ 检查（`SJS0012`）**：`CctorFieldReads` 只统计 `.cctor` 体内的直接 `ldsfld`，漏掉“`.cctor` 调用辅助方法间接读循环依赖 `export let`”以及顶层 `StaticDefaults`/`TypeInitializers`，导致运行时 `ReferenceError` 漏报。
  2. **纸面上的旗舰规则（`SJS0013` TLA-in-cycle）**：[GOAL §7.4](file:///d:/repository/own/SharpJs/GOAL.md#L386-L392) 将 TLA 环检测视为 CI 核心断言，但无论是 C# 特性还是 `SharpJs.Cli` 均**没有办法声明 TLA 模块**（`InlineTemplate` 也禁止 `[Snippet]` 含 `await`），该能力实际上仅存在于编程 API `Compile(..., topLevelAwaitModules)` 的测试参数里。
  3. **`.cctor` 行为分裂**：`[Chunk]` 类在模块加载时立即执行且异常**不包装**为 `TypeInitializationException`；内部类延迟触发且包装异常。

### 6. D6 白名单治理正在演变为“13 标志协议 + 逆向解析模板”的耦合泥潭
- **位置**：[GOAL.md §8](file:///d:/repository/own/SharpJs/GOAL.md#L394-L445)、[BindingDeclarationReader.cs](file:///d:/repository/own/SharpJs/src/SharpJs.BCL.Generator/BindingDeclarationReader.cs#L256-L425)、[IrBuilder.Bindings.cs](file:///d:/repository/own/SharpJs/src/SharpJs.Compiler/Ir/Verification/IrBuilder.Bindings.cs#L166-L247)、[WhitelistOptimization.cs](file:///d:/repository/own/SharpJs/src/SharpJs.Compiler/Ir/ILAst/Transforms/WhitelistOptimization.cs#L90-L147)、[InlineTemplate.cs](file:///d:/repository/own/SharpJs/src/SharpJs.Compiler/Bindings/InlineTemplate.cs#L111-L162)
- **问题**：
  1. 内部 `JazorAttribute` 已膨胀出 13+ 个互斥/联动标志，生成器用 170 行校验矩阵维持一致性，`IrBuilder.Bindings` 再镜像一份消费逻辑——新增一种 BCL 协议往往要同步改 5 个阶段。
  2. 更讽刺的是，生成索引中目前只有 **12 条** `Optimize` 候选，却在 `InlineTemplate.cs` 和 `WhitelistOptimization.cs` 中硬编码了 `MatchesIntegerSelection`、`IsNumberNaN`、`MatchesInfinity` 等 **8 个 AST 形态逆向匹配器**去逐个验证这些“声明式模板”——名义上是数据驱动，实质上仍是按具体 API 硬编码。

### 7. `Array<T>` 与 `T[]` 的零成本强转破坏了 `GOAL §4.3` 自身不变量
- **位置**：[GOAL.md §4.3](file:///d:/repository/own/SharpJs/GOAL.md#L194-L195)、[Array.cs](file:///d:/repository/own/SharpJs/src/SharpJs.Web/internal/Array.cs#L67-L85)
- **问题**：`GOAL §4.3` 约定基元数组（除 `bool[]`）为 `TypedArray`、引用数组为带协变标签的 `Array`，但 `SharpJs.Web.Array<T>` 提供 `[Snippet("__arg1")]` 零开销双向隐式转换：`int[]` 隐式转 `Array<int>` 后实际是 `Int32Array`，调用 `.Push()`/`.Pop()`/`.Splice()` 直接抛 `TypeError`；`new Array<string>()` 转 `string[]` 后缺失 `$isRefArray` 与元素类型元数据，绕过协变检查并令 `Array.Copy` 抛错。

---

## 二、P0 级隐蔽缺陷（测试未暴露的静默错译、崩溃与死等）

下面每一项均已从源码逐行核实，并按**共同根因**归类。

### 簇 A：标量内部表示不变量系统性失守（`uint` / `ulong` / `char` / `bool` / `undefined`）

SharpJs 内部 CIL 约定：`int32`/`uint32` 用有符号 32 位 JS `number`（`uint.MaxValue == -1`），`int64`/`uint64` 用有符号 `BigInt`（`ulong.MaxValue == -1n`），`char` 用 UTF-16 `number`（`65`），`bool` 在栈上用 `0/1` 而在字段/边界用 `true/false`。这套双轨表示在多处边界**失守**：

1. **导出 `[Chunk]` 方法返回 `char`/`uint`/`ulong` 被 C# 内部调用时缺少入站解包**
   - **位置**：[MarshallingTable.cs](file:///d:/repository/own/SharpJs/src/SharpJs.Compiler/Emit/MarshallingTable.cs#L105-L112)、[JsEmitter.Calls.cs](file:///d:/repository/own/SharpJs/src/SharpJs.Compiler/Emit/Expressions/JsEmitter.Calls.cs#L29-L35)、[JsEmitter.Conversions.cs](file:///d:/repository/own/SharpJs/src/SharpJs.Compiler/Emit/Expressions/JsEmitter.Conversions.cs#L66-L75)
   - **根因**：出口函数把返回值转成了 `"A"` / `4294967295` / `18446744073709551615n`，但 `RenderCall` 仅检查 `web?.Result is { ProjectsEnum: true }`，漏掉 `char`/`uint`/`ulong` 入站归一化。
   - **复现**：
     ```csharp
     [Chunk("app.js")]
     public static class App
     {
         public static char GetA() => 'A';
         public static int Next() => GetA() + 1;          // CoreCLR: 66 | SharpJs: ("A" + 1) | 0 == 0
         public static bool IsA() => GetA() == 'A';       // CoreCLR: true | SharpJs: false
         public static ulong MaxU64() => ulong.MaxValue;
         public static long Shift() => ((long)MaxU64()) >> 1; // CoreCLR: -1L | SharpJs: long.MaxValue
     }
     ```
2. **`uint[]` / `ulong[]` / `Span<uint>` / `Span<ulong>` / `uint[,]` / `*(uint*)p` 泄漏无符号值进有符号槽**
   - **位置**：[PrimitiveStorage.cs](file:///d:/repository/own/SharpJs/src/SharpJs.Compiler/Ir/Verification/PrimitiveStorage.cs#L32)、[StructuredExpressionLowerer.Semantics.cs](file:///d:/repository/own/SharpJs/src/SharpJs.Compiler/Emit/Expressions/StructuredExpressionLowerer.Semantics.cs#L83-L96)（`"u4"` 落入 `_ => raw`！）、[IrBuilder.Elements.cs](file:///d:/repository/own/SharpJs/src/SharpJs.Compiler/Ir/Verification/IrBuilder.Elements.cs#L64-L67)（泛型 `ldelem` 未解包 `EnumStorage`）、[ArrayModule.Elements.cs](file:///d:/repository/own/SharpJs/src/SharpJs.BCL/module/ArrayModule.Elements.cs#L115-L123)、[ArrayModule.Rectangular.cs](file:///d:/repository/own/SharpJs/src/SharpJs.BCL/module/ArrayModule.Rectangular.cs#L54-L56)、[MemoryModule.cs](file:///d:/repository/own/SharpJs/src/SharpJs.BCL/module/MemoryModule.cs#L240-L241)
   - **复现**：
     ```csharp
     uint[] a = { uint.MaxValue };
     // Interlocked.CompareExchange 静默失败：Object.is(4294967295, -1) === false
     Interlocked.CompareExchange(ref a[0], 0u, uint.MaxValue); // CoreCLR: a[0] == 0 | SharpJs: 仍为 uint.MaxValue
     // 相等比较与字典查找全错：
     bool eq = a[0].Equals(uint.MaxValue); // CoreCLR: true | SharpJs: false (4294967295 === -1)
     var d = new Dictionary<uint, int> { [uint.MaxValue] = 42 };
     int v = d[((Span<uint>)a)[0]];        // CoreCLR: 42 | SharpJs: KeyNotFoundException
     ```
3. **`Dictionary<bool, V>` / `HashSet<bool>` / `Distinct<bool>` 把 `true` 与 `1` 分裂到两个桶**
   - **位置**：[KeyCollectionModule.cs](file:///d:/repository/own/SharpJs/src/SharpJs.BCL/module/KeyCollectionModule.cs#L235-L247)
   - **根因**：`KeySlot` 把原始 `normalized` 直接作为 JS `Map` 键，而 `SameValueZero(true, 1)` 为 `false`（字段读出 `true`，字面量 `ldc.i4.1` 传入 `1`）。
   - **复现**：`var d = new Dictionary<bool, int>(); d.Add(new Box().Flag, 10); d[true] = 20; return d.Count;` → CoreCLR: `1` | SharpJs: `2`。
4. **`ILAstNullable.VisitNullableRewrap` 泄漏 `undefined` 且丢弃 `bool?` 归一化**
   - **位置**：[ILAstNullable.cs](file:///d:/repository/own/SharpJs/src/SharpJs.Compiler/Ir/Decompiler/ILAstNullable.cs#L43-L55)、[NullableModule.cs](file:///d:/repository/own/SharpJs/src/SharpJs.BCL/module/NullableModule.cs#L25-L39)
   - **复现**：
     ```csharp
     public class Node { public string? Name; public bool GetFlag() => true; }
     // a=null, b=null -> a?.Name ?? b?.Name 求值为 JS undefined（Parent 是 NullCoalescing 但它是右侧 FallbackInst！）
     bool r1 = EqualityComparer<string>.Default.Equals(a?.Name ?? b?.Name, null); // CoreCLR: true | SharpJs: false
     // c=new Node() -> c?.GetFlag() 产生 1 而非 true，NullableCompare(1, true) 判定不等
     bool r2 = Nullable.Equals(c?.GetFlag(), true); // CoreCLR: true | SharpJs: false
     ```
5. **`flag ? 1 : 0` 被 ILSpy 简化后向 `int` 局部/装箱/格式化泄漏 JS `boolean`**
   - **位置**：[ILAstStatements.cs](file:///d:/repository/own/SharpJs/src/SharpJs.Compiler/Ir/Decompiler/ILAstStatements.cs#L62-L75,L220-L230)（仅在 `Return` 里补了归一化，漏掉 `StLoc`/装箱/参数）
   - **复现**：`int n = list.Contains(1) ? 1 : 0; return n.ToString();` → CoreCLR: `"1"` | SharpJs: `"true"`；`((object)(list.Contains(1) ? 1 : 0)).Equals(1)` → `false`。
6. **`ILAstHostArguments` 与 `RuntimeModule.HostValue` 向宿主传出负的 `uint`/`ulong`**
   - **位置**：[ILAstHostArguments.cs](file:///d:/repository/own/SharpJs/src/SharpJs.Compiler/Ir/Decompiler/ILAstHostArguments.cs#L31-L37)、[RuntimeModule.cs](file:///d:/repository/own/SharpJs/src/SharpJs.BCL/module/RuntimeModule.cs#L48-L56)
   - **复现**：`Console.Log(uint.MaxValue)` 传入 `-1`；`Console.Log(ulong.MaxValue)` 传入 `-1n`；且 `HostValue` 是浅解包，嵌套在记录/数组中的装箱基元会向 `JSON.Stringify`、`Reflect.Apply` 等泄漏 `{ $type, value }`。

---

### 簇 B：虚派发、协变重写、多跳 DIM 与闭合类型/字段身份缺陷

7. **`MethodDispatch.SlotName` 导致不同返回类型的 `new` 隐藏、`new virtual` 上协变重写、`new ToString()` 全部覆盖基槽**
   - **位置**：[MethodDispatch.cs](file:///d:/repository/own/SharpJs/src/SharpJs.Compiler/Dispatching/MethodDispatch.cs#L110-L132)、[TypePlan.cs](file:///d:/repository/own/SharpJs/src/SharpJs.Compiler/Emit/TypePlan.cs#L78-L92)
   - **根因**：`MangledMethodName` 不含返回类型（`"Value__"`），而 `SlotName` 用含返回类型的 `Naming.MethodSignatureText` 在基类查找；不匹配时直接赋予无后缀的 `"Value__"` 覆盖基类原型。并且 `Hierarchy(..., includeFramework: false)` 不检查 `System.Object`，令非重写的 `public new string ToString()` 占掉 `"ToString__"` 劫持 `((object)foo).ToString()`。
   - **复现**：
     ```csharp
     public class Base { public virtual int Value() => 1; }
     public class Derived : Base { public new string Value() => "two"; }
     // ((Base)new Derived()).Value() -> CoreCLR: 1 | SharpJs: "two"

     public class Foo { public new string ToString() => "hidden"; }
     // ((object)new Foo()).ToString() -> CoreCLR: "Foo" | SharpJs: "hidden"
     ```
8. **协变重写再被普通重写（`C : B : A`）时 `FindVirtual` 静默跳过 `C`**
   - **位置**：[MethodDispatch.cs](file:///d:/repository/own/SharpJs/src/SharpJs.Compiler/Dispatching/MethodDispatch.cs#L286-L306)
   - **复现**：`A.Create() : Animal` ← `B.Create() : override Dog`（有 `MethodImpl`）← `C.Create() : override Dog`（无 `MethodImpl`）。通过 `A` 调用时 `FindVirtual` 在 `B` 命中 `ExplicitBody` 直接返回 `B.Create`，`C.Create` 既不入 RTA 也不被分派。
9. **多跳默认接口方法（DIM）误报二义性**
   - **位置**：[MethodDispatch.cs](file:///d:/repository/own/SharpJs/src/SharpJs.Compiler/Dispatching/MethodDispatch.cs#L218-L235,L317-L323)、[MethodDispatch.Static.cs](file:///d:/repository/own/SharpJs/src/SharpJs.Compiler/Dispatching/MethodDispatch.Static.cs#L20-L36)
   - **根因**：`Declares` 只检查接口的**直接** `InterfaceImpl`，遇到 4 层链 `IA ← IB(DIM) ← IC ← ID(DIM)` 时判双方均不特化对方，`SelectDefault` 返回 `null`（实例与 `static virtual` 均受影响）。
10. **`constrained.` 两条可达性断链：`Nullable<MyStruct>.ToString()` 丢失重写、结构体受约束 DIM 运行时 `TypeError`**
    - **位置**：[ReachabilityAnalyzer.Dispatch.cs](file:///d:/repository/own/SharpJs/src/SharpJs.Compiler/Reachability/ReachabilityAnalyzer.Dispatch.cs#L96-L111)、[IrBuilder.Calls.cs](file:///d:/repository/own/SharpJs/src/SharpJs.Compiler/Ir/Verification/IrBuilder.Calls.cs#L322-L343)
    - **复现**：`((MyVal?)new MyVal { X = 5 }).ToString()`（未解包 `Nullable` 入队 `MyVal.ToString`）；`Invoke<S>(new S()) where T : IDim => x.M()`（装箱后调用缺失的 `$i...IDim$M__` 槽抛 `TypeError`）。
11. **`DefaultValuePlan.Resolve` 排除了经 `FrameworkBodies` 编译的框架结构体（如 `default(TimeSpan)`）**
    - **位置**：[DefaultValuePlan.cs](file:///d:/repository/own/SharpJs/src/SharpJs.Compiler/Bindings/DefaultValuePlan.cs#L48-L51)（`&& !FrameworkAssembly.IsFramework(assembly)`）
    - **复现**：`TimeSpan ts = default; return ts.Ticks;` 或 `new TimeSpan[1][0].Ticks` → 运行时访问 `null._ticks` 抛 `TypeError`。
12. **实例字段命名两大硬伤：`constructor` 字段 JS 语法报错 + 基类/派生类同名私有字段互相覆盖**
    - **位置**：[TypePlan.cs](file:///d:/repository/own/SharpJs/src/SharpJs.Compiler/Emit/TypePlan.cs#L128-L129)、[JsIdentifier.cs](file:///d:/repository/own/SharpJs/src/SharpJs.Compiler/Emit/JsIdentifier.cs#L9-L20)
    - **复现**：
      ```csharp
      class Node { public int constructor; } // 发射 `constructor = 0;` -> ES2022 解析期 SyntaxError!
      class Base { private int x = 10; public int GetBase() => x; }
      class Derived : Base { private int x = 20; }
      // new Derived().GetBase() -> CoreCLR: 10 | SharpJs: 20（共用同一个 this.x）
      ```
13. **闭合泛型槽碰撞（`Box<T>.M(T)` vs `M(int)`）与跨程序集 `Instantiation.Key` 混淆**
    - **位置**：[TypePlan.cs](file:///d:/repository/own/SharpJs/src/SharpJs.Compiler/Emit/TypePlan.cs#L67-L92)、[TypeInfo.cs](file:///d:/repository/own/SharpJs/src/SharpJs.Compiler/Metadata/TypeInfo.cs#L86-L120)
    - **根因**：`Box<int>` 上 `M(T)` 与 `M(int)` 均生成 `M__int32` 互相覆盖原型；`Instantiation.BuildKey()` 和 `InternalTypeJsName` 只用 `a.Display` 不含程序集身份，跨程序集同名类型 `Box<AsmA.Widget>` 与 `Box<AsmB.Widget>` 碰撞为同一个类。

---

### 簇 C：验证层 / ILAst / 发射层静默错译与编译崩溃

14. **`StackTypeOf` 代替 `StorageStack`：记录/`Nullable`/`calli` 返回枚举时 `>` 错发成 `===`，`enum : long` 强转抛 `TypeError`**
    - **位置**：[IrBuilder.Web.cs](file:///d:/repository/own/SharpJs/src/SharpJs.Compiler/Ir/Verification/IrBuilder.Web.cs#L74-L75)、[IrBuilder.Nullable.cs](file:///d:/repository/own/SharpJs/src/SharpJs.Compiler/Ir/Verification/IrBuilder.Nullable.cs#L93-L96)、[IrBuilder.Memory.cs](file:///d:/repository/own/SharpJs/src/SharpJs.Compiler/Ir/Verification/IrBuilder.Memory.cs#L87-L89)、[JsEmitter.Numeric.cs](file:///d:/repository/own/SharpJs/src/SharpJs.Compiler/Emit/Expressions/JsEmitter.Numeric.cs#L70-L73,L103-L105)
    - **根因**：`StackTypeOf` 对所有枚举和结构体返回 `StackType.Object`，导致 `RenderComparison` 落入 `_ => ===`，`RenderConv` 对 `BigInt` 发射 `expr | 0`。
    - **复现**：
      ```csharp
      public enum Small { A = 1, B = 2 }
      public enum Big : long { A = 1, B = 2 }
      public record Holder(Small E);
      public record BigHolder(Big E);
      bool b1 = new Holder(Small.A).E > Small.A;    // CoreCLR: false | SharpJs: true (1 === 1)
      bool b2 = ((Small?)Small.A).Value > Small.A;  // CoreCLR: false | SharpJs: true
      int n1 = (int)new BigHolder(Big.A).E;         // SharpJs: TypeError (1n | 0)
      ```
15. **空条件运算符 `?.` 对非虚方法做虚派发且丢弃结构体值复制**
    - **位置**：[StructuredExpressionLowerer.Calls.cs](file:///d:/repository/own/SharpJs/src/SharpJs.Compiler/Emit/Expressions/StructuredExpressionLowerer.Calls.cs#L31-L51)（`TranslateOptionalAccess`）
    - **复现**：`Base? b = new Derived(); b?.NonVirtualGet()` 错调 `Derived`；`Box? snap = holder?.Value; holder.Value.X = 99;` 改穿 `snap`。
16. **`IEquatable<string>.Equals` 跳过接收者判空，静默返回布尔值而非抛 `NullReferenceException`**
    - **位置**：[IrBuilder.Language.cs](file:///d:/repository/own/SharpJs/src/SharpJs.Compiler/Ir/Verification/IrBuilder.Language.cs#L73-L88)
    - **复现**：`Eq<string>(null!, null!)`（`where T : IEquatable<T> => a.Equals(b)`）→ CoreCLR: 抛 NRE | SharpJs: 返回 `true`。
17. **`RecordProjection` 两大漏洞：完全跳过 `static R()` `.cctor` + 破坏所有无参 `SharpJs.Web` 记录**
    - **位置**：[RecordProjection.cs](file:///d:/repository/own/SharpJs/src/SharpJs.Compiler/Ir/Decompiler/RecordProjection.cs#L46-L135)
    - **复现**：
      - `record R(int A) { static R() { Hits++; } }; new R(1);` → `Hits == 0`（`.cctor` 从未执行）。
      - `Object.DefineProperty(o, "x", new PropertyDescriptorRef { Value = 42, Writable = true })`、`new Error("boom", new ErrorOptions { Cause = e })` 以及全部 WebIDL `*Literal` 回调记录因 `if (platform || entry.Spread ...)` 在 `remaining.Values` 被全部打回 `Managed()`，丢失 `[Wire]` 键。
18. **`RecoveredBody` 原生 `async` 丢失 `byte++` 截断 + 同步迭代器遇 `try/catch` 编译崩溃**
    - **位置**：[RecoveredBody.cs](file:///d:/repository/own/SharpJs/src/SharpJs.Compiler/Ir/Decompiler/RecoveredBody.cs#L44-L45,L142-L158)、[RecoveredIterator.cs](file:///d:/repository/own/SharpJs/src/SharpJs.Compiler/Ir/Decompiler/RecoveredIterator.cs#L42-L62)
    - **复现**：导出 `async Task<int>` 中 `byte b = 255; b++; await Task.Yield(); return b;` → 返回 **`256`** 而非 `0`；同步 `IEnumerable<int>` 含 `try { ... } catch { ... } yield return v;` 直接 `TranslationFailure` 编译失败。
19. **`ILAstSwitch.MatchSection` 截断 `uint > int.MaxValue` 范围分支**
    - **位置**：[ILAstSwitch.cs](file:///d:/repository/own/SharpJs/src/SharpJs.Compiler/Ir/Decompiler/ILAstSwitch.cs#L113-L126)
    - **复现**：`x switch { >= 0x7FFF_FFF0u and <= 0x8000_0010u => 1, _ => 0 }` 在 `x = 0x8000_0005u` 时返回 `0`（CoreCLR 返回 `1`）。
20. **导出 `[String]` 枚举委托快捷路径绕过转换 + `uint`/`ulong` 文本枚举查找失败**
    - **位置**：[JsEmitter.Calls.cs](file:///d:/repository/own/SharpJs/src/SharpJs.Compiler/Emit/Expressions/JsEmitter.Calls.cs#L147-L151)、[JsEmitter.Enums.cs](file:///d:/repository/own/SharpJs/src/SharpJs.Compiler/Emit/Expressions/JsEmitter.Enums.cs#L57-L90)
    - **复现**：`Func<Color> f = App.GetBlue; f() == Color.Blue` 返回 `false`（委托收到 `"blue"` 而非 `1`）；`[String] enum HighU32 : uint { Top = 0x80000000u }` 动态出站查表得到 `undefined`。
21. **泛型非托管指针 `*(T*)p` 崩溃 + 表达式树/`__makeref`/`dynamic` 使用未闭合 `IType.FullName`**
    - **位置**：[IrBuilder.Elements.cs](file:///d:/repository/own/SharpJs/src/SharpJs.Compiler/Ir/Verification/IrBuilder.Elements.cs#L40-L55)（`LowerLoadObject`/`LowerStoreObject` 未判断 `StackType.NativeInt`）、[ILAstMemory.cs](file:///d:/repository/own/SharpJs/src/SharpJs.Compiler/Ir/Decompiler/ILAstMemory.cs#L96-L97)、[ILAstDynamic.cs](file:///d:/repository/own/SharpJs/src/SharpJs.Compiler/Ir/Decompiler/ILAstDynamic.cs#L42-L48)、[ILAstExpressionTrees.cs](file:///d:/repository/own/SharpJs/src/SharpJs.Compiler/Ir/Decompiler/ILAstExpressionTrees.cs#L15-L24)
    - **复现**：`T ReadPtr<T>(T* p) => *p` 抛 `p.get is not a function`；`Expression<Func<object?, int?>> e = o => (int?)o; e.Compile()(null)` 抛 `NullReferenceException`；`ConvertDynamic<int>(42)` 传入类型标签 `"T"`。

---

### 簇 D：BCL 运行时与 `SharpJs.Web` 宿主声明真实缺陷

22. **`Task<Task<T>>` Promise thenable 采纳导致永久挂起或未处理拒绝**
    - **位置**：[TaskModule.cs](file:///d:/repository/own/SharpJs/src/SharpJs.BCL/module/TaskModule.cs#L50-L59)（对比 `TaskModule.Iteration.cs:85-95` 的 `ResolveWinner` 已专门规避此问题）
    - **复现**：`async Task<Task<int>> Outer() { await Task.Yield(); return new TaskCompletionSource<int>().Task; } await Outer();` → CoreCLR 立即返回内部任务，SharpJs 永久挂起。
23. **`Stack<T>` 按 FIFO 枚举且 `Stack<T>`/`Queue<T>` 被误判为 `System.Array` / `IList`**
    - **位置**：[StackT1Module.cs](file:///d:/repository/own/SharpJs/src/SharpJs.BCL/module/StackT1Module.cs#L1-L65)、[QueueT1Module.cs](file:///d:/repository/own/SharpJs/src/SharpJs.BCL/module/QueueT1Module.cs)、[CollectionModule.cs](file:///d:/repository/own/SharpJs/src/SharpJs.BCL/module/CollectionModule.cs#L66)
    - **复现**：`s.Push(1); s.Push(2); s.Push(3); s.First()` → CoreCLR: `3` | SharpJs: `1`；`(object)s is Array` → `true`；`(object)s is Stack<int>` → `false`。
24. **`SharpJs.Web` 多处原生声明缺陷（现有测试漏检）**
    - **`DataView.Buffer`/`ByteLength`/`ByteOffset` 漏写 `extern`**（[ArrayBuffer.cs](file:///d:/repository/own/SharpJs/src/SharpJs.Web/internal/ArrayBuffer.cs#L235-L246)）：编译成读取空字段的托管 getter，返回 `0`/`undefined`（`WebProjectionTests` 跳过 `RVA != 0` 掩盖了它）。
    - **`PromiseExtensions.GetAwaiter` 缺失 `IPromise` / `IPromise<T>`**（[PromiseExtensions.cs](file:///d:/repository/own/SharpJs/src/SharpJs.Web/PromiseExtensions.cs#L14-L18)）：`await Global.Import<T>("./m.js")` 和 `await Promise.All(...)` 在 C# 中**无法编译**；`AsyncIterator<T>` 的 `MoveNextAsync`/`DisposeAsync` 返回未打 `$status` 标签的裸 Promise。
    - **`Intl.CollatorOptions` 缺 `= null` 默认值**（[Intl.cs](file:///d:/repository/own/SharpJs/src/SharpJs.Web/internal/Intl.cs#L268-L275)）：传入 `null` 抛 `RangeError`；**`Intl.ListFormat.Format(params string[])` 漏 `[Pack]`**（[Intl.cs](file:///d:/repository/own/SharpJs/src/SharpJs.Web/internal/Intl.cs#L1861,L1875)）：把 `"apple"` 拆成单字符 `"a, p, p, l, and e"`。
    - **15+ 单选项重载缺前导 `void 0`**（`Error.cs`、`Number.cs`、`Date.cs`、`Array.cs`、`String.cs`）：`new Error(new ErrorOptions { ... })` 把 options 当 `message`，`num.ToLocaleString(opts)` 把 options 当 `locales`。
    - **WebIDL `Unions.cs` 对 `TypedArray` 数组分支全挂**（[PreviewBindingEmitter.Unions.cs](file:///d:/repository/own/SharpJs/src/SharpJs.WebIDL.Generator/PreviewBindingEmitter.Unions.cs#L112-L128)）：对 `double[]`/`uint[]` 发射 `Array.isArray(__arg1)`（对 `Float64Array`/`Uint32Array` 恒为 `false`），同时字典分支守卫 `!Array.isArray` 误匹配 `Uint8Array`/`ArrayBuffer`。
    - **`Proxy<T>` 不可用**（[Proxy.cs](file:///d:/repository/own/SharpJs/src/SharpJs.Web/internal/Proxy.cs#L76-L193)）：`ProxyMutationHandler` 不是 `record` 且属性非 `extern`，`ProxyHandler` 子类方法名混淆后 JS 找不到任何 trap。

---

## 三、P1 级缺陷：分析器分裂、数值/格式/集合缺陷与工程工具链 Bug

### 1. `SharpJs.Analyzer` 与 `SharpJs.Compiler` 多处直接矛盾
- **`ValueTask<T>.Result` 直接冲突**：[FrameworkWhiteList.cs](file:///d:/repository/own/SharpJs/src/SharpJs.Analyzer/FrameworkWhiteList.cs#L60-L66) 硬编码拒绝 `ValueTask<T>.get_Result`（报 `SJS0009` Error），而 [TaskModule.cs](file:///d:/repository/own/SharpJs/src/SharpJs.BCL/module/TaskModule.cs#L105) 明确实现了它并有差分用例 `ValueTaskStates.cs`。
- **属性 `[Wire("default")]` 冲突**：[ModuleDeclaration.cs](file:///d:/repository/own/SharpJs/src/SharpJs.Compiler/Metadata/ModuleDeclaration.cs#L25-L33) 把原始属性别名也放进校验表令编译器报 `SJS0014`，即使最终只导出合法的 `get_default`；分析器却放行。
- **私有成员冲突与非 `[Chunk]` 辅助类盲区**：分析器不检私有静态成员 `[Wire]` 冲突（编译器报 `SJS0008`）；`IsInsideChunkClass` 仅按语法父节点判断，漏检独立辅助类内的 `Task.Wait()`/`[JSImport]`；遗漏 `in`/`ref readonly`/`ref return` 取址及 `[Realm]` 基类继承检查。

### 2. 运行时数值、格式、类型系统与内存高发问题
- **`DefaultInterpolatedStringHandlerModule` 用 `typeof` 盲目格式化**（[DefaultInterpolatedStringHandlerModule.cs](file:///d:/repository/own/SharpJs/src/SharpJs.BCL/module/DefaultInterpolatedStringHandlerModule.cs#L48-L136)）：`$"{'A',3}"` 输出 `" 65"`、`$"{uint.MaxValue}"` 输出 `"-1"`、`$"{DayOfWeek.Monday}"` 输出 `"1"`、`$"{42L:X4}"` 忽略格式、`$"{(1, 2)}"` 输出 `"[object Object]"`、`$"{1e21:F2}"` 输出 `"1e+21"`。
- **`Task.WhenAll<T>` 与 `String.Split` 返回无标签裸数组**（[TaskModule.cs](file:///d:/repository/own/SharpJs/src/SharpJs.BCL/module/TaskModule.cs#L360-L380)、[StringModule.Split.cs](file:///d:/repository/own/SharpJs/src/SharpJs.BCL/module/StringModule.Split.cs#L73)）：`(object)res is int[]` 为 `false`，传给 `Array.Copy` 抛 `ArrayTypeMismatchException`。
- **框架数组协变检查与装箱类型测试缺失**：[IrBuilder.TypeSystem.cs](file:///d:/repository/own/SharpJs/src/SharpJs.Compiler/Ir/Verification/IrBuilder.TypeSystem.cs#L32) 跳过框架类型，令 `new InvalidOperationException[1] is Exception[]` 返回 `false`；[RuntimeModule.cs](file:///d:/repository/own/SharpJs/src/SharpJs.BCL/module/RuntimeModule.cs#L125-L143) 令 `((object)42) is ValueType`、`((object)42) is IComparable<int>`、`((object)"hi") is IEnumerable<char>` 全部返回 `false`。
- **`Index` / `Range` 缺失值相等、散列与 `ToString()`**：`new Dictionary<Index, int> { [^1] = 42 }[^1]` 抛 `KeyNotFoundException`，`((object)^1).ToString()` 返回 `"[object Object]"`。
- **泛型数学与浮点转换 4 处精度/语义错误**：`(float)ulong` 双重舍入误差 1 ULP；`checked(-0.0)` 经 `0 - x` 丢失 `-0.0` 符号；`byte.CreateTruncating(300.0)` 饱和返回 `255` 而非 `44`；`IShiftOperators` 窄类型 `byte << 8` 与 `sbyte >>> 1` 掩码与符号扩展错误。
- **非对齐指针抛 JS `RangeError` + `_segments` 泄漏**（[MemoryModule.cs](file:///d:/repository/own/SharpJs/src/SharpJs.BCL/module/MemoryModule.cs#L25-L66)）：`*(int*)(p + 1)` 构造 `Int32Array` 抛 `RangeError`（应走 `DataView`），循环内 `fixed` 直到方法退出才释放。
- **多播委托共享可变结构体实参**（[DelegateModule.cs](file:///d:/repository/own/SharpJs/src/SharpJs.BCL/module/DelegateModule.cs#L50-L58)）：`(a + b)(s)` 中 `a` 修改 `s.X` 泄漏给 `b`。
- **动态绑定与 JSON / 变体可达性盲区**：`DynamicModule` 走 `key in Object(target)` 触发 `toString`/`constructor` 原型污染且 `1L + 2` 抛 BigInt 混算错；`ReachabilityAnalyzer.Dynamic` 泛型名格式不匹配且漏调 `AllocateType`；`DiscoverJson` 跳过 `List<MyDto>` 等框架泛型容器；`TypeVariance.ReferenceConversion` 漏 `T[] → System.Array / IReadOnlyList<T>`。
- **其他已验证边角**：`ldsflda` 不急切触发 `.cctor`；`public static char/uint/ulong` 字段与原生 `yield` 迭代器缺失边界编组（`.d.ts` 与运行值不一致）；`DateTime.AddDays` 截断误差；`Decimal` 丢失 `-0.0m`；`HashSet.Remove`/`Clear` 不递增 `$version`；`ILAstSwitch.Selector` 因同方法内任意无关 `string.Trim()` 导致整方法回退保守模式；`SemanticHelper` 漏遍历 `ContainerValue.Body`；`ModuleScope.WriteImports` 未向 `ModuleImports` 预留内部类名存在重复导入/重名崩溃隐患。

### 3. CLI / 增量构建 / 产物目录工程 Bug
- **`ProjectAssetsReader` 串读多 TFM**（[ProjectAssetsReader.cs](file:///d:/repository/own/SharpJs/src/SharpJs.Compiler/Artifacts/ProjectAssetsReader.cs#L54-L71)）：遍历全部 `targets` 按字母序合并（`net10.0` 排在 `net11.0` 前），且忽略 `runtimeTargets`。
- **`IncrementalCache` 非原子发布与单文件失效**（[IncrementalCache.cs](file:///d:/repository/own/SharpJs/src/SharpJs.Compiler/Artifacts/IncrementalCache.cs#L20-L106)）：写入新产物前就清除了旧产物，中途 I/O 失败破坏 `GOAL §9`；单文件发布时 `Assembly.Location == ""` 跳过编译器指纹；读取畸形 DebugDirectory 未捕获 `BadImageFormatException`。
- **`ModuleOutputPath` macOS 大小写与比较器不统一**（[ModuleOutputPath.cs](file:///d:/repository/own/SharpJs/src/SharpJs.Compiler/Modules/ModuleOutputPath.cs#L8-L58)）：按 `\` 判平台导致 macOS APFS 漏检重名，且与 `GeneratedModules`/`CheckInitialization` 的 `Ordinal` 不一致。
- **`SourceMapWriter` 破坏 NativeAOT 与跨机确定性**（[SourceMapWriter.cs](file:///d:/repository/own/SharpJs/src/SharpJs.Compiler/Emit/Output/SourceMapWriter.cs#L71-L86)）：反射 `JsonSerializer.Serialize` 破坏 AOT，直接写入本机绝对 `file:///` 路径破坏跨机确定性。
- **`CommandOptions` 缺参反清空旧值**（[CommandOptions.cs](file:///d:/repository/own/SharpJs/src/SharpJs.Cli/CommandOptions.cs#L46-L60)）：`--ref dir1 --ref` 会清空 `dir1`；**`SharpJs.targets`** 硬编码仓库相对路径，且缺 `Inputs`/`Outputs`/`FileWrites`（每次无改动构建都拉起子 `dotnet`，`dotnet clean` 不清理输出）。

---

## 四、绕过 `audit-contracts.cs` 的隐蔽硬编码与架构重复

M16 的 [audit-contracts.cs](file:///d:/repository/own/SharpJs/scripts/csharp/audit-contracts.cs) 只检查 `StartsWith`/`EndsWith`/`Contains`，以下硬编码与脆弱依赖全部以“0 违规”逃过审计：

1. **大量 `==` / `is` / `switch` 硬编码 `"System.xxx"` 与显示文本**：
   - `SuspensionShape.cs:17,29-37`（硬编码 3 个程序集名且无公钥校验 + 8 个类型名 switch）；
   - `TypeFacts.cs:26-27,228,254`、`TypeShape.cs:14,57`、`NullableTypeInfo.cs:12-18`、`FrameworkBodies.cs:84,171`、`AttributeDecoder.cs:104-105`、`BindingDeclarationReader.cs:156,360-442`；
   - `ArrayModule.Variance.cs:8-29` 在 JS 运行时硬编码 `"int32"`/`"native int"` 签名名；
   - `ExceptionConstructors.cs:49-53` 靠参数名 `"message"`/`"paramName"` 猜异常构造器参数角色；
   - `ILSpyTransformPlan.cs:65-68` 按 5 个 ILSpy 内部类 `GetType().Name` 字符串过滤变换，上游改名即静默失效。
2. **无强名称 DLL 冒充框架漏洞**：[FrameworkAssembly.Identity.cs](file:///d:/repository/own/SharpJs/src/SharpJs.Compiler/Metadata/FrameworkAssembly.Identity.cs#L31) `if (reference.PublicKeyOrToken.IsNil) return IsFramework(name);` 允许任意未签名的同名用户 DLL（如 `System.Runtime.dll`）冒充核心库；同时 `FrameworkAssembly.IsFramework(string?)` 硬编码的 12 个名字与 `WhiteList.FrameworkAssemblies` 列表分裂。
3. **构建机环境泄漏进编译器表**：`WhiteListWriter.cs:174-184` 扫描构建机 `RuntimeEnvironment.GetRuntimeDirectory()` 生成框架清单，把宿主机特定 DLL 烤进编译器。
4. **多份平行重复逻辑造成同步漂移**：
   - **4 套独立的 ILSpy `IType → RuntimeTypeTag` 转换**（`ILAstMemory`、`ILAstDynamic`、`ILAstExpressionTrees`、`ILAstExpressions`），均绕过闭合 `Instantiation` 导致泛型与嵌套类型出错；
   - **两套平行翻译管线**（`IrBuilder` 验证管线 vs `RecoveredBody` 原生 async/迭代器重合成管线），直接引发 `byte++` 截断丢失与迭代器 `try/catch` 崩溃；
   - **5 处分散消费 `MarshalSpec`**（`MarshallingTable`、`JsEmitter.Conversions`、`JsEmitter.Calls`、`JsEmitter.Method`、`JsEmitter.Declarations`），直接引发导出 `char`/`uint`/`ulong`/枚举/`yield`/字段编组全部各自为政；
   - **`JsRuntime.NewMonitorTable()` 语义错配与内存泄漏**：把普通强引用 `Map` 复用于全局锁表（不平衡 `Monitor.Enter` 永久泄漏对象）及 4 个缓存。
5. **值相等 `record` 内嵌 `ImmutableArray<T>` 隐患**：`TypeInfo`、`Instantiation`、`MethodDispatch.Owner`/`Method` 直接依赖默认 `record` 相等性比较 `ImmutableArray`（仅比引用），重新解码的等价实例用 `==` 比较会静默返回 `false`。

---

## 五、高杠杆治本重构优先级建议

与其按 bug 逐个打补丁，建议按 **6 组根因收敛** 推进（每一组修复一次可同时消灭 3–6 个独立 bug）：

1. **【P0 第一优先】统一标量与边界表示单一事实源**：
   - 严格守住“内部 CIL 一律有符号 `i32`/`i64` + 数值 `char` + 明确 `bool` 规范化，所有入站/出站边界只经一份 `BoundaryCodec`（覆盖函数参数/返回、导出字段、原生 `yield`、宿主 `Pack`/数组读取、`KeySlot`）”，一次性消灭簇 A 全部 6 类 bug 与 `.d.ts`/运行时不一致。
2. **【P0 第二优先】消除 `StackTypeOf` 与开放 `IType` 旁路 + 统一 `RecoveredBody`**：
   - 全面以 `StorageStack` 取代误用的 `StackTypeOf`；删除 4 处手写 `IType.FullName` 标签生成，统一复用闭合 `TypeFacts.RuntimeTypeTag`；让 `RecoveredBody` 复走已验证站点与异常表，根治枚举比较错译、async `byte++` 与同步迭代器 `try/catch`。
3. **【P0 第三优先】修补类型/字段/虚槽身份模型**：
   - `MethodDispatch.SlotName` 按 `MethodImpl` + 参数签名（含 `System.Object`）定位根槽，`FindVirtual` 递归协变基槽，`CollectDefaults` 支持传递接口闭包；
   - `MangledInstanceFieldName` 补齐 `"constructor"`/`"toString"` 保留字并按声明类隔离私有字段；
   - `Instantiation.Key` 纳入程序集身份，`MangledMethodName` 区分闭合前后的不同定义重载，`DefaultValuePlan` 放行经 `FrameworkBodies` 编译的结构体布局；
   - 修复 `TranslateOptionalAccess` 的非虚派发与结构体 `Clone`，补齐 `IEquatable<string>.Equals` 判空与 `Task.ResolveTask` thenable 隔离。
4. **【P1】收口 `SharpJs.Web` 与 `SharpJs.Analyzer` 同源**：
   - 修复 `RecordProjection` 对参数空构造的平台记录、`DataView` 漏 `extern`、`PromiseExtensions` 缺 `IPromise`、`Intl` 缺默认参数/`[Pack]`、WebIDL `Unions.cs` `TypedArray` 守卫与 15+ 单选项重载；
   - 移除 `SharpJs.Analyzer` 中与 `TaskModule` 冲突的硬编码规则，让分析器与编译器共享同一份契约校验逻辑。
5. **【P1】清理隐蔽硬编码并升级 `audit-contracts.cs`**：
   - 堵住 `FrameworkAssembly.Identity` 无公钥冒充漏洞，统一框架程序集清单（不扫构建机目录）；把 `DefaultInterpolatedStringHandlerModule` 统一委托给 `RuntimeModule.ValueToString`/`EnumToString`；消除 `StackT1Module`/`QueueT1Module` 裸数组快捷方式。
6. **【P2】修订 `GOAL.md` 的 4 处规范设计债**：
   - 支持 `export { $Map as Map }` 别名导出以取消 50+ 全局名导出黑名单；
   - 补齐 `.d.ts` 结构化类型发射（record / 委托 / `[String]` 枚举字面量联合 / 宿主类型）；
   - 将 `SharpJs.Web`/`SharpJs.BCL` 从构建期 MVID 硬绑定升级为显式版本化契约，并开放外部 ESM 宿主边界；
   - 给纯数据 `record` 引入显式边界（避免静默远距离翻转为托管类），并清理 `SJS0013` TLA 声明入口与 `SJS0012` 浅层 TDZ 缺口。
