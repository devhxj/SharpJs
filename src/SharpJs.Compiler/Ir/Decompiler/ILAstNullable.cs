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
            if (value is Instruction { Children: [NullableRead { RefInput: false, ResultType: StackType.Object } receiver, ..] } call &&
                CanUseOptionalAccess(call.Operation) && !ContainsRead(receiver.Children[0]) &&
                !call.Children.Skip(1).Any(ContainsRead))
            {
                call.Children[0] = receiver.Children[0];
                var access = new OptionalAccess(call, owner.Origin(inst));
                // JavaScript chains produce undefined. Reintroduce CLR null
                // when the result escapes instead of feeding a coalescing op.
                return inst.ResultType == IL.StackType.Void || inst.Parent is IL.NullCoalescingInstruction or IL.Block
                    ? access : new NullCoalescingValue(access, Constant(null, StackType.Object, access.Origin), access.Origin);
            }
            return new NullableRegion(value, NullableRepresentation(inst.ResultType), owner.Origin(inst));

            static bool ContainsRead(ILInstruction value) => value is NullableRead ||
                value is not NullableRegion && value.Children.Any(ContainsRead);
        }

        // JS 可选链会跳过实参求值。只有接收者可以直接使用且无需装箱或复制返回值时，
        // 才能把整个可空区域收缩到这一次成员访问。
        private static bool CanUseOptionalAccess(BoundOperation operation) => operation switch
        {
            BoundLoadField { ReceiverIsByRef: false, ReceiverIsValueType: false, NeedsClone: false } => true,
            BoundInvokeDelegate { CloneReturn: false } => true,
            BoundCall { CloneReturn: false, Target: IrInstanceCallTarget { ReceiverIsValueType: false,
                ReceiverIsByRef: false, ConstrainedNeedsBox: false, IsConstructorCall: false } method } =>
                method.RequiresNullCheck || !method.Assembly.Metadata.GetMethodDefinition(method.Handle)
                    .Attributes.HasFlag(System.Reflection.MethodAttributes.Virtual),
            _ => false
        };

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
