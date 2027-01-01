namespace SharpJs.Compiler.Metadata;

internal enum HostOperation { Construct, Invoke, Read, Write, Literal, Spread }

/// <summary>按 JS 键的创建顺序写入 Shape。带 Default 的条目不消费实参，初始化器可单独填入其后的属性。</summary>
internal readonly record struct ShapeEntry(string Key, bool Spread, bool Optional, Emit.MarshalSpec? Default = null)
{
    /// <summary>在对象字面量中，只有计算键能将 __proto__ 定义为普通自有属性。</summary>
    internal bool RequiresComputedKey => Key == "__proto__";
}

/// <summary>从宿主声明投影到 JS 的调用形式。Global 为空时使用实例接收者，计算属性由实参提供键。</summary>
/// <remarks>SpreadLast 控制末尾数组是否展开，OptionalCount 只统计可省略的连续尾部参数。</remarks>
internal sealed record HostMember(HostOperation Operation, string? Global, string Name,
    bool IsComputed = false, bool SpreadLast = false, int OptionalCount = 0, int? SelfTypeParameter = null,
    IReadOnlyList<ShapeEntry>? Entries = null, string? Import = null)
{
    /// <summary>Shape 的 getter、setter 和初始化器共享同一键声明。业务键始终按字符串读写。</summary>
    internal ShapeEntry? Property { get; }
    internal HostMember(HostOperation operation, ShapeEntry property) : this(operation, null, property.Key) =>
        Property = property;

    /// <summary>仅原生宿主协议用 @@ 表示 well-known symbol。Shape 的同名字面量不能被重解释。</summary>
    internal string? WellKnownSymbol => Property == null && Name.StartsWith("@@", StringComparison.Ordinal) ? Name[2..] : null;
}
