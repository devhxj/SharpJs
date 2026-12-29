using SharpJs.BCL.Contracts;
using SharpJs.Web;
using System.Linq.Expressions;
using Microsoft.CSharp.RuntimeBinder;

namespace SharpJs.BCL;

/// <summary>执行动态站点选择的运算、转换与成员访问。</summary>
[SharpJs.Web.ESModule("bcl/DynamicModule.js")]
internal static class DynamicModule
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

    private static object? IntResult(object? value, int flags)
    {
        var n = JsRuntime.ToNumber(value);
        if ((flags & (int)CSharpBinderFlags.CheckedContext) != 0 && (n > int.MaxValue || n < int.MinValue)) throw new OverflowException();
        return JsRuntime.ToI32Object(n);
    }

    [Jazor(Op.Import, RuntimeOp.DynamicBinary)]
    public static object? DynamicBinary(object? left, object? right, string operation, int flags)
    {
        var a = RuntimeModule.Payload(left);
        var b = RuntimeModule.Payload(right);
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
        var value = RuntimeModule.Payload(operand);
        if (JsRuntime.Equal(operation, nameof(ExpressionType.Not))) return JsRuntime.LiftBool(DynamicIsFalse(value) != 0);
        if (JsRuntime.Equal(operation, nameof(ExpressionType.UnaryPlus))) return value;
        if (JsRuntime.Equal(operation, nameof(ExpressionType.OnesComplement))) return JsRuntime.BitXor(value, JsRuntime.SignedNumber(-1));
        if (JsRuntime.Equal(operation, nameof(ExpressionType.Increment)) || JsRuntime.Equal(operation, nameof(ExpressionType.Decrement)))
            return DynamicBinary(operand, JsRuntime.SignedNumber(1), JsRuntime.Equal(operation, nameof(ExpressionType.Increment)) ? nameof(ExpressionType.Add) : nameof(ExpressionType.Subtract), flags);
        if (!JsRuntime.Equal(operation, nameof(ExpressionType.Negate)) && !JsRuntime.Equal(operation, nameof(ExpressionType.NegateChecked))) throw BinderError("Invalid unary operator.");
        var result = JsRuntime.Negated(value);
        return IsInt32Operand(operand) ? IntResult(result, flags) : result;
    }

    [Jazor(Op.Import, RuntimeOp.DynamicIsTrue)]
    public static int DynamicIsTrue(object? value)
    {
        var payload = RuntimeModule.Payload(value);
        if (!JsRuntime.Equal(JsRuntime.TypeOf(payload), "boolean")) throw BinderError("Expected a Boolean.");
        return JsRuntime.Truthy(payload) ? 1 : 0;
    }

    [Jazor(Op.Import, RuntimeOp.DynamicIsFalse)]
    public static int DynamicIsFalse(object? value) => 1 - DynamicIsTrue(value);

    [Jazor(Op.Import, RuntimeOp.DynamicConvert)]
    public static object? DynamicConvert(object? value, string tag, int flags)
    {
        if (JsRuntime.Equal(tag, "System.Object")) return value;
        var item = RuntimeModule.Payload(value);
        if (JsRuntime.Equal(tag, "System.Boolean")) return JsRuntime.LiftBool(DynamicIsTrue(item) != 0);
        if (JsRuntime.Equal(tag, "System.String") && (JsRuntime.IsNullish(item) || RuntimeModule.IsString(item))) return item;
        if (JsRuntime.Equal(JsRuntime.TypeOf(item), "number") || JsRuntime.Equal(JsRuntime.TypeOf(item), "bigint"))
        {
            if (JsRuntime.Equal(tag, "System.Int32")) return IntResult(JsRuntime.Truncated(item), flags);
            if (JsRuntime.Equal(tag, "System.Double") || JsRuntime.Equal(tag, "System.Single")) return JsRuntime.NumericValue(item);
            if (JsRuntime.Equal(tag, "System.Int64")) return JsRuntime.ToBigInt(item);
        }
        if (JsRuntime.IsNotNullish(value) && JsRuntime.StrictEquals(JsRuntime.Get(value, "$type"), tag)) return value;
        throw BinderError("Invalid dynamic conversion.");
    }

    private static object? FindMember(object? receiver, string name, int arity)
    {
        var prefix = JsRuntime.Concat2(name, "__");
        var type = receiver;
        while (JsRuntime.IsNotNullish(type))
        {
            var names = JsRuntime.OwnNames(type);
            for (int i = 0; i < names.Length; i++)
            {
                var key = names[i];
                if (!JsRuntime.StartsWithName(key, prefix) && !JsRuntime.Equal(key, name)) continue;
                var method = JsRuntime.Get(type, key);
                if (JsRuntime.Callable(method) && JsRuntime.Length(method) == arity) return method;
            }
            type = JsRuntime.Prototype(type);
        }
        return null;
    }

    [Jazor(Op.Import, RuntimeOp.DynamicGetMember)]
    public static object? DynamicGetMember(object? target, string name, string field, string staticField)
    {
        if (JsRuntime.IsNullish(target)) throw BinderError("Null dynamic receiver.");
        if (JsRuntime.Equal(name, "Length") && (JsRuntime.IsArray(target) || JsRuntime.IsTypedArray(target) || RuntimeModule.IsString(target)))
            return JsRuntime.ToI32Object(JsRuntime.Length(target));
        if (JsRuntime.HasProperty(target, field)) return JsRuntime.Get(target, field);
        if (JsRuntime.HasProperty(target, staticField)) return JsRuntime.Get(target, staticField);
        var getter = JsRuntime.Concat2(JsRuntime.Concat2("get_", field), "__");
        if (JsRuntime.HasProperty(target, getter)) return JsRuntime.InvokeMethod0(target, getter);
        throw BinderError(JsRuntime.Concat2("Unknown dynamic member ", name));
    }

    [Jazor(Op.Import, RuntimeOp.DynamicSetMember)]
    public static object? DynamicSetMember(object? target, string name, string field, string staticField, object? value)
    {
        if (JsRuntime.IsNullish(target)) throw BinderError("Null dynamic receiver.");
        if (JsRuntime.HasProperty(target, field)) JsRuntime.Set(target, field, RuntimeModule.Payload(value));
        else if (JsRuntime.HasProperty(target, staticField)) JsRuntime.Set(target, staticField, RuntimeModule.Payload(value));
        else
        {
            var setter = FindMember(target, JsRuntime.Concat2("set_", field), 1);
            if (JsRuntime.IsNullish(setter)) throw BinderError(JsRuntime.Concat2("Unknown dynamic member ", name));
            JsRuntime.ApplyMember(setter, target, JsRuntime.ArrayFilled(1, RuntimeModule.Payload(value)));
        }
        return value;
    }

    [Jazor(Op.Import, RuntimeOp.DynamicGetIndex)]
    public static object? DynamicGetIndex(object? target, object? indices)
    {
        if (JsRuntime.IsNullish(target)) throw BinderError("Null dynamic receiver.");
        if (JsRuntime.Length(indices) == 1)
        {
            var key = RuntimeModule.Payload(JsRuntime.GetIndex(indices, 0));
            if (JsRuntime.IsArray(target) || JsRuntime.IsTypedArray(target)) return ArrayModule.GetArrayElement(target, key, true);
            if (RuntimeModule.IsString(target)) return JsRuntime.ToI32Object(JsRuntime.CharCodeAt(target, JsRuntime.ToInt32(JsRuntime.ToNumber(key))));
            if (JsRuntime.HasProperty(target, JsRuntime.ObjectText(key))) return JsRuntime.IndexRead(target, key);
        }
        return DynamicInvokeMember(target, "get_Item", "get_Item", "", null, indices, 0);
    }

    [Jazor(Op.Import, RuntimeOp.DynamicSetIndex)]
    public static object? DynamicSetIndex(object? target, object? indices, object? value)
    {
        if (JsRuntime.IsNullish(target)) throw BinderError("Null dynamic receiver.");
        var count = JsRuntime.Length(indices);
        if (count == 1 && (JsRuntime.IsArray(target) || JsRuntime.IsTypedArray(target)))
            ArrayModule.SetArrayElement(target, RuntimeModule.Payload(JsRuntime.GetIndex(indices, 0)), RuntimeModule.Payload(value), true);
        else
        {
            JsRuntime.SetIndex(indices, count, value);
            DynamicInvokeMember(target, "set_Item", "set_Item", "", null, indices, 0);
        }
        return value;
    }

    [Jazor(Op.Import, RuntimeOp.DynamicRegisterType)]
    public static void DynamicRegisterType(string name, object? type) =>
        JsRuntime.Set(RuntimeModule.TypeHandle(name), "$class", type);

    private static object? DynamicArguments(object? args)
    {
        var values = JsRuntime.NewArray();
        for (int i = 0; i < JsRuntime.Length(args); i++)
            JsRuntime.SetIndex(values, i, RuntimeModule.Payload(JsRuntime.GetIndex(args, i)));
        return values;
    }

    [Jazor(Op.Import, RuntimeOp.DynamicInvokeMember)]
    public static object? DynamicInvokeMember(object? target, string name, string methodBase, string typeArguments,
        string? staticTag, object? args, int flags)
    {
        var receiver = staticTag == null ? target : JsRuntime.Get(RuntimeModule.TypeHandle(staticTag), "$class");
        if (JsRuntime.IsNullish(receiver)) throw BinderError("Null dynamic receiver.");
        if (RuntimeModule.IsString(receiver))
        {
            if (JsRuntime.Equal(name, "ToUpper")) return JsRuntime.ToUpperCase(JsRuntime.ObjectText(receiver));
            if (JsRuntime.Equal(name, "ToLower")) return JsRuntime.ToLowerCase(JsRuntime.ObjectText(receiver));
            if (JsRuntime.Equal(name, "Trim")) return JsRuntime.Trim(JsRuntime.ObjectText(receiver));
        }
        var method = FindMember(receiver, methodBase, JsRuntime.Length(args));
        if (JsRuntime.IsNullish(method)) throw BinderError(JsRuntime.Concat2("Missing dynamic method ", name));
        return JsRuntime.ApplyMember(method, receiver, DynamicArguments(args));
    }

    [Jazor(Op.Import, RuntimeOp.DynamicInvokeConstructor)]
    public static object? DynamicInvokeConstructor(string typeTag, object? args, int flags) =>
        DynamicInvokeMember(null, ".ctor", "$new", "", typeTag, args, flags);

    [Jazor(Op.Import, RuntimeOp.DynamicInvoke)]
    public static object? DynamicInvoke(object? target, object? args)
    {
        if (!JsRuntime.Callable(target)) throw BinderError("Expected a delegate.");
        return JsRuntime.ApplyMember(target, null, DynamicArguments(args));
    }

    [Jazor(Op.Import, RuntimeOp.DynamicIsEvent)]
    public static int DynamicIsEvent(object? target, string name) =>
        JsRuntime.IsNotNullish(FindMember(target, JsRuntime.Concat2("add_", name), 1)) ? 1 : 0;
}
