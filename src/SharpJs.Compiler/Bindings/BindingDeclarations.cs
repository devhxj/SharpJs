using System.Reflection.Metadata;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Bindings;

/// <summary>基础实现与显式限制。改写声明及其排除项只在优化索引中表示。</summary>
public enum BindingKind { Import, Inline, Alias, Compile, Reject }

/// <summary>生成器按目标和实现签名解析的载体。闭合调用方不再组合或猜测可选标志。</summary>
internal enum ImportPayload
{
    None, Sequence, ResultDefault, ElementDefault, ResultType, ArrayFactory, GenericVector, AsyncArrayFactory,
    ArrayElement, ProjectValue, FormatValue, ResultFactory, PrimitiveReceiver, ValueTaskSource, TaskContinuation,
    ReferenceStorage, BinaryStorage, DeclaringStorage, GenericEnum, EntryAssembly, ReflectionTypes, ManifestResources, TaskResult,
    SequenceConstructor
}

/// <summary>声明对应的参数布局。验证、可达性和优化共用相同的比较操作及尾部参数数量。</summary>
internal readonly record struct ImportArguments(ImportPayload Payload = default, ComparisonUse Comparison = default,
    ComparerUse Comparer = default)
{
    internal bool RequiresComparison => Comparison != ComparisonUse.None;
    internal bool RequiresOrdering => Comparison == ComparisonUse.Ordering;
    internal bool RequiresEquality => Comparison is ComparisonUse.Equality or ComparisonUse.Key or
        ComparisonUse.ArrayEquality or ComparisonUse.ArrayKey;
    internal bool RequiresHash => Comparison is ComparisonUse.Hash or ComparisonUse.Key or ComparisonUse.ArrayKey;
    internal bool RequiresKey => RequiresEquality && RequiresHash;
    internal bool MayUseArrayEquality => Comparison is ComparisonUse.ArrayKey or ComparisonUse.ArrayEquality;
    internal bool ProjectsValue => Payload is ImportPayload.ProjectValue or ImportPayload.AsyncArrayFactory;

    /// <summary>从已经验证的操作和回调协议派生完成事实。IDE 的签名索引和 CIL 闭包共用这一处分类。</summary>
    internal TaskEffect CompletionEffect(RuntimeOp? operation) => operation switch
    {
        RuntimeOp.TaskFromResult or RuntimeOp.TaskCompleted or RuntimeOp.TaskFromException or
            RuntimeOp.TaskFromCanceled => TaskEffect.Completed,
        RuntimeOp.TaskConfigureAwait or RuntimeOp.ValueTaskConfigureAwait => TaskEffect.Configure,
        RuntimeOp.TaskIsCompleted or RuntimeOp.TaskIsCompletedSuccessfully or
            RuntimeOp.TaskIsCanceled or RuntimeOp.TaskIsFaulted => TaskEffect.CompletedIfTrue,
        RuntimeOp.TaskResult => TaskEffect.ReadResult,
        RuntimeOp.TaskGetAwaiter => TaskEffect.GetAwaiter,
        RuntimeOp.AwaiterGetResult => TaskEffect.GetResult,
        RuntimeOp.AwaitTask => TaskEffect.Await,
        _ => Payload == ImportPayload.TaskContinuation ? TaskEffect.Continuation : TaskEffect.None
    };

    /// <summary>普通哈希没有单独的用户比较器；工厂保存的比较器需要同时支持相等与散列。</summary>
    internal int ComparerSlotCount => Comparer == ComparerUse.None ? 0 : RequiresOrdering || RequiresEquality && !RequiresHash ? 1 : 2;
    internal int ComparerArgumentCount => ComparerSlotCount + (Comparer == ComparerUse.WithDefault ? 1 : 0);
}

/// <summary>生成器从开放签名记录比较类型所在的形参和泛型实参。接收者的形参位置为 -1。</summary>
internal readonly record struct ComparisonArgument(int Parameter, int Argument)
{
    internal const int Direct = -1;

    internal TypeInfo Resolve(System.Collections.Immutable.ImmutableArray<TypeInfo> parameters, TypeInfo? receiver)
    {
        var type = Parameter < 0 ? receiver! : parameters[Parameter];
        return Argument == Direct ? type : type.Args[Argument];
    }
}

/// <summary>自举定义在不同构建间的身份。类型实参使用带程序集范围的 CIL 签名，方法体和元数据行号不参与。</summary>
internal sealed record ProducerMethod(string Assembly, string Type, string Name, string Signature)
{
    internal static ProducerMethod Read(LoadedAssembly image, MethodDefinition method, TypeNameFormatter formatter)
    {
        var signature = method.DecodeSignature(formatter, Instantiation.Empty);
        var key = Naming.SignatureKey(signature);
        return new(image.Name, image.TypeName(method.GetDeclaringType()), image.Metadata.GetString(method.Name), key);
    }
}

/// <summary>白名单只持久化生产者的声明身份，当前映像中的句柄在连接时解析。</summary>
internal sealed record ProducerType(string Type, string Path);
internal sealed record ModuleExport(ProducerMethod Method, string ModulePath, string ExportName);

/// <summary>生成器将声明按完整签名写入 WhiteList，扫描器再在当前模块中定位实现。</summary>
internal sealed record MemberDeclaration(string Signature, BindingKind Kind, ModuleExport? Implementation, string? InlineTemplate,
    string? Note, string? DifferentialCase, string? DefaultValueFor, RuntimeOp? Operation, bool CompilerGenerated = false,
    string? TargetAssembly = null,
    ImportArguments ExtraArguments = default, bool RawStack = false, ComparisonArgument? Comparison = null,
    int? OutDefault = null, string? ResultDefinition = null, bool ModuleDiagnostic = false);

/// <summary>默认值工厂及所需的泛型实参索引。-1 表示无参工厂。</summary>
internal readonly record struct RuntimeDefault(RuntimeOp Operation, int ArgumentIndex);

/// <summary>构建期生成的可序列化声明。只保存跨构建稳定的数据，禁止嵌入映像句柄。</summary>
internal sealed class BindingDeclarations
{
    /// <summary>包括只被直接调用、没有成员或指令索引的模块。这里的声明不构成应用入口。</summary>
    public List<ProducerType> Modules { get; } = [];
    public Dictionary<string, string?> Types { get; } = new(StringComparer.Ordinal);
    /// <summary>以含泛型元数的框架定义名索引，只在已核实框架身份后访问。</summary>
    public Dictionary<string, ValueCarrier> Carriers { get; } = new(StringComparer.Ordinal);
    public List<MemberDeclaration> Members { get; } = [];
    public Dictionary<string, RuntimeDefault> Defaults { get; } = new(StringComparer.Ordinal);
    /// <summary>需要自举方法体的操作指向声明模块的实际导出。</summary>
    public Dictionary<RuntimeOp, ModuleExport> Operations { get; } = [];
    /// <summary>无成员签名的原生表达式与导入实现互斥，实参数由 extern 方法签名给出。</summary>
    public Dictionary<RuntimeOp, (string Source, int Arity)> InlineOperations { get; } = [];

    /// <summary>从已绑定的 GetEnumerator 返回类型导出游标声明身份，保留嵌套类型和泛型元数。</summary>
    internal IEnumerable<string> CollectionCursors()
    {
        foreach (var member in Members)
        {
            if (member.Operation is not (RuntimeOp.CollectionGetEnumerator or RuntimeOp.BufferGetEnumerator)) continue;
            if (!SignatureTemplate.TryParse(member.Signature, true, out var method))
                throw new InvalidDataException(member.Signature);
            yield return method.ReturnType.DefinitionName;
        }
    }

    internal static Guid ModuleVersionId(LoadedAssembly assembly) =>
        assembly.Metadata.GetGuid(assembly.Metadata.GetModuleDefinition().Mvid);

    internal void RegisterOperation(RuntimeOp operation, ModuleExport export)
    {
        if (InlineOperations.ContainsKey(operation))
            throw new InvalidDataException($"Duplicate implementation for {operation}.");
        if (!Operations.TryAdd(operation, export) && Operations[operation] != export)
            throw new InvalidDataException($"Duplicate implementation for {operation}: {Operations[operation]}, {export}.");
    }

    internal void RegisterInline(RuntimeOp operation, string source, int arity)
    {
        if (Operations.ContainsKey(operation) || !InlineOperations.TryAdd(operation, (source, arity)))
            throw new InvalidDataException($"Duplicate implementation for {operation}.");
    }

    // 运行时操作按独立协议提供零个或一个类型实参。
    internal static bool IsRuntimeFactory(string type, MethodSignature<Metadata.TypeInfo> signature, int argumentIndex,
        ImportArguments extra = default) =>
        !string.IsNullOrWhiteSpace(type) && signature.ParameterTypes.Length ==
            (argumentIndex < 0 ? 0 : 1) + (extra.ProjectsValue ? 1 : 0) &&
        signature.GenericParameterCount == 0 && signature.ReturnType != TypeInfo.Void;

    /// <summary>具体类型允许无参工厂。开放默认值构造器必须逐项接收自身的类型参数。</summary>
    /// <remarks>开放工厂通过闭合构造器签名重新查找，确保显式禁项同样约束隐式初始化。</remarks>
    internal static bool IsDefaultFactory(string definition, string member, MethodSignature<Metadata.TypeInfo> signature)
    {
        if (signature.ParameterTypes.IsEmpty)
            return Metadata.Naming.StripArity(definition) == definition && IsRuntimeFactory(definition, signature, -1);
        if (!SignatureTemplate.TryParse(member, true, out var target) || !target.IsInstance || target.MethodName != ".ctor" ||
            target.GenericArity != 0 || target.ReturnType.Base != "void" || target.Parameters.Length == 0 ||
            definition != target.DeclaringTypeBase + "`" + target.Parameters.Length ||
            target.DeclaringType.Args.Length != target.Parameters.Length || target.TypeVariables.Count != target.Parameters.Length ||
            signature.GenericParameterCount != 0 || signature.ReturnType == Metadata.TypeInfo.Void ||
            signature.ParameterTypes.Length != target.Parameters.Length) return false;
        for (int i = 0; i < target.Parameters.Length; i++)
        {
            var type = target.DeclaringType.Args[i];
            var input = target.Parameters[i];
            if (!target.TypeVariables.Contains(type.Base) || !type.Args.IsEmpty || type.Suffix.Length != 0 ||
                input.Base != type.Base || !input.Args.IsEmpty || input.Suffix.Length != 0 ||
                signature.ParameterTypes[i] != PrimitiveSignature.Decode(PrimitiveTypeCode.Object)) return false;
        }
        return true;
    }
}
