using SharpJs.Compiler.Ir.ILAst;
using IL = ICSharpCode.Decompiler.IL;

namespace SharpJs.Compiler.Ir;

internal sealed partial class ILAstTranslation
{
    private static readonly Dictionary<string, (IrConvKind Plain, IrConvKind Checked, IrConvKind Unsigned)> TreeCasts = new()
    {
        ["System.SByte"] = (IrConvKind.I1, IrConvKind.OvfI1, IrConvKind.OvfI1Un),
        ["System.Byte"] = (IrConvKind.U1, IrConvKind.OvfU1, IrConvKind.OvfU1Un),
        ["System.Int16"] = (IrConvKind.I2, IrConvKind.OvfI2, IrConvKind.OvfI2Un),
        ["System.Char"] = (IrConvKind.U2, IrConvKind.OvfU2, IrConvKind.OvfU2Un),
        ["System.UInt16"] = (IrConvKind.U2, IrConvKind.OvfU2, IrConvKind.OvfU2Un),
        ["System.Int32"] = (IrConvKind.I4, IrConvKind.OvfI4, IrConvKind.OvfI4Un),
        ["System.UInt32"] = (IrConvKind.U4, IrConvKind.OvfU4, IrConvKind.OvfU4Un),
        ["System.Int64"] = (IrConvKind.I8, IrConvKind.OvfI8, IrConvKind.OvfI8Un),
        ["System.UInt64"] = (IrConvKind.U8, IrConvKind.OvfU8, IrConvKind.OvfU8Un),
        ["System.Single"] = (IrConvKind.R4, IrConvKind.R4, IrConvKind.R4),
        ["System.Double"] = (IrConvKind.R8, IrConvKind.R8, IrConvKind.R8)
    };

    private static BoundOperation TreeConversion(IL.ExpressionTreeCast cast)
    {
        var type = cast.Type.FullName;
        var source = Representation(cast.Argument.ResultType);
        var result = Representation(cast.ResultType);
        if (cast.Type.IsReferenceType == true) return new BoundCastClass(type);
        if (source == StackType.Object) return new BoundUnboxAny(result, type, IsValueType: true);
        if (!TreeCasts.TryGetValue(type, out var conversion))
            throw new Rejected(cast, "unsupported expression tree conversion target " + type);
        bool unsigned = IsUnsignedTreeValue(cast.Argument);
        var kind = cast.IsChecked ? unsigned ? conversion.Unsigned : conversion.Checked : conversion.Plain;
        if (unsigned && kind is IrConvKind.R4 or IrConvKind.R8) kind = IrConvKind.RUn;
        if (result == StackType.Int64 && source == StackType.Int32 && !cast.IsChecked)
            kind = unsigned ? IrConvKind.U8 : IrConvKind.I8;
        return new BoundConv(result, kind, source);
    }

    private static RuntimeOp[] TreeHelpers(IL.ExpressionTreeCast cast)
    {
        if (!TreeCasts.ContainsKey(cast.Type.FullName) && cast.Type.IsReferenceType != true &&
            cast.Argument.ResultType != IL.StackType.Obj) return [];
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
                return Unsigned(lambda.ReturnType.FullName);
            return Operand(binary) ?? binary.Sign == ICSharpCode.Decompiler.TypeSystem.Sign.Unsigned;
        }
        return Operand(value) == true;

        static bool? Operand(IL.ILInstruction node) => node switch
        {
            IL.LdLoc load => Unsigned(load.Variable.Type.FullName),
            IL.LdObj field => Unsigned(field.Type.FullName),
            IL.ExpressionTreeCast conversion => Unsigned(conversion.Type.FullName),
            IL.BinaryNumericInstruction child => Operand(child.Left) ?? Operand(child.Right),
            _ => null
        };
        static bool Unsigned(string name) => name is "System.UInt32" or "System.UInt64" or "System.UIntPtr";
    }

    internal static BoundBinary TreeArithmetic(IL.BinaryNumericInstruction binary)
    {
        bool check = binary.CheckForOverflow;
        bool unsigned = IsUnsignedTreeValue(binary);
        var op = binary.Operator switch
        {
            IL.BinaryNumericOperator.Add => !check ? IrBinaryOp.Add : unsigned ? IrBinaryOp.AddOvfUn : IrBinaryOp.AddOvf,
            IL.BinaryNumericOperator.Sub => !check ? IrBinaryOp.Sub : unsigned ? IrBinaryOp.SubOvfUn : IrBinaryOp.SubOvf,
            IL.BinaryNumericOperator.Mul => !check ? IrBinaryOp.Mul : unsigned ? IrBinaryOp.MulOvfUn : IrBinaryOp.MulOvf,
            IL.BinaryNumericOperator.Div => unsigned ? IrBinaryOp.DivUn : IrBinaryOp.Div,
            IL.BinaryNumericOperator.Rem => unsigned ? IrBinaryOp.RemUn : IrBinaryOp.Rem,
            IL.BinaryNumericOperator.BitAnd => IrBinaryOp.And,
            IL.BinaryNumericOperator.BitOr => IrBinaryOp.Or,
            IL.BinaryNumericOperator.BitXor => IrBinaryOp.Xor,
            _ => throw new Rejected(binary, "unsupported expression tree arithmetic")
        };
        return new BoundBinary(StackTypeOf(binary.ResultType), op, binary.ResultType == IL.StackType.F4);
    }

    private sealed partial class Expressions
    {
        private Dictionary<IL.ILVariable, string>? treeParameters;
        protected override ILInstruction VisitExpressionTreeCast(IL.ExpressionTreeCast inst, List<StLoc> prefix)
        {
            var origin = owner.Origin(inst);
            var conversion = TreeConversion(inst);
            var value = Operation(conversion, origin, Read(inst.Argument, prefix));
            return conversion is BoundConv { Kind: IrConvKind.RUn } && inst.Type.FullName == "System.Single"
                ? Operation(new BoundConv(StackType.Float64, IrConvKind.R4, StackType.Float64), origin, value)
                : value;
        }

        private static bool IsTreeCompile(IL.ILInstruction? node) => node is IL.CallInstruction
            { Method.Name: "Compile", Method.DeclaringType.FullName: "System.Linq.Expressions.Expression", Arguments.Count: 1 };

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
