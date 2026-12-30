namespace SharpJs.Web;

/// <summary>将静态类声明为生成的 ECMAScript 模块或外部模块的导入声明。</summary>
/// <remarks>无参声明按命名空间和源文件生成路径，需要匹配的 Portable PDB。
/// 显式输出路径和外部导入说明符互斥。</remarks>
[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public sealed class ChunkAttribute : Attribute
{
    /// <summary>模块相对路径。无参构造时为 <see langword="null"/>。</summary>
    public string? Export { get; }

    /// <summary>外部 ESM 说明符。包名交给宿主解析，<c>./</c> 路径相对输出根目录。</summary>
    /// <remarks>只声明静态 extern 方法和只读属性，按需导入。成员上的 <see cref="WireAttribute"/>
    /// 指定导出名，例如 <c>[Wire("default")]</c>。声明自身不生成文件。</remarks>
    public string? Import { get; set; }

    /// <summary>使用源文件确定输出模块。设置 <see cref="Import"/> 时声明外部模块。</summary>
    public ChunkAttribute()
    {
        Export = null;
    }

    /// <summary>指定模块路径。模块图、导入和声明文件均使用同一个路径约定。</summary>
    public ChunkAttribute(string export)
    {
        Export = export;
    }
}
