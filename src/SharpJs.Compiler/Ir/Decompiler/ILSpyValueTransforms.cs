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
        new TransformCollectionAndObjectInitializers(), new TreeConstants(), new TransformExpressionTrees(), new NamedArgumentTransform(),
        new InterpolatedStringTransform());

    /// <summary>挂起方法的入口只构造状态机。还原正文后才能识别表达式工厂和它的参数数组。</summary>
    /// <remarks>这里只合并工厂需要的初始化器。一般复合赋值仍保留 MoveNext 的原始站点。</remarks>
    private sealed class StateMachineTrees : IBlockTransform
    {
        private readonly StatementTransform trees = new(new ILInlining(), new ArrayWrites(new TransformArrayInitializers()),
            new TreeConstants(), new TransformExpressionTrees());

        public void Run(Block block, BlockTransformContext context)
        {
            if (block.Descendants.OfType<Call>().Any(c => c.Method.Name == nameof(System.Linq.Expressions.Expression.Lambda)
                && c.Method.DeclaringType?.FullName == typeof(System.Linq.Expressions.Expression).FullName))
                trees.Run(block, context);
        }
    }

    /// <summary>装箱的空 Nullable 常量经 initobj 和临时变量产生。把它还原到使用点，避免拆散工厂参数。</summary>
    private sealed class TreeConstants : IStatementTransform
    {
        public void Run(Block block, int pos, StatementTransformContext context)
        {
            var statement = block.Instructions[pos];
            if (statement is StObj { Target: LdLoca address, Value: DefaultValue value } && pos + 1 < block.Instructions.Count &&
                value.Type.IsKnownType(KnownTypeCode.NullableOfT) && value.Type.Equals(address.Variable.Type) &&
                BoxedConstant(block, pos, address.Variable) is { } read)
            {
                read.ReplaceWith(value);
                block.Instructions.RemoveAt(pos);
                context.RequestRerun(pos);
                return;
            }
            // ILSpy 要求形参声明紧邻 lambda。空值内联后，先前被这条赋值隔开的工厂调用
            // 也可以在不改变求值顺序的前提下，按普通栈槽规则内联。
            if (statement is StLoc { Variable.Kind: VariableKind.StackSlot, Value: Call call } &&
                call.Method.DeclaringType?.FullName == typeof(System.Linq.Expressions.Expression).FullName)
                ILInlining.InlineOneIfPossible(block, pos, InliningOptions.None, context);
        }

        // Roslyn 可让多处空值共用一个临时量。每个读点都必须紧跟其 initobj，且没有逃逸地址。
        private static LdLoc? BoxedConstant(Block block, int pos, ILVariable variable)
        {
            foreach (var address in variable.AddressInstructions)
                if (address is not LdLoca { Parent: StObj { Value: DefaultValue } }) return null;
            LdLoc? result = null;
            foreach (var load in variable.LoadInstructions)
            {
                var owner = load.Ancestors.FirstOrDefault(a => a.Parent == block);
                if (owner == null || owner.ChildIndex < 1 || owner.ChildIndex > block.Instructions.Count ||
                    block.Instructions[owner.ChildIndex - 1] is not StObj { Target: LdLoca previous, Value: DefaultValue } ||
                    previous.Variable != variable) return null;
                if (owner.ChildIndex != pos + 1) continue;
                if (result != null || load is not LdLoc { Parent: Box { Parent: Call constant } } read ||
                    constant.Method.DeclaringType?.FullName != typeof(System.Linq.Expressions.Expression).FullName ||
                    constant.Method.Name != nameof(System.Linq.Expressions.Expression.Constant)) return null;
                result = read;
            }
            return result;
        }
    }

    // ILSpy 会把稀疏写入补成完整的初始化器。按源写入的下标和右值身份恢复站点，
    // 只有原 IL 没有写入的位置才是补位，不能从右值是否为零或 null 反推。
    private sealed class ArrayWrites(IStatementTransform transform) : IStatementTransform
    {
        public void Run(Block block, int pos, StatementTransformContext context)
        {
            var instructions = block.Instructions;
            if (instructions[pos] is not StLoc { Value: NewArr { Indices.Count: 1 } array } allocation ||
                pos + 1 >= instructions.Count || instructions[pos + 1] is not StObj first) return;
            var stores = new List<(int Index, StObj Store)>();
            for (int i = pos + 1; i < instructions.Count; i++)
            {
                // 独立取址后经临时变量写回时，必须保留原地址站点，不能替换成元素写入。
                if (instructions[i] is StLoc { Value: LdElema address } && address.Array.MatchLdLoc(allocation.Variable))
                    return;
                if (instructions[i] is not StObj { Target: LdElema target } store ||
                    !target.Array.MatchLdLoc(allocation.Variable)) break;
                if (target.Indices is not [var subscript] || !subscript.MatchLdcI4(out int index)) return;
                stores.Add((index, store));
            }
            if (stores.Count == 0) return;
            transform.Run(block, pos, context);
            if (UpdatedStore(first)?.Parent is not Block { Kind: BlockKind.ArrayInitializer } group ||
                group.Instructions[0] is not StLoc { Value: NewArr replacement }) return;
            replacement.AddILRange(array);
            var writes = group.Instructions;
            foreach (var (index, original) in stores)
            {
                if ((uint)index >= writes.Count - 1 || UpdatedStore(original) is not { } write ||
                    writes[index + 1] != write)
                    throw new InvalidOperationException("Array initializer lost a verified element write.");
                write.AddILRange(original);
            }
            if (stores.Count == writes.Count - 1) return;
            int next = 0;
            // 上游要求下标严格递增。按原位置一次压缩，保留首项分配和显式默认值。
            writes.RemoveAll(item =>
            {
                if (item is not StObj) return false;
                if (next == stores.Count || stores[next].Index + 1 != item.ChildIndex) return true;
                next++;
                return false;
            });

            // StElem 发现栈宽不同时会插入无 IL 来源的转换，首项和后续项遵循同一规则。
            static StObj? UpdatedStore(StObj original) =>
                (original.Value.Parent is Conv { ILRangeIsEmpty: true } conv ? conv.Parent : original.Value.Parent) as StObj;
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
