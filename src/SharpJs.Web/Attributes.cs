namespace SharpJs.Web;

/// <summary>
/// Declarative binding strategy absorbed from Jazor's <c>Op</c> vocabulary:
/// <see cref="Import"/> compiles a self-hosted C# method body into <c>__bindings.js</c>;
/// <see cref="Inline"/> expands a single stable expression template (<c>__arg1</c>, <c>__arg2</c>, ...);
/// <see cref="Alias"/> remaps directly to a native JS callee/member name (e.g. <c>Math.sqrt</c>);
/// <see cref="Discard"/> explicitly refuses the API with <c>SJS0009</c>.
/// </summary>
public enum BindingOp
{
    Import = 0,
    Inline = 1,
    Alias = 2,
    Discard = 3,
}

[AttributeUsage(AttributeTargets.Method, Inherited = false)]
public sealed class ESImportAttribute(string module, string name) : Attribute
{
    public string Module { get; } = module;
    public string Name { get; } = name;
}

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

[AttributeUsage(AttributeTargets.Method, AllowMultiple = true, Inherited = false)]
public sealed class ESBindingAttribute : Attribute
{
    public ESBindingAttribute(string fullSignature)
    {
        Op = BindingOp.Import;
        FullSignature = fullSignature;
    }

    public ESBindingAttribute(BindingOp op, string fullSignature, string? target = null)
    {
        Op = op;
        FullSignature = fullSignature;
        Target = target;
    }

    public BindingOp Op { get; }
    public string FullSignature { get; }
    public string? Target { get; }
    public string? FidelityNote { get; set; }
    public string? DifferentialCase { get; set; }
}

[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct, AllowMultiple = true, Inherited = false)]
public sealed class ESBindingTypeAttribute(string fullTypeName) : Attribute
{
    public string FullTypeName { get; } = fullTypeName;
}

/// <summary>
/// Marks a pure-<c>extern</c> JavaScript host projection type in <c>SharpJs.Web</c> (or external host packages).
/// Reachability and the emitter skip host projection types automatically without hardcoded compiler lists.
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Interface, Inherited = false)]
public sealed class ESHostAttribute : Attribute
{
}

/// <summary>
/// Preserves the wire name of a WebIDL enum member, dictionary property, or callback member.
/// </summary>
[AttributeUsage(AttributeTargets.Enum | AttributeTargets.Field | AttributeTargets.Property | AttributeTargets.Parameter, Inherited = false)]
public sealed class ESNameAttribute(string name) : Attribute
{
    public string Name { get; } = name;
}
