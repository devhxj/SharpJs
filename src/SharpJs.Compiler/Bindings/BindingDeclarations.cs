using System.Reflection.Metadata;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Bindings;

/// <summary>基础实现与显式限制。可选改写及其排除项只在优化索引中表示。</summary>
public enum BindingKind { Import, Inline, Alias, Compile, Reject }

/// <summary>生成器校验自举方法的附加形参，验证器按调用点的闭合签名提供实参。</summary>
/// <remarks>序列工厂可以同时接收比较标记和用户槽。Key 同时请求相等和散列，两种回调可以独立保留。</remarks>
[Flags]
internal enum ImportArguments
{
    None = 0,
    SequenceType = 1,
    ResultDefault = 2,
    ResultType = 4,
    Equality = 8,
    Hash = 16,
    Key = Equality | Hash,
    ComparerSlots = 32,
    ComparerDefault = 64,
    ArrayFactory = 128,
    ArrayElement = 256
}

/// <summary>只判断相等的即时查询不接收散列槽。工厂保存的比较器在后续操作中可能用到两个槽。</summary>
internal static class ComparerArguments
{
    internal static int ComparerSlotCount(this ImportArguments extra) =>
        (extra & ImportArguments.ComparerSlots) == 0 ? 0 : (extra & ImportArguments.Key) == ImportArguments.Equality ? 1 : 2;

    internal static int ComparerArgumentCount(this ImportArguments extra) =>
        extra.ComparerSlotCount() + ((extra & ImportArguments.ComparerDefault) == 0 ? 0 : 1);
}

/// <summary>生成器从开放签名记录比较类型所在的形参和泛型实参。直接形参的类型实参索引为 -1。</summary>
internal readonly record struct ComparisonArgument(int Parameter, int Argument, bool ReferenceArray = false)
{
    internal TypeInfo Resolve(System.Collections.Immutable.ImmutableArray<TypeInfo> parameters)
    {
        var type = parameters[Parameter];
        return Argument < 0 ? type : type.Args[Argument];
    }
}

/// <summary>生成器将声明按完整签名写入 WhiteList，扫描器再用对应模块的令牌定位实现。</summary>
internal sealed record MemberDeclaration(string Signature, BindingKind Kind, int Token, string? InlineTemplate,
    string? Note, string? DifferentialCase, string? DefaultValueFor, RuntimeOp? Operation, bool CompilerGenerated = false,
    string? TargetAssembly = null, string? ModulePath = null, string? ExportName = null,
    ImportArguments ExtraArguments = ImportArguments.None, bool RawStack = false, ComparisonArgument? Comparison = null,
    int? OutDefault = null, string? ResultDefinition = null);

/// <summary>默认值工厂及所需的泛型实参索引。-1 表示无参工厂。</summary>
internal readonly record struct RuntimeDefault(RuntimeOp Operation, int ArgumentIndex);

/// <summary>构建期生成的声明记录，供编译器按映像和方法令牌解析。</summary>
/// <remarks>只记录可序列化的数据。令牌仅在同一 MVID 下有效，不能跨编译复用已打开的程序集。</remarks>
internal sealed class BindingDeclarations
{
    public Dictionary<string, string?> Types { get; } = new(StringComparer.Ordinal);
    public List<MemberDeclaration> Members { get; } = [];
    public Dictionary<string, RuntimeDefault> Defaults { get; } = new(StringComparer.Ordinal);
    /// <summary>运行时操作到实际实现的 MethodDef 令牌。成员签名与纯 CIL 操作共享这一份实现身份。</summary>
    public Dictionary<RuntimeOp, int> Operations { get; } = [];
    public string? RuntimePath { get; set; }

    /// <summary>从 GetEnumerator 的返回类型推导验证器需要识别的游标协议拥有者。</summary>
    internal IEnumerable<string> CollectionCursors()
    {
        foreach (var member in Members)
        {
            if (member.Operation != RuntimeOp.CollectionGetEnumerator) continue;
            if (!SignatureTemplate.TryParse(member.Signature, true, out var method))
                throw new InvalidDataException(member.Signature);
            yield return method.ReturnType.Base;
        }
    }

    internal static Guid ModuleVersionId(LoadedAssembly assembly) =>
        assembly.Metadata.GetGuid(assembly.Metadata.GetModuleDefinition().Mvid);

    internal void RegisterOperation(RuntimeOp operation, int token)
    {
        if (!Operations.TryAdd(operation, token) && Operations[operation] != token)
            throw new InvalidDataException($"Duplicate implementation for {operation}: {Operations[operation]:X8}, {token:X8}.");
    }

    // 运行时操作按独立协议提供零个或一个类型实参。
    internal static bool IsRuntimeFactory(string type, MethodSignature<Metadata.TypeInfo> signature, int argumentIndex) =>
        !string.IsNullOrWhiteSpace(type) && signature.ParameterTypes.Length == (argumentIndex < 0 ? 0 : 1) &&
        signature.GenericParameterCount == 0 && signature.ReturnType.Display != "void";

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
                signature.ParameterTypes[i] is not { Source: TypeSource.Other, Display: "object" }) return false;
        }
        return true;
    }
}
