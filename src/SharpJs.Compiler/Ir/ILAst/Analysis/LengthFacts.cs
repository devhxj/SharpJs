using SharpJs.Compiler.Bindings;

namespace SharpJs.Compiler.Ir.ILAst;

/// <summary>识别已验证的原生长度访问。只有向量的 ldlen 和经白名单核准的字符串长度才共享这些事实。</summary>
internal static class LengthFacts
{
    // 按模板实例识别，不能把宿主对象上的同名属性当成非负整数。
    internal static readonly InlineTemplate Text = InlineTemplate.Required("(__arg1).length", 1);
    private static readonly InlineTemplate Optional = InlineTemplate.Required("(__arg1)?.length", 1);

    internal static ILInstruction? Vector(ILInstruction? value) =>
        value is Instruction { Operation: BoundConv { Kind: IrConvKind.I4 or IrConvKind.U4 },
            Children: [Instruction { Operation: BoundArrayLength, Children: [var array] }] } ? array : null;

    /// <summary>条件既可直接测试 ldlen，也可先转换成 i4。成功取得长度即证明该次读取的数组非空。</summary>
    internal static LdLoc? VectorReceiver(ILInstruction value) =>
        value is Instruction { Operation: BoundArrayLength, Children: [LdLoc { IsAddress: false } input] } ? input :
        Vector(value) is LdLoc { IsAddress: false } vector ? vector : null;

    /// <summary>分配点的确切长度。用它替换后续读取前，还须证明向量未被宿主取得或转移。</summary>
    internal static int? AllocatedSize(Instruction array) => array switch
    {
        { Operation: BoundNewArray { Rank: 1, InitializerCount: > 0 } allocation } => allocation.InitializerCount,
        { Operation: BoundNewArray { Rank: 1 }, Children: [Instruction
            { Operation: BoundLoadConst { Value: int count and >= 0 } }] } => count,
        _ => null
    };

    /// <summary>记录通过条件后必有的最小长度。恰好等于 1 也有下界 1，但不能改写成非空测试。</summary>
    internal static (ILInstruction Value, int Minimum, bool NonEmptyTest)? Minimum(Transfer test, bool positive)
    {
        (test, positive) = test.UnderlyingCondition(positive);
        if (test.Children is not [var first, ..]) return null;
        if (test.End is Predicate branch && branch.BranchWhenTrue == positive) return (first, 1, true);
        if (test is not { End: Comparison { OperandType: StackType.Int32 } cmp,
            Children: [_, Instruction { Operation: BoundLoadConst { Value: int n and >= 0 } }] })
            return (first, 0, false);
        return cmp.Kind switch
        {
            IrCmpKind.Gt or IrCmpKind.GtUn when positive && n < int.MaxValue => (first, n + 1, n == 0),
            IrCmpKind.Le or IrCmpKind.LeUn when !positive && n < int.MaxValue => (first, n + 1, n == 0),
            IrCmpKind.Ge or IrCmpKind.GeUn when positive => (first, n, n == 1),
            IrCmpKind.Lt or IrCmpKind.LtUn when !positive => (first, n, n == 1),
            IrCmpKind.Eq or IrCmpKind.NeUn when (cmp.Kind == IrCmpKind.Eq) == positive => (first, n, false),
            IrCmpKind.Eq or IrCmpKind.NeUn when n == 0 => (first, 1, true),
            _ => (first, 0, false)
        };
    }

    /// <summary>已证实 ^distance 在半开区间内。使用方还须确认 length 来自同一接收者。</summary>
    internal static (ILInstruction Length, ILInstruction Distance)? FromEnd(ILInstruction offset, int minimum) =>
        offset is Instruction { Operation: BoundBinary { Type: StackType.Int32, Op: IrBinaryOp.Sub },
            Children: [var length, var distance] } && Int32Range.Of(distance) is { Min: > 0 } range &&
            range.Max <= minimum ? (length, distance) : null;

    /// <summary>只看直接解引用。待执行的判空或其它调用都不能作为无副作用的长度读取。</summary>
    internal static LdLoc? Receiver(ILInstruction value)
    {
        var receiver = value is Instruction { Operation: BoundCall { Target: IrInlineCallTarget target },
            Children: [var text] } && target.Template == Text ? text : Vector(value);
        return receiver is LdLoc { IsAddress: false, Variable.AddressCount: 0 } load ? load : null;
    }

    internal static bool IsOptional(Instruction value) =>
        value.Operation is BoundCall { Target: IrInlineCallTarget target } && target.Template == Optional;

    /// <summary>原生长度始终有值，只有接收者缺失才会选择回退表达式。</summary>
    internal static Instruction OptionalRead(LdLoc input, ILInstruction present) =>
        new(new BoundCall(StackType.Object, new IrInlineCallTarget(Optional), 1, false),
            StackType.Object, [input], present.Origin);
}
