using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>托管类型与数组布局按 JS 对象身份保存。宿主对象的属性不参与类型判断。</summary>
/// <remarks>已知在当前分配点新建的实例、数组、元组和枚举器在自己的私有字段中保存布局。
/// 函数、外部输入和可能已有布局的对象通过 WeakMap 关联，允许不可扩展的输入。
/// 两种查询都不读业务属性，也不触发 getter 或 Proxy 的属性陷阱。</remarks>
[SharpJs.Web.Chunk("bcl/MetadataModule.js")]
internal static class MetadataModule
{
    private static WeakMap<object, ManagedLayout>? _layouts;
    private static PrivateSlot? _instances;
    private static ManagedLayout? _empty;

    /// <summary>对象和函数按引用区分身份。基元只能使用值键，不能作为 WeakMap 的对象键。</summary>
    internal static bool HasIdentity(object? value) =>
        JsRuntime.IsNotNullish(value) && (JsRuntime.Equal(JsRuntime.TypeOf(value), "object") || CollectionModule.IsFunction(value));

    private static ManagedLayout NewLayout() => new();

    // 私有名检查只接受对象。函数和外部输入仍可查询弱表。
    private static ManagedLayout? Instance(object? value) =>
        _instances != null && value != null && JsRuntime.Equal(JsRuntime.TypeOf(value), "object")
            ? PrivateSlot.Read<ManagedLayout>(_instances, value) : null;

    private static ManagedLayout? Find(object? value) =>
        Instance(value) ?? (_layouts != null ? JsRuntime.GetIdentity(_layouts, value) : null);

    /// <summary>只读查询。外部对象和基元不会因为一次查询而被登记。</summary>
    internal static ManagedLayout Read(object? value)
    {
        if (Find(value) is { } known) return known;
        return _empty ??= NewLayout();
    }

    /// <summary>只用于尚未登记、未交付给调用方的新对象。相同对象不能重复附加私有槽。</summary>
    internal static ManagedLayout RegisterNew(object instance)
    {
        var layout = NewLayout();
        PrivateSlot.Attach(_instances ??= new PrivateSlot(), instance, layout);
        return layout;
    }

    /// <summary>仅供分配点登记和补齐闭合类型信息。共享布局的切片不会再修改源布局。</summary>
    internal static ManagedLayout Define(object? value)
    {
        if (Find(value) is { } known) return known;
        var layout = NewLayout();
        JsRuntime.SetIdentity(_layouts ??= new WeakMap<object, ManagedLayout>(), value!, layout);
        return layout;
    }

    /// <summary>登记自举工厂的闭合结果和可观察的接口。第一项始终为实际类型。</summary>
    internal static ManagedLayout TagResult(object? value, string types)
    {
        var tags = JsRuntime.SplitTags(types);
        var layout = Define(value);
        layout.TypeName = tags[0];
        layout.Types = tags;
        return layout;
    }

    /// <summary>托管实例按构造顺序登记。派生类完成基类构造后补齐实际类型和可分派接口。</summary>
    [Jazor(Op.Import, RuntimeOp.RegisterType)]
    public static void RegisterType(object instance, Array<string> types, object prototype, object? copy, string? display = null,
        Array<string>? valueFields = null)
    {
        // super() 已登记时原位补全派生类型。每个对象只初始化一次私有字段，
        // 不让短命的结构体副本逐个进入全局弱表。可变的附加信息不能在同类型实例间共享。
        var layout = Instance(instance) ?? RegisterNew(instance);
        layout.TypeName = types[0];
        layout.DisplayName = display;
        layout.Types = types;
        layout.Copy = copy;
        layout.Prototype = prototype;
        layout.ValueFields = valueFields;
    }

    /// <summary>擦除接收者的虚槽只能从登记的托管原型读取，不能触发任意宿主对象的 getter。</summary>
    internal static object? Method(object? instance, string slot)
    {
        var prototype = Read(instance).Prototype;
        return prototype is null ? null : JsRuntime.Get(prototype, slot);
    }

    /// <summary>切片和入口采纳的数组沿用源布局。目的可能是外部输入，不能假定它是新分配的实例。</summary>
    internal static void CopyLayout(object? source, object? copy)
    {
        if (Find(source) is { } layout)
            JsRuntime.SetIdentity(_layouts ??= new WeakMap<object, ManagedLayout>(), copy!, layout);
    }
}

/// <summary>仅保存运行时声明的事实。引用元素类型为空表示没有引用数组的协变写入规则。</summary>
internal sealed class ManagedLayout : IShapeObject
{
    public string TypeName { get; set; } = null!;
    public string? DisplayName { get; set; }
    public string? TypeToken { get; set; }
    public bool ValueType { get; set; }
    public bool Primitive { get; set; }
    public object? DynamicClass { get; set; }
    public object? Types { get; set; }
    public object? Copy { get; set; }
    /// <summary>浅复制需要独立存储的值字段，包含继承字段。object 字段中的箱仍保留身份。</summary>
    public Array<string>? ValueFields { get; set; }
    public TaskCompletion? Task { get; set; }
    public ValueTaskSourceBinding? TaskSource { get; set; }
    public bool SkipContext { get; set; }
    /// <summary>该续体已捕获调度器，调用包装只向其 Post。Yield 应在注册期间完成投递。</summary>
    public bool PostsToContext { get; set; }
    public object? ProducedTask { get; set; }
    public object? InnerExceptions { get; set; }
    public object? EnumMap { get; set; }
    public object? Prototype { get; set; }
    /// <summary>默认比较器的闭合元素身份。只由默认工厂登记，用户比较器始终按虚槽调用。</summary>
    public string? DefaultComparisonType { get; set; }
    public bool BuiltinStringComparer { get; set; }
    public object? KeyNormalizer { get; set; }
    /// <summary>只共享闭合的比较规则。每次枚举的键和桶仍保存在各自的索引中。</summary>
    public KeyComparison? KeyComparison { get; set; }
    public bool Tuple { get; set; }
    public object? ElementBox { get; set; }
    public string? ReferenceType { get; set; }
    public object? PrimitiveSources { get; set; }
    public object? HostConstructor { get; set; }
    public object? Dimensions { get; set; }
    public bool CopyElements { get; set; }
    /// <summary>非泛型 Array.Clear 通过实际元素的初始化器恢复 default(T)，不调用显式无参构造函数。</summary>
    public object? ElementFactory { get; set; }
    public bool NullableElement { get; set; }
    public bool InlineArray { get; set; }
    public int ByteStride { get; set; }
    public string? MemoryFormat { get; set; }
    public object? NumberElements { get; set; }
    public object? BooleanElements { get; set; }
    /// <summary>固定结构体数组的字节缓存按受影响的元素同步。仅在建立该缓存时绑定读写函数。</summary>
    public object? TransferElement { get; set; }
    public object? NativeAddress { get; set; }
    public ReinterpretedAddress? Alias { get; set; }
    /// <summary>由托管单元素引用创建的 Span 要在索引零和 GetReference 时交还同一个地址。</summary>
    public object? SingleReference { get; set; }
}
