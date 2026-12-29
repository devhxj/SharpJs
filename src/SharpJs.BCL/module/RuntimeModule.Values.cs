using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

internal static partial class RuntimeModule
{
    internal static bool IsString(object? value) => JsRuntime.StrictEquals(JsRuntime.TypeOf(value), "string");

    /// <summary>未装箱的值与 object 比较。Nullable 无值时只等于 null，有值时使用底层类型的箱。</summary>
    [Jazor(Op.Import, RuntimeOp.ValueEqualsObject)]
    public static bool ValueEqualsObject(object? receiver, object? other, string tag)
    {
        var value = Deref(receiver);
        if (JsRuntime.IsNullish(value)) return JsRuntime.IsNullish(other);
        // Nullable<T>.Equals(object) 向 T 的重写传递原实参，包括 null 和其他类型。
        if (JsRuntime.IsNotNullish(JsRuntime.Get(value, "$objectEquals")))
            return JsRuntime.Truthy(JsRuntime.InvokeMethod1(value, "$objectEquals", other));
        return IsBoxOf(other, tag) && FieldEquals(value, ReadBox(other), tag);
    }

    [Jazor(Op.Import, RuntimeOp.ValueEquals)]
    public static bool ValueEquals(object? left, object? right, string tag)
    {
        var a = Deref(left);
        var b = Deref(right);
        if (JsRuntime.IsNullish(a) || JsRuntime.IsNullish(b)) return JsRuntime.StrictEquals(a, b);
        // 装箱后由引用声明选择对象槽。未装箱的可变字段则先复制，不能让比较器改写容器。
        if (JsRuntime.IsNotNullish(JsRuntime.Get(a, "$equals")) && !IsBox(a))
            return JsRuntime.StrictEquals(JsRuntime.Get(a, "$type"), JsRuntime.Get(b, "$type")) &&
                JsRuntime.InvokeEquals(Clone(a), Clone(b));
        if (JsRuntime.Equal(JsRuntime.TypeOf(a), "object") && JsRuntime.IsNullish(JsRuntime.Get(a, "$clone")))
        {
            var slot = JsRuntime.Concat2("$equals:", tag);
            if (JsRuntime.IsNotNullish(JsRuntime.Get(a, slot)))
                return JsRuntime.Truthy(JsRuntime.InvokeMethod1(a, slot, b));
        }
        return FieldEquals(a, b, tag);
    }

    /// <summary>ValueType.Equals 比较字段时使用对象重写。IEquatable&lt;T&gt; 只在强类型比较器中参与选择。</summary>
    [Jazor(Op.Import, RuntimeOp.FieldEquals)]
    public static bool FieldEquals(object? a, object? b, string tag)
    {
        if (JsRuntime.IsNullish(a)) return JsRuntime.IsNullish(b);
        if (CollectionModule.IsFunction(a)) return DelegateModule.DelegateEqual(a, b);
        // ValueType.Equals 逐个调用左字段的 Equals(object)，即使右字段是 null 或同一引用。
        // EqualityComparer<T> 自身的双侧空值检查由 ValueEquals 在进入此处前完成。
        if (JsRuntime.IsNullish(b) && JsRuntime.IsNullish(JsRuntime.Get(a, "$objectEquals"))) return false;
        // CIL 栈上的 bool 可为 0/1，写入字段或经过 JS 边界后则是 boolean。
        if (JsRuntime.Equal(tag, "System.Boolean")) return JsRuntime.Truthy(a) == JsRuntime.Truthy(b);
        if (JsRuntime.Equal(tag, "System.Decimal")) return DecimalModule.CompareDecimal(a, b) == 0;
        if (IsBox(a) && JsRuntime.IsNullish(JsRuntime.Get(a, "$clone")))
        {
            var type = JsRuntime.GetText(a, "$type");
            return IsBoxOf(b, type) && FieldEquals(ReadBox(a), ReadBox(b), type);
        }
        if (JsRuntime.IsNotNullish(JsRuntime.Get(a, "$objectEquals")))
        {
            // ValueType.Equals 通过字段的箱调用重写。只有已经装箱的字段可以保留接收者身份。
            if (JsRuntime.IsNotNullish(JsRuntime.Get(a, "$clone")) && !IsBox(a))
                a = Box(JsRuntime.GetText(a, "$type"), a, true);
            var argument = JsRuntime.IsNotNullish(b) && JsRuntime.IsNotNullish(JsRuntime.Get(b, "$clone")) &&
                !IsBox(b) ? Box(JsRuntime.GetText(b, "$type"), b, true) : b;
            return JsRuntime.Truthy(JsRuntime.InvokeMethod1(a, "$objectEquals", argument));
        }
        // 同一箱的实例 Equals 仍可执行字段回调。只有静态 Object.Equals 才能先按身份短路。
        if (JsRuntime.IsNotNullish(JsRuntime.Get(a, "$fieldsEqual")))
            return JsRuntime.StrictEquals(JsRuntime.Get(a, "$type"), JsRuntime.Get(b, "$type")) &&
                JsRuntime.Truthy(JsRuntime.InvokeMethod1(a, "$fieldsEqual", b));
        if (CollectionModule.IsKeyValuePair(a))
        {
            if (!CollectionModule.IsKeyValuePair(b)) return false;
            var fields = PairTypes(tag);
            return FieldEquals(JsRuntime.Get(a, "$key"), JsRuntime.Get(b, "$key"), fields[0]) &&
                FieldEquals(JsRuntime.Get(a, "$value"), JsRuntime.Get(b, "$value"), fields[1]);
        }
        if (JsRuntime.IsTuple(a) && JsRuntime.IsTuple(b))
        {
            if (!JsRuntime.StrictEquals(JsRuntime.Get(a, "$type"), JsRuntime.Get(b, "$type"))) return false;
            var items = JsRuntime.Get(a, "$items");
            var other = JsRuntime.Get(b, "$items");
            var types = ValueTupleModule.TupleElementTypes(a);
            for (int i = 0; i < JsRuntime.Length(items); i++)
                if (!ValueEquals(JsRuntime.GetIndex(items, i), JsRuntime.GetIndex(other, i), types[i])) return false;
            return true;
        }
        return JsRuntime.StrictEquals(a, b) || !JsRuntime.StrictEquals(a, a) && !JsRuntime.StrictEquals(b, b);
    }

    [Jazor(Op.Import, RuntimeOp.ValueToString)]
    public static string ValueToString(object? value, string tag)
    {
        var item = Deref(value);
        if (JsRuntime.IsNullish(item)) return "";
        if (JsRuntime.Equal(tag, "System.Decimal")) return DecimalModule.DecimalToString(item);
        if (JsRuntime.IsNotNullish(JsRuntime.Get(item, "$objectString")))
            return JsRuntime.ObjectText(JsRuntime.InvokeMethod0(item, "$objectString"));
        if (IsBox(item) && JsRuntime.IsNullish(JsRuntime.Get(item, "$clone")))
            return ObjectString(item);
        if (CollectionModule.IsKeyValuePair(item))
        {
            // 字段只读。调用可变结构体的 ToString 时不能让它改写键值对中的存储。
            var fields = PairTypes(tag);
            var key = ValueToString(ValueArgument(JsRuntime.Get(item, "$key")), fields[0]);
            var field = ValueToString(ValueArgument(JsRuntime.Get(item, "$value")), fields[1]);
            return JsRuntime.Concat2("[", JsRuntime.Concat2(key, JsRuntime.Concat2(", ", JsRuntime.Concat2(field, "]"))));
        }
        if (!JsRuntime.IsTuple(item)) return PrimitiveText(item, tag);
        return JsRuntime.Concat2("(", JsRuntime.Concat2(ValueTupleModule.TupleContents(item), ")"));
    }
}
