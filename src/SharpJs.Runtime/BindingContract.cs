#nullable enable
using System;

namespace SharpJs.Web;

/// <summary>
/// Internal producer contract shared by the runtime and BCL binding modules.
/// <see cref="Import"/> compiles a self-hosted C# method body into <c>bindings.mjs</c>;
/// <see cref="Inline"/> expands a single stable expression template (<c>__arg1</c>, <c>__arg2</c>, ...);
/// <see cref="Alias"/> remaps directly to a native JS callee/member name (e.g. <c>Math.sqrt</c>);
/// <see cref="Discard"/> explicitly refuses the API with <c>SJS0009</c>.
/// </summary>
internal enum BindingOp
{
    Import = 0,
    Inline = 1,
    Alias = 2,
    Discard = 3,
}

[AttributeUsage(AttributeTargets.Method, AllowMultiple = true, Inherited = false)]
internal sealed class ESBindingAttribute : Attribute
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
    /// <summary>Type whose CIL initobj uses this parameterless factory.</summary>
    public string? DefaultValueFor { get; set; }
}

[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct, AllowMultiple = true, Inherited = false)]
internal sealed class ESBindingTypeAttribute(string fullTypeName) : Attribute
{
    public string FullTypeName { get; } = fullTypeName;
    public string? Alias { get; set; }
}
