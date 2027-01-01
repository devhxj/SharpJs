using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>对象表示、装箱、托管地址和值复制。其他自举模块通过本模块访问相同的存储和身份。</summary>
[SharpJs.Web.Chunk("bcl/RuntimeModule.js")]
internal static partial class RuntimeModule
{
    /// <summary>建立同一原型的独立对象，不运行用户构造器。复制描述符不会调用用户访问器。</summary>
    [Jazor(Op.Import, RuntimeOp.MemberwiseClone, "instance object System.Object::MemberwiseClone()",
        DifferentialCase = "ShallowCopies.Copy")]
    public static object CopyInstance(object instance)
    {
        if (instance is null) throw new NullReferenceException();
        var layout = MetadataModule.Read(instance);
        if (layout.Copy != null) return Clone(instance)!;
        var result = CopyProperties(instance);
        var fields = layout.ValueFields;
        if (fields != null)
        {
            for (int i = 0; i < fields.Length; i++)
            {
                var key = fields[i];
                JsRuntime.Set(result, key, Clone(JsRuntime.Get(instance, key)));
            }
        }
        // 仅复用声明信息。任务状态、身份哈希和其他实例数据不随浅复制共享。
        var copy = MetadataModule.RegisterNew(result);
        copy.TypeName = layout.TypeName;
        copy.Types = layout.Types;
        copy.Prototype = layout.Prototype;
        copy.DisplayName = layout.DisplayName;
        copy.ValueFields = fields;
        return result;
    }

    [Snippet("Object.create(Object.getPrototypeOf(__arg1), Object.getOwnPropertyDescriptors(__arg1))")]
    private static extern object CopyProperties(object instance);

    // 同一个 T 可能存储在字符串、普通数组、TypedArray 或合成引用中。泛型参数本身无法
    // 保证以 CLR 字节布局连续存储，通用算法须通过托管元素比较。专用字节窗口仍可按位操作。
    [Jazor(Op.Inline, "generic<1> bool System.Runtime.CompilerServices.RuntimeHelpers::IsBitwiseEquatable()", "false",
        TargetAssembly = "System.Private.CoreLib", DifferentialCase = "ApplicationState.Search")]
    public static extern bool IsBitwiseEquatable();

    // 参数 T 在 JS 中已经擦除。按闭合 CIL 字段布局求值，不能用值对象的 JS 表示代替 GC 引用图。
    [Jazor(Op.Compile, RuntimeOp.ContainsManagedReferences,
        "generic<1> bool System.Runtime.CompilerServices.RuntimeHelpers::IsReferenceOrContainsReferences()",
        TargetAssembly = "System.Private.CoreLib", DifferentialCase = "MemoryWindows.References")]
    public static extern bool ContainsManagedReferences();

    // JS 没有可查询的剩余栈字节数。用一段无用户回调的非尾递归实际探测余量。
    // 预留 64 个小帧给调用者的异常构造与展开，不能根据 Error.stack 的截断长度作决定。
    private const int StackReserve = 64;
    private static int ProbeDepth(int frames) => frames == 0 ? 0 : 1 + ProbeDepth(frames - 1);

    [Jazor(Op.Import, "bool System.Runtime.CompilerServices.RuntimeHelpers::TryEnsureSufficientExecutionStack()",
        DifferentialCase = "ApplicationState.Stack")]
    public static bool TryEnsureExecutionStack()
    {
        try { return ProbeDepth(StackReserve) == StackReserve; }
        catch { return false; }
    }

    [Jazor(Op.Import, "void System.Runtime.CompilerServices.RuntimeHelpers::EnsureSufficientExecutionStack()", DifferentialCase = "language:m13-control/M13InitializerRecursion.cs")]
    public static void EnsureExecutionStack()
    {
        if (!TryEnsureExecutionStack())
            throw new InsufficientExecutionStackException(FrameworkResources.Arg_InsufficientExecutionStackException);
    }

    // JS 对象可以合法地包含 $type 和 value，读取属性甚至会触发 getter。只拆本运行时创建的盒子。
    private static object? _boxes;
    private static PrivateSlot? _references;
    private static ReferenceLocation? _anonymous;

    /// <summary>只检查引用单元自己的私有槽。宿主的原型、同名属性或代理不能伪造位置。</summary>
    internal static ReferenceLocation? Location(object? value) =>
        _references != null && value != null && JsRuntime.Equal(JsRuntime.TypeOf(value), "object")
            ? PrivateSlot.Read<ReferenceLocation>(_references, value) : null;

    internal static bool IsReference(object? value) => Location(value) != null;

    /// <summary>只承认由 Box 登记的对象。动态运算、格式化和原生参数投影共享这一身份判断。</summary>
    internal static bool IsBox(object? value) => _boxes != null && JsRuntime.HasKey(_boxes, value);

    /// <summary>托管运算取箱内存储，保留 char 的码元、枚举的底层值以及结构体本身。</summary>
    internal static object? Payload(object? value) => IsBox(value) ? ReadBox(value) : value;

    [Jazor(Op.Import, RuntimeOp.Box)]
    public static object? Box(string typeName, object? value, bool isValueType)
    {
        if (!isValueType) return value;
        // A generated struct already carries its closed type, interface tags
        // and dispatch prototype. The fresh copy is the box. Mutations via
        // two interface references share this copy, never the source local.
        object? boxed;
        if (value is not null && JsRuntime.IsNotNullish(MetadataModule.Read(value).Copy))
            boxed = Clone(value);
        else
        {
            boxed = JsRuntime.NewObject();
            MetadataModule.RegisterNew(boxed).TypeName = typeName;
            JsRuntime.Set(boxed, "value", Clone(value));
        }
        // 元组等自带复制操作的值也会装箱。经 object 调用比较和散列时仍要识别这些值。
        MarkBox(boxed);
        return boxed;
    }

    /// <summary>分配与跨 Worker 恢复使用同一份箱身份，避免根据业务字段推断装箱。</summary>
    internal static void MarkBox(object? boxed) => JsRuntime.SetAdd(_boxes ??= JsRuntime.NewWeakSet(), boxed);

    internal static bool IsReferenceArray(object? value) => MetadataModule.Read(value).ReferenceType is not null;

    /// <summary>原生实参使用 JS 基元。托管结构体和普通 JS 对象保留原来的身份。</summary>
    [Jazor(Op.Import, RuntimeOp.HostValue)]
    public static object? HostValue(object? value)
    {
        if (_boxes == null) return value;
        if (IsReferenceArray(value))
            return ProjectArray(value!, new WeakMap<object, object>());
        return HostScalar(value);
    }

    internal static object? HostScalar(object? value)
    {
        if (!IsBox(value)) return value;
        if (JsRuntime.IsNotNullish(MetadataModule.Read(value).Copy)) return value;
        var payload = JsRuntime.Get(value, "value");
        var tag = MetadataModule.Read(value).TypeName;
        if (JsRuntime.Equal(tag, "System.Boolean")) return JsRuntime.LiftBool(JsRuntime.Truthy(payload));
        if (JsRuntime.Equal(tag, "System.Char")) return CharacterString(payload);
        if (JsRuntime.Equal(tag, "System.UInt32")) return JsRuntime.UnsignedNumber(payload);
        if (JsRuntime.Equal(tag, "System.UInt64")) return NumericModule.UnsignedWide(payload);
        if (JsRuntime.Equal(tag, "System.UIntPtr")) return JsRuntime.RawNumber(BigInt.ToNumber(NumericModule.UnsignedWide(payload)));
        return payload;
    }

    /// <summary>只复制需要替换元素的数组。先记住正在构造的副本，环与重复引用都回到同一个结果。</summary>
    private static object ProjectArray(object values, WeakMap<object, object> visited)
    {
        if (JsRuntime.GetIdentity(visited, values) is { } known) return known;
        var projected = JsRuntime.NewArray()!;
        JsRuntime.SetIdentity(visited, values, projected);
        bool changed = false;
        for (int i = 0; i < JsRuntime.Length(values); i++)
        {
            var item = JsRuntime.GetIndex(values, i);
            var native = IsReferenceArray(item) ? ProjectArray(item!, visited) : HostScalar(item);
            if (!JsRuntime.StrictEquals(item, native)) changed = true;
            JsRuntime.Push(projected, native);
        }
        if (changed) return projected;
        JsRuntime.SetIdentity(visited, values, values);
        return values;
    }

    /// <summary>动态 params 数组仍由调用方持有，展开和整包传入使用相同的无损投影。</summary>
    [Jazor(Op.Import, RuntimeOp.HostArguments)]
    public static object? HostArguments(object? values) => HostValue(values);

    /// <summary>目标必须是当前运行时创建的箱。先检查身份，以免读取原生对象上同名的 getter。</summary>
    internal static bool IsBoxOf(object? value, string typeName) =>
        IsBox(value) && JsRuntime.Equal(MetadataModule.Read(value).TypeName, typeName);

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

    internal static object? ReadBox(object? box) => JsRuntime.IsNotNullish(MetadataModule.Read(box).Copy)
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
        if (JsRuntime.IsNotNullish(MetadataModule.Read(box).Copy))
            Clone(value, box);
        else
            JsRuntime.Set(box, "value", Clone(value, JsRuntime.Get(box, "value")));
    }

    /// <summary>复杂接收者只求值一次。先按调用顺序取得实例和源值，写入时再读取目标字段的当前存储。</summary>
    [Jazor(Op.Import, RuntimeOp.StoreStructField)]
    public static void StoreStructField(object? instance, string field, object? value) =>
        JsRuntime.Set(instance, field, Clone(value, JsRuntime.Get(instance, field)));

    [Jazor(Op.Import, RuntimeOp.UnboxAny)]
    public static object? UnboxAny(object? value, string typeName, bool isValueType, object? primitiveSources = null) =>
        isValueType ? Clone(UnboxValue(value, typeName)) : CastClass(value, typeName, primitiveSources);

    [Jazor(Op.Import, RuntimeOp.IsInst)]
    public static object? IsInstance(object? value, string typeName, object? primitiveSources = null)
    {
        if (JsRuntime.IsNullish(value)) return null;
        if (JsRuntime.Equal(typeName, "System.Object")) return value;
        if (JsRuntime.Equal(typeName, "System.ValueType") && IsBox(value)) return value;
        if (JsRuntime.Equal(typeName, "System.Enum") && IsBox(value) &&
            JsRuntime.IsNotNullish(MetadataModule.Read(value).EnumMap)) return value;
        if (JsRuntime.Equal(typeName, "System.Type") &&
            JsRuntime.Equal(MetadataModule.Read(value).TypeName, "System.RuntimeType")) return value;
        var layout = MetadataModule.Read(value);
        // 字符串以 JS 原语传递，其他基元只承认由托管运行时创建的箱。接口集合由闭合元数据给出。
        var text = JsRuntime.Equal(JsRuntime.TypeOf(value), "string");
        if (JsRuntime.IsNotNullish(primitiveSources) && (text || IsBox(value)) &&
            JsRuntime.ArrayIncludes(primitiveSources, text ? StringTypeName :
                layout.EnumMap != null ? "System.Enum" : layout.TypeName)) return value;
        if (text) return JsRuntime.Equal(typeName, StringTypeName) ? value : null;
        if (layout.Task != null &&
            JsRuntime.Equal(typeName, "System.Threading.Tasks.Task"))
            return value;
        if (layout.ReferenceType != null && layout.Dimensions == null &&
            JsRuntime.Equal(typeName, "System.Object[]"))
            return value;
        if (CollectionModule.IsArrayCarrier(value) && ArrayModule.MatchesArrayInterface(typeName)) return value;
        var types = layout.Types;
        if (types is not null && JsRuntime.ArrayIncludes(types, typeName)) return value;
        return JsRuntime.Equal(layout.TypeName, typeName) ? value : null;
    }

    [Jazor(Op.Import, RuntimeOp.CastClass)]
    public static object? CastClass(object? value, string typeName, object? primitiveSources = null)
    {
        if (JsRuntime.IsNullish(value)) return null;
        if (IsInstance(value, typeName, primitiveSources) is not null) return value;
        throw new InvalidCastException();
    }

    /// <summary>未指定目标时按值复制。指定存储时，托管结构体的复制函数会原位更新已存在的值字段。</summary>
    [Jazor(Op.Import, RuntimeOp.CopyValue)]
    public static object? Clone(object? value, object? destination = null)
    {
        if (value is null || !JsRuntime.Equal(JsRuntime.TypeOf(value), "object")) return value;
        var source = MetadataModule.Read(value);
        // 托管结构体和元组登记自己的复制函数。只有没有复制函数的数组需要区分实际存储。
        if (source.Copy is { } copier) return JsRuntime.Invoke2(copier, value, destination);
        if (!JsRuntime.IsArray(value) || JsRuntime.Equal(source.TypeName, DecimalLayout.TypeName)) return value;
        if (!source.InlineArray) return JsRuntime.ArraySlice(value, 0, JsRuntime.Length(value));

        // 元素地址和 Span 都持有原数组。整体写回时必须保留它和每个元素的存储，
        // 只有独立副本需要新建数组。引用元素直接赋值，不能把引用数组也当作值复制。
        var count = JsRuntime.Length(value);
        var copy = destination ?? JsRuntime.ArrayFilled(count, null);
        var clone = source.CopyElements;
        // 目标可能已有布局。复制路径不负责创建实例私有槽，单纯的按值读取也无需引入槽构造器。
        var target = MetadataModule.Define(copy);
        target.InlineArray = true;
        target.CopyElements = clone;
        for (int i = 0; i < count; i++)
        {
            var item = JsRuntime.GetIndex(value, i);
            JsRuntime.SetIndex(copy, i, clone ? Clone(item, JsRuntime.GetIndex(copy, i)) : item);
        }
        return copy;
    }

    /// <summary>已擦除的按值回调和缓冲区对可变结构体取独立副本。引用元素（包括已有的箱）保留原身份。</summary>
    internal static object? ValueArgument(object? value)
    {
        if (JsRuntime.IsNullish(value) || IsBox(value)) return value;
        var layout = MetadataModule.Read(value);
        return JsRuntime.IsNotNullish(layout.Copy) || layout.InlineArray ? Clone(value) : value;
    }

    /// <summary>托管引用的 getter 借用所指值，setter 负责按具体存储的值语义写回。</summary>
    /// <remarks>调用方不能再复制一遍。字段、数组、元组和箱的 setter 各自掌握需要保留的原位置。</remarks>
    [Jazor(Op.Import, RuntimeOp.ManagedReference)]
    public static object? CreateReference(object? get, object? set) =>
        ReferenceCell(get, set, _anonymous ??= new ReferenceLocation());

    private static object ReferenceCell(object? get, object? set, ReferenceLocation location)
    {
        var cell = JsRuntime.NewObject();
        // 普通引用共享只读标记，身份仍由 cell 区分。字段位置直接放入同一个槽，
        // 避免每次取址都要为短命单元另外分配完整的 ManagedLayout 并登记到弱表。
        PrivateSlot.Attach(_references ??= new PrivateSlot(), cell, location);
        JsRuntime.Set(cell, "get", get);
        JsRuntime.Set(cell, "set", set);
        return cell;
    }

    /// <summary>在地址可比较的程序中记录字段位置或结构体接收者。不同方法取得的引用可以指向同一位置。</summary>
    /// <remarks>单元持有位置，不读写业务对象，也不在所有者上缓存已失效的闭包。</remarks>
    [Jazor(Op.Import, RuntimeOp.ManagedStorageReference)]
    public static object CreateStorageReference(object owner, string? name, object? get, object? set) =>
        ReferenceCell(get, set, new ReferenceLocation { Owner = owner, FieldName = name });

    /// <summary>接收存储值或托管引用。自举实现只在入口读取一次时，调用方可直接传入值。</summary>
    [Jazor(Op.Import, RuntimeOp.Dereference)]
    public static object? Deref(object? value)
        => IsReference(value)
            ? JsRuntime.InvokeMethod0(value, "get") : value;

    /// <summary>Returns a non-null object reference or throws the CLR null-reference exception.</summary>
    [Jazor(Op.Import, RuntimeOp.NullCheck)]
    public static object? EnsureNotNull(object? value)
    {
        if (value is null)
            throw new NullReferenceException();
        return value;
    }

    /// <summary>用于具有唯一 JS 基元表示的值。实例接收者可能是托管地址，右操作数已按值传入。</summary>
    internal static bool ScalarEquals(object? receiver, object? value) => JsRuntime.StrictEquals(Deref(receiver), value);

    /// <summary>同一字符串或 BigInt 也可以表示其他类型，object 重载须先核实真实的箱。</summary>
    internal static bool ScalarEqualsObject(object? receiver, object? other, string tag)
    {
        var value = Deref(receiver);
        return IsBoxOf(other, tag) && JsRuntime.StrictEquals(value, ReadBox(other));
    }
}

/// <summary>私有引用槽中的位置。字段使用最终存储名，结构体 this 只有所有者，普通引用两者都为空。</summary>
internal sealed class ReferenceLocation : IShapeObject
{
    public object? Owner { get; init; }
    public string? FieldName { get; init; }
}
