namespace SharpJs.Compiler.Bindings;

/// <summary>绑定生产程序集的简单名，以及元数据解码器和 Roslyn 共同识别的特性全名。</summary>
/// <remarks>业务源码只声明公开的 Web 契约。内部映射由白名单生成器从固定的编译器项目读取。</remarks>
internal static class ContractNames
{
    public const string WebAssembly = "SharpJs.Web";
    public const string CoreBindingsAssembly = "SharpJs.Bindings.Core";
    public const string RuntimeAssembly = "SharpJs.Runtime";

#if NET11_0_OR_GREATER
    /// <summary>只有内部自举模块生产白名单。Web 是单独核实的 JS 平台声明映像。</summary>
    internal static IReadOnlyList<string> Producers { get; } = [CoreBindingsAssembly, RuntimeAssembly];
#endif

    private const string WebNamespace = "SharpJs.Web.";
    public const string ESModuleAttribute = WebNamespace + nameof(ESModuleAttribute);
    public const string ESNameAttribute = WebNamespace + nameof(ESNameAttribute);
    public const string StringAttribute = WebNamespace + nameof(StringAttribute);
    public const string SpreadAttribute = WebNamespace + nameof(SpreadAttribute);
    public const string BoundaryAttribute = WebNamespace + nameof(BoundaryAttribute);
    public const string ESInlineAttribute = WebNamespace + nameof(ESInlineAttribute);
    public const string ESHostAttribute = WebNamespace + nameof(ESHostAttribute);
    public const string ESPreserveAttribute = WebNamespace + nameof(ESPreserveAttribute);
}
