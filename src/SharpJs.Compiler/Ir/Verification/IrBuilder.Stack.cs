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
        bool IsDirectRef = false,
        TypeInfo? ExactType = null);

    /// <summary>单个基本块的可变验证状态。按引用传递，保证最大栈深与当前指令位置随降级同步更新。</summary>
    private struct LowerContext(
        AssemblySet set,
        ModuleRecord? ownerModule,
        MemberContext members,
        IReadOnlyDictionary<(int Assembly, int Type), ModuleRecord> moduleByType,
        BindingTable bindings,
        LoweringScope scope,
        string display,
        bool isInstance,
        ImmutableArray<IrParameter> parameters,
        ImmutableArray<IrLocal> locals,
        List<SlotState> stack,
        ImmutableArray<IrOp>.Builder ops,
        Dictionary<int, int> blockIdByOffset,
        int maxStackSlots,
        List<Diagnostic> diagnostics)
    {
        public AssemblySet Set = set;
        public required ILAstSession Session;
        public readonly bool NativeMember(ResolvedMethod method) =>
            WebProjection.IsNativeMember(method.Assembly, method.DeclaringType, method.Handle) ||
            Session.Records.Resolve(method.Assembly, method.DeclaringType, Formatter)?.Members.ContainsKey(method.Handle) == true;
        public ModuleRecord? OwnerModule = ownerModule;
        public readonly MemberContext Members = members;
        public readonly LoadedAssembly OwnerAssembly => Members.Assembly;
        public IReadOnlyDictionary<(int Assembly, int Type), ModuleRecord> ModuleByType = moduleByType;
        public readonly TypeNameFormatter Formatter => Members.Formatter;
        public BindingTable Bindings = bindings;
        public LoweringScope Scope = scope;
        public SourcePosition? Origin;
        public readonly Instantiation Inst => Members.Context;
        public string Display = display;
        public bool IsInstance = isInstance;
        public bool IsConstructor;
        public bool ReturnsValue;
        public ImmutableArray<IrParameter> Parameters = parameters;
        public ImmutableArray<IrLocal> Locals = locals;
        public List<SlotState> Stack = stack;
        public ImmutableArray<IrOp>.Builder Ops = ops;
        public Dictionary<int, int> BlockIdByOffset = blockIdByOffset;
        public int MaxStackSlots = maxStackSlots;
        public TypeInfo? ConstrainedType;
        /// <summary>当前虚调用的来源。取址验证复制上下文时也保留原接收者，不能从委托的形参栈重新猜测。</summary>
        public ReceiverLimit[]? ReceiverSources;
        /// <summary>
        /// 当前 callvirt 的用户实现槽名，只在本指令降级时有效。缺少槽时才执行白名单载体实现。
        /// </summary>
        public string? DispatchSlot;
        public IlInstruction? NextInstruction;
        public List<Diagnostic> Diagnostics = diagnostics;

        // 负槽只在当前块的 IR 展开中存活。取号后必须立即追加定义操作，不能推进 CIL 栈。
        public readonly int TemporarySlot => -1 - Ops.Count;

        public int Push(SlotState state)
        {
            var slot = Stack.Count;
            Stack.Add(state);
            if (Stack.Count > MaxStackSlots) MaxStackSlots = Stack.Count;
            return slot;
        }

        public int Push(StackType type, bool isFloat32 = false, bool isStruct = false, bool isDirectRef = false, TypeInfo? exactType = null)
            => Push(new SlotState(type, isFloat32, isStruct, isDirectRef, exactType));

        public bool TryPop(IlInstruction insn, out int slot, out SlotState state)
        {
            if (Stack.Count == 0)
            {
                Diagnostics.Add(new Diagnostic(DiagnosticIds.InvalidIL, DiagnosticSeverity.Error, $"{Display} 在 IL_{insn.Offset:X4} ({insn.Mnemonic}) 发生求值栈下溢。"));
                slot = -1;
                state = default;
                return false;
            }
            slot = Stack.Count - 1;
            state = Stack[slot];
            Stack.RemoveAt(slot);
            return true;
        }

        public bool Error(string id, string message)
        {
            if (Origin is { } source)
                message = $"{source.Document}({source.Line},{source.Column}): {message}";
            Diagnostics.Add(new Diagnostic(id, DiagnosticSeverity.Error, message));
            return false;
        }
    }

    private static StackType StorageStack(TypeNameFormatter formatter, TypeInfo type)
        => StackTypeOf(formatter.EnumStorage(type) ?? type);

    private static TypeInfo OperandType(ref LowerContext ctx, IlInstruction insn) =>
        TokenResolver.TypeOf(ctx.OwnerAssembly, insn.Entity, ctx.Formatter, ctx.Inst);

    private static int ArgumentCount(MethodSignature<TypeInfo> signature) =>
        signature.ParameterTypes.Length + (signature.Header.IsInstance ? 1 : 0);

    // CIL 从右向左弹出，IR 按求值顺序保存。实例接收者在显式实参之前。
    private static bool TryPopArgs(ref LowerContext ctx, IlInstruction instruction, int count, out int[] slots)
    {
        slots = new int[count];
        for (var i = count - 1; i >= 0; i--)
            if (!ctx.TryPop(instruction, out slots[i], out _)) return false;
        return true;
    }

    private static void AddRuntime(ref LowerContext ctx, RuntimeOp operation, int[] arguments,
        StackType? resultType, TypeInfo? exactType = null, bool cloneReturn = false)
    {
        int? result = resultType.HasValue
            ? ctx.Push(resultType.Value, exactType?.Display == "float32", resultType == StackType.ValueType, exactType: exactType)
            : null;
        ctx.Ops.Add(new IrRuntimeCall(result, resultType, operation, [.. arguments], CloneReturn: cloneReturn));
    }

    /// <summary>只读的基元和枚举适配按值接收。真实 byref 在调用时读取，已是值的操作数直接传递。</summary>
    private static int ScalarReceiver(ref LowerContext ctx, int slot, SlotState state, TypeInfo storage)
    {
        if (state.Type != StackType.ManagedRef || state.IsDirectRef) return slot;
        var result = ctx.TemporarySlot;
        ctx.Ops.Add(new IrLoadIndirect(result, StackTypeOf(storage), slot, NeedsClone: false));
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

    // call .ctor 与 initobj 都要写回参数下方的地址。新构造的值已经独立，无需再次复制。
    private static bool StoreConstructedValue(ref LowerContext ctx, IlInstruction insn, TypeInfo type)
    {
        if (!ctx.TryPop(insn, out var value, out _) || !ctx.TryPop(insn, out var address, out _)) return false;
        ctx.Ops.Add(new IrStoreIndirect(address, value, NeedsClone: false, MarshallingTable.For(type)));
        return true;
    }
}
