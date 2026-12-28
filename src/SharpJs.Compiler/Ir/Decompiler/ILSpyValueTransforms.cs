using ICSharpCode.Decompiler.IL;
using ICSharpCode.Decompiler.IL.ControlFlow;
using ICSharpCode.Decompiler.IL.Transforms;
using ICSharpCode.Decompiler.TypeSystem;

namespace SharpJs.Compiler.Ir;

internal sealed partial class ILAstPipeline
{
    // Use the upstream comparison and decimal rules, while retaining verified
    // memory operations and explicit async protocol calls at their CIL sites.
    private sealed class EarlyValues : EarlyExpressionTransforms
    {
        protected override void VisitStObj(StObj inst)
        {
            // ILSpy 的插值恢复需要先把对处理器局部地址的构造写入还原成 stloc。
            // 其他间接写入仍保留验证过的地址、复制与截断语义。
            if (inst.Value is NewObj && inst.Type.IsKnownType(KnownTypeCode.DefaultInterpolatedStringHandler))
                base.VisitStObj(inst);
            else Default(inst);
        }
        protected override void VisitLdObj(LdObj inst) => Default(inst);
        protected override void VisitCall(Call inst) => Default(inst);

        protected override void VisitNewObj(NewObj inst)
        {
            if (inst.ILRangeIsEmpty || inst.Method.DeclaringType?.IsKnownType(KnownTypeCode.Decimal) != true)
            {
                Default(inst);
                return;
            }
            var parent = inst.Parent;
            var index = inst.ChildIndex;
            base.VisitNewObj(inst);
            if (parent?.Children[index] is LdcDecimal literal) literal.AddILRange(inst);
        }
    }

    internal static StatementTransform Initializers() => new(new ArrayWrites(new TransformArrayInitializers()),
        new TransformCollectionAndObjectInitializers(), new TransformExpressionTrees(), new NamedArgumentTransform(),
        new InterpolatedStringTransform());

    // ILSpy creates a fresh newarr and fresh stores, including padding for
    // missing elements. Only the RHS objects survive the transformation.
    // Reattach each verified site by identity and discard synthetic padding.
    private sealed class ArrayWrites(IStatementTransform transform) : IStatementTransform
    {
        public void Run(Block block, int pos, StatementTransformContext context)
        {
            var instructions = block.Instructions;
            if (instructions[pos] is not StLoc { Value: NewArr { Indices.Count: 1 } array } allocation ||
                pos + 1 >= instructions.Count || instructions[pos + 1] is not StObj first) return;
            List<StObj> stores = [];
            for (int i = pos + 1; i < instructions.Count &&
                instructions[i] is StObj { Target: LdElema { Array: LdLoc read } } store &&
                read.Variable == allocation.Variable; i++) stores.Add(store);
            // A separate address temporary plus stind has distinct reference
            // semantics and cannot be substituted by an element store.
            if (stores.Count == 0 || pos + 1 + stores.Count < instructions.Count &&
                instructions[pos + 1 + stores.Count] is StLoc { Value: LdElema { Array: LdLoc address } } &&
                address.Variable == allocation.Variable) return;
            transform.Run(block, pos, context);
            if (first.Value.Parent is not StObj { Parent: Block { Kind: BlockKind.ArrayInitializer } group } ||
                group.Instructions[0] is not StLoc { Value: NewArr replacement }) return;
            replacement.AddILRange(array);
            int next = 0;
            for (int i = 1; i < group.Instructions.Count; i++)
            {
                if (group.Instructions[i] is not StObj write) return;
                if (next < stores.Count && ReferenceEquals(write.Value, stores[next].Value))
                    write.AddILRange(stores[next++]);
                else if (write.Value.ILRangeIsEmpty && write.Value is
                    LdcI4 { Value: 0 } or LdcI8 { Value: 0 } or LdcF4 { Value: 0 } or LdcF8 { Value: 0 } or LdNull or DefaultValue)
                    group.Instructions.RemoveAt(i--);
            }
        }
    }

    private static bool IsNullableBoolean(IType? type) =>
        type is ParameterizedType nullable && nullable.IsKnownType(KnownTypeCode.NullableOfT) &&
        nullable.TypeArguments[0].IsKnownType(KnownTypeCode.Boolean);

    // Roslyn can emit the complement of ILSpy's three-valued pattern.
    // Both arguments must already be locals. Only the side-effect-free
    // Nullable<bool> reads may disappear with the branch.
    private static void RecoverInvertedBooleanOperators(ILFunction function)
    {
        foreach (var branch in function.Descendants.OfType<IfInstruction>().ToArray())
        {
            var exit = branch.TrueInst as Leave;
            var fallthrough = exit != null && branch.FalseInst is Nop && branch.Parent is Block block &&
                branch.ChildIndex + 1 < block.Instructions.Count && block.Instructions[branch.ChildIndex + 1] is Leave next &&
                next.TargetContainer == exit.TargetContainer ? next : null;
            if ((exit?.Value ?? branch.TrueInst) is not LdLoc yes || (fallthrough?.Value ?? branch.FalseInst) is not LdLoc no ||
                !branch.Condition.MatchLogicAnd(out var negated, out var right) ||
                !negated.MatchLogicNot(out var left) || !right.MatchLogicOr(out var second, out var present) ||
                Read(left, nameof(Nullable<bool>.GetValueOrDefault)) is not { } a ||
                Read(second, nameof(Nullable<bool>.GetValueOrDefault)) is not { } b ||
                Read(present, "get_" + nameof(Nullable<bool>.HasValue)) != a) continue;
            ILInstruction? operation = (yes.Variable, no.Variable) switch
            {
                var (x, y) when x == a && y == b => new ThreeValuedBoolAnd(yes.Clone(), no.Clone()),
                var (x, y) when x == b && y == a => new ThreeValuedBoolOr(no.Clone(), yes.Clone()),
                _ => null
            };
            if (operation == null) continue;
            operation.AddILRange(branch);
            if (fallthrough != null)
            {
                fallthrough.Value = operation;
                ((Block)branch.Parent!).Instructions.RemoveAt(branch.ChildIndex);
            }
            else branch.ReplaceWith(operation);
        }

        static ILVariable? Read(ILInstruction input, string method) =>
            input is Call { Method: var callee, Arguments: [LdLoca address] } &&
            callee.Name == method && IsNullableBoolean(callee.DeclaringType)
                ? address.Variable : null;
    }
}
