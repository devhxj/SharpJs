namespace SharpJs.Runtime;

/// <summary>Associates a CIL operation with its implementation in this assembly.</summary>
[AttributeUsage(AttributeTargets.Method, Inherited = false)]
internal sealed class RuntimeIntrinsicAttribute(RuntimeOp operation) : Attribute
{
    public RuntimeOp Operation { get; } = operation;
    public string? Binds { get; set; }
    public string? DefaultValueFor { get; set; }
    public string? DifferentialCase { get; set; }
}
