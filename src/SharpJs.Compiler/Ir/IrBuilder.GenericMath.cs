using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Ir;

public static partial class IrBuilder
{
    private static bool UnsignedNumeric(string name) =>
        name is "uint8" or "uint16" or "uint32" or "uint64" or "native uint" or "char";

    // The evaluation stack widens small integers to I4. A closed generic
    // operator, unlike an I4 instruction, also returns the declared width.
    private static void LowerNumericBinary(ref LowerContext ctx, TypeInfo numeric, string name, bool check, int left, int right)
    {
        var stack = StackTypeOf(numeric);
        string type = TypeNameFormatter.SignatureName(numeric.Display);
        bool unsigned = UnsignedNumeric(type);
        bool narrow = type is "int8" or "uint8" or "int16" or "uint16" or "char";
        bool single = type == "float32";
        check &= stack != StackType.Float64;
        var operation = name switch
        {
            "op_Addition" => !check ? IrBinaryOp.Add : unsigned ? IrBinaryOp.AddOvfUn : IrBinaryOp.AddOvf,
            "op_Subtraction" => !check ? IrBinaryOp.Sub : unsigned ? IrBinaryOp.SubOvfUn : IrBinaryOp.SubOvf,
            "op_Multiply" => !check ? IrBinaryOp.Mul : unsigned ? IrBinaryOp.MulOvfUn : IrBinaryOp.MulOvf,
            "op_Division" => unsigned ? IrBinaryOp.DivUn : IrBinaryOp.Div,
            "op_Modulus" => unsigned ? IrBinaryOp.RemUn : IrBinaryOp.Rem,
            "op_BitwiseAnd" => IrBinaryOp.And,
            "op_BitwiseOr" => IrBinaryOp.Or,
            "op_ExclusiveOr" => IrBinaryOp.Xor,
            "op_LeftShift" => IrBinaryOp.Shl,
            "op_RightShift" => unsigned ? IrBinaryOp.ShrUn : IrBinaryOp.Shr,
            "op_UnsignedRightShift" => IrBinaryOp.ShrUn,
            _ => throw new ArgumentOutOfRangeException(nameof(name))
        };
        int result = ctx.Push(stack, single, exactType: numeric);
        int intermediate = narrow ? -1 - ctx.Ops.Count : result;
        ctx.Ops.Add(new IrBinary(intermediate, stack, operation, left, right, single));
        if (narrow)
            ctx.Ops.Add(new IrConv(result, stack, IntegralConversion(type, check, unsigned), intermediate, stack));
    }

    private static void LowerNumericConversion(ref LowerContext ctx, TypeInfo source, TypeInfo destination, int input, bool check)
    {
        var from = StackTypeOf(source);
        var to = StackTypeOf(destination);
        string type = TypeNameFormatter.SignatureName(destination.Display);
        bool unsigned = UnsignedNumeric(TypeNameFormatter.SignatureName(source.Display));
        int result = ctx.Push(to, type == "float32", exactType: destination);
        if (to == StackType.Float64 && unsigned)
        {
            int converted = type == "float32" ? -1 - ctx.Ops.Count : result;
            ctx.Ops.Add(new IrConv(converted, to, IrConvKind.RUn, input, from));
            if (converted != result) ctx.Ops.Add(new IrConv(result, to, IrConvKind.R4, converted, to));
            return;
        }
        var kind = type switch
        {
            "float32" => IrConvKind.R4,
            "float64" => IrConvKind.R8,
            // Sign extension depends on the source, even for an unsigned destination.
            "int64" or "uint64" when !check && from == StackType.Int32 => unsigned ? IrConvKind.U8 : IrConvKind.I8,
            "native int" or "native uint" when !check && from == StackType.Int32 => unsigned ? IrConvKind.U : IrConvKind.I,
            _ => IntegralConversion(type, check, unsigned)
        };
        ctx.Ops.Add(new IrConv(result, to, kind, input, from));
    }

    private static IrConvKind IntegralConversion(string type, bool check, bool unsigned) => type switch
    {
        "int8" => !check ? IrConvKind.I1 : unsigned ? IrConvKind.OvfI1Un : IrConvKind.OvfI1,
        "uint8" => !check ? IrConvKind.U1 : unsigned ? IrConvKind.OvfU1Un : IrConvKind.OvfU1,
        "int16" => !check ? IrConvKind.I2 : unsigned ? IrConvKind.OvfI2Un : IrConvKind.OvfI2,
        "uint16" or "char" => !check ? IrConvKind.U2 : unsigned ? IrConvKind.OvfU2Un : IrConvKind.OvfU2,
        "int32" => !check ? IrConvKind.I4 : unsigned ? IrConvKind.OvfI4Un : IrConvKind.OvfI4,
        "uint32" => !check ? IrConvKind.U4 : unsigned ? IrConvKind.OvfU4Un : IrConvKind.OvfU4,
        "int64" => !check ? IrConvKind.I8 : unsigned ? IrConvKind.OvfI8Un : IrConvKind.OvfI8,
        "uint64" => !check ? IrConvKind.U8 : unsigned ? IrConvKind.OvfU8Un : IrConvKind.OvfU8,
        "native int" => !check ? IrConvKind.I : unsigned ? IrConvKind.OvfIUn : IrConvKind.OvfI,
        "native uint" => !check ? IrConvKind.U : unsigned ? IrConvKind.OvfUUn : IrConvKind.OvfU,
        _ => throw new ArgumentOutOfRangeException(nameof(type))
    };
}
