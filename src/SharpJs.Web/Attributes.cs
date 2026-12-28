namespace SharpJs.Web;

/// <summary>标记在 JS 边界使用文本的枚举。成员上的 ESName 可指定包括空串在内的原始值。</summary>
[AttributeUsage(AttributeTargets.Enum, Inherited = false)]
public sealed class StringAttribute : Attribute;

/// <summary>在构造结构化记录时把该属性的可枚举自有成员展开到外层对象。</summary>
[AttributeUsage(AttributeTargets.Property, Inherited = false)]
public sealed class SpreadAttribute : Attribute;

/// <summary>嵌套宿主的全局名称从本容器之下开始，忽略容器本身与所有外层名称。</summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Interface, Inherited = false)]
public sealed class BoundaryAttribute : Attribute;

/// <summary>
/// Declares a single-expression JS primitive inline on an <c>extern</c> constructor, method, or property accessor.
/// Placeholders are 1-based (<c>__arg1</c>, <c>__arg2</c>, ...; <c>__arg1</c> is <c>this</c> for instance members),
/// matching Jazor's convention.
/// </summary>
[AttributeUsage(AttributeTargets.Method | AttributeTargets.Constructor, Inherited = false)]
public sealed class ESInlineAttribute(string template) : Attribute
{
    /// <summary>交给编译器解析的单个表达式。重复引用占位符时，实参仍只求值一次。</summary>
    public string Template { get; } = template;
}

/// <summary>
/// 声明由 JavaScript 提供实例布局的宿主类型。编译器只在核实 SharpJs.Web 映像后解释此标记。
/// </summary>
/// <remarks>原生声明在调用点投影。同一类型中的托管辅助方法仍会编译，名称查找范围由 Boundary 决定。</remarks>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Interface, Inherited = false)]
internal sealed class ESHostAttribute : Attribute
{
}

/// <summary>
/// Names a host type, module member or parameter, or preserves a WebIDL wire name.
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Interface | AttributeTargets.Enum |
    AttributeTargets.Field | AttributeTargets.Property | AttributeTargets.Parameter | AttributeTargets.Method, Inherited = false)]
public sealed class ESNameAttribute(string name) : Attribute
{
    /// <summary>JavaScript 端的实际名称，保留大小写和 WebIDL 拼写。</summary>
    public string Name { get; } = name;
}

/// <summary>Preserve an array supplied to an iterable API instead of expanding it as varargs.</summary>
[AttributeUsage(AttributeTargets.Parameter)]
internal sealed class ESPreserveAttribute : Attribute;
