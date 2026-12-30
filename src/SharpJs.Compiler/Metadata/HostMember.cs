namespace SharpJs.Compiler.Metadata;

internal enum HostOperation { Construct, Invoke, Read, Write, Literal, Spread, ReadOptional, WriteOptional }

/// <summary>按构造参数顺序写入 Shape。尾部带 Default 的条目来自未显式赋值的自动属性，不消费实参。</summary>
internal readonly record struct ShapeEntry(string Key, bool Spread, bool Optional, Emit.MarshalSpec? Default = null);

/// <summary>从宿主声明投影到 JS 的调用形式。Global 为空时使用实例接收者，计算属性由实参提供键。</summary>
/// <remarks>SpreadLast 控制末尾数组是否展开，OptionalCount 只统计可省略的连续尾部参数。</remarks>
internal sealed record HostMember(HostOperation Operation, string? Global, string Name,
    bool IsComputed = false, bool SpreadLast = false, int OptionalCount = 0, int? SelfTypeParameter = null,
    IReadOnlyList<ShapeEntry>? Entries = null, string? Import = null);
