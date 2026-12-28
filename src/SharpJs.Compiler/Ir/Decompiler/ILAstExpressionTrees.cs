using SharpJs.Compiler.Metadata;
using ICSharpCode.Decompiler.TypeSystem;
using SharpJs.Compiler.Ir.ILAst;
using IL = ICSharpCode.Decompiler.IL;

namespace SharpJs.Compiler.Ir;

internal sealed partial class ILAstTranslation
{
    private static IrConvKind? TreeCast(IL.ExpressionTreeCast cast) =>
        NumericConversion.Select(PrimitiveSignature.TagCode(cast.Type.FullName), Representation(cast.Argument.ResultType),
            cast.IsChecked, IsUnsignedTreeValue(cast.Argument));

    private static BoundOperation TreeConversion(IL.ExpressionTreeCast cast)
    {
        var type = cast.Type.FullName;
        var source = Representation(cast.Argument.ResultType);
        var result = Representation(cast.ResultType);
        if (cast.Type.IsReferenceType == true) return new BoundCastClass(type);
        if (source == StackType.Object) return new BoundUnboxAny(result, type, IsValueType: true);
        if (TreeCast(cast) is not { } kind)
            throw new Rejected(cast, "unsupported expression tree conversion target " + type);
        return new BoundConv(result, kind, source);
    }

    private static RuntimeOp[] TreeHelpers(IL.ExpressionTreeCast cast)
    {
        // 依赖扫描不能拒绝整棵树。不可支持的目标交给实际访问器报告。
        if (cast.Type.IsReferenceType != true && cast.Argument.ResultType != IL.StackType.Obj &&
            TreeCast(cast) is null) return [];
        return TreeConversion(cast) switch
        {
            BoundCastClass => [RuntimeOp.CastClass],
            BoundUnboxAny => [RuntimeOp.UnboxAny],
            BoundConv c when c.RequiredHelper is { } op => [op],
            _ => []
        };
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
            IL.ExpressionTreeCast conversion => Unsigned(conversion.Type),
            IL.BinaryNumericInstruction child => Operand(child.Left) ?? Operand(child.Right),
            _ => null
        };
        static bool Unsigned(IType type) => type.GetDefinition()?.KnownTypeCode is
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
        return new BoundBinary(Representation(binary.ResultType), op, binary.ResultType == IL.StackType.F4);
    }

    private sealed partial class Expressions
    {
        private Dictionary<IL.ILVariable, string>? treeParameters;
        protected override ILInstruction VisitExpressionTreeCast(IL.ExpressionTreeCast inst, List<StLoc> prefix)
        {
            var origin = owner.Origin(inst);
            var conversion = TreeConversion(inst);
            var value = Operation(conversion, origin, Read(inst.Argument, prefix));
            return conversion is BoundConv { Kind: IrConvKind.RUn } && inst.Type.IsKnownType(KnownTypeCode.Single)
                ? Operation(new BoundConv(StackType.Float64, IrConvKind.R4, StackType.Float64), origin, value)
                : value;
        }

        private static bool IsTreeCompile(IL.ILInstruction? node) => node is IL.CallInstruction
            { Method.Name: nameof(System.Linq.Expressions.LambdaExpression.Compile), Arguments.Count: 1 } call &&
            call.Method.DeclaringType?.FullName == typeof(System.Linq.Expressions.Expression).FullName;

        protected override ILInstruction VisitILFunction(IL.ILFunction function, List<StLoc> prefix)
        {
            if (function.Kind != IL.ILFunctionKind.ExpressionTree || treeParameters != null ||
                function.Body is not IL.BlockContainer { Blocks: [{ Instructions: [IL.Leave exit] }] } ||
                !IsTreeCompile(function.Parent) && function.Parent is not IL.StLoc
                    { Variable: { StoreCount: 1, AddressCount: 0 } })
                throw new Rejected(function, "expression tree must be consumed by Compile()");
            if (function.Parent is IL.StLoc store && store.Variable.LoadInstructions.Any(load => !IsTreeCompile(load.Parent)))
                throw new Rejected(function, "expression tree escapes Compile()");
            var parameters = Enumerable.Range(0, function.Parameters.Count).Select(i => "$parameter" + i).ToArray();
            treeParameters = function.Variables.Where(v => v.Kind == IL.VariableKind.Parameter)
                .ToDictionary(v => v, v => parameters[v.Index!.Value]);
            try
            {
                if (exit.Value.Descendants.Any(n => n is not (IL.ExpressionTreeCast or IL.Box or IL.LdLoc or IL.LdcI4 or
                    IL.LdcI8 or IL.LdcF4 or IL.LdcF8 or IL.LdNull or IL.LdStr or IL.LdObj or IL.LdFlda or
                    IL.BinaryNumericInstruction { IsLifted: false })))
                    throw new Rejected(exit, "unsupported expression tree operand");
                List<StLoc> bodyPrefix = [];
                var body = Read(exit.Value, bodyPrefix);
                if (bodyPrefix.Count != 0) throw new Rejected(exit, "unexpected expression tree temporary");
                return new ExpressionFactoryValue(parameters, body, owner.Origin(function));
            }
            finally { treeParameters = null; }
        }
    }
}
