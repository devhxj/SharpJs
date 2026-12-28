using SharpJs.Bindings;
using SharpJs.Web;

namespace SharpJs.Runtime;

internal static partial class JsRuntime
{
    [ESInline("!!__arg1.$equals(__arg2)")]
    internal static extern bool InvokeEquals(object? receiver, object? other);

    [ESInline("__arg1 != null && Object.hasOwn(__arg1, 'value') && __arg1.$type != null && !__arg1.$types ? __arg1.value : __arg1")]
    internal static extern object? Payload(object? value);

    [ESInline("Number(__arg1) >>> 0")]
    internal static extern object UnsignedNumber(object? value);

    [ESInline("(__arg1 & __arg2) === __arg2")]
    internal static extern bool ContainsBits(object? value, object? flag);

    [ESInline("__arg1.split('|')")]
    internal static extern Array<string> EnumEntries(string map);

    [ESInline("__arg1.indexOf('=')")]
    internal static extern int EntrySeparator(string entry);

    [ESInline("BigInt(__arg1)")]
    internal static extern BigInt EnumBits(object? value);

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

    [ESInline("__arg1.$items !== undefined")]
    internal static extern bool IsTuple(object? value);
}

public static partial class RuntimeModule
{
    private static bool IsString(object? value) => JsRuntime.StrictEquals(JsRuntime.TypeOf(value), "string");

    [Jazor(Op.Import, RuntimeOp.TupleCreate)]
    public static object TupleCreate(string tag, int count, object? a, object? b, object? c, object? d,
        object? e, object? f, object? g, object? rest)
    {
        var tuple = JsRuntime.NewObject();
        var items = JsRuntime.NewArray();
        JsRuntime.Set(tuple, "$type", tag);
        JsRuntime.Set(tuple, "$items", items);
        if (count >= 1) JsRuntime.SetIndex(items, 0, a);
        if (count >= 2) JsRuntime.SetIndex(items, 1, b);
        if (count >= 3) JsRuntime.SetIndex(items, 2, c);
        if (count >= 4) JsRuntime.SetIndex(items, 3, d);
        if (count >= 5) JsRuntime.SetIndex(items, 4, e);
        if (count >= 6) JsRuntime.SetIndex(items, 5, f);
        if (count >= 7) JsRuntime.SetIndex(items, 6, g);
        if (count == 8) JsRuntime.SetIndex(items, 7, rest);
        JsRuntime.Set(tuple, "$clone", JsRuntime.BindReceiver(new Func<object?, object?>(CopyTuple), tuple));
        return tuple;
    }

    private static object CopyTuple(object? tuple)
    {
        var items = JsRuntime.Get(tuple, "$items");
        var copy = TupleCreate(JsRuntime.GetText(tuple, "$type"), 0, null, null, null, null, null, null, null, null);
        var destination = JsRuntime.Get(copy, "$items");
        for (int i = 0; i < JsRuntime.Length(items); i++)
        {
            var item = JsRuntime.GetIndex(items, i);
            // Reference arrays retain identity. Inline arrays are value types.
            var referenceArray = JsRuntime.IsArray(item) && !JsRuntime.GetBoolean(item, "$inlineArray");
            JsRuntime.SetIndex(destination, i, referenceArray ? item : Clone(item));
        }
        return copy;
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
        JsRuntime.SetIndex(TupleItems(receiver), index - 1, clone ? Clone(value) : value);

    [Jazor(Op.Import, RuntimeOp.ValueEquals)]
    public static bool ValueEquals(object? left, object? right, string tag)
    {
        var a = Deref(left);
        var b = Deref(right);
        if (JsRuntime.StrictEquals(a, b)) return true;
        if (JsRuntime.IsNullish(a) || JsRuntime.IsNullish(b)) return false;
        if (JsRuntime.Equal(tag, "System.Decimal")) return CompareDecimal(a, b) == 0;
        if (JsRuntime.IsNotNullish(JsRuntime.Get(a, "$equals")))
            return JsRuntime.StrictEquals(JsRuntime.Get(a, "$type"), JsRuntime.Get(b, "$type")) &&
                JsRuntime.InvokeEquals(a, JsRuntime.IsNotNullish(JsRuntime.Get(b, "$clone")) ? Clone(b) : b);
        var payload = JsRuntime.Payload(a);
        if (!JsRuntime.StrictEquals(payload, a) && JsRuntime.IsNotNullish(JsRuntime.Get(a, "$type")))
            return JsRuntime.StrictEquals(JsRuntime.Get(a, "$type"), JsRuntime.Get(b, "$type")) &&
                ValueEquals(payload, JsRuntime.Payload(b), JsRuntime.GetText(a, "$type"));
        if (JsRuntime.IsNotNullish(JsRuntime.Get(a, "$invList")) && JsRuntime.IsNotNullish(JsRuntime.Get(b, "$invList")))
            return DelegateEqual(a, b);
        if (JsRuntime.IsTuple(a) && JsRuntime.IsTuple(b))
        {
            if (!JsRuntime.StrictEquals(JsRuntime.Get(a, "$type"), JsRuntime.Get(b, "$type"))) return false;
            var items = JsRuntime.Get(a, "$items");
            var other = JsRuntime.Get(b, "$items");
            var types = ClosedArguments(JsRuntime.GetText(a, "$type"));
            for (int i = 0; i < JsRuntime.Length(items); i++)
                if (!ValueEquals(JsRuntime.GetIndex(items, i), JsRuntime.GetIndex(other, i), types[i])) return false;
            return true;
        }
        return !JsRuntime.StrictEquals(a, a) && !JsRuntime.StrictEquals(b, b);
    }

    [Jazor(Op.Import, RuntimeOp.ValueHash)]
    public static int ValueHash(object? value, string tag)
    {
        var item = Deref(value);
        if (JsRuntime.IsNullish(item)) return 0;
        if (JsRuntime.Equal(JsRuntime.TypeOf(item), "number")) return JsRuntime.ToInt32(JsRuntime.ToNumber(item));
        var text = ValueToString(item, tag);
        var hash = 0;
        for (int i = 0; i < JsRuntime.StringLength(text); i++) hash = hash * 31 + JsRuntime.CharCodeAt(text, i);
        return hash;
    }

    [Jazor(Op.Import, RuntimeOp.ValueToString)]
    public static string ValueToString(object? value, string tag)
    {
        var item = Deref(value);
        if (JsRuntime.IsNullish(item)) return "";
        if (JsRuntime.Equal(tag, "bool") || JsRuntime.Equal(tag, "System.Boolean")) return JsRuntime.Truthy(item) ? "True" : "False";
        if (JsRuntime.Equal(tag, "char") || JsRuntime.Equal(tag, "System.Char")) return CharacterString(item);
        if (JsRuntime.Equal(tag, "uint32") || JsRuntime.Equal(tag, "System.UInt32")) return JsRuntime.ObjectText(JsRuntime.UnsignedNumber(item));
        if (JsRuntime.Equal(tag, "uint64") || JsRuntime.Equal(tag, "System.UInt64")) return JsRuntime.ObjectText(UnsignedWide(item));
        if (JsRuntime.Equal(tag, "System.Decimal")) return DecimalToString(item);
        if (!JsRuntime.IsTuple(item)) return JsRuntime.ObjectText(item);
        return JsRuntime.Concat2("(", JsRuntime.Concat2(TupleContents(item), ")"));
    }

    private static string TupleContents(object? item)
    {
        var items = JsRuntime.Get(item, "$items");
        var types = ClosedArguments(JsRuntime.GetText(item, "$type"));
        var result = "";
        for (int i = 0; i < JsRuntime.Length(items); i++)
        {
            if (i != 0) result = JsRuntime.Concat2(result, ", ");
            var part = JsRuntime.GetIndex(items, i);
            result = JsRuntime.Concat2(result, i == 7 && JsRuntime.IsTuple(part)
                ? TupleContents(part) : ValueToString(part, types[i]));
        }
        return result;
    }

    [Jazor(Op.Import, RuntimeOp.EqualityComparerDefault)]
    public static object EqualityComparerDefault(string tag) => TypeHandle(tag);

    [Jazor(Op.Import, RuntimeOp.EqualityComparerEquals)]
    public static bool EqualityComparerEquals(object? comparer, object? left, object? right, string tag) =>
        ValueEquals(left, right, tag);

    [Jazor(Op.Import, RuntimeOp.EqualityComparerHash)]
    public static int EqualityComparerHash(object? comparer, object? value, string tag) => ValueHash(value, tag);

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

    [Jazor(Op.Import, RuntimeOp.EnumHasFlag)]
    public static bool EnumHasFlag(object? receiver, object? flag) =>
        JsRuntime.ContainsBits(JsRuntime.Payload(Deref(receiver)), JsRuntime.Payload(Deref(flag)));

    [Jazor(Op.Import, RuntimeOp.EnumToString)]
    public static string EnumToString(object? value, string tag, string map)
    {
        var number = JsRuntime.Payload(Deref(value));
        var entries = JsRuntime.EnumEntries(map);
        int width = JsRuntime.IntegerValue(entries[1]);
        var original = BigInt.AsUintN(width, JsRuntime.EnumBits(number));
        var bits = original;
        var result = "";
        for (int i = entries.Length - 1; i >= 3; i--)
        {
            var entry = entries[i];
            int separator = JsRuntime.EntrySeparator(entry);
            var name = JsRuntime.SliceText(entry, 0, separator);
            var mask = JsRuntime.EnumBits(JsRuntime.SliceText(entry, separator + 1, JsRuntime.StringLength(entry) - separator - 1));
            if (BigInt.Equal(mask, original)) return name;
            if (JsRuntime.Equal(entries[0], "flags=1") && !JsRuntime.IsZero(mask) && JsRuntime.ContainsBits(bits, mask))
            {
                bits -= mask;
                result = JsRuntime.StringLength(result) == 0 ? name : JsRuntime.Concat2(name, JsRuntime.Concat2(", ", result));
            }
        }
        if (JsRuntime.StringLength(result) != 0 && JsRuntime.IsZero(bits)) return result;
        return JsRuntime.ObjectText(JsRuntime.Equal(entries[2], "u") ? original : BigInt.AsIntN(width, original));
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
