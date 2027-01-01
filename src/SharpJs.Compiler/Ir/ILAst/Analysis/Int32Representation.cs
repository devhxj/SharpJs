using SharpJs.Compiler.Emit;

namespace SharpJs.Compiler.Ir.ILAst;

/// <summary>从入口、运算与全部存储定义证明 JS 值已经是有符号 32 位整数。</summary>
/// <remarks>仅凭 i4 栈类型不能排除 JS boolean 和无符号数。调用分析可登记尚未核准的入口依赖，
/// 发射时只使用已经成立的事实。解构循环的列由各行提供证明。</remarks>
internal readonly struct Int32Representation(StructuredMethodIr function, bool isExport,
    IReadOnlySet<ILVariable>? signedIterations = null, Func<ILVariable, bool>? requires = null,
    Func<BoundCall, bool>? returnsSigned = null)
{
    /// <summary>消除存储介质后显式保留它提供的 i4 截断。发射时只有尚未规范化的值需要转换。</summary>
    internal static ILInstruction StoreValue(ILInstruction value) =>
        value is Instruction { Operation: BoundLoadConst { Value: int } } ? value :
            new Instruction(new BoundConv(StackType.Int32, IrConvKind.I4, StackType.Int32),
                StackType.Int32, [value], value.Origin);

    // 算术指令和相应的溢出、除余帮助方法交付的都是 i4 位模式。未知调用、可写地址和
    // JS 布尔值不具有这个保证。快照可能来自多次写入的局部，每条前驱都必须成立。
    // 各分支平分剩余的回溯次数，以免在循环定义或多层合流处反复展开同一子图。
    private const int IntegerProofBudget = 8;
    internal bool IsSignedValue(ILInstruction value, int budget = IntegerProofBudget) => value switch
    {
        Instruction { Operation: BoundLoadConst { Value: int } or BoundBinary { Type: StackType.Int32 }
            or BoundUnary { Type: StackType.Int32, Op: IrUnaryOp.Neg or IrUnaryOp.Not } } => true,
        Instruction { Operation: BoundConv { Kind: IrConvKind.I1 or IrConvKind.U1 or
            IrConvKind.I2 or IrConvKind.U2 or IrConvKind.I4 or IrConvKind.U4 } } => true,
        Instruction { Operation: BoundLoadElem { Type: StackType.Int32, Access: not ArrayAccess.Managed } } => true,
        Instruction { Operation: BoundStoreField { AssignedType: StackType.Int32, FieldMarshal.Kind: ValueKind.Int32 or ValueKind.UInt32 }
            or BoundStoreStaticField { AssignedType: StackType.Int32, FieldMarshal.Kind: ValueKind.Int32 or ValueKind.UInt32 } } => true,
        // 前者返回规范下标，后者交付 System.Index 相对于长度的有符号偏移（仍可越界）。
        Instruction { Operation: BoundDispatchCall { DispatchSlot: null, ResultType: StackType.Int32,
            RuntimeOperation: RuntimeOp.CheckArrayIndex or RuntimeOp.IndexOffset } } => true,
        // Value 在缺值时抛异常。GetValueOrDefault 还须证明回退值，且不能因此跳过回退实参的求值。
        Instruction { Operation: BoundRuntimeCall { Operation: RuntimeOp.NullableValue, ResultType: StackType.Int32,
            DispatchSlot: null, CloneReturn: false }, Children: [var receiver] } when budget > 0 =>
            IsSignedOrNull(receiver, budget - 1),
        Instruction { Operation: BoundRuntimeCall { Operation: RuntimeOp.NullableDefault, ResultType: StackType.Int32,
            DispatchSlot: null, CloneReturn: false }, Children: [var receiver, var fallback] } when budget > 0 =>
            IsSignedOrNull(receiver, budget / 2) && IsSignedValue(fallback, budget / 2),
        ConditionalValue choice when budget > 0 =>
            IsSignedValue(choice.WhenTrue, budget / 2) && IsSignedValue(choice.WhenFalse, budget / 2),
        Instruction { Operation: BoundCall { IntegerRange: not null } } => true,
        Instruction { Operation: BoundCall { ResultType: StackType.Int32 } call } => returnsSigned?.Invoke(call) == true,
        Instruction { Operation: BoundCapture { Access: CaptureAccess.Load, Marshal.Kind: ValueKind.Int32 } }
            when isExport => true,
        LdLoc { IsAddress: false, Variable: { IterationRange: not null, IsSingleDefinition: true } } => true,
        CapturedValue { InputRange: not null } => true,
        ComparisonValue => true,
        AssignmentResult { UnitStep: not null } => true,
        ShortCircuitValue logical => BooleanFacts.IsNormalized(logical),
        LdLoc { IsAddress: false, Variable: var source } when budget > 0 => IsSignedStorage(source, budget - 1),
        _ => false
    };

    /// <summary>可空载体的每个来源都必须是显式 null 或规范 i4。仅有 Nullable&lt;int&gt; 签名不能排除 undefined。</summary>
    internal bool IsSignedOrNull(ILInstruction value, int budget = IntegerProofBudget)
    {
        if (value is Instruction { Operation: BoundLoadConst { Value: null } }) return true;
        if (budget > 0 && value is ConditionalValue choice)
            return IsSignedOrNull(choice.WhenTrue, budget / 2) && IsSignedOrNull(choice.WhenFalse, budget / 2);
        if (budget > 0 && value is LdLoc { IsAddress: false, Variable: { StackType: StackType.Object,
                AddressCount: 0, Definitions: { Count: > 0 } stores } variable } load &&
            (load.AfterJoin || variable is { DeclareAtStore: true, IsSingleDefinition: true }) &&
            stores.Count == variable.StoreCount)
        {
            foreach (var store in stores)
                if (!IsSignedOrNull(store.Value, (budget - 1) / stores.Count)) return false;
            return true;
        }
        return IsSignedValue(value, budget);
    }

    internal bool IsSignedStorage(ILVariable variable, int budget = IntegerProofBudget - 1)
    {
        if (variable.StackType != StackType.Int32 || variable.AddressCount != 0) return false;
        if (variable.IsIterationVariable && signedIterations?.Contains(variable) == true) return true;
        if ((variable.Definitions?.Count ?? 0) != variable.StoreCount) return false;
        var initial = variable.Kind switch
        {
            VariableKind.Parameter => variable.SignedInput ||
                isExport && function.Method.Parameters[variable.Index].Marshal.Kind is ValueKind.Int32 or ValueKind.UInt32 ||
                requires?.Invoke(variable) == true,
            // 在声明处直接初始化的槽只需核实实际写入值，例如 charCodeAt 的 UTF-16 码元。
            // 其余槽可能先读取类型默认值，尤其 bool 默认值是 JS false。
            VariableKind.Local => variable.DeclareAtStore && variable.IsSingleDefinition ||
                function.Method.Locals[variable.Index].Marshal.Kind is ValueKind.Int32 or ValueKind.UInt32,
            _ => variable.DeclareAtStore
        };
        if (!initial) return false;
        if (variable.Definitions is { Count: > 0 } definitions)
            foreach (var definition in definitions)
                if (!IsSignedValue(definition.Value, budget / definitions.Count)) return false;
        return true;
    }
}
