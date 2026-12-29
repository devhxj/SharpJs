using SharpJs.Bindings;
using SharpJs.Web;

namespace SharpJs.Runtime;

internal static partial class JsRuntime
{
    [ESInline("!!__arg1.$equals(__arg2)")]
    internal static extern bool InvokeEquals(object? receiver, object? other);

    [ESInline("Number(__arg1) >>> 0")]
    internal static extern object UnsignedNumber(object? value);

    [ESInline("(__arg1 & __arg2) === __arg2")]
    internal static extern bool ContainsBits(object? value, object? flag);

    [ESInline("__arg1.split('|')")]
    internal static extern Array<string> SplitTags(string map);

    [ESInline("__arg1.names")]
    internal static extern Array<string> EnumNames(object map);

    [ESInline("__arg1.values")]
    internal static extern Array<BigInt> EnumValues(object map);

    [ESInline("__arg1.format(__arg2, __arg1)")]
    internal static extern string FormatEnum(object map, object? value);

    [ESInline("__arg1 === 0 || __arg1 === 0n")]
    internal static extern bool IsZero(object? value);

    [ESInline("__arg1 === 1 || __arg1 === 1n")]
    internal static extern bool IsOne(object? value);

    [ESInline("__arg1 + __arg2")]
    internal static extern object? AddNumbers(object? value, object? delta);

    [ESInline("-__arg1")]
    internal static extern object? Negated(object? value);

    [ESInline("Number(__arg1) | 0")]
    internal static extern object? SignedNumber(object? value);

    [ESInline("Math.abs(__arg1)")]
    internal static extern object AbsoluteNumber(object? value);

    [ESInline("Math.fround(__arg1)")]
    internal static extern object RoundSingle(object? value);

    [ESInline("typeof __arg1.$layout === 'number' && Array.isArray(__arg1.$items)")]
    internal static extern bool IsTuple(object? value);
}

public static partial class RuntimeModule
{
    private static bool IsString(object? value) => JsRuntime.StrictEquals(JsRuntime.TypeOf(value), "string");

    /// <summary>接管新建的字段数组和编译器按闭合类型生成的 <see cref="TupleLayout"/>。</summary>
    /// <remarks>同一个结构体按 T 或 Nullable&lt;T&gt; 存储时需独立复制，按 object 存储时保留原箱。
    /// 复制掩码来自闭合字段类型，不能根据 JS 对象外形推断。</remarks>
    [Jazor(Op.Import, RuntimeOp.TupleCreate)]
    public static unsafe object TupleCreate(string tag, int layout, object? items)
    {
        var tuple = JsRuntime.NewObject();
        JsRuntime.Set(tuple, "$type", tag);
        JsRuntime.SetInt32(tuple, "$layout", layout);
        JsRuntime.Set(tuple, "$items", items);
        JsRuntime.Set(tuple, "$clone", JsRuntime.BindReceiver(JsRuntime.Function(&CopyTuple), tuple));
        return tuple;
    }

    private static object CopyTuple(object? tuple, object? storage)
    {
        var items = JsRuntime.Get(tuple, "$items");
        int mask = JsRuntime.GetInt32(tuple, "$layout");
        var copy = storage ?? TupleCreate(JsRuntime.GetText(tuple, "$type"), mask, JsRuntime.NewArray());
        var destination = JsRuntime.Get(copy, "$items");
        for (int i = 0; i < JsRuntime.Length(items); i++)
        {
            var item = JsRuntime.GetIndex(items, i);
            if ((mask & (1 << i)) != 0) item = Clone(item, JsRuntime.GetIndex(destination, i));
            JsRuntime.SetIndex(destination, i, item);
        }
        return copy;
    }

    /// <summary>分量比较、散列和格式化都按闭合类型操作。Nullable 位由编译器核实，类型标记只负责提供载荷名称。</summary>
    private static Array<string> TupleElementTypes(object? tuple)
    {
        var types = ClosedArguments(JsRuntime.GetText(tuple, "$type"));
        int optional = JsRuntime.GetInt32(tuple, "$layout") >> TupleLayout.NullableOffset;
        for (int i = 0; i < JsRuntime.Length(types); i++)
        {
            var tag = types[i];
            if ((optional & (1 << i)) != 0) tag = ClosedArguments(tag)[0];
            types[i] = CanonicalElement(tag);
        }
        return types;
    }

    /// <summary>Item?.成员调用对可空值使用局部副本。普通值字段的重写则接收原存储。</summary>
    private static object? TupleReceiver(object? tuple, int index)
    {
        var field = JsRuntime.GetIndex(JsRuntime.Get(tuple, "$items"), index);
        int layout = JsRuntime.GetInt32(tuple, "$layout");
        int snapshots = layout & (layout >> TupleLayout.NullableOffset);
        return (snapshots & (1 << index)) != 0 ? Clone(field) : field;
    }

    // WebIDL 的键值迭代器直接返回 JS 数组。读取、赋值与取址必须引用同一份元素存储。
    private static object? TupleItems(object? receiver)
    {
        var value = Deref(receiver);
        return JsRuntime.IsArray(value) ? value : JsRuntime.Get(value, "$items");
    }

    [Jazor(Op.Import, RuntimeOp.TupleGet)]
    public static object? TupleGet(object? receiver, int index) =>
        JsRuntime.GetIndex(TupleItems(receiver), index - 1);

    [Jazor(Op.Import, RuntimeOp.TupleAddress)]
    public static object? TupleAddress(object? receiver, int index, bool clone) =>
        ElementRef(TupleItems(receiver), index - 1, clone, false);

    [Jazor(Op.Import, RuntimeOp.TupleSet)]
    public static void TupleSet(object? receiver, int index, object? value, bool clone) =>
        StoreElement(TupleItems(receiver), index - 1, clone, value);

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
        if (IsFunction(a)) return DelegateEqual(a, b);
        // ValueType.Equals 逐个调用左字段的 Equals(object)，即使右字段是 null 或同一引用。
        // EqualityComparer<T> 自身的双侧空值检查由 ValueEquals 在进入此处前完成。
        if (JsRuntime.IsNullish(b) && JsRuntime.IsNullish(JsRuntime.Get(a, "$objectEquals"))) return false;
        // CIL 栈上的 bool 可为 0/1，写入字段或经过 JS 边界后则是 boolean。
        if (JsRuntime.Equal(tag, "System.Boolean")) return JsRuntime.Truthy(a) == JsRuntime.Truthy(b);
        if (JsRuntime.Equal(tag, "System.Decimal")) return CompareDecimal(a, b) == 0;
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
        if (IsKeyValuePair(a))
        {
            if (!IsKeyValuePair(b)) return false;
            var fields = PairTypes(tag);
            return FieldEquals(JsRuntime.Get(a, "$key"), JsRuntime.Get(b, "$key"), fields[0]) &&
                FieldEquals(JsRuntime.Get(a, "$value"), JsRuntime.Get(b, "$value"), fields[1]);
        }
        if (JsRuntime.IsTuple(a) && JsRuntime.IsTuple(b))
        {
            if (!JsRuntime.StrictEquals(JsRuntime.Get(a, "$type"), JsRuntime.Get(b, "$type"))) return false;
            var items = JsRuntime.Get(a, "$items");
            var other = JsRuntime.Get(b, "$items");
            var types = TupleElementTypes(a);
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
        if (JsRuntime.Equal(tag, "System.Decimal")) return DecimalToString(item);
        if (JsRuntime.IsNotNullish(JsRuntime.Get(item, "$objectString")))
            return JsRuntime.ObjectText(JsRuntime.InvokeMethod0(item, "$objectString"));
        if (IsBox(item) && JsRuntime.IsNullish(JsRuntime.Get(item, "$clone")))
            return ObjectString(item);
        if (IsKeyValuePair(item))
        {
            // 字段只读。调用可变结构体的 ToString 时不能让它改写键值对中的存储。
            var fields = PairTypes(tag);
            var key = ValueToString(ValueArgument(JsRuntime.Get(item, "$key")), fields[0]);
            var field = ValueToString(ValueArgument(JsRuntime.Get(item, "$value")), fields[1]);
            return JsRuntime.Concat2("[", JsRuntime.Concat2(key, JsRuntime.Concat2(", ", JsRuntime.Concat2(field, "]"))));
        }
        if (!JsRuntime.IsTuple(item)) return PrimitiveText(item, tag);
        return JsRuntime.Concat2("(", JsRuntime.Concat2(TupleContents(item), ")"));
    }

    private static string TupleContents(object? item)
    {
        var items = JsRuntime.Get(item, "$items");
        var types = TupleElementTypes(item);
        var result = "";
        for (int i = 0; i < JsRuntime.Length(items); i++)
        {
            if (i != 0) result = JsRuntime.Concat2(result, ", ");
            var part = TupleReceiver(item, i);
            result = JsRuntime.Concat2(result, i == 7 && JsRuntime.IsTuple(part)
                ? TupleContents(part) : ValueToString(part, types[i]));
        }
        return result;
    }

    [Jazor(Op.Import, RuntimeOp.NullableCompareTyped)]
    public static int NullableCompareTyped(object? left, object? right, string tag)
    {
        if (JsRuntime.IsNullish(left) || JsRuntime.IsNullish(right)) return NullableCompare(left, right);
        if (JsRuntime.Equal(tag, "System.Decimal")) return CompareDecimal(left, right);
        if (JsRuntime.Equal(tag, "System.UInt32")) return NullableCompare(JsRuntime.UnsignedNumber(left), JsRuntime.UnsignedNumber(right));
        if (IsUnsignedWide(tag)) return NullableCompare(UnsignedWide(left), UnsignedWide(right));
        return NullableCompare(left, right);
    }

    [Jazor(Op.Import, RuntimeOp.NullableEqualsTyped)]
    public static bool NullableEqualsTyped(object? left, object? right, string tag) => ValueEquals(left, right, tag);

    /// <summary>两个箱必须来自同一个枚举定义。JS 的按位操作本身无法区分同值枚举。</summary>
    [Jazor(Op.Import, "instance bool System.Enum::HasFlag(System.Enum)", DifferentialCase = "language:enums/EnumFlags.cs")]
    public static bool EnumHasFlag(object? receiver, object? flag)
    {
        EnsureNotNull(receiver);
        if (JsRuntime.IsNullish(flag)) throw new ArgumentNullException("flag");
        if (!IsBoxOf(flag, JsRuntime.GetText(receiver, "$type")))
            throw new ArgumentException("The flag must be of the same enum type.");
        var bits = ReadBox(receiver);
        var mask = ReadBox(flag);
        // JS 对 Number 的按位运算产生有符号 i4，UInt32 高位掩码也要用同一表示。
        if (JsRuntime.Equal(JsRuntime.TypeOf(mask), "number")) mask = JsRuntime.SignedNumber(mask);
        return JsRuntime.ContainsBits(bits, mask);
    }

    /// <summary>箱子只携带共享表的引用。格式化时读取当前值，保留 unbox 写回，不为每个箱子创建委托。</summary>
    [Jazor(Op.Import, RuntimeOp.BoxEnum)]
    public static object? BoxEnum(object? value, object map)
    {
        if (value is null) return null;
        var box = Box(JsRuntime.GetText(map, "type"), value, true);
        JsRuntime.Set(box, "$enum", map);
        return box;
    }

    /// <summary>名称和掩码由编译器按无符号位模式排序。精确名称优先，其次尝试分解 Flags，最后按原符号输出。</summary>
    [Jazor(Op.Import, RuntimeOp.EnumToString)]
    public static string EnumToString(object? value, object map)
    {
        int width = JsRuntime.GetInt32(map, "width");
        var names = JsRuntime.EnumNames(map);
        var values = JsRuntime.EnumValues(map);
        var original = BigInt.AsUintN(width, JsRuntime.ToBigInt(value));
        var bits = original;
        var result = "";
        for (int i = values.Length - 1; i >= 0; i--)
        {
            var mask = values[i];
            if (JsRuntime.StrictEquals(mask, original)) return names[i];
            if (JsRuntime.GetBoolean(map, "flags") && !JsRuntime.IsZero(mask) && JsRuntime.ContainsBits(bits, mask))
            {
                bits -= mask;
                var name = names[i];
                result = JsRuntime.StringLength(result) == 0 ? name : JsRuntime.Concat2(name, JsRuntime.Concat2(", ", result));
            }
        }
        if (JsRuntime.StringLength(result) != 0 && JsRuntime.IsZero(bits)) return result;
        return JsRuntime.ObjectText(JsRuntime.GetBoolean(map, "unsigned") ? original : BigInt.AsIntN(width, original));
    }

    private static bool IsUnsignedWide(string tag) => JsRuntime.Equal(tag, "System.UInt64") || JsRuntime.Equal(tag, "System.UIntPtr");

    private static bool IsSignedWide(string tag) => JsRuntime.Equal(tag, "System.Int64") || JsRuntime.Equal(tag, "System.IntPtr");

    private static BigInt UnsignedWide(object? value) => BigInt.AsUintN(64, JsRuntime.ToBigInt(value));

    [Jazor(Op.Import, RuntimeOp.GenericMathIdentity)]
    public static object? GenericMathIdentity(int kind, string tag)
    {
        if (IsSignedWide(tag) || IsUnsignedWide(tag)) return BigInt.From(kind);
        return JsRuntime.ToI32Object(kind);
    }

    [Jazor(Op.Import, RuntimeOp.GenericMathUnary)]
    public static object? GenericMathUnary(int op, string tag, object? value)
    {
        if (op == (int)NumericUnary.IsZero) return JsRuntime.LiftBool(JsRuntime.IsZero(value));
        if (op == (int)NumericUnary.IsOne) return JsRuntime.LiftBool(JsRuntime.IsOne(value));
        if (op == (int)NumericUnary.Plus) return value;
        if (op == (int)NumericUnary.Abs)
        {
            if (JsRuntime.Equal(tag, "System.UInt32") || IsUnsignedWide(tag)) return value;
            if (JsRuntime.Equal(tag, "System.Double") || JsRuntime.Equal(tag, "System.Single")) return JsRuntime.AbsoluteNumber(value);
            if (!JsRuntime.PrimitiveLess(value, JsRuntime.ToI32Object(0))) return value;
            if (IsSignedWide(tag) && BigInt.Equal(JsRuntime.ToBigInt(value), BigInt.Int64Min) ||
                JsRuntime.Equal(tag, "System.Int32") && JsRuntime.IntegerValue(value) == int.MinValue ||
                JsRuntime.Equal(tag, "System.Int16") && JsRuntime.IntegerValue(value) == short.MinValue ||
                JsRuntime.Equal(tag, "System.SByte") && JsRuntime.IntegerValue(value) == sbyte.MinValue)
                throw new OverflowException();
        }
        var one = GenericMathIdentity(1, tag);
        var result = op == (int)NumericUnary.Increment ? JsRuntime.AddNumbers(value, one) :
            op == (int)NumericUnary.Decrement ? JsRuntime.AddNumbers(value, JsRuntime.Negated(one)) : JsRuntime.Negated(value);
        if (IsSignedWide(tag) || IsUnsignedWide(tag)) return BigInt.AsIntN(64, JsRuntime.ToBigInt(result));
        if (JsRuntime.Equal(tag, "System.Single")) return JsRuntime.RoundSingle(result);
        if (JsRuntime.Equal(tag, "System.Double")) return result;
        if (JsRuntime.Equal(tag, "System.Byte")) return JsRuntime.ToI32Object((byte)JsRuntime.IntegerValue(result));
        if (JsRuntime.Equal(tag, "System.SByte")) return JsRuntime.ToI32Object((sbyte)JsRuntime.IntegerValue(result));
        if (JsRuntime.Equal(tag, "System.UInt16") || JsRuntime.Equal(tag, "System.Char")) return JsRuntime.ToI32Object((ushort)JsRuntime.IntegerValue(result));
        if (JsRuntime.Equal(tag, "System.Int16")) return JsRuntime.ToI32Object((short)JsRuntime.IntegerValue(result));
        return JsRuntime.SignedNumber(result);
    }

    [Jazor(Op.Import, RuntimeOp.GenericMathCompare)]
    public static bool GenericMathCompare(int op, string tag, object? left, object? right)
    {
        if (JsRuntime.Equal(tag, "System.UInt32"))
        {
            left = JsRuntime.UnsignedNumber(left);
            right = JsRuntime.UnsignedNumber(right);
        }
        else if (IsUnsignedWide(tag))
        {
            left = UnsignedWide(left);
            right = UnsignedWide(right);
        }
        var equal = JsRuntime.StrictEquals(left, right);
        if (op == (int)NumericComparison.Equal) return equal;
        if (op == (int)NumericComparison.NotEqual) return !equal;
        if (op == (int)NumericComparison.Less || op == (int)NumericComparison.LessOrEqual) return JsRuntime.PrimitiveLess(left, right) || op == (int)NumericComparison.LessOrEqual && equal;
        return JsRuntime.PrimitiveLess(right, left) || op == (int)NumericComparison.GreaterOrEqual && equal;
    }
}
