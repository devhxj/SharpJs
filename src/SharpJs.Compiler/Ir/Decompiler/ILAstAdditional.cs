using System.Globalization;
using System.Numerics;
using SharpJs.Compiler.Ir.ILAst;
using IL = ICSharpCode.Decompiler.IL;
using static SharpJs.Compiler.Ir.MethodStructurer;

namespace SharpJs.Compiler.Ir;

internal sealed partial class ILAstTranslation
{
    private sealed partial class Expressions
    {
        private static Comparison ComparisonOf(IL.Comp c)
        {
            var unsigned = c.Sign == ICSharpCode.Decompiler.TypeSystem.Sign.Unsigned;
            var kind = c.Kind switch
            {
                IL.ComparisonKind.Equality => IrCmpKind.Eq,
                IL.ComparisonKind.Inequality => IrCmpKind.NeUn,
                IL.ComparisonKind.LessThan => unsigned ? IrCmpKind.LtUn : IrCmpKind.Lt,
                IL.ComparisonKind.LessThanOrEqual => unsigned ? IrCmpKind.LeUn : IrCmpKind.Le,
                IL.ComparisonKind.GreaterThan => unsigned ? IrCmpKind.GtUn : IrCmpKind.Gt,
                _ => unsigned ? IrCmpKind.GeUn : IrCmpKind.Ge
            };
            return new Comparison(Representation(c.InputType), kind);
        }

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

        protected override ILInstruction VisitDefaultValue(IL.DefaultValue inst, List<StLoc> prefix)
        {
            var origin = owner.Origin(inst);
            var site = inst is { ILRangeIsEmpty: true, Parent: IL.StLoc store } ? owner.Site(store) : owner.Site(inst);
            if (site.LastOrDefault() is BoundInitObj init)
                return Operation(init with { IsRefCell = false }, origin);
            return inst.ResultType switch
            {
                IL.StackType.I4 => Constant(0, StackType.Int32, origin),
                IL.StackType.F4 or IL.StackType.F8 => Constant(0d, StackType.Float64, origin),
                IL.StackType.I or IL.StackType.I8 => Constant(0L, Representation(inst.ResultType), origin),
                IL.StackType.Obj => Constant(null, StackType.Object, origin),
                IL.StackType.VT when inst.Type.GetDefinition()?.FullName == "System.Nullable" =>
                    Constant(null, StackType.ValueType, origin),
                IL.StackType.VT when inst.Type.FullName == "System.Decimal" =>
                    Operation(new BoundRuntimeCall(StackType.ValueType, RuntimeOp.DecimalConstant, 2, false), origin,
                        Constant("0", StackType.Object, origin), Constant(0, StackType.Int32, origin)),
                _ => throw new Rejected(inst, "default requires a closed struct initializer")
            };
        }

        protected override ILInstruction VisitLdTypeToken(IL.LdTypeToken inst, List<StLoc> prefix) => Token(inst);
        protected override ILInstruction VisitLdMemberToken(IL.LdMemberToken inst, List<StLoc> prefix) => Token(inst);

        private Instruction Token(IL.ILInstruction node) =>
            owner.Site(node) is [BoundLoadConst token] ? Operation(token, owner.Origin(node)) :
                throw new Rejected(node, "missing verified metadata handle");

        protected override ILInstruction VisitCkfinite(IL.Ckfinite inst, List<StLoc> prefix) =>
            Apply(inst, new BoundRuntimeCall(null, RuntimeOp.CheckFinite, 1, false), [inst.Argument], prefix);

        protected override ILInstruction VisitLdcDecimal(IL.LdcDecimal inst, List<StLoc> prefix)
        {
            if (!inst.ILRangeIsEmpty && owner.Site(inst).LastOrDefault() is BoundCall call &&
                call.Target is not IrBoundCallTarget { Binding.SelfHosted.Assembly.Name: "SharpJs.Bindings.Core" })
                throw new Rejected(inst, "preserve custom decimal binding");
            var bits = decimal.GetBits(inst.Value);
            var magnitude = ((BigInteger)(uint)bits[2] << 64) | ((BigInteger)(uint)bits[1] << 32) | (uint)bits[0];
            var text = (bits[3] < 0 ? "-" : "") + magnitude.ToString(CultureInfo.InvariantCulture);
            var origin = owner.Origin(inst);
            return Operation(new BoundRuntimeCall(StackType.ValueType, RuntimeOp.DecimalConstant, 2, false), origin,
                Constant(text, StackType.Object, origin), Constant((bits[3] >> 16) & 255, StackType.Int32, origin));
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
            return new NullableRegion(value, inst.ResultType == IL.StackType.VT ? StackType.ValueType :
                Representation(inst.ResultType), owner.Origin(inst));

            static bool ContainsRead(ILInstruction value) => value is NullableRead ||
                value is not NullableRegion && value.Children.Any(ContainsRead);
        }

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
            return new NullableRead(Read(inst.Argument, prefix), inst.ResultType == IL.StackType.VT ? StackType.ValueType :
                Representation(inst.ResultType), inst.RefInput, inst.RefOutput, owner.Origin(inst));
        }
    }

    private sealed partial class Statements
    {
        protected override Flow VisitDebugBreak(IL.DebugBreak inst) => Group([DebugBreak(inst)]);

        private StLoc DebugBreak(IL.DebugBreak inst) =>
            new(null, Operation(new BoundDebugBreak(), owner.Origin(inst)), owner.Origin(inst));

        protected override Flow VisitLockInstruction(IL.LockInstruction inst)
        {
            var clause = FindFinally(inst.Body);
            if (clause == null || !owner.Sites.Any(pair => pair.Key >= clause.HandlerOffset &&
                pair.Key < clause.HandlerOffset + clause.HandlerLength &&
                pair.Value.Any(op => op is BoundRuntimeCall { Operation: RuntimeOp.MonitorExit })) ||
                !Clauses.Add(clause.Index))
                throw new Rejected(inst, "lock requires a verified Monitor.Exit finally");
            List<StLoc> stores = [];
            var key = owner.Snapshot(expressions.Read(inst.OnExpression, stores), stores, "lock receiver");
            var origin = owner.Origin(inst) ?? key.Origin;
            StLoc Monitor(RuntimeOp op) => new(null, Operation(new BoundRuntimeCall(null, op, 1, false), origin,
                new LdLoc(key.Variable, key.Origin)), origin);
            stores.Add(Monitor(RuntimeOp.MonitorAcquire));
            var acquire = Group(stores);
            var body = Visit(inst.Body);
            var cleanup = Group([Monitor(RuntimeOp.MonitorExit)]);
            function.Rewrites++;
            function.Decisions.Add("lock: ILSpy monitor protocol");
            return new Sequence(acquire, new Protected(body, [], cleanup) { Search = owner.plan?.SearchBeforeCleanup == true });
        }
    }
}
