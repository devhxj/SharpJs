namespace SharpJs.Compiler.Bindings;

/// <summary>绑定生产程序集的简单名，以及元数据解码器和 Roslyn 共同识别的特性全名。</summary>
/// <remarks>三个项目链接同一份源码。用户程序集可以自行声明同名特性，不能要求引用某个特性程序集。</remarks>
internal static class ContractNames
{
    public const string WebAssembly = "SharpJs.Web";
    public const string CoreBindingsAssembly = "SharpJs.Bindings.Core";
    public const string RuntimeAssembly = "SharpJs.Runtime";

    private const string WebNamespace = "SharpJs.Web.";
    public const string BindingOp = WebNamespace + nameof(BindingOp);
    public const string ESModuleAttribute = WebNamespace + nameof(ESModuleAttribute);
    public const string ESNameAttribute = WebNamespace + nameof(ESNameAttribute);
    public const string ESInlineAttribute = WebNamespace + nameof(ESInlineAttribute);
    public const string ESHostAttribute = WebNamespace + nameof(ESHostAttribute);
    public const string ESPreserveAttribute = WebNamespace + nameof(ESPreserveAttribute);
    public const string ESBindingAttribute = WebNamespace + nameof(ESBindingAttribute);
    public const string ESBindingTypeAttribute = WebNamespace + nameof(ESBindingTypeAttribute);
    public const string RuntimeIntrinsicAttribute = "SharpJs.Runtime." + nameof(RuntimeIntrinsicAttribute);
}
