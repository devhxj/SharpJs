using System.Linq.Expressions;
using Microsoft.CSharp.RuntimeBinder;
using SharpJs.Web;
using Text = SharpJs.Web.String;

namespace SharpJs.Runtime;

public static partial class RuntimeModule
{
    private static System.Exception BinderError(string message)
    {
        var types = new Array<string>();
        types.Push("Microsoft.CSharp.RuntimeBinder.RuntimeBinderException");
        types.Push("System.Exception");
        types.Push("System.Object");
        return JsRuntime.AsException(CreateException(types, message, null, null));
    }

    private static bool IsInt32Operand(object? value) =>
        JsRuntime.IsNotNullish(value) && (JsRuntime.StrictEquals(JsRuntime.Get(value, "$type"), "System.Int32") ||
            Text.Equal(JsRuntime.TypeOf(value), "number") && JsRuntime.IsInteger(JsRuntime.ToNumber(value)));

    private static object? IntResult(object? value, int flags)
    {
        var n = JsRuntime.ToNumber(value);
        if ((flags & (int)CSharpBinderFlags.CheckedContext) != 0 && (n > int.MaxValue || n < int.MinValue)) throw new OverflowException();
        return JsRuntime.ToI32Object(n);
    }

    [RuntimeIntrinsic(RuntimeOp.DynamicBinary)]
    public static object? DynamicBinary(object? left, object? right, string operation, int flags)
    {
        var a = JsRuntime.Payload(left);
        var b = JsRuntime.Payload(right);
        if (Text.Equal(operation, nameof(ExpressionType.Equal))) return JsRuntime.LiftBool(JsRuntime.StrictEquals(a, b));
        if (Text.Equal(operation, nameof(ExpressionType.NotEqual))) return JsRuntime.LiftBool(!JsRuntime.StrictEquals(a, b));
        if (Text.Equal(operation, nameof(ExpressionType.Add)) && (IsString(a) || IsString(b)))
            return Text.Concat2(JsRuntime.IsNullish(a) ? "" : JsRuntime.ObjectText(a),
                JsRuntime.IsNullish(b) ? "" : JsRuntime.ObjectText(b));
        if (JsRuntime.IsNullish(a) || JsRuntime.IsNullish(b)) throw BinderError("Invalid null operand.");
        if (Text.Equal(operation, nameof(ExpressionType.LessThan))) return JsRuntime.LiftBool(JsRuntime.PrimitiveLess(a, b));
        if (Text.Equal(operation, nameof(ExpressionType.GreaterThan))) return JsRuntime.LiftBool(JsRuntime.PrimitiveLess(b, a));
        if (Text.Equal(operation, nameof(ExpressionType.GreaterThanOrEqual)))
            return JsRuntime.LiftBool(JsRuntime.PrimitiveLess(b, a) || JsRuntime.StrictEquals(a, b));
        if (Text.Equal(operation, nameof(ExpressionType.LessThanOrEqual)))
            return JsRuntime.LiftBool(JsRuntime.PrimitiveLess(a, b) || JsRuntime.StrictEquals(a, b));
        if (Text.Equal(JsRuntime.TypeOf(a), "boolean") && (Text.Equal(JsRuntime.TypeOf(b), "boolean") ||
            JsRuntime.IsZero(b) || JsRuntime.IsOne(b)))
        {
            if (Text.Equal(operation, nameof(ExpressionType.And))) return JsRuntime.LiftBool(JsRuntime.Truthy(a) && JsRuntime.Truthy(b));
            if (Text.Equal(operation, nameof(ExpressionType.Or))) return JsRuntime.LiftBool(JsRuntime.Truthy(a) || JsRuntime.Truthy(b));
            if (Text.Equal(operation, nameof(ExpressionType.ExclusiveOr))) return JsRuntime.LiftBool(!JsRuntime.StrictEquals(a, b));
            throw BinderError("Invalid boolean operation.");
        }
        if (Text.Equal(operation, nameof(ExpressionType.And))) return JsRuntime.BitAnd(a, b);
        if (Text.Equal(operation, nameof(ExpressionType.Or))) return JsRuntime.BitOr(a, b);
        if (Text.Equal(operation, nameof(ExpressionType.ExclusiveOr))) return JsRuntime.BitXor(a, b);
        if (Text.Equal(operation, nameof(ExpressionType.LeftShift))) return JsRuntime.ShiftLeft(a, b);
        if (Text.Equal(operation, nameof(ExpressionType.RightShift))) return JsRuntime.ShiftRight(a, b);
        var integer = IsInt32Operand(left) && IsInt32Operand(right);
        object? result;
        if (Text.Equal(operation, nameof(ExpressionType.Add)) || Text.Equal(operation, nameof(ExpressionType.AddChecked))) result = JsRuntime.AddNumbers(a, b);
        else if (Text.Equal(operation, nameof(ExpressionType.Subtract)) || Text.Equal(operation, nameof(ExpressionType.SubtractChecked)))
            result = JsRuntime.AddNumbers(a, JsRuntime.Negated(b));
        else if (Text.Equal(operation, nameof(ExpressionType.Multiply)) || Text.Equal(operation, nameof(ExpressionType.MultiplyChecked)))
        {
            if (integer && flags == 0) return JsRuntime.MultiplyInt32(a, b);
            result = JsRuntime.Product(a, b);
        }
        else if (Text.Equal(operation, nameof(ExpressionType.Divide)) || Text.Equal(operation, nameof(ExpressionType.Modulo)))
        {
            if (integer)
            {
                if (JsRuntime.IsZero(b)) throw new DivideByZeroException();
                if (JsRuntime.ToNumber(a) == -2147483648 && JsRuntime.ToNumber(b) == -1) throw new OverflowException();
            }
            if (Text.Equal(operation, nameof(ExpressionType.Modulo))) return JsRuntime.Remainder(a, b);
            return integer ? JsRuntime.DivideInt32(a, b) : JsRuntime.Quotient(a, b);
        }
        else throw BinderError("Invalid binary operator.");
        return integer ? IntResult(result, flags) : result;
    }

    [RuntimeIntrinsic(RuntimeOp.DynamicUnary)]
    public static object? DynamicUnary(object? operand, string operation, int flags)
    {
        var value = JsRuntime.Payload(operand);
        if (Text.Equal(operation, nameof(ExpressionType.Not))) return JsRuntime.LiftBool(DynamicIsFalse(value) != 0);
        if (Text.Equal(operation, nameof(ExpressionType.UnaryPlus))) return value;
        if (Text.Equal(operation, nameof(ExpressionType.OnesComplement))) return JsRuntime.BitXor(value, JsRuntime.SignedNumber(-1));
        if (Text.Equal(operation, nameof(ExpressionType.Increment)) || Text.Equal(operation, nameof(ExpressionType.Decrement)))
            return DynamicBinary(operand, JsRuntime.SignedNumber(1), Text.Equal(operation, nameof(ExpressionType.Increment)) ? nameof(ExpressionType.Add) : nameof(ExpressionType.Subtract), flags);
        if (!Text.Equal(operation, nameof(ExpressionType.Negate)) && !Text.Equal(operation, nameof(ExpressionType.NegateChecked))) throw BinderError("Invalid unary operator.");
        var result = JsRuntime.Negated(value);
        return IsInt32Operand(operand) ? IntResult(result, flags) : result;
    }

    [RuntimeIntrinsic(RuntimeOp.DynamicIsTrue)]
    public static int DynamicIsTrue(object? value)
    {
        var payload = JsRuntime.Payload(value);
        if (!Text.Equal(JsRuntime.TypeOf(payload), "boolean")) throw BinderError("Expected a Boolean.");
        return JsRuntime.Truthy(payload) ? 1 : 0;
    }

    [RuntimeIntrinsic(RuntimeOp.DynamicIsFalse)]
    public static int DynamicIsFalse(object? value) => 1 - DynamicIsTrue(value);

    [RuntimeIntrinsic(RuntimeOp.DynamicConvert)]
    public static object? DynamicConvert(object? value, string tag, int flags)
    {
        if (Text.Equal(tag, "System.Object")) return value;
        var item = JsRuntime.Payload(value);
        if (Text.Equal(tag, "System.Boolean")) return JsRuntime.LiftBool(DynamicIsTrue(item) != 0);
        if (Text.Equal(tag, "System.String") && (JsRuntime.IsNullish(item) || IsString(item))) return item;
        if (Text.Equal(JsRuntime.TypeOf(item), "number") || Text.Equal(JsRuntime.TypeOf(item), "bigint"))
        {
            if (Text.Equal(tag, "System.Int32")) return IntResult(JsRuntime.Truncated(item), flags);
            if (Text.Equal(tag, "System.Double") || Text.Equal(tag, "System.Single")) return JsRuntime.NumericValue(item);
            if (Text.Equal(tag, "System.Int64")) return JsRuntime.ToBigInt(item);
        }
        if (JsRuntime.IsNotNullish(value) && JsRuntime.StrictEquals(JsRuntime.Get(value, "$type"), tag)) return value;
        throw BinderError("Invalid dynamic conversion.");
    }

    private static object? FindMember(object? receiver, string name, int arity)
    {
        var prefix = Text.Concat2(name, "__");
        var type = receiver;
        while (JsRuntime.IsNotNullish(type))
        {
            var names = JsRuntime.OwnNames(type);
            for (int i = 0; i < names.Length; i++)
            {
                var key = names[i];
                if (!JsRuntime.StartsWithName(key, prefix) && !Text.Equal(key, name)) continue;
                var method = JsRuntime.Get(type, key);
                if (JsRuntime.Callable(method) && JsRuntime.Length(method) == arity) return method;
            }
            type = JsRuntime.Prototype(type);
        }
        return null;
    }

    [RuntimeIntrinsic(RuntimeOp.DynamicGetMember)]
    public static object? DynamicGetMember(object? target, string name, string field, string staticField)
    {
        if (JsRuntime.IsNullish(target)) throw BinderError("Null dynamic receiver.");
        if (Text.Equal(name, "Length") && (JsRuntime.IsArray(target) || JsRuntime.IsTypedArray(target) || IsString(target)))
            return JsRuntime.ToI32Object(JsRuntime.Length(target));
        if (JsRuntime.HasProperty(target, field)) return JsRuntime.Get(target, field);
        if (JsRuntime.HasProperty(target, staticField)) return JsRuntime.Get(target, staticField);
        var getter = Text.Concat2(Text.Concat2("get_", field), "__");
        if (JsRuntime.HasProperty(target, getter)) return JsRuntime.InvokeMethod0(target, getter);
        throw BinderError(Text.Concat2("Unknown dynamic member ", name));
    }

    [RuntimeIntrinsic(RuntimeOp.DynamicSetMember)]
    public static object? DynamicSetMember(object? target, string name, string field, string staticField, object? value)
    {
        if (JsRuntime.IsNullish(target)) throw BinderError("Null dynamic receiver.");
        if (JsRuntime.HasProperty(target, field)) JsRuntime.Set(target, field, JsRuntime.Payload(value));
        else if (JsRuntime.HasProperty(target, staticField)) JsRuntime.Set(target, staticField, JsRuntime.Payload(value));
        else
        {
            var setter = FindMember(target, Text.Concat2("set_", field), 1);
            if (JsRuntime.IsNullish(setter)) throw BinderError(Text.Concat2("Unknown dynamic member ", name));
            JsRuntime.ApplyMember(setter, target, JsRuntime.ArrayFilled(1, JsRuntime.Payload(value)));
        }
        return value;
    }

    [RuntimeIntrinsic(RuntimeOp.DynamicGetIndex)]
    public static object? DynamicGetIndex(object? target, object? indices)
    {
        if (JsRuntime.IsNullish(target)) throw BinderError("Null dynamic receiver.");
        if (JsRuntime.Length(indices) == 1)
        {
            var key = JsRuntime.Payload(JsRuntime.GetIndex(indices, 0));
            if (JsRuntime.IsArray(target) || JsRuntime.IsTypedArray(target)) return GetArrayElement(target, key, true);
            if (IsString(target)) return JsRuntime.ToI32Object(JsRuntime.CharCodeAt(target, JsRuntime.ToInt32(JsRuntime.ToNumber(key))));
            if (JsRuntime.HasProperty(target, JsRuntime.ObjectText(key))) return JsRuntime.IndexRead(target, key);
        }
        return DynamicInvokeMember(target, "get_Item", "get_Item", "", null, indices, 0);
    }

    [RuntimeIntrinsic(RuntimeOp.DynamicSetIndex)]
    public static object? DynamicSetIndex(object? target, object? indices, object? value)
    {
        if (JsRuntime.IsNullish(target)) throw BinderError("Null dynamic receiver.");
        var count = JsRuntime.Length(indices);
        if (count == 1 && (JsRuntime.IsArray(target) || JsRuntime.IsTypedArray(target)))
            SetArrayElement(target, JsRuntime.Payload(JsRuntime.GetIndex(indices, 0)), JsRuntime.Payload(value), true);
        else
        {
            JsRuntime.SetIndex(indices, count, value);
            DynamicInvokeMember(target, "set_Item", "set_Item", "", null, indices, 0);
        }
        return value;
    }

    [RuntimeIntrinsic(RuntimeOp.DynamicRegisterType)]
    public static void DynamicRegisterType(string name, object? type) =>
        JsRuntime.Set(TypeHandle(name), "$class", type);

    private static object? DynamicArguments(object? args)
    {
        var values = JsRuntime.NewArray();
        for (int i = 0; i < JsRuntime.Length(args); i++)
            JsRuntime.SetIndex(values, i, JsRuntime.Payload(JsRuntime.GetIndex(args, i)));
        return values;
    }

    [RuntimeIntrinsic(RuntimeOp.DynamicInvokeMember)]
    public static object? DynamicInvokeMember(object? target, string name, string methodBase, string typeArguments,
        string? staticTag, object? args, int flags)
    {
        var receiver = staticTag == null ? target : JsRuntime.Get(TypeHandle(staticTag), "$class");
        if (JsRuntime.IsNullish(receiver)) throw BinderError("Null dynamic receiver.");
        if (IsString(receiver))
        {
            if (Text.Equal(name, "ToUpper")) return Text.ToUpperCase(JsRuntime.ObjectText(receiver));
            if (Text.Equal(name, "ToLower")) return Text.ToLowerCase(JsRuntime.ObjectText(receiver));
            if (Text.Equal(name, "Trim")) return Text.Trim(JsRuntime.ObjectText(receiver));
        }
        var method = FindMember(receiver, methodBase, JsRuntime.Length(args));
        if (JsRuntime.IsNullish(method)) throw BinderError(Text.Concat2("Missing dynamic method ", name));
        return JsRuntime.ApplyMember(method, receiver, DynamicArguments(args));
    }

    [RuntimeIntrinsic(RuntimeOp.DynamicInvokeConstructor)]
    public static object? DynamicInvokeConstructor(string typeTag, object? args, int flags) =>
        DynamicInvokeMember(null, ".ctor", "$new", "", typeTag, args, flags);

    [RuntimeIntrinsic(RuntimeOp.DynamicInvoke)]
    public static object? DynamicInvoke(object? target, object? args)
    {
        if (!JsRuntime.Callable(target)) throw BinderError("Expected a delegate.");
        return JsRuntime.ApplyMember(target, null, DynamicArguments(args));
    }

    [RuntimeIntrinsic(RuntimeOp.DynamicIsEvent)]
    public static int DynamicIsEvent(object? target, string name) =>
        JsRuntime.IsNotNullish(FindMember(target, Text.Concat2("add_", name), 1)) ? 1 : 0;
}
