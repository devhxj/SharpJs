using Microsoft.CodeAnalysis;
using SharpJs.Compiler.Bindings;

namespace SharpJs.Analyzer;

/// <summary>IDE 端的共享框架身份与独立禁用契约索引。</summary>
/// <remarks>IDE 只判断显式禁项、同步等待和原生载体继承。可达性、实现 IL 和接收者集合由编译器判定。</remarks>
internal static class FrameworkWhiteList
{
    private const string BlockingReason = "blocking-over-async is not supported in JS runtimes";
    private static readonly ScopedSignatureIndex<WhiteList.DiagnosticRule> Rejections = new(WhiteList.RejectedMembers);
    private static readonly ScopedSignatureIndex<WhiteList.DiagnosticRule> Awaiters = new(WhiteList.AwaiterResults);
    private static readonly HashSet<string> Targets = new(WhiteList.RejectedMembers.Concat(WhiteList.AwaiterResults)
        .Select(r => r.TargetAssembly).OfType<string>(), StringComparer.OrdinalIgnoreCase);
    private static readonly HashSet<string> RejectNames = new(WhiteList.RejectedMembers
        .Select(r => SignatureIndex<WhiteList.DiagnosticRule>.Declaration(r.Signature)?.MethodName)
        .OfType<string>(), StringComparer.Ordinal);

    /// <summary>框架身份取决于程序集简单名及公钥标记。类型转发可能使 IDE 看到引用程序集或实现程序集。</summary>
    internal static bool IsFramework(Compilation compilation, INamedTypeSymbol owner)
    {
        var assembly = owner.ContainingAssembly;
        if (assembly == null || SymbolEqualityComparer.Default.Equals(assembly, compilation.Assembly)) return false;
        var identity = assembly.Identity;
        return WhiteList.FrameworkAssemblies.TryGetValue(identity.Name, out var token) &&
            identity.PublicKeyToken.SequenceEqual(token);
    }

    /// <summary>显式禁项在模块内外都生效；阻塞等待仅在 ESModule 内预检。</summary>
    internal static string? Check(Compilation compilation, IMethodSymbol method, bool inModule)
    {
        if (!inModule && !IsPotentialReject(method)) return null;
        var scope = Scope(compilation, method.ContainingType);
        if (!Applies(scope)) return null;
        for (var current = method; current != null; current = current.OverriddenMethod)
        {
            // 用户重写不能借祖先的框架身份命中禁项，虚分派留给编译器核实。
            var owner = ReferenceEquals(current, method) ? scope : Scope(compilation, current.ContainingType);
            if (!Applies(owner)) break;
            var key = CilSignature.Method(current);
            if (Rejections.Find(owner, key) is { } rejection) return rejection.Note;
            // await 由状态机调用 GetResult，显式调用不能借状态机的运行时绑定绕过阻塞检查。
            if (inModule && Awaiters.Find(owner, key) != null) return BlockingReason;
        }
        return inModule && scope.IsFramework && IsSynchronousWait(method) ? BlockingReason : null;
    }

    private static SignatureScope Scope(Compilation compilation, INamedTypeSymbol owner) =>
        new(owner.ContainingAssembly?.Name, IsFramework(compilation, owner));

    private static bool Applies(SignatureScope scope) =>
        scope.IsFramework || scope.TargetAssembly is { } name && Targets.Contains(name);

    private static bool IsPotentialReject(IMethodSymbol method)
    {
        for (var current = method; current != null; current = current.OverriddenMethod)
            if (RejectNames.Contains(current.MetadataName)) return true;
        return false;
    }

    private static bool IsSynchronousWait(IMethodSymbol method) => method.MetadataName switch
    {
        "Wait" or "WaitAll" or "WaitAny" => ContractMetadata.Is(method.ContainingType, "System.Threading.Tasks.Task"),
        "get_Result" => ContractMetadata.Is(method.ContainingType, "System.Threading.Tasks.Task`1") ||
            ContractMetadata.Is(method.ContainingType, "System.Threading.Tasks.ValueTask`1"),
        _ => false
    };

    internal static string? Check(Compilation compilation, IFieldSymbol field, bool write, bool address)
    {
        // 常量已嵌入 IL。元组元素按序号访问，源码别名并非 CIL 字段名。
        if (field.HasConstantValue || field.CorrespondingTupleField != null) return null;
        var scope = Scope(compilation, field.ContainingType);
        return Applies(scope) ? Rejections.Find(scope, CilSignature.Field(field, write, address))?.Note : null;
    }
}
