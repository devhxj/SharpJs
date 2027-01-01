using SharpJs.Web;

namespace SharpJs.BCL.Contracts;

/// <summary>转发后的真实声明映像。入口程序集和 Type.Assembly 复用同一个描述对象。</summary>
internal sealed class AssemblyIdentity : IShapeObject
{
    public string Name { get; set; } = null!;
    public string FullName { get; set; } = null!;
}

/// <summary>按运行时类型标签索引的只读字典。键可以包含程序集作用域，显示名不能用于查找。</summary>
internal sealed class ReflectionTypes : IShapeObject;

/// <summary>声明和每个闭合实例各有自己的标签。只有泛型定义和构造泛型带有定义标签。</summary>
internal sealed class ReflectedType : IShapeObject
{
    public AssemblyIdentity Assembly { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string FullName { get; set; } = null!;
    public string? Namespace { get; set; }
    public string? Definition { get; set; }
    public bool ValueType { get; set; }
}

/// <summary>按程序集简单名索引嵌入资源，数组保持 ManifestResource 表的声明顺序。</summary>
internal sealed class ManifestResources : IShapeObject;

/// <summary>资源只存一份不可变的 Base64 文本。每次打开都得到独立的流和游标。</summary>
internal sealed class EmbeddedResource : IShapeObject
{
    public string Name { get; set; } = null!;
    public string Data { get; set; } = null!;
}
