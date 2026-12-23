namespace SharpJs.Web;

/// <summary>
/// Marks a type whose declaration is emitted as an ECMAScript module.
/// 标记其声明会作为 ECMAScript 模块产物发出的类型。
/// </summary>
/// <remarks>
/// Independent contract attribute (<c>SharpJs.Web.ESModuleAttribute</c>) inspired by Jazor's <c>[ECMAScriptModule]</c>.
/// SharpJs matches attributes by full name and never loads the defining assembly (GOAL §4.1).
/// </remarks>
[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public sealed class ESModuleAttribute : Attribute
{
    /// <summary>Gets the output module specifier, or <see langword="null"/> when none was supplied.</summary>
    public string? Export { get; }

    public ESModuleAttribute()
    {
        Export = null;
    }

    public ESModuleAttribute(string export)
    {
        Export = export;
    }
}
