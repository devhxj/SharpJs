using System.Numerics;
using System.Reflection.Metadata;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Dispatching;

/// <summary>静态数值接口的闭合调用。可达性和验证必须同时接受或同时保留原始分派。</summary>
/// <remarks>运算符由声明接口与元数据成员共同确定。只有受约束的原语、自类型、操作数和结果均符合
/// 实现约定时才能直接降为 CIL 运算。混合类型的用户重载仍由 MethodImpl 解析。</remarks>
internal readonly record struct PrimitiveMath(PrimitiveMath.Kind Form, IrBinaryOp Binary = default,
    bool Checked = false, int Selector = 0)
{
    internal enum Kind { Identity, Conversion, Binary, Shift, Unary, Predicate, Comparison, NaN, NegativeZero, Lerp }

    private static readonly Dictionary<(string Owner, string Name), PrimitiveMath> Contracts = CreateContracts();

    private static Dictionary<(string, string), PrimitiveMath> CreateContracts()
    {
        var result = new Dictionary<(string, string), PrimitiveMath>();
        void Add(Type owner, string member, PrimitiveMath operation) => result.Add((owner.FullName!, member), operation);
        void Arithmetic(Type owner, string member, IrBinaryOp op, string? overflow = null)
        {
            Add(owner, member, new(Kind.Binary, op));
            if (overflow != null) Add(owner, overflow, new(Kind.Binary, op, Checked: true));
        }
        void Unary(Type owner, string member, NumericUnary op, string? overflow = null)
        {
            Add(owner, member, new(Kind.Unary, Selector: (int)op));
            if (overflow != null) Add(owner, overflow, new(Kind.Unary, Checked: true, Selector: (int)op));
        }
        void Compare(Type owner, string member, NumericComparison op) =>
            Add(owner, member, new(Kind.Comparison, Selector: (int)op));

        var number = typeof(INumberBase<>);
        Add(number, "get_Zero", new(Kind.Identity));
        Add(number, "get_One", new(Kind.Identity, Selector: 1));
        Add(typeof(IAdditiveIdentity<,>), "get_AdditiveIdentity", new(Kind.Identity));
        Add(typeof(IMultiplicativeIdentity<,>), "get_MultiplicativeIdentity", new(Kind.Identity, Selector: 1));
        Add(number, nameof(INumberBase<int>.CreateChecked), new(Kind.Conversion, Checked: true));
        Add(number, nameof(INumberBase<int>.CreateTruncating), new(Kind.Conversion));
        Add(number, nameof(INumberBase<int>.IsZero), new(Kind.Predicate, Selector: (int)NumericUnary.IsZero));
        Add(number, nameof(INumberBase<int>.IsNegative), new(Kind.Predicate, Selector: (int)NumericUnary.IsNegative));
        Add(number, nameof(INumberBase<int>.IsNaN), new(Kind.Predicate, Selector: (int)NumericUnary.IsNaN));
        var ieee = typeof(IFloatingPointIeee754<>);
        Add(ieee, "get_NaN", new(Kind.NaN));
        Add(ieee, "get_NegativeZero", new(Kind.NegativeZero));
        Add(ieee, nameof(IFloatingPointIeee754<float>.Lerp), new(Kind.Lerp));
        Unary(number, nameof(INumberBase<int>.Abs), NumericUnary.Abs);
        Unary(typeof(IUnaryPlusOperators<,>), "op_UnaryPlus", NumericUnary.Plus);
        Unary(typeof(IUnaryNegationOperators<,>), "op_UnaryNegation", NumericUnary.Negate, "op_CheckedUnaryNegation");
        Unary(typeof(IIncrementOperators<>), "op_Increment", NumericUnary.Increment, "op_CheckedIncrement");
        Unary(typeof(IDecrementOperators<>), "op_Decrement", NumericUnary.Decrement, "op_CheckedDecrement");
        Arithmetic(typeof(IAdditionOperators<,,>), "op_Addition", IrBinaryOp.Add, "op_CheckedAddition");
        Arithmetic(typeof(ISubtractionOperators<,,>), "op_Subtraction", IrBinaryOp.Sub, "op_CheckedSubtraction");
        Arithmetic(typeof(IMultiplyOperators<,,>), "op_Multiply", IrBinaryOp.Mul, "op_CheckedMultiply");
        Arithmetic(typeof(IDivisionOperators<,,>), "op_Division", IrBinaryOp.Div, "op_CheckedDivision");
        Arithmetic(typeof(IModulusOperators<,,>), "op_Modulus", IrBinaryOp.Rem);
        var bitwise = typeof(IBitwiseOperators<,,>);
        Arithmetic(bitwise, "op_BitwiseAnd", IrBinaryOp.And);
        Arithmetic(bitwise, "op_BitwiseOr", IrBinaryOp.Or);
        Arithmetic(bitwise, "op_ExclusiveOr", IrBinaryOp.Xor);
        var shift = typeof(IShiftOperators<,,>);
        Add(shift, "op_LeftShift", new(Kind.Shift, IrBinaryOp.Shl));
        Add(shift, "op_RightShift", new(Kind.Shift, IrBinaryOp.Shr));
        Add(shift, "op_UnsignedRightShift", new(Kind.Shift, IrBinaryOp.ShrUn));
        var equality = typeof(IEqualityOperators<,,>);
        Compare(equality, "op_Equality", NumericComparison.Equal);
        Compare(equality, "op_Inequality", NumericComparison.NotEqual);
        var order = typeof(IComparisonOperators<,,>);
        Compare(order, "op_LessThan", NumericComparison.Less);
        Compare(order, "op_LessThanOrEqual", NumericComparison.LessOrEqual);
        Compare(order, "op_GreaterThan", NumericComparison.Greater);
        Compare(order, "op_GreaterThanOrEqual", NumericComparison.GreaterOrEqual);
        return result;
    }

    internal static PrimitiveMath? Resolve(TypeInfo owner, string name, MethodSignature<TypeInfo> signature, TypeInfo? constraint)
    {
        if (constraint == null || signature.Header.IsInstance || !FrameworkAssembly.IsCoreScope(owner) ||
            owner.Args is not [var self, ..] || !Contracts.TryGetValue((owner.DefinitionName, name), out var op)) return null;
        var code = Code(constraint);
        if (!PrimitiveSignature.IsValue(code) || code == PrimitiveTypeCode.Boolean || Code(self) != code) return null;
        if (op.Form is Kind.NaN or Kind.NegativeZero or Kind.Lerp &&
            code is not (PrimitiveTypeCode.Single or PrimitiveTypeCode.Double)) return null;
        bool test = op.Form is Kind.Predicate or Kind.Comparison;
        if (Code(signature.ReturnType) != (test ? PrimitiveTypeCode.Boolean : code) ||
            signature.GenericParameterCount != (op.Form == Kind.Conversion ? 1 : 0)) return null;
        var args = signature.ParameterTypes;
        bool valid = op.Form switch
        {
            Kind.Identity or Kind.NaN or Kind.NegativeZero => args.IsEmpty,
            Kind.Lerp => args is [var a, var b, var fraction] && Code(a) == code && Code(b) == code && Code(fraction) == code,
            Kind.Conversion => args is [var source] && PrimitiveSignature.IsValue(Code(source)) && Code(source) != PrimitiveTypeCode.Boolean,
            Kind.Unary or Kind.Predicate => args is [var value] && Code(value) == code,
            Kind.Shift => args is [var value, var shift] && Code(value) == code && Code(shift) == PrimitiveTypeCode.Int32,
            _ => args is [var left, var right] && Code(left) == code && Code(right) == code
        };
        return valid ? op : null;
    }

    private static PrimitiveTypeCode Code(TypeInfo value) =>
        TypeShapeInfo.PrimitiveCode(value);
}
