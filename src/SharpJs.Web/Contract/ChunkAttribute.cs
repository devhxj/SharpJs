namespace SharpJs.Web;

/// <summary>将静态类声明为 ECMAScript 模块，公开静态成员作为模块导出。</summary>
/// <remarks>编译器按元数据全名 <c>SharpJs.Web.ChunkAttribute</c> 识别声明，
/// 从 <see cref="Export"/> 读取输出路径，无需加载特性所在的程序集。</remarks>
[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public sealed class ChunkAttribute : Attribute
{
    /// <summary>模块相对路径。无参构造时为 <see langword="null"/>。</summary>
    public string? Export { get; }

    /// <summary>仅标记模块。编译器在解析入口声明时检查输出路径，缺少相对路径时报告诊断。</summary>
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
