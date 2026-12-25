using System.Reflection.Metadata;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Bindings;

/// <summary>生成器从 CoreLib 提取的异常继承链、默认消息及各参数位置。-1 表示此重载缺少该参数。</summary>
internal sealed record ExceptionConstructor(System.Collections.Immutable.ImmutableArray<string> Types,
    string DefaultMessage, int MessageIndex, int InnerIndex, int ParameterIndex);

/// <summary>查表命中也可能是显式拒绝，此时不能回退到框架方法体。</summary>
public enum BindingStatus
{
    Bound,
    Refused,
}

/// <summary>Points a <see cref="BindingEntry"/> to a self-hosted C# static method compiled by SharpJs into <c>bindings.mjs</c>.</summary>
public sealed record SelfHostedBinding(
    LoadedAssembly Assembly,
    MethodDefinitionHandle Handle,
    int Token,
    string ExportName,
    string SourceName = "");

/// <summary>
/// One JS primitive, inline/alias template, refused marker, or self-hosted C# binding entry in the live table (GOAL §8, §5.3).
/// Keys are full API signatures. CI hard rule: every <see cref="BindingStatus.Bound"/> row in the default primitive table
/// and core binding assembly must reference a differential case step verifying its CoreCLR-vs-Node behavior.
/// </summary>
public sealed record BindingEntry(
    string FullSignature,
    string RuntimeExport,
    string RuntimeCode,
    string FidelityNote,
    string DifferentialCase = "",
    BindingStatus Status = BindingStatus.Bound,
    string[]? HelperDependencies = null,
    SelfHostedBinding? SelfHosted = null,
    BindingKind Kind = BindingKind.Import,
    string? InlineTemplate = null)
{
    internal string? OriginalRuntimeExport { get; init; }
    internal string? DefaultValueFor { get; init; }
    internal Ir.RuntimeOp? CompileOperation { get; init; }
    internal ExceptionConstructor? ExceptionConstructor { get; init; }
}
