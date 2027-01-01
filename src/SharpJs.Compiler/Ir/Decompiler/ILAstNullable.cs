using SharpJs.Compiler.Ir.ILAst;
using IL = ICSharpCode.Decompiler.IL;

namespace SharpJs.Compiler.Ir;

internal sealed partial class ILAstTranslation
{
    private sealed partial class Expressions
    {
        // Lifted operators are eager in both inputs, even if the first is
        // absent. Only evaluation of the underlying operator is conditional.
        private ILInstruction Lift(IL.ILInstruction inst, IL.ILInstruction[] inputs, List<StLoc> prefix,
            Func<ILInstruction[], ILInstruction> apply)
        {
            var origin = owner.Origin(inst);
            var values = new LdLoc[inputs.Length];
            for (int i = 0; i < inputs.Length; i++)
                values[i] = owner.Snapshot(Read(inputs[i], prefix), prefix, "lifted operand");
            LdLoc Load(int index) => new(values[index].Variable, values[index].Origin);
            Transfer Present(int index) => new(new Predicate(true, StackType.Object), [Load(index)], origin);
            ILInstruction Bit(bool value) => Constant(value ? 1 : 0, StackType.Int32, origin);
            var result = apply([.. Enumerable.Range(0, inputs.Length).Select(Load)]);
            bool csharp = inst is IL.Comp { LiftingKind: IL.ComparisonLiftingKind.CSharp };
            ILInstruction absent = csharp ? Bit(false) : Constant(null, StackType.ValueType, origin);
            if (values.Length == 1) return new ConditionalValue(Present(0), result, absent);
            if (csharp && inst is IL.Comp { Kind: IL.ComparisonKind.Equality or IL.ComparisonKind.Inequality } comparison)
            {
                bool ne = comparison.Kind == IL.ComparisonKind.Inequality;
                return new ConditionalValue(Present(0),
                    new ConditionalValue(Present(1), result, Bit(ne)),
                    new ConditionalValue(Present(1), Bit(ne), Bit(!ne)));
            }
            return new ConditionalValue(Present(0), new ConditionalValue(Present(1), result, absent), absent);
        }

        protected override ILInstruction VisitThreeValuedBoolAnd(IL.ThreeValuedBoolAnd inst, List<StLoc> prefix) =>
            Apply(inst, new BoundRuntimeCall(StackType.ValueType, RuntimeOp.LiftedAnd, 2, false), [inst.Left, inst.Right], prefix);

        protected override ILInstruction VisitThreeValuedBoolOr(IL.ThreeValuedBoolOr inst, List<StLoc> prefix) =>
            Apply(inst, new BoundRuntimeCall(StackType.ValueType, RuntimeOp.LiftedOr, 2, false), [inst.Left, inst.Right], prefix);

        protected override ILInstruction VisitNullableRewrap(IL.NullableRewrap inst, List<StLoc> prefix)
        {
            var value = Lazy(inst.Argument);
            var origin = owner.Origin(inst);
            if (GuardedReceiver(value) is not { } access)
                return new NullableRegion(value, NullableRepresentation(inst.ResultType), origin);

            var input = access.Children[0].Children[0];
            if (value == access && CallTargetFacts.CanUseOptionalAccess(access.Operation))
            {
                access.Children[0] = input;
                var optional = new OptionalAccess(access, origin);
                // 只有 ?? 的左操作数能消费 undefined。右操作数可能直接成为表达式结果，必须恢复 CLR null。
                return inst.ResultType == IL.StackType.Void || inst.Parent is IL.Block ||
                    inst.Parent is IL.NullCoalescingInstruction coalescing && coalescing.ValueInst == inst
                    ? optional : new NullCoalescingValue(optional, Constant(null, StackType.Object, origin), origin);
            }

            // 静态载体和多级解引用没有直接的 JS 可选调用形式。只把第一个接收者提到测试处，
            // 其余实参及后继访问都留在非空分支。这样后续普通解引用失败仍抛出原始异常。
            var receiver = input is LdLoc { IsAddress: false, Variable.AddressCount: 0 } load
                ? load : owner.Snapshot(input, prefix, "conditional receiver");
            access.Children[0] = new LdLoc(receiver.Variable, receiver.Origin);
            return new ConditionalValue(new Transfer(new Predicate(true, StackType.Object), [receiver], origin),
                value, Constant(null, StackType.Object, origin));
        }

        /// <summary>寻找本区域唯一的引用型解包。它必须是第一个必求值的操作数，不能跨过短路、按址或复制。</summary>
        private static Instruction? GuardedReceiver(ILInstruction value)
        {
            while (value is Instruction { Operation: BoundCall or BoundRuntimeCall or BoundInvokeDelegate or
                BoundLoadField or BoundLoadElem or BoundConv or BoundArrayLength, Children: [var first, ..] } operation)
            {
                for (int i = 1; i < operation.Children.Length; i++)
                    if (ContainsRead(operation.Children[i])) return null;
                if (first is NullableRead { RefInput: false, RefOutput: false, ResultType: StackType.Object,
                    Children: [{ ResultType: StackType.Object } input] } && !ContainsRead(input))
                    return operation;
                value = first;
            }
            return null;

            // 嵌套区域有自己的退出标记。独立的语句容器则可能隐藏同一区域的其它读取。
            static bool ContainsRead(ILInstruction item) => item is NullableRead or ContainerValue ||
                item is not NullableRegion && item.Children.Any(ContainsRead);
        }

        protected override ILInstruction VisitNullableUnwrap(IL.NullableUnwrap inst, List<StLoc> prefix)
        {
            if (!inst.Ancestors.Any(a => a is IL.NullableRewrap)) throw new Rejected(inst, "no enclosing nullable region");
            return new NullableRead(Read(inst.Argument, prefix), NullableRepresentation(inst.ResultType),
                inst.RefInput, inst.RefOutput, owner.Origin(inst));
        }

        private static StackType NullableRepresentation(IL.StackType type) =>
            type == IL.StackType.VT ? StackType.ValueType : Representation(type);
    }
}
