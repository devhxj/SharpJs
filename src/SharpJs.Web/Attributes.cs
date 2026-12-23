namespace SharpJs.Web;

/// <summary>
/// Declares a single-expression JS primitive inline on an <c>extern</c> constructor, method, or property accessor.
/// Placeholders are 1-based (<c>__arg1</c>, <c>__arg2</c>, ...; <c>__arg1</c> is <c>this</c> for instance members),
/// matching Jazor's convention.
/// </summary>
[AttributeUsage(AttributeTargets.Method | AttributeTargets.Constructor, Inherited = false)]
public sealed class ESInlineAttribute(string template) : Attribute
{
    public string Template { get; } = template;
}

/// <summary>
/// Marks a pure-<c>extern</c> JavaScript host projection type in <c>SharpJs.Web</c>.
/// Reachability and the emitter skip host projection types automatically without hardcoded compiler lists.
/// </summary>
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
    public string Name { get; } = name;
}

/// <summary>Preserve an array supplied to an iterable API instead of expanding it as varargs.</summary>
[AttributeUsage(AttributeTargets.Parameter)]
internal sealed class ESPreserveAttribute : Attribute;
