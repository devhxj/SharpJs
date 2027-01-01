# SharpJs 100% 全代码评审报告（基线 `39af390`）

> **基线提交**：`39af390`（*Simplify generated JavaScript and optimize AwAUI page loading*，含 `ef49833..39af390` 的 IR 简化、`Ir/ILAst` 7 个新分析/转换模块、`Regex`/`DateTime`/`Stream`/`Vector` BCL 扩展及 AwAUI 页面加载优化）。  
> **覆盖范围**：`src/` 下 **100% 全部手写源码**——共 **650 / 650 个文件（96,436 行）**，涵盖 `.cs`、`.rs`、`.mjs`、`.js`、`.targets`、`.props`；按契约排除自动生成的 `src/SharpJs.Web/webidl/generate/`、`*.g.cs` 与构建产物 `bin/`、`obj/`、`target/`、`node_modules/`。  
> **评审标准与核实方法**：严格依据 [AGENTS.md](../AGENTS.md)、[GOAL.md](GOAL.md)、.NET 性能反模式、Clean Architecture 依赖法则与 Kent Beck 简单设计原则执行全文件分片扫描；所有高危结论均对照 `39af390` 源码逐行复核，并针对争议语义在本机 **.NET 11 CoreCLR** 与 **Roslyn 5.9.0** 上运行实测脚本验证，**核实并剔除了 16 项误报**（见第六章）。

---

## 总览与 100% 覆盖矩阵

### 评审结果总览

| 维度 | 🔴 严重 / 高危 | 🟡 重要 / 中等 | ℹ️ 稳健性 / 低 | 核心系统性根因 |
| --- | :---: | :---: | :---: | --- |
| **Bug 消除** | **22 项（P0）** | **62 项（P1）** | **26 项（P2）** | `AddressCount`/`WrittenByCapture` 守卫在 6 个 ILAst 变换中集体遗漏；`Owner.Hierarchy` 默认 `includeFramework: false` 截断虚/接口分派；`DynamicModule` 宽/无符号/窄整数契约分裂；多线程共享堆（`host.mjs`/`heap.mjs`/`EventWaitHandle`）生命周期与内存泄漏；`SharpJs.Web` 以 `= null` 映射 JS 可选参数引发 `null`/`undefined` 错位 |
| **性能优化** | **16 组（High）** | **30+ 项（Medium）** | **15+ 项（Low）** | `OptionalAccess.Flags` `O(2^k)` 指数递归；`OrderBy`/`Queue.Dequeue`/`InsertRange`/`StringBuilder[i]`/`EstreeOptimizer`/`LoadedAssembly` 等多处 `O(N²)` 退化；热路径重复 `AssemblyName`/元数据解码/`Recount()`/`WeakMap`/逐字节编解码；`heap.mjs` 逐实例 JSON 与 `monitor.rs` 墓碑堆积 |
| **代码消冗** | — | **10 大聚类**（覆盖 122 处重复） | — | 69 个 BCL 十六进制哈希方法名；`JsRuntime` 15 个 partial 大量同义原语；编译器 5 处平行 `IrOp` switch、8 处 `NeedsValueCopy`/`Push` 样板、3 处 ESTree 作用域遍历、6 处异常链拼接、`SharpJs.Web` 12 个 `TypedArray` 模板与 4 个被 `System.Math` 遮蔽的死声明 |
| **架构与耦合** | **3 项核心结构债** | **5 项跨模块耦合** | — | `Metadata`/`Bindings`/`Dispatching`/`Reachability`/`Ir` ↔ `Emit` 双向循环依赖；`IrBuilder`（26 文件）/ `JsEmitter`（39+ 文件）/ `ILAstTranslation` / `ReachabilityAnalyzer.State` / `TaskModule` / `heap.mjs` 巨型上帝类；跨阶段隐式顺序与状态不变量缺乏编译期约束 |

### 全仓 100% 文件覆盖统计（`HEAD = 39af390`）

<details>
<summary>展开查看 28 个子系统分组全部 650 个文件（96,436 行）覆盖明细</summary>

| 子系统目录 | 文件数 | 行数 | 覆盖率 |
| --- | :---: | :---: | :---: |
| `SharpJs.Compiler`（根入口） | 1 | 119 | 100% |
| `SharpJs.Compiler/Artifacts` | 5 | 478 | 100% |
| `SharpJs.Compiler/Bindings` | 20 | 2,136 | 100% |
| `SharpJs.Compiler/Diagnostics` | 2 | 42 | 100% |
| `SharpJs.Compiler/Dispatching` | 7 | 956 | 100% |
| `SharpJs.Compiler/Emit`（根 + 6 子目录） | 62 | 10,335 | 100% |
| `SharpJs.Compiler/Il` | 2 | 249 | 100% |
| `SharpJs.Compiler/Ir`（根） | 5 | 649 | 100% |
| `SharpJs.Compiler/Ir/Binding` | 12 | 1,808 | 100% |
| `SharpJs.Compiler/Ir/Decompiler` | 32 | 7,011 | 100% |
| `SharpJs.Compiler/Ir/ILAst` | 89 | 12,999 | 100% |
| `SharpJs.Compiler/Ir/Verification` | 35 | 5,014 | 100% |
| `SharpJs.Compiler/Metadata` | 37 | 3,597 | 100% |
| `SharpJs.Compiler/Modules` | 6 | 535 | 100% |
| `SharpJs.Compiler/Reachability` | 13 | 2,783 | 100% |
| `SharpJs.BCL/Contracts` | 11 | 683 | 100% |
| `SharpJs.BCL/Interop` | 16 | 874 | 100% |
| `SharpJs.BCL/module` | 182 | 23,057 | 100% |
| `SharpJs.BCL/wasm` | 1 | 104 | 100% |
| `SharpJs.BCL.Generator` | 9 | 1,185 | 100% |
| `SharpJs.Threading.Wasm`（Rust/JS） | 9 | 2,475 | 100% |
| `SharpJs.SIMD.Wasm`（Rust） | 3 | 116 | 100% |
| `SharpJs.Analyzer` | 13 | 1,245 | 100% |
| `SharpJs.Sdk` | 4 | 200 | 100% |
| `SharpJs.NodeHost` | 4 | 378 | 100% |
| `SharpJs.Web`（手写与核心宿主） | 42 | 13,448 | 100% |
| `SharpJs.WebIDL.Generator` | 26 | 3,922 | 100% |
| 根目录构建配置（`Directory.Build.props` / `SharpJs.Package.props`） | 2 | 38 | 100% |
| **合计** | **650** | **96,436** | **100%** |

</details>

---

## 一、Bug 消除建议（全部已核实）

### 1.1 🔴 P0 级高危缺陷（22 项，直接导致错译、崩溃、死锁或内存耗尽）

#### A. 编译器：Bindings 与 MethodDispatch（5 项）

1. **`P0-C1` 开放绑定签名忽略 `DeclaringType.Suffix`，多维泛型数组伪方法误命中泛型类型构造器**
   - **位置**：[SignatureTemplate.cs](../src/SharpJs.Compiler/Bindings/SignatureTemplate.cs#L40-L54)、[SignatureTemplate.cs](../src/SharpJs.Compiler/Bindings/SignatureTemplate.cs#L148-L166)
   - **根因与触发**：`TypeNode.TryParse` 会将数组/指针后缀剥离至 `Suffix`（如 `KeyValuePair<int32, int32>[,]` 的 `Base = "System.Collections.Generic.KeyValuePair"`, `Args = [int32, int32]`, `Suffix = "[,]"`），但 `SignatureBucketKey` 和 `TryMatch` 均未比较 `DeclaringType.Suffix`。`new KeyValuePair<int, int>[2, 3]` 的 IL `newobj instance void KeyValuePair<int32, int32>[,]::.ctor(int32, int32)` 会误命中开放绑定 `KeyValuePair<TKey, TValue>::.ctor(TKey, TValue)`，将多维数组分配错译为单个 `KeyValuePair` 构造。
   - **修复**：将 `DeclaringType.Suffix` 纳入 `SignatureBucketKey`（并在 `TryMatch` 验证一致）。

2. **`P0-C2` `Owner.Hierarchy` 默认 `includeFramework: false`，截断 `FindVirtual` / `ResolveDefaultBody` / `ResolveStatic` 的框架基类链**
   - **位置**：[MethodDispatch.Slots.cs](../src/SharpJs.Compiler/Dispatching/MethodDispatch.Slots.cs#L65)、[MethodDispatch.cs](../src/SharpJs.Compiler/Dispatching/MethodDispatch.cs#L74)、[MethodDispatch.cs](../src/SharpJs.Compiler/Dispatching/MethodDispatch.cs#L229)、[MethodDispatch.Static.cs](../src/SharpJs.Compiler/Dispatching/MethodDispatch.Static.cs#L26)
   - **根因与触发**：上述三处均未传 `includeFramework: true`，导致继承框架类的用户类型或框架子类（如 `class MyEx : ArgumentException` 调 `Exception.get_Message`、框架基类上的默认接口实现 DIM、框架基类上的静态 `MethodImpl`）跳过中间框架类重写，错误回退至基槽或解析失败。
   - **修复**：取消 `includeFramework` 默认值（改用显式范围枚举），在所有语义分派遍历中强制遍历完整继承链。

3. **`P0-C3` `ImplicitCallback` 漏传 `includeFramework: true`、未传递展开接口且不支持逆变**
   - **位置**：[MethodDispatch.Protocols.cs](../src/SharpJs.Compiler/Dispatching/MethodDispatch.Protocols.cs#L115-L155)
   - **根因与触发**：(1) 继承框架基类的比较器（`class MyComparer : Comparer<int>`）因 `Hierarchy` 在到达 `Comparer<int>` 前截断而返回 `null`；(2) 仅查直接 `GetInterfaceImplementations()` 漏掉传递基接口（如 `IMyAwaiter : ICriticalNotifyCompletion` 找 `INotifyCompletion`）；(3) 强制 `SameType` 拒绝合法逆变（`Animal : IComparable<Animal>`, `Dog : Animal` 对 `Dog[]` 排序，或 `AnimalComparer : IComparer<Animal>` 对 `Span<Dog>` 排序）。
   - **修复**：改为 `Hierarchy(..., includeFramework: true)` 并复用 `MethodDispatch.Interfaces` 与 `TypeVariance.Accepts`（精确匹配优先，逆变回退）。

4. **`P0-C4` `MethodDispatch.Resolve` 隐式接口分派漏检 `IsVirtual` 且传递展开子接口，显式体漏走 `FindVirtual`**
   - **位置**：[MethodDispatch.cs](../src/SharpJs.Compiler/Dispatching/MethodDispatch.cs#L189-L214)
   - **根因与触发**：(1) L201 仅检 `Public` 未检 `candidate.IsVirtual`（违背 ECMA-335 II.12.2）；(2) `InterfaceDeclaration` 通过 `AssignableDeclarations(..., interfacesOnly: true)` 传递展开子接口，使 `class Derived : Base, IBar`（`IBar : IFoo`, `Base` 已实现 `IFoo.M`）上的非虚 `public int M()` 错误劫持 `((IFoo)d).M()`；(3) L198 命中 `ExplicitBody` 直接返回而未走 `FindVirtual`，遗漏派生类对非 `final` 基类 `MethodImpl` 的重写。
   - **修复**：L201 补 `candidate.IsVirtual`；当基类已实现目标接口时仅在派生类直接 `InterfaceImpl` 重新声明该接口才建立新映射；L198 改为返回 `FindVirtual(..., explicitBody, implementationChain)`。

5. **`P0-C5` `ClassSlot` 回溯虚槽未校验跨程序集访问性，`internal new virtual` 劫持覆盖链**
   - **位置**：[MethodDispatch.Slots.cs](../src/SharpJs.Compiler/Dispatching/MethodDispatch.Slots.cs#L41-L48)
   - **根因与触发**：程序集 `Lib` 中 `GrandBase.M()` 为 `public virtual`、`Mid : GrandBase` 声明 `internal new virtual M()`；程序集 `App` 中 `Derived : Mid` 声明 `public override M()`。CoreCLR 中 `Derived.M` 不可访问 `Mid.M` 而覆盖 `GrandBase.M`，但 `ClassSlot` 在 `Mid` 层截停并错误将 `Derived.M` 绑定至 `Mid.M`。
   - **修复**：回溯前按 `MemberAccessMask` 与程序集归属（含 `InternalsVisibleTo` / `CheckAccessOnOverride`）排除不可访问的 `Private`、跨程序集 `Assembly` 及 `FamANDAssem` 槽。

#### B. 编译器：Verification / Decompiler / ILAst（10 项）

6. **`P0-C6` `IrBuilder.Bindings` 对 `constrained.` 接收者解引用/装箱后未更新 `receiver`，触发二次解引用崩溃**
   - **位置**：[IrBuilder.Bindings.cs](../src/SharpJs.Compiler/Ir/Verification/IrBuilder.Bindings.cs#L94-L110)、[IrBuilder.Bindings.cs](../src/SharpJs.Compiler/Ir/Verification/IrBuilder.Bindings.cs#L157-L160)、[IrBuilder.Bindings.cs](../src/SharpJs.Compiler/Ir/Verification/IrBuilder.Bindings.cs#L274)、[IrBuilder.Stack.cs](../src/SharpJs.Compiler/Ir/Verification/IrBuilder.Stack.cs#L172-L182)
   - **根因与触发**：当 `constrained. string` 等受约束调用在 L97/L107 将 `ManagedRef` 的 `args[0]` 解引用或装箱后，局部变量 `receiver` 仍保留 `StackType.ManagedRef`。随后若命中 `BindingKind.Inline`（L160）或 `ImportPayload.PrimitiveReceiver`（L274），`ScalarReceiver` -> `ReadReceiver` 见到 `state.Type == ManagedRef` 会发射**第二次 `IrLoadIndirect`**（对已解引用的 JS 字符串/数值再调用 `.get()`），运行时直接抛出 `TypeError`。
   - **修复**：L97 解引用后更新 `receiver = receiver with { Type = StackType.Object }`，L108 装箱后同样将 `receiver.Type` 更新为 `StackType.Object`。

7. **`P0-C7` `ReadParameters` 用 `IsStructType` 判定实例 `this`，丢失 `[InlineArray]` / 基元 / 投影值类型的 `ManagedRef` 语义**
   - **位置**：[IrBuilder.MethodBody.cs](../src/SharpJs.Compiler/Ir/Verification/IrBuilder.MethodBody.cs#L51-L57)
   - **根因与触发**：`TypeFacts.IsStructType` 显式排除了 `[InlineArray]`、`Nullable<T>`、基元、`decimal` 及 `IsRuntimeProjection`（`Span<T>`、`Int128`、`DateTime`）。按 ECMA-335，所有值类型实例方法的 `ldarg.0` 恒为 `ManagedRef`。当前将 `[InlineArray]` 等值类型的 `this` 标为 `StackType.Object`、`IsByRef = false`，与调用点 `IrBuilder.Calls.cs` 传地址行为冲突。
   - **修复**：改用 `TypeFacts.IsValueType(set, thisTypeInfo, formatter)` 判定 `this` 是否为 `StackType.ManagedRef` 与 `IsByRef = true`。

8. **`P0-C8` `BlockInputs` 在多前驱合流点丢弃 `ExactType`，导致 `bool[]` / `ref bool` 写入数字 `1` 而非布尔 `true`**
   - **位置**：[IrBuilder.Verification.cs](../src/SharpJs.Compiler/Ir/Verification/IrBuilder.Verification.cs#L246-L259)
   - **根因与触发**：`bool[]` 存于普通 JS `Array`，依赖 `ExactType` 使 `stelem.i1`/`stind.i1` 选用 `ValueKind.Boolean` 完成 `0/1 -> false/true` 转换。在 `(cond ? arr1 : arr2)[0] = true;` 或 `(cond ? ref b1 : ref b2) = true;` 等多前驱合流点，`input.Producer < 0`，`BlockInputs.Supply` 生成 `ExactType: null`，使 `MemoryAccess` 退回 `SByte` 并在运行时写入数字 `1`。
   - **修复**：在 `ILAstSites.Input` / `BlockInputs` 中保留多前驱合流的一致闭合 `ExactType`（或从 ILSpy 栈槽变量解码 `TypeInfo`）。

9. **`P0-C9` 状态机恢复模式误启用 `SwitchOnStringTransform`，所有含 `string switch` 的迭代器编译失败（`SJS0010`）**
   - **位置**：[ILSpyTransformPlan.cs](../src/SharpJs.Compiler/Ir/Decompiler/ILSpyTransformPlan.cs#L43-L65)、[ILAstSwitch.cs](../src/SharpJs.Compiler/Ir/Decompiler/ILAstSwitch.cs#L13-L25)
   - **根因与触发**：`recoverStateMachine == true` 仍调用 `ExcludeFromExecution(transform, conservative: false)`，未排除 `SwitchOnStringTransform`。该变换删去原字符串比较调用，而状态机入口无 `SwitchCalls` 证据（或被删节点不在 `recovery.Sites`），导致 `ILAstSwitch.Selector` 必抛 `Rejected`，进而使任意含 `string switch` 的 `IEnumerable<T>`/`IAsyncEnumerable<T>` 直接编译失败。
   - **修复**：在 `ExcludeFromExecution` 中传入 `recoverStateMachine`，当 `recoverStateMachine == true` 时排除 `SwitchOnStringTransform`。

10. **`P0-C10` 结构体复合赋值与 `++`/`--` 缺少 `CopyValue`，后缀返回修改后新值且前缀产生别名**
    - **位置**：[ILAstHighLevel.cs](../src/SharpJs.Compiler/Ir/Decompiler/ILAstHighLevel.cs#L246-L255)、[ILAstHighLevel.cs](../src/SharpJs.Compiler/Ir/Decompiler/ILAstHighLevel.cs#L312-L328)
    - **根因与触发**：对重载了 `operator ++`/`+=` 的可变结构体，L250/L312 将未包 `CopyValue` 的 `previous`/`old` 直接传入 `ComputeUpdate`，`op_Increment` 原地改写后 `S prev = a++;` / `obj.Field++` 返回新值而非旧值；L254/L322-L328 在 `EvaluatesToNewValue` 下直接返回未克隆的 `LdLoc`（且在属性 setter 与返回值间共享同一 AST 节点），导致前缀产生别名共享。
    - **修复**：对 `StackType.ValueType` 在传给 `ComputeUpdate` 前和 `EvaluatesToNewValue` 返回值处包裹 `CopyValue`，并复制 `LdLoc` 实例避免共享节点。

11. **`P0-C11` `CanUseOptionalAccess` 放行需要 `PrototypeCall` 的实例调用，`?.` 误派发或抛 `TypeError`**
    - **位置**：[CallTargetFacts.cs](../src/SharpJs.Compiler/Ir/ILAst/Analysis/CallTargetFacts.cs#L15-L18)、[StructuredExpressionLowerer.Calls.cs](../src/SharpJs.Compiler/Emit/Expressions/StructuredExpressionLowerer.Calls.cs#L69-L70)
    - **根因与触发**：`CanUseOptionalAccess` 未校验 `NativeReceiver`、`HasManagedOwner`、`FixedImplementation`、`UseMemberAccess` 与 `Web`。对被派生类 `new` 隐藏的基类非虚方法（`Base b = new Derived(); b?.Foo();`），`TranslateOptionalAccess` 发射 `b?.Foo()` 而在原型链上误调 `Derived.prototype.Foo`；对 `NativeReceiver == true` 更会访问不存在属性抛 `TypeError`。
    - **修复**：在 `CanUseOptionalAccess` 的 `IrInstanceCallTarget` 分支补齐与 `TranslateCall`（L131-L135）一致的直接成员访问条件。

12. **`P0-C12` `OverwrittenStores` 忽略 `Throw`/`Jump`/`Switch` 出口与 `block.Exit` 读取，并在闭包调用前误删捕获变量写入**
    - **位置**：[OverwrittenStores.cs](../src/SharpJs.Compiler/Ir/ILAst/Transforms/OverwrittenStores.cs#L35-L69)
    - **根因与触发**：(1) L36 仅在 `block.Exit.End is MethodReturn` 时清空 `overwritten` 且未调 `Observe(block.Exit, overwritten)`，使分支内 `throw`/`break`/`continue`/`goto` 前的纯写入被后继覆盖集穿透删除，也无视 `Throw(LdLoc x)` 的读取；(2) `Observe` 仅在闭包创建点 `ExpressionFactoryValue` 清空集合、忽略 `BoundInvokeDelegate` 且未排除 `WrittenByCapture`/`LambdaScoped`，导致 `int x = 0; Action a = () => Print(x); x = 1; a(); x = 2; return x;` 逆向删去 `x = 1`，使 `a()` 输出 `0` 而非 `1`。
    - **修复**：L36 改为 `if (block.Exit.End is not FallThrough) overwritten.Clear(); Observe(block.Exit, overwritten);`，并在删除条件中排除 `LambdaScoped`、`WrittenByCapture` 及一切被 `BoundCapture` 引用的变量。

13. **`P0-C13` 6 处 ILAst 优化与范围分析集体遗漏 `AddressCount == 0`，静默破坏 `ref` 取址局部的正确性**
    - **位置**：
      - [ILInlining.cs](../src/SharpJs.Compiler/Ir/ILAst/Transforms/ILInlining.cs#L234-L255)（`Neighbors.Visit` 删掉 `int x = 5; ref int r = ref x; return r;` 中的 `x = 5`，或越过 `Mutate(ref x)` 内联旧常量 `5`）
      - [CopyFacts.cs](../src/SharpJs.Compiler/Ir/ILAst/Transforms/CopyFacts.cs#L69-L72)（`S s = new S(); ref S r = ref s; S copy = s; r.X = 2;` 剥离 `CopyValue` 导致 `copy` 被 `r` 污染）
      - [ExpressionTransform.cs](../src/SharpJs.Compiler/Ir/ILAst/Transforms/ExpressionTransform.cs#L16-L23)（`int x = Get(); switch (x) { case 1: Use(ref x); break; }` 删去 `x` 定义）
      - [IntegerLocals.cs](../src/SharpJs.Compiler/Ir/ILAst/Transforms/IntegerLocals.cs#L60-L63)（`long x = 1L; Mutate(ref x); return (int)x;` 将 `x` 重写为 32 位槽，直接违背自身 `<remarks>`）
      - [Int32Range.cs](../src/SharpJs.Compiler/Ir/ILAst/Analysis/Int32Range.cs#L117-L120)（`int i = 1; Mutate(ref i); return arr[i];` 错证 `i ∈ [1,1]` 并消除越界/除零检查，亦漏 `WrittenByCapture: false`）
      - [TerminalValues.cs](../src/SharpJs.Compiler/Ir/ILAst/Transforms/TerminalValues.cs#L53-L88)（L53 漏 `AddressCount: 0`、`Substitute` L87 漏 `!read.IsAddress` 且 L20-35 未排除跨块闭包捕获变量）
    - **根因**：`ILVariable.LoadCount` 仅统计 `LdLoc` 不计 `BoundMakeRef`，各转换各自拼装模式条件而反复漏写 `AddressCount: 0`。
    - **修复**：在 `ILVariable` 上抽离统一的 `IsUnaliasedLocal` / `IsCaptured` 语义谓词，6 处全部补齐 `AddressCount == 0`（及 `WrittenByCapture == false`、`!read.IsAddress`）。

14. **`P0-C14` 局部版本拆分、Span `ref` 展开与数组检查复用三处数据流/作用域越界错译**
    - **位置**：
      - [LocalVersions.cs](../src/SharpJs.Compiler/Ir/ILAst/Transforms/LocalVersions.cs#L30-L37)、[LocalVersions.cs](../src/SharpJs.Compiler/Ir/ILAst/Transforms/LocalVersions.cs#L86)（`Run()` 漏查 `WrittenByCapture: false` 且 `Read` 跳过 `ExpressionFactoryValue`，将闭包捕获的参数/局部拆分到新临时槽导致闭包读旧值）
      - [LocalSpanAccess.cs](../src/SharpJs.Compiler/Ir/ILAst/Transforms/LocalSpanAccess.cs#L111-L141)（`ref int r; if (cond) { int[] arr = ...; r = ref arr.AsSpan()[i]; } return *r;` 移除 `r` 赋值并在 `if` 外部展开块级 `const arr[i]`，运行时抛 `ReferenceError`）
      - [LocalArrayAccess.Checks.cs](../src/SharpJs.Compiler/Ir/ILAst/Transforms/LocalArrayAccess.Checks.cs#L11-L59)（`StableIndex` 将 `LoopScoped && StoreCount == 2` 循环变量当块内不变，`ReuseChecks` 遇到 `i = i + 1` 不失效 `checkedPositions` 导致漏越界检查，`ReplaceAddress` 跳过 `Save(index)` 致 `ref int p = ref arr[i]; i = i + 1; p = 42;` 写错下标）
    - **修复**：`LocalVersions` 排除所有被 `BoundCapture` 引用及 `WrittenByCapture` 的变量；`LocalSpanAccess` 在 `DeclareAtStore == false` 时禁止展开依赖内层块级变量的接收者/下标；`LocalArrayAccess.Checks` 将 `StoreCount == 2` 移出 `StableIndex` 并在 `StLoc` 时失效受影响下标键。

15. **`P0-C15` `EnumeratorRecovery.AsyncLoop` 丢弃 `LoopTransfer(false)`，将 `await foreach` 的 `break` 误译为 `continue`**
    - **位置**：[EnumeratorRecovery.cs](../src/SharpJs.Compiler/Ir/ILAst/Recovery/EnumeratorRecovery.cs#L210-L214)
    - **根因与触发**：`Forever(Sequence(Sequence(_, Choice(_, { } branch, null)) test, LoopTransfer(false)))` 形态中，`body = branch is Sequence(var prefix, LoopTransfer(true)) ? prefix : branch;` 直接丢弃了外层 `LoopTransfer(false)`。当 `await foreach` 体内某路径从 `branch` 自然落出到外层 `break`（如 `if (x > 0) { Foo(); continue; } Bar(); break;`），改写后继续迭代而非退出循环。
    - **修复**：非 `Sequence(..., LoopTransfer(true))` 且非保证 `MethodReturn`/终止的 `branch`，末尾显式追加 `new LoopTransfer(false)`。

#### C. 运行时：BCL / WASM 多线程 / Web 宿主（7 项）

16. **`P0-R1` `DynamicModule` 四项动态算术与比较致命缺陷**
    - **位置**：[DynamicModule.cs](../src/SharpJs.BCL/module/DynamicModule.cs#L21-L23)、[DynamicModule.cs](../src/SharpJs.BCL/module/DynamicModule.cs#L70-L147)
    - **已核实触发**：
      1. `~(dynamic)5L`（L141）：对 `bigint` 与 `-1` 执行 `BitXor`，JS 直接抛 `TypeError: Cannot mix BigInt and other types`。
      2. 窄整型/字符除法与溢出（L21-23, L110-132）：`IsInt32Operand` 漏掉装箱的 `byte`/`sbyte`/`short`/`ushort`/`char`/`uint`，导致 `(dynamic)(byte)1 / (dynamic)(byte)2 == 0.5`、除以 0 返回 `Infinity`、`checked` 溢出失效。
      3. 非 `wide` 路径与字符串拼接未还原 `uint`/`ulong` 符号（L74-83）：`(dynamic)uint.MaxValue < (dynamic)1u` 返回 `true`（`-1 < 1`），`(dynamic)uint.MaxValue == (dynamic)(-1)` 返回 `true`，`"x" + (dynamic)ulong.MaxValue` 输出 `"x-1"`。
      4. `wide` 路径隐式把 `bool` 转 `bigint`（L74-84）：`IsFloatingOperand(true, true)` 判为 `false`，`ToBigInt(true)` 变为 `1n`，使 `(dynamic)1L == (dynamic)true` 返回 `true`、`1L + true` 返回 `2n`。
    - **修复**：在动态运算入口统一基于真实 CLR 装箱类型执行数值合法性校验（拒绝 `bool`/非数值进数值宽路径）、窄整型 32 位提升、`UInt32`/`UInt64` 无符号还原，以及 `OnesComplement` 的 `bigint` 独立分支。

17. **`P0-R2` 多线程共享运行时 `STARTING` 态退休死锁 + `heap.mjs` 三重内存/崩溃缺陷**
    - **位置**：[host.mjs](../src/SharpJs.Threading.Wasm/host.mjs#L234-L253)、[pool.mjs](../src/SharpJs.Threading.Wasm/pool.mjs#L40-L47)、[thread.rs](../src/SharpJs.Threading.Wasm/src/thread.rs#L204-L214)、[heap.mjs](../src/SharpJs.Threading.Wasm/heap.mjs#L214-L225)、[heap.mjs](../src/SharpJs.Threading.Wasm/heap.mjs#L521-L530)、[heap.mjs](../src/SharpJs.Threading.Wasm/heap.mjs#L588-L639)
    - **问题**：(1) Worker 处于 `STARTING`（`1`）时触发 `pool.trim()`/`shutdown()` 默认提交 `completed`（`3`），被 `thread.rs` 拒绝抛错，跳过 `workers.delete`/`closed()` 致 `await collect()`/`uninstall()` **永久死锁**；(2) `heap.mjs` L521 `i >= view?.length` 对 `DataView`（`length === undefined`）求值 `false` 致 `Atomics` 抛 `TypeError`；(3) `retainedVectors` 只减不增，已回收 `TypedArray` 空间永不归还；(4) 非 `WideField` 槽写入 `bigint` 每次将其编码为十进制文本永久写入共享堆，高频更新迅速 OOM。
    - **修复**：未启动池线程退休传 `canceled`（`5`）且清理放 `finally`；改 `!(i < view?.length)` 显式处理 `DataView`；在 `collect()` 重算 `retainedVectors`；64 位内 `bigint` 改用定长 8 字节载荷或可回收槽。

18. **`P0-R3` `EventWaitHandle` 在 Worker 共享堆每次 `WaitOne` 永久泄漏 `Waiter`，且 `AutoResetEvent` 中断丢失信号死锁**
    - **位置**：[EventWaitHandleModule.cs](../src/SharpJs.BCL/module/EventWaitHandleModule.cs#L17-L22)、[EventWaitHandleModule.cs](../src/SharpJs.BCL/module/EventWaitHandleModule.cs#L127-L157)
    - **问题**：(1) 每次阻塞 `WaitOne` 分配 `IWorkerShared` 的 `Waiter` 并挂入共享链表，长寿命线程循环数万次即触发共享堆 OOM；(2) `AutoResetEvent` 被 `Set()` 设 `Granted = true` 并出队后，若等待线程因中断/取消异常离开 `Monitor.Wait`，`finally` 见 `Granted == true` 不做任何补救，信号永久丢失导致后续线程死锁。
    - **修复**：用 `Event` 上的整数代次/等待数/待发信号计数替代动态共享 `Waiter` 链表，并在异常退出路径对已授权未消费的 `AutoResetEvent` 信号补回或唤醒下一等待者。

19. **`P0-R4` `Encoding.UTF8` / `Decoder` 在多线程 `SharedArrayBuffer` 支撑的 `byte[]` 上崩溃或误报 `DecoderFallbackException`**
    - **位置**：[EncodingModule.Streaming.cs](../src/SharpJs.BCL/module/EncodingModule.Streaming.cs#L76-L82)、[WorkerModule.cs](../src/SharpJs.BCL/module/WorkerModule.cs#L101-L103)
    - **问题**：WHATWG 规范禁止 `TextDecoder.decode` 接收 `SharedArrayBuffer` 视图（抛 `TypeError`）。默认 UTF-8 直接崩溃；严格模式 L79 `catch when (decoder.Encoding.Strict)` 将该 `TypeError` 静默转为虚假的 `DecoderFallbackException`。
    - **修复**：在 `DecodeUtf8` 边界检测 `typeof SharedArrayBuffer !== 'undefined' && bytes.buffer instanceof SharedArrayBuffer`，命中时拷贝一份非共享 `bytes.slice()` 再解码。

20. **`P0-R5` `TensorKernels.Copy` 在 `Alias` 视图产出 `NaN` 且丢写回；`SpanModule.Overlaps` 漏检 `TypedArray` 与 `Alias` 重叠**
    - **位置**：[TensorKernels.cs](../src/SharpJs.BCL/wasm/TensorKernels.cs#L93-L102)、[SpanModule.Mutation.cs](../src/SharpJs.BCL/module/SpanModule.Mutation.cs#L19-L40)
    - **问题**：(1) `MemoryMarshal.Cast<Vector2, float>(span)` 生成带 `Metadata.Alias` 的 `{ length, get, set }` 投影，`TensorKernels.Copy` 直接用下标读写得到 `undefined -> NaN` 且写回失效；(2) `SpanModule.Overlaps` 在一侧为普通 `TypedArray`、另一侧为同一 `ArrayBuffer` 上的 `Alias` 时，比较 `TypedArray === ArrayBuffer` 恒返回 `false`。
    - **修复**：`TensorKernels.Copy` 非 `BufferView` 分支改为 `ArrayModule.ReadElement`/`WriteElement`；`SpanModule.Overlaps` 统一解出 `(UnsafeModule.Identity(view), byteOffset)` 比较。

21. **`P0-R6` `SharpJs.Web.Array<T>(T item)` 在数值类型下触发 JS 数组长度构造语义，对 `Array<Number>` 触发 `CS0121` 歧义**
    - **位置**：[Array.cs](../src/SharpJs.Web/internal/Array.cs#L59-L63)
    - **问题**：同时声明 `Array(Number size)` 与无 `[Snippet]` 的 `Array(T item)`：`new Array<Number>(x)` 编译期 `CS0121` 报错；`new Array<int>(5)` / `new Array<double>(3.5)` 发射 `new Array(5)` / `new Array(3.5)`，在 JS 中创建长度为 5 的稀疏数组或抛 `RangeError`，而非单元素数组。
    - **修复**：移除 `Array(T item)`（改用 `Array<T>.Of(item)`）或为单元素构造标注 `[Snippet("[__arg1]")]` 并消除 `T = Number` 签名冲突。

22. **`P0-R7` `RegExpResult`/`RegExpIndices.GetEnumerator()` 无限自递归栈溢出；`new Number(decimal)` 全员返回 `NaN`**
    - **位置**：[RegExpResult.cs](../src/SharpJs.Web/internal/RegExpResult.cs#L58-L60)、[RegExpResult.cs](../src/SharpJs.Web/internal/RegExpResult.cs#L85-L87)、[Number.cs](../src/SharpJs.Web/internal/Number.cs#L46-L47)
    - **问题**：(1) `public IEnumerator GetEnumerator() => ((IEnumerable)this).GetEnumerator();` 按 C# 接口映射规则实现 `IEnumerable.GetEnumerator()` 并无条件调用自身，触发 `StackOverflowException` / JS `RangeError: Maximum call stack size exceeded`，同时把 `foreach` 元素类型退化为 `object?`；(2) `[Snippet("Number(__arg1)")] public extern Number(decimal value);` 把冻结 4 字 `Array` 直接传给 JS `Number(...)`，经 `Array.prototype.toString()` 转为 `"lo,mid,hi,flags"`，所有 `decimal`（含 `0m`）均返回 `NaN`。
    - **修复**：`RegExpResult`/`RegExpIndices` 委托给 `((IEnumerable<T>)this).GetEnumerator()` 并显式实现非泛型接口；`Number(decimal)` 改为委托 `(Number)(double)value`（与 L78 隐式转换一致）。

---

### 1.2 🟡 P1 级重要缺陷（62 项，按子系统归档，全部已核实）

#### A. 编译器：Metadata / Bindings / Reachability（18 项）

| 编号 | 位置 | 缺陷与触发路径 | 修复方向 |
| --- | --- | --- | --- |
| `P1-M1` | [AssemblySet.cs](../src/SharpJs.Compiler/Metadata/AssemblySet.cs#L69-L87) | `OpenImage` 未设置 `EntryAssemblyName`（仅 `Register` 时赋值），ILSpy 借用映像提前生成缺失 `[OtherLib]` 前缀的错误 `RuntimeTypeTag`，且注册后中途突变 | 在 `OpenImage` 构造完 `LoadedAssembly` 后立即注入不可变 `EntryAssemblyName` |
| `P1-M2` | [CompilerGeneratedName.cs](../src/SharpJs.Compiler/Metadata/CompilerGeneratedName.cs#L154-L179) | `TryDecodeMethod` 用 `IndexOf(">g__")` 导致局部函数内 Lambda（`<<Outer>g__Local\|0_0>b__0`）和嵌套局部函数解码错位 | 跟踪 `<`/`>` 嵌套深度定位最外层配对 `'>'` 后再区分 `g__` 与 `b__` |
| `P1-M3` | [MethodInference.cs](../src/SharpJs.Compiler/Metadata/MethodInference.cs#L43-L73) | `Collect` 缺 `Nullable<T>` 下界解包，动态调用 `M<T>(T? x) where T : struct` 传入装箱 `int` 时推断返回空集 | `Bound.Lower` 且 `parameter` 为 `Nullable<U>` 时递归 `Collect(U, source, Bound.Lower)` |
| `P1-M4` | [TypeFacts.cs](../src/SharpJs.Compiler/Metadata/TypeFacts.cs#L228-L259) | `PrimitiveInterfaces` 仅用 `TryFindCoreType`（仅 CoreLib），跳过 `System.Runtime.Numerics` 中的 `BigInteger`，致装箱 `BigInteger` 的 `is IComparable`/`IFormattable` 失败 | 按 `FrameworkAssembly.IsFramework` 查找标量载体定义并放宽 L232 快返条件 |
| `P1-M5` | [TypeNameFormatter.cs](../src/SharpJs.Compiler/Metadata/TypeNameFormatter.cs#L152-L179) | `PrimitiveSignature` 遗漏 `Void` / `TypedReference` 标签映射，致 `typeof(void*)` 返回 `null` 且 `SameType(void, TypeRef(System.Void))` 为 `false` | 将 `Void`/`TypedReference` 纳入 `Tags` 与 `RuntimeTag`（保持 `IsValue` 不变） |
| `P1-M6` | [TypeNameFormatter.cs](../src/SharpJs.Compiler/Metadata/TypeNameFormatter.cs#L39-L53) | `SerializedEnum` 调 `owner.TryFindType` 不追踪 `ExportedType` 转发器，`System.Runtime` 门面下的核心枚举特性实参解码恒抛 `BadImageFormatException` | 改用转发感知查找方法 `AssemblySet.TryFindWithForwarders` |
| `P1-M7` | [TypeNullability.cs](../src/SharpJs.Compiler/Metadata/TypeNullability.cs#L39-L56) | 单字节 `[Nullable((byte)2)]` 未广播到整棵树（外层后回退 `context`），且 `ByRef`/`Pointer` 错吞一个标记字节致全树错位 | `flags.Length == 1` 广播至所有 `hasFlag` 节点；对 `ByRef`/`Pointer` 设 `hasFlag = false` |
| `P1-M8` | [TypeVariance.cs](../src/SharpJs.Compiler/Metadata/TypeVariance.cs#L80-L92) | `Assignable` 无条件解包 `Nullable<T>`，使 `MethodConstraints.Satisfied` 错放行 `int?` 满足 `where T : IComparable` / `Enum` 约束 | 拆分泛型约束检查（禁解包 `Nullable`）与动态装箱实参转换 |
| `P1-M9` | [WhiteListLookup.cs](../src/SharpJs.Compiler/Bindings/WhiteListLookup.cs#L61-L128) | L61-70 未校验虚重写即按派生类查表；`BoundOverride` L92 漏传 `allowInterface: true` 且原语 `Owner == null`；`Inherited` L127 丢失 `BindingOwner` 泛型实参 | 统一经 `ResolveOverride(..., allowInterface: true)` 校验并保留完整泛型实参 |
| `P1-M10` | [MethodDispatch.Protocols.cs](../src/SharpJs.Compiler/Dispatching/MethodDispatch.Protocols.cs#L217-L231) | `AsyncDeclaration` 用 `set.TryFindType` 而非 `TryFindCoreType`，应用含同名 `System.IAsyncDisposable` polyfill 时在 `.Single()` 崩溃 | 改为 `FrameworkTypeInfo.TryFindCoreType` |
| `P1-M11` | [FrameworkBodies.cs](../src/SharpJs.Compiler/Reachability/FrameworkBodies.cs#L141-L210) | `DescribeLayout`/`HasFieldRepresentation` 拒绝 `StrongBox<int?>`、`ArraySegment<MyClass>`、`StrongBox<(MyStruct,int)>` 及用户类型静态字段，与 `CanRepresent` 分裂 | 收敛四处可表示性检查为单一参数化实现 |
| `P1-M12` | [ReachabilityAnalyzer.Resolution.cs](../src/SharpJs.Compiler/Reachability/ReachabilityAnalyzer.Resolution.cs#L52-L127) | 同程序集 `MethodDef` 早退捷径在编译 CoreLib `FrameworkBodies` 时绕过委托/隐式回调/`Nullable`/载体拦截等 6 项必要规则 | 合并 `MethodDef` 与 `MemberRef` 解析流水线（仅保留自托管递归豁免） |
| `P1-M13` | [ReachabilityAnalyzer.Dispatch.cs](../src/SharpJs.Compiler/Reachability/ReachabilityAnalyzer.Dispatch.cs#L72-L88)、[ReachabilityAnalyzer.Dispatch.cs](../src/SharpJs.Compiler/Reachability/ReachabilityAnalyzer.Dispatch.cs#L265-L278) | 框架类非抽象虚方法在无具体子类分配时（如 `Stream? s = null; s?.ReadByte();`）既不入队也不调 `RegisterAbstractSlot`，验证阶段误拒 | `IsManagedClassSlot == true` 时无论是否 `Abstract` 均登记虚槽 |
| `P1-M14` | [ReachabilityAnalyzer.Dynamic.cs](../src/SharpJs.Compiler/Reachability/ReachabilityAnalyzer.Dynamic.cs#L142-L185) | (1) `IncludeDynamic` 允许 `dynamic` 调同类私有方法却未加入 `_escapedTaskMethods`，破坏 `Task.Result` 证明健全性；(2) `context` 在实例/构造动态调用时恒为 `null`，且 `Accessible` 漏 `Family`/`FamANDAssem` 与嵌套类私有规则 | 登记 `_escapedTaskMethods`；从 `IL.DynamicInstruction` 统一读 `CallingContext` 并补全可访问性规则 |
| `P1-M15` | [ReachabilityAnalyzer.DynamicInference.cs](../src/SharpJs.Compiler/Reachability/ReachabilityAnalyzer.DynamicInference.cs#L85-L104) | `ArgumentSources`/`InferenceInputs`/`FollowTreeSites` 未将 ILSpy 借用映像注册到 `AssemblySet`，跨库传递类型在 `set.IndexOf` 抛 `KeyNotFoundException` | 边界处递归确保 `TypeInfo` 及其泛型实参所属映像已注册 |
| `P1-M16` | [ReachabilityAnalyzer.Implicit.cs](../src/SharpJs.Compiler/Reachability/ReachabilityAnalyzer.Implicit.cs#L304-L320) | `DiscoverJson` 未对虚/抽象/接口属性调 `RecordVirtualSlot`，且未展开父接口链，多态序列化缺失派生重写或运行时抛 `TypeError` | 接口按 `AssignableTypes` 展开；虚属性登记虚槽，仅非抽象入队 |
| `P1-M17` | [ReachabilityAnalyzer.Tasks.cs](../src/SharpJs.Compiler/Reachability/ReachabilityAnalyzer.Tasks.cs#L45-L60)、[ReachabilityAnalyzer.Tasks.cs](../src/SharpJs.Compiler/Reachability/ReachabilityAnalyzer.Tasks.cs#L125-L126) | Task 站点按 `instruction.Offset` 索引而查询按含前缀的 `OriginalRanges.Start`，泛型约束 `constrained.`/`tail.` 下合法 `t.Result` 全部失配误报 | 统一改用跨越前缀的 `NextOffset` / `OriginalRanges.End` 建键 |
| `P1-M18` | [LocalFunctionVerification.cs](../src/SharpJs.Compiler/Ir/Binding/LocalFunctionVerification.cs#L31-L55)、[LocalFunctionVerification.cs](../src/SharpJs.Compiler/Ir/Binding/LocalFunctionVerification.cs#L297-L320) | `IndexUses` 仅遍历 `method.Blocks` 忽略 `method.TreeOperations`，导致 `AnalyzeForwarders` 删除仍被表达式树调用的私有转发器，运行时抛 `ReferenceError` | 在 `IndexUses.Read` 中同步扫描 `method.TreeOperations` |

#### B. 编译器：Verification / Decompiler / ILAst / Pipeline（20 项）

| 编号 | 位置 | 缺陷与触发路径 | 修复方向 |
| --- | --- | --- | --- |
| `P1-V1` | [IlMethodBody.cs](../src/SharpJs.Compiler/Il/IlMethodBody.cs#L159-L162) | `constrained. T; tail.; callvirt`（ECMA-335 III.2.1 合法序列）中遇到 `tail.`/`no.` 即把 `constraint` 清零，静默丢失约束类型 | 遇 `ILOpCode.Tail` / `ILOpCode.No` 时保留 `constraint` 透传 |
| `P1-V2` | [StructuredMethodPipeline.cs](../src/SharpJs.Compiler/Ir/StructuredMethodPipeline.cs#L251-L280) | `PrepareModule` 在模块仅部分方法已 `finalized` 时对已终结方法重复调 `Prepare` -> `TranslateMethod`，抛 `TranslationFailure`（`SJS0010`）崩溃 | 局部 `Prepare` 先查 `finalized`，命中则直接复用已终结树 |
| `P1-V3` | [BindingFacts.cs](../src/SharpJs.Compiler/Ir/ILAst/Analysis/BindingFacts.cs#L27-L38) | `ObserveAsync` 未检 `!IsInstance && Instantiation.IsEmpty && GenericParameterCount == 0`，泛型异步方法 `Echo<int>` 的标量优化结论会污染 `Echo<char>`/`Echo<uint>` | 入口补齐非泛型非实例守卫（与 `ObserveIterator`/`ObserveManaged` 一致） |
| `P1-V4` | [BinaryStorage.cs](../src/SharpJs.Compiler/Ir/Verification/BinaryStorage.cs#L18-L55) | `PrimitiveStorage` 与 `BinaryStorage` 未识别非托管指针 `T*` / 函数指针，含 `T*` 字段的结构体原生读写（`p->Next`、`ldobj`/`stobj`/`initobj`）全部失败 | 将 `IsPointer || IsFunctionPointer` 映射为 `IntPtr` 原生宽度标量布局 |
| `P1-V5` | [IrBuilder.Async.cs](../src/SharpJs.Compiler/Ir/Verification/IrBuilder.Async.cs#L15-L16) | `ConfiguredAsyncCall` 未传 `isStruct` 与 `cloneReturn: clone`，`await foreach` + `.ConfigureAwait()` 迭代结构体时产生别名且栈态错为 `Object` | 计算 `NeedsValueCopy` 传入 `StorageStack`/`AddRuntime`（或复用 `EmitRuntimeCall`） |
| `P1-V6` | [IrBuilder.Calls.cs](../src/SharpJs.Compiler/Ir/Verification/IrBuilder.Calls.cs#L43-L61)、[IrBuilder.Calls.cs](../src/SharpJs.Compiler/Ir/Verification/IrBuilder.Calls.cs#L266-L284) | (1) CoreLib 同程序集 `MethodDef` 令 `raw = null` 跳过 `TryLowerProtocol`；(2) `ResolveStatic` 在 `TryLowerInlineMember`/`TryLowerBoundCall` 之后执行，静态抽象接口实现为 `[Snippet]` 或绑定方法时误报 `UnmappedApi` | 框架程序集保留 `raw`；将 `ResolveStatic` 上移至 `ResolveCallSite` |
| `P1-V7` | [IrBuilder.Construction.cs](../src/SharpJs.Compiler/Ir/Verification/IrBuilder.Construction.cs#L24-L43) | `ResultFactoryArgument` 显式传 `raw: null` 致外部无参构造静默失败，且 `var body = ctx;` 未清除 `ConstrainedType`/`Receiver` | 重置瞬态字段并改用 `LowerInvocation` 复用完整路径 |
| `P1-V8` | [IrBuilder.ControlFlow.cs](../src/SharpJs.Compiler/Ir/Verification/IrBuilder.ControlFlow.cs#L81-L94) | `IrBranchCmp` 将 `Int32` 与 `NativeInt`（如 `ldlen`）混合比较退化为 `StackType.Object`，导致 `blt.un` 等无符号比较丢失无符号语义 | `Int32`/`NativeInt` 组合按 ECMA-335 归并为 `NativeInt`（或 `Int32`） |
| `P1-V9` | [IrBuilder.CoreOperations.cs](../src/SharpJs.Compiler/Ir/Verification/IrBuilder.CoreOperations.cs#L20-L26) | `constrained. Nullable<TEnum>` 调 `Object.ToString()` 缺失 `EnumTable`，无法格式化枚举成员名 | 检测到 `payload` 为枚举时补传 `EnumTable` 或走 `EnumToString` |
| `P1-V10` | [IrBuilder.Elements.cs](../src/SharpJs.Compiler/Ir/Verification/IrBuilder.Elements.cs#L17-L90)、[IrBuilder.Elements.cs](../src/SharpJs.Compiler/Ir/Verification/IrBuilder.Elements.cs#L191-L205) | (1) `ldind.ref`/`ldelem.ref` 丢 `ExactType`，`ref IDisposable`/`IDisposable[]` 绕过 `CollectionDispose`；(2) 交错数组元素非 `IsNamed`，`HasReferenceElements` 错判 `false`；(3) 原生指针 `ldflda` 产 `ManagedRef` 而非 `NativeInt` 字节偏移，破坏 `&p->Field + 1` | 保留解引用/数组元素 `ExactType`；`ArrayLayout` 纳入数组元素；原生指针 `ldflda` 产出 `NativeInt` |
| `P1-V11` | [IrBuilder.ExpressionTrees.cs](../src/SharpJs.Compiler/Ir/Verification/IrBuilder.ExpressionTrees.cs#L35-L38)、[IrBuilder.Fields.cs](../src/SharpJs.Compiler/Ir/Verification/IrBuilder.Fields.cs#L112-L157) | (1) 表达式树实例调用将结构体接收者压成 `StackType.Object`；(2) `stfld`/`ldflda`/非模块 `ldsflda` 漏传 `Formatter` 丢枚举底层编组；(3) `ldsflda`/`ldflda`/`ldelema` 漏标结构体 `isStruct: true` | 改用 `PushTreeOperand`、`MarshallingTable.Storage(..., ctx.Formatter)` 并补全 `isStruct` |
| `P1-V12` | [IrBuilder.Memory.cs](../src/SharpJs.Compiler/Ir/Verification/IrBuilder.Memory.cs#L84-L95)、[IrBuilder.Stack.cs](../src/SharpJs.Compiler/Ir/Verification/IrBuilder.Stack.cs#L158-L159) | `calli` 丢弃 `NeedsValueCopy`/`CloneReturn`/`ValueStorage`；`ArgumentCount` 未排除 `HasExplicitThis`，`HASTHIS \| EXPLICITTHIS` 签名弹栈错位 | 保留 `copy` 与 `ValueStorage`；`ArgumentCount` 改为 `IsInstance && !HasExplicitThis` |
| `P1-V13` | [IrBuilder.TypeSystem.cs](../src/SharpJs.Compiler/Ir/Verification/IrBuilder.TypeSystem.cs#L86-L149)、[IrBuilder.Web.cs](../src/SharpJs.Compiler/Ir/Verification/IrBuilder.Web.cs#L74-L78) | (1) `unbox.any` 手写 `isStruct` 漏排 `decimal`/`Int128`/`DateTime`/`BigInt`；(2) `LoadToken` 用调用方 `Mvid` + 原始 token 破坏跨程序集句柄相等且违反确定性契约；(3) `LowerWebMember` 漏 `NeedsValueCopy`/`CloneReturn` | 统一走 `NeedsValueCopy`/`StorageStack`；句柄键改用定义程序集与规范签名 |
| `P1-V14` | [MemoryLayout.cs](../src/SharpJs.Compiler/Ir/Verification/MemoryLayout.cs#L84-L111) | 含 GC 引用字段的 `Sequential` 结构体（实测 .NET 11 `Unsafe.SizeOf<AutoRef>() == 16`）被误按顺序布局算作 `24`；且漏检 `IsReferenceImage` 与泛型实参个数匹配 | 检测到 `ContainsManagedReferences != false` 按 `AutoLayout` 处理并补全引用映像/元数校验 |
| `P1-V15` | [HighLevelStatements.cs](../src/SharpJs.Compiler/Ir/Decompiler/HighLevelStatements.cs#L182-L185)、[ILAstCalls.cs](../src/SharpJs.Compiler/Ir/Decompiler/ILAstCalls.cs#L393-L433)、[ILAstExpressions.cs](../src/SharpJs.Compiler/Ir/Decompiler/ILAstExpressions.cs#L78-L98) | (1) 含 `Deconstruct` 的块直调未受保护的 `Upstream.Run`，绕过结构体拷贝保护与 RVA Span 守卫；(2) `LdFlda + BoundRuntimeCall` 表达式写入早退绕过 RHS 暂存；(3) `VisitLdLoca` 漏匹配嵌套 `delayex.ldflda` | 仅在安全块跑解构恢复；统一表达式赋值 RHS 快照；补全嵌套 `LdFlda` 匹配 |
| `P1-V16` | [ILAstExpressionTrees.cs](../src/SharpJs.Compiler/Ir/Decompiler/ILAstExpressionTrees.cs#L58-L80)、[ILAstRegions.cs](../src/SharpJs.Compiler/Ir/Decompiler/ILAstRegions.cs#L286-L310)、[ILAstResources.cs](../src/SharpJs.Compiler/Ir/Decompiler/ILAstResources.cs#L65-L90) | (1) 表达式树移位右操作数 `int` 污染无符号判定（`0x8000_0000u >> s` 错发带符号右移）；(2) `SwitchContinuation` 忽略分支内部 `break` 致控制流错落入后续语句；(3) 泛型 `using (T)` 闭合为引用类型时因开放 `IsReferenceType == null` 漏判空 | 移位只看左操作数；检查/重写分支内未嵌套 `break`；按闭合类型判定是否需空保护 |
| `P1-V17` | [ILAstStatements.cs](../src/SharpJs.Compiler/Ir/Decompiler/ILAstStatements.cs#L122-L294)、[ILAstSwitch.cs](../src/SharpJs.Compiler/Ir/Decompiler/ILAstSwitch.cs#L10-L30) | (1) 常量折叠 `IfInstruction` 跳过含 `TryInstruction` 死分支引发 `missing handler` 崩溃；(2) `Leave(Switch)` 绕过 `Return()` 漏 `bool -> i4`；(3) `SharedTail` 未校验自然落出路径及 `dispatchDepth == 0`；(4) `Selector` 用 `Lazy` 拒绝 `switch (await ...)`（异步迭代器 `SJS0010`） | 含 `Try` 禁折叠；抽取 `NormalizeReturn`；收紧 `SharedTail`；`Selector` 改用 `Read(prefix)` |
| `P1-V18` | [ILAstTranslation.cs](../src/SharpJs.Compiler/Ir/Decompiler/ILAstTranslation.cs#L203-L241)、[ILSpyValueTransforms.cs](../src/SharpJs.Compiler/Ir/Decompiler/ILSpyValueTransforms.cs#L111-L134)、[RecoveredBody.cs](../src/SharpJs.Compiler/Ir/Decompiler/RecoveredBody.cs#L101-L116)、[RecoveredStateMachine.cs](../src/SharpJs.Compiler/Ir/Decompiler/RecoveredStateMachine.cs#L144-L160)、[ShapeProjection.cs](../src/SharpJs.Compiler/Ir/Decompiler/ShapeProjection.cs#L278-L296) | (1) 共享 `ILVariable` 覆盖 `AddressCount`/`StoreCount`；(2) `ArrayWrites` 遇重复/越界写抛 `InvalidOperationException`；(3) `AsyncIterator` 漏 `SuspendAwaiter`；(4) `CleanupCalls` 绝对/相对深度错配致嵌套清理块恢复失败；(5) `ShapeProjection` 拒跨程序集继承且未核对程序集防令牌碰撞 | 累加计数；非递增/越界下标截断收集；放宽 `!= Iterator`；对齐清理深度；校验 `ILSpyImageResolver.Matches` |
| `P1-V19` | [DeclareVariables.cs](../src/SharpJs.Compiler/Ir/ILAst/Analysis/DeclareVariables.cs#L47-L53)、[EnumeratorRecovery.Projection.cs](../src/SharpJs.Compiler/Ir/ILAst/Recovery/EnumeratorRecovery.Projection.cs#L43-L46)、[CopyPropagation.cs](../src/SharpJs.Compiler/Ir/ILAst/Transforms/CopyPropagation.cs#L390-L484) | (1) `DeclareVariables` 未沿父链归属 lambda 嵌套 `ContainerValue` 内的 `Merge` 临时量，递归调用共享状态；(2) `MoveSource` 仅对 `next.Value` 判重排，漏 WAW 写后写反转；(3) `StoredAddress` 对 `ref MyClass` 字段延迟重读，重绑定后读新对象且推迟 NRE | 沿父链找最内层 lambda；改 `MayReorder(source, next)`；限定 `ReceiverIsValueType: true` |
| `P1-V20` | [NumericConversion.cs](../src/SharpJs.Compiler/Ir/NumericConversion.cs#L68-L79) | 无符号整数转 `Single`（表达式树/泛型数学）仅返回 `IrConvKind.RUn`（`Float64`），丢失 `Math.fround` 单精度舍入（如 `(float)16777217u` 得 `16777217` 而非 `16777216f`） | 扩展返回模型支持无符号转 `Single` 的 `RUn + R4` 两步舍入 |

#### C. 编译器：Emit（9 项）

| 编号 | 位置 | 缺陷与触发路径 | 修复方向 |
| --- | --- | --- | --- |
| `P1-E1` | [JsEmitter.Calls.cs](../src/SharpJs.Compiler/Emit/Expressions/JsEmitter.Calls.cs#L191-L195) | `InvocationAdapter` 短路透传模块函数仅比参数个数，未检 `boundary` 与 `module.Web` 编组兼容，委托逆变（`[Chunk] void M(object)` 绑 `Action<int[]>`）跳过 `AdoptArray` | 仅当逐参入站及出站 `MarshalSpec` 兼容时才短路 |
| `P1-E2` | [StructuredExpressionLowerer.Nullable.cs](../src/SharpJs.Compiler/Emit/Expressions/StructuredExpressionLowerer.Nullable.cs#L53-L59) | `LiftedComparison` 等值短路漏判 `positive == true`，取反等值错译为 `a !== b`（对 `(null, 5)` 错返回 `true`） | 收紧条件为 `if (positive && comparison.Kind == IrCmpKind.Eq && ...)` |
| `P1-E3` | [StructuredExpressionLowerer.cs](../src/SharpJs.Compiler/Emit/Expressions/StructuredExpressionLowerer.cs#L263-L265) | `DirectStorage` 下 `BoundStoreIndirect` 漏 `ValueKind.Boolean` 转换，`ref bool` 写入数字 `1`/`0` 而非 JS `boolean` | 与相邻 `BoundStoreField` 共用 `ExpressionUse.Boolean` 分发 |
| `P1-E4` | [ModuleImports.cs](../src/SharpJs.Compiler/Emit/Imports/ModuleImports.cs#L140-L145)、[ModuleImports.cs](../src/SharpJs.Compiler/Emit/Imports/ModuleImports.cs#L173-L175) | 同模块 `AddPeer` 提前返回未记入 `_uses`，导致 `ReferencedOnlyBy` 忽略同模块其他调用方并误裁剪 `required` 符号 | 同模块调用同样记录引用调用方 |
| `P1-E5` | [ModulePruning.cs](../src/SharpJs.Compiler/Emit/Imports/ModulePruning.cs#L28-L56) | `PruneTypes` 忽略 `HasTopLevelAwait`、外部具名导入且不传递传播 `effects`，可误删含初始化副作用的 `import` | 与 `PruneDependencies` 共享副作用集合与 BFS 传递闭包 |
| `P1-E6` | [EmissionSession.Planning.cs](../src/SharpJs.Compiler/Emit/Modules/EmissionSession.Planning.cs#L64-L71) | 过滤 producer 文件仅检查 `file[0]`，若同输出文件内 `file[1..]` 有可达成员会被整文件跳过漏发 | 改为 `file.Any(...)` 检查文件内全部 `ModuleRecord` |
| `P1-E7` | [JsEmitter.Overloads.cs](../src/SharpJs.Compiler/Emit/Modules/JsEmitter.Overloads.cs#L28-L45) | `OverloadDispatcher` 硬编码参数名 `hash`/`...args`，遮蔽同模块中 `JsName` 恰为 `hash` 或 `args` 的重载目标 | 使用 `JsNameScope` 预先保留所有 `group.Cases` 目标名再分配参数名 |
| `P1-E8` | [ModuleGraph.Initializers.cs](../src/SharpJs.Compiler/Emit/Modules/ModuleGraph.Initializers.cs#L106-L168) | `InitializerTrace` 忽略 `ClassDeclaration.SuperClass` 与 `super()`，环内构造派生类时漏检基类构造对词法 `let` 的 TDZ 读取 | 在 `NewExpression`/`Invoke` 中沿 `SuperClass` 追踪基类构造器与实例字段初值 |
| `P1-E9` | [TypeMemberNames.cs](../src/SharpJs.Compiler/Emit/TypeMemberNames.cs#L94-L152)、[EmissionSession.InternalTypes.cs](../src/SharpJs.Compiler/Emit/Types/EmissionSession.InternalTypes.cs#L71-L110)、[EmissionSession.InternalTypes.cs](../src/SharpJs.Compiler/Emit/Types/EmissionSession.InternalTypes.cs#L299-L323) | (1) 派生 `.ctor` 未避让基类实例字段且未保留 `toJSON`/`$ensureInitialized` 等合成成员名；(2) `StaticBlock` + `SharedInitializer` 漏登记 `RuntimeOp.TypeInitializationError`；(3) 消歧后的内部类名 `jsClass` 未在方法形参作用域保留，可被参数遮蔽 | `TypeMemberNames` 统一保留基类非构造实例名及所有合成成员；`SharedInitializer` 补登辅助函数；延后或保护最终 `jsClass` |

#### D. 运行时 BCL 与 Interop（16 项，均对照 .NET 11 CoreCLR 实测确认）

| 编号 | 位置 | 缺陷与实测对比 | 修复方向 |
| --- | --- | --- | --- |
| `P1-B1` | [JsRuntime.Bcl.cs](../src/SharpJs.BCL/Interop/JsRuntime.Bcl.cs#L52-L53) | `UtcMilliseconds` 直接调 `Date.UTC`，公元 1–99 年受 ECMAScript 自动 `+1900` 规则影响偏移 1900 年（同文件 `UtcDayOfWeek`/`UtcDayOfYear` 已规避） | 对 `year < 100` 走 `year + 400` 再减 400 格里高利年毫秒数 `12622780800000` |
| `P1-B2` | [JsRuntime.Strings.cs](../src/SharpJs.BCL/Interop/JsRuntime.Strings.cs#L36-L37) | `ReplaceAll` 传字符串给 JS `replaceAll`，会解析 `$$`/`$&`/`$'` 特殊模式（`"abc".Replace("b", "$$")` 错得 `"a$c"`） | 改为函数形式 `(__arg1).replaceAll(__arg2, () => __arg3 ?? "")` |
| `P1-B3` | [ArrayModule.Copy.cs](../src/SharpJs.BCL/module/ArrayModule.Copy.cs#L211-L213) | `InitializeArray` 硬编码判 `"System.Boolean[]"`，多维 `bool[,]`（`"System.Boolean[,]"`）初始化抛 `ArgumentException` | 复用 `ArrayModule.IsBooleanArray(array)` |
| `P1-B4` | [CollectionModule.Enumeration.cs](../src/SharpJs.BCL/module/CollectionModule.Enumeration.cs#L72-L99) | `IEnumerable<T>` 与 `IEnumerable` 共用入口，使 `((IEnumerable<int>)arr).GetEnumerator() is IDisposable` 返回 `false`（.NET 11 实测为 `True`，非泛型为 `False`） | 拆分泛型/非泛型入口，仅非泛型数组枚举器不登记 `IDisposable` |
| `P1-B5` | [CollectionModule.Sort.cs](../src/SharpJs.BCL/module/CollectionModule.Sort.cs#L21-L33) | 非泛型 `Array.Sort(Array)` 与 `object[]` 排序未分发 `IComparable.CompareTo`，对实现 `IComparable` 的对象/结构体或装箱数组直接抛 `ArgumentException` | 在 `DefaultCompare` 的 `"object"` 分支查 `IComparable::CompareTo` 与装箱比较兜底 |
| `P1-B6` | [CollectionModule.cs](../src/SharpJs.BCL/module/CollectionModule.cs#L239-L245)、[CollectionModule.cs](../src/SharpJs.BCL/module/CollectionModule.cs#L326-L338) | (1) `CarrierSetItem` 跳过协变类型检查与结构体值复制；(2) `CarrierCopyTo` 忽略 `Stack`/`Queue`/`ConcurrentBag` 的 `Buffer`（静默复制 0 项）且漏值到引用数组装箱 | 统一经由 `ArrayModule.StoreElement` 与 `ArrayModule.Copy5` 并补齐 `Buffer` 支路 |
| `P1-B7` | [CollectionsMarshalModule.cs](../src/SharpJs.BCL/module/CollectionsMarshalModule.cs#L47-L51) | `SetCount` 扩容后未调 `GrowList`，`Capacity` 仍为 0（.NET 11 实测 `Count=5, Capacity=5`） | `count > previous` 时调 `CollectionModule.GrowList(list, count)` |
| `P1-B8` | [DefaultInterpolatedStringHandlerModule.cs](../src/SharpJs.BCL/module/DefaultInterpolatedStringHandlerModule.cs#L70-L85)、[RuntimeModule.TypeSystem.cs](../src/SharpJs.BCL/module/RuntimeModule.TypeSystem.cs#L87-L111)、[RuntimeModule.Values.cs](../src/SharpJs.BCL/module/RuntimeModule.Values.cs#L43-L90) | (1) `$"{12.3m:F2}"` 静默忽略 `Decimal` 格式串；(2) `((object)1.23m).ToString()` 经 `PrimitiveText` 输出 `"123,0,0,131072"`；(3) `FieldEquals`/`ScalarEquals` 未归一化 `uint`/`ulong` 符号位模式 | 补 `Decimal` 格式路由与 `PrimitiveText` 分支；比较前统一基元载荷归一化 |
| `P1-B9` | [DynamicModule.Access.cs](../src/SharpJs.BCL/module/DynamicModule.Access.cs#L34-L40)、[DynamicModule.cs](../src/SharpJs.BCL/module/DynamicModule.cs#L45-L65)、[DynamicModule.cs](../src/SharpJs.BCL/module/DynamicModule.cs#L137-L147) | `((dynamic)"abc")[10]` 越界静默返 0 且丢 `Char` 标签；`DynamicUnary` 缺 `long.MinValue` 溢出/回绕与 `UnaryPlus` 校验；`ulong` 运算返未装箱有符号 `bigint` 丢失无符号身份 | 索引补边界与 `Char` 装箱；宽整数取负补 64 位截断/溢出；保留无符号装箱标签 |
| `P1-B10` | [ExceptionModule.Constructors.cs](../src/SharpJs.BCL/module/ExceptionModule.Constructors.cs#L166-L237) | `message == null` 时将 `error.message` 覆写为 `null`，导致 `new ArgumentOutOfRangeException("p", (string?)null).Message` 返回 `null`（.NET 11 实测返回默认消息加 `(Parameter 'p')`） | 保留默认消息并执行 `FormatExceptionMessage` 与附加字段拼接 |
| `P1-B11` | [JsonSerializerModule.cs](../src/SharpJs.BCL/module/JsonSerializerModule.cs#L23-L59)、[KeyCollectionModule.cs](../src/SharpJs.BCL/module/KeyCollectionModule.cs#L127-L138) | (1) `List<byte>` 误判为 `byte[]` 输出 Base64（.NET 11 实测 `[1,2]`）；(2) 装箱 `char` 输出 `97` 而非 `"a"`，且 `HashSet`/`ReadOnlyCollection` 经 `ReadValues` 丢 `ElementBox`；(3) 字典经 `Object.keys` 将数字键重排至前（.NET 11 实测 `{"b":1,"2":2}`） | 仅 `TypedArray` 字节数组走 Base64；补 `Char` 与集合元素标签；按字典槽序直接序列化 |
| `P1-B12` | [ListT1Module.cs](../src/SharpJs.BCL/module/ListT1Module.cs#L91-L107)、[PathModule.cs](../src/SharpJs.BCL/module/PathModule.cs#L36-L43)、[RegexModule.Pattern.cs](../src/SharpJs.BCL/module/RegexModule.Pattern.cs#L90-L96) | (1) `list.AddRange(list.AsReadOnly())` 抛并发修改异常（.NET 11 正常完成）；(2) `Path.Join("a", "", "", "b")` 返回 `"a//b"`（.NET 11 为 `"a/b"`）；(3) 正则字符类首字符 `]`（`"[]]"`/`"[^]]"`）被误作闭合括号 | `StrictEquals(list, source)`；`Join` 判空串早退；字符类首 `]` 转义为 `\\]` |
| `P1-B13` | [TimeSpanFormatModule.cs](../src/SharpJs.BCL/module/TimeSpanFormatModule.cs#L33-L58)、[UnsafeModule.References.cs](../src/SharpJs.BCL/module/UnsafeModule.References.cs#L149-L157) | (1) `double ticks = value.Ticks` 丢失 `> 2^53` 精度（`TimeSpan.MaxValue` 尾数失真）；(2) `UnsafeModule.Transfer` 对无 `set` 方法的结构体 `this` 硬调 `"set"` 抛 `TypeError` | `Render` 全程用 `ulong`/`bigint` 整除取模；`Transfer` 对结构体 `this` 走 `RuntimeModule.Clone` 原位写回 |
| `P1-B14` | [TaskModule.Iteration.cs](../src/SharpJs.BCL/module/TaskModule.Iteration.cs#L164-L169)、[TaskModule.Sources.cs](../src/SharpJs.BCL/module/TaskModule.Sources.cs#L100-L114)、[TaskModule.cs](../src/SharpJs.BCL/module/TaskModule.cs#L258-L266) | (1) `CloseAsyncCursor` 无条件调可选 `AsyncIterator.return()` 抛 `TypeError`；(2) `ValueTaskAwaiter.(Unsafe)OnCompleted(null)` 在 `IValueTaskSource` 路径漏立即抛 `ArgumentNullException`；(3) `Task.CompletedTask` 每次新建 Promise 破坏引用身份 | 判存在再调 `return()`；空校验前置；缓存 `_completedTask` 单例 |
| `P1-B15` | [MemoryMappedFileModule.cs](../src/SharpJs.BCL/module/MemoryMappedFileModule.cs#L34-L57)、[MemoryModule.cs](../src/SharpJs.BCL/module/MemoryModule.cs#L34-L48)、[MemoryModule.cs](../src/SharpJs.BCL/module/MemoryModule.cs#L298-L322) | (1) `CreateFromFile` 未校验 `stream.Handle.Access` 权限（.NET 11 抛 `UnauthorizedAccessException`）；(2) `fixed` 复用 `NativeMemory` 区域因 `Pinned == false` 退出时不释放帧标记，滞留至方法结束并放行 UAF | 补权限校验；分离 `Pin` 帧标志与 `MemoryRegion.Pinned` |
| `P1-B16` | [WorkerModule.cs](../src/SharpJs.BCL/module/WorkerModule.cs#L48-L49)、[HttpClientModule.cs](../src/SharpJs.BCL/module/HttpClientModule.cs#L99-L118)、[TimerModule.cs](../src/SharpJs.BCL/module/TimerModule.cs#L52-L58)、[DeflateStreamModule.Decoder.cs](../src/SharpJs.BCL/module/DeflateStreamModule.Decoder.cs#L219-L223) | (1) `runtime.install()` 前导入模块再 `load()` 令 `.cctor` 双执行；(2) `HttpClient` `AbortSignal.Any` 堆积且非 2xx 未取消正文流；(3) `Timer` 休眠后 `now + 1` 连发；(4) `Deflate` 最终块 `written > 0` 跳过 seek 回退 | 禁止静默重跑 `Startup`；改可清理 `AbortController` 并取消非 2xx 流；改为 `now + Period`；移除 `written == 0` 条件 |

#### E. Analyzer / NodeHost / SharpJs.Web / WebIDL.Generator（10 项）

| 编号 | 位置 | 缺陷与触发路径 | 修复方向 |
| --- | --- | --- | --- |
| `P1-T1` | [ModuleContractAnalyzer.BlockedApis.cs](../src/SharpJs.Analyzer/ModuleContractAnalyzer.BlockedApis.cs#L112-L118)、[TaskCompletionAnalysis.cs](../src/SharpJs.Analyzer/TaskCompletionAnalysis.cs#L199-L246) | (1) 解构赋值 `(obj.Prop, x) = ...` 左值误判为只读，漏检被禁用 `SetMethod`；(2) `(cond ? ref t1 : ref t2) = uncompleted;` 未沿 `IConditionalOperation` 排除逃逸且 `locations[id] = default` 使赋值成为空操作，误放行未完成 `t1.Result` | 穿透 `ITupleOperation` 与 `IConditionalOperation` 等 `ref` 透传节点 |
| `P1-T2` | [NodeHostClient.cs](../src/SharpJs.NodeHost/NodeHostClient.cs#L105-L172)、[NodeHostClient.cs](../src/SharpJs.NodeHost/NodeHostClient.cs#L204-L212) | `try/finally` 仅包 `RunEventLoop()` 未覆盖 L113-152 初始化阶段，初始化抛异常叠取消时泄漏 `SynchronizationContext` 并触发已销毁上下文 `Post` 竞态 | 将 `try/finally` 扩大至发布 `activeRuntime`/`activeSyncContext` 之后全程 |
| `P1-W1` | [ArrayConversions.cs](../src/SharpJs.Web/ArrayConversions.cs#L31-L44)、[ArrayBuffer.cs](../src/SharpJs.Web/internal/ArrayBuffer.cs#L70-L83)、[ArrayBuffer.cs](../src/SharpJs.Web/internal/ArrayBuffer.cs#L421) | (1) `CopyFrom(IEnumerable)`/`CopyToList` 缺 `null` 保护致隐式转换崩溃；(2) 12 个 `TypedArray` 同声明 `(IEnumerable<T>)` 与 `(IArrayBufferView)`，跨兄弟类型构造（如 `new Uint8Array(uint8ClampedArray)`）触发 `CS0121`，且 `new Int32Array(dataView)` 静默产出空数组 | 补 `null` 早退；将视图构造从 `IArrayBufferView` 收窄为独立 `ITypedArray` 契约 |
| `P1-W2` | [Array.cs](../src/SharpJs.Web/internal/Array.cs#L129-L696)、[Console.cs](../src/SharpJs.Web/internal/Console.cs#L44-L184)、[Date.cs](../src/SharpJs.Web/internal/Date.cs#L37-L474)、[Number.cs](../src/SharpJs.Web/internal/Number.cs#L181-L287)、[RegExp.cs](../src/SharpJs.Web/internal/RegExp.cs#L169-L173)、[BigInt.cs](../src/SharpJs.Web/internal/BigInt.cs#L62-L63)、[Global.cs](../src/SharpJs.Web/internal/Global.cs#L174-L175) | **系统性缺陷**：大量 `[Wire]` API 用 C# `= null` / `= default` 建模 JS 可选参数，省略时向 JS 传 `null` 而非 `undefined`：`Number.ToPrecision()`/`ToLocaleString(loc)`/`Sort(null)`/`RegExp.Compile(p, null)` 直接抛 `RangeError`/`TypeError`/`SyntaxError`；`Date(y, m)`/`SetFullYear`/`Slice`/`Splice`/`ToExponential()` 经 `ToNumber(null) === 0` 错算；`Console.Time()`/`Count()`/`Join(null)`/`SymbolValue()` 变成 `"null"` | 拆分独立无参/短参数 `[Wire]` 重载，或在绑定层将省略参数显式降级为 `void 0` |
| `P1-W3` | [Error.cs](../src/SharpJs.Web/internal/Error.cs#L54-L55)、[Error.cs](../src/SharpJs.Web/internal/Error.cs#L333-L347) | `Error.Message` 用 `new` 隐藏而非 `override`，`catch (Exception ex)` 绕过 `[Wire("message")]`；`AggregateError(errors, message = null)` 与 `(errors, options)` 在传 `null` 时 `CS0121` 歧义且单参传 `"null"` | 改为 `public extern override string Message`；拆分无默认值 `AggregateError(errors)` 重载 |
| `P1-W4` | [Intl.cs](../src/SharpJs.Web/internal/Intl.cs#L1007-L1012)、[Intl.cs](../src/SharpJs.Web/internal/Intl.cs#L1105-L1114) | `LocaleWeekInfo.FirstDay` / `Weekend` 声明为 `string`/`string[]`，而 ECMA-402 `getWeekInfo()` 返回 `number` / `number[]`（1–7）；`Locale.GetTimeZones()` 无 region 时返回 `undefined` 却标为非空 `string[]` | 修正为 `Number` / `Number[]`（并补 `MinimalDays`）及 `string[]?` |
| `P1-W5` | [Promise.cs](../src/SharpJs.Web/internal/Promise.cs#L60-L1484)、[Reflect.cs](../src/SharpJs.Web/internal/Reflect.cs#L28-L64) | (1) `IPromise`/`Promise<T>` 的 `Then`/`Try` 缺 `Func<Promise>`/`Func<Promise<T>>` 桥接重载，C# 推断出嵌套 `IPromise<Promise<T>>` 与 JS 展平不符；(2) `Reflect.Apply`/`Construct` 绑定 `IEnumerable<object?>` 直接映射 JS `ArrayLike`，传入 LINQ/迭代器/HashSet 时 `length === undefined` 静默丢全部实参 | 补全具体 `Promise` 返回重载；`Reflect` 限制为数组/`IArray` 或先展开为 JS 数组 |
| `P1-G1` | [WebIdlTypeMapper.cs](../src/SharpJs.WebIDL.Generator/WebIdlTypeMapper.cs#L165-L292) | (1) `hasVoidLikePart = parts.Length != concreteParts.Length` 在 `.Distinct()` 后比较，使 `(DOMString or USVString)` 等同构联合被错生成为 `string?`；(2) L289 盲目拼 `?` 产出 `T??`；(3) `qualifyForAlias` 路径将 `"undefined"` 哨兵泄漏为 `"SharpJs.Web.undefined"` | 用 `parts.Any(IsVoidLikeType)` 判空分支；先归一 `"undefined"` 再去重 `?` |
| `P1-G2` | [PreviewBindingEmitter.Parameters.cs](../src/SharpJs.WebIDL.Generator/PreviewBindingEmitter.Parameters.cs#L28-L181)、[PreviewBindingEmitter.Unions.cs](../src/SharpJs.WebIDL.Generator/PreviewBindingEmitter.Unions.cs#L149-L184) | (1) `AddNumericSuffix` 对 `Infinity` 拼出非法标识符 `double.PositiveInfinityd/f`；(2) `EmitUnionTailOverloads` 未去重/过滤 `undefined` 产出重复签名 `CS0111`；(3) `SupportsImplicitConversion` 剥 `[]` 后按 `I[A-Z]` 误判 `IBufferSource[]` 为接口，致 `CollectionBuilder.Create` 缺隐式转换编译失败 | 仅对纯数字字面量加后缀；尾参复用联合过滤去重；基于显式元数据识别接口且放行所有 `T[]` |
| `P1-G3` | [BindingDocumentationCatalog.cs](../src/SharpJs.WebIDL.Generator/BindingDocumentationCatalog.cs#L106-L119)、[PreviewBindingEmitter.Collections.cs](../src/SharpJs.WebIDL.Generator/PreviewBindingEmitter.Collections.cs#L22-L28)、[PreviewBindingEmitter.InterfaceCache.cs](../src/SharpJs.WebIDL.Generator/PreviewBindingEmitter.InterfaceCache.cs#L12-L128)、[PreviewBindingEmitter.Interfaces.cs](../src/SharpJs.WebIDL.Generator/PreviewBindingEmitter.Interfaces.cs#L224-L241)、[PreviewBindingEmitter.Members.cs](../src/SharpJs.WebIDL.Generator/PreviewBindingEmitter.Members.cs#L187-L249) | (1) 数组嵌套文档丢 `nullable`/`generic`；(2) `EmitAsyncIterableMember` 丢 `= default`/`params` 与模板不匹配；(3) `Mixin`/`includes` 仅同命名空间匹配致跨规范成员静默缺失；(4) `EmitConst` 传 `OwnerName` 丢 `LegacyNamespace`；(5) `Indexer` 仅靠全局布尔配对致不同键 `setter` 丢失 | 逐项对齐缓存/成员/命名空间与按键类型分组的 `IndexerInfo` |

---

### 1.3 ℹ️ P2 级稳健性与边界缺陷（精选 26 项）

- **编译器前端与元数据**：[Compiler.cs](../src/SharpJs.Compiler/Compiler.cs#L73-L88) 构造失败泄漏 PDB 流；[AssemblySet.cs](../src/SharpJs.Compiler/Metadata/AssemblySet.cs#L144-L169) / [Naming.cs](../src/SharpJs.Compiler/Metadata/Naming.cs#L31-L37) / [TypeFacts.cs](../src/SharpJs.Compiler/Metadata/TypeFacts.cs#L129-L130) 畸形元数据循环无防环深度致 `StackOverflowException`；[CompilerGeneratedName.cs](../src/SharpJs.Compiler/Metadata/CompilerGeneratedName.cs#L212-L218) 显式泛型接口自动属性支持字段误截断；[DynamicCallLayout.cs](../src/SharpJs.Compiler/Metadata/DynamicCallLayout.cs#L81-L86) 不支持可选 `decimal` 默认参数；[LoadedAssembly.cs](../src/SharpJs.Compiler/Metadata/LoadedAssembly.cs#L160-L173) `FindExportedType` 未过滤嵌套 `ExportedType`；[ModuleDeclaration.cs](../src/SharpJs.Compiler/Metadata/ModuleDeclaration.cs#L42-L47) 属性 `[Wire("")]`/`[Wire("123")]` 拼 `get_` 绕过 `SJS0014`；[TokenResolver.cs](../src/SharpJs.Compiler/Metadata/TokenResolver.cs#L9-L45) 缺 `HandleKind.StandaloneSignature` 分支；[TypeFacts.cs](../src/SharpJs.Compiler/Metadata/TypeFacts.cs#L173-L210) `AssignableDeclarations` `preserveParameters` 去重丢开放声明上下文；[TypeVariance.cs](../src/SharpJs.Compiler/Metadata/TypeVariance.cs#L64-L77) `System.ValueType` 目标遗漏基元来源；[SignatureTemplate.cs](../src/SharpJs.Compiler/Bindings/SignatureTemplate.cs#L128-L132) 推断声明类型变量未递归嵌套泛型实参。
- **编译器可达性、IR 与 Emit**：[ReachabilityAnalyzer.Closure.cs](../src/SharpJs.Compiler/Reachability/ReachabilityAnalyzer.Closure.cs#L43-L60) 框架字段漏默认工厂且 `RecordConstructedDefault` 缺跨模块边；[ReachabilityAnalyzer.Tasks.cs](../src/SharpJs.Compiler/Reachability/ReachabilityAnalyzer.Tasks.cs#L85-L94) `VerifyTaskResults` 漏 `AsyncIterator` 致异步迭代器内合法 `t.Result` 误报；[ReachabilityAnalyzer.cs](../src/SharpJs.Compiler/Reachability/ReachabilityAnalyzer.cs#L192-L224) `Include()` 仅加布局且队列空时跳过 `DiscoverDynamicMembers`；[IrBuilder.Collections.cs](../src/SharpJs.Compiler/Ir/Verification/IrBuilder.Collections.cs#L24-L32) `ldvirtftn` 创建 `IDisposable.Dispose` 委托绕过游标协议；[IrBuilder.Instructions.cs](../src/SharpJs.Compiler/Ir/Verification/IrBuilder.Instructions.cs#L194-L199) 与 [IrBuilder.Memory.cs](../src/SharpJs.Compiler/Ir/Verification/IrBuilder.Memory.cs#L59-L66) `this` 引用与 `refanyval` 漏填 `ValueStorage`；[IrBuilder.Verification.cs](../src/SharpJs.Compiler/Ir/Verification/IrBuilder.Verification.cs#L138-L139) 未检查索引 `blockIdByOffset[region.FilterOffset]`；[ILAstStatements.cs](../src/SharpJs.Compiler/Ir/Decompiler/ILAstStatements.cs#L338-L417) `For` 增量块漏语句节点及 `VisitTryFault` 漏 `recovery == null` 守卫；[ILSpyPortableSymbols.cs](../src/SharpJs.Compiler/Ir/Decompiler/ILSpyPortableSymbols.cs#L53-L72) 槽复用首命中早退；[ILSpySignature.cs](../src/SharpJs.Compiler/Ir/Decompiler/ILSpySignature.cs#L66-L78) `LoadField` 缺 `asOwner: true` 且硬编码 `ReceiverIsValueType: false`；[ILVariable.cs](../src/SharpJs.Compiler/Ir/ILAst/Model/ILVariable.cs#L44-L45) `StableObject` 漏检查 `!WrittenByCapture`；[JsEmitter.Numeric.cs](../src/SharpJs.Compiler/Emit/Expressions/JsEmitter.Numeric.cs#L38-L73) `NativeInt` 取负/乘法未消 `-0`；[ModulePruning.cs](../src/SharpJs.Compiler/Emit/Imports/ModulePruning.cs#L215-L217) 全入口模块提前返回跳过 `TrimIteratorAdapters`；[ModuleGraph.Initializers.cs](../src/SharpJs.Compiler/Emit/Modules/ModuleGraph.Initializers.cs#L80-L135) 与 [ModuleGraph.Links.cs](../src/SharpJs.Compiler/Emit/Modules/ModuleGraph.Links.cs#L78-L94) 语句标签/外部再导出误记；[SourceMapWriter.cs](../src/SharpJs.Compiler/Emit/Output/SourceMapWriter.cs#L36-L115) 跨盘符路径碰撞与前导换行偏移；[JsEmitter.Reflection.cs](../src/SharpJs.Compiler/Emit/Modules/JsEmitter.Reflection.cs#L67-L125) 动态清单资源误打包 CoreLib 资源。
- **BCL / WASM / 工具 / Web**：[ArrayModule.Copy.cs](../src/SharpJs.BCL/module/ArrayModule.Copy.cs#L132-L133) `ArraySource` 未判 `_arraySources == null`；[CultureInfoModule.cs](../src/SharpJs.BCL/module/CultureInfoModule.cs#L41-L49) `DateTimeFormatInfo.GetFormat(typeof(NumberFormatInfo))` 抛 `NotSupportedException`（.NET 11 实测返 `null`）；[DateTimeModule.Format.cs](../src/SharpJs.BCL/module/DateTimeModule.Format.cs#L60-L70) `HasDayNumber` 未跳引号/转义；[MemoryModule.cs](../src/SharpJs.BCL/module/MemoryModule.cs#L465-L475) `NextArg` 抛 `ArgumentException`（应为 `InvalidOperationException`）；[NumericModule.Parsing.cs](../src/SharpJs.BCL/module/NumericModule.Parsing.cs#L82-L89) `int.TryParse("-0")` 保留 `-0`；[RegexModule.Scan.cs](../src/SharpJs.BCL/module/RegexModule.Scan.cs#L107-L125) 超大组号抛 `OverflowException`（.NET 11 抛 `RegexParseException`）；[SpanModule.cs](../src/SharpJs.BCL/module/SpanModule.cs#L255-L271) `((string?)null).AsSpan()` 持有非空 `$arr = ""`；[EncodingModule.cs](../src/SharpJs.BCL/module/EncodingModule.cs#L84-L159) / [EventWaitHandleModule.cs](../src/SharpJs.BCL/module/EventWaitHandleModule.cs#L82-L163) / [HttpClientModule.cs](../src/SharpJs.BCL/module/HttpClientModule.cs#L44-L82) / [ExceptionModule.Constructors.cs](../src/SharpJs.BCL/module/ExceptionModule.Constructors.cs#L219-L236) 缺空接收者检查、派生异常消息后缀缺失与 `Started` 提前置位；[JsRuntime.TypeSystem.cs](../src/SharpJs.BCL/Interop/JsRuntime.TypeSystem.cs#L8-L9) 跨 realm `DataView` 误判；[heap.mjs](../src/SharpJs.Threading.Wasm/heap.mjs#L482-L497) `publishGraph` 锁槽耗尽缺回滚；[ModuleContractAnalyzer.BlockedApis.cs](../src/SharpJs.Analyzer/ModuleContractAnalyzer.BlockedApis.cs#L121-L128) 局部函数 `ref return` 误用外层符号；[BindingDeclarationReader.Arguments.cs](../src/SharpJs.BCL.Generator/BindingDeclarationReader.Arguments.cs#L67-L74) 仅在 CoreLib 校验委托形参；[NodeHostClient.cs](../src/SharpJs.NodeHost/NodeHostClient.cs#L170-L208) 异步方法同步 `jsThread.Join()`；[NodeOutputCapture.cs](../src/SharpJs.NodeHost/NodeOutputCapture.cs#L68-L73) `DataView`/多字节 `TypedArray` 解码错误；[Intl.cs](../src/SharpJs.Web/internal/Intl.cs#L182-L330) `Collation` 缺 `"default"` 且 `ResolvedNumberFormatOptions` 分数位缺可空；[WebIdlNaming.cs](../src/SharpJs.WebIDL.Generator/WebIdlNaming.cs#L9-L15) 关键字表漏 `object`/`is`/`as`/`new` 等 40+ 关键字。

---

## 二、性能优化全景（编译期 / 运行时 / WASM / 构建与工具）

### 2.1 🔴 高危性能热点（16 组，ROI 最高）

#### A. 编译器、分析器与增量构建（9 组）

1. **`Perf-C1` `OptionalAccess.Flags` 存在 `O(2^k)` 指数级递归退化**
   - **位置**：[ILInstruction.cs](../src/SharpJs.Compiler/Ir/ILAst/Model/ILInstruction.cs#L49-L55)
   - **问题**：`access.Access.Children[0].Flags` 与 `access.Access.Flags`（内部遍历 `Children[0].Flags`）对首子节点求值两次，链式可选访问 `a?.b?.c?.d...` 深度 `k` 时呈 `O(2^k)` 爆炸。
   - **优化**：仅遍历 `access.Access.Children[1..]` 组合 `CombineBranches`，避免重复求值 `Children[0].Flags`（或直接缓存非可变子树标记）。

2. **`Perf-C2` `FrameworkAssembly.IsFrameworkScope` 热路径每次分配 `AssemblyName` 与 `byte[]`**
   - **位置**：[FrameworkAssembly.cs](../src/SharpJs.Compiler/Metadata/FrameworkAssembly.cs#L38-L50)
   - **优化**：按 `AssemblyReferenceHandle` 缓存结果；无 `AssemblyFlags.PublicKey` 时直接读取 `GetBlobReader(reference.PublicKeyOrToken)` 比较 8 字节，零分配。

3. **`Perf-C3` `LoadedAssembly.FindMethod` / `FindField` 缓存未命中全量线性扫描并重解码签名**
   - **位置**：[LoadedAssembly.Members.cs](../src/SharpJs.Compiler/Metadata/LoadedAssembly.Members.cs#L16-L46)
   - **优化**：按 `TypeDefinitionHandle` 懒建按名称分桶的 `Dictionary<string, MethodDefinitionHandle[]>`，消除对 `Enumerable`/`String`/`Convert`（100–300+ 方法）的 `O(M * K)` 扫描。

4. **`Perf-C4` `ReachabilityAnalyzer.Dispatch.IsAssignableTo` 在 `O(A * V)` 虚槽配对热路径无缓存分配集合**
   - **位置**：[ReachabilityAnalyzer.Dispatch.cs](../src/SharpJs.Compiler/Reachability/ReachabilityAnalyzer.Dispatch.cs#L302-L416)
   - **优化**：按开放类型定义缓存传递超类型集合，使每次 `IsAssignableTo` 降至 `O(1)` 零分配。

5. **`Perf-C5` `FieldBindings.TryResolve` 在每条字段指令分配双字符串并线性扫描操作码名**
   - **位置**：[FieldBindings.cs](../src/SharpJs.Compiler/Bindings/FieldBindings.cs#L11-L25)
   - **优化**：用 `ILOpCode` `switch` 替代字符串扫描；在 `BindingTable` 预收集已绑定字段名集合，先 `O(1)` 过滤 99%+ 不命中的用户字段。

6. **`Perf-C6` `TaskFacts` 别名集 `O(K^2)` 传递闭包复制、LINQ 分配与未去重队列**
   - **位置**：[TaskFacts.cs](../src/SharpJs.Compiler/Bindings/TaskFacts.cs#L18-L178)
   - **优化**：改用等价类代表元数组/字典将存储由 `O(K^2)` 降至 `O(K)`，消除 `.Where().ToArray()`，为工作队列加 `inQueue` 位。

7. **`Perf-C7` `VerifiedMethodSemantics` 每次读取重复 `BoundOperation.Bind`；`PrivateFieldFacts` 扫描值类型私有字段且缺早退；`DynamicInference` 内嵌全 AST 扫描；`TargetTransforms` 每方法 ~25–30 次全树 `Recount()`**
   - **位置**：[VerifiedMethodSemantics.cs](../src/SharpJs.Compiler/Ir/Binding/VerifiedMethodSemantics.cs#L52-L138)、[PrivateFieldFacts.cs](../src/SharpJs.Compiler/Ir/Decompiler/PrivateFieldFacts.cs#L46-L102)、[ReachabilityAnalyzer.DynamicInference.cs](../src/SharpJs.Compiler/Reachability/ReachabilityAnalyzer.DynamicInference.cs#L65-L155)、[TargetTransforms.cs](../src/SharpJs.Compiler/Ir/Decompiler/TargetTransforms.cs#L49-L135)
   - **优化**：`ProtocolAnalysis` 复用已绑定的 `BoundMethod`；`PrivateFieldFacts` 仅收引用类型字段并加 `empty.Count == 0` 早退；`DynamicInference` 按 `range.End` 懒建 `CallInstruction` 索引；`TargetTransforms` 改脏标记按需 `Recount()` 并删冗余连续重算。

8. **`Perf-C8` `SignatureIndex<T>` 引用相等缓存穿透 + IDE 分析器误关 `methodNames` 预过滤**
   - **位置**：[SignatureIndex.cs](../src/SharpJs.Compiler/Bindings/SignatureIndex.cs#L15-L51)、[ContractMetadata.cs](../src/SharpJs.Analyzer/ContractMetadata.cs#L20-L22)
   - **优化**：`methodNames` 移出 `#if !NETSTANDARD2_0` 过滤 95%+ 无关 IDE 回调；单次编译期 `matches` 改值相等 `Dictionary<string, T?>(StringComparer.Ordinal)`；`ContractMetadata` 预查 `INamedTypeSymbol` 替代热路径字符串拼接。

9. **`Perf-C9` 增量构建全量 glob 160+ 共享框架文件 + 重复解析 `project.assets.json` 并哈希未引用 NuGet DLL**
   - **位置**：[SharpJs.targets](../src/SharpJs.Sdk/build/SharpJs.targets#L51-L60)、[ApplicationInput.cs](../src/SharpJs.Compiler/Artifacts/ApplicationInput.cs#L14-L42)、[IncrementalCache.cs](../src/SharpJs.Compiler/Artifacts/IncrementalCache.cs#L70-L122)
   - **优化**：`SharpJs.targets` 仅跟踪用户参考与 `TargetDir`（`_SharpJsOption` 已含带版本号的框架路径）；`project.assets.json` 只解析一次，缓存指纹仅哈希实际可达依赖闭包。

#### B. 运行时 BCL 与 WASM 多线程（7 组）

10. **`Perf-R1` 运行时集合与文本 `O(N²)` 陷阱集中消除**
    - [EnumerableModule.Operators.cs](../src/SharpJs.BCL/module/EnumerableModule.Operators.cs#L318-L330)：`OrderBy`/`ThenBy` 插入排序 `O(N²)` -> 归并排序或原生稳定 `Array.prototype.sort`（`O(N log N)`）。
    - [QueueT1Module.cs](../src/SharpJs.BCL/module/QueueT1Module.cs#L71-L78)：`Dequeue` 调 `Array.shift()` `O(N²)` -> `head` 游标 + 半满懒压缩（摊还 `O(1)`）。
    - [ListT1Module.Ranges.cs](../src/SharpJs.BCL/module/ListT1Module.Ranges.cs#L107-L113)：`InsertRange` 循环 `Insert` `O(N×M)` -> 一次扩容后尾部右移（`O(N+M)`）。
    - [StringBuilderModule.cs](../src/SharpJs.BCL/module/StringBuilderModule.cs#L100-L122) 与 [StringBuilderModule.Editing.cs](../src/SharpJs.BCL/module/StringBuilderModule.Editing.cs#L73-L79)：`sb[i]` 线性扫分块、`ToString` 不压缩 `$parts`、`Insert` 每次全量 `Join`（`O(N²)`）-> 合并压缩与按块定位切分。

11. **`Perf-R2` `ArrayPool<T>.Return` 逐元素 `WeakMap` 查表清零**
    - **位置**：[ArrayPoolT1Module.cs](../src/SharpJs.BCL/module/ArrayPoolT1Module.cs#L65-L70)
    - **优化**：直接复用 `ArrayModule.Clear(array, 0, length)` 走原生 `.fill()`（提速 >100x），并将单槽位桶扩为有界小栈（4–8 槽）。

12. **`Perf-R3` `RegexModule.Pattern.Ranges` 冷启动运行 65,536–131,072 次 `RegExp.test`**
    - **位置**：[RegexModule.Pattern.cs](../src/SharpJs.BCL/module/RegexModule.Pattern.cs#L28-L51)
    - **优化**：将 `\p{Nd}` 与 `[\p{L}\p{Mn}\p{Nd}\p{Pc}]` 的 BMP 范围类字符串预生成为静态常量，彻底消除冷启动探测循环。

13. **`Perf-R4` `heap.mjs` 逐实例内联 JSON + `defineProperty` + `gaps` 线性扫描**
    - **位置**：[heap.mjs](../src/SharpJs.Threading.Wasm/heap.mjs#L280-L366)、[heap.mjs](../src/SharpJs.Threading.Wasm/heap.mjs#L469-L619)
    - **优化**：建立共享 Shape/Descriptor 表（对象头存 32 位 `descriptorId`）+ 共享原型 accessor 消除破坏 V8 IC 的逐实例 `defineProperty`；为 `gaps` 维护起始游标跳过已耗尽头部空洞。

14. **`Perf-R5` `monitor.rs` 线性探测聚集且墓碑 `-1` 永不回收退化为全表 `O(4096)` 原子扫描**
    - **位置**：[monitor.rs](../src/SharpJs.Threading.Wasm/src/monitor.rs#L46-L91)
    - **优化**：加乘法哈希混合（`key.wrapping_mul(0x9E3779B1)`），并在静默 GC `monitor_collect` 尾部原地清理安全墓碑恢复早停。

15. **`Perf-R6` 编解码、压缩与字符串循环拼接热路径**
    - [DeflateStreamModule.Decoder.cs](../src/SharpJs.BCL/module/DeflateStreamModule.Decoder.cs#L39-L49)：逐 bit 查树 -> 9-bit 根查表（预计 3x–5x）。
    - [EncodingModule.cs](../src/SharpJs.BCL/module/EncodingModule.cs#L132-L227) & [JsRuntime.Memory.cs](../src/SharpJs.BCL/Interop/JsRuntime.Memory.cs#L67)：缓存 `TextEncoder` / `TextDecoder` 单例；`GetByteCount` 免整数组分配；ASCII/`DecodeWide`/`SpanToString`（[SpanModule.cs](../src/SharpJs.BCL/module/SpanModule.cs#L300-L306)）改分块 `fromCharCode` / 数组 `join`。
    - [ConvertModule.cs](../src/SharpJs.BCL/module/ConvertModule.cs#L38-L61)：`ToBase64String` 消除每 3 字节 4 次 `SliceText` + `+=`（大载荷 20x–50x）。
    - [StringModule.Comparison.cs](../src/SharpJs.BCL/module/StringModule.Comparison.cs#L221-L235)：`StartsWith`/`EndsWith` `OrdinalIgnoreCase` 仅切片前/后 `value.Length` 折叠（`O(N) -> O(M)`）。

16. **`Perf-R7` 非托管内存 `MemoryModule` 线性地址扫描与逐字节 `BlockCopy`/`BlockInit`**
    - **位置**：[MemoryModule.cs](../src/SharpJs.BCL/module/MemoryModule.cs#L50-L112)、[MemoryModule.cs](../src/SharpJs.BCL/module/MemoryModule.cs#L264-L286)
    - **优化**：`BufferAt` 改二分查找（`O(log R)`），`FindOrPin` 增 `WeakMap` 索引；`BlockCopy`/`BlockInit` 改用原生 `Uint8Array.set`/`fill`。

### 2.2 🟡 中等与常规优化摘要

- **Compiler Emit**：[JsEmitter.Enums.cs](../src/SharpJs.Compiler/Emit/Expressions/JsEmitter.Enums.cs#L61-L83) `ProjectEnum` 提升至 `ModuleScope` 共享表；[ModulePruning.cs](../src/SharpJs.Compiler/Emit/Imports/ModulePruning.cs#L124-L125) `PruneTypes` 合并为单遍批量裁剪（消除 `O(M*D)`）；[EmissionSession.Planning.cs](../src/SharpJs.Compiler/Emit/Modules/EmissionSession.Planning.cs#L40-L97) 固定点缓存未变模块计划；[EmissionSession.SourceFiles.cs](../src/SharpJs.Compiler/Emit/Modules/EmissionSession.SourceFiles.cs#L169-L175) 预统计消除 `O(R*T*M)`；[EstreeOptimizer.cs](../src/SharpJs.Compiler/Emit/Output/EstreeOptimizer.cs#L172-L183) 维护作用域计数表消除 `IsLocal` `O(N²)`；[EmissionSession.Members.cs](../src/SharpJs.Compiler/Emit/Types/EmissionSession.Members.cs#L41-L42) `reachability.Fields` 转 `HashSet`。
- **Compiler Ir / Metadata**：[DeclareVariables.cs](../src/SharpJs.Compiler/Ir/ILAst/Analysis/DeclareVariables.cs#L37-L225) 用可回滚 `HashSet` 替 `ImmutableHashSet`；[MemoryLayout.cs](../src/SharpJs.Compiler/Ir/Verification/MemoryLayout.cs#L18-L106) 提 `Instantiation` 出循环并记忆化布局；[IrBuilder.Verification.cs](../src/SharpJs.Compiler/Ir/Verification/IrBuilder.Verification.cs#L282-L341) `offsets` 倍增扩容替 `+4` 线性扩容；[TypeFacts.cs](../src/SharpJs.Compiler/Metadata/TypeFacts.cs#L181-L303) `ProjectTypeTags` 按接口定义名预分组并去递归 `yield`；[TypeInfo.cs](../src/SharpJs.Compiler/Metadata/TypeInfo.cs#L86-L97) 懒缓存 `SignatureIdentity`/`Instantiation.Key`；[WebProjection.cs](../src/SharpJs.Compiler/Metadata/WebProjection.cs#L121-L133) 懒缓存属性访问器映射；[BindingScanner.cs](../src/SharpJs.Compiler/Bindings/BindingScanner.cs#L99-L128) 预提取 `SequenceArguments`；[MethodDispatch.Slots.cs](../src/SharpJs.Compiler/Dispatching/MethodDispatch.Slots.cs#L15-L55) 缓存开放根槽；多处 ILAst 变换（`CopyPropagation`、`LocalSpanAccess`、`StatementTransform`、`LocalFunctionVerification`、`ILAstStatements` switch）消除内层线性扫描 `O(N²)`；静态查表改 `FrozenDictionary`/`FrozenSet`。
- **BCL / Web / WebIDL**：[CollectionModule.Sort.cs](../src/SharpJs.BCL/module/CollectionModule.Sort.cs#L103-L125) 预解 `OrderWindow` 布局免热路径 `WeakMap`；[DecimalModule.cs](../src/SharpJs.BCL/module/DecimalModule.cs#L36-L49) 缓存 5 常量与 `Pow10` 静态表；[FrozenCollectionModule.cs](../src/SharpJs.BCL/module/FrozenCollectionModule.cs#L24-L40) 延迟分配临时载体；[UnsafeModule.References.cs](../src/SharpJs.BCL/module/UnsafeModule.References.cs#L89-L131) `AttachFields` 跳过临抛 `Reference` 单元与 `WeakMap` 写入；[FileModule.Directories.cs](../src/SharpJs.BCL/module/FileModule.Directories.cs#L48-L105) 建父目录子项索引；[UnionTypes.cs](../src/SharpJs.Web/internal/UnionTypes.cs#L119-L244) 用 `===` 替换 7 处临时数组 `.includes()`；[ArrayConversions.cs](../src/SharpJs.Web/ArrayConversions.cs#L25-L44) `CopyElements` 直写并 `List(length)` 预分配；`WebIDL.Generator` 消除 `BindingDocumentationCatalog`/`ResolveInterfaceKey`/`DistinctMembers` 的 `O(N²)` 扫描与 3 次重复 JSON 序列化。

---

## 三、代码消冗专项清单（10 大聚类，覆盖 122 处重复）

1. **清理 BCL 残留 `69` 个十六进制哈希方法名与重复薄壳**：
   - [DecimalModule.cs](../src/SharpJs.BCL/module/DecimalModule.cs)（27 个 + 4 对 `.ctor`/`op_Implicit` 完全重复）、[StringModule.cs](../src/SharpJs.BCL/module/StringModule.cs)（22 个，含 `Concat.cs` L9 跨文件引用）、[StringBuilderModule.cs](../src/SharpJs.BCL/module/StringBuilderModule.cs)（8 个，含 `Interpolation.cs` 引用）、[QueueT1Module.cs](../src/SharpJs.BCL/module/QueueT1Module.cs)（5 个）、[StackT1Module.cs](../src/SharpJs.BCL/module/StackT1Module.cs)（5 个）、[ExceptionModule.cs](../src/SharpJs.BCL/module/ExceptionModule.cs)（1 个，整文件仅 17 行可并入 `Values.cs`）、[SpanT1Module.cs](../src/SharpJs.BCL/module/SpanT1Module.cs)（1 个，整文件 11 行可并入 `SpanModule.cs`）；[SpanModule.cs](../src/SharpJs.BCL/module/SpanModule.cs#L42-L48) `InlineArrayAsSpan` 与 `InlineArrayAsReadOnlySpan` 实现完全相同可合并特性。
2. **收口 `JsRuntime` 15 个 partial 间的大量同义原语**：
   - [JsRuntime.cs](../src/SharpJs.BCL/Interop/JsRuntime.cs#L34-L141) 7 个同签名同 Snippet `Get*` 合并为单一泛型 `Get<T>`；跨 partial 重复的 `ToNumber`/`NumericValue`、`IntegerValue`/`SignedNumber`、`NumberString`/`ObjectText`、`Truthy`/`LiftBool`、`SetTimeout`/`SetTimeoutId`、`CopyIndex`/`CopyBuckets`、`SetIdentity`/`SetMonitorDepth`、`GetIndex`/`GetStringAt`/`Word`/`IndexRead` 收口为权威单份。
3. **收口编译器 Metadata / Bindings / Dispatching 重复基础设施**：
   - 6 处重复 `TryResolve + TryFindCoreType`（`MethodInference`、`ReflectionCatalog`、`TypeVariance`、`WhiteListLookup`、`MethodDispatch.Static`）合并为 `TypeFacts.TryResolveOrCorePrimitive`；
   - 已持 `AssemblySet` 的调用点统一使用带 `set` 的 `NullableTypeInfo` / `IsValueTuple` 重载；
   - `SignatureIndex<T>.Templates` 移出泛型类，消除 CLR 按 3 种 `T` 建三份重复缓存；
   - `BindingDeclarations.IsDefaultFactory` 复用 `TypeNode.DefinitionName`（顺带修复嵌套泛型元数拼接错误）；`CollectionCursors` 与 `BuiltInAwaiters` 共享查询助手；`ReachabilityAnalyzer` 收敛 5 处手写双向延迟配对为通用 `BipartitePairSet` 并统一值元组键淘汰 `InstanceKey` 字符串格式化。
4. **收口编译器 Ir/Verification / Decompiler / ILAst 重复骨架**：
   - 5 处平行 41 项 `IrOp`/`BoundOperation` switch 合并为多态属性/描述符；
   - `VerifiedMethodSemantics` 与 `BoundMethod` 双重 `IrOp -> BoundOperation` 投影合并；
   - `IrBuilder` 8 处 `NeedsValueCopy -> StorageStack -> Push -> CloneReturn` 与 4 处 `ManagedRef` 取址样板收口至 `IrBuilder.Stack.cs`（根治漏传 `isStruct`/`ValueStorage`/`CloneReturn` 漂移）；
   - `ILAstResources`/`ILAstMemory` 3 处 `finally` 站点扫描、6 处 ILSpy 令牌身份校验、6 处 `new TypeNameFormatter` + `EnumStorage`、5 处 `SingleDefinition` 局部解包、`LambdaFrame` vs `LocalFunctions.Captures` 捕获重写、3 处 `AwaitPattern` 窗口匹配、3 处 `Int32` 常量传播统一抽取共用组件；
   - `ILAstStatements.cs` L167 与 L339 的语句节点判定列表合并（顺带修复 L339 漏 7 种语句节点）；`LocalArrayAccess`/`LocalSpanAccess` 复用 `Int32Range.Within` 与直接存储重写。
5. **收口编译器 Emit 与工具侧重复代码**：
   - 删除 [EmissionSession.Ownership.cs](../src/SharpJs.Compiler/Emit/Modules/EmissionSession.Ownership.cs#L67) 死局部变量 `plans`；
   - 3 处完全相同的 `ObjectProperty Property(...)`、`RenderConv` vs `ReadElement` 截断表、3 处 `BoundaryContext` 构造、`TypePlan.cs` 13 个纯转发包装、`ModulePruning` 导出解包/DFS、`Fault` vs `SearchBeforeFinally`、`AwaitTask` vs `Suspend` 守卫、`PlanDependencies` 双循环分别收口；
   - 3 处 ESTree 作用域与解构提取（`GlobalReferences`、`EstreeOptimizer`、`ModuleGraph`）与 2 处 `AtomicFile` 写入（`CompileModules`、`IncrementalCache`）统一。
6. **合并 BCL 跨模块功能重复实现**：
   - 6 处手工 `Array<string>` 异常继承链拼接收敛为 `ExceptionModule.CreateTagged`；
   - `CarrierCopyTo` 委托 `ArrayModule.Copy5`，`ArrayPool.Return` 委托 `ArrayModule.Clear`，`Queue`/`Stack.Clear` 收口至 `CollectionModule.Buffer`；
   - UTF-16 代理项校验（`EncodingModule` vs `StringModule.Characters`）、Base64 `atob` 解码（`TensorKernels` vs `ConvertModule`）、10 处 `Pow10`、`NumericModule.CheckedInt32`、`DynamicModule` 类型识别、`TaskModule` 取消令牌匹配、9 处循环拼接分别统一；清理 `EnumerableModule.Operators` 未使用 `copy` 参数与重复包装。
7. **精简 WASM Rust 重复模板**：
   - `thread.rs` 抽 `validate_owned`、`monitor.rs` 抽 `lock_if_owner`；`SharpJs.SIMD.Wasm` 的 `arithmetic.rs` 与 `measure.rs` 共享 SIMD+标量尾部遍历宏。
8. **收口 Analyzer 与 SDK 重复逻辑**：
   - `BlockedApis.TakesAddress` 与 `TaskCompletionAnalysis.ExcludeEscapingStorage` 共享 `OperationFacts.TakesAddress`；3 处 `[Wire]` 别名读取与 2 处 `partial` 归一化移入 `ContractMetadata`；`SharpJs.targets` 消除 `_SharpJsFileList` 路径硬编码重复。
9. **清理 `SharpJs.Web` 死声明与模板重复**：
   - 删除 [Math.cs](../src/SharpJs.Web/internal/Math.cs#L27-L205) 中被 `System.Math` 永久遮蔽的 4 个不可达死声明（`E`、`PI`、`Cosh`、`Exp`）；
   - 合并 `Intl.cs` 同构 `FormatPart`/`ListFormatPart`、`RelativeTimeFormatPart`/`DurationFormatPart` 与 `UnionTypes.cs` 同构 `IntlMonthStyle`/`IntlDurationTextStyle`；
   - 清理 `String.cs`/`BigInt.cs`/`Date.cs` 冗余双标 `[Snippet]`+`[Wire]`、未使用 `using` 与多处错位/嵌套 XML `<summary>`；以脚本/生成统一维护 12 个 `TypedArray` 子类与 `UnionTypes` 80 行数值隐式转换。
10. **精简 `WebIDL.Generator` 冗余代码**：
    - 删除 [WebIdlTypeMapper.cs](../src/SharpJs.WebIDL.Generator/WebIdlTypeMapper.cs#L210-L218) 不可达的重复 `TryGetIdlTypeName` 查找；收口集合映射、联合分支双遍映射、参数 XML 文档、操作签名键、枚举成员规范化与换行归一化重复实现。

---

## 四、架构耦合与优雅度重构路线（8 大结构性主题）

1. **打断编译阶段双向循环依赖（Layer Inversion）**
   - `Metadata/`（`HostMember`、`StateMachineDeclaration`、`TypeVariance`、`TypeFacts`、`FrameworkAssembly`）、`Bindings/`（`DefaultValuePlan`、`WhiteListLookup`、`BindingScanner`、`InlineTemplate`）、`Dispatching/`、`Reachability/` 与 `Ir/` 均反向引用 `Emit/`（`MarshallingTable`、`StructProjection`、`TypeMemberNames`、`JsIdentifier`、`TypePlan`），且 `Artifacts/` 混用 `SharpJs.Compiler` 与 `SharpJs.Compiler.Metadata` 命名空间。
   - **目标架构**：下沉无打印依赖的表示契约与命名原语至独立 `SharpJs.Compiler.Semantics` 层，收敛为严格单向依赖：`Metadata -> Bindings -> Dispatching -> Semantics -> Reachability -> Ir -> Emit -> Artifacts`。
2. **解套巨型上帝类与 `partial` 膨胀**
   - `IrBuilder.*`（35 文件目录核心，26 个 `partial` 共享 24 字段可变 `ref LowerContext`）；
   - `JsEmitter.*`（62 文件目录核心，`EmissionSession`/`ModuleScope`/`StructuredExpressionLowerer`/`ReflectionModule`/`DeclarationTypes` 全部嵌套于同一静态外壳）；
   - `ILAstTranslation.*`（11+ `partial` 通过可空字段隐式切换普通/恢复/表达式树三模式）；
   - `ReachabilityAnalyzer.State`（10 个正交子系统共享 ~40 个可变集合）；
   - `LocalSpanAccess`（6 项职责混于 4 个 `partial`）、`TaskModule`（12 文件混用 `IShapeObject` 与字符串属性袋）、`EnumerableModule`（6 文件多算子复用同名动态属性 `$buffer`/`$selector`/`$child`）、`MetadataModule.ManagedLayout`（单对象承载 40+ 跨子系统字段）、`heap.mjs`（570 行单闭包混杂 6 项职责）。
   - **策略**：先将独立协作体提升为显式注入依赖的 `internal sealed class`，再按只读分析模型 -> 改写阶段拆分数据与行为。
3. **建立跨阶段单一事实真源（Single Source of Truth）**
   - 将协议识别抽为共享 `CallProtocolClassifier`（消除 `Reachability` 与 `IrBuilder` 双轨漂移）；
   - 引入统一 `TypeRepresentation` 摘要（集中给出 `StackType`、`ThisIsByRef`、`NeedsValueCopy`、`ValueStorage`、`HasManagedStructLayout`）；
   - `ILVariable` 集中暴露无别名/无捕获资格谓词；
   - 将 `BindingTable` 旁路直读全局静态 `WhiteList.Bcl`/`WhiteList.Exceptions` 的数据收口至实例字段，确保 `BindingTable.Default` 真正空表可隔离测试，并把 `SharpJs.Web` 版本检查挂接到延迟加载依赖。
4. **用类型系统消除脆弱的隐式时序不变量**
   - `LowerContext.TemporarySlot => -1 - Ops.Count` 改为单调分配器，消除连续两次读取撞槽；
   - 按语义族拆分 `IrRuntimeCall`（把 `PointerSignature`/`ValueStorage` 升格为必选构造参数）；
   - 为 `StateMachineBindings`、`RuntimeCallFacts` 引入显式 `Freeze()` 门禁；
   - `TargetTransforms` 用脏标记替代 30 次手工 `Recount()`；
   - `TypeMemberNames` 统一接管所有合成成员命名，并将内部类 `jsClass` 消歧与 `Lower` 作用域保留解耦；
   - `ModuleDocument.Builder` 将前置 trivia 附着于语句条目，摆脱易错位的 `_body` 下标字典。
5. **强化 Loud-Failure 纪律与空接收者契约一致性**
   - `ProcessIterator` 恢复失败、`IrBuilder` 多处静默 `return false` 与 RVA `ldsfld`/`stsfld` 统一改发显式诊断；
   - 为所有 `Op.Import` 实例 BCL 绑定在降级点或静态契约审计中统一强制空接收者检查；
   - 对强耦合 CoreLib 精确 IL 长度/槽号的 `VerifiedBindingFacts` 与 `VectorComponents`（同时移除后者对 `ICSharpCode.Decompiler.CSharp.Syntax` 的反向依赖，并让 `ComponentBody.Reduce` 按 `Fields.Length` 循环防止未来放宽 `Width == 2` 时埋雷）补充构建期自检断言，防止 .NET 补丁升级静默退化。
6. **统一 `SharpJs.Web` 宿主绑定契约**
   - 确立“依赖 JS `undefined`/省略语义的 `[Wire]` API 一律拆分独立短参数重载或显式 `void 0` 投影、禁止用 `= null` 代替省略”的单一规则；
   - 解除 `SharedArrayBuffer : ArrayBuffer` 继承，改由平级共享只读缓冲区接口表达；
   - 收敛 `ProxyHandler<TTarget>` 无原型 `extern virtual` 契约与 `PropertyDescriptorRef` 数据/访问器互斥建模。
7. **以元数据驱动清理 `WebIDL.Generator` 启发式**
   - 在 `WebIdlTypeCatalog` 显式标记 `IsInterface`，彻底移除 `I[A-Z]` 命名猜测；
   - 拆分 `OptionalPrimitiveTypeNames`（C# 默认字面量资格 vs JS `number`/`bigint` 运行时守卫）；
   - 改进 `EmitInterface` 派生构造器策略：虽然 `extern` 构造器可编译，但当前会为无零参父类的派生类（如 `CustomEvent(string type, EventInit eventInitDict)`）额外暴露公开非 `extern` 主构造器，与 `[Snippet]` 构造契约冲突，应统一构造建模。
8. **同步守护 `Analyzer` 与 `Compiler` 双轨一致性**
   - 统一 `Analyzer` 对嵌套局部函数与 Lambda 的封闭符号解析（摆脱误用最外层 `ContainingSymbol`），并为 `CilSignature` / `Naming` 与 `TaskCompletionAnalysis` / `TaskCompletionProof` 建立共享回归矩阵。

---

## 五、分阶段落地执行路线图

### Sprint 1：高危 P0 正确性必修（小改动、高回报）
1. **编译器误编译止血**：修复 `P0-C1`（`SignatureTemplate` `Suffix`）、`P0-C2..C5`（`MethodDispatch` 框架链/隐式接口/跨程序集虚槽）、`P0-C6..C15`（`IrBuilder.Bindings` 二次解引用、`ReadParameters` `IsValueType`、`BlockInputs` `ExactType`、`SwitchOnStringTransform` 排除、结构体 `++` `CopyValue`、`CanUseOptionalAccess`、`OverwrittenStores` 出口与闭包、6 处 `AddressCount == 0`、`LocalVersions`/`LocalSpanAccess`/`LocalArrayAccess.Checks`、`AsyncLoop` `break`）。
2. **运行时与 Web 宿主止血**：修复 `P0-R1`（`DynamicModule` 4 项缺陷）、`P0-R2`（`host.mjs` `STARTING` 死锁 + `heap.mjs` `DataView`）、`P0-R4`（SAB `TextDecoder`）、`P0-R5`（`TensorKernels`/`Span.Overlaps` `Alias`）、`P0-R6`（`Array<T>(T)`）、`P0-R7`（`RegExpResult` 递归与 `Number(decimal)`）以及 `P1-B1..B16` 中低成本高收益项（`ReplaceAll`、`UtcMilliseconds`、`JsonSerializer`、`TimeSpanFormat`、`Path.Join`、`Regex` `[]]`、`MemoryMappedFile`、`CompletedTask`、`Deflate`、`Timer`）。

### Sprint 2：高 ROI 性能优化 + 代码消冗同步落地
1. **编译器加速**：`OptionalAccess.Flags` 消除 `O(2^k)`、`FrameworkAssembly` 零分配缓存、`LoadedAssembly` 成员名分桶、`IsAssignableTo` 超类型缓存、`FieldBindings` 快速过滤、`PrivateFieldFacts` 早退、`TaskFacts` 等价类、`SignatureIndex` 放开 netstandard2.0 预过滤与 `Dictionary`、`SharpJs.targets` 免框架目录 glob。
2. **运行时提速**：`OrderBy` 改 `O(N log N)`、`Queue.Dequeue` 改游标缓冲、`List.InsertRange` 单次搬移、`ArrayPool.Return` `.fill()`、`Regex` BMP 范围预生成常量、`Encoding`/`Base64`/`Deflate` 查表与单例、`MemoryModule` 二分查找 + `set`/`fill`、`Decimal` 常量与 `Pow10` 查表。
3. **集中消冗**：重命名 69 个 BCL 十六进制哈希方法、清理 `JsRuntime` 同义别名与 `Math.cs` 死声明、统一异常链工厂、`TypeFacts.TryResolveOrCorePrimitive`、`EstreeLexicalScope` 与 `AtomicFile`。

### Sprint 3：多线程堆与编译器中长期架构演进
1. 重构 [EventWaitHandleModule.cs](../src/SharpJs.BCL/module/EventWaitHandleModule.cs) 为零共享堆分配票据实现并补齐中断信号回补（`P0-R3`）。
2. [heap.mjs](../src/SharpJs.Threading.Wasm/heap.mjs) 引入 Shape/Descriptor 表、共享原型与 `retainedVectors`/`bigint` 回收策略（`P0-R2` + `Perf-R4`）；[monitor.rs](../src/SharpJs.Threading.Wasm/src/monitor.rs) 加哈希混合与墓碑清理（`Perf-R5`）。
3. 抽离 `SharpJs.Compiler.Semantics` 打断反向依赖，逐步拆解 `JsEmitter`/`IrBuilder`/`ReachabilityAnalyzer.State`/`ILAstTranslation` 巨型 `partial`，并收口 `SharpJs.Web` 可选参数契约与 `WebIDL.Generator` 元数据驱动改造。

---

## 六、核实说明：全量复核中已验证剔除的 16 项误报

为保证报告**零误报**，我们对所有高危和存疑候选逐一对照 `39af390` 源码、本机 **.NET 11 CoreCLR** 与 **Roslyn 5.9.0** 实测，确认以下项目**并非 Bug**，已从缺陷清单剔除：

1. **`WhitelistOptimization.Vectors.cs:L162`（`ComponentBody.Reduce` 仅累加 2 分量）**：核对 [VectorComponents.cs](../src/SharpJs.Compiler/Ir/ILAst/Analysis/VectorComponents.cs#L62-L68) 与 L113，`Identify` 严格守卫 `Width == 2` 后才返回 `Sum`/`Length`/`LengthSquared`/`Dot`/`DistanceSquared`/`Normalize`，`Vector3`/`Vector4` 不可达 `Reduce`（仅归入架构脆弱点提醒）。
2. **`PreviewBindingEmitter.Interfaces.cs:L45-L76`（生成 `extern` 构造器缺 `: base(...)`/`: this(...)` 报 `CS7036`/`CS8862`）**：核对已编译的 [Interfaces.cs](../src/SharpJs.Web/webidl/generate/Interfaces.cs#L24911-L24922)，C# 允许 `extern` 构造器省略初始化器，构建通过（仅作为多余公开主构造器 API 设计问题归入架构章节）。
3. **`StructuredExpressionLowerer.Calls.cs:L67-L76`（`TranslateOptionalAccess` 漏 `NeedsClone`/`CloneReturn`/`Boundary`）**：核对全部 4 处 `new OptionalAccess` 构造点（`ILAstNullable`、`NullableFacts`、`NullPropagationTransform`），均前置校验 `CallTargetFacts.CanUseOptionalAccess`，后者已严格排除 `NeedsClone: true`、`CloneReturn: true` 与 `Boundary != null`。
4. **`SharpJs.Analyzer/CilSignature.cs:L64`（嵌套于泛型类的 `List<int>.Enumerator` 判 `IsGenericType == false`）**：经 Roslyn 5.9.0 实测，`List<int>.Enumerator` 虽然 `Arity == 0`，但 `INamedTypeSymbol.IsGenericType` 返回 **`True`**，代码逻辑正确。
5. **`ContextModule.Suppression.cs:L20`（重复 `ExecutionContext.SuppressFlow()` 应抛 `InvalidOperationException`）**：经 .NET 11 CoreCLR 实测，连续调用两次 `ExecutionContext.SuppressFlow()` **不抛异常**。
6. **`DateTimeModule.Parse.cs:L61-L65`（带 AM/PM 的 0 时应返回 `false`）**：经 .NET 11 CoreCLR 实测，`DateTime.TryParse("2024-01-01 0:30 AM", ...)` 与 `"0:30 PM"` 均返回 **`True`**。
7. **`DecimalModule.Conversions.cs:L26-L74`（`Convert.ToDecimal((object)0.1)` 应舍入为 `0.1m`）**：经 .NET 11 CoreCLR 实测，`Convert.ToDecimal((object)0.1)` 与 `(decimal)0.1` 均为 **`0.1000000000000000055511151231`**，`(decimal)0.1f` 为 **`0.100000001490116119384765625`**（仅超大浮点如 `1e20` 有 17 位有效数字舍入差异）。
8. **`GuidModule.cs:L102`（`Guid` `X` 格式不应允许十六进制字面量内部空白）**：经 .NET 11 CoreCLR 实测，`Guid.TryParseExact("{0x01 234567,...}", "X", out _)` 返回 **`True`**。
9. **`NumericModule.FloatingText.cs:L103-L140`（`double.ToString("0")` 中点应采用 `ToEven`）**：经 .NET 11 CoreCLR 实测，`(0.5).ToString("0") == "1"`、`(2.5).ToString("0") == "3"`、`(0.125).ToString("0.00") == "0.13"`、`(0.15).ToString("0.0") == "0.2"`，与 SharpJs 行为一致。
10. **`NumericModule.Parsing.cs:L124`（`NumberStyles.None` 下 `" NaN "`/`" Infinity"` 应返回 `false`）**：经 .NET 11 CoreCLR 实测，两者均返回 **`True`**。
11. **`TaskModule.Run.cs:L91`（`Task.Run(Func<Task>)` 同步抛 `OperationCanceledException` 应为 `Faulted`）**：经 .NET 11 CoreCLR 实测，`Task.Run((Func<Task>)(() => throw new OperationCanceledException()))` 状态为 **`Canceled`**，而 `Task.Run((Action)(...))` 为 `Faulted`，与 SharpJs `work.Unwrap || ...` 一致。
12. **`TaskModule.WhenAll.cs:L45-L66`（非泛型 `Task.WhenAll` 应按输入顺序收集异常）**：经 .NET 11 CoreCLR 实测，后输入但先失败的 `tcs2` 排在 `InnerExceptions` 首位（`second,first`），与 SharpJs 行为一致。
13. **`MemoryLayout.cs:L107`（显式 `Size > 0` 应向上对齐填充、`AutoGen<long>` 应为 16）**：经 .NET 11 CoreCLR 实测，`Unsafe.SizeOf<SeqSize1>() == 5`、`Unsafe.SizeOf<SeqSize5>() == 5`、`Unsafe.SizeOf<AutoGen<long>>() == 24`，仅含 GC 引用的 `AutoRef` 为 `16`（报告仅保留已证实的 `AutoRef` 缺陷）。
14. **`KeyCollectionModule.Capacity.cs:L100`（`Dictionary.TrimExcess(0)` 应将 `Capacity` 降为 `0`）**：经 .NET 11 CoreCLR 实测，结果 `Capacity == 3`（最小素数桶），与 SharpJs 一致。
15. **`MonitorModule.cs:L41-L48`（`Monitor.TryEnter(null, -2)` 应先抛 `ArgumentNullException`）**：经 .NET 11 CoreCLR 实测，先抛 **`ArgumentOutOfRangeException`**，与 SharpJs 一致。
16. **`SpanModule.cs:L278`（`((string?)null).AsSpan(^0)` 应抛 `ArgumentNullException`）**与 **`EarlyStorage` `??=`**、**`Dictionary.Clear()` 枚举版本**：均经实测与源码核对证实符合 .NET 11 CoreCLR 与编译器契约。
