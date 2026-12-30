using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

internal static partial class DynamicModule
{
    [Jazor(Op.Import, RuntimeOp.DynamicGetMember)]
    public static object? DynamicGetMember(object? target, string name)
    {
        if (JsRuntime.IsNullish(target)) throw BinderError("Null dynamic receiver.");
        if (JsRuntime.Equal(name, "Length") && (JsRuntime.IsArray(target) || JsRuntime.IsTypedArray(target) || RuntimeModule.IsString(target)))
            return JsRuntime.ToI32Object(JsRuntime.Length(target));
        var owner = MetadataModule.Read(target).Prototype;
        if (owner == null && JsRuntime.HasOwnProperty(target, name)) return JsRuntime.Get(target, name);
        return CallMember(target, owner, (int)RuntimeOp.DynamicGetMember, name, null, JsRuntime.NewArray(), null);
    }

    [Jazor(Op.Import, RuntimeOp.DynamicSetMember)]
    public static object? DynamicSetMember(object? target, string name, object? value, Array<string?>? declared)
    {
        if (JsRuntime.IsNullish(target)) throw BinderError("Null dynamic receiver.");
        var owner = MetadataModule.Read(target).Prototype;
        if (owner == null && JsRuntime.HasOwnProperty(target, name)) JsRuntime.Set(target, name, RuntimeModule.Payload(value));
        else CallMember(target, owner, (int)RuntimeOp.DynamicSetMember, name, null, JsRuntime.ArrayFilled(1, value), declared);
        return value;
    }

    [Jazor(Op.Import, RuntimeOp.DynamicGetIndex)]
    public static object? DynamicGetIndex(object? target, object? indices, Array<string?>? declared)
    {
        if (JsRuntime.IsNullish(target)) throw BinderError("Null dynamic receiver.");
        var owner = MetadataModule.Read(target).Prototype;
        if (owner == null && JsRuntime.Length(indices) == 1)
        {
            var key = RuntimeModule.Payload(JsRuntime.GetIndex(indices, 0));
            if (JsRuntime.IsArray(target) || JsRuntime.IsTypedArray(target)) return ArrayModule.GetArrayElement(target, key, true);
            if (RuntimeModule.IsString(target)) return JsRuntime.ToI32Object(JsRuntime.CharCodeAt(target, JsRuntime.ToInt32(JsRuntime.ToNumber(key))));
            if (JsRuntime.HasOwnProperty(target, JsRuntime.ObjectText(key))) return JsRuntime.IndexRead(target, key);
        }
        return CallMember(target, owner, (int)RuntimeOp.DynamicGetIndex, "", null, indices, declared);
    }

    [Jazor(Op.Import, RuntimeOp.DynamicSetIndex)]
    public static object? DynamicSetIndex(object? target, object? indices, object? value, Array<string?>? declared)
    {
        if (JsRuntime.IsNullish(target)) throw BinderError("Null dynamic receiver.");
        var count = JsRuntime.Length(indices);
        if (count == 1 && (JsRuntime.IsArray(target) || JsRuntime.IsTypedArray(target)))
            ArrayModule.SetArrayElement(target, RuntimeModule.Payload(JsRuntime.GetIndex(indices, 0)), RuntimeModule.Payload(value), true);
        else
        {
            JsRuntime.SetIndex(indices, count, value);
            CallMember(target, MetadataModule.Read(target).Prototype, (int)RuntimeOp.DynamicSetIndex, "", null, indices, declared);
        }
        return value;
    }

    [Jazor(Op.Import, RuntimeOp.DynamicInvokeMember)]
    public static object? DynamicInvokeMember(object? target, string name, Array<string>? typeArguments,
        string? staticTag, object? args, Array<string?>? declared, string? callingContext, string? names = null)
    {
        var receiver = staticTag == null ? target : MetadataModule.Read(RuntimeModule.TypeHandle(staticTag)).DynamicClass;
        if (JsRuntime.IsNullish(receiver)) throw BinderError("Null dynamic receiver.");
        var owner = staticTag == null ? MetadataModule.Read(receiver).Prototype : receiver;
        if (owner == null && typeArguments == null)
        {
            if (RuntimeModule.IsString(receiver) && JsRuntime.Length(args) == 0)
            {
                if (JsRuntime.Equal(name, "ToUpper")) return JsRuntime.ToUpperCase(JsRuntime.ObjectText(receiver));
                if (JsRuntime.Equal(name, "ToLower")) return JsRuntime.ToLowerCase(JsRuntime.ObjectText(receiver));
                if (JsRuntime.Equal(name, "Trim")) return JsRuntime.Trim(JsRuntime.ObjectText(receiver));
            }
            // JS 自身的数据属性按原拼写调用。不得从 Object.prototype 借用方法或读取同名前缀。
            var method = JsRuntime.OwnData(receiver, name);
            if (JsRuntime.Callable(method)) return JsRuntime.ApplyMember(method, receiver, DynamicArguments(args, null, null));
        }
        return CallMember(receiver, owner, (int)RuntimeOp.DynamicInvokeMember, name, typeArguments, args, declared, callingContext, names);
    }

    [Jazor(Op.Import, RuntimeOp.DynamicInvokeConstructor)]
    public static object? DynamicInvokeConstructor(string typeTag, object? args, Array<string?>? declared, string? names = null)
    {
        var type = MetadataModule.Read(RuntimeModule.TypeHandle(typeTag)).DynamicClass;
        return CallMember(type, type, (int)RuntimeOp.DynamicInvokeConstructor, ".ctor", null, args, declared, names: names);
    }

    [Jazor(Op.Import, RuntimeOp.DynamicInvoke)]
    public static object? DynamicInvoke(object? target, object? args)
    {
        if (!JsRuntime.Callable(target)) throw BinderError("Expected a delegate.");
        return JsRuntime.ApplyMember(target, null, DynamicArguments(args, null, null));
    }

    [Jazor(Op.Import, RuntimeOp.DynamicIsEvent)]
    public static int DynamicIsEvent(object? target, string name) =>
        FindMember(MetadataModule.Read(target).Prototype, (int)RuntimeOp.DynamicIsEvent, name, null, null, null) == null ? 0 : 1;
}
