using System.Linq.Expressions;
using SharpJs.Compiler.Ir.ILAst;
using SharpJs.Compiler.Metadata;
using static SharpJs.Compiler.Ir.MethodStructurer;
using IL = ICSharpCode.Decompiler.IL;

namespace SharpJs.Compiler.Ir;

internal sealed partial class ILAstTranslation
{
    /// <summary>动态调用的主操作。复合写回与短路测试只在相应的语义节点上附加。</summary>
    internal static RuntimeOp DynamicOperation(IL.DynamicInstruction node) => node switch
    {
        IL.DynamicUnaryOperatorInstruction { Operation: ExpressionType.IsTrue } => RuntimeOp.DynamicIsTrue,
        IL.DynamicUnaryOperatorInstruction { Operation: ExpressionType.IsFalse } => RuntimeOp.DynamicIsFalse,
        IL.DynamicUnaryOperatorInstruction => RuntimeOp.DynamicUnary,
        IL.DynamicBinaryOperatorInstruction or IL.DynamicLogicOperatorInstruction => RuntimeOp.DynamicBinary,
        IL.DynamicConvertInstruction => RuntimeOp.DynamicConvert,
        IL.DynamicGetMemberInstruction => RuntimeOp.DynamicGetMember,
        IL.DynamicSetMemberInstruction => RuntimeOp.DynamicSetMember,
        IL.DynamicGetIndexInstruction => RuntimeOp.DynamicGetIndex,
        IL.DynamicSetIndexInstruction => RuntimeOp.DynamicSetIndex,
        IL.DynamicInvokeInstruction => RuntimeOp.DynamicInvoke,
        IL.DynamicInvokeMemberInstruction => RuntimeOp.DynamicInvokeMember,
        IL.DynamicInvokeConstructorInstruction => RuntimeOp.DynamicInvokeConstructor,
        IL.DynamicIsEventInstruction => RuntimeOp.DynamicIsEvent,
        _ => throw new Rejected(node, "unsupported dynamic operation")
    };

    internal static RuntimeOp ShortCircuit(IL.DynamicLogicOperatorInstruction logic) =>
        logic.Operation == ExpressionType.AndAlso ? RuntimeOp.DynamicIsFalse : RuntimeOp.DynamicIsTrue;

    /// <summary>仅命名实参需要区分同名、同元数的调用布局。元数据名称不含 NUL，空槽保留位置实参的索引。</summary>
    internal static string? DynamicNames(IL.ILInstruction node)
    {
        IEnumerable<IL.CSharpArgumentInfo>? info = node switch
        {
            IL.DynamicInvokeMemberInstruction call => call.ArgumentInfo,
            IL.DynamicInvokeConstructorInstruction ctor => ctor.ArgumentInfo,
            _ => null
        };
        if (info == null || !info.Any(arg => arg.HasFlag(IL.CSharpArgumentInfoFlags.NamedArgument))) return null;
        return string.Join('\0', info.Skip(1).Select(arg => arg.Name));
    }

    /// <summary>自增、自减没有右操作数。动态 getter 已作为子节点登记，写回只需补充 setter。</summary>
    internal static (RuntimeOp Compute, ExpressionType Operation, RuntimeOp? Write) DynamicAssignment(IL.DynamicCompoundAssign inst)
    {
        RuntimeOp? write = inst.Target switch
        {
            IL.DynamicGetMemberInstruction => RuntimeOp.DynamicSetMember,
            IL.DynamicGetIndexInstruction => RuntimeOp.DynamicSetIndex,
            _ => null
        };
        return inst.Operation switch
        {
            ExpressionType.Increment or ExpressionType.PreIncrementAssign or ExpressionType.PostIncrementAssign =>
                (RuntimeOp.DynamicUnary, ExpressionType.Increment, write),
            ExpressionType.Decrement or ExpressionType.PreDecrementAssign or ExpressionType.PostDecrementAssign =>
                (RuntimeOp.DynamicUnary, ExpressionType.Decrement, write),
            _ => (RuntimeOp.DynamicBinary, inst.Operation, write)
        };
    }

    private sealed partial class Expressions
    {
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
            Dynamic(inst, DynamicOperation(inst), [.. Arguments([inst.Left, inst.Right], prefix),
                Text(BinaryOperationName(inst.Operation)), Flags(inst.BinderFlags)]);

        protected override ILInstruction VisitDynamicUnaryOperatorInstruction(IL.DynamicUnaryOperatorInstruction inst, List<StLoc> prefix)
        {
            var value = Read(inst.Operand, prefix);
            var operation = DynamicOperation(inst);
            return operation == RuntimeOp.DynamicUnary
                ? Dynamic(inst, operation, value, Text(inst.Operation.ToString()), Flags(inst.BinderFlags))
                : Dynamic(inst, operation, value);
        }

        protected override ILInstruction VisitDynamicLogicOperatorInstruction(IL.DynamicLogicOperatorInstruction inst, List<StLoc> prefix)
        {
            var left = owner.Snapshot(Read(inst.Left, prefix), prefix, "dynamic truth test");
            bool and = inst.Operation == ExpressionType.AndAlso;
            var stop = Dynamic(inst, ShortCircuit(inst), left);
            var test = new Transfer(new Predicate(true), [stop], owner.Origin(inst));
            var next = Dynamic(inst, DynamicOperation(inst), new LdLoc(left.Variable, left.Origin), Lazy(inst.Right),
                Text(and ? nameof(ExpressionType.And) : nameof(ExpressionType.Or)), Flags(inst.BinderFlags));
            return new ConditionalValue(test, new LdLoc(left.Variable, left.Origin), next);
        }

        protected override ILInstruction VisitDynamicConvertInstruction(IL.DynamicConvertInstruction inst, List<StLoc> prefix)
        {
            var types = owner.Types;
            var type = types.Close(inst.Type);
            var formatter = new TypeNameFormatter(types.Set);
            var storage = TypeVariance.StorageForDynamic(types.Set, formatter, type);
            var sources = inst.IsExplicit && storage != DynamicStorage.Reference
                ? [] : TypeVariance.ConversionSources(types.Set, formatter, type, []);
            var flags = (inst.IsExplicit ? IL.CSharpBinderFlags.ConvertExplicit : 0) |
                (inst.IsChecked ? IL.CSharpBinderFlags.CheckedContext : 0);
            return Dynamic(inst, DynamicOperation(inst), Read(inst.Argument, prefix), Text(TypeFacts.ComparisonTag(type)),
                Constant((int)flags, StackType.Int32, null), Constant((int)storage, StackType.Int32, null),
                sources.IsEmpty ? Text(null) : Pack([.. sources.Select(Text)]));
        }

        // CIL 的 i4 参数既可表示 1 也可表示 true。保留 binder 指定的静态类型，
        // 动态参数则由实际装箱身份决定。类型向量不参与实参求值或快照。
        private ILInstruction ArgumentTypes(IEnumerable<IL.CSharpArgumentInfo> arguments)
        {
            var types = arguments.Select(info => info.HasFlag(IL.CSharpArgumentInfoFlags.UseCompileTimeType)
                ? owner.Types.Tag(info.CompileTimeType) : null).ToArray();
            return types.Any(type => type != null) ? Pack([.. types.Select(Text)]) : Text(null);
        }

        private ILInstruction MemberAccess(IL.ILInstruction node, RuntimeOp operation, ILInstruction target, string? name,
            ILInstruction? value = null, ILInstruction? types = null)
        {
            if (name == null) throw new Rejected(node, "missing dynamic member name");
            return value == null ? Dynamic(node, operation, target, Text(name)) :
                Dynamic(node, operation, target, Text(name), value, types ?? Text(null));
        }

        protected override ILInstruction VisitDynamicGetMemberInstruction(IL.DynamicGetMemberInstruction inst, List<StLoc> prefix) =>
            MemberAccess(inst, DynamicOperation(inst), Read(inst.Target, prefix), inst.Name);

        protected override ILInstruction VisitDynamicSetMemberInstruction(IL.DynamicSetMemberInstruction inst, List<StLoc> prefix)
        {
            var args = Arguments([inst.Target, inst.Value], prefix);
            return MemberAccess(inst, DynamicOperation(inst), args[0], inst.Name, args[1], ArgumentTypes([inst.ValueArgumentInfo]));
        }

        protected override ILInstruction VisitDynamicGetIndexInstruction(IL.DynamicGetIndexInstruction inst, List<StLoc> prefix)
        {
            var args = Arguments([.. inst.Arguments], prefix);
            return Dynamic(inst, DynamicOperation(inst), args[0], Pack(args[1..]), ArgumentTypes(inst.ArgumentInfo.Skip(1)));
        }

        protected override ILInstruction VisitDynamicSetIndexInstruction(IL.DynamicSetIndexInstruction inst, List<StLoc> prefix)
        {
            var args = Arguments([.. inst.Arguments], prefix);
            return Dynamic(inst, DynamicOperation(inst), args[0], Pack(args[1..^1]), args[^1], ArgumentTypes(inst.ArgumentInfo.Skip(1)));
        }

        protected override ILInstruction VisitDynamicInvokeInstruction(IL.DynamicInvokeInstruction inst, List<StLoc> prefix)
        {
            var args = Arguments([.. inst.Arguments], prefix);
            return Dynamic(inst, DynamicOperation(inst), args[0], Pack(args[1..]));
        }

        protected override ILInstruction VisitDynamicInvokeMemberInstruction(IL.DynamicInvokeMemberInstruction inst, List<StLoc> prefix)
        {
            var args = Arguments([.. inst.Arguments], prefix);
            // ILSpy 已把静态接收者移到 StaticTargetType，Arguments 的首项仍是普通实参。
            var instance = inst.StaticTargetType == null;
            var generic = inst.TypeArguments.Count == 0 ? Text(null) : Pack([.. inst.TypeArguments.Select(t => Text(owner.Types.Tag(t)))]);
            return InvokeMember(inst, instance ? args[0] : Text(null), Text(inst.Name), generic,
                Text(inst.StaticTargetType == null ? null : owner.Types.Tag(inst.StaticTargetType)),
                Pack(instance ? args[1..] : args), ArgumentTypes(inst.ArgumentInfo.Skip(1)),
                Text(instance || inst.CallingContext == null ? null : owner.Types.Tag(inst.CallingContext)));
        }

        protected override ILInstruction VisitDynamicInvokeConstructorInstruction(IL.DynamicInvokeConstructorInstruction inst, List<StLoc> prefix) =>
            InvokeMember(inst, Text(owner.Types.Tag(inst.Type)),
                Pack(Arguments([.. inst.Arguments], prefix)), ArgumentTypes(inst.ArgumentInfo.Skip(1)));

        private ILInstruction InvokeMember(IL.DynamicInstruction inst, params ILInstruction[] arguments) =>
            Dynamic(inst, DynamicOperation(inst), DynamicNames(inst) is { } names ? [.. arguments, Text(names)] : arguments);

        protected override ILInstruction VisitDynamicIsEventInstruction(IL.DynamicIsEventInstruction inst, List<StLoc> prefix) =>
            Dynamic(inst, DynamicOperation(inst), Read(inst.Argument, prefix), Text(inst.Name));

        protected override ILInstruction VisitDynamicCompoundAssign(IL.DynamicCompoundAssign inst, List<StLoc> prefix)
        {
            if (DynamicAssignment(inst).Write is not { } setter)
                return Update(inst, prefix);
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
                read = MemberAccess(inst, DynamicOperation(member), target, member.Name);
                write = value => MemberAccess(inst, setter, Load(target), member.Name, value);
            }
            else
            {
                var index = (IL.DynamicGetIndexInstruction)inst.Target;
                var args = index.Arguments.Select(Freeze).ToArray();
                ILInstruction Indices() => Pack(args.Skip(1).Select(Load).ToArray());
                ILInstruction Types() => ArgumentTypes(index.ArgumentInfo.Skip(1));
                read = Dynamic(inst, DynamicOperation(index), args[0], Indices(), Types());
                write = value => Dynamic(inst, setter, Load(args[0]), Indices(), value, Types());
            }
            var old = owner.Snapshot(read, prefix, "dynamic getter");
            var result = owner.Snapshot(DynamicUpdate(inst, old, prefix), prefix, "dynamic setter");
            prefix.Add(new StLoc(null, write(Load(result)), origin));
            return inst.EvalMode == IL.CompoundEvalMode.EvaluatesToNewValue ? result : old;
        }

        private ILInstruction DynamicUpdate(IL.DynamicCompoundAssign inst, LdLoc old, List<StLoc> prefix)
        {
            var flags = Flags(inst.BinderFlags);
            var (compute, operation, _) = DynamicAssignment(inst);
            var name = Text(BinaryOperationName(operation));
            return compute == RuntimeOp.DynamicUnary ? Dynamic(inst, compute, old, name, flags)
                : Dynamic(inst, compute, old, Read(inst.Value, prefix), name, flags);
        }
    }
}
