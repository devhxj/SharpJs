using System.Linq.Expressions;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Ir.ILAst;
using static SharpJs.Compiler.Ir.MethodStructurer;
using IL = ICSharpCode.Decompiler.IL;
using IType = ICSharpCode.Decompiler.TypeSystem.IType;

namespace SharpJs.Compiler.Ir;

internal sealed partial class ILAstTranslation
{
    /// <summary>列出访问器可能调用的运行时操作，供发射阶段提前收集依赖。</summary>
    /// <remarks>复合赋值会拆成读、计算和写入。短路测试也有独立的运行时调用。</remarks>
    internal static RuntimeOp[] DynamicHelpers(IL.ILInstruction node) => node switch
    {
        IL.DynamicUnaryOperatorInstruction { Operation: ExpressionType.IsTrue } => [RuntimeOp.DynamicIsTrue],
        IL.DynamicUnaryOperatorInstruction { Operation: ExpressionType.IsFalse } => [RuntimeOp.DynamicIsFalse],
        IL.DynamicUnaryOperatorInstruction => [RuntimeOp.DynamicUnary],
        IL.DynamicBinaryOperatorInstruction => [RuntimeOp.DynamicBinary],
        IL.DynamicConvertInstruction => [RuntimeOp.DynamicConvert],
        IL.ExpressionTreeCast cast => TreeHelpers(cast),
        IL.DynamicGetMemberInstruction => [RuntimeOp.DynamicGetMember],
        IL.DynamicSetMemberInstruction => [RuntimeOp.DynamicSetMember],
        IL.DynamicGetIndexInstruction => [RuntimeOp.DynamicGetIndex],
        IL.DynamicSetIndexInstruction => [RuntimeOp.DynamicSetIndex],
        IL.DynamicInvokeInstruction => [RuntimeOp.DynamicInvoke],
        IL.DynamicInvokeMemberInstruction => [RuntimeOp.DynamicInvokeMember],
        IL.DynamicInvokeConstructorInstruction => [RuntimeOp.DynamicInvokeConstructor],
        IL.DynamicIsEventInstruction => [RuntimeOp.DynamicIsEvent],
        IL.DynamicLogicOperatorInstruction logic => [logic.Operation == ExpressionType.AndAlso
            ? RuntimeOp.DynamicIsFalse : RuntimeOp.DynamicIsTrue, RuntimeOp.DynamicBinary],
        IL.DynamicCompoundAssign { Target: IL.DynamicGetMemberInstruction } =>
            [RuntimeOp.DynamicGetMember, RuntimeOp.DynamicSetMember, RuntimeOp.DynamicBinary, RuntimeOp.DynamicUnary],
        IL.DynamicCompoundAssign { Target: IL.DynamicGetIndexInstruction } =>
            [RuntimeOp.DynamicGetIndex, RuntimeOp.DynamicSetIndex, RuntimeOp.DynamicBinary, RuntimeOp.DynamicUnary],
        IL.DynamicCompoundAssign => [RuntimeOp.DynamicBinary, RuntimeOp.DynamicUnary],
        _ => []
    };

    private sealed partial class Expressions
    {
        private static string DynamicTag(IType type)
        {
            if (type is ICSharpCode.Decompiler.TypeSystem.ArrayType array)
                return DynamicTag(array.ElementType) + "[" + new string(',', array.Dimensions - 1) + "]";
            if (type.Kind == ICSharpCode.Decompiler.TypeSystem.TypeKind.Dynamic) return typeof(object).FullName!;
            var name = (type.GetDefinition()?.ReflectionName ?? type.FullName).Replace('+', '/');
            return type.TypeArguments.Count == 0 ? name :
                name + "<" + string.Join(",", type.TypeArguments.Select(DynamicTag)) + ">";
        }

        private ILInstruction Dynamic(IL.ILInstruction node, RuntimeOp operation, params ILInstruction[] args)
        {
            StackType? type = operation switch
            {
                RuntimeOp.DynamicIsEvent or RuntimeOp.DynamicIsTrue or RuntimeOp.DynamicIsFalse => StackType.Int32,
                RuntimeOp.DynamicConvert => Representation(node.ResultType),
                _ => StackType.Object
            };
            return Operation(new BoundRuntimeCall(type, operation, args.Length, false), owner.Origin(node), args);
        }

        private static ILInstruction Text(string? value) => Constant(value, StackType.Object, null);
        private static ILInstruction Pack(ILInstruction[] args) => Operation(new BoundArguments(args.Length), null, args);
        private static ILInstruction Flags(IL.CSharpBinderFlags flags) =>
            Constant(flags.HasFlag(IL.CSharpBinderFlags.CheckedContext) ? 1 : 0, StackType.Int32, null);

        // 动态运行时接收 ExpressionType 的运算名称。写回由访问器单独安排，
        // 因此复合赋值只传计算部分，保留 checked 和移位方向。
        private static string BinaryOperationName(ExpressionType operation) => operation switch
        {
            ExpressionType.AddAssign => nameof(ExpressionType.Add),
            ExpressionType.AddAssignChecked => nameof(ExpressionType.AddChecked),
            ExpressionType.SubtractAssign => nameof(ExpressionType.Subtract),
            ExpressionType.SubtractAssignChecked => nameof(ExpressionType.SubtractChecked),
            ExpressionType.MultiplyAssign => nameof(ExpressionType.Multiply),
            ExpressionType.MultiplyAssignChecked => nameof(ExpressionType.MultiplyChecked),
            ExpressionType.DivideAssign => nameof(ExpressionType.Divide),
            ExpressionType.ModuloAssign => nameof(ExpressionType.Modulo),
            ExpressionType.PowerAssign => nameof(ExpressionType.Power),
            ExpressionType.AndAssign => nameof(ExpressionType.And),
            ExpressionType.OrAssign => nameof(ExpressionType.Or),
            ExpressionType.ExclusiveOrAssign => nameof(ExpressionType.ExclusiveOr),
            ExpressionType.LeftShiftAssign => nameof(ExpressionType.LeftShift),
            ExpressionType.RightShiftAssign => nameof(ExpressionType.RightShift),
            ExpressionType.Assign => string.Empty,
            _ => operation.ToString()
        };

        protected override ILInstruction VisitDynamicBinaryOperatorInstruction(IL.DynamicBinaryOperatorInstruction inst, List<StLoc> prefix) =>
            Dynamic(inst, RuntimeOp.DynamicBinary, [.. Arguments([inst.Left, inst.Right], prefix),
                Text(BinaryOperationName(inst.Operation)), Flags(inst.BinderFlags)]);

        protected override ILInstruction VisitDynamicUnaryOperatorInstruction(IL.DynamicUnaryOperatorInstruction inst, List<StLoc> prefix)
        {
            var value = Read(inst.Operand, prefix);
            return inst.Operation switch
            {
                ExpressionType.IsTrue => Dynamic(inst, RuntimeOp.DynamicIsTrue, value),
                ExpressionType.IsFalse => Dynamic(inst, RuntimeOp.DynamicIsFalse, value),
                _ => Dynamic(inst, RuntimeOp.DynamicUnary, value, Text(inst.Operation.ToString()), Flags(inst.BinderFlags))
            };
        }

        protected override ILInstruction VisitDynamicLogicOperatorInstruction(IL.DynamicLogicOperatorInstruction inst, List<StLoc> prefix)
        {
            var left = owner.Snapshot(Read(inst.Left, prefix), prefix, "dynamic truth test");
            bool and = inst.Operation == ExpressionType.AndAlso;
            var stop = Dynamic(inst, and ? RuntimeOp.DynamicIsFalse : RuntimeOp.DynamicIsTrue, left);
            var test = new Transfer(new Predicate(true), [stop], owner.Origin(inst));
            var next = Dynamic(inst, RuntimeOp.DynamicBinary, new LdLoc(left.Variable, left.Origin), Lazy(inst.Right),
                Text(and ? nameof(ExpressionType.And) : nameof(ExpressionType.Or)), Flags(inst.BinderFlags));
            return new ConditionalValue(test, new LdLoc(left.Variable, left.Origin), next);
        }

        protected override ILInstruction VisitDynamicConvertInstruction(IL.DynamicConvertInstruction inst, List<StLoc> prefix) =>
            Dynamic(inst, RuntimeOp.DynamicConvert, Read(inst.Argument, prefix), Text(DynamicTag(inst.Type)),
                Constant((inst.IsExplicit ? 2 : 0) | (inst.IsChecked ? 1 : 0), StackType.Int32, null));

        private ILInstruction MemberAccess(IL.ILInstruction node, ILInstruction target, string? name, ILInstruction? value = null)
        {
            if (name == null) throw new Rejected(node, "missing dynamic member name");
            var field = Text(TypePlan.MangledInstanceFieldName(name));
            var shared = Text(TypePlan.MangledStaticFieldName(name));
            return value == null ? Dynamic(node, RuntimeOp.DynamicGetMember, target, Text(name), field, shared) :
                Dynamic(node, RuntimeOp.DynamicSetMember, target, Text(name), field, shared, value);
        }

        protected override ILInstruction VisitDynamicGetMemberInstruction(IL.DynamicGetMemberInstruction inst, List<StLoc> prefix) =>
            MemberAccess(inst, Read(inst.Target, prefix), inst.Name);

        protected override ILInstruction VisitDynamicSetMemberInstruction(IL.DynamicSetMemberInstruction inst, List<StLoc> prefix)
        {
            var args = Arguments([inst.Target, inst.Value], prefix);
            return MemberAccess(inst, args[0], inst.Name, args[1]);
        }

        protected override ILInstruction VisitDynamicGetIndexInstruction(IL.DynamicGetIndexInstruction inst, List<StLoc> prefix)
        {
            var args = Arguments([.. inst.Arguments], prefix);
            return Dynamic(inst, RuntimeOp.DynamicGetIndex, args[0], Pack(args[1..]));
        }

        protected override ILInstruction VisitDynamicSetIndexInstruction(IL.DynamicSetIndexInstruction inst, List<StLoc> prefix)
        {
            var args = Arguments([.. inst.Arguments], prefix);
            return Dynamic(inst, RuntimeOp.DynamicSetIndex, args[0], Pack(args[1..^1]), args[^1]);
        }

        protected override ILInstruction VisitDynamicInvokeInstruction(IL.DynamicInvokeInstruction inst, List<StLoc> prefix)
        {
            var args = Arguments([.. inst.Arguments], prefix);
            return Dynamic(inst, RuntimeOp.DynamicInvoke, args[0], Pack(args[1..]));
        }

        protected override ILInstruction VisitDynamicInvokeMemberInstruction(IL.DynamicInvokeMemberInstruction inst, List<StLoc> prefix)
        {
            var args = Arguments([.. inst.Arguments], prefix);
            return Dynamic(inst, RuntimeOp.DynamicInvokeMember, args[0], Text(inst.Name), Text(JsNaming.EscapeIdentifier(inst.Name)),
                Text(string.Join(",", inst.TypeArguments.Select(DynamicTag))),
                Text(inst.StaticTargetType == null ? null : DynamicTag(inst.StaticTargetType)), Pack(args[1..]), Flags(inst.BinderFlags));
        }

        protected override ILInstruction VisitDynamicInvokeConstructorInstruction(IL.DynamicInvokeConstructorInstruction inst, List<StLoc> prefix) =>
            Dynamic(inst, RuntimeOp.DynamicInvokeConstructor, Text(DynamicTag(inst.Type)),
                Pack(Arguments([.. inst.Arguments], prefix)), Flags(inst.BinderFlags));

        protected override ILInstruction VisitDynamicIsEventInstruction(IL.DynamicIsEventInstruction inst, List<StLoc> prefix) =>
            Dynamic(inst, RuntimeOp.DynamicIsEvent, Read(inst.Argument, prefix), Text(inst.Name));

        protected override ILInstruction VisitDynamicCompoundAssign(IL.DynamicCompoundAssign inst, List<StLoc> prefix)
        {
            // The getter must run before the RHS, even if the RHS mutates the
            // receiver or one of the index locals. Retain each location once.
            var origin = owner.Origin(inst);
            LdLoc Freeze(IL.ILInstruction node) => owner.Snapshot(Read(node, prefix), prefix, "dynamic location");
            ILInstruction Load(LdLoc temp) => new LdLoc(temp.Variable, temp.Origin);
            ILInstruction read;
            Func<ILInstruction, ILInstruction> write;
            if (inst.Target is IL.DynamicGetMemberInstruction member)
            {
                var target = Freeze(member.Target);
                read = MemberAccess(inst, target, member.Name);
                write = value => MemberAccess(inst, Load(target), member.Name, value);
            }
            else if (inst.Target is IL.DynamicGetIndexInstruction index)
            {
                var args = index.Arguments.Select(Freeze).ToArray();
                ILInstruction Indices() => Pack(args.Skip(1).Select(Load).ToArray());
                read = Dynamic(inst, RuntimeOp.DynamicGetIndex, args[0], Indices());
                write = value => Dynamic(inst, RuntimeOp.DynamicSetIndex, Load(args[0]), Indices(), value);
            }
            else
            {
                var cell = Freeze(inst.Target);
                read = Operation(new BoundLoadIndirect(StackType.Object, false), origin, cell);
                write = value => Operation(new BoundStoreIndirect(false, new MarshalSpec(ValueKind.Object, "object")),
                    origin, Load(cell), value);
            }
            var old = owner.Snapshot(read, prefix, "dynamic getter");
            var flags = Flags(inst.BinderFlags);
            var update = inst.Operation switch
            {
                ExpressionType.Increment or ExpressionType.PreIncrementAssign or ExpressionType.PostIncrementAssign =>
                    Dynamic(inst, RuntimeOp.DynamicUnary, Load(old), Text(nameof(ExpressionType.Increment)), flags),
                ExpressionType.Decrement or ExpressionType.PreDecrementAssign or ExpressionType.PostDecrementAssign =>
                    Dynamic(inst, RuntimeOp.DynamicUnary, Load(old), Text(nameof(ExpressionType.Decrement)), flags),
                _ => Dynamic(inst, RuntimeOp.DynamicBinary, Load(old), Read(inst.Value, prefix),
                    Text(BinaryOperationName(inst.Operation)), flags)
            };
            var result = owner.Snapshot(update, prefix, "dynamic setter");
            prefix.Add(new StLoc(null, write(Load(result)), origin));
            return inst.Operation is ExpressionType.PostIncrementAssign or ExpressionType.PostDecrementAssign ? old : result;
        }
    }
}
