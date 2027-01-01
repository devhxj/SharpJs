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
        if (MetadataModule.Method(value, "$objectEquals") is { } equals)
            return JsRuntime.Truthy(JsRuntime.Apply1(equals, value, other));
        return IsBoxOf(other, tag) && FieldEquals(value, ReadBox(other), tag);
    }

    [Jazor(Op.Import, RuntimeOp.ValueEquals)]
    public static bool ValueEquals(object? left, object? right, string tag)
    {
        var a = Deref(left);
        var b = Deref(right);
        if (JsRuntime.IsNullish(a) || JsRuntime.IsNullish(b)) return JsRuntime.StrictEquals(a, b);
        // 装箱后由引用声明选择对象槽。未装箱的可变字段则先复制，不能让比较器改写容器。
        if (!IsBox(a) && MetadataModule.Method(a, "$equals") is { } equals)
            return JsRuntime.StrictEquals(MetadataModule.Read(a).TypeName, MetadataModule.Read(b).TypeName) &&
                JsRuntime.Truthy(JsRuntime.Apply1(equals, Clone(a), Clone(b)));
        if (JsRuntime.Equal(JsRuntime.TypeOf(a), "object") && JsRuntime.IsNullish(MetadataModule.Read(a).Copy))
        {
            var slot = JsRuntime.Concat2("$equals:", tag);
            if (MetadataModule.Method(a, slot) is { } compare)
                return JsRuntime.Truthy(JsRuntime.Apply1(compare, a, b));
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
        var equals = MetadataModule.Method(a, "$objectEquals");
        if (JsRuntime.IsNullish(b) && JsRuntime.IsNullish(equals)) return false;
        // CIL 栈上的 bool 可为 0/1，写入字段或经过 JS 边界后则是 boolean。
        if (JsRuntime.Equal(tag, "System.Boolean")) return JsRuntime.Truthy(a) == JsRuntime.Truthy(b);
        if (JsRuntime.Equal(tag, DecimalLayout.TypeName)) return DecimalModule.CompareDecimal(a, b) == 0;
        if (IsBox(a) && JsRuntime.IsNullish(MetadataModule.Read(a).Copy))
        {
            var type = MetadataModule.Read(a).TypeName;
            return IsBoxOf(b, type) && FieldEquals(ReadBox(a), ReadBox(b), type);
        }
        if (JsRuntime.IsNotNullish(equals))
        {
            // ValueType.Equals 通过字段的箱调用重写。只有已经装箱的字段可以保留接收者身份。
            if (JsRuntime.IsNotNullish(MetadataModule.Read(a).Copy) && !IsBox(a))
                a = Box(MetadataModule.Read(a).TypeName, a, true);
            var argument = JsRuntime.IsNotNullish(b) && JsRuntime.IsNotNullish(MetadataModule.Read(b).Copy) &&
                !IsBox(b) ? Box(MetadataModule.Read(b).TypeName, b, true) : b;
            return JsRuntime.Truthy(JsRuntime.Apply1(equals, a, argument));
        }
        // 同一箱的实例 Equals 仍可执行字段回调。只有静态 Object.Equals 才能先按身份短路。
        if (MetadataModule.Method(a, "$fieldsEqual") is { } fieldsEqual)
            return JsRuntime.StrictEquals(MetadataModule.Read(a).TypeName, MetadataModule.Read(b).TypeName) &&
                JsRuntime.Truthy(JsRuntime.Apply1(fieldsEqual, a, b));
        if (CollectionModule.IsKeyValuePair(a))
        {
            if (!CollectionModule.IsKeyValuePair(b)) return false;
            var fields = PairTypes(tag);
            return FieldEquals(JsRuntime.Get(a, CarrierKeys.Key), JsRuntime.Get(b, CarrierKeys.Key), fields[0]) &&
                FieldEquals(JsRuntime.Get(a, CarrierKeys.Value), JsRuntime.Get(b, CarrierKeys.Value), fields[1]);
        }
        if (MetadataModule.Read(a).Tuple && MetadataModule.Read(b).Tuple)
        {
            if (!JsRuntime.StrictEquals(MetadataModule.Read(a).TypeName, MetadataModule.Read(b).TypeName)) return false;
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
        if (JsRuntime.Equal(tag, DecimalLayout.TypeName)) return DecimalModule.DecimalToString(item);
        if (MetadataModule.Method(item, "$objectString") is { } format)
            return JsRuntime.ObjectText(JsRuntime.Apply0(format, item));
        if (IsBox(item) && JsRuntime.IsNullish(MetadataModule.Read(item).Copy))
            return ObjectString(item);
        if (CollectionModule.IsKeyValuePair(item))
        {
            // 字段只读。调用可变结构体的 ToString 时不能让它改写键值对中的存储。
            var fields = PairTypes(tag);
            var key = ValueToString(ValueArgument(JsRuntime.Get(item, CarrierKeys.Key)), fields[0]);
            var field = ValueToString(ValueArgument(JsRuntime.Get(item, CarrierKeys.Value)), fields[1]);
            return JsRuntime.Concat2("[", JsRuntime.Concat2(key, JsRuntime.Concat2(", ", JsRuntime.Concat2(field, "]"))));
        }
        if (!MetadataModule.Read(item).Tuple) return PrimitiveText(item, tag);
        return JsRuntime.Concat2("(", JsRuntime.Concat2(ValueTupleModule.TupleContents(item), ")"));
    }
}
