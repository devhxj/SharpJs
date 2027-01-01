using System.Collections.Immutable;
using System.Reflection.Metadata;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Dispatching;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Il;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Modules;

namespace SharpJs.Compiler.Ir;

public static partial class IrBuilder
{
    /// <summary>站点操作数的目标表示。精确类型和引用形态用于复制与分派。</summary>
    private readonly record struct SlotState(
        StackType Type,
        bool IsFloat32 = false,
        bool IsStruct = false,
        TypeInfo? ExactType = null);

    /// <summary>单个基本块的可变验证状态。按引用传递，保证最大栈深与当前指令位置随降级同步更新。</summary>
    private struct LowerContext(
        AssemblySet set,
        ModuleRecord? ownerModule,
        MemberContext members,
        LoweringScope scope,
        string display,
        bool isInstance,
        ImmutableArray<IrParameter> parameters,
        ImmutableArray<IrLocal> locals,
        List<SlotState> stack,
        ImmutableArray<IrOp>.Builder ops,
        Dictionary<int, int> blockIdByOffset,
        int maxStackSlots)
    {
        public AssemblySet Set = set;
        public required ILAstSession Session;
        public readonly BoundaryContext Boundaries => new(Set, Session, OwnerAssembly, Formatter, Bindings, Scope);
        public readonly bool NativeMember(ResolvedMethod method) =>
            WebProjection.IsNativeMember(method.Assembly, method.DeclaringType, method.Handle) ||
            Scope.External.IsExternal(method.Assembly, method.DeclaringType) ||
            Session.Shapes.Resolve(method.Assembly, method.DeclaringType, Formatter)?.Members.ContainsKey(method.Handle) == true;
        public ModuleRecord? OwnerModule = ownerModule;
        public readonly MemberContext Members = members;
        public readonly LoadedAssembly OwnerAssembly => Members.Assembly;
        public readonly IReadOnlyDictionary<(int Assembly, int Type), ModuleRecord> ModuleByType => Scope.ModuleByType;
        public readonly TypeNameFormatter Formatter => Members.Formatter;
        public readonly BindingTable Bindings => Scope.Bindings;
        public LoweringScope Scope = scope;
        public SourcePosition? Origin;
        public readonly Instantiation Inst => Members.Context;
        public string Display = display;
        public bool IsInstance = isInstance;
        public bool IsConstructor;
        public StateMachineDeclaration? StateMachine;
        public bool RuntimeAsync;
        public bool ReturnsValue;
        public ImmutableArray<IrParameter> Parameters = parameters;
        public ImmutableArray<IrLocal> Locals = locals;
        public List<SlotState> Stack = stack;
        public ImmutableArray<IrOp>.Builder Ops = ops;
        public Dictionary<int, int> BlockIdByOffset = blockIdByOffset;
        public int MaxStackSlots = maxStackSlots;
        public TypeInfo? ConstrainedType;
        /// <summary>当前虚调用的来源。取址验证复制上下文时也保留原接收者，不能从委托的形参栈重新猜测。</summary>
        public DispatchReceiver Receiver;
        /// <summary>
        /// 当前 callvirt 的用户实现槽名，只在本指令降级时有效。缺少槽时才执行白名单载体实现。
        /// </summary>
        public string? DispatchSlot;
        public readonly List<Diagnostic> Diagnostics => Scope.Diagnostics;

        // 负槽只在当前块的 IR 展开中存活。取号后必须立即追加定义操作，不能推进 CIL 栈。
        public readonly int TemporarySlot => -1 - Ops.Count;

        public int Push(SlotState state)
        {
            var slot = Stack.Count;
            Stack.Add(state);
            if (Stack.Count > MaxStackSlots) MaxStackSlots = Stack.Count;
            return slot;
        }

        public int Push(StackType type, bool isFloat32 = false, bool isStruct = false, TypeInfo? exactType = null)
        {
            // CIL 的 F 栈槽同时容纳 single 和 double。已知声明类型时，从同一份存储布局
            // 取精度。没有签名的常量与算术节点保留指令自身的精度。
            if (type == StackType.Float64 && exactType != null)
                isFloat32 = PrimitiveStorage.FromType(exactType).IsFloat32;
            return Push(new SlotState(type, isFloat32, isStruct, exactType));
        }

        // 这里只为当前站点取得值表示。合流和跨块输入由 ILSpy 决定，不重新验证栈深。
        // 一个绑定若缺少必需的操作数，在 LowerBlock 统一附加指令位置并报告，禁止发布半个站点。
        private readonly int Start(int count) => (uint)count <= (uint)Stack.Count
            ? Stack.Count - count : throw new BadImageFormatException("发生求值栈下溢。");

        public readonly SlotState Peek(int depth) => Stack[Start(depth)];

        public readonly int Pop(out SlotState state)
        {
            int slot = Start(1);
            state = Stack[slot];
            Stack.RemoveAt(slot);
            return slot;
        }

        public readonly int Pop() => Pop(out _);

        /// <summary>一次取出连续的调用参数，保持 CIL 求值顺序。接收者在显式实参之前。</summary>
        public readonly int[] PopArguments(int count)
        {
            int first = Start(count);
            var slots = new int[count];
            for (int i = 0; i < slots.Length; i++) slots[i] = first + i;
            Stack.RemoveRange(first, count);
            return slots;
        }

        public readonly IrParameter Parameter(int index) => (uint)index < (uint)Parameters.Length
            ? Parameters[index] : throw new BadImageFormatException($"参数索引 {index} 越界。");

        public readonly IrLocal Local(int index) => (uint)index < (uint)Locals.Length
            ? Locals[index] : throw new BadImageFormatException($"局部变量索引 {index} 越界。");

        public bool CallError(IlInstruction instruction, string signature, string id, string reason) =>
            Error(id, $"{Display} 在 IL_{instruction.Offset:X4} 调用 {signature} 时，{reason}。");

        public bool Error(string id, string message)
        {
            if (Origin is { } source)
                message = $"{source.Document}({source.Line},{source.Column}): {message}";
            Diagnostics.Add(new Diagnostic(id, DiagnosticSeverity.Error, message));
            return false;
        }
    }

    /// <summary>需要按值复制与存储可原位借用是两项独立事实。可空载荷可被 null 替换，始终使用对象表示。</summary>
    internal static StackType StorageStack(TypeNameFormatter formatter, TypeInfo type, bool copy = false)
        => copy && !NullableTypeInfo.IsNullable(type) ? StackType.ValueType : StackTypeOf(formatter.EnumStorage(type) ?? type);

    /// <summary>保留取址时的闭合表示。Span 等值类型可以用 JS 对象表示，同时无需深复制。</summary>
    private static StackType? ValueStorage(ref LowerContext ctx, TypeInfo type, bool copy)
        => ValueStorage(ctx.Set, ctx.Formatter, type, copy);

    private static StackType? ValueStorage(AssemblySet set, TypeNameFormatter formatter, TypeInfo type, bool copy)
    {
        if (copy) return StorageStack(formatter, type, copy);
        if (TypeShapeInfo.HasByReferenceShape(type) || TypeShapeInfo.HasVectorShape(type) ||
            !TypeFacts.IsValueType(set, type, formatter) || TypeFacts.IsHostValue(set, type)) return null;
        return StorageStack(formatter, type);
    }

    private static TypeInfo OperandType(ref LowerContext ctx, IlInstruction insn) =>
        TokenResolver.TypeOf(ctx.OwnerAssembly, insn.Entity, ctx.Formatter, ctx.Inst);

    private static int ArgumentCount(MethodSignature<TypeInfo> signature) =>
        signature.ParameterTypes.Length + (signature.Header.IsInstance ? 1 : 0);

    private static void AddRuntime(ref LowerContext ctx, RuntimeOp operation, int[] arguments,
        StackType? resultType, TypeInfo? exactType = null, bool cloneReturn = false, StackType? valueStorage = null)
    {
        int? result = resultType.HasValue
            ? ctx.Push(resultType.Value, isStruct: resultType == StackType.ValueType, exactType: exactType)
            : null;
        ctx.Ops.Add(new IrRuntimeCall(result, resultType, operation, [.. arguments], CloneReturn: cloneReturn)
            { ValueStorage = valueStorage });
    }

    /// <summary>只读的基元、枚举和 JS 标量载体按值接收。</summary>
    private static int ScalarReceiver(ref LowerContext ctx, int slot, SlotState state, TypeInfo storage)
        => ReadReceiver(ref ctx, slot, state, StackTypeOf(storage));

    /// <summary>只读的接收者借用当前值。真实 byref 在调用时读取，已是值的操作数直接传递。</summary>
    private static int ReadReceiver(ref LowerContext ctx, int slot, SlotState state, StackType type)
    {
        if (state.Type != StackType.ManagedRef) return slot;
        var result = ctx.TemporarySlot;
        ctx.Ops.Add(new IrLoadIndirect(result, type, slot, NeedsClone: false));
        return result;
    }

    // A non-CIL operand lives only inside this site's binding expansion.
    // It must never change the verifier's stack height or reuse an input.
    private static int LiteralArgument(ref LowerContext ctx, object? value)
    {
        var slot = ctx.TemporarySlot;
        ctx.Ops.Add(new IrLoadConst(slot, value is int ? StackType.Int32 : StackType.Object, value));
        return slot;
    }

    // call .ctor 与 initobj 都要写回参数下方的地址。新构造的值虽然独立，目标可能已有活动别名。
    private static bool StoreConstructedValue(ref LowerContext ctx, TypeInfo type)
    {
        var value = ctx.Pop();
        var address = ctx.Pop();
        ctx.Ops.Add(new IrStoreIndirect(address, value, TypeFacts.NeedsValueCopy(ctx.Set, type, ctx.Formatter),
            MarshallingTable.For(type)));
        return true;
    }
}
