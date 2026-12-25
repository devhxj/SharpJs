using System.Reflection.Metadata;
using SharpJs.Compiler.Dispatching;
using SharpJs.Compiler.Il;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Ir;

public static partial class IrBuilder
{
    private static bool? TryLowerGenericMath(ref LowerContext ctx, IlInstruction instruction, RawCall call)
    {
        if (ctx.ConstrainedType is not { } numeric ||
            PrimitiveMath.Resolve(call.Parent, call.Name, call.Signature, numeric) is not { } math) return null;
        if (!TryPopArgs(ref ctx, instruction, call.Signature.ParameterTypes.Length, out var args)) return false;

        switch (math.Form)
        {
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
                int constant = ctx.TemporarySlot;
                int unit = negate ? 0 : 1;
                ctx.Ops.Add(new IrLoadConst(constant, stack, stack is StackType.Int64 or StackType.NativeInt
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
        bool narrow = PrimitiveStorage.FromCode(code).Width is 1 or 2;
        bool single = code == PrimitiveTypeCode.Single;
        check &= stack != StackType.Float64;
        var operation = NumericConversion.Arithmetic(op, check, unsigned);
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
        int converted = single && kind == IrConvKind.RUn ? ctx.TemporarySlot : result;
        ctx.Ops.Add(new IrConv(converted, to, kind, input, from));
        if (converted != result) ctx.Ops.Add(new IrConv(result, to, IrConvKind.R4, converted, to));
    }
}
