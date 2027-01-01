using ICSharpCode.Decompiler.IL;
using OperatorDeclaration = ICSharpCode.Decompiler.CSharp.Syntax.OperatorDeclaration;
using OperatorType = ICSharpCode.Decompiler.CSharp.Syntax.OperatorType;
using ICSharpCode.Decompiler.IL.Transforms;
using ICSharpCode.Decompiler.TypeSystem;

namespace SharpJs.Compiler.Ir;

/// <summary>记录 ILSpy 合并表达式时会丢失的原始读、运算、转换和写入。</summary>
/// <remarks>访问器按节点身份找回已验证的操作。每次读取独占这些引用，流水线不能跨方法保留它们。</remarks>
internal sealed class RecoverySites
{
    internal sealed record Update(ILInstruction Load, ILInstruction Operator, Conv? Conversion, ILInstruction Store);
    internal readonly Dictionary<ILInstruction, Update> Updates = new(ReferenceEqualityComparer.Instance);
    internal readonly List<CallInstruction> Deconstructors = [];
    /// <summary>仅记录 SwitchOnStringTransform 实际折叠的字符串调用，保留原节点供站点校验。</summary>
    internal HashSet<CallInstruction>? SwitchCalls;
    internal bool Initializers;
    internal bool NeedsDefiniteAssignment;
}

/// <summary>在块内挑选可恢复的语句，先保存操作身份，再交给 ILSpy 折叠。</summary>
/// <remarks>读取时记录的候选只控制变换选择。具体重写仍要通过块形状和访问器的绑定检查。</remarks>
internal sealed class HighLevelStatements : IBlockTransform
{
    // C# 解构和条件运算符的元数据名称。候选识别和折叠后的绑定使用同一组规则。
    private const string Deconstruct = "Deconstruct";
    internal static OperatorType? Operator(IMethod method) =>
        method.IsOperator ? OperatorDeclaration.GetOperatorType(method.Name) : null;

    private static bool IsTruthOperator(IMethod method) =>
        Operator(method) is OperatorType.False or OperatorType.True;

    internal static string? ShortCircuitPredicate(IMethod method) => Operator(method) switch
    {
        OperatorType.BitwiseAnd => OperatorDeclaration.GetName(OperatorType.False),
        OperatorType.BitwiseOr => OperatorDeclaration.GetName(OperatorType.True),
        _ => null
    };

    private static bool IsSpan(IType? type) =>
        type?.GetDefinition()?.KnownTypeCode is KnownTypeCode.SpanOfT or KnownTypeCode.ReadOnlySpanOfT;

    /// <summary>随原始 IL 的单次遍历收集线索，只有可能发生折叠时才分配记录表。</summary>
    internal struct Candidates
    {
        private bool arithmetic, writes, initializer, needsRecovery;
        private int calls;
        internal bool NeedsDefiniteAssignment { readonly get; private set; }

        internal void Observe(ILInstruction node)
        {
            if (node is BinaryNumericInstruction or Call { Method.IsOperator: true }) arithmetic = true;
            if (node is NewArr or NewObj || node is CallInstruction && ++calls >= 2) initializer = true;
            // ldloca 可以只用于先写后读的临时量。让 ILSpy 同时判定是否真的需要隐式默认值工厂。
            if (node is LdLoca or CallInstruction { Method.Name: Deconstruct } ||
                node is NewObj ctor && ctor.Method.DeclaringType?.IsKnownType(KnownTypeCode.DefaultInterpolatedStringHandler) == true)
                NeedsDefiniteAssignment = true;
            if (node is StObj || node is CallInstruction { Method.IsAccessor: true } accessor &&
                accessor.Method.ReturnType.IsKnownType(KnownTypeCode.Void)) writes = true;
            if (node is LdVirtFtn || node is CallInstruction call && IsTruthOperator(call.Method)) needsRecovery = true;
        }

        internal readonly RecoverySites? CreateSites() =>
            initializer || NeedsDefiniteAssignment || needsRecovery || arithmetic && writes
                ? new RecoverySites { Initializers = initializer, NeedsDefiniteAssignment = NeedsDefiniteAssignment } : null;
    }

    internal StatementTransform? Upstream { get; set; }
    internal RecoverySites? Current { get; set; }
    private readonly StatementTransform initializers = ILAstPipeline.Initializers();
    private readonly StatementTransform expressions = new(new VerifiedExpressions(),
        new PreserveStructCopies(), new UserDefinedLogicTransform());

    /// <summary>字段令牌由已验证的 Span 工厂消费。ILSpy 会合成无 CIL 站点的数组、写入及转换，
    /// 此处仅阻止这一步，保留同一语句中其他初始化器和表达式树的恢复。</summary>
    private sealed class VerifiedExpressions : ExpressionTransforms
    {
        protected override void VisitNewObj(NewObj inst)
        {
            if (!IsSpan(inst.Method.DeclaringType) || inst.Arguments is not [var address, _] ||
                address.UnwrapConv(ConversionKind.StopGCTracking) is not LdsFlda || inst.Parent is not { } parent)
            {
                base.VisitNewObj(inst);
                return;
            }

            // 同一组 RVA 地址和长度既可能还原为 UTF-8 字面量，也可能展开成合成数组。
            // 保留 ILSpy 已验证的 LdStrUtf8。合成数组没有对应的分配和写入站点，
            // 仍用原始构造器读取字段所属映像中的指定区间。
            var index = inst.ChildIndex;
            base.VisitNewObj(inst);
            if (parent.Children[index] is Block { Kind: BlockKind.ArrayInitializer } initializer)
                initializer.ReplaceWith(inst);
        }

        protected override void VisitCall(Call inst)
        {
            if (IsSpan(inst.Method.ReturnType) && inst.Arguments is [var data] &&
                data.UnwrapConv(ConversionKind.StopGCTracking) is LdMemberToken { Member: IField })
                Default(inst);
            else base.VisitCall(inst);
        }
    }

    private sealed class PreserveStructCopies : IStatementTransform
    {
        private readonly IStatementTransform assignments = new TransformAssignment();
        public void Run(Block block, int pos, StatementTransformContext context)
        {
            // An inline assignment to a struct local would discard the
            // verified stloc copy boundary and turn two values into aliases.
            if (block.Instructions[pos] is StLoc { Variable: { StackType: ICSharpCode.Decompiler.IL.StackType.VT } source } &&
                source.Type.IsReferenceType != true && pos + 1 < block.Instructions.Count &&
                block.Instructions[pos + 1] is StLoc { Value: LdLoc read } && read.Variable == source) return;
            assignments.Run(block, pos, context);
        }
    }

    public void Run(Block block, BlockTransformContext context)
    {
        if (Current is not { } sites || context.IndexOfFirstAlreadyTransformedInstruction == 0) return;
        context.IndexOfFirstAlreadyTransformedInstruction = Math.Min(
            context.IndexOfFirstAlreadyTransformedInstruction, block.Instructions.Count);
        if (sites.Initializers)
        {
            // The upstream groups replace stloc + writes by a block expression.
            // Keep its own prefix in this block, including named arguments.
            initializers.Run(block, context);
            context.IndexOfFirstAlreadyTransformedInstruction = block.Instructions.Count;
        }
        bool deconstruction = false, candidate = false;
        for (int i = 0; i < context.IndexOfFirstAlreadyTransformedInstruction; i++)
        {
            var statement = block.Instructions[i];
            // A direct call to a struct constructor writes to an existing
            // address. The expression pass can turn it into a synthetic
            // newobj with no corresponding allocation in the verified IL.
            if (statement is StObj { Value: NewObj { ILRangeIsEmpty: true } ctor } && !IsSpan(ctor.Method.DeclaringType)) return;
            if (statement is CallInstruction { Method.Name: Deconstruct } call)
            {
                sites.Deconstructors.Add(call);
                deconstruction = true;
            }
            if (statement is StObj or CallInstruction { Method.IsAccessor: true })
            {
                var value = statement is StObj write ? write.Value : ((CallInstruction)statement).Arguments.LastOrDefault();
                if (value is StLoc local) value = local.Value;
                // Prefix increment can save the new value in a temporary
                // immediately before the write. Keep the original operator
                // before TransformAssignment contracts the pair.
                if (value is LdLoc saved && i > 0 && block.Instructions[i - 1] is StLoc capture &&
                    capture.Variable == saved.Variable) value = capture.Value;
                var conversion = value as Conv;
                var operation = conversion?.Argument ?? value;
                var left = operation switch
                {
                    BinaryNumericInstruction binary => binary.Left,
                    DynamicBinaryOperatorInstruction binary => binary.Left,
                    DynamicUnaryOperatorInstruction unary => unary.Operand,
                    Call { Method.IsOperator: true, Arguments.Count: > 0 } user => user.Arguments[0],
                    _ => null
                };
                if (left is LdLoc read && i > 0 && block.Instructions[i - 1] is StLoc previous &&
                    previous.Variable == read.Variable) left = previous.Value;
                if (left is LdObj or CallInstruction { Method.IsAccessor: true })
                {
                    var key = left is LdObj load ? load.Target : left;
                    var update = new RecoverySites.Update(left, operation!, conversion, statement);
                    sites.Updates.TryAdd(key, update);
                    // 后置自增可保留写端地址，并把旧值临时变量的 stloc 区间赋给合成运算。
                    // 两端指向同一组已验证操作，由 ILSpy 判定它们是否能合并，不按字段名查找。
                    if (statement is StObj store) sites.Updates.TryAdd(store.Target, update);
                    candidate = true;
                }
            }
            if (!candidate && statement.Descendants.Any(n => n is LdVirtFtn or LocAlloc or DynamicInstruction ||
                n is Call call && IsTruthOperator(call.Method) ||
                n is NewObj allocation && IsSpan(allocation.Method.DeclaringType)))
                candidate = true;
        }
        // The upstream deconstruction matcher is internal. Invoke the
        // library's complete statement group only for its candidate blocks.
        if (deconstruction) Upstream!.Run(block, context);
        else if (candidate) expressions.Run(block, context);
    }

    public override string ToString() => nameof(HighLevelStatements);
}
