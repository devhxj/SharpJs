using SharpJs.Compiler.Metadata;
using ICSharpCode.Decompiler.TypeSystem;
using SharpJs.Compiler.Ir.ILAst;
using IL = ICSharpCode.Decompiler.IL;

namespace SharpJs.Compiler.Ir;

internal sealed partial class ILAstTranslation
{
    private enum NullableFlow { None, Lift, Read }

    /// <summary>原始 IL 不包含表达式树构造器合成的转换。依赖规划和表达式访问器共用闭合后的同一操作。</summary>
    /// <remarks>Nullable 数值直接承载 T 或 null。只有来自 object 的转换才拆箱，不能对 int? 到 long? 做拆箱。</remarks>
    private static BoundOperation? TreeConversion(IL.ExpressionTreeCast cast, ILSpySignature types, out NullableFlow flow)
    {
        flow = NullableFlow.None;
        var type = types.Close(cast.Type);
        var formatter = new TypeNameFormatter(types.Set);
        var source = Representation(cast.Argument.ResultType);
        var nullable = NullableTypeInfo.TryGetUnderlying(types.Set, type, out var payload);
        var target = nullable ? payload : type;
        var tag = TypeFacts.RuntimeTypeTag(target);
        if (!TypeFacts.IsValueType(types.Set, type, formatter)) return new BoundCastClass(tag);
        var unsigned = IsUnsignedTreeValue(cast.Argument);
        if (source == StackType.Object)
        {
            var compilation = cast.Ancestors.OfType<IL.ILFunction>().First(f => f.Method != null).Method!.Compilation;
            var input = cast.Argument.InferType(compilation);
            if (!input.IsKnownType(KnownTypeCode.NullableOfT))
                return new BoundUnboxAny(IrBuilder.StorageStack(formatter, type), tag, IsValueType: true, Nullable: nullable);
            var from = types.Close(input.TypeArguments[0]);
            source = IrBuilder.StorageStack(formatter, from);
            unsigned = NumericConversion.IsUnsigned(TypeShapeInfo.PrimitiveCode(formatter.EnumStorage(from) ?? from));
            flow = nullable ? NullableFlow.Lift : NullableFlow.Read;
        }
        var code = TypeShapeInfo.PrimitiveCode(formatter.EnumStorage(target) ?? target);
        var kind = NumericConversion.Select(code, source, cast.IsChecked, unsigned);
        return kind == null ? null : new BoundConv(NumericConversion.For(kind.Value).Stack, kind.Value, source)
            { RoundToSingle = code == System.Reflection.Metadata.PrimitiveTypeCode.Single };
    }

    internal static void AddTreeHelpers(IL.ExpressionTreeCast cast, ILSpySignature types, List<RuntimeOp> helpers)
    {
        RuntimeOp? op = TreeConversion(cast, types, out var flow) switch
        {
            BoundCastClass => RuntimeOp.CastClass,
            BoundUnboxAny unbox => unbox.Helper,
            BoundConv c => c.RequiredHelper,
            _ => null
        };
        if (flow == NullableFlow.Read) helpers.Add(RuntimeOp.NullableValue);
        if (op is { } helper) helpers.Add(helper);
    }

    // TransformExpressionTrees infers an intermediate arithmetic result
    // from its stack kind. I4 and I8 lose the CLR sign there. Numeric binary
    // factories require matching operand types, up to the next conversion.
    private static bool IsUnsignedTreeValue(IL.ILInstruction value)
    {
        while (value.Parent is IL.BinaryNumericInstruction parent) value = parent;
        if (value is IL.BinaryNumericInstruction binary)
        {
            if (value.Parent is IL.Leave && value.Ancestors.OfType<IL.ILFunction>().FirstOrDefault() is { } lambda)
                return Unsigned(lambda.ReturnType);
            return Operand(binary) ?? binary.Sign == ICSharpCode.Decompiler.TypeSystem.Sign.Unsigned;
        }
        return Operand(value) == true;

        static bool? Operand(IL.ILInstruction node) => node switch
        {
            IL.LdLoc load => Unsigned(load.Variable.Type),
            IL.LdObj field => Unsigned(field.Type),
            IL.CallInstruction call => Unsigned(call.Method.ReturnType),
            IL.ExpressionTreeCast conversion => Unsigned(conversion.Type),
            IL.BinaryNumericInstruction child => Operand(child.Left) ?? Operand(child.Right),
            _ => null
        };
        static bool Unsigned(IType type) => NullableType.GetUnderlyingType(type).GetDefinition()?.KnownTypeCode is
            KnownTypeCode.UInt32 or KnownTypeCode.UInt64 or KnownTypeCode.UIntPtr;
    }

    internal static BoundBinary TreeArithmetic(IL.BinaryNumericInstruction binary) =>
        Arithmetic(binary, IsUnsignedTreeValue(binary));

    /// <summary>原始算术与表达式树共用目标运算。只有表达式树需要从类型上下文补回无符号信息。</summary>
    internal static BoundBinary Arithmetic(IL.BinaryNumericInstruction binary, bool unsigned)
    {
        var plain = binary.Operator switch
        {
            IL.BinaryNumericOperator.Div => IrBinaryOp.Div,
            IL.BinaryNumericOperator.Rem => IrBinaryOp.Rem,
            IL.BinaryNumericOperator.ShiftLeft => IrBinaryOp.Shl,
            IL.BinaryNumericOperator.ShiftRight => IrBinaryOp.Shr,
            _ => UncheckedArithmetic(binary.Operator) ??
                throw new Rejected(binary, "unsupported arithmetic")
        };
        var op = NumericConversion.Arithmetic(plain, binary.CheckForOverflow, unsigned);
        return new BoundBinary(Representation(binary.UnderlyingResultType), op, binary.UnderlyingResultType == IL.StackType.F4);
    }

    /// <summary>Compile 的 CIL 站点只验证栈形状，实际委托由完整恢复的 lambda 产生。</summary>
    internal static bool IsTreeCompile(IL.ILInstruction? node) => node is IL.CallInstruction
        { Method.Name: nameof(System.Linq.Expressions.LambdaExpression.Compile) } call &&
        call.Method.DeclaringType?.FullName == typeof(System.Linq.Expressions.Expression).FullName &&
        (call.Method.Parameters.Count == 0 || call.Method.Parameters is [var parameter] &&
            parameter.Type.IsKnownType(KnownTypeCode.Boolean));

    // 只有立即 Compile 且解释偏好为常量时才可以省去工厂和偏好求值。
    private static bool DirectTreeCompile(IL.ILInstruction? node) => IsTreeCompile(node) &&
        node is IL.CallInstruction { Arguments: [IL.ILFunction] or [IL.ILFunction, IL.LdcI4] };

    private sealed partial class Expressions
    {
        private Dictionary<IL.ILVariable, string>? treeParameters;
        private List<StLoc>? treeConstruction;

        /// <summary>ILSpy 为委托正文合成的操作没有原始站点。Constant 保留的原始求值属于外层工厂。</summary>
        /// <remarks>闭包只冻结对象引用。合成的字段读取仍在每次调用时执行，能看见后续写入。</remarks>
        private ILInstruction ReadTreeConstant(IL.ILInstruction node, List<StLoc> creation)
        {
            var parameters = treeParameters;
            treeParameters = null;
            treeConstruction = null;
            try { return owner.Snapshot(Read(node, creation), creation, "expression tree constant"); }
            finally
            {
                treeParameters = parameters;
                treeConstruction = creation;
            }
        }
        protected override ILInstruction VisitExpressionTreeCast(IL.ExpressionTreeCast inst, List<StLoc> prefix)
        {
            var origin = owner.Origin(inst);
            var conversion = TreeConversion(inst, owner.Types, out NullableFlow flow) ??
                throw new Rejected(inst, "unsupported expression tree conversion target " + inst.Type.ReflectionName);
            if (flow == NullableFlow.Lift)
                return Lift(inst, [inst.Argument], prefix, args => Operation(conversion, origin, args));
            var value = Read(inst.Argument, prefix);
            if (flow == NullableFlow.Read && conversion is BoundConv numeric)
                value = Operation(new BoundRuntimeCall(numeric.SourceType, RuntimeOp.NullableValue, 1, false), origin, value);
            return Operation(conversion, origin, value);
        }

        protected override ILInstruction VisitILFunction(IL.ILFunction function, List<StLoc> prefix)
        {
            var outer = treeParameters;
            var nested = outer != null && function.Kind == IL.ILFunctionKind.Delegate;
            if (!nested && (function.Kind != IL.ILFunctionKind.ExpressionTree || outer != null) ||
                function.Body is not IL.BlockContainer { Blocks: [{ Instructions: [IL.Leave exit] }] } ||
                !nested && !IsTreeCompile(function.Parent) && function.Parent is not IL.StLoc
                    { Variable: { StoreCount: 1, AddressCount: 0 } })
                throw new Rejected(function, "expression tree must be consumed by Compile()");
            if (function.Parent is IL.StLoc store && store.Variable.LoadInstructions.Any(load => !IsTreeCompile(load.Parent)))
                throw new Rejected(function, "expression tree escapes Compile()");
            if (owner.Site(function) is not [BoundNewDelegate creation])
                throw new Rejected(function, "missing expression tree delegate signature");
            // 只有嵌套 lambda 引入新绑定。保留外层 ILVariable 身份，避免内外同序号参数相互捕获。
            treeParameters = outer == null ? [] : new(outer);
            treeConstruction ??= prefix;
            var parameters = function.Parameters.Select((parameter, i) =>
                (Key: "$parameter" + (treeParameters.Count + i), Name: parameter.Name)).ToArray();
            foreach (var variable in function.Variables.Where(v => v.Kind == IL.VariableKind.Parameter))
                treeParameters.Add(variable, parameters[variable.Index!.Value].Key);
            try
            {
                // 表达式工厂的常量可能保留原始 conv（例如 ldc.i4.2, conv.i8）。交给 VisitConv 核实站点。
                if (exit.Value.Descendants.Any(n => n is not (IL.ExpressionTreeCast or IL.Conv { IsLifted: false } or
                    IL.Box or IL.LdLoc or IL.LdcI4 or
                    IL.LdcI8 or IL.LdcF4 or IL.LdcF8 or IL.LdNull or IL.LdStr or IL.LdObj or IL.LdFlda or
                    IL.DefaultValue or IL.Comp or IL.IfInstruction or IL.NullCoalescingInstruction or IL.IsInst or
                    IL.BinaryNumericInstruction or IL.CallInstruction or IL.Block or IL.StLoc or IL.StObj or IL.NewArr or
                    IL.LdElema or IL.ILFunction or IL.BlockContainer or IL.Leave or IL.Nop)))
                    throw new Rejected(exit, "unsupported expression tree operand");
                return new ExpressionFactoryValue(creation, parameters, Lazy(exit.Value), owner.Origin(function))
                    { Kind = nested || DirectTreeCompile(function.Parent) ? LambdaKind.Delegate : LambdaKind.Factory };
            }
            finally
            {
                treeParameters = outer;
                if (outer == null) treeConstruction = null;
            }
        }
    }
}
