using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

// 句柄的不可变标记由 ldtoken 创建。传递句柄时按值使用该标记，无需按托管结构体复制字段。
[Jazor(Op.Allowed, "System.RuntimeTypeHandle")]
[Jazor(Op.Allowed, "System.RuntimeMethodHandle")]
[Jazor(Op.Allowed, "System.RuntimeFieldHandle")]
internal static partial class RuntimeModule
{
    /// <summary>JS 原始字符串在类型检查、装箱和闭合比较器中共用的 CLR 标识。</summary>
    internal const string StringTypeName = "System.String";

    internal static string BoxType(object? box) => IsString(box) ? JsRuntime.ObjectText(box) : JsRuntime.GetText(box, "type");

    [Jazor(Op.Import, RuntimeOp.CreateObject)]
    public static object CreateObject()
    {
        var value = JsRuntime.NewObject();
        MetadataModule.Define(value).TypeName = "System.Object";
        return value;
    }

    private static string TypeNameOf(object? value)
    {
        var target = Deref(value);
        if (JsRuntime.IsNullish(target)) throw new NullReferenceException();
        if (JsRuntime.Equal(JsRuntime.TypeOf(target), "string")) return StringTypeName;
        var tag = MetadataModule.Read(target).TypeName;
        if (JsRuntime.IsNotNullish(tag)) return tag;
        return "System.Object";
    }

    /// <summary>用户的 Equals(object) 重写由虚槽调用。基类实现比较引用，装箱基元保留类型和值。</summary>
    /// <remarks>不能把任意 IEquatable&lt;T&gt; 当作 Equals(object) 重写，尤其是显式调用 base.Equals 时。</remarks>
    [Jazor(Op.Import, RuntimeOp.ObjectEquals, "instance bool System.Object::Equals(object)", DifferentialCase = "language:objects-members/RecordObject.cs")]
    public static bool ObjectEquals(object? receiver, object? other)
    {
        if (JsRuntime.IsNullish(receiver)) throw new NullReferenceException();
        if (CollectionModule.IsFunction(receiver)) return DelegateModule.DelegateEqual(receiver, other);
        return IsBox(receiver)
            ? IsBox(other) && FieldEquals(receiver, other, "")
            : JsRuntime.StrictEquals(receiver, other);
    }

    private static WeakMap<object, int>? _identityHashes;

    private static int _lastHash;

    /// <summary>虚槽优先选择用户重写。基类为引用分配稳定散列码，装箱基元按值散列。</summary>
    /// <remarks>WeakMap 不持有强引用，也不会给冻结的对象写入额外属性。散列值只在当前运行期间有效。</remarks>
    [Jazor(Op.Import, RuntimeOp.ObjectHash, "instance int32 System.Object::GetHashCode()", DifferentialCase = "language:objects-members/RecordObject.cs")]
    public static int ObjectHash(object? receiver)
    {
        if (JsRuntime.IsNullish(receiver)) throw new NullReferenceException();
        if (IsBox(receiver))
            return HashCodeModule.ValueHash(ReadBox(receiver), MetadataModule.Read(receiver).TypeName);
        return JsRuntime.Equal(JsRuntime.TypeOf(receiver), "object") ? IdentityHash(receiver!) : HashCodeModule.ValueHash(receiver, "");
    }

    /// <summary>跳过虚槽。引用和装箱值使用对象身份，JS 原始字符串只能以内容为键。</summary>
    [Jazor(Op.Import, "int32 System.Runtime.CompilerServices.RuntimeHelpers::GetHashCode(object)",
        DifferentialCase = "ApplicationState.Identity")]
    public static int RuntimeHash(object? value) =>
        MetadataModule.HasIdentity(value) ? IdentityHash(value!) : HashCodeModule.ValueHash(value, "");

    internal static int IdentityHash(object receiver)
    {
        var hashes = _identityHashes ??= new WeakMap<object, int>();
        if (JsRuntime.HasKey(hashes, receiver)) return JsRuntime.GetIdentity(hashes, receiver);
        var hash = unchecked(++_lastHash);
        JsRuntime.SetIdentity(hashes, receiver, hash);
        return hash;
    }

    [Jazor(Op.Compile, RuntimeOp.ObjectString, "instance string System.Object::ToString()", RawStack = true, DifferentialCase = "language:objects-members/ObjectToString.cs")]
    public static string ObjectString(object? receiver)
    {
        var value = Deref(receiver);
        if (JsRuntime.IsNullish(value)) throw new NullReferenceException();
        if (JsRuntime.Equal(JsRuntime.TypeOf(value), "string")) return JsRuntime.ObjectText(value);
        // 与泛型格式化共享 Object 根槽。new ToString() 和同名字段均不能接管该回调。
        if (MetadataModule.Method(value, "$objectString") is { } format)
            return JsRuntime.ObjectText(JsRuntime.Apply0(format, value));
        // 普通对象可以有名为 value 的属性。只有装箱基元才按载荷和 CLR 类型格式化。
        if (IsBox(value))
        {
            if (MetadataModule.Read(value).Tuple) return ValueToString(value, MetadataModule.Read(value).TypeName);
            if (JsRuntime.IsNotNullish(MetadataModule.Read(value).Copy)) return MetadataModule.Read(value).DisplayName ?? TypeNameOf(value);
            var item = JsRuntime.Get(value, "value");
            if (CollectionModule.IsKeyValuePair(item)) return ValueToString(item, TypeNameOf(value));
            var map = MetadataModule.Read(value).EnumMap;
            return map is null ? PrimitiveText(item, TypeNameOf(value)) : JsRuntime.FormatEnum(map, item);
        }
        return MetadataModule.Read(value).DisplayName ?? TypeNameOf(value);
    }

    [Jazor(Op.Import, RuntimeOp.PrimitiveString)]
    public static string PrimitiveString(object? value, string type) => PrimitiveText(value, type);

    /// <summary>装箱、受约束调用和元组元素共用同一套符号解释。传入的值已经解引用。</summary>
    private static string PrimitiveText(object? item, string tag)
    {
        if (JsRuntime.Equal(tag, "System.Index")) return IndexModule.Format(item);
        if (JsRuntime.Equal(tag, "System.Range")) return RangeModule.Format(item);
        if (JsRuntime.Equal(tag, "System.DateTime")) return DateTimeModule.General(item);
        if (JsRuntime.Equal(tag, "bool") || JsRuntime.Equal(tag, "System.Boolean")) return JsRuntime.Truthy(item) ? "True" : "False";
        if (JsRuntime.Equal(tag, "char") || JsRuntime.Equal(tag, "System.Char")) return CharacterString(item);
        return JsRuntime.ObjectText(IntegerPayload(item, tag));
    }

    /// <summary>在格式化之前还原整数的数学值。非整数、窄整数和已有正确符号的 bigint 保持原值。</summary>
    internal static object? IntegerPayload(object? item, string tag)
    {
        if (JsRuntime.Equal(tag, "uint32") || JsRuntime.Equal(tag, "System.UInt32")) return JsRuntime.UnsignedNumber(item);
        if (JsRuntime.Equal(tag, "uint64") || JsRuntime.Equal(tag, "native uint") || NumericModule.IsUnsignedWide(tag))
            return NumericModule.UnsignedWide(item);
        if (JsRuntime.Equal(tag, "int64") || JsRuntime.Equal(tag, "native int") || NumericModule.IsSignedWide(tag))
            return NumericModule.NativeSignedBits(item);
        return item;
    }

    // 基元模板接收按值读取的整数。窄整数在存储时已截断。
    // uint 和 ulong 的栈值可能是同一位模式的负数，输出前要按原位宽恢复无符号值。
    private const string IntegerTextCase = "language:bcl/IntegerText.cs";

    [Jazor(Op.Inline, "instance string System.SByte::ToString()", "String(__arg1)", DifferentialCase = IntegerTextCase)]
    [Jazor(Op.Inline, "instance string System.Byte::ToString()", "String(__arg1)", DifferentialCase = IntegerTextCase)]
    [Jazor(Op.Inline, "instance string System.Int16::ToString()", "String(__arg1)", DifferentialCase = IntegerTextCase)]
    [Jazor(Op.Inline, "instance string System.UInt16::ToString()", "String(__arg1)", DifferentialCase = IntegerTextCase)]
    [Jazor(Op.Inline, "instance string System.Int32::ToString()", "String(__arg1)", DifferentialCase = IntegerTextCase)]
    [Jazor(Op.Inline, "instance string System.Int64::ToString()", "String(__arg1)", DifferentialCase = IntegerTextCase)]
    [Jazor(Op.Inline, "instance string System.IntPtr::ToString()", SignedText, DifferentialCase = IntegerTextCase)]
    [Jazor(Op.Inline, "instance string System.UInt32::ToString()", "String(__arg1 >>> 0)", DifferentialCase = IntegerTextCase)]
    [Jazor(Op.Inline, "instance string System.UInt64::ToString()", "String(BigInt.asUintN(64, __arg1))", DifferentialCase = IntegerTextCase)]
    [Jazor(Op.Inline, "instance string System.UIntPtr::ToString()", UnsignedText, DifferentialCase = IntegerTextCase)]
    private static void IntegerString() { }

    // Number.toString 给出能回读成同一 double 的最短文本，可能省略精确整数的末尾数位。
    private const string SignedText = "String(" + StringExpressions.NativeBits + ")";
    private const string UnsignedText = "String(BigInt.asUintN(64, " + StringExpressions.NativeBits + "))";

    // 已解析的实例接收者是单个 UTF-16 码元，包含未配对的代理项。擦除的装箱路径仍要先解引用。
    [Jazor(Op.Inline, "instance string System.Char::ToString()", "String.fromCharCode(__arg1)", DifferentialCase = "language:audit/types/BoxedChar.cs")]
    private static void CharacterText() { }

    internal static string CharacterString(object? value) => JsRuntime.FromCharCode(JsRuntime.IntegerValue(Deref(value)));

    private static Map<string, object>? _runtimeTypes;

    // Exception.GetType 是隐藏 Object.GetType 的转发方法，两个声明都返回同一运行时类型句柄。
    [Jazor(Op.Import, "instance System.Type System.Exception::GetType()", DifferentialCase = "Exceptions.ExceptionType")]
    [Jazor(Op.Import, "instance System.Type System.Object::GetType()", DifferentialCase = "language:objects-members/ObjectGetType.cs")]
    public static object ObjectType(object? value)
    {
        var target = Deref(value);
        string name = TypeNameOf(target);
        if (!IsBox(target) && JsRuntime.IsNullish(MetadataModule.Read(target).Copy)) return TypeHandle(name);
        return TypeToken(name, 1, IsPrimitiveBox(name) ? 1 : 0);
    }

    /// <summary>装箱值没有 ldtoken 站点。只接受 CLR 基元对应的完整装箱标签，枚举和数值结构体均不属于基元。</summary>
    private static bool IsPrimitiveBox(string tag) =>
        JsRuntime.Equal(tag, "System.Boolean") || JsRuntime.Equal(tag, "System.Char") ||
        JsRuntime.Equal(tag, "System.Byte") || JsRuntime.Equal(tag, "System.SByte") ||
        JsRuntime.Equal(tag, "System.Int16") || JsRuntime.Equal(tag, "System.UInt16") ||
        JsRuntime.Equal(tag, "System.Int32") || JsRuntime.Equal(tag, "System.UInt32") ||
        NumericModule.IsSignedWide(tag) || NumericModule.IsUnsignedWide(tag) ||
        JsRuntime.Equal(tag, "System.Single") || JsRuntime.Equal(tag, "System.Double");

    /// <summary>ldtoken 与装箱值都指向同一个按闭合身份驻留的 Type。分类由验证器传入，不能从泛型名推断。</summary>
    [Jazor(Op.Import, RuntimeOp.TypeToken)]
    public static object TypeToken(string name, int valueType, int primitive)
    {
        var type = TypeHandle(name);
        var layout = MetadataModule.Define(type);
        layout.ValueType = valueType != 0;
        layout.Primitive = primitive != 0;
        return type;
    }

    [Jazor(Op.Inline, "System.Type System.Type::GetTypeFromHandle(System.RuntimeTypeHandle)", "__arg1",
        DifferentialCase = "language:objects-members/ObjectGetType.cs")]
    public static extern object? FromHandle(object? handle);

    internal static object TypeHandle(string token)
    {
        if (_runtimeTypes is null) _runtimeTypes = new Map<string, object>();
        var cached = _runtimeTypes.Get(token);
        if (JsRuntime.IsNotNullish(cached)) return cached!;
        var type = JsRuntime.NewObject();
        var layout = MetadataModule.Define(type);
        layout.TypeName = "System.RuntimeType";
        layout.TypeToken = token;
        _runtimeTypes.Set(token, type);
        return type;
    }

    [Jazor(Op.Import, "instance System.RuntimeTypeHandle System.Type::get_TypeHandle()", DifferentialCase = "language:objects-members/ObjectGetType.cs")]
    public static object GetHandle(object? type)
    {
        if (JsRuntime.IsNullish(type)) throw new NullReferenceException();
        return type!;
    }

    internal static string RuntimeTypeToken(object? type) => MetadataModule.Read(GetHandle(type)).TypeToken!;

    [Jazor(Op.Import, "instance bool System.Type::get_IsValueType()", DifferentialCase = "TypeCategories.Category")]
    public static bool IsRuntimeValueType(object? type) => MetadataModule.Read(GetHandle(type)).ValueType;

    [Jazor(Op.Import, "instance bool System.Type::get_IsPrimitive()", DifferentialCase = "TypeCategories.Category")]
    public static bool IsRuntimePrimitive(object? type) => MetadataModule.Read(GetHandle(type)).Primitive;

    // RuntimeTypeHandle operators compare a token with an object. A string
    // containing the same spelling as a token is never a boxed handle.
    private static bool MatchesHandle(object? boxed, object? token) =>
        JsRuntime.IsNotNullish(boxed) && JsRuntime.Equal(MetadataModule.Read(boxed).TypeName, "System.RuntimeTypeHandle")
        && JsRuntime.StrictEquals(JsRuntime.Get(boxed, "value"), token);

    [Jazor(Op.Import, "bool System.RuntimeTypeHandle::op_Equality(System.RuntimeTypeHandle, object)", DifferentialCase = "language:objects-members/ObjectGetType.cs")]
    [Jazor(Op.Import, "bool System.RuntimeTypeHandle::op_Equality(object, System.RuntimeTypeHandle)", DifferentialCase = "language:objects-members/ObjectGetType.cs")]
    public static bool HandleEquals(object? a, object? b) => MatchesHandle(a, b) || MatchesHandle(b, a);

    [Jazor(Op.Import, "bool System.RuntimeTypeHandle::op_Inequality(System.RuntimeTypeHandle, object)", DifferentialCase = "language:objects-members/ObjectGetType.cs")]
    [Jazor(Op.Import, "bool System.RuntimeTypeHandle::op_Inequality(object, System.RuntimeTypeHandle)", DifferentialCase = "language:objects-members/ObjectGetType.cs")]
    public static bool HandleNotEquals(object? a, object? b) => !HandleEquals(a, b);

    [Jazor(Op.Inline, "bool System.RuntimeMethodHandle::op_Equality(System.RuntimeMethodHandle, System.RuntimeMethodHandle)", "__arg1 === __arg2", DifferentialCase = "language:objects-members/ObjectGetType.cs")]
    [Jazor(Op.Inline, "bool System.RuntimeFieldHandle::op_Equality(System.RuntimeFieldHandle, System.RuntimeFieldHandle)", "__arg1 === __arg2", DifferentialCase = "language:objects-members/ObjectGetType.cs")]
    [Jazor(Op.Inline, "bool System.Type::op_Equality(System.Type, System.Type)", "__arg1 === __arg2", DifferentialCase = "language:objects-members/ObjectGetType.cs")]
    private static void TypeEquals() { }

    [Jazor(Op.Inline, "bool System.RuntimeMethodHandle::op_Inequality(System.RuntimeMethodHandle, System.RuntimeMethodHandle)", "__arg1 !== __arg2", DifferentialCase = "language:objects-members/ObjectGetType.cs")]
    [Jazor(Op.Inline, "bool System.RuntimeFieldHandle::op_Inequality(System.RuntimeFieldHandle, System.RuntimeFieldHandle)", "__arg1 !== __arg2", DifferentialCase = "language:objects-members/ObjectGetType.cs")]
    [Jazor(Op.Inline, "bool System.Type::op_Inequality(System.Type, System.Type)", "__arg1 !== __arg2", DifferentialCase = "language:objects-members/ObjectGetType.cs")]
    private static void TypeNotEquals() { }
}
