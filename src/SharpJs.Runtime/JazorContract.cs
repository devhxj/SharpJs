#nullable enable
using System;

namespace SharpJs.Bindings;

/// <summary>
/// Whitelist mapping strategy declared on binding types and members, aligned with Jazor's <c>Op</c>.
/// </summary>
internal enum Op
{
    /// <summary>Explicitly refuses the API with <c>SJS0009</c>.</summary>
    Discard = 0,
    /// <summary>Allows the type or member directly with native semantics.</summary>
    Allowed = 1,
    /// <summary>Maps a type to a native JS host name (e.g. <c>Array</c>, <c>Map</c>, <c>Math</c>) or remaps a member name.</summary>
    Alias = 2,
    /// <summary>Compiles a self-hosted C# method body into <c>bindings.mjs</c> and imports it on demand.</summary>
    Import = 3,
    /// <summary>Expands a single-expression template (<c>__arg1</c>, <c>__arg2</c>, ...).</summary>
    Inline = 4,
    /// <summary>Routes to a dedicated compiler handler for CIL-context-sensitive operations.</summary>
    Compile = 5,
}

/// <summary>
/// Declares a SharpJs whitelist rule on a binding type, interface, method, property, or assembly,
/// following Jazor's <c>[Jazor(Op.*)]</c> convention.
/// </summary>
[AttributeUsage(
    AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct |
    AttributeTargets.Method | AttributeTargets.Property,
    AllowMultiple = true,
    Inherited = false)]
internal sealed class JazorAttribute : Attribute
{
    /// <summary>Parameterless form equivalent to <see cref="Op.Compile"/> for built-in compiler hooks.</summary>
    public JazorAttribute()
    {
        Op = Op.Compile;
        Member = string.Empty;
    }

    /// <summary>Single-string shorthand equivalent to <see cref="Op.Inline"/>.</summary>
    public JazorAttribute(string value)
    {
        Op = Op.Inline;
        Member = string.Empty;
        Value = value;
    }

    /// <summary>Explicit form specifying the mapping <paramref name="op"/>, canonical CIL <paramref name="member"/>, and optional target or module path.</summary>
    public JazorAttribute(Op op, string member, string? value = null, string? modulePath = null)
    {
        Op = op;
        Member = member;
        Value = value;
        ModulePath = modulePath;
    }

    public Op Op { get; }
    public string Member { get; }
    public string? Value { get; }
    public string? ModulePath { get; }

    /// <summary>Optional fidelity note or explicit refusal reason for <see cref="Op.Discard"/>.</summary>
    public string? Note { get; set; }

    /// <summary>Differential case ID proving CoreCLR-vs-JS behavior (GOAL §8).</summary>
    public string? DifferentialCase { get; set; }

    /// <summary>Type whose CIL <c>initobj</c> uses this parameterless factory.</summary>
    public string? DefaultValueFor { get; set; }
}
