using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>与比较器共用值类型的散列规则，保留位宽和空值约定。</summary>
[SharpJs.Web.Chunk("bcl/HashCodeModule.js")]
internal static class HashCodeModule
{
    private const string HashCase = "language:bcl/ValueHashes.cs";

    // HashCode 的静态构造器只需一次非加密随机种子，后续混合算法继续执行 CoreLib 的 IL。
    [Jazor(Op.Inline, "uint32 System.HashCode::GenerateGlobalSeed()", "Math.random() * 4294967296 >>> 0",
        TargetAssembly = "System.Private.CoreLib", DifferentialCase = "ApplicationState.Hashing")]
    public static extern uint GlobalSeed();

    // 栈上的窄整数已经扩展。UInt32 在 JS 里可以是正的 Number，散列取同一位模式的有符号值。
    [Jazor(Op.Inline, "instance int32 System.SByte::GetHashCode()", "__arg1 | 0", DifferentialCase = HashCase)]
    [Jazor(Op.Inline, "instance int32 System.Byte::GetHashCode()", "__arg1 | 0", DifferentialCase = HashCase)]
    [Jazor(Op.Inline, "instance int32 System.Int16::GetHashCode()", "__arg1 | 0", DifferentialCase = HashCase)]
    [Jazor(Op.Inline, "instance int32 System.UInt16::GetHashCode()", "__arg1 | 0", DifferentialCase = HashCase)]
    [Jazor(Op.Inline, "instance int32 System.Int32::GetHashCode()", "__arg1 | 0", DifferentialCase = HashCase)]
    [Jazor(Op.Inline, "instance int32 System.UInt32::GetHashCode()", "__arg1 | 0", DifferentialCase = HashCase)]
    [Jazor(Op.Inline, "instance int32 System.Boolean::GetHashCode()", "__arg1 ? 1 : 0", DifferentialCase = HashCase)]
    private static void IntegerHash() { }

    [Jazor(Op.Import, "instance int32 System.Char::GetHashCode()", DifferentialCase = HashCase)]
    public static int CharacterHash(object? value)
    {
        int word = JsRuntime.IntegerValue(RuntimeModule.Deref(value));
        return word | (word << 16);
    }

    [Jazor(Op.Import, "instance int32 System.Int64::GetHashCode()", DifferentialCase = HashCase)]
    [Jazor(Op.Import, "instance int32 System.UInt64::GetHashCode()", DifferentialCase = HashCase)]
    [Jazor(Op.Import, "instance int32 System.IntPtr::GetHashCode()", DifferentialCase = HashCase)]
    [Jazor(Op.Import, "instance int32 System.UIntPtr::GetHashCode()", DifferentialCase = HashCase)]
    public static int WideHash(object? value)
    {
        var bits = JsRuntime.ToBigInt(RuntimeModule.Deref(value));
        return LowWord(bits ^ (bits >> BigInt.From(32)));
    }

    [Jazor(Op.Import, "instance int32 System.Double::GetHashCode()", DifferentialCase = HashCase)]
    public static int DoubleHash(object? value) => FloatingHash(JsRuntime.ToNumber(RuntimeModule.Deref(value)), false);

    [Jazor(Op.Import, "instance int32 System.Single::GetHashCode()", DifferentialCase = HashCase)]
    public static int SingleHash(object? value) => FloatingHash(JsRuntime.ToNumber(RuntimeModule.Deref(value)), true);

    // DataView 的读写使用相同字节序。中间没有用户代码或挂起点，可以复用这八个字节。
    private static DataView? _hashBits;

    /// <summary>按值的闭合表示计算散列。装箱、Nullable 和强类型比较器共用这一入口。</summary>
    /// <remarks>用户重写由分派或闭合载荷的桥转发。元组和字符串的散列只要求同一执行中相等的值一致。</remarks>
    [Jazor(Op.Import, RuntimeOp.ValueHash)]
    public static int ValueHash(object? value, string tag)
    {
        var item = RuntimeModule.Deref(value);
        if (JsRuntime.IsNullish(item)) return 0;
        if (CollectionModule.IsFunction(item)) return DelegateModule.FunctionHash(item!);
        if (MetadataModule.Method(item, "$hashCode") is { } hash)
            return JsRuntime.IntegerValue(JsRuntime.Apply0(hash, item));
        if (RuntimeModule.IsBox(item))
        {
            tag = MetadataModule.Read(item).TypeName;
            item = RuntimeModule.ReadBox(item);
        }
        // Boolean 在 JS 边界也可能是 true/false。CIL 的 i4 散列必须始终返回数字。
        if (JsRuntime.Equal(tag, "System.Boolean")) return JsRuntime.IntegerValue(item);
        if (JsRuntime.Equal(tag, "System.Guid")) return GuidHash(JsRuntime.ObjectText(item));
        if (JsRuntime.Equal(tag, DecimalLayout.TypeName)) return DecimalHash(item);
        var kind = JsRuntime.TypeOf(item);
        if (NumericModule.IntegerWidth(tag) == 64 || JsRuntime.Equal(kind, "bigint")) return WideHash(item);
        if (JsRuntime.Equal(kind, "number"))
        {
            var number = JsRuntime.ToNumber(item);
            if (JsRuntime.Equal(tag, "System.Double")) return FloatingHash(number, false);
            if (JsRuntime.Equal(tag, "System.Single")) return FloatingHash(number, true);
            if (JsRuntime.Equal(tag, "System.Char")) return CharacterHash(item);
            return JsRuntime.ToInt32(number);
        }
        if (JsRuntime.Equal(kind, "string")) return TextHash(JsRuntime.ObjectText(item));
        if (CollectionModule.IsKeyValuePair(item))
        {
            // 第一个值字段或非空引用决定散列。空 Nullable<T> 仍是值字段，不能继续调用 V。
            var fields = RuntimeModule.ClosedArguments(tag);
            var key = JsRuntime.Get(item, CarrierKeys.Key);
            return JsRuntime.IsNotNullish(key) || RuntimeModule.OptionalField(fields[0]) ? ValueHash(RuntimeModule.ValueArgument(key), RuntimeModule.FieldType(fields[0])) :
                ValueHash(RuntimeModule.ValueArgument(JsRuntime.Get(item, CarrierKeys.Value)), RuntimeModule.FieldType(fields[1]));
        }
        if (MetadataModule.Read(item).Tuple) return TupleHash(item);
        // 空结构体没有可读字段。调用 ToString 既有副作用，也不能保证等值同散列。
        if (JsRuntime.IsNotNullish(MetadataModule.Read(item).Copy)) return TextHash(MetadataModule.Read(item).TypeName);
        return RuntimeModule.IdentityHash(item!);
    }

    // 与 ValueTuple 一样先求 Rest，再从左到右求剩余分量。用户重写可以修改字段、计数或抛异常。
    private static int TupleHash(object? tuple)
    {
        var items = JsRuntime.Get(tuple, "$items");
        var types = ValueTupleModule.TupleElementTypes(tuple);
        int start = JsRuntime.GetInt32(tuple, "$layout") >> TupleLayout.HashStartOffset;
        int count = JsRuntime.Length(items);
        int result = 0;
        if (count == TupleLayout.Width)
        {
            var rest = JsRuntime.GetIndex(items, --count);
            if (MetadataModule.Read(rest).Tuple) result = TupleHash(rest);
        }
        for (int i = start; i < count; i++)
            result = result * 31 + ValueHash(ValueTupleModule.TupleReceiver(tuple, i), types[i]);
        return result;
    }

    internal static int TextHash(string text)
    {
        var hash = 0;
        for (int i = 0; i < JsRuntime.StringLength(text); i++) hash = hash * 31 + JsRuntime.CharCodeAt(text, i);
        return hash;
    }

    private static int LowWord(BigInt value) => JsRuntime.IntegerValue(BigInt.AsIntN(32, value));

    // Equals 将正负零视为相等，所有 NaN 也共用同一散列，不能保留符号或有效载荷。
    private static int FloatingHash(double number, bool single)
    {
        if (number == 0) return 0;
        if (Number.IsNaN(number)) return single ? 0x7f800000 : 0x7ff00000;
        var view = _hashBits ??= new DataView(new ArrayBuffer(8), 0, 8);
        if (single)
        {
            view.SetFloat32(0, (float)number);
            return view.GetInt32(0);
        }
        view.SetFloat64(0, number);
        return view.GetInt32(0) ^ view.GetInt32(4);
    }

    // GuidModule 提供 D 格式。前三段是独立整数，后八个字节按内存顺序组成两个小端字。
    internal static int GuidHash(string text)
    {
        int hash = GuidWord(text, 0, 8) ^ GuidWord(text, 9, 4) ^ (GuidWord(text, 14, 4) << 16);
        for (int i = 0; i < 8; i++)
            hash ^= GuidWord(text, (i < 2 ? 19 : 20) + i * 2, 2) << ((i & 3) * 8);
        return hash;
    }

    private static int GuidWord(string text, int start, int length) =>
        JsRuntime.ToInt32(Number.ParseInt(JsRuntime.SliceText(text, start, length), 16));

    // 先移除十进制尾零，让不同标度的相等值（例如 1m 和 1.00m）得到相同的四个 32 位字。
    internal static int DecimalHash(object? value)
    {
        var coefficient = DecimalModule.Coefficient(value);
        if (BigInt.Equal(coefficient, BigInt.Zero)) return 0;
        int scale = DecimalModule.Scale(value);
        bool negative = coefficient < BigInt.Zero;
        if (negative) coefficient = -coefficient;
        var ten = BigInt.From(10);
        while (scale > 0 && BigInt.Equal(coefficient % ten, BigInt.Zero))
        {
            coefficient /= ten;
            scale--;
        }
        int flags = (scale << 16) | (negative ? int.MinValue : 0);
        return flags ^ LowWord(coefficient ^ (coefficient >> BigInt.From(32)) ^ (coefficient >> BigInt.From(64)));
    }
}
