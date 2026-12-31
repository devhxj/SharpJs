namespace SharpJs.Compiler.Ir.ILAst;

/// <summary>汇总结构化表达式的非空证明，供白名单优化与接收者检查共用。</summary>
/// <remarks>分支事实只对原来的使用点有效。只有未取址、声明支配使用的单次定义可追溯到右值。</remarks>
internal static class ReferenceFacts
{
    /// <summary>追溯受声明支配的单次赋值，证明引用的实际构造类型。仅有非空或向上转换的声明类型不够。</summary>
    internal static string? ConstructedType(ILInstruction value) => Source(value) switch
    {
        Instruction { Operation: BoundNewObj { IsValueType: false } allocation } => allocation.TypeKey,
        Instruction { Operation: BoundCapture { Access: CaptureAccess.Load } capture } => capture.ConstructedType,
        _ => null
    };

    internal static ILInstruction? Source(ILInstruction value)
    {
        // 极长的别名链也要追溯到源头，否则逃逸分析会漏掉链末端的读取。
        // 仅在长链上分配集合，以便遇到循环定义时安全退出。
        int depth = 0;
        HashSet<ILInstruction>? visited = null;
        while (value is LdLoc { IsAddress: false, Variable: { IsSingleDefinition: true, DeclareAtStore: true,
            Definitions: [var definition] } })
        {
            if (++depth > 12 && !(visited ??= []).Add(value)) return null;
            value = definition.Value;
        }
        return value;
    }

    internal static bool NonNull(ILInstruction value, bool nonNullThis = false, int depth = 0) => depth < 12 && value switch
    {
        ComparisonValue or ShortCircuitValue or Instruction { Operation: BoundLoadConst { Value: not null }
            or BoundBinary or BoundUnary } => true,
        LdLoc { IsAddress: false, Variable: { Kind: VariableKind.Parameter, AddressCount: 0, StoreCount: 0, StackType: StackType.Int32
            or StackType.Int64 or StackType.Float64 } } => true,
        LdLoc { Variable: { Kind: VariableKind.Parameter, Index: 0, StoreCount: 0, AddressCount: 0 } }
            when nonNullThis => true,
        Instruction { Operation: BoundCall { Target: IrInlineCallTarget { Template.ProducesPrimitive: true } } } => true,
        Instruction { Operation: BoundNewObj or BoundNewArray or BoundNewException or
            BoundCapture { Access: CaptureAccess.Load, ConstructedType: not null }
            or BoundBox { AlwaysAllocates: true } } or Instruction { NonNullResult: true } or
            Instruction { Operation: BoundCall { Target: IrHostCallTarget
                { Member.Operation: Metadata.HostOperation.Literal } } } or
            DelegateValue or ExpressionFactoryValue or InterpolatedStringValue or LdLoc { NonNull: true } => true,
        OrderedValue ordered => NonNull(ordered.Children[^1], nonNullThis, depth + 1),
        AssignmentResult assignment => NonNull(assignment.Store.Value, nonNullThis, depth + 1),
        NullCoalescingStore or NullCoalescingValue => NonNull(value.Children[1], nonNullThis, depth + 1),
        // castclass 成功时保留原引用。非空输入至多引发类型异常，不能在成功路径变成 null。
        Instruction { Operation: BoundCastClass, Children: [var source] } => NonNull(source, nonNullThis, depth + 1),
        ConditionalValue c => NonNull(c.WhenTrue, nonNullThis, depth + 1) && NonNull(c.WhenFalse, nonNullThis, depth + 1),
        LdLoc { Variable: { IsSingleDefinition: true, DeclareAtStore: true, Definitions: [var definition] } } =>
            NonNull(definition.Value, nonNullThis, depth + 1),
        _ => false
    };

    /// <summary>内部构造值或显式 null 不会是 undefined。宿主属性和未知参数仍需空值归一化。</summary>
    internal static bool Defined(ILInstruction value, int depth = 0) => depth < 12 && value switch
    {
        Instruction { Operation: BoundIsInst or BoundLoadConst { Value: null } } => true,
        ConditionalValue c => Defined(c.WhenTrue, depth + 1) && Defined(c.WhenFalse, depth + 1),
        LdLoc { IsAddress: false, Variable: { IsSingleDefinition: true, DeclareAtStore: true, Definitions: [var definition] } } =>
            Defined(definition.Value, depth + 1),
        _ => NonNull(value)
    };
}
