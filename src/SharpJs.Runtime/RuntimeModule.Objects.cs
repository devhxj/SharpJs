using SharpJs.Bindings;
using SharpJs.Web;

namespace SharpJs.Runtime;

public static partial class RuntimeModule
{
    // JS 对象可以合法地包含 $type 和 value，读取属性甚至会触发 getter。只拆本运行时创建的盒子。
    private static object? _boxes;

    /// <summary>只承认由 Box 登记的对象。动态运算、格式化和原生参数投影共享这一身份判断。</summary>
    private static bool IsBox(object? value) => _boxes != null && JsRuntime.HasKey(_boxes, value);

    /// <summary>托管运算取箱内存储，保留 char 的码元、枚举的底层值以及结构体本身。</summary>
    private static object? Payload(object? value) => IsBox(value) ? ReadBox(value) : value;

    [Jazor(Op.Import, RuntimeOp.Box)]
    public static object? Box(string typeName, object? value, bool isValueType)
    {
        if (!isValueType) return value;
        // A generated struct already carries its closed type, interface tags
        // and dispatch prototype. The fresh copy is the box. Mutations via
        // two interface references share this copy, never the source local.
        object? boxed;
        if (value is not null && JsRuntime.IsNotNullish(JsRuntime.Get(value, "$clone")))
            boxed = Clone(value);
        else
        {
            boxed = JsRuntime.NewObject();
            JsRuntime.Set(boxed, "$type", typeName);
            JsRuntime.Set(boxed, "value", Clone(value));
        }
        // 元组等自带复制操作的值也会装箱。经 object 调用比较和散列时仍要识别这些值。
        if (_boxes is null) _boxes = JsRuntime.NewWeakSet();
        JsRuntime.SetAdd(_boxes!, boxed);
        return boxed;
    }

    /// <summary>原生实参使用 JS 基元。托管结构体和普通 JS 对象保留原来的身份。</summary>
    [Jazor(Op.Import, RuntimeOp.HostValue)]
    public static object? HostValue(object? value)
    {
        if (!IsBox(value)) return value;
        if (JsRuntime.IsNotNullish(JsRuntime.Get(value, "$clone"))) return value;
        var payload = JsRuntime.Get(value, "value");
        var tag = JsRuntime.GetText(value, "$type");
        if (JsRuntime.Equal(tag, "System.Boolean")) return JsRuntime.LiftBool(JsRuntime.Truthy(payload));
        if (JsRuntime.Equal(tag, "System.Char")) return CharacterString(payload);
        return payload;
    }

    /// <summary>动态 params 数组可能仍被托管代码引用。只为本次 spread 投影，不能原地修改元素。</summary>
    [Jazor(Op.Import, RuntimeOp.HostArguments)]
    public static object? HostArguments(object? values)
    {
        if (_boxes is null || JsRuntime.IsNullish(values)) return values;
        var projected = JsRuntime.NewArray();
        var length = JsRuntime.Length(values);
        for (var i = 0; i < length; i++)
            JsRuntime.Push(projected, HostValue(JsRuntime.GetIndex(values, i)));
        return projected;
    }

    /// <summary>目标必须是当前运行时创建的箱。先检查身份，以免读取原生对象上同名的 getter。</summary>
    private static bool IsBoxOf(object? value, string typeName) =>
        IsBox(value) && JsRuntime.Equal(JsRuntime.GetText(value, "$type"), typeName);

    private static void CheckBox(object? value, string typeName)
    {
        if (JsRuntime.IsNullish(value)) throw new NullReferenceException();
        if (!IsBoxOf(value, typeName)) throw new InvalidCastException();
    }

    [Jazor(Op.Import, RuntimeOp.UnboxReference)]
    public static unsafe object? UnboxReference(object? value, string typeName)
    {
        CheckBox(value, typeName);
        return CreateReference(
            JsRuntime.BindReceiver(JsRuntime.Function(&ReadBox), value),
            JsRuntime.BindReceiver(JsRuntime.Function(&WriteBox), value));
    }

    private static object? ReadBox(object? box) => JsRuntime.IsNotNullish(JsRuntime.Get(box, "$clone"))
        ? box : JsRuntime.Get(box, "value");

    /// <summary>立即解引用的 unbox 仍在原位置检查箱，不创建读写闭包。按值拆箱在此结果上复制。</summary>
    [Jazor(Op.Import, RuntimeOp.UnboxValue)]
    public static object? UnboxValue(object? value, string typeName)
    {
        CheckBox(value, typeName);
        return ReadBox(value);
    }

    private static void WriteBox(object? box, object? value)
    {
        if (JsRuntime.IsNotNullish(JsRuntime.Get(box, "$clone")))
            Clone(value, box);
        else
            JsRuntime.Set(box, "value", Clone(value, JsRuntime.Get(box, "value")));
    }

    /// <summary>复杂接收者只求值一次。先按调用顺序取得实例和源值，写入时再读取目标字段的当前存储。</summary>
    [Jazor(Op.Import, RuntimeOp.StoreStructField)]
    public static void StoreStructField(object? instance, string field, object? value) =>
        JsRuntime.Set(instance, field, Clone(value, JsRuntime.Get(instance, field)));

    [Jazor(Op.Import, RuntimeOp.UnboxAny)]
    public static object? UnboxAny(object? value, string typeName, bool isValueType) =>
        isValueType ? Clone(UnboxValue(value, typeName)) : CastClass(value, typeName);

    [Jazor(Op.Import, RuntimeOp.IsInst)]
    public static object? IsInstance(object? value, string typeName)
    {
        if (JsRuntime.IsNullish(value)) return null;
        if (JsRuntime.Equal(typeName, "System.Object")) return value;
        if (JsRuntime.Equal(typeName, "System.Enum") && IsBox(value) &&
            JsRuntime.IsNotNullish(JsRuntime.Get(value, "$enum"))) return value;
        if (JsRuntime.Equal(typeName, "System.Type") &&
            JsRuntime.Equal(JsRuntime.GetText(value, "$type"), "System.RuntimeType")) return value;
        if (JsRuntime.Equal(JsRuntime.TypeOf(value), "string"))
            return JsRuntime.Equal(typeName, "System.String") ? value : null;

        var status = JsRuntime.Get(value, "$status");
        if (JsRuntime.Equal(JsRuntime.TypeOf(status), "string") &&
            JsRuntime.Equal(typeName, "System.Threading.Tasks.Task"))
            return value;
        if (JsRuntime.GetBoolean(value, "$isRefArray") && JsRuntime.IsNullish(JsRuntime.Get(value, "$dimensions")) &&
            JsRuntime.Equal(typeName, "System.Object[]"))
            return value;
        if (IsArrayCarrier(value) && MatchesArrayInterface(value, typeName)) return value;
        var types = JsRuntime.Get(value, "$types");
        if (types is not null && JsRuntime.ArrayIncludes(types, typeName)) return value;
        return JsRuntime.Equal(JsRuntime.GetText(value, "$type"), typeName) ? value : null;
    }

    [Jazor(Op.Import, RuntimeOp.CastClass)]
    public static object? CastClass(object? value, string typeName)
    {
        if (JsRuntime.IsNullish(value)) return null;
        if (IsInstance(value, typeName) is not null) return value;
        throw new InvalidCastException();
    }

    /// <summary>未指定目标时按值复制。指定存储时，托管结构体的 $clone 会原位更新已存在的值字段。</summary>
    [Jazor(Op.Import, RuntimeOp.CopyValue)]
    public static object? Clone(object? value, object? destination = null)
    {
        if (value is not null && JsRuntime.IsArray(value))
        {
            if (!JsRuntime.GetBoolean(value, "$inlineArray"))
                return JsRuntime.ArraySlice(value, 0, JsRuntime.Length(value));
            // 元素地址和 Span 都持有原数组。整体写回时必须保留它和每个元素的存储，
            // 只有独立副本需要新建数组。引用元素直接赋值，不能把引用数组也当作值复制。
            var count = JsRuntime.Length(value);
            var copy = destination ?? JsRuntime.ArrayFilled(count, null);
            var clone = JsRuntime.GetBoolean(value, "$elemIsStruct");
            JsRuntime.SetBoolean(copy, "$inlineArray", true);
            JsRuntime.SetBoolean(copy, "$elemIsStruct", clone);
            for (int i = 0; i < count; i++)
            {
                var item = JsRuntime.GetIndex(value, i);
                JsRuntime.SetIndex(copy, i, clone ? Clone(item, JsRuntime.GetIndex(copy, i)) : item);
            }
            return copy;
        }
        if (value is not null && JsRuntime.Equal(JsRuntime.TypeOf(value), "object") &&
            JsRuntime.IsNotNullish(JsRuntime.Get(value, "$clone")))
            return JsRuntime.InvokeMethod1(value, "$clone", destination);
        return value;
    }

    /// <summary>已擦除的按值回调和缓冲区对可变结构体取独立副本。引用元素（包括已有的箱）保留原身份。</summary>
    private static object? ValueArgument(object? value) =>
        JsRuntime.IsNotNullish(value) && !IsBox(value) &&
        (JsRuntime.IsNotNullish(JsRuntime.Get(value, "$clone")) || JsRuntime.GetBoolean(value, "$inlineArray"))
            ? Clone(value) : value;

    /// <summary>托管引用的 getter 借用所指值，setter 负责按具体存储的值语义写回。</summary>
    /// <remarks>调用方不能再复制一遍。字段、数组、元组和箱的 setter 各自掌握需要保留的原位置。</remarks>
    [Jazor(Op.Import, RuntimeOp.ManagedReference)]
    public static object? CreateReference(object? get, object? set)
    {
        var cell = JsRuntime.NewObject();
        JsRuntime.SetBoolean(cell, "$isRef", true);
        JsRuntime.Set(cell, "get", get);
        JsRuntime.Set(cell, "set", set);
        return cell;
    }

    /// <summary>接收存储值或托管引用。自举实现只在入口读取一次时，调用方可直接传入值。</summary>
    [Jazor(Op.Import, RuntimeOp.Dereference)]
    public static object? Deref(object? value)
        => value is not null && JsRuntime.GetBoolean(value, "$isRef")
            ? JsRuntime.InvokeMethod0(value, "get") : value;

    [Jazor(Op.Import, RuntimeOp.NewArr)]
    public static object? CreateArray(object? ctor, int length, string elemTag, object? structFactory,
        object? hostConstructor = null, bool nativeValue = false)
    {
        if (length < 0) throw new OverflowException();
        if (ctor is not null)
        {
            var array = JsRuntime.Construct(ctor, length);
            JsRuntime.Set(array, "$type", JsRuntime.Concat2(elemTag, "[]"));
            JsRuntime.Set(array, "$elementBox", elemTag);
            return array;
        }
        if (structFactory is not null)
        {
            var array = JsRuntime.ArrayFromFactory(length, structFactory);
            JsRuntime.Set(array, "$type", JsRuntime.Concat2(elemTag, "[]"));
            JsRuntime.Set(array, "$elementBox", elemTag);
            JsRuntime.SetBoolean(array, "$elemIsStruct", true);
            return array;
        }
        if (JsRuntime.Equal(elemTag, "System.Boolean"))
        {
            var array = JsRuntime.BooleanArray(length);
            JsRuntime.Set(array, "$type", "System.Boolean[]");
            JsRuntime.Set(array, "$elementBox", elemTag);
            return array;
        }
        var refArray = JsRuntime.ArrayFilled(length, null);
        JsRuntime.Set(refArray, "$type", JsRuntime.Concat2(elemTag, "[]"));
        // 联合值在 JS 中使用原始分支。它们既没有引用协变，也不能像托管结构体一样复制分支对象。
        if (nativeValue) return refArray;
        if (JsRuntime.IsNotNullish(hostConstructor)) JsRuntime.Set(refArray, "$elemHost", hostConstructor);
        JsRuntime.Set(refArray, "$elemType", elemTag);
        JsRuntime.SetBoolean(refArray, "$isRefArray", true);
        return refArray;
    }

    [Jazor(Op.Import, RuntimeOp.LdLen)]
    public static BigInt GetArrayLength(object? arr) => BigInt.From(JsRuntime.Length(EnsureNotNull(arr)));

    public static int CheckArrayIndex(object? arr, object? idx)
    {
        EnsureNotNull(arr);
        var raw = JsRuntime.ToNumber(idx);
        if (!JsRuntime.IsInteger(raw) || raw < 0 || raw >= JsRuntime.Length(arr))
            throw new IndexOutOfRangeException();
        return JsRuntime.ToInt32(raw);
    }

    [Jazor(Op.Import, RuntimeOp.LdElem)]
    public static object? GetArrayElement(object? arr, object? idx, bool cloneStruct)
    {
        var value = JsRuntime.GetIndex(arr, CheckArrayIndex(arr, idx));
        return cloneStruct ? Clone(value) : value;
    }

    [Jazor(Op.Import, RuntimeOp.StElem)]
    public static object? SetArrayElement(object? arr, object? idx, object? value, bool cloneStruct)
    {
        StoreElement(arr, CheckArrayIndex(arr, idx), cloneStruct, value);
        return null;
    }

    /// <summary>普通写入和 Array.Copy 共用目标数组的元素表示，调用方保留各自的异常类型。</summary>
    private static bool AcceptsReference(object? array, object? value)
    {
        if (JsRuntime.IsNullish(value)) return true;
        var host = JsRuntime.Get(array, "$elemHost");
        if (JsRuntime.IsNotNullish(host)) return JsRuntime.MatchesHostElement(value!, host!);
        return IsInstance(value, JsRuntime.GetText(array, "$elemType")) is not null;
    }

    private static void StoreElement(object? arr, int i, bool cloneStruct, object? value)
    {
        if (JsRuntime.GetBoolean(arr, "$isRefArray") && !AcceptsReference(arr, value))
            throw new ArrayTypeMismatchException();
        WriteElement(arr, i, cloneStruct, value);
    }

    /// <summary>完成调用方的类型和范围检查后，单元素、窗口和数组复制共享同一写回规则。</summary>
    /// <remarks>结构体元素可能正作为 this 执行。引用数组中的箱只拥有对象身份，不能作为写回目标。</remarks>
    private static void WriteElement(object? array, int index, bool copy, object? value)
    {
        if (copy) value = Clone(value, JsRuntime.GetBoolean(array, "$isRefArray") ? null : JsRuntime.GetIndex(array, index));
        JsRuntime.SetIndex(array, index, value);
    }

    [Jazor(Op.Import, RuntimeOp.LdElemA)]
    public static object? GetArrayElementReference(object? arr, object? idx, bool cloneStruct, string? expectedElementType = null)
    {
        int index = CheckArrayIndex(arr, idx);
        CheckWritableElement(arr, expectedElementType);
        return ElementRef(arr, index, cloneStruct, false);
    }

    // 协变数组可以向上读取。交出可写地址或整个可写窗口时，必须先核对实际元素类型。
    private static void CheckWritableElement(object? arr, string? expectedElementType)
    {
        if (JsRuntime.IsNotNullish(expectedElementType) && JsRuntime.GetBoolean(arr, "$isRefArray") &&
            !JsRuntime.Equal(JsRuntime.GetText(arr, "$elemType"), expectedElementType!))
            throw new ArrayTypeMismatchException();
    }

    private static unsafe object? ElementRef(object? array, int index, bool cloneStruct, bool readOnlyText)
    {
        // Span 与内联数组的取址经过擦除，复制事实仍在底层存储上。元组的每个字段则有自己的标记。
        if (!cloneStruct && !readOnlyText) cloneStruct = JsRuntime.GetBoolean(array, "$elemIsStruct");
        var get = JsRuntime.BindElement(JsRuntime.Function(&ReadElement), array, index, readOnlyText);
        var set = readOnlyText
            ? JsRuntime.Function(&RejectTextWrite)
            : JsRuntime.BindElement(JsRuntime.Function(&StoreElement), array, index, cloneStruct);
        var cell = CreateReference(get, set);
        JsRuntime.Set(cell, "$arr", array);
        JsRuntime.SetInt32(cell, "$index", index);
        return cell;
    }

    private static object? ReadElement(object? array, int index, bool readOnlyText)
        => readOnlyText ? JsRuntime.ToI32Object(JsRuntime.CharCodeAt(array, index)) : JsRuntime.GetIndex(array, index);

    private static void RejectTextWrite(object? value)
        => throw new NotSupportedException("ReadOnlySpan<char> is read-only.");
}
