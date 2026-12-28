using SharpJs.Bindings;
using SharpJs.Web;
using Text = SharpJs.Web.String;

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

public static partial class RuntimeModule
{
    [RuntimeIntrinsic(RuntimeOp.TagArray)]
    public static object? TagArray(object? array, object tags)
    {
        JsRuntime.Set(array, "$types", tags);
        return array;
    }

    [RuntimeIntrinsic(RuntimeOp.TagTask)]
    public static object? TagTask(object? task, string closedType)
    {
        JsRuntime.Set(task, "$type", closedType);
        return task;
    }

    [RuntimeIntrinsic(RuntimeOp.CreateObject)]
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
        if (Text.Equal(JsRuntime.TypeOf(target), "string")) return "System.String";
        var tag = JsRuntime.GetText(target, "$type");
        if (JsRuntime.IsNotNullish(tag)) return tag;
        if (JsRuntime.IsNotNullish(JsRuntime.Get(target, "$status"))) return "System.Threading.Tasks.Task";
        return "System.Object";
    }

    [RuntimeIntrinsic(RuntimeOp.ObjectString)]
    [Jazor(Op.Compile, "instance string System.Object::ToString()",
        nameof(RuntimeOp.ObjectString), RawStack = true, DifferentialCase = "language:objects-members/ObjectToString.cs")]
    public static string ObjectString(object? receiver)
    {
        var value = Deref(receiver);
        if (JsRuntime.IsNullish(value)) throw new NullReferenceException();
        if (Text.Equal(JsRuntime.TypeOf(value), "string")) return JsRuntime.ObjectText(value);
        if (JsRuntime.IsNotNullish(JsRuntime.Get(value, "ToString__")))
            return JsRuntime.ObjectText(JsRuntime.InvokeMethod0(value, "ToString__"));
        var payload = JsRuntime.Get(value, "value");
        if (JsRuntime.IsNotNullish(payload) && JsRuntime.IsNullish(JsRuntime.Get(value, "$types")))
        {
            if (Text.Equal(TypeNameOf(value), "System.Boolean")) return JsRuntime.Truthy(payload) ? "True" : "False";
            if (Text.Equal(TypeNameOf(value), "System.Char")) return CharacterString(payload);
            return JsRuntime.ObjectText(payload);
        }
        return TypeNameOf(value);
    }

    [RuntimeIntrinsic(RuntimeOp.CharacterString)]
    [Jazor(Op.Compile, "instance string System.Char::ToString()",
        nameof(RuntimeOp.CharacterString), RawStack = true, DifferentialCase = "language:audit/types/BoxedChar.cs")]
    public static string CharacterString(object? value) => JsRuntime.FromCharCode(JsRuntime.IntegerValue(Deref(value)));

    private static object? _runtimeTypes;

    // Exception.GetType 是隐藏 Object.GetType 的转发方法，两个声明都返回同一运行时类型句柄。
    [RuntimeIntrinsic(RuntimeOp.ObjectType)]
    [Jazor(Op.Compile, "instance System.Type System.Exception::GetType()",
        nameof(RuntimeOp.ObjectType), RawStack = true, DifferentialCase = "Exceptions.ExceptionType")]
    [Jazor(Op.Compile, "instance System.Type System.Object::GetType()",
        nameof(RuntimeOp.ObjectType), RawStack = true, DifferentialCase = "language:objects-members/ObjectGetType.cs")]
    public static object ObjectType(object? value) => TypeHandle(TypeNameOf(value));

    [RuntimeIntrinsic(RuntimeOp.TypeHandle)]
    [Jazor(Op.Compile, "System.Type System.Type::GetTypeFromHandle(System.RuntimeTypeHandle)",
        nameof(RuntimeOp.TypeHandle), RawStack = true, DifferentialCase = "language:objects-members/ObjectGetType.cs")]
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

    [RuntimeIntrinsic(RuntimeOp.RuntimeTypeToken)]
    [Jazor(Op.Compile, "instance System.RuntimeTypeHandle System.Type::get_TypeHandle()",
        nameof(RuntimeOp.RuntimeTypeToken), RawStack = true, DifferentialCase = "language:objects-members/ObjectGetType.cs")]
    public static string RuntimeTypeToken(object? type)
    {
        if (JsRuntime.IsNullish(type)) throw new NullReferenceException();
        return JsRuntime.GetText(type, "$typeName");
    }

    // RuntimeTypeHandle operators compare a token with an object. A string
    // containing the same spelling as a token is never a boxed handle.
    private static bool MatchesHandle(object? boxed, object? token) =>
        JsRuntime.IsNotNullish(boxed) && Text.Equal(JsRuntime.GetText(boxed, "$type"), "System.RuntimeTypeHandle")
        && JsRuntime.StrictEquals(JsRuntime.Get(boxed, "value"), token);

    [RuntimeIntrinsic(RuntimeOp.HandleEquals)]
    [Jazor(Op.Compile, "bool System.RuntimeTypeHandle::op_Equality(System.RuntimeTypeHandle, object)",
        nameof(RuntimeOp.HandleEquals), RawStack = true, DifferentialCase = "language:objects-members/ObjectGetType.cs")]
    [Jazor(Op.Compile, "bool System.RuntimeTypeHandle::op_Equality(object, System.RuntimeTypeHandle)",
        nameof(RuntimeOp.HandleEquals), RawStack = true, DifferentialCase = "language:objects-members/ObjectGetType.cs")]
    public static bool HandleEquals(object? a, object? b) => MatchesHandle(a, b) || MatchesHandle(b, a);

    [RuntimeIntrinsic(RuntimeOp.HandleNotEquals)]
    [Jazor(Op.Compile, "bool System.RuntimeTypeHandle::op_Inequality(System.RuntimeTypeHandle, object)",
        nameof(RuntimeOp.HandleNotEquals), RawStack = true, DifferentialCase = "language:objects-members/ObjectGetType.cs")]
    [Jazor(Op.Compile, "bool System.RuntimeTypeHandle::op_Inequality(object, System.RuntimeTypeHandle)",
        nameof(RuntimeOp.HandleNotEquals), RawStack = true, DifferentialCase = "language:objects-members/ObjectGetType.cs")]
    public static bool HandleNotEquals(object? a, object? b) => !HandleEquals(a, b);

    [RuntimeIntrinsic(RuntimeOp.TypeEquals)]
    [Jazor(Op.Compile, "bool System.RuntimeMethodHandle::op_Equality(System.RuntimeMethodHandle, System.RuntimeMethodHandle)",
        nameof(RuntimeOp.TypeEquals), RawStack = true, DifferentialCase = "language:objects-members/ObjectGetType.cs")]
    [Jazor(Op.Compile, "bool System.RuntimeFieldHandle::op_Equality(System.RuntimeFieldHandle, System.RuntimeFieldHandle)",
        nameof(RuntimeOp.TypeEquals), RawStack = true, DifferentialCase = "language:objects-members/ObjectGetType.cs")]
    [Jazor(Op.Compile, "bool System.Type::op_Equality(System.Type, System.Type)",
        nameof(RuntimeOp.TypeEquals), RawStack = true, DifferentialCase = "language:objects-members/ObjectGetType.cs")]
    public static bool TypeEquals(object? a, object? b) => JsRuntime.StrictEquals(a, b);

    [RuntimeIntrinsic(RuntimeOp.TypeNotEquals)]
    [Jazor(Op.Compile, "bool System.RuntimeMethodHandle::op_Inequality(System.RuntimeMethodHandle, System.RuntimeMethodHandle)",
        nameof(RuntimeOp.TypeNotEquals), RawStack = true, DifferentialCase = "language:objects-members/ObjectGetType.cs")]
    [Jazor(Op.Compile, "bool System.RuntimeFieldHandle::op_Inequality(System.RuntimeFieldHandle, System.RuntimeFieldHandle)",
        nameof(RuntimeOp.TypeNotEquals), RawStack = true, DifferentialCase = "language:objects-members/ObjectGetType.cs")]
    [Jazor(Op.Compile, "bool System.Type::op_Inequality(System.Type, System.Type)",
        nameof(RuntimeOp.TypeNotEquals), RawStack = true, DifferentialCase = "language:objects-members/ObjectGetType.cs")]
    public static bool TypeNotEquals(object? a, object? b) => !TypeEquals(a, b);

    [RuntimeIntrinsic(RuntimeOp.CheckFinite)]
    public static double CheckFinite(double number)
    {
        if (!JsRuntime.IsFinite(number)) throw new OverflowException();
        return number;
    }

    // JS executes a synchronous critical section without a thread switch.
    // Recursion still matters, especially when an exception crosses a lock.
    private static object? _monitorDepths;

    [RuntimeIntrinsic(RuntimeOp.MonitorAcquire)]
    [Jazor(Op.Compile, "void System.Threading.Monitor::Enter(object)",
        nameof(RuntimeOp.MonitorAcquire), RawStack = true, DifferentialCase = "language:objects-members/MonitorProbe.cs")]
    public static void MonitorAcquire(object? key)
    {
        if (JsRuntime.IsNullish(key)) throw new ArgumentNullException("obj");
        if (_monitorDepths is null) _monitorDepths = JsRuntime.NewMonitorTable();
        JsRuntime.SetMonitorDepth(_monitorDepths, key, JsRuntime.MonitorDepth(_monitorDepths, key) + 1);
    }

    [RuntimeIntrinsic(RuntimeOp.MonitorEnter)]
    [Jazor(Op.Compile, "void System.Threading.Monitor::Enter(object, bool&)",
        nameof(RuntimeOp.MonitorEnter), RawStack = true, DifferentialCase = "language:objects-members/MonitorProbe.cs")]
    public static void MonitorEnter(object? key, object? taken)
    {
        if (JsRuntime.Truthy(Deref(taken))) throw new ArgumentException("lockTaken must be false.", "lockTaken");
        MonitorAcquire(key);
        JsRuntime.WriteLockTaken(taken, true);
    }

    [RuntimeIntrinsic(RuntimeOp.MonitorExit)]
    [Jazor(Op.Compile, "void System.Threading.Monitor::Exit(object)",
        nameof(RuntimeOp.MonitorExit), RawStack = true, DifferentialCase = "language:objects-members/MonitorProbe.cs")]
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

    [RuntimeIntrinsic(RuntimeOp.DecimalConstant)]
    public static object? DecimalConstant(string digits, int scale) => CreateDecimal(digits, scale);

    [RuntimeIntrinsic(RuntimeOp.NullableRead)]
    public static object? NullableRead(object? input, bool refInput, bool refOutput, bool copy, object marker)
    {
        var value = refInput ? Deref(input) : input;
        if (JsRuntime.IsNullish(value)) throw JsRuntime.AsException(marker);
        return refOutput ? input : copy ? Clone(value) : value;
    }

    [RuntimeIntrinsic(RuntimeOp.LiftedAnd)]
    public static object? LiftedAnd(object? a, object? b)
    {
        if (JsRuntime.IsNotNullish(a) && !JsRuntime.Truthy(a) ||
            JsRuntime.IsNotNullish(b) && !JsRuntime.Truthy(b)) return JsRuntime.LiftBool(false);
        if (JsRuntime.IsNullish(a) || JsRuntime.IsNullish(b)) return null;
        return JsRuntime.LiftBool(true);
    }

    [RuntimeIntrinsic(RuntimeOp.LiftedOr)]
    public static object? LiftedOr(object? a, object? b)
    {
        if (JsRuntime.Truthy(a) || JsRuntime.Truthy(b)) return JsRuntime.LiftBool(true);
        if (JsRuntime.IsNullish(a) || JsRuntime.IsNullish(b)) return null;
        return JsRuntime.LiftBool(false);
    }

    [RuntimeIntrinsic(RuntimeOp.RectangularArray)]
    public static object? RectangularArray(string element, object dimensions, object? ctor, object? factory)
    {
        int rank = JsRuntime.Length(dimensions);
        int length = 1;
        for (int i = 0; i < rank; i++)
        {
            int size = JsRuntime.ToInt32(JsRuntime.ToNumber(JsRuntime.GetIndex(dimensions, i)));
            if (size < 0) throw new OverflowException();
            length = checked(length * size);
        }
        var array = CreateArray(ctor, length, element, factory);
        JsRuntime.Set(array, "$dimensions", dimensions);
        var suffix = Text.Concat2("[", Text.Concat2(JsRuntime.RepeatText(",", rank - 1), "]"));
        JsRuntime.Set(array, "$type", Text.Concat2(element, suffix));
        return array;
    }

    [RuntimeIntrinsic(RuntimeOp.ArrayDimension)]
    [Jazor(Op.Compile, "instance int32 System.Array::GetLength(int32)",
        nameof(RuntimeOp.ArrayDimension), RawStack = true, DifferentialCase = "language:arrays/Rectangular.cs")]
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

    [RuntimeIntrinsic(RuntimeOp.RectangularGet)]
    public static object? RectangularGet(object? array, object indices)
    {
        int index = RectangularIndex(array, indices);
        var value = JsRuntime.GetIndex(array, index);
        return JsRuntime.GetBoolean(array, "$elemIsStruct") ? Clone(value) : value;
    }

    [RuntimeIntrinsic(RuntimeOp.RectangularSet)]
    public static void RectangularSet(object? array, object indices, object? value)
    {
        int index = RectangularIndex(array, indices);
        StoreElement(array, index, JsRuntime.GetBoolean(array, "$elemIsStruct"), value);
    }

    [RuntimeIntrinsic(RuntimeOp.RectangularAddress)]
    public static object? RectangularAddress(object? array, object indices)
    {
        int index = RectangularIndex(array, indices);
        return ElementRef(array, index, JsRuntime.GetBoolean(array, "$elemIsStruct"), false);
    }
}
