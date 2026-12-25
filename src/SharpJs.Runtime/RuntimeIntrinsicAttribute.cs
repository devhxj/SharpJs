namespace SharpJs.Runtime;

/// <summary>Associates a CIL operation with its implementation in this assembly.</summary>
[AttributeUsage(AttributeTargets.Method, AllowMultiple = true, Inherited = false)]
internal sealed class RuntimeIntrinsicAttribute(RuntimeOp operation) : Attribute
{
    public RuntimeOp Operation { get; } = operation;
    public string? Binds { get; set; }
    public string? DefaultValueFor { get; set; }
    /// <summary>Pass default(T) for this type parameter to a unary default factory.</summary>
    public int DefaultArgumentIndex { get; set; } = -1;
    public string? DifferentialCase { get; set; }
}
