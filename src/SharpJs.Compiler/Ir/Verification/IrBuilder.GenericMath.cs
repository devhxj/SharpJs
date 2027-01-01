using System.Reflection.Metadata;
using SharpJs.Compiler.Dispatching;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Ir;

public static partial class IrBuilder
{
    private static bool? TryLowerGenericMath(ref LowerContext ctx, RawCall call)
    {
        if (ctx.ConstrainedType is not { } numeric ||
            PrimitiveMath.Resolve(call.Parent, call.Name, call.Signature, numeric) is not { } math) return null;
        var args = ctx.PopArguments(call.Signature.ParameterTypes.Length);

        switch (math.Form)
        {
            case PrimitiveMath.Kind.NaN or PrimitiveMath.Kind.NegativeZero:
            {
                bool single = TypeShapeInfo.PrimitiveCode(numeric) == PrimitiveTypeCode.Single;
                double value = math.Form == PrimitiveMath.Kind.NaN ? double.NaN : -0.0;
                ctx.Ops.Add(new IrLoadConst(ctx.Push(StackType.Float64, single, exactType: numeric),
                    StackType.Float64, single ? (object)(float)value : value));
                break;
            }
            case PrimitiveMath.Kind.Lerp:
            {
                // IFloatingPointIeee754.Lerp 的次序是 a * (1 - t) + b * t。使用普通浮点 IR，
                // 三个实参已经在调用点按序求值。保留 single 的舍入边界与 non-fused 目标的一致性。
                bool single = TypeShapeInfo.PrimitiveCode(numeric) == PrimitiveTypeCode.Single;
                int one = ctx.TemporarySlot;
                ctx.Ops.Add(new IrLoadConst(one, StackType.Float64, single ? (object)1f : 1d));
                int weight = ctx.TemporarySlot;
                ctx.Ops.Add(new IrBinary(weight, StackType.Float64, IrBinaryOp.Sub, one, args[2], single));
                int left = ctx.TemporarySlot;
                ctx.Ops.Add(new IrBinary(left, StackType.Float64, IrBinaryOp.Mul, args[0], weight, single));
                int right = ctx.TemporarySlot;
                ctx.Ops.Add(new IrBinary(right, StackType.Float64, IrBinaryOp.Mul, args[1], args[2], single));
                ctx.Ops.Add(new IrBinary(ctx.Push(StackType.Float64, single, exactType: numeric),
                    StackType.Float64, IrBinaryOp.Add, left, right, single));
                break;
            }
            case PrimitiveMath.Kind.Conversion:
                LowerNumericConversion(ref ctx, call.Signature.ParameterTypes[0], numeric, args[0], math.Checked);
                break;
            case PrimitiveMath.Kind.Binary or PrimitiveMath.Kind.Shift:
                LowerNumericBinary(ref ctx, numeric, math.Binary, math.Checked, args[0], args[1]);
                break;
            case PrimitiveMath.Kind.Unary when math.Checked:
                // checked(-x) 与 checked(--x) 分别是 0-x、x-1，常量宽度必须与 x 对齐。
                var unary = (NumericUnary)math.Selector;
                bool negate = unary == NumericUnary.Negate;
                var stack = StackTypeOf(numeric);
                // IEEE 754 的 -x 会反转零的符号，0-x 会把 +0 留在 +0。浮点取负没有整数溢出。
                if (negate && stack == StackType.Float64)
                {
                    var single = TypeShapeInfo.PrimitiveCode(numeric) == PrimitiveTypeCode.Single;
                    ctx.Ops.Add(new IrUnary(ctx.Push(stack, single, exactType: numeric), stack, IrUnaryOp.Neg, args[0], single));
                    break;
                }
                int constant = ctx.TemporarySlot;
                int unit = negate ? 0 : 1;
                ctx.Ops.Add(new IrLoadConst(constant, stack, stack == StackType.Int64
                    ? (object)(long)unit : unit));
                LowerNumericBinary(ref ctx, numeric, unary == NumericUnary.Increment ? IrBinaryOp.Add : IrBinaryOp.Sub,
                    true, negate ? constant : args[0], negate ? args[0] : constant);
                break;
            default:
                var operation = math.Form switch
                {
                    PrimitiveMath.Kind.Identity => RuntimeOp.GenericMathIdentity,
                    PrimitiveMath.Kind.Comparison => RuntimeOp.GenericMathCompare,
                    _ => RuntimeOp.GenericMathUnary
                };
                var selector = LiteralArgument(ref ctx, math.Selector);
                var tag = LiteralArgument(ref ctx, TypeFacts.RuntimeTypeTag(numeric));
                var result = call.Signature.ReturnType;
                AddRuntime(ref ctx, operation, [selector, tag, .. args], StackTypeOf(result), result);
                break;
        }
        return true;
    }

    // 小整数在求值栈上扩展成 I4。泛型运算还必须在返回前恢复声明宽度，包括 checked 溢出检查。
    private static void LowerNumericBinary(ref LowerContext ctx, TypeInfo numeric, IrBinaryOp op, bool check, int left, int right)
    {
        var stack = StackTypeOf(numeric);
        var code = TypeShapeInfo.PrimitiveCode(numeric);
        bool unsigned = NumericConversion.IsUnsigned(code);
        int width = PrimitiveStorage.FromCode(code).Width;
        bool narrow = width is 1 or 2;
        bool single = code == PrimitiveTypeCode.Single;
        check &= stack != StackType.Float64;
        var operation = NumericConversion.Arithmetic(op, check, unsigned);
        if (narrow && op is IrBinaryOp.Shl or IrBinaryOp.Shr or IrBinaryOp.ShrUn)
        {
            // IShiftOperators 按声明宽度折叠位移量。逻辑右移前还须清掉有符号
            // 小整数在 I4 栈上的符号扩展，否则 -2 >>> 1 会把高位 1 移回结果。
            int bits = width * 8;
            int mask = ctx.TemporarySlot;
            ctx.Ops.Add(new IrLoadConst(mask, stack, bits - 1));
            int count = ctx.TemporarySlot;
            ctx.Ops.Add(new IrBinary(count, stack, IrBinaryOp.And, right, mask));
            right = count;
            if (op == IrBinaryOp.ShrUn && !unsigned)
            {
                int value = ctx.TemporarySlot;
                ctx.Ops.Add(new IrConv(value, stack, width == 1 ? IrConvKind.U1 : IrConvKind.U2, left, stack));
                left = value;
            }
        }
        int result = ctx.Push(stack, single, exactType: numeric);
        int intermediate = narrow ? ctx.TemporarySlot : result;
        ctx.Ops.Add(new IrBinary(intermediate, stack, operation, left, right, single));
        if (narrow)
        {
            var kind = NumericConversion.Select(code, stack, check, unsigned) ?? throw new ArgumentOutOfRangeException(nameof(numeric));
            ctx.Ops.Add(new IrConv(result, stack, kind, intermediate, stack));
        }
    }

    private static void LowerNumericConversion(ref LowerContext ctx, TypeInfo source, TypeInfo destination, int input, bool check)
    {
        var from = StackTypeOf(source);
        var to = StackTypeOf(destination);
        var target = TypeShapeInfo.PrimitiveCode(destination);
        var kind = NumericConversion.Select(target, from, check, NumericConversion.IsUnsigned(TypeShapeInfo.PrimitiveCode(source)))
            ?? throw new ArgumentOutOfRangeException(nameof(destination));
        bool single = target == PrimitiveTypeCode.Single;
        int result = ctx.Push(to, single, exactType: destination);
        ctx.Ops.Add(new IrConv(result, to, kind, input, from) { RoundToSingle = single });
    }
}
