namespace SharpJs.Web;

/// <summary>标记在 JS 边界使用文本的枚举。成员上的 <see cref="WireAttribute"/> 可指定包括空串在内的原始值。</summary>
[AttributeUsage(AttributeTargets.Enum, Inherited = false)]
public sealed class StringAttribute : Attribute;

/// <summary>将纯数据引用类型声明为 JavaScript 普通对象。实现 <see cref="IShapeObject"/> 具有相同效果。</summary>
/// <remarks>公开自动属性使用原名或 <see cref="WireAttribute"/> 指定的键。构造器只应传递或存入实参。
/// 依赖托管原型或类型身份的操作无法在普通对象上保真，编译器会报告冲突。</remarks>
[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public sealed class ShapeAttribute : Attribute;

/// <summary>在构造 <see cref="ShapeAttribute"/> 值对象时把该属性的可枚举自有成员展开到外层对象。</summary>
[AttributeUsage(AttributeTargets.Property, Inherited = false)]
public sealed class SpreadAttribute : Attribute;

/// <summary>为 <c>extern</c> 构造器、方法或属性访问器声明单个 JavaScript 表达式。</summary>
/// <param name="template">占位符从 <c>__arg1</c> 开始。实例方法和访问器将接收者放在首位，
/// 构造器和静态方法从首个显式实参开始。</param>
[AttributeUsage(AttributeTargets.Method | AttributeTargets.Constructor, Inherited = false)]
public sealed class SnippetAttribute(string template) : Attribute
{
    /// <summary>交给编译器解析的单个表达式。重复引用占位符时，实参仍只求值一次。</summary>
    public string Template { get; } = template;
}

/// <summary>在 SharpJs.Web 最外层宿主声明上标记原生作用域和 JS 名称的起点。</summary>
/// <remarks>编译器只在已核实的 SharpJs.Web 程序集中解析宿主作用域。嵌套的原生声明沿声明链共用此根。
/// 路径包含根自身的 <see cref="WireAttribute"/> 名称。
/// 枚举和记录保留各自的表示，托管辅助方法仍按其 CIL 编译。</remarks>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Interface, Inherited = false)]
public sealed class RealmAttribute : Attribute;

/// <summary>指定宿主类型、成员或参数的 JavaScript 名称，也可指定模块导出名和枚举文本。</summary>
/// <param name="name">保留原始拼写。枚举项可用 <c>[Wire("")]</c> 显式指定空串。</param>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Interface | AttributeTargets.Enum |
    AttributeTargets.Field | AttributeTargets.Property | AttributeTargets.Parameter | AttributeTargets.Method, Inherited = false)]
public sealed class WireAttribute(string name) : Attribute
{
    /// <summary>JavaScript 端的实际名称，保留大小写和 WebIDL 拼写。</summary>
    public string Name { get; } = name;
}

/// <summary>使宿主方法的末尾 <c>params</c> 数组作为单个实参传入。</summary>
/// <remarks>仅在 SharpJs.Web 原生调用中生效。例如 <c>Promise.all</c> 接收一个可迭代对象。</remarks>
[AttributeUsage(AttributeTargets.Parameter)]
public sealed class PackAttribute : Attribute;
