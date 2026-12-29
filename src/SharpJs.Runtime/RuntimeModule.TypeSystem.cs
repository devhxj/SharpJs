using SharpJs.Bindings;
using SharpJs.Web;

namespace SharpJs.Runtime;

internal static partial class JsRuntime
{
    // JS 的同步临界区只能跟踪重入深度。阻塞当前线程等待另一个线程 Pulse 无法保留该语义。
    private const string BlockingMonitor = "同步等待 Monitor.Pulse 需要 CLR 线程调度，不能阻塞 JavaScript 事件循环。";
    [Jazor(Op.Reject, "bool System.Threading.Monitor::Wait(object)", Note = BlockingMonitor)]
    [Jazor(Op.Reject, "bool System.Threading.Monitor::Wait(object, int32)", Note = BlockingMonitor)]
    [Jazor(Op.Reject, "bool System.Threading.Monitor::Wait(object, System.TimeSpan)", Note = BlockingMonitor)]
    [Jazor(Op.Reject, "bool System.Threading.Monitor::Wait(object, int32, bool)", Note = BlockingMonitor)]
    [Jazor(Op.Reject, "bool System.Threading.Monitor::Wait(object, System.TimeSpan, bool)", Note = BlockingMonitor)]
    private static extern bool BlockingMonitorWait(object target);

    [ESInline("ArrayBuffer.isView(__arg1)")]
    internal static extern bool IsTypedArray(object? value);

    [ESInline("__arg1")]
    internal static extern SharpJs.Web.Array<string> TypeNames(string[] values);

    [ESInline("new Map()")]
    internal static extern object NewMonitorTable();

    [ESInline("__arg1.get(__arg2)")]
    internal static extern object? LookupIdentity(object? table, string key);

    [ESInline("__arg1.set(__arg2, __arg3)")]
    internal static extern void RecordIdentity(object? table, string key, object value);

    [ESInline("__arg1.get(__arg2) | 0")]
    internal static extern int MonitorDepth(object? table, object? key);

    [ESInline("__arg1.set(__arg2, __arg3)")]
    internal static extern void SetMonitorDepth(object? table, object? key, int depth);

    [ESInline("__arg1.delete(__arg2)")]
    internal static extern void RemoveMonitor(object? table, object? key);

    [ESInline("__arg1.set(__arg2)")]
    internal static extern void WriteLockTaken(object? reference, bool taken);

    [ESInline("!!__arg1")]
    internal static extern object LiftBool(bool value);

    [ESInline("String(__arg1)")]
    internal static extern string ObjectText(object? value);
}

// 句柄的不可变标记由 ldtoken 创建。传递句柄时按值使用该标记，无需按托管结构体复制字段。
[Jazor(Op.Allowed, "System.RuntimeTypeHandle")]
[Jazor(Op.Allowed, "System.RuntimeMethodHandle")]
[Jazor(Op.Allowed, "System.RuntimeFieldHandle")]
public static partial class RuntimeModule
{
    /// <summary>包装首次初始化失败的原因，包括来自原生 API、没有 CLR 类型标签的异常。</summary>
    [Jazor(Op.Import, RuntimeOp.TypeInitializationError)]
    public static Error CreateTypeInitializationError(string name, object? cause)
    {
        var types = new Array<string>();
        types.Push("System.TypeInitializationException");
        types.Push("System.SystemException");
        types.Push("System.Exception");
        types.Push("System.Object");
        var message = JsRuntime.Concat2(JsRuntime.Concat2("The type initializer for '", name), "' threw an exception.");
        return CreateException(types, message, cause, null);
    }

    [Jazor(Op.Import, RuntimeOp.TagArray)]
    public static object? TagArray(object? array, object? tags, object? box = null)
    {
        // 引用数组才有协变别名。值数组可能用不同于声明类型的标签装箱，例如 Nullable<T>。
        if (JsRuntime.IsNotNullish(tags)) JsRuntime.Set(array, "$types", tags);
        if (JsRuntime.IsNotNullish(box))
        {
            // CreateArray 已登记元素本身。只有 Nullable<T> 的装箱载荷类型与声明不同，
            // 普通枚举换成声明表后类型身份保持不变。多维数组也复用这份信息。
            if (!JsRuntime.Equal(JsRuntime.GetText(array, "$elementBox"), BoxType(box)))
                JsRuntime.SetBoolean(array, "$nullableElement", true);
            JsRuntime.Set(array, "$elementBox", box);
        }
        return array;
    }

    private static string BoxType(object? box) => IsString(box) ? JsRuntime.ObjectText(box) : JsRuntime.GetText(box, "type");

    [Jazor(Op.Import, RuntimeOp.TagTask)]
    public static object? TagTask(object? task, string closedType)
    {
        JsRuntime.Set(task, "$type", closedType);
        return task;
    }

    [Jazor(Op.Import, RuntimeOp.CreateObject)]
    public static object CreateObject()
    {
        var value = JsRuntime.NewObject();
        JsRuntime.Set(value, "$type", "System.Object");
        return value;
    }

    private static string TypeNameOf(object? value)
    {
        var target = Deref(value);
        if (JsRuntime.IsNullish(target)) throw new NullReferenceException();
        if (JsRuntime.Equal(JsRuntime.TypeOf(target), "string")) return "System.String";
        var tag = JsRuntime.GetText(target, "$type");
        if (JsRuntime.IsNotNullish(tag)) return tag;
        if (JsRuntime.IsNotNullish(JsRuntime.Get(target, "$status"))) return "System.Threading.Tasks.Task";
        return "System.Object";
    }

    /// <summary>用户的 Equals(object) 重写由虚槽调用。基类实现比较引用，装箱基元保留类型和值。</summary>
    /// <remarks>不能把任意 IEquatable&lt;T&gt; 当作 Equals(object) 重写，尤其是显式调用 base.Equals 时。</remarks>
    [Jazor(Op.Import, RuntimeOp.ObjectEquals, "instance bool System.Object::Equals(object)", DifferentialCase = "language:objects-members/RecordObject.cs")]
    public static bool ObjectEquals(object? receiver, object? other)
    {
        if (JsRuntime.IsNullish(receiver)) throw new NullReferenceException();
        if (IsFunction(receiver)) return DelegateEqual(receiver, other);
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
            return ValueHash(ReadBox(receiver), JsRuntime.GetText(receiver, "$type"));
        return JsRuntime.Equal(JsRuntime.TypeOf(receiver), "object") ? IdentityHash(receiver!) : ValueHash(receiver, "");
    }

    private static int IdentityHash(object receiver)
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
        if (JsRuntime.IsNotNullish(JsRuntime.Get(value, "ToString__")))
            return JsRuntime.ObjectText(JsRuntime.InvokeMethod0(value, "ToString__"));
        // 普通对象可以有名为 value 的属性。只有装箱基元才按载荷和 CLR 类型格式化。
        if (IsBox(value))
        {
            if (JsRuntime.IsTuple(value)) return ValueToString(value, JsRuntime.GetText(value, "$type"));
            if (JsRuntime.IsNotNullish(JsRuntime.Get(value, "$clone"))) return TypeNameOf(value);
            var item = JsRuntime.Get(value, "value");
            if (IsKeyValuePair(item)) return ValueToString(item, TypeNameOf(value));
            var map = JsRuntime.Get(value, "$enum");
            return map is null ? PrimitiveText(item, TypeNameOf(value)) : JsRuntime.FormatEnum(map, item);
        }
        return TypeNameOf(value);
    }

    [Jazor(Op.Import, RuntimeOp.PrimitiveString)]
    public static string PrimitiveString(object? value, string type) => PrimitiveText(value, type);

    /// <summary>装箱、受约束调用和元组元素共用同一套符号解释。传入的值已经解引用。</summary>
    private static string PrimitiveText(object? item, string tag)
    {
        if (JsRuntime.Equal(tag, "bool") || JsRuntime.Equal(tag, "System.Boolean")) return JsRuntime.Truthy(item) ? "True" : "False";
        if (JsRuntime.Equal(tag, "char") || JsRuntime.Equal(tag, "System.Char")) return CharacterString(item);
        if (JsRuntime.Equal(tag, "uint32") || JsRuntime.Equal(tag, "System.UInt32")) return JsRuntime.ObjectText(JsRuntime.UnsignedNumber(item));
        if (JsRuntime.Equal(tag, "uint64") || JsRuntime.Equal(tag, "native uint") || IsUnsignedWide(tag)) return JsRuntime.ObjectText(UnsignedWide(item));
        return JsRuntime.ObjectText(item);
    }

    // 基元模板接收按值读取的整数。窄整数在存储时已截断，Int64 和 IntPtr 的 BigInt 不经 Number。
    // uint 和 ulong 的栈值可能是同一位模式的负数，输出前要按原位宽恢复无符号值。
    private const string IntegerTextCase = "language:bcl/IntegerText.cs";

    [Jazor(Op.Inline, "instance string System.SByte::ToString()", "String(__arg1)", DifferentialCase = IntegerTextCase)]
    [Jazor(Op.Inline, "instance string System.Byte::ToString()", "String(__arg1)", DifferentialCase = IntegerTextCase)]
    [Jazor(Op.Inline, "instance string System.Int16::ToString()", "String(__arg1)", DifferentialCase = IntegerTextCase)]
    [Jazor(Op.Inline, "instance string System.UInt16::ToString()", "String(__arg1)", DifferentialCase = IntegerTextCase)]
    [Jazor(Op.Inline, "instance string System.Int32::ToString()", "String(__arg1)", DifferentialCase = IntegerTextCase)]
    [Jazor(Op.Inline, "instance string System.Int64::ToString()", "String(__arg1)", DifferentialCase = IntegerTextCase)]
    [Jazor(Op.Inline, "instance string System.IntPtr::ToString()", "String(__arg1)", DifferentialCase = IntegerTextCase)]
    [Jazor(Op.Inline, "instance string System.UInt32::ToString()", "String(__arg1 >>> 0)", DifferentialCase = IntegerTextCase)]
    [Jazor(Op.Inline, "instance string System.UInt64::ToString()", "String(BigInt.asUintN(64, __arg1))", DifferentialCase = IntegerTextCase)]
    [Jazor(Op.Inline, "instance string System.UIntPtr::ToString()", "String(BigInt.asUintN(64, __arg1))", DifferentialCase = IntegerTextCase)]
    private static void IntegerString() { }

    [Jazor(Op.Import, "instance string System.Char::ToString()", DifferentialCase = "language:audit/types/BoxedChar.cs")]
    public static string CharacterString(object? value) => JsRuntime.FromCharCode(JsRuntime.IntegerValue(Deref(value)));

    private static object? _runtimeTypes;

    // Exception.GetType 是隐藏 Object.GetType 的转发方法，两个声明都返回同一运行时类型句柄。
    [Jazor(Op.Import, "instance System.Type System.Exception::GetType()", DifferentialCase = "Exceptions.ExceptionType")]
    [Jazor(Op.Import, "instance System.Type System.Object::GetType()", DifferentialCase = "language:objects-members/ObjectGetType.cs")]
    public static object ObjectType(object? value) => TypeHandle(TypeNameOf(value));

    [Jazor(Op.Import, "System.Type System.Type::GetTypeFromHandle(System.RuntimeTypeHandle)", DifferentialCase = "language:objects-members/ObjectGetType.cs")]
    public static object TypeHandle(string token)
    {
        if (_runtimeTypes is null) _runtimeTypes = JsRuntime.NewMonitorTable();
        var cached = JsRuntime.LookupIdentity(_runtimeTypes, token);
        if (JsRuntime.IsNotNullish(cached)) return cached!;
        var type = JsRuntime.NewObject();
        JsRuntime.Set(type, "$type", "System.RuntimeType");
        JsRuntime.Set(type, "$typeName", token);
        JsRuntime.RecordIdentity(_runtimeTypes, token, type);
        return type;
    }

    [Jazor(Op.Import, "instance System.RuntimeTypeHandle System.Type::get_TypeHandle()", DifferentialCase = "language:objects-members/ObjectGetType.cs")]
    public static string RuntimeTypeToken(object? type)
    {
        if (JsRuntime.IsNullish(type)) throw new NullReferenceException();
        return JsRuntime.GetText(type, "$typeName");
    }

    // RuntimeTypeHandle operators compare a token with an object. A string
    // containing the same spelling as a token is never a boxed handle.
    private static bool MatchesHandle(object? boxed, object? token) =>
        JsRuntime.IsNotNullish(boxed) && JsRuntime.Equal(JsRuntime.GetText(boxed, "$type"), "System.RuntimeTypeHandle")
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

    [Jazor(Op.Import, RuntimeOp.CheckFinite)]
    public static double CheckFinite(double number)
    {
        if (!JsRuntime.IsFinite(number)) throw new OverflowException();
        return number;
    }

    // JS executes a synchronous critical section without a thread switch.
    // Recursion still matters, especially when an exception crosses a lock.
    private static object? _monitorDepths;

    [Jazor(Op.Import, RuntimeOp.MonitorAcquire, "void System.Threading.Monitor::Enter(object)", DifferentialCase = "language:objects-members/MonitorProbe.cs")]
    public static void MonitorAcquire(object? key)
    {
        if (JsRuntime.IsNullish(key)) throw new ArgumentNullException("obj");
        if (_monitorDepths is null) _monitorDepths = JsRuntime.NewMonitorTable();
        JsRuntime.SetMonitorDepth(_monitorDepths, key, JsRuntime.MonitorDepth(_monitorDepths, key) + 1);
    }

    [Jazor(Op.Import, RuntimeOp.MonitorEnter, "void System.Threading.Monitor::Enter(object, bool&)", DifferentialCase = "language:objects-members/MonitorProbe.cs")]
    public static void MonitorEnter(object? key, object? taken)
    {
        if (JsRuntime.Truthy(Deref(taken))) throw new ArgumentException("lockTaken must be false.", "lockTaken");
        MonitorAcquire(key);
        JsRuntime.WriteLockTaken(taken, true);
    }

    [Jazor(Op.Import, RuntimeOp.MonitorExit, "void System.Threading.Monitor::Exit(object)", DifferentialCase = "language:objects-members/MonitorProbe.cs")]
    public static void MonitorExit(object? key)
    {
        if (JsRuntime.IsNullish(key)) throw new ArgumentNullException("obj");
        var depth = _monitorDepths is null ? 0 : JsRuntime.MonitorDepth(_monitorDepths, key);
        if (depth == 0)
            throw JsRuntime.AsException(CreateException(
                JsRuntime.TypeNames(["System.Threading.SynchronizationLockException", "System.SystemException", "System.Exception", "System.Object"]),
                "Object synchronization method was called from an unsynchronized block of code.", null, null));
        if (depth == 1) JsRuntime.RemoveMonitor(_monitorDepths, key);
        else JsRuntime.SetMonitorDepth(_monitorDepths, key, depth - 1);
    }

    [Jazor(Op.Import, RuntimeOp.DecimalConstant)]
    public static object? DecimalConstant(string digits, int scale) => CreateDecimal(digits, scale);

    [Jazor(Op.Import, RuntimeOp.NullableRead)]
    public static object? NullableRead(object? input, bool refInput, bool refOutput, bool copy, object marker)
    {
        var value = refInput ? Deref(input) : input;
        if (JsRuntime.IsNullish(value)) throw JsRuntime.AsException(marker);
        return refOutput ? input : copy ? Clone(value) : value;
    }

    [Jazor(Op.Import, RuntimeOp.LiftedAnd)]
    public static object? LiftedAnd(object? a, object? b)
    {
        if (JsRuntime.IsNotNullish(a) && !JsRuntime.Truthy(a) ||
            JsRuntime.IsNotNullish(b) && !JsRuntime.Truthy(b)) return JsRuntime.LiftBool(false);
        if (JsRuntime.IsNullish(a) || JsRuntime.IsNullish(b)) return null;
        return JsRuntime.LiftBool(true);
    }

    [Jazor(Op.Import, RuntimeOp.LiftedOr)]
    public static object? LiftedOr(object? a, object? b)
    {
        if (JsRuntime.Truthy(a) || JsRuntime.Truthy(b)) return JsRuntime.LiftBool(true);
        if (JsRuntime.IsNullish(a) || JsRuntime.IsNullish(b)) return null;
        return JsRuntime.LiftBool(false);
    }

    [Jazor(Op.Import, RuntimeOp.RectangularArray)]
    public static object? RectangularArray(string element, object dimensions, object? ctor, object? factory,
        object? hostConstructor = null, bool nativeValue = false)
    {
        int rank = JsRuntime.Length(dimensions);
        int length = 1;
        for (int i = 0; i < rank; i++)
        {
            int size = JsRuntime.ToInt32(JsRuntime.ToNumber(JsRuntime.GetIndex(dimensions, i)));
            if (size < 0) throw new OverflowException();
            length = checked(length * size);
        }
        var array = CreateArray(ctor, length, element, factory, hostConstructor, nativeValue);
        JsRuntime.Set(array, "$dimensions", dimensions);
        var suffix = JsRuntime.Concat2("[", JsRuntime.Concat2(JsRuntime.RepeatText(",", rank - 1), "]"));
        JsRuntime.Set(array, "$type", JsRuntime.Concat2(element, suffix));
        return array;
    }

    [Jazor(Op.Import, "instance int32 System.Array::GetLength(int32)", DifferentialCase = "language:arrays/Rectangular.cs")]
    public static int ArrayDimension(object? array, int dimension)
    {
        if (JsRuntime.IsNullish(array)) throw new NullReferenceException();
        var shape = JsRuntime.Get(array, "$dimensions");
        if (JsRuntime.IsNullish(shape))
        {
            if (dimension != 0) throw new IndexOutOfRangeException();
            return JsRuntime.Length(array);
        }
        if (dimension < 0 || dimension >= JsRuntime.Length(shape)) throw new IndexOutOfRangeException();
        return JsRuntime.ToInt32(JsRuntime.ToNumber(JsRuntime.GetIndex(shape, dimension)));
    }

    private static int RectangularIndex(object? array, object indices)
    {
        int index = 0;
        for (int i = 0; i < JsRuntime.Length(indices); i++)
        {
            int size = ArrayDimension(array, i);
            int coordinate = JsRuntime.ToInt32(JsRuntime.ToNumber(JsRuntime.GetIndex(indices, i)));
            if (coordinate < 0 || coordinate >= size) throw new IndexOutOfRangeException();
            index = index * size + coordinate;
        }
        return index;
    }

    /// <summary>与 TupleGet 相同，只借用当前位置。按值读取时由闭合调用的 CloneReturn 隔离副本。</summary>
    [Jazor(Op.Import, RuntimeOp.RectangularGet)]
    public static object? RectangularGet(object? array, object indices) =>
        JsRuntime.GetIndex(array, RectangularIndex(array, indices));

    [Jazor(Op.Import, RuntimeOp.RectangularSet)]
    public static void RectangularSet(object? array, object indices, object? value)
    {
        int index = RectangularIndex(array, indices);
        StoreElement(array, index, JsRuntime.GetBoolean(array, "$elemIsStruct"), value);
    }

    [Jazor(Op.Import, RuntimeOp.RectangularAddress)]
    public static object? RectangularAddress(object? array, object indices)
    {
        int index = RectangularIndex(array, indices);
        return ElementRef(array, index, JsRuntime.GetBoolean(array, "$elemIsStruct"), false);
    }
}
