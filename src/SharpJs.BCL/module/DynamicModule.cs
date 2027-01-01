using SharpJs.BCL.Contracts;
using SharpJs.Web;
using System.Linq.Expressions;
using Microsoft.CSharp.RuntimeBinder;

namespace SharpJs.BCL;

/// <summary>执行动态站点选择的运算、转换与成员访问。</summary>
[SharpJs.Web.Chunk("bcl/DynamicModule.js")]
internal static partial class DynamicModule
{
    private static System.Exception BinderError(string message)
    {
        var types = new Array<string>();
        types.Push("Microsoft.CSharp.RuntimeBinder.RuntimeBinderException");
        types.Push("System.Exception");
        types.Push("System.Object");
        return JsRuntime.AsException(ExceptionModule.CreateException(types, message, null, null));
    }

    private static bool IsInt32Operand(object? value) =>
        RuntimeModule.IsBoxOf(value, "System.Int32") ||
            JsRuntime.Equal(JsRuntime.TypeOf(value), "number") && JsRuntime.IsInteger(JsRuntime.ToNumber(value));

    // CIL 在栈上用 i4 携带 bool。动态绑定必须在拆箱前用真实类型区分 false 和整数 0。
    // char 等其余托管操作数继续使用原来的载荷，避免改变数值运算。
    private static object? Operand(object? value) => RuntimeModule.IsBoxOf(value, "System.Boolean")
        ? JsRuntime.LiftBool(JsRuntime.Truthy(RuntimeModule.ReadBox(value))) : RuntimeModule.Payload(value);

    private static object? IntResult(object? value, int flags)
    {
        var n = JsRuntime.ToNumber(value);
        if ((flags & (int)CSharpBinderFlags.CheckedContext) != 0 && (n > int.MaxValue || n < int.MinValue)) throw new OverflowException();
        return JsRuntime.ToI32Object(n);
    }

    // 装箱身份提供整数提升规则。动态运算的上一步也可能已产生未装箱的 bigint。
    private static bool IsWideOperand(object? source) => RuntimeModule.IsBoxOf(source, "System.Int64")
        || RuntimeModule.IsBoxOf(source, "System.UInt64") || JsRuntime.Equal(JsRuntime.TypeOf(source), "bigint");

    private static bool IsFloatingOperand(object? source, object? value) =>
        RuntimeModule.IsBoxOf(source, "System.Double") || RuntimeModule.IsBoxOf(source, "System.Single") ||
        !JsRuntime.IsInteger(JsRuntime.ToNumber(value));

    private static BigInt WideArithmetic(BigInt a, BigInt b, string operation, int flags, bool unsigned)
    {
        var check = (flags & (int)CSharpBinderFlags.CheckedContext) != 0;
        if (JsRuntime.Equal(operation, nameof(ExpressionType.Add)) || JsRuntime.Equal(operation, nameof(ExpressionType.AddChecked)))
            return !check ? BigInt.AsIntN(64, a + b) : unsigned ? NumericModule.AddCheckedUInt64(a, b) : NumericModule.AddCheckedInt64(a, b);
        if (JsRuntime.Equal(operation, nameof(ExpressionType.Subtract)) || JsRuntime.Equal(operation, nameof(ExpressionType.SubtractChecked)))
            return !check ? BigInt.AsIntN(64, a - b) : unsigned ? NumericModule.SubtractCheckedUInt64(a, b) : NumericModule.SubtractCheckedInt64(a, b);
        if (JsRuntime.Equal(operation, nameof(ExpressionType.Multiply)) || JsRuntime.Equal(operation, nameof(ExpressionType.MultiplyChecked)))
            return !check ? BigInt.AsIntN(64, a * b) : unsigned ? NumericModule.MultiplyCheckedUInt64(a, b) : NumericModule.MultiplyCheckedInt64(a, b);
        if (JsRuntime.Equal(operation, nameof(ExpressionType.Divide)))
            return unsigned ? NumericModule.DivideUInt64(a, b) : NumericModule.DivideInt64(a, b);
        if (JsRuntime.Equal(operation, nameof(ExpressionType.Modulo)))
            return unsigned ? NumericModule.RemainderUInt64(a, b) : NumericModule.RemainderInt64(a, b);
        if (JsRuntime.Equal(operation, nameof(ExpressionType.LeftShift))) return BigInt.AsIntN(64, a << (b & BigInt.From(63)));
        if (JsRuntime.Equal(operation, nameof(ExpressionType.RightShift)))
            return BigInt.AsIntN(64, (unsigned ? BigInt.AsUintN(64, a) : a) >> (b & BigInt.From(63)));
        if (JsRuntime.Equal(operation, nameof(ExpressionType.And))) return a & b;
        if (JsRuntime.Equal(operation, nameof(ExpressionType.Or))) return a | b;
        if (JsRuntime.Equal(operation, nameof(ExpressionType.ExclusiveOr))) return a ^ b;
        throw BinderError("Invalid binary operator.");
    }

    [Jazor(Op.Import, RuntimeOp.DynamicBinary)]
    public static object? DynamicBinary(object? left, object? right, string operation, int flags)
    {
        var a = Operand(left);
        var b = Operand(right);
        bool unsigned = RuntimeModule.IsBoxOf(left, "System.UInt64") || RuntimeModule.IsBoxOf(right, "System.UInt64");
        bool wide = IsWideOperand(left) || IsWideOperand(right);
        if (wide && a != null && b != null && !RuntimeModule.IsString(a) && !RuntimeModule.IsString(b))
        {
            if (RuntimeModule.IsBoxOf(left, "System.UInt64")) a = NumericModule.UnsignedWide(a);
            if (RuntimeModule.IsBoxOf(right, "System.UInt64")) b = NumericModule.UnsignedWide(b);
            if (RuntimeModule.IsBoxOf(left, "System.UInt32")) a = JsRuntime.UnsignedNumber(a);
            if (RuntimeModule.IsBoxOf(right, "System.UInt32")) b = JsRuntime.UnsignedNumber(b);
            wide = !IsFloatingOperand(left, a) && !IsFloatingOperand(right, b);
            a = wide ? JsRuntime.ToBigInt(a) : JsRuntime.NumericValue(a);
            b = wide ? JsRuntime.ToBigInt(b) : JsRuntime.NumericValue(b);
        }
        if (JsRuntime.Equal(operation, nameof(ExpressionType.Equal))) return JsRuntime.LiftBool(JsRuntime.StrictEquals(a, b));
        if (JsRuntime.Equal(operation, nameof(ExpressionType.NotEqual))) return JsRuntime.LiftBool(!JsRuntime.StrictEquals(a, b));
        if (JsRuntime.Equal(operation, nameof(ExpressionType.Add)) && (RuntimeModule.IsString(a) || RuntimeModule.IsString(b)))
            return JsRuntime.Concat2(JsRuntime.IsNullish(a) ? "" : JsRuntime.ObjectText(a),
                JsRuntime.IsNullish(b) ? "" : JsRuntime.ObjectText(b));
        if (JsRuntime.IsNullish(a) || JsRuntime.IsNullish(b)) throw BinderError("Invalid null operand.");
        if (JsRuntime.Equal(operation, nameof(ExpressionType.LessThan))) return JsRuntime.LiftBool(JsRuntime.PrimitiveLess(a, b));
        if (JsRuntime.Equal(operation, nameof(ExpressionType.GreaterThan))) return JsRuntime.LiftBool(JsRuntime.PrimitiveLess(b, a));
        if (JsRuntime.Equal(operation, nameof(ExpressionType.GreaterThanOrEqual)))
            return JsRuntime.LiftBool(JsRuntime.PrimitiveLess(b, a) || JsRuntime.StrictEquals(a, b));
        if (JsRuntime.Equal(operation, nameof(ExpressionType.LessThanOrEqual)))
            return JsRuntime.LiftBool(JsRuntime.PrimitiveLess(a, b) || JsRuntime.StrictEquals(a, b));
        if (JsRuntime.Equal(JsRuntime.TypeOf(a), "boolean") && (JsRuntime.Equal(JsRuntime.TypeOf(b), "boolean") ||
            JsRuntime.IsZero(b) || JsRuntime.IsOne(b)))
        {
            if (JsRuntime.Equal(operation, nameof(ExpressionType.And))) return JsRuntime.LiftBool(JsRuntime.Truthy(a) && JsRuntime.Truthy(b));
            if (JsRuntime.Equal(operation, nameof(ExpressionType.Or))) return JsRuntime.LiftBool(JsRuntime.Truthy(a) || JsRuntime.Truthy(b));
            if (JsRuntime.Equal(operation, nameof(ExpressionType.ExclusiveOr))) return JsRuntime.LiftBool(!JsRuntime.StrictEquals(a, b));
            throw BinderError("Invalid boolean operation.");
        }
        if (wide) return WideArithmetic(JsRuntime.ToBigInt(a), JsRuntime.ToBigInt(b), operation, flags, unsigned);
        if (JsRuntime.Equal(operation, nameof(ExpressionType.And))) return JsRuntime.BitAnd(a, b);
        if (JsRuntime.Equal(operation, nameof(ExpressionType.Or))) return JsRuntime.BitOr(a, b);
        if (JsRuntime.Equal(operation, nameof(ExpressionType.ExclusiveOr))) return JsRuntime.BitXor(a, b);
        if (JsRuntime.Equal(operation, nameof(ExpressionType.LeftShift))) return JsRuntime.ShiftLeft(a, b);
        if (JsRuntime.Equal(operation, nameof(ExpressionType.RightShift))) return JsRuntime.ShiftRight(a, b);
        var integer = IsInt32Operand(left) && IsInt32Operand(right);
        object? result;
        if (JsRuntime.Equal(operation, nameof(ExpressionType.Add)) || JsRuntime.Equal(operation, nameof(ExpressionType.AddChecked))) result = JsRuntime.AddNumbers(a, b);
        else if (JsRuntime.Equal(operation, nameof(ExpressionType.Subtract)) || JsRuntime.Equal(operation, nameof(ExpressionType.SubtractChecked)))
            result = JsRuntime.AddNumbers(a, JsRuntime.Negated(b));
        else if (JsRuntime.Equal(operation, nameof(ExpressionType.Multiply)) || JsRuntime.Equal(operation, nameof(ExpressionType.MultiplyChecked)))
        {
            if (integer && flags == 0) return JsRuntime.MultiplyInt32(a, b);
            result = JsRuntime.Product(a, b);
        }
        else if (JsRuntime.Equal(operation, nameof(ExpressionType.Divide)) || JsRuntime.Equal(operation, nameof(ExpressionType.Modulo)))
        {
            if (integer)
            {
                if (JsRuntime.IsZero(b)) throw new DivideByZeroException();
                if (JsRuntime.ToNumber(a) == -2147483648 && JsRuntime.ToNumber(b) == -1) throw new OverflowException();
            }
            if (JsRuntime.Equal(operation, nameof(ExpressionType.Modulo))) return JsRuntime.Remainder(a, b);
            return integer ? JsRuntime.DivideInt32(a, b) : JsRuntime.Quotient(a, b);
        }
        else throw BinderError("Invalid binary operator.");
        return integer ? IntResult(result, flags) : result;
    }

    [Jazor(Op.Import, RuntimeOp.DynamicUnary)]
    public static object? DynamicUnary(object? operand, string operation, int flags)
    {
        var value = Operand(operand);
        if (JsRuntime.Equal(operation, nameof(ExpressionType.Not))) return JsRuntime.LiftBool(DynamicIsFalse(value) != 0);
        if (JsRuntime.Equal(operation, nameof(ExpressionType.UnaryPlus))) return value;
        // 常量从数值形参进入 JS。走 object 形参会先装箱，Number(box) 再截断会把 ±1 变成 0。
        if (JsRuntime.Equal(operation, nameof(ExpressionType.OnesComplement))) return JsRuntime.BitXor(value, JsRuntime.ToI32Object(-1));
        if (JsRuntime.Equal(operation, nameof(ExpressionType.Increment)) || JsRuntime.Equal(operation, nameof(ExpressionType.Decrement)))
            return DynamicBinary(operand, JsRuntime.ToI32Object(1), JsRuntime.Equal(operation, nameof(ExpressionType.Increment)) ? nameof(ExpressionType.Add) : nameof(ExpressionType.Subtract), flags);
        if (!JsRuntime.Equal(operation, nameof(ExpressionType.Negate)) && !JsRuntime.Equal(operation, nameof(ExpressionType.NegateChecked))) throw BinderError("Invalid unary operator.");
        var result = JsRuntime.Negated(value);
        return IsInt32Operand(operand) ? IntResult(result, flags) : result;
    }

    [Jazor(Op.Import, RuntimeOp.DynamicIsTrue)]
    public static int DynamicIsTrue(object? value)
    {
        var payload = Operand(value);
        if (!JsRuntime.Equal(JsRuntime.TypeOf(payload), "boolean")) throw BinderError("Expected a Boolean.");
        return JsRuntime.Truthy(payload) ? 1 : 0;
    }

    [Jazor(Op.Import, RuntimeOp.DynamicIsFalse)]
    public static int DynamicIsFalse(object? value) => 1 - DynamicIsTrue(value);

    /// <summary>目标签名由编译器闭合。隐式转换和参数绑定共享来源表，显式转换另允许数值窄化。</summary>
    [Jazor(Op.Import, RuntimeOp.DynamicConvert)]
    public static object? DynamicConvert(object? value, string tag, int flags, int storage, Array<string>? sources)
    {
        if (JsRuntime.IsNullish(value))
        {
            if (storage != (int)DynamicStorage.Value) return null;
            throw BinderError("Null cannot be converted to a non-nullable value.");
        }
        if (storage == (int)DynamicStorage.Reference)
        {
            if (RuntimeModule.IsInstance(value, tag, sources) != null) return value;
            throw BinderError("Invalid dynamic reference conversion.");
        }
        var source = ArgumentType(value, null);
        var item = Operand(value);
        if (JsRuntime.Equal(source, tag)) return RuntimeModule.Clone(item);
        if (IsNumber(source) && IsNumber(tag) &&
            ((flags & (int)CSharpBinderFlags.ConvertExplicit) != 0 || sources != null && JsRuntime.ArrayIncludes(sources, source)))
            return ConvertNumber(item, source, tag, (flags & (int)CSharpBinderFlags.CheckedContext) != 0);
        throw BinderError("Invalid dynamic conversion.");
    }

}
