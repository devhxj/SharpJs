using System.Collections.Immutable;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Il;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Modules;

namespace SharpJs.Compiler.Ir;

public static partial class IrBuilder
{
    /// <summary>槽的栈类别参与控制流合并，精确类型和引用形态用于当前路径的复制与分派。</summary>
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
        LoadedAssembly ownerAssembly,
        IReadOnlyDictionary<(int Assembly, int Type), ModuleRecord> moduleByType,
        TypeNameFormatter formatter,
        BindingTable bindings,
        LoweringScope scope,
        Instantiation inst,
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
        public ModuleRecord? OwnerModule = ownerModule;
        public LoadedAssembly OwnerAssembly = ownerAssembly;
        public IReadOnlyDictionary<(int Assembly, int Type), ModuleRecord> ModuleByType = moduleByType;
        public TypeNameFormatter Formatter = formatter;
        public BindingTable Bindings = bindings;
        public LoweringScope Scope = scope;
        public SourcePosition? Origin;
        public Instantiation Inst = inst;
        public string Display = display;
        public bool IsInstance = isInstance;
        public ImmutableArray<IrParameter> Parameters = parameters;
        public ImmutableArray<IrLocal> Locals = locals;
        public List<SlotState> Stack = stack;
        public ImmutableArray<IrOp>.Builder Ops = ops;
        public Dictionary<int, int> BlockIdByOffset = blockIdByOffset;
        public int MaxStackSlots = maxStackSlots;
        public TypeInfo? ConstrainedType;
        /// <summary>
        /// 当前 callvirt 声明在接口上时接收者的接口槽名。实例调用先分派到该槽，命中白名单的调用只在槽缺失时
        /// 回退到原生载体实现。只在整个调用指令的降级期间有效。
        /// </summary>
        public string? InterfaceSlot;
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
                Diagnostics.Add(new Diagnostic(DiagnosticIds.InvalidIL, DiagnosticSeverity.Error, $"{Display} 在 IL_{insn.Offset:X4} ({insn.OpCode.Mnemonic}) 发生求值栈下溢。"));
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

    private static StackType StorageStack(AssemblySet set, TypeNameFormatter formatter, TypeInfo type)
        => StackTypeOf(TypeFacts.EnumStorage(set, type, formatter) ?? type);

    private static TypeInfo OperandType(ref LowerContext ctx, IlInstruction insn) =>
        TokenResolver.TypeOf(ctx.OwnerAssembly, MetadataTokens.EntityHandle(insn.Operand.Token), ctx.Formatter, ctx.Inst);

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
