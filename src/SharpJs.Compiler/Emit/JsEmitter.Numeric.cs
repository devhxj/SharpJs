using Acornima;
using Acornima.Ast;
using SharpJs.Compiler.Ir;

namespace SharpJs.Compiler.Emit;

public static partial class JsEmitter
{
    // A strict push/pop tree preserves CIL evaluation order in JS. Reject aliasing,
    // short-circuit object comparisons and deep expressions before allocating AST nodes.
    private static bool TryRenderExpressionReturn(StatementBuilder output, IrMethod ir, ModuleImports imports, bool isExport)
    {
        var block = ir.Blocks[0];
        if (block.Terminator is not IrReturn { ValueSlot: 0 } || block.Ops.Length is 0 or > 64)
            return false;

        var depth = 0;
        var peak = 0;
        IrCall? tail = null;
        foreach (var op in block.Ops)
        {
            switch (op)
            {
                case IrLoadConst c when c.Slot == depth:
                case IrLoadStaticField { Slot: 0, IsInternalTypeField: false, NeedsClone: false } when block.Ops.Length == 1:
                case IrLoadArg { NeedsClone: false } a when a.Slot == depth &&
                    a.Type is not (StackType.ManagedRef or StackType.ValueType) && !ir.Parameters[a.Index].IsByRef:
                    peak = Math.Max(peak, ++depth);
                    break;
                // Inline templates may repeat, reorder or drop operands. Only substitute
                // simple loads. Keep all calls, conversions and field reads in CIL order.
                case IrCall { ResultSlot: 0, CloneReturn: false, Target: IrModuleCallTarget or IrInlineCallTarget or IrBoundCallTarget } call
                    when ReferenceEquals(op, block.Ops[^1]) && depth == block.Ops.Length - 1 && call.ArgSlots.Length == depth:
                    for (var i = 0; i < depth; i++)
                        if (call.ArgSlots[i] != i) return false;
                    tail = call;
                    break;
                case IrUnary u when depth >= 1 && u.Slot == depth - 1 && u.SourceSlot == u.Slot:
                case IrConv cv when depth >= 1 && cv.Slot == depth - 1 && cv.SourceSlot == cv.Slot:
                    break;
                case IrBinary b when depth >= 2 && b.Slot == depth - 2 && b.LeftSlot == b.Slot &&
                    b.RightSlot == depth - 1 && b.Type is StackType.Int32 or StackType.Int64 or StackType.NativeInt or StackType.Float64:
                    depth--;
                    break;
                default:
                    return false;
            }
        }
        if (depth != 1 && tail is null) return false;

        var stack = new Expression[peak];
        foreach (var op in block.Ops)
        {
            switch (op)
            {
                case IrLoadConst c: stack[c.Slot] = Constant(c.Value); break;
                case IrLoadStaticField field: stack[0] = new Identifier(imports.ModuleMember(field.FromModulePath, field.JsName)); break;
                case IrLoadArg a: stack[a.Slot] = a.ArgName == "this" ? new ThisExpression() : new Identifier(a.ArgName); break;
                case IrUnary u: stack[u.Slot] = RenderUnary(u, stack[u.SourceSlot]); break;
                case IrConv cv: stack[cv.Slot] = RenderConv(cv, stack[cv.SourceSlot]); break;
                case IrBinary b: stack[b.Slot] = RenderBinary(b, stack[b.LeftSlot], stack[b.RightSlot]); break;
            }
        }
        output.Origin = block.Origins?.LastOrDefault(p => p is not null) ?? block.TerminatorOrigin;
        var value = tail is null ? stack[0] : RenderCall(tail, imports, stack);
        output.Add(new ReturnStatement(isExport ? WrapOutbound(value, ir.ReturnMarshal) : value));
        return true;
    }

    private static string? BinaryHelperName(IrBinary b) => (b.Type, b.Op) switch
    {
        (StackType.Int32, IrBinaryOp.Div) => "__sjs_i32Div",
        (StackType.Int32, IrBinaryOp.Rem) => "__sjs_i32Rem",
        (StackType.Int32, IrBinaryOp.DivUn) => "__sjs_u32Div",
        (StackType.Int32, IrBinaryOp.RemUn) => "__sjs_u32Rem",
        (StackType.Int32, IrBinaryOp.AddOvf) => "__sjs_i32AddOvf",
        (StackType.Int32, IrBinaryOp.AddOvfUn) => "__sjs_u32AddOvf",
        (StackType.Int32, IrBinaryOp.SubOvf) => "__sjs_i32SubOvf",
        (StackType.Int32, IrBinaryOp.SubOvfUn) => "__sjs_u32SubOvf",
        (StackType.Int32, IrBinaryOp.MulOvf) => "__sjs_i32MulOvf",
        (StackType.Int32, IrBinaryOp.MulOvfUn) => "__sjs_u32MulOvf",
        (StackType.Int64 or StackType.NativeInt, IrBinaryOp.Div) => "__sjs_i64Div",
        (StackType.Int64 or StackType.NativeInt, IrBinaryOp.Rem) => "__sjs_i64Rem",
        (StackType.Int64 or StackType.NativeInt, IrBinaryOp.DivUn) => "__sjs_u64Div",
        (StackType.Int64 or StackType.NativeInt, IrBinaryOp.RemUn) => "__sjs_u64Rem",
        (StackType.Int64 or StackType.NativeInt, IrBinaryOp.AddOvf) => "__sjs_i64AddOvf",
        (StackType.Int64 or StackType.NativeInt, IrBinaryOp.AddOvfUn) => "__sjs_u64AddOvf",
        (StackType.Int64 or StackType.NativeInt, IrBinaryOp.SubOvf) => "__sjs_i64SubOvf",
        (StackType.Int64 or StackType.NativeInt, IrBinaryOp.SubOvfUn) => "__sjs_u64SubOvf",
        (StackType.Int64 or StackType.NativeInt, IrBinaryOp.MulOvf) => "__sjs_i64MulOvf",
        (StackType.Int64 or StackType.NativeInt, IrBinaryOp.MulOvfUn) => "__sjs_u64MulOvf",
        _ => null,
    };

    private static string? ConvHelperName(IrConv c) => c.Kind switch
    {
        IrConvKind.I8 or IrConvKind.I when c.SourceType == StackType.Float64 => "__sjs_floatToI64",
        IrConvKind.U8 or IrConvKind.U when c.SourceType == StackType.Float64 => "__sjs_floatToU64",
        IrConvKind.I1 or IrConvKind.U1 or IrConvKind.I2 or IrConvKind.U2 or IrConvKind.I4 or IrConvKind.U4 when c.SourceType == StackType.Float64 => "__sjs_floatToI32",
        IrConvKind.OvfI1 or IrConvKind.OvfU1 or IrConvKind.OvfI2 or IrConvKind.OvfU2 or IrConvKind.OvfI4 or IrConvKind.OvfU4 or
        IrConvKind.OvfI8 or IrConvKind.OvfU8 or IrConvKind.OvfI or IrConvKind.OvfU or
        IrConvKind.OvfI1Un or IrConvKind.OvfU1Un or IrConvKind.OvfI2Un or IrConvKind.OvfU2Un or IrConvKind.OvfI4Un or IrConvKind.OvfU4Un or
        IrConvKind.OvfI8Un or IrConvKind.OvfU8Un or IrConvKind.OvfIUn or IrConvKind.OvfUUn => "__sjs_convOvf",
        _ => null,
    };

    private static Expression RenderBinary(IrBinary b, Expression l, Expression r)
    {
        if (BinaryHelperName(b) is { } helper)
            return Helper(helper, l, r);

        if (b.Op is IrBinaryOp.Ceq or IrBinaryOp.Cgt or IrBinaryOp.CgtUn or IrBinaryOp.Clt or IrBinaryOp.CltUn)
            return new ConditionalExpression(RenderComparison(l, r, b.Type, b.Op), Integer(1), Integer(0));

        return b.Type switch
        {
            StackType.Int32 => b.Op switch
            {
                IrBinaryOp.Add => Int32Value(Binary(Operator.Addition, l, r)),
                IrBinaryOp.Sub => Int32Value(Binary(Operator.Subtraction, l, r)),
                IrBinaryOp.Mul => MathMethod("imul", l, r),
                IrBinaryOp.And => Binary(Operator.BitwiseAnd, l, r),
                IrBinaryOp.Or => Binary(Operator.BitwiseOr, l, r),
                IrBinaryOp.Xor => Binary(Operator.BitwiseXor, l, r),
                IrBinaryOp.Shl => Binary(Operator.LeftShift, l, ShiftMask(r, 31, bigInt: false)),
                IrBinaryOp.Shr => Binary(Operator.RightShift, l, ShiftMask(r, 31, bigInt: false)),
                IrBinaryOp.ShrUn => Int32Value(Binary(Operator.UnsignedRightShift, l, ShiftMask(r, 31, bigInt: false))),
                _ => Int32Value(Binary(Operator.Addition, l, r)),
            },
            StackType.Int64 or StackType.NativeInt => b.Op switch
            {
                IrBinaryOp.Add => BigIntAsIntN(64, Binary(Operator.Addition, l, r)),
                IrBinaryOp.Sub => BigIntAsIntN(64, Binary(Operator.Subtraction, l, r)),
                IrBinaryOp.Mul => BigIntAsIntN(64, Binary(Operator.Multiplication, l, r)),
                IrBinaryOp.And => BigIntAsIntN(64, Binary(Operator.BitwiseAnd, l, r)),
                IrBinaryOp.Or => BigIntAsIntN(64, Binary(Operator.BitwiseOr, l, r)),
                IrBinaryOp.Xor => BigIntAsIntN(64, Binary(Operator.BitwiseXor, l, r)),
                IrBinaryOp.Shl => BigIntAsIntN(64, Binary(Operator.LeftShift, l, ShiftMask(r, 63, bigInt: true))),
                IrBinaryOp.Shr => BigIntAsIntN(64, Binary(Operator.RightShift, l, ShiftMask(r, 63, bigInt: true))),
                IrBinaryOp.ShrUn => BigIntAsIntN(64, Binary(Operator.RightShift, BigIntAsUintN(64, l), ShiftMask(r, 63, bigInt: true))),
                _ => BigIntAsIntN(64, Binary(Operator.Addition, l, r)),
            },
            StackType.Float64 => b.Op switch
            {
                IrBinaryOp.Add => Float32Result(b.IsFloat32, Binary(Operator.Addition, l, r)),
                IrBinaryOp.Sub => Float32Result(b.IsFloat32, Binary(Operator.Subtraction, l, r)),
                IrBinaryOp.Mul => Float32Result(b.IsFloat32, Binary(Operator.Multiplication, l, r)),
                IrBinaryOp.Div => Float32Result(b.IsFloat32, Binary(Operator.Division, l, r)),
                IrBinaryOp.Rem => Float32Result(b.IsFloat32, Binary(Operator.Remainder, l, r)),
                _ => Binary(Operator.Addition, l, r),
            },
            _ => Binary(Operator.Addition, l, r),
        };
    }

    private static Expression RenderComparison(Expression l, Expression r, StackType type, IrBinaryOp op) => (type, op) switch
    {
        (StackType.Int32, IrBinaryOp.Ceq) => Binary(Operator.StrictEquality, Int32Value(l), Int32Value(r)),
        (StackType.Int32, IrBinaryOp.Cgt) => Binary(Operator.GreaterThan, Int32Value(l), Int32Value(r)),
        (StackType.Int32, IrBinaryOp.Clt) => Binary(Operator.LessThan, Int32Value(l), Int32Value(r)),
        (StackType.Int32, IrBinaryOp.CgtUn) => Binary(Operator.GreaterThan, Uint32Value(l), Uint32Value(r)),
        (StackType.Int32, IrBinaryOp.CltUn) => Binary(Operator.LessThan, Uint32Value(l), Uint32Value(r)),
        (StackType.Int64 or StackType.NativeInt, IrBinaryOp.Ceq) => Binary(Operator.StrictEquality, BigIntAsIntN(64, l), BigIntAsIntN(64, r)),
        (StackType.Int64 or StackType.NativeInt, IrBinaryOp.Cgt) => Binary(Operator.GreaterThan, BigIntAsIntN(64, l), BigIntAsIntN(64, r)),
        (StackType.Int64 or StackType.NativeInt, IrBinaryOp.Clt) => Binary(Operator.LessThan, BigIntAsIntN(64, l), BigIntAsIntN(64, r)),
        (StackType.Int64 or StackType.NativeInt, IrBinaryOp.CgtUn) => Binary(Operator.GreaterThan, BigIntAsUintN(64, l), BigIntAsUintN(64, r)),
        (StackType.Int64 or StackType.NativeInt, IrBinaryOp.CltUn) => Binary(Operator.LessThan, BigIntAsUintN(64, l), BigIntAsUintN(64, r)),
        (StackType.Float64, IrBinaryOp.Ceq) => Binary(Operator.StrictEquality, l, r),
        (StackType.Float64, IrBinaryOp.Cgt) => Binary(Operator.GreaterThan, l, r),
        (StackType.Float64, IrBinaryOp.Clt) => Binary(Operator.LessThan, l, r),
        (StackType.Float64, IrBinaryOp.CgtUn) => Unary(Operator.LogicalNot, Binary(Operator.LessThanOrEqual, l, r)),
        (StackType.Float64, IrBinaryOp.CltUn) => Unary(Operator.LogicalNot, Binary(Operator.GreaterThanOrEqual, l, r)),
        (_, IrBinaryOp.Ceq) => Binary(Operator.StrictEquality, l, r),
        (_, IrBinaryOp.CgtUn) => Logical(Operator.LogicalAnd,
            Binary(Operator.StrictInequality, l, Null()),
            Binary(Operator.StrictEquality, r, Null())),
        _ => Binary(Operator.StrictEquality, l, r),
    };

    private static Expression RenderUnary(IrUnary u, Expression s)
    {
        return (u.Type, u.Op) switch
        {
            (StackType.Int32, IrUnaryOp.ToBoolean) => BooleanValue(s),
            (StackType.Int32, IrUnaryOp.Neg) => Int32Value(Unary(Operator.UnaryNegation, s)),
            (StackType.Int32, IrUnaryOp.Not) => Unary(Operator.BitwiseNot, s),
            (StackType.Int64 or StackType.NativeInt, IrUnaryOp.Neg) => BigIntAsIntN(64, Unary(Operator.UnaryNegation, s)),
            (StackType.Int64 or StackType.NativeInt, IrUnaryOp.Not) => BigIntAsIntN(64, Unary(Operator.BitwiseNot, s)),
            (StackType.Float64, IrUnaryOp.Neg) => Float32Result(u.IsFloat32, Unary(Operator.UnaryNegation, s)),
            _ => Unary(Operator.UnaryNegation, s),
        };
    }

    private static Expression RenderConv(IrConv cv, Expression s)
    {
        // Roslyn commonly encodes small long constants as ldc.i4 followed by conv.i8.
        // Preserve the distinction between sign extension and zero extension.
        if (cv.SourceType == StackType.Int32 && cv.Kind is IrConvKind.I8 or IrConvKind.U8)
        {
            int? literal = s switch
            {
                NumericLiteral number => (int)number.Value,
                UnaryExpression { Operator: Operator.UnaryNegation, Argument: NumericLiteral number } => (int)-number.Value,
                _ => null
            };
            if (literal is int value)
                return BigIntegerValue(cv.Kind == IrConvKind.U8 ? (long)unchecked((uint)value) : value);
        }
        var fromBig = cv.SourceType is StackType.Int64 or StackType.NativeInt;
        var fromFloat = cv.SourceType == StackType.Float64;
        var numExpr = fromBig ? NumberCall(BigIntAsIntN(32, s)) : Int32Value(s);
        Expression Saturate(int min, Expression max) => Helper("__sjs_floatToI32", s, Integer(min), max);
        return cv.Kind switch
        {
            IrConvKind.I1 when fromFloat => Saturate(sbyte.MinValue, Integer(sbyte.MaxValue)),
            IrConvKind.U1 when fromFloat => Saturate(0, Integer(byte.MaxValue)),
            IrConvKind.I2 when fromFloat => Saturate(short.MinValue, Integer(short.MaxValue)),
            IrConvKind.U2 when fromFloat => Saturate(0, Integer(ushort.MaxValue)),
            IrConvKind.I4 when fromFloat => Saturate(int.MinValue, Integer(int.MaxValue)),
            IrConvKind.U4 when fromFloat => Saturate(0, new NumericLiteral(uint.MaxValue, "4294967295")),
            IrConvKind.I1 => Binary(Operator.RightShift, Binary(Operator.LeftShift, numExpr, Integer(24)), Integer(24)),
            IrConvKind.U1 => Binary(Operator.BitwiseAnd, numExpr, Integer(255)),
            IrConvKind.I2 => Binary(Operator.RightShift, Binary(Operator.LeftShift, numExpr, Integer(16)), Integer(16)),
            IrConvKind.U2 => Binary(Operator.BitwiseAnd, numExpr, Integer(65535)),
            IrConvKind.I4 => Int32Value(numExpr),
            IrConvKind.U4 => Int32Value(numExpr),
            IrConvKind.I8 or IrConvKind.I => fromBig ? BigIntAsIntN(64, s)
                : fromFloat ? Helper("__sjs_floatToI64", s)
                : Invoke(new Identifier("BigInt"), Int32Value(s)),
            IrConvKind.U8 or IrConvKind.U => fromBig ? BigIntAsIntN(64, BigIntAsUintN(64, s))
                : fromFloat ? Helper("__sjs_floatToU64", s)
                : Invoke(new Identifier("BigInt"), Uint32Value(s)),
            IrConvKind.R4 => fromBig ? MathMethod("fround", NumberCall(BigIntAsIntN(64, s))) : MathMethod("fround", s),
            IrConvKind.R8 => fromBig ? NumberCall(BigIntAsIntN(64, s)) : NumberCall(s),
            IrConvKind.RUn => fromBig ? NumberCall(BigIntAsUintN(64, s)) : NumberCall(Uint32Value(s)),
            IrConvKind.OvfI1 => Helper("__sjs_convOvf", s, Integer(-128), Integer(127), ExprBoolean(false)),
            IrConvKind.OvfU1 => Helper("__sjs_convOvf", s, Integer(0), Integer(255), ExprBoolean(false)),
            IrConvKind.OvfI2 => Helper("__sjs_convOvf", s, Integer(-32768), Integer(32767), ExprBoolean(false)),
            IrConvKind.OvfU2 => Helper("__sjs_convOvf", s, Integer(0), Integer(65535), ExprBoolean(false)),
            IrConvKind.OvfI4 => Helper("__sjs_convOvf", s, Integer(-2147483648), Integer(2147483647), ExprBoolean(false)),
            IrConvKind.OvfU4 => Helper("__sjs_convOvf", s, Integer(0), new NumericLiteral(4294967295d, "4294967295"), ExprBoolean(false)),
            IrConvKind.OvfI8 or IrConvKind.OvfI => Helper("__sjs_convOvf", s, BigIntegerValue(long.MinValue), BigIntegerValue(long.MaxValue), ExprBoolean(true)),
            IrConvKind.OvfU8 or IrConvKind.OvfU => Helper("__sjs_convOvf", s, BigIntegerValue(0), BigIntegerValue(ulong.MaxValue), ExprBoolean(true)),
            IrConvKind.OvfI1Un => Helper("__sjs_convOvf", UnsignedSource(s, fromBig), Integer(-128), Integer(127), ExprBoolean(false)),
            IrConvKind.OvfU1Un => Helper("__sjs_convOvf", UnsignedSource(s, fromBig), Integer(0), Integer(255), ExprBoolean(false)),
            IrConvKind.OvfI2Un => Helper("__sjs_convOvf", UnsignedSource(s, fromBig), Integer(-32768), Integer(32767), ExprBoolean(false)),
            IrConvKind.OvfU2Un => Helper("__sjs_convOvf", UnsignedSource(s, fromBig), Integer(0), Integer(65535), ExprBoolean(false)),
            IrConvKind.OvfI4Un => Helper("__sjs_convOvf", UnsignedSource(s, fromBig), Integer(-2147483648), Integer(2147483647), ExprBoolean(false)),
            IrConvKind.OvfU4Un => Helper("__sjs_convOvf", UnsignedSource(s, fromBig), Integer(0), new NumericLiteral(4294967295d, "4294967295"), ExprBoolean(false)),
            IrConvKind.OvfI8Un or IrConvKind.OvfIUn => Helper("__sjs_convOvf",
                fromBig ? BigIntAsUintN(64, s) : Invoke(new Identifier("BigInt"), Uint32Value(s)),
                BigIntegerValue(long.MinValue), BigIntegerValue(long.MaxValue), ExprBoolean(true)),
            IrConvKind.OvfU8Un or IrConvKind.OvfUUn => Helper("__sjs_convOvf",
                fromBig ? BigIntAsUintN(64, s) : Invoke(new Identifier("BigInt"), Uint32Value(s)),
                BigIntegerValue(0), BigIntegerValue(ulong.MaxValue), ExprBoolean(true)),
            _ => numExpr,
        };
    }

    private static Expression Int32Value(Expression value) => Binary(Operator.BitwiseOr, value, Integer(0));

    private static Expression Uint32Value(Expression value) => Binary(Operator.UnsignedRightShift, value, Integer(0));

    private static Expression ShiftMask(Expression value, int mask, bool bigInt) =>
        Binary(Operator.BitwiseAnd, bigInt ? Invoke(new Identifier("BigInt"), value) : value,
            bigInt ? BigIntegerValue(mask) : Integer(mask));

    private static Expression BigIntAsIntN(int bits, Expression value) => BigIntMethod("asIntN", Integer(bits), value);

    private static Expression BigIntAsUintN(int bits, Expression value) => BigIntMethod("asUintN", Integer(bits), value);

    private static Expression Float32Result(bool singlePrecision, Expression value) =>
        singlePrecision ? MathMethod("fround", value) : value;

    private static Expression UnsignedSource(Expression value, bool fromBig) =>
        fromBig ? BigIntAsUintN(64, value) : Uint32Value(value);
}
