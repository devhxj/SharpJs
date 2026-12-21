namespace ECMAScript;

/// <summary>
/// Marks a type whose declaration is emitted as an ECMAScript module.
/// 标记其声明会作为 ECMAScript 模块产物发出的类型。
/// </summary>
/// <remarks>
/// Stand-in with the same full name (<c>ECMAScript.ECMAScriptModuleAttribute</c>), shape and constructors as the
/// attribute in Jazor (used as the contract reference). Disguiser matches attributes by full name and never loads
/// the defining assembly (GOAL §4.1), so corpora compiled against this stand-in behave identically with any matching attribute assembly.
/// </remarks>
[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public sealed class ECMAScriptModuleAttribute : Attribute
{
    /// <summary>Gets the output module specifier, or <see langword="null"/> when none was supplied.</summary>
    public string? Export { get; }

    public ECMAScriptModuleAttribute()
    {
        Export = null;
    }

    public ECMAScriptModuleAttribute(string export)
    {
        Export = export;
    }
}
