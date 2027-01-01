using System.Reflection.Metadata;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Bindings;

/// <summary>绑定适用的元数据范围。内置框架成员和编译器合成的语言协议各自验证目标来源。</summary>
internal enum BindingScope { Explicit, Framework, CompilerGenerated }

/// <summary>生成器从 CoreLib 提取的异常继承链、默认消息及各参数位置。-1 表示此重载缺少该参数。</summary>
internal sealed record ExceptionConstructor(System.Collections.Immutable.ImmutableArray<string> Types,
    string? DefaultMessage, int MessageIndex, int InnerIndex, int ParameterIndex);

/// <summary>查表命中也可能是显式拒绝，此时不能回退到框架方法体。</summary>
public enum BindingStatus
{
    Bound,
    Refused,
}

/// <summary>指向当前映像内的自举方法。路径和导出名跟随生产者声明，调用方只分配本地别名。</summary>
public sealed record SelfHostedBinding(
    LoadedAssembly Assembly,
    MethodDefinitionHandle Handle,
    int Token,
    string ExportName,
    string ModulePath,
    string SourceName = "")
{
    /// <summary>仅构建时核实的自举映像可以参与依赖内置表示约定的结构恢复。</summary>
    internal bool IsBuiltIn { get; init; }
    internal ProducerMethod? Definition { get; init; }
}

/// <summary>由完整 CIL 签名索引的基础适配或限制。Import 的实现必须来自当前映像。</summary>
public sealed record BindingEntry(
    string FullSignature,
    string RuntimeExport,
    string FidelityNote,
    string DifferentialCase = "",
    SelfHostedBinding? SelfHosted = null,
    BindingKind Kind = BindingKind.Import,
    string? InlineTemplate = null)
{
    /// <summary>只有显式 Reject 会阻断基础调用。</summary>
    public BindingStatus Status => Kind == BindingKind.Reject ? BindingStatus.Refused : BindingStatus.Bound;
    internal BindingScope Scope { get; init; }
    /// <summary>内部声明限定的目标程序集简单名，按转发后的元数据身份核对。</summary>
    public string? TargetAssembly { get; init; }
    /// <summary>自举方法在原操作数之后接收的附加信息。用户虚槽始终使用原签名。</summary>
    internal ImportArguments ExtraArguments { get; init; }
    /// <summary>声明方提供的工厂结果定义。即使返回类型是接口，类型图和单例缓存仍使用该定义。</summary>
    internal string? ResultDefinition { get; init; }
    internal ComparisonArgument? Comparison { get; init; }
    internal int? OutDefault { get; init; }
    /// <summary>声明要求 IEnumerable&lt;T&gt; 且实现按 JS 迭代协议消费的形参，不包括接收者。</summary>
    internal System.Collections.Immutable.ImmutableArray<int> SequenceArguments { get; init; } = [];

    /// <summary>生成器核对开放签名。可达性与调用验证按同一来源构造闭合的返回、输入元素或输出默认值。</summary>
    internal TypeInfo? DefaultArgumentType(TypeInfo result, System.Collections.Immutable.ImmutableArray<TypeInfo> parameters,
        TypeInfo? receiver = null) =>
        ExtraArguments.Payload == ImportPayload.ResultDefault ? ResultStorage(result) :
        ExtraArguments.Payload == ImportPayload.ElementDefault ? (receiver ?? parameters[0]).Args[0] :
        OutDefault is { } index && TypeShapeInfo.IsByReference(parameters[index], out var element) ? element : null;

    /// <summary>引用返回值的初始化与复制均针对引用所指的值，引用本身不能按值复制。</summary>
    internal static TypeInfo ResultStorage(TypeInfo result) =>
        TypeShapeInfo.IsByReference(result, out var value) ? value : result;
    /// <summary>以原始 CIL 栈表示传给运行时，选定接收者前不转换参数。</summary>
    internal bool RawStack { get; init; }
    internal string? DefaultValueFor { get; init; }
    internal RuntimeOp? RuntimeOperation { get; init; }
    internal ExceptionConstructor? ExceptionConstructor { get; init; }
}
