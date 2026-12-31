using Microsoft.CodeAnalysis;
using SharpJs.Compiler.Bindings;

namespace SharpJs.Analyzer;

/// <summary>IDE 端的共享框架身份与独立禁用契约索引。</summary>
/// <remarks>IDE 只判断显式禁项、同步等待和原生载体继承。可达性、实现 IL 和接收者集合由编译器判定。</remarks>
internal static class FrameworkWhiteList
{
    private const string BlockingReason = "blocking-over-async is not supported in JS runtimes";
    private static readonly ScopedSignatureIndex<WhiteList.DiagnosticRule> Rejections = new(WhiteList.RejectedMembers);
    private static readonly ScopedSignatureIndex<WhiteList.DiagnosticRule> ModuleRestrictions = new(WhiteList.ModuleRestrictions);
    private static readonly ScopedSignatureIndex<WhiteList.TaskRule> Tasks = new(WhiteList.TaskRules);
    private static readonly HashSet<string> Targets = new(WhiteList.RejectedMembers.Concat(WhiteList.ModuleRestrictions)
        .Select(r => r.TargetAssembly).OfType<string>(), StringComparer.OrdinalIgnoreCase);
    /// <summary>框架身份取决于程序集简单名及公钥标记。类型转发可能使 IDE 看到引用程序集或实现程序集。</summary>
    internal static bool IsFramework(Compilation compilation, INamedTypeSymbol owner)
    {
        var assembly = owner.ContainingAssembly;
        if (assembly == null || SymbolEqualityComparer.Default.Equals(assembly, compilation.Assembly)) return false;
        var identity = assembly.Identity;
        return WhiteList.FrameworkAssemblies.TryGetValue(identity.Name, out var token) &&
            identity.PublicKeyToken.SequenceEqual(token);
    }

    /// <summary>只使用与 CIL 端同一次生成的成员作用，禁止以短名称识别用户工厂或扩展方法。</summary>
    internal static TaskEffect CompletionEffect(Compilation compilation, IMethodSymbol? method)
    {
        if (method?.ContainingType == null) return TaskEffect.None;
        var scope = Scope(compilation, method.ContainingType);
        return Applies(scope) ? Tasks.Find(scope, CilSignature.Method(method))?.Effect ?? TaskEffect.None : TaskEffect.None;
    }

    /// <summary>显式禁项在模块内外都生效。阻塞调用仅在可由模块到达时报告。</summary>
    internal static string? Check(Compilation compilation, IMethodSymbol method, out bool requiresModule)
    {
        requiresModule = false;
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
            if (ModuleRestrictions.Find(owner, key) is { } restriction)
            {
                requiresModule = true;
                return restriction.Note ?? BlockingReason;
            }
        }
        return null;
    }

    private static SignatureScope Scope(Compilation compilation, INamedTypeSymbol owner) =>
        new(owner.ContainingAssembly?.Name, IsFramework(compilation, owner));

    private static bool Applies(SignatureScope scope) =>
        scope.IsFramework || scope.TargetAssembly is { } name && Targets.Contains(name);

    internal static string? Check(Compilation compilation, IFieldSymbol field, bool write, bool address)
    {
        // 常量已嵌入 IL。元组元素按序号访问，源码别名并非 CIL 字段名。
        if (field.HasConstantValue || field.CorrespondingTupleField != null) return null;
        var scope = Scope(compilation, field.ContainingType);
        return Applies(scope) ? Rejections.Find(scope, CilSignature.Field(field, write, address))?.Note : null;
    }
}
