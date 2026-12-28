using System.Reflection.Metadata;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Bindings;

/// <summary>基础实现与显式限制。可选改写及其排除项只在优化索引中表示。</summary>
public enum BindingKind { Import, Inline, Alias, Compile, Reject }

/// <summary>生成器校验自举方法的附加形参，验证器按调用点的闭合结果类型提供实参。</summary>
internal enum ImportArguments { None, SequenceType, ResultDefault }

/// <summary>生成器将声明按完整签名写入 WhiteList，扫描器再用对应模块的令牌定位实现。</summary>
internal sealed record MemberDeclaration(string Signature, BindingKind Kind, int Token, string? InlineTemplate,
    string? Note, string? DifferentialCase, string? DefaultValueFor, RuntimeOp? Operation, bool CompilerGenerated = false,
    string? TargetAssembly = null, bool Fallback = false, string? ModulePath = null, string? ExportName = null,
    ImportArguments ExtraArguments = ImportArguments.None, bool RawStack = false);

/// <summary>默认值工厂及所需的泛型实参索引。-1 表示无参工厂。</summary>
internal readonly record struct RuntimeDefault(RuntimeOp Operation, int ArgumentIndex);

/// <summary>构建期生成的声明记录，供编译器按映像和方法令牌解析。</summary>
/// <remarks>只记录可序列化的数据。令牌仅在同一 MVID 下有效，不能跨编译复用已打开的程序集。</remarks>
internal sealed class BindingDeclarations
{
    public const string HostAttribute = ContractNames.ESHostAttribute;
    public Dictionary<string, string?> Types { get; } = new(StringComparer.Ordinal);
    public List<MemberDeclaration> Members { get; } = [];
    public Dictionary<int, HostMember> Hosts { get; } = [];
    public Dictionary<string, RuntimeDefault> Defaults { get; } = new(StringComparer.Ordinal);
    public HashSet<int> HostTypes { get; } = [];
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

    internal static bool TryGetOperation(DecodedAttribute attr, out RuntimeOp operation)
    {
        operation = default;
        if (!attr.ArgumentsComplete || attr.Arguments is not [int id]) return false;
        operation = (RuntimeOp)id;
        return Enum.IsDefined(operation);
    }

    // 调用方只传入静态方法。运行时工厂可以接收一个类型实参，自托管工厂始终无参。
    internal static bool IsDefaultFactory(string type, MethodSignature<Metadata.TypeInfo> signature, int argumentIndex = -1) =>
        !string.IsNullOrWhiteSpace(type) && signature.ParameterTypes.Length == (argumentIndex < 0 ? 0 : 1) &&
        signature.GenericParameterCount == 0 && signature.ReturnType.Display != "void";
}
