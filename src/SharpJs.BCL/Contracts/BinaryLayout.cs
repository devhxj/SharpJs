using SharpJs.Web;

namespace SharpJs.BCL.Contracts;

/// <summary>编译器从闭合元数据生成的只读小端存储说明。叶子提供 DataView 格式，其他节点包含字段。</summary>
/// <remarks>仅根结构体需要工厂。嵌套字段已由根 default(T) 初始化，读取只写入现有字段。</remarks>
internal sealed class BinaryLayout : IShapeObject
{
    /// <summary>本机整数用 number 参与寻址，只在 DataView 边界转为小端 64 位整数。</summary>
    internal const string NativeFormat = "NativeInt";

    public int Size { get; set; }
    public string? Format { get; set; }
    public bool Boolean { get; set; }
    /// <summary>元组按逻辑分量下标访问字段数组。物理偏移独立于分量次序。</summary>
    public bool Tuple { get; set; }
    public object? Create { get; set; }
    public SharpJs.Web.Array<BinaryMember>? Fields { get; set; }
}

/// <summary>实际 JS 字段名、相对当前节点的字节偏移和该字段的闭合布局。</summary>
internal sealed class BinaryMember : IShapeObject
{
    public string Name { get; set; } = null!;
    public int Offset { get; set; }
    public BinaryLayout Storage { get; set; } = null!;
}
