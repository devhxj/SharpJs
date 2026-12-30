namespace SharpJs.Compiler.Bindings;

/// <summary>绑定生产程序集的简单名，以及元数据解码器和 Roslyn 共同识别的特性全名。</summary>
/// <remarks>业务源码只声明公开的 Web 契约。内部映射由白名单生成器从固定的编译器项目读取。</remarks>
internal static class ContractNames
{
    public const string WebAssembly = "SharpJs.Web";
    private const string WebNamespace = "SharpJs.Web.";
    public const string ChunkAttribute = WebNamespace + nameof(ChunkAttribute);
    public const string WireAttribute = WebNamespace + nameof(WireAttribute);
    public const string StringAttribute = WebNamespace + nameof(StringAttribute);
    public const string ShapeAttribute = WebNamespace + nameof(ShapeAttribute);
    public const string IShapeObject = WebNamespace + nameof(IShapeObject);
    public const string SpreadAttribute = WebNamespace + nameof(SpreadAttribute);
    public const string SnippetAttribute = WebNamespace + nameof(SnippetAttribute);
    public const string RealmAttribute = WebNamespace + nameof(RealmAttribute);
    public const string PackAttribute = WebNamespace + nameof(PackAttribute);
}
