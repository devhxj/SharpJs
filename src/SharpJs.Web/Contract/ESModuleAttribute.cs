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

    /// <summary>仅标记模块。编译器在解析入口声明时检查输出路径，缺少相对路径时报告诊断。</summary>
    public ESModuleAttribute()
    {
        Export = null;
    }

    /// <summary>指定模块路径。模块图、导入和声明文件均使用同一个路径约定。</summary>
    public ESModuleAttribute(string export)
    {
        Export = export;
    }
}
